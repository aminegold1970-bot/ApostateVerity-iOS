using UnityEngine;

public class monster_con : MonoBehaviour
{
	public enum action_state
	{
		idle = 0,
		move = 1,
		chase = 2,
		skill = 3,
		damageordead = 4
	}

	public monster_ani monster_ani;

	public state_con state_con;

	public cha_physic cha_physic;

	public string monster_id;

	public monster_skill[] monster_skill_all;

	public GameObject[] attack_mark;

	public float speed;

	public float view_dis = 10f;

	public float damage_cd = 0.5f;

	public float stop_dis = 2f;

	public float attack_cd = 1f;

	public float parry_ani_length = 4f;

	public static float last_attack_time;

	public static int last_attack_type;

	public float move_dir;

	public Transform target;

	public float skill_finish_time;

	public float next_allow_attack_time;

	public int last_skill_id;

	public action_state action_state_set;

	public float target_dir;

	public float idle_sound_time;

	public bool meet_sound;

	public float attack_dir;

	public float chase_time;

	public float mark_shake_time;

	public float damage_time;

	public float parry_time;

	public bool is_dead;

	public GameObject fight_move_collider;

	private void Start()
	{
		hide_attack_mark();
		InvokeRepeating("ai", Random.Range(0f, 0.2f), Random.Range(0.1f, 0.16f));
		fix_pos();
	}

	public void fix_pos()
	{
		Vector3 position = base.transform.position;
		position.z = 0f;
		base.transform.position = position;
	}

	public void ai()
	{
		if (is_dead)
		{
			return;
		}
		if (game_manager.gm.in_loading || game_manager.gm.in_pray || game_manager.gm.in_event || game_manager.gm.in_talk)
		{
			action_state_set = action_state.idle;
			return;
		}
		if (!target)
		{
			target = state_con.player_state.transform;
		}
		float num = 9999f;
		float num2 = 999f;
		target_dir = 0f;
		if (!target)
		{
			return;
		}
		float num3 = Vector3.Distance(base.transform.position, target.position);
		if (num3 < num)
		{
			num = num3;
		}
		num2 = Mathf.Abs(base.transform.position.y - target.position.y);
		if (target.position.x > base.transform.position.x)
		{
			target_dir = 1f;
		}
		else
		{
			target_dir = -1f;
		}
		if (num > 22f)
		{
			meet_sound = false;
		}
		if (num < 6f && !meet_sound)
		{
			if (!state_con.is_boss)
			{
				monster_ani.play_audio("meet", stoppre: true);
			}
			meet_sound = true;
		}
		if (Time.time < damage_time || (Time.time - skill_finish_time < 0f && action_state_set == action_state.skill))
		{
			return;
		}
		if (num < view_dis && num2 < 3f)
		{
			if (num < stop_dis)
			{
				action_state_set = action_state.idle;
				monster_ani.ani_set_dir(target_dir);
			}
			else if (num > stop_dis + 0.2f)
			{
				action_state_set = action_state.move;
				move_dir = target_dir;
			}
			int num4 = -1;
			for (int i = 0; i < monster_skill_all.Length; i++)
			{
				if (num < monster_skill_all[i].skill_range + monster_skill_all[i].chase_time * monster_skill_all[i].chase_speed && Time.time - monster_skill_all[i].last_skill_time >= monster_skill_all[i].skill_cd)
				{
					num4 = i;
					break;
				}
			}
			if (num4 > -1 && Time.time - last_attack_time > 2.5f && Time.time > next_allow_attack_time)
			{
				monster_ani.ani_set_dir(target_dir);
				last_skill_id = num4;
				show_attack_mark(monster_skill_all[last_skill_id].skill_type);
				last_attack_type = monster_skill_all[last_skill_id].skill_type;
				skill_finish_time = Time.time + monster_skill_all[last_skill_id].skill_ani_length + monster_skill_all[last_skill_id].chase_time;
				attack_dir = target_dir;
				monster_ani.ani_do_skill(monster_skill_all[last_skill_id].skill_ani);
				action_state_set = action_state.skill;
				monster_skill_all[last_skill_id].last_skill_time = Time.time;
				last_attack_time = Time.time;
				next_allow_attack_time = Random.Range(attack_cd * 0.7f, attack_cd * 1.3f) + skill_finish_time;
			}
		}
		else
		{
			action_state_set = action_state.idle;
		}
		if (action_state_set == action_state.move)
		{
			monster_ani.ani_set_dir(move_dir);
		}
		if (Time.time > idle_sound_time)
		{
			monster_ani.play_idle_sound();
			idle_sound_time = Time.time + Random.Range(5.6f, 13.9f);
		}
	}

