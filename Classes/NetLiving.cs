using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetLiving : NetObj
{
	public delegate void ChangeCameraStateEnd(object objParam);

	private ChangeCameraStateEnd changeCameraStateEndFun;

	public PublicInfo publicInfo;

	public CPlayerSkill heroSkill;

	private int _FpsOrTps = 2;

	public int SyncCount;

	public int InJiDi;

	public float jiDiTimeOut;

	private Npc_Handle _Npc_Handle_Component;

	public bool playerHaveCreate;

	public HeroData heroData;

	public int loadID;

	public CPlayerSound playerSound;

	public bool netinitok;

	public RaycastHit[] mubiaoPointHit = new RaycastHit[3];

	public Vector3[] mubiaoPoint = new Vector3[3];

	public GameObject[] hitGamaObj = new GameObject[3];

	public Vector3 mubiaoUp;

	public CMeshRenderBianSe renderBianSe;

	public CMeshRenderBianSe FPSrenderBianSe;

	public CPlayerDazhao playerDazhao;

	public CScreenTarget screentarget;

	public CAiming aimSystem;

	public HeroBase heroBase;

	public GameObject UserControl;

	public GameObject userModelFps;

	public RuntimeAnimatorController userAnimatorFps;

	public GameObject userModelTps;

	public RuntimeAnimatorController userAnimatorTps;

	public GameObject FindMubiaoTarget;

	public GameObject playerTarget;

	public TBCharAnimationPlay tCharAnimationFps;

	public TBCharAnimationThirdIK tCharAnimationTps;

	public Dictionary<string, CAnimatorParm> animatorParmObject = new Dictionary<string, CAnimatorParm>();

	public TBCharacterThird tChar;

	public TBUserControl charMove;

	public bool canControl = true;

	private Vector3 _userCore;

	public Vector3 _userCoreAdd = new Vector3(0f, 0.1f, 0f);

	public GameObject _playerSoundContainer;

	public GameObject _playerEffectContainer;

	public GameObject _playerRootEffectContainer;

	private Vector3 _userCenter;

	public Vector3 _userCenterAdd = new Vector3(0f, 1.1f, 0f);

	private Transform _userHeadTransform;

	private Transform _userSpine;

	private Transform _userBip;

	public float disCameraNow;

	public float disNow = 10f;

	public PlayerCommon playerCommon;

	private GameObject _thisModel;

	public GameObject userRoot;

	public GameObject defaultMesh;

	public Collider defaultCollider;

	public Rigidbody defaultRigidbody;

	public bool RollDead;

	public Collider bodyCollider;

	public Rigidbody bodyRigidbody;

	public string modelName;

	public bool canKill = true;

	public int nForce;

	public Vector3 forceV3;

	public float forceMax;

	public bool isDead;

	public int deadNo;

	public bool isInitDead;

	public CWeaponControl wc;

	private bool _needSendToServer;

	public SkillInfo skillInfo;

	public string modelUrl;

	public DateTime livingDamageDate;

	public CHeroRender tpsRender;

	public CHeroRender fpsRender;

	public Dictionary<string, GameObject> colliderCankill = new Dictionary<string, GameObject>();

	public ArrayList rigidbodyAll = new ArrayList();

	public Vector3 forceDamage;

	public int nHuDongState;

	public bool HuDongChangeCameraIng;

	public CHitReaction hitReaction;

	public bool haveDestroy;

	public DateTime OnReviveTime;

	public buffIt playerBuffIt;

	public effectMe playerEffectBase;

	public zhunxingBase playerZhunxingMe;

	public bool mModelTopObjbool = true;

	public GameObject oGameUISignObj;

	public NewPlayerTopUICon newplayercon;

	public Dictionary<string, CAData> cAnimationData;

	public DateTime FlyShileldBuffTime = DateTime.MinValue;

	private Transform _camTarget;

	protected Transform _UserHeadTarget;

	private ArrayList _Stroke_Material_Array;

	private List<Renderer> _Stroke_Material_Object_Array;

	private Dictionary<string, List<Npc_Entity>> _Adhere_Child_Object_Data;

	private Hero_Message _Hero_Message;

	private Hero_Message_Handle _Hero_Message_Handle;

	private List<Renderer> szHongwaiMat;

	private List<Renderer> szFuhuoMat = new List<Renderer>();

	private bool _heroInvi;

	private bool _bePlayActive = true;

	private bool _beSuperSkill;

	public Dictionary<int, SkillBase> skillEffectDict = new Dictionary<int, SkillBase>();

	private NetLiving _GameAttackPlayer;

	public int FpsOrTps
	{
		get
		{
			return _FpsOrTps;
		}
		set
		{
			_FpsOrTps = value;
		}
	}

	public Npc_Handle Npc_Handle_Component
	{
		get
		{
			if (_Npc_Handle_Component == null)
			{
				_Npc_Handle_Component = UserControl.GetComponent<Npc_Handle>();
				if (_Npc_Handle_Component == null)
				{
					_Npc_Handle_Component = UserControl.AddComponent<Npc_Handle>();
				}
				_Npc_Handle_Component.Hero_Player_Component = this;
			}
			return _Npc_Handle_Component;
		}
		set
		{
			_Npc_Handle_Component = value;
		}
	}

	public bool CanHuDong
	{
		get
		{
			if (nHuDongState >= 50 && nHuDongState < 200)
			{
				return false;
			}
			return true;
		}
	}

	public Transform userHeadTransform
	{
		get
		{
			return _userHeadTransform;
		}
		set
		{
			_userHeadTransform = value;
		}
	}

	public Transform userSpine
	{
		get
		{
			return _userBip;
		}
		set
		{
			_userBip = value;
		}
	}

	public Transform userBip
	{
		get
		{
			return _userSpine;
		}
		set
		{
			_userSpine = value;
		}
	}

	public virtual Transform camTarget
	{
		get
		{
			return _camTarget;
		}
		set
		{
			_camTarget = value;
		}
	}

	public virtual Transform UserHeadTarget
	{
		get
		{
			return _UserHeadTarget;
		}
		set
		{
			_UserHeadTarget = value;
		}
	}

	public virtual Vector3 userHead
	{
		get
		{
			if (_userHeadTransform == null)
			{
				return userCore;
			}
			return _userHeadTransform.position;
		}
	}

	public virtual Vector3 userCore => playerCommon.pos + _userCoreAdd;

	public virtual Vector3 userCenter => thisModel.transform.position + _userCenterAdd;

	public ArrayList Stroke_Material_Array
	{
		get
		{
			if (_Stroke_Material_Array == null)
			{
				_Stroke_Material_Array = new ArrayList();
			}
			return _Stroke_Material_Array;
		}
		set
		{
			_Stroke_Material_Array = value;
		}
	}

	public List<Renderer> Stroke_Material_Object_Array
	{
		get
		{
			if (_Stroke_Material_Object_Array == null)
			{
				_Stroke_Material_Object_Array = new List<Renderer>();
			}
			return _Stroke_Material_Object_Array;
		}
		set
		{
			_Stroke_Material_Object_Array = value;
		}
	}

	public Dictionary<string, List<Npc_Entity>> Adhere_Child_Object_Data
	{
		get
		{
			if (_Adhere_Child_Object_Data == null)
			{
				_Adhere_Child_Object_Data = new Dictionary<string, List<Npc_Entity>>();
			}
			return _Adhere_Child_Object_Data;
		}
		set
		{
			_Adhere_Child_Object_Data = value;
		}
	}

	public Hero_Message Hero_Message
	{
		get
		{
			if (_Hero_Message == null)
			{
				_Hero_Message = new Hero_Message();
			}
			return _Hero_Message;
		}
		set
		{
			_Hero_Message = value;
		}
	}

	public Hero_Message_Handle Hero_Message_Handle
	{
		get
		{
			if (_Hero_Message_Handle == null)
			{
				_Hero_Message_Handle = new Hero_Message_Handle();
			}
			return _Hero_Message_Handle;
		}
		set
		{
			_Hero_Message_Handle = value;
		}
	}

	public List<Renderer> SzHongwaiMat
	{
		get
		{
			return szHongwaiMat;
		}
		set
		{
			szHongwaiMat = value;
		}
	}

	public List<Renderer> SzFuhuoMat
	{
		get
		{
			return szFuhuoMat;
		}
		set
		{
			szFuhuoMat = value;
		}
	}

	public virtual GameObject thisModel
	{
		get
		{
			return _thisModel;
		}
		set
		{
			_thisModel = value;
		}
	}

	public virtual bool needSendToServer
	{
		get
		{
			return _needSendToServer;
		}
		set
		{
			_needSendToServer = value;
		}
	}

	public bool heroInvi
	{
		get
		{
			return _heroInvi;
		}
		set
		{
			_heroInvi = value;
		}
	}

	public bool bePlayActive
	{
		get
		{
			return _bePlayActive;
		}
		set
		{
			_bePlayActive = value;
		}
	}

	public bool beSuperSkill
	{
		get
		{
			return _beSuperSkill;
		}
		set
		{
			_beSuperSkill = value;
		}
	}

	public NetLiving GameAttackPlayer
	{
		get
		{
			return _GameAttackPlayer;
		}
		set
		{
			_GameAttackPlayer = value;
		}
	}

	public Vector3 getMubiaoUp => mubiaoUp;

	public void SetGameUiSignObj(bool mbool)
	{
		mModelTopObjbool = mbool;
	}

	protected virtual void setHeroForce()
	{
	}

	protected virtual void InitPlayerInfo(ArrayList msg, ArrayList msg2, bool isNullNetplayer = false)
	{
		if (playerCommon == null)
		{
			playerCommon = new PlayerCommon();
		}
		playerCommon.InitBase((ArrayList)msg[0]);
		InJiDi = 0;
		setHeroForce();
		nForce = playerCommon.m_nShili;
		loadID = playerCommon.nLoadID;
		playerCommon.isNullObj = isNullNetplayer;
		playerCommon.InitBattleAttr((ArrayList)msg[1]);
		playerCommon.InitScn((ArrayList)msg[2]);
		playerCommon.InitBuffInfo((ArrayList)msg[3]);
		SetAnimatorServerData((ArrayList)msg[4]);
		playerCommon.Prerogative_Class.Initialize_Data((ArrayList)msg[5]);
		playerCommon.aryHeroSpecialData = (ArrayList)msg[6];
		playerCommon.m_szGeneData = (ArrayList)msg[7];
		playerCommon.m_nPlayerState = (int)msg2[0];
		isDead = (int)msg2[0] == 0;
		if ((int)msg2[1] == 0)
		{
			playerCommon.posCreate = playerCommon.pos;
		}
		ArrayList arrayList = (ArrayList)msg2[2];
		if (arrayList.Count >= 2)
		{
			playerCommon.aryBulletCartridgeID = (ArrayList)arrayList[0];
			playerCommon.aryBulletGemData = (ArrayList)arrayList[1];
			playerCommon.aryCartridgePublicNow = (ArrayList)arrayList[2];
		}
		playerCommon.m_nHeroNo = (int)msg2[3];
		playerCommon.aryheroDazhao = (ArrayList)msg2[4];
		playerCommon.arySkillServerData = (ArrayList)msg2[5];
		OnSuperData((ArrayList)msg2[6]);
		playerCommon.aryWarData = (ArrayList)msg2[7];
		if (isMainPlayer)
		{
			HeroDataManager.GetInstance().InitOpenHeroData(playerCommon.m_szHeroBaseData);
		}
		if (fGameManager.mloadConfig.AllHeroList.ContainsKey(playerCommon.m_nModelIndex))
		{
			heroData = fGameManager.mloadConfig.AllHeroList[playerCommon.m_nModelIndex];
		}
	}

	public void Open_Or_Close_Stroke_Material(bool _State)
	{
		if (GameRoot.inst.Setting_FPS.GM_State)
		{
			_State = false;
		}
		int num = 0;
		Renderer renderer = null;
		for (num = 0; num < Stroke_Material_Object_Array.Count; num++)
		{
			renderer = Stroke_Material_Object_Array[num];
			if (!(renderer == null) && !(renderer.gameObject == null))
			{
				renderer.gameObject.SetActive(_State);
			}
		}
	}

	public void OnSuperData(ArrayList data)
	{
		if (data.Count != 0)
		{
			int num = (int)data[0];
			if (playerCommon.m_nShiliServer == num)
			{
				playerCommon.initSuperData(data);
			}
		}
	}

	private void SetAnimatorServerData(ArrayList parm)
	{
		animatorParmObject = new Dictionary<string, CAnimatorParm>();
		for (int i = 0; i < parm.Count; i++)
		{
			ArrayList aryParam = (ArrayList)parm[i];
			UpdateAnimatorParm(aryParam);
		}
	}

	public void UpdateAnimatorParm(ArrayList aryParam)
	{
		ArrayList arrayList = (ArrayList)aryParam[0];
		if (!animatorParmObject.ContainsKey((string)arrayList[0]))
		{
			CAnimatorParm cAnimatorParm = new CAnimatorParm();
			cAnimatorParm.ani = (string)arrayList[0];
			cAnimatorParm.type = (int)arrayList[1];
			cAnimatorParm.parm = arrayList[2];
			cAnimatorParm.isstate = (int)aryParam[1];
			animatorParmObject.Add(cAnimatorParm.ani, cAnimatorParm);
		}
		else
		{
			CAnimatorParm cAnimatorParm2 = animatorParmObject[(string)arrayList[0]];
			cAnimatorParm2.ani = (string)arrayList[0];
			cAnimatorParm2.type = (int)arrayList[1];
			cAnimatorParm2.parm = arrayList[2];
			cAnimatorParm2.isstate = (int)aryParam[1];
		}
	}

	public void Add_Adhere_Child_Object_Data(string _Collider_Name, Npc_Entity _Entity)
	{
		if (!Adhere_Child_Object_Data.ContainsKey(_Collider_Name))
		{
			Adhere_Child_Object_Data.Add(_Collider_Name, new List<Npc_Entity>());
		}
		Adhere_Child_Object_Data[_Collider_Name].Add(_Entity);
	}

	public virtual void showRoot(bool bShow)
	{
		if (userRoot == null)
		{
			return;
		}
		if (bShow)
		{
			if (!userRoot.activeSelf)
			{
				userRoot.SetActive(bShow);
			}
		}
		else if (userRoot.activeSelf)
		{
			userRoot.SetActive(bShow);
		}
	}

	public virtual void PlayerSelect(ArrayList aryNetInfo)
	{
	}

	public virtual int getAttackForce()
	{
		return nForce;
	}

	public virtual void HaveDamage(ArrayList szDamage, ArrayList szHp)
	{
		if (hitReaction != null && szHp.Count > 0)
		{
			int num = (int)szDamage[6];
			ArrayList arrayList = (ArrayList)szDamage[1];
			if (arrayList.Count > 1)
			{
				forceDamage = new Vector3((float)(int)arrayList[0] * 0.01f, (float)(int)arrayList[1] * 0.01f, (float)(int)arrayList[2] * 0.01f);
			}
			if (arrayList.Count > 0 && num == 0)
			{
				Vector3 pos = forceDamage;
				hitReaction.Hit(pos);
			}
		}
		if ((int)szDamage[3] == fGameManager.GetInstance().getPlayer().getNetid() && szHp.Count > 7)
		{
			ArrayList arrayList2 = (ArrayList)szHp[7];
			if ((int)arrayList2[0] > 0)
			{
				HeroPlayer player = fGameManager.GetInstance().getPlayer();
				player.playerCommon.negativePlay_Status = 0f;
				((HeroBaseMe)player.heroBase).NegativeWarning_NoFireState = false;
			}
		}
		SetHp(szHp);
		livingDamageDate = Fun.Now;
		if (heroBase != null)
		{
			heroBase.beDamage(szDamage, szHp);
		}
		int nNetID = (int)szDamage[3];
		NetLiving netLiving = (NetLiving)GameRoot.SceneSocket.unFsorket.GetNetObj(nNetID);
		int num2 = (int)szDamage[13];
		int _launcherNo = (int)szDamage[14];
		if (num2 > 0 && netLiving != null && netLiving.wc != null)
		{
			netLiving.wc.damageHitTalk(num2, _launcherNo);
		}
	}

	public virtual void InitUserControlScript()
	{
		heroSkill = userRoot.AddComponent<CPlayerSkill>();
		heroSkill.InitPSkills(this);
		SkillDataUpdate(31101, playerCommon.arySkillServerData);
	}

	public virtual void SetHp(ArrayList szHp)
	{
		if (szHp.Count >= 1 && playerCommon != null)
		{
			playerCommon.m_nHp = (int)szHp[0];
			playerCommon.m_nMaxHp = (int)szHp[1];
			playerCommon.m_nShield = (int)szHp[2];
			playerCommon.m_nMaxShield = (int)szHp[3];
			playerCommon.m_nArmor = (int)szHp[4];
			playerCommon.m_nMaxArmor = (int)szHp[5];
			playerCommon.m_nSpecialHp = (int)szHp[6];
			playerCommon.m_nHpEffData = (ArrayList)szHp[7];
			playerCommon.m_nHpEffType = (int)szHp[8];
			playerCommon.m_nHpEffReason = (int)szHp[9];
		}
	}

	public virtual void Hurt(int _Hp)
	{
		playerCommon.m_nHp = _Hp;
	}

	public virtual void Have_Shield_Damge(int _Value)
	{
		playerCommon.m_nShield = _Value;
	}

	public virtual bool GetAnimatorBool(string ani)
	{
		return false;
	}

	public virtual float GetAnimatorFloat(string ani)
	{
		return -999f;
	}

	public virtual int GetAnimatorInteger(string ani)
	{
		return -999;
	}

	public virtual void DamageMsgToServer(NetLiving player, ArrayList ary)
	{
	}

	public virtual void SendMsgToServer(int nNetID, ArrayList szNetMsg)
	{
		TosFun("SendMsgToServer", nNetID, szNetMsg);
	}

	public virtual void SendMessageToServer(int nNetID, ArrayList szNetMsg)
	{
		TosFun("SendMsgToServer", nNetID, szNetMsg);
	}

	public virtual void SendSkillParms(ArrayList list)
	{
	}

	public virtual void ChangeWeaponGroup(int xingtai)
	{
	}

	public virtual void ChangeWeaponGroupUpdate(ArrayList data)
	{
		if (wc != null)
		{
			playerCommon.m_nWeaponGroup = (int)data[0];
			wc.SwitchWeaponGroup(playerCommon.m_nWeaponGroup);
		}
		if (heroBase != null)
		{
			heroBase.ChangeWeaponGroup(playerCommon.m_nWeaponGroup);
		}
	}

	public virtual void XingTaiGroup(int xingtai)
	{
	}

	public virtual void XingTaiGroupUpdate(ArrayList data)
	{
	}

	public virtual void SetAnimator(string ani, int type, object parm, int sendtype = 1)
	{
	}

	public virtual void SetAnimatorUpdate(string ani, int type, object parm)
	{
	}

	protected virtual void ModeLoadOK()
	{
		netinitok = true;
	}

	protected virtual void NetLivingCreateFinish()
	{
		CFilmManager.Instance.CheckFilmNetLivingState(this);
	}

	public GameObject getCanKillCollider(string name)
	{
		if (colliderCankill.ContainsKey(name))
		{
			return colliderCankill[name];
		}
		if (!name.Contains("defaultMesh"))
		{
			Debug.LogError($"colliderCankill hai 没初始化?找不到{name}");
		}
		return defaultMesh;
	}

	public void InitHeroWeapon(int _index)
	{
		bool flag = true;
		if (wc != null)
		{
			flag = false;
			if (needSendToServer && wc.GetType() == typeof(CWeaponControlIt))
			{
				UnityEngine.Object.Destroy(userRoot.GetComponent<CWeaponControlIt>());
				wc = userRoot.AddComponent<CWeaponControlMe>();
				flag = true;
			}
		}
		else if (needSendToServer)
		{
			wc = userRoot.AddComponent<CWeaponControlMe>();
		}
		else
		{
			wc = userRoot.AddComponent<CWeaponControlIt>();
		}
		int num = 0;
		int num2 = 0;
		Transform[] array = null;
		Transform[] array2 = null;
		Transform[] array3 = null;
		if (!fGameManager.mloadConfig.WeaponXmlData.ContainsKey(_index))
		{
			Debug.LogError($"注意:{userRoot.name}这里没有这个英雄的武器信息:{_index}");
		}
		WeaponData weaponData = fGameManager.mloadConfig.WeaponXmlData[_index];
		if (flag)
		{
			wc.SetupWeapon(this, weaponData, weaponData.hitratesub, weaponData.cartridgepublic);
		}
		for (num = 0; num < weaponData.weaponList.Count; num++)
		{
			XMLWeapon xMLWeapon = (XMLWeapon)weaponData.weaponList[num];
			array2 = new Transform[xMLWeapon.muzzlename.Count];
			array3 = new Transform[xMLWeapon.muzzlename.Count];
			if (userModelFps != null)
			{
				for (num2 = 0; num2 < xMLWeapon.muzzlename.Count; num2++)
				{
					Transform transform = Fun.FindGameObjectChild(userModelFps, xMLWeapon.muzzlename[num2].ToString(), findhide: true);
					array2[num2] = transform;
				}
			}
			for (num2 = 0; num2 < xMLWeapon.muzzlename.Count; num2++)
			{
				Transform transform2 = Fun.FindGameObjectChild(userModelTps, xMLWeapon.muzzlename[num2].ToString(), findhide: true);
				array3[num2] = transform2;
			}
			array = ((FpsOrTps != 1) ? array3 : array2);
			if (flag)
			{
				wc.CreateWeaponControl(this, xMLWeapon, array, array2, array3);
			}
			else
			{
				wc.replaceMuzzlePoint(xMLWeapon.shootname, array);
			}
		}
		if (flag)
		{
			wc.InitBulletCartridge(playerCommon.aryBulletCartridgeID, playerCommon.aryCartridgePublicNow);
			wc.InitBulletGem(playerCommon.aryBulletGemData);
			wc.SwitchWeaponGroup(playerCommon.m_nWeaponGroup);
			if (gameuiCon.inst != null && CFilmManager.Instance.filmParentNetId(this) == getNetid() && netobject_type == 1)
			{
				gameuiCon.inst.NewMainHeroSkill.OnChangeWeaponGroup(this);
			}
		}
	}

	public virtual void CB(int weaponName, int launcherNo, string muzzleName, int bullId, int bullettype, ArrayList born, ArrayList target, ArrayList parm, int numberBullet, int _cartridge, int _loadid)
	{
		if (_loadid == loadID && !(wc == null) && !haveDestroy && playerHaveCreate && (isCopy || !CFilmManager.Instance.playing))
		{
			int num = 0;
			string targetBodyName = string.Empty;
			Vector3 fromPoint = new Vector3((float)(int)born[0] / 100f, (float)(int)born[1] / 100f, (float)(int)born[2] / 100f);
			Vector3 targetPoint = new Vector3((float)(int)target[0] / 100f, (float)(int)target[1] / 100f, (float)(int)target[2] / 100f);
			if (bullettype == 4 || bullettype == 6)
			{
				num = (int)parm[0];
				targetBodyName = (string)parm[1];
			}
			((CWeaponControlIt)wc).BulletNumberChange(weaponName, launcherNo, numberBullet);
			((CWeaponControlIt)wc).WeaponFire(weaponName, launcherNo, "0", muzzleName, fromPoint, targetPoint, num, bullId, targetBodyName, parm);
		}
	}

	public virtual void CBP(int weaponName, int launcherNo, string muzzleName, int bullId, int x, int y, int z)
	{
		if (!(wc == null))
		{
			((CWeaponControlIt)wc).BulletPostionUpdate(weaponName, launcherNo, muzzleName, bullId, x, y, z);
		}
	}

	public virtual void CB_READY(int launcherName, int stat, int time1, int needTime)
	{
		if (!(wc == null))
		{
			if (stat == 1)
			{
				((CWeaponControlIt)wc).WeaponFireFullReady(launcherName, time1, needTime);
			}
			else
			{
				((CWeaponControlIt)wc).WeaponFireFullCancel(launcherName);
			}
		}
	}

	public virtual void CW(ArrayList data)
	{
		CBulletIt.boomUpdate(data);
	}

	public virtual void SkillDo(ArrayList parm, ArrayList parm2)
	{
	}

	public virtual void continueInit()
	{
	}

	public virtual void OnDeath(int _attackId, int o, ArrayList forcev3, int forcemax, int weaponName, int launcherName, int m_nIsSupperKill, ArrayList m_szCanYuXiaoMie, int nDeadType, ArrayList _warData)
	{
		int num = 0;
		isDead = true;
		DeadCameraLookAtObject(_attackId);
		NetLiving netLiving = (NetLiving)GameRoot.SceneSocket.unFsorket.GetNetObj(_attackId);
		HeroPlayer player = fGameManager.GetInstance().getPlayer();
		NetLiving netLiving2 = null;
		if (netLiving != null)
		{
			playerCommon.m_nDeathAttackNetType = netLiving.netobject_type;
		}
		num = ((netLiving == null || netLiving.bePlayer) ? _attackId : ((Npc_Entity)netLiving).Master_ID);
		netLiving2 = (NetLiving)GameRoot.SceneSocket.unFsorket.GetNetObj(num);
		if (_warData != null && _warData.Count > 0 && !isCopy)
		{
			NetLiving netLiving3 = ((netLiving == null || netLiving.bePlayer) ? netLiving : netLiving2);
			if (netobject_type != 2)
			{
				playerCommon.aryWarData = (ArrayList)_warData[0];
			}
			if (netLiving3 != null)
			{
				netLiving3.playerCommon.aryWarData = (ArrayList)_warData[1];
				if (MatchManager.GetInstance().m_pFbData.nType == 11 && netobject_type != 2)
				{
					WarPersonManager.Instance.Killed(netLiving3, this);
				}
			}
		}
		if (netLiving2 != null && nForce != netLiving2.nForce && (netobject_type == 1 || (netobject_type == 2 && MatchManager.GetInstance().m_pFbData.nType == 6) || netobject_type == 6))
		{
			netLiving2.playerCommon.OnAddKillCount();
		}
		int num2 = player.getNetid();
		if ((_attackId == num2 || getNetid() == num2) && _attackId != getNetid() && netLiving != null && netLiving.wc != null)
		{
			netLiving.wc.DeadSound(weaponName, launcherName);
		}
		int num3 = 0;
		int num4 = 0;
		if (nForce != player.nForce && (netobject_type == 1 || (netobject_type == 2 && MatchManager.GetInstance().m_pFbData.nType == 6) || netobject_type == 6))
		{
			if (num == num2 && !isCopy)
			{
				num3 = player.playerCommon.m_nKillCount;
				num4 = player.heroBase.UnBreakableKillCount();
				if (num3 > 1)
				{
					((CPlayerSoundMe)player.playerSound).PlayMultiKillSound(num3 - 2);
				}
				if (num4 != 0 && num4 % 5 == 0)
				{
					((CPlayerSoundMe)player.playerSound).PlayUnbreakbleKillSound();
				}
			}
			if (netLiving != null && CheckAliveTemates(netLiving) == 0 && netLiving.nForce == player.nForce)
			{
				((CPlayerSoundMe)player.playerSound).PlayAcedSound();
				num3 = 100;
			}
			if (num3 > 0 && player.playerZhunxingMe != null && !isCopy && MatchManager.GetInstance().m_nMatchType != 4)
			{
				player.playerZhunxingMe.OnLianShaEffect(num3);
				if (MatchManager.GetInstance().m_nMatchType == 3)
				{
					KingTrainManager.GetInstance().OnLianSha(num3);
				}
			}
		}
		if (gameuiCon.inst != null && !isCopy && MatchManager.GetInstance().m_nMatchType != 3)
		{
			gameuiCon.inst.mainMsgUI.ShowHintMsg(_attackId, getNetid());
			OnCanYuKillMsg(m_szCanYuXiaoMie, _attackId, getNetid());
		}
		Clear_Adhere_Npc();
	}

	public void Clear_Adhere_Npc(string _Key_Name)
	{
		List<Npc_Entity> list = null;
		Npc_Entity npc_Entity = null;
		int num = 0;
		List<string> list2 = new List<string>(Adhere_Child_Object_Data.Keys);
		if (!Adhere_Child_Object_Data.ContainsKey(_Key_Name))
		{
			return;
		}
		list = Adhere_Child_Object_Data[_Key_Name];
		for (num = 0; num < list.Count; num++)
		{
			npc_Entity = list[num];
			if (!(npc_Entity.UserControl == null) && !(npc_Entity.thisModel == null))
			{
				npc_Entity.UserControl.transform.parent = npc_Entity.Container.transform;
				Fun.Change_Collider(npc_Entity.thisModel, _State: true);
			}
		}
		Adhere_Child_Object_Data.Remove(_Key_Name);
	}

	public void Clear_Adhere_Npc()
	{
		List<string> list = null;
		int num = 0;
		list = new List<string>(Adhere_Child_Object_Data.Keys);
		for (num = 0; num < list.Count; num++)
		{
			Clear_Adhere_Npc(list[num]);
		}
	}

	private int CheckAliveTemates(NetLiving attacker)
	{
		if (attacker == null)
		{
			return 1;
		}
		int num = 0;
		Dictionary<int, GamePlayer> dictionary = null;
		dictionary = ((attacker.playerCommon.m_nShili != 1) ? User_Data_Handle.Get_User_Data(1) : User_Data_Handle.Get_User_Data(2));
		foreach (int key in dictionary.Keys)
		{
			if (!dictionary[key].isDead)
			{
				num++;
			}
		}
		if (num == 0 && dictionary.Count >= 3)
		{
			return 0;
		}
		return 1;
	}

	private void OnCanYuKillMsg(ArrayList szKill, int attackId, int nTargetId)
	{
		if (MatchManager.GetInstance().m_pFbData.nType == 11 || MatchManager.GetInstance().m_pFbData.nType == 10)
		{
			return;
		}
		int count = szKill.Count;
		for (int i = 0; i < count; i++)
		{
			int num = (int)szKill[i];
			if (num != nTargetId)
			{
				gameuiCon.inst.mainMsgUI.OnAddKillDeadMsg(num, nTargetId);
			}
		}
	}

	private void DeadCameraLookAtObject(int _attackId)
	{
		if (!isDead)
		{
			return;
		}
		NetObj netObj = GameRoot.SceneSocket.unFsorket.GetNetObj(_attackId);
		if (netObj == null)
		{
			return;
		}
		if (netObj.netobject_type == 2)
		{
			Npc_Entity npc_Entity = (Npc_Entity)netObj;
			if (npc_Entity == null)
			{
				return;
			}
			if (npc_Entity.Master_ID < 1)
			{
				netObj = npc_Entity;
			}
			else
			{
				netObj = GameRoot.SceneSocket.unFsorket.GetNetObj(npc_Entity.Master_ID);
				if (netObj == null)
				{
					return;
				}
			}
		}
		GameAttackPlayer = (NetLiving)netObj;
	}

	public virtual void OnFightStat(int m_nFightStat, int m_nFightID)
	{
		playerCommon.m_nFightStat = m_nFightStat;
	}

	public bool PlayerCreated()
	{
		HeroPlayer player = fGameManager.GetInstance().getPlayer();
		if (player == null || player.playerCommon == null || player.playerCommon.m_sName == string.Empty)
		{
			return false;
		}
		return true;
	}

	public virtual void AddCharForce(Vector3 force)
	{
	}

	public virtual void OnPveUpDateDeadTime(int nTime)
	{
	}

	public override void OnNetDestroy()
	{
		Clear_Adhere_Npc();
		if (heroBase != null)
		{
			heroBase.OnNetDestroy();
		}
		haveDestroy = true;
		if (wc != null)
		{
			wc.NetObject = null;
		}
		CFilmManager.Instance.InsertGamePlayerFilm(GetType(), this, 'c', "OnNetDestroy", null);
	}

	public virtual Vector3 getMubiao(int layerType)
	{
		switch (layerType)
		{
		default:
			return mubiaoPoint[0];
		case 1:
			if (nForce == 1)
			{
				return mubiaoPoint[2];
			}
			return mubiaoPoint[1];
		case 2:
			if (nForce == 1)
			{
				return mubiaoPoint[1];
			}
			return mubiaoPoint[2];
		}
	}

	public GameObject getMubiaoObj(int layerType, bool justLock = false)
	{
		GameObject gameObject = null;
		switch (layerType)
		{
		default:
			if (screentarget != null && screentarget.NetTarget != null)
			{
				gameObject = screentarget.NetTarget.defaultMesh;
			}
			if (!justLock && gameObject == null)
			{
				gameObject = hitGamaObj[0];
			}
			break;
		case 1:
			if (screentarget != null && screentarget.NetTarget != null)
			{
				gameObject = screentarget.NetTarget.defaultMesh;
			}
			if (gameObject == null && !justLock)
			{
				gameObject = ((nForce != 1) ? hitGamaObj[1] : hitGamaObj[2]);
			}
			break;
		case 2:
			if (screentarget != null && screentarget.NetTarget != null)
			{
				gameObject = screentarget.NetTarget.defaultMesh;
			}
			if (gameObject == null && !justLock)
			{
				gameObject = ((nForce != 1) ? hitGamaObj[2] : hitGamaObj[1]);
			}
			break;
		}
		return gameObject;
	}

	public RaycastHit getMubiaoRayHit(int layerType)
	{
		switch (layerType)
		{
		default:
			return mubiaoPointHit[0];
		case 1:
			if (nForce == 1)
			{
				return mubiaoPointHit[2];
			}
			return mubiaoPointHit[1];
		case 2:
			if (nForce == 1)
			{
				return mubiaoPointHit[1];
			}
			return mubiaoPointHit[2];
		}
	}

	public void OnFillBullet(ArrayList data)
	{
		if (!(heroBase == null) && !(wc == null))
		{
			heroBase.BulletFilled();
			playerCommon.aryBulletCartridgeID[(int)data[1]] = (int)data[3];
			wc.fullBullet(data);
		}
	}

	public void ChangeFpsTpsState()
	{
		if (FpsOrTps == 1)
		{
			tpsRender.SetRenderMode(shadow: true);
			if (!userModelFps.activeSelf)
			{
				userModelFps.SetActive(value: true);
			}
		}
		else
		{
			tpsRender.SetRenderMode(shadow: false);
			if (fpsRender != null)
			{
				fpsRender.SetParticleSystem(shadow: false);
			}
			if (userModelFps != null && userModelFps.activeSelf)
			{
				userModelFps.SetActive(value: false);
			}
		}
		playerEffectBase.ChangeBuffEffect();
		InitHeroWeapon(playerCommon.m_nModelIndex);
		if ((isCopy || isDead) && userModelTps != null)
		{
			CHeroWeapon component = userModelTps.GetComponent<CHeroWeapon>();
			if (component != null)
			{
				component.SetWeaponParts(isshow: true);
			}
		}
	}

	protected void Get_Stroke_Material_Array()
	{
		Renderer[] array = null;
		Material[] array2 = null;
		Material material = null;
		int num = 0;
		int num2 = 0;
		Stroke_Material_Array = new ArrayList();
		Stroke_Material_Object_Array = new List<Renderer>();
		int num3 = CFilmManager.Instance.filmForce(this);
		array = userModelTps.transform.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (num = 0; num < array.Length; num++)
		{
			array2 = array[num].materials;
			for (num2 = 0; num2 < array2.Length; num2++)
			{
				material = array2[num2];
				if (!(material == null) && material.name.Contains("hongxian"))
				{
					if (num3 == playerCommon.m_nShiliServer)
					{
						UnityEngine.Object.DestroyImmediate(array[num].gameObject);
						break;
					}
					Stroke_Material_Array.Add(material);
					Stroke_Material_Object_Array.Add(array[num]);
				}
			}
		}
	}

	public virtual void setPlayerNewPos(Vector3 v3Pos)
	{
		playerCommon.pos = v3Pos;
		UserControl.transform.position = v3Pos;
	}

	public virtual bool CheckActiveStat()
	{
		return true;
	}

	public void changeCameraState(int iCameraState, ChangeCameraStateEnd callBackFun, object callBackParam)
	{
		if (!playerHaveCreate)
		{
			return;
		}
		if (CameraControl.iCameraState == iCameraState)
		{
			callBackFun?.Invoke(callBackParam);
			return;
		}
		CameraControl.Instance.ChangeCameraState(iCameraState);
		if (CameraControl.iCameraState == CameraState.FirstState)
		{
			FpsOrTps = 1;
		}
		else
		{
			FpsOrTps = 2;
		}
		ChangeFpsTpsState();
		callBackFun?.Invoke(callBackParam);
	}

	public void SkillDataUpdate(int type, ArrayList list)
	{
		bool flag = type == 31101;
		if (heroSkill == null)
		{
			return;
		}
		if (flag)
		{
			heroSkill.ClearSkill();
		}
		for (int i = 0; i < list.Count; i++)
		{
			ArrayList arrayList = (ArrayList)list[i];
			heroSkill.InitSkill((int)arrayList[0], arrayList);
		}
		if (flag)
		{
			heroSkill.SwitchSkillGroup(playerCommon.m_nXingTai);
			if (gameuiCon.inst != null && CFilmManager.Instance.filmParentNetId(this) == getNetid())
			{
				gameuiCon.inst.NewMainHeroSkill.showSkillUi(this);
			}
		}
	}

	public virtual void OnRevive(ArrayList szNetMsg)
	{
		isDead = false;
		heroBase.Revive();
	}

	protected void addZhunxingCompent()
	{
		string hzhunxingClass = heroData.hzhunxingClass;
		if (hzhunxingClass != "0")
		{
			string text = $"{hzhunxingClass}";
			Type type = Type.GetType(text);
			if (type == null)
			{
				Debug.LogError($"不存在的准星类名称:{text}");
			}
			playerZhunxingMe = (zhunxingBase)UserControl.AddComponent(type);
		}
		else
		{
			playerZhunxingMe = UserControl.AddComponent<zhunxingBase>();
		}
		playerZhunxingMe.init(this);
	}

	public virtual bool superSkill(ArrayList arr = null)
	{
		return false;
	}

	public virtual void OnStartSuperSkill(ArrayList arr = null)
	{
	}

	public virtual void SendMsgToClient(int NetID, ArrayList szNetMsg)
	{
		if (NetID == 2000)
		{
			ChatManager.GetInstance().OnHuDongNetMsg((int)szNetMsg[0], (ArrayList)szNetMsg[1]);
		}
	}

	public void ToDamage(int nPlace, int damageType, bool isdead, int nDamageValue, bool bOldDead)
	{
		if (isdead)
		{
			if (!bOldDead)
			{
				playerZhunxingMe.lastKill(nPlace);
				((CPlayerSoundMe)fGameManager.Heroplayer.playerSound).PlayJiZhongSound();
			}
			return;
		}
		switch (nPlace)
		{
		case 1:
			playerZhunxingMe.baotouHit();
			((CPlayerSoundMe)fGameManager.Heroplayer.playerSound).PlayJz_BaoTouSound();
			return;
		case 2:
			playerZhunxingMe.Shield_Hit();
			return;
		}
		if (damageType == 0)
		{
			playerZhunxingMe.bigHit();
			((CPlayerSoundMe)fGameManager.Heroplayer.playerSound).PlayJz_DaShangHaiSound();
			playerZhunxingMe.ZhunXingColor();
		}
	}

	public void SendMsgToAllClient(int nNetID, ArrayList szNetMsg)
	{
		switch (nNetID)
		{
		case 10022:
			OnRevive(szNetMsg);
			break;
		case 31000:
		{
			int num = (int)szNetMsg[0];
			ArrayList arrayList = (ArrayList)szNetMsg[1];
			switch (num)
			{
			case 31209:
				OnSuperData(arrayList);
				break;
			case 31212:
				if (heroSkill != null)
				{
					heroSkill.OnUpdateItemNum((int)arrayList[0], (int)arrayList[1]);
				}
				break;
			}
			break;
		}
		case 1030000:
			Door_Control.Get_Instantiate.Special_Door_Handle((int)szNetMsg[0], szNetMsg[1].ToString());
			Door_Control.Get_Instantiate.General_Door_Handle((int)szNetMsg[0], szNetMsg[1].ToString());
			break;
		case 51002:
			AddBuff(szNetMsg);
			break;
		case 51003:
			DeleteBuff(szNetMsg);
			break;
		case 2040000:
			Hero_Message.GuanyinHandle((int)szNetMsg[0], (ArrayList)szNetMsg[1]);
			break;
		case 50001:
			DAZHAOToClient(szNetMsg);
			break;
		case 1306:
			if (isMainPlayer)
			{
				HeroDataManager.GetInstance().OnHeroDataMsg(szNetMsg);
			}
			else
			{
				playerCommon.OnHeroDataMsg((int)szNetMsg[0], (ArrayList)szNetMsg[1]);
			}
			break;
		case 2030002:
			boradCastShawangSuper(szNetMsg);
			break;
		case 31215:
			OnRoundEndClear(szNetMsg);
			break;
		case 4010001:
			RobotAIManager.Instance.BeginRobotAIForUser((int)szNetMsg[0], (int)szNetMsg[2]);
			break;
		case 4010004:
			RobotAIManager.Instance.EndRobotAIForUser((int)szNetMsg[0]);
			break;
		case 2210001:
			LLS_FlyShieldData(szNetMsg);
			break;
		case 2010002:
			boradCastDaJiHunDun(szNetMsg);
			break;
		case 2080001:
			BlackCC(szNetMsg);
			break;
		}
	}

	public virtual void BlackCC(ArrayList szNetMsg)
	{
	}

	public virtual void AddBuff(ArrayList arrPam)
	{
	}

	public virtual void DeleteBuff(ArrayList arrPam)
	{
	}

	public virtual void DAZHAOToClient(ArrayList arrPam)
	{
	}

	public virtual void boradCastShawangSuper(ArrayList szNetMsg)
	{
	}

	public virtual void boradCastDaJiHunDun(ArrayList szNetMsg)
	{
	}

	public virtual void OnRoundEndClear(ArrayList szNetMsg)
	{
	}

	public virtual void SuperSkillUpdate(object parm)
	{
	}

	public virtual void LLS_FlyShieldData(ArrayList arrPam)
	{
	}

	public void ChangeSpeed()
	{
		float animSpeedMove = playerCommon.m_fMoveSpeed * (1f + playerCommon.buffSpeed);
		tChar.animSpeedMove = animSpeedMove;
		tChar.airSpeedMax = 5f * playerCommon.m_fJumpSpeed * (1f + playerCommon.buffSpeed);
		tChar.MoveSpeedNoneAnimation = playerCommon.m_fMoveSpeedAnimation * (1f + playerCommon.buffSpeed);
	}
}
