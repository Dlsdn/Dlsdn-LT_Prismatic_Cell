using System;
using System.Collections.Generic;
using System.Threading;
using System.Runtime.InteropServices;
using EF.Collection;
using EF.Factory;
using EF.Log;
using EF.Utility;
using IO_INFO;



namespace SEQ
{
	class Driver_RTEX_R32IO_LCM : iDriver_Device
	{
		private struct tsSTACK_DATA
		{
			public string	strio_name;
			public string	strio_value;
			public bool		bsignal_reverse;
		}

		private struct tsDIGITAL_OUTPUT_MULTI
		{
			public uint		unmask;
			public uint		unvalue_add_0;
			public uint		unvalue_add_1;
			public uint		unvalue_add_2;
		}

		[StructLayout(LayoutKind.Explicit)]
		struct union4
		{
			[FieldOffset(0)]
			public float fdata;

			[FieldOffset(0)]
			public byte bydata1;

			[FieldOffset(1)]
			public byte bydata2;

			[FieldOffset(2)]
			public byte bydata3;

			[FieldOffset(3)]
			public byte bydata4;
		}

		[StructLayout(LayoutKind.Explicit)]
		struct union2
		{
			[FieldOffset(0)]
			public ushort usdata;

			[FieldOffset(0)]
			public byte bydata1;

			[FieldOffset(1)]
			public byte bydata2;
		}

		private iIO m_io						= null;
		private xLog m_xlog						= new xLog();
		private xCollection_Stack m_stack		= new xCollection_Stack();
		
		private union2 m_union2					= new union2();
		private union4 m_union4					= new union4();
		private byte[] m_bydata					= new byte[128];



		private Dictionary<string, tsDIGITAL_OUTPUT_MULTI> m_dtdigital_output_multi	= new Dictionary<string, tsDIGITAL_OUTPUT_MULTI>();

		private bool m_bload = false, m_bdeivce_open = false;

		private bool m_bstatus_fail = false;

