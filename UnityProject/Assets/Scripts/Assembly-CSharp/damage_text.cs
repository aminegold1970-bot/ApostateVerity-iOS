using UnityEngine;

public class damage_text : MonoBehaviour
{
	public TextMesh tm_white;

	public TextMesh tm_black;

	public float can_use_time;

	private void Start()
	{
		hide_damage();
	}

	public void show_damage(Vector3 pos, int dmg)
	{
		tm_white.text = dmg.ToString();
		tm_black.text = dmg.ToString();
		can_use_time = Time.time + 1.2f;
		Invoke("hide_damage", 1.2f);
		base.transform.position = pos;
	}

	public void hide_damage()
	{
		base.transform.position = new Vector3(-400f, -100f, 0f);
	}

	private void Update()
	{
		if (can_use_time > Time.time)
		{
			base.transform.position += Vector3.up * 0.3f * Time.deltaTime;
		}
	}
}
