using System;
using System.ComponentModel;
using System.Windows.Forms;



namespace GUI
{
    public partial class Cylinder_Right_Button : UserControl
    {
        [Category("Right Title"), Description("오른쪽 버튼 Text")]
        public string _Right_Title
        {
            get
            {
                return btn_Right_ON.Text;
            }
            set
            {
                btn_Right_ON.Text = value.Replace("\\n", "\n");;
            }
        }



        public			Cylinder_Right_Button()
        {
            InitializeComponent();
        }
    }
}
