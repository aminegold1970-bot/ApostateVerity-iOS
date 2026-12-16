using UnityEngine;

public class cha_physic : MonoBehaviour
{
	public bool isSideScroller;

	public float gravity = 14f;

	public Rigidbody rb;

	public float check_height = 1f;

	public float check_radius = 0.27f;

	public LayerMask walk_layer;

	public Vector3 move_vec;

	public Vector3 push_vec;

	public Vector3 adjust_velocity;

	public Vector3 main_velocity;

	public Vector3 ani_velocity;

	public float ignore_ani_time;

	public float use_gravity_time;

	public bool is_ground;

	public float ground_dis;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		if (!rb)
		{
			return;
		}
		check_ground();
		main_velocity.y = Mathf.Lerp(main_velocity.y, rb.velocity.y, Time.fixedDeltaTime * 5f);
		adjust_velocity = Vector3.zero;
		if (ground_dis < check_height + 0.05f)
		{
			if (check_height - ground_dis > 0.05f)
			{
				main_velocity.y = 0f;
			}
			adjust_velocity = Vector3.up * Mathf.Clamp(check_height - ground_dis, -0.05f, 0.08f) * 70f;
		}
		else if (main_velocity.y > -25f)
		{
			main_velocity.y -= gravity * Time.fixedDeltaTime;
		}
		main_velocity.x = move_vec.x;
		if (!isSideScroller)
		{
			main_velocity.z = move_vec.z;
		}
		push_vec = Vector3.Lerp(push_vec, Vector3.zero, Time.fixedDeltaTime * 5f);
		if (ani_velocity != Vector3.zero && Time.time > ignore_ani_time)
		{
			rb.velocity = ani_velocity;
			if (Time.time < use_gravity_time)
			{
				ani_velocity.y = main_velocity.y + adjust_velocity.y;
				rb.velocity = ani_velocity;
			}
		}
		else
		{
			rb.velocity = main_velocity + push_vec + adjust_velocity;
		}
	}

	public void check_ground()
	{
		is_ground = false;
		ground_dis = 999f;
		if (Physics.SphereCast(base.transform.position + Vector3.up * (check_height + check_radius), check_radius, -Vector3.up, out var hitInfo, 10f, walk_layer))
		{
			ground_dis = hitInfo.distance;
			if (hitInfo.distance > check_height + 0.05f)
			{
				is_ground = false;
			}
			else
			{
				is_ground = true;
			}
		}
	}
}
