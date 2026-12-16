using UnityEngine;
using UnityEngine.EventSystems;

public class selecthandler : MonoBehaviour, ISelectHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IDeselectHandler
{
	public RectTransform button_mark;

	public void OnSelect(BaseEventData eventData)
	{
		if ((bool)button_mark)
		{
			button_mark.gameObject.SetActive(value: true);
			button_mark.anchoredPosition = base.gameObject.GetComponent<RectTransform>().anchoredPosition;
		}
		audio_manager.am.play_audio_ui("select");
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if ((bool)button_mark)
		{
			button_mark.gameObject.SetActive(value: true);
			button_mark.anchoredPosition = base.gameObject.GetComponent<RectTransform>().anchoredPosition;
		}
		EventSystem.current.SetSelectedGameObject(base.gameObject);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (EventSystem.current.currentSelectedGameObject != base.gameObject && (bool)button_mark)
		{
			button_mark.gameObject.SetActive(value: false);
		}
	}

	public void OnDeselect(BaseEventData eventData)
	{
		if ((bool)button_mark)
		{
			button_mark.gameObject.SetActive(value: false);
		}
	}
}
