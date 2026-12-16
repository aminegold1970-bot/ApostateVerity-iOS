using System.Collections.Generic;

public class CSVObject
{
	private List<Dictionary<string, object>> dict;

	public void SetDictionary(List<Dictionary<string, object>> dict)
	{
		this.dict = dict;
	}

	public Dictionary<string, object> GetDataByCode(string code)
	{
		for (int i = 0; i < dict.Count; i++)
		{
			if (dict[i]["CODE"].Equals(code))
			{
				return dict[i];
			}
		}
		return null;
	}

	public void Test()
	{
	}
}
