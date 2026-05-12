public class NetObj
{
	private int netid;

	public BaseSocket cs;

	public UserSocket uObj;

	public bool isMainPlayer;

	private string _Name;

	public int netobject_type;

	public bool bePlayer;

	public bool filmObj;

	public bool isCopy;

	public bool filmMainLayer;

	public float pingDelayBegin;

	public bool delayNet;

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	public BaseSocket getCs()
	{
		return cs;
	}

	public void setCs(BaseSocket cs)
	{
		this.cs = cs;
	}

	public int getNetid()
	{
		return netid;
	}

	public virtual void setNetid(int netid)
	{
		this.netid = netid;
	}

	public void setUobj(UserSocket obj)
	{
		uObj = obj;
	}

	public virtual void OnDestroy()
	{
	}

	public virtual void OnCreate()
	{
	}

	public virtual void OnNetDestroy()
	{
	}

	public virtual void TosFun(string funname, params object[] args)
	{
		if (cs != null)
		{
			cs.ToServerFunReady(this, mustSend: false, funname, args);
		}
		else
		{
			Fun.SocketLog("TosFun: " + funname + "," + BaseSocket.GetShortStr(args).ToString());
		}
	}
}
