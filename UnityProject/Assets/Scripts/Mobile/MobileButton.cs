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

	private Graphic glyph;

	private Color normalGlyphColor;

	private Color pressedGlyphColor;

	private bool hasFrame;

	private bool hasGlyph;

	private int pointerId = -1;

	public void Configure(MobileAction mobileAction, Image targetImage, Color normal, Color pressed)
	{
		Configure(mobileAction, targetImage, normal, pressed, null, Color.white, Color.white, null, Color.white, Color.white);
	}

	public void Configure(MobileAction mobileAction, Image targetImage, Color normal, Color pressed, Image targetFrame, Color normalFrame, Color pressedFrame, Graphic targetGlyph, Color normalGlyph, Color pressedGlyph)
	{
		action = mobileAction;
		image = targetImage;
		normalColor = normal;
		pressedColor = pressed;
		frame = targetFrame;
		hasFrame = frame != null;
		normalFrameColor = normalFrame;
		pressedFrameColor = pressedFrame;
		glyph = targetGlyph;
		hasGlyph = glyph != null;
		normalGlyphColor = normalGlyph;
		pressedGlyphColor = pressedGlyph;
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
		if (hasGlyph)
		{
			glyph.color = pressed ? pressedGlyphColor : normalGlyphColor;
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
