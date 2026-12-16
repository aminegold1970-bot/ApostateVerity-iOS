using System;
using UnityEngine;

public class talk_data_con : MonoBehaviour
{
	[Serializable]
	public class talk_data
	{
		public string name_id;

		public string talk_id;

		public string name_translated;

		public string talk_translated;
	}

	public string talk_id_pre;

	public talk_data[] talk_data_all;
}
