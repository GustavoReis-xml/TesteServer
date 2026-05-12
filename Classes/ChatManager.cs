using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChatManager
{
	public static ChatManager mInst;

	public static bool IsShowZhunXing = true;

	public static bool IsHuDongHover = false;

	public static int m_nWorldMoney = 10;

	public static int m_nLaBaMoney = 10;

	public static string m_sLaBaMoney = "1m";

	public static List<GameObject> ShowLaBaList = new List<GameObject>();

	public static List<ArrayList> AllLaBaList = new List<ArrayList>();

	public static bool ChatInput = false;

	private bool _isChatPopTip;

	public bool HuDongUIOpen;

	public bool isChatPopTip
	{
		get
		{
			return _isChatPopTip;
		}
		set
		{
			_isChatPopTip = value;
		}
	}

	public static ChatManager GetInstance()
	{
		if (mInst == null)
		{
			mInst = new ChatManager();
		}
		return mInst;
	}

	public void Chat_Server_To_ClientNetMsg(int nPinDao, ArrayList szNetMsg)
	{
		int num = -1;
		string sText = string.Empty;
		string sPname = string.Empty;
		string text = string.Empty;
		string text2 = string.Empty;
		string empty = string.Empty;
		int nSiLiaoType = 1;
		empty = string.Empty;
		if ((nPinDao == 1 && fGameManager.m_nUserType == 1) || ChatUICon.inst == null)
		{
			return;
		}
		if (szNetMsg.Count > 3)
		{
			szNetMsg[1] = Language.GetUTFCodeStr(szNetMsg[1].ToString());
			szNetMsg[2] = Language.GetUTFCodeStr(szNetMsg[2].ToString());
			szNetMsg[3] = Language.GetUTFCodeStr(szNetMsg[3].ToString());
			text2 = szNetMsg[2].ToString();
			text2 = text2.Replace("\\", string.Empty);
		}
		if (nPinDao == 999)
		{
			switch (int.Parse(szNetMsg[1].ToString()))
			{
			case 1:
				OnSendSystemMsg(Language.GetLang(39000));
				break;
			case 2:
				OnSendSystemMsg(Language.GetLang(39001));
				break;
			case 3:
				OnSendSystemMsg(Language.GetLang(39002, Fun.SecToMaxTime(int.Parse(szNetMsg[2].ToString()))));
				break;
			}
		}
		else
		{
			if (isPingBiUser(szNetMsg[1].ToString()))
			{
				return;
			}
			switch (nPinDao)
			{
			case 1:
				if (szNetMsg[1].ToString() == PlayerDataManager.getInstance().HUserData.m_sName)
				{
					string oldValue = "[00ff00]" + Language.GetLang(39008) + "[-]";
					text2 = text2.ToString().Replace(oldValue, string.Empty);
				}
				sText = "<color=#" + ChatColor.shijie + ">" + szNetMsg[1].ToString() + ":" + text2 + "</color>";
				sText += empty;
				sPname = "shijie";
				text = szNetMsg[1].ToString();
				break;
			case 2:
				if (szNetMsg.Count == 2 && int.Parse(szNetMsg[1].ToString()) == -2)
				{
					OnSendSystemMsg(Language.GetLang(39003));
					return;
				}
				sText = "<color=#" + ChatColor.xiaodui + ">" + szNetMsg[1].ToString() + ":" + text2 + "</color>";
				sText += empty;
				sPname = "duiwu";
				text = szNetMsg[1].ToString();
				break;
			case 3:
				if (szNetMsg.Count == 2 && int.Parse(szNetMsg[1].ToString()) == -2)
				{
					OnSendSystemMsg(Language.GetLang(39004));
					return;
				}
				sText = "<color=#" + ChatColor.duiwu + ">" + szNetMsg[1].ToString() + ":" + text2 + "</color>";
				sText += empty;
				sPname = "zhenying";
				text = szNetMsg[1].ToString();
				break;
			case 4:
				sText = "<color=#" + ChatColor.bisai + ">" + szNetMsg[1].ToString() + ":" + text2 + "</color>";
				sText += empty;
				sPname = "bisai";
				text = szNetMsg[1].ToString();
				break;
			case 5:
			{
				string empty2 = string.Empty;
				if (szNetMsg.Count == 4 && int.Parse(szNetMsg[1].ToString()) == -2)
				{
					ChatUICon.inst.OnDeleteSiLiaoList(szNetMsg[3].ToString());
					OnSendSystemMsg(Language.GetLang(39005));
					return;
				}
				if (szNetMsg[1].ToString() == PlayerDataManager.getInstance().HUserData.m_sName)
				{
					sText = ((!(WebParam.client_language == "baxi")) ? ("<color=#" + ChatColor.siliao + ">" + Language.GetLang(39009, szNetMsg[3].ToString()) + szNetMsg[2].ToString() + "</color>") : string.Concat("<color=#", ChatColor.siliao, ">", szNetMsg[1], ":", szNetMsg[2].ToString(), "</color>"));
					empty2 = szNetMsg[3].ToString();
					nSiLiaoType = 2;
				}
				else
				{
					num = -1;
					if (num != -1)
					{
						return;
					}
					nSiLiaoType = 1;
					sText = ((!(WebParam.client_language == "baxi")) ? ("<color=#" + ChatColor.siliao + ">" + Language.GetLang(39010, szNetMsg[1].ToString()) + szNetMsg[2].ToString() + "</color>") : string.Concat("<color=#", ChatColor.siliao, ">", szNetMsg[1], ":", szNetMsg[2].ToString(), "</color>"));
					empty2 = szNetMsg[1].ToString();
				}
				sPname = "siliao";
				text = empty2;
				break;
			}
			case 6:
				if (szNetMsg.Count == 2 && int.Parse(szNetMsg[1].ToString()) == -2)
				{
					OnSendSystemMsg(Language.GetLang(39006));
					return;
				}
				sText = "<color=#" + ChatColor.bisai + ">" + szNetMsg[1].ToString() + ":" + text2 + "</color>";
				sText += empty;
				sPname = "room";
				text = szNetMsg[1].ToString();
				break;
			case 7:
				if (szNetMsg.Count == 2 && int.Parse(szNetMsg[1].ToString()) == -2)
				{
					OnSendSystemMsg(Language.GetLang(39007));
					return;
				}
				sText = "<color=#" + ChatColor.guild + ">" + szNetMsg[1].ToString() + ":" + szNetMsg[2].ToString() + "</color>";
				sPname = "guild";
				text = szNetMsg[1].ToString();
				break;
			case 8:
				sText = "<color=#" + ChatColor.system + ">" + szNetMsg[2].ToString() + "</color>";
				sPname = szNetMsg[1].ToString();
				text = string.Empty;
				break;
			case 10:
				sText = "<color=#" + ChatColor.laba + ">" + szNetMsg[1].ToString() + ":" + szNetMsg[2].ToString() + "</color>";
				sPname = "laba";
				text = szNetMsg[1].ToString();
				ChatUICon.inst.OnLaBaChat(text, szNetMsg[2].ToString(), szNetMsg);
				break;
			}
			ChatUICon.inst.SendPinDaoMsg(nPinDao, 0, sPname, sText, text, nSiLiaoType, (ArrayList)szNetMsg[8], (int)szNetMsg[6]);
		}
	}

	public void OnSendSystemMsg(string sMsg, string sColor = "ffdd00", string sSystem = "system")
	{
		string empty = string.Empty;
		empty = "<color=#" + sColor + ">" + sMsg + "</color>";
		if (ChatUICon.inst != null)
		{
			ChatUICon.inst.SendPinDaoMsg(8, 0, sSystem, empty, string.Empty);
		}
	}

	public void OnHuDongNetMsg(int nNetId, ArrayList szNetMsg)
	{
		switch (nNetId)
		{
		case 2001:
			OnHuDong(szNetMsg);
			break;
		case 2002:
			HuDongUICon.SetStartCdTime((int)szNetMsg[1]);
			if (HuDongUICon.inst != null)
			{
				HuDongUICon.inst.OnUICd();
			}
			break;
		}
	}

	private void OnHuDong(ArrayList szData)
	{
		int num = 0;
		string empty = string.Empty;
		string empty2 = string.Empty;
		int num2 = 0;
		string empty3 = string.Empty;
		if (szData.Count == 2)
		{
			if (!fGameManager.Heroplayer.isCopy)
			{
				OnHuDongChatMsg((int)szData[0], szData);
			}
			return;
		}
		num2 = (int)szData[6];
		NetLiving netLiving = Fun.Get_NetLiving(num2);
		if (netLiving == null || !netLiving.playerHaveCreate || netLiving.haveDestroy)
		{
			return;
		}
		ArrayList arrayList = (ArrayList)szData[0];
		num = (int)szData[5];
		if (fGameManager.GetInstance().getPlayer().playerCommon.m_nShiliServer == num && Fun.DecodingUTF8(arrayList[2].ToString()) != string.Empty && !netLiving.isCopy)
		{
			OnHuDongChatMsg((int)arrayList[0], arrayList);
		}
		empty = szData[1].ToString();
		if (empty != string.Empty && !netLiving.isDead)
		{
			netLiving.playerSound.PlayZhaoHuSound(empty);
		}
		empty2 = szData[2].ToString();
		int num3 = (int)szData[4];
		int num4 = (int)szData[8];
		int num5 = (int)szData[9];
		int num6 = (int)szData[10];
		int num7 = (int)szData[11];
		int num8 = CFilmManager.Instance.filmNetId(netLiving);
		if (num3 == 1 && netLiving.getNetid() == num8 && !netLiving.bePlayActive)
		{
			return;
		}
		if (empty2 != string.Empty)
		{
			if (int.Parse(empty2) < 50)
			{
				num5 = 1;
			}
			if (num4 != 1 || num5 != 1 || num7 != 0 || num6 != 1)
			{
				return;
			}
			if (int.Parse(empty2) >= 50 && netLiving.getNetid() == num8)
			{
				netLiving.playerZhunxingMe.zhunxingshowOrHide(boo: false);
				IsShowZhunXing = false;
			}
			if (num8 == netLiving.getNetid())
			{
				if (int.Parse(empty2) >= 50 && netLiving.FpsOrTps != 2)
				{
					if (!netLiving.isCopy)
					{
						netLiving.changeCameraState(CameraState.ThirdState, OnChangeCameraOk, empty2);
					}
					else
					{
						netLiving.changeCameraState(CameraState.ThirdState, null, string.Empty);
					}
				}
				else if (!netLiving.isCopy)
				{
					netLiving.SetAnimator("HuDongState", 2, int.Parse(empty2), 2);
				}
			}
			empty3 = szData[7].ToString();
			if (empty3 != string.Empty && num8 != netLiving.getNetid() && !(netLiving.newplayercon == null))
			{
				netLiving.newplayercon.AddFaceIco(empty3, num3);
			}
		}
		else
		{
			empty3 = szData[7].ToString();
			if (empty3 != string.Empty && num8 != netLiving.getNetid() && !(netLiving.newplayercon == null))
			{
				netLiving.newplayercon.AddFaceIco(empty3, num3);
			}
		}
	}

	private void OnChangeCameraOk(object obj)
	{
		string s = obj.ToString();
		fGameManager.Heroplayer.SetAnimator("HuDongState", 2, int.Parse(s), 2);
		fGameManager.Heroplayer.nHuDongState = int.Parse(s);
		fGameManager.Heroplayer.HuDongChangeCameraIng = true;
	}

	private void OnHuDongChatMsg(int nPinDao, ArrayList szNetMsg)
	{
		string empty = string.Empty;
		string arg = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		if (szNetMsg.Count > 2)
		{
			arg = Fun.DecodingUTF8(szNetMsg[2].ToString());
		}
		if ((int)szNetMsg[0] == -3)
		{
			OnSendSystemMsg(Language.GetLang(39013));
			return;
		}
		if ((int)szNetMsg[0] == -2)
		{
			OnSendSystemMsg(Language.GetLang(39014));
			return;
		}
		if ((int)szNetMsg[0] == -1)
		{
			OnSendSystemMsg(Language.GetLang(39015));
			return;
		}
		empty2 = Fun.DecodingUTF8(szNetMsg[1].ToString());
		empty3 = Fun.DecodingUTF8(szNetMsg[3].ToString());
		if (empty3 != string.Empty)
		{
			if (PlayerDataManager.getInstance().playercom.m_sName == empty3)
			{
				empty3 = Language.GetLang(39011);
			}
			empty4 = Language.GetLang(39012, empty2, empty3);
		}
		else
		{
			empty4 = empty2 + ":";
		}
		empty = $"<color=#00C3FF>{empty4}{arg}</color>";
		ChatUICon.inst.SendPinDaoMsg(nPinDao, 0, "zhenying", empty, empty2, 1, (ArrayList)szNetMsg[8], (int)szNetMsg[6]);
	}

	public void Chat_Client_To_ServerNetMsg(int nPinDao, ArrayList szNetMsg)
	{
		if (nPinDao == 10)
		{
			fGameManager.SendMsgToHallServer(1006, szNetMsg);
		}
		else if (fGameManager.m_nUserType == 1)
		{
			fGameManager.SendMsgToServer(1006, szNetMsg);
		}
		else
		{
			fGameManager.SendMsgToHallServer(1006, szNetMsg);
		}
	}

	public void Chat_Client_To_ScnNetMsg(int nPinDao, ArrayList szNetMsg)
	{
		if ((nPinDao == 3 || nPinDao == 4) && fGameManager.Heroplayer != null)
		{
			fGameManager.SendMsgToServer(1012, szNetMsg);
		}
	}

	public void OnSendMsg(int nType)
	{
		if ((GameResultUICon.Inst != null && GameResultUICon.Inst.visible) || (gameuiCon.inst != null && gameuiCon.inst.mainRoundUI.mboolstat) || fUIManager.GetInstance().GetResultModelScn())
		{
			return;
		}
		int num = 0;
		string text = string.Empty;
		string sFormatMsg = string.Empty;
		if (nType == 0)
		{
			return;
		}
		HeroPlayer heroplayer = fGameManager.Heroplayer;
		if (heroplayer == null || !heroplayer.playerHaveCreate || heroplayer.playerCommon.m_nHunMi == 1 || heroplayer.playerCommon.m_nJiangzhi == 1 || heroplayer.playerCommon.m_nDongjie == 1 || heroplayer.playerCommon.m_nPlayerState == 0)
		{
			return;
		}
		switch (nType)
		{
		case 9:
			if (CPaintManager.Instance != null)
			{
				CPaintManager.Instance.OnSetPaint();
			}
			return;
		case 1:
			if (!heroplayer.bePlayActive || heroplayer.beSuperSkill)
			{
				return;
			}
			break;
		}
		num = heroplayer.playerCommon.m_nModelIndex;
		if (!fGameManager.mloadConfig.AllHuDongUserData.ContainsKey(num))
		{
			return;
		}
		HuDongHeroData huDongHeroData = fGameManager.mloadConfig.AllHuDongUserData[num];
		if (!huDongHeroData.AllHuDongData.ContainsKey(nType))
		{
			return;
		}
		GamePlayer mubiaoObj = GetMubiaoObj();
		if (mubiaoObj != null)
		{
			text = mubiaoObj.playerCommon.m_sName;
		}
		List<hudongData> list = huDongHeroData.AllHuDongData[nType];
		hudongData data;
		switch (nType)
		{
		case 4:
			data = (heroplayer.playerDazhao.canDo ? list[1] : list[0]);
			if (heroplayer.heroBase.GetType() == typeof(HeroLingLongMe))
			{
				int transmission_Durability = ((HeroLingLongMe)heroplayer.heroBase).Transmission_Durability;
				if (transmission_Durability > 0)
				{
					data = list[2];
					sFormatMsg = transmission_Durability.ToString();
				}
			}
			break;
		case 5:
		{
			if (text == string.Empty)
			{
				data = list[0];
				break;
			}
			num = mubiaoObj.playerCommon.m_nModelIndex;
			if (!fGameManager.mloadConfig.AllHuDongUserData.ContainsKey(num))
			{
				return;
			}
			HuDongHeroData huDongHeroData2 = fGameManager.mloadConfig.AllHuDongUserData[num];
			data = huDongHeroData2.m_nZlType switch
			{
				2 => list[1], 
				3 => list[2], 
				_ => list[0], 
			};
			break;
		}
		default:
			data = list[0];
			break;
		}
		int num2 = (heroplayer.wc.CanFirePublicCD(1f) ? 1 : 0);
		int num3 = (heroplayer.tChar.onGround ? 1 : 0);
		int num4 = (heroplayer.bePlayActive ? 1 : 0);
		int nHuDongState = heroplayer.nHuDongState;
		ArrayList msg = GetMsg(data, heroplayer.playerCommon.m_nModelIndex, sFormatMsg);
		if (msg != null)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(num2);
			arrayList.Add(num3);
			arrayList.Add(num4);
			arrayList.Add(nHuDongState);
			ArrayList value = arrayList;
			Chat_Client_To_ScnNetMsg(3, new ArrayList
			{
				3,
				msg[0].ToString(),
				Fun.EncodingUTF8(text),
				new ArrayList(),
				msg,
				value,
				GetUserChatParam()
			});
		}
	}

	public ArrayList GetUserChatParam()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(Fun.GetLzImgName());
		arrayList.Add(Fun.GetLzNianImgName());
		arrayList.Add(Fun.GetQQ_Zuan_Type());
		return arrayList;
	}

	private GamePlayer GetMubiaoObj()
	{
		PublicInfo publicInfo = null;
		GameObject mubiaoObj = fGameManager.Heroplayer.getMubiaoObj(2);
		if (mubiaoObj == null)
		{
			return null;
		}
		publicInfo = mubiaoObj.transform.root.gameObject.GetComponent<PublicInfo>();
		if (publicInfo == null)
		{
			return null;
		}
		return publicInfo.NetObject as GamePlayer;
	}

	private ArrayList GetMsg(hudongData data, int nHeroIndex, string sFormatMsg = "")
	{
		string text = string.Empty;
		string value = string.Empty;
		string value2 = string.Empty;
		int nIsDo = data.m_nIsDo;
		if (nIsDo == 0)
		{
			return null;
		}
		int num = (int)Random.Range(0f, nIsDo);
		if (num < data.m_szSound.Count)
		{
			value = data.m_szSound[num].ToString();
		}
		if (num < data.m_szMsg.Count)
		{
			text = data.m_szMsg[num].ToString();
			if (sFormatMsg != string.Empty)
			{
				text = string.Format(text, sFormatMsg);
			}
		}
		if (data.m_nType == 1)
		{
			EmotionUnlock useEmotionData = HeroDataManager.GetInstance().GetUseEmotionData(nHeroIndex, PlayerDataManager.getInstance().HUserData.m_nCid);
			if (useEmotionData == null)
			{
				Debug.LogError("------------------herodata.useEmotion==null");
				return null;
			}
			value2 = useEmotionData.animParm;
		}
		else if (num < data.m_szDongZuo.Count)
		{
			value2 = data.m_szDongZuo[num].ToString();
		}
		ArrayList arrayList = new ArrayList();
		arrayList.Add(Fun.EncodingUTF8(text));
		arrayList.Add(value);
		arrayList.Add(value2);
		arrayList.Add(data.m_nType);
		arrayList.Add(data.m_sIco);
		return arrayList;
	}

	public void ChangePinDao()
	{
		if (!(ChatUICon.inst == null) && ChatUICon.inst.isOpenChat)
		{
			ChatUICon.inst.ChangePinDao();
		}
	}

	public void OnPenChatUI()
	{
		if (GuildManager.isChangeGong)
		{
			return;
		}
		if (isChatPopTip)
		{
			isChatPopTip = false;
		}
		else if ((!(ChongZhiUICon.inst != null) || !ChongZhiUICon.inst.visible) && (!(playerreportCon.inst != null) || !playerreportCon.inst.OpenState) && (!(WenJuanUICon.inst != null) || !WenJuanUICon.inst.visible) && !(ChatUICon.inst == null))
		{
			if (ChatUICon.inst.isOpenChat)
			{
				ChatUICon.inst.onGetFocus();
				ChatUICon.inst.Chat_SendMsgToServer();
			}
			else
			{
				ChatUICon.inst.OnOpenChat();
			}
		}
	}

	public void OnShowOrHideChatWin(bool isShow)
	{
		if (ChatUICon.inst != null)
		{
			ChatUICon.inst.gameObject.SetActive(isShow);
		}
	}

	public void OnPenChatMiYu()
	{
		if (!(ChatUICon.inst == null))
		{
			ChatUICon.inst.OnMiYuOpen();
		}
	}

	public void OnCloseChatUI(bool isss)
	{
		if (!(ChatUICon.inst == null) && !isss)
		{
			ChatUICon.inst.OnCloseChatUI();
		}
	}

	public void OnInitUserChat()
	{
		if (!(ChatUICon.inst == null))
		{
			ChatUICon.inst.OnChange();
		}
	}

	public void OnOpenHuDongWin()
	{
		if (!ChatInput && fGameManager.Heroplayer != null && !(fGameManager.Heroplayer.wInput == null) && fGameManager.Heroplayer.playerCommon.m_nPlayerState != 0 && fGameManager.Heroplayer.wInput.focus() && (!(GameResultUICon.Inst != null) || !GameResultUICon.Inst.visible) && (!(gameuiCon.inst != null) || !gameuiCon.inst.mainRoundUI.mboolstat) && !fUIManager.GetInstance().GetResultModelScn() && !HuDongUIOpen)
		{
			HuDongUIOpen = true;
			HeroPlayer.isMouseShow = true;
			fUIManager.GetInstance().ShowWin("HuDongUI", NetMsg.UITRANSFROM.PublicUI, loaduiok);
		}
	}

	public void OnCloseHuDongWin()
	{
		if (HuDongUIOpen)
		{
			HuDongUIOpen = false;
			OnChangeMouseShow();
			if (HuDongUICon.inst != null)
			{
				HuDongUICon.inst.OnCloseUI();
			}
		}
	}

	public void OnChangeMouseShow()
	{
		if ((Setting_OptionCon.Instance == null || !Setting_OptionCon.Instance.visible) && fGameManager.Heroplayer != null)
		{
			HeroPlayer.isMouseShow = false;
		}
	}

	private void loaduiok(string sUI, GameObject ob, object szParam)
	{
	}

	private int GetType(string sName)
	{
		int result = 0;
		switch (sName)
		{
		case "biaoqingbtn":
			result = 1;
			break;
		case "yuyinbtn":
			result = 2;
			break;
		case "nihaobtn":
			result = 3;
			break;
		case "skillbtn":
			result = 4;
			break;
		case "zhiliaobtn":
			result = 5;
			break;
		case "tanksbtn":
			result = 6;
			break;
		case "shoudaobtn":
			result = 7;
			break;
		case "jihebtn":
			result = 8;
			break;
		case "penqibtn":
			result = 9;
			break;
		}
		return result;
	}

	public void OnHuDongOnKey()
	{
		int num = 0;
		if (fGameManager.Heroplayer != null && !(fGameManager.Heroplayer.wInput == null) && fGameManager.Heroplayer.wInput.focus() && (!(GameResultUICon.Inst != null) || !GameResultUICon.Inst.visible) && (!(gameuiCon.inst != null) || !gameuiCon.inst.mainRoundUI.mboolstat) && !fUIManager.GetInstance().GetResultModelScn() && fGameManager.Heroplayer.playerCommon.m_nPlayerState != 0 && !ChatInput)
		{
			if (Input_Manager.Get_Button_Up("Interact_Thank"))
			{
				num = 6;
			}
			else if (Input_Manager.Get_Button_Up("Interact_Expression"))
			{
				num = 1;
			}
			else if (Input_Manager.Get_Button_Up("Interact_Roger"))
			{
				num = 7;
			}
			else if (Input_Manager.Get_Button_Up("Interact_Hello"))
			{
				num = 3;
			}
			else if (Input_Manager.Get_Button_Up("Interact_Need_Help"))
			{
				num = 5;
			}
			else if (Input_Manager.Get_Button_Up("Interact_Ultimate_Skill_State"))
			{
				num = 4;
			}
			else if (Input_Manager.Get_Button_Up("Interact_Collection"))
			{
				num = 8;
			}
			if (num != 0 && !ChatInput)
			{
				OnSendMsg(num);
			}
		}
	}

	public void OnMsgTip(string sname, int nType = 1, ArrayList szBtnState = null, int nCid = 0)
	{
		if (nType == 1 || nType == 3)
		{
			if (szBtnState == null)
			{
				szBtnState = new ArrayList();
			}
			if (GuildManager.mInst.m_nZhiWei == 0 || nType == 3)
			{
				szBtnState.Add(1);
			}
			if (PlayerDataManager.getInstance().HUserData.OnIsFriend(sname))
			{
				szBtnState.Add(3);
			}
			else
			{
				szBtnState.Add(4);
			}
			if (sname == PlayerDataManager.getInstance().HUserData.m_sName)
			{
				szBtnState.Add(0);
				szBtnState.Add(1);
				szBtnState.Add(3);
				szBtnState.Add(4);
				szBtnState.Add(5);
			}
			if (TeamManager.GetInstance().m_nTeamID != 0 && TeamManager.GetInstance().m_nCaptain != 1)
			{
				if (nType == 1)
				{
					szBtnState.Add(5);
				}
				if (nType == 3)
				{
					szBtnState.Add(8);
				}
			}
			else if (fGameManager.m_nUserType == 1)
			{
				szBtnState.Add(5);
			}
		}
		if (easy_tipCon.inst != null)
		{
			easy_tipCon.inst.Open();
			easy_tipCon.inst.InitName(sname, nType, szBtnState, nCid);
			fUIManager.GetInstance().sChatName = sname;
		}
		else
		{
			fUIManager.GetInstance().sChatName = sname;
			fUIManager.GetInstance().ShowWin("easy_tip", NetMsg.UITRANSFROM.PublicUI, Tiploaduiok, new ArrayList { nType, szBtnState, nCid });
		}
	}

	private void Tiploaduiok(string sUI, GameObject obj, object szParam)
	{
		int num = 0;
		ArrayList arrayList = (ArrayList)szParam;
		num = (int)arrayList[0];
		ArrayList szBtnState = (ArrayList)arrayList[1];
		int nCid = (int)arrayList[2];
		easy_tipCon.inst.InitName(fUIManager.GetInstance().sChatName, num, szBtnState, nCid);
	}

	public void OnSetPingBiUser(string sUserName)
	{
		string text = string.Empty;
		if (!isPingBiUser(sUserName))
		{
			string sName = PlayerDataManager.getInstance().HUserData.m_sName;
			if (PlayerPrefs.HasKey(sName))
			{
				text = PlayerPrefs.GetString(sName);
			}
			if (text != string.Empty)
			{
				text += "&";
			}
			text += sUserName;
			PlayerPrefs.SetString(sName, text);
		}
	}

	public void OnQuXiaoPingBi(string sUserName)
	{
		string empty = string.Empty;
		if (isPingBiUser(sUserName))
		{
			string sName = PlayerDataManager.getInstance().HUserData.m_sName;
			empty = PlayerPrefs.GetString(sName);
			string[] array = empty.Split('&');
			empty = ((empty.IndexOf(sUserName) != 0) ? empty.Replace("&" + sUserName, string.Empty) : ((array.Length <= 1) ? string.Empty : empty.Replace(sUserName + "&", string.Empty)));
			PlayerPrefs.SetString(sName, empty);
		}
	}

	public bool isPingBiUser(string sUserName)
	{
		string empty = string.Empty;
		string sName = PlayerDataManager.getInstance().HUserData.m_sName;
		if (PlayerPrefs.HasKey(sName))
		{
			empty = PlayerPrefs.GetString(sName);
			if (empty.IndexOf(sUserName) != -1)
			{
				return true;
			}
		}
		return false;
	}

	public void OnRadio(ArrayList szMsg)
	{
		string empty = string.Empty;
		empty = Fun.DecodingUTF8(szMsg[0].ToString());
		int num = (int)szMsg[1];
		if (num == 0 || num == 1)
		{
			BroadCastMSGCon.inst.AddMSG(empty, num);
		}
		else
		{
			OnSendSystemMsg(empty);
		}
	}

	public void OnCloseServerRadio(ArrayList szData)
	{
		int sec = (int)szData[0];
		string lang = Language.GetLang(39035, SecToFullTimeString(sec));
		OnSendSystemMsg(lang);
	}

	public static string SecToFullTimeString(int sec)
	{
		string empty = string.Empty;
		if (sec <= 0)
		{
			return empty;
		}
		int num = sec % 3600 / 60;
		int num2 = sec % 60;
		if (num >= 1)
		{
			empty = Language.GetLang(9006, num.ToString());
			if (num2 > 0)
			{
				empty += Language.GetLang(9007, num2.ToString());
			}
		}
		else
		{
			empty = Language.GetLang(9007, num2.ToString());
		}
		return empty;
	}
}