	private void FixedUpdate()
	{
		if (is_dead)
		{
			return;
		}
		if (action_state_set == action_state.idle)
		{
			monster_ani.speed = 0f;
			cha_physic.move_vec = Vector3.zero;
		}
		else if (action_state_set == action_state.move)
		{
			monster_ani.speed = 1f;
			cha_physic.move_vec = base.transform.right * move_dir * speed;
		}
		else if (action_state_set == action_state.skill)
		{
			monster_ani.speed = 0f;
			if (chase_time > Time.time)
			{
				float chase_speed = monster_skill_all[last_skill_id].chase_speed;
				cha_physic.move_vec = base.transform.right * target_dir * chase_speed;
			}
			else
			{
				cha_physic.move_vec = Vector3.zero;
			}
		}
		if (mark_shake_time > 0.01f)
		{
			mark_shake_time = Mathf.Lerp(mark_shake_time, 0f, Time.fixedDeltaTime * 4f);
			float num = Mathf.Sin(Time.time * 25f);
			Quaternion localRotation = Quaternion.Euler(0f, 0f, num * 55f * mark_shake_time);
			attack_mark[0].transform.localRotation = localRotation;
			attack_mark[1].transform.localRotation = localRotation;
			attack_mark[2].transform.localRotation = localRotation;
			attack_mark[3].transform.localRotation = localRotation;
		}
	}

	public void show_attack_mark(int aid)
	{
		if (aid < attack_mark.Length)
		{
			mark_shake_time = 1f;
			attack_mark[aid].SetActive(value: true);
			Invoke("hide_attack_mark", 0.6f);
		}
	}

	public void hide_attack_mark()
	{
		if (attack_mark.Length != 0)
		{
			attack_mark[0].SetActive(value: false);
			attack_mark[1].SetActive(value: false);
			attack_mark[2].SetActive(value: false);
			attack_mark[3].SetActive(value: false);
		}
	}

	public void monster_do_damage(int pow, float ddir)
	{
		if (pow >= 2 && !is_dead)
		{
			monster_ani.ani_do_damage();
			cha_physic.move_vec = Vector3.zero;
			cha_physic.push_vec = base.transform.right * ddir * 3f;
			damage_time = Time.time + damage_cd;
			action_state_set = action_state.damageordead;
		}
	}

	public void monster_do_parry()
	{
		if (!is_dead)
		{
			monster_ani.ani_do_parry();
			cha_physic.move_vec = Vector3.zero;
			action_state_set = action_state.damageordead;
			damage_time = Time.time + parry_ani_length;
			parry_time = Time.time + parry_ani_length - 0.5f;
		}
	}

	public void monster_do_dead()
	{
		if (!is_dead)
		{
			is_dead = true;
			monster_ani.ani_do_dead();
			cha_physic.move_vec = Vector3.zero;
			action_state_set = action_state.damageordead;
			fight_move_collider.SetActive(value: false);
		}
	}

	public void monster_do_active_collider()
	{
		fight_move_collider.SetActive(value: true);
	}

	public void monster_do_deactive_collider()
	{
		fight_move_collider.SetActive(value: false);
	}
}
