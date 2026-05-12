using System.Collections.Generic;

public class NetMsg
{
	public enum UITRANSFROM
	{
		LobbyUI,
		GameUI,
		GameLoadUI,
		PublicUI,
		LoginUI
	}

	public enum EFFECTNAME
	{
		NULL,
		JiaXue,
		JiaGong,
		NengLiangDun,
		ZhongDu,
		JiaSu,
		DongJie,
		JianSu,
		DianRan,
		DaoBiao,
		HunMi,
		YuHe
	}

	public enum PlayerState
	{
		xuli = 1,
		fashe,
		daiji
	}

	public enum JvJiShouState
	{
		KaiJing = 1,
		BuKaiJing
	}

	public const int LOGIN_MSG_ACTION = 1001;

	public const int LOGIN_MSG_CREATEROLE = 1002;

	public const int LOGIN_MSG_LOGINMULTI = 1006;

	public const int LOGIN_ACT_NICKERROR = 1016;

	public const int LOGIN_ACT_CREATEERROR = 1017;

	public const int LOGIN_ACT_CREATEOK = 1018;

	public const int GATE_MSG_CHECKONLINE = 1119;

	public const int GATE_MSG_LOGINOK = 1120;

	public const int GATE_MSG_USERLOST = 1121;

	public const int HALLGATE_MSG_FINDUSER = 1205;

	public const int HALL_MSG_GETDATA = 1301;

	public const int HALL_MSG_HALLMULTI = 1302;

	public const int HALL_MSG_CHGSCN = 1304;

	public const int HALL_MSG_HEROUNLOCK = 1305;

	public const int HALL_MSG_HERODATA = 1306;

	public const int HALL_MSG_FCMDATA = 1307;

	public const int HALL_MSG_TOWEB = 1308;

	public const int HALL_MSG_LOGINTIME = 1309;

	public const int HALL_MSG_GMACTION = 1310;

	public const int HALL_MSG_ROOMINVITE = 1311;

	public const int HALL_MSG_ROOMINVITEBACK = 1312;

	public const int HALL_MSG_SHOWJIAOXUE = 1313;

	public const int HALL_MSG_WENJUAN = 1314;

	public const int HALL_MSG_LIBAO = 1315;

	public const int HALL_MSG_CDK = 1316;

	public const int HALL_MSG_SERVER_CLOSE = 1318;

	public const int HALL_MSG_DTSMSG = 1319;

	public const int LOGOFF_MSG_SENDDATA = 1501;

	public const int SVR_WEB_FTUSER = 4002;

	public const int SVR_WEB_FENGHAO = 4012;

	public const int SVR_WEB_UDIDMAC = 4013;

	public const int QQLUOPAN_QUIT = 1600;

	public const int QQLUOPAN_CONSUM = 1601;

	public const int QQLUOPAN_LOGIN = 1602;

	public const int QQLUOPAN_ONLINE = 1603;

	public const int QQLUOPAN_JOINLOG = 1604;

	public const int QQLUOPAN_HITBTUUON = 1605;

	public const int QQLUOPAN_CREATEUI = 1606;

	public const int QQLUOPAN_CLOSEWINDOW = 1607;

	public const int QQLOGTIMEOVER = 1608;

	public const int LOGDB_MSG_PLAYRR = 2110;

	public const int SVR_REV_ROOMMSG = 20013;

	public const int ROOM_MSG_CREATEROOM = 3301;

	public const int ROOM_MSG_EXITROOM = 3302;

	public const int ROOM_MSG_ENTERROOM = 3303;

	public const int ROOM_MSG_LEAVEROOM = 3304;

	public const int ROOM_MSG_GETPAGEINFO = 3306;

	public const int ROOM_MSG_UPDATEUSERINFO = 3308;

	public const int ROOM_MSG_GAMESTART = 3311;

	public const int ROOM_MSG_KICKUSER = 3313;

	public const int ROOM_MSG_CHANGETEAM = 3318;

	public const int ROOM_MSG_CHOOSEHERO = 3320;

	public const int ROOM_MSG_CLICKHERO = 3321;

	public const int ROOM_MSG_SETROOMINFO = 3324;

	public const int ROOM_MSG_GETSOMEROOMINFO = 3325;

	public const int ROOM_MSG_QUICKJOIN = 3326;

	public const int ROOM_MSG_CHANGETEAMUSERDATA = 3329;

	public const int ROOM_MSG_FBLEAVEGAME = 3331;

	public const int ROOM_MSG_GAMESTARTERR = 3333;

	public const int ROOM_MSG_SETPLAYERINFO = 3335;

	public const int ROOM_MSG_GETGROUPLVL = 3337;

	public const int ROOM_MSG_TEAMJOIN = 3338;

	public const int ROOM_MSG_MATHCJOIN = 3336;

	public const int SVR_WEB_WEIHUREWARD = 4009;

	public const int SVR_FBNETMSG = 5000;

	public const int SVR_FBPOINTFIGHT = 5001;

	public const int SVR_FBGAMESTART = 5002;

	public const int SVR_FBONEGAME = 5003;

	public const int SVR_FBTWOGAME = 5004;

	public const int SVR_FBOVERGAME = 5005;

	public const int SVR_FBGAMEOVER = 5006;

	public const int SVR_FBMAPEFFECT = 5007;

	public const int SVR_FBSTRONGSCR = 5008;

	public const int SVR_CHANEHERO = 5009;

