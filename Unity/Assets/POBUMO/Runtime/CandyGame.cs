using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pobumo
{
    public sealed class CandyGame : MonoBehaviour
    {
        const int ScoreGoal = 2100, MoveLimit = 24, BoomGoal = 18;
        const float HudHeight = 960f;
        const float HeaderSpace = 218f, FooterSpace = 170f, SideSpace = 12f;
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
        readonly Stack<Transform>[] spareCandies = new Stack<Transform>[Board.Types];
        readonly List<Material> materials = new List<Material>();
        Board board;
        Camera view;
        Text progress, status, actionText;
        Button action;
        RectTransform safeHud, safeCredits;
        GameObject creditsScreen;
        Button creditsButton, creditsBackButton;
        Rect safeArea;
        int screenWidth, screenHeight;
        float swipeThreshold;
        Vector2 startPosition;
        readonly TouchOwnership touchOwner = new TouchOwnership();
        int pressed = -1, score, moves, charge;
        bool busy, armed;
        bool Done => moves == 0 || score >= ScoreGoal;

        void Awake()
        {
            Application.targetFrameRate = 60;
            if (Resources.Load<Material>("CandyBase") == null)
            {
                Debug.LogError("Set up the project using POBUMO → Set up mobile project before playing.");
                enabled = false;
                return;
            }
            for (int kind = 0; kind < spareCandies.Length; kind++)
                spareCandies[kind] = new Stack<Transform>();
            BuildWorld();
            BuildHud();
            ResetBoard();
        }

        void Update()
        {
            if (screenWidth != Screen.width || screenHeight != Screen.height || safeArea != Screen.safeArea)
                LayoutScreen();

            if (creditsScreen.activeSelf)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                    SetCreditsVisible(false);
                return;
            }

            int touchCount = Input.touchCount;
            bool ownerPresent = false;
            if (touchOwner.HasOwner)
            {
                for (int i = 0; i < touchCount; i++)
                {
                    Touch sample = Input.GetTouch(i);
                    if (touchOwner.IsContinuation(sample.fingerId, sample.phase == TouchPhase.Began))
                    {
                        ownerPresent = true;
                        break;
                    }
                }
            }
            TouchFrame frame = touchOwner.BeginFrame(touchCount > 0, ownerPresent);
            if (frame == TouchFrame.Cancel)
            {
                CancelGesture();
                return; // Do not process another touch or synthesized mouse release.
            }
            if (frame == TouchFrame.Touch)
            {
                for (int i = 0; i < touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.phase == TouchPhase.Began && !touchOwner.HasOwner &&
                        !EventSystem.current.IsPointerOverGameObject(touch.fingerId) &&
                        touchOwner.TryCapture(touch.fingerId))
                        Begin(touch.position);
                    if (!touchOwner.Owns(touch.fingerId))
                        continue;
                    if (touch.phase == TouchPhase.Ended)
                    {
                        End(touch.position);
                        CancelGesture();
                        return; // A second finger cannot inherit a released press.
                    }
                    if (touch.phase == TouchPhase.Canceled)
                    {
                        CancelGesture();
                        return;
                    }
                }
                return;
            }

            if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
                Begin(Input.mousePosition);
            if (Input.GetMouseButtonUp(0))
                End(Input.mousePosition);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused)
                CancelGesture();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused)
                CancelGesture();
        }

        void CancelGesture()
        {
            pressed = -1;
            touchOwner.Clear();
        }

        void Begin(Vector2 pointer)
        {
            pressed = -1;
            if (busy || Done)
                return;
            startPosition = pointer;
            pressed = CellAt(pointer);
        }

        int CellAt(Vector2 pointer)
        {
            Vector3 world = view.ScreenToWorldPoint(new Vector3(pointer.x, pointer.y, 14));
            int x = Mathf.FloorToInt(world.x + Board.Width * .5f);
            int y = Mathf.FloorToInt(Board.Height * .5f - world.y);
            return Board.Contains(x, y) ? Board.Index(x, y) : -1;
        }

        void End(Vector2 pointer)
        {
            int cell = pressed;
            pressed = -1;
            if (cell < 0 || busy || Done)
                return;
            Vector2 swipe = pointer - startPosition;
            if (armed)
            {
                if (swipe.magnitude >= swipeThreshold || CellAt(pointer) != cell)
                    return;
                armed = false;
                charge = 0;
                StartCoroutine(Resolve(board.Burst(cell), true));
                return;
            }

            if (swipe.magnitude < swipeThreshold)
                return;
            int x = cell % Board.Width, y = cell / Board.Width;
            if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                x += swipe.x > 0 ? 1 : -1;
            else
                y += swipe.y > 0 ? -1 : 1;
            if (Board.Contains(x, y))
                StartCoroutine(Swap(cell, Board.Index(x, y)));
        }

        IEnumerator Swap(int first, int second)
        {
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
                    RecycleCandy(cell);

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
            if (score >= ScoreGoal)
                Refresh("Goal reached!");
            else if (moves == 0)
                Refresh("Out of moves. Try a new board.");
            else if (!board.HasMove())
            {
                RecycleBoard();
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
            RecycleBoard();
            board = new Board(System.Environment.TickCount);
            score = charge = 0;
            moves = MoveLimit;
            armed = busy = false;
            SpawnPieces();
            Refresh("Swipe a candy to match three.");
        }

        void SpawnPieces()
        {
            for (int i = 0; i < pieces.Length; i++)
                pieces[i] = MakeCandy(i % Board.Width, i / Board.Width, board.At(i));
        }

        void RecycleBoard()
        {
            for (int i = 0; i < pieces.Length; i++)
                if (pieces[i] != null)
                    RecycleCandy(i);
        }

        void RecycleCandy(int cell)
        {
            Transform piece = pieces[cell];
            piece.gameObject.SetActive(false);
            spareCandies[board.At(cell)].Push(piece);
            pieces[cell] = null;
        }

        Transform MakeCandy(int x, int y, int candy)
        {
            if (spareCandies[candy].Count > 0)
            {
                Transform spare = spareCandies[candy].Pop();
                spare.position = Position(x, y);
                spare.localScale = sizes[candy];
                spare.gameObject.SetActive(true);
                return spare;
            }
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
            view.backgroundColor = new Color32(13, 7, 32, 255);
            var key = new GameObject("Candy key light").AddComponent<Light>();
            key.type = LightType.Directional;
            key.transform.rotation = Quaternion.Euler(36, -28, 0);
            key.intensity = 1.65f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.64f, .59f, .74f);
            foreach (Color color in palette)
                MaterialFor(color, .73f);
            Material dark = MaterialFor(new Color32(56, 34, 98, 255), .25f);
            Material light = MaterialFor(new Color32(69, 43, 117, 255), .25f);
            Primitive(PrimitiveType.Cube, new Vector3(0, 0, .68f), new Vector3(Board.Width + .38f, Board.Height + .38f, .2f),
                MaterialFor(new Color32(40, 23, 77, 255), .2f));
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
            scaler.referenceResolution = new Vector2(540, HudHeight);
            scaler.matchWidthOrHeight = 1;
            new GameObject("Input events", typeof(EventSystem), typeof(StandaloneInputModule))
                .transform.SetParent(transform, false);

            safeHud = new GameObject("Safe area", typeof(RectTransform)).GetComponent<RectTransform>();
            safeHud.SetParent(overlay.transform, false);
            Label("POBUMO", 57, new Color32(255, 231, 171, 255), 1, -78, 70);
            Label("Pop. Match. Boom.", 25, new Color32(255, 197, 222, 255), 1, -129, 34);
            progress = Label("", 25, Color.white, 1, -181, 42);
            status = Label("", 21, new Color32(232, 208, 255, 255), 0, 134, 42);
            actionText = Label("", 26, new Color32(28, 15, 50, 255), 0, 74, 54);
            GameObject button = new GameObject("BOOM button", typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = button.GetComponent<RectTransform>();
            rect.SetParent(safeHud, false);
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 0);
            rect.anchoredPosition = new Vector2(0, 84);
            rect.sizeDelta = new Vector2(240, 54);
            button.GetComponent<Image>().color = new Color32(247, 190, 255, 255);
            actionText.transform.SetParent(rect, false);
            actionText.rectTransform.anchorMin = Vector2.zero;
            actionText.rectTransform.anchorMax = Vector2.one;
            actionText.rectTransform.offsetMin = actionText.rectTransform.offsetMax = Vector2.zero;
            action = button.GetComponent<Button>();
            action.onClick.AddListener(() => {
                if (Done)
                    ResetBoard();
                else
                {
                    armed = !armed;
                    Refresh(armed ? "Tap a candy to set off BOOM." : "BOOM is ready.");
                }
            });
            BuildCredits(overlay.transform);
            LayoutScreen();
        }

        void BuildCredits(Transform overlay)
        {
            var cream = new Color32(255, 231, 171, 255);
            var ink = new Color32(28, 15, 50, 255);
            creditsButton = CreditsControl(safeHud, "Credits", new Vector2(1, 0),
                new Vector2(-72, 26), new Vector2(120, 50), cream, ink);
            creditsButton.onClick.AddListener(() => SetCreditsVisible(true));

            creditsScreen = new GameObject("Credits screen", typeof(RectTransform), typeof(Image));
            var screen = creditsScreen.GetComponent<RectTransform>();
            screen.SetParent(overlay, false);
            screen.anchorMin = Vector2.zero;
            screen.anchorMax = Vector2.one;
            screen.offsetMin = screen.offsetMax = Vector2.zero;
            creditsScreen.GetComponent<Image>().color = ink;

            safeCredits = new GameObject("Credits safe area", typeof(RectTransform)).GetComponent<RectTransform>();
            safeCredits.SetParent(screen, false);
            Label("Credits", 54, cream, .5f, 148, 72, safeCredits);
            Label("Max Miller", 35, Color.white, .5f, 58, 48, safeCredits);
            Label("Bill Hua", 35, Color.white, .5f, 9, 48, safeCredits);
            Label("© 2027", 23, cream, .5f, -48, 38, safeCredits);
            creditsBackButton = CreditsControl(safeCredits, "Back", new Vector2(.5f, .5f),
                new Vector2(0, -133), new Vector2(204, 60), cream, ink);
            creditsBackButton.onClick.AddListener(() => SetCreditsVisible(false));
            creditsScreen.SetActive(false);
        }

        Button CreditsControl(RectTransform parent, string title, Vector2 anchor, Vector2 position,
            Vector2 size, Color fill, Color ink)
        {
            var control = new GameObject(title + " button", typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = control.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = control.GetComponent<Image>();
            image.color = fill;
            var button = control.GetComponent<Button>();
            button.targetGraphic = image;
            var label = Label(title, 22, ink, .5f, 0, size.y, rect);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
            return button;
        }

        void SetCreditsVisible(bool visible)
        {
            CancelGesture();
            safeHud.gameObject.SetActive(!visible);
            creditsScreen.SetActive(visible);
            (visible ? creditsBackButton : creditsButton).Select();
        }

        void LayoutScreen()
        {
            Rect next = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0 || next.width <= 0 || next.height <= 0)
                return;
            screenWidth = Screen.width;
            screenHeight = Screen.height;
            safeArea = next;
            CancelGesture();
            safeCredits.anchorMin = safeHud.anchorMin = new Vector2(safeArea.xMin / Screen.width, safeArea.yMin / Screen.height);
            safeCredits.anchorMax = safeHud.anchorMax = new Vector2(safeArea.xMax / Screen.width, safeArea.yMax / Screen.height);
            safeCredits.offsetMin = safeCredits.offsetMax = safeHud.offsetMin = safeHud.offsetMax = Vector2.zero;

            // The canvas scales against screen height. Reserve the same header and footer
            // in pixels before fitting the whole board backing into the remaining space.
            float hudScale = screenHeight / HudHeight;
            float innerWidth = Mathf.Max(1f, safeArea.width - 2f * SideSpace * hudScale);
            float boardBottom = safeArea.yMin + FooterSpace * hudScale;
            float boardTop = safeArea.yMax - HeaderSpace * hudScale;
            float innerHeight = Mathf.Max(1f, boardTop - boardBottom);
            float cellPixels = Mathf.Min(innerWidth / (Board.Width + .38f), innerHeight / (Board.Height + .38f));
            view.orthographicSize = screenHeight / (2f * cellPixels);
            view.transform.position = new Vector3(
                (screenWidth - safeArea.xMin - safeArea.xMax) / (2f * cellPixels),
                (screenHeight - boardBottom - boardTop) / (2f * cellPixels),
                view.transform.position.z);
            swipeThreshold = Mathf.Max(8f, cellPixels * .25f);
        }

        Text Label(string value, int fontSize, Color color, float anchor, float offset, float height,
            Transform parent = null)
        {
            var label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.transform.SetParent(parent ?? safeHud, false);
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
            progress.text = $"{score} / {ScoreGoal}      {moves} MOVES";
            status.text = message;
            action.interactable = !busy && (Done || charge == BoomGoal);
            actionText.text = Done && !busy ? "PLAY AGAIN" : armed ? "CANCEL BOOM" : $"BOOM   {charge} / {BoomGoal}";
        }

        void OnDestroy()
        {
            foreach (Material material in materials)
                Destroy(material);
        }
    }
}
