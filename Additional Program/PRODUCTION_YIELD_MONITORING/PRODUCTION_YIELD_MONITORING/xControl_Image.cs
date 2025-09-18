using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.IO;



namespace PRODUCTION_YIELD_MONITORING
{
	public partial class xControl_Image : UserControl
	{
		private Color m_color_back			= Color.FromArgb(50, 50, 50);
		private Color m_label_color_fore	= Color.White;
		private Font m_label_font			= new Font("맑은 고딕", 10, FontStyle.Regular);
		private Point m_ptpic_center		= new Point(0, 0);
		private Point m_ptmouse_click		= new Point(0, 0);
		private Rectangle m_rectpic			= new Rectangle(0, 0, 0, 0);
		
		private double m_dratio				= 1.0f;
		private int m_nlabel_height = 20, m_ncontrol_height_interval = 2;
		private bool m_blabel_show			= true;
		private string m_strimage_file		= "";


        
		
		public Color	_BackColor
        {
            get
            {
                return m_color_back;
            }
            set
            {
                m_color_back	= value;

				this.BackColor	= value;
				lb.BackColor	= value;
            }
        }

		public Color	_Label_ForeColor
		{
			get
            {
                return m_label_color_fore;
            }
            set
            {
                m_label_color_fore	= value;

				lb.ForeColor		= value;
            }
		}

		public bool		_Label_Show
		{
			get
            {
                return m_blabel_show;
            }
            set
            {
                m_blabel_show	= value;
				lb.Visible	= value;

				Control_Alignment();
            }
		}

		public Font		_Label_Font
		{
			get
            {
                return m_label_font;
            }
            set
            {
                m_label_font	= value;
				lb.Font			= value;
            }
		}

		public int		_Height_Control_Interval
		{
			get
            {
                return m_ncontrol_height_interval;
            }
            set
            {
                m_ncontrol_height_interval	= value;

				Control_Alignment();
            }
		}

		public int		_Label_Height
		{
			get
            {
                return m_nlabel_height;
            }
            set
            {
                m_nlabel_height	= value;

				Control_Alignment();
            }
		}

		public Image	_Image
		{
			get
            {
                return pic.BackgroundImage;
            }
            set
            {
                if (pic.BackgroundImage != null)
				{
					pic.BackgroundImage.Dispose();
					pic.BackgroundImage = null;
				}

				pic.BackgroundImage = value;

				m_dratio		= 1;
				m_ptpic_center	= new Point(pic.Width / 2, pic.Height / 2);
				m_rectpic		= new Rectangle(0, 0, pic.Width, pic.Height);
				m_ptmouse_click	= m_ptpic_center;
            }
		}

