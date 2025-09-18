using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EF.Driver;
using EF.Log;
using EF.Part;
using EF.Utility;



namespace INSPECTION_SIMULATOR
{
	public partial class Main : Form
	{
		private xLog m_xlog					 = new xLog();
		private xUtility_IniFile m_xini_file = new xUtility_IniFile();
		private List<xSocket> m_ltsocket	 = new List<xSocket>();

		private string m_strpath_file_cfg    = "";



		public			Main()
		{
			InitializeComponent();
		}



		private void Main_Load(object sender, EventArgs e)
		{
			m_xlog._Set_Start("log", xLog.teINTERVAL.MINUTE, xLog.teHEADER.TIME, 10, true);

			try
			{
				grid._Count_Row = 1;

				xUtility_Path xpath = new xUtility_Path();
				xpath._Make_Path("config.ini", out m_strpath_file_cfg);
				if (xpath._Is_File(m_strpath_file_cfg) < 0) throw new Exception(string.Format("Path file : {0}\nFile not exist", m_strpath_file_cfg));

				string strget;
				m_xini_file._Get_Data(m_strpath_file_cfg, "ETC", "NG_RATIO", out strget);
				btn_ng_ratio.Text = string.IsNullOrWhiteSpace(strget) == true ? "10" : strget;

				m_xini_file._Get_Data(m_strpath_file_cfg, "TYPE", "NAME", out strget);
				if (string.IsNullOrWhiteSpace(strget) == true) throw new Exception(string.Format("Path file : {0}\nSection : 'TYPE', Key : 'NAME'\nData empty", m_strpath_file_cfg));

				List<string> ltsplit;
				xUtility_Split xsplit = new xUtility_Split();
				xsplit._Set_Split_Trim(strget, ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit);

				int ncount, ninsert_row;
				string strsection, strlocal_ip, strlocal_port;

				foreach (string strtype_name in ltsplit)
				{
					m_xini_file._Get_Data(m_strpath_file_cfg, "COUNT", strtype_name, out strget);
					ncount = int.Parse(strget.Trim());

					if (ncount < 1) throw new Exception(string.Format("Path file : {0}\nSection : 'COUNT', Key : '{1}'\nData < 1", m_strpath_file_cfg, strtype_name));

					for (int nindex = 1; nindex <= ncount; nindex++)
					{
						strsection = string.Format("{0}{1}", strtype_name, nindex);
						m_xini_file._Get_Data(m_strpath_file_cfg, strsection, "LOCAL_IP", out strlocal_ip);
						m_xini_file._Get_Data(m_strpath_file_cfg, strsection, "LOCAL_PORT", out strlocal_port);

						if (string.IsNullOrWhiteSpace(strlocal_ip) == true) throw new Exception(string.Format("Path file : {0}\nSection : '{1}', Key : 'LOCAL_IP'\nData empty", m_strpath_file_cfg, strsection));
						if (string.IsNullOrWhiteSpace(strlocal_port) == true) throw new Exception(string.Format("Path file : {0}\nSection : '{1}', Key : 'LOCAL_PORT'\nData empty", m_strpath_file_cfg, strsection));

						xSocket xsocket = new xSocket();
						if (ncount > 1) xsocket.Set_Start(this, m_xlog, strtype_name, strtype_name + nindex.ToString(), nindex, grid._Count_Row, strlocal_ip, strlocal_port);
						else xsocket.Set_Start(this, m_xlog, strtype_name, strtype_name, nindex, grid._Count_Row, strlocal_ip, strlocal_port);

						ninsert_row = grid._row_insert() - 1;
						grid._set_row_header_text(ninsert_row, 0, strsection);

						m_ltsocket.Add(xsocket);
					}
				}

				foreach (xSocket xsocket in m_ltsocket) xsocket.Set_NG_Ratio(int.Parse(btn_ng_ratio.Text));

				List<string> ltdrive = xpath._Get_Drive();
				foreach (string strdrive in xpath._Get_Drive())
				{
					cb_drive.Items.Add(strdrive);
				}
				cb_drive.SelectedIndex = cb_drive.Items.Count - 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, "[INSPECTION_SIMULATOR]Main.Main_Load() Fail");
			}
		}



