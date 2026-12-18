using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class settings_ui : MonoBehaviour
{
	public static settings_ui su;

	public GameObject default_select;

	public RectTransform select_mark;

	public Volume game_graphic_volume;

	public Volume cons_volume;

	public VolumeProfile high_profile;

	public VolumeProfile mid_profile;

	public VolumeProfile low_profile;

	public setting_data setting_data_show;

	public static setting_data setting_data_set;

	public bool press_horizontal;

	public float horizontal;

	public GameObject button_gamma;

	public GameObject button_music;

	public GameObject button_soundfx;

	public GameObject button_voice;

	public GameObject back_menu;

	public GameObject back_default_select;

	public Text text_resolution;

	public GameObject fullscreen_mark;

	public GameObject[] graphic_quality_mark;

	public GameObject vsync_mark;

	public Text text_limitfps;

	public Text text_gamma;

	public Text text_music;

	public Text text_soundfx;

	public Text text_voice;

	public GameObject control_bar;

	public GameObject control_default_select;

	private Text text_show_fps;

	private void Start()
	{
		su = this;
		if (EventSystem.current != null && default_select != null)
		{
			EventSystem.current.SetSelectedGameObject(default_select);
		}
		if (select_mark != null && default_select != null)
		{
			select_mark.gameObject.SetActive(value: true);
			select_mark.anchoredPosition = default_select.GetComponent<RectTransform>().anchoredPosition;
		}
		get_setting_data_ready();
		setting_data_show = setting_data_set;
		refresh_setting_bar();
		ApplyMobileLayout();
	}

	public void get_setting_data_ready()
	{
		if (setting_data_set == null)
		{
			setting_data setting_data2 = JsonUtility.FromJson<setting_data>(game_manager.gm.LoadData("settings"));
			if (setting_data2 == null)
			{
				setting_data_set = new setting_data();
				switch (Application.platform)
				{
				case RuntimePlatform.WebGLPlayer:
					setting_data_set.resolution = 3;
					LocalizationManager.Instance.set_language_to_english();
					break;
				case RuntimePlatform.WindowsPlayer:
				case RuntimePlatform.WindowsEditor:
					setting_data_set.resolution = 3;
					break;
				case RuntimePlatform.Android:
					setting_data_set.resolution = 2;
					break;
				case RuntimePlatform.IPhonePlayer:
					setting_data_set.resolution = 2;
					break;
				}
			}
			else
			{
				setting_data_set = setting_data2;
				if (Application.platform == RuntimePlatform.WebGLPlayer)
				{
					return;
				}
				LocalizationManager.Instance.SetLanguagueById(setting_data_set.language);
			}
		}
		use_setting_data();
	}

	public void use_setting_data()
	{
		set_resolution();
		set_fullscreen();
		set_limit_fps();
		set_vsync();
		set_graphic_quality();
		set_gamma_music_sound_voice();
		MobileControls.SetShowFps(setting_data_set.show_fps != 0);
	}

	public void OnEnable()
	{
		if (EventSystem.current != null && default_select != null)
		{
			EventSystem.current.SetSelectedGameObject(default_select);
		}
		if (select_mark != null && default_select != null)
		{
			select_mark.gameObject.SetActive(value: true);
			select_mark.anchoredPosition = default_select.GetComponent<RectTransform>().anchoredPosition;
		}
		refresh_setting_bar();
	}

	private void Update()
	{
		if (Application.isMobilePlatform)
		{
			return;
		}
		horizontal = Input.GetAxis("Horizontal");
		if (Mathf.Abs(horizontal) > 0.5f)
		{
			if (!press_horizontal)
			{
				press_horizontal = true;
				if (horizontal > 0f)
				{
					ui_do_press_horizontal_right();
				}
				else
				{
					ui_do_press_horizontal_left();
				}
			}
		}
		else
		{
			press_horizontal = false;
		}
		if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
		{
			ui_do_press_horizontal_left();
		}
		if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
		{
			ui_do_press_horizontal_right();
		}
	}

	public void ui_do_press_horizontal_right()
	{
		horizontal_value_add(1);
	}

	public void ui_do_press_horizontal_left()
	{
		horizontal_value_add(-1);
	}

	public void horizontal_value_add(int addv)
	{
		if (EventSystem.current == null)
		{
			return;
		}
		if (EventSystem.current.currentSelectedGameObject == button_gamma)
		{
			setting_data_set.gamma += addv * 2;
			setting_data_set.gamma = Mathf.Clamp(setting_data_set.gamma, -10, 10);
		}
		else if (EventSystem.current.currentSelectedGameObject == button_music)
		{
			setting_data_set.music += addv;
			setting_data_set.music = Mathf.Clamp(setting_data_set.music, -10, 0);
		}
		else if (EventSystem.current.currentSelectedGameObject == button_soundfx)
		{
			setting_data_set.sound += addv;
			setting_data_set.sound = Mathf.Clamp(setting_data_set.sound, -10, 0);
		}
		else if (EventSystem.current.currentSelectedGameObject == button_voice)
		{
			setting_data_set.voice += addv;
			setting_data_set.voice = Mathf.Clamp(setting_data_set.voice, -10, 0);
		}
		set_gamma_music_sound_voice();
		refresh_setting_bar();
	}

	public void set_gamma_music_sound_voice()
	{
		if ((bool)cons_volume && cons_volume.profile.TryGet<ColorAdjustments>(out var component))
		{
			component.postExposure.value = (float)setting_data_set.gamma * 0.2f;
		}
		float volume = (float)(setting_data_set.music + 10) * 0.1f;
		audio_manager.am.SetVolume("music_volume", volume);
		float volume2 = (float)(setting_data_set.sound + 10) * 0.1f;
		audio_manager.am.SetVolume("sound_volume", volume2);
		float volume3 = (float)(setting_data_set.voice + 10) * 0.1f;
		audio_manager.am.SetVolume("voice_volume", volume3);
	}

	public void ui_back()
	{
		base.gameObject.SetActive(value: false);
		back_menu.SetActive(value: true);
		EventSystem.current.SetSelectedGameObject(back_default_select);
		audio_manager.am.play_audio_ui("back");
		save_setting_data();
	}

	public void save_setting_data()
	{
		setting_data_set.language = LocalizationManager.Instance.languageIndex;
		string datastring = JsonUtility.ToJson(setting_data_set);
		game_manager.gm.SaveData("settings", datastring);
	}

	public void refresh_setting_bar()
	{
		audio_manager.am.play_audio_ui("click");
		if (setting_data_set.resolution == 0)
		{
			text_resolution.text = "1280 X 720";
		}
		if (setting_data_set.resolution == 1)
		{
			text_resolution.text = "1600 X 900";
		}
		if (setting_data_set.resolution == 2)
		{
			text_resolution.text = "1920 X 1080";
		}
		if (setting_data_set.resolution == 3)
		{
			text_resolution.text = "2560 X 1440";
		}
		if (setting_data_set.resolution == 4)
		{
			text_resolution.text = "3840 X 2160";
		}
		if (setting_data_set.fullscreen == 0)
		{
			fullscreen_mark.SetActive(value: true);
		}
		else
		{
			fullscreen_mark.SetActive(value: false);
		}
		if (setting_data_set.vsync == 0)
		{
			vsync_mark.SetActive(value: true);
		}
		else
		{
			vsync_mark.SetActive(value: false);
		}
		graphic_quality_mark[0].SetActive(value: false);
		graphic_quality_mark[1].SetActive(value: false);
		graphic_quality_mark[2].SetActive(value: false);
		if (setting_data_set.graphic_quality < graphic_quality_mark.Length)
		{
			graphic_quality_mark[setting_data_set.graphic_quality].SetActive(value: true);
		}
		if (setting_data_set.limit_fps == 0)
		{
			text_limitfps.text = "30";
		}
		if (setting_data_set.limit_fps == 1)
		{
			text_limitfps.text = "45";
		}
		if (setting_data_set.limit_fps == 2)
		{
			text_limitfps.text = "60";
		}
		if (setting_data_set.limit_fps == 3)
		{
			text_limitfps.text = "90";
		}
		if (setting_data_set.limit_fps == 4)
		{
			text_limitfps.text = "100";
		}
		if (setting_data_set.limit_fps == 5)
		{
			text_limitfps.text = "120";
		}
		if (setting_data_set.limit_fps == 6)
		{
			text_limitfps.text = "144";
		}
		if (setting_data_set.limit_fps == 7)
		{
			text_limitfps.text = "160";
		}
		if (setting_data_set.limit_fps == 8)
		{
			text_limitfps.text = "200";
		}
		if (setting_data_set.limit_fps == 9)
		{
			text_limitfps.text = "240";
		}
		text_gamma.text = ((float)(setting_data_set.gamma + 10) / 10f).ToString("f1");
		text_music.text = ((float)(setting_data_set.music + 10) / 10f).ToString("f1");
		text_soundfx.text = ((float)(setting_data_set.sound + 10) / 10f).ToString("f1");
		text_voice.text = ((float)(setting_data_set.voice + 10) / 10f).ToString("f1");
		if (text_show_fps != null)
		{
			text_show_fps.text = ((setting_data_set.show_fps != 0) ? "ON" : "OFF");
		}
	}

	public void ui_switch_language()
	{
		audio_manager.am.play_audio_ui("click");
		if (Application.platform != RuntimePlatform.WebGLPlayer)
		{
			LocalizationManager.Instance.SwitchCurrentLocalizationData();
			setting_data_set.language = LocalizationManager.Instance.languageIndex;
		}
	}

	public void ui_resolution()
	{
		setting_data_set.resolution++;
		if (setting_data_set.resolution > 4)
		{
			setting_data_set.resolution = 0;
		}
		set_resolution();
		refresh_setting_bar();
	}

	public void set_resolution()
	{
		if (Application.isMobilePlatform)
		{
			return;
		}
		if (Application.platform != RuntimePlatform.WebGLPlayer)
		{
			if (setting_data_set.resolution == 0)
			{
				Screen.SetResolution(1280, 720, fullscreen: false);
			}
			else if (setting_data_set.resolution == 1)
			{
				Screen.SetResolution(1600, 900, fullscreen: false);
			}
			else if (setting_data_set.resolution == 2)
			{
				Screen.SetResolution(1920, 1080, fullscreen: false);
			}
			else if (setting_data_set.resolution == 3)
			{
				Screen.SetResolution(2560, 1440, fullscreen: false);
			}
			else if (setting_data_set.resolution == 4)
			{
				Screen.SetResolution(3840, 2160, fullscreen: false);
			}
			if (setting_data_set.fullscreen == 0)
			{
				Screen.fullScreen = true;
			}
		}
	}

	public void ui_fullscreen()
	{
		if (setting_data_set.fullscreen == 0)
		{
			setting_data_set.fullscreen = 1;
		}
		else
		{
			setting_data_set.fullscreen = 0;
		}
		set_fullscreen();
		refresh_setting_bar();
	}

	public void set_fullscreen()
	{
		if (Application.isMobilePlatform)
		{
			return;
		}
		if (Application.platform != RuntimePlatform.WebGLPlayer)
		{
			if (setting_data_set.fullscreen == 1)
			{
				Screen.fullScreen = false;
			}
			else
			{
				Screen.fullScreen = true;
			}
		}
	}

	public void ui_graphic_quality()
	{
		setting_data_set.graphic_quality++;
		if (setting_data_set.graphic_quality > 2)
		{
			setting_data_set.graphic_quality = 0;
		}
		set_graphic_quality();
		refresh_setting_bar();
	}

	public void set_graphic_quality()
	{
		if (setting_data_set.graphic_quality == 0)
		{
			game_graphic_volume.profile = high_profile;
			QualitySettings.SetQualityLevel(0);
		}
		if (setting_data_set.graphic_quality == 1)
		{
			game_graphic_volume.profile = mid_profile;
			QualitySettings.SetQualityLevel(1);
		}
		if (setting_data_set.graphic_quality == 2)
		{
			game_graphic_volume.profile = low_profile;
			QualitySettings.SetQualityLevel(2);
		}
	}

	public void ui_vsync()
	{
		setting_data_set.vsync = ((setting_data_set.vsync == 0) ? 1 : 0);
		set_vsync();
		refresh_setting_bar();
	}

	public void ui_show_fps()
	{
		setting_data_set.show_fps = ((setting_data_set.show_fps == 0) ? 1 : 0);
		MobileControls.SetShowFps(setting_data_set.show_fps != 0);
		refresh_setting_bar();
		save_setting_data();
	}

	public void set_vsync()
	{
		if (Application.isMobilePlatform)
		{
			return;
		}
		QualitySettings.vSyncCount = ((setting_data_set.vsync == 0) ? 1 : 0);
	}

	public void ui_limit_fps()
	{
		setting_data_set.limit_fps++;
		if (setting_data_set.limit_fps > 9)
		{
			setting_data_set.limit_fps = 0;
		}
		set_limit_fps();
		refresh_setting_bar();
	}

	public void set_limit_fps()
	{
		if (setting_data_set.limit_fps == 0)
		{
			Application.targetFrameRate = 30;
		}
		if (setting_data_set.limit_fps == 1)
		{
			Application.targetFrameRate = 45;
		}
		if (setting_data_set.limit_fps == 2)
		{
			Application.targetFrameRate = 60;
		}
		if (setting_data_set.limit_fps == 3)
		{
			Application.targetFrameRate = 90;
		}
		if (setting_data_set.limit_fps == 4)
		{
			Application.targetFrameRate = 100;
		}
		if (setting_data_set.limit_fps == 5)
		{
			Application.targetFrameRate = 120;
		}
		if (setting_data_set.limit_fps == 6)
		{
			Application.targetFrameRate = 144;
		}
		if (setting_data_set.limit_fps == 7)
		{
			Application.targetFrameRate = 160;
		}
		if (setting_data_set.limit_fps == 8)
		{
			Application.targetFrameRate = 200;
		}
		if (setting_data_set.limit_fps == 9)
		{
			Application.targetFrameRate = 240;
		}
	}

	public void ui_gamma()
	{
		refresh_setting_bar();
	}

	public void ui_music()
	{
		refresh_setting_bar();
	}

	public void ui_soundfx()
	{
		refresh_setting_bar();
	}

	public void ui_voice()
	{
		refresh_setting_bar();
	}

	public void ui_control_rebind()
	{
		if (Application.isMobilePlatform)
		{
			return;
		}
		base.gameObject.SetActive(value: false);
		audio_manager.am.play_audio_ui("click");
		if (control_bar != null)
		{
			control_bar.SetActive(value: true);
		}
		if (EventSystem.current != null && control_default_select != null)
		{
			EventSystem.current.SetSelectedGameObject(control_default_select);
		}
	}

	private bool mobile_layout_applied;

	public void select_mobile_row(GameObject row)
	{
		if (row == null)
		{
			return;
		}
		if (EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(row);
		}
		if (select_mark != null)
		{
			RectTransform rowRect = row.GetComponent<RectTransform>();
			if (rowRect != null)
			{
				select_mark.anchoredPosition = rowRect.anchoredPosition;
			}
		}
	}

	private void ApplyMobileLayout()
	{
		if (!Application.isMobilePlatform || mobile_layout_applied)
		{
			return;
		}
		Transform menu = FindSettingsMenu();
		if (menu == null)
		{
			Debug.LogWarning("[ApostateVerity] Could not find the settings menu for mobile layout.");
			return;
		}
		HideRow(menu, "button_resolution");
		HideRow(menu, "button_fullscreen");
		HideRow(menu, "button_vsync");
		HideRow(menu, "button_control");
		EnsureShowFpsRow(menu);

		GameObject firstVisible = null;
		int visibleIndex = 0;
		foreach (Transform child in menu)
		{
			if (!child.name.StartsWith("button_") || !child.gameObject.activeSelf)
			{
				continue;
			}
			RectTransform rect = child as RectTransform;
			if (rect != null)
			{
				Vector2 position = rect.anchoredPosition;
				position.y = -23f - 48f * visibleIndex;
				rect.anchoredPosition = position;
			}
			if (firstVisible == null)
			{
				firstVisible = child.gameObject;
			}
			visibleIndex++;
		}
		if (firstVisible != null)
		{
			select_mobile_row(firstVisible);
		}
		SetupValueRow(button_gamma);
		SetupValueRow(button_music);
		SetupValueRow(button_soundfx);
		SetupValueRow(button_voice);
		mobile_layout_applied = true;
	}

	private Transform FindSettingsMenu()
	{
		Transform direct = base.transform.Find("bar/menu");
		if (direct != null)
		{
			return direct;
		}
		Transform[] all = base.transform.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < all.Length; i++)
		{
			if (all[i].name == "menu" && all[i].parent != null && all[i].parent.name == "bar")
			{
				return all[i];
			}
		}
		return null;
	}

	private static void HideRow(Transform menu, string name)
	{
		Transform row = menu.Find(name);
		if (row != null)
		{
			row.gameObject.SetActive(value: false);
		}
	}

	private void EnsureShowFpsRow(Transform menu)
	{
		Transform existing = menu.Find("button_show_fps");
		GameObject row;
		Text label = null;
		if (existing != null)
		{
			row = existing.gameObject;
		}
		else
		{
			Transform template = menu.Find("button_limitfps");
			if (template == null)
			{
				Debug.LogWarning("[ApostateVerity] Could not find a row template for the FPS setting.");
				return;
			}
			row = Object.Instantiate(template.gameObject, menu);
			row.name = "button_show_fps";
			if (row.transform.childCount > 0)
			{
				label = row.transform.GetChild(0).GetComponent<Text>();
			}
			if (label != null)
			{
				label.text = "SHOW FPS";
			}
		}
		if (row.transform.childCount > 1)
		{
			text_show_fps = row.transform.GetChild(1).GetComponentInChildren<Text>(true);
		}
		if (text_show_fps == null)
		{
			Text[] texts = row.GetComponentsInChildren<Text>(true);
			for (int i = 0; i < texts.Length; i++)
			{
				if (texts[i] != label)
				{
					text_show_fps = texts[i];
					break;
				}
			}
		}
		if (text_show_fps != null)
		{
			text_show_fps.text = ((setting_data_set.show_fps != 0) ? "ON" : "OFF");
		}
		Button button = row.GetComponent<Button>();
		if (button != null)
		{
			button.onClick.RemoveAllListeners();
			int persistentCount = button.onClick.GetPersistentEventCount();
			for (int i = 0; i < persistentCount; i++)
			{
				button.onClick.SetPersistentListenerState(i, UnityEventCallState.Off);
			}
			button.onClick.AddListener(ui_show_fps);
		}
	}

	private void SetupValueRow(GameObject row)
	{
		if (row == null)
		{
			return;
		}
		Transform valueBox = null;
		foreach (Transform child in row.transform)
		{
			int imageCount = 0;
			bool hasText = false;
			foreach (Transform sub in child)
			{
				if (sub.GetComponent<Image>() != null)
				{
					imageCount++;
				}
				if (sub.GetComponent<Text>() != null)
				{
					hasText = true;
				}
			}
			if (imageCount >= 2 && hasText)
			{
				valueBox = child;
				break;
			}
		}
		if (valueBox == null)
		{
			Debug.LogWarning("[ApostateVerity] Could not find touch controls for settings row " + row.name + ".");
			return;
		}
		AddAdjuster(valueBox, row, -1, 0f);
		AddAdjuster(valueBox, row, 1, 0.5f);
	}

	private void AddAdjuster(Transform valueBox, GameObject row, int delta, float anchorMinX)
	{
		string zoneName = ((delta < 0) ? "MobileDecrease" : "MobileIncrease");
		Transform existing = valueBox.Find(zoneName);
		GameObject zoneObject;
		if (existing != null)
		{
			zoneObject = existing.gameObject;
		}
		else
		{
			zoneObject = new GameObject(zoneName, typeof(RectTransform), typeof(Image));
			zoneObject.transform.SetParent(valueBox, false);
		}
		RectTransform rect = zoneObject.GetComponent<RectTransform>();
		rect.anchorMin = new Vector2(anchorMinX, 0f);
		rect.anchorMax = new Vector2(anchorMinX + 0.5f, 1f);
		rect.offsetMin = Vector2.zero;
		rect.offsetMax = Vector2.zero;
		Image image = zoneObject.GetComponent<Image>();
		image.color = new Color(1f, 1f, 1f, 0f);
		image.raycastTarget = true;
		image.alphaHitTestMinimumThreshold = 0f;
		MobileSettingsRowButton button = zoneObject.GetComponent<MobileSettingsRowButton>();
		if (button == null)
		{
			button = zoneObject.AddComponent<MobileSettingsRowButton>();
		}
		button.Configure(this, row, delta);
	}
}
