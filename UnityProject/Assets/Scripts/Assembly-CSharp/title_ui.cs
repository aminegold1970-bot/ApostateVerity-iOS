using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class title_ui : MonoBehaviour
{
	public GameObject default_title_focus_button;

	public GameObject button_quit;

	public control_ui control_ui;

	public GameObject button_load;

	public GameObject button_newgame;

	public GameObject title_menu_bar;

	public string load_game_scene_name = "title";

	public string new_game_scene_name = "title";

	public GameObject setting_bar;

	private void Start()
	{
		ui_show_title_menu();
		audio_manager.am.play_music("title", playnow: false);
		setting_bar.GetComponent<settings_ui>().get_setting_data_ready();
		load_player_data();
		if (Application.platform == RuntimePlatform.WebGLPlayer || Application.isMobilePlatform)
		{
			button_quit.SetActive(value: false);
		}
		control_ui.LoadBindings();
	}

	public void load_player_data()
	{
		button_load.SetActive(value: false);
		default_title_focus_button = button_newgame;
		EventSystem.current.SetSelectedGameObject(default_title_focus_button);
		string text = "";
		text = game_manager.gm.LoadData("player_save_00");
		if (text != "")
		{
			game_manager.gm.read_player_data(text);
			if (game_manager.gm.game_data.last_save_scene != "" && game_manager.gm.game_data.last_save_scene != null)
			{
				button_load.SetActive(value: true);
				default_title_focus_button = button_load;
				EventSystem.current.SetSelectedGameObject(default_title_focus_button);
			}
		}
	}

	public void ui_show_title_menu()
	{
		EventSystem.current.SetSelectedGameObject(default_title_focus_button);
		title_menu_bar.SetActive(value: true);
	}

	public void ui_hide_title_menu()
	{
		title_menu_bar.SetActive(value: false);
	}

	public void ui_load_game()
	{
		ui_hide_title_menu();
		load_game_scene_name = game_manager.gm.game_data.last_save_scene;
		game_manager.gm.resporn_player();
		loading.scene_name = load_game_scene_name;
		Invoke("loadgame", 0.9f);
		audio_manager.am.play_audio_ui("startgame");
	}

	public void ui_new_game()
	{
		ui_hide_title_menu();
		game_manager.gm.reset_player_data();
		loading.scene_name = new_game_scene_name;
		Invoke("loadgame", 0.9f);
		audio_manager.am.play_audio_ui("startgame");
	}

	public void loadgame()
	{
		SceneManager.LoadScene("loading");
	}

	public void ui_settings()
	{
		setting_bar.SetActive(value: true);
		ui_hide_title_menu();
	}

	public void ui_language()
	{
		audio_manager.am.play_audio_ui("click");
		if (Application.platform != RuntimePlatform.WebGLPlayer)
		{
			LocalizationManager.Instance.SwitchCurrentLocalizationData();
			int num = 0;
			num = LocalizationManager.Instance.languageIndex;
			settings_ui.setting_data_set.language = num;
			setting_bar.GetComponent<settings_ui>().save_setting_data();
		}
	}

	public void ui_cien()
	{
		Application.OpenURL("https://ci-en.dlsite.com/creator/29923");
	}

	public void ui_patreon()
	{
		Application.OpenURL("https://www.patreon.com/cw/KitDaGames");
	}

	public void ui_quit()
	{
		if (Application.isMobilePlatform)
		{
			return;
		}
		Application.Quit();
		audio_manager.am.play_audio_ui("back");
	}
}
