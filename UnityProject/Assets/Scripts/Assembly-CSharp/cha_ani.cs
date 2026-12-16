using UnityEngine;

public class cha_ani : MonoBehaviour
{
	public Animator animator;

	public float speed;

	public bool is_crouch;

	public bool is_ground;

	public bool is_defend;

	public bool is_heal;

	public bool is_pray;

	public float face_dir;

	public cha_physic cha_physic;

	public Vector3 vel;

	public float cur_face_dir;

	public int attack_combo;

	public GameObject attack_collider0;

	public GameObject attack_collider1;

	public GameObject attack_collider2;

	private float step_time;

	public audio_con audio_con;

	private float last_sound_time;

	private void Start()
	{
		cur_face_dir = 1f;
		turn_off_collider();
	}

	private void Update()
	{
		if (!check_in_attack() && !check_in_attack_air() && !check_in_parry() && !check_in_defend_release())
		{
			set_direction();
		}
		if ((bool)animator)
		{
			animator.SetFloat("speed", speed);
			animator.SetBool("crouch", is_crouch);
			animator.SetBool("ground", is_ground);
			animator.SetBool("defend", is_defend);
			animator.SetBool("heal", is_heal);
			animator.SetBool("pray", is_pray);
			if (is_defend)
			{
				animator.SetInteger("combo", 0);
			}
		}
	}

	private void OnAnimatorMove()
	{
		vel = animator.velocity;
		cha_physic.ani_velocity = vel;
	}

	public void set_direction()
	{
		if (!check_in_parry())
		{
			if (face_dir > 0.2f)
			{
				cur_face_dir = 1f;
				base.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			if (face_dir < -0.2f)
			{
				cur_face_dir = -1f;
				base.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
		}
	}

	public bool check_in_attack()
	{
		bool result = false;
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("attack") || animator.GetCurrentAnimatorStateInfo(0).IsName("attack_b") || animator.GetCurrentAnimatorStateInfo(0).IsName("attack_c"))
		{
			result = true;
		}
		return result;
	}

	public bool check_in_attack_air()
	{
		bool result = false;
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("attack_air"))
		{
			result = true;
		}
		return result;
	}

	public bool check_in_defend()
	{
		bool result = false;
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("defend") || animator.GetCurrentAnimatorStateInfo(0).IsName("defend_hit"))
		{
			result = true;
		}
		return result;
	}

	public bool check_in_parry()
	{
		bool result = false;
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("parry"))
		{
			result = true;
		}
		return result;
	}

	public bool check_in_defend_release()
	{
		bool result = false;
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("defend_release"))
		{
			result = true;
		}
		return result;
	}

	public bool check_in_heal()
	{
		bool result = false;
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("heal"))
		{
			result = true;
		}
		return result;
	}

	public void ani_do_attack()
	{
		attack_combo++;
		if (!check_in_attack())
		{
			animator.Play("attack", 0, 0f);
		}
		else
		{
			animator.SetInteger("combo", attack_combo);
		}
	}

	public void ani_do_attack_air()
	{
		animator.Play("attack_air", 0, 0f);
	}

	public void ani_do_jump()
	{
		turn_off_collider();
		animator.Play("jump", 0, 0f);
		play_audio("jump", stoppre: false);
	}

	public void ani_do_crouch()
	{
		animator.CrossFade("crouch", 0.02f, 0);
	}

	public void ani_do_dodge()
	{
		turn_off_collider();
		animator.Play("dodge", 0, 0f);
		play_audio("dodge", stoppre: false);
	}

	public void ani_do_defend()
	{
		turn_off_collider();
		animator.CrossFade("defend", 0.02f, 0);
	}

	public void ani_do_defend_release()
	{
		turn_off_collider();
		animator.CrossFade("defend_release", 0.02f, 0);
	}

	public void ani_defend_hit(float dir)
	{
		turn_off_collider();
		face_dir = dir;
		set_direction();
		animator.Play("defend_hit", 0, 0f);
		play_audio("defend", stoppre: false);
	}

	public void ani_do_parry()
	{
		turn_off_collider();
		animator.Play("parry", 0, 0f);
		play_audio("parry", stoppre: false);
	}

	public void ani_do_pray()
	{
		turn_off_collider();
		animator.Play("pray", 0, 0f);
		is_pray = true;
	}

	public void ani_do_heal()
	{
		turn_off_collider();
		animator.CrossFade("heal", 0.1f, 0);
	}

	public void ani_do_damage()
	{
		turn_off_collider();
		animator.Play("damage", 0, 0f);
		play_audio("damage", stoppre: false);
	}

	public void ani_do_fall()
	{
		turn_off_collider();
		animator.Play("fall", 0, 0f);
	}

	public void ani_do_standup()
	{
		turn_off_collider();
		animator.CrossFade("standup", 0.05f, 0);
	}

	public void ani_do_dead()
	{
		turn_off_collider();
		animator.Play("dead", 0, 0f);
	}

	public void e_combo()
	{
		attack_combo = 0;
		animator.SetInteger("combo", attack_combo);
		set_direction();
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

	public void e_new_atk()
	{
		set_direction();
	}

	public void e_step()
	{
		if (Time.time - 0.2f > step_time)
		{
			play_audio("step_rock", stoppre: false);
			step_time = Time.time;
		}
	}

	public void e_audio(string sn)
	{
		play_audio(sn, stoppre: false);
	}

	public void play_audio(string an, bool stoppre)
	{
		audio_con.play_audio(an, stoppre);
		last_sound_time = Time.time;
	}

	public void ani_play_intro_ani()
	{
		animator.Play("intro");
	}
}
