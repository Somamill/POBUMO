using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pobumo
{
    public sealed partial class CandyGame : MonoBehaviour
    {
        const int BoomGoal = 18;
        readonly Color[] palette = {
            new Color32(255, 101, 167, 255), new Color32(255, 198, 90, 255),
            new Color32(73, 239, 224, 255), new Color32(166, 145, 255, 255),
            new Color32(169, 239, 102, 255), new Color32(255, 121, 106, 255)
        };
        readonly PrimitiveType[] shapes = {
            PrimitiveType.Sphere, PrimitiveType.Cylinder, PrimitiveType.Cube,
            PrimitiveType.Sphere, PrimitiveType.Capsule, PrimitiveType.Cube
        };
        readonly Vector3[] sizes = {
            new Vector3(.74f, .69f, .6f), new Vector3(.71f, .18f, .71f),
            new Vector3(.55f, .55f, .55f), new Vector3(.7f, .7f, .3f),
            new Vector3(.48f, .4f, .5f), new Vector3(.74f, .52f, .52f)
        };

        readonly Transform[] pieces = new Transform[Board.CellCount];
        readonly List<Material> materials = new List<Material>();
        Board board;
        Camera view;
        Text progress, scoreText, status, actionText;
        Transform selection;
        int selected = -1;
        long playedLevel;
        int scoreGoal;
        Button action;
        RectTransform safeHud;
        Rect safeArea;
        Vector2 startPosition;
        int pressed = -1, activeFinger = -1, score, moves, charge;
        bool busy, armed;
        bool Done => moves == 0 || score >= scoreGoal;

        void Awake()
        {
            Application.targetFrameRate = 60;
            if (Resources.Load<Material>("CandyBase") == null)
            {
                Debug.LogError("Set up the project using POBUMO → Set up mobile project before playing.");
                enabled = false;
                return;
            }
            LoadProfile();
            BuildWorld();
            BuildHud();
            ResetBoard();
        }

        void Update()
        {
            view.orthographicSize = Mathf.Max(8.2f, 4.1f / view.aspect);
            if (safeArea != Screen.safeArea)
                AnchorHud();

            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.phase == TouchPhase.Began && activeFinger == -1 &&
                        !EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    {
                        activeFinger = touch.fingerId;
                        Begin(touch.position);
                    }
                    if (touch.fingerId != activeFinger)
                        continue;
                    if (touch.phase == TouchPhase.Ended)
                        End(touch.position);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        pressed = -1;
                        activeFinger = -1;
                    }
                }
                return;
            }

            if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
                Begin(Input.mousePosition);
            if (Input.GetMouseButtonUp(0))
                End(Input.mousePosition);
        }

        void Begin(Vector2 pointer)
        {
            if (busy || Done || menu != null)
                return;
            startPosition = pointer;
            Vector3 world = view.ScreenToWorldPoint(new Vector3(pointer.x, pointer.y, 14));
            int x = Mathf.FloorToInt(world.x + Board.Width * .5f);
            int y = Mathf.FloorToInt(Board.Height * .5f - world.y);
            pressed = Board.Contains(x, y) ? Board.Index(x, y) : -1;
        }

        void End(Vector2 pointer)
        {
            int cell = pressed;
            pressed = -1;
            if (cell < 0 || busy || Done || menu != null)
                return;
            if (armed)
            {
                armed = false;
                charge = 0;
                PlayBurst(cell);
                StartCoroutine(Resolve(board.Burst(cell), true));
                return;
            }

            Vector2 swipe = pointer - startPosition;
            if (swipe.magnitude < Mathf.Max(15, Screen.width * .035f))
            {
                if (selected == cell)
                    Deselect();
                else if (selected >= 0 && Mathf.Abs(selected % Board.Width - cell % Board.Width) +
                    Mathf.Abs(selected / Board.Width - cell / Board.Width) == 1)
                    StartCoroutine(Swap(selected, cell));
                else
                {
                    selected = cell;
                    selection.position = Position(cell) + Vector3.forward * .43f;
                    selection.gameObject.SetActive(true);
                }
                return;
            }
            int x = cell % Board.Width, y = cell / Board.Width;
            if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                x += swipe.x > 0 ? 1 : -1;
            else
                y += swipe.y > 0 ? -1 : 1;
            if (Board.Contains(x, y))
                StartCoroutine(Swap(cell, Board.Index(x, y)));
        }

        void Deselect()
        {
            selected = -1;
            selection.gameObject.SetActive(false);
        }

        IEnumerator Swap(int first, int second)
        {
            Deselect();
            busy = true;
            Refresh("Matching…");
            bool valid = board.TrySwap(first, second, out List<int> cleared);
            Transform a = pieces[first], b = pieces[second];
            Vector3 from = Position(first), to = Position(second);
            yield return Tween(.15f, t => {
                a.position = Vector3.Lerp(from, to, t);
                b.position = Vector3.Lerp(to, from, t);
            });
            if (!valid)
            {
                yield return Tween(.15f, t => {
                    a.position = Vector3.Lerp(to, from, t);
                    b.position = Vector3.Lerp(from, to, t);
                });
                busy = false;
                Refresh("Match three candies of the same kind.");
                yield break;
            }

            (pieces[first], pieces[second]) = (b, a);
            moves--;
            yield return Resolve(cleared, false);
        }

        IEnumerator Resolve(List<int> cleared, bool boom)
        {
            busy = true;
            int wave = 0;
            while (cleared.Count > 0)
            {
                wave++;
                score += cleared.Count * 20 * wave;
                if (!boom || wave > 1)
                    charge = Mathf.Min(BoomGoal, charge + cleared.Count);
                Refresh(wave > 1 ? $"{wave}× CHAIN" : boom ? "BOOM!" : "POP!");

                yield return Tween(.18f, t => {
                    foreach (int cell in cleared)
                        pieces[cell].localScale = sizes[board.At(cell)] * (1 - t);
                });
                foreach (int cell in cleared)
                {
                    Destroy(pieces[cell].gameObject);
                    pieces[cell] = null;
                }

                List<Board.Fall> falls = board.ClearAndRefill(cleared);
                foreach (Board.Fall fall in falls)
                {
                    int destination = Board.Index(fall.Column, fall.EndRow);
                    if (fall.StartRow < 0)
                        pieces[destination] = MakeCandy(fall.Column, fall.StartRow, fall.Candy);
                    else
                    {
                        int source = Board.Index(fall.Column, fall.StartRow);
                        pieces[destination] = pieces[source];
                        pieces[source] = null;
                    }
                }

                yield return Tween(.25f, t => {
                    foreach (Board.Fall fall in falls)
                        pieces[Board.Index(fall.Column, fall.EndRow)].position = Vector3.Lerp(
                            Position(fall.Column, fall.StartRow), Position(fall.Column, fall.EndRow), t);
                });
                cleared = board.Matches();
            }

            busy = false;
            if (score >= scoreGoal)
            {
                long rank = profile.Rank;
                int reward = profile.Complete(playedLevel);
                SaveProfile();
                UpdateTheme();
                PlayBurst();
                Refresh(profile.Rank > rank ? $"Rank up! +{reward} coins" : $"Sweet! +{reward} coins");
            }
            else if (moves == 0)
                Refresh("Out of moves. Try this level again.");
            else if (!board.HasMove())
            {
                board.Reshuffle();
                SpawnPieces();
                Refresh("Fresh board. Same score.");
            }
            else
                Refresh(charge == BoomGoal ? "BOOM ready. Pick where to pop." : "Build chains to charge BOOM.");
        }

        static IEnumerator Tween(float duration, System.Action<float> apply)
        {
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                apply(Mathf.SmoothStep(0, 1, elapsed / duration));
                yield return null;
            }
            apply(1f);
        }

        void ResetBoard()
        {
            playedLevel = profile.level;
            scoreGoal = profile.ScoreGoal;
            board = new Board(profile.Seed);
            score = charge = 0;
            moves = profile.MoveLimit;
            Deselect();
            armed = busy = false;
            SpawnPieces();
            Refresh("Swipe or tap two neighbors to match.");
        }

        void SpawnPieces()
        {
            for (int i = 0; i < pieces.Length; i++)
            {
                if (pieces[i] != null)
                    Destroy(pieces[i].gameObject);
                pieces[i] = MakeCandy(i % Board.Width, i / Board.Width, board.At(i));
            }
        }

        Transform MakeCandy(int x, int y, int candy)
        {
            Transform piece = Primitive(shapes[candy], Position(x, y), sizes[candy], materials[candy]);
            piece.rotation = candy == 1 ? Quaternion.Euler(90, 0, 0) : Quaternion.Euler(17, 22, candy * 11);
            return piece;
        }

        static Vector3 Position(int cell) => Position(cell % Board.Width, cell / Board.Width);
        static Vector3 Position(int x, int y) => new Vector3(x - 3, 3.5f - y, 0);

        void BuildWorld()
        {
            view = new GameObject("Board camera").AddComponent<Camera>();
            view.transform.position = new Vector3(0, 0, -14);
            view.orthographic = true;
            view.orthographicSize = 8.2f;
            view.clearFlags = CameraClearFlags.SolidColor;
            UpdateTheme();
            var key = new GameObject("Candy key light").AddComponent<Light>();
            key.type = LightType.Directional;
            key.transform.rotation = Quaternion.Euler(36, -28, 0);
            key.intensity = 1.65f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.64f, .59f, .74f);
            foreach (Color color in palette)
                MaterialFor(color, .73f);
            Material dark = MaterialFor(new Color32(36, 67, 143, 255), .25f);
            Material light = MaterialFor(new Color32(47, 83, 163, 255), .25f);
            Primitive(PrimitiveType.Cube, new Vector3(0, 0, .68f), new Vector3(7.38f, 8.38f, .2f),
                MaterialFor(new Color32(214, 112, 193, 255), .2f));
            selection = Primitive(PrimitiveType.Cube, Vector3.zero, new Vector3(.92f, .92f, .08f),
                MaterialFor(Pink, .45f));
            Deselect();
            for (int y = 0; y < Board.Height; y++)
            for (int x = 0; x < Board.Width; x++)
                Primitive(PrimitiveType.Cube, Position(x, y) + Vector3.forward * .55f,
                    new Vector3(.92f, .92f, .13f), (x + y) % 2 == 0 ? dark : light);
        }

        Material MaterialFor(Color color, float gloss)
        {
            Material baseMaterial = Resources.Load<Material>("CandyBase");
            var material = new Material(baseMaterial) { color = color, enableInstancing = true };
            material.SetFloat("_Smoothness", gloss);
            materials.Add(material);
            return material;
        }

        Transform Primitive(PrimitiveType kind, Vector3 position, Vector3 size, Material material)
        {
            GameObject item = GameObject.CreatePrimitive(kind);
            item.transform.SetParent(transform, false);
            item.transform.SetPositionAndRotation(position, Quaternion.identity);
            item.transform.localScale = size;
            item.GetComponent<Renderer>().sharedMaterial = material;
            Destroy(item.GetComponent<Collider>());
            return item.transform;
        }

        void BuildHud()
        {
            var overlay = new GameObject("HUD", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            overlay.transform.SetParent(transform, false);
            overlay.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = overlay.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(540, 960);
            scaler.matchWidthOrHeight = 1;
            new GameObject("Input events", typeof(EventSystem), typeof(StandaloneInputModule))
                .transform.SetParent(transform, false);

            safeHud = new GameObject("Safe area", typeof(RectTransform)).GetComponent<RectTransform>();
            safeHud.SetParent(overlay.transform, false);
            AnchorHud();
            Label("POBUMO", 52, Pink, 1, -46, 64);
            progress = Label("", 23, Sky, 1, -95, 38);
            scoreText = Label("", 25, Color.white, 1, -139, 40);
            status = Label("", 21, Sky, 0, 174, 44);
            BuildBurst();
            AddNavigation();
            action = MakeButton(safeHud, "BOOM", Pink, ActivateAction);
            RectTransform rect = (RectTransform)action.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 0);
            rect.anchoredPosition = new Vector2(0, 112);
            rect.sizeDelta = new Vector2(260, 62);
            actionText = action.GetComponentInChildren<Text>();
        }

        void ActivateAction()
        {
            if (menu != null)
                return;
            if (Done)
                ResetBoard();
            else
            {
                Deselect();
                armed = !armed;
                Refresh(armed ? "Tap a candy to set off BOOM." : "BOOM is ready.");
            }
        }

        void AnchorHud()
        {
            safeArea = Screen.safeArea;
            safeHud.anchorMin = new Vector2(safeArea.xMin / Screen.width, safeArea.yMin / Screen.height);
            safeHud.anchorMax = new Vector2(safeArea.xMax / Screen.width, safeArea.yMax / Screen.height);
            safeHud.offsetMin = safeHud.offsetMax = Vector2.zero;
        }

        Text Label(string value, int fontSize, Color color, float anchor, float offset, float height)
        {
            var label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.transform.SetParent(safeHud, false);
            label.rectTransform.anchorMin = new Vector2(0, anchor);
            label.rectTransform.anchorMax = new Vector2(1, anchor);
            label.rectTransform.anchoredPosition = new Vector2(0, offset);
            label.rectTransform.sizeDelta = new Vector2(0, height);
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = fontSize;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.color = color;
            label.text = value;
            return label;
        }

        void Refresh(string message)
        {
            progress.text = $"Level {playedLevel}   •   Rank {profile.Rank}   •   {profile.coins} coins";
            scoreText.text = $"{score} / {scoreGoal}      {moves} MOVES";
            status.text = message;
            action.interactable = !busy && (Done || charge == BoomGoal);
            actionText.text = Done && !busy ? (score >= scoreGoal ? "NEXT LEVEL" : "TRY AGAIN") : armed ? "CANCEL BOOM" : $"BOOM   {charge} / {BoomGoal}";
        }

        void OnDestroy()
        {
            foreach (Material material in materials)
                Destroy(material);
            if (rounded != null)
            {
                Destroy(rounded.texture);
                Destroy(rounded);
            }
        }
    }
}