	public const int SVR_CHANEHEROOK = 5010;

	public const int SVR_REFRECHHERO = 5011;

	public const int SVR_CARDIS = 5013;

	public const int SVR_CARUSERNUM = 5014;

	public const int SVR_CARPOINT = 5015;

	public const int SVR_CARINFO = 5016;

	public const int SVR_CARSTATE = 5017;

	public const int SVR_ROUNDEND = 5018;

	public const int SVR_UPDATESTATE = 5019;

	public const int SVR_ROUNDSTART = 5020;

	public const int SVR_ADDTIMEUPDATE = 5021;

	public const int SVR_SCRLLUPDATE = 5022;

	public const int SVR_SCRUPDATEDATA = 5023;

	public const int SVR_TIMESEND = 5024;

	public const int SVR_TABGETDATA = 5025;

	public const int SVR_GAMEOVER = 5026;

	public const int SVR_BIGSCROLLPOINT = 5027;

	public const int SVR_STARTIME = 5028;

	public const int SVR_EXITFB = 5029;

	public const int SVR_ENTERTRAINING = 5030;

	public const int SVR_EXITTEM = 5031;

	public const int SVR_ENTERLEARN = 5032;

	public const int SVR_LEARNSETHP = 5033;

	public const int SVR_LEARNFILLPOWER = 5034;

	public const int SVR_TEAMLEAVEGAME = 5035;

	public const int SVR_KICKGAME = 5037;

	public const int SVR_CHANGETEAM = 5038;

	public const int SVR_CLOSELINK = 5039;

	public const int SVR_FPS_PING = 9001;

	public const int SVR_JOINLOG = 9002;

	public const int SVR_GETJOINLOG = 9003;

	public const int SVR_CREATEMODELTIME = 9004;

	public const int ROOM_MSG_GETROOMINFO = 3307;

	public const int ROOM_MSG_GETROOMID = 3310;

	public const int CLT_MSG_GETCOMDATA = 10001;

	public const int CLT_MSG_REVIVE = 10022;

	public const int CLT_MSG_FIGHTSTAT = 10023;

	public const int CLT_MSG_MONEYMSG = 10025;

	public const int CLT_MSG_MATCHUSERINFO = 10094;

	public const int CLT_MSG_PAINTSYC = 10095;

	public const int CLT_MSG_CHANGENICK = 10096;

	public const int CLT_MSG_RESETCHGNICK = 10097;

	public const int ZYL_ON_OFF = 0;

	public const int YX_ON_OFF = 1;

	public const int SYFW_ON_OFF = 2;

	public const int HMPZ_ON_OFF = 3;

	public const int QYSY_ON_OFF = 4;

	public const int DKXG_ON_OFF = 5;

	public const int SHTX_ON_OFF = 6;

	public const int SHPF_ON_OFF = 7;

	public const int SVR_REV_GOTOHALL = 20001;

	public const int SVR_RETURNHALLLOG = 20002;

	public const int SVR_REV_TIMEUPDATE = 20058;

	public const int PLAYER_MSG = 21000;

	public const int PLAYER_REVIVE = 21001;

	public const int PLAYER_ADDEXP = 21002;

	public const int MSG_WEAPON_SKILL = 31000;

	public const int MSG_PLAYERSKILL_INIT = 31101;

	public const int MSG_PLAYERSKILL_UPDATE = 31102;

	public const int MSG_PLAYERSKILL_DO = 31103;

	public const int MSG_PLAYERSKILL_CDEND = 31104;

	public const int MSG_PLAYERSKILL_USETIME_RESET = 31105;

	public const int MSG_PLAYERSKILL_WP_REPAIR = 31201;

	public const int MSG_PLAYERSKILL_WP_MAX = 31202;

	public const int MSG_PLAYERSKILL_WP_FILL_CARTRIDGE = 31203;

	public const int MSG_PLAYERSKILL_WP_FILL_CARTRIDGE_CANCLE = 31204;

	public const int MSG_PLAYERSKILL_WP_BOOM = 31205;

	public const int MSG_PLAYERSKILL_WP_BULLET_FILL = 31206;

	public const int MSG_PLAYERSKILL_WP_CHANGE = 31207;

	public const int MSG_PLAYERSKILL_SUPPERSKILL = 31208;

	public const int MSG_PLAYERSKILL_SUPPERSKILL_DATA = 31209;

	public const int MSG_PLAYERSKILL_XT_CHANGE = 31210;

	public const int MSG_PLAYERSKILL_SUPPERSKILLEND = 31211;

	public const int MSG_PLAYERSKILL_UPDATEITEMNUM = 31212;

	public const int MSG_PLAYERSKILL_SUPPERSKILLSTART = 31213;

	public const int MSG_PLAYERSKILL_ROUNDENDMSG = 31215;

	public const int MSG_ROBOTSKILL_SUPPERSKILL = 31216;

	public const int MSG_WEAPON_DAMAGE = 31301;

	public const int MSG_WEAPON_DAMAGE_SMG = 31302;

	public const int MSG_SKILLS_PARM = 31401;

	public const int MSG_PLAYERSKILL_WP_NOMOVE = 3100007;

	public const int MSG_PLAYERSKILL_WP_INVISIBLE = 3100008;

	public const int SVR_EFFECT_CHECKPLAYER = 40001;

	public const int SVR_EFFECT_TOG_SELECT_SEARCH = 40002;

