using UnityEngine;

[ExecuteInEditMode]
public class AlignChildrenToLayerSurface : MonoBehaviour
{
	public LayerMask targetLayer = 1;

	public float maxDistance = 100f;

	public void AlignChildren()
	{
		foreach (Transform item in base.transform)
		{
			if (Physics.Raycast(new Ray(item.position + Vector3.up * maxDistance * 0.5f, Vector3.down), out var hitInfo, maxDistance, targetLayer))
			{
				item.position = hitInfo.point;
			}
		}
	}
}
