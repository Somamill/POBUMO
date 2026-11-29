using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Pobumo
{
    public sealed partial class CandyGame
    {
#if UNITY_EDITOR
        const string SaveKey = "POBUMO.preview.progress.1";
#else
        const string SaveKey = "POBUMO.progress.1";
#endif

        static readonly Color Navy = new Color32(22, 46, 117, 255);
        static readonly Color PanelBlue = new Color32(35, 64, 144, 255);
        static readonly Color Sky = new Color32(175, 226, 255, 255);
        static readonly Color Pink = new Color32(255, 171, 221, 255);
        PlayerProgress profile;
        RectTransform menu;
        RawImage burst;
        Sprite rounded;
        Coroutine burstAnimation;

        void LoadProfile()
        {
            profile = JsonUtility.FromJson<PlayerProgress>(PlayerPrefs.GetString(SaveKey, "{}"))
                ?? new PlayerProgress();
            profile.level = System.Math.Max(1, profile.level);
        }

        void SaveProfile()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(profile));
            PlayerPrefs.Save();
        }

        void UpdateTheme()
        {
            view.backgroundColor = profile.PremiumTheme ? new Color32(103, 35, 110, 255)
                : profile.berryTheme ? new Color32(73, 41, 126, 255) : Navy;
        }

        void AddNavigation()
        {
            var navigation = new GameObject("Navigation", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            var rect = navigation.GetComponent<RectTransform>();
            rect.SetParent(safeHud, false);
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.anchoredPosition = new Vector2(0, 43);
            rect.sizeDelta = new Vector2(-32, 62);
            var row = navigation.GetComponent<HorizontalLayoutGroup>();
            row.spacing = 9;
            row.childControlWidth = true;
            row.childControlHeight = true;
            row.childForceExpandWidth = true;
            row.childForceExpandHeight = true;
            MakeButton(rect, "Play", Sky, CloseMenu);
            MakeButton(rect, "Pass", Pink, ShowPass);
            MakeButton(rect, "Shop", Sky, ShowShop);
        }

        void OpenMenu(string title, string copy)
        {
            Deselect();
            CloseMenu();
            var root = new GameObject(title, typeof(RectTransform), typeof(Image));
            menu = root.GetComponent<RectTransform>();
            menu.SetParent(safeHud, false);
            menu.SetAsLastSibling();
            menu.anchorMin = new Vector2(0, .24f);
            menu.anchorMax = new Vector2(1, .87f);
            menu.offsetMin = new Vector2(18, 0);
            menu.offsetMax = new Vector2(-18, 0);
            StylePanel(root.GetComponent<Image>(), PanelBlue);
            var column = root.AddComponent<VerticalLayoutGroup>();
            column.padding = new RectOffset(22, 22, 16, 16);
            column.spacing = 10;
            column.childControlWidth = true;
            column.childControlHeight = true;
            column.childForceExpandHeight = false;
            AddMenuLabel(title, 34, Pink, 52);
            AddMenuLabel(copy, 24, Color.white, 170);
        }

        void AddMenuLabel(string value, int size, Color color, int height)
        {
            Text text = Label(value, size, color, .5f, 0, height);
            text.transform.SetParent(menu, false);
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 18;
            text.resizeTextMaxSize = size;
            var layout = text.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = height;
            layout.minHeight = 48;
        }

        Button MakeButton(RectTransform parent, string value, Color fill, UnityEngine.Events.UnityAction activate)
        {
            var item = new GameObject(value, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            StylePanel(item.GetComponent<Image>(), fill);
            var layout = item.GetComponent<LayoutElement>();
            layout.minHeight = 50;
            layout.preferredHeight = 62;
            Text label = Label(value, 23, Navy, .5f, 0, 50);
            label.transform.SetParent(rect, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
            Button button = item.GetComponent<Button>();
            button.onClick.AddListener(activate);
            return button;
        }

        void StylePanel(Image panel, Color fill)
        {
            if (rounded == null)
            {
                const int size = 48;
                const int radius = 20;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(0, radius - Mathf.Min(x, size - 1 - x));
                    float dy = Mathf.Max(0, radius - Mathf.Min(y, size - 1 - y));
                    byte alpha = (byte)(255 * Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy)));
                    pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                }
                texture.SetPixels32(pixels);
                texture.Apply(false, true);
                rounded = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f),
                    100, 0, SpriteMeshType.FullRect, Vector4.one * radius);
            }
            panel.sprite = rounded;
            panel.type = Image.Type.Sliced;
            panel.color = fill;
        }

        void CloseMenu()
        {
            if (menu == null)
                return;
            menu.gameObject.SetActive(false);
            Destroy(menu.gameObject);
            menu = null;
        }

        void ShowPass()
        {
            string premium = profile.PremiumTheme ? "Jelly Sky theme active"
                : profile.premiumPass ? "Jelly Sky theme unlocks at Tier 2"
                : "Jelly Sky theme is on the optional premium track";
            OpenMenu("Candy Pass", $"Tier {profile.Tier}  •  {profile.PassSteps} / 3 wins\n\nFree track: 80 coins each tier\n{premium}\nNo expiry");
            MakeButton(menu, "Back to play", Sky, CloseMenu);
        }

        void ShowShop()
        {
            OpenMenu("Candy Shop", $"{profile.coins} coins  •  {profile.gems} gems\n\nEarn coins by clearing levels.\nThemes change your board colors.\nGems are reserved for a future store.");
            MakeButton(menu, profile.berryTheme ? "Berry Blue active" : "Berry Blue  •  120 coins", Pink, () =>
            {
                if (profile.UnlockBerryTheme())
                {
                    SaveProfile();
                    UpdateTheme();
                    ShowShop();
                }
            }).interactable = !profile.berryTheme && profile.coins >= PlayerProgress.ThemePrice;
#if UNITY_EDITOR
            MakeButton(menu, "Purchase preview for grown-ups", Sky, ShowAdultGate);
#endif
            MakeButton(menu, "Back to play", Sky, CloseMenu);
        }

