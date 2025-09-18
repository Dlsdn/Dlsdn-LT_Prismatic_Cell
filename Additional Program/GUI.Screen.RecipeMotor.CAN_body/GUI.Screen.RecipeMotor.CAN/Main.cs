using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using EF.Factory;
using EF.Part;
using EF.Utility;
using EF.GUI.Utility;
using SEQ;



namespace GUI.Screen.RecipeMotor.CAN
{
	public partial class Main : iGUI
	{
		public delegate int DELEGATE_GUI_SCREEN_RECIPE_CAN_INTERLOCK(string strRecipe_Name, List<tsINTERLOCK> ltInterlock_Check_Info);



		private const string cLABEL_INFO_EMPTY					= "SELECT RECIPE FILE or MAKE NEW RECIPE FILE";
		private const string cLABEL_INFO_NEW					= "RECIPE FILE MAKE 中";
		private const string cLABEL_INFO_RECIPE_READ_BODY_FAIL	= "RECIPE FILE BODY READ FAIL";
		private const string cLABEL_INFO_RECIPE_READ_MOTOR_FAIL	= "RECIPE FILE MOTOR READ FAIL";

		private const string cFORMAT_POSITION_KEY				= "{0}+{1}";



		private enum	teITEM_TYPE
		{
			DIGITAL		= 0,
			ANALOG,
			STRING,
		}

		private enum	teRECIPE_BODY_MODIFY_EVENT
		{
			CLICK		= 0,
			DOUBLECLICK,
		}

		private enum	teGRID_MT_ITEM
		{
			POS_NAME	= 0,
			MOTOR_NAME,
			GROUP_NAME1,
			GROUP_NAME2,
			AXIS_NAME,
			POS,
			VEL,
			ACC,
			DEC
		}

		private enum	teGRID_MT_VEL_ITEM
		{
			MOTOR_NAME	= 0,
			AXIS_NAME,
			VEL_NAME,
			VEL,
			ACC,
			DEC
		}

		private struct	tsGRID_POS
		{
			public int nrow;
			public int ncol;

			public tsGRID_POS(int nRow, int nCol)
			{
				nrow = nRow;
				ncol = nCol;
			}
		}

		private struct	tsITEM
		{
			public	teITEM_TYPE			teitem_type;
			public	string				strname;
			public	tsGRID_POS			tspos;
			public	List<string>		ltdescriptor;
			public	double				dmin;
			public	double				dmax;
			public	int					ndecimal;
			public	int					nlength;
		}

		private struct	tsMOTOR_GROUP
		{
			public	string				strgroup_name;
			public	List<string>		ltmotor_name;
			public	Dictionary<string, List<string>> dtuse_motor_name;
		}

	//	private	struct	tsGROUP_POS
	//	{
	//		public	string		strname;
	//		public	List<int>	ltuse_axis;
	//	}

		public struct tsINTERLOCK
		{
			public int nrow;
			public int ncol;
			public string strname;
			public string strvalue;
		}

		private	struct	tsMergeInfo
		{
			public	int	nrow;
			public	int	ncol;
			public	int	nrow_span;
			public	int	ncol_span;

			public	tsMergeInfo(int nRow, int nCol, int nRowSpan, int nColSpan)
			{
				nrow		= nRow;
				ncol		= nCol;
				nrow_span	= nRowSpan;
				ncol_span	= nColSpan;
			}

			public	tsMergeInfo	AddRowSpan(int n)
			{
				nrow_span	+= n;
				return this;
			}

			public	tsMergeInfo	AddColSpan(int n)
			{
				ncol_span	+= n;
				return this;
			}
		}

		private	struct	tsMaxVel
		{
			public	double	dmax_vel;
			public	double	dmax_acc;
			public	double	dmax_dec;

			public	tsMaxVel(double dMaxVel, double dMaxAcc, double dMaxDec)
			{
				dmax_vel	= dMaxVel;
				dmax_acc	= dMaxAcc;
				dmax_dec	= dMaxDec;
			}
		}


	//	private	struct	tsItemNo
	//	{
	//		public	int		nno;
	//		public	string	stritem;
	//
	//		public	tsItemNo(int nNo, string strItem)
	//		{
	//			nno		= nNo;
	//			stritem	= strItem;
	//		}
	//	}


		public event DELEGATE_GUI_SCREEN_RECIPE_CAN_INTERLOCK m_evInterlock	= null;


		private iIO	m_io										= null;
		private iCommon_Log m_log								= null;
		private xUtility_Path m_xpath							= new xUtility_Path();
		private xUtility_Split m_xsplit							= new xUtility_Split();
		private xUtility_IniFile m_xini_file					= new xUtility_IniFile();
		private Color m_color_back								= Color.FromArgb(50, 50, 50);
		private Color m_color_fore								= Color.White;
		private Color m_color_fore_btn							= Color.White;
		private teRECIPE_BODY_MODIFY_EVENT m_temodify_event		= teRECIPE_BODY_MODIFY_EVENT.DOUBLECLICK;

		private List<tsITEM> m_ltitem							= new List<tsITEM>();
		private List<string> m_ltmodel							= new List<string>();
		private Dictionary<string, tsITEM> m_dtpos_to_item		= new Dictionary<string, tsITEM>();
		private Dictionary<string, tsGRID_POS> m_dtname_to_pos	= new Dictionary<string, tsGRID_POS>();

		private bool	m_bbody_change = false, m_btoggle = false;
		private int		m_nscreen_width = 1000, m_nscreen_height = 1000, m_nbody_fix_rows = 0, m_nbody_fix_cols = 0;
		private string	m_strfolder_recipe = "", m_strlink_style_list = "", m_strlink_style_body = "";
		private	string	m_strcontrol_type	= "0";
		private int		m_motor_grid_row_height	= 30;

		private	ConcurrentDictionary<string, xRcpDef.tsMOTOR>	m_dtmotor			= new ConcurrentDictionary<string, xRcpDef.tsMOTOR>();
		private	ConcurrentDictionary<string, string>			m_dtbody			= new ConcurrentDictionary<string, string>();

		private	Dictionary<int, tsMOTOR_GROUP>					m_dtmotor_group		= new Dictionary<int, tsMOTOR_GROUP>();
		private Dictionary<string, Motor_Control>				m_dtmotor_controls	= new Dictionary<string, Motor_Control>();
		private	Dictionary<int, string>							m_dtmotor_list		= new Dictionary<int, string>();
		private	Dictionary<string, Dictionary<int,string>>		m_dtvel_list		= new Dictionary<string, Dictionary<int,string>>();
		private	Dictionary<string, tsMaxVel>					m_dtmax_vel			= new Dictionary<string, tsMaxVel>();

		private	PopupSaveSelection	m_popup_save_sel;
		private	xRecipeMotor_CAN	m_rcp_mt_can		= new xRecipeMotor_CAN();

		private	string				m_strio_link_change_possible		= string.Empty;
		private	string				m_strio_link_changed				= string.Empty;
		private	string				m_strio_link_selected_recipe_name	= string.Empty;
		private	bool				m_bchange_possible					= true;

		private	int	m_ncnt_servo	= 0;
		private	int	m_ncnt_step		= 0;

		private	xRcpDef.teVEL_SET_TYPE	m_vel_set_type	= xRcpDef.teVEL_SET_TYPE.SEPARATE;

		private	MouseButtons	m_clicked	= MouseButtons.None;


		public			Main()
		{
			InitializeComponent();
		}



		private void	Main_Load(object sender, EventArgs e)
		{
			try
			{
				m_io	= m_factory._Get_Handle_IO();
				m_log	= m_factory._Get_Handle_Common_Log("gui_exception");

				if (m_ltoption.Count != 1)
				{
					throw new Exception(string.Format("Option Count Fail : Request[1], Setting[{0}]", m_ltoption.Count));
				}

				if (Read_Config_File(m_ltoption[0]) < 0 ||
					Control_Alignment() < 0)
				{
					return;
				}

				m_rcp_mt_can.Set_Start(m_io, m_strfolder_recipe);

				InitMotorControl();
				InitMotorGrid(m_vel_set_type);
				SetAxisCombo();
				Recipe_Motor_Reset(cLABEL_INFO_EMPTY);

				m_popup_save_sel	= new PopupSaveSelection(m_strfolder_recipe);
				m_popup_save_sel.event_save_buttun_click += popup_save_sel_event_save_buttun_click;

				cb_Vel_Ratio.Format += (s, v) =>
				{
					if (v.DesiredType == typeof(string))
					{
						v.Value = $"{v.Value} %";  // 고정 텍스트 "%" 추가
					}
				};
				cb_Vel_Ratio.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	Main_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				tmr_update.Enabled = this.Visible;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}



		private void	grid_file__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1)
				{
					return;
				}

