using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LocalizationData
{
	private SystemLanguage language;

	private CSVObject csv;

	public LocalizationData(SystemLanguage language)
	{
		this.language = language;
		Init();
	}

	private void Init()
	{
		if (Application.isEditor || Application.platform == RuntimePlatform.WebGLPlayer || Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			csv = CSVReader.Read(Resources.Load<TextAsset>("Localization/" + language.ToString() + "/translation").text);
		}
		else
		{
			csv = CSVReader.Read(File.ReadAllText(Application.dataPath + "/StreamingAssets/Localization/" + language.ToString() + "/translation.csv"));
		}
	}

	public string GetValueByCode(string code, string defaultString, string columnName = "CONTENT")
	{
		Dictionary<string, object> dataByCode = csv.GetDataByCode(code);
		if (dataByCode != null && dataByCode[columnName] != null)
		{
			return dataByCode[columnName].ToString();
		}
		return defaultString;
	}
}
