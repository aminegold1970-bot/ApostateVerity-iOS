using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
	private MobileAction action;

	private Image image;

	private Color normalColor;

	private Color pressedColor;

	private Image frame;

	private Color normalFrameColor;

	private Color pressedFrameColor;

	private Text label;

	private Color normalLabelColor;

	private Color pressedLabelColor;

	private bool hasFrame;

	private bool hasLabel;

	private int pointerId = -1;

	public void Configure(MobileAction mobileAction, Image targetImage, Color normal, Color pressed)
	{
		Configure(mobileAction, targetImage, normal, pressed, null, Color.white, Color.white, null, Color.white, Color.white);
	}

	public void Configure(MobileAction mobileAction, Image targetImage, Color normal, Color pressed, Image targetFrame, Color normalFrame, Color pressedFrame, Text targetLabel, Color normalLabel, Color pressedLabel)
	{
		action = mobileAction;
		image = targetImage;
		normalColor = normal;
		pressedColor = pressed;
		frame = targetFrame;
		hasFrame = frame != null;
		normalFrameColor = normalFrame;
		pressedFrameColor = pressedFrame;
		label = targetLabel;
		hasLabel = label != null;
		normalLabelColor = normalLabel;
		pressedLabelColor = pressedLabel;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (MobileLayoutEditor.Editing)
		{
			MobileLayoutEditor editor = MobileLayoutEditor.Instance;
			if (editor != null)
			{
				editor.BeginDrag(GetComponentInParent<MobileEditableItem>(), eventData);
			}
			return;
		}
		if (pointerId != -1)
		{
			return;
		}
		pointerId = eventData.pointerId;
		ApplyPressed(pressed: true);
		if (IsHoldAction())
		{
			MobileInput.SetHold(action, held: true);
		}
		else
		{
			MobileInput.Queue(action);
		}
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
			ResetButton();
		}
	}

	private void OnDisable()
	{
		ResetButton();
	}

	private bool IsHoldAction()
	{
		return action == MobileAction.Defend || action == MobileAction.Heal;
	}

	private void ApplyPressed(bool pressed)
	{
		if (image != null)
		{
			image.color = pressed ? pressedColor : normalColor;
		}
		if (hasFrame)
		{
			frame.color = pressed ? pressedFrameColor : normalFrameColor;
		}
		if (hasLabel)
		{
			label.color = pressed ? pressedLabelColor : normalLabelColor;
		}
	}

	private void ResetButton()
	{
		pointerId = -1;
		ApplyPressed(pressed: false);
		if (IsHoldAction())
		{
			MobileInput.SetHold(action, held: false);
		}
	}
}