	public const int SVR_EFFECT_CHECKPLAYER_OK = 40003;

	public const int SVR_EFFECT_CHECKPLAYER_CANCEL = 40004;

	public const int SVR_EFFOBJ_ADD = 41001;

	public const int SVR_EFFOBJ_REMOVE = 41002;

	public const int SVR_EFFOBJ_WEAPON_ADD = 41003;

	public const int SVR_EFFBUFF_REMOVE = 41004;

	public const int SVR_MAPEFF_ADD = 41101;

	public const int SVR_LOADTEST = 41111;

	public const int MSG_DAZHAO = 50001;

	public const int MSG_DAZHAO_TOCLIENT = 50002;

	public const int MSG_DAZHAO_CHANGEMAIN = 50003;

	public const int MSG_DAZHAO_ENERGY = 50004;

	public const int MSG_DAZHAO_UPDATE = 50005;

	public const int MSG_DAZHAO_ENERGYTEST = 50006;

	public const int MSG_DAZHAO_LEIZHENZI = 50007;

	public const int MSG_DAZHAO_START = 50008;

	public const int MSG_BUFF = 51001;

	public const int MSG_BUFF_CREATE = 51002;

	public const int MSG_BUFF_DELETE = 51003;

	public const int MSG_MAPBUFF_TRIGGER = 51004;

	public const int MSG_MAPBUFF_EXIT = 51005;

	public const int MSG_MAPJIDICHECK = 51006;

	public const int MSG_JUDIAN_ENTER = 52001;

	public const int MSG_JUDIAN_SIGN = 52002;

	public const int SYSTEM_ARENA = 110000;

	public const int SEND_ARENA_CREATE = 110001;

	public const int SEND_ARENA_DATA = 110002;

	public const int SEND_ARENA_NARROW_AREA = 110003;

	public const int SEND_ARENA_FIGHT_START = 110004;

	public const int SEND_ARENA_FIGHT_END = 110005;

	public const int SEND_ARENA_COUNTDOWN = 110006;

	public const int RECEIVE_ARENA_AREA_HURT = 110007;

	public const int SEND_ARENA_FIGHT_PREPARE = 110009;

	public const int SEND_ARENA_ROUND_END = 110010;

	public const int SEND_ARENA_ROUND_START = 110011;

	public const int SYSTEM_ARENA_SCORE = 110300;

	public const int SEND_ARENA_SCORE_CREATE = 110301;

	public const int SEND_ARENA_SCORE_FIGHT_DATA = 110302;

	public const int SEND_ARENA_SCORE_FIGHT_START = 110303;

	public const int SEND_ARENA_SCORE_FIGHT_END = 110304;

	public const int SEND_ARENA_SCORE_COUNTDOWN = 110305;

	public const int SEND_ARENA_SCORE_FIGHT_RESULT = 110306;

	public const int SEND_ARENA_SCORE_FIGHT_PREPARE = 110307;

	public const int SEND_ARENA_SCORE_ROUND_END = 110308;

	public const int SEND_ARENA_SCORE_ROUND_START = 110309;

	public const int SYSTEM_SCRAMBLE = 110100;

	public const int SEND_SCRAMBLE_CREATE = 110101;

	public const int SEND_SCRAMBLE_COUNTDOWN = 110102;

	public const int SEND_SCRAMBLE_USER_DATA = 110103;

	public const int SEND_SCRAMBLE_FIGHT_SCORE = 110104;

	public const int SEND_SCRAMBLE_FIGHT_DATA = 110105;

	public const int SEND_SCRAMBLE_FIGHT_PREPARE = 110106;

	public const int SEND_SCRAMBLE_FIGHT_START = 110107;

	public const int SEND_SCRAMBLE_FIGHT_RESULT = 110108;

	public const int SEND_SCRAMBLE_FIGHT_END = 110109;

	public const int SYSTEM_TRAINING = 110200;

	public const int SEND_TRAINING_FIGHT_START = 110201;

	public const int SUICIDE = 1000000;

	public const int HURT = 1000001;

	public const int CLT_GETQQREWARD = 3450;

	public const int CLT_SETQQREWARD = 3451;

	public const int NPC = 1010000;

	public const int NPC_CREATE = 1010001;

	public const int NPC_SYNCHRONIZATION = 1010002;

	public const int NPC_HURT = 1010003;

	public const int NPC_SUICIDE = 1010004;

	public const int NPC_DEATH = 1010005;

	public const int NPC_ATTACK_START = 1010006;

	public const int NPC_ATTACK_STOP = 1010007;

	public const int NPC_TRANSMISSION = 1010100;

	public const int AI_SYNCHRONIZATION = 1020000;

	public const int AI_SYNCHRONIZATION_VALIDATE = 1020001;

	public const int AI_SYNCHRONIZATION_VALIDATE_SUCCEED = 1020002;

	public const int AI_SYNCHRONIZATION_CHANGE = 1020003;

	public const int AI_SYNCHRONIZATION_VALIDATE_REQUEST_TIMEOUT = 1020004;

	public const int DOOR_HANDLE = 1030000;

	public const int REINHARDT = 2010000;

	public const int REINHARDT_SHIELD_STATE_SYNCHRONIZATION = 2010001;

	public const int REINHARDT_SHIELD_SYNCHRONIZATION = 2010002;

	public const int REINHARDT_SHIELD_BREAK_SYNCHRONIZATION = 2010003;

