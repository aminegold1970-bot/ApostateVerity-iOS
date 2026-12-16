using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Touch replacement for the left/right keys used by settings_ui. The small
/// arrow graphics around a value row become tappable +/- controls on iOS.
/// </summary>
public class MobileSettingsRowButton : MonoBehaviour, IPointerClickHandler
{
	private settings_ui owner;

	private GameObject row;

	private int delta;

	public void Configure(settings_ui settingsOwner, GameObject targetRow, int valueDelta)
	{
		owner = settingsOwner;
		row = targetRow;
		delta = valueDelta;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (owner == null || row == null)
		{
			return;
		}
		owner.select_mobile_row(row);
		owner.horizontal_value_add(delta);
	}
}
