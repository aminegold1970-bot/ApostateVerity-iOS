using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MobileControls : MonoBehaviour
{
	private const float ReferenceHeight = 720f;

	private const int MedallionTextureSize = 256;

	private Canvas canvas;

	private RectTransform safeArea;

	private GameObject gameplayRoot;

	private GameObject advanceTapRoot;

	private MobileLayoutEditor layoutEditor;

	private GameObject editButtonsPauseMenu;

	private in_game_ui interactPromptOwner;

	private MobileJoystick joystick;

	private int lastScreenWidth;

	private int lastScreenHeight;

	private bool titleStylePending;

	private Font uiFont;

	private Text fpsText;

	private float fpsElapsed;

	private int fpsFrames;

	private static bool showFps;

	private static Sprite discSprite;

	private static Sprite frameSprite;

	private static Sprite softShadowSprite;

	private void Awake()
	{
		uiFont = MobileUiStyle.SerifFont;
		BuildHud();
		SceneManager.sceneLoaded += OnSceneLoaded;
		UpdateSafeArea(force: true);
	}

	private void Start()
	{
		titleStylePending = SceneManager.GetActiveScene().name == "title";
		LoadShowFpsSetting();
	}

	private static void LoadShowFpsSetting()
	{
		try
		{
			string path = Path.Combine(Application.persistentDataPath, "settings.json");
			if (!File.Exists(path))
			{
				return;
			}
			setting_data data = JsonUtility.FromJson<setting_data>(File.ReadAllText(path));
			if (data != null)
			{
				showFps = data.show_fps != 0;
			}
		}
		catch (System.Exception exception)
		{
			Debug.LogWarning("[ApostateVerity] Could not read FPS setting: " + exception.Message);
		}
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
		if (MobileLayoutEditor.Instance != null)
		{
			MobileLayoutEditor.Instance.Cancel();
		}
		editButtonsPauseMenu = null;
		interactPromptOwner = null;
		MobileInput.ResetAll();
		UpdateSafeArea(force: true);
		titleStylePending = scene.name == "title";
	}

	/// <summary>Toggles the optional FPS counter overlay from the Settings menu.</summary>
	public static void SetShowFps(bool enabled)
	{
		showFps = enabled;
	}

	private void Update()
	{
		UpdateSafeArea(force: false);
		UpdateFpsCounter();

		string sceneName = SceneManager.GetActiveScene().name;
		if (titleStylePending && MobileUiStyle.StyleTitleMenu())
		{
			titleStylePending = false;
		}

		if (sceneName != "title" && sceneName != "loading")
		{
			EnsureEditButtonsButton();
			EnsureInteractPrompts();
		}

		bool showGameplay = false;
		bool showNext = false;
		bool editingLayout = MobileLayoutEditor.Editing;
		if (editingLayout)
		{
			showGameplay = true;
		}
		else if (game_manager.gm != null && in_game_ui.igu != null)
		{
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

		MobileInput.Active = showGameplay && !editingLayout;

		if (gameplayRoot.activeSelf != showGameplay)
		{
			gameplayRoot.SetActive(showGameplay);
		}
		if (advanceTapRoot.activeSelf != showNext)
		{
			advanceTapRoot.SetActive(showNext);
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
		BuildAdvanceTapZone();

		BuildFpsCounter();

		RectTransform layoutEditorRect = NewRect("LayoutEditor", safeArea);
		Stretch(layoutEditorRect);
		layoutEditor = layoutEditorRect.gameObject.AddComponent<MobileLayoutEditor>();
		layoutEditor.Initialize(layoutEditorRect, uiFont);

		BuildJoystick();
		BuildGameplayButtons();

		gameplayRoot.SetActive(false);
		advanceTapRoot.SetActive(false);
	}

	private void BuildAdvanceTapZone()
	{
		RectTransform rect = NewRect("TapToAdvance", safeArea);
		Stretch(rect);
		advanceTapRoot = rect.gameObject;
		Image image = rect.gameObject.AddComponent<Image>();
		image.color = new Color(0f, 0f, 0f, 0f);
		image.raycastTarget = true;
		Button button = rect.gameObject.AddComponent<Button>();
		button.transition = Selectable.Transition.None;
		button.targetGraphic = image;
		button.onClick.AddListener(QueueSubmitFromTap);
	}

	private void QueueSubmitFromTap()
	{
		if (MobileLayoutEditor.Editing)
		{
			return;
		}
		game_manager gm = game_manager.gm;
		if (gm == null || gm.in_pause || (!gm.in_talk && !gm.in_info))
		{
			return;
		}
		MobileInput.Queue(MobileAction.Submit);
	}

	private void BuildFpsCounter()
	{
		RectTransform rect = NewRect("FpsCounter", safeArea);
		SetAnchored(rect, new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(180f, 32f));
		fpsText = rect.gameObject.AddComponent<Text>();
		fpsText.font = uiFont;
		fpsText.text = "FPS --";
		fpsText.alignment = TextAnchor.MiddleCenter;
		fpsText.fontSize = 20;
		fpsText.fontStyle = FontStyle.Normal;
		fpsText.color = MobileUiStyle.Bone;
		fpsText.raycastTarget = false;
		fpsText.horizontalOverflow = HorizontalWrapMode.Overflow;
		fpsText.verticalOverflow = VerticalWrapMode.Overflow;
		Outline outline = rect.gameObject.AddComponent<Outline>();
		outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
		outline.effectDistance = new Vector2(1.2f, -1.2f);
		rect.gameObject.SetActive(false);
	}

	private void UpdateFpsCounter()
	{
		if (fpsText == null)
		{
			return;
		}
		bool visible = showFps && !MobileLayoutEditor.Editing;
		if (fpsText.gameObject.activeSelf != visible)
		{
			fpsText.gameObject.SetActive(visible);
		}
		if (!visible)
		{
			fpsElapsed = 0f;
			fpsFrames = 0;
			return;
		}
		float delta = Time.unscaledDeltaTime;
		if (delta <= 0f)
		{
			return;
		}
		fpsElapsed += delta;
		fpsFrames++;
		if (fpsElapsed >= 0.5f)
		{
			int fps = Mathf.RoundToInt(fpsFrames / fpsElapsed);
			fpsText.text = "FPS " + fps;
			fpsElapsed = 0f;
			fpsFrames = 0;
		}
	}

	private void BuildJoystick()
	{
		RectTransform area = NewRect("Joystick", gameplayRoot.transform);
		SetAnchored(area, new Vector2(0f, 0f), new Vector2(150f, 150f), new Vector2(220f, 220f));
		Image background = area.gameObject.AddComponent<Image>();
		background.sprite = GetDiscSprite();
		background.color = MobileUiStyle.JoystickFill;
		background.raycastTarget = true;
		background.alphaHitTestMinimumThreshold = 0.15f;

		RectTransform ring = NewRect("Ring", area);
		Stretch(ring);
		Image ringImage = ring.gameObject.AddComponent<Image>();
		ringImage.sprite = GetFrameSprite();
		ringImage.color = MobileUiStyle.JoystickRim;
		ringImage.raycastTarget = false;

		RectTransform knob = NewRect("Knob", area);
		SetAnchored(knob, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(92f, 92f));
		Image knobImage = knob.gameObject.AddComponent<Image>();
		knobImage.sprite = GetDiscSprite();
		knobImage.color = MobileUiStyle.KnobFill;
		knobImage.raycastTarget = false;

		RectTransform knobRimRect = NewRect("Rim", knob);
		Stretch(knobRimRect);
		Image knobRim = knobRimRect.gameObject.AddComponent<Image>();
		knobRim.sprite = GetFrameSprite();
		knobRim.color = MobileUiStyle.KnobRim;
		knobRim.raycastTarget = false;

		joystick = area.gameObject.AddComponent<MobileJoystick>();
		joystick.Configure(area, knob, 74f);
		RegisterEditable(area.gameObject, "Joystick", "JOYSTICK");
	}

	private void BuildGameplayButtons()
	{
		CreateButton(gameplayRoot.transform, "Attack", MobileAction.Melee, new Vector2(1f, 0f), new Vector2(-228.5f, 215.8f), 138.6f, "ATK", "attack", 0.64f);
		CreateButton(gameplayRoot.transform, "Jump", MobileAction.Jump, new Vector2(1f, 0f), new Vector2(-116.6f, 92.6f), 112f, "JUMP", "jump", 0.78f);
		CreateButton(gameplayRoot.transform, "Dodge", MobileAction.Dodge, new Vector2(1f, 0f), new Vector2(-84.2f, 292.5f), 112f, "DODGE", "dodge", 0.64f);
		CreateButton(gameplayRoot.transform, "Defend", MobileAction.Defend, new Vector2(0f, 0f), new Vector2(170.5f, 368.6f), 104f, "DEF", "defend", 0.68f);
		CreateButton(gameplayRoot.transform, "Heal", MobileAction.Heal, new Vector2(1f, 0f), new Vector2(-298.0f, 386.7f), 93.6f, "HEAL", "heal", 0.72f);
		CreateButton(gameplayRoot.transform, "Menu", MobileAction.Menu, new Vector2(1f, 1f), new Vector2(-66.5f, -61.5f), 92f, "MENU", "menu", 0.60f);
	}

	private MobileButton CreateButton(Transform parent, string name, MobileAction action, Vector2 anchor, Vector2 position, float size, string label, string iconName, float iconScale)
	{
		RectTransform root = NewRect(name, parent);
		SetAnchored(root, anchor, position, new Vector2(size + 14f, size + 14f));

		RectTransform shadowRect = NewRect("Shadow", root);
		SetAnchored(shadowRect, new Vector2(0.5f, 0.5f), new Vector2(0f, -3.5f), new Vector2(size + 10f, size + 10f));
		Image shadow = shadowRect.gameObject.AddComponent<Image>();
		shadow.sprite = GetSoftShadowSprite();
		shadow.color = new Color(0f, 0f, 0f, 0.78f);
		shadow.raycastTarget = false;

		RectTransform hit = NewRect("Hit", root);
		SetAnchored(hit, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
		Image image = hit.gameObject.AddComponent<Image>();
		image.sprite = GetDiscSprite();
		image.color = MobileUiStyle.ButtonFillNormal;
		image.raycastTarget = true;
		image.alphaHitTestMinimumThreshold = 0.15f;

		RectTransform rimRect = NewRect("Rim", hit);
		Stretch(rimRect);
		Image rim = rimRect.gameObject.AddComponent<Image>();
		rim.sprite = GetFrameSprite();
		rim.color = MobileUiStyle.ButtonRimNormal;
		rim.raycastTarget = false;

		Sprite iconSprite = Resources.Load<Sprite>("MobileIcons/" + iconName);
		Graphic glyph;
		if (iconSprite != null)
		{
			RectTransform iconRect = NewRect("Icon", hit);
			SetAnchored(iconRect, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size * iconScale, size * iconScale));
			Image iconImage = iconRect.gameObject.AddComponent<Image>();
			iconImage.sprite = iconSprite;
			iconImage.color = MobileUiStyle.ButtonTextNormal;
			iconImage.preserveAspect = true;
			iconImage.raycastTarget = false;
			glyph = iconImage;
		}
		else
		{
			RectTransform textRect = NewRect("Label", hit);
			Stretch(textRect);
			Text text = textRect.gameObject.AddComponent<Text>();
			text.font = uiFont;
			text.text = label;
			text.alignment = TextAnchor.MiddleCenter;
			text.fontSize = Mathf.Max(18, Mathf.RoundToInt(size * 0.2f));
			text.fontStyle = FontStyle.Normal;
			text.color = MobileUiStyle.ButtonTextNormal;
			text.raycastTarget = false;
			text.horizontalOverflow = HorizontalWrapMode.Overflow;
			text.verticalOverflow = VerticalWrapMode.Overflow;
			Outline outline = textRect.gameObject.AddComponent<Outline>();
			outline.effectColor = new Color(0f, 0f, 0f, 0.88f);
			outline.effectDistance = new Vector2(1.3f, -1.3f);
			glyph = text;
		}

		MobileButton button = hit.gameObject.AddComponent<MobileButton>();
		button.Configure(action, image, MobileUiStyle.ButtonFillNormal, MobileUiStyle.ButtonFillPressed, rim, MobileUiStyle.ButtonRimNormal, MobileUiStyle.ButtonRimPressed, glyph, MobileUiStyle.ButtonTextNormal, MobileUiStyle.ButtonTextPressed);
		RegisterEditable(root.gameObject, name, label);

		return button;
	}

	private void RegisterEditable(GameObject target, string id, string displayName)
	{
		if (layoutEditor == null || target == null)
		{
			return;
		}
		MobileEditableItem item = target.AddComponent<MobileEditableItem>();
		item.id = id;
		item.displayName = displayName;
		layoutEditor.Register(item);
	}

	private void EnsureEditButtonsButton()
	{
		if (in_game_ui.igu == null)
		{
			return;
		}
		GameObject pauseMenu = in_game_ui.igu.pause_menu;
		if (pauseMenu == null || pauseMenu == editButtonsPauseMenu)
		{
			return;
		}
		Transform pauseMenuTransform = pauseMenu.transform;
		Transform titleButton = pauseMenuTransform.Find("button_title");
		if (titleButton == null)
		{
			return;
		}
		if (pauseMenuTransform.Find("button_edit_buttons") == null)
		{
			Transform selectMark = pauseMenuTransform.Find("select_mark");
			GameObject editButton = Object.Instantiate(titleButton.gameObject, pauseMenuTransform);
			editButton.name = "button_edit_buttons";

			RectTransform editRect = editButton.GetComponent<RectTransform>();
			if (editRect != null)
			{
				editRect.anchoredPosition = new Vector2(editRect.anchoredPosition.x, -56.4f);
			}
			RectTransform titleRect = titleButton.GetComponent<RectTransform>();
			if (titleRect != null)
			{
				titleRect.anchoredPosition = new Vector2(titleRect.anchoredPosition.x, -111.2f);
			}

			LocalizedTextComponent localized = editButton.GetComponentInChildren<LocalizedTextComponent>(true);
			if (localized != null)
			{
				localized.enabled = false;
				Object.Destroy(localized);
			}
			Text label = editButton.GetComponentInChildren<Text>(true);
			if (label != null)
			{
				label.text = "Edit Buttons";
			}
			selecthandler handler = editButton.GetComponent<selecthandler>();
			if (handler != null && selectMark != null)
			{
				handler.button_mark = selectMark as RectTransform;
			}
			Button button = editButton.GetComponent<Button>();
			if (button != null)
			{
				button.onClick.RemoveAllListeners();
				int persistentCount = button.onClick.GetPersistentEventCount();
				for (int i = 0; i < persistentCount; i++)
				{
					button.onClick.SetPersistentListenerState(i, UnityEventCallState.Off);
				}
				button.onClick.AddListener(OpenLayoutEditor);
			}
		}
		editButtonsPauseMenu = pauseMenu;
	}

	/// <summary>
	/// Makes the in-world interaction prompts (Save / Pick up / Talk / Enter)
	/// tappable on touch screens. Tapping a prompt queues the Interact action
	/// directly (there is no on-screen USE button).
	/// </summary>
	private void EnsureInteractPrompts()
	{
		in_game_ui ui = in_game_ui.igu;
		if (ui == null || ui == interactPromptOwner)
		{
			return;
		}
		interactPromptOwner = ui;
		HookInteractPrompt(ui.infobar_pickup);
		HookInteractPrompt(ui.infobar_save);
		HookInteractPrompt(ui.infobar_talk);
		HookInteractPrompt(ui.infobar_enter);
	}

	private void HookInteractPrompt(GameObject prompt)
	{
		if (prompt == null)
		{
			return;
		}
		Image image = prompt.GetComponent<Image>();
		if (image == null)
		{
			image = prompt.AddComponent<Image>();
			image.color = new Color(0f, 0f, 0f, 0f);
		}
		image.raycastTarget = true;

		RectTransform promptRect = prompt.GetComponent<RectTransform>();
		RectTransform hitRect = NewRect("TouchHit", prompt.transform);
		hitRect.SetAsFirstSibling();
		hitRect.anchorMin = new Vector2(0.5f, 0.5f);
		hitRect.anchorMax = new Vector2(0.5f, 0.5f);
		hitRect.pivot = new Vector2(0.5f, 0.5f);
		hitRect.anchoredPosition = Vector2.zero;
		Vector2 size = promptRect != null ? promptRect.sizeDelta : new Vector2(170f, 30f);
		hitRect.sizeDelta = new Vector2(Mathf.Max(size.x + 80f, 240f), Mathf.Max(size.y + 50f, 86f));
		Image hitImage = hitRect.gameObject.AddComponent<Image>();
		hitImage.color = new Color(0f, 0f, 0f, 0f);
		hitImage.raycastTarget = true;

		Button button = prompt.GetComponent<Button>();
		if (button == null)
		{
			button = prompt.AddComponent<Button>();
		}
		button.targetGraphic = image;
		button.transition = Selectable.Transition.ColorTint;
		ColorBlock colors = button.colors;
		colors.normalColor = Color.white;
		colors.highlightedColor = Color.white;
		colors.pressedColor = new Color(0.76f, 0.74f, 0.7f, 1f);
		colors.selectedColor = Color.white;
		colors.disabledColor = Color.white;
		colors.colorMultiplier = 1f;
		colors.fadeDuration = 0.06f;
		button.colors = colors;
		Navigation navigation = button.navigation;
		navigation.mode = Navigation.Mode.None;
		button.navigation = navigation;
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(QueueInteractFromPrompt);
	}

	private void QueueInteractFromPrompt()
	{
		if (MobileLayoutEditor.Editing)
		{
			return;
		}
		game_manager gm = game_manager.gm;
		if (gm != null && (gm.in_pause || gm.in_pray || gm.in_event || gm.in_loading || gm.in_talk || gm.in_info))
		{
			return;
		}
		if (!MobileInput.Active)
		{
			return;
		}
		MobileInput.Queue(MobileAction.Interact);
	}

	private void OpenLayoutEditor()
	{
		if (layoutEditor == null)
		{
			return;
		}
		if (in_game_ui.igu != null && in_game_ui.igu.pause_bar != null)
		{
			in_game_ui.igu.pause_bar.SetActive(false);
		}
		layoutEditor.Open("Attack", RestorePauseMenuAfterLayoutEditor);
	}

	private void RestorePauseMenuAfterLayoutEditor()
	{
		if (in_game_ui.igu == null || in_game_ui.igu.pause_bar == null)
		{
			return;
		}
		in_game_ui.igu.pause_bar.SetActive(true);
		in_game_ui.igu.ui_show_pause_menu();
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

	public static Sprite GetDiscSprite()
	{
		if (discSprite != null)
		{
			return discSprite;
		}
		discSprite = BuildDiscSprite(MedallionTextureSize);
		return discSprite;
	}

	public static Sprite GetFrameSprite()
	{
		if (frameSprite != null)
		{
			return frameSprite;
		}
		frameSprite = BuildFrameSprite(MedallionTextureSize);
		return frameSprite;
	}

	private static Sprite GetSoftShadowSprite()
	{
		if (softShadowSprite != null)
		{
			return softShadowSprite;
		}
		softShadowSprite = BuildSoftShadowSprite(96);
		return softShadowSprite;
	}

	private static Sprite BuildDiscSprite(int size)
	{
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
		texture.name = "MobileMedallionFill";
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
				float coverage = Mathf.Clamp01((0.93f - distance) * half);
				float radial = Mathf.Lerp(0.64f, 1f, Mathf.Clamp01(1f - distance / 0.93f));
				float sheen = 0.92f + 0.08f * Mathf.Clamp01(0.5f - dx * 0.22f - dy * 0.28f);
				float grain = 0.93f + 0.07f * Hash01(x, y);
				byte shade = (byte)Mathf.RoundToInt(Mathf.Clamp01(radial * sheen * grain) * 255f);
				byte alpha = (byte)Mathf.RoundToInt(coverage * 255f);
				pixels[y * size + x] = new Color32(shade, shade, shade, alpha);
			}
		}
		texture.SetPixels32(pixels);
		texture.Apply(false, false);
		return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
	}

	private static Sprite BuildFrameSprite(int size)
	{
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
		texture.name = "MobileMedallionFrame";
		texture.wrapMode = TextureWrapMode.Clamp;
		texture.filterMode = FilterMode.Bilinear;
		float half = size * 0.5f;
		Color32[] pixels = new Color32[size * size];
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float alpha = 0f;
				for (int sy = 0; sy < 2; sy++)
				{
					for (int sx = 0; sx < 2; sx++)
					{
						float px = (x + 0.25f + sx * 0.5f - half) / half;
						float py = (y + 0.25f + sy * 0.5f - half) / half;
						alpha += SampleFrame(px, py);
					}
				}
				byte a = (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha * 0.25f) * 255f);
				pixels[y * size + x] = new Color32(255, 255, 255, a);
			}
		}
		texture.SetPixels32(pixels);
		texture.Apply(false, false);
		return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
	}

	private static float SampleFrame(float px, float py)
	{
		float distance = Mathf.Sqrt(px * px + py * py);
		float angle = Mathf.Atan2(py, px);
		float grain = 0.86f + 0.14f * (0.5f + 0.5f * Mathf.Sin(angle * 17f + 0.7f) * Mathf.Sin(angle * 6f + 2.1f));
		float value = Mathf.Clamp01((0.015f - Mathf.Abs(distance - 0.9f)) / 0.008f + 0.5f) * grain;
		float innerRing = Mathf.Clamp01((0.0055f - Mathf.Abs(distance - 0.835f)) / 0.006f + 0.5f) * 0.58f;
		value = Mathf.Max(value, innerRing);
		for (int i = 0; i < 4; i++)
		{
			float cardinal = i * (Mathf.PI * 0.5f);
			float cx = Mathf.Cos(cardinal);
			float cy = Mathf.Sin(cardinal);
			float radial = px * cx + py * cy - 0.9f;
			float tangent = -px * cy + py * cx;
			float starShape = Mathf.Sqrt(Mathf.Abs(radial) / 0.098f) + Mathf.Sqrt(Mathf.Abs(tangent) / 0.052f);
			float star = Mathf.Clamp01((1f - starShape) / 0.09f + 0.5f);
			value = Mathf.Max(value, star);

			float diagonal = Mathf.PI * 0.25f + i * (Mathf.PI * 0.5f);
			float sx = Mathf.Cos(diagonal) * 0.9f;
			float sy = Mathf.Sin(diagonal) * 0.9f;
			float studDistance = Mathf.Sqrt((px - sx) * (px - sx) + (py - sy) * (py - sy));
			float stud = Mathf.Clamp01((0.02f - studDistance) / 0.008f + 0.5f);
			value = Mathf.Max(value, stud);
		}
		return value;
	}

	private static Sprite BuildSoftShadowSprite(int size)
	{
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
		texture.name = "MobileMedallionShadow";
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
				float falloff = Mathf.Clamp01(1f - distance);
				float alpha = Mathf.Pow(falloff, 1.7f);
				byte a = (byte)Mathf.RoundToInt(alpha * 255f);
				pixels[y * size + x] = new Color32(255, 255, 255, a);
			}
		}
		texture.SetPixels32(pixels);
		texture.Apply(false, false);
		return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
	}

	private static float Hash01(int x, int y)
	{
		float value = Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.5453f;
		return value - Mathf.Floor(value);
	}
}