	public const int REINHARDT_DASH_SYNCHRONIZATION = 2010100;

	public const int REINHARDT_DASH_CONFIRM_ADSORB_SYNCHRONIZATION = 2010101;

	public const int REINHARDT_DASH_CANCEL_ADSORB_SYNCHRONIZATION = 2010102;

	public const int REINHARDT_DASH_START_SYNCHRONIZATION = 2010103;

	public const int REINHARDT_DASH_END_SYNCHRONIZATION = 2010104;

	public const int REINHARDT_DASH_SLAMMED_SYNCHRONIZATION = 2010105;

	public const int DAJI_SHIELD_STATE_SYNCHRONIZATION = 2100001;

	public const int DAJI_SHIELD_SYNCHRONIZATION = 2010002;

	public const int LLS_SHIELD_ENERGYDATA = 2210001;

	public const int LLS_FLYSHIELD_DATA = 2210002;

	public const int SETTING = 3010000;

	public const int SETTING_SEND_DATA = 3010001;

	public const int SETTING_LOAD_DATA = 3010011;

	public const int SETTING_LOAD_DATA_RESULT = 3010012;

	public const int SETTING_SAVE_DATA = 3010013;

	public const int SETTING_SAVE_DATA_RESULT = 3010014;

	public const int SETTING_UPDATE_DATA = 3010015;

	public const int SETTING_UPDATE_DATA_RESULT = 3010016;

	public const int SETTING_UPDATE_GRAPHIC_CARD_LADDER = 3010017;

	public const int SETTING_STATISTIC_FPS = 3010019;

	public const int SETTING_HANDLE_FPS = 3010020;

	public const int GEM = 3020000;

	public const int GEM_SEND_DATA = 3020001;

	public const int GEM_LOAD_DATA = 3020002;

	public const int GEM_LOAD_DATA_RESULT = 3020003;

	public const int GEM_SAVE_DATA = 3020004;

	public const int GEM_SAVE_DATA_RESULT = 3020005;

	public const int GEM_UPDATE_DATA = 3020006;

	public const int GEM_INTERFACE = 3020100;

	public const int GEM_GET = 3020101;

	public const int GEM_GET_RESULT = 3020102;

	public const int GEM_DELETE = 3020103;

	public const int GEM_DELETE_RESULT = 3020104;

	public const int GEM_SELL = 3020105;

	public const int GEM_SELL_RESULT = 3020106;

	public const int GEM_EQUIP = 3020107;

	public const int GEM_EQUIP_RESULT = 3020108;

	public const int GEM_UNEQUIP = 3020109;

	public const int GEM_UNEQUIP_RESULT = 3020110;

	public const int GEM_SYNTHETIC = 3020111;

	public const int GEM_SYNTHETIC_RESULT = 3020112;

	public const int GEM_SYNTHETIC_PLACE = 3020113;

	public const int GEM_SYNTHETIC_PLACE_RESULT = 3020114;

	public const int GEM_BATCH_SYNTHETIC = 3020115;

	public const int GEM_BATCH_SYNTHETIC_RESULT = 3020116;

	public const int GEM_HAVE_NEW = 3020117;

	public const int GEM_SYNTHETIC_PLACE_SUCCESS_RATE = 3020118;

	public const int GEM_SYNTHETIC_PLACE_SUCCESS_RATE_RESULT = 3020119;

	public const int PREROGATIVE = 302000;

	public const int PREROGATIVE_GET_REWARD = 3020001;

	public const int PREROGATIVE_GET_DATA = 302002;

	public const int PREROGATIVE_GET_REWARD_DATA = 302003;

	public const int SYSTEM_DETECTOR = 3030000;

	public const int SYSTEM_PROCESS_DETECTOR = 3030001;

	public const int GM_MSG_GETPLAYERPOS = 8201;

	public const int GM_MSG_ALLPLAYERNUM = 8203;

	public const int GM_MSG_SKYMATCHNUM = 8204;

	public const int TRACER_GO_TO_PAST = 2020001;

	public const int SHAWANG_SANDSTORM_DASH = 2030001;

	public const int SHAWANG_SUPER_SKILL = 2030002;

	public const int SHAWANG_SUPERPULL = 2030003;

	public const int GUANYIN = 2040000;

	public const int GUANYIN_REVIVE = 2040001;

	public const int LUOJI_DAMAGER = 2050001;

	public const int JINGKE_ADDBUFFE_SELF = 2060001;

	public const int LUOLI_ADDBLOOD_HUMAN = 2070001;

	public const int DAWEI_CAR_BLACK = 2080001;

	public const int HP_COMMON = 1;

	public const int HP_BUFF = 2;

	public const int HP_SHIELD_ONLINE = 3;

	public const int HP_SHIELD_JIDI = 4;

	public const int HP_REVIVE = 5;

	public const int HP_BUFFFUWEN = 6;

	public const float UISOUNDDELAY = 3.5f;

	public const int CHAT_SVR_MSG = 1000;

	public const int CHAT_MSG_LOGIN = 1001;

	public const int CHAT_MSG_CRETEGROUP = 1002;

	public const int CHAT_MSG_JOIN_GROUP = 1003;

	public const int CHAT_MSG_EXIT_GROUP = 1004;

	public const int CHAT_MSG_CREATDATA = 1005;

	public const int CHAT_MSG_DATA = 1006;

	public const int CHAT_MSG_HUDONG = 1012;

