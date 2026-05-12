using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager
{
	public delegate void BuyItemDelegate(object szParam, int type, int num);

	public static ShopManager mInst;

	public ArrayList szLimitItem;

	public Dictionary<int, ArrayList> m_szHuiGouData = new Dictionary<int, ArrayList>();

	public int nLiBaoNum;

	public int[] szEffOpenShunXu = new int[4] { 3, 4, 1, 2 };

	public Dictionary<int, List<ItemBuffData>> BuffDataList = new Dictionary<int, List<ItemBuffData>>();

	private Dictionary<int, List<ShopData>> AllShopItemData = new Dictionary<int, List<ShopData>>();

	public string m_sGiceSelectUserName = string.Empty;

	public int m_nGiveSelectCid;

	public static ShopManager GetInstance()
	{
		if (mInst == null)
		{
			mInst = new ShopManager();
		}
		return mInst;
	}

	public void ShopServerMsgToClient(int nNetId, ArrayList szMsg)
	{
		switch (nNetId)
		{
		case 70001:
			break;
		case 70009:
			OnBuyItemOk(szMsg);
			break;
		case 70002:
			break;
		case 70004:
			break;
		case 70005:
			PlayerDataManager.getInstance().HUserData.UpdateShopItem((ArrayList)szMsg[0]);
			UpdateLiBaoNum((int)szMsg[3]);
			if (ShopUICon.inst != null)
			{
				ShopUICon.inst.BuJiCon.UpdateShowLiBaoItem((int)szMsg[1], (int)szMsg[2]);
			}
			break;
		case 70006:
			if (ShopUICon.inst != null)
			{
				ShopUICon.inst.BuJiCon.OnLiBaoOpen((ArrayList)szMsg[1], (int)szMsg[2]);
			}
			break;
		case 70007:
			PlayerDataManager.getInstance().HUserData.UpdateItemBuff((ArrayList)szMsg[0]);
			if (MainUICon.inst != null)
			{
				MainUICon.inst.UpdateItemBuff((int)szMsg[1]);
			}
			break;
		case 70008:
			OnHuiGouData(szMsg);
			break;
		case 70010:
			if (ShopUICon.inst != null)
			{
				ShopUICon.inst.BuJiCon.OnLiBaoOpenAll((ArrayList)szMsg[1]);
			}
			break;
		case 70012:
			OnGiveUserItemData(szMsg);
			break;
		case 70018:
			UpdateUserItemData(szMsg);
			break;
		default:
			Debug.Log("ShopServerMsgToClient= " + nNetId);
			break;
		}
	}

	public void UpdateUserItemData(ArrayList szItem)
	{
		int num = 0;
		int num2 = (int)szItem[0];
		num = (int)szItem[2];
		int num3 = PlayerDataManager.getInstance().HUserData.m_szItemData.IndexOf(num2.ToString());
		if (num3 == -1)
		{
			PlayerDataManager.getInstance().HUserData.m_szItemData.Add(num2.ToString());
			PlayerDataManager.getInstance().HUserData.m_szItemData.Add((int)szItem[1]);
		}
		else
		{
			PlayerDataManager.getInstance().HUserData.m_szItemData[num3 + 1] = (int)szItem[1];
		}
		if (QiangHuaUICon.inst != null)
		{
			QiangHuaUICon.inst.UpdateDaoJuNum(num2);
		}
		if (num == 1)
		{
			PveManager.GetInstance().OnCheckCanLevelUp();
		}
		if (PveUICon.inst != null)
		{
			PveUICon.inst.ShowCaiLiaoNum(num2);
		}
		if (LuckyDrawUICon.inst != null && LuckyDrawUICon.inst.visible)
		{
			LuckyDrawUICon.inst.ResetUIData(0);
		}
		if (ExchangeUICon.inst != null && ExchangeUICon.inst.visible)
		{
			ExchangeUICon.inst.SetGridList();
		}
		if (WinterActUICon.inst != null && WinterActUICon.inst.visible)
		{
			WinterActUICon.inst.InitUI();
		}
		if (HeroWeaponCon.inst != null && num == 1)
		{
			HeroWeaponCon.inst.ResetLvlUpTab();
			HeroWeaponCon.inst.ResetRemoveTab();
		}
	}

	public int GetHaveItemNum(int nItemId)
	{
		int num = PlayerDataManager.getInstance().HUserData.m_szItemData.IndexOf(nItemId.ToString());
		if (num == -1)
		{
			return 0;
		}
		return (int)PlayerDataManager.getInstance().HUserData.m_szItemData[num + 1];
	}

	public int GetItemNumById(int nItemId)
	{
		int num = PlayerDataManager.getInstance().HUserData.m_szItemData.IndexOf(nItemId.ToString());
		if (num == -1)
		{
			return 0;
		}
		return (int)PlayerDataManager.getInstance().HUserData.m_szItemData[num + 1];
	}

	public void OnGiveUserItemData(ArrayList szMsg)
	{
		ArrayList arrayList = new ArrayList();
		int num = (int)szMsg[0];
		if (num == -1)
		{
			return;
		}
		int num2 = (int)szMsg[1];
		int num3 = (int)szMsg[2];
		ArrayList arrayList2 = (ArrayList)szMsg[4];
		string text = Fun.DecodingUTF8(szMsg[5].ToString());
		ItemData itemData = fGameManager.mloadConfig.AllItemData[num2];
		int count = arrayList2.Count;
		switch (num)
		{
		case 1:
		{
			if (itemData.m_nType != 20 || count == 0)
			{
				if (itemData.m_nType >= 3 && itemData.m_nType <= 8)
				{
					TipManager.GetInstance().ShowRewardTip(6, new ArrayList
					{
						itemData.m_nHeroId,
						GetHeroEquipType(itemData.m_nType),
						itemData.m_nTypeId,
						Fun.DecodingUTF8(szMsg[3].ToString())
					});
				}
				else
				{
					TipManager.GetInstance().ShowItemTip(Language.GetLang(8009), Language.GetLang(39540, Fun.DecodingUTF8(szMsg[3].ToString()), itemData.m_sName + "*" + num3), new ArrayList { num2, num3 }, Language.GetLang(8012));
				}
				break;
			}
			count = itemData.m_szChildItem.Count;
			for (int i = 0; i < count; i++)
			{
				ArrayList arrayList3 = (ArrayList)itemData.m_szChildItem[i];
				int key = (int)arrayList3[0];
				if (fGameManager.mloadConfig.AllItemData.ContainsKey(key) && arrayList2.IndexOf(key.ToString()) == -1)
				{
					ItemData itemData2 = fGameManager.mloadConfig.AllItemData[key];
					if (itemData2.m_nType >= 3 && itemData2.m_nType <= 8)
					{
						TipManager.GetInstance().ShowRewardTip(6, new ArrayList
						{
							itemData2.m_nHeroId,
							GetHeroEquipType(itemData2.m_nType),
							itemData2.m_nTypeId,
							Fun.DecodingUTF8(szMsg[3].ToString())
						});
					}
					else
					{
						arrayList.Add(key);
						arrayList.Add((int)arrayList3[3]);
					}
				}
			}
			if (arrayList.Count > 0)
			{
				TipManager.GetInstance().ShowItemTip(Language.GetLang(8009), Language.GetLang(39540, Fun.DecodingUTF8(szMsg[3].ToString()), itemData.m_sName + "*" + num3), arrayList, Language.GetLang(8012));
			}
			break;
		}
		case 2:
		{
			if (itemData.m_nType != 20)
			{
				if (itemData.m_nType >= 3 && itemData.m_nType <= 8)
				{
					if (arrayList2.Count == 0)
					{
						TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39538), Language.GetLang(8012), string.Empty, null, null, null, null, string.Empty, toggleon: false, null, 3, string.Empty, string.Empty, string.Empty);
						break;
					}
					TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39539, text, itemData.m_sName), Language.GetLang(8012), string.Empty, null, null, null, null, string.Empty, toggleon: false, null, 3, string.Empty, string.Empty, string.Empty);
				}
				else
				{
					TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39538), Language.GetLang(8012), string.Empty, null, null, null, null, string.Empty, toggleon: false, null, 3, string.Empty, string.Empty, string.Empty);
				}
				break;
			}
			if (count == 0)
			{
				TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39538), Language.GetLang(8012), string.Empty, null, null, null, null, string.Empty, toggleon: false, null, 3, string.Empty, string.Empty, string.Empty);
				break;
			}
			if (count / 2 == itemData.m_szChildItem.Count)
			{
				TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39539, text, itemData.m_sName), Language.GetLang(8012), string.Empty, null, null, null, null, string.Empty, toggleon: false, null, 3, string.Empty, string.Empty, string.Empty);
				break;
			}
			count = itemData.m_szChildItem.Count;
			for (int i = 0; i < count; i++)
			{
				ArrayList arrayList3 = (ArrayList)itemData.m_szChildItem[i];
				int key = (int)arrayList3[0];
				if (fGameManager.mloadConfig.AllItemData.ContainsKey(key))
				{
					ItemData itemData2 = fGameManager.mloadConfig.AllItemData[key];
					if (arrayList2.IndexOf(key.ToString()) == -1)
					{
						TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39541, itemData2.m_sName), Language.GetLang(8012), string.Empty, null, null, null, null, string.Empty, toggleon: false, null, 3, string.Empty, string.Empty, string.Empty);
					}
					else
					{
						TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39539, text, itemData2.m_sName), Language.GetLang(8012), string.Empty, null, null, null, null, string.Empty, toggleon: false, null, 3, string.Empty, string.Empty, string.Empty);
					}
				}
			}
			break;
		}
		}
	}

	private void OnBuyItemOk(ArrayList arr)
	{
		int num = 0;
		int num2 = (int)arr[0];
		int num3 = (int)arr[1];
		int num4 = (int)arr[2];
		int num5 = (int)arr[3];
		if (fGameManager.mloadConfig.AllItemData.ContainsKey(num2))
		{
			ItemData itemData = fGameManager.mloadConfig.AllItemData[num2];
			if (num4 == 0)
			{
				num = num3;
			}
			else
			{
				num = num3 - num4;
				ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(39535, itemData.m_sName, num5), ChatColor.system);
			}
			if (num > 0)
			{
				ChatManager.GetInstance().OnSendSystemMsg(Language.GetLang(46069) + "[" + itemData.m_sName + "]*" + num3, ChatColor.system);
				if (num2 == PveManager.GetInstance().m_nFuHuoBiId)
				{
					KingTrainManager.GetInstance().OnUpdateFuHuoBi();
				}
			}
		}
		if (ShopBuyItemUICon.inst != null)
		{
			ShopBuyItemUICon.inst.OnCloseClick(null);
		}
	}

	public int InitLiBaoNum()
	{
		int num = 0;
		nLiBaoNum = 0;
		int count = PlayerDataManager.getInstance().HUserData.m_szShopItemData.Count;
		for (num = 0; num < count; num += 2)
		{
			nLiBaoNum += (int)PlayerDataManager.getInstance().HUserData.m_szShopItemData[num + 1];
		}
		return nLiBaoNum;
	}

	public void UpdateLiBaoNum(int nNum)
	{
		nLiBaoNum += nNum;
		if (ShopUICon.inst != null)
		{
			ShopUICon.inst.UpdateLibaoNum();
		}
		if (!(MainUICon.inst == null))
		{
			MainUICon.inst.ShowLiBaoNum(nLiBaoNum);
		}
	}

	private void OnHuiGouData(ArrayList szData)
	{
		int num = 0;
		for (num = 0; num < szEffOpenShunXu.Length; num++)
		{
			if (!m_szHuiGouData.ContainsKey(szEffOpenShunXu[num]))
			{
				m_szHuiGouData.Add(szEffOpenShunXu[num], szData);
				break;
			}
		}
	}

	public ArrayList GetHuiGouInfo(int nId)
	{
		ArrayList arrayList = null;
		if (!m_szHuiGouData.ContainsKey(nId))
		{
			return null;
		}
		return m_szHuiGouData[nId];
	}

	public static void ShopClientToServer(int nNetId, ArrayList szMsg)
	{
		fGameManager.SendMsgToHallServer(70000, new ArrayList { nNetId, szMsg });
	}

	public void OnPenShopWin(int nType = 1)
	{
		MainUICon.inst.ChangeTitleToIdx(2);
	}

	private void LoadUiOk(string sUI, GameObject ob, object szParam)
	{
	}

	public void OnBuyItem(int nItemId)
	{
		if (fGameManager.mloadConfig.AllItemData.ContainsKey(nItemId))
		{
			ItemData itemData = fGameManager.mloadConfig.AllItemData[nItemId];
			int nShopId = itemData.m_nShopId;
			if (!fGameManager.mloadConfig.AllShopData.ContainsKey(nShopId))
			{
				Debug.LogError("商城没没有物品，找策划配");
				return;
			}
			ShopData pShopData = fGameManager.mloadConfig.AllShopData[nShopId];
			GetInstance().OpenBuyItemWin(1, pShopData);
		}
	}

	public void OnBuyShopItem(int nShopId)
	{
		if (!fGameManager.mloadConfig.AllShopData.ContainsKey(nShopId))
		{
			Debug.LogError("商城没没有物品，找策划配");
			return;
		}
		ShopData pShopData = fGameManager.mloadConfig.AllShopData[nShopId];
		GetInstance().OpenBuyItemWin(1, pShopData);
	}

	public void OpenBuyItemWin(int nType, ShopData pShopData)
	{
		if (pShopData.m_nIsLimit == 1)
		{
			int num = ShopItemPanelCon.isItemLimit(pShopData);
			if (num <= 0)
			{
				TipManager.GetInstance().ShowComTipMsg(Language.GetLang(8009), Language.GetLang(39511), Language.GetLang(8012), string.Empty, string.Empty);
				return;
			}
		}
		if (nType == 2)
		{
			fUIManager.GetInstance().ShowInviteUI(3, pShopData.id);
			return;
		}
		fUIManager.GetInstance().ShowWin("ShopBuyItemUI", NetMsg.UITRANSFROM.GameUI, LoadBuyUiOk, new ArrayList { nType, pShopData });
	}

	public void OpenBuyItemWin(string sreason, int itemid, int moneytype, int oldnum, int newnum, int groupnum, int maxnum, string sicon = "", BuyItemDelegate func = null, object param = null)
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(sreason);
		arrayList.Add(itemid);
		arrayList.Add(moneytype);
		arrayList.Add(oldnum);
		arrayList.Add(newnum);
		arrayList.Add(groupnum);
		arrayList.Add(maxnum);
		arrayList.Add(sicon);
		arrayList.Add(func);
		arrayList.Add(param);
		ArrayList szParam = arrayList;
		fUIManager.GetInstance().ShowWin("ShopBuyItemUI", NetMsg.UITRANSFROM.GameUI, LoadBuyItemUIOk, szParam);
	}

	private void LoadBuyItemUIOk(string sUI, GameObject UIObj, object szParam)
	{
		if (ShopBuyItemUICon.inst != null)
		{
			ShopBuyItemUICon.inst.SetData((ArrayList)szParam);
		}
	}

	private void LoadBuyUiOk(string sUI, GameObject ob, object szParam)
	{
		ArrayList arrayList = (ArrayList)(szParam as ArrayList).Clone();
		int nType = (int)arrayList[0];
		ShopData data = (ShopData)arrayList[1];
		ShopBuyItemUICon.inst.SetData(nType, data);
	}

	public void BuffItemData()
	{
		int num = 0;
		int num2 = 0;
		BuffDataList.Clear();
		int count = PlayerDataManager.getInstance().HUserData.m_szShopItemBuff.Count;
		for (num = 0; num < count; num += 2)
		{
			int num3 = (int)PlayerDataManager.getInstance().HUserData.m_szShopItemBuff[num];
			ArrayList arrayList = (ArrayList)PlayerDataManager.getInstance().HUserData.m_szShopItemBuff[num + 1];
			int count2 = arrayList.Count;
			List<ItemBuffData> list = ((!BuffDataList.ContainsKey(num3)) ? new List<ItemBuffData>() : BuffDataList[num3]);
			for (num2 = 0; num2 < count2; num2 += 3)
			{
				string sEndTime = arrayList[num2 + 1].ToString();
				if (Fun.GetEndCDTime(sEndTime) > 0)
				{
					ItemBuffData itemBuffData = new ItemBuffData();
					itemBuffData.sId = num3 + "|" + arrayList[num2].ToString();
					itemBuffData.nType = num3;
					itemBuffData.nBeiShu = int.Parse(arrayList[num2].ToString());
					itemBuffData.sEndTime = sEndTime;
					itemBuffData.pItem = fGameManager.mloadConfig.AllItemData[(int)arrayList[num2 + 2]];
					ItemBuffData item = itemBuffData;
					list.Add(item);
				}
			}
			if (!BuffDataList.ContainsKey(num3))
			{
				if (list.Count > 0)
				{
					BuffDataList.Add(num3, list);
				}
			}
			else
			{
				BuffDataList[num3] = list;
			}
		}
	}

	public static int onGetPrice(ItemData pItemData, int nType)
	{
		int num = 0;
		int num2 = 0;
		ItemData itemData = null;
		if (pItemData.m_nType != 20)
		{
			if (nType == 1)
			{
				return pItemData.m_nGlodPrice;
			}
			return pItemData.m_nDiamondPrice;
		}
		int count = pItemData.m_szChildItem.Count;
		for (int i = 0; i < count; i++)
		{
			ArrayList arrayList = (ArrayList)pItemData.m_szChildItem[i];
			int key = (int)arrayList[0];
			itemData = fGameManager.mloadConfig.AllItemData[key];
			if (OnGetHeroHaveEquipOpen(itemData) == 1)
			{
				num += (int)arrayList[1];
				num2 += (int)arrayList[2];
			}
		}
		switch (nType)
		{
		case 3:
		{
			int num3 = pItemData.m_nGlodPrice - num2;
			if (num3 <= 0)
			{
				num3 = pItemData.m_nDiamondPrice - num;
			}
			return num3;
		}
		case 1:
			return pItemData.m_nGlodPrice - num2;
		default:
			return pItemData.m_nDiamondPrice - num;
		}
	}

	public static int OnGetHeroHaveEquipOpen(ItemData pData)
	{
		int num = 0;
		int nHeroId = pData.m_nHeroId;
		num = pData.m_nType;
		switch (num)
		{
		case 3:
		{
			OpenHeroData oneHeroData = HeroDataManager.GetInstance().GetOneHeroData(nHeroId);
			if (oneHeroData != null && oneHeroData.nOpenState > 1)
			{
				return 1;
			}
			return 0;
		}
		case 4:
		case 5:
		case 6:
		case 7:
		{
			int nTypeId = pData.m_nTypeId;
			num = GetHeroEquipType(num);
			if (HeroDataManager.GetInstance().GetHeroEquipOpen(nHeroId, num, nTypeId) > 1)
			{
				return 1;
			}
			return 0;
		}
		default:
			return 0;
		}
	}

	public static int GetHeroEquipType(int nItemType)
	{
		int result = 0;
		switch (nItemType)
		{
		case 4:
			result = 1;
			break;
		case 5:
			result = 3;
			break;
		case 6:
			result = 2;
			break;
		case 7:
			result = 4;
			break;
		}
		return result;
	}

	public static string GiveType(int nType)
	{
		string empty = string.Empty;
		return nType switch
		{
			1 => Language.GetLang(39512), 
			2 => Language.GetLang(39513), 
			3 => Language.GetLang(39514), 
			4 => Language.GetLang(39515), 
			5 => Language.GetLang(39516), 
			6 => Language.GetLang(39517), 
			7 => Language.GetLang(39518), 
			8 => Language.GetLang(39519), 
			9 => Language.GetLang(39520), 
			10 => Language.GetLang(39521), 
			11 => Language.GetLang(39522), 
			12 => Language.GetLang(39523), 
			13 => Language.GetLang(39524), 
			14 => Language.GetLang(39525), 
			_ => string.Empty, 
		};
	}

	public static string GetIcoPath(int nType)
	{
		string empty = string.Empty;
		switch (nType)
		{
		case 3:
		case 4:
			return "herounlock/skin/{0}.txt";
		case 5:
			return "herounlock/emotion/{0}.txt";
		case 6:
			return "herounlock/weapon/{0}.txt";
		case 7:
			return "herounlock/pose/{0}.txt";
		case 15:
			return "userface/{0}.txt";
		case 8:
			return "painticon/{0}.txt";
		default:
			return "ItemIco/{0}.txt";
		}
	}

	public void OnInitShopData(ShopData data)
	{
		if (data.m_nIsTuiJian == 1)
		{
			if (!AllShopItemData.ContainsKey(1))
			{
				AllShopItemData[1] = new List<ShopData>();
			}
			AllShopItemData[1].Add(data);
		}
		if (data.m_nTitle != 0)
		{
			if (!AllShopItemData.ContainsKey(data.m_nTitle + 1))
			{
				AllShopItemData[data.m_nTitle + 1] = new List<ShopData>();
			}
			AllShopItemData[data.m_nTitle + 1].Add(data);
		}
	}

	public Dictionary<int, List<ShopData>> GetAllShop()
	{
		return AllShopItemData;
	}

	public void OnShopGiveUserItem(ArrayList szUser, int nShopId)
	{
		m_sGiceSelectUserName = szUser[0].ToString();
		int num = PlayerDataManager.getInstance().HUserData.m_szFriendData.IndexOf(m_sGiceSelectUserName);
		if (num != -1)
		{
			ArrayList arrayList = (ArrayList)PlayerDataManager.getInstance().HUserData.m_szFriendData[num + 1];
			m_nGiveSelectCid = (int)arrayList[0];
			if (fGameManager.mloadConfig.AllShopData.ContainsKey(nShopId))
			{
				ShopData value = fGameManager.mloadConfig.AllShopData[nShopId];
				fUIManager.GetInstance().ShowWin("ShopBuyItemUI", NetMsg.UITRANSFROM.GameUI, LoadBuyUiOk, new ArrayList { 2, value });
			}
		}
	}
}
