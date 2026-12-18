using UnityEngine;
using UnityEngine.UI;

internal static class MobileUiStyle
{
	public static readonly Color Bone = new Color(0.94f, 0.92f, 0.87f, 1f);

	public static readonly Color ButtonFillNormal = new Color(0.075f, 0.075f, 0.085f, 0.86f);

	public static readonly Color ButtonFillPressed = new Color(0.23f, 0.22f, 0.225f, 0.96f);

	public static readonly Color ButtonRimNormal = new Color(0.82f, 0.8f, 0.75f, 0.84f);

	public static readonly Color ButtonRimPressed = new Color(1f, 0.98f, 0.92f, 1f);

	public static readonly Color ButtonTextNormal = new Color(0.94f, 0.92f, 0.86f, 0.96f);

	public static readonly Color ButtonTextPressed = new Color(1f, 0.99f, 0.95f, 1f);

	public static readonly Color JoystickFill = new Color(0.085f, 0.085f, 0.095f, 0.56f);

	public static readonly Color JoystickRim = new Color(0.82f, 0.8f, 0.75f, 0.6f);

	public static readonly Color KnobFill = new Color(0.17f, 0.165f, 0.17f, 0.92f);

	public static readonly Color KnobRim = new Color(0.93f, 0.91f, 0.86f, 0.92f);

	private static Font serifFont;

	public static Font SerifFont
	{
		get
		{
			if (serifFont == null)
			{
				serifFont = LoadSerifFont();
			}
			return serifFont;
		}
	}

	private static Font LoadSerifFont()
	{
		Font font = null;
		try
		{
			font = Font.CreateDynamicFontFromOSFont(new string[6] { "Baskerville-SemiBold", "Baskerville", "Palatino-Bold", "Palatino", "Copperplate", "Times New Roman" }, 32);
		}
		catch
		{
		}
		if (font == null)
		{
			try
			{
				font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			}
			catch
			{
			}
		}
		if (font == null)
		{
			try
			{
				font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			}
			catch
			{
			}
		}
		return font;
	}

	public static bool StyleTitleMenu()
	{
		GameObject menu = GameObject.Find("title_menu");
		if (menu == null)
		{
			return false;
		}
		Transform probe = menu.transform.Find("button_newgame");
		if (probe == null)
		{
			return false;
		}
		if (probe.Find("MobileFrame") != null)
		{
			return true;
		}

		Transform selectMark = menu.transform.Find("select_mark");
		Sprite frameSprite = null;
		if (selectMark != null)
		{
			Image markImage = selectMark.GetComponent<Image>();
			if (markImage != null)
			{
				frameSprite = markImage.sprite;
			}
		}

		string[] rowNames = new string[7] { "button_newgame", "button_load", "button_setting", "button_cien", "button_patreon", "button_language", "button_quit" };
		for (int i = 0; i < rowNames.Length; i++)
		{
			Transform row = menu.transform.Find(rowNames[i]);
			if (row == null)
			{
				continue;
			}
			StyleTitleRow(row, frameSprite);
		}

		Transform languageRow = menu.transform.Find("button_language");
		if (languageRow != null)
		{
			Transform labelTransform = languageRow.Find("Text (Legacy)");
			Transform colonTransform = languageRow.Find("Text (Legacy) (2)");
			Transform valueTransform = languageRow.Find("Text (Legacy) (1)");
			if (labelTransform != null && colonTransform != null && valueTransform != null)
			{
				Text label = labelTransform.GetComponent<Text>();
				Text colon = colonTransform.GetComponent<Text>();
				Text value = valueTransform.GetComponent<Text>();
				if (label != null && colon != null && value != null)
				{
					MobileLanguageRowFitter fitter = languageRow.GetComponent<MobileLanguageRowFitter>();
					if (fitter == null)
					{
						fitter = languageRow.gameObject.AddComponent<MobileLanguageRowFitter>();
					}
					fitter.Bind(label, colon, value);
				}
			}
		}
		return true;
	}

