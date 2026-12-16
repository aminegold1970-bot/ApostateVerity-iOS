using UnityEngine;

public class bullet_con : MonoBehaviour
{
	public enum target_type
	{
		player = 0,
		monster = 1,
		all = 2
	}

	public enum dead_type
	{
		never_dead = 0,
		dead_on_hit = 1,
		dead_on_wall = 2
	}

	public Rigidbody rb;

	public int damage = 1;

	public int pow;

	public GameObject owner;

	public bool is_parry;

	public cha_con cha_con;

	public monster_con monster_con;

	public target_type target_type_set;

	public dead_type dead_type_set;

	public float speed;

	public float life;

	private void Start()
	{
		monster_con = GetComponentInParent<monster_con>();
	}

	private void active_bullet()
	{
		rb.velocity = speed * base.transform.forward;
		Object.Destroy(base.gameObject, life);
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.tag == "monster")
		{
			if (target_type_set != target_type.monster && target_type_set != target_type.all)
			{
				return;
			}
			state_con componentInParent = c.GetComponentInParent<state_con>();
			if (!componentInParent)
			{
				return;
			}
			if (is_parry)
			{
				if (componentInParent.monster_con.action_state_set == monster_con.action_state.skill && componentInParent.monster_con.monster_ani.check_in_attack() && (componentInParent.monster_con.monster_skill_all[componentInParent.monster_con.last_skill_id].skill_type == 0 || componentInParent.monster_con.monster_skill_all[componentInParent.monster_con.last_skill_id].skill_type == 2))
				{
					if ((componentInParent.transform.position.x > cha_con.transform.position.x && cha_con.cha_ani.transform.localScale.x > 0f) || (componentInParent.transform.position.x < cha_con.transform.position.x && cha_con.cha_ani.transform.localScale.x < 0f))
					{
						componentInParent.do_parry();
						if ((bool)cha_con)
						{
							cha_con.cha_do_parry();
						}
					}
				}
				else if (componentInParent.check_can_do_damage())
				{
					int value = game_manager.gm.game_data.player_damage + damage;
					value = Mathf.Clamp(value, 0, 999);
					componentInParent.get_damage(value, pow, owner, c.ClosestPoint(base.transform.position), 0);
					cha_con.cha_ani.play_audio("hit", stoppre: false);
				}
			}
			else if (componentInParent.check_can_do_damage() && (bool)cha_con)
			{
				cha_con.cha_do_push(2f, 0f - cha_con.cha_ani.cur_face_dir, 0.2f);
				int value2 = game_manager.gm.game_data.player_damage + damage;
				value2 = Mathf.Clamp(value2, 0, 999);
				componentInParent.get_damage(value2, pow, owner, c.ClosestPoint(base.transform.position), 0);
				cha_con.state_con.get_heal_point(1.2f);
				cha_con.cha_ani.play_audio("hit", stoppre: false);
			}
		}
		else if (c.tag == "Player")
		{
			if (target_type_set != target_type.player && target_type_set != target_type.all)
			{
				return;
			}
			state_con componentInParent2 = c.GetComponentInParent<state_con>();
			if ((bool)componentInParent2)
			{
				componentInParent2.check_can_do_damage();
				if (!componentInParent2.is_dead)
				{
					componentInParent2.get_damage(damage, pow, owner, c.ClosestPoint(base.transform.position), monster_con.monster_skill_all[monster_con.last_skill_id].skill_type);
					game_manager.gm.last_attack_monster_id = monster_con.monster_id;
				}
			}
		}
		else
		{
			_ = c.tag == "item";
		}
	}
}
