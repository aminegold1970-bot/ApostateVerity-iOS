using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class MobileLayoutItemData
{
	public string id;

	public float x;

	public float y;

	public float scale = 1f;
}

[Serializable]
public class MobileLayoutData
{
	public List<MobileLayoutItemData> items = new List<MobileLayoutItemData>();
}

/// <summary>
/// In-game touch layout editor opened from "Edit Buttons" in the pause menu.
/// Widgets registered here can be dragged around the safe area and resized
/// with the - / + controls; the layout is stored as JSON in PlayerPrefs.
/// </summary>
public class MobileLayoutEditor : MonoBehaviour
{
	public const string PrefsKey = "ApostateVerity.MobileLayout.v1";

	private const float MinScale = 0.6f;

	private const float MaxScale = 1.8f;

	private const float ScaleStep = 0.1f;

	private const float SelectionPadding = 24f;

	private class Entry
	{
		public MobileEditableItem item;

		public RectTransform rect;

		public Vector2 defaultPosition;

		public float defaultScale = 1f;
	}

	public static MobileLayoutEditor Instance { get; private set; }

	private RectTransform rootRect;

	private Font font;

	private readonly List<Entry> entries = new List<Entry>();

	private readonly Vector3[] cornerBuffer = new Vector3[4];

	private MobileLayoutData savedData = new MobileLayoutData();

	private bool loaded;

	private bool editing;

	private Action onClosed;

	private MobileEditableItem selected;

	private RectTransform ringRect;

	private Image ringImage;

	private Text scaleText;

	private Text hintText;

	private MobileEditableItem dragItem;

	private RectTransform dragRect;

	private int dragPointerId = -1;

	private Vector2 dragStartAnchored;

	private Vector2 dragStartLocal;

	private bool dragStartValid;

	public static bool Editing
	{
		get
		{
			return Instance != null && Instance.editing;
		}
	}

