using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
	private RectTransform area;

	private RectTransform knob;

	private float radius;

	private int pointerId = -1;

	public void Configure(RectTransform areaRect, RectTransform knobRect, float stickRadius)
	{
		area = areaRect;
		knob = knobRect;
		radius = stickRadius;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (MobileLayoutEditor.Editing)
		{
			MobileLayoutEditor editor = MobileLayoutEditor.Instance;
			if (editor != null)
			{
				editor.BeginDrag(GetComponent<MobileEditableItem>(), eventData);
			}
			return;
		}
		if (pointerId != -1)
		{
			return;
		}
		pointerId = eventData.pointerId;
		UpdateStick(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (MobileLayoutEditor.Editing)
		{
			MobileLayoutEditor editor = MobileLayoutEditor.Instance;
			if (editor != null)
			{
				editor.Drag(eventData);
			}
			return;
		}
		if (eventData.pointerId == pointerId)
		{
			UpdateStick(eventData);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (MobileLayoutEditor.Editing)
		{
			MobileLayoutEditor editor = MobileLayoutEditor.Instance;
			if (editor != null)
			{
				editor.EndDrag(eventData);
			}
			return;
		}
		if (eventData.pointerId == pointerId)
		{
			ResetStick();
		}
	}

	private void OnDisable()
	{
		ResetStick();
	}

	private void UpdateStick(PointerEventData eventData)
	{
		Vector2 localPoint;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, eventData.position, eventData.pressEventCamera, out localPoint))
		{
			return;
		}
		Vector2 clamped = Vector2.ClampMagnitude(localPoint, radius);
		knob.anchoredPosition = clamped;
		Vector2 value = clamped / radius;
		if (value.magnitude < 0.16f)
		{
			value = Vector2.zero;
		}
		MobileInput.Move = value;
	}

	private void ResetStick()
	{
		pointerId = -1;
		if (knob != null)
		{
			knob.anchoredPosition = Vector2.zero;
		}
		MobileInput.Move = Vector2.zero;
	}
}
