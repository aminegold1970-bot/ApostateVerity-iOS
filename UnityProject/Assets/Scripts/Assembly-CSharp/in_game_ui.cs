using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class in_game_ui : MonoBehaviour
{
	public static in_game_ui igu;

	public control_ui control_ui;

	public GameObject selected_obj;

	public Image black_screen_mask;

	public int fade_state;

	public GameObject player_state_bar;

	public RectTransform player_hp_bar_backui;

	public Transform player_hp_bar;

	public Transform player_hp_red_bar;

	public Image player_heal_bar;

	public GameObject infobar_pickup;

	public GameObject infobar_save;

	public GameObject infobar_talk;

	public GameObject infobar_enter;

	public GameObject savebar_focus_button;

	public GameObject savebar;

	public GameObject pause_bar;

	public GameObject pause_bar_focus_button;

	public GameObject pause_menu;

	public Volume in_game_volume;

	public GameObject setting_bar;

	public GameObject control_bar;

	public GameObject talk_bar;

	public talk_con talk_con;

	public RectTransform boss_hp_white;

	public RectTransform boss_hp_red;

	public UGuiTweener boss_hp_bar_tweener;

	public Text text_boss_name;

	public LocalizedTextComponent boss_name_ltc;

	public GameObject gameover_bar;

	public UGuiTweener gameover_tween;

	public GameObject skip_bar;

	public UGuiTweener ugt_skip;

	public GameObject skip_button;

	public GameObject item_info_bar;

	public GameObject item_potion_info;

	public GameObject item_hpfrag_info;

	public GameObject item_bottlefrag_info;

	public GameObject item_damage_info;

	public GameObject item_heal_info;

	public GameObject item_coin_info;

	public GameObject item_arrow_info;

	public GameObject tutorial_bar;

	public GameObject[] tutorial_bar_all;

	private void Awake()
	{
		igu = this;
	}

	private void Start()
	{
		hide_info_bar();
		hide_save_bar();
		hide_talk_bar();
		if ((bool)black_screen_mask)
		{
			black_screen_mask.color = new Color(0f, 0f, 0f, 1f);
		}
		fade_state = 1;
		Invoke("hide_screen_mask", 0.2f);
		game_manager.gm.in_pause = false;
		game_manager.gm.in_pray = false;
		game_manager.gm.in_loading = false;
		game_manager.gm.in_event = false;
		game_manager.gm.in_talk = false;
		pause_bar.SetActive(value: false);
		setting_bar.GetComponent<settings_ui>().get_setting_data_ready();
		setting_bar.SetActive(value: false);
		gameover_bar.SetActive(value: false);
		Time.timeScale = 1f;
		if (in_game_volume.profile.TryGet<DepthOfField>(out var component) && (bool)component)
		{
			component.active = false;
		}
		player_hp_red_bar.localScale = player_hp_bar.localScale;
		boss_hp_red.localScale = boss_hp_white.localScale;
		control_ui.LoadBindings();
		if (Application.isMobilePlatform && tutorial_bar != null)
		{
			tutorial_bar.SetActive(value: false);
		}
	}

	private void Update()
	{
		selected_obj = EventSystem.current.currentSelectedGameObject;
		if ((bool)black_screen_mask)
		{
			if (fade_state == 0)
			{
				float a = black_screen_mask.color.a - Time.deltaTime * 1.3f;
				black_screen_mask.color = new Color(0f, 0f, 0f, a);
				if (black_screen_mask.color.a <= 0.01f)
				{
					black_screen_mask.color = new Color(0f, 0f, 0f, 0f);
					fade_state = 1;
				}
			}
			else if (fade_state == 2)
			{
				float a2 = black_screen_mask.color.a + Time.deltaTime * 1.5f;
				black_screen_mask.color = new Color(0f, 0f, 0f, a2);
				if (black_screen_mask.color.a >= 0.99f)
				{
					black_screen_mask.color = new Color(0f, 0f, 0f, 1f);
					fade_state = 1;
				}
			}
		}
		float x = Mathf.MoveTowards(player_hp_red_bar.localScale.x, player_hp_bar.localScale.x, Time.deltaTime * 0.1f);
		player_hp_red_bar.localScale = new Vector3(x, 1f, 1f);
		float x2 = Mathf.MoveTowards(boss_hp_red.localScale.x, boss_hp_white.localScale.x, Time.deltaTime * 0.04f);
		boss_hp_red.localScale = new Vector3(x2, 1f, 1f);
	}

	public void refresh_player_hp(int cur_hp, int max_hp)
	{
		if (cur_hp < 0)
		{
			cur_hp = 0;
		}
		player_hp_bar_backui.sizeDelta = new Vector2((float)max_hp * 2.5f, player_hp_bar_backui.sizeDelta.y);
		player_hp_bar.localScale = new Vector3((float)cur_hp * 1f / (float)max_hp, player_hp_bar.localScale.y, player_hp_bar.localScale.z);
	}

	public void reset_player_hp_bar()
	{
		player_hp_red_bar.localScale = player_hp_bar.localScale;
	}

	public void refesh_heal_bar(float cur_heal, float max_heal)
	{
		player_heal_bar.fillAmount = cur_heal / max_heal;
	}

	public void show_info_bar(int t)
	{
		if (!game_manager.gm.in_loading && !game_manager.gm.in_pray && !game_manager.gm.in_pause)
		{
			hide_info_bar();
			switch (t)
			{
			case 0:
				infobar_pickup.SetActive(value: true);
				break;
			case 1:
				infobar_save.SetActive(value: true);
				break;
			case 2:
				infobar_talk.SetActive(value: true);
				break;
			case 3:
				infobar_enter.SetActive(value: true);
				break;
			}
		}
	}

	public void hide_info_bar()
	{
		infobar_pickup.SetActive(value: false);
		infobar_save.SetActive(value: false);
		infobar_talk.SetActive(value: false);
		infobar_enter.SetActive(value: false);
	}

	public void show_save_bar()
	{
		savebar.SetActive(value: true);
		EventSystem.current.SetSelectedGameObject(savebar_focus_button);
		game_manager.gm.in_pray = true;
		tutorial_bar.SetActive(value: false);
	}

	public void ui_hide_save_bar()
	{
		audio_manager.am.play_audio_ui("click");
		hide_save_bar();
		audio_manager.am.play_audio_ui("back");
		tutorial_bar.SetActive(!Application.isMobilePlatform);
	}

	public void hide_save_bar()
	{
		savebar.SetActive(value: false);
		if ((bool)state_con.player_state)
		{
			state_con.player_state.cha_con.cha_ani.is_pray = false;
		}
		Invoke("end_in_pray", 1.3f);
	}

	public void ui_do_save()
	{
		audio_manager.am.play_audio_ui("click");
		audio_manager.am.play_audio_ui("saveheal");
	}

	private void end_in_pray()
	{
		game_manager.gm.in_pray = false;
	}

	public void pause_game()
	{
		pause_bar.SetActive(value: true);
		tutorial_bar.SetActive(value: false);
		control_bar.SetActive(value: false);
		ui_show_pause_menu();
		game_manager.gm.in_pause = true;
		Time.timeScale = 0f;
		if (in_game_volume.profile.TryGet<DepthOfField>(out var component) && (bool)component)
		{
			component.active = true;
		}
		audio_manager.am.play_audio_ui("pause");
	}

	public void back_to_game()
	{
		if (!control_ui.in_rebinding)
		{
			game_manager.gm.in_pause = false;
			pause_bar.SetActive(value: false);
			setting_bar.SetActive(value: false);
			control_bar.SetActive(value: false);
			tutorial_bar.SetActive(!Application.isMobilePlatform);
			Time.timeScale = 1f;
			if (in_game_volume.profile.TryGet<DepthOfField>(out var component) && (bool)component)
			{
				component.active = false;
			}
			audio_manager.am.play_audio_ui("back");
		}
	}

	public void ui_show_setting_bar()
	{
		setting_bar.SetActive(value: true);
		pause_menu.SetActive(value: false);
		audio_manager.am.play_audio_ui("click");
	}

	public void ui_show_pause_menu()
	{
		pause_menu.SetActive(value: true);
		setting_bar.SetActive(value: false);
		EventSystem.current.SetSelectedGameObject(pause_bar_focus_button);
	}

	public void ui_load()
	{
		back_to_game();
		audio_manager.am.play_audio_ui("click");
		string last_save_scene = game_manager.gm.game_data.last_save_scene;
		game_manager.gm.resporn_player();
		loading.scene_name = last_save_scene;
		SceneManager.LoadScene("loading");
	}

	public void ui_difficulty()
	{
		audio_manager.am.play_audio_ui("click");
	}

	public void ui_back_to_title()
	{
		back_to_game();
		audio_manager.am.play_audio_ui("click");
		loading.scene_name = "title";
		SceneManager.LoadScene("loading");
	}

	public void hide_player_state_ui()
	{
		player_state_bar.SetActive(value: false);
		hide_info_bar();
	}

	public void show_player_state_ui()
	{
		player_state_bar.SetActive(value: true);
	}

	public void show_talk_bar()
	{
		talk_bar.SetActive(value: true);
	}

	public void hide_talk_bar()
	{
		talk_bar.SetActive(value: false);
	}

	public void submit_talk()
	{
		talk_con.talk_submit();
	}

	public void update_boss_name(string nm)
	{
		boss_name_ltc.localizedCode = nm;
		text_boss_name.text = LocalizationManager.Instance.GetStringFromCode(nm);
	}

	public void show_boss_hp_bar()
	{
		boss_hp_bar_tweener.PlayMove(0.8f);
	}

	public void hide_boss_hp_bar()
	{
		boss_hp_bar_tweener.PlayMove(1.5f, reverse: true);
	}

	public void refresh_boss_hp(float hp, float max_hp)
	{
		if (hp < 0f)
		{
			hp = 0f;
		}
		boss_hp_white.localScale = new Vector3(hp * 1f / max_hp, 1f, 1f);
	}

	public void show_game_over()
	{
		hide_player_state_ui();
		tutorial_bar.SetActive(value: false);
		boss_hp_bar_tweener.gameObject.SetActive(value: false);
		hide_info_bar();
		hide_save_bar();
		hide_talk_bar();
		hide_item_info();
		Time.timeScale = 1f;
		game_manager.gm.in_event = true;
		Invoke("fadein_game_over_logo", 1.5f);
		if (game_manager.gm.show_gameover_event)
		{
			Invoke("load_gameover_event", 4.7f);
			Invoke("show_screen_mask", 3f);
		}
		else
		{
			Invoke("reload_last_checkpoint", 5f);
		}
	}

	public void fadein_game_over_logo()
	{
		gameover_bar.SetActive(value: true);
		gameover_tween.PlayAlpha(1.5f);
	}

	public void show_screen_mask()
	{
		fade_state = 2;
	}

	public void hide_screen_mask()
	{
		fade_state = 0;
	}

	public void load_gameover_event()
	{
		if ((bool)scene_con.sc.gameover_ani)
		{
			scene_con.sc.show_gameover_ani();
			gameover_bar.SetActive(value: false);
			return;
		}
		game_manager.gm.in_event = false;
		string text = game_manager.gm.game_data.last_save_scene;
		if (text == "" || text == null)
		{
			text = "demo_00";
		}
		string last_attack_monster_id = game_manager.gm.last_attack_monster_id;
		if (last_attack_monster_id != null && last_attack_monster_id != "")
		{
			text = "demo_gameover_event";
		}
		loading.scene_name = text;
		SceneManager.LoadScene("loading");
	}

	public void show_gameover_skip_button()
	{
		skip_bar.SetActive(value: true);
		ugt_skip.reset_all();
		ugt_skip.PlayAll(0.1f);
		EventSystem.current.SetSelectedGameObject(skip_button);
	}

	public void hide_gameover_skip_button()
	{
		ugt_skip.reset_all();
		skip_bar.SetActive(value: false);
	}

	public void ui_skip_gameover_ani()
	{
		if ((bool)scene_con.sc.gameover_ani)
		{
			scene_con.sc.show_gameover_ani_next();
			hide_gameover_skip_button();
		}
	}

	public void reload_last_checkpoint()
	{
		game_manager.gm.in_event = false;
		string text = game_manager.gm.game_data.last_save_scene;
		game_manager.gm.resporn_player();
		if (text == "" || text == null)
		{
			text = "demo_00";
		}
		loading.scene_name = text;
		SceneManager.LoadScene("loading");
	}

	public void show_item_info(interact_con.item_type it)
	{
		item_info_bar.SetActive(value: true);
		audio_manager.am.play_audio_ui("pickitem");
		item_potion_info.SetActive(value: false);
		item_hpfrag_info.SetActive(value: false);
		item_bottlefrag_info.SetActive(value: false);
		item_damage_info.SetActive(value: false);
		item_heal_info.SetActive(value: false);
		item_coin_info.SetActive(value: false);
		item_arrow_info.SetActive(value: false);
		switch (it)
		{
		case interact_con.item_type.potion:
			item_potion_info.SetActive(value: true);
			break;
		case interact_con.item_type.hp_frag:
			item_hpfrag_info.SetActive(value: true);
			break;
		case interact_con.item_type.bottle_frag:
			item_bottlefrag_info.SetActive(value: true);
			break;
		case interact_con.item_type.damage_frag:
			item_damage_info.SetActive(value: true);
			break;
		case interact_con.item_type.heal:
			item_heal_info.SetActive(value: true);
			break;
		case interact_con.item_type.coin:
			item_coin_info.SetActive(value: true);
			break;
		case interact_con.item_type.arrow:
			item_arrow_info.SetActive(value: true);
			break;
		}
		hide_info_bar();
		game_manager.gm.in_info = true;
		Time.timeScale = 0f;
	}

	public void hide_item_info()
	{
		audio_manager.am.play_audio_ui("gotitem");
		item_info_bar.SetActive(value: false);
		game_manager.gm.in_info = false;
		Time.timeScale = 1f;
	}

	public void show_tutorial(int tuid)
	{
		if (Application.isMobilePlatform)
		{
			return;
		}
		hide_tutorial();
		tutorial_bar_all[tuid].SetActive(value: true);
	}

	public void hide_tutorial()
	{
		GameObject[] array = tutorial_bar_all;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
	}

	public void ui_switchs_language()
	{
		LocalizationManager.Instance.SwitchCurrentLocalizationData();
	}

	public void show_tutorial4()
	{
		if (Application.isMobilePlatform)
		{
			return;
		}
		tutorial_bar_all[7].SetActive(value: true);
		Invoke("turn_off_tutorial4", 2.2f);
	}

	public void turn_off_tutorial4()
	{
		tutorial_bar_all[7].SetActive(value: false);
	}
}