				string strselect_file	= grid_file._get_cell_text(e.Position.Row, e.Position.Column);
				string strpath_file		= string.Format(xRcpDef.cFORMAT_FILE_PATH, m_strfolder_recipe, strselect_file);
				if		(m_xpath._Is_File(strpath_file) < 0)
				{
					xPart_Message_Select xpart_select = new xPart_Message_Select();
					if (xpart_select._Show(string.Format("Select File : {0}\nThe recipe file does not exist\nDo you want to delete it from the recipe list ?", strselect_file), "No,Yes") == "Yes")
					{
						grid_file._row_remove(e.Position.Row);

						Recipe_Body_Reset(cLABEL_INFO_EMPTY);
						Recipe_Motor_Reset(cLABEL_INFO_EMPTY);
						return;
					}
				}
				else if (lb_info.Text == cLABEL_INFO_NEW)
				{
					xPart_Message_Select xpart_select = new xPart_Message_Select();
					if (xpart_select._Show("Are you sure you want to stop making the Recipe File ?", "No,Yes") == "Yes")
					{
						Recipe_Read_And_Update_Grid(strselect_file);

						if (cbGroupSel.SelectedIndex < 0)			cbGroupSel.SelectedIndex	= 0;

						return;
					}
				}
				else
				{
					Recipe_Read_And_Update_Grid(strselect_file);
					
					if (cbGroupSel.SelectedIndex < 0)			cbGroupSel.SelectedIndex	= 0;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	grid_body__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (m_bchange_possible == false)			return;

				if (m_temodify_event == teRECIPE_BODY_MODIFY_EVENT.CLICK)
				{
					Recipe_Body_Modify(e.Position);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	grid_body__grid_event_double_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (m_bchange_possible == false)			return;

				if (m_temodify_event == teRECIPE_BODY_MODIFY_EVENT.DOUBLECLICK)
				{
					Recipe_Body_Modify(e.Position);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}



		private void	btn_new_Click(object sender, EventArgs e)
		{
			try
			{
				Recipe_Body_Reset(cLABEL_INFO_NEW);
				Recipe_Motor_Reset(cLABEL_INFO_NEW);

				m_bbody_change = true;
			}
			catch (Exception ex)
			{
				grid_body._grid_redraw(true);

				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	btn_delete_Click(object sender, EventArgs e)
		{
			try
			{
				int nfile_location_row;
				if ((nfile_location_row = Get_Select_File_Location()) < 0)
				{
					return;
				}

				string strfile = string.Format(xRcpDef.cFORMAT_FILE_PATH, m_strfolder_recipe, lb_info.Text);
				if (m_xpath._Is_File(strfile) < 0)
				{
					xPart_Message_Confirm xpart_confirm = new xPart_Message_Confirm();
					xpart_confirm._Show(string.Format("Recipe File Name : {0}\nThe recipe file does not exist. Please 'RECIPE LIST' reload !!!", lb_info.Text));
					return;
				}

				xPart_Message_Select xpart_select = new xPart_Message_Select();
				if (xpart_select._Show(string.Format("Recipe File Name : {0}\nDo you want to delete ?", lb_info.Text), "No,Yes") != "Yes")
				{
					return;
				}

				if (m_xpath._Delete_File(strfile) < 0)
				{
					throw new Exception(string.Format("File : {0}\nFile delete fail", lb_info.Text));
				}

				grid_file._row_remove(nfile_location_row);

				Recipe_Body_Reset(cLABEL_INFO_EMPTY);
				Recipe_Motor_Reset(cLABEL_INFO_EMPTY);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	btn_save_Click(object sender, EventArgs e)
		{
			try
			{
				if (lb_info.Text == cLABEL_INFO_EMPTY ||
					lb_info.Text == cLABEL_INFO_RECIPE_READ_BODY_FAIL)
				{
					return;
				}

				if (lb_info.Text == cLABEL_INFO_NEW)
				{
					string strmake_recipe_file_name = "";
					if (m_ltmodel.Count == 0)
					{
						xPart_String xpart_string = new xPart_String();
						if (xpart_string._Show("RECIPE NAME SELECT", 0, out strmake_recipe_file_name) == xPart_String.teRESULT.OK)
						{
							if (Check_Recipe_Exist(strmake_recipe_file_name.ToUpper()) > 0)
							{
								xPart_Message_Confirm xpart_confirm = new xPart_Message_Confirm();
								xpart_confirm._Show(string.Format("Recipe Name : {0}\nThere same recipe name exists.", strmake_recipe_file_name));

								return;
							}
						}
						else
						{
							return;
						}
					}
					else
					{
						xPart_Digital xpart_digital = new xPart_Digital();
						if (xpart_digital._Show("RECIPE NAME SELECT", m_ltmodel, m_ltmodel[0], out strmake_recipe_file_name) == xPart_Digital.teRESULT.OK)
						{
							if (Check_Recipe_Exist(strmake_recipe_file_name.ToUpper()) > 0)
							{
								xPart_Message_Confirm xpart_confirm = new xPart_Message_Confirm();
								xpart_confirm._Show(string.Format("Recipe Name : {0}\nThere same recipe name exists.", strmake_recipe_file_name));

								return;
							}
						}
						else
						{
							return;
						}
					}
					strmake_recipe_file_name = strmake_recipe_file_name.ToUpper();

					if(Recipe_Write_Form_Grid(strmake_recipe_file_name) < 0)
					{
						return;
					}

					int ninsert_row = grid_file._row_insert() - 1;
					grid_file._set_cell_text(ninsert_row, 1, strmake_recipe_file_name);
					grid_file._grid_active(ninsert_row, 1, false);
				}
				else
				{
					if		(Get_Select_File_Location() < 0)
					{
						return;
					}
					else if (Recipe_Write_Form_Grid(lb_info.Text) < 0)
					{
						return;
					}
				}

				//레시피 변경 됨 IO
				if (string.IsNullOrWhiteSpace(m_strio_link_changed) == false  &&  string.IsNullOrWhiteSpace(m_strio_link_selected_recipe_name) == false)
				{
					if (lb_info.Text.ToUpper() == m_io._Get(m_strio_link_selected_recipe_name).ToUpper())
					{
						m_io._Set(m_strio_link_changed, "Yes");
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	btn_undo_Click(object sender, EventArgs e)
		{
			try
			{
				if (lb_info.Text == cLABEL_INFO_EMPTY	||
					lb_info.Text == cLABEL_INFO_NEW		||
					lb_info.Text == cLABEL_INFO_RECIPE_READ_BODY_FAIL)
				{
					return;
				}

				Recipe_Read_And_Update_Grid(lb_info.Text);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	btn_save_as_Click(object sender, EventArgs e)
		{
			try
			{
				string strmake_recipe_file_name = "";
				if (m_ltmodel.Count == 0)
				{
					xPart_String xpart_string = new xPart_String();
					if (xpart_string._Show("RECIPE NAME SELECT", 0, out strmake_recipe_file_name) == xPart_String.teRESULT.OK)
					{
						if (Check_Recipe_Exist(strmake_recipe_file_name.ToUpper()) > 0)
						{
							xPart_Message_Confirm xpart_confirm = new xPart_Message_Confirm();
							xpart_confirm._Show(string.Format("Recipe Name : {0}\nThre same recipe name exists.", strmake_recipe_file_name));

							return;
						}
					}
					else
					{
						return;
					}
				}
				else
				{
					xPart_Digital xpart_digital = new xPart_Digital();
					if (xpart_digital._Show("RECIPE NAME SELECT", m_ltmodel, m_ltmodel[0], out strmake_recipe_file_name) == xPart_Digital.teRESULT.OK)
					{
						if (Check_Recipe_Exist(strmake_recipe_file_name.ToUpper()) > 0)
						{
							xPart_Message_Confirm xpart_confirm = new xPart_Message_Confirm();
							xpart_confirm._Show(string.Format("Recipe Name : {0}\nThre same recipe name exists.", strmake_recipe_file_name));

							return;
						}
					}
					else
					{
						return;
					}
				}
				strmake_recipe_file_name = strmake_recipe_file_name.ToUpper();

				if (Recipe_Write_Form_Grid(strmake_recipe_file_name) < 0)
				{
					return;
				}

				int ninsert_row = grid_file._row_insert() - 1;
				grid_file._set_cell_text(ninsert_row, 1, strmake_recipe_file_name);
				grid_file._grid_active(ninsert_row, 1, false);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	btn_reload_Click(object sender, EventArgs e)
		{
			try
			{
				Recipe_List_Reload();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}



		private void	tmr_update_Tick(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(m_strio_link_change_possible) == false)
				{
					if		(m_io._Get(m_strio_link_change_possible) == "No"  &&
							 m_bchange_possible == true)
					{
						m_bchange_possible			= false;
						gb_file.Enabled				= false;
						btn_Ratio_Set_Sel.Enabled	= false;
						btn_Ratio_Set_All.Enabled	= false;
						btn_SaveSelection.Enabled	= false;
						MotorContorEnable(false);
						
						return;
					}
					else if (m_io._Get(m_strio_link_change_possible) == "Yes"  &&
							 m_bchange_possible == false)
					{
						m_bchange_possible			= true;
						gb_file.Enabled				= true;
						btn_Ratio_Set_Sel.Enabled	= true;
						btn_Ratio_Set_All.Enabled	= true;
						btn_SaveSelection.Enabled	= true;
						MotorContorEnable(true);
					}
				}

				switch (lb_info.Text)
				{
					case cLABEL_INFO_EMPTY:
						m_btoggle			= false;
						btn_new.Enabled		= true;
						btn_delete.Enabled	= false;
						btn_save.Enabled	= false;
						btn_undo.Enabled	= false;
						btn_save_as.Enabled	= false;
						btn_reload.Enabled	= true;

						break;
					case cLABEL_INFO_NEW:
						m_btoggle			= false;
						btn_new.Enabled		= false;
						btn_delete.Enabled	= false;
						btn_save.Enabled	= true;
						btn_undo.Enabled	= false;
						btn_save_as.Enabled	= false;
						btn_reload.Enabled	= true;

						break;
					case cLABEL_INFO_RECIPE_READ_BODY_FAIL:
						m_btoggle			= false;
						btn_new.Enabled		= true;
						btn_delete.Enabled	= false;
						btn_save.Enabled	= false;
						btn_undo.Enabled	= false;
						btn_save_as.Enabled	= false;
						btn_reload.Enabled	= true;

						break;
					default:
						if (m_bbody_change == true)
						{
							m_btoggle		= !m_btoggle;
						}
						else
						{
							m_btoggle		= false;
						}
						btn_new.Enabled		= true;
						btn_delete.Enabled	= true;
						btn_save.Enabled	= m_bbody_change;
						btn_undo.Enabled	= m_bbody_change;
						btn_save_as.Enabled	= true;
						btn_reload.Enabled	= true;

						break;
				}

				btn_save.ForeColor = m_btoggle ? Color.Red : m_color_fore_btn;
				btn_undo.ForeColor = btn_save.ForeColor;
			}
			catch (Exception ex)
			{
				tmr_update.Enabled = false;

				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		

		private int		Read_Config_File(string strFile)
		{
			string strkey = string.Empty;

			try
			{
				int		nindex		= 0;
				int		ncnt_motor	= 0;

				string strfile;
				m_xpath._Make_Path(strFile, out strfile);
				if (m_xpath._Is_File(strfile) < 0)
				{
					throw new Exception("File not exist");
				}

				List<string> ltsplit;
				string strsection = "Main", strvalue;
				m_xini_file._Get_Data(strfile, strsection, "Width", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Width\nValue empty");
				}
				m_nscreen_width		= int.Parse(strvalue.Trim());

				m_xini_file._Get_Data(strfile, strsection, "Height", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Height\nValue empty");
				}
				m_nscreen_height	= int.Parse(strvalue.Trim());

				m_xini_file._Get_Data(strfile, strsection, "Back_Color", out strvalue);
				if		(string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Back_Color\nValue empty");
				}
				else if (m_xsplit._Set_Split(strvalue.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) != 3)
				{
					throw new Exception(string.Format("Key : Back_Color\nValue : {0}\nSyntax error", strvalue));
				}
				m_color_back	= Color.FromArgb(int.Parse(ltsplit[0].Trim()), int.Parse(ltsplit[1].Trim()), int.Parse(ltsplit[2].Trim()));

				
				m_xini_file._Get_Data(strfile, strsection, "Fore_Core", out strvalue);
				if		(string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Fore_Core\nValue empty");
				}
				else if (m_xsplit._Set_Split(strvalue.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) != 3)
				{
					throw new Exception(string.Format("Key : Fore_Core\nValue : {0}\nSyntax error", strvalue));
				}
				m_color_fore = Color.FromArgb(int.Parse(ltsplit[0].Trim()), int.Parse(ltsplit[1].Trim()), int.Parse(ltsplit[2].Trim()));

				m_xini_file._Get_Data(strfile, strsection, "Model_List", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) != true) m_xsplit._Set_Split(strvalue, ",", StringSplitOptions.RemoveEmptyEntries, out m_ltmodel);

				m_xini_file._Get_Data(strfile, strsection, "Body_Data_Modify_Event", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) != true &&
					strvalue.Equals("Click", StringComparison.CurrentCultureIgnoreCase) == true)
				{
					m_temodify_event = teRECIPE_BODY_MODIFY_EVENT.CLICK;
				}

				m_xini_file._Get_Data(strfile, strsection, "Folder_Recipe", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Folder_Recipe\nValue empty");
				}
				else
				{
					m_xpath._Make_Path(strvalue, out m_strfolder_recipe);
					m_strfolder_recipe = (m_strfolder_recipe.Trim() + "\\").Replace("\\\\", "\\");
					if (m_xpath._Is_Directory(m_strfolder_recipe) < 0)
					{
						m_xpath._Make_Directory(m_strfolder_recipe);
					}
				}

				m_xini_file._Get_Data(strfile, strsection, "Link_File_Grid_Style_List", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Link_File_Grid_Style_List\nValue empty");
				}
				else
				{
					m_xpath._Make_Path(strvalue, out m_strlink_style_list);
					if (m_xpath._Is_File(m_strlink_style_list) < 0)
					{
						throw new Exception(string.Format("Key : Link_File_Grid_Style_List\nValue : {0}\nFile not exist", strvalue));
					}
				}

				m_xini_file._Get_Data(strfile, strsection, "Link_File_Grid_Style_Body", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Link_File_Grid_Style_Body\nValue empty");
				}
				else
				{
					m_xpath._Make_Path(strvalue, out m_strlink_style_body);
					if (m_xpath._Is_File(m_strlink_style_body) < 0)
					{
						throw new Exception(string.Format("Key : Link_File_Grid_Style_Body\nValue : {0}\nFile not exist", strvalue));
					}
				}

				m_xini_file._Get_Data(strfile, strsection, "IO_Link_Change_Possible", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == false)			m_strio_link_change_possible	= strvalue;

				m_xini_file._Get_Data(strfile, strsection, "IO_Link_Changed", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == false)			m_strio_link_changed	= strvalue;

				m_xini_file._Get_Data(strfile, strsection, "IO_Link_Selected_Recipe_Name", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == false)			m_strio_link_selected_recipe_name	= strvalue;

				m_xini_file._Get_Data(strfile, strsection, "Body_Fix_Rows", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Body_Fix_Rows\nValue empty");
				}
				m_nbody_fix_rows = int.Parse(strvalue.Trim()) < 0 ? 0 : int.Parse(strvalue.Trim());

				m_xini_file._Get_Data(strfile, strsection, "Body_Fix_Cols", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Body_Fix_Cols\nValue empty");
				}
				m_nbody_fix_cols = int.Parse(strvalue.Trim()) < 0 ? 0 : int.Parse(strvalue.Trim());

				m_xini_file._Get_Data(strfile, strsection, "Body_Item_Count", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Body_Item_Count\nValue empty");
				}
				int nbody_item_count = int.Parse(strvalue.Trim());

				m_xini_file._Get_Data(strfile, strsection, "Motor_Grid_Row_Height", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : Motor_Grid_Row_Height\nValue empty");
				}
				m_motor_grid_row_height = int.Parse(strvalue.Trim());


				strsection = "Body";

				for (nindex = 1; nindex <= nbody_item_count; nindex++)
				{
					strkey = string.Format("Item{0:000}", nindex);

					m_xini_file._Get_Data(strfile, strsection, strkey, out strvalue);
					if		(string.IsNullOrWhiteSpace(strvalue) == true)
					{
						throw new Exception(string.Format("Key : {0}\nValue empty", strkey));
					}
					else if (m_xsplit._Set_Split(strvalue.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) < 5)
					{
						throw new Exception(string.Format("Key : {0}, Value : {1}\nSyntax error", strkey, strvalue));
					}
					else if (ltsplit[0].Trim().Equals("D", StringComparison.CurrentCultureIgnoreCase) == true ||
							 ltsplit[0].Trim().Equals("A", StringComparison.CurrentCultureIgnoreCase) == true ||
							 ltsplit[0].Trim().Equals("S", StringComparison.CurrentCultureIgnoreCase) == true)
					{
						if		(ltsplit[0].Trim().Equals("A", StringComparison.CurrentCultureIgnoreCase) == true)
						{
							if (ltsplit.Count != 7)
							{
								throw new Exception(string.Format("Key : {0}, Value : {1}\nSyntax error", strkey, strvalue));
							}
						}
						else if (ltsplit[0].Trim().Equals("S", StringComparison.CurrentCultureIgnoreCase) == true)
						{
							if (ltsplit.Count != 5)
							{
								throw new Exception(string.Format("Key : {0}, Value : {1}\nSyntax error", strkey, strvalue));
							}
						}
					}
					else
					{
						throw new Exception(string.Format("Key : {0}, Value : {1}\nSyntax error", strkey, strvalue));
					}

					tsITEM tsitem			= new tsITEM();
					tsitem.strname			= ltsplit[1].Trim();
					tsitem.tspos			= new tsGRID_POS(int.Parse(ltsplit[2].Trim()), int.Parse(ltsplit[3].Trim()));
					if		(ltsplit[0].Trim().Equals("D", StringComparison.CurrentCultureIgnoreCase) == true)
					{
						tsitem.teitem_type	= teITEM_TYPE.DIGITAL;
						tsitem.ltdescriptor	= new List<string>();
						for (int nindex2 = 4; nindex2 < ltsplit.Count; nindex2++)
						{
							tsitem.ltdescriptor.Add(ltsplit[nindex2]);
						}
					}
					else if (ltsplit[0].Trim().Equals("A", StringComparison.CurrentCultureIgnoreCase) == true)
					{
						tsitem.teitem_type	= teITEM_TYPE.ANALOG;
						tsitem.dmin			= double.Parse(ltsplit[4].Trim());
						tsitem.dmax			= double.Parse(ltsplit[5].Trim());
						tsitem.ndecimal		= int.Parse(ltsplit[6].Trim());
					}
					else 
					{
						tsitem.teitem_type	= teITEM_TYPE.STRING;
						tsitem.nlength		= int.Parse(ltsplit[4].Trim());
					}
					m_ltitem.Add(tsitem);
					m_dtpos_to_item[string.Format(cFORMAT_POSITION_KEY, tsitem.tspos.nrow, tsitem.tspos.ncol)]	= tsitem;
					m_dtname_to_pos[tsitem.strname]																= tsitem.tspos;
				}

				strsection		= "Motor";
				m_xini_file._Get_Data(strfile, strsection, "MotorControl", out strvalue);
				if (string.IsNullOrWhiteSpace(strvalue) == true)
				{
					throw new Exception("Key : MotorControl\nValue empty");
				}
				m_strcontrol_type	= strvalue;

				if (m_xini_file._Get_Data(strfile, strsection, "VelSetType", out strvalue) > 0)
				{
					if (strvalue == "0")		m_vel_set_type	= xRcpDef.teVEL_SET_TYPE.SEPARATE;
					else						m_vel_set_type	= xRcpDef.teVEL_SET_TYPE.GROUP;
				}

				#region AxisXXX
				m_dtmotor.Clear();
				strsection		= "Motor";
				ncnt_motor		= 0;
				m_ncnt_servo	= 0;
				m_ncnt_step		= 0;

				while (true)
				{
					strkey = string.Format("Axis{0:000}", ncnt_motor);

					if (m_xini_file._Get_Data(strfile, strsection, strkey, out strvalue) < 0)			break;

					if		(string.IsNullOrWhiteSpace(strvalue) == true)
					{
						throw new Exception(string.Format("Key : {0}\nValue empty", strkey));
					}
					else if (m_xsplit._Set_Split(strvalue.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) < 8)
					{
						throw new Exception(string.Format("Key : {0}, Value : {1}\nSyntax error", strkey, strvalue));
					}

					/*
					var where	= m_dtmotor.Where(kvp => kvp.Value.strmotor_no == ltsplit[2].Trim());
					if (where.Count() > 0)
					{
						throw new Exception(string.Format("Key : {0}, Value : {1}\nThe motor number already exists", where.First().Key, where.First().Value.strmotor_no));
					}
					*/

					xRcpDef.tsMOTOR	motor	= new xRcpDef.tsMOTOR();
					motor.motor_type		= ltsplit[1].Trim() == "SV" ? xRcpDef.teMOTOR_TYPE.SERVO : xRcpDef.teMOTOR_TYPE.STEP;
					motor.strmotor_no		= ltsplit[2].Trim();
					motor.str_axis			= ltsplit[3].Trim();
					motor.nunit				= int.Parse(ltsplit[4]);
					motor.strdir_img		= ltsplit[5].Trim();
					motor.strhome_dir		= ltsplit[6].Trim();
					motor.bdir_reverse		= bool.Parse(ltsplit[7].ToLower());
					if (ltsplit.Count >= 9)
					{
						motor.strio_current_position = ltsplit[8].Trim();
					}
					else
                    {
						motor.strio_current_position = "";

					}
					if (ltsplit.Count == 10)
					{
						motor.strio_current_position_unknown_text = ltsplit[9].Trim();
					}
					else
                    {
						motor.strio_current_position_unknown_text = "";

					}
					motor.dtpos	= new ConcurrentDictionary<string, double>();
					motor.dtvel	= new ConcurrentDictionary<string, xRcpDef.tsVEL>();

					m_dtmotor.TryAdd(ltsplit[0].Trim(), motor);

					if (motor.motor_type == xRcpDef.teMOTOR_TYPE.SERVO)			m_ncnt_servo++;
					else														m_ncnt_step++;

					m_dtmotor_list.Add(ncnt_motor, ltsplit[0].Trim());
					ncnt_motor++;
				}
				#endregion

				#region GroupXXX
				strsection	= "Motor";
				nindex		= 0;
				//List<int> ltaxis_used	= new List<int>();
				while (true)
				{
					strkey = string.Format("Group{0:000}", nindex);

					if (m_xini_file._Get_Data(strfile, strsection, strkey, out strvalue) < 0)			break;

					if		(string.IsNullOrWhiteSpace(strvalue) == true)
					{
						throw new Exception(string.Format("Key : {0}\nValue empty", strkey));
					}
					else if (m_xsplit._Set_Split(strvalue.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) < 2)
					{
						throw new Exception(string.Format("Key : {0}, Value : {1}\nSyntax error", strkey, strvalue));
					}
					else if (ltsplit.Count > 6)
					{
						throw new Exception(string.Format("Key : {0}, Value : {1}\nSyntax error", strkey, strvalue));
					}

					
					tsMOTOR_GROUP	tsgroup		= new tsMOTOR_GROUP();
					tsgroup.strgroup_name		= ltsplit[0];
					tsgroup.ltmotor_name		= new List<string>();
					tsgroup.dtuse_motor_name	= new Dictionary<string, List<string>>();
					int	naxis_no			= 0;

					for (int i = 1; i < ltsplit.Count; i++)
					{
						naxis_no	= int.Parse(ltsplit[i]);
						if		(naxis_no >= ncnt_motor)
						{
							throw new Exception(string.Format("Key : {0}\nAxis No. error - Range over", strkey));
						}
						/*else if (ltaxis_used.Contains(naxis_no) == true)
						{
							throw new Exception(string.Format("Key : {0}\nAxis No. error - duplication", strkey));
						}*/

						//ltaxis_used.Add(naxis_no);
						tsgroup.ltmotor_name.Add(m_dtmotor_list[naxis_no]);
					}

					m_dtmotor_group[nindex]	= tsgroup;

					nindex++;
				}
				#endregion

				#region GroupPosItemXXX
				strsection	= "Motor";
				nindex		= 0;
				while (true)
				{
					strkey = string.Format("GroupPosItem{0:000}", nindex);

					if (m_xini_file._Get_Data(strfile, strsection, strkey, out strvalue) < 0)			break;

					if		(string.IsNullOrWhiteSpace(strvalue) == true)
					{
						throw new Exception(string.Format("Key : {0}\nValue empty", strkey));
					}
					else if (m_xsplit._Set_Split(strvalue.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) < 1)
					{
						throw new Exception(string.Format("Key : {0}, Value : {1}\nSyntax error", strkey, strvalue));
					}
					
					tsMOTOR_GROUP	tsgroup			= m_dtmotor_group[nindex];
					string			strmotor_name	= string.Empty;
					List<string>	ltsplit2; 

					for (int i = 0; i < ltsplit.Count; i++)
					{
						List<string>	ltuse_motor_name	= new List<string>();

						if (m_xsplit._Set_Split(ltsplit[i].Trim(), "#", StringSplitOptions.RemoveEmptyEntries, out ltsplit2) > 1)
						{
							for (int j = 1; j < ltsplit2.Count; j++)
							{
								strmotor_name	= m_dtmotor_list[int.Parse(ltsplit2[j])];

								ltuse_motor_name.Add(strmotor_name);
							}
						}
						else
						{
							foreach (string name in tsgroup.ltmotor_name)
							{
								ltuse_motor_name.Add(name);
							}
						}

						tsgroup.dtuse_motor_name.Add(ltsplit2[0], ltuse_motor_name);

						foreach (string name in ltuse_motor_name)
						{
							m_dtmotor[name].dtpos[ltsplit2[0]]	= 0;
							if (m_vel_set_type == xRcpDef.teVEL_SET_TYPE.SEPARATE)			m_dtmotor[name].dtvel[ltsplit2[0]]	= new xRcpDef.tsVEL(1, 1, 1);
						}
					}

					m_dtmotor_group[nindex]	= tsgroup;

					nindex++;
				}
				#endregion

				if (m_vel_set_type == xRcpDef.teVEL_SET_TYPE.GROUP)
				{
					strsection	= "Motor";
					nindex		= 0;
					for (nindex = 0; nindex < m_dtmotor_list.Count; nindex++)
					{
						strkey = string.Format("AxisVel{0:000}", nindex);

						if (m_xini_file._Get_Data(strfile, strsection, strkey, out strvalue) < 0)
						{
							throw new Exception(string.Format("Key : {0}\nKey None", strkey));
						}

						if		(string.IsNullOrWhiteSpace(strvalue) == true)
						{
							throw new Exception(string.Format("Key : {0}\nValue empty", strkey));
						}
						else if (m_xsplit._Set_Split(strvalue.Trim(), ",", StringSplitOptions.RemoveEmptyEntries, out ltsplit) < 4)
						{
							throw new Exception(string.Format("Key : {0}, Value : {1}\nSyntax error", strkey, strvalue));
						}
					
						xRcpDef.tsMOTOR	tsmotor			= m_dtmotor[m_dtmotor_list[nindex]];
						Dictionary<int,string>	dtlist	= new Dictionary<int, string>();

						m_dtmax_vel[m_dtmotor_list[nindex]]	= new tsMaxVel(double.Parse(ltsplit[0]), double.Parse(ltsplit[1]), double.Parse(ltsplit[2]));

						int ncnt = 0;
						for (int i = 3; i < ltsplit.Count; i++)
						{
							tsmotor.dtvel[ltsplit[i]]	= new xRcpDef.tsVEL();
							dtlist.Add(ncnt++, ltsplit[i]);
						}

						m_dtvel_list.Add(m_dtmotor_list[nindex], dtlist);

						m_dtmotor[m_dtmotor_list[nindex]]	= tsmotor;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}) Fail - Key : {1}", strFile, strkey));

				return -1;
			}

			return 1;
		}

		private int		Control_Alignment()
		{
			try
			{
				this.Size				= new Size(m_nscreen_width, m_nscreen_height);

				gb_file.Location		= new Point(10, m_nscreen_height - gb_file.Height - 10);

				grid_file.Location		= new Point(10, 10);
				grid_file.Size			= new Size(gb_file.Width, gb_file.Location.Y - 10);
				
				lb_info.Location		= new Point(grid_file.Location.X + grid_file.Width + 5, 10);
				lb_info.Size			= new Size(m_nscreen_width - grid_body.Location.X - 10, lb_info.Height);

				grid_body.Location		= new Point(lb_info.Location.X, lb_info.Location.Y + lb_info.Height + 3);
				grid_body.Size			= new Size(lb_info.Width - gbMotor.Width - 10, m_nscreen_height - grid_body.Location.Y - 10);

				//gbMotor.Location		= new Point(grid_body.Right + 10,  grid_body.Top);
				//gbMotor.Height			= grid_body.Height;

				grid_file.BackColor		= m_color_back;
				grid_body.BackColor		= m_color_back;

				lb_info.BackColor		= m_color_back;
				lb_info.ForeColor		= m_color_fore;
				lb_info.Text			= cLABEL_INFO_EMPTY;

				gb_file.BackColor		= m_color_back;
				gb_file.ForeColor		= m_color_fore;

				grid_body._Fixed_Rows	= m_nbody_fix_rows;
				grid_body._Fixed_Cols	= m_nbody_fix_cols;

				grid_file._style_apply(m_strlink_style_list);
				grid_body._style_apply(m_strlink_style_body);

				Recipe_List_Reload();

				m_color_fore_btn		= btn_save.ForeColor;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));

				return -1;
			}

			return 1;
		}

		private int		Recipe_List_Reload()
		{
			try
			{
				if (m_xpath._Is_Directory(m_strfolder_recipe) > 0)
				{
					List<string> ltfile	= new List<string>();
					DirectoryInfo di	= new DirectoryInfo(m_strfolder_recipe);
					foreach (FileInfo fi in di.GetFiles())
					{
						if (fi.Extension.Equals(".RCP", StringComparison.CurrentCultureIgnoreCase) == true)
						{
							ltfile.Add(fi.Name.Substring(0, fi.Name.Length - 4));
						}
					}

					grid_file._grid_redraw(false);

					grid_file._Count_Row = ltfile.Count + 1;

					for (int nrow = 1; nrow <= ltfile.Count; nrow++)
					{
						grid_file._set_cell_text(nrow, 1, ltfile[nrow - 1]);
					}

					grid_file._grid_redraw(true);
				}
			}
			catch (Exception ex)
			{
				grid_file._grid_redraw(true);

				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));

				return -1;
			}

			return 1;
		}

		private int		Recipe_Read_And_Update_Grid(string strFile_Name, bool bGrid_Redraw_Function_On = true)
		{
			try
			{
				string	strerr_msg;
				if (m_rcp_mt_can.Recipe_Read(strFile_Name, new List<string>(m_dtname_to_pos.Keys), ref m_dtbody, ref m_dtmotor, out strerr_msg) < 0)
				{
					lb_info.Text	= strerr_msg;
					return -1;
				}

				UpdateMotorGrid(cbGroupSel.SelectedIndex, false);
				UpdateMotorVelGrid(cbGroupSel.SelectedIndex, false);
				MotorContorIndexReset();

				//tableLayoutPanel1.Enabled	= true;

				UpdateBodyGrid(bGrid_Redraw_Function_On);

				lb_info.Text	= strFile_Name;
				m_bbody_change	= false;

				return 1;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));

				return -1;
			}
		}

		private int		Recipe_Write_Form_Grid(string strFile_Name)
		{
			try
			{
				if (m_evInterlock != null)
				{
					List<tsINTERLOCK> ltinterlock = new List<tsINTERLOCK>();

					foreach (tsITEM tsitem in m_ltitem)
					{
						tsINTERLOCK tsinterlock = new tsINTERLOCK();
						tsinterlock.nrow		= tsitem.tspos.nrow;
						tsinterlock.ncol		= tsitem.tspos.ncol;
						tsinterlock.strname		= tsitem.strname;
						tsinterlock.strvalue	= grid_body._get_text(tsitem.tspos.nrow, tsitem.tspos.ncol);

						ltinterlock.Add(tsinterlock);

						m_dtbody[tsinterlock.strname] = tsinterlock.strvalue;
					}

					if (m_evInterlock.Invoke(strFile_Name, ltinterlock) < 0)
					{
						return -1;
					}
				}

				foreach (tsITEM tsitem in m_ltitem)
				{
					m_dtbody[tsitem.strname] = grid_body._get_text(tsitem.tspos.nrow, tsitem.tspos.ncol);
				}

				m_rcp_mt_can.Recipe_Write(strFile_Name, m_dtbody, m_dtmotor);

				lb_info.Text	= strFile_Name;
				m_bbody_change	= false;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));

				return -1;
			}

			return 1;
		}

		private int		Recipe_Motor_Modify_From_Grid(List<string> ltFileName)
		{
			try
			{
				ConcurrentDictionary<string, string>[]				dtbody	= new ConcurrentDictionary<string, string>[ltFileName.Count];
				ConcurrentDictionary<string, xRcpDef.tsMOTOR>[]		dtmotor	= new ConcurrentDictionary<string, xRcpDef.tsMOTOR>[ltFileName.Count];
				
				string	strfile	= string.Empty;
				string	strerr_msg;
			
				#region Read
				for (int i = 0; i < ltFileName.Count; i++)
				{
					dtbody[i]	= new ConcurrentDictionary<string, string>();
					dtmotor[i]	= new ConcurrentDictionary<string, xRcpDef.tsMOTOR>(m_dtmotor);
			
					strfile = string.Format(xRcpDef.cFORMAT_FILE_PATH, m_strfolder_recipe, ltFileName[i]);
					if (m_xpath._Is_File(strfile) < 0)
					{
						throw new Exception("File not exist");
					}
			
					if (m_rcp_mt_can.Recipe_Read(ltFileName[i], new List<string>(m_dtname_to_pos.Keys), ref dtbody[i], ref dtmotor[i], out strerr_msg) < 0)
					{
						throw new Exception(strerr_msg);
					}
				}
				#endregion
			
				#region Modify
				SourceGrid2.Position	pos_start	= new SourceGrid2.Position();
				SourceGrid2.Position	pos_end		= new SourceGrid2.Position();
				
				bool	bmodified	= false;
				int		nrow			= 0;
				int		ncol			= 0;
				double	dval			= 0;
				string	strpos_name		= string.Empty;
				string	strvel_name		= string.Empty;
				string	strmotor_name	= string.Empty;
			
				if (grid_Motor._Count_Row >= 2  &&  grid_Motor.Selection.Count > 0)
				{
					grid_Motor._get_selection_range(out pos_start, out pos_end);
				
					if (pos_start.Column >= (int)teGRID_MT_ITEM.POS)
					{
						for (int i = 0; i < grid_Motor.Selection.GetCellsPositions().Count; i++)
						{
							nrow	= grid_Motor.Selection.GetCellsPositions()[i].Row;
							ncol	= grid_Motor.Selection.GetCellsPositions()[i].Column;
			
							if (nrow == 0)			continue;
			
							strmotor_name	= grid_Motor[nrow, (int)teGRID_MT_ITEM.MOTOR_NAME].ToString();
							strpos_name		= grid_Motor[nrow, (int)teGRID_MT_ITEM.POS_NAME].ToString();

							dval	= double.Parse(grid_Motor[nrow, ncol].ToString());
			
							for (int j = 0; j < ltFileName.Count; j++)
							{
								if		(dtmotor[j].ContainsKey(strmotor_name) == false  &&  m_dtmotor.ContainsKey(strmotor_name) == true)
								{
									dtmotor[j][strmotor_name]	= m_dtmotor[strmotor_name];
								}
								else if (m_dtmotor.ContainsKey(strmotor_name) == false)
								{
									continue;
								}

								switch ((teGRID_MT_ITEM)ncol)
								{
									case teGRID_MT_ITEM.POS : dtmotor[j][strmotor_name].dtpos[strpos_name]	= dval;		break;
								}

								if (dtmotor[j][strmotor_name].dtvel.ContainsKey(strpos_name) == true)
								{
									xRcpDef.tsVEL ts	= new xRcpDef.tsVEL();
									if (dtmotor[j][strmotor_name].dtvel.ContainsKey(strpos_name) == true)
									{
										ts	= dtmotor[j][strmotor_name].dtvel[strpos_name];
									}
			
									switch ((teGRID_MT_ITEM)ncol)
									{
										case teGRID_MT_ITEM.VEL : ts.dvel	= dval;		break;
										case teGRID_MT_ITEM.ACC : ts.dacc	= dval;		break;
										case teGRID_MT_ITEM.DEC : ts.ddec	= dval;		break;
									}
			
									dtmotor[j][strmotor_name].dtvel[strpos_name]	= ts;
								}
							}
						}
			
						bmodified	= true;
					}
				}
			
				if (grid_MotorVel._Count_Row >= 2  &&  grid_MotorVel.Selection.Count > 0)
				{
					grid_MotorVel._get_selection_range(out pos_start, out pos_end);
				
					if (pos_start.Column >= (int)teGRID_MT_VEL_ITEM.VEL)
					{
						for (int i = 0; i < grid_MotorVel.Selection.GetCellsPositions().Count; i++)
						{
							nrow	= grid_MotorVel.Selection.GetCellsPositions()[i].Row;
							ncol	= grid_MotorVel.Selection.GetCellsPositions()[i].Column;
			
							if (nrow == 0)			continue;
			
							strmotor_name	= grid_MotorVel[nrow, (int)teGRID_MT_VEL_ITEM.MOTOR_NAME].ToString();
							strvel_name		= grid_MotorVel[nrow, (int)teGRID_MT_VEL_ITEM.VEL_NAME].ToString();
			
							dval	= double.Parse(grid_MotorVel[nrow, ncol].ToString());
			
							for (int j = 0; j < ltFileName.Count; j++)
							{
								if		(dtmotor[j].ContainsKey(strmotor_name) == false  &&  m_dtmotor.ContainsKey(strmotor_name) == true)
								{
									dtmotor[j][strmotor_name]	= m_dtmotor[strmotor_name];
								}
								else if (m_dtmotor.ContainsKey(strmotor_name) == false)
								{
									continue;
								}

								switch ((teGRID_MT_VEL_ITEM)ncol)
								{
									case teGRID_MT_VEL_ITEM.VEL :
										{
											xRcpDef.tsVEL ts	= new xRcpDef.tsVEL();
											if (dtmotor[j][strmotor_name].dtvel.ContainsKey(strvel_name) == true)
											{
												ts	= dtmotor[j][strmotor_name].dtvel[strvel_name];
											}

											ts.dvel	= dval;
											dtmotor[j][strmotor_name].dtvel[strvel_name]	= ts;
										}
										break;
									case teGRID_MT_VEL_ITEM.ACC :
										{
											foreach (var vel in dtmotor[j][strmotor_name].dtvel)
											{
												xRcpDef.tsVEL ts	= new xRcpDef.tsVEL();
												if (dtmotor[j][strmotor_name].dtvel.ContainsKey(vel.Key) == true)
												{
													ts	= dtmotor[j][strmotor_name].dtvel[vel.Key];
												}

												ts.dacc	= dval;
												dtmotor[j][strmotor_name].dtvel[vel.Key]	= ts;
											}
										}
										break;
									case teGRID_MT_VEL_ITEM.DEC :
										{
											foreach (var vel in dtmotor[j][strmotor_name].dtvel)
											{
												xRcpDef.tsVEL ts	= new xRcpDef.tsVEL();
												if (dtmotor[j][strmotor_name].dtvel.ContainsKey(vel.Key) == true)
												{
													ts	= dtmotor[j][strmotor_name].dtvel[vel.Key];
												}

												ts.ddec	= dval;
												dtmotor[j][strmotor_name].dtvel[vel.Key]	= ts;
											}
										}
										break;
								}
							}
						}
			
						bmodified	= true;
					}
				}
			
				if (bmodified == false)			return 1;
				#endregion
			
			
				#region Write
				for (int i = 0; i < ltFileName.Count; i++)
				{
					if (m_rcp_mt_can.Recipe_Write(ltFileName[i], dtbody[i], dtmotor[i]) < 0)
					{
						throw new Exception(string.Format("저장 오류 : {0}, {1}, {2}", ltFileName[i], dtbody[i], dtmotor[i]));
					}
				}
				#endregion
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}) Fail", ltFileName));

				return -1;
			}

			return 1;
		}



		#region Body

		private int		Recipe_Body_Reset(string strSet_Label_Info)
		{
			try
			{
				lb_info.Text = strSet_Label_Info;

				if (strSet_Label_Info == cLABEL_INFO_RECIPE_READ_BODY_FAIL)
				{
					return 1;
				}

				grid_body._grid_redraw(false);

				if		(strSet_Label_Info == cLABEL_INFO_NEW)
				{
					foreach (tsITEM tsitem in m_ltitem)
					{
						switch (tsitem.teitem_type)
						{
							case teITEM_TYPE.DIGITAL:
								grid_body._set_text(tsitem.tspos.nrow, tsitem.tspos.ncol, tsitem.ltdescriptor[0]);

								break;
							case teITEM_TYPE.ANALOG:
								grid_body._set_text(tsitem.tspos.nrow, tsitem.tspos.ncol, tsitem.dmin.ToString());

								break;
							default:
								grid_body._set_text(tsitem.tspos.nrow, tsitem.tspos.ncol, "");

								break;
						}
					}
				}
				else if (strSet_Label_Info == cLABEL_INFO_EMPTY)
				{
					foreach (tsITEM tsitem in m_ltitem)
					{
						grid_body._set_text(tsitem.tspos.nrow, tsitem.tspos.ncol, "");
					}
				}
				else
				{
					Recipe_Read_And_Update_Grid(strSet_Label_Info, false);
				}

				grid_body._grid_redraw(true);
			}
			catch (Exception ex)
			{
				grid_body._grid_redraw(true);

				xUtility_Ex_Console._Write(ex, xCommon.Make_Log_Msg("({0}) Fail", strSet_Label_Info));

				return -1;
			}

			return 1;
		}

		private int		Get_Select_File_Location()
		{
			int nfile_location_row = -1;

			try
			{
				string strselect_file = lb_info.Text;
				if		(strselect_file == cLABEL_INFO_EMPTY ||
						 strselect_file == cLABEL_INFO_NEW)
				{
					return -1;
				}
				else if ((nfile_location_row = Check_Recipe_Exist(strselect_file)) < 0)
				{
					xPart_Message_Confirm xpart_confirm = new xPart_Message_Confirm();
					xpart_confirm._Show(string.Format("Search Name : {0}\nhe recipe name does not exist in the 'Recipe File List'", strselect_file));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("() Fail"));

				return -1;
			}

			return nfile_location_row;
		}

		private int		Check_Recipe_Exist(string strFile_Name)
		{
			int nfile_location_row = -1;

			try
			{
				for (int nrow = 1; nrow < grid_file._Count_Row; nrow++)
				{
					if (grid_file._get_cell_text(nrow, 1) == strFile_Name)
					{
						nfile_location_row = nrow;

						break;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, xCommon.Make_Log_Msg("({0}) Fail", strFile_Name));
			}

			return nfile_location_row;
		}

		private void	Recipe_Body_Modify(SourceGrid2.Position Pos)
		{
			try
			{
				if (lb_info.Text == cLABEL_INFO_EMPTY ||
					lb_info.Text == cLABEL_INFO_RECIPE_READ_BODY_FAIL)
				{
					return;
				}

				string strkey = string.Format(cFORMAT_POSITION_KEY, Pos.Row, Pos.Column);
				if (m_dtpos_to_item.ContainsKey(strkey) != true)
				{
					return;
				}

				string strvalue = "";
				string strdefault_value = grid_body._get_text(Pos.Row, Pos.Column);
				tsITEM tsitem			= m_dtpos_to_item[strkey];
				if		(tsitem.teitem_type == teITEM_TYPE.DIGITAL)
				{
					xPart_Digital xpart_digital = new xPart_Digital();
					if (xpart_digital._Show(tsitem.strname, tsitem.ltdescriptor, strdefault_value, out strvalue) != xPart_Digital.teRESULT.OK)
					{
						return;
					}
				}
				else if (tsitem.teitem_type == teITEM_TYPE.ANALOG)
				{
					xPart_Analog xpart_analog = new xPart_Analog();
					if (xpart_analog._Show(tsitem.strname, tsitem.dmin.ToString(), tsitem.dmax.ToString(), tsitem.ndecimal, out strvalue) != xPart_Analog.teRESULT.OK)
					{
						return;
					}
					strvalue = string.Format("{0:F" + tsitem.ndecimal.ToString() + "}", double.Parse(strvalue));
				}
				else
				{
					xPart_String xpart_string = new xPart_String();
					if (xpart_string._Show(tsitem.strname, tsitem.nlength, out strvalue) != xPart_String.teRESULT.OK)
					{
						return;
					}
				}
				grid_body._set_text(Pos.Row, Pos.Column, strvalue);

				if (strvalue != strdefault_value)
				{
					m_bbody_change = true;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box._Error(ex, xCommon.Make_Log_Msg("({0}) Fail", Pos.ToString()));
			}
		}

		private void	UpdateBodyGrid(bool bGrid_Redraw_Function_On = true)
		{
			try
			{
				if (bGrid_Redraw_Function_On == true)
				{
					grid_body._grid_redraw(false);
				}

				tsGRID_POS tspos;
				foreach (KeyValuePair<string, string> key_value in m_dtbody)
				{
					tspos = m_dtname_to_pos[key_value.Key];

					grid_body._set_text(tspos.nrow, tspos.ncol, key_value.Value);
				}

				if (bGrid_Redraw_Function_On == true)
				{
					grid_body._grid_redraw(true);
				}
			}
			catch (Exception ex)
			{
				if (bGrid_Redraw_Function_On == true)
				{
					grid_body._grid_redraw(true);
				}

				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("({0}) Fail", bGrid_Redraw_Function_On));
			}
		}

		#endregion



		#region Motor

		private int		Recipe_Motor_Reset(string strSet_Label_Info)
		{
			try
			{
				lb_info.Text = strSet_Label_Info;

				if (strSet_Label_Info == cLABEL_INFO_RECIPE_READ_BODY_FAIL)
				{
					return 1;
				}

				if		(strSet_Label_Info == cLABEL_INFO_NEW)
				{
					foreach (var motor in m_dtmotor)
					{
						foreach (var pos in motor.Value.dtpos)
						{
							m_dtmotor[motor.Key].dtpos[pos.Key]	= 0;
						}

						foreach (var vel in motor.Value.dtvel)
						{
							m_dtmotor[motor.Key].dtvel[vel.Key]	= new xRcpDef.tsVEL(1, 1, 1);
						}
					}

					//tableLayoutPanel1.Enabled	= true;
				}
				else if (strSet_Label_Info == cLABEL_INFO_EMPTY)
				{
					foreach (var motor in m_dtmotor)
					{
						foreach (var pos in motor.Value.dtpos)
						{
							m_dtmotor[motor.Key].dtpos[pos.Key]	= 0;
						}

						foreach (var vel in motor.Value.dtvel)
						{
							m_dtmotor[motor.Key].dtvel[vel.Key]	= new xRcpDef.tsVEL(0, 0, 0);
						}
					}

					//tableLayoutPanel1.Enabled	= false;
				}
				else
				{
					//tableLayoutPanel1.Enabled	= true;
				}

				UpdateMotorGrid(cbGroupSel.SelectedIndex, false);
				UpdateMotorVelGrid(cbGroupSel.SelectedIndex, false);
				MotorContorIndexReset();
			}
			catch (Exception ex)
			{
				grid_body._grid_redraw(true);

				xUtility_Ex_Console._Write(ex, xCommon.Make_Log_Msg("({0}) Fail", strSet_Label_Info));

				return -1;
			}

			return 1;
		}

		private void	SetAxisCombo()
		{
			try
			{
				for (int i = 0; i < m_dtmotor_group.Count; i++)
				{
					cbGroupSel.Items.Add(string.Format("{0}. {1}", i, m_dtmotor_group[i].strgroup_name));
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	UpdateMotorGrid(int nIndex, bool bGridClear = true)
		{
			try
			{
				if (nIndex < 0)			return;

				bool		bback_color			= true;
				int			nrow				= 1;
				int			ngroup2_row_span	= 0;
				string		strpos_name			= string.Empty;
				string[]	strnames			= new string[2];
				Color		color_back_btn		= Color.FromArgb(255,255,0);
				Color		color_fore_btn		= Color.FromArgb(0,0,0);

				List<string>	ltsplit	= new List<string>();
				Dictionary<string, tsMergeInfo>	dic_group1_merge	= new Dictionary<string, tsMergeInfo>();

				if (bGridClear == true  &&  grid_Motor._Count_Row > 1)			grid_Motor.Rows.RemoveRange(1, grid_Motor._Count_Row-1);

				foreach (var use_motor in m_dtmotor_group[nIndex].dtuse_motor_name)
				{
					ngroup2_row_span	= 0;
					strpos_name			= use_motor.Key;

					foreach (string strmotor_name in use_motor.Value)
					{
						///////////////////////////////
						m_xsplit._Set_Split(strpos_name, "_", StringSplitOptions.RemoveEmptyEntries, out ltsplit);

						if (dic_group1_merge.ContainsKey(ltsplit[0]) == true)
						{
							dic_group1_merge[ltsplit[0]]	= dic_group1_merge[ltsplit[0]].AddRowSpan(1);
						}
						else
						{
							if (ltsplit.Count == 1)			dic_group1_merge.Add(ltsplit[0], new tsMergeInfo(nrow, 2, 1, 2));
							else							dic_group1_merge.Add(ltsplit[0], new tsMergeInfo(nrow, 2, 1, 1));

							bback_color	= !bback_color;
						}

						if (ltsplit.Count == 1)
						{
							strnames[0]	= ltsplit[0];
							strnames[1]	= ltsplit[0];
						}
						else
						{
							strnames[0]	= ltsplit[0];
							strnames[1]	= ltsplit[1];
						}
						///////////////////////////////

						if (bGridClear == true  ||  grid_Motor._Count_Row <= nrow)
						{
							grid_Motor._row_insert();
							grid_Motor.Rows[nrow].Height	= m_motor_grid_row_height;

							if (bback_color == false)
							{
								color_back_btn	= Color.FromArgb(100,255,255);
								grid_Motor._set_cell_color_back_row(nrow, Color.Yellow);
							}
							else
							{
								color_back_btn	= Color.FromArgb(240,255,255);
								grid_Motor._set_cell_color_back_row(nrow, Color.White);
							}
							grid_Motor._set_button_color_back(nrow, (int)teGRID_MT_ITEM.POS, color_back_btn);
							grid_Motor._set_button_color_back(nrow, (int)teGRID_MT_ITEM.VEL, color_back_btn);
							grid_Motor._set_button_color_back(nrow, (int)teGRID_MT_ITEM.ACC, color_back_btn);
							grid_Motor._set_button_color_back(nrow, (int)teGRID_MT_ITEM.DEC, color_back_btn);

							grid_Motor._set_button_color_fore(nrow, (int)teGRID_MT_ITEM.POS, color_fore_btn);
							grid_Motor._set_button_color_fore(nrow, (int)teGRID_MT_ITEM.VEL, color_fore_btn);
							grid_Motor._set_button_color_fore(nrow, (int)teGRID_MT_ITEM.ACC, color_fore_btn);
							grid_Motor._set_button_color_fore(nrow, (int)teGRID_MT_ITEM.DEC, color_fore_btn);
						}

						grid_Motor._set_cell_text(nrow,	  (int)teGRID_MT_ITEM.POS_NAME,		strpos_name);
						grid_Motor._set_cell_text(nrow,	  (int)teGRID_MT_ITEM.MOTOR_NAME,	strmotor_name);
						grid_Motor._set_cell_text(nrow,	  (int)teGRID_MT_ITEM.GROUP_NAME1,	strnames[0]);
						grid_Motor._set_cell_text(nrow,	  (int)teGRID_MT_ITEM.GROUP_NAME2,	strnames[1]);
						grid_Motor._set_cell_text(nrow,	  (int)teGRID_MT_ITEM.AXIS_NAME,	m_dtmotor[strmotor_name].str_axis);
						grid_Motor._set_button_text(nrow, (int)teGRID_MT_ITEM.POS,			m_dtmotor[strmotor_name].dtpos[strpos_name].ToString());
						if (m_dtmotor[strmotor_name].dtvel.ContainsKey(strpos_name) == true)
						{
							grid_Motor._set_button_text(nrow, (int)teGRID_MT_ITEM.VEL,			m_dtmotor[strmotor_name].dtvel[strpos_name].dvel.ToString());
							grid_Motor._set_button_text(nrow, (int)teGRID_MT_ITEM.ACC,			m_dtmotor[strmotor_name].dtvel[strpos_name].dacc.ToString());
							grid_Motor._set_button_text(nrow, (int)teGRID_MT_ITEM.DEC,			m_dtmotor[strmotor_name].dtvel[strpos_name].ddec.ToString());
						}

						nrow++;
						ngroup2_row_span++;
					}

					for (int ncol = 0; ncol < 4; ncol++)
					{
						if (ncol == 1  ||  ncol == 2)			continue;

						grid_Motor._span(nrow-ngroup2_row_span, ncol, ngroup2_row_span, 1);
					}
				}

				#region Group1 셀 합치기
				foreach (var merge in dic_group1_merge)
				{
					grid_Motor._span(merge.Value.nrow, merge.Value.ncol, merge.Value.nrow_span, merge.Value.ncol_span);
				}
				#endregion
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("({0}, {1}) Fail", nIndex, bGridClear));
			}
		}

		private void	UpdateMotorVelGrid(int nIndex, bool bGridClear = true)
		{
			string	strmotor_name_1	= string.Empty;
			string	strvel_name		= string.Empty;

			try
			{
				if (m_vel_set_type == xRcpDef.teVEL_SET_TYPE.SEPARATE)			return;

				if (nIndex < 0)			return;

				bool		bback_color		= false;
				int			nrow			= 1;
				int			naxis_row_span	= 0;
				Color		color_back_btn	= Color.FromArgb(255,255,0);
				Color		color_fore_btn	= Color.FromArgb(0,0,0);
				int[]		nmerge_col		= new int[] {(int)teGRID_MT_VEL_ITEM.AXIS_NAME, (int)teGRID_MT_VEL_ITEM.ACC, (int)teGRID_MT_VEL_ITEM.DEC};
				

				List<string>	ltsplit	= new List<string>();

				if (bGridClear == true  &&  grid_MotorVel._Count_Row > 1)			grid_MotorVel.Rows.RemoveRange(1, grid_MotorVel._Count_Row-1);

				foreach (string	strmotor_name in m_dtmotor_group[nIndex].ltmotor_name)
				{
					strmotor_name_1	= strmotor_name;
					naxis_row_span	= 0;

					for (int i = 0; i < m_dtvel_list[strmotor_name].Count; i++)
					{
						strvel_name	= m_dtvel_list[strmotor_name][i];

						if (bGridClear == true  ||  grid_MotorVel._Count_Row <= nrow)
						{
							grid_MotorVel._row_insert();
							grid_MotorVel.Rows[nrow].Height	= m_motor_grid_row_height;

							if (bback_color == false)
							{
								color_back_btn	= Color.FromArgb(100,255,255);
								grid_MotorVel._set_cell_color_back_row(nrow, Color.Yellow);
							}
							else
							{
								color_back_btn	= Color.FromArgb(240,255,255);
								grid_MotorVel._set_cell_color_back_row(nrow, Color.White);
							}
							grid_MotorVel._set_button_color_back(nrow, (int)teGRID_MT_VEL_ITEM.VEL, color_back_btn);
							grid_MotorVel._set_button_color_back(nrow, (int)teGRID_MT_VEL_ITEM.ACC, color_back_btn);
							grid_MotorVel._set_button_color_back(nrow, (int)teGRID_MT_VEL_ITEM.DEC, color_back_btn);

							grid_MotorVel._set_button_color_fore(nrow, (int)teGRID_MT_VEL_ITEM.VEL, color_fore_btn);
							grid_MotorVel._set_button_color_fore(nrow, (int)teGRID_MT_VEL_ITEM.ACC, color_fore_btn);
							grid_MotorVel._set_button_color_fore(nrow, (int)teGRID_MT_VEL_ITEM.DEC, color_fore_btn);
						}

						grid_MotorVel._set_cell_text(nrow,	 (int)teGRID_MT_VEL_ITEM.MOTOR_NAME,	strmotor_name);
						grid_MotorVel._set_cell_text(nrow,	 (int)teGRID_MT_VEL_ITEM.AXIS_NAME,		m_dtmotor[strmotor_name].str_axis);
						grid_MotorVel._set_cell_text(nrow,	 (int)teGRID_MT_VEL_ITEM.VEL_NAME,		strvel_name);
						grid_MotorVel._set_button_text(nrow, (int)teGRID_MT_VEL_ITEM.VEL,			m_dtmotor[strmotor_name].dtvel[strvel_name].dvel.ToString());
						grid_MotorVel._set_button_text(nrow, (int)teGRID_MT_VEL_ITEM.ACC,			m_dtmotor[strmotor_name].dtvel[strvel_name].dacc.ToString());
						grid_MotorVel._set_button_text(nrow, (int)teGRID_MT_VEL_ITEM.DEC,			m_dtmotor[strmotor_name].dtvel[strvel_name].ddec.ToString());

						nrow++;
						naxis_row_span++;
					}

					bback_color	= !bback_color;

					foreach (int ncol in nmerge_col)
					{
						grid_MotorVel._span(nrow-naxis_row_span, ncol, naxis_row_span, 1);
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("({0}, {1}) Fail - Motor Name[{2}], Vel Name[{3}] ", nIndex, bGridClear, strmotor_name_1, strvel_name));
			}
		}

		private void	UpdateMotorDataFromGrid()
		{
			try
			{
				string	strpos_name		= string.Empty;
				string	strmotor_name	= string.Empty;

				for (int nrow = 1; nrow < grid_Motor._Count_Row; nrow++)
				{
					strmotor_name	= grid_Motor[nrow, (int)teGRID_MT_ITEM.MOTOR_NAME].Value.ToString();
					strpos_name		= grid_Motor[nrow, (int)teGRID_MT_ITEM.POS_NAME].Value.ToString();
					
					m_dtmotor[strmotor_name].dtpos[strpos_name]	= double.Parse(grid_Motor[nrow, (int)teGRID_MT_ITEM.POS].Value.ToString());

					if (m_dtmotor[strmotor_name].dtvel.ContainsKey(strpos_name) == true)
					{
						xRcpDef.tsVEL	ts	= m_dtmotor[strmotor_name].dtvel[strpos_name];

						ts.dvel		=	double.Parse(grid_Motor[nrow, (int)teGRID_MT_ITEM.VEL].Value.ToString());
						ts.dacc		=	double.Parse(grid_Motor[nrow, (int)teGRID_MT_ITEM.ACC].Value.ToString());
						ts.ddec		=	double.Parse(grid_Motor[nrow, (int)teGRID_MT_ITEM.DEC].Value.ToString());

						m_dtmotor[strmotor_name].dtvel[strpos_name]	= ts;
					}
				}

				m_bbody_change = true;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	UpdateMotorVelDataFromGrid()
		{
			try
			{
				if (m_vel_set_type == xRcpDef.teVEL_SET_TYPE.SEPARATE)			return;

				string	strvel_name		= string.Empty;
				string	strmotor_name	= string.Empty;

				for (int nrow = 1; nrow < grid_MotorVel._Count_Row; nrow++)
				{
					strmotor_name	= grid_MotorVel[nrow, (int)teGRID_MT_VEL_ITEM.MOTOR_NAME].Value.ToString();
					strvel_name		= grid_MotorVel[nrow, (int)teGRID_MT_VEL_ITEM.VEL_NAME].Value.ToString();

					xRcpDef.tsVEL	ts	= m_dtmotor[strmotor_name].dtvel[strvel_name];

					ts.dvel		=	double.Parse(grid_MotorVel[nrow, (int)teGRID_MT_VEL_ITEM.VEL].Value.ToString());
					ts.dacc		=	double.Parse(grid_MotorVel[nrow, (int)teGRID_MT_VEL_ITEM.ACC].Value.ToString());
					ts.ddec		=	double.Parse(grid_MotorVel[nrow, (int)teGRID_MT_VEL_ITEM.DEC].Value.ToString());

					m_dtmotor[strmotor_name].dtvel[strvel_name]	= ts;
				}

				m_bbody_change = true;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private	void	InitMotorControl()
		{
			try
			{
				m_dtmotor_controls.Clear();

				Motor_Control.DirectionImageValue	dir_img;
				Motor_Control.HomeDirectionValue	home_dir;

				Panel[]	pn			= new Panel[4] { pnMotorControl1, pnMotorControl2, pnMotorControl3, pnMotorControl4 };

				int	naxis_no	= 0;
				int npn_no		= 0;

				for (int i = 0; i < m_dtmotor_group.Count; i++)
				{
					npn_no	= 0;
					foreach (string strmotor_name in m_dtmotor_group[i].ltmotor_name)
					{
						if (m_dtmotor_controls.ContainsKey(strmotor_name))
						{
							// 축이 2개라서 중복되어도 넘어갈 수 있게.
							continue;
						}
						Motor_Control	mc	= new Motor_Control(strmotor_name, m_dtmotor[strmotor_name].strmotor_no);
						bool	bservo_type	= m_dtmotor[strmotor_name].motor_type == xRcpDef.teMOTOR_TYPE.SERVO;

						string	strtype	= m_dtmotor[strmotor_name].motor_type == xRcpDef.teMOTOR_TYPE.SERVO ? "SV" : "ST";

						naxis_no	= m_dtmotor_list.FirstOrDefault(kvp => kvp.Value == strmotor_name).Key;

						mc._Title			= string.Format("[{0}-{1}{2:00}] {3}", naxis_no, strtype, m_dtmotor[strmotor_name].strmotor_no, strmotor_name);
						mc._Unit_Vel		= (Motor_Control.teUNIT_VEL)m_dtmotor[strmotor_name].nunit;
						mc._Unit_DecelAcel	= Motor_Control.teUNIT_DECEL_ACEL.mm_per_sec_2;
						mc._ServoType		= m_dtmotor[strmotor_name].motor_type == xRcpDef.teMOTOR_TYPE.SERVO;
						mc._ControlType		= m_strcontrol_type == "0" ? Motor_Control.teCONTROL_TYPE.Ajin : Motor_Control.teCONTROL_TYPE.WMX;						
						mc.eventSetIndex	+= SetIndex_Click;
						mc.Dock				= DockStyle.Fill;
						mc.Visible			= false;

						if (Enum.TryParse(m_dtmotor[strmotor_name].strdir_img, out dir_img) == false)
						{
							throw new Exception(string.Format("Direction Image 값이 잘못 입력 되었습니다. Axis{0:000}={1}", naxis_no, m_dtmotor[strmotor_name].strdir_img));
						}
						if (Enum.TryParse(m_dtmotor[strmotor_name].strhome_dir, out home_dir) == false)
						{
							throw new Exception(string.Format("Home Direction 값이 잘못 입력 되었습니다. Axis{0:000}={1}", naxis_no, m_dtmotor[strmotor_name].strhome_dir));
						}

						mc._Image_DirectionImage	= dir_img;
						mc._Image_HomeDirection	= home_dir;
						mc._Image_DirectionReverse	= m_dtmotor[strmotor_name].bdir_reverse;

						mc._IO_Link_Current_Position = m_dtmotor[strmotor_name].strio_current_position;
						mc._IO_Link_Current_Position_Unknown_Text = m_dtmotor[strmotor_name].strio_current_position_unknown_text;
						mc.Set_Start(this, m_io, m_log);

						m_dtmotor_controls.Add(strmotor_name, mc);
						pn[npn_no++].Controls.Add(mc);
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private	void	InitMotorGrid(xRcpDef.teVEL_SET_TYPE Type)
		{
			try
			{
				if (Type == xRcpDef.teVEL_SET_TYPE.SEPARATE)
				{
					//tlpn_Grid.ColumnCount	= 1;
					grid_Motor._col_width((int)teGRID_MT_ITEM.GROUP_NAME1, 170);
					grid_Motor._col_width((int)teGRID_MT_ITEM.GROUP_NAME2, 170);
				}
				else
				{
					grid_Motor._col_width((int)teGRID_MT_ITEM.VEL, 0);
					grid_Motor._col_width((int)teGRID_MT_ITEM.ACC, 0);
					grid_Motor._col_width((int)teGRID_MT_ITEM.DEC, 0);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	MotorContorVisible(List<string> ltMotorName)
		{
			try
			{
				foreach (string strmotor_name in ltMotorName)
				{
					m_dtmotor_controls[strmotor_name].Visible	= true;
					m_dtmotor_controls[strmotor_name].BringToFront();
				}

				foreach (var control in m_dtmotor_controls)
				{
					if (ltMotorName.Contains(control.Key) == true)			continue;

					control.Value.Visible	= false;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private	void	MotorContorEnable(bool bEnable)
		{
			try
			{
				foreach (var control in m_dtmotor_controls)
				{
					if (control.Value._Enabled_Control != bEnable)
					{
						control.Value._Enabled_Control = bEnable;
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("({0}) Fail", bEnable));
			}
		}

		private	void	MotorContorIndexReset()
		{
			try
			{
				foreach (var control in m_dtmotor_controls)
				{
					control.Value._PosName	= string.Empty;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}



		private void	cbGroupSel_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				int	nsel_group	= cbGroupSel.SelectedIndex;

				UpdateMotorGrid(nsel_group);
				UpdateMotorVelGrid(nsel_group);
				MotorContorIndexReset();
				MotorContorVisible(m_dtmotor_group[nsel_group].ltmotor_name);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	btn_SaveSelection_Click(object sender, EventArgs e)
		{
			try
			{
				m_popup_save_sel.ShowDialog();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	btn_Ratio_Set_Sel_Click(object sender, EventArgs e)
		{
			try
			{
				double dratio;
				string strtmp	= cb_Vel_Ratio.Text.Replace(" %", "").Trim();

				if (double.TryParse(strtmp, out dratio) == false)			return;
				if (grid_MotorVel._Count_Row < 2)				return;
				if (grid_MotorVel.Selection.Count < 1)			return;

				SourceGrid2.Position	pos_start;
				SourceGrid2.Position	pos_end;

				grid_MotorVel._get_selection_range(out pos_start, out pos_end);

				string	strmotor_name;
				string	strvel_name;

				dratio	= dratio / 100;

				for (int nrow = pos_start.Row; nrow <= pos_end.Row; nrow++)
				{
					if (nrow < 1)													continue;
					if (grid_MotorVel.Selection.ContainsRow(nrow) == false)			continue;

					strmotor_name	= grid_MotorVel[nrow, (int)teGRID_MT_VEL_ITEM.MOTOR_NAME].Value.ToString();
					strvel_name		= grid_MotorVel[nrow, (int)teGRID_MT_VEL_ITEM.VEL_NAME].Value.ToString();

					xRcpDef.tsVEL	ts	= m_dtmotor[strmotor_name].dtvel[strvel_name];

					ts.dvel		=	m_dtmax_vel[strmotor_name].dmax_vel * dratio;
					ts.dacc		=	m_dtmax_vel[strmotor_name].dmax_acc * dratio;
					ts.ddec		=	m_dtmax_vel[strmotor_name].dmax_dec * dratio;

					m_dtmotor[strmotor_name].dtvel[strvel_name]	= ts;
				}
				
				UpdateMotorVelGrid(cbGroupSel.SelectedIndex, false);

				m_bbody_change = true;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI.Screen.RecipeMotor.CAN]btn_Ratio_Set_Sel_Click() Fail");
			}
		}

		private void	btn_Ratio_Set_All_Click(object sender, EventArgs e)
		{
			try
			{
				double dratio	= 0;
				string strtmp	= cb_Vel_Ratio.Text.Replace(" %", "").Trim();

				if (double.TryParse(strtmp, out dratio) == false)			return;

				string	strmotor_name;
				string	strvel_name;

				dratio	= dratio / 100;

				foreach (var motor in m_dtmotor)
				{
					strmotor_name	= motor.Key;
					foreach (var vel in motor.Value.dtvel)
					{
						strvel_name		= vel.Key;

						xRcpDef.tsVEL	ts	= m_dtmotor[strmotor_name].dtvel[strvel_name];

						ts.dvel		=	m_dtmax_vel[strmotor_name].dmax_vel * dratio;
						ts.dacc		=	m_dtmax_vel[strmotor_name].dmax_acc * dratio;
						ts.ddec		=	m_dtmax_vel[strmotor_name].dmax_dec * dratio;

						m_dtmotor[strmotor_name].dtvel[strvel_name]	= ts;
					}
				}
				
				UpdateMotorVelGrid(cbGroupSel.SelectedIndex, false);

				m_bbody_change = true;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI.Screen.RecipeMotor.CAN]btn_Ratio_Set_All_Click() Fail");
			}
		}

		private void	cb_Vel_Ratio_TextUpdate(object sender, EventArgs e)
		{
			try
			{
				string input = cb_Vel_Ratio.Text.Replace(" %", "").Trim();
    
				if (int.TryParse(input, out int number)) // 숫자인지 확인
				{
					if (number > 100)		number = 100;

					cb_Vel_Ratio.Text = $"{number} %";
					cb_Vel_Ratio.SelectionStart	= input.Length;
				}
				else
				{
					cb_Vel_Ratio.Text = ""; // 숫자가 아니면 초기화
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI.Screen.RecipeMotor.CAN]cb_Vel_Ratio_TextChanged() Fail");
			}
		}



		private void	grid_Motor__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				EF.Controls.Grid	grid	= (EF.Controls.Grid)sender;
				
				if		(m_clicked == MouseButtons.Left)
				{
					if (ModifierKeys == Keys.Control)
					{
						MotorContorIndexReset();
						return;
					}
				
					if (e.Position.Row < 1)		return;

					grid.Selection.Clear();
					grid.Selection.Add(e.Position);
					grid_MotorVel.Selection.Clear();
					if (grid_MotorVel.FocusCell != null)			grid_MotorVel.FocusCell.LeaveFocus();
				
					int		nsel_group	= cbGroupSel.SelectedIndex;
					string	strpos_name	= grid[e.Position.Row, (int)teGRID_MT_ITEM.POS_NAME].Value.ToString();

					foreach (string strmotor_name in m_dtmotor_group[nsel_group].ltmotor_name)
					{
						if (m_bchange_possible == false  ||
							m_dtmotor_group[nsel_group].dtuse_motor_name[strpos_name].Contains(strmotor_name) == false)
						{
							m_dtmotor_controls[strmotor_name]._PosName		= string.Empty;
							continue;
						}

						m_dtmotor_controls[strmotor_name]._PosName			= strpos_name;
						m_dtmotor_controls[strmotor_name]._Index_Position	= m_dtmotor[strmotor_name].dtpos[strpos_name].ToString();

						if		(m_dtmotor[strmotor_name].dtvel.ContainsKey(strpos_name) == true)
						{
							m_dtmotor_controls[strmotor_name]._Index_Vel	= m_dtmotor[strmotor_name].dtvel[strpos_name].dvel.ToString();
							m_dtmotor_controls[strmotor_name]._Index_Accel	= m_dtmotor[strmotor_name].dtvel[strpos_name].dacc.ToString();
							m_dtmotor_controls[strmotor_name]._Index_Decel	= m_dtmotor[strmotor_name].dtvel[strpos_name].ddec.ToString();
						}
						else
						{
							if (string.IsNullOrWhiteSpace(m_dtmotor_controls[strmotor_name]._VelName) == true)
							{
								var	vel	= m_dtmotor[strmotor_name].dtvel.First();

								m_dtmotor_controls[strmotor_name]._VelName		= vel.Key;
								m_dtmotor_controls[strmotor_name]._Index_Vel	= vel.Value.dvel.ToString();
								m_dtmotor_controls[strmotor_name]._Index_Accel	= vel.Value.dacc.ToString();
								m_dtmotor_controls[strmotor_name]._Index_Decel	= vel.Value.ddec.ToString();
							}
						}
					}
				}
				else if (m_clicked == MouseButtons.Right)
				{
					grid_Motor__grid_event_double_click(sender, e);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	grid_Motor__grid_event_mouse_down(object sender, SourceGrid2.PositionMouseEventArgs e)
		{
			try
			{
				m_clicked	= MouseButtons;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI.Screen.RecipeMotor.CAN]grid_Motor__grid_event_click() Fail");
			}
		}

		private void	grid_Motor__grid_event_double_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (m_bchange_possible == false)							return;
				if (e.Position.Row < 1)										return;
				if (e.Position.Column < (int)teGRID_MT_ITEM.POS)			return;

				EF.Controls.Grid	grid	= (EF.Controls.Grid)sender;
				
				int				nsel_group	= cbGroupSel.SelectedIndex;
				iIO.tsIO_INFO	io_info		= new iIO.tsIO_INFO();

				int		ncol			= e.Position.Column;
				int		ndecimal		= 0;
				string	strpos_name		= grid[e.Position.Row, (int)teGRID_MT_ITEM.POS_NAME].Value.ToString();
				string	strmotor_name	= grid[e.Position.Row, (int)teGRID_MT_ITEM.MOTOR_NAME].Value.ToString();
				string	strmin			= "0";
				string	strmax			= "0";
				string	strunit			= "mm/s";
				string	strvalue		= "0";
				string	strio			= "";

				xPart_Analog analog	= new xPart_Analog();

				grid.Selection.Clear();
				grid.Selection.Add(e.Position);
				grid_MotorVel.Selection.Clear();
				if (grid_MotorVel.FocusCell != null)			grid_MotorVel.FocusCell.LeaveFocus();
				
				if (m_dtmotor[strmotor_name].motor_type == xRcpDef.teMOTOR_TYPE.SERVO  ||
					m_strcontrol_type == "1")
				{
					switch ((teGRID_MT_ITEM)ncol)
					{
						case teGRID_MT_ITEM.POS :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Position_", m_dtmotor[strmotor_name].strmotor_no));
							break;
						case teGRID_MT_ITEM.VEL :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Vel_",		 m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_vel.ToString();
							break;
						case teGRID_MT_ITEM.ACC :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Acc_",		 m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_acc.ToString();
							break;
						case teGRID_MT_ITEM.DEC :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Dec_",		 m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_dec.ToString();
							break;
						default	: return;
					}
				}
				else
				{
					switch ((teGRID_MT_ITEM)ncol)
					{
						case teGRID_MT_ITEM.POS :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Position_", m_dtmotor[strmotor_name].strmotor_no));
							break;
						case teGRID_MT_ITEM.VEL :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Vel_",		 m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_vel.ToString();
							break;
						case teGRID_MT_ITEM.ACC :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Acc_",		 m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_acc.ToString();
							break;
						case teGRID_MT_ITEM.DEC :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Dec_",		 m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_dec.ToString();
							break;
						default	: return;
					}
				}

				m_io._Get_Info(strio, out io_info);

				strmin		= io_info.dmin.ToString();
				ndecimal	= io_info.ndecimal;
				strunit		= io_info.strunit;
				if ((teGRID_MT_ITEM)ncol == teGRID_MT_ITEM.POS)			strmax	= io_info.dmax.ToString();
				
				if (analog._Show("Edit", grid[e.Position.Row, e.Position.Column].Value.ToString(), strmin, strmax, ndecimal, strunit, out strvalue) == xPart_Analog.teRESULT.OK)
				{
					grid[e.Position.Row, e.Position.Column].Value	= strvalue;
			
					switch ((teGRID_MT_ITEM)ncol)
					{
						case teGRID_MT_ITEM.POS : m_dtmotor[strmotor_name].dtpos[strpos_name]	= double.Parse(strvalue);	break;
					}

					if (m_dtmotor[strmotor_name].dtvel.ContainsKey(strpos_name) == true)
					{
						xRcpDef.tsVEL ts	= m_dtmotor[strmotor_name].dtvel[strpos_name];

						switch ((teGRID_MT_ITEM)ncol)
						{
							case teGRID_MT_ITEM.VEL : ts.dvel	= double.Parse(strvalue);	break;
							case teGRID_MT_ITEM.ACC : ts.dacc	= double.Parse(strvalue);	break;
							case teGRID_MT_ITEM.DEC : ts.ddec	= double.Parse(strvalue);	break;
						}
			
						m_dtmotor[strmotor_name].dtvel[strpos_name]	= ts;
					}

					m_bbody_change = true;
				}

				foreach (string strmotor_name1 in m_dtmotor_group[nsel_group].ltmotor_name)
				{
					if (m_dtmotor_group[nsel_group].dtuse_motor_name[strpos_name].Contains(strmotor_name1) == false)
					{
						m_dtmotor_controls[strmotor_name1]._PosName		= string.Empty;
						continue;
					}

					m_dtmotor_controls[strmotor_name1]._PosName			= strpos_name;
					m_dtmotor_controls[strmotor_name1]._Index_Position	= m_dtmotor[strmotor_name1].dtpos[strpos_name].ToString();

					if		(m_dtmotor[strmotor_name1].dtvel.ContainsKey(strpos_name) == true)
					{
						m_dtmotor_controls[strmotor_name1]._Index_Vel	= m_dtmotor[strmotor_name1].dtvel[strpos_name].dvel.ToString();
						m_dtmotor_controls[strmotor_name1]._Index_Accel	= m_dtmotor[strmotor_name1].dtvel[strpos_name].dacc.ToString();
						m_dtmotor_controls[strmotor_name1]._Index_Decel	= m_dtmotor[strmotor_name1].dtvel[strpos_name].ddec.ToString();
					}
					else
					{
						m_dtmotor_controls[strmotor_name1]._Index_Vel	= "0";
						m_dtmotor_controls[strmotor_name1]._Index_Accel	= "1";
						m_dtmotor_controls[strmotor_name1]._Index_Decel	= "1";
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	grid_Motor__grid_event_mouse_move(object sender, SourceGrid2.PositionMouseEventArgs e)
		{
			try
			{
				if (e.MouseEventArgs.Button == MouseButtons.Left)
				{
					grid_MotorVel.Selection.Clear();
					if (grid_MotorVel.FocusCell != null)			grid_MotorVel.FocusCell.LeaveFocus();

					MotorContorIndexReset();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	grid_Motor__grid_event_key_up(object sender, SourceGrid2.PositionKeyEventArgs e)
		{
			try
			{
				EF.Controls.Grid	grid	= (EF.Controls.Grid)sender;

				if		(e.KeyEventArgs.Control == true  &&  e.KeyEventArgs.KeyCode == Keys.V)
				{
					if (m_bchange_possible == false)			return;

					SourceGrid2.Position	pos_start;
					SourceGrid2.Position	pos_end;

					if (grid._Count_Row < 2)				return;
					if (grid.Selection.Count == 0)			return;

					grid._get_selection_range(out pos_start, out pos_end);

					if (pos_start.Column < (int)teGRID_MT_ITEM.POS)			return;

					GridPaste(grid);
					UpdateMotorDataFromGrid();
				}
				else if (e.KeyEventArgs.KeyCode == Keys.Escape)
				{
					grid.Selection.Clear();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}



		private void	grid_MotorVel__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				EF.Controls.Grid	grid	= (EF.Controls.Grid)sender;

				if		(m_clicked == MouseButtons.Left)
				{
					if (ModifierKeys == Keys.Control)
					{
						return;
					}

					if (e.Position.Row < 1)			return;

					grid.Selection.Clear();
					grid.Selection.Add(e.Position);
					grid_Motor.Selection.Clear();
					if (grid_Motor.FocusCell != null)			grid_Motor.FocusCell.LeaveFocus();
					MotorContorIndexReset();

					if (m_bchange_possible == false)			return;

					string	strmotor_name	= grid[e.Position.Row, (int)teGRID_MT_VEL_ITEM.MOTOR_NAME].Value.ToString();
					string	strvel_name		= grid[e.Position.Row, (int)teGRID_MT_VEL_ITEM.VEL_NAME].Value.ToString();

					m_dtmotor_controls[strmotor_name]._VelName		= strvel_name;
					m_dtmotor_controls[strmotor_name]._Index_Vel	= m_dtmotor[strmotor_name].dtvel[strvel_name].dvel.ToString();
					m_dtmotor_controls[strmotor_name]._Index_Accel	= m_dtmotor[strmotor_name].dtvel[strvel_name].dacc.ToString();
					m_dtmotor_controls[strmotor_name]._Index_Decel	= m_dtmotor[strmotor_name].dtvel[strvel_name].ddec.ToString();
				}
				else if (m_clicked == MouseButtons.Right)
				{
					grid_MotorVel__grid_event_double_click(sender, e);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	grid_MotorVel__grid_event_mouse_down(object sender, SourceGrid2.PositionMouseEventArgs e)
		{
			try
			{
				m_clicked	= MouseButtons;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI.Screen.RecipeMotor.CAN]grid_Motor__grid_event_click() Fail");
			}
		}

		private void	grid_MotorVel__grid_event_double_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (m_bchange_possible == false)								return;
				if (e.Position.Row < 1)											return;
				if (e.Position.Column < (int)teGRID_MT_VEL_ITEM.VEL)			return;

				EF.Controls.Grid	grid	= (EF.Controls.Grid)sender;
				
				int				nsel_group	= cbGroupSel.SelectedIndex;
				iIO.tsIO_INFO	io_info		= new iIO.tsIO_INFO();

				int		ncol			= e.Position.Column;
				int		ndecimal		= 0;
				string	strmotor_name	= grid[e.Position.Row, (int)teGRID_MT_VEL_ITEM.MOTOR_NAME].Value.ToString();
				string	strvel_name		= grid[e.Position.Row, (int)teGRID_MT_VEL_ITEM.VEL_NAME].Value.ToString();
				string	strmin			= "0";
				string	strmax			= "0";
				string	strunit			= "mm/s";
				string	strvalue		= "0";
				string	strio			= "";


				xPart_Analog analog	= new xPart_Analog();

				grid.Selection.Clear();
				grid.Selection.Add(e.Position);
				grid_Motor.Selection.Clear();
				if (grid_Motor.FocusCell != null)			grid_Motor.FocusCell.LeaveFocus();
				MotorContorIndexReset();
				
				if (m_dtmotor[strmotor_name].motor_type == xRcpDef.teMOTOR_TYPE.SERVO)
				{
					switch ((teGRID_MT_VEL_ITEM)ncol)
					{
						case teGRID_MT_VEL_ITEM.VEL :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Vel_",	m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_vel.ToString();
							break;
						case teGRID_MT_VEL_ITEM.ACC :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Acc_",	m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_acc.ToString();
							break;
						case teGRID_MT_VEL_ITEM.DEC :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Dec_",	m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_dec.ToString();
							break;
						default	: return;
					}
				}
				else
				{
					switch ((teGRID_MT_VEL_ITEM)ncol)
					{
						case teGRID_MT_VEL_ITEM.VEL :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Vel_", m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_vel.ToString();
							break;
						case teGRID_MT_VEL_ITEM.ACC :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Acc_",	m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_acc.ToString();
							break;
						case teGRID_MT_VEL_ITEM.DEC :
							strio	= string.Format("{0}+{1}", "SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Dec_",	m_dtmotor[strmotor_name].strmotor_no));
							strmax	= m_dtmax_vel[strmotor_name].dmax_dec.ToString();
							break;
						default	: return;
					}
				}

				m_io._Get_Info(strio, out io_info);

				strmin		= io_info.dmin.ToString();
				ndecimal	= io_info.ndecimal;
				strunit		= io_info.strunit;
				
				if (analog._Show("Edit", grid[e.Position.Row, e.Position.Column].Value.ToString(), strmin, strmax, ndecimal, strunit, out strvalue) == xPart_Analog.teRESULT.CANCEL)			return;
			
				grid[e.Position.Row, e.Position.Column].Value	= strvalue;
			
				switch ((teGRID_MT_VEL_ITEM)ncol)
				{
					case teGRID_MT_VEL_ITEM.VEL :
						{
							xRcpDef.tsVEL ts	= m_dtmotor[strmotor_name].dtvel[strvel_name];
							ts.dvel	= double.Parse(strvalue);
							m_dtmotor[strmotor_name].dtvel[strvel_name]	= ts;
						}
						break;
					case teGRID_MT_VEL_ITEM.ACC :
						{
							foreach (var vel in m_dtmotor[strmotor_name].dtvel)
							{
								xRcpDef.tsVEL ts	= m_dtmotor[strmotor_name].dtvel[vel.Key];
								ts.dacc	= double.Parse(strvalue);
								m_dtmotor[strmotor_name].dtvel[vel.Key]	= ts;
							}
						}
						break;
					case teGRID_MT_VEL_ITEM.DEC :
						{
							foreach (var vel in m_dtmotor[strmotor_name].dtvel)
							{
								xRcpDef.tsVEL ts	= m_dtmotor[strmotor_name].dtvel[vel.Key];
								ts.ddec	= double.Parse(strvalue);
								m_dtmotor[strmotor_name].dtvel[vel.Key]	= ts;
							}
						}
						break;
					default	: return;
				}
			
				m_bbody_change = true;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	grid_MotorVel__grid_event_mouse_move(object sender, SourceGrid2.PositionMouseEventArgs e)
		{
			try
			{
				if (e.MouseEventArgs.Button == MouseButtons.Left)
				{
					grid_Motor.Selection.Clear();
					if (grid_Motor.FocusCell != null)			grid_Motor.FocusCell.LeaveFocus();
					MotorContorIndexReset();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	grid_MotorVel__grid_event_key_up(object sender, SourceGrid2.PositionKeyEventArgs e)
		{
			try
			{
				EF.Controls.Grid	grid	= (EF.Controls.Grid)sender;

				if		(e.KeyEventArgs.Control == true  &&  e.KeyEventArgs.KeyCode == Keys.V)
				{
					if (m_bchange_possible == false)			return;

					SourceGrid2.Position	pos_start;
					SourceGrid2.Position	pos_end;

					if (grid._Count_Row < 2)				return;
					if (grid.Selection.Count == 0)			return;

					grid._get_selection_range(out pos_start, out pos_end);

					if (pos_start.Column < (int)teGRID_MT_VEL_ITEM.VEL)			return;

					GridPaste(grid);
					UpdateMotorVelDataFromGrid();
				}
				else if (e.KeyEventArgs.KeyCode == Keys.Escape)
				{
					grid.Selection.Clear();
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}



		private void	popup_save_sel_event_save_buttun_click(List<string> ltSelFile)
		{
			try
			{
				Recipe_Motor_Modify_From_Grid(ltSelFile);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	SetIndex_Click(string strMotorName, string strPosName, double dPos)
		{
			try
			{
				int			nsel_group	= cbGroupSel.SelectedIndex;

				m_dtmotor[strMotorName].dtpos[strPosName]	= dPos;

				UpdateMotorGrid(nsel_group, false);

				m_bbody_change = true;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("({0}, {1}, {2}) Fail", strMotorName, strPosName, dPos));
			}
		}

		private	void	GridPaste(EF.Controls.Grid grid)
		{
			try
			{
				SourceGrid2.Position	pos_start;
				SourceGrid2.Position	pos_end;

				if (grid._Count_Row < 2)				return;
				if (grid.Selection.Count == 0)			return;

				grid._get_selection_range(out pos_start, out pos_end);
				
				string[]	str_row_splitter	= { "\r\n", "\r", "\n" };
				char[]		ch_col_splitter		= { '\t' };

				//클립 보드에 있는 데이터 가져오기
				IDataObject	obj_clipboard	= Clipboard.GetDataObject();
				string		str_clipboard	= (string)obj_clipboard.GetData(DataFormats.Text);

				//데이터를 라인으로 분리
				string[]	str_line_values	= str_clipboard.Split(str_row_splitter, StringSplitOptions.None);
				string[]	str_values;

				int	nstart_row		= pos_start.Row;
				int	nstart_col		= pos_start.Column;
				int	ncnt_row		= grid._Count_Row;
				int	nrow			= 0;
				int	ncol			= 0;
				int nsel_cnt_row	= pos_end.Row - pos_start.Row + 1;
				int	nsel_cnt_col	= pos_end.Column - pos_start.Column +1;
				int	nmax_row		= 0;
				int	nmax_col		= 0;

				// 클립 행 갯수와 셀 선택된 행 갯수에 따라서 붙여넣기가 달라지도록 하기 위함
				if (str_line_values.Length < nsel_cnt_row)			nmax_row	= nsel_cnt_row;
				else												nmax_row	= str_line_values.Length;

				// 셀에 데이터 적용
				for (int i = 0; i < nmax_row; i++)
				{
					if (grid._Count_Row <= nstart_row+i)			continue;
					if (nstart_row+i == 0)							continue;

					// 클립 행 갯수와 셀 선택된 행 갯수에 따라서 붙여넣기가 달라지도록 하기 위함
					nrow	= i % str_line_values.Length;

					// 라인 값을 셀 값으로 분리
					str_values	= str_line_values[nrow].Split(ch_col_splitter);
					
					// 클립 열 갯수와 셀 선택된 열 갯수에 따라서 붙여넣기가 달라지도록 하기 위함
					if (str_values.Length < nsel_cnt_col)			nmax_col	= nsel_cnt_col;
					else											nmax_col	= str_values.Length;

					// cycle through cell values
					for (int j = 0; j < nmax_col; j++)
					{
						// 클립 열 갯수와 셀 선택된 열 갯수에 따라서 붙여넣기가 달라지도록 하기 위함
						ncol	= j % str_values.Length;

						if (grid[nstart_row+i, nstart_col+j].Select == true)
						{
							grid[nstart_row+i, nstart_col+j].Value	= str_values[ncol];
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		#endregion
	}
}
