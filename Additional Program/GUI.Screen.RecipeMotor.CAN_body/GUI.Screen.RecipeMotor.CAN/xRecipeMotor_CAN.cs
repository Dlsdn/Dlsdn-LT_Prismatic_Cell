using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Text;
using System.IO;
using System.Linq;
using System.ComponentModel;
using EF.Factory;
using EF.Log;
using EF.Utility;
using GUI.Screen.RecipeMotor.CAN;



namespace SEQ
{
		public	enum	teMT_NAME
	{
		[DefaultValueAttribute("Load Picker1 Y")]
		LD_PICKER1_Y	= 0,
		[DefaultValueAttribute("Load Picker1 X")]
		LD_PICKER1_X,
		[DefaultValueAttribute("Load Picker1 Z")]
		LD_PICKER1_Z,
		[DefaultValueAttribute("Load Picker1 Pitch")]
		LD_PICKER1_PITCH,

		[DefaultValueAttribute("Load Reverse R")]
		LD_REVERSE_R,

		[DefaultValueAttribute("Load Picker2 Y")]
		LD_PICKER2_Y,
		[DefaultValueAttribute("Load Picker2 Z")]
		LD_PICKER2_Z,

		[DefaultValueAttribute("Insp Inside1 Align X")]
		IS_INSIDE1_ALIGN_X,
		[DefaultValueAttribute("Insp Inside1 Align Y")]
		IS_INSIDE1_ALIGN_Y,
		[DefaultValueAttribute("Insp Inside1 Stage X")]
		IS_INSIDE1_STAGE_X,

		[DefaultValueAttribute("Insp Inside2 Align X")]
		IS_INSIDE2_ALIGN_X,
		[DefaultValueAttribute("Insp Inside2 Align Y")]
		IS_INSIDE2_ALIGN_Y,
		[DefaultValueAttribute("Insp Inside2 Stage X")]
		IS_INSIDE2_STAGE_X,

		[DefaultValueAttribute("Insp Inside Mirror Front T")]
		IS_INSIDE_MIRROR_FRONT_T,
		[DefaultValueAttribute("Insp Inside Mirror Rear T")]
		IS_INSIDE_MIRROR_REAR_T,
		[DefaultValueAttribute("Insp Inside Mirror Top Z")]
		IS_INSIDE_TOP_Z,
		[DefaultValueAttribute("Insp Inside Mirror Front X")]
		IS_INSIDE_MIRROR_FRONT_X,
		[DefaultValueAttribute("Insp Inside Mirror Rear X")]
		IS_INSIDE_MIRROR_REAR_X,

		[DefaultValueAttribute("Insp Inside Mirror Left T")]
		IS_INSIDE_MIRROR_LEFT_T,
		[DefaultValueAttribute("Insp Inside Mirror Right T")]
		IS_INSIDE_MIRROR_RIGHT_T,
		[DefaultValueAttribute("Insp Inside Mirror Left Z")]
		IS_INSIDE_MIRROR_LEFT_Z,
		[DefaultValueAttribute("Insp Inside Mirror Right Z")]
		IS_INSIDE_MIRROR_RIGHT_Z,


		[DefaultValueAttribute("Insp Long Picker1 X")]
		IS_LONG_PICKER1_X,
		[DefaultValueAttribute("Insp Long Picker1 Z")]
		IS_LONG_PICKER1_Z,

		[DefaultValueAttribute("Insp Long Picker2 X")]
		IS_LONG_PICKER2_X,
		[DefaultValueAttribute("Insp Long Picker2 Z")]
		IS_LONG_PICKER2_Z,

		[DefaultValueAttribute("Insp Long CAM Left Y")]
		IS_LONG_CAM_LEFT_Y,
		[DefaultValueAttribute("Insp Long CAM Right Y")]
		IS_LONG_CAM_RIGHT_Y,

		[DefaultValueAttribute("Insp Short Stage X")]
		IS_SHORT_STAGE_X,
		[DefaultValueAttribute("Insp Short Stage Align")]
		IS_SHORT_ALIGN_X,

		[DefaultValueAttribute("Insp Short CAM Left Y")]
		IS_SHORT_CAM_LEFT_Y,
		[DefaultValueAttribute("Insp Short CAM Left Z")]
		IS_SHORT_CAM_LEFT_Z,
		
		[DefaultValueAttribute("Insp Short CAM Right Y")]
		IS_SHORT_CAM_RIGHT_Y,
		[DefaultValueAttribute("Insp Short CAM Right Z")]
		IS_SHORT_CAM_RIGHT_Z,

		[DefaultValueAttribute("Unload Picker Y")]
		UD_PICKER_Y,
		[DefaultValueAttribute("Unload Picker Z")]
		UD_PICKER_Z,

		[DefaultValueAttribute("NG Stage X")]
		NG_STAGE_X,
		[DefaultValueAttribute("Unload Reverse R")]
		UD_REVERSE_R,

		[DefaultValueAttribute("OK Picker Y")]
		OK_PICKER_Y,
		[DefaultValueAttribute("OK Picker X")]
		OK_PICKER_X,
		[DefaultValueAttribute("OK Picker Z")]
		OK_PICKER_Z,
		[DefaultValueAttribute("OK Picker Pitch")]
		OK_PICKER_PITCH,

		[DefaultValueAttribute("NG Picker Y")]
		NG_PICKER_Y,
		[DefaultValueAttribute("NG Picker X")]
		NG_PICKER_X,
		[DefaultValueAttribute("NG Picker Z")]
		NG_PICKER_Z,
		[DefaultValueAttribute("NG Picker Pitch")]
		NG_PICKER_PITCH,
	}

