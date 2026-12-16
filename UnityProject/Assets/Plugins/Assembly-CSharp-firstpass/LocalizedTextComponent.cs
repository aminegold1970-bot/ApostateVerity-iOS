using UnityEngine.UI;

public class LocalizedTextComponent : LocalizedComponent
{
	private Text textComponent;

	protected override void Start()
	{
		textComponent = GetComponent<Text>();
		onChangeAction = UpdateContent;
		LocalizationManager.Instance.AddFunctionToChangeEvent(onChangeAction);
		UpdateContent();
	}

	protected override void UpdateContent()
	{
		textComponent.text = LocalizationManager.Instance.GetStringFromCode(localizedCode, textComponent.text);
	}
}
