using UnityEngine;

public class state_con : MonoBehaviour
{
	public enum state_type
	{
		player = 0,
		monster = 1,
		item = 2
	}

	public monster_con monster_con;

	public cha_con cha_con;

	public state_type state_type_set = state_type.monster;

	public bool is_boss;

	public int max_hp = 100;

	public int cur_hp;

	public float max_heal = 100f;

	public float cur_heal;

	public static state_con player_state;

	public boss_intro boss_intro;

	public Renderer[] damage_effect_body;

	public float damage_effect_pow;

	public GameObject hp_bar;

	public Transform red_hp_bar;

	public Transform white_hp_bar;

	public float red_hp_lerp;

	public float damage_cd = 0.2f;

	public bool is_dead;

	public float last_damage_time;

	public float defend_release_time;

	private void Start()
	{
		cur_hp = max_hp;
		cur_heal = max_heal;
		red_hp_lerp = 1f;
		if (state_type_set == state_type.player)
		{
			player_state = this;
			if ((bool)game_manager.gm && game_manager.gm.game_data.player_cur_hp > 0)
			{
				cur_hp = game_manager.gm.game_data.player_cur_hp;
				max_hp = game_manager.gm.game_data.player_max_hp;
				cur_heal = game_manager.gm.game_data.player_cur_heal;
				max_heal = game_manager.gm.game_data.player_max_heal;
			}
			in_game_ui.igu.refresh_player_hp(cur_hp, max_hp);
			in_game_ui.igu.reset_player_hp_bar();
			in_game_ui.igu.refesh_heal_bar(cur_heal, max_heal);
		}
		if (is_boss)
		{
			hp_bar.SetActive(value: false);
			in_game_ui.igu.refresh_boss_hp(cur_hp, max_hp);
		}
		InvokeRepeating("state_check", 0.1f, 0.2f);
	}

	public void state_check()
	{
		if ((bool)cha_con && cha_con.cha_ani.check_in_heal() && cur_hp < max_hp && cur_heal > 0f)
		{
			cur_hp += 3;
			cur_heal -= 3f;
			if (cur_hp > max_hp)
			{
				cur_hp = max_hp;
			}
			if (cur_heal < 0f)
			{
				cur_heal = 0f;
			}
			in_game_ui.igu.refresh_player_hp(cur_hp, max_hp);
			in_game_ui.igu.refesh_heal_bar(cur_heal, max_heal);
			if (state_type_set == state_type.player)
			{
				update_game_manager();
			}
		}
	}

	public void update_game_manager()
	{
		game_manager.gm.game_data.player_cur_hp = cur_hp;
		max_hp = game_manager.gm.game_data.player_max_hp;
		game_manager.gm.game_data.player_cur_heal = cur_heal;
		max_heal = game_manager.gm.game_data.player_max_heal;
	}

	public void get_heal_point(float p)
	{
		cur_heal += p;
		if (cur_heal > max_heal)
		{
			cur_heal = max_heal;
		}
		in_game_ui.igu.refesh_heal_bar(cur_heal, max_heal);
		if (state_type_set == state_type.player)
		{
			update_game_manager();
		}
	}

	public void do_heal_all()
	{
		cur_hp += 9999;
		if (cur_hp > max_hp)
		{
			cur_hp = max_hp;
		}
		update_game_manager();
		in_game_ui.igu.refresh_player_hp(cur_hp, max_hp);
	}

	public void refresh_player_ui()
	{
		in_game_ui.igu.refresh_player_hp(cur_hp, max_hp);
		in_game_ui.igu.refesh_heal_bar(cur_heal, max_heal);
	}