	public	enum	teMT_POS
	{
		[DefaultValueAttribute("Wait")]
		WAIT	= 0,

		[DefaultValueAttribute("Pick_CST1 Start")]
		PICK_CST1_START,
		[DefaultValueAttribute("Pick_CST1 End")]
		PICK_CST1_END,
		[DefaultValueAttribute("Pick_CST2 Start")]
		PICK_CST2_START,
		[DefaultValueAttribute("Pick_CST2 End")]
		PICK_CST2_END,

		[DefaultValueAttribute("Pick")]
		PICK,
		[DefaultValueAttribute("Place")]
		PLACE,

		[DefaultValueAttribute("Place_Start")]
		PLACE_START,
		[DefaultValueAttribute("Place_End")]
		PLACE_END,
		[DefaultValueAttribute("Place_Fast")]
		PLACE_FAST,
		[DefaultValueAttribute("Place_Slow")]
		PLACE_SLOW,

		[DefaultValueAttribute("Reverse")]
		REVERSE,

		[DefaultValueAttribute("Pick_Start")]
		PICK_START,
		[DefaultValueAttribute("Pick_End")]
		PICK_END,
		[DefaultValueAttribute("Pick_Fast")]
		PICK_FAST,
		[DefaultValueAttribute("Pick_Slow")]
		PICK_SLOW,

		[DefaultValueAttribute("Align")]
		ALIGN,
		[DefaultValueAttribute("Insp1")]
		INSP1,
		[DefaultValueAttribute("Insp2")]
		INSP2,
		[DefaultValueAttribute("Insp3")]
		INSP3,
		[DefaultValueAttribute("Insp4")]
		INSP4,
		[DefaultValueAttribute("Unload")]
		UNLOAD,

		[DefaultValueAttribute("Place_OK1 Start")]
		PLACE_OK1_START,
		[DefaultValueAttribute("Place_OK1 End")]
		PLACE_OK1_END,
		[DefaultValueAttribute("Place_OK1 Fast")]
		PLACE_OK1_FAST,
		[DefaultValueAttribute("Place_OK1 Slow")]
		PLACE_OK1_SLOW,
		[DefaultValueAttribute("Place_OK2 Start")]
		PLACE_OK2_START,
		[DefaultValueAttribute("Place_OK2 End")]
		PLACE_OK2_END,
		[DefaultValueAttribute("Place_OK2 Fast")]
		PLACE_OK2_FAST,
		[DefaultValueAttribute("Place_OK2 Slow")]
		PLACE_OK2_SLOW,

		[DefaultValueAttribute("Unknown")]
		UNKNOWN,
	}

	public	enum	teMT_VEL
	{
		[DefaultValueAttribute("Normal")]
		NORMAL	= 0,
		[DefaultValueAttribute("Slow")]
		SLOW,
	}

	public	enum	teRCP_NAME
	{
		[DefaultValueAttribute("Cassette_Column_Count")]
		CASSETTE_COL_CNT	= 0,
	}

	public	class	xRcpDef
	{
		public	enum	teMOTOR_TYPE
		{
			SERVO	= 0,
			STEP,
		}

		public	enum	teVEL_SET_TYPE
		{
			SEPARATE	= 0,
			GROUP,
		}

		public	enum	teRECIPE_SECTION
		{
			UNKNOWN	= 0,
			BODY,
			MOTOR_POS,
			MOTOR_VEL,
		}

		public	enum	teRCP_MT_ITEM
		{
			MOTOR_NAME	= 0,
			TYPE,
			MOTOR_NO,
			POS_NAME,
			POS_KEY,
			POS,

			MAX,
		}

		public	enum	teRCP_MT_VEL_ITEM
		{
			MOTOR_NAME	= 0,
			TYPE,
			MOTOR_NO,
			VEL_NAME,
			VEL_KEY,
			VEL,
			ACC,
			DEC,

			MAX,
		}

		public	struct	tsVEL
		{
			public	double	dvel;
			public	double	dacc;
			public	double	ddec;

			public	tsVEL(double dVel, double dAcc, double dDec)
			{
				dvel	= dVel;
				dacc	= dAcc;
				ddec	= dDec;
			}

			public	tsVEL	Set(double dVel, double dAcc, double dDec)
			{
				dvel	= dVel;
				dacc	= dAcc;
				ddec	= dDec;
		
				return this;
			}

			public	tsVEL	Clear()
			{
				dvel	= 1;
				dacc	= 1;
				ddec	= 1;

				return this;
			}
		}

		public	struct	tsPOS_INFO
		{
			public	string	Pos;
			public	string	Vel;
			public	string	Acc;
			public	string	Dec;

			public	tsPOS_INFO(double dPos, double dVel, double dAcc, double dDec)
			{
				Pos	= dPos.ToString();
				Vel	= dVel.ToString();
				Acc	= dAcc.ToString();
				Dec	= dDec.ToString();
			}

			public	tsPOS_INFO	Clear()
			{
				Pos	= "0";
				Vel	= "1";
				Acc	= "1";
				Dec	= "1";

				return this;
			}
		}

		public	struct	tsMOTOR
		{
			public	teMOTOR_TYPE		motor_type;
			public	string				strmotor_no;
			public	string				str_axis;
			public	int					nunit;
			public	string				strio_current_position;
			public	string				strio_current_position_unknown_text;
			public	ConcurrentDictionary<string, double>	dtpos;
			public	ConcurrentDictionary<string, tsVEL>		dtvel;

