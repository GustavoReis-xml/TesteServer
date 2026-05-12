using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml;
using UnityEngine;

public class loadConfig : MonoBehaviour
{
	private ArrayList Asslist = new ArrayList();

	private ArrayList Reslist = new ArrayList();

	public XmlDocument Xmldoc;

	public Dictionary<string, UnityEngine.Object> m_szData = new Dictionary<string, UnityEngine.Object>();

	public bool isLoadGBEx;

	public Dictionary<int, string> LangObj = new Dictionary<int, string>();

	private string[] badCharArr;

	private string[] RandomNameArr_first;

	private string[] RandomNameArr_second;

	private string[] RandomNameArr_special;

	private string[] filterChatArr;

	private WWW www;

	public Dictionary<int, WeaponData> WeaponXmlData = new Dictionary<int, WeaponData>();

	public Dictionary<int, MaterialTag> AllMaterialObj = new Dictionary<int, MaterialTag>();

	public Dictionary<int, PlayerSkillData> AllPlayerSkill = new Dictionary<int, PlayerSkillData>();

	public Dictionary<int, MapEffectData> AllMapEffectObj = new Dictionary<int, MapEffectData>();

	public Dictionary<int, HeroData> AllHeroList = new Dictionary<int, HeroData>();

	public Dictionary<int, ArrayList> HeroCareerList = new Dictionary<int, ArrayList>();

	public Dictionary<int, dazhaoData> AllDazhaoObj = new Dictionary<int, dazhaoData>();

	public Dictionary<int, buffData> AllBuffObj = new Dictionary<int, buffData>();

	public Dictionary<int, PreloadData> AllProLodaList = new Dictionary<int, PreloadData>();

	public Dictionary<int, int> dBetPuCongRank = new Dictionary<int, int>
	{
		{ 60001, 1 },
		{ 60008, 2 },
		{ 60010, 3 },
		{ 60018, 4 },
		{ 60009, 5 }
	};

	public Dictionary<int, Npc_Entity> _Npc_Xml_Data = new Dictionary<int, Npc_Entity>();

	public Dictionary<int, Npc_Entity_Derive> _Npc_Derive_Xml_Data = new Dictionary<int, Npc_Entity_Derive>();

	public Dictionary<int, Npc_AI_Entity> _Npc_AI_Xml_Data = new Dictionary<int, Npc_AI_Entity>();

	public Dictionary<int, Gem_Entity> Gem_Xml_Data = new Dictionary<int, Gem_Entity>();

	public Dictionary<int, Chariot_Entity> _Chariot_Xml_Data = new Dictionary<int, Chariot_Entity>();

	public Dictionary<int, Elevator_Entity> _Elevator_Xml_Data = new Dictionary<int, Elevator_Entity>();

	public Dictionary<string, Graphic_Card_Ladder_Entity> _Graphic_Card_Ladder_Xml_Data = new Dictionary<string, Graphic_Card_Ladder_Entity>();

	public Dictionary<int, Prerogative_Entity> _Prerogative_Xml_Data = new Dictionary<int, Prerogative_Entity>();

	public Dictionary<int, Prerogative_Entity> _HuangZuanPrerogative_Xml_Data = new Dictionary<int, Prerogative_Entity>();

	public Dictionary<int, FbXmlData> FbData = new Dictionary<int, FbXmlData>();

	public Dictionary<int, FbModelXmlData> FbModeData = new Dictionary<int, FbModelXmlData>();

	public Dictionary<int, HintData> AllHintData = new Dictionary<int, HintData>();

	public Dictionary<int, HuDongHeroData> AllHuDongUserData = new Dictionary<int, HuDongHeroData>();

	public Dictionary<int, HeroUnlockData> AllHeroUnlock = new Dictionary<int, HeroUnlockData>();

	public Dictionary<int, HeroAwardData> AllHeroAward = new Dictionary<int, HeroAwardData>();

	public Dictionary<int, ShopData> AllShopData = new Dictionary<int, ShopData>();

	public Dictionary<int, ItemData> AllItemData = new Dictionary<int, ItemData>();

	public Dictionary<int, PlayerFaceData> AllFaceData = new Dictionary<int, PlayerFaceData>();

	public Dictionary<int, PlayerPaintData> AllPaintData = new Dictionary<int, PlayerPaintData>();

	public Dictionary<int, HeroSkillInfo> AllHeroSkillInfo = new Dictionary<int, HeroSkillInfo>();

	public Dictionary<int, HeroInfoBg> AllHeroInBg = new Dictionary<int, HeroInfoBg>();

	public Dictionary<int, TaskBaseData> AllTaskObj = new Dictionary<int, TaskBaseData>();

	public Dictionary<int, TaskChapterData> AllTaskChapterObj = new Dictionary<int, TaskChapterData>();

	public Dictionary<int, LoadTipstxtData> AllLoadTipstxtData = new Dictionary<int, LoadTipstxtData>();

	public Dictionary<int, WenJuanXmlData> WenJuanXmlData = new Dictionary<int, WenJuanXmlData>();

	public Dictionary<int, LearnStepData> AllLearnStepData = new Dictionary<int, LearnStepData>();

	public Dictionary<int, ShouChongXmlData> AllShouChongData = new Dictionary<int, ShouChongXmlData>();

	public Dictionary<int, LianXuXmlData> AllLianXuData = new Dictionary<int, LianXuXmlData>();

	public Dictionary<int, LvRewardXmlData> AllLvReward = new Dictionary<int, LvRewardXmlData>();

	public Dictionary<int, MatchModelData> AllMatchMode = new Dictionary<int, MatchModelData>();

	public Dictionary<int, RobotCommonData> AllRobotCommonData = new Dictionary<int, RobotCommonData>();

	public Dictionary<int, RobotAIData> AllRobotAIData = new Dictionary<int, RobotAIData>();

	public Dictionary<int, SkyLadderData> AllSkyLadderData = new Dictionary<int, SkyLadderData>();

	public Dictionary<int, ActDaTingAward> AllActDaTingAward = new Dictionary<int, ActDaTingAward>();

	public Dictionary<int, SignXMLData> AllSignAward = new Dictionary<int, SignXMLData>();

	public Dictionary<int, PveXmlData> AllPveFbData = new Dictionary<int, PveXmlData>();

	public Dictionary<int, PveRewardData> AllPveRewardData = new Dictionary<int, PveRewardData>();

	public int nVersion = 10000;

	public Dictionary<int, RobotUnlockData> AllRobotUnlock = new Dictionary<int, RobotUnlockData>();

	public Dictionary<int, QiangHuaHeroTypeXmlData> AllQiangHuaData = new Dictionary<int, QiangHuaHeroTypeXmlData>();

	public Dictionary<int, SevenTargetData> AllSevenTarget = new Dictionary<int, SevenTargetData>();

	public Dictionary<int, WeekLoginData> AllWeekLogin = new Dictionary<int, WeekLoginData>();

	public Dictionary<int, SkyEveryDayData> AllSkyEveryDay = new Dictionary<int, SkyEveryDayData>();

	public Dictionary<int, NewSoldierActData> AllNewSoldier = new Dictionary<int, NewSoldierActData>();

	public Dictionary<int, WeekendOnlineData> AllWeekendOnline = new Dictionary<int, WeekendOnlineData>();

	public Dictionary<int, KaiXueGiftData> AllKaiXueGift = new Dictionary<int, KaiXueGiftData>();

