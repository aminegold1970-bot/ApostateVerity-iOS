using System;
using System.Collections.Generic;

[Serializable]
public class game_data
{
	public int gameversion;

	public List<string> all_entered_scene;

	public List<string> all_defeated_boss;

	public List<string> all_picked_item;

	public List<string> all_used_switch;

	public List<string> all_entered_save_scene;

	public string last_save_scene;

	public int player_max_hp;

	public float player_max_heal;

	public int player_cur_hp;

	public float player_cur_heal;

	public int player_damage;

	public int coin;

	public int arrow;
}
