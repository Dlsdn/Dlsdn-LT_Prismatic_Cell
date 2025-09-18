using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EF.Factory;
using EF.Utility;



namespace GUI
{
	public partial class Popup_Image_Large : Form
	{
		private iCommon_Log m_log			= null;
		private xUtility_Path m_xpath		= new xUtility_Path();
		private Point m_ptpic_center		= new Point(0, 0);
		private Point m_ptmouse_click		= new Point(0, 0);
		private Rectangle m_rectpic			= new Rectangle(0, 0, 0, 0);



		public			Popup_Image_Large()
		{
			InitializeComponent();
		}



		public int		_Set_Start(iFactory piFactory)
		{
			m_log		= piFactory._Get_Handle_Common_Log("gui_exception");

			try
			{

			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "Popup_Image_Large._Set_Start() Fail");
				return -1;
			}

			return -1;
		}

		public int		_Show(string strImage_Path_top,
							  string strImage_Path_Bottom,
							  string strImage_Path_Height_0,
							  string strImage_Path_Height_1, 
							  string strImage_Path_side1_0,
							  string strImage_Path_side2_0,
							  string strImage_Path_side1_1,
							  string strImage_Path_side2_1)
		{
			try
			{
				if (pic_top._Image_Exist()		== true)	pic_top._Image_Delete();
				if (pic_bottom._Image_Exist()	== true)	pic_bottom._Image_Delete();
				if (pic_height_0._Image_Exist() == true)	pic_height_0._Image_Delete();
				if (pic_height_1._Image_Exist() == true)	pic_height_1._Image_Delete();
				if (pic_side1_0._Image_Exist()	== true)	pic_side1_0._Image_Delete();
				if (pic_side1_1._Image_Exist()  == true)	pic_side1_1._Image_Delete();
				if (pic_side2_0._Image_Exist()	== true)	pic_side2_0._Image_Delete();
				if (pic_side2_1._Image_Exist()  == true)	pic_side2_1._Image_Delete();

				m_ptpic_center				= new Point(pic_top.Width / 2, pic_top.Height / 2);
				m_rectpic					= new Rectangle(0, 0, pic_top.Width, pic_top.Height);

				if (string.IsNullOrWhiteSpace(strImage_Path_top) != true		&&  m_xpath._Is_File(strImage_Path_top) > 0)		pic_top._Image_File		  = strImage_Path_top;
				if (string.IsNullOrWhiteSpace(strImage_Path_Bottom) != true		&&	m_xpath._Is_File(strImage_Path_Bottom) > 0)		pic_bottom._Image_File	  = strImage_Path_Bottom;
				if (string.IsNullOrWhiteSpace(strImage_Path_Height_0) != true	&&	m_xpath._Is_File(strImage_Path_Height_0) > 0)	pic_height_0._Image_File  = strImage_Path_Height_0;
				if (string.IsNullOrWhiteSpace(strImage_Path_Height_1) != true	&&	m_xpath._Is_File(strImage_Path_Height_1) > 0)	pic_height_1._Image_File  = strImage_Path_Height_1;
				if (string.IsNullOrWhiteSpace(strImage_Path_side1_0) != true	&&	m_xpath._Is_File(strImage_Path_side1_0) > 0)	pic_side1_0._Image_File	  = strImage_Path_side1_0;
				if (string.IsNullOrWhiteSpace(strImage_Path_side1_1) != true	&&	m_xpath._Is_File(strImage_Path_side1_1) > 0)	pic_side1_1._Image_File	  = strImage_Path_side1_1;
				if (string.IsNullOrWhiteSpace(strImage_Path_side2_0) != true	&&	m_xpath._Is_File(strImage_Path_side2_0) > 0)	pic_side2_0._Image_File	  = strImage_Path_side2_0;
				if (string.IsNullOrWhiteSpace(strImage_Path_side2_1) != true	&&	m_xpath._Is_File(strImage_Path_side2_1) > 0)	pic_side2_1._Image_File	  = strImage_Path_side2_1;

				if (this.Visible != true) this.Show();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "Popup_Image_Large._Set_Start() Fail");

				return -1;
			}

			return -1;
		}



		private void	btn_close_Click(object sender, EventArgs e)
		{
			try
			{
				this.Hide();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Console._Write(ex, "Popup_Image_Large.btn_close_Click() Fail");
			}
		}
	}
}
