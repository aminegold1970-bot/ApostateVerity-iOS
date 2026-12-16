using UnityEngine;
using UnityEngine.Events;

public abstract class LocalizedComponent : MonoBehaviour
{
	public string localizedCode;

	[Space]
	public string localizedColumnName = "CONTENT";

	protected UnityAction onChangeAction;

	protected abstract void Start();

	protected abstract void UpdateContent();

	private void OnDestroy()
	{
		if ((bool)LocalizationManager.Instance)
		{
			LocalizationManager.Instance.RemoveFunctionFromChangeEvent(onChangeAction);
		}
	}
}
