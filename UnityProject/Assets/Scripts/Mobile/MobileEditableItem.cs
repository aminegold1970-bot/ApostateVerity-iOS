using UnityEngine;

/// <summary>
/// Marks a touch HUD widget (joystick or action button) as movable and
/// resizable from the "Edit Buttons" layout editor. The id is the stable key
/// used to persist the layout, displayName is shown in the editor bar.
/// </summary>
public class MobileEditableItem : MonoBehaviour
{
	public string id;

	public string displayName;
}
