using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Text;
using EF.Controls;
using EF.GUI.Utility;
using EF.Factory;
using EF.Part;
using EF.Utility;
using IO_INFO;


namespace GUI
{
	public partial class Operation_DB_Sync : iGUI
	{
		
        private iIO m_io								= null;
		private iCommon_Log m_log						= null;
		private Popup_DB_Syne_1x1	m_popup_1x1			= new Popup_DB_Syne_1x1();
		
		

		private iModule m_module = null;

		private List<string> ltmessageselect = new List<string>();

		public Operation_DB_Sync()
		{
			InitializeComponent();
		}



		private void	Operation_DB_Sync_Load(object sender, EventArgs e)
		{
			m_io = m_factory._Get_Handle_IO();
			m_module = m_factory._Get_Handle_Module();

			m_log = m_factory._Get_Handle_Common_Log("gui_exception");

			try
			{
				if (m_ltoption.Count != 0)
				{
					throw new Exception(string.Format("Option Count Fail : {0}", m_ltoption.Count));
				}

				ltmessageselect.Add("Yes");
				ltmessageselect.Add("No");

				m_io = m_factory._Get_Handle_IO();

				m_popup_1x1._Set_Start(m_factory);
				

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.Operation_DB_Synct_LD_Load() Fail");
			}
		}