	public Dictionary<int, MatchRewardActData> AllMatchRewardAct = new Dictionary<int, MatchRewardActData>();

	public Dictionary<int, GoddessGiftData> AllGoddessGift = new Dictionary<int, GoddessGiftData>();

	public Dictionary<int, WeekChargeData> AllWeekCharge = new Dictionary<int, WeekChargeData>();

	public Dictionary<int, LuckyDrawData> AllLuckyDraw = new Dictionary<int, LuckyDrawData>();

	public Dictionary<int, DtsMapXmlData> DtsMapXml = new Dictionary<int, DtsMapXmlData>();

	public Dictionary<int, BOGOActData> AllBOGOActData = new Dictionary<int, BOGOActData>();

	public Dictionary<int, HeroDiscountData> AllHeroDiscountData = new Dictionary<int, HeroDiscountData>();

	public Dictionary<int, MatchNaRewardActData> AllNaMatchRewardAct = new Dictionary<int, MatchNaRewardActData>();

	public Dictionary<int, HeroAllSkillData> HeroAllSkillXml = new Dictionary<int, HeroAllSkillData>();

	public Dictionary<int, RechargeZuanData> AllRechargeZuan = new Dictionary<int, RechargeZuanData>();

	public Dictionary<int, NaLianXuXmlDatas> AllNaLianXuData = new Dictionary<int, NaLianXuXmlDatas>();

	public Dictionary<int, RechargeItemData> AllRechargeItem = new Dictionary<int, RechargeItemData>();

	public Dictionary<int, DiscountItemData> AllDiscountItem = new Dictionary<int, DiscountItemData>();

	public Dictionary<int, HeroLimitBuyData> AllHeroLimitBuyData = new Dictionary<int, HeroLimitBuyData>();

	public Dictionary<int, HuiliuActData> AllHuiliuActData = new Dictionary<int, HuiliuActData>();

	public Dictionary<int, HeroReturnData> AllHeroReturnData = new Dictionary<int, HeroReturnData>();

	public Dictionary<int, DiscountShopData> AllDiscountShopData = new Dictionary<int, DiscountShopData>();

	public Dictionary<int, GeneData> AllGeneData = new Dictionary<int, GeneData>();

	public Dictionary<int, TuijianData> AllTuijianData = new Dictionary<int, TuijianData>();

	public Dictionary<int, FbOpenSetData> AllFbOpenSetData = new Dictionary<int, FbOpenSetData>();

	public Dictionary<int, WishTreeData> AllWishTreeData = new Dictionary<int, WishTreeData>();

	public Dictionary<int, PvpWeekReward> AllPvpWeekReward = new Dictionary<int, PvpWeekReward>();

	public Dictionary<int, OpenHeroActData> AllOpenHeroAct = new Dictionary<int, OpenHeroActData>();

	public Dictionary<int, ExchangeData> AllExchangeData = new Dictionary<int, ExchangeData>();

	public Dictionary<int, MultiBOGOData> AllMultiBOGOData = new Dictionary<int, MultiBOGOData>();

	public Dictionary<int, WinterActData> AllWinterActData = new Dictionary<int, WinterActData>();

	public Dictionary<int, HeroPartsData> AllHeroPartsData = new Dictionary<int, HeroPartsData>();

	public Dictionary<int, JieRiOnline> AllJieRiOnline = new Dictionary<int, JieRiOnline>();

	public Dictionary<int, GuildFuliDay> AllGuildFuliDay = new Dictionary<int, GuildFuliDay>();

	public Dictionary<int, GuildFuliWeek> AllGuildFuliWeek = new Dictionary<int, GuildFuliWeek>();

	private bool m_bLoadData;

	private bool m_bLoadDataCmpl;

	private int m_nAllResNum;

	private int icont;

	private int nResNum;

	private void Start()
	{
	}

	public void LoadConfig()
	{
		fGameManager.m_nJoinState = 3;
		LoadFileDir();
	}

	private void LoadFileDir()
	{
		string url = "files_dir.xml";
		GameRoot.mGlobalAssetManager.LoadDownRequest(url, DownloadFileDirOK, "files_dir", "files_dir.xml");
	}

	private void DownloadFileDirOK(WWW www, object sParam)
	{
		fGameManager.m_nJoinState = 4;
		fGameManager.GetInstance().SetUserLoadStep_log("_load_2_files_dir.xml");
		if (www.error == null)
		{
			doLoadVersion(www);
		}
		else
		{
			WebParam.client_cache = "0";
		}
		LoadLang(nVersion);
	}

	public void LoadLang(int nVer)
	{
		fGameManager.m_nJoinState = 6;
		string text = $"Lang/{WebParam.client_language}.xml";
		GameRoot.mGlobalAssetManager.LoadDownRequest(text, DownloadLangOK, "Lang", text);
	}

