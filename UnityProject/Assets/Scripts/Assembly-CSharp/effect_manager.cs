using System.Collections.Generic;
using UnityEngine;

public class effect_manager : MonoBehaviour
{
	public ParticleSystem hit_monster;

	public ParticleSystem hit_player;

	public ParticleSystem hit_defend;

	public ParticleSystem black_blood;

	public ParticleSystem white_blood;

	public ParticleSystem yellow_blood;

	public ParticleSystem red_blood;

	public static effect_manager em;

	public List<effect_cache> effect_cache_list;

	private void Awake()
	{
		if (!em)
		{
			em = this;
		}
		else
		{
			Object.DestroyImmediate(base.gameObject);
		}
		effect_cache_list = new List<effect_cache>();
	}

	public void effect(string effect_name, Vector3 pos)
	{
		effect_cache effect_cache2 = new effect_cache();
		effect_cache2.name = effect_name;
		effect_cache2.pos = pos;
		effect_cache_list.Add(effect_cache2);
	}

	public void do_effect(string effect_name, Vector3 pos)
	{
		switch (effect_name)
		{
		case "hit_monster":
			hit_monster.transform.position = pos;
			hit_monster.Play();
			break;
		case "hit_player":
			hit_player.transform.position = pos;
			hit_player.Play();
			break;
		case "hit_defend":
			hit_defend.transform.position = pos;
			hit_defend.Play();
			break;
		case "black_blood":
			black_blood.transform.position = pos;
			black_blood.Play();
			break;
		case "white_blood":
			white_blood.transform.position = pos;
			white_blood.Play();
			break;
		case "yellow_blood":
			yellow_blood.transform.position = pos;
			yellow_blood.Play();
			break;
		case "red_blood":
			red_blood.transform.position = pos;
			red_blood.Play();
			break;
		}
	}

	private void Update()
	{
		if (effect_cache_list.Count > 0)
		{
			do_effect(effect_cache_list[0].name, effect_cache_list[0].pos);
			effect_cache_list.RemoveAt(0);
		}
	}
}
