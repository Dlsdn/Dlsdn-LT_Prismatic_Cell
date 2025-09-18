using System;
using System.Collections.Generic;
using System.Drawing;



namespace PRODUCTION_YIELD_MONITORING
{
	public class xCommon
	{
		public const string cNOT_DEFINE = "NOT DEFINE";
		public const string cOK			= "OK";
		public const string cBCR		= "BCR";



		public enum teSEARCH_PROCESS_TYPE
		{
			LOTID = 0,
			RECIPE,
			PRESS,
		}



		public struct tsCOLOR
		{
			public Dictionary<string, Color> dteqp_no_to_color;
			public Dictionary<string, Color> dtinspection_type_to_color;

			public tsCOLOR(Color color)
			{
				dteqp_no_to_color			= new Dictionary<string, Color>();
				dtinspection_type_to_color	= new Dictionary<string, Color>();
			}
		}
		
		public struct tsBARCODE_RESULT_KEY
		{
			public string strtable;
			public string strid;
			public string strbcr;
			public string strlaser;
		}



		public static int m_ngraph_value_font_size	= 8;



		public static string		Get_Main_Field_Name(string strField_Name)
		{
			try
			{
				string strtext = xLanguage.Get_Text(strField_Name);
				if (string.IsNullOrWhiteSpace(strtext) != true) return strtext;
			
			}
			catch (Exception ex)
			{
				Console.WriteLine("[PRODUCTION_YIELD_MONITORING]xCommon.Get_Main_Field_Name({2}) Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace, strField_Name);
			}
			return "-";
		}

		public static string		Get_Reason_Code(string strReason_Code)
		{
			try
			{
				string strtext = xLanguage.Get_Text(string.Format("Reason_Code_{0}", strReason_Code.ToUpper()));
				if (string.IsNullOrWhiteSpace(strtext) != true) return strtext;
		
			}
			catch (Exception ex)
			{
				Console.WriteLine("[PRODUCTION_YIELD_MONITORING]xCommon.Get_Reason_Code({2}) Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace, strReason_Code);
			}
			return  xLanguage.Get_Text("Not_Define");
		}

		public static string		Get_Reason_Code_English(string strReason_Code)
		{
			try
			{
				if (xLanguage.ptLANGUAGE == xLanguage.teLANGUAGE.ENGLISH) return strReason_Code;
				else
				{
					string strtext = xLanguage.Get_Text(string.Format("Reason_Code_{0}", strReason_Code.ToUpper()), xLanguage.teLANGUAGE.ENGLISH);
					if (string.IsNullOrWhiteSpace(strtext) != true) return strtext;
				
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("[PRODUCTION_YIELD_MONITORING]xCommon.Get_Reason_Code_English({2}) Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace, strReason_Code);
			}
			return cNOT_DEFINE;
		}

		public static string		Get_Inspection_Type_English(string strInspection_Type)
		{
			try
			{
				if (xLanguage.ptLANGUAGE == xLanguage.teLANGUAGE.ENGLISH) return strInspection_Type;
				else
				{
					string strtext = xLanguage.Get_Text(string.Format("Inspection_Type_{0}", strInspection_Type.ToUpper()), xLanguage.teLANGUAGE.ENGLISH);
					if (string.IsNullOrWhiteSpace(strtext) != true) return strtext;
				
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("[PRODUCTION_YIELD_MONITORING]xCommon.Get_Inspection_Type_English({2}) Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace, strInspection_Type);
			}
			return "-";
		}

		public static string		Get_Inspection_Type(string strInspection_Type)
		{
			try
			{
				string strtext = xLanguage.Get_Text(string.Format("Inspection_Type_{0}", strInspection_Type.ToUpper()));
				if (string.IsNullOrWhiteSpace(strtext) != true) return strtext;
			
			}
			catch (Exception ex)
			{
				Console.WriteLine("[PRODUCTION_YIELD_MONITORING]xCommon.Get_Inspection_Type({2}) Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace, strInspection_Type);
			}
			return "-";
		}
	}
}