		public string	_Image_File
		{
			get
            {
                return m_strimage_file;
            }
            set
            {
				if		(File.Exists(value) == true)
				{
					 m_strimage_file = value;

					if (pic.BackgroundImage != null)
					{
						pic.BackgroundImage.Dispose();
						pic.BackgroundImage = null;
					}

					pic.BackgroundImage = Image.FromFile(value);

					m_dratio		= 1;
					m_ptpic_center	= new Point(pic.Width / 2, pic.Height / 2);
					m_rectpic		= new Rectangle(0, 0, pic.Width, pic.Height);
					m_ptmouse_click	= m_ptpic_center;
				}
				else if (string.IsNullOrWhiteSpace(value) != true)
				{
					MessageBox.Show(this, string.Format("Control Name : {0}\n_Image_File : {1}\nFile not exist", this.Name, value), MessageBoxIcon.Error.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
            }
		}

		public string	_Label_Title
		{
			get
            {
                return lb.Text;
            }
            set
            {
				lb.Text	= value;
            }
		}

		private void	Control_Alignment()
		{
			try
			{

				if		(m_blabel_show != true)
				{
					pic.Location	= new Point(0, 0);
					pic.Size		= new Size(this.Width, this.Height);
				}
				else
				{
					lb.Location		= new Point(0, 0);
					lb.Size			= new Size(this.Width, m_nlabel_height);

					pic.Location	= new Point(0, lb.Location.Y + lb.Height + m_ncontrol_height_interval);
					pic.Size		= new Size(this.Width, this.Height - lb.Location.Y - lb.Height - m_ncontrol_height_interval);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("xControl_Image.Control_Alignment() Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace);
			}
		}

		public void		_Image_Delete()
		{
            try
			{
				if (pic.BackgroundImage != null)
				{
					pic.BackgroundImage.Dispose();
					pic.BackgroundImage = null;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("xControl_Image._Image_Delete() Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace);
			}
		}



		public			xControl_Image()
		{
			InitializeComponent();

			Control_Alignment();

			pic.MouseWheel	+= new MouseEventHandler(pic_MouseWheel);
		}



		private void	xControl_Image_SizeChanged(object sender, EventArgs e)
		{
			try
			{
				Control_Alignment();
			}
			catch (Exception ex)
			{
				Console.WriteLine("xControl_Image.xControl_Image_SizeChanged() Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace);
			}
		}



		private void	pic_MouseWheel(object sender, MouseEventArgs e)
		{
			try
			{
				PictureBox pic = (PictureBox)sender;
				if (pic.BackgroundImage == null)	return;

				if ((e.Delta * SystemInformation.MouseWheelScrollLines / 120) > 0)
				{
					m_dratio *= 1.1;

					if (m_dratio > 100.0) m_dratio = 100;
 
					m_rectpic.Width		= (int)Math.Round(pic.Width * m_dratio);
					m_rectpic.Height	= (int)Math.Round(pic.Height * m_dratio);
					m_rectpic.X			= -(int)Math.Round(1.1F * (m_ptpic_center.X - m_rectpic.X) - m_ptpic_center.X);
					m_rectpic.Y			= -(int)Math.Round(1.1F * (m_ptpic_center.Y - m_rectpic.Y) - m_ptpic_center.Y);
				}
				else
				{
					m_dratio *= 0.9;

					if (m_dratio < 1) m_dratio = 1;
 
					m_rectpic.Width		= (int)Math.Round(pic.Width * m_dratio);
					m_rectpic.Height	= (int)Math.Round(pic.Height * m_dratio);
					m_rectpic.X			= -(int)Math.Round(0.9F * (m_ptpic_center.X - m_rectpic.X) - m_ptpic_center.X);
					m_rectpic.Y			= -(int)Math.Round(0.9F * (m_ptpic_center.Y - m_rectpic.Y) - m_ptpic_center.Y);
				}
 
				if (m_rectpic.X > 0)								m_rectpic.X = 0;
				if (m_rectpic.Y > 0)								m_rectpic.Y = 0;
				if (m_rectpic.X + m_rectpic.Width < pic.Width)		m_rectpic.X = pic.Width - m_rectpic.Width;
				if (m_rectpic.Y + m_rectpic.Height < pic.Height)	m_rectpic.Y = pic.Height - m_rectpic.Height;

				pic.Invalidate();
			}
			catch (Exception ex)
			{
				Console.WriteLine("xControl_Image.xControl_Image_SizeChanged() Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace);
			}
		}

		private void	pic_MouseDown(object sender, MouseEventArgs e)
		{
			try
			{
				PictureBox pic = (PictureBox)sender;
				if (pic.BackgroundImage == null)	return;

				if (e.Button == MouseButtons.Left)	m_ptmouse_click = new Point(e.X, e.Y);
			
				pic.Invalidate();
			}
			catch (Exception ex)
			{
				Console.WriteLine("xControl_Image.xControl_Image_SizeChanged() Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace);
			}
		}

		private void	pic_MouseMove(object sender, MouseEventArgs e)
		{
			try
			{
				PictureBox pic = (PictureBox)sender;
				if (pic.BackgroundImage == null)	return;

				if (e.Button == MouseButtons.Left)
				{
					m_rectpic.X = m_rectpic.X + (int)Math.Round((double)(e.X - m_ptmouse_click.X) / 20);
					if (m_rectpic.X >= 0) m_rectpic.X = 0;
					if (Math.Abs(m_rectpic.X) >= Math.Abs(m_rectpic.Width - pic.Width)) m_rectpic.X = -(m_rectpic.Width - pic.Width);
					m_rectpic.Y = m_rectpic.Y + (int)Math.Round((double)(e.Y - m_ptmouse_click.Y) / 20);
					if (m_rectpic.Y >= 0) m_rectpic.Y = 0;
					if (Math.Abs(m_rectpic.Y) >= Math.Abs(m_rectpic.Height - pic.Height)) m_rectpic.Y = -(m_rectpic.Height - pic.Height);

					pic.Invalidate();
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("xControl_Image.xControl_Image_SizeChanged() Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace);
			}
		}

		private void	pic_Paint(object sender, PaintEventArgs e)
		{
			try
			{
				PictureBox pic = (PictureBox)sender;
				if (pic.BackgroundImage != null)
				{
					e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
					e.Graphics.DrawImage(pic.BackgroundImage, m_rectpic);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("xControl_Image.xControl_Image_SizeChanged() Fail\nError Message : {0}\nStack Trace : {1}", ex.Message, ex.StackTrace);
			}
		}
	}
}