	public void set_damage_effect(float p)
	{
		Renderer[] array = damage_effect_body;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].material.SetFloat("_DamagePow", p);
		}
	}

	private void Update()
	{
		if (damage_effect_pow > 0f)
		{
			damage_effect_pow -= Time.deltaTime * 4f;
			if (damage_effect_pow < 0f)
			{
				damage_effect_pow = 0f;
			}
			set_damage_effect(damage_effect_pow);
		}
		if (Time.time - last_damage_time < 10f && (bool)hp_bar)
		{
			red_hp_lerp = Mathf.MoveTowards(red_hp_lerp, white_hp_bar.localScale.x, Time.deltaTime * 0.1f);
			red_hp_bar.localScale = new Vector3(red_hp_lerp, red_hp_bar.localScale.y, red_hp_bar.localScale.z);
		}
	}

	public bool check_can_do_damage()
	{
		bool result = true;
		if (Time.time - last_damage_time < damage_cd)
		{
			result = false;
		}
		if (is_dead)
		{
			result = false;
		}
		if ((bool)cha_con)
		{
			if ((bool)cha_con.cha_ani)
			{
				if (cha_con.cha_ani.check_in_parry())
				{
					result = false;
				}
				if (cha_con.cha_ani.check_in_defend())
				{
					result = false;
				}
			}
			if (Time.time - cha_con.dodge_time < 0.5f)
			{
				result = false;
			}
		}
		return result;
	}

	public void get_damage(int dmg, int pow, GameObject dealer, Vector3 hitpoint, int skill_type)
	{
		if (game_manager.gm.in_loading || game_manager.gm.in_pray || game_manager.gm.in_event || game_manager.gm.in_talk || game_manager.gm.in_pause || Time.time - last_damage_time < damage_cd || (Time.time < defend_release_time && skill_type != 1 && skill_type != 3))
		{
			return;
		}
		if ((bool)cha_con)
		{
			if (cha_con.cha_ani.check_in_parry())
			{
				return;
			}
			if (cha_con.cha_ani.check_in_defend() && skill_type != 1)
			{
				float x = (dealer.transform.position - base.transform.position).x;
				x = ((x > 0f) ? 1 : (-1));
				cha_con.cha_ani.ani_defend_hit(x);
				cha_con.last_defend_hit_time = Time.time;
				effect_manager.em.effect("hit_defend", hitpoint);
				return;
			}
			if (Time.time - cha_con.dodge_time < 0.5f && skill_type != 2 && skill_type != 3)
			{
				return;
			}
		}
		if (is_dead)
		{
			return;
		}
		last_damage_time = Time.time;
		damage_effect_pow = 1f;
		if ((bool)cha_con)
		{
			cur_hp -= dmg;
			float x2 = (base.transform.position - hitpoint).x;
			x2 = ((x2 > 0f) ? 1 : (-1));
			cha_con.cha_do_damage(pow, x2);
			effect_manager.em.effect("hit_player", hitpoint);
			in_game_ui.igu.refresh_player_hp(cur_hp, max_hp);
			if (monster_con.last_attack_type == 3)
			{
				in_game_ui.igu.show_tutorial4();
			}
		}
		else if ((bool)monster_con)
		{
			float x3 = (base.transform.position - hitpoint).x;
			x3 = ((x3 > 0f) ? 1 : (-1));
			monster_con.monster_do_damage(pow, x3);
			effect_manager.em.effect("hit_monster", hitpoint);
			Vector3 pos = hitpoint + Vector3.up * 0.4f - Vector3.forward * 1.1f;
			if (pos.y < base.transform.position.y + 1.2f)
			{
				pos.y = base.transform.position.y + 1.2f;
			}
			if (pos.x > base.transform.position.x + 0.2f)
			{
				pos.x = base.transform.position.x + 0.2f;
			}
			if (pos.x < base.transform.position.x - 0.2f)
			{
				pos.x = base.transform.position.x - 0.2f;
			}
			if (monster_con.parry_time > Time.time - 0.3f)
			{
				dmg = Mathf.FloorToInt((float)dmg * 1.6f);
				game_manager.gm.show_damage_text(pos, dmg, 1);
			}
			else
			{
				game_manager.gm.show_damage_text(pos, dmg, 0);
			}
			cur_hp -= dmg;
			if (cur_hp < 0)
			{
				cur_hp = 0;
			}
			if (is_boss)
			{
				in_game_ui.igu.refresh_boss_hp(cur_hp, max_hp);
			}
		}
		else
		{
			cur_hp -= dmg;
		}
		if (state_type_set == state_type.player)
		{
			update_game_manager();
		}
		if (cur_hp <= 0)
		{
			cur_hp = 0;
			do_dead();
		}
		if ((bool)hp_bar)
		{
			white_hp_bar.localScale = new Vector3((float)cur_hp * 1f / (float)max_hp, white_hp_bar.localScale.y, white_hp_bar.localScale.z);
		}
	}

	public void do_parry()
	{
		if ((bool)monster_con)
		{
			monster_con.monster_do_parry();
		}
	}

	public void do_dead()
	{
		if (is_dead)
		{
			return;
		}
		is_dead = true;
		if ((bool)monster_con)
		{
			monster_con.monster_do_dead();
			if ((bool)hp_bar)
			{
				hp_bar.SetActive(value: false);
			}
			if (is_boss && (bool)boss_intro)
			{
				boss_intro.end_battle();
			}
		}
		if ((bool)cha_con)
		{
			cha_con.cha_do_dead();
			if (state_type_set == state_type.player)
			{
				update_game_manager();
			}
			in_game_ui.igu.refresh_player_hp(cur_hp, max_hp);
			in_game_ui.igu.show_game_over();
		}
	}
}
