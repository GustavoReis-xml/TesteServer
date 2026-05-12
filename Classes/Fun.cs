using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.NetworkInformation;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using LitJson;
using UnityEngine;
using UnityEngine.UI;

public static class Fun
{
	public static DateTime m_dServerStart;

	public static DateTime m_dServerDate;

	public static DateTime Now
	{
		get
		{
			if (CFilmManager.Instance.playing)
			{
				return CFilmManager.Instance.filmTime;
			}
			return FunManager.Instance.serverTime;
		}
	}

	public static IEnumerator SendHttpRequest_Post(string url)
	{
		WWW www = new WWW(url);
		yield return www;
		if (www.error != null)
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(18009), Language.GetLang(8012), string.Empty, string.Empty);
			yield break;
		}
		if (www.text == "1")
		{
			if (RegCon.inst != null)
			{
				RegCon.inst.Close();
			}
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(18008), Language.GetLang(8012), string.Empty, string.Empty);
		}
		if (www.text == "-1")
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(18007), Language.GetLang(8012), string.Empty, string.Empty);
		}
	}

	public static IEnumerator shenfenzheng(string url)
	{
		WWW www = new WWW(url);
		yield return www;
		if (www.error != null)
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(18010), Language.GetLang(8012), string.Empty, string.Empty);
			yield break;
		}
		Debug.Log(www.text + "     注册");
		if (www.text == "1")
		{
			if (RegCon.inst != null)
			{
				RegCon.inst.SendReg();
			}
		}
		else
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(18010), Language.GetLang(8012), string.Empty, string.Empty);
		}
	}

	public static IEnumerator FCMCheckIDCard(string url)
	{
		WWW www = new WWW(url);
		yield return www;
		if (www.error != null)
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(16005), Language.GetLang(8012), string.Empty, string.Empty);
		}
		else if (www.text == "1")
		{
			if (!(FCMUICon.inst != null))
			{
			}
		}
		else
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(16005), Language.GetLang(8012), string.Empty, string.Empty);
		}
	}

	public static IEnumerator TecentFCMCheck(string url)
	{
		WWW www = new WWW(url);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(16005), Language.GetLang(8012), string.Empty, string.Empty);
			yield break;
		}
		Debug.Log(www.text + "     注册");
		if (!string.IsNullOrEmpty(www.text) && www.text.Split('|').Length == 2)
		{
			string[] array = www.text.Split('|');
			if (FCMUICon.inst != null)
			{
				int num = int.Parse(array[0]);
				if (num == 1)
				{
					int ncheck = ((int.Parse(array[1]) != 1) ? 1 : 0);
					FCMUICon.inst.SendFcmInfo(ncheck);
				}
				else
				{
					TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(16005), Language.GetLang(8012), string.Empty, string.Empty);
				}
			}
		}
		else
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(16005), Language.GetLang(8012), string.Empty, string.Empty);
		}
		Debug.Log("request result :" + www.text);
	}

	public static IEnumerator SendHttpRequest_Post_NoRequest(string url)
	{
		yield return new WWW(url);
	}

	public static int m_nIsTopUp()
	{
		return fGameManager.m_nIsTopUp;
	}

	public static int GetIsCharge()
	{
		return fGameManager.m_nIsCharge;
	}

	public static string Md5Sum(string input)
	{
		MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = mD.ComputeHash(bytes);
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			text += array[i].ToString("x2");
		}
		return text.ToString();
	}

	public static string EncodeBase64(string source)
	{
		string empty = string.Empty;
		byte[] bytes = Encoding.UTF8.GetBytes(source);
		try
		{
			empty = Convert.ToBase64String(bytes);
			empty = empty.Replace("/", "|");
			return empty.Replace("+", "_");
		}
		catch
		{
			return source;
		}
	}

	public static string DecodeBase64(string result)
	{
		result = result.Replace("|", "/");
		result = result.Replace("_", "+");
		string empty = string.Empty;
		try
		{
			byte[] bytes = Convert.FromBase64String(result);
			return Encoding.UTF8.GetString(bytes);
		}
		catch
		{
			return result;
		}
	}

	public static Color StrToColor(string hexStr, float alpha)
	{
		int num = int.Parse(hexStr, NumberStyles.AllowHexSpecifier);
		Color result = new Color((num >> 16) & 0xFF, (num >> 8) & 0xFF, num & 0xFF);
		result /= 255f;
		result.a = alpha;
		return result;
	}

	public static void outlog(int _type, object _msg, UnityEngine.Object obj = null)
	{
	}

	public static void SocketLog(string sLog)
	{
		Debug.Log(sLog);
	}

	public static DateTime GetServerDateForEachTime()
	{
		return FunManager.Instance.serverTimeNow;
	}

	public static DateTime GetNow(NetLiving net)
	{
		if (net.isCopy)
		{
			return CFilmManager.Instance.filmTime;
		}
		return FunManager.Instance.serverTime;
	}

	public static string ClientDatatime()
	{
		return DateTime.Now.ToString();
	}

	public static DateTime GetServerDate()
	{
		if (DateTime.Equals(FunManager.Instance.serverTime, DateTime.MinValue))
		{
			return DateTime.Now;
		}
		return FunManager.Instance.serverTime;
	}

	public static void Log(object _msg, UnityEngine.Object obj = null)
	{
		Debug.Log(_msg);
	}

	public static void LogError(object _msg, UnityEngine.Object obj = null)
	{
		Debug.LogError(_msg, obj);
	}

	public static Transform LikeGameObjectChild(GameObject ob, string sFindName, bool findhide = false)
	{
		Transform[] componentsInChildren = ob.GetComponentsInChildren<Transform>(findhide);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name.Contains(sFindName))
			{
				return transform;
			}
		}
		return null;
	}

	public static Transform FindGameObjectChild(GameObject ob, string sFindName, bool findhide = false)
	{
		Transform[] componentsInChildren = ob.GetComponentsInChildren<Transform>(findhide);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == sFindName)
			{
				return transform;
			}
		}
		return null;
	}

	public static GameObject[] FindGameObjectsInChild(GameObject ob, string sFindName, bool findhide = false)
	{
		Transform[] componentsInChildren = ob.GetComponentsInChildren<Transform>(findhide);
		if (componentsInChildren.Length == 0)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name == sFindName)
			{
				arrayList.Add(transform.gameObject);
			}
		}
		GameObject[] array = new GameObject[arrayList.Count];
		for (int i = 0; i < arrayList.Count; i++)
		{
			array[i] = (GameObject)arrayList[i];
		}
		return array;
	}

	public static Vector3 ServerToClientPos(int x, int y, int z)
	{
		return new Vector3((float)x * 0.01f, (float)y * 0.01f, (float)z * 0.01f);
	}

	public static void Reset(GameObject go)
	{
		go.transform.localPosition = Vector3.zero;
		go.transform.localScale = Vector3.one;
	}

	public static string sencondsToHMS_CXP(int seconds)
	{
		int num = seconds / 3600;
		int num2 = seconds % 3600 / 60;
		int num3 = seconds % 60;
		string empty = string.Empty;
		if (num >= 1)
		{
			return num.ToString().PadLeft(2, '0') + ":" + num2.ToString().PadLeft(2, '0') + ":" + num3.ToString().PadLeft(2, '0');
		}
		return num2.ToString().PadLeft(2, '0') + ":" + num3.ToString().PadLeft(2, '0');
	}

	public static string MoneyToShow(int nMoney)
	{
		string empty = string.Empty;
		if (WebParam.client_language != "zh")
		{
			return MoneyToShow_K(nMoney);
		}
		if (nMoney < 10000)
		{
			return nMoney.ToString();
		}
		if (nMoney >= 10000 && nMoney < 1000000)
		{
			int num = nMoney / 10000;
			if (nMoney % 10000 == 0)
			{
				return Language.GetLang(9010, (nMoney / 10000).ToString());
			}
			float num2;
			if (((float)nMoney / 10000f - (float)num).ToString().Length <= 3)
			{
				num2 = (float)nMoney / 10000f;
				num2 = (float)Mathf.FloorToInt(num2 * 10f) / 10f;
				return Language.GetLang(9010, num2.ToString());
			}
			num2 = (float)nMoney / 10000f;
			num2 = (float)Mathf.FloorToInt(num2 * 100f) / 100f;
			return Language.GetLang(9010, num2.ToString());
		}
		if (nMoney >= 1000000 && nMoney < 10000000)
		{
			if (nMoney % 10000 == 0)
			{
				return Language.GetLang(9010, (nMoney / 10000).ToString());
			}
			float num2 = (float)nMoney / 10000f;
			num2 = (float)Mathf.FloorToInt(num2 * 10f) / 10f;
			return Language.GetLang(9010, num2.ToString());
		}
		return Language.GetLang(9010, (nMoney / 10000).ToString());
	}

	private static string MoneyToShow_K(int nMoney)
	{
		string empty = string.Empty;
		if (nMoney < 1000)
		{
			return nMoney.ToString();
		}
		if (nMoney >= 1000 && nMoney < 1000000)
		{
			return Language.GetLang(9010, (nMoney / 1000).ToString());
		}
		return Language.GetLang(9011, (nMoney / 1000000).ToString());
	}

	public static string DecimalCutZero(float fnum, string sformat)
	{
		string empty = string.Empty;
		empty = fnum.ToString(sformat);
		int num = empty.Length - 1;
		for (int num2 = num; num2 > -1; num2--)
		{
			if (empty.EndsWith("."))
			{
				empty = empty.Remove(empty.Length - 1, 1);
				break;
			}
			if (empty.EndsWith("0"))
			{
				empty = empty.Remove(empty.Length - 1, 1);
			}
		}
		return empty;
	}

	public static string GetHintS(int nid)
	{
		HintData hintData = fGameManager.mloadConfig.AllHintData[nid];
		if (hintData == null)
		{
			return "Error_Hint:" + nid;
		}
		return hintData.sMsg;
	}

	public static Transform Get_Child_Transform(GameObject _Parent_Object, string _Child_Object_Name)
	{
		Transform transform = null;
		foreach (Transform item in _Parent_Object.transform)
		{
			transform = ((!(item.gameObject.name == _Child_Object_Name)) ? Get_Child_Transform(item.gameObject, _Child_Object_Name) : item);
			if (transform != null)
			{
				break;
			}
		}
		return transform;
	}

	public static void Change_Layer(GameObject _Parent_Object, int _Value)
	{
		Collider[] array = null;
		Collider collider = null;
		int num = 0;
		if (!(_Parent_Object == null))
		{
			_Parent_Object.layer = _Value;
			array = _Parent_Object.GetComponentsInChildren<Collider>();
			for (num = 0; num < array.Length; num++)
			{
				collider = array[num];
				collider.gameObject.layer = _Value;
			}
		}
	}

	public static void Change_Tag(GameObject _Parent_Object, string _Value)
	{
		Collider[] array = null;
		Collider collider = null;
		int num = 0;
		if (!(_Parent_Object == null))
		{
			array = _Parent_Object.GetComponentsInChildren<Collider>();
			for (num = 0; num < array.Length; num++)
			{
				collider = array[num];
				collider.gameObject.tag = _Value;
			}
		}
	}

	public static void Change_Collider(GameObject _Parent_Object, bool _State)
	{
		Collider[] array = null;
		Collider collider = null;
		int num = 0;
		if (!(_Parent_Object == null))
		{
			array = _Parent_Object.GetComponentsInChildren<Collider>();
			for (num = 0; num < array.Length; num++)
			{
				collider = array[num];
				collider.enabled = _State;
			}
		}
	}

	public static NetLiving Get_NetLiving(int _Net_ID)
	{
		NetObj netObj = null;
		NetLiving netLiving = null;
		if (_Net_ID == 0)
		{
			return null;
		}
		netObj = (CFilmManager.Instance.playing ? CFilmManager.Instance.GetFilmNetLiving(_Net_ID) : GameRoot.SceneSocket.unFsorket.GetNetObj(_Net_ID));
		if (netObj == null)
		{
			return null;
		}
		return (NetLiving)netObj;
	}

	public static T DeepCopy<T>(T RealObject)
	{
		using Stream stream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(stream, RealObject);
		stream.Seek(0L, SeekOrigin.Begin);
		return (T)binaryFormatter.Deserialize(stream);
	}

	public static void Load_Sound(NetLiving net, string _Value, GameObject _Parent_Object, bool _Play_State, string _Name)
	{
		if (net.isCopy || !CFilmManager.Instance.playing)
		{
			string text = null;
			WWW wWW = null;
			ArrayList arrayList = new ArrayList();
			text = "SoundRes/" + _Value + ".sds";
			arrayList.Add(_Parent_Object);
			arrayList.Add(_Play_State);
			arrayList.Add(_Name);
			wWW = GameRoot.GetResWWW(text);
			if (wWW == null)
			{
				GameRoot.LoadAsset(text, Load_Sound_Complete, arrayList);
			}
			else
			{
				Load_Sound_Complete(wWW, arrayList);
			}
		}
	}

	public static void Load_Sound_Complete(WWW _WWW, object _Value)
	{
		GameObject gameObject = null;
		AudioSource audioSource = null;
		ArrayList arrayList = null;
		GameObject gameObject2 = null;
		bool flag = true;
		string text = null;
		Sound_Auto_Destory sound_Auto_Destory = null;
		if (_WWW == null || !string.IsNullOrEmpty(_WWW.error))
		{
			return;
		}
		arrayList = (ArrayList)_Value;
		gameObject2 = (GameObject)arrayList[0];
		flag = (bool)arrayList[1];
		text = arrayList[2].ToString();
		gameObject = (GameObject)UnityEngine.Object.Instantiate(_WWW.assetBundle.LoadAsset(_WWW.assetBundle.GetAllAssetNames()[0]));
		gameObject.name = text;
		audioSource = gameObject.GetComponent<AudioSource>();
		if (gameObject2 == null || audioSource == null)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		gameObject.transform.SetParent(gameObject2.transform);
		gameObject.transform.localPosition = Vector3.zero;
		CSoundManager.Instance.SetEffectSoundMixer(audioSource);
		audioSource.playOnAwake = flag;
		if (flag)
		{
			audioSource.Play();
		}
		if (flag && !audioSource.loop)
		{
			sound_Auto_Destory = gameObject.AddComponent<Sound_Auto_Destory>();
			sound_Auto_Destory.Wait_Time = audioSource.clip.length;
			sound_Auto_Destory.Wait_Destory();
		}
	}

	public static void Load_Image(string _Url, Image _Image_Component, string _Resource_Name)
	{
		ArrayList arrayList = null;
		WWW wWW = null;
		_Url = _Url + "/" + _Resource_Name + ".txt";
		wWW = GameRoot.GetResWWW(_Url);
		arrayList = new ArrayList();
		arrayList.Add(_Image_Component);
		if (wWW == null)
		{
			GameRoot.LoadAsset(_Url, Load_Image_Complete, arrayList);
		}
		else
		{
			Load_Image_Complete(wWW, arrayList);
		}
	}

	public static void Load_Image_Complete(WWW www, object _Parameters)
	{
		ArrayList arrayList = null;
		Image image = null;
		arrayList = (ArrayList)_Parameters;
		image = (Image)arrayList[0];
		if (!(image == null))
		{
			Texture2D texture2D = new Texture2D(1, 1);
			www.LoadImageIntoTexture(texture2D);
			Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
			image.sprite = sprite;
		}
	}

	public static void Load_Scene_Effect(string _Resource_Name, Vector3 _Posistion)
	{
		string text = null;
		WWW wWW = null;
		ArrayList arrayList = new ArrayList();
		arrayList.Add(_Posistion);
		arrayList.Add(0);
		text = "EffectRes/" + _Resource_Name + ".ef";
		wWW = GameRoot.GetResWWW(text);
		if (wWW == null)
		{
			GameRoot.LoadAsset(text, Load_Scene_Effect_Complete, arrayList);
		}
		else
		{
			Load_Scene_Effect_Complete(wWW, arrayList);
		}
	}

	public static void Load_Scene_Effect_Complete(WWW _WWW, object _Value)
	{
		ArrayList arrayList = new ArrayList();
		Vector3 zero = Vector3.zero;
		UnityEngine.Object obj = null;
		GameObject gameObject = null;
		arrayList = (ArrayList)_Value;
		zero = (Vector3)arrayList[0];
		obj = _WWW.assetBundle.LoadAsset(_WWW.assetBundle.GetAllAssetNames()[0]);
		gameObject = (GameObject)UnityEngine.Object.Instantiate(obj);
		gameObject.transform.localPosition = zero;
		gameObject.transform.localEulerAngles = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
	}

	public static ArrayList GetOtherPlayerQQData(string strqqdata)
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(string.Empty);
		arrayList.Add(0);
		arrayList.Add(0);
		arrayList.Add(0);
		arrayList.Add(0);
		ArrayList arrayList2 = arrayList;
		if (strqqdata == string.Empty || strqqdata == "{}")
		{
			return arrayList2;
		}
		strqqdata = strqqdata.Replace("false", "0");
		strqqdata = strqqdata.Replace("true", "1");
		strqqdata = strqqdata.Replace("\\\"", "'");
		try
		{
			JsonData jsonData = JsonMapper.ToObject(strqqdata);
			if ((string)jsonData["pf"] == "3366" || (string)jsonData["pf"] == "qqgame")
			{
				arrayList2[0] = (string)jsonData["pf"];
				arrayList2[1] = (int)jsonData["blue_vip_level"];
				arrayList2[2] = (int)jsonData["is_blue_year_vip"];
				try
				{
					arrayList2[3] = (int)jsonData["3366_grow_level"];
				}
				catch
				{
					arrayList2[3] = 0;
				}
				arrayList2[4] = (int)jsonData["is_super_blue_vip"];
				if ((int)arrayList2[4] > 0)
				{
					arrayList2[4] = arrayList2[1];
				}
			}
			else if ((string)jsonData["pf"] == "website" || (string)jsonData["pf"] == "qzone" || (string)jsonData["pf"] == "pengyou")
			{
				arrayList2[0] = (string)jsonData["pf"];
				arrayList2[1] = (int)jsonData["yellow_vip_level"];
				arrayList2[2] = (int)jsonData["is_yellow_year_vip"];
				arrayList2[3] = 0;
				arrayList2[4] = (int)jsonData["is_yellow_high_vip"];
				if ((int)arrayList2[4] > 0)
				{
					arrayList2[4] = arrayList2[1];
				}
			}
		}
		catch
		{
			outlog(2, "{=780013}qq{=780014}" + strqqdata);
		}
		return arrayList2;
	}

	public static int GetEndCDTime(string sTime, int nlong)
	{
		int result = 0;
		if (sTime == string.Empty)
		{
			return result;
		}
		DateTime dateTime = DateTime.Parse(sTime).AddSeconds(nlong);
		return (int)(dateTime - GetServerDate()).TotalSeconds;
	}

	public static int GetEndCDMilliseconds(string sTime, int nlong)
	{
		int result = 0;
		if (sTime == string.Empty)
		{
			return result;
		}
		DateTime dateTime = DateTime.Parse(sTime).AddSeconds(nlong);
		return (int)(dateTime - GetServerDate()).TotalMilliseconds;
	}

	public static int GetEndCDTime(string sEndTime)
	{
		int result = 0;
		if (sEndTime == string.Empty)
		{
			return result;
		}
		DateTime dateTime = DateTime.Parse(sEndTime);
		return (int)(dateTime - GetServerDate()).TotalSeconds;
	}

	public static string SecToFullTime(int sec)
	{
		string empty = string.Empty;
		if (sec <= 0)
		{
			return empty;
		}
		int num = sec / 86400;
		int num2 = sec % 86400 / 3600;
		int num3 = sec % 3600 / 60;
		int num4 = sec % 60;
		if (num >= 1)
		{
			return Language.GetLang(9001, num.ToString());
		}
		if (num2 >= 1)
		{
			return Language.GetLang(9002, num2.ToString());
		}
		if (num3 >= 1)
		{
			return Language.GetLang(9003, num3.ToString());
		}
		return Language.GetLang(9004, num4.ToString());
	}

	public static string SecToMaxTime(int sec, string smax = "d", string smin = "s")
	{
		string result = string.Empty;
		if (sec < 0)
		{
			return result;
		}
		List<string> list = new List<string>();
		list.Add("d");
		list.Add("h");
		list.Add("m");
		list.Add("s");
		List<string> list2 = list;
		List<int> list3 = new List<int>();
		list3.Add(sec / 86400);
		list3.Add(sec / 3600);
		list3.Add(sec / 60);
		list3.Add(sec);
		List<int> list4 = list3;
		list3 = new List<int>();
		list3.Add(9008);
		list3.Add(9005);
		list3.Add(9006);
		list3.Add(9007);
		List<int> list5 = list3;
		int num = list2.IndexOf(smax);
		int num2 = list2.IndexOf(smin) + 1;
		for (int i = num; i < num2; i++)
		{
			result = Language.GetLang(list5[i], list4[i]);
			if (list4[i] > 0)
			{
				break;
			}
		}
		return result;
	}

	public static string SecToFullTimeShop(int sec)
	{
		string empty = string.Empty;
		if (sec <= 0)
		{
			return empty;
		}
		int num = sec / 86400;
		int num2 = sec % 86400 / 3600;
		int num3 = sec % 3600 / 60;
		int num4 = sec % 60;
		if (num >= 1)
		{
			return num + "天";
		}
		if (num2 >= 1)
		{
			return num2 + "小时";
		}
		if (num3 >= 1)
		{
			return num3 + "分钟";
		}
		return num4 + "秒";
	}

	public static string GetQualColor(int nqual)
	{
		string result = string.Empty;
		switch (nqual)
		{
		case 1:
			result = "#bbbbbb";
			break;
		case 2:
			result = "#00ff00";
			break;
		case 3:
			result = "#00b4ff";
			break;
		case 4:
			result = "#ff00ff";
			break;
		case 5:
			result = "#f0c800";
			break;
		case 6:
			result = "#ff3333";
			break;
		}
		return result;
	}

	public static string GetQualBgStr(int nqual)
	{
		string format = "mainui_qual_{0}";
		return string.Format(format, nqual);
	}

	public static int Text_Length(string Text)
	{
		int num = 0;
		for (int i = 0; i < Text.Length; i++)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(Text.Substring(i, 1));
			num = ((bytes.Length <= 1) ? (num + 1) : (num + 2));
		}
		return num;
	}

	public static string GetShieldTxt(string content)
	{
		if (WebParam.client_language != "zh")
		{
			return GetShieldTxt_bx(content);
		}
		if (string.IsNullOrEmpty(content))
		{
			return string.Empty;
		}
		string text = content;
		string[] array = fGameManager.mloadConfig.GetbadCharArr();
		int num = 0;
		while (num < array.Length)
		{
			string text2 = string.Empty;
			if (array[num].Length == 0)
			{
				num++;
				continue;
			}
			if (text.Contains(array[num]))
			{
				text2 = array[num];
			}
			if (text2.Length <= 0)
			{
				num++;
				continue;
			}
			for (int i = num + 1; i < array.Length; i++)
			{
				if (array[i].Length != 0 && array[i].Contains(text2) && text.Contains(array[i]))
				{
					text2 = array[i];
				}
			}
			string text3 = string.Empty;
			for (int i = 0; i < text2.Length; i++)
			{
				text3 += "*";
			}
			text = text.Replace(text2, text3);
		}
		return text;
	}

	private static string GetShieldTxt_bx(string content)
	{
		if (string.IsNullOrEmpty(content))
		{
			return string.Empty;
		}
		string text = content.ToLower();
		string[] array = fGameManager.mloadConfig.GetbadCharArr();
		int num = 0;
		while (num < array.Length)
		{
			string text2 = string.Empty;
			if (array[num].Length == 0)
			{
				num++;
				continue;
			}
			if (text.Contains(array[num].ToLower()))
			{
				text2 = array[num].ToLower();
			}
			if (text2.Length <= 0)
			{
				num++;
				continue;
			}
			for (int i = num + 1; i < array.Length; i++)
			{
				if (array[i].Length != 0 && array[i].ToLower().Contains(text2) && text.Contains(array[i].ToLower()))
				{
					text2 = array[i].ToLower();
				}
			}
			string text3 = string.Empty;
			for (int i = 0; i < text2.Length; i++)
			{
				text3 += "*";
			}
			text = text.Replace(text2, text3);
		}
		char[] array2 = content.ToCharArray();
		char[] array3 = text.ToCharArray();
		for (num = 0; num < array2.Length; num++)
		{
			if (num < array3.Length && array3[num] == '*')
			{
				array2[num] = '*';
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(array2);
		content = stringBuilder.ToString();
		return content;
	}

	public static int HaveShieldTxt(string content, int startidx)
	{
		if (WebParam.client_language != "zh")
		{
			return HaveShieldTxt_bx(content, startidx);
		}
		int result = -1;
		if (string.IsNullOrEmpty(content))
		{
			return result;
		}
		string[] array = fGameManager.mloadConfig.GetbadCharArr();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length > 0 && content.Contains(array[i]))
			{
				result = content.IndexOf(array[i], startidx);
				break;
			}
		}
		return result;
	}

	private static int HaveShieldTxt_bx(string content, int startidx)
	{
		int result = -1;
		if (string.IsNullOrEmpty(content))
		{
			return result;
		}
		string[] array = fGameManager.mloadConfig.GetbadCharArr();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length > 0 && content.ToLower().Contains(array[i].ToLower()))
			{
				result = content.ToLower().IndexOf(array[i].ToLower(), startidx);
				break;
			}
		}
		return result;
	}

	public static int HaveFilterTxt(string content, int startidx)
	{
		if (WebParam.client_language != "zh")
		{
			return HaveFilterTxt_bx(content, startidx);
		}
		int result = -1;
		if (string.IsNullOrEmpty(content))
		{
			return result;
		}
		string[] array = fGameManager.mloadConfig.GetfilterChatArr();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length > 0 && content.Contains(array[i]))
			{
				result = content.IndexOf(array[i], startidx);
				break;
			}
		}
		return result;
	}

	private static int HaveFilterTxt_bx(string content, int startidx)
	{
		int result = -1;
		if (string.IsNullOrEmpty(content))
		{
			return result;
		}
		string[] array = fGameManager.mloadConfig.GetfilterChatArr();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length > 0 && content.ToLower().Contains(array[i].ToLower()))
			{
				result = content.ToLower().IndexOf(array[i].ToLower(), startidx);
				break;
			}
		}
		return result;
	}

	public static bool CheckSpecialStr(string str)
	{
		string[] array = ((!(WebParam.client_language == "zh")) ? new string[40]
		{
			"!", "@", "#", "$", "%", "^", "*", "(", ")", "-",
			"=", ".", "+", "`", "/", "”", "“", "、", "\ue813", "\ue812",
			"槑", "，", "。", "、", "；", "’", "【", "】", "｜", "|",
			"《", "》", "？", "！", "\ue116", "\ue162", "'", " '", "\\", "\""
		} : new string[44]
		{
			"!", "@", "#", "$", "%", "^", "&", "*", "(", ")",
			"-", "=", ".", "+", "`", "/", "”", "“", "、", "\ue813",
			"\ue812", " ", " ", "槑", "，", "。", "、", "；", "’", "【",
			"】", "｜", "|", "《", "》", "？", "！", "\ue116", "\ue162", "\u3000",
			"'", " '", "\\", "\""
		});
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (str.Contains(array[i]))
			{
				num++;
			}
		}
		if (num > 0)
		{
			return false;
		}
		return true;
	}

	public static string CheckChatSpecialStr(string str)
	{
		string[] array = new string[6] { "\ue116", "\ue162", "\u3000", "'", " '", "\\" };
		for (int i = 0; i < array.Length; i++)
		{
			if (str.Contains(array[i]))
			{
				str = str.Replace(array[i], "*");
			}
		}
		return str;
	}

	public static string CheckChatSpecialStr_Gem_Data(string str)
	{
		string[] array = new string[3] { "(", "((", "))" };
		for (int i = 0; i < array.Length; i++)
		{
			if (str.Contains(array[i]))
			{
				str = str.Replace(array[i], string.Empty);
			}
		}
		str = str.Replace("),", "|");
		return str;
	}

	public static string SecToFullTimeString(int sec)
	{
		string empty = string.Empty;
		if (sec <= 0)
		{
			return empty;
		}
		int num = sec / 86400;
		int num2 = sec % 86400 / 3600;
		int num3 = sec % 3600 / 60;
		int num4 = sec % 60;
		if (num >= 1)
		{
			return Language.GetLang(9008, num.ToString()) + Language.GetLang(9005, num2.ToString()) + Language.GetLang(9006, num3.ToString()) + Language.GetLang(9007, num4.ToString());
		}
		if (num2 >= 1)
		{
			return Language.GetLang(9005, num2.ToString()) + Language.GetLang(9006, num3.ToString()) + Language.GetLang(9007, num4.ToString());
		}
		if (num3 >= 1)
		{
			return Language.GetLang(9006, num3.ToString()) + Language.GetLang(9007, num4.ToString());
		}
		return Language.GetLang(9007, num4.ToString());
	}

	public static int GetUserLvlupExp(int nlvl)
	{
		return Mathf.Min(nlvl / 5 * 1250 + nlvl * 250, 50000);
	}

	public static int GetHeroLvlupExp(int nlvl)
	{
		return Mathf.Min(nlvl / 5 * 500 + nlvl * 100, 20000);
	}

	public static bool IDCardValidate(string sIdCard)
	{
		sIdCard = sIdCard.ToLower();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("11", "北京");
		dictionary.Add("12", "天津");
		dictionary.Add("13", "河北");
		dictionary.Add("14", "山西");
		dictionary.Add("15", "内蒙古");
		dictionary.Add("21", "辽宁");
		dictionary.Add("22", "吉林");
		dictionary.Add("23", "黑龙江");
		dictionary.Add("31", "上海");
		dictionary.Add("32", "江苏");
		dictionary.Add("33", "浙江");
		dictionary.Add("34", "安徽");
		dictionary.Add("35", "福建");
		dictionary.Add("36", "江西");
		dictionary.Add("37", "山东");
		dictionary.Add("41", "河南");
		dictionary.Add("42", "湖北");
		dictionary.Add("43", "湖南");
		dictionary.Add("44", "广东");
		dictionary.Add("45", "广西");
		dictionary.Add("46", "海南");
		dictionary.Add("50", "重庆");
		dictionary.Add("51", "四川");
		dictionary.Add("52", "贵州");
		dictionary.Add("53", "云南");
		dictionary.Add("54", "西藏");
		dictionary.Add("61", "陕西");
		dictionary.Add("62", "甘肃");
		dictionary.Add("63", "青海");
		dictionary.Add("64", "宁夏");
		dictionary.Add("65", "新疆");
		dictionary.Add("71", "台湾");
		dictionary.Add("81", "香港");
		dictionary.Add("82", "澳门");
		dictionary.Add("91", "国外");
		string[] array = new string[11]
		{
			"1", "0", "x", "9", "8", "7", "6", "5", "4", "3",
			"2"
		};
		string[] array2 = new string[17]
		{
			"7", "9", "10", "5", "8", "4", "2", "1", "6", "3",
			"7", "9", "10", "5", "8", "4", "2"
		};
		string empty = string.Empty;
		if (!Regex.IsMatch(sIdCard, "(^[1-9][0-9]{16}[0-9xX]$)"))
		{
			return false;
		}
		empty = sIdCard.Substring(0, 17);
		string arg = empty.Substring(6, 4);
		string text = empty.Substring(10, 2);
		string text2 = empty.Substring(12, 2);
		if (!DateTime.TryParse($"{arg}-{text}-{text2}", out var result))
		{
			return false;
		}
		DateTime serverDate = GetServerDate();
		if (serverDate.Year - result.Year > 150 || serverDate.Year - result.Year < 0)
		{
			return false;
		}
		if (int.Parse(text) > 12 || int.Parse(text) == 0)
		{
			return false;
		}
		if (int.Parse(text2) > 31 || int.Parse(text2) == 0)
		{
			return false;
		}
		if (!dictionary.ContainsKey(empty.Substring(0, 2)))
		{
			return false;
		}
		int num = 0;
		char[] array3 = empty.ToCharArray();
		for (int i = 0; i < 17; i++)
		{
			num += int.Parse(array3[i].ToString()) * int.Parse(array2[i]);
		}
		int num2 = num % 11;
		string arg2 = array[num2];
		empty = $"{empty}{arg2}";
		if (empty != sIdCard)
		{
			return false;
		}
		return true;
	}

	public static Vector3 SuperSmoothLerp(Vector3 x0, Vector3 y0, Vector3 yt, float t, float k)
	{
		Vector3 vector = x0 - y0 + (yt - y0) / (k * t);
		return yt - (yt - y0) / (k * t) + vector * Mathf.Exp((0f - k) * t);
	}

	public static string GetLzImgName()
	{
		string empty = string.Empty;
		return GetOtherLzImgName(PlayerDataManager.getInstance().playerCommon);
	}

	public static string GetLzNianImgName()
	{
		string empty = string.Empty;
		return GetOtherLzNianImgName(PlayerDataManager.getInstance().playerCommon);
	}

	public static string GetOtherLzImgName(PlayerCommon playercom)
	{
		string result = string.Empty;
		string qQ_Zuan_Type = GetQQ_Zuan_Type(playercom);
		if (playercom.Prerogative_Class.Prerogative_State)
		{
			result = ((!playercom.Prerogative_Class.Prerogative_Super) ? string.Format("pt" + qQ_Zuan_Type + "_0{0}", playercom.Prerogative_Class.Prerogative_Level + 1) : string.Format("hh" + qQ_Zuan_Type + "_0{0}", playercom.Prerogative_Class.Prerogative_Level + 1));
		}
		return result;
	}

	public static string GetOtherLzNianImgName(PlayerCommon playercom)
	{
		string result = string.Empty;
		string qQ_Zuan_Type = GetQQ_Zuan_Type(playercom);
		if (playercom.Prerogative_Class.Prerogative_Year)
		{
			result = GetNainImgName(qQ_Zuan_Type);
		}
		return result;
	}

	public static string GetQQ_Zuan_Type(PlayerCommon playercom = null)
	{
		string platform_Name = PlayerDataManager.getInstance().playerCommon.Prerogative_Class.Platform_Name;
		string text = ((playercom != null) ? playercom.Prerogative_Class.Platform_Name : platform_Name);
		string result = string.Empty;
		if (platform_Name == "qqgame" && text == "qqgame")
		{
			result = "lz";
		}
		else
		{
			switch (platform_Name)
			{
			case "qzone":
			case "website":
			case "pengyou":
				switch (text)
				{
				case "qzone":
				case "website":
				case "pengyou":
					break;
				default:
					goto IL_00ca;
				}
				result = "hz";
				break;
			default:
				goto IL_00ca;
				IL_00ca:
				if (text == string.Empty)
				{
					result = "lz";
				}
				break;
			}
		}
		return result;
	}

	public static string GetTwoQQ_State(string spt_0, string spt_1)
	{
		string result = string.Empty;
		if (spt_0 == "qqgame" && spt_1 == "qqgame")
		{
			result = "lz";
		}
		else
		{
			switch (spt_0)
			{
			case "qzone":
			case "website":
			case "pengyou":
				switch (spt_1)
				{
				case "qzone":
				case "website":
				case "pengyou":
					result = "hz";
					break;
				}
				break;
			}
		}
		return result;
	}

	public static string GetNainImgName(string sQQType)
	{
		string result = string.Empty;
		if (sQQType == "lz")
		{
			result = "nian";
		}
		else if (sQQType == "hz")
		{
			result = "hz_nian";
		}
		return result;
	}

	public static string SecToFullTimeStr(int sec)
	{
		string empty = string.Empty;
		if (sec <= 0)
		{
			return "0";
		}
		int num = sec / 3600;
		int num2 = sec / 60;
		if (num >= 1)
		{
			return Language.GetLang(9005, num.ToString());
		}
		if (num2 >= 1)
		{
			return Language.GetLang(9006, num2.ToString());
		}
		return Language.GetLang(9006, "<1");
	}

	public static string SecToFullTimeHStr(int sec)
	{
		string empty = string.Empty;
		if (sec <= 0)
		{
			return Language.GetLang(9006, "<1");
		}
		int num = sec / 3600;
		int num2 = sec / 60;
		if (num >= 1)
		{
			return Language.GetLang(9005, num.ToString());
		}
		if (num2 >= 1)
		{
			return Language.GetLang(9006, num2.ToString());
		}
		return Language.GetLang(9007, sec.ToString());
	}

	public static int Convert_Int(string _Value)
	{
		int result = 0;
		if (_Value != string.Empty)
		{
			result = Convert.ToInt32(_Value);
		}
		return result;
	}

	public static bool Convert_Boolean(string _Value)
	{
		return Convert_Int(_Value) == 1;
	}

	public static float Convert_Float(string _Value, int _Unit)
	{
		return (float)Convert_Int(_Value) * 1f / (float)_Unit;
	}

	public static ArrayList Convert_ArrayList(string _Value, char _Separator)
	{
		ArrayList arrayList = null;
		string[] array = null;
		int num = 0;
		arrayList = new ArrayList();
		array = _Value.Split(_Separator);
		for (num = 0; num < array.Length; num++)
		{
			if (array[num].ToString() != string.Empty)
			{
				arrayList.Add(array[num].ToString());
			}
		}
		return arrayList;
	}

	public static Dictionary<int, List<int>> Convert_Dictionary(string _Value, char _Separator_1, char _Separator_2)
	{
		Dictionary<int, List<int>> dictionary = null;
		ArrayList arrayList = null;
		int num = 0;
		string[] array = null;
		dictionary = new Dictionary<int, List<int>>();
		arrayList = Convert_ArrayList(_Value, _Separator_1);
		for (num = 0; num < arrayList.Count; num++)
		{
			array = arrayList[num].ToString().Split(_Separator_2);
			if (array.Length >= 2 && !dictionary.ContainsKey(int.Parse(array[0].ToString())))
			{
				dictionary.Add(int.Parse(array[0].ToString()), new List<int>
				{
					int.Parse(array[1].ToString()),
					int.Parse(array[2].ToString())
				});
			}
		}
		return dictionary;
	}

	public static void ClearChildObejct(GameObject oList)
	{
		if (!(oList == null))
		{
			while (oList.transform.childCount > 0)
			{
				Transform child = oList.transform.GetChild(0);
				UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
		}
	}

	public static string GetHZNum(int nnum)
	{
		string empty = string.Empty;
		string[] array = new string[9]
		{
			Language.GetLang(25009),
			Language.GetLang(25010),
			Language.GetLang(25011),
			Language.GetLang(25012),
			Language.GetLang(25013),
			Language.GetLang(25014),
			Language.GetLang(25015),
			Language.GetLang(25016),
			Language.GetLang(25017)
		};
		if (nnum < 1 || nnum > 9)
		{
			return empty;
		}
		return array[nnum - 1];
	}

	public static string GetHZWeekDay(int weekday)
	{
		string empty = string.Empty;
		string[] array = new string[7]
		{
			Language.GetLang(25009),
			Language.GetLang(25010),
			Language.GetLang(25011),
			Language.GetLang(25012),
			Language.GetLang(25013),
			Language.GetLang(25014),
			Language.GetLang(25020)
		};
		if (weekday < 1 || weekday > 7)
		{
			return empty;
		}
		return array[weekday - 1];
	}

	public static int GetWeek2(DateTime dDate)
	{
		return ((int)(dDate - DateTime.Parse("2012-01-01")).TotalDays - 1) / 7;
	}

	public static string GetMoneyName(int moneytype)
	{
		string[] array = new string[7]
		{
			Language.GetLang(28007),
			string.Empty,
			Language.GetLang(28006),
			string.Empty,
			string.Empty,
			Language.GetLang(28008),
			Language.GetLang(28009)
		};
		return array[moneytype];
	}

	public static string GetAttrName(int attrtype)
	{
		string result = string.Empty;
		switch (attrtype)
		{
		case 1:
			result = Language.GetLang(33010);
			break;
		case 2:
			result = Language.GetLang(33011);
			break;
		case 3:
			result = Language.GetLang(33012);
			break;
		case 4:
			result = Language.GetLang(33013);
			break;
		case 5:
			result = Language.GetLang(33014);
			break;
		case 6:
			result = Language.GetLang(33015);
			break;
		case 7:
			result = Language.GetLang(33016);
			break;
		case 8:
			result = Language.GetLang(33017);
			break;
		case 9:
			result = Language.GetLang(33018);
			break;
		case 10:
			result = Language.GetLang(33019);
			break;
		case 11:
			result = Language.GetLang(33020);
			break;
		case 12:
			result = Language.GetLang(33021);
			break;
		}
		return result;
	}

	public static string String2Unicode(string source)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(source);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < bytes.Length; i += 2)
		{
			stringBuilder.AppendFormat("\\u{0}{1}", bytes[i + 1].ToString("x").PadLeft(2, '0'), bytes[i].ToString("x").PadLeft(2, '0'));
		}
		return stringBuilder.ToString();
	}

	public static string EncodingUTF8(string s)
	{
		if (WebParam.client_language == "zh")
		{
			return s;
		}
		string text = string.Empty;
		byte[] bytes = Encoding.GetEncoding("utf-8").GetBytes(s);
		for (int i = 0; i < bytes.Length; i++)
		{
			try
			{
				text += Convert.ToString(bytes[i], 16);
			}
			catch (Exception ex)
			{
				Debug.LogError("EncodingUTF8///" + s + "///" + ex.Message);
				return s;
			}
		}
		return text;
	}

	public static string DecodingUTF8(string s)
	{
		if (WebParam.client_language == "zh")
		{
			return s;
		}
		string empty = string.Empty;
		byte[] array = new byte[s.Length / 2];
		int num = 0;
		for (int i = 0; i < s.Length; i += 2)
		{
			try
			{
				array[num++] = Convert.ToByte(s.Substring(i, 2), 16);
			}
			catch (Exception ex)
			{
				Debug.LogError("DecodingUTF8///" + s + "///" + ex.Message);
				return s;
			}
		}
		return Encoding.UTF8.GetString(array);
	}

	public static bool IsFunctionOpen(string sRea, object oParam = null)
	{
		bool result = true;
		if (WebParam.client_language == "zh")
		{
			return result;
		}
		switch (sRea)
		{
		case "IsPveOpen":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 11)
			{
				result = false;
			}
			break;
		case "OpenQiangHua":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 11)
			{
				result = false;
			}
			break;
		case "ShowPveTabBtn":
			if (WebParam.client_language == "baxi")
			{
				if (WebParam.version_language < 11)
				{
					result = false;
				}
				if (WebParam.version_language < 13 && (int)oParam != 9)
				{
					result = false;
				}
			}
			break;
		case "PveRankTabBtn":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 11)
			{
				result = false;
			}
			break;
		case "FlowerRankTabBtn":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 11)
			{
				result = false;
			}
			break;
		case "LookingTeamBtn":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 12)
			{
				result = false;
			}
			break;
		case "HeroGemTabBtn":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 12)
			{
				result = false;
			}
			break;
		case "GeneTabBtn":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 13)
			{
				result = false;
			}
			break;
		case "MatchDts":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 14)
			{
				result = false;
			}
			break;
		case "DtsRankTabBtn":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 14)
			{
				result = false;
			}
			break;
		case "WishTreeBtn":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 15)
			{
				result = false;
			}
			break;
		case "ExchangeCenterBtn":
			if (WebParam.client_language == "baxi" && WebParam.version_language < 16)
			{
				result = false;
			}
			break;
		case "chongzhi":
			if (WebParam.client_language == "baxi")
			{
				result = false;
			}
			break;
		case "lzRewardBtn":
			if (WebParam.client_language == "baxi")
			{
				result = false;
			}
			break;
		case "qqRewardBtn":
			if (WebParam.client_language == "baxi")
			{
				result = false;
			}
			break;
		case "WaiGuaOpen":
			if (WebParam.client_language == "baxi")
			{
				result = false;
			}
			break;
		}
		return result;
	}

	public static string GetUdId()
	{
		string result = string.Empty;
		try
		{
			result = SystemInfo.deviceUniqueIdentifier;
		}
		catch
		{
		}
		return result;
	}

	public static string GetMAC0()
	{
		string result = string.Empty;
		try
		{
			string empty = string.Empty;
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			NetworkInterface[] array = allNetworkInterfaces;
			foreach (NetworkInterface networkInterface in array)
			{
				empty = networkInterface.GetPhysicalAddress().ToString();
				if (empty.Length >= 12 && !empty.StartsWith("000000000000"))
				{
					result = empty;
					break;
				}
			}
		}
		catch
		{
		}
		return result;
	}
}
