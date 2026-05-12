using System.Collections;
using System.Collections.Generic;

public class ActivityManager
{
	public const int ACT_TYPE_OPENHERO = 1;

	public const int ACT_TYPE_SKYLADDER = 2;

	public const int ACT_TYPE_TEACHER = 3;

	public const int ACT_TYPE_USERLV = 10;

	public const int ACT_TYPE_SIGN = 11;

	public const int ACT_TYPE_EXPBUFF = 12;

	public const int ACT_TYPE_CDK = 13;

	public const int ACT_TYPE_CARNIVAL = 16;

	public const int ACT_TYPE_ONLINE = 17;

	public const int ACT_TYPE_ONTIME = 18;

	public const int ACT_TYPE_SKYACT = 19;

	public const int ACT_TYPE_WEEKLOGIN = 20;

	public const int ACT_TYPE_SKYEVERYDAY = 21;

	public const int ACT_TYPE_NEWSOLDIER = 22;

	public const int ACT_TYPE_WEEKENDONLINE = 23;

	public const int ACT_TYPE_KAIXUEGIFT = 24;

	public const int ACT_TYPE_MATCHREWARD = 25;

	public const int ACT_TYPE_GODDESSGIFT = 26;

	public const int ACT_TYPE_WEEKCHARGE = 27;

	public const int ACT_TYPE_LUCKYDRAW = 28;

	public const int ACT_TYPE_BOGOACT = 29;

	public const int ACT_TYPE_HERODISCOUNT = 30;

	public const int ACT_TYPE_RECHARGEZUAN = 31;

	public const int ACT_TYPE_NATIONALDAYLIANXU = 32;

	public const int ACT_TYPE_NAMATCHREWARD = 33;

	public const int ACT_TYPE_RECHARGEITEM = 34;

	public const int ACT_TYPE_DISCOUNTITEM = 35;

	public const int ACT_TYPE_HEROLIMITBUY = 36;

	public const int ACT_TYPE_HUILIUACT = 37;

	public const int ACT_TYPE_HERORETURN = 38;

	public const int ACT_TYPE_DISCOUNTSHOP = 39;

	public const int ACT_TYPE_TUIJIAN = 40;

	public const int ACT_TYPE_FBOPENODD = 41;

	public const int ACT_TYPE_FBOPENEVEN = 42;

	public const int ACT_TYPE_WISHTREE = 43;

	public const int ACT_TYPE_PVPWEEKREWARD = 44;

	public const int ACT_TYPE_MULTIBOGO = 45;

	public const int ACT_TYPE_WINTERACT = 46;

	public const int ACT_TYPE_SKINDISCOUNT = 47;

	public const int ACT_TYPE_JIERILOGIN = 48;

	private static ActivityManager instance;

	private Dictionary<int, ActivityData> allActData = new Dictionary<int, ActivityData>();

	public string sServerStart;

	public string sServerMerge;

	public bool JoinTestButState;

	public ArrayList JoinTestActData = new ArrayList();

	public ArrayList szSevenTargetByDay = new ArrayList();

	public ArrayList m_szLuckyDrawRank = new ArrayList();

	private ArrayList m_szSevenTargetData = new ArrayList();

	public static ActivityManager GetInstance()
	{
		if (instance == null)
		{
			instance = new ActivityManager();
		}
		return instance;
	}

	public void OnActivityMsg(ArrayList szNetMsg)
	{
		switch ((int)szNetMsg[0])
		{
		case 16100:
			AddActData((ArrayList)szNetMsg[1]);
			break;
		case 16101:
			UpdateActData((ArrayList)szNetMsg[1]);
			break;
		case 16103:
			JoinTestDataInit((ArrayList)szNetMsg[1]);
			break;
		case 16104:
			JoinTestResult((ArrayList)szNetMsg[1]);
			break;
		case 16105:
			OpenUIShowData((ArrayList)szNetMsg[1]);
			break;
		case 16106:
			ResetSevenTargetData((ArrayList)szNetMsg[1]);
			break;
		case 16108:
			GetLuckyDrawData((ArrayList)szNetMsg[1]);
			break;
		case 16109:
			SetLuckyDrawData((ArrayList)szNetMsg[1]);
			break;
		case 16102:
		case 16107:
			break;
		}
	}

