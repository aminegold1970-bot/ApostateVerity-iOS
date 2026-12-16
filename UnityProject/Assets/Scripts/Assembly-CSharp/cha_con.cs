using UnityEngine;

public class cha_con : MonoBehaviour
{
	public cha_physic cha_physic;

	public cha_ani cha_ani;

	public state_con state_con;

	public detect_con detect_con;

	public float walk_speed = 1f;

	public float run_speed = 2.2f;

	public float jump_pow = 6f;

	public float dodge_speed = 5f;

	public Vector2 input_dir;

	public Vector3 move_dir;

	public bool is_crouch;

	public bool is_defend;

	public bool is_heal;

	public GameObject fight_collider;

	private float cur_speed;

	private float ani_speed;

	private bool is_ground;

	public int air_attack_count;

	public float last_defend_hit_time;

	public float dodge_time;

	public float dodge_dir_cache;

	public float damage_time;

	public bool is_dead;

	private void Start()
	{
		fix_pos();
	}

	public void fix_pos()
	{
		Vector3 position = base.transform.position;
		position.z = 0f;
		base.transform.position = position;
	}

	private void Update()
	{
		if (is_dead)
		{
			return;
		}
		if (game_manager.gm.in_pray || game_manager.gm.in_pause || game_manager.gm.in_talk || game_manager.gm.in_event || game_manager.gm.in_loading)
		{
			cha_physic.move_vec = Vector3.zero;
			cha_physic.push_vec = Vector3.zero;
			is_ground = cha_physic.is_ground;
			cha_ani.is_ground = is_ground;
			cha_ani.speed = 0f;
			return;
		}
		is_ground = cha_physic.is_ground;
		cha_ani.is_ground = is_ground;
		cha_ani.is_crouch = is_crouch;
		cha_ani.is_defend = is_defend;
		cha_ani.is_heal = is_heal;
		move_dir.x = input_dir.x;
		if (Time.time - damage_time < 0.5f)
		{
			cha_physic.move_vec = Vector3.zero;
			return;
		}
		if (Time.time - dodge_time < 0.7f)
		{
			if (Time.time - dodge_time < 0.4f)
			{
				cur_speed = dodge_speed;
			}
			else
			{
				cur_speed = Mathf.Lerp(cur_speed, 0f, Time.deltaTime * 5f);
			}
			cha_physic.move_vec = base.transform.right * cur_speed * dodge_dir_cache;
			ani_speed = Mathf.Abs(move_dir.x);
			cha_ani.speed = ani_speed;
			return;
		}
		if (move_dir.x < 0.2f && move_dir.x > -0.2f)
		{
			move_dir.x = 0f;
		}
		move_dir.y = 0f;
		move_dir.z = 0f;
		if (is_crouch && is_ground)
		{
			move_dir.x = 0f;
		}
		if (is_defend && is_ground)
		{
			move_dir.x = 0f;
		}
		if (is_heal && is_ground)
		{
			move_dir.x = 0f;
		}
		if (Mathf.Abs(move_dir.x) > 0.2f)
		{
			cur_speed = run_speed * Mathf.Clamp(Mathf.Abs(move_dir.x), 0.45f, 1f);
			ani_speed = Mathf.Abs(move_dir.x);
		}
		else
		{
			cur_speed = 0f;
			ani_speed = 0f;
		}
		if (cha_ani.check_in_attack() || cha_ani.check_in_parry() || cha_ani.check_in_defend_release())
		{
			move_dir.x = 0f;
		}
		if (cha_physic.is_ground)
		{
			air_attack_count = 0;
		}
		cha_physic.move_vec = run_speed * move_dir;
		cha_ani.face_dir = input_dir.x;
		cha_ani.speed = ani_speed;
	}

	public void cha_do_jump()
	{
		if (!is_dead && !(Time.time - damage_time < 0.3f) && !(Time.time - dodge_time < 0.6f) && !cha_ani.check_in_parry() && !cha_ani.check_in_defend_release() && cha_physic.is_ground && !cha_ani.check_in_attack())
		{
			cha_ani.ani_do_jump();
			cha_physic.main_velocity.y = jump_pow;
		}
	}

