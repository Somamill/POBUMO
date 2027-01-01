"""Execute exact CandyGame input/callback bodies in a .NET host fixture.

Unity's input, rendering, and coroutine scheduler are not simulated. Run with a
.NET 8 SDK, or set POBUMO_CSC to a Roslyn csc.dll and use a .NET 8 runtime.
"""
import os
from pathlib import Path
import re
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[1]
RUNTIME = ROOT / "Unity/Assets/POBUMO/Runtime"
source = (RUNTIME / "CandyGame.cs").read_text()

def body(anchor):
    start = source.index("{", source.index(anchor))
    depth = 1
    for end in range(start + 1, len(source)):
        depth += (source[end] == "{") - (source[end] == "}")
        if not depth:
            return source[start:end + 1]
    raise RuntimeError("Unclosed input method")

harness = r"""
using System;
using System.Collections;
using System.Collections.Generic;
using Pobumo;

struct Vector2 {
    public float x, y;
    public Vector2(float x, float y) { this.x=x; this.y=y; }
    public float magnitude => MathF.Sqrt(x*x+y*y);
    public static Vector2 operator -(Vector2 a, Vector2 b) => new Vector2(a.x-b.x,a.y-b.y);
}
static class Mathf { public static float Abs(float n) => MathF.Abs(n); }

class Fixture {
    const int ScoreGoal=2100, MoveLimit=24, BoomGoal=18;
    int pressed=-1, score=0, moves=24, charge=18;
    __OWNER__
    bool busy, armed;
    int swaps, bursts, resets;
    float swipeThreshold=8f;
    Vector2 startPosition;
    Board board=new Board(42);
    bool Done => moves == 0 || score >= ScoreGoal;
    int CellAt(Vector2 pointer) => 0; // fixed board cell
    void Refresh(string message) {}
    void ResetBoard() { resets++; moves=MoveLimit; charge=score=0; armed=busy=false; }
    void StartCoroutine(IEnumerator routine) { while(routine.MoveNext()) {} }
    IEnumerator Resolve(List<int> cells, bool boom) { if(boom) bursts++; yield break; }
    IEnumerator Swap(int a,int b) { swaps++; yield break; }
    void CancelGesture() __CANCEL__
    void Begin(Vector2 pointer) __BEGIN__
    void End(Vector2 pointer) __END__
    void Click() __CLICK__

    static Vector2 Start => new Vector2(0,0);
    static Vector2 Swipe => new Vector2(20,0);
    static void Require(bool ok,string label) { if(!ok) throw new Exception(label); }

    static void ArmDuringHeldPress() {
        var f=new Fixture();
        f.Capture(7); f.Begin(Start); f.Click(); f.End(Start);
        Require(f.armed && f.charge==18 && f.bursts==0 && f.OwnerCleared,
                "Arming on another pointer consumed the old board press");
        f.Begin(Start); f.End(Start);
        Require(!f.armed && f.charge==0 && f.bursts==1,"Fresh BOOM tap did not work");
    }
    static void CancelDuringHeldPress() {
        var f=new Fixture{armed=true};
        f.Capture(3); f.Begin(Start); f.Click(); f.End(Swipe);
        Require(!f.armed && f.charge==18 && f.swaps==0 && f.OwnerCleared,
                "Cancel changed a held BOOM gesture into a swap");
        f.Begin(Start); f.End(Swipe);
        Require(f.swaps==1,"Fresh swipe after cancel did not work");
    }
    static void ResetDuringHeldPress() {
        var f=new Fixture();
        f.Capture(2); f.Begin(Start); f.moves=0; f.Click(); f.End(Swipe);
        Require(f.resets==1 && f.pressed==-1 && f.OwnerCleared && f.swaps==0,
                "Play Again reused an old board press");
    }
    static void RejectStaleEvents() {
        var busy=new Fixture{busy=true}; busy.Click();
        Require(!busy.armed && busy.charge==18,"Busy stale click armed BOOM");
        var undercharged=new Fixture{charge=17}; undercharged.Click();
        Require(!undercharged.armed,"Stale UI click armed before full charge");
        var endedBusy=new Fixture{moves=0,busy=true}; endedBusy.Click();
        Require(endedBusy.resets==0,"Busy stale click reset an animating board");
    }
    public static int Main() {
        int failed=0;
        foreach(Action test in new Action[]{ArmDuringHeldPress,CancelDuringHeldPress,ResetDuringHeldPress,RejectStaleEvents}) {
            try { test(); Console.WriteLine("PASS " + test.Method.Name); }
            catch(Exception e) { failed++; Console.WriteLine("FAIL " + test.Method.Name + ": " + e.Message); }
        }
        return failed==0?0:1;
    }
}
"""
for old, anchor in [("__CANCEL__", "void CancelGesture()"),
                    ("__BEGIN__", "void Begin(Vector2 pointer)"),
                    ("__END__", "void End(Vector2 pointer)"),
                    ("__CLICK__", "action.onClick.AddListener(() =>")]:
    harness = harness.replace(old, body(anchor))

owner_path = RUNTIME / "TouchOwnership.cs"
if "touchOwner.Clear();" in body("void CancelGesture()"):
    harness = harness.replace("__OWNER__", """readonly TouchOwnership touchOwner = new TouchOwnership();
    void Capture(int id) => touchOwner.TryCapture(id);
    bool OwnerCleared => !touchOwner.HasOwner;""")
else:
    harness = harness.replace("__OWNER__", """int activeFinger=-1;
    void Capture(int id) => activeFinger=id;
    bool OwnerCleared => activeFinger==-1;""")

dotnet = os.environ.get("POBUMO_DOTNET", "dotnet")
with tempfile.TemporaryDirectory() as td:
    work = Path(td)
    (work / "Fixture.cs").write_text(harness)
    (work / "Board.cs").write_bytes((RUNTIME / "Board.cs").read_bytes())
    if owner_path.exists():
        (work / "TouchOwnership.cs").write_bytes(owner_path.read_bytes())
    compiler = os.environ.get("POBUMO_CSC")
    if compiler:
        listing = subprocess.check_output([dotnet, "--list-runtimes"], text=True)
        matches = re.findall(r"^Microsoft\.NETCore\.App (8\.\S+) \[(.+)\]$", listing,re.M)
        if not matches:
            raise RuntimeError(".NET 8 runtime unavailable")
        version, parent = matches[-1]
        refs = Path(parent) / version
        output = work / "Fixture.dll"
        subprocess.run([dotnet, compiler, "-nologo", "-target:exe",
                        "-out:" + str(output), *["-r:" + str(p) for p in refs.glob("*.dll")],
                        *[str(p) for p in work.glob("*.cs")]],check=True)
        (work / "Fixture.runtimeconfig.json").write_text(
            '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"' + version + '"}}}')
        result = subprocess.run([dotnet, str(output)])
    else:
        (work / "Fixture.csproj").write_text(
            '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
            '<TargetFramework>net8.0</TargetFramework></PropertyGroup></Project>')
        result = subprocess.run([dotnet, "run", "--project", str(work / "Fixture.csproj"), "-c", "Release"])
    raise SystemExit(result.returncode)