	public const int PLAYERT_MSG_REPOR = 6001;

	public const int TEAM_MSG_COM = 60000;

	public const int TEAM_MSG_CREATE = 60001;

	public const int TEAM_MSG_JOIN = 60002;

	public const int TEAM_MSG_LEAVE = 60003;

	public const int TEAM_MSG_CHANGE = 60004;

	public const int TEAM_MSG_INVITE = 60005;

	public const int TEAM_MSG_JUJUE = 60006;

	public const int TEAM_MSG_INTEAM = 60007;

	public const int TEAM_MSG_RETURNMSG = 60008;

	public const int TEAM_MSG_TEAMKICK = 60009;

	public const int TEAM_MSG_GETMETEAM = 60010;

	public const int TEAM_MSG_UPSTATE = 60011;

	public const int TEAM_MSG_GETTEAMSTATE = 60012;

	public const int TEAM_MSG_LOGINLEAVE = 60013;

	public const int TEAM_MSG_UPDATESKYDATA = 60016;

	public const int TEAM_MSG_SKYTEAMMSG = 60017;

	public const int TEAM_MSG_GETLOOGINGTEAM = 60018;

	public const int TEAM_MSG_CREATELOOKINGTEAM = 60019;

	public const int TEAM_MSG_LEAVELOOGINGTEAM = 60020;

	public const int TEAM_MSG_APPLYJOINTEAM = 60021;

	public const int TEAM_MSG_UPDATELOOKTEAM = 60022;

	public const int TEAM_MSG_CREATEERROR = 60024;

	public const int TEAM_MSG_YAOQINGLEAVE = 60025;

	public const int TEAM_MSG_CHANGENICK = 60026;

	public const int FRIEND_MSG_COM = 60100;

	public const int FRIEND_MSG_FIND = 60101;

	public const int FRIEND_MSG_ADD = 60102;

	public const int FRIEND_MSG_DEL = 60103;

	public const int FRIEND_MSG_UPDATE = 60104;

	public const int FRIEND_MSG_REQUST = 60105;

	public const int FRIEND_MSG_REMSG = 60106;

	public const int FRIEND_MSG_USERINFO = 60107;

	public const int FRIEND_MSG_ADDUSER = 60109;

	public const int FRIEND_MSG_FINDAPPLYUSER = 60114;

	public const int FRIEND_MSG_ADDUNMSG = 60115;

	public const int FRIEND_MSG_LOADFRIENDBASE = 60118;

	public const int FRIEND_MSG_UPDATEFRIENDLATELY = 60200;

	public const int FRIEND_MSG_SKYLEVEL = 60204;

	public const int HUDONG_SVR_MSG = 2000;

	public const int HUDONG_SVR_MATCHINFO = 2001;

	public const int HUDONG_SVR_UIMSG = 2002;

	public const int SVR_RADIO = 3000;

	public const int SVR_RADIO_SCN = 3001;

	public const int SVR_UPGONGGAO = 3002;

	public const int SVR_UPGONGGAO_READ = 3003;

	public const int SVR_CLOSESERVER_READ = 3004;

	public const int SHOP_MSG_DATA = 70000;

	public const int SHOP_MSG_BUYITEM = 70001;

	public const int SHOP_MSG_GETLIMIT = 70002;

	public const int SHOP_MSG_BUYLIMITITEM = 70003;

	public const int SHOP_MSG_UPDATELIST = 70004;

	public const int SHOP_MSG_UPDATELIBAO = 70005;

	public const int SHOP_MSG_OPENLIBAO = 70006;

	public const int SHOP_MSG_ITEMBUFF = 70007;

	public const int SHOP_MSG_ITEMHUIGOU = 70008;

	public const int SHOP_MSG_ADDITEM = 70009;

	public const int SHOP_MSG_OPENALLLIBAO = 70010;

	public const int SHOP_MSG_ZENGSONG = 70011;

	public const int SHOP_MSG_ZSADDITEM = 70012;

	public const int SHOP_GIVE_CHECKUSER = 70013;

	public const int SHOP_GIVE_SAVEDATA = 70014;

	public const int SHOP_GIVE_LOADDATA = 70015;

	public const int SHOP_GIVE_FINDUSER = 70016;

	public const int SHOP_MSG_UPDATEITEM = 70018;

	public const int SHOP_MSG_EXCHANGEITEM = 70019;

	public const int MATCH_MSG_COM = 80001;

	public const int MATCH_MSG_STAR = 80002;

	public const int MATCH_MSG_ESC = 80003;

	public const int MATCH_MSG_CREATEFB = 80004;

	public const int MATCH_MSG_HERO = 80005;

	public const int MATCH_MSG_MSGSTAR = 80006;

	public const int MATCH_MSG_MSGESC = 80007;

	public const int MATCH_MSG_UPDATANUM = 80011;

	public const int MATCH_MSG_GETMATCHNUM = 80012;

	public const int MATCH_MSG_MATCHOK = 80013;

	public const int MATCH_MSG_SETMATCHTYPE = 80016;

	public const int MATCH_MSG_CHECKTIP = 80021;

	public const int SVR_REV_MATCHFB = 20014;

	public const int FB_MATCH_MSG = 90001;

	public const int FB_MATCH_SHERO = 90002;

	public const int FB_MATCH_AHERO = 90003;

	public const int FB_MATCH_DOWNHERO = 90004;

	public const int FB_MATCH_ISCHANGER = 90005;