#if UNITY_EDITOR
        void ShowAdultGate()
        {
            int gateCode = Random.Range(100, 1000);
            OpenMenu("Grown-up preview", $"Editor only. Type the digits in reverse order.\n\n{gateCode}");
            var field = new GameObject("Answer", typeof(RectTransform), typeof(Image),
                typeof(LayoutElement), typeof(InputField));
            var rect = field.GetComponent<RectTransform>();
            rect.SetParent(menu, false);
            field.GetComponent<LayoutElement>().preferredHeight = 55;
            Text digits = Label("", 26, Navy, .5f, 0, 55);
            digits.transform.SetParent(rect, false);
            digits.rectTransform.anchorMin = Vector2.zero;
            digits.rectTransform.anchorMax = Vector2.one;
            digits.rectTransform.offsetMin = digits.rectTransform.offsetMax = Vector2.zero;
            var input = field.GetComponent<InputField>();
            input.targetGraphic = field.GetComponent<Image>();
            StylePanel(field.GetComponent<Image>(), Color.white);
            input.textComponent = digits;
            input.contentType = InputField.ContentType.IntegerNumber;
            input.characterLimit = 3;
            MakeButton(menu, "Continue", Pink, () =>
            {
                string expected = $"{gateCode % 10}{gateCode / 10 % 10}{gateCode / 100}";
                if (input.text == expected)
                    ShowPurchasePreview();
                else
                    ShowAdultGate();
            });
            MakeButton(menu, "Back", Sky, ShowShop);
        }

        void ShowPurchasePreview()
        {
            OpenMenu("Purchase preview", $"{profile.gems} test gems\n\nEditor only. No real-money charges.\nThe premium track unlocks a theme.");
            MakeButton(menu, "Add 100 test gems", Pink, () =>
            {
                profile.gems = System.Math.Min(profile.gems, int.MaxValue - 100) + 100;
                SaveProfile();
                ShowPurchasePreview();
            });
            MakeButton(menu, profile.premiumPass ? "Premium track unlocked" : "Premium track  •  100 gems", Sky, () =>
            {
                if (profile.UnlockPremium())
                {
                    SaveProfile();
                    UpdateTheme();
                    ShowPurchasePreview();
                }
            }).interactable = !profile.premiumPass && profile.gems >= PlayerProgress.PremiumPrice;
            MakeButton(menu, "Back", Sky, ShowShop);
        }
#endif

        void BuildBurst()
        {
            Texture2D atlas = Resources.Load<Texture2D>("CandyBurst");
            if (atlas == null)
                return;
            burst = new GameObject("Blender candy burst", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            burst.transform.SetParent(safeHud, false);
            burst.rectTransform.sizeDelta = new Vector2(196, 196);
            burst.raycastTarget = false;
            burst.texture = atlas;
            burst.enabled = false;
        }

        void PlayBurst(int cell = -1)
        {
            if (burst == null)
                return;
            if (burstAnimation != null)
                StopCoroutine(burstAnimation);
            if (cell < 0)
                burst.rectTransform.anchoredPosition = Vector2.zero;
            else
            {
                Vector3 screen = view.WorldToScreenPoint(Position(cell));
                RectTransformUtility.ScreenPointToLocalPointInRectangle(safeHud, screen, null, out Vector2 local);
                burst.rectTransform.anchoredPosition = local - safeHud.rect.center;
            }
            burstAnimation = StartCoroutine(AnimateBurst());
        }

        IEnumerator AnimateBurst()
        {
            burst.enabled = true;
            for (float elapsed = 0; elapsed < .5f; elapsed += Time.unscaledDeltaTime)
            {
                int frame = Mathf.Min(11, (int)(elapsed * 24));
                burst.uvRect = new Rect(frame % 4 / 4f, (2 - frame / 4) / 3f, .25f, 1f / 3f);
                yield return null;
            }
            burst.enabled = false;
            burstAnimation = null;
        }
    }
}