			public	string				strdir_img;
			public	string				strhome_dir;
			public	bool				bdir_reverse;
		}

		public	const string cFORMAT_FILE_PATH				= "{0}{1}.rcp";
		public	const string cRECIPE_FILE_DATA_SPLIT_CHAR	= "@";
	}

	public class xRecipeMotor_CAN
	{
		private iIO m_io					= null;
		private xLog m_xlog					= new xLog();
		private xUtility_Path m_xpath		= new xUtility_Path();
		private xUtility_Split m_xsplit		= new xUtility_Split();

		private string m_strfolder_recipe	= "";

		public	ConcurrentDictionary<string, string>			m_dtbody			= new ConcurrentDictionary<string, string>();
		private	ConcurrentDictionary<string, xRcpDef.tsMOTOR>	m_dtmotor_axis		= new ConcurrentDictionary<string, xRcpDef.tsMOTOR>();
		public	ConcurrentDictionary<string, double>			m_dtmotor_pos_key	= new ConcurrentDictionary<string, double>();
		public	ConcurrentDictionary<string, xRcpDef.tsVEL>		m_dtmotor_vel_key	= new ConcurrentDictionary<string, xRcpDef.tsVEL>();



		/// <summary>
		/// CAN 검사기 Recipe File Read 함수 호출 전 설정 함수
		/// </summary>
		/// <param name="strFolder_Recipe">레시피 스크린 설정 파일에 기록된 레시피 폴더 경로 설정</param>
		/// <returns>> 0 : OK, < 0 : NG</returns>
		public	int		Set_Start(iIO io, string strFolder_Recipe)
		{
			if (m_xlog._Started() != true)
			{
				m_xlog._Set_Start("log\\xrecipe_can\\", xLog.teINTERVAL.HOUR, xLog.teHEADER.TIME);
			}
			else
			{
				return 1;
			}

			try
			{
				m_io	= io;

				m_xpath._Make_Path(strFolder_Recipe, out m_strfolder_recipe);
				m_strfolder_recipe = (m_strfolder_recipe + "\\").Replace("\\\\", "\\");
				if (m_xpath._Is_Directory(m_strfolder_recipe) < 0)
				{
					m_xpath._Make_Directory(m_strfolder_recipe);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, xCommon.Make_Log_Msg("({0}) Fail", strFolder_Recipe));

				return -1;
			}

			return 1;
		}

		/// <summary>
		/// CAN 검사기 Recipe File Read 함수
		/// </summary>
		/// <param name="strRecipe_File_Name">확장자 제거한 레시피 파일명</param>
		/// <param name="dtRecipe_Body_Data">결과값 리턴. Key : 레시피 스크린 설정 파일에 기록된 KeyName, Value : KeyName에 해당하는 값</param>
		/// <returns>> 0 : OK, < 0 : NG</returns>
		/// 
		public	int		Recipe_Read(string strFile_Name, out string strErrMsg)
		{
			strErrMsg	= string.Empty;

			try
			{
				m_dtbody.Clear();
				m_dtmotor_axis.Clear();
				m_dtmotor_pos_key.Clear();
				m_dtmotor_vel_key.Clear();

				return Recipe_Read(strFile_Name, null, ref m_dtbody, ref m_dtmotor_axis, out strErrMsg);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}) Fail", strFile_Name));

