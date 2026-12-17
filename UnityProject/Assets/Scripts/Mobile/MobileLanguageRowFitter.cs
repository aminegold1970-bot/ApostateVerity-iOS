using UnityEngine;
using UnityEngine.UI;

public class MobileLanguageRowFitter : MonoBehaviour
{
	private const float Gap = 4.5f;

	private Text label;

	private Text colon;

	private Text value;

	private string lastLabel;

	private string lastValue;

	public void Bind(Text labelText, Text colonText, Text valueText)
	{
		label = labelText;
		colon = colonText;
		value = valueText;
		if (label != null)
		{
			label.alignment = TextAnchor.MiddleRight;
		}
		if (colon != null)
		{
			colon.alignment = TextAnchor.MiddleCenter;
		}
		if (value != null)
		{
			value.alignment = TextAnchor.MiddleLeft;
		}
		Fit();
	}

	private void LateUpdate()
	{
		if (label == null || colon == null || value == null)
		{
			return;
		}
		if (label.text != lastLabel || value.text != lastValue)
		{
			Fit();
		}
	}

	private void Fit()
	{
		float labelWidth = Mathf.Max(label.preferredWidth, 1f);
		float colonWidth = Mathf.Max(colon.preferredWidth, 1f);
		float valueWidth = Mathf.Max(value.preferredWidth, 1f);
		float total = labelWidth + colonWidth + valueWidth + Gap * 2f;
		float cursor = total * -0.5f;
		Place(label, cursor + labelWidth * 0.5f, labelWidth + 8f);
		cursor += labelWidth + Gap;
		Place(colon, cursor + colonWidth * 0.5f, colonWidth + 8f);
		cursor += colonWidth + Gap;
		Place(value, cursor + valueWidth * 0.5f, valueWidth + 8f);
		lastLabel = label.text;
		lastValue = value.text;
	}

	private static void Place(Text text, float centerX, float width)
	{
		RectTransform rect = text.rectTransform;
		rect.anchorMin = new Vector2(0.5f, 0.5f);
		rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = new Vector2(centerX, 0f);
		rect.sizeDelta = new Vector2(width, 30f);
	}
}
