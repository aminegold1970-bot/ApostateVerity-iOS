using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LocalizationManager : MonoBehaviour
{
	public SystemLanguage[] languages;

	public SystemLanguage currentLanguage;

	private Dictionary<SystemLanguage, LocalizationData> localizationDatas;

	private UnityEvent onLanguageChanged;

	public int languageIndex;

	public static LocalizationManager Instance;

	public void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			Object.DontDestroyOnLoad(base.gameObject);
			get_new_localization_data();
			onLanguageChanged = new UnityEvent();
			UpdateLanguageFromSystem();
		}
		else
		{
			Object.DestroyImmediate(base.gameObject);
		}
	}

	public void get_new_localization_data()
	{
		localizationDatas = new Dictionary<SystemLanguage, LocalizationData>();
		for (int i = 0; i < languages.Length; i++)
		{
			localizationDatas.Add(languages[i], new LocalizationData(languages[i]));
		}
	}

	private void UpdateLanguageFromSystem()
	{
		currentLanguage = Application.systemLanguage;
		if (!AreLanguagesContain(currentLanguage))
		{
			currentLanguage = SystemLanguage.English;
		}
		languageIndex = Indexof(currentLanguage);
	}

	public void set_language_to_english()
	{
		currentLanguage = SystemLanguage.English;
		languageIndex = Indexof(currentLanguage);
	}

	private int Indexof(SystemLanguage language)
	{
		for (int i = 0; i < languages.Length; i++)
		{
			if (languages[i] == language)
			{
				return i;
			}
		}
		return -1;
	}

	private bool AreLanguagesContain(SystemLanguage language)
	{
		for (int i = 0; i < languages.Length; i++)
		{
			if (languages[i] == language)
			{
				return true;
			}
		}
		return false;
	}

	public void AddFunctionToChangeEvent(UnityAction action)
	{
		onLanguageChanged.AddListener(action);
	}

	public void RemoveFunctionFromChangeEvent(UnityAction action)
	{
		if (onLanguageChanged != null && action != null)
		{
			onLanguageChanged.RemoveListener(action);
		}
	}

	public LocalizationData GetCurrentLocalizationData()
	{
		if (localizationDatas == null)
		{
			localizationDatas = new Dictionary<SystemLanguage, LocalizationData>();
			for (int i = 0; i < languages.Length; i++)
			{
				localizationDatas.Add(languages[i], new LocalizationData(languages[i]));
			}
		}
		return localizationDatas[currentLanguage];
	}

	public void SetLanguagueById(int lid)
	{
		languageIndex = lid;
		currentLanguage = languages[lid];
		onLanguageChanged.Invoke();
	}

	public void SwitchCurrentLocalizationData()
	{
		languageIndex = (languageIndex + 1) % languages.Length;
		currentLanguage = languages[languageIndex];
		onLanguageChanged.Invoke();
	}

	public string GetStringFromCode(string code, string defaultString = "")
	{
		return GetTextFromCodeAndColumnName(code, defaultString);
	}

	public string GetTextFromCodeAndColumnName(string code, string defaultString = "", string columnName = "CONTENT")
	{
		return GetCurrentLocalizationData().GetValueByCode(code, defaultString, columnName);
	}
}