	private void AddActData(ArrayList szMsg)
	{
		ArrayList arrayList = (ArrayList)szMsg[0];
		sServerStart = szMsg[1].ToString();
		sServerMerge = szMsg[2].ToString();
		for (int i = 0; i < arrayList.Count; i++)
		{
			ArrayList arrayList2 = (ArrayList)arrayList[i];
			if (arrayList2.Count > 0)
			{
				int num = (int)arrayList2[0];
				ActivityData activityData;
				if (allActData.ContainsKey(num))
				{
					activityData = allActData[num];
				}
				else
				{
					activityData = new ActivityData(num);
					allActData.Add(num, activityData);
				}
				activityData.SetData(arrayList2);
			}
		}
		if (MainUICon.inst != null && MainUICon.inst.visible)
		{
			MainUICon.inst.CreateOtherBuffIco();
		}
		if (LiBaoManager.GetInstance() != null)
		{
			LiBaoManager.GetInstance().CheckLiBaoCanGet();
			LiBaoManager.GetInstance().CheckNationalActReward();
			LiBaoManager.GetInstance().CheckJieRiActReward();
			LiBaoManager.GetInstance().CheckFuliCanGet();
		}
		if (MainUICon.inst != null && MainUICon.inst.visible)
		{
			MainUICon.inst.Set_Carnival_State();
		}
	}

	public void UpdateActData(ArrayList szMsg)
	{
		int num = (int)szMsg[0];
		int key = (int)szMsg[1];
		int num2 = (int)szMsg[2];
		ArrayList data = (ArrayList)szMsg[3];
		if (allActData.ContainsKey(key))
		{
			allActData[key].SetData(data);
		}
		switch (num2)
		{
		case 2:
			if (allActData[key].nIsActOpen == 0 && MainUICon.inst != null && MainUICon.inst.visible)
			{
				MainUICon.inst.SetTiantiBtn();
			}
			break;
		case 12:
			if (MainUICon.inst != null && MainUICon.inst.visible)
			{
				MainUICon.inst.CreateOtherBuffIco();
			}
			break;
		case 16:
			if (MainUICon.inst != null && MainUICon.inst.visible)
			{
				MainUICon.inst.Set_Carnival_State();
			}
			break;
		case 3:
			if (MainUICon.inst != null && MainUICon.inst.visible)
			{
				MainUICon.inst.SetTeacherActBtn();
			}
			break;
		case 28:
			if (MainUICon.inst != null && MainUICon.inst.visible)
			{
				MainUICon.inst.SetLuckyDrawBtn();
			}
			break;
		case 30:
			if (MainUICon.inst != null && MainUICon.inst.visible)
			{
				MainUICon.inst.SetHeroDiscountBtn();
			}
			break;
		case 41:
		case 42:
			ReSetFbOpenState();
			break;
		}
		if (LiBaoManager.GetInstance() != null)
		{
			LiBaoManager.GetInstance().CheckLiBaoCanGet();
			LiBaoManager.GetInstance().CheckNationalActReward();
			LiBaoManager.GetInstance().CheckJieRiActReward();
			LiBaoManager.GetInstance().CheckFuliCanGet();
		}
		if (NationalDayUICon.inst != null && NationalDayUICon.inst.visible)
		{
			NationalDayUICon.inst.Reset();
		}
	}

	private void ReSetFbOpenState()
	{
		if (fGameManager.m_nUserType == 1)
		{
			return;
		}
		if (MatchManager.GetInstance().m_nIsMatch == 1 && IsOpenLimit(MatchManager.GetInstance().m_nMatchFbType) == 0 && (TeamManager.GetInstance().m_nTeamID == 0 || (TeamManager.GetInstance().m_nTeamID != 0 && TeamManager.GetInstance().m_nCaptain == 1)))
		{
			MatchManager.GetInstance().OnCancelMatch();
		}
		if (PlayerDataManager.getInstance().HUserData.m_nRoomUID != 0)
		{
			RoomData pRoomData = RoomManage.GetInstance().PRoomData;
			if (pRoomData != null && IsOpenLimit((int)pRoomData.GetRoomInfo(5)) == 0 && (TeamManager.GetInstance().m_nTeamID == 0 || (TeamManager.GetInstance().m_nTeamID != 0 && TeamManager.GetInstance().m_nCaptain == 1)))
			{
				RoomManage.GetInstance().OnLeave();
			}
		}
		if (MatchModelCon.inst != null && MatchModelCon.inst.visible)
		{
			MatchModelCon.inst.SetLvShow();
		}
		if (FindRoomCon.inst != null && FindRoomCon.inst.visible)
		{
			FindRoomCon.inst.SetRoomInfo();
		}
	}