	private static void StyleTitleRow(Transform row, Sprite frameSprite)
	{
		Image rootImage = row.GetComponent<Image>();
		Sprite brushSprite = rootImage != null ? rootImage.sprite : null;

		RectTransform backingRect = CreateRect("MobileBacking", row);
		backingRect.anchorMin = new Vector2(0.5f, 0.5f);
		backingRect.anchorMax = new Vector2(0.5f, 0.5f);
		backingRect.pivot = new Vector2(0.5f, 0.5f);
		backingRect.anchoredPosition = new Vector2(0f, 0f);
		backingRect.sizeDelta = new Vector2(226f, 40f);
		Image backing = backingRect.gameObject.AddComponent<Image>();
		backing.sprite = brushSprite;
		backing.color = new Color(0.02f, 0.02f, 0.026f, 0.55f);
		backing.raycastTarget = false;
		backingRect.SetAsFirstSibling();

		if (frameSprite != null)
		{
			RectTransform frameRect = CreateRect("MobileFrame", row);
			frameRect.anchorMin = new Vector2(0.5f, 0.5f);
			frameRect.anchorMax = new Vector2(0.5f, 0.5f);
			frameRect.pivot = new Vector2(0.5f, 0.5f);
			frameRect.anchoredPosition = new Vector2(0f, 0f);
			frameRect.sizeDelta = new Vector2(228.39612f, 46.1872f);
			Image frameImage = frameRect.gameObject.AddComponent<Image>();
			frameImage.sprite = frameSprite;
			frameImage.type = Image.Type.Sliced;
			frameImage.color = new Color(0.82f, 0.81f, 0.77f, 0.52f);
			frameImage.raycastTarget = false;
			frameRect.SetSiblingIndex(1);
		}

		for (int i = row.childCount - 1; i >= 0; i--)
		{
			Transform child = row.GetChild(i);
			if (child.name != "Image")
			{
				continue;
			}
			Image childImage = child.GetComponent<Image>();
			if (childImage == null)
			{
				continue;
			}
			if (IsTitleLogoImage(row, child, childImage))
			{
				// Keep the original Ci-en / Patreon logo art visible and center it
				// together with the label inside the mobile frame.
				childImage.preserveAspect = true;
				childImage.color = Color.white;
				childImage.raycastTarget = false;
				RectTransform logoRect = child as RectTransform;
				logoRect.anchoredPosition = new Vector2(logoRect.anchoredPosition.x + TitleLogoShift(row.name), logoRect.anchoredPosition.y);
				continue;
			}
			child.gameObject.SetActive(false);
		}

		Text[] texts = row.GetComponentsInChildren<Text>(true);
		for (int j = 0; j < texts.Length; j++)
		{
			Text text = texts[j];
			if (text == null)
			{
				continue;
			}
			text.font = SerifFont;
			text.fontSize = 16;
			text.fontStyle = FontStyle.Normal;
			text.color = Bone;
			text.alignment = TextAnchor.MiddleCenter;
			text.horizontalOverflow = HorizontalWrapMode.Overflow;
			text.verticalOverflow = VerticalWrapMode.Overflow;
			text.raycastTarget = false;
			if (row.name != "button_language")
			{
				RectTransform rect = text.rectTransform;
				rect.anchoredPosition = new Vector2(TitleLogoShift(row.name), 0f);
				rect.sizeDelta = new Vector2(200f, 30f);
			}
		}
	}

	private static float TitleLogoShift(string rowName)
	{
		if (rowName == "button_cien")
		{
			return 42f;
		}
		if (rowName == "button_patreon")
		{
			return 33f;
		}
		return 0f;
	}

	private static bool IsTitleLogoImage(Transform row, Transform child, Image image)
	{
		if (row.name != "button_cien" && row.name != "button_patreon")
		{
			return false;
		}
		if (image.sprite == null)
		{
			return false;
		}
		RectTransform rect = child as RectTransform;
		if (rect == null)
		{
			return false;
		}
		Vector2 size = rect.sizeDelta;
		return size.y > 4f && size.x < 150f;
	}

	private static RectTransform CreateRect(string name, Transform parent)
	{
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		return go.GetComponent<RectTransform>();
	}
}