	public void cha_do_melee()
	{
		if (is_dead || Time.time - damage_time < 0.4f || Time.time - dodge_time < 0.7f || cha_ani.check_in_parry() || cha_ani.check_in_defend_release())
		{
			return;
		}
		if (cha_physic.is_ground)
		{
			if (cha_ani.check_in_defend())
			{
				if (Time.time - last_defend_hit_time > 0.5f)
				{
					cha_ani.ani_do_defend_release();
					state_con.defend_release_time = Time.time + 0.3f;
					cha_physic.use_gravity_time = Time.time + 1.1f;
				}
			}
			else if (!cha_ani.check_in_parry() && !cha_ani.check_in_defend_release())
			{
				cha_ani.ani_do_attack();
			}
		}
		else if (air_attack_count == 0)
		{
			air_attack_count++;
		}
	}

	public void cha_do_dodge()
	{
		if (!is_dead && !(Time.time - damage_time < 0.4f) && cha_physic.is_ground && !(Time.time - dodge_time < 0.9f) && !cha_ani.check_in_parry() && !cha_ani.check_in_defend_release())
		{
			dodge_time = Time.time;
			if (Mathf.Abs(input_dir.x) > 0.2f)
			{
				dodge_dir_cache = input_dir.x;
			}
			else
			{
				dodge_dir_cache = cha_ani.transform.localScale.x;
			}
			if (dodge_dir_cache > 0f)
			{
				dodge_dir_cache = 1f;
			}
			else
			{
				dodge_dir_cache = -1f;
			}
			cha_ani.face_dir = dodge_dir_cache;
			cha_ani.set_direction();
			cha_ani.ani_do_dodge();
			fight_collider.SetActive(value: false);
			Invoke("active_fight_collider", 0.4f);
		}
	}

	public void active_fight_collider()
	{
		if (!is_dead)
		{
			fight_collider.SetActive(value: true);
		}
	}

	public void cha_do_crouch()
	{
		if (!is_dead && !(Time.time - damage_time < 0.4f) && cha_physic.is_ground && !(Time.time - dodge_time < 0.7f) && !cha_ani.check_in_parry() && !cha_ani.check_in_defend_release() && cha_physic.is_ground)
		{
			cha_ani.ani_do_crouch();
		}
	}

	public void cha_do_defend()
	{
		if (!is_dead && !(Time.time - damage_time < 0.4f) && cha_physic.is_ground && !(Time.time - dodge_time < 0.7f) && !cha_ani.check_in_parry() && !cha_ani.check_in_defend_release() && cha_physic.is_ground)
		{
			cha_ani.ani_do_defend();
		}
	}

	public void cha_do_parry()
	{
		if (!is_dead)
		{
			cha_physic.move_vec = Vector3.zero;
			cha_ani.ani_do_parry();
		}
	}

	public void cha_do_heal()
	{
		if (!is_dead && !is_dead && !(Time.time - damage_time < 0.5f) && cha_physic.is_ground && !(Time.time - dodge_time < 0.7f) && !cha_ani.check_in_parry() && !cha_ani.check_in_defend_release())
		{
			cha_physic.move_vec = Vector3.zero;
			cha_ani.ani_do_heal();
		}
	}

	public void cha_do_interact()
	{
		if (!is_dead && !is_dead && !(Time.time - damage_time < 0.5f) && cha_physic.is_ground && !(Time.time - dodge_time < 0.7f) && !cha_ani.check_in_parry() && !cha_ani.check_in_defend_release() && !game_manager.gm.in_pause && !game_manager.gm.in_pray && !game_manager.gm.in_event && detect_con.can_interact)
		{
			detect_con.detect_do_interact();
		}
	}

	public void cha_do_pray()
	{
		cha_ani.ani_do_pray();
		cha_ani.is_pray = true;
		cha_physic.move_vec = Vector3.zero;
		cha_physic.push_vec = Vector3.zero;
		state_con.do_heal_all();
		state_con.get_heal_point(999f);
		audio_manager.am.play_audio_ui("saveheal");
	}

	public void cha_do_damage(int pw, float dir)
	{
		if (!is_dead)
		{
			cha_ani.ani_do_damage();
			damage_time = Time.time;
			cha_ani.face_dir = 0f - dir;
			cha_ani.set_direction();
			cha_physic.move_vec = Vector3.zero;
			cha_do_push(4f, dir, 0f);
		}
	}

	public void cha_do_dead()
	{
		if (!is_dead)
		{
			is_dead = true;
			cha_ani.ani_do_dead();
			cha_physic.move_vec = Vector3.zero;
			fight_collider.SetActive(value: false);
		}
	}

	public void cha_do_push(float pow, float dir, float no_ani_time)
	{
		cha_physic.push_vec = base.transform.right * dir * pow;
		cha_physic.ignore_ani_time = Time.time + no_ani_time;
	}
}
