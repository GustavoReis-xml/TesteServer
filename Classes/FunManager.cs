using System;
using System.Collections;
using UnityEngine;

public class FunManager : MonoBehaviour
{
	private static FunManager _instance;

	private DateTime _serverLastUpdateTime = DateTime.Now;

	private float _tickEnvironment;

	private DateTime _tickTime;

	private DateTime _serverTime;

	private DateTime _serverTimeTick;

	private DateTime _getServerTimeOut;

	private float _getTimetick;

	private int _getTimeNo;

	private bool bTickInit;

	private bool bKick;

	public float XXX = 100f;

	public float XXX1 = 10f;

	public float XXX2 = 1f;

	private TimeSpan sp;

	private TimeSpan spCheck;

	private float timeScaleOut;

	private bool timeScaleKick;

	private string kickName = string.Empty;

	public static FunManager Instance
	{
		get
		{
			return _instance;
		}
		set
		{
			_instance = value;
		}
	}

	public DateTime serverTimeNow => _tickTime = _serverLastUpdateTime.AddSeconds(Time.realtimeSinceStartup - _tickEnvironment);

	public DateTime serverTime
	{
		get
		{
			return _serverTime;
		}
		set
		{
			_serverTime = value;
		}
	}

	private void Start()
	{
		Instance = this;
	}

	public void reSet()
	{
		bTickInit = false;
		bKick = false;
	}

	public void SetServerTime(string sServerTime, int no)
	{
		if (no <= 0 || (fGameManager.GetInstance().nNowScnID <= 1 && fGameManager.Heroplayer == null && !(Time.realtimeSinceStartup > _getTimetick) && _getTimeNo == no))
		{
			_serverLastUpdateTime = Convert.ToDateTime(sServerTime);
			_serverTime = _serverLastUpdateTime;
			_tickEnvironment = Time.realtimeSinceStartup;
			_serverTimeTick = DateTime.Now;
			_getServerTimeOut = _serverTime.AddDays(2.0);
			bTickInit = true;
		}
	}

	private void checkOut()
	{
	}

	private void FixedUpdate()
	{
		if (fGameManager.Heroplayer != null)
		{
			if (timeScaleKick && timeScaleOut < Time.time)
			{
				timeScaleOut = Time.time + 30f + UnityEngine.Random.value * 30f;
				Instance.Send(fGameManager.Heroplayer, "156", $"时间缩放出现异常:{kickName}");
				fGameManager.GetInstance().OnLostTip(Language.GetLang(1500));
				checkOut();
				return;
			}
			if (!timeScaleKick && (Time.timeScale > 1.02f || Time.timeScale < 0.98f))
			{
				timeScaleKick = true;
				kickName = Time.timeScale.ToString("F3");
				timeScaleOut = Time.time + 2f + UnityEngine.Random.value * 3f;
				return;
			}
		}
		if (!bTickInit)
		{
			return;
		}
		sp = DateTime.Now - _serverTimeTick;
		if (sp.TotalMilliseconds > 60000.0 || sp.TotalMilliseconds < -60000.0)
		{
			_serverTimeTick = DateTime.Now;
			return;
		}
		_serverTimeTick = DateTime.Now;
		_tickTime = _serverLastUpdateTime.AddSeconds(Time.realtimeSinceStartup - _tickEnvironment);
		_serverTime = _serverTime.AddMilliseconds(sp.TotalMilliseconds);
		if (_serverTime > _getServerTimeOut)
		{
			_getServerTimeOut = _serverTime.AddSeconds(3.0);
			_getTimetick = Time.realtimeSinceStartup + 2f;
			_getTimeNo++;
			if (_getTimeNo > 9)
			{
				_getTimeNo = 1;
			}
			if (fGameManager.LobbyPlayer != null && fGameManager.GetInstance().nNowScnID == 0)
			{
				fGameManager.LobbyPlayer.SendMsgToHallServer(20058, new ArrayList { _getTimeNo, 0 });
			}
		}
		spCheck = _tickTime - _serverTime;
		if (!bKick && spCheck.TotalSeconds > 6.0)
		{
			bKick = true;
			bTickInit = false;
			fGameManager.GetInstance().OnLostTip(Language.GetLang(1501));
			ArrayList arrayList = new ArrayList();
			arrayList.Add("150");
			arrayList.Add(string.Format("可能操作系统问题,时钟问题:{0},{1},{2},hero:{3}", spCheck.TotalSeconds.ToString("F3"), _tickTime.ToString(), _serverTime.ToString(), fGameManager.Heroplayer != null));
			arrayList.Add(DateTime.Now.ToString());
			arrayList.Add(SysConfig.g_client);
			if (fGameManager.LobbyPlayer != null)
			{
				arrayList.Add(string.Empty);
				fGameManager.LobbyPlayer.SendMsgToHallServer(2110, arrayList);
			}
			checkOut();
		}
	}

	public Vector3 Vector3SetMaxOne(Vector3 v3)
	{
		if (v3 == Vector3.zero)
		{
			return v3;
		}
		float num = ((!(Mathf.Abs(v3.x) > Mathf.Abs(v3.y))) ? v3.y : v3.x);
		num = ((!(Mathf.Abs(num) > Mathf.Abs(v3.z))) ? v3.z : num);
		num = Mathf.Abs(1f / num);
		return v3 * num;
	}

	public void Send(NetLiving hero, string sType, string sMsg)
	{
		if (hero != null && hero.isMainPlayer)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(sType);
			arrayList.Add(sMsg);
			arrayList.Add(DateTime.Now.ToString());
			arrayList.Add(SysConfig.g_client);
			string value = string.Format("sNow:{0},load:{1}", Fun.GetServerDate(), CReadModel.Instance.lastLoadModelTime.ToString("F1"));
			arrayList.Add(value);
			hero.SendMessageToServer(2110, arrayList);
		}
	}
}
