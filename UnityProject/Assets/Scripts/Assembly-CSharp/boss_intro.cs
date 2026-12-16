using UnityEngine;

public class boss_intro : MonoBehaviour
{
	public monster_con boss_monster_con;

	public string boss_name_code;

	public AudioClip boss_music;

	public bool isactived;

	public GameObject cam_limit_left;

	public GameObject cam_limit_right;

	public Camera event_cam;

	public Animator cam_ani;

	public Camera cha_cam;

	public cam_con_2d cc2d;

	public float boss_event_time = 4f;

	public interact_con ic;

	public int cam_state;

	private void Start()
	{
		boss_monster_con.state_con.boss_intro = this;
		boss_monster_con.gameObject.SetActive(value: false);
		event_cam.gameObject.SetActive(value: false);
		cam_limit_left.SetActive(value: false);
		cam_limit_right.SetActive(value: false);
		ic = GetComponent<interact_con>();
	}

	private void LateUpdate()
	{
		if (cam_state == 1 && (bool)cha_cam)
		{
			cha_cam.fieldOfView = Mathf.Lerp(cha_cam.fieldOfView, event_cam.fieldOfView, Time.deltaTime * 5f);
			cha_cam.transform.position = Vector3.Lerp(cha_cam.transform.position, event_cam.transform.position, Time.deltaTime * 5f);
		}
	}

	public void match_event_cam_to_cha_cam()
	{
		if ((bool)cha_cam)
		{
			event_cam.fieldOfView = cha_cam.fieldOfView;
			event_cam.transform.position = cha_cam.transform.position;
		}
	}

	public void call_boss()
	{
		if (!isactived)
		{
			cc2d = Object.FindFirstObjectByType<cam_con_2d>();
			if ((bool)cc2d)
			{
				cha_cam = cc2d.cam;
				cc2d.limit_cam_pos = true;
				cc2d.cam_pos_limit_left = cam_limit_left.transform.position.x;
				cc2d.cam_pos_limit_right = cam_limit_right.transform.position.x;
				cam_limit_left.SetActive(value: true);
				cam_limit_right.SetActive(value: true);
			}
			boss_monster_con.gameObject.SetActive(value: true);
			boss_monster_con.damage_time = Time.time + boss_event_time + 2f;
			game_manager.gm.in_event = true;
			boss_monster_con.monster_ani.ani_do_intro();
			boss_monster_con.monster_ani.ani_set_dir(-1f);
			event_cam.gameObject.SetActive(value: true);
			cam_ani.Play("cam_ani", 0);
			isactived = true;
			cam_state = 1;
			in_game_ui.igu.hide_player_state_ui();
			audio_manager.am.play_music_byclip(boss_music, playnow: false);
			Invoke("enter_battle", boss_event_time);
		}
	}

	public void fade_cam_back()
	{
	}

	public void enter_battle()
	{
		game_manager.gm.in_event = false;
		in_game_ui.igu.show_player_state_ui();
		in_game_ui.igu.show_boss_hp_bar();
		in_game_ui.igu.update_boss_name(boss_name_code);
		event_cam.gameObject.SetActive(value: false);
		cam_state = 0;
	}

	public void end_battle()
	{
		in_game_ui.igu.hide_boss_hp_bar();
		Time.timeScale = 0.1f;
		Invoke("clear_boss", 0.2f);
	}

	public void clear_boss()
	{
		audio_manager.am.is_fading_out = true;
		audio_manager.am.cached_music = null;
		Time.timeScale = 1f;
		ic.on_used();
		game_manager.gm.save_player_data();
		if ((bool)cc2d)
		{
			cc2d.limit_cam_pos = false;
			cc2d.cam_pos_limit_left = 0f;
			cc2d.cam_pos_limit_right = 0f;
			cam_limit_left.SetActive(value: false);
			cam_limit_right.SetActive(value: false);
		}
	}
}