	public const int FB_MATCH_ALLUPDATA = 90006;

	public const int FB_MATCH_DELUSER = 90007;

	public const int FB_MATCH_CHECKHERO = 90008;

	public const int FB_MATCH_GMENTER = 90009;

	public const int CAREER_GETDATA = 100001;

	public const string YOUMEKEY = "YOUME8661B5FFE856F6887D41B94F6CC66F070A56BF09";

	public const string YOUMESERVER = "n96jbfQ/ibca2M8qRZV1+BByDmvG7wB57/hD/a6J/wW24hovSL887ySfODNhxBTYa7ZCxVKGG6Cjdo98TtVnHvb2KzNjbCg2/U2o7eCxdgft5ihIYsbsMMCb+AKC89DBjVGD7iDG8ZW2rZmz7DcR4Y3C5jJlLhFLa6Z2vguRArcBAAE=";

	public Dictionary<int, float> m_szDongJieEffSize = new Dictionary<int, float>
	{
		{ 1003, 1f },
		{ 1005, 1f },
		{ 1015, 1f },
		{ 1016, 1f },
		{ 1017, 1f },
		{ 1019, 1f },
		{ 1021, 1f },
		{ 1022, 1f },
		{ 1023, 1f },
		{ 1024, 1f },
		{ 1025, 1f }
	};

	public const int PLAYER_MSG_GETFACE = 11001;

	public const int PLAYER_MSG_OPENFACE = 11002;

	public const int PLAYER_MSG_SETFACE = 11003;

	public const int PLAYER_MSG_CHANGENEW = 11004;

	public const int PLAYER_MSG_GETOLDREWARD = 11006;

	public const int PLAYER_MSG_GETPAINT = 11008;

	public const int PLAYER_MSG_OPENPAINT = 11009;

	public const int PLAYER_MSG_SETPAINT = 11010;

	public const int PLAYER_MSG_GIFTPAINT = 11011;

	public const int PLAYER_MSG_GIFTPAINTBACK = 11012;

	public const int PLAYER_MSG_GIFTFACE = 11013;

	public const int PLAYER_MSG_GIFTFACEBACK = 11014;

	public const int HERO_MSG_OPEN = 12001;

	public const int HERO_MSG_GETMYDATA = 12002;

	public const int HERO_MSG_LVLUP = 12005;

	public const int HERO_MSG_UPDATEONE = 12006;

	public const int HERO_MSG_CHIPOPEN = 12007;

	public const int HERO_MSG_UNLOCKOPEN = 12008;

	public const int HERO_MSG_CHANGEUSE = 12009;

	public const int HERO_MSG_SENDAWARD = 12010;

	public const int HERO_MSG_EQUIPCHIP = 12011;

	public const int HERO_MSG_MATCHDATA = 12012;

	public const int HERO_MSG_EQUIPNEWSTATE = 12013;

	public const int HERO_MSG_NEWSTATE = 12014;

	public const int HERO_MSG_OPENUITIME = 12015;

	public const int HERO_MSG_GIFTOPEN = 12016;

	public const int HERO_MSG_GIFTOPENBACK = 12017;

	public const int HERO_MSG_UNLOCKEND = 12018;

	public const int HERO_MSG_GRIDOPEN = 12019;

	public const int HERO_MSG_WEAPPARTS = 12020;

	public const int HERO_MSG_WEAPPARTSLVLUP = 12021;

	public const int HERO_MSG_WEAPPARTSUSE = 12022;

	public const int HERO_MSG_PARTSREMOVE = 12023;

	public const int HERO_MSG_WEAPPARTSOPEN = 12024;

	public const int CLT_MSG_ISTEMPCHECK = 0;

	public const int FCM_MSG_FCMSTATE = 13001;

	public const int FCM_MSG_ONLINE = 13002;

	public const int FCM_MSG_OUTLINE = 13003;

	public const int FCM_MSG_SHOWTIP = 13004;

	public const int FCM_MSG_FCMDATA = 13005;

	public const int FCM_MSG_CERTIFICATE = 13006;

	public const int CLT_MSG_ZHONGTUJIARU = 20;

	public const int TASK_MSG_DATA = 71000;

	public const int TASK_MSG_INITDATA = 71001;

	public const int TASK_MSG_UPDATEDATA = 71002;

	public const int TASK_MSG_UPDATEHIS = 71003;

	public const int TASK_MSG_ACC = 71004;

	public const int TASK_MSG_COM = 71005;

	public const int TASK_MSG_REFPINZHI = 71006;

	public const int TASK_MSG_REWARD = 71007;

	public const int TASK_MSG_TISHI = 71008;

	public const int TASK_MSG_UPDATECHAPTERDATA = 71009;

	public const int GUILD_MSG_DATA = 91000;

	public const int GUILD_MSG_CREATEGUILD = 91001;

	public const int GUILD_MSG_DISGUILD = 91002;

	public const int GUILD_MSG_ADDGUILD = 91003;

	public const int GUILD_MSG_EXITGUILD = 91004;

	public const int GUILD_MSG_KICKUSER = 91005;

	public const int GUILD_MSG_UPGRADE = 91006;

	public const int GUILD_MSG_DEMISE = 91007;

	public const int GUILD_MSG_SETRANK = 91008;

	public const int GUILD_MSG_SETTILE = 91009;

	public const int GUILD_MSG_LOGIN = 91010;

	public const int GUILD_MSG_LOGOFF = 91011;

