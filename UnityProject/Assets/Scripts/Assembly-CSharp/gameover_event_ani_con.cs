using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class gameover_event_ani_con : MonoBehaviour
{
	public GameObject screen_mask;

	public GameObject button_skip;

	public GameObject button_skip_bar;

	public GameObject event_ani_zombiemale;

	public GameObject event_ani_zombiedog;

	public GameObject event_ani_goblin;

	public GameObject event_ani_biggoblin;

	public bool skiped;

	public UGuiTweener mask_tween;

	private void Start()
	{
		audio_manager.am.is_fading_out = true;
		audio_manager.am.cached_music = null;
		button_skip_bar.SetActive(value: false);
		if ((bool)screen_mask)
		{
			screen_mask.SetActive(value: true);
		}
		event_ani_goblin.SetActive(value: false);
		event_ani_biggoblin.SetActive(value: false);
		event_ani_zombiedog.SetActive(value: false);
		event_ani_zombiemale.SetActive(value: false);
		switch (game_manager.gm.last_attack_monster_id)
		{
		case "goblin":
			event_ani_goblin.SetActive(value: true);
			break;
		case "zombiedog":
			event_ani_zombiedog.SetActive(value: true);
			break;
		case "biggoblin":
			event_ani_biggoblin.SetActive(value: true);
			break;
		case "zombiemale":
			event_ani_zombiemale.SetActive(value: true);
			break;
		}
		Invoke("show_skip_button", 1.8f);
	}

	public void show_skip_button()
	{
		button_skip_bar.SetActive(value: true);
		EventSystem.current.SetSelectedGameObject(button_skip);
	}

	public void skip_event_ani()
	{
		if (!skiped)
		{
			button_skip_bar.SetActive(value: false);
			skiped = true;
			mask_tween.PlayAlpha(1f);
			Invoke("reload_last_checkpoint", 1f);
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
}
