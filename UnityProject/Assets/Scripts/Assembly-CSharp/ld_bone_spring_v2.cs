using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class ld_bone_spring_v2 : MonoBehaviour
{
	[Serializable]
	public class joints
	{
		public Transform bone;

		public Vector3 local_aim_axis;

		public float bone_length;

		public Vector3 local_cache_pos;

		public Quaternion initialLocalRotation;

		public Vector3 cur_pos;

		public Vector3 prev_pos;

		public Vector3 velocity;
	}

	[Header("Spring Settings")]
	[Range(0f, 100f)]
	public float spring_pow = 100f;

	[Range(0f, 1f)]
	public float damping = 0.2f;

	[Range(0f, 100f)]
	public float stiffness = 20f;

	public bool lock_axis_z = true;

	[Header("Constraints")]
	public float gravityMultiplier = 1f;

	[Range(0f, 180f)]
	public float maxAngle = 60f;

	[Header("Collision")]
	public CapsuleCollider[] colliders;

	[Header("General Settings")]
	[Range(0f, 1f)]
	public float animationBlend;

	public List<joints> all_bones = new List<joints>();

	public bool applyWind;

	[Range(0f, 5f)]
	public float windMultiplier = 1f;

	public WindZone[] sceneWindZones;

	public float windrandom;

	private void Start()
	{
		windrandom = UnityEngine.Random.Range(0f, 1.6f);
		get_all_bones();
		sceneWindZones = UnityEngine.Object.FindObjectsByType<WindZone>(FindObjectsSortMode.None);
	}

	[ContextMenu("Reset Bones")]
	public void get_all_bones()
	{
		all_bones = new List<joints>();
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform != base.transform && transform.parent != null)
			{
				joints joints2 = new joints();
				joints2.bone = transform;
				joints2.initialLocalRotation = transform.localRotation;
				joints2.bone_length = 0.3f;
				joints2.local_cache_pos = transform.localPosition + transform.localRotation * Vector3.right * joints2.bone_length;
				joints2.cur_pos = transform.position;
				all_bones.Add(joints2);
			}
		}
	}

	private void FixedUpdate()
	{
		if (all_bones == null)
		{
			return;
		}
		Vector3 vector = Vector3.down * gravityMultiplier;
		Vector3 vector2 = (applyWind ? CalculateWindForce() : Vector3.zero);
		for (int i = 0; i < all_bones.Count; i++)
		{
			joints joints2 = all_bones[i];
			Vector3 position = joints2.bone.position;
			Vector3 vector3 = joints2.bone.parent.TransformPoint(joints2.local_cache_pos);
			Vector3 b = (vector3 - joints2.cur_pos) * spring_pow;
			b += vector;
			b += vector2 * windMultiplier;
			joints2.velocity = Vector3.Lerp(joints2.velocity, b, Time.fixedDeltaTime * stiffness);
			joints2.cur_pos += joints2.velocity * Time.fixedDeltaTime * (1f - damping);
			joints2.cur_pos = position + (joints2.cur_pos - position).normalized * joints2.bone_length;
			if (lock_axis_z)
			{
				joints2.cur_pos.z = position.z;
			}
			ResolveCollisions(joints2);
			Vector3 normalized = (vector3 - position).normalized;
			Vector3 normalized2 = (joints2.cur_pos - position).normalized;
			if (Vector3.Angle(normalized, normalized2) > maxAngle)
			{
				normalized2 = Vector3.RotateTowards(normalized, normalized2, maxAngle * (MathF.PI / 180f), 0f);
				joints2.cur_pos = position + normalized2 * joints2.bone_length;
			}
		}
	}

	private void LateUpdate()
	{
		for (int i = 0; i < all_bones.Count; i++)
		{
			joints joints2 = all_bones[i];
			joints2.bone.localRotation = joints2.initialLocalRotation;
			if (lock_axis_z)
			{
				joints2.cur_pos.z = joints2.bone.position.z;
			}
			Vector3 position = joints2.bone.position;
			Vector3 normalized = (joints2.bone.parent.TransformPoint(joints2.local_cache_pos) - position).normalized;
			Vector3 normalized2 = (joints2.cur_pos - position).normalized;
			Quaternion quaternion = Quaternion.FromToRotation(normalized, normalized2);
			joints2.bone.rotation = Quaternion.Slerp(quaternion * joints2.bone.rotation, joints2.bone.rotation, animationBlend);
		}
	}

	private Vector3 CalculateWindForce()
	{
		Vector3 zero = Vector3.zero;
		if (sceneWindZones == null || sceneWindZones.Length == 0)
		{
			return zero;
		}
		WindZone[] array = sceneWindZones;
		foreach (WindZone windZone in array)
		{
			if (!windZone.gameObject.activeInHierarchy)
			{
				continue;
			}
			Vector3 forward = windZone.transform.forward;
			float windMain = windZone.windMain;
			float time = Time.time;
			float num = Mathf.Sin((time + windrandom) * windZone.windPulseFrequency) * windZone.windPulseMagnitude;
			float num2 = Mathf.PerlinNoise((time + windrandom) * 0.5f, 0f) * windZone.windTurbulence;
			float num3 = windMain + num + num2;
			if (windZone.mode == WindZoneMode.Directional)
			{
				zero += forward * num3;
				continue;
			}
			Vector3 vector = base.transform.position - windZone.transform.position;
			float magnitude = vector.magnitude;
			if (magnitude < windZone.radius)
			{
				float num4 = 1f - magnitude / windZone.radius;
				zero += vector.normalized * num3 * num4;
			}
		}
		return zero;
	}

	private void ResolveCollisions(joints j)
	{
		CapsuleCollider[] array = colliders;
		foreach (CapsuleCollider capsuleCollider in array)
		{
			if (!(capsuleCollider == null) && capsuleCollider.enabled)
			{
				Vector3 vector = ClosestPointOnCapsule(capsuleCollider, j.cur_pos);
				float num = capsuleCollider.radius * Mathf.Max(capsuleCollider.transform.lossyScale.x, capsuleCollider.transform.lossyScale.z);
				if (Vector3.Distance(j.cur_pos, vector) < num)
				{
					Vector3 normalized = (j.cur_pos - vector).normalized;
					j.cur_pos = vector + normalized * num;
					j.velocity *= 0.5f;
				}
			}
		}
	}

	private Vector3 ClosestPointOnCapsule(CapsuleCollider capsule, Vector3 point)
	{
		float num = Mathf.Max(0f, capsule.height * 0.5f - capsule.radius);
		Vector3 vector = Vector3.up;
		if (capsule.direction == 0)
		{
			vector = Vector3.right;
		}
		if (capsule.direction == 2)
		{
			vector = Vector3.forward;
		}
		Vector3 vector2 = capsule.transform.rotation * vector;
		Vector3 vector3 = capsule.transform.position + vector2 * num * capsule.transform.lossyScale.y;
		Vector3 vector4 = capsule.transform.position - vector2 * num * capsule.transform.lossyScale.y - vector3;
		float num2 = Mathf.Clamp01(Vector3.Dot(point - vector3, vector4) / Vector3.Dot(vector4, vector4));
		return vector3 + num2 * vector4;
	}

	private void OnDrawGizmos()
	{
		if (all_bones == null)
		{
			return;
		}
		foreach (joints all_bone in all_bones)
		{
			if (!(all_bone?.bone == null))
			{
				Gizmos.color = Color.cyan;
				Gizmos.DrawWireSphere(all_bone.cur_pos, 0.02f);
				Gizmos.DrawLine(all_bone.bone.position, all_bone.cur_pos);
			}
		}
	}
}