	private void DownloadLangOK(WWW www, object sParam)
	{
		if (www.error == null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			string text = www.text;
			text = Regex.Replace(text, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
			xmlDocument.LoadXml(text);
			XmlNodeList childNodes = xmlDocument.SelectSingleNode("/root").ChildNodes;
			foreach (XmlElement item in childNodes)
			{
				if (!LangObj.ContainsKey(int.Parse(item.GetAttribute("id"))))
				{
					LangObj.Add(int.Parse(item.GetAttribute("id")), item.GetAttribute("name").Replace("\\n", "\n"));
				}
			}
			xmlDocument = null;
		}
		else
		{
			Debug.LogError("加载语言包失败." + WebParam.client_language);
		}
		fGameManager.m_nJoinState = 8;
	}

	private void LoadFileDirOK()
	{
	}

	public void LoadConfigXml()
	{
		if (m_bLoadDataCmpl)
		{
			DownLoadPreResOK();
			return;
		}
		if (m_bLoadData && !m_bLoadDataCmpl)
		{
			fGameManager.mloadConfig.LoadConfigXml();
			return;
		}
		m_bLoadData = true;
		fGameManager.m_nJoinState = 10;
		if (WebParam.client_loadtype == "2")
		{
			LoadDataXML();
		}
		if (WebParam.client_loadtype == "1")
		{
			doConfigFile();
		}
	}

	private void LoadDataXML()
	{
		string url = "data.assetbundle";
		GameRoot.mGlobalAssetManager.LoadDownRequest(url, DownloadDataXmlOK, "data.assetbundle", "data.assetbundle");
	}

	private void DownloadDataXmlOK(WWW www, object sParam)
	{
		if (www == null || www.error != null)
		{
			return;
		}
		fGameManager.m_nJoinState = 11;
		if (www.error != null)
		{
			WebParam.client_loadtype = "1";
		}
		else
		{
			UnityEngine.Object[] array = www.assetBundle.LoadAllAssets();
			UnityEngine.Object[] array2 = array;
			foreach (UnityEngine.Object obj in array2)
			{
				m_szData[obj.name + ".xml"] = obj;
			}
		}
		doConfigFile();
	}

	private void doGBFile()
	{
	}

	private void doShieldFile(int nVer)
	{
		string url = "shieldLab.assetbundle";
		GameRoot.mGlobalAssetManager.RequestWithDesVesion(url, DownFinishPrefab, "shieldLab", nVer);
	}

	private void doRandomNameFile(int nVer)
	{
		string url = "randomlab.xml";
		GameRoot.mGlobalAssetManager.RequestWithDesVesion(url, DownFinishPrefab, "randomlab", nVer);
	}

	private void doConfigFile()
	{
		if (WebParam.client_loadtype == "2")
		{
			if (m_szData.ContainsKey("config.xml"))
			{
				doLoadConfig(m_szData["config.xml"].ToString());
			}
			else
			{
				Debug.LogError("doConfigFile:data.assetbundle not find config.xml");
			}
		}
		else
		{
			string url = $"{WebParam.client_language}/config.xml";
			GameRoot.LoadAsset(url, DownFinishPrefab, "config");
		}
	}

	public void DownFinishPrefab(WWW wwwParam, object customParam)
	{
		if (customParam.ToString() == "config")
		{
			doLoadConfig(wwwParam.text);
		}
		else if (customParam.ToString() == "gb2312")
		{
			doLoadGb2312(wwwParam);
		}
		else if (customParam.ToString() == "shieldLab")
		{
			fGameManager.GetInstance().SetUserLoadStep_log("_load_3_shieldLab");
			doLoadShieldLab(wwwParam);
		}
		else if (customParam.ToString() == "randomlab")
		{
			fGameManager.GetInstance().SetUserLoadStep_log("_load_3_randomlab");
			doLoadRandomStr(wwwParam.text);
		}
		else
		{
			Fun.Log("not find---------------------回调:" + customParam);
		}
	}

	private void doLoadGb2312(WWW gbobj)
	{
		isLoadGBEx = true;
		byte[] bytes = gbobj.bytes;
		if (DBCSEncoding.mMemfs == null)
		{
			DBCSEncoding.mMemfs = new MemoryStream(bytes);
		}
	}

	public void doLoadShieldLab(WWW shieldobj)
	{
		shieldobj.assetBundle.LoadAllAssets();
		string text = shieldobj.assetBundle.mainAsset.ToString();
		badCharArr = text.Split('、');
	}

	public void doLoadRandomStr(string stext)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(stext);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			if (item.GetAttribute("id").ToString() == "0")
			{
				RandomNameArr_first = item.Attributes["str"].Value.ToString().Split(',');
			}
			else if (item.GetAttribute("id").ToString() == "1")
			{
				RandomNameArr_second = item.Attributes["str"].Value.ToString().Split(',');
			}
			else if (item.GetAttribute("id").ToString() == "3")
			{
				RandomNameArr_special = item.Attributes["str"].Value.ToString().Split(',');
			}
		}
	}

	public void doLoadfilterchat(WWW shieldobj)
	{
		shieldobj.assetBundle.LoadAllAssets();
		string text = shieldobj.assetBundle.mainAsset.ToString();
		filterChatArr = text.Split('、');
	}

	private void doLoadServerInfo(WWW xmlobj)
	{
		int num = 0;
		string text = string.Empty;
		int num2 = 0;
		XmlDocument xmlDocument = new XmlDocument();
		string text2 = xmlobj.text;
		text2 = Regex.Replace(text2, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(text2);
		XmlNodeList childNodes = xmlDocument.SelectSingleNode("root/server").ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			foreach (XmlElement childNode in item.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "id":
					num = int.Parse(childNode.InnerText);
					break;
				case "ip":
					text = childNode.InnerText;
					break;
				case "port":
					num2 = int.Parse(childNode.InnerText);
					break;
				}
			}
			if (num == 1)
			{
				Debug.Log("XML--ip:" + text + "|port:" + num2);
				SysConfig.g_IP = text;
				SysConfig.g_PORT = num2;
				break;
			}
		}
		xmlDocument = null;
	}

	private void doLoadConfig(string objTxt)
	{
		XmlDocument xmlDocument = new XmlDocument();
		objTxt = Regex.Replace(objTxt, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(objTxt);
		XmlNodeList childNodes = xmlDocument.SelectSingleNode("/data").ChildNodes;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (XmlElement item in childNodes)
		{
			if (item.Name != "resource")
			{
				dictionary.Add(item.Name, item.InnerText);
			}
			else
			{
				dictionary.Add(item.Name, item.InnerXml);
			}
		}
		SysConfig.g_version = dictionary["version"].ToString();
		string downloadResXML = dictionary["resource"].ToString();
		doDownloadRes(downloadResXML);
		fUIManager.SetProgreessShow(bl: true);
		dictionary.Clear();
		xmlDocument = null;
	}

	private string GetVersion(string sPath, string sVersion)
	{
		return sVersion;
	}

	private void doLoadVersion(WWW xmlobj)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string text = xmlobj.text;
		text = Regex.Replace(text, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(text);
		XmlNodeList childNodes = xmlDocument.SelectSingleNode("/data").ChildNodes;
		Asset value = default(Asset);
		foreach (XmlElement item in childNodes)
		{
			if (!SysConfig.FileVersion.ContainsKey(item.GetAttribute("path")))
			{
				value.m_sFile = item.GetAttribute("path");
				value.m_sCrc = item.GetAttribute("crc");
				value.m_sVersion = item.GetAttribute("version");
				SysConfig.FileVersion.Add(value.m_sFile, value);
			}
		}
		fGameManager.m_nJoinState = 5;
		fGameManager.GetInstance().mGameRoot.LoadFirOk();
		xmlDocument = null;
	}

	private void doDownloadRes(string DownloadResXML)
	{
		m_nAllResNum = 0;
		XmlDocument xmlDocument = new XmlDocument();
		DownloadResXML = "<res>" + DownloadResXML + "</res>";
		xmlDocument.LoadXml(DownloadResXML);
		XmlNodeList childNodes = xmlDocument.SelectSingleNode("/res").ChildNodes;
		string empty = string.Empty;
		foreach (XmlElement item in childNodes)
		{
			switch (item.Name)
			{
			case "main":
				Asslist.Add(new string[2]
				{
					item.InnerText,
					Language.GetLang(5002)
				});
				break;
			case "data":
				foreach (XmlElement childNode in item.ChildNodes)
				{
					Asslist.Add(new string[2]
					{
						childNode.InnerText,
						childNode.GetAttribute("title")
					});
				}
				break;
			case "res":
				foreach (XmlElement childNode2 in item.ChildNodes)
				{
					Reslist.Add(new string[2]
					{
						childNode2.InnerText,
						childNode2.GetAttribute("title")
					});
				}
				break;
			}
		}
		xmlDocument = null;
		m_nAllResNum = Asslist.Count + Reslist.Count;
		doWWWResFile();
	}

	private void doWWWResFile()
	{
		string[] array = (string[])Asslist[icont];
		string text = array[0].ToString();
		if (WebParam.client_loadtype == "2")
		{
			text = text.Replace(WebParam.client_language + "/", string.Empty);
			if (m_szData.ContainsKey(text))
			{
				LoadFunOK(m_szData[text].ToString(), text);
				return;
			}
			Debug.LogError("doWWWResFile: data.assetbundle not find " + text + string.Empty);
			LoadFunOK(string.Empty, text);
		}
		else
		{
			string text2 = string.Empty + text + string.Empty;
			seturl(text2);
			GameRoot.LoadAsset(text2, LoadFun, text);
		}
	}

	private void seturl(string surl)
	{
	}

	private void LoadFun(WWW wwwParam, object customParam)
	{
		string text = customParam.ToString();
		LoadFunOK(wwwParam.text, text.Replace(WebParam.client_language + "/", string.Empty));
	}

	private void LoadFunOK(string sText, string path)
	{
		icont++;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		switch (path)
		{
		case "iteminfo.xml":
			ItemDataXml(sText);
			break;
		case "bgloading.xml":
			bgloadingXML(xmlDocument);
			break;
		case "weapon.xml":
			LoadWeaponXmlData(sText);
			break;
		case "dazhao.xml":
			loadDazhaoXmlData(sText);
			break;
		case "buff.xml":
			loadBuffXmlData(sText);
			break;
		case "playerskill.xml":
			ReadAllPlayerSkillXML(sText);
			break;
		case "heroinfo.xml":
			ReadHeroInfoXML(sText);
			break;
		case "materialTag.xml":
			ReadMaterialTagXML(sText);
			break;
		case "mapeffect.xml":
			ReadMapEffectXml(sText);
			break;
		case "Npc.xml":
			LoadNpcXmlData(sText);
			break;
		case "Npc_Derive.xml":
			LoadNpcDeriveXmlData(sText);
			break;
		case "Npc_AI.xml":
			LoadNpcAIXmlData(sText);
			break;
		case "Gem.xml":
			Load_Gem_Xml_Data(sText);
			break;
		case "Graphic_Card_Ladder.xml":
			LoadGraphicCardLadderXmlData(sText);
			break;
		case "Chariot.xml":
			LoadChariotXmlData(sText);
			break;
		case "Elevator.xml":
			Load_Elevator_Xml_Data(sText);
			break;
		case "LanZuanReward.xml":
			Load_Prerogative_Xml_Data(sText);
			break;
		case "HuangZuanReward.xml":
			Load_HuanZuanPrerogative_Xml_Data(sText);
			break;
		case "fbset.xml":
			ReadFbXml(sText);
			break;
		case "fbmodel.xml":
			ReadFbModelXml(sText);
			break;
		case "hint.xml":
			HintDataXML(sText);
			break;
		case "preload.xml":
			ReadLoadPreLoad(sText);
			break;
		case "Hudong.xml":
			AllHuDongXML(sText);
			break;
		case "herounlock.xml":
			ReadHeroUnlockXml(sText);
			break;
		case "heroaward.xml":
			ReadHeroAwardXml(sText);
			break;
		case "playerface.xml":
			ReadPlayerFaceXml(sText);
			break;
		case "playerpaint.xml":
			ReadPlayerPaintXml(sText);
			break;
		case "shopdata.xml":
			ShopDataXml(sText);
			break;
		case "heroskillinfo.xml":
			ReadHeroSkillInfo(sText);
			break;
		case "task.xml":
			TaskDataXml(sText);
			break;
		case "herounlockbg.xml":
			ReadHeroInfoBg(sText);
			break;
		case "loadtipstxt.xml":
			ReadAllLoadTipstxtData(sText);
			break;
		case "NewPlayerLearn.xml":
			LoadLearnXml(sText);
			break;
		case "wenjuan.xml":
			LoadWenJuanDiaoChaData(sText);
			break;
		case "libaoreward.xml":
			LoadLiBaoData(sText);
			break;
		case "MatchModel.xml":
			MatchModelXml(sText);
			break;
		case "robot.xml":
			LoadRobotCommonData(sText);
			break;
		case "robot_ai.xml":
			LoadRobotAIData(sText);
			break;
		case "act_skyladder.xml":
			LoadSkyLadderData(sText);
			break;
		case "actdatingaward.xml":
			LoadActAwardData(sText);
			break;
		case "SignReward.xml":
			LoadSignAwardData(sText);
			break;
		case "pvedata.xml":
			LoadPveData(sText);
			break;
		case "monsterunlock.xml":
			ReadRobotUnlockXml(sText);
			break;
		case "qianghuadata.xml":
			LoadQiangHuaData(sText);
			break;
		case "sevenday.xml":
			LoadSevenTargetData(sText);
			break;
		case "act_weeklogin.xml":
			LoadWeekLoginData(sText);
			break;
		case "act_skyeveryday.xml":
			LoadSkyEveryDayData(sText);
			break;
		case "act_newsoldier.xml":
			LoadNewSoldierActData(sText);
			break;
		case "act_weekendonline.xml":
			LoadWeekendOnlineData(sText);
			break;
		case "act_kaixuegift.xml":
			LoadKaiXueGiftData(sText);
			break;
		case "act_matchreward.xml":
			LoadMatchRewardData(sText);
			break;
		case "act_namatchreward.xml":
			LoadNaMatchRewardData(sText);
			break;
		case "act_goddessgift.xml":
			LoadGoddessGiftData(sText);
			break;
		case "act_weekcharge.xml":
			LoadWeekChargeData(sText);
			break;
		case "dtsmap.xml":
			LoadDtsMapXmlData(sText);
			break;
		case "act_luckydraw.xml":
			LoadLuckyDrawData(sText);
			break;
		case "act_bogoact.xml":
			LoadBOGOActData(sText);
			break;
		case "heroskill.xml":
			LoadHeroAllSkillData(sText);
			break;
		case "act_herodiscount.xml":
			LoadHeroDiscountData(sText);
			break;
		case "act_rechargezuan.xml":
			LoadRechargeZuanData(sText);
			break;
		case "NaLianXureward.xml":
			LoadNaLianXuData(sText);
			break;
		case "act_rechargeitem.xml":
			LoadRechargeItemData(sText);
			break;
		case "act_discountitem.xml":
			LoadDiscountItemData(sText);
			break;
		case "act_herolimitbuy.xml":
			LoadHeroLimitBuyData(sText);
			break;
		case "act_huiliuact.xml":
			LoadHuiliuActData(sText);
			break;
		case "taskchapter.xml":
			TaskChapterDataXml(sText);
			break;
		case "act_heroreturn.xml":
			LoadHeroReturnData(sText);
			break;
		case "act_discountshop.xml":
			LoadDiscountShopData(sText);
			break;
		case "genedata.xml":
			LoadGeneData(sText);
			break;
		case "act_tuijian.xml":
			LoadTuijianData(sText);
			break;
		case "fbopenset.xml":
			LoadFbOpenSetData(sText);
			break;
		case "act_wishtree.xml":
			LoadWishTreeData(sText);
			break;
		case "act_pvpeveryweek.xml":
			LoadPvpWeekReward(sText);
			break;
		case "act_openhero.xml":
			LoadOpenHeroAct(sText);
			break;
		case "exchangecenter.xml":
			LoadExchangeData(sText);
			break;
		case "act_multibogo.xml":
			LoadMultiBOGOData(sText);
			break;
		case "act_winteract.xml":
			LoadWinterActData(sText);
			break;
		case "heroparts.xml":
			LoadHeroPartsData(sText);
			break;
		case "act_jierilogin.xml":
			LoadJieRiOnlineData(sText);
			break;
		case "guildfuli.xml":
			LoadGuildFuliData(sText);
			break;
		}
		if (icont < Asslist.Count)
		{
			doWWWResFile();
			return;
		}
		Asslist.Clear();
		m_szData.Clear();
		DownLoadConfigRes();
	}

	private void bgloadingXML(XmlDocument xmldoc)
	{
		SysData.m_bgloading.Clear();
		XmlNode xmlNode = xmldoc.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		int num = 0;
		foreach (XmlElement item in childNodes)
		{
			bgloading bgloading2 = new bgloading();
			bgloading2.Init(item);
			SysData.m_bgloading.Add(num, bgloading2);
			num++;
		}
	}

	private void DownLoadConfigRes()
	{
		if (nResNum >= Reslist.Count)
		{
			Reslist.Clear();
			DownLoadPreResOK();
			return;
		}
		string[] array = (string[])Reslist[nResNum];
		string text = array[0].ToString();
		string text2 = string.Empty + text + string.Empty;
		string value = $"{SysConfig.streamPath}/UI/";
		if (text2.Contains(value))
		{
			GameRoot.LoadAsset(text2, LoadResFun, text);
		}
		else
		{
			GameRoot.LoadAsset(text2, LoadResFun, text);
		}
	}

	private void LoadResFun(WWW wwwParam, object customParam)
	{
		icont++;
		nResNum++;
		if (icont < m_nAllResNum)
		{
			DownLoadConfigRes();
		}
		else
		{
			Reslist.Clear();
			DownLoadPreResOK();
		}
		if (customParam as string == "UI/UIAssets/Atlas/UICommon.assetbundle")
		{
			wwwParam.assetBundle.LoadAllAssets();
		}
		else if (customParam as string == "UI/common_shader.unity3d")
		{
			Debug.Log("先屏蔽公用shader");
		}
		if (customParam is string text && text == "ani/FPS_Hand_Animator_Controller.assetbundle")
		{
			RuntimeAnimatorController value = (RuntimeAnimatorController)wwwParam.assetBundle.mainAsset;
			SysConfig.allAni.Add("FPS_Hand_Animator_Controller", value);
		}
	}

	private void DownLoadPreResOK()
	{
		Debug.Log("预下载资源完成");
		fGameManager.m_nJoinState = 12;
		m_bLoadDataCmpl = true;
		fUIManager.GetInstance().ProgressChange(boo: true, "linksocket", 1f, 0.34f);
		fGameManager.GetInstance().ConnectToHall();
		fUIManager.SetProgreessShow(bl: false);
	}

	public void onlineLoadXml(string fileName)
	{
		string text = string.Empty + fileName + string.Empty;
		seturl(text);
		GameRoot.LoadAsset(text, LoadFun, fileName);
	}

	public string[] GetbadCharArr()
	{
		if (badCharArr != null)
		{
			return badCharArr;
		}
		return null;
	}

	public string[] GetfilterChatArr()
	{
		if (filterChatArr != null)
		{
			return filterChatArr;
		}
		return null;
	}

	public string[] GetRandomNameArr_first()
	{
		if (RandomNameArr_first != null)
		{
			return RandomNameArr_first;
		}
		return null;
	}

	public string[] GetRandomNameArr_second()
	{
		if (RandomNameArr_second != null)
		{
			return RandomNameArr_second;
		}
		return null;
	}

	public string[] GetRandomNameArr_special()
	{
		if (RandomNameArr_special != null)
		{
			return RandomNameArr_special;
		}
		return null;
	}

	private void LoadWeaponXmlData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			WeaponData weaponData = new WeaponData();
			weaponData.Init(item);
			WeaponXmlData.Add(weaponData.id, weaponData);
		}
	}

	private void loadDazhaoXmlData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			dazhaoData dazhaoData2 = new dazhaoData();
			dazhaoData2.Init(item);
			AllDazhaoObj.Add(dazhaoData2.id, dazhaoData2);
		}
	}

	private void loadBuffXmlData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			buffData buffData2 = new buffData();
			buffData2.Init(item);
			AllBuffObj.Add(buffData2.id, buffData2);
		}
	}

	private void ReadLoadPreLoad(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			PreloadData preloadData = new PreloadData();
			preloadData.Init(item);
			AllProLodaList.Add(preloadData.nId, preloadData);
		}
	}

	private void ReadMaterialTagXML(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			MaterialTag materialTag = new MaterialTag();
			materialTag.Init(item);
			AllMaterialObj.Add(materialTag.id, materialTag);
		}
	}

	private void ReadAllPlayerSkillXML(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			PlayerSkillData playerSkillData = new PlayerSkillData();
			playerSkillData.Init(item);
			AllPlayerSkill.Add(playerSkillData.id, playerSkillData);
		}
	}

	private void ReadHeroInfoXML(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HeroData heroData = new HeroData();
			heroData.Init(item);
			AllHeroList.Add(heroData.id, heroData);
			int hcareer = heroData.hcareer;
			if (!HeroCareerList.ContainsKey(hcareer))
			{
				HeroCareerList.Add(hcareer, new ArrayList());
			}
			HeroCareerList[hcareer].Add(heroData.id);
		}
	}

	private void ReadMapEffectXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			MapEffectData mapEffectData = new MapEffectData();
			mapEffectData.Init(item);
			AllMapEffectObj.Add(mapEffectData.id, mapEffectData);
		}
	}

	private void LoadNpcXmlData(string _Text)
	{
		Npc_Xml_Data npc_Xml_Data = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(_Text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			npc_Xml_Data = new Npc_Xml_Data();
			npc_Xml_Data.Initialize(item);
			if (!_Npc_Xml_Data.ContainsKey(npc_Xml_Data.Index))
			{
				_Npc_Xml_Data.Add(npc_Xml_Data.Index, npc_Xml_Data.EntityComponent);
			}
			else
			{
				_Npc_Xml_Data[npc_Xml_Data.Index] = npc_Xml_Data.EntityComponent;
			}
		}
	}

	private void LoadNpcDeriveXmlData(string _Text)
	{
		Npc_Xml_Data_Derive npc_Xml_Data_Derive = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(_Text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			npc_Xml_Data_Derive = new Npc_Xml_Data_Derive();
			npc_Xml_Data_Derive.Initialize(item);
			if (!_Npc_Derive_Xml_Data.ContainsKey(npc_Xml_Data_Derive.EntityComponent.Npc_ID))
			{
				_Npc_Derive_Xml_Data.Add(npc_Xml_Data_Derive.EntityComponent.Npc_ID, npc_Xml_Data_Derive.EntityComponent);
			}
			else
			{
				_Npc_Derive_Xml_Data[npc_Xml_Data_Derive.EntityComponent.Npc_ID] = npc_Xml_Data_Derive.EntityComponent;
			}
		}
	}

	private void LoadNpcAIXmlData(string _Text)
	{
		Npc_Xml_Data_AI npc_Xml_Data_AI = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(_Text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			npc_Xml_Data_AI = new Npc_Xml_Data_AI();
			npc_Xml_Data_AI.Initialize(item);
			if (!_Npc_AI_Xml_Data.ContainsKey(npc_Xml_Data_AI.EntityComponent.Index))
			{
				_Npc_AI_Xml_Data.Add(npc_Xml_Data_AI.EntityComponent.Index, npc_Xml_Data_AI.EntityComponent);
			}
			else
			{
				_Npc_AI_Xml_Data[npc_Xml_Data_AI.EntityComponent.Index] = npc_Xml_Data_AI.EntityComponent;
			}
		}
	}

	private void Load_Gem_Xml_Data(string _Text)
	{
		Gem_Xml_Data gem_Xml_Data = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(_Text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			gem_Xml_Data = new Gem_Xml_Data();
			gem_Xml_Data.Initialize(item);
			if (!Gem_Xml_Data.ContainsKey(gem_Xml_Data.EntityComponent.Index))
			{
				Gem_Xml_Data.Add(gem_Xml_Data.EntityComponent.Index, gem_Xml_Data.EntityComponent);
			}
			else
			{
				Gem_Xml_Data[gem_Xml_Data.EntityComponent.Index] = gem_Xml_Data.EntityComponent;
			}
		}
	}

	private void LoadGraphicCardLadderXmlData(string _Text)
	{
		Graphic_Card_Ladder_Xml_Data graphic_Card_Ladder_Xml_Data = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(_Text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			graphic_Card_Ladder_Xml_Data = new Graphic_Card_Ladder_Xml_Data();
			graphic_Card_Ladder_Xml_Data.Initialize(item);
			if (!_Graphic_Card_Ladder_Xml_Data.ContainsKey(graphic_Card_Ladder_Xml_Data.Entity_Component.Name))
			{
				_Graphic_Card_Ladder_Xml_Data.Add(graphic_Card_Ladder_Xml_Data.Entity_Component.Name, graphic_Card_Ladder_Xml_Data.Entity_Component);
			}
			else
			{
				_Graphic_Card_Ladder_Xml_Data[graphic_Card_Ladder_Xml_Data.Entity_Component.Name] = graphic_Card_Ladder_Xml_Data.Entity_Component;
			}
		}
	}

	private void LoadChariotXmlData(string _Text)
	{
		Chariot_Xml_Data chariot_Xml_Data = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(_Text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			chariot_Xml_Data = new Chariot_Xml_Data();
			chariot_Xml_Data.Initialize(item);
			if (!_Chariot_Xml_Data.ContainsKey(chariot_Xml_Data.EntityComponent.Npc_ID))
			{
				_Chariot_Xml_Data.Add(chariot_Xml_Data.EntityComponent.Npc_ID, chariot_Xml_Data.EntityComponent);
			}
			else
			{
				_Chariot_Xml_Data[chariot_Xml_Data.EntityComponent.Npc_ID] = chariot_Xml_Data.EntityComponent;
			}
		}
	}

	private void Load_Elevator_Xml_Data(string _Text)
	{
		Elevator_Xml_Data elevator_Xml_Data = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(_Text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			elevator_Xml_Data = new Elevator_Xml_Data();
			elevator_Xml_Data.Initialize(item);
			if (!_Elevator_Xml_Data.ContainsKey(elevator_Xml_Data.EntityComponent.Npc_ID))
			{
				_Elevator_Xml_Data.Add(elevator_Xml_Data.EntityComponent.Npc_ID, elevator_Xml_Data.EntityComponent);
			}
			else
			{
				_Elevator_Xml_Data[elevator_Xml_Data.EntityComponent.Npc_ID] = elevator_Xml_Data.EntityComponent;
			}
		}
	}

	private void Load_Prerogative_Xml_Data(string _Text)
	{
		Prerogative_Xml_Data prerogative_Xml_Data = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(_Text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			prerogative_Xml_Data = new Prerogative_Xml_Data();
			prerogative_Xml_Data.Initialize(item);
			if (!_Prerogative_Xml_Data.ContainsKey(prerogative_Xml_Data.Entity_Component.ID))
			{
				_Prerogative_Xml_Data.Add(prerogative_Xml_Data.Entity_Component.ID, prerogative_Xml_Data.Entity_Component);
			}
			else
			{
				_Prerogative_Xml_Data[prerogative_Xml_Data.Entity_Component.ID] = prerogative_Xml_Data.Entity_Component;
			}
		}
	}

	private void Load_HuanZuanPrerogative_Xml_Data(string _Text)
	{
		Prerogative_Xml_Data prerogative_Xml_Data = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(_Text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			prerogative_Xml_Data = new Prerogative_Xml_Data();
			prerogative_Xml_Data.Initialize(item);
			if (!_HuangZuanPrerogative_Xml_Data.ContainsKey(prerogative_Xml_Data.Entity_Component.ID))
			{
				_HuangZuanPrerogative_Xml_Data.Add(prerogative_Xml_Data.Entity_Component.ID, prerogative_Xml_Data.Entity_Component);
			}
			else
			{
				_HuangZuanPrerogative_Xml_Data[prerogative_Xml_Data.Entity_Component.ID] = prerogative_Xml_Data.Entity_Component;
			}
		}
	}

	private void ReadFbXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			FbXmlData fbXmlData = new FbXmlData();
			fbXmlData.Init(item);
			FbData.Add(fbXmlData.nId, fbXmlData);
		}
	}

	private void ReadFbModelXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(sText);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			FbModelXmlData fbModelXmlData = new FbModelXmlData();
			fbModelXmlData.Init(item);
			FbModeData.Add(fbModelXmlData.nId, fbModelXmlData);
		}
	}

	private void HintDataXML(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HintData hintData = new HintData();
			hintData.Init(item);
			AllHintData.Add(hintData.nID, hintData);
		}
	}

	private void AllHuDongXML(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HuDongHeroData huDongHeroData = new HuDongHeroData();
			huDongHeroData.Init(item);
			AllHuDongUserData.Add(huDongHeroData.id, huDongHeroData);
		}
	}

	private void ReadHeroUnlockXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		int num = 0;
		foreach (XmlElement item in childNodes)
		{
			HeroUnlockData heroUnlockData = new HeroUnlockData();
			heroUnlockData.Init(item, num);
			AllHeroUnlock.Add(heroUnlockData.key, heroUnlockData);
			num++;
		}
	}

	private void ReadHeroAwardXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HeroAwardData heroAwardData = new HeroAwardData();
			heroAwardData.Init(item);
			AllHeroAward.Add(heroAwardData.key, heroAwardData);
		}
	}

	private void ShopDataXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			ShopData shopData = new ShopData();
			shopData.Init(item);
			AllShopData.Add(shopData.id, shopData);
			ShopManager.GetInstance().OnInitShopData(shopData);
		}
	}

	private void ItemDataXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			ItemData itemData = new ItemData();
			itemData.Init(item);
			AllItemData.Add(itemData.m_nItemId, itemData);
		}
	}

	private void MatchModelXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			MatchModelData matchModelData = new MatchModelData();
			matchModelData.Init(item);
			AllMatchMode.Add(matchModelData.m_nId, matchModelData);
		}
	}

	private void ReadPlayerFaceXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		int num = 0;
		foreach (XmlElement item in childNodes)
		{
			PlayerFaceData playerFaceData = new PlayerFaceData();
			playerFaceData.Init(item, num);
			AllFaceData.Add(playerFaceData.key, playerFaceData);
			num++;
		}
	}

	private void ReadPlayerPaintXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		int num = 0;
		foreach (XmlElement item in childNodes)
		{
			PlayerPaintData playerPaintData = new PlayerPaintData();
			playerPaintData.Init(item, num);
			AllPaintData.Add(playerPaintData.nPaintId, playerPaintData);
			num++;
		}
	}

	private void ReadHeroSkillInfo(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HeroSkillInfo heroSkillInfo = new HeroSkillInfo();
			heroSkillInfo.Init(item);
			AllHeroSkillInfo.Add(heroSkillInfo.key, heroSkillInfo);
		}
	}

	private void TaskDataXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			TaskBaseData taskBaseData = new TaskBaseData();
			taskBaseData.Init(item);
			AllTaskObj.Add(taskBaseData.m_nTaskId, taskBaseData);
		}
	}

	private void TaskChapterDataXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			TaskChapterData taskChapterData = new TaskChapterData();
			taskChapterData.Init(item);
			AllTaskChapterObj.Add(taskChapterData.m_nChapterId, taskChapterData);
		}
	}

	private void ReadHeroInfoBg(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HeroInfoBg heroInfoBg = new HeroInfoBg();
			heroInfoBg.Init(item);
			AllHeroInBg.Add(heroInfoBg.nID, heroInfoBg);
		}
	}

	private void ReadAllLoadTipstxtData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			LoadTipstxtData loadTipstxtData = new LoadTipstxtData();
			loadTipstxtData.Init(item);
			AllLoadTipstxtData.Add(loadTipstxtData.m_nId, loadTipstxtData);
		}
	}

	private void LoadLearnXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			LearnStepData learnStepData = new LearnStepData();
			learnStepData.Init(item);
			AllLearnStepData.Add(learnStepData.id, learnStepData);
		}
	}

	private void LoadWenJuanDiaoChaData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.Log("LoadWenJuanDiaoChaData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			WenJuanXmlData wenJuanXmlData = new WenJuanXmlData();
			wenJuanXmlData.Init(item);
			WenJuanXmlData.Add(wenJuanXmlData.wId, wenJuanXmlData);
		}
	}

	private void LoadLiBaoData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.Log("LoadLiBaoData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			if (item.Name == "s")
			{
				ShouChongXmlData shouChongXmlData = new ShouChongXmlData();
				shouChongXmlData.Init(item);
				AllShouChongData.Add(shouChongXmlData.id, shouChongXmlData);
			}
			else if (item.Name == "l")
			{
				LvRewardXmlData lvRewardXmlData = new LvRewardXmlData();
				lvRewardXmlData.Init(item);
				AllLvReward.Add(lvRewardXmlData.id, lvRewardXmlData);
			}
			else
			{
				LianXuXmlData lianXuXmlData = new LianXuXmlData();
				lianXuXmlData.Init(item);
				AllLianXuData.Add(lianXuXmlData.id, lianXuXmlData);
			}
		}
	}

	private void LoadRobotCommonData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			RobotCommonData robotCommonData = new RobotCommonData();
			robotCommonData.Init(item);
			AllRobotCommonData.Add(robotCommonData.key, robotCommonData);
		}
	}

	private void LoadRobotAIData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			RobotAIData robotAIData = new RobotAIData();
			robotAIData.Init(item);
			AllRobotAIData.Add(robotAIData.key, robotAIData);
		}
	}

	private void LoadSkyLadderData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			SkyLadderData skyLadderData = new SkyLadderData();
			skyLadderData.Init(item);
			AllSkyLadderData.Add(skyLadderData.nId, skyLadderData);
		}
	}

	public Dictionary<int, object> GetItemData(int index)
	{
		Dictionary<int, object> dictionary = new Dictionary<int, object>();
		if (Fun.GetQQ_Zuan_Type() == "hz")
		{
			return fGameManager.mloadConfig._HuangZuanPrerogative_Xml_Data[index].Item_Data;
		}
		return fGameManager.mloadConfig._Prerogative_Xml_Data[index].Item_Data;
	}

	private void LoadActAwardData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadActAwardData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			ActDaTingAward actDaTingAward = new ActDaTingAward();
			actDaTingAward.InitData(item, isnew: false);
			AllActDaTingAward.Add(actDaTingAward.id, actDaTingAward);
		}
	}

	private void LoadSignAwardData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadSignAwardData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			SignXMLData signXMLData = new SignXMLData();
			signXMLData.Init(item);
			AllSignAward.Add(signXMLData.id, signXMLData);
		}
	}

	private void LoadPveData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadPveData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			if (item.Name == "f")
			{
				PveRewardData pveRewardData = new PveRewardData();
				pveRewardData.Init(item);
				AllPveRewardData.Add(pveRewardData.fbId, pveRewardData);
			}
			else
			{
				PveXmlData pveXmlData = new PveXmlData();
				pveXmlData.Init(item);
				AllPveFbData.Add(pveXmlData.nId, pveXmlData);
			}
		}
	}

	private void ReadRobotUnlockXml(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string input = sText;
		input = Regex.Replace(input, "<!--[^-]*-->", string.Empty, RegexOptions.IgnoreCase);
		xmlDocument.LoadXml(input);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		int num = 0;
		foreach (XmlElement item in childNodes)
		{
			RobotUnlockData robotUnlockData = new RobotUnlockData();
			robotUnlockData.Init(item, num);
			AllRobotUnlock.Add(robotUnlockData.key, robotUnlockData);
			num++;
		}
	}

	private void LoadQiangHuaData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadQiangHuaData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			QiangHuaHeroTypeXmlData qiangHuaHeroTypeXmlData = new QiangHuaHeroTypeXmlData();
			qiangHuaHeroTypeXmlData.Init(item);
			AllQiangHuaData.Add(qiangHuaHeroTypeXmlData.nType, qiangHuaHeroTypeXmlData);
		}
	}

	private void LoadSevenTargetData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadSevenTargetData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			SevenTargetData sevenTargetData = new SevenTargetData();
			sevenTargetData.Init(item);
			AllSevenTarget.Add(sevenTargetData.nId, sevenTargetData);
		}
	}

	private void LoadWeekLoginData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadWeekLoginData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			WeekLoginData weekLoginData = new WeekLoginData();
			weekLoginData.Init(item);
			AllWeekLogin.Add(weekLoginData.nId, weekLoginData);
		}
	}

	private void LoadSkyEveryDayData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadSkyEveryDayData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			SkyEveryDayData skyEveryDayData = new SkyEveryDayData();
			skyEveryDayData.Init(item);
			AllSkyEveryDay.Add(skyEveryDayData.nId, skyEveryDayData);
		}
	}

	private void LoadNewSoldierActData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadNewSoldierActData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			NewSoldierActData newSoldierActData = new NewSoldierActData();
			newSoldierActData.Init(item);
			AllNewSoldier.Add(newSoldierActData.nId, newSoldierActData);
		}
	}

	private void LoadWeekendOnlineData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadWeekendOnlineData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			WeekendOnlineData weekendOnlineData = new WeekendOnlineData();
			weekendOnlineData.Init(item);
			AllWeekendOnline.Add(weekendOnlineData.nId, weekendOnlineData);
		}
	}

	private void LoadKaiXueGiftData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadKaiXueGiftData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			KaiXueGiftData kaiXueGiftData = new KaiXueGiftData();
			kaiXueGiftData.Init(item);
			AllKaiXueGift.Add(kaiXueGiftData.nId, kaiXueGiftData);
		}
	}

	private void LoadMatchRewardData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadMatchRewardData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			MatchRewardActData matchRewardActData = new MatchRewardActData();
			matchRewardActData.Init(item);
			AllMatchRewardAct.Add(matchRewardActData.nId, matchRewardActData);
		}
	}

	private void LoadNaMatchRewardData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadNaMatchRewardData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			MatchNaRewardActData matchNaRewardActData = new MatchNaRewardActData();
			matchNaRewardActData.Init(item);
			AllNaMatchRewardAct.Add(matchNaRewardActData.nId, matchNaRewardActData);
		}
	}

	private void LoadGoddessGiftData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadGoddessGiftData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			GoddessGiftData goddessGiftData = new GoddessGiftData();
			goddessGiftData.Init(item);
			AllGoddessGift.Add(goddessGiftData.nId, goddessGiftData);
		}
	}

	private void LoadWeekChargeData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadWeekChargeData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			WeekChargeData weekChargeData = new WeekChargeData();
			weekChargeData.Init(item);
			AllWeekCharge.Add(weekChargeData.nId, weekChargeData);
		}
	}

	private void LoadHeroAllSkillData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadHeroAllSkillData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HeroAllSkillData heroAllSkillData = new HeroAllSkillData();
			heroAllSkillData.Init(item);
			HeroAllSkillXml.Add(heroAllSkillData.nId, heroAllSkillData);
		}
	}

	private void LoadDtsMapXmlData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadDtsMapXmlData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			DtsMapXmlData dtsMapXmlData = new DtsMapXmlData();
			dtsMapXmlData.Init(item);
			DtsMapXml.Add(dtsMapXmlData.nId, dtsMapXmlData);
		}
	}

	private void LoadLuckyDrawData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadLuckyDrawData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			LuckyDrawData luckyDrawData = new LuckyDrawData();
			luckyDrawData.Init(item);
			AllLuckyDraw.Add(luckyDrawData.nId, luckyDrawData);
		}
	}

	private void LoadBOGOActData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadBOGOActData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			BOGOActData bOGOActData = new BOGOActData();
			bOGOActData.Init(item);
			AllBOGOActData.Add(bOGOActData.nId, bOGOActData);
		}
	}

	private void LoadHeroDiscountData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadHeroDiscountData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HeroDiscountData heroDiscountData = new HeroDiscountData();
			heroDiscountData.Init(item);
			AllHeroDiscountData.Add(heroDiscountData.nId, heroDiscountData);
		}
	}

	private void LoadRechargeZuanData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadRechargeZuanData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			RechargeZuanData rechargeZuanData = new RechargeZuanData();
			rechargeZuanData.Init(item);
			AllRechargeZuan.Add(rechargeZuanData.nId, rechargeZuanData);
		}
	}

	private void LoadNaLianXuData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.Log("LoadNaLianXuData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			NaLianXuXmlDatas naLianXuXmlDatas = new NaLianXuXmlDatas();
			naLianXuXmlDatas.Init(item);
			AllNaLianXuData.Add(naLianXuXmlDatas.id, naLianXuXmlDatas);
		}
	}

	private void LoadRechargeItemData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadRechargeItemData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			RechargeItemData rechargeItemData = new RechargeItemData();
			rechargeItemData.Init(item);
			AllRechargeItem.Add(rechargeItemData.nId, rechargeItemData);
		}
	}

	private void LoadDiscountItemData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadDiscountItemData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			DiscountItemData discountItemData = new DiscountItemData();
			discountItemData.Init(item);
			AllDiscountItem.Add(discountItemData.nId, discountItemData);
		}
	}

	private void LoadHeroLimitBuyData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadHeroLimitBuyData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HeroLimitBuyData heroLimitBuyData = new HeroLimitBuyData();
			heroLimitBuyData.Init(item);
			AllHeroLimitBuyData.Add(heroLimitBuyData.nId, heroLimitBuyData);
		}
	}

	private void LoadHuiliuActData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadHuiliuActData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HuiliuActData huiliuActData = new HuiliuActData();
			huiliuActData.Init(item);
			AllHuiliuActData.Add(huiliuActData.nId, huiliuActData);
		}
	}

	private void LoadHeroReturnData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadHeroReturnData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HeroReturnData heroReturnData = new HeroReturnData();
			heroReturnData.Init(item);
			AllHeroReturnData.Add(heroReturnData.nId, heroReturnData);
		}
	}

	private void LoadDiscountShopData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadDiscountShopData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			DiscountShopData discountShopData = new DiscountShopData();
			discountShopData.Init(item);
			AllDiscountShopData.Add(discountShopData.nId, discountShopData);
		}
	}

	private void LoadGeneData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadGeneData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			GeneData geneData = new GeneData();
			geneData.Init(item);
			AllGeneData.Add(geneData.nStep, geneData);
		}
	}

	private void LoadTuijianData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadTuijianData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			TuijianData tuijianData = new TuijianData();
			tuijianData.Init(item);
			AllTuijianData.Add(tuijianData.nId, tuijianData);
		}
	}

	private void LoadFbOpenSetData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadFbOpenSetData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			FbOpenSetData fbOpenSetData = new FbOpenSetData();
			fbOpenSetData.Init(item);
			AllFbOpenSetData.Add(fbOpenSetData.nId, fbOpenSetData);
		}
	}

	private void LoadWishTreeData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadWishTreeData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			WishTreeData wishTreeData = new WishTreeData();
			wishTreeData.Init(item);
			AllWishTreeData.Add(wishTreeData.nId, wishTreeData);
		}
	}

	private void LoadPvpWeekReward(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadPvpWeekReward error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			PvpWeekReward pvpWeekReward = new PvpWeekReward();
			pvpWeekReward.Init(item);
			AllPvpWeekReward.Add(pvpWeekReward.nId, pvpWeekReward);
		}
	}

	private void LoadOpenHeroAct(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadOpenHeroAct error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			OpenHeroActData openHeroActData = new OpenHeroActData();
			openHeroActData.Init(item);
			AllOpenHeroAct.Add(openHeroActData.nId, openHeroActData);
		}
	}

	private void LoadExchangeData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadExchangeData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			ExchangeData exchangeData = new ExchangeData();
			exchangeData.Init(item);
			AllExchangeData.Add(exchangeData.nId, exchangeData);
		}
	}

	private void LoadMultiBOGOData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadMultiBOGOData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			MultiBOGOData multiBOGOData = new MultiBOGOData();
			multiBOGOData.Init(item);
			AllMultiBOGOData.Add(multiBOGOData.nId, multiBOGOData);
		}
	}

	private void LoadWinterActData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadWinterActData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			WinterActData winterActData = new WinterActData();
			winterActData.Init(item);
			AllWinterActData.Add(winterActData.nId, winterActData);
		}
	}

	private void LoadHeroPartsData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadHeroPartsData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			HeroPartsData heroPartsData = new HeroPartsData();
			heroPartsData.Init(item);
			AllHeroPartsData.Add(heroPartsData.nId, heroPartsData);
		}
	}

	private void LoadJieRiOnlineData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadJieRiOnlineData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			JieRiOnline jieRiOnline = new JieRiOnline();
			jieRiOnline.Init(item);
			AllJieRiOnline.Add(jieRiOnline.nId, jieRiOnline);
		}
	}

	private void LoadGuildFuliData(string sText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(sText);
		}
		catch (Exception ex)
		{
			Debug.LogError("LoadGuildFuliData error" + ex.Message);
			return;
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("root");
		XmlNodeList childNodes = xmlNode.ChildNodes;
		foreach (XmlElement item in childNodes)
		{
			if (item.Name == "d")
			{
				GuildFuliDay guildFuliDay = new GuildFuliDay();
				guildFuliDay.Init(item);
				AllGuildFuliDay.Add(guildFuliDay.nDay, guildFuliDay);
			}
			if (item.Name == "w")
			{
				GuildFuliWeek guildFuliWeek = new GuildFuliWeek();
				guildFuliWeek.Init(item);
				AllGuildFuliWeek.Add(guildFuliWeek.nId, guildFuliWeek);
			}
		}
	}
}
