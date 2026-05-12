using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ChatUICon : Window
{
	public static ChatUICon inst;

	private GameObject pChatTip;

	private GameObject pInputField;

	private GameObject ChatPinDao;

	private GameObject OneMsgText;

	private Text InputText;

	private GameObject UI_NewChat_SJShow;

	private GameObject UI_NewChat_SJContent;

	private GameObject pEnter;

	private GameObject pChatEnter;

	private int m_nMaxRow = 40;

	private int m_nCurRow;

	private InputField pInputName;

	private int m_nPinDao;

	private GameObject pNowPinDaoObj;

	private ArrayList AllShiJieMsg = new ArrayList();

	private int m_nMaxNum = 40;

	private ArrayList HallChat = new ArrayList { 1, 2, 5, 7, 10 };

	private ArrayList RoomChat = new ArrayList { 1, 2, 6, 5, 7, 10 };

	private ArrayList SelectHeroChat = new ArrayList { 1, 2, 3, 6, 5, 7, 10 };

	private ArrayList ScnChat = new ArrayList { 3, 2, 6, 5, 7, 10 };

	private ArrayList UserChat = new ArrayList();

	private ArrayList m_szSiLiaoList = new ArrayList();

	public string m_sSelectUserName = string.Empty;

	public bool isOpenChat;

	private GameObject pLaBaListScn;

	private GameObject pOneLaBaMsgScn;

	private GameObject pLaBaListHall;

	private GameObject pOneLaBaMsgHall;

	private GameObject pLaBaBtn;

	private GameObject pLaBaMoney;

	private GameObject pWorldMoney;

	private GameObject pOnePushMsg;

	private Text TLaBaMoney;

	private Text TWorldMoney;

	private string Filte_chatMsg = string.Empty;

	private bool LaBaIsUp = true;

	private float nOldParValue;

	private Scrollbar sPbar;

	public string sLastMiYuUser = string.Empty;

	private bool IsCheckChatMoney;

	private bool IsCheckLaBaChatMoney;

	private Text sMsg;

	private Slider TimeSdr;

	private int m_nTimeLong = 20;

	protected override void Awake()
	{
		base.Awake();
		inst = this;
		pChatTip = UIGameObj.Get_GameObj(0);
		UI_NewChat_SJShow = UIGameObj.Get_GameObj(1);
		pInputField = UIGameObj.Get_GameObj(8);
		InputText = UIGameObj.Get_GameObj(9).GetComponent<Text>();
		ChatPinDao = UIGameObj.Get_GameObj(10);
		OneMsgText = UIGameObj.Get_GameObj(11);
		pEnter = UIGameObj.Get_GameObj(12);
		UI_NewChat_SJContent = UIGameObj.Get_GameObj(13);
		pChatEnter = UIGameObj.Get_GameObj(20);
		EventTriggerListener.Get(pEnter.gameObject).onClick = OnSendMsgClick;
		pInputName = pInputField.GetComponent<InputField>();
		pInputName.onEndEdit.AddListener(OnEndEdits);
		OneMsgText.SetActive(value: false);
		pLaBaListScn = UIGameObj.Get_GameObj(21);
		pOneLaBaMsgScn = UIGameObj.Get_GameObj(22);
		pLaBaListHall = UIGameObj.Get_GameObj(28);
		pOneLaBaMsgHall = UIGameObj.Get_GameObj(29);
		sPbar = UI_NewChat_SJShow.transform.FindChild("Scrollbar Vertical").GetComponent<Scrollbar>();
		ScrollRect component = UI_NewChat_SJShow.GetComponent<ScrollRect>();
		sPbar.onValueChanged.AddListener(OnBarOnChange);
		component.scrollSensitivity = 50f;
		component.elasticity = 0f;
		EventTriggerListener.Get(pChatTip).onClick = OnClickOpen;
		pOnePushMsg = UIGameObj.Get_GameObj(24);
		pOnePushMsg.SetActive(value: false);
		pLaBaBtn = UIGameObj.Get_GameObj(25);
		pLaBaBtn.SetActive(value: false);
		EventTriggerListener.Get(pLaBaBtn.gameObject).onClick = OnChangeLaBa;
		pLaBaMoney = UIGameObj.Get_GameObj(30);
		TLaBaMoney = UIGameObj.Get_GameObj(31).GetComponent<Text>();
		pLaBaMoney.SetActive(value: false);
		pWorldMoney = UIGameObj.Get_GameObj(26);
		TWorldMoney = UIGameObj.Get_GameObj(27).GetComponent<Text>();
		pWorldMoney.SetActive(value: false);
		pLaBaListScn.SetActive(value: true);
		pOneLaBaMsgScn.SetActive(value: false);
		pLaBaListHall.SetActive(value: true);
		pOneLaBaMsgHall.SetActive(value: false);
		EventTriggerListener.Get(ChatPinDao.gameObject).onClick = OnChangePinDaoClick;
		InItData();
	}

	private void OnClickOpen(GameObject obj)
	{
		ChatManager.GetInstance().OnPenChatUI();
	}

	private void OnBarOnChange(float dd)
	{
		if (isOpenChat && !ChatManager.ChatInput && IsInvoking("WaitHideChat"))
		{
			CancelInvoke("WaitHideChat");
			Invoke("WaitHideChat", 5f);
		}
	}

	private void OnEndEdits(string stext)
	{
		ChatManager.ChatInput = false;
		if (isOpenChat)
		{
			CancelInvoke("WaitHideChat");
			Invoke("WaitHideChat", 5f);
		}
	}

	private void InItData()
	{
		CheckPinDaoPanel(1);
		m_nPinDao = 0;
		OnCloseChatUI();
		SetPinDaoTypeMsg(GetChatType(m_nPinDao));
		pInputName.characterLimit = 100;
		TLaBaMoney.text = ChatManager.m_nLaBaMoney.ToString();
		TWorldMoney.text = ChatManager.m_nWorldMoney.ToString();
	}

	public void SetPinDaoTypeMsg(string sMsg)
	{
		if (base.gameObject.activeSelf)
		{
			ChatPinDao.GetComponent<Text>().text = sMsg;
			StartCoroutine(UdpatePos());
			switch (m_nPinDao)
			{
			case 1:
				InputText.color = Fun.StrToColor(ChatColor.shijie, 1f);
				break;
			case 2:
				InputText.color = Fun.StrToColor(ChatColor.xiaodui, 1f);
				break;
			case 3:
				InputText.color = Fun.StrToColor(ChatColor.duiwu, 1f);
				break;
			case 4:
				InputText.color = Fun.StrToColor(ChatColor.bisai, 1f);
				break;
			case 5:
				InputText.color = Fun.StrToColor(ChatColor.siliao, 1f);
				break;
			case 6:
				InputText.color = Fun.StrToColor(ChatColor.room, 1f);
				break;
			case 7:
				InputText.color = Fun.StrToColor(ChatColor.guild, 1f);
				break;
			case 8:
				InputText.color = Fun.StrToColor(ChatColor.system, 1f);
				break;
			case 10:
				InputText.color = Fun.StrToColor(ChatColor.laba, 1f);
				break;
			case 9:
				break;
			}
		}
	}

	public IEnumerator UdpatePos()
	{
		yield return new WaitForSeconds(0.005f);
		RectTransform rec = ChatPinDao.GetComponent<RectTransform>();
		float nWidth = rec.sizeDelta.x;
		if (nWidth == 0f)
		{
			nWidth = 80f;
		}
		rec.anchoredPosition3D = new Vector3(80f + nWidth / 2f, -30f, 0f);
		RectTransform FieldRec = pInputField.GetComponent<RectTransform>();
		FieldRec.anchoredPosition3D = new Vector3(258f + nWidth / 2f, -26f, 0f);
		FieldRec.sizeDelta = new Vector2(328f - nWidth, 24f);
	}

	private void Start()
	{
		GameObject gameObject = pInputField.transform.FindChild("InputField Input Caret").gameObject;
		ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(39017, ChatManager.m_nWorldMoney));
	}

	private void Update()
	{
		if (fGameManager.m_nUserType != 1)
		{
			return;
		}
		if (BroadCastMSGCon.inst != null)
		{
			if (BroadCastMSGCon.inst.fadeOut)
			{
				OnSetLaBaoPos(isOpen: true);
			}
			else
			{
				OnSetLaBaoPos(isOpen: false);
			}
		}
		else
		{
			OnSetLaBaoPos(isOpen: true);
		}
	}

	public void onGetFocus()
	{
		if (isOpenChat)
		{
			pInputName.ActivateInputField();
			ChatManager.ChatInput = true;
			CancelInvoke("WaitHideChat");
		}
	}

	public void OnOpenChat()
	{
		pChatTip.SetActive(!pChatTip.activeSelf);
		pChatEnter.SetActive(!pChatEnter.activeSelf);
		isOpenChat = pChatEnter.activeSelf;
		onGetFocus();
		UI_NewChat_SJShow.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(176f, 88f, 0f);
		UI_NewChat_SJShow.GetComponent<RectTransform>().sizeDelta = new Vector2(359f, 183f);
		if (sPbar != null)
		{
			sPbar.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(6f, 192f);
		}
		OnGoToLaBa();
	}

	public void OnCloseChatUI()
	{
		if (base.gameObject.activeSelf)
		{
			pChatTip.SetActive(value: true);
			pChatEnter.SetActive(value: false);
			isOpenChat = false;
			ChatManager.ChatInput = false;
			UI_NewChat_SJShow.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(176f, 38f, 0f);
			UI_NewChat_SJShow.GetComponent<RectTransform>().sizeDelta = new Vector2(359f, 80f);
			if (sPbar != null)
			{
				sPbar.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(6f, 0f);
				UpdateScollValue();
			}
			OnGoToLaBa();
		}
	}

	private void OnSetLaBaoPos(bool isOpen)
	{
		if (isOpen != LaBaIsUp)
		{
			LaBaIsUp = isOpen;
			if (isOpen)
			{
				pLaBaListScn.GetComponent<RectTransform>().anchoredPosition = new Vector3(479f, 668f, 0f);
			}
			else
			{
				pLaBaListScn.GetComponent<RectTransform>().anchoredPosition = new Vector3(479f, 633f, 0f);
			}
		}
	}

	public void UpdateScrollBarPos(GameObject pScrollBar, Vector3 szpos)
	{
		pScrollBar.GetComponent<RectTransform>().anchoredPosition3D = szpos;
	}

	public void SendPinDaoMsg(int nPd, int nPdmsgnum, string sPname, string sText, string sLink = "", int nSiLiaoType = 2, ArrayList szLanZuanInfo = null, int nCid = 0)
	{
		string text = string.Empty;
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject gameObject3 = null;
		DelMsgList();
		if (sPbar != null && sPbar.value != 1f)
		{
			nOldParValue = sPbar.value;
		}
		gameObject2 = GetNowPDContent(nPd);
		gameObject3 = GetNowPD(nPd);
		if (gameObject3 != null && base.gameObject.activeSelf && sPbar != null)
		{
			StopCoroutine("WaitUpdateScrollBarSize");
			StartCoroutine(WaitUpdateScrollBarSize(nOldParValue));
		}
		if (OneMsgText == null)
		{
			return;
		}
		gameObject = Object.Instantiate(OneMsgText);
		gameObject.name = sPname + nPdmsgnum;
		if (nPd == 5 && sLink != string.Empty)
		{
			sLastMiYuUser = sLink;
			OnSaveSiLiaoList(sLink);
		}
		if (nPd != 9)
		{
			gameObject.transform.SetParent(gameObject2.transform);
		}
		gameObject.SetActive(value: true);
		gameObject.transform.localPosition = Vector3.zero;
		LinkImageText component = gameObject.GetComponent<LinkImageText>();
		if (nPd != 8 && szLanZuanInfo.Count > 1 && nPd != 5 && szLanZuanInfo[2].ToString() == Fun.GetQQ_Zuan_Type())
		{
			string text2 = szLanZuanInfo[0].ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				GameObject gameObject4 = gameObject.transform.FindChild("buleImg").gameObject;
				gameObject4.transform.localPosition = new Vector3(60f, -10f, 0f);
				text = "\u3000";
				if (nPd == 5 && nSiLiaoType == 2)
				{
					gameObject4.transform.localPosition = new Vector3(27f, -12f, 0f);
					text = string.Empty;
				}
				gameObject4.SetActive(value: true);
				gameObject4.GetComponent<Image>().sprite = Window.spriteName(AtlasType.ATLAS_MAINUI, text2);
			}
			text2 = szLanZuanInfo[1].ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				GameObject gameObject4 = gameObject.transform.FindChild("buleYearImg").gameObject;
				gameObject4.transform.localPosition = new Vector3(79f, -10f, 0f);
				text += "\u3000";
				if (nPd == 5 && nSiLiaoType == 2)
				{
					gameObject4.transform.localPosition = new Vector3(46f, -12f, 0f);
					text = string.Empty;
				}
				gameObject4.SetActive(value: true);
				gameObject4.GetComponent<Image>().sprite = Window.spriteName(AtlasType.ATLAS_MAINUI, text2);
			}
		}
		sText = text + sText;
		sText = GetChatTypeMsg(nPd, sPname) + sText;
		component.m_PreText = Language.GetUTFCodeStr(sText);
		component.transform.localScale = new Vector3(1f, 1f, 1f);
		CreateLink(component, sLink, nCid);
		AddMsgToList(nPd, gameObject);
	}

	private IEnumerator WaitUpdateScrollBarSize(float nOldValue)
	{
		yield return new WaitForSeconds(0.3f);
		if (sPbar.size < 0.1f)
		{
			sPbar.size = 0.1f;
		}
		if (nOldValue <= 0.01f)
		{
			sPbar.value = 0f;
		}
	}

	public void UpdateScollValue()
	{
		StopCoroutine("WaitUpdateScrollBarSize");
		StartCoroutine(WaitUpdateScrollBarSize(0f));
	}

	private void WaitHideChat()
	{
		OnCloseChatUI();
	}

	private void DelMsgList()
	{
		GameObject gameObject = null;
		if (m_nCurRow >= m_nMaxRow)
		{
			gameObject = (GameObject)AllShiJieMsg[0];
			if (gameObject == null)
			{
				AllShiJieMsg.RemoveAt(0);
				return;
			}
			float y = gameObject.GetComponent<RectTransform>().sizeDelta.y;
			int rowByHeight = GetRowByHeight(y);
			m_nCurRow -= rowByHeight;
			AllShiJieMsg.RemoveAt(0);
			if (gameObject != null)
			{
				Object.DestroyImmediate(gameObject);
			}
		}
		if (AllShiJieMsg.Count > m_nMaxNum)
		{
			gameObject = (GameObject)AllShiJieMsg[0];
			AllShiJieMsg.RemoveAt(0);
			if (gameObject != null)
			{
				Object.DestroyImmediate(gameObject);
			}
		}
	}

	private void AddMsgToList(int npd, GameObject obj)
	{
		AllShiJieMsg.Add(obj);
	}

	private void FixedUpdate()
	{
	}

	private GameObject GetNowPD(int nPinDao)
	{
		return UI_NewChat_SJShow;
	}

	private GameObject GetNowPDContent(int nPinDao)
	{
		return UI_NewChat_SJContent;
	}

	private void CheckPinDaoPanel(int nPindao)
	{
		if (nPindao == 1)
		{
			if (pNowPinDaoObj != null)
			{
				pNowPinDaoObj.SetActive(value: false);
			}
			pNowPinDaoObj = GetNowPD(nPindao);
			pNowPinDaoObj.SetActive(value: true);
		}
	}

	public void OnChange()
	{
		if (fGameManager.m_nUserType == 1)
		{
			if (SelectHeroUICon.inst != null && SelectHeroUICon.inst.visible)
			{
				UserChat = SelectHeroChat;
			}
			else
			{
				UserChat = ScnChat;
			}
			if (fGameManager.mloadConfig.FbData.ContainsKey(fGameManager.GetInstance().nNowScnID))
			{
				FbXmlData fbXmlData = fGameManager.mloadConfig.FbData[fGameManager.GetInstance().nNowScnID];
				int num = UserChat.IndexOf(3);
				if (fbXmlData.nType == 11)
				{
					if (num != -1)
					{
						UserChat.RemoveAt(num);
					}
				}
				else if (num == -1)
				{
					UserChat.Insert(0, 3);
				}
			}
		}
		else if (PlayerDataManager.getInstance().HUserData.m_nRoomUID != 0)
		{
			UserChat = RoomChat;
		}
		else
		{
			UserChat = HallChat;
		}
		ChangePinDao(isChangeUserType: true);
	}

	private void OnChangePinDaoClick(object obj)
	{
		if (IsInvoking("WaitHideChat"))
		{
			CancelInvoke("WaitHideChat");
			Invoke("WaitHideChat", 5f);
		}
		ChangePinDao();
	}

	public void ChangePinDao(bool isChangeUserType = false)
	{
		int num = UserChat.IndexOf(2);
		if (TeamManager.GetInstance().m_nTeamID == 0)
		{
			if (num != -1)
			{
				UserChat.RemoveAt(num);
			}
		}
		else if (num == -1)
		{
			UserChat.Insert(1, 2);
		}
		num = UserChat.IndexOf(7);
		if (GuildManager.GetInstance().m_nGuildId == 0)
		{
			if (num != -1)
			{
				UserChat.RemoveAt(num);
			}
		}
		else if (num == -1)
		{
			UserChat.Insert(1, 7);
		}
		if (m_nPinDao == 5 && CheckSiLiaoUser())
		{
			SetPinDaoTypeMsg("<color=#" + ChatColor.siliao + ">" + m_sSelectUserName + ": </color>");
			return;
		}
		int num2 = UserChat.IndexOf(m_nPinDao);
		if (num2 == -1)
		{
			num2 = 0;
		}
		else if (!isChangeUserType)
		{
			num2 = ((num2 < UserChat.Count - 1) ? (num2 + 1) : 0);
		}
		m_nPinDao = (int)UserChat[num2];
		m_sSelectUserName = string.Empty;
		OnGoToLaBa();
		if (m_nPinDao == 5)
		{
			ChangePinDao();
		}
		else
		{
			SetPinDaoTypeMsg(GetChatType(m_nPinDao));
		}
	}

	private bool CheckSiLiaoUser()
	{
		int num = 0;
		if (m_szSiLiaoList.Count == 0)
		{
			return false;
		}
		if (m_sSelectUserName == string.Empty)
		{
			m_sSelectUserName = m_szSiLiaoList[0].ToString();
		}
		else
		{
			num = m_szSiLiaoList.IndexOf(m_sSelectUserName);
			if (num == m_szSiLiaoList.Count - 1)
			{
				return false;
			}
			m_sSelectUserName = m_szSiLiaoList[num + 1].ToString();
		}
		return true;
	}

	public bool OnMiYuOpen()
	{
		if (GuildManager.isChangeGong)
		{
			return false;
		}
		if (isOpenChat)
		{
			return false;
		}
		if (sLastMiYuUser == string.Empty)
		{
			return false;
		}
		AddUserSiLiaoList(sLastMiYuUser);
		return true;
	}

	private void OnSendMsgClick(GameObject obj)
	{
		Chat_SendMsgToServer();
	}

	public void AddUserSiLiaoList(string sName)
	{
		if (sName == PlayerDataManager.getInstance().HUserData.m_sName)
		{
			ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(39018));
			return;
		}
		if (ChatManager.GetInstance().isPingBiUser(sName))
		{
			ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(39029));
			return;
		}
		m_nPinDao = 5;
		m_sSelectUserName = sName;
		SetPinDaoTypeMsg("<color=#" + ChatColor.siliao + ">" + m_sSelectUserName + ": </color>");
		if (isOpenChat)
		{
			onGetFocus();
			OnGoToLaBa();
		}
		else
		{
			OnOpenChat();
		}
	}

	private void OnSaveSiLiaoList(string sName)
	{
		if (m_szSiLiaoList.Count == 10)
		{
			m_szSiLiaoList.RemoveAt(0);
		}
		if (m_szSiLiaoList.IndexOf(sName) == -1)
		{
			m_szSiLiaoList.Add(sName);
		}
	}

	public void OnDeleteSiLiaoList(string sName)
	{
		int num = m_szSiLiaoList.IndexOf(sName);
		if (num != -1)
		{
			m_szSiLiaoList.RemoveAt(num);
		}
	}

	private string GetChatType(int nPinDao)
	{
		string result = string.Empty;
		switch (nPinDao)
		{
		case 1:
			result = "<color=#" + ChatColor.shijie + ">[" + Language.GetLang(39019) + "] </color>";
			break;
		case 2:
			result = "<color=#" + ChatColor.xiaodui + ">[" + Language.GetLang(39020) + "] </color>";
			break;
		case 3:
			result = "<color=#" + ChatColor.duiwu + ">[" + Language.GetLang(39021) + "] </color>";
			break;
		case 4:
			result = "<color=#" + ChatColor.bisai + ">[" + Language.GetLang(39022) + "] </color>";
			break;
		case 5:
			result = "[] ";
			break;
		case 6:
			result = "<color=#" + ChatColor.room + ">[" + Language.GetLang(39022) + "] </color>";
			break;
		case 7:
			result = "<color=#" + ChatColor.guild + ">[" + Language.GetLang(39023) + "] </color>";
			break;
		case 8:
			result = "<color=#" + ChatColor.system + ">[" + Language.GetLang(39024) + "] </color>";
			break;
		case 10:
			result = "<color=#" + ChatColor.laba + ">[" + Language.GetLang(39025) + "] </color>";
			break;
		}
		return result;
	}

	private string GetChatTypeMsg(int nPinDao, string sTitle = "")
	{
		string result = string.Empty;
		switch (nPinDao)
		{
		case 1:
			result = "<color=#" + ChatColor.shijie + ">[" + Language.GetLang(39019) + "] </color>";
			break;
		case 2:
			result = "<color=#" + ChatColor.xiaodui + ">[" + Language.GetLang(39020) + "] </color>";
			break;
		case 3:
			result = "<color=#" + ChatColor.duiwu + ">[" + Language.GetLang(39021) + "] </color>";
			break;
		case 4:
			result = "<color=#" + ChatColor.bisai + ">[" + Language.GetLang(39022) + "] </color>";
			break;
		case 5:
			result = "<color=#" + ChatColor.siliao + ">[" + Language.GetLang(39030) + "] </color>";
			break;
		case 6:
			result = "<color=#" + ChatColor.room + ">[" + Language.GetLang(39022) + "] </color>";
			break;
		case 7:
			result = "<color=#" + ChatColor.guild + ">[" + Language.GetLang(39023) + "] </color>";
			break;
		case 8:
			result = ((!(sTitle == "choujiang")) ? ("<color=#" + ChatColor.system + ">[" + Language.GetLang(39024) + "] </color>") : ("<color=#" + ChatColor.system + ">[" + Language.GetLang(28010) + "] </color>"));
			break;
		case 10:
			result = "<color=#" + ChatColor.laba + ">[" + Language.GetLang(39025) + "] </color>";
			break;
		}
		return result;
	}

	public void Chat_SendMsgToServer()
	{
		string text = (Filte_chatMsg = pInputName.text);
		if (fUIManager.mProgress != null && fUIManager.mProgress.activeSelf)
		{
			return;
		}
		if (text == string.Empty)
		{
			OnCloseChatUI();
			return;
		}
		if (m_nPinDao == 10 && fGameManager.IsSingle)
		{
			ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(39033));
			return;
		}
		text = Fun.CheckChatSpecialStr(text);
		if (WebParam.client_language == "zh")
		{
			fUIManager.GetInstance().TecentCheckShieldTxt(OnCheckBack, text, 1);
			return;
		}
		text = Fun.GetShieldTxt(text);
		if (m_nPinDao == 10 && text.Length > 34)
		{
			ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(39034));
		}
		else if (m_nPinDao == 1 && !IsCheckChatMoney)
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39027, ChatManager.m_nWorldMoney), Language.GetLang(8012), Language.GetLang(6019), OnWorldChat, text, OnCancel, null, Language.GetLang(39028), toggleon: false, OnTipToggle, 1, string.Empty, string.Empty, Language.GetLang(19006));
		}
		else if (m_nPinDao == 10 && !IsCheckLaBaChatMoney)
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39031, ChatManager.m_sLaBaMoney), Language.GetLang(8012), Language.GetLang(6019), OnWorldChat, text, OnLaBaCancel, null, Language.GetLang(39028), toggleon: false, OnTipLaBaToggle, 1, string.Empty, string.Empty, Language.GetLang(19006));
		}
		else
		{
			OnWorldChat(text);
		}
	}

	private void OnCheckBack(int ishave, string sMsg)
	{
		if (m_nPinDao == 10 && sMsg.Length > 34)
		{
			ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(39034));
		}
		else if (m_nPinDao == 1 && !IsCheckChatMoney)
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39027, ChatManager.m_nWorldMoney), Language.GetLang(8012), Language.GetLang(6019), OnWorldChat, sMsg, OnCancel, null, Language.GetLang(39028), toggleon: false, OnTipToggle, 1, string.Empty, string.Empty, Language.GetLang(19006));
		}
		else if (m_nPinDao == 10 && !IsCheckLaBaChatMoney)
		{
			TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39031, ChatManager.m_sLaBaMoney), Language.GetLang(8012), Language.GetLang(6019), OnWorldChat, sMsg, OnLaBaCancel, null, Language.GetLang(39028), toggleon: false, OnTipLaBaToggle, 1, string.Empty, string.Empty, Language.GetLang(19006));
		}
		else
		{
			OnWorldChat(sMsg);
		}
	}

	private void OnWorldChat(object obj)
	{
		if (m_nPinDao == 1 && ChatManager.m_nWorldMoney > PlayerDataManager.getInstance().playerdet.gameCurrency)
		{
			ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(39016));
			return;
		}
		if (m_nPinDao == 10 && ChatManager.m_nLaBaMoney > PlayerDataManager.getInstance().playerdet.chargeCurrency)
		{
			fUIManager.GetInstance().OpenChongZhiUI("ShopBuyItemUICon");
			return;
		}
		string text = obj.ToString();
		text = text.Replace("\r\n", string.Empty);
		ChatManager.GetInstance().Chat_Client_To_ServerNetMsg(m_nPinDao, new ArrayList
		{
			m_nPinDao,
			Fun.EncodingUTF8(text),
			Fun.EncodingUTF8(m_sSelectUserName),
			ChatManager.GetInstance().GetUserChatParam()
		});
		pInputName.text = string.Empty;
		OnCloseChatUI();
		if (!string.IsNullOrEmpty(Filte_chatMsg))
		{
			int num = Fun.HaveFilterTxt(Filte_chatMsg, 0);
			if (num < 0)
			{
				Filte_chatMsg = string.Empty;
				return;
			}
			Filte_chatMsg = Fun.String2Unicode(Filte_chatMsg);
			StartCoroutine(Fun.SendHttpRequest_Post_NoRequest(SysConfig.getWebURL("/qqapi/logmsg.ashx?uid=" + WebParam.client_account + "&cid=" + WebParam.client_cid + "&unick=" + PlayerDataManager.getInstance().HUserData.m_sName + "&pindao=" + m_nPinDao + "&selu=" + m_sSelectUserName + "&msg=" + Filte_chatMsg)));
			Filte_chatMsg = string.Empty;
		}
	}

	private void OnTipToggle(bool bstate)
	{
		IsCheckChatMoney = bstate;
	}

	private void OnCancel(object obj)
	{
		IsCheckChatMoney = false;
	}

	private void OnTipLaBaToggle(bool bstate)
	{
		IsCheckLaBaChatMoney = bstate;
	}

	private void OnLaBaCancel(object obj)
	{
		IsCheckLaBaChatMoney = false;
	}

	public void CreateLink(LinkImageText text, string LinkUrl = "", int nCid = 0)
	{
		if (!(text == null))
		{
			text.onHrefClick.AddListener(OnHrefClick);
			Button button = text.gameObject.AddComponent<Button>();
			ChatLink chatLink = text.gameObject.AddComponent<ChatLink>();
			chatLink.Init(LinkUrl, nCid);
			EventTriggerListener.Get(button.gameObject).onDown = onButtonDown;
			EventTriggerListener.Get(button.gameObject).onClick = onButtonClick;
			if (base.gameObject.activeSelf)
			{
				StartCoroutine(WaitGetRow(text));
			}
		}
	}

	private IEnumerator WaitGetRow(LinkImageText text)
	{
		yield return new WaitForSeconds(0.01f);
		if (!(text == null))
		{
			float nH = text.gameObject.GetComponent<RectTransform>().sizeDelta.y;
			int nRow = GetRowByHeight(nH);
			m_nCurRow += nRow;
		}
	}

	private int GetRowByHeight(float fHeight)
	{
		int num = (int)fHeight / 22;
		if (num == 0)
		{
			num = 1;
		}
		return num;
	}

	private void OnHrefClick(string hrefName)
	{
		if (hrefName.StartsWith("openui:"))
		{
			string[] array = hrefName.Split(':');
			OpenUIByName(array[1]);
		}
		else
		{
			Debuger.OpenURL(hrefName);
		}
	}

	private void OnHrefEnter(string hrefName)
	{
	}

	private void OnHrefExit(string hrefName)
	{
	}

	private void onButtonDown(GameObject obj)
	{
		ChatLink component = obj.GetComponent<ChatLink>();
		if (!(component.sUrl == string.Empty) && Input.GetMouseButtonDown(1))
		{
			ChatManager.GetInstance().OnMsgTip(component.sUrl, 1, null, component.m_nCid);
		}
	}

	private void onButtonClick(GameObject obj)
	{
		ChatLink component = obj.GetComponent<ChatLink>();
		if (!(component.sUrl == string.Empty) && !Input.GetMouseButtonUp(1))
		{
			AddUserSiLiaoList(component.sUrl);
		}
	}

	private void OnChangeLaBa(GameObject obj)
	{
		if (fGameManager.IsSingle)
		{
			ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(39033));
			return;
		}
		if (isOpenChat)
		{
			onGetFocus();
		}
		else
		{
			OnOpenChat();
		}
		if (m_nPinDao != 10)
		{
			m_nPinDao = 10;
			ChangePinDao(isChangeUserType: true);
		}
	}

	private void OnGoToLaBa()
	{
		bool flag = m_nPinDao == 10;
		bool flag2 = m_nPinDao == 1;
		if (flag)
		{
			pInputName.characterLimit = 34;
		}
		else
		{
			pInputName.characterLimit = 100;
		}
		if (!isOpenChat)
		{
			flag = false;
			flag2 = false;
		}
		if (flag2 || flag)
		{
			if (flag2)
			{
				pWorldMoney.SetActive(value: true);
				pLaBaMoney.SetActive(value: false);
			}
			else
			{
				pWorldMoney.SetActive(value: false);
				pLaBaMoney.SetActive(value: true);
			}
		}
		else
		{
			pWorldMoney.SetActive(value: false);
			pLaBaMoney.SetActive(value: false);
		}
	}

	public void OnLaBaChat(string sNick, string sMsg, ArrayList szData)
	{
		int num = 1;
		if (fGameManager.IsSingle)
		{
			return;
		}
		GameObject gameObject;
		GameObject original;
		if (fGameManager.m_nUserType == 1)
		{
			num = 1;
			gameObject = pLaBaListScn;
			original = pOneLaBaMsgScn;
		}
		else
		{
			num = 1;
			gameObject = pLaBaListHall;
			original = pOneLaBaMsgHall;
		}
		ChatLaBaCon component;
		if (ChatManager.ShowLaBaList.Count == num)
		{
			ChatManager.AllLaBaList.Add(new ArrayList { sNick, sMsg, szData });
			if (ChatManager.AllLaBaList.Count == 1)
			{
				GameObject gameObject2 = ChatManager.ShowLaBaList[0];
				if (gameObject2 != null)
				{
					component = gameObject2.GetComponent<ChatLaBaCon>();
					component.m_fLaBaTimeLong = 5f;
				}
			}
			return;
		}
		if (ChatManager.AllLaBaList.Count > 0 && ChatManager.ShowLaBaList.Count > 1)
		{
			GameObject gameObject2 = ChatManager.ShowLaBaList[0];
			if (gameObject2 != null)
			{
				component = gameObject2.GetComponent<ChatLaBaCon>();
				component.m_fLaBaTimeLong = 5f;
			}
		}
		GameObject gameObject3 = Object.Instantiate(original);
		gameObject3.transform.SetParent(gameObject.transform);
		gameObject3.SetActive(value: true);
		gameObject3.transform.localPosition = Vector3.zero;
		gameObject3.transform.localScale = new Vector3(1f, 1f, 1f);
		Text component2 = gameObject3.transform.Find("OnMsgText").GetComponent<Text>();
		Text component3 = gameObject3.transform.FindChild("NamePanel/OnMsgName").GetComponent<Text>();
		component3.text = sNick + ":";
		component2.text = sMsg;
		Button button = component3.gameObject.AddComponent<Button>();
		ChatLink chatLink = component3.gameObject.AddComponent<ChatLink>();
		int nCid = (int)szData[6];
		chatLink.Init(sNick, nCid);
		EventTriggerListener.Get(button.gameObject).onDown = onButtonDown;
		EventTriggerListener.Get(button.gameObject).onClick = onButtonClick;
		component = gameObject3.AddComponent<ChatLaBaCon>();
		ChatManager.ShowLaBaList.Add(gameObject3);
		component.InitData(sNick, sMsg, szData, component2);
		if (num == 1 && ChatManager.AllLaBaList.Count > 0)
		{
			component.m_fLaBaTimeLong = 5f;
		}
	}

	public void AddPushMsg(OnePushMsgInfo pData, int nTimelong = 20)
	{
		if (pData != null)
		{
			m_nTimeLong = nTimelong;
			pOnePushMsg.SetActive(value: true);
			sMsg = pOnePushMsg.transform.FindChild("Text").GetComponent<Text>();
			TimeSdr = pOnePushMsg.transform.FindChild("TimeSlider").GetComponent<Slider>();
			sMsg.text = pData.m_sMsg;
			pData.m_nState = 1;
			ScnMsgManager.GetInstance().onShowPushMsgInfo = pData;
			int num = 0;
			num = GetPushMsgTimeLong(pData.dCreateTime);
			if (num == -1)
			{
				OnChangeNextMsg();
				return;
			}
			TimeSdr.value = 1f - ((float)m_nTimeLong - (float)num) / (float)m_nTimeLong;
			CancelInvoke("onRunPushTime");
			InvokeRepeating("onRunPushTime", 0f, 0.1f);
		}
	}

	public void OnChangeNextMsg()
	{
		OnePushMsgInfo onePushMsgInfo = null;
		while (ScnMsgManager.GetInstance().m_szAllMsgList.Count > 0)
		{
			onePushMsgInfo = ScnMsgManager.GetInstance().m_szAllMsgList[0];
			ScnMsgManager.GetInstance().m_szAllMsgList.RemoveAt(0);
			if (GetPushMsgTimeLong(onePushMsgInfo.dCreateTime) == -1)
			{
				ScnMsgManager.GetInstance().onShowPushMsgInfo = onePushMsgInfo;
				ScnMsgManager.GetInstance().OnKeyCodeNo(iss: false);
				continue;
			}
			break;
		}
		if (onePushMsgInfo == null)
		{
			ClosePushMsg();
		}
		else
		{
			AddPushMsg(onePushMsgInfo);
		}
	}

	private int GetPushMsgTimeLong(string sCreateTime)
	{
		int num = 20;
		num = Fun.GetEndCDTime(sCreateTime, m_nTimeLong);
		if (num < 1)
		{
			return -1;
		}
		return num;
	}

	private void onRunPushTime()
	{
		int num = 0;
		num = GetPushMsgTimeLong(ScnMsgManager.GetInstance().onShowPushMsgInfo.dCreateTime);
		if (num == -1 || TimeSdr.value == 0f)
		{
			CancelInvoke("onRunPushTime");
			ScnMsgManager.GetInstance().OnKeyCodeNo(iss: false);
			OnChangeNextMsg();
		}
		else
		{
			TimeSdr.value -= 1f / (float)m_nTimeLong / 10f;
		}
	}

	public void ClosePushMsg()
	{
		ScnMsgManager.GetInstance().onShowPushMsgInfo = null;
		pOnePushMsg.SetActive(value: false);
		CancelInvoke("onRunPushTime");
	}

	private void OpenUIByName(string sUI)
	{
		if (sUI != null && sUI == "LuckyDrawUI" && MainUICon.inst != null)
		{
			MainUICon.inst.OnLuckyDrawBtn(null);
		}
	}

	public void ClosePushUI(bool fake)
	{
		if (fake)
		{
			int num = 0;
			if (ScnMsgManager.GetInstance().onShowPushMsgInfo == null)
			{
				return;
			}
			num = GetPushMsgTimeLong(ScnMsgManager.GetInstance().onShowPushMsgInfo.dCreateTime);
			if ((float)num <= 0f)
			{
				pOnePushMsg.SetActive(value: false);
				return;
			}
		}
		if (pOnePushMsg.activeSelf != fake)
		{
			pOnePushMsg.SetActive(fake);
		}
	}
}