		public override int _Object_Start(string strObject_Name, iFactory piFactory, iThread piThread, List<string> ltOption)
		{
			m_xlog._Set_Start(string.Format("log\\driver\\{0}\\", strObject_Name), xLog.teINTERVAL.HOUR, xLog.teHEADER.TIME);

			try
			{
				if (ltOption.Count != 1)	throw new Exception(string.Format("ltOption Count Fail : {0}", ltOption.Count));

				m_xlog._Write("************************************************************ Driver_RTEX_R32IO_LCM START ************************************************************");



				m_io	= piFactory._Get_Handle_IO();
				m_bload = piFactory._Get_Handle_Start()._Is_Driver_Run(strObject_Name) > 0;

				if (m_bload == true)
				{
					if (Open(int.Parse(ltOption[0])) < 0)	throw new Exception("Open() Fail");

					piThread._Register(1, 1000);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._Object_Start({0}, {1}) Fail", strObject_Name, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _Object_End()
		{
			try
			{
				if (m_bload == true)	Close();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._Object_End() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Object_Version(out List<string> ltData)
		{
			ltData = new List<string>();

			try
			{
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._Object_Version() Fail");

				return -1;
			}

			return 1;
		}

		public override int _Object_Async_Thread(int nThread_Number)
		{
			try
			{
				if		(nThread_Number == 1) Monitor_Node();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._Object_Async_Thread({0}) Fail", nThread_Number);

				return -1;
			}

			return 1;
		}

		public override int _Online_Check(string strIdentifier)
		{
			try
			{
				if (m_bdeivce_open == true)	return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._Online_Check({0}) Fail", strIdentifier);
			}

			return -1;
		}

		public override int _Digital_Input(string strName, List<string> ltDescriptor, string strUnit, List<string> ltOption, out string strValue)
		{
			strValue = "";

			try
			{
				if		(m_bdeivce_open != true)	throw new Exception("Device Not Open");
				else if (ltOption.Count != 2)		throw new Exception(string.Format("Option Count Fail : {0}", ltOption.Count));

				int nmodule_no	= int.Parse(ltOption[0]);
				int noffset		= int.Parse(ltOption[1]);
				uint unvalue	= 0;
				uint unresult	= CAXD.AxdiReadInportBit(nmodule_no, noffset, ref unvalue);
				
				if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXD.AxdiReadInportBit({0}, {1}) Fail : Return Code[{2}]", nmodule_no, noffset, unresult));
				strValue		= unvalue.ToString();

				m_bstatus_fail = false;

			}
			catch (Exception ex)
			{
				if(m_bstatus_fail == false)
                {
					m_bstatus_fail = true;
					xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._Digital_Input({0}, {1}, {2}, {3}) Fail", strName, ltDescriptor.Count, strUnit, ltOption.Count);
				}
				return -1;
			}
			return 1;
		}

		public override int _Digital_Output(string strName, List<string> ltDescriptor, string strUnit, List<string> ltOption, string strValue)
		{
			try
			{
				if		(m_bdeivce_open != true)	throw new Exception("Device Not Open");
				else if (ltOption.Count != 2 &&
						 ltOption.Count % 6 != 0)	throw new Exception(string.Format("Option Count Fail : {0}", ltOption.Count));

				uint unresult;
				int nmodule_no, noffset;
				if		(ltDescriptor.Count == 2)
				{
					nmodule_no	= int.Parse(ltOption[0]);
					noffset		= int.Parse(ltOption[1]);
					unresult	= CAXD.AxdoWriteOutportBit(nmodule_no, noffset, uint.Parse(strValue));
					if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXD.AxdoWriteOutportBit({0}, {1}) Fail : Return Code[{2}]", nmodule_no, noffset, unresult));
				}
				else if (ltOption.Count % 6 == 0)
				{
					string strkey;
					tsDIGITAL_OUTPUT_MULTI tsmulti;
					int nloop_max			= ltOption.Count / 6;
					uint unvalue			= 0;
					for (int nloop = 0; nloop < nloop_max; nloop++)
					{
						nmodule_no	= int.Parse(ltOption[nloop * 6 + 1]);
						strkey		= string.Format("{0}_{1}", strName, nloop);
						if (m_dtdigital_output_multi.ContainsKey(strkey) == true)
						{
							tsmulti								= m_dtdigital_output_multi[strkey];
						}
						else
						{
							tsmulti								= new tsDIGITAL_OUTPUT_MULTI();
							tsmulti.unmask						= Hex_To_Uint(ltOption[nloop * 6 + 2]);
							tsmulti.unvalue_add_0				= Hex_To_Uint(ltOption[nloop * 6 + 3]);
							tsmulti.unvalue_add_1				= Hex_To_Uint(ltOption[nloop * 6 + 4]);
							tsmulti.unvalue_add_2				= Hex_To_Uint(ltOption[nloop * 6 + 5]);

							m_dtdigital_output_multi[strkey]	= tsmulti;
						}

						unresult = CAXD.AxdoReadOutportDword(nmodule_no, 0, ref unvalue);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXD.AxdoReadOutportDword({0}) Fail : Return Code[{1}]", nmodule_no, unresult));
						
						switch (strValue)
						{
							case "1":	unresult = CAXD.AxdoWriteOutportDword(nmodule_no, 0, (uint)(unvalue & tsmulti.unmask) + tsmulti.unvalue_add_1);	break;
							case "2":	unresult = CAXD.AxdoWriteOutportDword(nmodule_no, 0, (uint)(unvalue & tsmulti.unmask) + tsmulti.unvalue_add_2);	break;
							default:	unresult = CAXD.AxdoWriteOutportDword(nmodule_no, 0, (uint)(unvalue & tsmulti.unmask) + tsmulti.unvalue_add_0);	break;
						}
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXD.AxdoWriteOutportDword({0}, {1}) Fail : Loop[{2}] Return Code[{3}]", nmodule_no, strValue, nloop, unresult));
					}

					tsSTACK_DATA tsstack_data		= new tsSTACK_DATA();
					tsstack_data.strio_name			= strName;
					tsstack_data.strio_value		= ltDescriptor[int.Parse(strValue)];
					tsstack_data.bsignal_reverse	= int.Parse(ltOption[0]) > 0;
					m_stack._Push(tsstack_data);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._Digital_Output({0}, {1}, {2}, {3}) Fail", strName, ltDescriptor.Count, strUnit, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _Analog_Input(string strName, double dMin, double dMax, int nDecimal, string strUnit, List<string> ltOption, out string strValue)
		{
			strValue = "";

			int nmodule_no  = int.Parse(ltOption[0]);
			int noffset		= int.Parse(ltOption[1]);
			int nstart_byte = int.Parse(ltOption[2]);
			int nsize		= int.Parse(ltOption[3]);

			if (nsize == 1)
			{
				m_union2.bydata1 = m_bydata[nstart_byte + 0];
				m_union2.bydata2 = 0;
			}
			else if (nsize == 2)
			{
				m_union2.bydata1 = m_bydata[nstart_byte + 0];
				m_union2.bydata2 = m_bydata[nstart_byte + 1];
			}
			else if (nsize == 4)
			{
				m_union4.bydata1 = m_bydata[nstart_byte + 0];
				m_union4.bydata2 = m_bydata[nstart_byte + 1];
				m_union4.bydata3 = m_bydata[nstart_byte + 2];
				m_union4.bydata4 = m_bydata[nstart_byte + 3];
			}

			try
			{
				double unvalue = 0;
				uint unresult = CAXA.AxaoReadVoltage(noffset, ref unvalue);

				//switch (nmodule_no)
				//{
				//	case 2:
				//		switch (noffset)
				//		{
				//			case 0:
				//				if ((int)m_union2.usdata > 32511 || (int)m_union2.usdata < 512) strValue = dMin.ToString();
				//				else strValue = ((int)m_union2.usdata * dMax / 27648.0).ToString();

				//				break;
				//		}

				//		break;
				//}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._Analog_Input({0}, {1}, {2}, {3}, {4}) Fail", strName, dMin, dMax, nDecimal, strUnit, ltOption);

				return -1;
			}

			return 1;
		}

		public override int _Analog_Output(string strName, double dMin, double dMax, int nDecimal, string strUnit, List<string> ltOption, string strValue)
		{
			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._Analog_Output({0}, {1}, {2}, {3}, {4}) Fail", strName, dMin, dMax, nDecimal, strUnit, ltOption);

				return -1;
			}

			return 1;
		}

		public override int _String_Input(string strName, string strUnit, List<string> ltOption, out string strValue)
		{
			strValue = "";

			try
			{
				if		(m_bdeivce_open != true)	throw new Exception("Device Not Open");
				else if (ltOption.Count % 4 != 0)	throw new Exception(string.Format("Option Count Fail : {0}", ltOption.Count));

				bool bsignal_reverse	= int.Parse(ltOption[0]) > 0;
				int nloop_max			= ltOption.Count / 4;
				int nmodule_no, noffset, nread_max;
				uint unresult, unvalue = 0;
				for (int nloop = 0; nloop < nloop_max; nloop++)
				{
					nmodule_no		= int.Parse(ltOption[nloop * 4 + 1]);
					noffset			= int.Parse(ltOption[nloop * 4 + 2]);
					nread_max		= int.Parse(ltOption[nloop * 4 + 3]);
					unresult		= CAXD.AxdiReadInportDword(nmodule_no, 0, ref unvalue);
					if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXD.AxdiReadInportDword({0}, {1}) Fail : Return Code[{2}]", nmodule_no, noffset, unresult));

					if (bsignal_reverse == true)
					{
						for (int nread = 0; nread < nread_max; nread++)
						{
							strValue += (unvalue & (uint)Math.Pow(2, noffset)) > 0 ? "0" : "1";
							noffset++;
						}
					}
					else
					{
						for (int nread = 0; nread < nread_max; nread++)
						{
							strValue += (unvalue & (uint)Math.Pow(2, noffset)) > 0 ? "1" : "0";
							noffset++;
						}
					}
				}

				tsSTACK_DATA tsstack_data		= new tsSTACK_DATA();
				tsstack_data.strio_name			= strName;
				tsstack_data.strio_value		= strValue;
				tsstack_data.bsignal_reverse	= bsignal_reverse;
				m_stack._Push(tsstack_data);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._String_Input({0}, {1}) Fail", strName, ltOption.Count);

				return -1;
			}

			return 1;
		}

		public override int _String_Output(string strName, string strUnit, List<string> ltOption, string strValue)
		{
			try
			{
				if		(m_bdeivce_open != true)	throw new Exception("Device Not Open");
				else if (ltOption.Count % 4 != 0)	throw new Exception(string.Format("Option Count Fail : {0}", ltOption.Count));

				bool bsignal_reverse	= int.Parse(ltOption[0]) > 0;
				int nloop_max			= ltOption.Count / 4;
				int nmodule_no, noffset, nwrite_max;
				uint unresult, unvalue_get = 0, unvalue_set = 0, unmask;
				for (int nloop = 0; nloop < nloop_max; nloop++)
				{
					nmodule_no	= int.Parse(ltOption[nloop * 4 + 1]);
					noffset		= int.Parse(ltOption[nloop * 4 + 2]);
					nwrite_max	= int.Parse(ltOption[nloop * 4 + 3]);
					unresult	= CAXD.AxdoReadOutportDword(nmodule_no, 0, ref unvalue_get);
					if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXD.AxdiReadInportDword({0}, {1}) Fail : Return Code[{2}]", nmodule_no, noffset, unresult));

					unmask		= 0;
					if (bsignal_reverse == true)
					{
						for (int nindex = 0; nindex < 32; nindex++)
						{
							if (nindex < noffset ||
								nindex >= (noffset + nwrite_max))	unmask		+= (uint)Math.Pow(2, nindex);
							else									unvalue_set += (uint)(strValue[nindex - noffset] == '0' ? Math.Pow(2, nindex) : 0);
						}
					}
					else
					{
						for (int nindex = 0; nindex < 32; nindex++)
						{
							if (nindex < noffset ||
								nindex >= (noffset + nwrite_max))	unmask		+= (uint)Math.Pow(2, nindex);
							else									unvalue_set += (uint)(strValue[nindex - noffset] != '0' ? Math.Pow(2, nindex) : 0);
						}
					}
					unvalue_set		+= (uint)(unvalue_get & unmask);

					unresult = CAXD.AxdoWriteOutportDword(nmodule_no, 0, unvalue_set);
					if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXD.AxdoWriteOutportDword({0}, {1}) Fail : Return Code[{2}]", nmodule_no, noffset, unresult));
				}

				tsSTACK_DATA tsstack_data		= new tsSTACK_DATA();
				tsstack_data.strio_name			= strName;
				tsstack_data.strio_value		= strValue;
				tsstack_data.bsignal_reverse	= bsignal_reverse;
				m_stack._Push(tsstack_data);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM._String_Output({0}, {1}, {2}) Fail", strName, strUnit, ltOption.Count);

				return -1;
			}

			return 1;
		}



		private int			Open(int nModule_Count_DIO)
		{
			try
			{
				m_xlog._Write("Driver_RTEX_R32IO_LCM.Open() Start");

				#region CHECK OPEN
				uint unresult = 0;
				
				if (CAXL.AxlIsOpened() != (int)AXT_BOOLEAN.TRUE)
				{
					unresult = CAXL.AxlOpen(7);
					if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXL.AxlOpen(7) Fail\nReturn Code : {0}", unresult));
					m_xlog._Write("CAXL.AxlOpen(7) Success");
				}
				#endregion

				#region CHECK DIO
				uint unio_module_exist = 0, unmodule_id = 0;
				int nmodule_count = 0, nmodule_no = 0, nboard_no = 0, nmodule_pos = 0;

				if (nModule_Count_DIO > 0)
				{
					#region CAXD.AxdInfoIsDIOModule()
					unresult = CAXD.AxdInfoIsDIOModule(ref unio_module_exist);
					if		(unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)					throw new Exception(string.Format("CAXD.AxdInfoIsDIOModule() Fail\nReturn Code : {0}", unresult));
					else if ((AXT_EXISTENCE)unio_module_exist != AXT_EXISTENCE.STATUS_EXIST)	throw new Exception(string.Format("CAXD.AxdInfoIsDIOModule() Check Fail\nValue : {0}", unio_module_exist));
					m_xlog._Write("CAXD.AxdInfoIsDIOModule() Success");
					#endregion

					#region CAXD.AxdInfoGetModuleCount()
					unresult = CAXD.AxdInfoGetModuleCount(ref nmodule_count);
					if		(unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXD.AxdInfoGetModuleCount() Fail\nReturn Code : {0}", unresult));
					else if (nmodule_count != nModule_Count_DIO)				throw new Exception(string.Format("CAXD.AxdInfoGetModuleCount() Check Fail\nReal vs Read[{0} != {1}]", nModule_Count_DIO, nmodule_count));
					m_xlog._Write("CAXD.AxdInfoGetModuleCount() Success : {0}", nmodule_count);
					#endregion

					#region CAXD.AxdInfoGetModule()
					for (nmodule_no = 0; nmodule_no < nmodule_count; nmodule_no++)
					{
						unresult = CAXD.AxdInfoGetModule(nmodule_no, ref nboard_no, ref nmodule_pos, ref unmodule_id);
						if (unresult != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)	throw new Exception(string.Format("CAXD.AxdInfoGetModule({0}) Fail\nReturn Code : {1}", nmodule_no, unresult));
						m_xlog._Write("CAXD.AxdInfoGetModule() Success [ModuleNo : {0}, BoardNo : {1}, ModulePos : {2}, ModuleID : {3}]", nmodule_no, nboard_no, nmodule_pos, ((AXT_MODULE)unmodule_id));
					}
					#endregion
				}
				#endregion

				m_bdeivce_open = true;
				
				m_io._Set(gi.me.dIO_Communication, gd.me.dIO_Communication.Online);

				m_xlog._Write("Driver_RTEX_R32IO_LCM.Open() End");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM.Open({0}) Fail", nModule_Count_DIO);

				return -1;
			}

			return 1;
		}

		private int			Close()
		{
			try
			{
				m_xlog._Write("Driver_RTEX_R32IO_LCM.Close() Start");

				if (CAXL.AxlIsOpened() == (int)AXT_BOOLEAN.TRUE)	CAXL.AxlClose();

				m_bdeivce_open = false;

				m_io._Set(gi.me.dIO_Communication, gd.me.dIO_Communication.Offline);

				m_xlog._Write("Driver_RTEX_R32IO_LCM.Close() End");
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM.Close() Fail");

				return -1;
			}

			return 1;
		}

		private void		Monitor_Node()
        {
			int nnode = 0;
			uint unresult;
			List<uint> ltnode_connection = new List<uint>();


			for (nnode = 0; nnode < xDefine.cIO_COUNT; nnode++)	ltnode_connection.Add(0);

			while (true)
			{
				try
				{
					for (nnode = 0; nnode < xDefine.cIO_COUNT; nnode++)	
					{
						unresult = CAXL.AxlGetModuleNodeStatus(0, nnode);

						if (ltnode_connection[nnode] != unresult)
						{
							ltnode_connection[nnode] = unresult;

							m_io._Set(string.Format(gi.me.dIO_Node_Connection_XX, nnode + 1), unresult == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS ? gd.me.dIO_Node_Connection_XX.Online : gd.me.dIO_Node_Connection_XX.Offline);
						}
					}

					Thread.Sleep(1000 * 3);
				}
				catch (Exception ex)
				{
					xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM.Monitor_Node() Fail");
				}
			}
		}

		private uint		Hex_To_Uint(string strHex)
		{
			uint unvalue = 0;

			try
			{
				uint uncurrent = 0;
				strHex = strHex.Replace("0x", "").Replace("0X", "").ToUpper();
				for (int nindex = 0; nindex < strHex.Length; nindex++)
				{
					switch (strHex[nindex])
					{
						case 'F':	uncurrent = 15;	break;
						case 'E':	uncurrent = 14;	break;
						case 'D':	uncurrent = 13;	break;
						case 'C':	uncurrent = 12;	break;
						case 'B':	uncurrent = 11;	break;
						case 'A':	uncurrent = 10;	break;
						default:	uncurrent = uint.Parse(strHex[nindex].ToString());	break;
					}

					unvalue += uncurrent * (uint)Math.Pow(16, strHex.Length - nindex - 1);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[SEQ]Driver_RTEX_R32IO_LCM.Hex_To_Uint({0}) Fail", strHex);
			}

			return unvalue;
		}
	}
}
