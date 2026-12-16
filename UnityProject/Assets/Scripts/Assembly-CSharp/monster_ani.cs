using UnityEngine;

public class monster_ani : MonoBehaviour
{
	public Animator animator;

	public cha_physic cha_physic;

	public monster_con monster_con;

	public float speed;

	public int cur_dir;

	public bool isboss;

	public Vector3 vel;

	public GameObject attack_collider0;

	public GameObject attack_collider1;

	public GameObject attack_collider2;

	public Transform attack0_transform;

	public Transform attack1_transform;

	public Transform attack2_transform;

	public float ani_overwrite_time;

	public Vector3 cache_pos0;

	public audio_con audio_con;

	private float last_sound_time;

	private void Start()
	{
		if (!isboss)
		{
			base.transform.position += Vector3.forward * Random.Range(0.07f, 0.4f);
		}
		turn_off_collider();
	}

	private void Update()
	{
		if ((bool)animator)
		{
			animator.SetFloat("speed", speed);
		}
	}

	public void ani_set_dir(float dir)
	{
		if ((double)dir > 0.1)
		{
			cur_dir = 1;
			base.transform.localScale = new Vector3(cur_dir, 1f, 1f);
		}
		else if ((double)dir < -0.1)
		{
			cur_dir = -1;
			base.transform.localScale = new Vector3(cur_dir, 1f, 1f);
		}
	}

	public bool check_in_attack()
	{
		bool result = false;
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("attack_a") || animator.GetCurrentAnimatorStateInfo(0).IsName("attack_b") || animator.GetCurrentAnimatorStateInfo(0).IsName("attack_c") || animator.GetCurrentAnimatorStateInfo(0).IsName("attack_d") || animator.GetCurrentAnimatorStateInfo(0).IsName("attack_e") || animator.GetCurrentAnimatorStateInfo(0).IsName("attack_f") || animator.GetCurrentAnimatorStateInfo(0).IsName("attack_g"))
		{
			result = true;
		}
		return result;
	}

	public void ani_do_skill(string skillname)
	{
		play_audio(skillname, stoppre: true);
		animator.Play(skillname, 0, 0f);
		turn_off_collider();
	}

	public void ani_do_damage()
	{
		play_audio("damage", stoppre: true);
		turn_off_collider();
		animator.Play("damage", 0, 0f);
	}

	public void ani_do_dead()
	{
		play_audio("dead", stoppre: true);
		turn_off_collider();
		animator.Play("dead", 0, 0f);
	}

	public void ani_do_parry()
	{
		play_audio("parry", stoppre: true);
		turn_off_collider();
		animator.Play("parry", 0, 0f);
	}

	public void ani_do_intro()
	{
		play_audio("intro", stoppre: true);
		turn_off_collider();
		animator.Play("intro", 0, 0f);
	}

	private void OnAnimatorMove()
	{
		vel = animator.velocity;
		cha_physic.ani_velocity = vel;
	}

	public void e_col0(float t)
	{
		attack_collider0.SetActive(value: true);
		Invoke("turn_off_collider", t);
	}

	public void e_col1(float t)
	{
		attack_collider1.SetActive(value: true);
		Invoke("turn_off_collider", t);
	}

	public void e_col2(float t)
	{
		attack_collider2.SetActive(value: true);
		Invoke("turn_off_collider", t);
	}

	public void turn_off_collider()
	{
		if ((bool)attack_collider0)
		{
			attack_collider0.SetActive(value: false);
		}
		if ((bool)attack_collider1)
		{
			attack_collider1.SetActive(value: false);
		}
		if ((bool)attack_collider2)
		{
			attack_collider2.SetActive(value: false);
		}
	}

	public void e_chase(float t)
	{
		monster_con.chase_time = Time.time + t;
	}

	public void e_set_col_pos(int id)
	{
		float x = 0f;
		if ((bool)monster_con.target)
		{
			x = monster_con.target.transform.position.x;
		}
		if (id == 0)
		{
			cache_pos0 = new Vector3(x, attack0_transform.position.y, attack0_transform.position.z);
			attack0_transform.position = cache_pos0;
		}
		if (id == 1)
		{
			attack1_transform.position = new Vector3(x, attack0_transform.position.y, attack0_transform.position.z);
		}
		if (id == 2)
		{
			attack2_transform.position = new Vector3(x, attack0_transform.position.y, attack0_transform.position.z);
		}
		ani_overwrite_time = Time.time + 2f;
	}

	private void LateUpdate()
	{
		if (Time.time < ani_overwrite_time)
		{
			attack0_transform.position = cache_pos0;
		}
	}

	public void e_aim()
	{
		ani_set_dir(monster_con.target_dir);
	}

	public void e_audio(string sn)
	{
		play_audio(sn, stoppre: false);
	}

	public void play_idle_sound()
	{
		if (Time.time - last_sound_time > 4.6f)
		{
			play_audio("idle", stoppre: true);
		}
	}

	public void play_audio(string an, bool stoppre)
	{
		audio_con.play_audio(an, stoppre);
		last_sound_time = Time.time;
	}

	public float GetAnimationLength(string animationName)
	{
		if (animator == null || animator.runtimeAnimatorController == null)
		{
			return 0f;
		}
		AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if (animationClip.name == animationName)
			{
				Debug.Log("got length:" + animationName);
				return animationClip.length;
			}
		}
		return 0f;
	}
}