	private void Awake()
	{
		Instance = this;
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	public void Initialize(RectTransform editorRoot, Font uiFont)
	{
		rootRect = editorRoot;
		font = uiFont;
		BuildBar();
		if (editorRoot != null)
		{
			editorRoot.gameObject.SetActive(false);
		}
	}

	public void Register(MobileEditableItem item)
	{
		if (item == null)
		{
			return;
		}
		RectTransform rect = item.transform as RectTransform;
		if (rect == null)
		{
			return;
		}
		LoadIfNeeded();
		Entry entry = new Entry();
		entry.item = item;
		entry.rect = rect;
		entry.defaultPosition = rect.anchoredPosition;
		entry.defaultScale = 1f;
		entries.Add(entry);

		MobileLayoutItemData data = FindSaved(item.id);
		if (data != null)
		{
			float scale = data.scale;
			if (scale <= 0f)
			{
				scale = 1f;
			}
			scale = Mathf.Clamp(scale, MinScale, MaxScale);
			rect.anchoredPosition = new Vector2(data.x, data.y);
			rect.localScale = new Vector3(scale, scale, 1f);
		}
	}

	public void Open(string initialId, Action closedCallback)
	{
		LoadIfNeeded();
		onClosed = closedCallback;
		editing = true;
		dragItem = null;
		dragRect = null;
		dragPointerId = -1;
		dragStartValid = false;
		if (rootRect != null)
		{
			rootRect.gameObject.SetActive(true);
		}
		SelectById(initialId);
	}

	public void Close()
	{
		if (!editing)
		{
			return;
		}
		FinishDrag();
		editing = false;
		selected = null;
		if (ringRect != null)
		{
			ringRect.gameObject.SetActive(false);
		}
		if (rootRect != null)
		{
			rootRect.gameObject.SetActive(false);
		}
		SaveAll();
		Action callback = onClosed;
		onClosed = null;
		if (callback != null)
		{
			callback();
		}
	}

	/// <summary>Stops editing without invoking the Done callback (scene changes).</summary>
	public void Cancel()
	{
		FinishDrag();
		editing = false;
		selected = null;
		onClosed = null;
		if (ringRect != null)
		{
			ringRect.gameObject.SetActive(false);
		}
		if (rootRect != null)
		{
			rootRect.gameObject.SetActive(false);
		}
	}

	public void BeginDrag(MobileEditableItem item, PointerEventData eventData)
	{
		if (!editing || item == null || eventData == null)
		{
			return;
		}
		Select(item);
		Entry entry = FindEntry(item);
		if (entry == null || entry.rect == null)
		{
			return;
		}
		dragItem = item;
		dragRect = entry.rect;
		dragPointerId = eventData.pointerId;
		dragStartAnchored = entry.rect.anchoredPosition;
		dragStartValid = TryGetLocalPoint(eventData, out dragStartLocal);
	}

	public void Drag(PointerEventData eventData)
	{
		if (!editing || dragItem == null || dragRect == null || eventData == null)
		{
			return;
		}
		if (dragPointerId != -1 && eventData.pointerId != dragPointerId)
		{
			return;
		}
		if (!dragStartValid)
		{
			return;
		}
		Vector2 local;
		if (!TryGetLocalPoint(eventData, out local))
		{
			return;
		}
		Vector2 position = dragStartAnchored + (local - dragStartLocal);
		position = ClampToParent(dragRect, position);
		dragRect.anchoredPosition = position;
		UpdateRing();
	}

	public void EndDrag(PointerEventData eventData)
	{
		if (dragItem == null)
		{
			return;
		}
		if (eventData != null && dragPointerId != -1 && eventData.pointerId != dragPointerId)
		{
			return;
		}
		FinishDrag();
	}

	private void FinishDrag()
	{
		if (dragItem == null)
		{
			dragPointerId = -1;
			dragStartValid = false;
			return;
		}
		Entry entry = FindEntry(dragItem);
		if (entry != null)
		{
			StoreEntry(entry);
			SaveAll();
		}
		dragItem = null;
		dragRect = null;
		dragPointerId = -1;
		dragStartValid = false;
	}

	private void Update()
	{
		if (!editing)
		{
			return;
		}
		UpdateRing();
		if (ringRect != null && ringImage != null && ringRect.gameObject.activeSelf)
		{
			Color color = ringImage.color;
			color.a = 0.74f + 0.22f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.4f));
			ringImage.color = color;
		}
	}

	private void BuildBar()
	{
		ringRect = NewRect("SelectionRing", rootRect);
		ringRect.anchorMin = new Vector2(0.5f, 0.5f);
		ringRect.anchorMax = new Vector2(0.5f, 0.5f);
		ringRect.pivot = new Vector2(0.5f, 0.5f);
		ringRect.anchoredPosition = Vector2.zero;
		ringRect.sizeDelta = new Vector2(180f, 180f);
		ringImage = ringRect.gameObject.AddComponent<Image>();
		ringImage.sprite = MobileControls.GetFrameSprite();
		ringImage.color = new Color(0.96f, 0.93f, 0.85f, 0.92f);
		ringImage.raycastTarget = false;
		ringRect.gameObject.SetActive(false);

		RectTransform bar = NewRect("Bar", rootRect);
		bar.anchorMin = new Vector2(0.5f, 1f);
		bar.anchorMax = new Vector2(0.5f, 1f);
		bar.pivot = new Vector2(0.5f, 1f);
		bar.anchoredPosition = new Vector2(0f, -14f);
		bar.sizeDelta = new Vector2(624f, 58f);
		Image barImage = bar.gameObject.AddComponent<Image>();
		barImage.color = new Color(0.035f, 0.035f, 0.045f, 0.93f);
		barImage.raycastTarget = true;

		CreateRule(bar, 28f);
		CreateRule(bar, -28f);

		CreateBarButton(bar, "ScaleDown", "-", new Vector2(-274f, 0f), new Vector2(50f, 42f), 26, DecreaseScale);
		scaleText = CreateLabel(bar, "ScaleValue", "100%", new Vector2(-206f, 0f), new Vector2(72f, 42f), 18, TextAnchor.MiddleCenter, MobileUiStyle.Bone);
		CreateBarButton(bar, "ScaleUp", "+", new Vector2(-138f, 0f), new Vector2(50f, 42f), 26, IncreaseScale);
		CreateBarButton(bar, "Reset", "RESET", new Vector2(-10f, 0f), new Vector2(104f, 42f), 15, ResetAll);
		CreateBarButton(bar, "Done", "DONE", new Vector2(238f, 0f), new Vector2(112f, 42f), 17, Close);

		hintText = CreateLabel(rootRect, "Hint", "TAP A BUTTON TO SELECT", new Vector2(0f, 268f), new Vector2(760f, 26f), 15, TextAnchor.MiddleCenter, new Color(0.94f, 0.92f, 0.87f, 0.88f));
	}

	private void CreateRule(RectTransform bar, float y)
	{
		RectTransform rule = NewRect("Rule", bar);
		rule.anchorMin = new Vector2(0f, 0.5f);
		rule.anchorMax = new Vector2(1f, 0.5f);
		rule.pivot = new Vector2(0.5f, 0.5f);
		rule.anchoredPosition = new Vector2(0f, y);
		rule.sizeDelta = new Vector2(-10f, 1.5f);
		Image image = rule.gameObject.AddComponent<Image>();
		image.color = new Color(0.82f, 0.8f, 0.75f, 0.45f);
		image.raycastTarget = false;
	}

	private void CreateBarButton(RectTransform bar, string name, string content, Vector2 anchoredPos, Vector2 size, int fontSize, UnityAction onClick)
	{
		RectTransform rect = NewRect(name, bar);
		rect.anchorMin = new Vector2(0.5f, 0.5f);
		rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = anchoredPos;
		rect.sizeDelta = size;
		Image image = rect.gameObject.AddComponent<Image>();
		image.color = Color.white;
		image.raycastTarget = true;
		Outline outline = rect.gameObject.AddComponent<Outline>();
		outline.effectColor = new Color(0.82f, 0.8f, 0.75f, 0.5f);
		outline.effectDistance = new Vector2(1f, -1f);

		RectTransform textRect = NewRect("Label", rect);
		textRect.anchorMin = Vector2.zero;
		textRect.anchorMax = Vector2.one;
		textRect.offsetMin = Vector2.zero;
		textRect.offsetMax = Vector2.zero;
		Text text = textRect.gameObject.AddComponent<Text>();
		text.font = font;
		text.text = content;
		text.alignment = TextAnchor.MiddleCenter;
		text.fontSize = fontSize;
		text.fontStyle = FontStyle.Normal;
		text.color = MobileUiStyle.ButtonTextNormal;
		text.raycastTarget = false;
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;

		Button button = rect.gameObject.AddComponent<Button>();
		button.targetGraphic = image;
		button.transition = Selectable.Transition.ColorTint;
		ColorBlock colors = button.colors;
		colors.normalColor = new Color(0.1f, 0.1f, 0.115f, 0.96f);
		colors.highlightedColor = new Color(0.2f, 0.195f, 0.205f, 0.98f);
		colors.pressedColor = new Color(0.34f, 0.33f, 0.33f, 1f);
		colors.selectedColor = colors.normalColor;
		colors.disabledColor = new Color(0.1f, 0.1f, 0.1f, 0.5f);
		colors.colorMultiplier = 1f;
		colors.fadeDuration = 0.08f;
		button.colors = colors;
		Navigation navigation = button.navigation;
		navigation.mode = Navigation.Mode.None;
		button.navigation = navigation;
		button.onClick.AddListener(onClick);
	}

	private Text CreateLabel(Transform parent, string name, string content, Vector2 anchoredPos, Vector2 size, int fontSize, TextAnchor alignment, Color color)
	{
		RectTransform rect = NewRect(name, parent);
		rect.anchorMin = new Vector2(0.5f, 0.5f);
		rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = anchoredPos;
		rect.sizeDelta = size;
		Text text = rect.gameObject.AddComponent<Text>();
		text.font = font;
		text.text = content;
		text.alignment = alignment;
		text.fontSize = fontSize;
		text.fontStyle = FontStyle.Normal;
		text.color = color;
		text.raycastTarget = false;
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		Outline outline = rect.gameObject.AddComponent<Outline>();
		outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
		outline.effectDistance = new Vector2(1f, -1f);
		return text;
	}

	private static RectTransform NewRect(string name, Transform parent)
	{
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		return go.GetComponent<RectTransform>();
	}

	private void SelectById(string id)
	{
		Entry match = null;
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries[i].item != null && entries[i].item.id == id)
			{
				match = entries[i];
				break;
			}
		}
		if (match == null && entries.Count > 0)
		{
			match = entries[0];
		}
		if (match != null)
		{
			Select(match.item);
		}
		else
		{
			UpdateBar();
			UpdateRing();
		}
	}

	private void Select(MobileEditableItem item)
	{
		selected = item;
		UpdateBar();
		UpdateRing();
	}

	private Entry FindEntry(MobileEditableItem item)
	{
		if (item == null)
		{
			return null;
		}
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries[i].item == item)
			{
				return entries[i];
			}
		}
		return null;
	}

	private void UpdateBar()
	{
		Entry entry = FindEntry(selected);
		if (entry == null || entry.rect == null)
		{
			if (scaleText != null)
			{
				scaleText.text = "100%";
			}
			if (hintText != null)
			{
				hintText.text = "TAP A BUTTON TO SELECT";
			}
			return;
		}
		float scale = Mathf.Abs(entry.rect.localScale.x);
		if (scale <= 0f)
		{
			scale = 1f;
		}
		if (scaleText != null)
		{
			scaleText.text = Mathf.RoundToInt(scale * 100f) + "%";
		}
		if (hintText != null)
		{
			string label = string.IsNullOrEmpty(entry.item.displayName) ? entry.item.id : entry.item.displayName;
			hintText.text = label + "  |  DRAG TO MOVE  |  - / + RESIZE  |  RESET RESTORES ALL";
		}
	}

	private void UpdateRing()
	{
		if (ringRect == null)
		{
			return;
		}
		Entry entry = FindEntry(selected);
		if (entry == null || entry.rect == null || rootRect == null)
		{
			if (ringRect.gameObject.activeSelf)
			{
				ringRect.gameObject.SetActive(false);
			}
			return;
		}
		entry.rect.GetWorldCorners(cornerBuffer);
		Vector3 min = rootRect.InverseTransformPoint(cornerBuffer[0]);
		Vector3 max = min;
		for (int i = 1; i < cornerBuffer.Length; i++)
		{
			Vector3 local = rootRect.InverseTransformPoint(cornerBuffer[i]);
			min = Vector3.Min(min, local);
			max = Vector3.Max(max, local);
		}
		Vector3 center = (min + max) * 0.5f;
		Vector3 size = max - min;
		ringRect.anchoredPosition = new Vector2(center.x, center.y);
		ringRect.sizeDelta = new Vector2(size.x + SelectionPadding, size.y + SelectionPadding);
		if (!ringRect.gameObject.activeSelf)
		{
			ringRect.gameObject.SetActive(true);
		}
	}

	private void IncreaseScale()
	{
		ChangeScale(ScaleStep);
	}

	private void DecreaseScale()
	{
		ChangeScale(0f - ScaleStep);
	}

	private void ChangeScale(float delta)
	{
		if (!editing)
		{
			return;
		}
		Entry entry = FindEntry(selected);
		if (entry == null || entry.rect == null)
		{
			return;
		}
		float current = Mathf.Abs(entry.rect.localScale.x);
		if (current <= 0f)
		{
			current = 1f;
		}
		float next = Mathf.Clamp(Mathf.Round((current + delta) * 10f) / 10f, MinScale, MaxScale);
		entry.rect.localScale = new Vector3(next, next, 1f);
		entry.rect.anchoredPosition = ClampToParent(entry.rect, entry.rect.anchoredPosition);
		UpdateBar();
		UpdateRing();
		StoreEntry(entry);
		SaveAll();
	}

	private void ResetAll()
	{
		if (!editing)
		{
			return;
		}
		FinishDrag();
		for (int i = 0; i < entries.Count; i++)
		{
			Entry entry = entries[i];
			if (entry == null || entry.rect == null)
			{
				continue;
			}
			entry.rect.anchoredPosition = entry.defaultPosition;
			entry.rect.localScale = new Vector3(entry.defaultScale, entry.defaultScale, 1f);
		}
		savedData = new MobileLayoutData();
		SaveAll();
		UpdateBar();
		UpdateRing();
	}

	private Vector2 ClampToParent(RectTransform rect, Vector2 position)
	{
		if (rect == null)
		{
			return position;
		}
		RectTransform parent = rect.parent as RectTransform;
		if (parent == null)
		{
			return position;
		}
		Rect parentRect = parent.rect;
		if (parentRect.width <= 0f || parentRect.height <= 0f)
		{
			return position;
		}
		float scale = Mathf.Abs(rect.localScale.x);
		float halfWidth = rect.rect.width * 0.5f * scale;
		float halfHeight = rect.rect.height * 0.5f * scale;
		Vector2 anchor = rect.anchorMin;
		float anchorX = Mathf.Lerp(parentRect.xMin, parentRect.xMax, anchor.x);
		float anchorY = Mathf.Lerp(parentRect.yMin, parentRect.yMax, anchor.y);
		float minX = parentRect.xMin + halfWidth - anchorX;
		float maxX = parentRect.xMax - halfWidth - anchorX;
		float minY = parentRect.yMin + halfHeight - anchorY;
		float maxY = parentRect.yMax - halfHeight - anchorY;
		position.x = (minX <= maxX) ? Mathf.Clamp(position.x, minX, maxX) : Mathf.Clamp(position.x, maxX, minX);
		position.y = (minY <= maxY) ? Mathf.Clamp(position.y, minY, maxY) : Mathf.Clamp(position.y, maxY, minY);
		return position;
	}

	private bool TryGetLocalPoint(PointerEventData eventData, out Vector2 local)
	{
		local = Vector2.zero;
		if (dragRect == null || eventData == null)
		{
			return false;
		}
		RectTransform parent = dragRect.parent as RectTransform;
		if (parent == null)
		{
			return false;
		}
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position, eventData.pressEventCamera, out local);
	}

	private void LoadIfNeeded()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		savedData = new MobileLayoutData();
		string json = PlayerPrefs.GetString(PrefsKey, string.Empty);
		if (string.IsNullOrEmpty(json))
		{
			return;
		}
		try
		{
			MobileLayoutData parsed = JsonUtility.FromJson<MobileLayoutData>(json);
			if (parsed != null && parsed.items != null)
			{
				savedData = parsed;
			}
		}
		catch (Exception)
		{
			savedData = new MobileLayoutData();
		}
	}

	private MobileLayoutItemData FindSaved(string id)
	{
		LoadIfNeeded();
		for (int i = 0; i < savedData.items.Count; i++)
		{
			MobileLayoutItemData data = savedData.items[i];
			if (data != null && data.id == id)
			{
				return data;
			}
		}
		return null;
	}

	private MobileLayoutItemData GetOrCreateSaved(string id)
	{
		MobileLayoutItemData data = FindSaved(id);
		if (data == null)
		{
			data = new MobileLayoutItemData();
			data.id = id;
			data.scale = 1f;
			savedData.items.Add(data);
		}
		return data;
	}

	private void StoreEntry(Entry entry)
	{
		if (entry == null || entry.item == null || entry.rect == null)
		{
			return;
		}
		MobileLayoutItemData data = GetOrCreateSaved(entry.item.id);
		Vector2 position = entry.rect.anchoredPosition;
		data.x = position.x;
		data.y = position.y;
		data.scale = Mathf.Abs(entry.rect.localScale.x);
	}

	private void SaveAll()
	{
		LoadIfNeeded();
		PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(savedData));
		PlayerPrefs.Save();
	}
}