		private void	Operation_DB_Sync_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_update.Enabled		= this.Visible;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.Operation_DB_Synct_LD_VisibleChanged() Fail");
			}
		}
		
		public void		OnObserver(bool bList_IO, string strModule, string strName, string strValue, List<string> ltValue, DateTime dtEvent_Date_Time)
		{
			try
			{
            }
            catch (Exception ex)
			{
			

				xUtility_Ex_Console_And_Log._Write(m_log, ex, "[GUI]Operation_DB_Sync.OnObserver({0}, {1}, {2}, {3}, {4}, {5}) Fail", bList_IO, strModule, strName, strValue, ltValue.Count, dtEvent_Date_Time.ToString());
			}
		}

		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				xCommon.Update_CAN_Info(grid_ins_stagea,			gi.SEQ.sSCH_CAN_Info_INS_StageA);
				xCommon.Update_CAN_Info(grid_ins_stageb,			gi.SEQ.sSCH_CAN_Info_INS_StageB);

				#region INS StageA
				xCommon.Update_CAN_Info(grid_ins_stagea, gi.SEQ.sSCH_CAN_Info_INS_StageA);
				// Stage Align
				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_INS_StageA_Align_FWD_1) + m_io._Get(gm.SEQ, gi.SEQ.diIO_INS_StageA_Align_BWD_1))
				{
					case (gd.SEQ.diIO_INS_StageA_Align_FWD_1.On + gd.SEQ.diIO_INS_StageA_Align_BWD_1.Off): pn_ins_stagea_align1.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_INS_StageA_Align_FWD_1.Off + gd.SEQ.diIO_INS_StageA_Align_BWD_1.On): pn_ins_stagea_align1.BackColor = Color.White; break;
					default: pn_ins_stagea_align1.BackColor = Color.Yellow; break;
				}

				switch (m_io._Get(gm.SEQ, gi.SEQ.diIO_INS_StageA_Align_FWD_2) + m_io._Get(gm.SEQ, gi.SEQ.diIO_INS_StageA_Align_BWD_2))
				{
					case (gd.SEQ.diIO_INS_StageA_Align_FWD_2.On + gd.SEQ.diIO_INS_StageA_Align_BWD_2.Off): pn_ins_stagea_align2.BackColor = Color.Blue; break;
					case (gd.SEQ.diIO_INS_StageA_Align_FWD_2.Off + gd.SEQ.diIO_INS_StageA_Align_BWD_2.On): pn_ins_stagea_align2.BackColor = Color.White; break;
					default: pn_ins_stagea_align2.BackColor = Color.Yellow; break;
				}
				// Stage Sensor 
				led_ins_stagea.On = m_io._Equal(gm.SEQ, gi.SEQ.diIO_INS_StageA_Mat_Detect, gd.SEQ.diIO_INS_StageA_Mat_Detect.On) > 0 ? true : false;

				string strcurrent_posa;
				strcurrent_posa = m_io._Get(gm.SEQ, gi.SEQ.dMNG_INS_StageA_Current_Position);
				if (strcurrent_posa.ToUpper().Contains("UNKNOWN") == true)
				{
					lb_ins_stagea_pos.ForeColor = Color.Red;
				}
				else
				{
					lb_ins_stagea_pos.ForeColor = Color.Black;
				}
				lb_ins_stagea_pos.Text = strcurrent_posa;
				lb_ins_stage_motor.Text = string.Format("X[{0}] : {2}\nZ[{1}] : {3}", (int)xDefine.teAxis_NO.INS_Stage_X,
																						(int)xDefine.teAxis_NO.INS_Stage_Z,
																						m_io._Get(gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X)),
																						m_io._Get(gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z)));
				#endregion

				#region INS StageB
				xCommon.Update_CAN_Info(grid_ins_stageb, gi.SEQ.sSCH_CAN_Info_INS_StageB);
			


				string strcurrent_posb;
				strcurrent_posb = m_io._Get(gm.SEQ, gi.SEQ.dMNG_INS_StageB_Current_Position);
				if (strcurrent_posb.ToUpper().Contains("UNKNOWN") == true)
				{
					lb_ins_stageb_pos.ForeColor = Color.Red;
				}
				else
				{
					lb_ins_stageb_pos.ForeColor = Color.Black;
				}
				lb_ins_stageb_pos.Text = strcurrent_posb;
				lb_ins_stageb_motor.Text = string.Format("X[{0}] : {2}\nZ[{1}] : {3}", (int)xDefine.teAxis_NO.INS_Stage_X,
																						(int)xDefine.teAxis_NO.INS_Stage_Z,
																						m_io._Get(gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_X)),
																						m_io._Get(gm.SEQ, string.Format(gi.SEQ.aiSVM_Position_X, (int)xDefine.teAxis_NO.INS_Stage_Z)));
				#endregion

			}
            catch (Exception ex)
			{
				tmr_update.Enabled = false;

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.tmr_update_Tick() Fail");
			}
		}

        private void	grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
        {
			try
			{
				Grid pcontrol = (Grid)sender;
				if (pcontrol.Name.IndexOf("grid_ins_stagea") >= 0)					m_popup_1x1._Show(gi.SEQ.sSCH_CAN_Info_INS_StageA);
				else if (pcontrol.Name.IndexOf("grid_ins_stageb") >= 0)				m_popup_1x1._Show(gi.SEQ.sSCH_CAN_Info_INS_StageB);
				

				else throw new Exception(string.Format("Control Name : {0}\nSyntax error", pcontrol.Name));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.grid_event_click() Fail");
			}
		}

        private void	btn_db_all_delete_Click(object sender, EventArgs e)
        {
			try
			{
				xPart_Message_Select xselect = new xPart_Message_Select();
				if (xselect._Show("모든 'DB 정보'를 삭제하시겠습니까?\n삭제 한 정보를 되돌릴 수 없습니다!!", "No,Yes") == "Yes")
				{
					m_io._Set(gm.SEQ, gi.SEQ.sSCH_CAN_Info_INS_StageA,			xDefine.cDB_CAN_INFO_CLEAR);
					m_io._Set(gm.SEQ, gi.SEQ.sSCH_CAN_Info_INS_StageB,			xDefine.cDB_CAN_INFO_CLEAR);					
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.btn_db_all_delete_Click() Fail");
			}
		}

		private int		DB_Move(string strIO_Name_Source, string strIO_Name_Target, bool bSelect_Message_Show = false)
		{
			try
			{
				if (bSelect_Message_Show == true)
				{
					if (User_Confirm() < 0) return -1;
				}

				string strcan_info_source = m_io._Get(gm.SEQ, strIO_Name_Source);
				string strcan_info_target = m_io._Get(gm.SEQ, strIO_Name_Target);


				m_io._Set(gm.SEQ, strIO_Name_Target, strcan_info_source);
				m_io._Set(gm.SEQ, strIO_Name_Source, xDefine.cDB_CAN_ID_NOT_EXIST);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.DB_Move({0}, {1}, {2}) Fail", strIO_Name_Source, strIO_Name_Target, bSelect_Message_Show);
				return -1;
			}
			return 1;
		}

		private int		User_Confirm()
		{
			try
			{
				xPart_Message_Select xselect = new xPart_Message_Select();
				if (xselect._Show("DB(데이터) 이동'을 하시겠습니까?\n실물 과 DB 정보를 확인해 주세요!\n클릭 시 즉시 이동합니다.", "No,Yes") != "Yes")
				{
					return -1;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.User_Confirm() Fail");
				return -1;
			}
			return 1;
		}

        private void pic_insstagea_to_insstageb_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.sSCH_CAN_Info_INS_StageA, gi.SEQ.sSCH_CAN_Info_INS_StageB, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_insstagea_to_insstageb_Click() Fail");
			}
		}

        private void pic_insstageb_to_insstagea_Click(object sender, EventArgs e)
        {
			try
			{
				DB_Move(gi.SEQ.sSCH_CAN_Info_INS_StageB, gi.SEQ.sSCH_CAN_Info_INS_StageA, true);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI]Operation_DB_Sync.pic_insstagea_to_insstageb_Click() Fail");
			}
		}
    }
}
