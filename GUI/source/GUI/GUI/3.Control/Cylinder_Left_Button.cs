using System;
using System.ComponentModel;
using System.Windows.Forms;



namespace GUI
{
    public partial class Cylinder_Left_Button : UserControl
    {    
        [Category("Left Title"), Description("왼쪽 버튼 Text")]
        public string _Left_Title
        {
            get
            {
                return btn_Left_ON.Text;
            }
            set
            {
                btn_Left_ON.Text = value.Replace("\\n", "\n");
            }
        }
       


        public			Cylinder_Left_Button()
        {
            InitializeComponent();
        }   
    }
}