		private void cb_drive_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				foreach (xSocket xsocket in m_ltsocket)
				{
					xsocket.Set_Image_Make_Drive_Change(cb_drive.Text);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_xlog, ex, "[INSPECTION_SIMULATOR]Main.cb_drive_SelectedIndexChanged() Fail");
			}
		}

		private void ck_image_save_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				foreach (xSocket xsocket in m_ltsocket)
				{
					xsocket.Set_Image_Save(ck_image_save.Checked);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_xlog, ex, "[INSPECTION_SIMULATOR]Main.ck_image_save_CheckedChanged() Fail");
			}
		}

		private void btn_ng_ratio_Click(object sender, EventArgs e)
		{
			try
			{
				string strvalue;
				xPart_Analog xpart = new xPart_Analog();
				if (xpart._Show("NG Ratio", "0", "100", 0, out strvalue) == xPart_Analog.teRESULT.OK)
				{
					btn_ng_ratio.Text = strvalue;
					m_xini_file._Set_Data(m_strpath_file_cfg, "ETC", "NG_RATIO", strvalue);

					foreach (xSocket xsocket in m_ltsocket) xsocket.Set_NG_Ratio(int.Parse(strvalue));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_xlog, ex, "[INSPECTION_SIMULATOR]Main.btn_ng_ratio_Click() Fail");
			}
		}



		internal void Update_Data(int nGrid_Row, string strCommand, uint nSEQ_No, string strPacket)
		{
			try
			{
				if (this.InvokeRequired == true)
				{
					this.Invoke(new MethodInvoker(delegate
					{
						if (ck_update.Checked != true) return;
						if (ck_send_data_update.Checked != true)
						{
							if (strCommand == teJSON_TYPE_SEND.RECIPE_ACK.ToString() ||
								strCommand == teJSON_TYPE_SEND.GRAB_ACK.ToString() ||
								strCommand == teJSON_TYPE_SEND.GRAB_DONE.ToString() ||
								strCommand == teJSON_TYPE_SEND.PROCESS_DONE.ToString()) return;
						}

						grid._set_cell_text(nGrid_Row, 1, DateTime.Now.ToString("dd HH:mm:ss.fff"));
						grid._set_cell_text(nGrid_Row, 2, strCommand);
						grid._set_cell_text(nGrid_Row, 3, nSEQ_No.ToString());
						grid._set_cell_text(nGrid_Row, 4, strPacket);

						if (ck_auto_size.Checked == true) grid._grid_auto_size_row(nGrid_Row, 25);
					}));
				}
				else
				{
					if (ck_update.Checked != true) return;
					if (ck_send_data_update.Checked != true)
					{
						if (strCommand == teJSON_TYPE_SEND.RECIPE_ACK.ToString() ||
							strCommand == teJSON_TYPE_SEND.GRAB_ACK.ToString() ||
							strCommand == teJSON_TYPE_SEND.GRAB_DONE.ToString() ||
							strCommand == teJSON_TYPE_SEND.PROCESS_DONE.ToString()) return;
					}

					grid._set_cell_text(nGrid_Row, 1, DateTime.Now.ToString("dd HH:mm:ss.fff"));
					grid._set_cell_text(nGrid_Row, 2, strCommand);
					grid._set_cell_text(nGrid_Row, 3, nSEQ_No.ToString());
					grid._set_cell_text(nGrid_Row, 4, strPacket);

					if (ck_auto_size.Checked == true) grid._grid_auto_size_row(nGrid_Row, 25);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console_And_Log._Write(m_xlog, ex, "[INSPECTION_SIMULATOR]Main.Update_Data() Fail");
			}
		}
	}
}