				return -1;
			}
		}

		public int		Recipe_Read(string strFile_Name, List<string> ltBodyKey, ref ConcurrentDictionary<string, string> dtBody, ref ConcurrentDictionary<string, xRcpDef.tsMOTOR> dtMotor, out string strErrMsg)
		{
			strErrMsg	= string.Empty;

			try
			{
				string strfile = string.Format(xRcpDef.cFORMAT_FILE_PATH, m_strfolder_recipe, strFile_Name);
				if (m_xpath._Is_File(strfile) < 0)
				{
					throw new Exception("File not exist");
				}
				
				using (StreamReader sr = new StreamReader(strfile, Encoding.Default))
				{
					xRcpDef.teRECIPE_SECTION	tesection	= xRcpDef.teRECIPE_SECTION.BODY;
					string		strget;
					bool		bmotor_add	= dtMotor.Count == 0;

					List<string> ltsplit;

					foreach (var motor in dtMotor)
					{
						foreach (var pos in motor.Value.dtpos)
						{
							motor.Value.dtpos[pos.Key]	= motor.Value.dtpos[pos.Key]	= 0;
						}
						
						foreach (var vel in motor.Value.dtvel)
						{
							motor.Value.dtvel[vel.Key]	= motor.Value.dtvel[vel.Key].Clear();
						}
					}

					while ((strget = sr.ReadLine()) != null)
					{
						if		(strget.Length < 1)
						{
							continue;
						}

						if		(strget.Contains("[Body]") == true)
						{
							tesection	= xRcpDef.teRECIPE_SECTION.BODY;
							continue;
						}
						else if (strget.Contains("[MotorPos]") == true  ||  strget.Contains("[Motor]") == true)
						{
							tesection	= xRcpDef.teRECIPE_SECTION.MOTOR_POS;
							continue;
						}
						else if (strget.Contains("[MotorVel]") == true)
						{
							tesection	= xRcpDef.teRECIPE_SECTION.MOTOR_VEL;
							continue;
						}

						switch (tesection)
						{
							case xRcpDef.teRECIPE_SECTION.BODY :
								{ 
									if		(m_xsplit._Set_Split(strget.Trim(), xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR, StringSplitOptions.RemoveEmptyEntries, out ltsplit) != 2)
									{
										strErrMsg = "RECIPE FILE BODY READ FAIL";

										throw new Exception(string.Format("Recipe file read text : {0}\nSyntax error", strget));
									}
									else if (ltBodyKey != null  &&  ltBodyKey.Contains(ltsplit[0].Trim()) != true)
									{
										strErrMsg = "RECIPE FILE BODY READ FAIL";

										throw new Exception(string.Format("Recipe file read text : {0}\nKey value : {1}\nKey not exist", strget, ltsplit[0]));
									}

									dtBody[ltsplit[0].Trim()] = ltsplit[1].Trim();
								}
								break;

							case xRcpDef.teRECIPE_SECTION.MOTOR_POS :
								{
									if (m_xsplit._Set_Split(strget.Trim(), xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR, StringSplitOptions.RemoveEmptyEntries, out ltsplit) < (int)xRcpDef.teRCP_MT_ITEM.MAX)
									{
										strErrMsg = "RECIPE FILE MOTOR READ FAIL";

										throw new Exception(string.Format("Recipe file read text : {0}\nSyntax error", strget));
									}

									xRcpDef.tsMOTOR	tsmotor;
									string			strmotor_name	= ltsplit[(int)xRcpDef.teRCP_MT_ITEM.MOTOR_NAME].Trim();
									string			strpos_name		= ltsplit[(int)xRcpDef.teRCP_MT_ITEM.POS_NAME].Trim();

									#if GUI_SCREEN_RECIPE
									if (dtMotor.ContainsKey(ltsplit[(int)xRcpDef.teRCP_MT_ITEM.MOTOR_NAME]) == false)
									{
										if (bmotor_add == false)			continue;

										tsmotor			= new xRcpDef.tsMOTOR();
										tsmotor.dtpos	= new ConcurrentDictionary<string, double>();
										tsmotor.dtvel	= new ConcurrentDictionary<string, xRcpDef.tsVEL>();
										tsmotor.motor_type	= ltsplit[(int)xRcpDef.teRCP_MT_ITEM.TYPE].Trim() == "SV" ? xRcpDef.teMOTOR_TYPE.SERVO :  xRcpDef.teMOTOR_TYPE.STEP;
										tsmotor.strmotor_no	= ltsplit[(int)xRcpDef.teRCP_MT_ITEM.MOTOR_NO].Trim();
									}
									else
									{
										if (bmotor_add == false  &&  dtMotor[strmotor_name].dtpos.ContainsKey(strpos_name) == false)			continue;

										tsmotor	= dtMotor[strmotor_name];
									}
									#else
									if (dtMotor.ContainsKey(ltsplit[(int)xRcpDef.teRCP_MT_ITEM.MOTOR_NAME]) == false)
									{
										if (bmotor_add == false)			continue;

										tsmotor			= new xRcpDef.tsMOTOR();
										tsmotor.dtpos	= new ConcurrentDictionary<string, double>();
										tsmotor.dtvel	= new ConcurrentDictionary<string, xRcpDef.tsVEL>();
									}
									else
									{
										if (bmotor_add == false  &&  dtMotor[strmotor_name].dtpos.ContainsKey(strpos_name) == false)			continue;

										tsmotor	= dtMotor[strmotor_name];
									}
									tsmotor.motor_type	= ltsplit[(int)xRcpDef.teRCP_MT_ITEM.TYPE].Trim() == "SV" ? xRcpDef.teMOTOR_TYPE.SERVO :  xRcpDef.teMOTOR_TYPE.STEP;
									tsmotor.strmotor_no	= ltsplit[(int)xRcpDef.teRCP_MT_ITEM.MOTOR_NO].Trim();
									#endif
								
									tsmotor.dtpos[strpos_name]	= double.Parse(ltsplit[(int)xRcpDef.teRCP_MT_ITEM.POS]);
									dtMotor[strmotor_name]		= tsmotor;

									m_dtmotor_pos_key[ltsplit[(int)xRcpDef.teRCP_MT_ITEM.POS_KEY].Trim()]	= double.Parse(ltsplit[(int)xRcpDef.teRCP_MT_ITEM.POS]);
								}
								break;

							case xRcpDef.teRECIPE_SECTION.MOTOR_VEL :
								{
									if (m_xsplit._Set_Split(strget.Trim(), xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR, StringSplitOptions.RemoveEmptyEntries, out ltsplit) < (int)xRcpDef.teRCP_MT_VEL_ITEM.MAX)
									{
										strErrMsg = "RECIPE FILE MOTOR READ FAIL";

										throw new Exception(string.Format("Recipe file read text : {0}\nSyntax error", strget));
									}

									xRcpDef.tsMOTOR	tsmotor;
									string			strmotor_name	= ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.MOTOR_NAME].Trim();
									string			strvel_name		= ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.VEL_NAME].Trim();

									#if GUI_SCREEN_RECIPE
									if (dtMotor.ContainsKey(ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.MOTOR_NAME]) == false)
									{
										if (bmotor_add == false)			continue;

										tsmotor			= new xRcpDef.tsMOTOR();
										tsmotor.dtpos	= new ConcurrentDictionary<string, double>();
										tsmotor.dtvel	= new ConcurrentDictionary<string, xRcpDef.tsVEL>();
										tsmotor.motor_type	= ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.TYPE].Trim() == "SV" ? xRcpDef.teMOTOR_TYPE.SERVO : xRcpDef.teMOTOR_TYPE.STEP;
										tsmotor.strmotor_no	= ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.MOTOR_NO].Trim();
									}
									else
									{
										if (bmotor_add == false  &&  dtMotor[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			continue;

										tsmotor	= dtMotor[strmotor_name];
									}
									#else
									if (dtMotor.ContainsKey(ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.MOTOR_NAME]) == false)
									{
										if (bmotor_add == false)			continue;

										tsmotor			= new xRcpDef.tsMOTOR();
										tsmotor.dtpos	= new ConcurrentDictionary<string, double>();
										tsmotor.dtvel	= new ConcurrentDictionary<string, xRcpDef.tsVEL>();
									}
									else
									{
										if (bmotor_add == false  &&  dtMotor[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			continue;

										tsmotor	= dtMotor[strmotor_name];
									}
									tsmotor.motor_type	= ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.TYPE].Trim() == "SV" ? xRcpDef.teMOTOR_TYPE.SERVO : xRcpDef.teMOTOR_TYPE.STEP;
									tsmotor.strmotor_no	= ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.MOTOR_NO].Trim();
									#endif

									xRcpDef.tsVEL	vel	= new xRcpDef.tsVEL(double.Parse(ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.VEL]),
																			double.Parse(ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.ACC]),
																			double.Parse(ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.DEC]));

									tsmotor.dtvel[strvel_name]	= vel;
									dtMotor[strmotor_name]		= tsmotor;

									m_dtmotor_vel_key[ltsplit[(int)xRcpDef.teRCP_MT_VEL_ITEM.VEL_KEY].Trim()]	= vel;
								}
								break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}) Fail", strFile_Name));

				return -1;
			}

			return 1;
		}

		public int		Recipe_Write(string strFile_Name, ConcurrentDictionary<string, string> dtBody, ConcurrentDictionary<string, xRcpDef.tsMOTOR> dtMotor)
		{
			try
			{
				StringBuilder sb = new StringBuilder();

				sb.Append("[Body]");
				sb.AppendLine();
				foreach (var body in dtBody)
				{
					sb.AppendFormat("{0}{1}{2}", body.Key, xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR, body.Value);
					sb.AppendLine();
				}

				sb.Append("[MotorPos]");
				sb.AppendLine();
				string	strmotor_type	= "SV";
				string	strmot_key;

				foreach (var motor in dtMotor.OrderBy(kvp => kvp.Key))
				{
					strmotor_type	= (motor.Value.motor_type == xRcpDef.teMOTOR_TYPE.SERVO) ? "SV" : "ST";

					foreach (var dpos in motor.Value.dtpos)
					{
						strmot_key	= string.Format("{0}_{1}", motor.Key.Trim(), dpos.Key.Trim());
						strmot_key	= strmot_key.Replace(' ', '_');

						sb.AppendFormat("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}",
										motor.Key,					xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										strmotor_type,				xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										motor.Value.strmotor_no,	xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										dpos.Key,					xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										strmot_key,					xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										dpos.Value);
						sb.AppendLine();
					}
				}

				sb.Append("[MotorVel]");
				sb.AppendLine();
				strmotor_type	= "SV";
				string	strmot_vel_key;

				foreach (var motor in dtMotor.OrderBy(kvp => kvp.Key))
				{
					strmotor_type	= (motor.Value.motor_type == xRcpDef.teMOTOR_TYPE.SERVO) ? "SV" : "ST";

					foreach (var vel in motor.Value.dtvel)
					{
						strmot_vel_key	= string.Format("Vel_{0}_{1}", motor.Key.Trim(), vel.Key.Trim());
						strmot_vel_key	= strmot_vel_key.Replace(' ', '_');

						sb.AppendFormat("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}{11}{12}{13}{14}",
										motor.Key,					xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										strmotor_type,				xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										motor.Value.strmotor_no,	xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										vel.Key,					xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										strmot_vel_key,				xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										vel.Value.dvel,				xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										vel.Value.dacc,				xRcpDef.cRECIPE_FILE_DATA_SPLIT_CHAR,
										vel.Value.ddec);
						sb.AppendLine();
					}
				}

				string strpath_file	= string.Format(xRcpDef.cFORMAT_FILE_PATH, m_strfolder_recipe, strFile_Name);
				using (StreamWriter sw = new StreamWriter(strpath_file, false, Encoding.Default))
				{
					sw.Write(sb.ToString());
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("xCommon.Make_Log_Msg(({0}) Fail", strFile_Name));

				return -1;
			}

			return 1;
		}

		// SEQ에 붙여 넣을 때 수정하여 사용
		/*
		public	string	Get_Pos(teMT_NAME MotorName, teMT_POS PosName)
		{
			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strpos_name		= xEnumHelper.GetDescription(PosName);

			try
			{
				if		(m_dtmotor_axis.ContainsKey(strmotor_name) == false)							throw new Exception("Motor Name None");
				else if (m_dtmotor_axis[strmotor_name].dtpos.ContainsKey(strpos_name) == false)			throw new Exception("Position Name None");

				return m_dtmotor_axis[strmotor_name].dtpos[strpos_name].ToString();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));

				return "0";
			}
		}

		public	string	Get_Vel(teMT_NAME MotorName, teMT_VEL VelName)
		{
			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strvel_name		= xEnumHelper.GetDescription(VelName);

			try
			{
				if		(m_dtmotor_axis.ContainsKey(strmotor_name) == false)							throw new Exception("Motor Name None");
				else if (m_dtmotor_axis[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");

				return m_dtmotor_axis[strmotor_name].dtvel[strvel_name].dvel.ToString();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strvel_name));

				return "0";
			}
		}
		
		public	string	Get_Acc(teMT_NAME MotorName, teMT_VEL VelName)
		{
			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strvel_name		= xEnumHelper.GetDescription(VelName);

			try
			{
				if		(m_dtmotor_axis.ContainsKey(strmotor_name) == false)							throw new Exception("Motor Name None");
				else if (m_dtmotor_axis[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");

				return m_dtmotor_axis[strmotor_name].dtvel[strvel_name].dacc.ToString();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strvel_name));

				return "0";
			}
		}
		
		public	string	Get_Dec(teMT_NAME MotorName, teMT_VEL VelName)
		{
			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strvel_name		= xEnumHelper.GetDescription(VelName);

			try
			{
				if		(m_dtmotor_axis.ContainsKey(strmotor_name) == false)							throw new Exception("Motor Name None");
				else if (m_dtmotor_axis[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");

				return m_dtmotor_axis[strmotor_name].dtvel[strvel_name].ddec.ToString();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strvel_name));

				return "0";
			}
		}

		public	int		Get_PosInfo(teMT_NAME MotorName, teMT_POS PosName, teMT_VEL VelName, out xRcpDef.tsPOS_INFO PosInfo)
		{
			PosInfo	= new xRcpDef.tsPOS_INFO();

			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strpos_name		= xEnumHelper.GetDescription(PosName);
			string strvel_name		= xEnumHelper.GetDescription(VelName);

			try
			{
				if		(m_dtmotor_axis.ContainsKey(strmotor_name) == false)							throw new Exception("Motor Name None");
				else if (m_dtmotor_axis[strmotor_name].dtpos.ContainsKey(strpos_name) == false)			throw new Exception("Position Name None");
				else if (m_dtmotor_axis[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");

				PosInfo.Pos	= m_dtmotor_axis[strmotor_name].dtpos[strpos_name].ToString();
				PosInfo.Vel	= m_dtmotor_axis[strmotor_name].dtvel[strvel_name].dvel.ToString();
				PosInfo.Acc	= m_dtmotor_axis[strmotor_name].dtvel[strvel_name].dacc.ToString();
				PosInfo.Dec	= m_dtmotor_axis[strmotor_name].dtvel[strvel_name].ddec.ToString();

				return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}, {2}) Fail", strmotor_name, strpos_name, strvel_name));

				return -1;
			}
		}

		public	string	Get_Recipe(teRCP_NAME Name)
		{
			string strname		= xEnumHelper.GetDescription(Name);

			try
			{
				if		(m_dtbody.ContainsKey(strname) == false)			throw new Exception("Recipe Name None");

				return m_dtbody[strname];
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}) Fail", strname));

				return "0";
			}
		}


		public	int		Move_Abs(teMT_NAME MotorName, teMT_POS PosName, teMT_VEL VelName)
		{
			int		nmotor_no		= (int)MotorName;
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			string	strvel_name		= xEnumHelper.GetDescription(VelName);

			try
			{
				// 프로젝트에서 정의한 io 이름으로 수정

				if		(m_dtmotor_axis.ContainsKey(strmotor_name) == false)							throw new Exception("Motor Name None");
				else if (m_dtmotor_axis[strmotor_name].dtpos.ContainsKey(strpos_name) == false)			throw new Exception("Position Name None");
				else if (m_dtmotor_axis[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");
				else if (m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_XX, nmotor_no)) != gd.me.dSEQ_SVM_Status_XX.Idle)			return -1;
			
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_XX, nmotor_no),	m_dtmotor_axis[strmotor_name].dtpos[strpos_name].ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_XX,		 nmotor_no),	m_dtmotor_axis[strmotor_name].dtvel[strvel_name].dvel.ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Acc_XX,		 nmotor_no),	m_dtmotor_axis[strmotor_name].dtvel[strvel_name].dacc.ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Dec_XX,		 nmotor_no),	m_dtmotor_axis[strmotor_name].dtvel[strvel_name].ddec.ToString());
			
				xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_XX, nmotor_no), string.Format(gi.me.dSEQ_SVM_Mode_XX, nmotor_no), gd.me.dSEQ_SVM_Mode_XX.MoveAbs);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}, {2}, {3}) Fail", nmotor_no, strmotor_name, strpos_name, strvel_name));

				return -1;
			}

			return 1;
		}

		public	int		Move_Abs(teMT_NAME MotorName, string strPos, teMT_VEL VelName)
		{
			int		nmotor_no		= (int)MotorName;
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strvel_name		= xEnumHelper.GetDescription(VelName);
			try
			{
				// 프로젝트에서 정의한 io 이름으로 수정

				if		(m_dtmotor_axis.ContainsKey(strmotor_name) == false)							throw new Exception("Motor Name None");
				else if (m_dtmotor_axis[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");
				else if (m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_XX, nmotor_no)) != gd.me.dSEQ_SVM_Status_XX.Idle)			return -1;
			
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_XX, nmotor_no),	strPos);
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_XX,		 nmotor_no),	m_dtmotor_axis[strmotor_name].dtvel[strvel_name].dvel.ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Acc_XX,		 nmotor_no),	m_dtmotor_axis[strmotor_name].dtvel[strvel_name].dacc.ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Dec_XX,		 nmotor_no),	m_dtmotor_axis[strmotor_name].dtvel[strvel_name].ddec.ToString());
			
				xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_XX, nmotor_no), string.Format(gi.me.dSEQ_SVM_Mode_XX, nmotor_no), gd.me.dSEQ_SVM_Mode_XX.MoveAbs);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}, {2}, {3}) Fail", nmotor_no, strmotor_name, strPos, strvel_name));
				return -1;
			}
			return 1;
		}



		public	int		Check_Current_Pos(teMT_NAME MotorName, teMT_POS PosName)
		{
			int		nmotor_no		= (int)MotorName;
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			try
			{
				return m_io._Equal(string.Format(gi.me.sSEQ_SVM_Current_Pos_XX,	 nmotor_no), strpos_name);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Equal_Pos(teMT_NAME MotorName, teMT_POS PosName)
		{
			int		nmotor_no		= (int)MotorName;
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor_axis[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos == drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Greater_Than_Pos(teMT_NAME MotorName, teMT_POS PosName)
		{
			int		nmotor_no		= (int)MotorName;
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor_axis[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos > drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Greater_Than_Or_Equal_Pos(teMT_NAME MotorName, teMT_POS PosName)
		{
			int		nmotor_no		= (int)MotorName;
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor_axis[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos >= drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Less_Than_Pos(teMT_NAME MotorName, teMT_POS PosName)
		{
			int		nmotor_no		= (int)MotorName;
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor_axis[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos < drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Less_Than_Or_Equal_Pos(teMT_NAME MotorName, teMT_POS PosName)
		{
			int		nmotor_no		= (int)MotorName;
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor_axis[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos <= drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		*/
	}

	// SEQ에 붙여 넣을 때 수정하여 사용
	/*
	public	class RecipeMotorControl<TMotorName, TPosName, TVelName> where TMotorName : Enum where TPosName : Enum where TVelName :Enum
	{
		ConcurrentDictionary<string, xRcpDef.tsMOTOR> m_dtmotor;
		iIO m_io;

		public	RecipeMotorControl(ConcurrentDictionary<string, xRcpDef.tsMOTOR> dtMotor, iIO io)
		{
			m_dtmotor	= dtMotor;
			m_io		= io;
		}

		public	string	Get_Pos(TMotorName MotorName, TPosName PosName)
		{
			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strpos_name		= xEnumHelper.GetDescription(PosName);

			try
			{
				if		(m_dtmotor.ContainsKey(strmotor_name) == false)							throw new Exception("Motor Name None");
				else if (m_dtmotor[strmotor_name].dtpos.ContainsKey(strpos_name) == false)		throw new Exception("Position Name None");

				return m_dtmotor[strmotor_name].dtpos[strpos_name].ToString();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));

				return "0";
			}

		}

		public	string	Get_Vel(TMotorName MotorName, TVelName VelName)
		{
			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strvel_name		= xEnumHelper.GetDescription(VelName);

			try
			{
				if		(m_dtmotor.ContainsKey(strmotor_name) == false)								throw new Exception("Motor Name None");
				else if (m_dtmotor[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");

				return m_dtmotor[strmotor_name].dtvel[strvel_name].dvel.ToString();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strvel_name));

				return "0";
			}
		}
		
		public	string	Get_Acc(TMotorName MotorName, TVelName VelName)
		{
			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strvel_name		= xEnumHelper.GetDescription(VelName);

			try
			{
				if		(m_dtmotor.ContainsKey(strmotor_name) == false)								throw new Exception("Motor Name None");
				else if (m_dtmotor[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");

				return m_dtmotor[strmotor_name].dtvel[strvel_name].dacc.ToString();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strvel_name));

				return "0";
			}
		}
		
		public	string	Get_Dec(TMotorName MotorName, TVelName VelName)
		{
			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strvel_name		= xEnumHelper.GetDescription(VelName);

			try
			{
				if		(m_dtmotor.ContainsKey(strmotor_name) == false)								throw new Exception("Motor Name None");
				else if (m_dtmotor[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");

				return m_dtmotor[strmotor_name].dtvel[strvel_name].ddec.ToString();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strvel_name));

				return "0";
			}
		}

		public	int		Get_PosInfo(TMotorName MotorName, TPosName PosName, TVelName VelName, out xRcpDef.tsPOS_INFO PosInfo)
		{
			PosInfo	= new xRcpDef.tsPOS_INFO();

			string strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string strpos_name		= xEnumHelper.GetDescription(PosName);
			string strvel_name		= xEnumHelper.GetDescription(VelName);

			try
			{
				if		(m_dtmotor.ContainsKey(strmotor_name) == false)								throw new Exception("Motor Name None");
				else if (m_dtmotor[strmotor_name].dtpos.ContainsKey(strpos_name) == false)			throw new Exception("Position Name None");
				else if (m_dtmotor[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");

				PosInfo.Pos	= m_dtmotor[strmotor_name].dtpos[strpos_name].ToString();
				PosInfo.Vel	= m_dtmotor[strmotor_name].dtvel[strvel_name].dvel.ToString();
				PosInfo.Acc	= m_dtmotor[strmotor_name].dtvel[strvel_name].dacc.ToString();
				PosInfo.Dec	= m_dtmotor[strmotor_name].dtvel[strvel_name].ddec.ToString();

				return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}, {2}) Fail", strmotor_name, strpos_name, strvel_name));

				return -1;
			}
		}



		public	int		Move_Abs(TMotorName MotorName, TPosName PosName, TVelName VelName)
		{
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			string	strvel_name		= xEnumHelper.GetDescription(VelName);
			int		nmotor_no		= int.Parse(m_dtmotor[strmotor_name].strmotor_no);

			try
			{
				// 프로젝트에서 정의한 io 이름으로 수정

				if		(m_dtmotor.ContainsKey(strmotor_name) == false)								throw new Exception("Motor Name None");
				else if (m_dtmotor[strmotor_name].dtpos.ContainsKey(strpos_name) == false)			throw new Exception("Position Name None");
				else if (m_dtmotor[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");
				else if (m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_XX, nmotor_no)) != gd.me.dSEQ_SVM_Status_XX.Idle)			return -1;
			
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_XX, nmotor_no),	m_dtmotor[strmotor_name].dtpos[strpos_name].ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_XX,		 nmotor_no),	m_dtmotor[strmotor_name].dtvel[strvel_name].dvel.ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Acc_XX,		 nmotor_no),	m_dtmotor[strmotor_name].dtvel[strvel_name].dacc.ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Dec_XX,		 nmotor_no),	m_dtmotor[strmotor_name].dtvel[strvel_name].ddec.ToString());
				m_io._Set(string.Format(gi.me.sSEQ_SVM_Target_Pos_XX,	 nmotor_no),	strpos_name);

				xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_XX, nmotor_no), string.Format(gi.me.dSEQ_SVM_Mode_XX, nmotor_no), gd.me.dSEQ_SVM_Mode_XX.MoveAbs);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}, {2}, {3}) Fail", nmotor_no, strmotor_name, strpos_name, strvel_name));
				return -1;
			}
			return 1;
		}

		public	int		Move_Abs(TMotorName MotorName, string strPos, TVelName VelName)
		{	
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strvel_name		= xEnumHelper.GetDescription(VelName);
			int		nmotor_no		= int.Parse(m_dtmotor[strmotor_name].strmotor_no);
			try
			{
				// 프로젝트에서 정의한 io 이름으로 수정

				if		(m_dtmotor.ContainsKey(strmotor_name) == false)								throw new Exception("Motor Name None");
				else if (m_dtmotor[strmotor_name].dtvel.ContainsKey(strvel_name) == false)			throw new Exception("Velocity Name None");
				else if (m_io._Get(string.Format(gi.me.dSEQ_SVM_Status_XX, nmotor_no)) != gd.me.dSEQ_SVM_Status_XX.Idle)			return -1;
			
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Position_XX, nmotor_no),	strPos);
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Vel_XX,		 nmotor_no),	m_dtmotor[strmotor_name].dtvel[strvel_name].dvel.ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Acc_XX,		 nmotor_no),	m_dtmotor[strmotor_name].dtvel[strvel_name].dacc.ToString());
				m_io._Set(string.Format(gi.me.aSEQ_SVM_Move_Dec_XX,		 nmotor_no),	m_dtmotor[strmotor_name].dtvel[strvel_name].ddec.ToString());
				m_io._Set(string.Format(gi.me.sSEQ_SVM_Target_Pos_XX,	 nmotor_no),	"Unknown");
			
				xCommon.SEQ_Run(string.Format(gi.me.dSEQ_SVM_Status_XX, nmotor_no), string.Format(gi.me.dSEQ_SVM_Mode_XX, nmotor_no), gd.me.dSEQ_SVM_Mode_XX.MoveAbs);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}, {2}, {3}) Fail", nmotor_no, strmotor_name, strPos, strvel_name));
				return -1;
			}
			return 1;
		}



		public	int		Check_Current_Pos(TMotorName MotorName, TPosName PosName)
		{
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			int		nmotor_no		= int.Parse(m_dtmotor[strmotor_name].strmotor_no);
			try
			{
				return m_io._Equal(string.Format(gi.me.sSEQ_SVM_Current_Pos_XX,	 nmotor_no), strpos_name);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Equal_Pos(TMotorName MotorName, TPosName PosName)
		{
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			int		nmotor_no		= int.Parse(m_dtmotor[strmotor_name].strmotor_no);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos == drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Greater_Than_Pos(TMotorName MotorName, TPosName PosName)
		{
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			int		nmotor_no		= int.Parse(m_dtmotor[strmotor_name].strmotor_no);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos > drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Greater_Than_Or_Equal_Pos(TMotorName MotorName, TPosName PosName)
		{
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			int		nmotor_no		= int.Parse(m_dtmotor[strmotor_name].strmotor_no);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos >= drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Less_Than_Pos(TMotorName MotorName, TPosName PosName)
		{
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			int		nmotor_no		= int.Parse(m_dtmotor[strmotor_name].strmotor_no);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos < drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}

		public	int		Check_Less_Than_Or_Equal_Pos(TMotorName MotorName, TPosName PosName)
		{
			string	strmotor_name	= xEnumHelper.GetDescription(MotorName);
			string	strpos_name		= xEnumHelper.GetDescription(PosName);
			int		nmotor_no		= int.Parse(m_dtmotor[strmotor_name].strmotor_no);
			double	dcur_cmd_pos	= m_io._Get_Analog_Double(string.Format(gi.me.aiSVM_Command_Position_XX, nmotor_no));
			double	drcp_pos		= m_dtmotor[strmotor_name].dtpos[strpos_name];

			try
			{
				return dcur_cmd_pos <= drcp_pos ? 1 : -1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", strmotor_name, strpos_name));
				return -1;
			}
		}
	}
	*/
}
