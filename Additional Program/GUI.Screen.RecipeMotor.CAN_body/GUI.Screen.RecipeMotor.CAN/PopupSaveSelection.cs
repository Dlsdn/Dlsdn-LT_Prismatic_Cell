using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using EF.Utility;
using EF.Part;

namespace GUI.Screen.RecipeMotor.CAN
{
	public	delegate	void DELEGATE_SAVE_BUTTON_CLICK(List<string> ltSelFile);

	public partial class PopupSaveSelection : Form
	{
		private xUtility_Path	m_xpath				= new xUtility_Path();
		private string			m_strfolder_recipe	= "";
		private	List<string>	m_ltsel_file		= new List<string>();

		public	event	DELEGATE_SAVE_BUTTON_CLICK	event_save_buttun_click;

		public PopupSaveSelection(string strForderRecipe)
		{
			InitializeComponent();

			m_strfolder_recipe	= strForderRecipe;
		}

		private void PopupSaveSelection_Load(object sender, EventArgs e)
		{
			Recipe_List_Reload();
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
						grid_file._set_checkbox_checked(nrow, 1, false);
						grid_file._set_cell_text(nrow, 2, ltfile[nrow - 1]);
					}

					grid_file._grid_redraw(true);
				}
			}
			catch (Exception ex)
			{
				grid_file._grid_redraw(true);

				xUtility_Ex_Msg_Box._Error(ex, "[GUI.Screen.RecipeMotor.CAN]PopupSaveSelection.Recipe_List_Reload() Fail");

				return -1;
			}

			return 1;
		}

		private void	btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				xPart_Message_Select xpart_select = new xPart_Message_Select();
				if (xpart_select._Show("Recipe Save\nDo you want to save ?", "No,Yes") != "Yes")
				{
					btnClose.PerformClick();
					return;
				}

				m_ltsel_file.Clear();

				for (int nrow = 1; nrow < grid_file.RowsCount; nrow++)
				{
					if ((bool)grid_file[nrow,1].Value == true)
					{
						m_ltsel_file.Add(grid_file[nrow,2].Value.ToString());
					}
				}

				if (event_save_buttun_click != null)			event_save_buttun_click(m_ltsel_file);

				btnClose.PerformClick();
			}
			catch (Exception ex)
			{
				grid_file._grid_redraw(true);

				xUtility_Ex_Msg_Box._Error(ex, "[GUI.Screen.RecipeMotor.CAN]PopupSaveSelection.Recipe_List_Reload() Fail");
			}
		}

		private void grid_file__grid_event_click(object sender, SourceGrid2.PositionEventArgs e)
		{
			try
			{
				if (e.Position.Row < 1)			return;
				if (e.Position.Column == 1)		return;

				grid_file[e.Position.Row,1].Value	= !((bool)grid_file[e.Position.Row,1].Value);
			}
			catch (Exception ex)
			{
				grid_file._grid_redraw(true);

				xUtility_Ex_Msg_Box._Error(ex, "[GUI.Screen.RecipeMotor.CAN]PopupSaveSelection.Recipe_List_Reload() Fail");
			}
		}
	}
}
