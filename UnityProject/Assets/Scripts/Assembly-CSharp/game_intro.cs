using UnityEngine;
using UnityEngine.SceneManagement;

public class game_intro : MonoBehaviour
{
	public GameObject player;

	public cha_ani cha_ani;

	public GameObject cam;

	public RectTransform cinema_bound;

	public int cinema_bound_state;

	private void Start()
	{
		string scene_name = SceneManager.GetActiveScene().name;
		if (!game_manager.gm.check_entered_scene(scene_name))
		{
			game_manager.gm.in_event = true;
			cha_ani.ani_play_intro_ani();
			Invoke("close_cinema_bound", 6f);
			Invoke("enter_game_control", 7f);
			cinema_bound_state = 0;
			cinema_bound.gameObject.SetActive(value: true);
			cinema_bound.localScale = Vector3.one;
			in_game_ui.igu.hide_player_state_ui();
			Invoke("set_game_in_event", 0.05f);
		}
		else
		{
			Object.Destroy(cam);
			Object.Destroy(player);
			cinema_bound.gameObject.SetActive(value: false);
		}
	}

	public void set_game_in_event()
	{
		game_manager.gm.in_event = true;
		cha_ani.ani_play_intro_ani();
	}

	public void enter_game_control()
	{
		game_manager.gm.in_event = false;
		in_game_ui.igu.show_player_state_ui();
		in_game_ui.igu.show_tutorial(0);
	}

	public void close_cinema_bound()
	{
		cinema_bound_state = 1;
	}

	private void Update()
	{
		if (cinema_bound_state == 1)
		{
			cinema_bound.localScale = Vector3.MoveTowards(cinema_bound.localScale, new Vector3(1f, 2f, 0f), Time.deltaTime);
		}
		else if (cinema_bound_state == 2)
		{
			cinema_bound.localScale = Vector3.MoveTowards(cinema_bound.localScale, new Vector3(1f, 1f, 0f), Time.deltaTime);
		}
	}
}
