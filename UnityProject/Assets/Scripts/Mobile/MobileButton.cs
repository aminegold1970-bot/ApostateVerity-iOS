using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
	private MobileAction action;

	private Image image;

	private Color normalColor;

	private Color pressedColor;

	private int pointerId = -1;

	public void Configure(MobileAction mobileAction, Image targetImage, Color normal, Color pressed)
	{
		action = mobileAction;
		image = targetImage;
		normalColor = normal;
		pressedColor = pressed;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (pointerId != -1)
		{
			return;
		}
		pointerId = eventData.pointerId;
		if (image != null)
		{
			image.color = pressedColor;
		}
		if (IsHoldAction())
		{
			MobileInput.SetHold(action, held: true);
		}
		else
		{
			MobileInput.Queue(action);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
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

	private void ResetButton()
	{
		pointerId = -1;
		if (image != null)
		{
			image.color = normalColor;
		}
		if (IsHoldAction())
		{
			MobileInput.SetHold(action, held: false);
		}
	}
}