	public const int GUILD_MSG_EXIST = 91012;

	public const int GUILD_MSG_SELECTALL = 91013;

	public const int GUILD_MSG_GETGUILDLVL = 91014;

	public const int GUILD_MSG_ACCEPTREQUEST = 91015;

	public const int GUILD_MSG_RFREQUEST = 91016;

	public const int GUILD_MSG_GETREQLIST = 91017;

	public const int GUILD_MSG_GETGUILDDATA = 91018;

	public const int GUILD_MSG_SAVENOTICE = 91019;

	public const int GUILD_MSG_USERGUILDINFO = 91020;

	public const int GUILD_MSG_DELJOIN = 91021;

	public const int GUILD_MSG_CHGAUTOJOIN = 91022;

	public const int GUILD_MSG_INVITE = 91023;

	public const int GUILD_MSG_BEINVITE = 91024;

	public const int GUILD_MSG_ADDACTIVE = 91025;

	public const int GUILD_MSG_BEINVITEOK = 91026;

	public const int GUILD_MSG_UPDATEREQNUM = 91027;

	public const int GUILD_MSG_HAVEGUILD = 91028;

	public const int GUILD_MSG_FINDER = 91031;

	public const int GUILD_MSG_GUILDNAME = 91033;

	public const int GUILD_MSG_TANHE = 91034;

	public const int GUILD_MSG_CHECKTANHE = 91035;

	public const int GUILD_MSG_FULIDATA = 91036;

	public const int GUILD_MSG_GETFULI = 91037;

	public const int ISMATCH = 1;

	public const int LEARNSCNID = 5205;

	public const int CREATE_ROBOTAI = 4010000;

	public const int ROBOTAI_CHECKPLAYER = 4010001;

	public const int ROBOTAI_TOG_SELECT_SEARCH = 4010002;

	public const int ROBOTAI_CHECKPLAYER_OK = 4010003;

	public const int ROBOTAI_CHECKPLAYER_CANCEL = 4010004;

	public const int WENJUAN_DATA = 14001;

	public const int WENJUAN_LOADDATA = 14002;

	public const int WENJUAN_REWARDDATA = 14003;

	public const int WENJUAN_LOADCHECKDATA = 14004;

	public const int WENJUAN_UPDATA = 14005;

	public const int WENJUAN_OPENUILOG = 14006;

	public const int LIBAO_DATA = 15001;

	public const int LIBAO_UPDATESHOUCHONG = 15002;

	public const int LIBAO_REWARDSHOUCHONG = 15003;

	public const int LIBAO_UPDATEDENGLU = 15004;

	public const int LIBAO_REWARDDENGLU = 15005;

	public const int LIBAO_LVREWARD = 15006;

	public const int LIBAO_UPDATELVREWARD = 15007;

	public const int LIBAO_USERLVREWARD = 15008;

	public const int LIBAO_UPDATEUSERLVREWARD = 15009;

	public const int LIBAO_SIGN = 15010;

	public const int LIBAO_SIGN_REWARD = 15011;

	public const int LIBAO_UPDATASIGN = 15012;

	public const int LIBAO_UPDATASIGN_REWARD = 15013;

	public const int LIBAO_ONLINEREWARD = 15014;

	public const int LIBAO_UPDATEONLINE = 15015;

	public const int LIBAO_ONTIMEREWARD = 15016;

	public const int LIBAO_UPDATEONTIME = 15017;

	public const int LIBAO_SKYACTREWARD = 15018;

	public const int LIBAO_UPDATESKYACT = 15019;

	public const int LIBAO_WEEKLOGIN = 15020;

	public const int LIBAO_SKYEVERYDAY = 15021;

	public const int LIBAO_NEWSOLDIER = 15022;

	public const int LIBAO_WEEKENDONLINE = 15023;

	public const int LIBAO_KAIXUEGIFT = 15024;

	public const int LIBAO_MATCHREWARD = 15025;

	public const int LIBAO_GODDESSGIFT = 15026;

	public const int LIBAO_WEEKCHARGE = 15027;

	public const int LIBAO_LUCKYDRAW = 15028;

	public const int LIBAO_ONLUCKYDRAW = 15029;

	public const int LIBAO_BOGOACT = 15030;

	public const int LIBAO_RECHARGEZUAN = 15031;

	public const int LIBAO_UPDATENADENGLU = 15032;

	public const int LIBAO_RECHARGEITEM = 15033;

	public const int LIBAO_NAMATCHREWARD = 15034;

	public const int LIBAO_DISCOUNTITEM = 15035;

	public const int LIBAO_HUILIUREWARD = 15036;

	public const int LIBAO_REPAIRSIGN = 15037;

	public const int LIBAO_WISHTREETIP = 15039;

	public const int LIBAO_PVPWEEKREWARD = 15040;

	public const int LIBAO_MULTIBOGO = 15041;

	public const int LIBAO_WINTERACT = 15042;

	public const int LIBAO_JIERIONLINE = 15043;

	public const int USERMSG_TEXT = 16001;

	public const int ACT_MSG_DATA = 16100;

	public const int ACT_MSG_CHANGE = 16101;

	public const int ACT_MSG_JOINDATA = 16103;

	public const int ACT_MSG_JOINTEST = 16104;

	public const int ACT_MSG_GETACTDATA = 16105;

	public const int ACT_MSG_SEVENTARGETDATA = 16106;

