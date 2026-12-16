using UnityEngine;
using UnityEngine.SceneManagement;

public class scene_con : MonoBehaviour
{
	public int default_born_port_id = -1;

	public float scene_cam_fov;

	public AudioClip scene_music;

	public bool disable_music;

	public Transform[] road_port_all;

	public static int road_port_id;

	public bool dont_born_player_infirsttime;

	public bool never_born_player;

	public GameObject sunlight;

	public float cloud_speed = 1f;

	public static scene_con sc;

	public GameObject gameover_ani;

	public Animator gameover_animator;

	public string[] gameover_ani_clip_name;

	public int gameover_ani_id;

	public GameObject monster_tohide;

	public float gameover_autoreload_time;

	private void Start()
	{
		sc = this;
		string scene_name = SceneManager.GetActiveScene().name;
		if (disable_music)
		{
			audio_manager.am.is_fading_out = true;
			audio_manager.am.cached_music = null;
		}
		else if ((bool)scene_music)
		{
			audio_manager.am.play_music_byclip(scene_music, playnow: false);
		}
		if ((!dont_born_player_infirsttime || game_manager.gm.check_entered_scene(scene_name)) && !never_born_player)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("player") as GameObject, base.transform.position, base.transform.rotation);
			if (default_born_port_id >= 0)
			{
				if (!road_port_all[default_born_port_id].gameObject.activeSelf)
				{
					default_born_port_id = 0;
				}
				gameObject.transform.position = road_port_all[default_born_port_id].position;
				gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, 0f);
				cha_ani componentInChildren = gameObject.GetComponentInChildren<cha_ani>();
				if ((bool)componentInChildren)
				{
					componentInChildren.face_dir = road_port_all[default_born_port_id].localScale.x;
					componentInChildren.set_direction();
				}
			}
			else if (road_port_all.Length > road_port_id)
			{
				if (!road_port_all[road_port_id].gameObject.activeSelf)
				{
					road_port_id = 0;
				}
				gameObject.transform.position = road_port_all[road_port_id].position;
				gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, 0f);
				cha_ani componentInChildren2 = gameObject.GetComponentInChildren<cha_ani>();
				if ((bool)componentInChildren2)
				{
					componentInChildren2.face_dir = road_port_all[road_port_id].localScale.x;
					componentInChildren2.set_direction();
				}
			}
		}
		game_manager.gm.in_pause = false;
		game_manager.gm.in_pray = false;
		game_manager.gm.in_loading = false;
		game_manager.gm.in_event = false;
		game_manager.gm.in_talk = false;
		game_manager.gm.in_info = false;
		Time.timeScale = 1f;
		monster_con.last_attack_time = Time.time + 1.5f;
		Invoke("save_scene_state", 0.1f);
	}

	public void save_scene_state()
	{
		string scene_name = SceneManager.GetActiveScene().name;
		game_manager.gm.add_entered_scene_name(scene_name);
		game_manager.gm.save_player_data();
	}

	private void Update()
	{
		if ((bool)sunlight)
		{
			sunlight.transform.position += Vector3.right * Time.deltaTime * cloud_speed;
			sunlight.transform.position += Vector3.forward * Time.deltaTime * cloud_speed * 0.6f;
			if (sunlight.transform.position.x > 800f)
			{
				sunlight.transform.position -= Vector3.right * 1600f;
			}
			if (sunlight.transform.position.z > 800f)
			{
				sunlight.transform.position -= Vector3.forward * 1600f;
			}
		}
	}

	public void show_gameover_ani()
	{
		if ((bool)gameover_ani)
		{
			in_game_ui.igu.hide_screen_mask();
			gameover_ani.SetActive(value: true);
			if ((bool)monster_tohide)
			{
				monster_tohide.SetActive(value: false);
			}
			audio_manager.am.is_fading_out = true;
			audio_manager.am.cached_music = null;
			gameover_ani_id = 0;
			play_gameover_ani();
			Invoke("show_skip_bar", 2.5f);
		}
		if ((bool)state_con.player_state)
		{
			state_con.player_state.gameObject.SetActive(value: false);
		}
		if (gameover_autoreload_time > 0f)
		{
			Invoke("reload_lastcheckpoint", gameover_autoreload_time);
			Invoke("show_screen_mask", gameover_autoreload_time - 1.5f);
		}
	}

	public void show_gameover_ani_next()
	{
		gameover_ani_id++;
		if (gameover_ani_id >= gameover_ani_clip_name.Length)
		{
			show_screen_mask();
			Invoke("reload_lastcheckpoint", 1.5f);
			return;
		}
		show_screen_mask();
		Invoke("play_gameover_ani", 1.5f);
		Invoke("hide_screen_mask", 1.7f);
		Invoke("show_skip_bar", 4.2f);
	}

	public void show_skip_bar()
	{
		in_game_ui.igu.show_gameover_skip_button();
	}

	public void play_gameover_ani()
	{
		gameover_animator.Play(gameover_ani_clip_name[gameover_ani_id]);
	}

	public void hide_screen_mask()
	{
		in_game_ui.igu.hide_screen_mask();
	}

	public void show_screen_mask()
	{
		in_game_ui.igu.show_screen_mask();
	}

	public void reload_lastcheckpoint()
	{
		game_manager.gm.in_event = false;
		in_game_ui.igu.reload_last_checkpoint();
	}
}
