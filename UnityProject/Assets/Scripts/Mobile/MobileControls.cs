using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MobileControls : MonoBehaviour
{
	private const float ReferenceHeight = 720f;

	private Canvas canvas;

	private RectTransform safeArea;

	private GameObject gameplayRoot;

	private GameObject nextRoot;

	private Text nextLabel;

	private MobileJoystick joystick;

	private int lastScreenWidth;

	private int lastScreenHeight;

	private Font uiFont;

	private static Sprite circleSprite;

	private static Sprite ringSprite;

	private void Awake()
	{
		uiFont = LoadFont();
		BuildHud();
		SceneManager.sceneLoaded += OnSceneLoaded;
		UpdateSafeArea(force: true);
	}

	private void OnDestroy()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (!hasFocus)
		{
			MobileInput.ResetHeld();
		}
	}

	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			MobileInput.ResetHeld();
		}
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		MobileInput.ResetAll();
		UpdateSafeArea(force: true);
	}

	private void Update()
	{
		UpdateSafeArea(force: false);

		bool showGameplay = false;
		bool showNext = false;

		if (game_manager.gm != null && in_game_ui.igu != null)
		{
			string sceneName = SceneManager.GetActiveScene().name;
			if (sceneName != "title" && sceneName != "loading")
			{
				game_manager gm = game_manager.gm;
				bool blocked = gm.in_pause || gm.in_pray || gm.in_event || gm.in_loading;
				if (!blocked)
				{
					if (gm.in_talk || gm.in_info)
					{
						showNext = true;
					}
					else
					{
						showGameplay = true;
					}
				}
			}
		}

		MobileInput.Active = showGameplay;

		if (gameplayRoot.activeSelf != showGameplay)
		{
			gameplayRoot.SetActive(showGameplay);
		}
		if (nextRoot.activeSelf != showNext)
		{
			nextRoot.SetActive(showNext);
		}
		if (!showGameplay && !showNext)
		{
			MobileInput.ResetHeld();
		}
		else if (showNext)
		{
			MobileInput.ResetHeld();
		}
	}

	private void UpdateSafeArea(bool force)
	{
		int width = Screen.width;
		int height = Screen.height;
		if (!force && width == lastScreenWidth && height == lastScreenHeight)
		{
			return;
		}
		if (width <= 0 || height <= 0)
		{
			return;
		}
		lastScreenWidth = width;
		lastScreenHeight = height;

		Rect safe = Screen.safeArea;
		Vector2 anchorMin = new Vector2(safe.xMin / width, safe.yMin / height);
		Vector2 anchorMax = new Vector2(safe.xMax / width, safe.yMax / height);
		if (anchorMax.x - anchorMin.x < 0.1f || anchorMax.y - anchorMin.y < 0.1f)
		{
			anchorMin = Vector2.zero;
			anchorMax = Vector2.one;
		}
		safeArea.anchorMin = anchorMin;
		safeArea.anchorMax = anchorMax;
		safeArea.offsetMin = Vector2.zero;
		safeArea.offsetMax = Vector2.zero;
	}

	private void BuildHud()
	{
		GameObject canvasObject = new GameObject("MobileControlsCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
		canvasObject.transform.SetParent(base.transform, false);
		canvas = canvasObject.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 200;
		CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(800f, ReferenceHeight);
		scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
		scaler.matchWidthOrHeight = 1f;

		safeArea = NewRect("SafeArea", canvasObject.transform);
		safeArea.anchorMin = Vector2.zero;
		safeArea.anchorMax = Vector2.one;
		safeArea.offsetMin = Vector2.zero;
		safeArea.offsetMax = Vector2.zero;

		gameplayRoot = NewRect("Gameplay", safeArea).gameObject;
		Stretch(gameplayRoot.GetComponent<RectTransform>());
		nextRoot = NewRect("Dialogue", safeArea).gameObject;
		Stretch(nextRoot.GetComponent<RectTransform>());

		BuildJoystick();
		BuildGameplayButtons();
		BuildNextButton();

		gameplayRoot.SetActive(false);
		nextRoot.SetActive(false);
	}

	private void BuildJoystick()
	{
		RectTransform area = NewRect("Joystick", gameplayRoot.transform);
		SetAnchored(area, new Vector2(0f, 0f), new Vector2(150f, 150f), new Vector2(220f, 220f));
		Image background = area.gameObject.AddComponent<Image>();
		background.sprite = GetCircleSprite();
		background.color = new Color(0.08f, 0.09f, 0.12f, 0.36f);
		background.raycastTarget = true;
		background.alphaHitTestMinimumThreshold = 0.15f;

		RectTransform ring = NewRect("Ring", area);
		Stretch(ring);
		Image ringImage = ring.gameObject.AddComponent<Image>();
		ringImage.sprite = GetRingSprite();
		ringImage.color = new Color(1f, 1f, 1f, 0.22f);
		ringImage.raycastTarget = false;

		RectTransform knob = NewRect("Knob", area);
		SetAnchored(knob, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96f, 96f));
		Image knobImage = knob.gameObject.AddComponent<Image>();
		knobImage.sprite = GetCircleSprite();
		knobImage.color = new Color(0.92f, 0.94f, 0.98f, 0.62f);
		knobImage.raycastTarget = false;

		joystick = area.gameObject.AddComponent<MobileJoystick>();
		joystick.Configure(area, knob, 74f);
	}

	private void BuildGameplayButtons()
	{
		Color attackColor = new Color(0.95f, 0.48f, 0.16f, 0.78f);
		Color jumpColor = new Color(0.20f, 0.60f, 0.95f, 0.72f);
		Color dodgeColor = new Color(0.54f, 0.35f, 0.92f, 0.72f);
		Color defendColor = new Color(0.28f, 0.52f, 0.74f, 0.70f);
		Color healColor = new Color(0.20f, 0.78f, 0.42f, 0.70f);
		Color interactColor = new Color(0.95f, 0.78f, 0.22f, 0.76f);
		Color menuColor = new Color(0.12f, 0.13f, 0.16f, 0.58f);

		CreateButton(gameplayRoot.transform, "Attack", MobileAction.Melee, new Vector2(1f, 0f), new Vector2(-132f, 150f), 154f, "ATK", attackColor, 30);
		CreateButton(gameplayRoot.transform, "Jump", MobileAction.Jump, new Vector2(1f, 0f), new Vector2(-286f, 214f), 112f, "JUMP", jumpColor, 22);
		CreateButton(gameplayRoot.transform, "Dodge", MobileAction.Dodge, new Vector2(1f, 0f), new Vector2(-292f, 76f), 112f, "DODGE", dodgeColor, 20);
		CreateButton(gameplayRoot.transform, "Defend", MobileAction.Defend, new Vector2(1f, 0f), new Vector2(-430f, 132f), 104f, "DEF", defendColor, 23);
		CreateButton(gameplayRoot.transform, "Heal", MobileAction.Heal, new Vector2(1f, 0f), new Vector2(-430f, 294f), 104f, "HEAL", healColor, 21);
		CreateButton(gameplayRoot.transform, "Interact", MobileAction.Interact, new Vector2(1f, 0f), new Vector2(-170f, 324f), 112f, "USE", interactColor, 23);
		CreateButton(gameplayRoot.transform, "Menu", MobileAction.Menu, new Vector2(1f, 1f), new Vector2(-66f, -62f), 92f, "MENU", menuColor, 18);
	}

	private void BuildNextButton()
	{
		Color nextColor = new Color(0.18f, 0.72f, 0.42f, 0.86f);
		CreateButton(nextRoot.transform, "Next", MobileAction.Submit, new Vector2(1f, 0.5f), new Vector2(-126f, 0f), 150f, "NEXT", nextColor, 28);
	}

	private MobileButton CreateButton(Transform parent, string name, MobileAction action, Vector2 anchor, Vector2 position, float size, string label, Color color, int fontSize)
	{
		RectTransform root = NewRect(name, parent);
		SetAnchored(root, anchor, position, new Vector2(size + 8f, size + 8f));

		Image shadow = root.gameObject.AddComponent<Image>();
		shadow.sprite = GetCircleSprite();
		shadow.color = new Color(0f, 0f, 0f, 0.32f);
		shadow.raycastTarget = false;

		RectTransform hit = NewRect("Hit", root);
		SetAnchored(hit, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(size, size));
		Image image = hit.gameObject.AddComponent<Image>();
		image.sprite = GetCircleSprite();
		image.color = color;
		image.raycastTarget = true;
		image.alphaHitTestMinimumThreshold = 0.15f;

		MobileButton button = hit.gameObject.AddComponent<MobileButton>();
		button.Configure(action, image, color, new Color(color.r, color.g, color.b, Mathf.Min(1f, color.a + 0.16f)));

		RectTransform textRect = NewRect("Label", hit);
		Stretch(textRect);
		Text text = textRect.gameObject.AddComponent<Text>();
		text.font = uiFont;
		text.text = label;
		text.alignment = TextAnchor.MiddleCenter;
		text.fontSize = fontSize;
		text.fontStyle = FontStyle.Bold;
		text.color = Color.white;
		text.raycastTarget = false;
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		Outline outline = textRect.gameObject.AddComponent<Outline>();
		outline.effectColor = new Color(0f, 0f, 0f, 0.72f);
		outline.effectDistance = new Vector2(1.5f, -1.5f);

		return button;
	}

	private static RectTransform NewRect(string name, Transform parent)
	{
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		return go.GetComponent<RectTransform>();
	}

	private static void Stretch(RectTransform rect)
	{
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = Vector2.one;
		rect.offsetMin = Vector2.zero;
		rect.offsetMax = Vector2.zero;
	}

	private static void SetAnchored(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
	{
		rect.anchorMin = anchor;
		rect.anchorMax = anchor;
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = position;
		rect.sizeDelta = size;
	}

	private static Font LoadFont()
	{
		Font font = null;
		try
		{
			font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		}
		catch
		{
		}
		if (font == null)
		{
			try
			{
				font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			}
			catch
			{
			}
		}
		if (font == null)
		{
			font = Font.CreateDynamicFontFromOSFont(new string[3] { "Arial", "Helvetica", "Verdana" }, 24);
		}
		return font;
	}

	private static Sprite GetCircleSprite()
	{
		if (circleSprite != null)
		{
			return circleSprite;
		}
		circleSprite = BuildCircleSprite(128, 0f);
		return circleSprite;
	}

	private static Sprite GetRingSprite()
	{
		if (ringSprite != null)
		{
			return ringSprite;
		}
		ringSprite = BuildCircleSprite(128, 0.82f);
		return ringSprite;
	}

	private static Sprite BuildCircleSprite(int size, float innerRadius)
	{
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
		texture.name = "MobileControlCircle";
		texture.wrapMode = TextureWrapMode.Clamp;
		texture.filterMode = FilterMode.Bilinear;
		float half = size * 0.5f;
		Color32[] pixels = new Color32[size * size];
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float dx = (x + 0.5f - half) / half;
				float dy = (y + 0.5f - half) / half;
				float distance = Mathf.Sqrt(dx * dx + dy * dy);
				float alpha;
				if (innerRadius > 0f)
				{
					alpha = Mathf.Clamp01((1f - distance) * half) * Mathf.Clamp01((distance - innerRadius) * half);
				}
				else
				{
					alpha = Mathf.Clamp01((1f - distance) * half);
				}
				pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
			}
		}
		texture.SetPixels32(pixels);
		texture.Apply(false, false);
		return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
	}
}
