using System;
using UnityEngine;

[Serializable]
public class monster_skill
{
	public string skillname = "Melee";

	public string skill_ani;

	public int skill_type;

	public float skill_ani_length = 1.2f;

	public float skill_cd = 1.6f;

	public float skill_range = 2f;

	public float chase_time;

	public int damage = 10;

	public float dash_speed = 3f;

	public float chase_speed = 3.5f;

	public bool aim_before_fire;

	public string bullet_name;

	public Transform[] firepoint;

	public float last_skill_time;
}