	public const int ACT_MSG_SEVENTARGREWARD = 16107;

	public const int ACT_MSG_GETLUCKYDRAWRANK = 16108;

	public const int ACT_MSG_SETLUCKYDRAWRANK = 16109;

	public const int ACT_MSG_NA_REWARDDENGLU = 16110;

	public const int SKY_MSG_DATA = 16200;

	public const int SKY_MSG_CHANGEACTSTATE = 16201;

	public const int SKY_MSG_REWARDINFO = 16202;

	public const int SKY_MSG_GETREWARD = 16203;

	public const int SKY_MSG_FORCEEXIT = 16204;

	public const int SKY_MSG_SEASONLIST = 16205;

	public const int SKY_MSG_RELINK = 16208;

	public const int SKY_MSG_OPENTIP = 16209;

	public const int SKY_MSG_SCORETIP = 16210;

	public const int RANK_MSG_DATA = 17000;

	public const int RANK_MSG_USERRANK = 17001;

	public const int RANK_MSG_HERORANK = 17002;

	public const int RANK_MSG_SKYLADDER = 17003;

	public const int RANK_MSG_PVERANK = 17005;

	public const int RANK_MSG_DTSRANK = 17006;

	public const int RANK_MSG_FLOWERRANK = 17007;

	public const int MAIL_AllMAILDATA = 3400;

	public const int MAIL_SELMAILDATA = 3401;

	public const int MAIL_CANADDONEMAIL = 3402;

	public const int MAIL_READONEMAIL = 3403;

	public const int MAIL_ADDMAILBACK = 3404;

	public const int MAIL_DELREADMAIL = 3405;

	public const int MAIL_GETMAILDRAWS = 3406;

	public const int MAIL_GETUNREAD = 3407;

	public const int MAIL_GETMAILSTATELIST = 3408;

	public const int MAIL_DELALLREAD = 3409;

	public const int MAIL_GETALLITEM = 3410;

	public const int CDKEY_MSG_CREATE = 18001;

	public const int CDKEY_MSG_USE = 18002;

	public const int KING_MSG_DATA = 19000;

	public const int KING_MSG_GAMESTART = 19001;

	public const int KING_MSG_GAMEEND = 19002;

	public const int KING_MSG_ROUNDSTART = 19003;

	public const int KING_MSG_ROUNDEND = 19004;

	public const int KING_MSG_ROUNDREADY = 19005;

	public const int KING_MSG_USERINFO = 19006;

	public const int KING_MSG_UPDATEUSER = 19007;

	public const int KING_MSG_UPDATEMONSTER = 19008;

	public const int KING_MSG_ENTERFB = 19009;

	public const int KING_MSG_REVIVE = 19010;

	public const int KING_MSG_LEAVE = 19011;

	public const int KING_MSG_ADDUSER = 19013;

	public const int KING_MSG_ALLDEADEND = 19014;

	public const int HEIAN_MSG_DATA = 19100;

	public const int HEIAN_MSG_ADDBUFF = 19101;

	public const int PVE_MSG_DATA = 19500;

	public const int PVE_MSG_UPDATE = 19501;

	public const int PVE_MSG_QIANGHUA = 19502;

	public const int PVE_MSG_CHECKREVIVE = 19503;

	public const int PVE_MSG_JINJIE = 19504;

	public const int PVE_MSG_ALLQIANGHUA = 19505;

	public const int PVE_MSG_DROPLISET = 19506;

	public const int PVE_MSG_FANPAI = 19507;

	public const int PVE_MSG_HALLOK = 19508;

	public const int PVE_MSG_AUTOFANPAI = 19509;

	public const int PVE_MSG_ENERGRY = 19511;

	public const int PVE_MSG_MATCH = 19512;

	public const int PVE_MSG_BUYTILI = 19513;

	public const int PVE_MSG_SAODANG = 19514;

	public const int PVE_MSG_UPDATEOPENLV = 19515;

	public const int PVE_MSG_UPDATEHA = 19516;

	public const int PVE_MSG_GENEUPDATE = 19517;

	public const int PVE_MSG_GENEDATA = 19518;

	public const int PVE_MSG_BUYGENECHIP = 19519;

	public const int PVE_MSG_FIRSTREWARD = 19520;

	public const int PVE_MSG_HELPNEW = 19521;

	public const int DTS_MSG_DATA = 19600;

	public const int DTS_MSG_ENTERDTSDOOR = 19601;

	public const int DTS_MSG_SNCMSG = 19602;

	public const int DTS_MSG_DTSDOOR = 19003;

	public const int DTS_MSG_GAMESTAT = 19004;

	public const int DTS_MSG_GAMEDATA = 19005;

	public const int DTS_MSG_SCNITEM = 19006;

	public const int DTS_MSG_UPDATEUSERDATA = 19007;

	public const int DTS_MSG_USEHPBOX = 19008;

	public const int DTS_MSG_STARTRESULT = 19009;

	public const int DTS_MSG_UPDATEQUANSTAT = 19010;

	public const int DTS_MSG_PICKMSG = 19011;

	public const int DTS_MSG_CHECKTIP = 19012;

	public const int DTS_MSG_PERSON_FIGHT = 19700;

	public const int DTS_MSG_PERSON_FIGHT_BEGIN = 19701;

	public const int DTS_MSG_DTS_MSG_FUHUO = 19702;

	public const int DTS_MSG_PERSON_FIGHT_END = 19703;
}