	public List<int> GetActIdByType(int acttype)
	{
		List<int> list = new List<int>();
		foreach (ActivityData value in allActData.Values)
		{
			if (acttype == value.nActType)
			{
				list.Add(value.nActId);
			}
		}
		return list;
	}

	public int GetOpenActIdByType(int acttype)
	{
		int result = 0;
		foreach (ActivityData value in allActData.Values)
		{
			if (acttype == value.nActType && value.nIsActOpen == 1)
			{
				result = value.nActId;
			}
		}
		return result;
	}

	public ActivityData GetActDataById(int actid)
	{
		ActivityData result = null;
		if (allActData.ContainsKey(actid))
		{
			result = allActData[actid];
		}
		return result;
	}

	public ActivityData GetActDataByType(int acttype)
	{
		ActivityData result = null;
		foreach (ActivityData value in allActData.Values)
		{
			if (acttype == value.nActType && value.nIsActOpen == 1)
			{
				result = value;
			}
		}
		return result;
	}

	public void SendActMsgToServer(int nNetID, ArrayList arr)
	{
		if (fGameManager.LobbyPlayer != null)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(nNetID);
			arrayList.Add(arr);
			fGameManager.LobbyPlayer.SendMsgToHallServer(16100, arrayList);
		}
	}

	public int GetActDataXML_ID(int acttype)
	{
		ActivityData activityData = null;
		int openActIdByType = GetOpenActIdByType(acttype);
		if (openActIdByType != 0)
		{
			activityData = GetActDataById(openActIdByType);
			if (activityData != null)
			{
				return activityData.nXmlId;
			}
		}
		return 0;
	}

	public void JoinTestDataInit(ArrayList szMsg)
	{
		ArrayList arrayList = (ArrayList)szMsg[0];
		JoinTestButState = false;
		if (arrayList.Count > 0)
		{
			JoinTestActData = arrayList;
			if ((int)arrayList[4] == 1)
			{
				if (WebParam.client_jointeststate == 0)
				{
					JoinTestButState = true;
				}
				else
				{
					JoinTestButState = false;
				}
			}
			else
			{
				JoinTestButState = false;
			}
		}
		if (MainUICon.inst != null && MainUICon.inst.visible)
		{
			if (JoinTestButState)
			{
				MainUICon.inst.ShoworHiddenJoinTestBUt(state: true);
			}
			else
			{
				MainUICon.inst.ShoworHiddenJoinTestBUt(state: false);
			}
		}
	}

	private void JoinTestResult(ArrayList szMsg)
	{
		int num = (int)szMsg[1];
		if (jointestserverCon.inst != null && jointestserverCon.inst.visible)
		{
			jointestserverCon.inst.Close();
		}
		if (num == 1)
		{
			ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(94001));
			if (MainUICon.inst != null && MainUICon.inst.visible)
			{
				WebParam.client_jointeststate = 1;
				MainUICon.inst.ShoworHiddenJoinTestBUt(state: false);
			}
		}
		else
		{
			ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(94002));
		}
	}

	private void OpenUIShowData(ArrayList szMsg)
	{
		ArrayList joinTestActData = (ArrayList)szMsg[0];
		JoinTestActData = joinTestActData;
		fUIManager.GetInstance().ShowWin("jointestserver", NetMsg.UITRANSFROM.LobbyUI);
	}

	private void ResetSevenTargetData(ArrayList szMsg)
	{
		m_szSevenTargetData = szMsg;
		if (SevenTargetUICon.inst != null && SevenTargetUICon.inst.visible)
		{
			SevenTargetUICon.inst.ResetSevenTargetData();
		}
	}

	public ArrayList GetSeventTargetDay()
	{
		if (szSevenTargetByDay.Count > 0)
		{
			return szSevenTargetByDay;
		}
		foreach (SevenTargetData value in fGameManager.mloadConfig.AllSevenTarget.Values)
		{
			int num = szSevenTargetByDay.IndexOf(value.nDay);
			ArrayList arrayList;
			if (num != -1)
			{
				arrayList = (ArrayList)szSevenTargetByDay[num + 1];
				arrayList.Add(value);
				continue;
			}
			arrayList = new ArrayList();
			arrayList.Add(value);
			szSevenTargetByDay.Add(value.nDay);
			szSevenTargetByDay.Add(arrayList);
		}
		return szSevenTargetByDay;
	}

	public ArrayList GetSevenTargetInfo(int nid)
	{
		ArrayList result = new ArrayList();
		int num = m_szSevenTargetData.IndexOf(nid);
		if (num != -1)
		{
			result = (ArrayList)m_szSevenTargetData[num + 1];
		}
		return result;
	}

	private void GetLuckyDrawData(ArrayList szData)
	{
		m_szLuckyDrawRank = szData;
		if (m_szLuckyDrawRank.Count > 0 && LuckyDrawUICon.inst != null)
		{
			LuckyDrawUICon.inst.AddRankMsg(0);
		}
	}

	private void SetLuckyDrawData(ArrayList szData)
	{
		m_szLuckyDrawRank.Add(szData);
		if (m_szLuckyDrawRank.Count > 50)
		{
			m_szLuckyDrawRank.RemoveAt(0);
		}
		if (LuckyDrawUICon.inst != null)
		{
			LuckyDrawUICon.inst.AddRankMsg(1);
		}
		if ((int)szData[3] != 1)
		{
			return;
		}
		ItemData itemData = fGameManager.mloadConfig.AllItemData[(int)szData[1]];
		ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(28011, szData[0].ToString(), Fun.GetQualColor(itemData.m_nQuality), itemData.m_sName, szData[2].ToString()), "f2ede7", "choujiang");
		if (szData[0].ToString() == PlayerDataManager.getInstance().HUserData.m_sName)
		{
			if ((int)szData[4] == 1)
			{
				TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39535, itemData.m_sName, itemData.nHuiGou), Language.GetLang(8012), string.Empty, string.Empty);
			}
			fUISoundManager.instance.PlayUISound("ui_huodong_zhongjian");
		}
	}

	public int IsOpenLimit(int fbtype)
	{
		FbOpenSetData fbOpenSetData = fGameManager.mloadConfig.AllFbOpenSetData[0];
		if (fbOpenSetData.szFbType.IndexOf(fbtype) == -1)
		{
			return 1;
		}
		ActivityData actDataByType = GetActDataByType(41);
		if (actDataByType != null)
		{
			fbOpenSetData = fGameManager.mloadConfig.AllFbOpenSetData[actDataByType.nXmlId];
			if (fbOpenSetData.szFbType.IndexOf(fbtype) != -1)
			{
				return 1;
			}
		}
		actDataByType = GetActDataByType(42);
		if (actDataByType != null)
		{
			fbOpenSetData = fGameManager.mloadConfig.AllFbOpenSetData[actDataByType.nXmlId];
			if (fbOpenSetData.szFbType.IndexOf(fbtype) != -1)
			{
				return 1;
			}
		}
		return 0;
	}

	public string GetFbOpenTime(int fbtype)
	{
		List<int> list = new List<int>();
		FbOpenSetData fbOpenSetData = fGameManager.mloadConfig.AllFbOpenSetData[0];
		if (fbOpenSetData.szFbType.IndexOf(fbtype) == -1)
		{
			return string.Empty;
		}
		list = GetActIdByType(41);
		if (list.Count > 0)
		{
			ActivityData activityData = allActData[list[0]];
			fbOpenSetData = fGameManager.mloadConfig.AllFbOpenSetData[activityData.nXmlId];
			if (fbOpenSetData.szFbType.IndexOf(fbtype) != -1)
			{
				return activityData.sStartTime;
			}
		}
		list = GetActIdByType(42);
		if (list.Count > 0)
		{
			ActivityData activityData = allActData[list[0]];
			fbOpenSetData = fGameManager.mloadConfig.AllFbOpenSetData[activityData.nXmlId];
			if (fbOpenSetData.szFbType.IndexOf(fbtype) != -1)
			{
				return activityData.sStartTime;
			}
		}
		return string.Empty;
	}
}
