using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstancedGridRenderer : MonoBehaviour
{
	[Serializable]
	public class RenderBatch
	{
		public string batchID;

		public bool isVisible;

		public int objectCount;

		public Mesh mesh;

		public Material material;

		public Texture texture;

		[HideInInspector]
		public List<Matrix4x4> matrices;

		[HideInInspector]
		public List<Vector4> colors;

		[HideInInspector]
		public MaterialPropertyBlock propertyBlock;

		public Bounds bounds;

		public RenderBatch()
		{
			matrices = new List<Matrix4x4>();
			colors = new List<Vector4>();
			propertyBlock = new MaterialPropertyBlock();
			bounds = default;
		}
	}

	[Header("Grouping Settings")]
	public float cellSize = 20f;

	[Range(1f, 1023f)]
	public int instanceCountPerBatch = 1000;

	[Header("Debug")]
	public bool showGizmos = true;

	[Header("Runtime Info (Read Only)")]
	public List<RenderBatch> allBatches = new List<RenderBatch>();

	private Camera _mainCamera;

	private Plane[] _cameraFrustumPlanes;

	private bool _hasCached;

	private Dictionary<Sprite, Mesh> _spriteMeshCache = new Dictionary<Sprite, Mesh>();

	private List<Renderer> _disabledRenderers = new List<Renderer>();

	private static readonly int ShaderPropID_Color = Shader.PropertyToID("_Color");

	private static readonly int ShaderPropID_BaseColor = Shader.PropertyToID("_BaseColor");

	private static readonly int ShaderPropID_MainTex = Shader.PropertyToID("_MainTex");

	private static readonly int ShaderPropID_BaseMap = Shader.PropertyToID("_BaseMap");

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(0.2f);
		_mainCamera = Camera.main;
		if (_mainCamera == null)
		{
			_mainCamera = UnityEngine.Object.FindFirstObjectByType<Camera>();
		}
		if (_mainCamera == null)
		{
			Debug.LogWarning("[" + base.name + "] 延迟后仍未找到摄像机，渲染将等待至找到摄像机为止。");
		}
	}

	private void OnEnable()
	{
		if (!_hasCached)
		{
			BuildBatches();
			_hasCached = true;
		}
	}

	private void OnDisable()
	{
		RestoreChildren();
		_hasCached = false;
	}

	private void Update()
	{
		if (_hasCached && !(_mainCamera == null))
		{
			if (_cameraFrustumPlanes == null || _cameraFrustumPlanes.Length < 6)
			{
				_cameraFrustumPlanes = new Plane[6];
			}
			GeometryUtility.CalculateFrustumPlanes(_mainCamera, _cameraFrustumPlanes);
			RenderBatches();
		}
	}

	private void BuildBatches()
	{
		allBatches.Clear();
		_disabledRenderers.Clear();
		Dictionary<int, Dictionary<Vector3Int, List<Renderer>>> dictionary = new Dictionary<int, Dictionary<Vector3Int, List<Renderer>>>();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.gameObject == base.gameObject || !renderer.gameObject.activeInHierarchy)
			{
				continue;
			}
			Mesh mesh = null;
			Material sharedMaterial = renderer.sharedMaterial;
			if (renderer is MeshRenderer)
			{
				MeshFilter component = renderer.GetComponent<MeshFilter>();
				if (component != null)
				{
					mesh = component.sharedMesh;
				}
				if (sharedMaterial != null)
				{
					_ = sharedMaterial.mainTexture;
				}
			}
			else if (renderer is SpriteRenderer spriteRenderer && spriteRenderer.sprite != null)
			{
				mesh = GetSpriteMesh(spriteRenderer.sprite);
				_ = spriteRenderer.sprite.texture;
			}
			if (!(mesh == null) && !(sharedMaterial == null))
			{
				if (!sharedMaterial.enableInstancing)
				{
					sharedMaterial.enableInstancing = true;
				}
				int key = mesh.GetInstanceID() ^ sharedMaterial.GetInstanceID();
				Vector3 position = renderer.transform.position;
				Vector3Int key2 = new Vector3Int(Mathf.FloorToInt(position.x / cellSize), Mathf.FloorToInt(position.y / cellSize), Mathf.FloorToInt(position.z / cellSize));
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = new Dictionary<Vector3Int, List<Renderer>>();
				}
				if (!dictionary[key].ContainsKey(key2))
				{
					dictionary[key][key2] = new List<Renderer>();
				}
				dictionary[key][key2].Add(renderer);
			}
		}
		int num = Mathf.Min(instanceCountPerBatch, 1023);
		foreach (KeyValuePair<int, Dictionary<Vector3Int, List<Renderer>>> item in dictionary)
		{
			foreach (KeyValuePair<Vector3Int, List<Renderer>> item2 in item.Value)
			{
				List<Renderer> value = item2.Value;
				Renderer renderer2 = value[0];
				Mesh mesh2 = ((renderer2 is MeshRenderer meshRenderer) ? meshRenderer.GetComponent<MeshFilter>().sharedMesh : GetSpriteMesh(((SpriteRenderer)renderer2).sprite));
				Texture texture = ((renderer2 is MeshRenderer) ? renderer2.sharedMaterial.mainTexture : ((SpriteRenderer)renderer2).sprite.texture);
				Material sharedMaterial2 = renderer2.sharedMaterial;
				for (int j = 0; j < value.Count; j += num)
				{
					RenderBatch renderBatch = new RenderBatch();
					renderBatch.mesh = mesh2;
					renderBatch.material = sharedMaterial2;
					renderBatch.texture = texture;
					renderBatch.batchID = $"{sharedMaterial2.name}_{item2.Key}_{j / num}";
					int num2 = (renderBatch.objectCount = Mathf.Min(num, value.Count - j));
					Vector3 vector = Vector3.one * float.MaxValue;
					Vector3 vector2 = Vector3.one * float.MinValue;
					for (int k = 0; k < num2; k++)
					{
						Renderer renderer3 = value[j + k];
						renderBatch.matrices.Add(renderer3.transform.localToWorldMatrix);
						Color color = ((renderer3 is SpriteRenderer spriteRenderer2) ? spriteRenderer2.color : Color.white);
						renderBatch.colors.Add(color);
						vector = Vector3.Min(vector, renderer3.bounds.min);
						vector2 = Vector3.Max(vector2, renderer3.bounds.max);
						renderer3.enabled = false;
						_disabledRenderers.Add(renderer3);
					}
					renderBatch.propertyBlock.SetVectorArray(ShaderPropID_Color, renderBatch.colors);
					renderBatch.propertyBlock.SetVectorArray(ShaderPropID_BaseColor, renderBatch.colors);
					if (renderBatch.texture != null)
					{
						renderBatch.propertyBlock.SetTexture(ShaderPropID_MainTex, renderBatch.texture);
						renderBatch.propertyBlock.SetTexture(ShaderPropID_BaseMap, renderBatch.texture);
					}
					renderBatch.bounds.SetMinMax(vector, vector2);
					allBatches.Add(renderBatch);
				}
			}
		}
	}

	private void RenderBatches()
	{
		foreach (RenderBatch allBatch in allBatches)
		{
			allBatch.isVisible = GeometryUtility.TestPlanesAABB(_cameraFrustumPlanes, allBatch.bounds);
			if (allBatch.isVisible)
			{
				Graphics.DrawMeshInstanced(allBatch.mesh, 0, allBatch.material, allBatch.matrices, allBatch.propertyBlock);
			}
		}
	}

	private void RestoreChildren()
	{
		foreach (Renderer disabledRenderer in _disabledRenderers)
		{
			if (disabledRenderer != null)
			{
				disabledRenderer.enabled = true;
			}
		}
		_disabledRenderers.Clear();
		allBatches.Clear();
	}

	private void OnDrawGizmos()
	{
		if (!showGizmos || allBatches == null)
		{
			return;
		}
		foreach (RenderBatch allBatch in allBatches)
		{
			Gizmos.color = (allBatch.isVisible ? Color.green : new Color(1f, 0f, 0f, 0.2f));
			Gizmos.DrawWireCube(allBatch.bounds.center, allBatch.bounds.size);
		}
	}

	private Mesh GetSpriteMesh(Sprite sprite)
	{
		if (_spriteMeshCache.TryGetValue(sprite, out var value))
		{
			return value;
		}
		Mesh mesh = new Mesh
		{
			name = "SpriteInstMesh"
		};
		Vector2[] vertices = sprite.vertices;
		Vector3[] array = new Vector3[vertices.Length];
		for (int i = 0; i < vertices.Length; i++)
		{
			array[i] = vertices[i];
		}
		mesh.vertices = array;
		mesh.uv = sprite.uv;
		int[] array2 = new int[sprite.triangles.Length];
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j] = sprite.triangles[j];
		}
		mesh.triangles = array2;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		_spriteMeshCache[sprite] = mesh;
		return mesh;
	}
}
