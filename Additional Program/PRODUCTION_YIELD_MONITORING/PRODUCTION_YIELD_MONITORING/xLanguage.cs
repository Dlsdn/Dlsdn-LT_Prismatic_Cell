using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using EF.Log;
using EF.Utility;



namespace PRODUCTION_YIELD_MONITORING
{
	class xLanguage
	{
		public enum teLANGUAGE
		{
			NONE = 0,
			KOREAN,
			ENGLISH,
			CHINESE,
		}



		public struct tsLANGUAGE
		{
			public string korean;
			public string english;
			public string chinese;
		}
		
		
		private static xLog m_xlog									= null;
		private static teLANGUAGE m_telanguage						= teLANGUAGE.ENGLISH; 
		private static object m_lock_language						= new object();

		internal static Dictionary<string, tsLANGUAGE> m_dtlanguage	= new Dictionary<string, tsLANGUAGE>();



		public static teLANGUAGE	ptLANGUAGE
		{
			get
			{
				lock (m_lock_language)
				{
					return m_telanguage;
				}
			}
			set
			{
				lock (m_lock_language)
				{
					m_telanguage = value;
				}
			}
		}



		internal static int			Set_Start()
		{
			if (m_xlog != null) return 1;
			m_xlog = new xLog();
			m_xlog._Set_Start("log\\language\\", xLog.teINTERVAL.HOUR, xLog.teHEADER.TIME, 30, true);
			try
			{
				Read_Language_File();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, "xLanguage.Set_Start() Fail");
			}
			return 1;
		}

		private static int			Read_Language_File()
		{
			try
			{
				string strfile;
				xUtility_Path xpath = new xUtility_Path();
				xpath._Make_Path("language.cfg", out strfile);
				if (xpath._Is_File(strfile) < 0) throw new Exception(string.Format("Path file : {0}\nFile not exist", strfile));

				using (StreamReader sr = new StreamReader(strfile, Encoding.UTF8))
				{
					string strget;
					List<string> ltsplit;
					xUtility_Split xsplit = new xUtility_Split();
					while ((strget = sr.ReadLine()) != null)
					{
						if (strget.Length < 1) continue;
						if (strget[0] == '/') continue;

						if (xsplit._Set_Split(strget, "\t", StringSplitOptions.RemoveEmptyEntries, out ltsplit) != 4) throw new Exception(string.Format("Syntax Error : {0}", strget));

						tsLANGUAGE tslanguage	= new tsLANGUAGE();
						tslanguage.english		= ltsplit[1].Trim().Replace("\\n","\n");
						tslanguage.korean		= ltsplit[2].Trim().Replace("\\n", "\n");
						tslanguage.chinese		= ltsplit[3].Trim().Replace("\\n", "\n");
						strget					= ltsplit[0].Trim();

						if (m_dtlanguage.ContainsKey(strget) == true) throw new Exception(string.Format("Key name : {0}\nKey exist", strget));

						m_dtlanguage[strget]	= tslanguage;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, "xLanguage.Read_Language_File() Fail");
			}
			return 1;
		}

		internal static string	Get_Text(string strKey)
		{
			try
			{
				if (m_dtlanguage.ContainsKey(strKey) != true) throw new Exception(string.Format("Key name : {0}\nKey not exist", strKey));
				switch (ptLANGUAGE)
				{
					case teLANGUAGE.KOREAN:		return m_dtlanguage[strKey].korean;
					case teLANGUAGE.ENGLISH:	return m_dtlanguage[strKey].english;
					case teLANGUAGE.CHINESE:	return m_dtlanguage[strKey].chinese;
				}
			}
			catch(Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xLanguage.Get_Text({0}) Fail", strKey);
			}
			return "";
		}

		internal static string	Get_Text(string strKey, teLANGUAGE teLanguage)
		{
			try
			{
				if (m_dtlanguage.ContainsKey(strKey) != true) throw new Exception(string.Format("Key name : {0}\nKey not exist", strKey));
				switch (teLanguage)
				{
					case teLANGUAGE.KOREAN:		return m_dtlanguage[strKey].korean;
					case teLANGUAGE.ENGLISH:	return m_dtlanguage[strKey].english;
					case teLANGUAGE.CHINESE:	return m_dtlanguage[strKey].chinese;
				}
			}
			catch(Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xLanguage.Get_Text({0}) Fail", strKey);
			}
			return "";
		}

		internal static int		Get_Text(string strKey, out string strText)
		{
			strText = "";
			try
			{
				if (m_dtlanguage.ContainsKey(strKey) != true) throw new Exception(string.Format("Key name : {0}\nKey not exist", strKey));
				switch (ptLANGUAGE)
				{
					case teLANGUAGE.KOREAN:		strText = m_dtlanguage[strKey].korean;	break;
					case teLANGUAGE.ENGLISH:	strText = m_dtlanguage[strKey].english;	break;
					case teLANGUAGE.CHINESE:	strText = m_dtlanguage[strKey].chinese;	break;
				}
			}
			catch(Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "xLanguage.Get_Text({0}) Fail", strKey);
				return -1;
			}
			return 1;
		}
	}
}
