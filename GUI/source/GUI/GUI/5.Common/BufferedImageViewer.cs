using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using EF.Factory;
using EF.Utility;
using EF.Controls;
using EF.GUI.Utility;

using IO_INFO;
using System.Drawing.Drawing2D;
using System.Threading;

namespace GUI
{
    public class BufferedImageViewer : PictureBox
    {
        #region Field
        private Form ParentForm;
        private BufferedGraphics bufferedGraphics;
        private string m_ImagePath;
        private bool m_Rendered;
        #endregion

        #region Constructor
        public BufferedImageViewer()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint, false);
        }
        #endregion

        #region Property
        public string ImagePath
        {
            get { return this.m_ImagePath; }
            set { this.m_ImagePath = value; }
        }
        #endregion

        #region Method
        public void SetImage()
        {
            this.SetImage(string.Copy(this.ImagePath));
        }

        public void SetImage(string imagePath)
        {
            try
            {
                if (this.BackgroundImage != null && string.Equals(imagePath, this.m_ImagePath) == true) return;
                this.DeleteImage();
                this.m_ImagePath = string.Copy(imagePath);

                if (string.IsNullOrEmpty(this.ImagePath) == true || File.Exists(this.ImagePath) == false) return;
                //this.BackgroundImage = Image.FromFile(this.ImagePath);

                Thread thread = new Thread((ThreadStart)delegate
                {
                    this.BackgroundImage = Image.FromFile(this.ImagePath);
                    //this.RefreshControl();
                    this.m_Rendered = false;
                });

                this.Tag = imagePath;

                thread.Start();
            }
            catch (Exception)
            {
            }
        }

        public void DeleteImage()
        {
            this.m_ImagePath = string.Empty;

            if (this.BackgroundImage != null)
            {
                this.BackgroundImage.Dispose();
                this.BackgroundImage = null;
                this.m_Rendered = false;
            }
            if (this.Image != null)
            {
                this.Image.Dispose();
                this.Image = null;
            }

            this.Tag = "";
            return;
        }

        public void RefreshControl()
        {
            if (this.Visible == false || this.ParentForm == null) return;
            if (bufferedGraphics == null)
                bufferedGraphics = BufferedGraphicsManager.Current.Allocate(this.CreateGraphics(), this.ClientRectangle);

            bufferedGraphics.Graphics.Clip = new Region(this.ClientRectangle);
            bufferedGraphics.Graphics.CompositingQuality = CompositingQuality.HighSpeed;
            bufferedGraphics.Graphics.InterpolationMode = InterpolationMode.Low;
            bufferedGraphics.Graphics.SmoothingMode = SmoothingMode.HighSpeed;
            bufferedGraphics.Graphics.PixelOffsetMode = PixelOffsetMode.HighSpeed;
            bufferedGraphics.Graphics.Clear(Color.Black);

            if (this.m_Rendered == false)
            {
                if (this.BackgroundImage != null)
                {
                    bufferedGraphics.Graphics.DrawImage(this.BackgroundImage, 0, 0, this.Width, this.Height);
                    this.m_Rendered = true;
                }
                else
                {
                    bufferedGraphics.Graphics.FillRectangle(Brushes.Black, this.ClientRectangle);
                }

                bufferedGraphics.Render();
            }
        }

        private Form GetParentForm(Control control)
        {
            Form ret = null;
            if (control == null || control.Parent == null) return null;
            if ((ret = control.Parent as Form) != null) return ret;

            return GetParentForm(control.Parent);
        }
        #endregion

        #region Control Members
        protected override void OnPaint(PaintEventArgs pe)
        {
            // 따로 RefreshControl에서 제어할것임.
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            this.ParentForm = this.GetParentForm(this);
            this.m_Rendered = false;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            this.RefreshControl();
        }
        #endregion
    }
}
