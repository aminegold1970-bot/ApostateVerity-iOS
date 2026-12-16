using UnityEngine;

public class cha_move : MonoBehaviour
{
	public float moveSpeed = 2.5f;

	public Camera cam;

	public Transform cha_s;

	private void FixedUpdate()
	{
		Input.GetAxis("Mouse ScrollWheel");
		float axis = Input.GetAxis("Horizontal");
		Input.GetAxis("Vertical");
		Vector3 vector = new Vector3(axis, 0f, 0f);
		base.transform.Translate(vector * moveSpeed * Time.fixedDeltaTime, Space.World);
		if (axis > 0f)
		{
			cha_s.localScale = new Vector3(1f, 1f, 1f);
		}
		else if (axis < 0f)
		{
			cha_s.localScale = new Vector3(-1f, 1f, 1f);
		}
	}
}
