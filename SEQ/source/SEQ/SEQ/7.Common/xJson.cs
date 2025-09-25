using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using EF.Factory;
using EF.Utility;

namespace SEQ
{
	public enum teJSON_TYPE_SEND
	{
		HEART_BEAT = 0,
		SET_RECIPE,
		GRAB_START,
	}

	public enum teJSON_TYPE_RECEIVE
	{
		UNKNOWN = 0,
		HEART_BEAT,
		RECIPE_ACK,
		GRAB_ACK,
		GRAB_DONE,
		PROCESS_DONE,
	}

	public class JSON_SECTION_HEART_BEAT
	{
		public string _cmd	{ get; set; }
		public uint _seq	{ get; set; }
	}

	public class JSON_SECTION_RECIPE
	{
		public string _cmd		{ get; set; }
		public uint _seq		{ get; set; }
		public string model		{ get; set; }
		public string bcr_use	{ get; set; }
	}

	public class JSON_SECTION_RECIPE_ACK
	{
		public string _cmd	{ get; set; }
		public uint _seq	{ get; set; }
		public string type	{ get; set; }
		public string judge { get; set; }
	}

	public class JSON_SECTION_GRAB_START
	{
		public string _cmd				{ get; set; }
		public uint _seq				{ get; set; }
		public List<uint> cell_index	{ get; set; }
		public string lot_id			{ get; set; }
		public string run_mode			{ get; set; }
		public string tray_id			{ get; set; }
		public string type				{ get; set; }
		public List<string> unique_id	{ get; set; }
		public uint unit_pos			{ get; set; }
		public List<uint> unit_no		{ get; set; }
		public int section { get; set; }
	}

	public class JSON_SECTION_GRAB_ACK
	{
		public string _cmd	{ get; set; }
		public uint _seq	{ get; set; }
		public string type	{ get; set; }
	}

	public class JSON_SECTION_GRAB_DONE
	{
		public string _cmd	{ get; set; }
		public uint _seq	{ get; set; }
		public string type	{ get; set; }
		public string judge { get; set; }
	}

	public class INSPECTION_JUDGE
	{
		public uint unit_no								{ get; set; }
		public string judge								{ get; set; }
		public string reason							{ get; set; }
		public string unique_id							{ get; set; }
		public double code_width						{ get; set; }              
		public double code_height						{ get; set; }             
		public double code_length						{ get; set; }             
		public double can_beading_length				{ get; set; }      
		public string can_length						{ get; set; }
		public string datacode_datacode					{ get; set; }
		public string image_path						{ get; set; }
	}

	public class JSON_SECTION_PROCESS_DONE
	{
		public string _cmd						{ get; set; }
		public uint _seq						{ get; set; }
		public string type						{ get; set; }
		public uint unit_pos					{ get; set; }
		public uint unit_no						{ get; set; }
		public string judge						{ get; set; }
		public string lot_id					{ get; set; }
		public string tray_id					{ get; set; }
		public int section						{ get; set; }	
		public List<INSPECTION_JUDGE> judges	{ get; set; }
	}

	public class xJson
	{
		private static iCommon_Log m_log = null;



		public static int	Set_Start(iFactory piFactory)
		{
			try
			{
				if (m_log == null)	m_log	= piFactory._Get_Handle_Common_Log("sequence");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "xCommon.Set_Start() Fail");
			}

			return -1;
		}

		public static int	Receive(string strPacket_Receive, xInspection_Data.teINSPECTION_MODULE teModule, out teJSON_TYPE_RECEIVE teType, out object oResult)
		{
			teType	= teJSON_TYPE_RECEIVE.UNKNOWN;
			oResult	= null;

			try
			{
				if		(strPacket_Receive.IndexOf("\"heartbeat\"") > 0)
				{
						teType	= teJSON_TYPE_RECEIVE.HEART_BEAT;
						oResult	= JsonConvert.DeserializeObject<JSON_SECTION_HEART_BEAT>(strPacket_Receive);
				}
				else if	(strPacket_Receive.IndexOf("\"recipe_ack\"") > 0)
				{
						teType	= teJSON_TYPE_RECEIVE.RECIPE_ACK;
						oResult	= JsonConvert.DeserializeObject<JSON_SECTION_RECIPE_ACK>(strPacket_Receive);
				}
				else if (strPacket_Receive.IndexOf("\"grab_ack\"") > 0)
				{
						teType	= teJSON_TYPE_RECEIVE.GRAB_ACK;
						oResult	= JsonConvert.DeserializeObject<JSON_SECTION_GRAB_ACK>(strPacket_Receive);
				}
				else if (strPacket_Receive.IndexOf("\"grab_done\"") > 0)
				{
						teType	= teJSON_TYPE_RECEIVE.GRAB_DONE;
						oResult	= JsonConvert.DeserializeObject<JSON_SECTION_GRAB_DONE>(strPacket_Receive);
				}
				else if (strPacket_Receive.IndexOf("\"process_done\"") > 0)
				{
						teType	= teJSON_TYPE_RECEIVE.PROCESS_DONE;
						oResult	= JsonConvert.DeserializeObject<JSON_SECTION_PROCESS_DONE>(strPacket_Receive);
				}
				else	throw new Exception("Not Define Message");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "xJson.Receive({0})", strPacket_Receive);

				return -1;
			}

			return 1;
		}

		public static int	Send(teJSON_TYPE_SEND teType, object oData, out string strPacket_Send)
		{
			strPacket_Send = "";

			try
			{
				switch (teType)
				{
					case teJSON_TYPE_SEND.HEART_BEAT:
						strPacket_Send = JsonConvert.SerializeObject((JSON_SECTION_HEART_BEAT)oData, Formatting.Indented);

						return 1;
					case teJSON_TYPE_SEND.SET_RECIPE:
						strPacket_Send = JsonConvert.SerializeObject((JSON_SECTION_RECIPE)oData, Formatting.Indented);

						return 1;
					case teJSON_TYPE_SEND.GRAB_START:
						strPacket_Send = JsonConvert.SerializeObject((JSON_SECTION_GRAB_START)oData, Formatting.Indented);

						return 1;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_log, ex, "xJson.Send({0})", teType);
			}

			return -1;
		}
	}
}
