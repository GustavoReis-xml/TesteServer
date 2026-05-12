using System;
using System.Collections;

public class ActivityData
{
	public int nActId;

	public int nIsLoop;

	public int nStartDay;

	public int nLastDay;

	public int nFreeDay;

	public int nActType;

	public ArrayList szActParam = new ArrayList();

	public ArrayList szWeek = new ArrayList();

	public int nStartType;

	public string sStartTime;

	public string sEndTime;

	public int nEndDay;

	public int nUseHeFu;

	public string sActName;

	public int nXmlId;

	public int nIsActOpen;

	public string sNextStart;

	public ActivityData(int actid)
	{
		nActId = actid;
	}

	public void SetData(ArrayList szInfo)
	{
		nActId = (int)szInfo[0];
		nIsLoop = (int)szInfo[1];
		nStartDay = (int)szInfo[2];
		nLastDay = (int)szInfo[3];
		nFreeDay = (int)szInfo[4];
		nActType = (int)szInfo[5];
		szActParam = (ArrayList)szInfo[6];
		szWeek = (ArrayList)szInfo[7];
		nStartType = (int)szInfo[8];
		sStartTime = szInfo[9].ToString();
		sEndTime = szInfo[10].ToString();
		nEndDay = (int)szInfo[11];
		nUseHeFu = (int)szInfo[12];
		sActName = szInfo[13].ToString();
		nXmlId = (int)szInfo[14];
		nIsActOpen = (int)szInfo[15];
		if (nIsActOpen == 0 && nIsLoop == 1 && nStartType != 3)
		{
			sNextStart = GetNextStart();
		}
	}

	private string GetNextStart()
	{
		string result = string.Empty;
		DateTime dateTime = DateTime.MaxValue;
		string s = ((nUseHeFu != 1) ? ActivityManager.GetInstance().sServerStart : ActivityManager.GetInstance().sServerMerge);
		DateTime dateTime2 = DateTime.Parse(s).AddDays(nStartDay);
		if (string.IsNullOrEmpty(sEndTime))
		{
			result = dateTime2.ToString("yyyy-MM-dd") + " 00:00:00";
		}
		else
		{
			DateTime dateTime3 = DateTime.Parse(DateTime.Parse(sEndTime).AddDays(nFreeDay).ToString("yyyy-MM-dd") + " 00:00:00");
			if (nEndDay > 0)
			{
				dateTime = dateTime2.AddDays(nEndDay);
			}
			if (dateTime3 < dateTime)
			{
				result = dateTime3.ToString("yyyy-MM-dd HH:mm:ss");
			}
		}
		return result;
	}

	public int GetLoopNum()
	{
		int result = 0;
		if (nIsLoop == 1)
		{
			string s = ((nUseHeFu != 1) ? ActivityManager.GetInstance().sServerStart : ActivityManager.GetInstance().sServerMerge);
			DateTime dateTime = DateTime.Parse(DateTime.Parse(s).AddDays(nStartDay).ToString("yyyy-MM-dd") + " 00:00:00");
			DateTime dateTime2 = DateTime.Parse(Fun.GetServerDate().ToString("yyyy-MM-dd") + " 00:00:00");
			int num = (int)(dateTime2 - dateTime).TotalDays;
			result = num / (nLastDay + nFreeDay) + 1;
		}
		return result;
	}
}
