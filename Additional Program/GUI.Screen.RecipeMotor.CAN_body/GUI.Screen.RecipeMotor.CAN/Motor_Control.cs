using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using EF.Factory;
using EF.GUI.Utility;
using EF.Utility;



namespace GUI.Screen.RecipeMotor.CAN
{
	public	delegate	void	DELEGATE_SET_INDEX_CICK(string strMotorName, string strPosName, double Pos);

	public partial class Motor_Control : UserControl
	{
		public enum DirectionImageValue
		{
			None,
			X,
			Y,
			Z,
			R1,
			R2,
		}

		public enum HomeDirectionValue
		{
			None,
			Plus,
			Minus,
		}

		public enum teUNIT_VEL
		{
			mm_per_sec = 0,
			degree_per_sec,
		}

		public enum teUNIT_DECEL_ACEL
		{
			mm_per_sec_2 = 0,
			msec,
		}

		public	enum	teCONTROL_TYPE
		{
			Ajin	= 0,
			WMX,
		}



		private	iIO					m_io				= null;
		private	iCommon_Log			m_log				= null;
		private	teUNIT_VEL			m_teunit_vel		= teUNIT_VEL.mm_per_sec;
		private	teUNIT_DECEL_ACEL	m_teunit_decel_acel	= teUNIT_DECEL_ACEL.mm_per_sec_2;

		private	bool	m_bservo_type							= true;
		private	bool	m_buse_home								= true;
		private	bool	m_bvisible_home_button					= true;
		private	bool	m_benable_all_button					= true;
		private	string	m_strmotor_name							= string.Empty;
		private	string	m_strpos_name							= string.Empty;
		private	string	m_strvel_name							= string.Empty;
		private	string	m_strio_current_position				= string.Empty;
		private	string	m_strio_current_position_unknown_text	= "Unknown";
		private	string	m_strindex_position						= "0";
		private	string	m_strindex_vel							= string.Empty;
		private	string	m_strindex_accel						= string.Empty;
		private	string	m_strindex_decel						= string.Empty;
		private	string	m_strmotor_no							= "00";

		private bool				m_direction_reverse	= false;
		private DirectionImageValue	m_direction_image	= DirectionImageValue.None;
		private HomeDirectionValue	m_home_direction	= HomeDirectionValue.None;
		private	teCONTROL_TYPE		m_contol_type		= teCONTROL_TYPE.Ajin;

		public	event	DELEGATE_SET_INDEX_CICK		eventSetIndex;

		[Category("Title"), Description("표시이름")]
		public string _Title
		{
			get
			{
				return this.lb_Name.Text;
			}
			set
			{
				this.lb_Name.Text = value;
			}
		}
		
		[Category("IO_Link_Current_Position"), Description("Manager Current Position IO Link")]
		public string _IO_Link_Current_Position
		{
			get
			{
				return m_strio_current_position;
			}
			set
			{
				m_strio_current_position = value;
			}
		}
		
		[Category("IO_Link_Current_Position_Unknown_Text"), Description("Manager Current Position Unknown Text")]
		public string _IO_Link_Current_Position_Unknown_Text
		{
			get
			{
				return m_strio_current_position_unknown_text;
			}
			set
			{
				m_strio_current_position_unknown_text = value;
			}
		}
		
		[Category("Motor Name"), Description("모터 이름")]
		public string _MotorName
		{
			get
			{
				return this.m_strmotor_name;
			}
		}

		[Category("Motor No"), Description("모터 번호")]
		public string _MotorNo
		{
			get
			{
				return this.m_strmotor_no;
			}
		}

		[Category("Servo Type"), Description("모터가 서보모터 타입인지 여부")]
		public bool _ServoType
		{
			get
			{
				return this.m_bservo_type;
			}
			set
			{
				m_bservo_type = value;
			}
		}

		[Category("Control Type"), Description("모터 제어 컨트롤의 종류")]
		public teCONTROL_TYPE _ControlType
		{
			get
			{
				return this.m_contol_type;
			}
			set
			{
				m_contol_type = value;
			}
		}

		[Category("Use Clear Pos"), Description("클리어 포스 사용 유무")]
		public bool _UseClearPos
		{
			get
			{
				return this.btn_pos_clear.Visible;
			}
			set
			{
				this.btn_pos_clear.Visible = value;
			}
		}

		[Category("Use Home"), Description("홈 사용 유무")]
		public bool _UseHome
		{
			get
			{
				return m_buse_home;
			}
			set
			{
				led_Home_State.Visible = value;
				btn_home.Visible = value;
				m_buse_home = value;                
			}
		}

		public bool _VisibleHomeButton
		{
			get
			{
				return m_bvisible_home_button;
			}
			set
			{
				btn_home.Visible = value;
				m_bvisible_home_button = value;
			}
		}

		[Category("MoveAbs Enabled"), Description("컨트롤 사용 여부")]
		public bool _Enabled_MoveAbs
		{
			get
			{
				return btn_move_absolute.Enabled;
			}
			set
			{
				btn_move_absolute.Enabled = value;
			}
		}

		[Category("CW Enabled"), Description("CW 버튼 사용 여부")]
		public bool _Enabled_CW
		{
			get
			{
				return btn_CW.Enabled;
			}
			set
			{
				btn_CW.Enabled = value;
			}
		}

		[Category("CCW Enabled"), Description("CCW 버튼 사용 여부")]
		public bool _Enabled_CCW
		{
			get
			{
				return btn_CCW.Enabled;
			}
			set
			{
				btn_CCW.Enabled = value;
			}
		}

		[Category("Control Enabled"), Description("컨트롤의 모든 버튼 사용 여부")]
		public bool _Enabled_Control
		{
			get
			{
				return m_benable_all_button;
			}
			set
			{
				m_benable_all_button = value;

				foreach (Control ctrl in xCommon.GetAllControls(this))
				{
					if (ctrl.GetType() == typeof(Button))		ctrl.Enabled	= m_benable_all_button;
				}

				Button_Interlock_CW_CCW();
			}
		}

		[DefaultValue(DirectionImageValue.None)]
		[Category("Direction Image"), Description("SVM 방향 이미지 설정")]
		public DirectionImageValue _Image_DirectionImage
		{
			get
			{
				return this.m_direction_image; 
			}
			set 
			{ 
				this.m_direction_image = value;
				this.SetDirectionImage();
			}
		}

		[DefaultValue(HomeDirectionValue.None)]
		[Category("Direction Image"), Description("SVM 홈 방향 설정")]
		public HomeDirectionValue _Image_HomeDirection
		{
			get { return this.m_home_direction; }
			set 
			{ 
				this.m_home_direction = value;
				this.SetDirectionImage();
			}
		}

		[DefaultValue(false)]
		[Category("Direction Image"), Description("SVM 방향 안내 텍스트 반전 설정")]
		public bool _Image_DirectionReverse
		{
			get { return this.m_direction_reverse; }
			set 
			{ 
				this.m_direction_reverse = value;
				this.SetDirectionImage();
			}
		}

		[Category("Setting Vel Unit"), Description("가속도 감속도 단위 설정")]
		public teUNIT_DECEL_ACEL _Unit_DecelAcel
		{
			get
			{
				return m_teunit_decel_acel;
			}
			set
			{
				m_teunit_decel_acel = value;                

				if (m_teunit_decel_acel == teUNIT_DECEL_ACEL.mm_per_sec_2)	
				{
					lb_unit_accel.Text	= "mm/sec\u00B2";
					lb_unit_decel.Text	= "mm/sec\u00B2";
				}
				else
				{
					lb_unit_accel.Text	= "msec";
					lb_unit_decel.Text	= "msec";
				}
			}
		}

		[Category("Setting Vel Unit"), Description("Velocity 단위 설정")]
		public teUNIT_VEL _Unit_Vel
		{
			get
			{
				return m_teunit_vel;
			}
			set
			{
				m_teunit_vel = value;                
	
				if (m_teunit_vel == teUNIT_VEL.mm_per_sec)	lb_unit_vel.Text = "mm/sec";
				else										lb_unit_vel.Text = "degree/sec";
			}
		}

		[Category("Position Name"), Description("위치 이름")]
		public string _PosName
		{
			get
			{
				return m_strpos_name;
			}
			set
			{
				m_strpos_name = value;

				lb_PosIndex.Text	= m_strpos_name;

				if (string.IsNullOrWhiteSpace(m_strpos_name) == true)
				{
					btn_set_index.Enabled	= false;
					btn_move_index.Enabled	= false;
				}
				else
				{
					if (string.IsNullOrWhiteSpace(m_strvel_name) == false)
					{
						lb_PosIndex.Text	= string.Format("{0}\n{1}", m_strpos_name, m_strvel_name);
					}

					btn_set_index.Enabled	= true;
					btn_move_index.Enabled	= true;
				}
			}
		}

		[Category("Velocity Name"), Description("속도 이름")]
		public string _VelName
		{
			get
			{
				return m_strvel_name;
			}
			set
			{
				m_strvel_name = value;

				if (string.IsNullOrWhiteSpace(m_strpos_name) == false)
				{
					lb_PosIndex.Text	= string.Format("{0}\n{1}", m_strpos_name, m_strvel_name);
				}
			}
		}

		[Category("Position Index"), Description("위치 인덱스 위치")]
		public string _Index_Position
		{
			get
			{
				return m_strindex_position;
			}
			set
			{
				m_strindex_position = value;
				if (m_bservo_type == true)			m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_SVM_Index_Position_", m_strmotor_no), value);
				else								m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_STM_Index_Position_", m_strmotor_no), value);
			}
		}

		[Category("Position Index"), Description("위치 인덱스 속도")]
		public string _Index_Vel
		{
			get
			{
				return m_strindex_vel;
			}
			set
			{
				if (string.IsNullOrWhiteSpace(value) == true)			m_strindex_vel	= btn_move_velocity.Text;
				else													m_strindex_vel	= value;

				if (m_bservo_type == true)			m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_SVM_Index_Vel_", m_strmotor_no), value);
				else								m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_STM_Index_Vel_", m_strmotor_no), value);
			}
		}

		[Category("Position Index"), Description("위치 인덱스 가속도")]
		public string _Index_Accel
		{
			get
			{
				return m_strindex_accel;
			}
			set
			{
				if (string.IsNullOrWhiteSpace(value) == true)			m_strindex_accel	= btn_move_accel.Text;
				else													m_strindex_accel	= value;

				if (m_bservo_type == true)			m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_SVM_Index_Acc_", m_strmotor_no), value);
				else								m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_STM_Index_Acc_", m_strmotor_no), value);
			}
		}

		[Category("Position Index"), Description("위치 인덱스 감속도")]
		public string _Index_Decel
		{
			get
			{
				return m_strindex_decel;
			}
			set
			{
				if (string.IsNullOrWhiteSpace(value) == true)			m_strindex_decel	= btn_move_decel.Text;
				else													m_strindex_decel	= value;

				if (m_bservo_type == true)			m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_SVM_Index_Dec_", m_strmotor_no), value);
				else								m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_STM_Index_Dec_", m_strmotor_no), value);
			}
		}




		public			Motor_Control(string strMotorName, string strMotorNo)
		{
			InitializeComponent();

			m_strmotor_name	= strMotorName;
			m_strmotor_no	= strMotorNo;
		}

		public void		Set_Start(Form basefrom, iIO io, iCommon_Log log)
		{
			try
			{
				m_io	= io;
				m_log	= log;

				if		(_ServoType == true  &&  _ControlType == teCONTROL_TYPE.Ajin)			Set_Controls_Ajin_Servo(basefrom);
				else if (_ServoType == false  &&  _ControlType == teCONTROL_TYPE.Ajin)			Set_Controls_Ajin_Step(basefrom);
				else if (_ServoType == true  &&  _ControlType == teCONTROL_TYPE.WMX)			Set_Controls_WMX_Servo(basefrom);
				else if (_ServoType == false  &&  _ControlType == teCONTROL_TYPE.WMX)			Set_Controls_WMX_Servo(basefrom);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("({0}) Fail", this.Name));
			}
		}

		private void	Set_Controls_Ajin_Servo(Form basefrom)
		{
			try
			{
				xGU_Label				xgu_label_alarm_no			= new xGU_Label();
				xGU_Label				xgu_label_position			= new xGU_Label();
				xGU_Button				xgu_button_position			= new xGU_Button();
				xGU_Button				xgu_button_accel			= new xGU_Button();
				xGU_Button				xgu_button_dccel			= new xGU_Button();
				xGU_Button				xgu_button_vel				= new xGU_Button();
				xGU_Button_Seq_Status	xgu_button_seq_servo_on		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_servo_off	= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_home			= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_alarm		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_Clear		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_absolute		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_index_move	= new xGU_Button_Seq_Status();
				xGU_LED					xgu_led_limit_plus			= new xGU_LED();
				xGU_LED					xgu_led_limit_minus			= new xGU_LED();
				xGU_LED					xgu_led_servo_state			= new xGU_LED();
				xGU_LED					xgu_led_Alram_state			= new xGU_LED();
				xGU_LED					xgu_led_Home_state			= new xGU_LED();
				xGU_LED					xgu_led_inpos_state			= new xGU_LED();

				xgu_label_alarm_no._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "siSVM_Alarm_No_", m_strmotor_no), lb_alarm_no, 100);
				xgu_label_position._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aiSVM_Position_", m_strmotor_no), lb_cur_position, 100);



				xgu_button_position._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Position_", m_strmotor_no), btn_move_position, 100);
				xgu_button_vel._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Vel_", m_strmotor_no), btn_move_velocity, 100);
				xgu_button_accel._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Acc_", m_strmotor_no), btn_move_accel, 100);
				xgu_button_dccel._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Dec_", m_strmotor_no), btn_move_decel, 100);

				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true  &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_servo_on._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_servo_on._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "ServoOn");
				xgu_button_seq_servo_on._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_servo_on, 100, Color.White, Color.Red, "Run", "Abort", "서보 On", "Abort", "Servo On\nDo you want to execute ?");

				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_servo_off._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_servo_off._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "ServoOff");
				xgu_button_seq_servo_off._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_servo_off, 100, Color.White, Color.Red, "Run", "Abort", "서보 Off", "Abort", "Servo Off\nDo you want to execute ?");

				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_home._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_home._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "Home");
				xgu_button_seq_home._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_home, 100, Color.White, Color.Red, "Run", "Abort", "홈", "Abort", "Home\nDo you want to execute ?");

				xgu_button_seq_alarm._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "AlarmReset");
				xgu_button_seq_alarm._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_alarm_reset, 100, Color.White, Color.Red, "Run", "Abort", "알람헤제", "Abort");
				
				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_absolute._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Position_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Position_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Vel_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Vel_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Acc_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Acc_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Dec_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Dec_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "MoveAbsManual");               
				xgu_button_seq_absolute._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_move_absolute, 100, Color.White, Color.Red, "Run", "Abort", "절대위치이동", "Abort", "Move Absolute\nDo you want to execute ?");
				
				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_index_move._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Position_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Index_Position_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Vel_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Index_Vel_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Acc_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Index_Acc_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Dec_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Index_Dec_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "MoveAbsManual");
				xgu_button_seq_index_move._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_move_index, 100, Color.White, Color.Red, "Run", "Abort", "Move\nIndex", "Abort", "Move Index\nDo you want to execute ?");

				xgu_button_seq_Clear._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "ClearPos");
				xgu_button_seq_Clear._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_pos_clear, 100, Color.White, Color.Red, "Run", "Abort", "Clear\nPos", "Abort");



				xgu_led_limit_plus._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Limit_Positive_", m_strmotor_no), led_limit_plus, "Detect", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_limit_minus._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Limit_Negative_", m_strmotor_no), led_limit_minus, "Detect", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_servo_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_ServoOn_", m_strmotor_no), led_Servo_State, "Yes", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_Alram_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Alarm_", m_strmotor_no), led_Alarm_State, "NotAlarm", Color.Black, Color.Red, 100);
				xgu_led_Home_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Home_", m_strmotor_no), led_Home_State, "Yes", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_inpos_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Inposition_", m_strmotor_no), led_InPos_State, "Yes", Color.FromArgb(153, 255, 54), Color.Black, 100);
				
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		public void		Set_Controls_Ajin_Step(Form basefrom)
		{
			try
			{
				xGU_Label				xgu_label_alarm_no			= new xGU_Label();
				xGU_Label				xgu_label_position			= new xGU_Label();
				xGU_Button				xgu_button_position			= new xGU_Button();
				xGU_Button				xgu_button_accel			= new xGU_Button();
				xGU_Button				xgu_button_dccel			= new xGU_Button();
				xGU_Button				xgu_button_vel				= new xGU_Button();
				xGU_Button_Seq_Status	xgu_button_seq_servo_on		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_servo_off	= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_home			= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_alarm		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_Clear		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_absolute		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_index_move	= new xGU_Button_Seq_Status();
				xGU_LED					xgu_led_limit_plus			= new xGU_LED();
				xGU_LED					xgu_led_limit_minus			= new xGU_LED();
				xGU_LED					xgu_led_servo_state			= new xGU_LED();
				xGU_LED					xgu_led_Alram_state			= new xGU_LED();
				xGU_LED					xgu_led_Home_state			= new xGU_LED();
				xGU_LED					xgu_led_inpos_state			= new xGU_LED();

				
				lb_alarm_no.Text	= "";

				xgu_label_position._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aiSTM_Position_", m_strmotor_no), lb_cur_position, 100);



				xgu_button_position._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Manual_Position_", m_strmotor_no), btn_move_position, 100);
				xgu_button_vel._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Manual_Vel_", m_strmotor_no), btn_move_velocity, 100);
				xgu_button_accel._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Manual_Acc_", m_strmotor_no), btn_move_accel, 100);
				xgu_button_dccel._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Manual_Dec_", m_strmotor_no), btn_move_decel, 100);


			 
				xgu_button_seq_servo_on._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Mode_", m_strmotor_no), "ServoOn");
				xgu_button_seq_servo_on._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Status_", m_strmotor_no), btn_servo_on, 100, Color.White, Color.Red, "Run", "Abort", "ST On", "Abort", "Servo On\nDo you want to execute ?");

				xgu_button_seq_servo_off._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Mode_", m_strmotor_no), "ServoOff");
				xgu_button_seq_servo_off._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Status_", m_strmotor_no), btn_servo_off, 100, Color.White, Color.Red, "Run", "Abort", "ST Off", "Abort", "Servo Off\nDo you want to execute ?");

				xgu_button_seq_home._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Mode_", m_strmotor_no), "Home");
				xgu_button_seq_home._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Status_", m_strmotor_no), btn_home, 100, Color.White, Color.Red, "Run", "Abort", "Home", "Abort", "Home\nDo you want to execute ?");

				xgu_button_seq_alarm._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Mode_", m_strmotor_no), "AlarmReset");
				xgu_button_seq_alarm._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Status_", m_strmotor_no), btn_alarm_reset, 100, Color.White, Color.Red, "Run", "Abort", "Reset", "Abort");

				xgu_button_seq_Clear._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Mode_", m_strmotor_no), "ClearPos");
				xgu_button_seq_Clear._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Status_", m_strmotor_no), btn_pos_clear, 100, Color.White, Color.Red, "Run", "Abort", "Clear\nPos", "Abort");



				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Move_Position_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Manual_Position_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Move_Vel_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Manual_Vel_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Move_Acc_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Manual_Acc_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Move_Dec_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Manual_Dec_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Mode_", m_strmotor_no), "MoveAbs");
				xgu_button_seq_absolute._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Status_", m_strmotor_no), btn_move_absolute, 100, Color.White, Color.Red, "Run", "Abort", "Move\nAbs", "Abort", "Move Absolute\nDo you want to execute ?");

				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Move_Position_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Index_Position_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Move_Vel_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Index_Vel_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Move_Acc_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Index_Acc_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Move_Dec_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_STM_Index_Dec_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Mode_", m_strmotor_no), "MoveAbs");
				xgu_button_seq_index_move._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_STM_Status_", m_strmotor_no), btn_move_index, 100, Color.White, Color.Red, "Run", "Abort", "Move\nIndex", "Abort", "Move Index\nDo you want to execute ?");

				xgu_led_limit_plus._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSTM_Status_HW_Limit_Positive_", m_strmotor_no), led_limit_plus, "Detect", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_limit_minus._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSTM_Status_HW_Limit_Negative_", m_strmotor_no), led_limit_minus, "Detect", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_servo_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSTM_Status_ServoOn_", m_strmotor_no), led_Servo_State, "Yes", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_Alram_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSTM_Internal_Error_", m_strmotor_no), led_Alarm_State, "Error", Color.Red, Color.Black, 100);
				xgu_led_Home_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSTM_Status_Home_", m_strmotor_no), led_Home_State, "No", Color.Black, Color.FromArgb(153, 255, 54), 100);
				xgu_led_inpos_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSTM_Status_Moving_", m_strmotor_no), led_InPos_State, "Yes", Color.Black, Color.FromArgb(153, 255, 54),  100);
				


				string value = m_io._Get("SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Vel_", m_strmotor_no));
				m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_STM_Manual_Vel_", m_strmotor_no), value);

				value = m_io._Get("SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Acc_", m_strmotor_no));
				m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_STM_Manual_Acc_", m_strmotor_no), value);

				value = m_io._Get("SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Dec_", m_strmotor_no));
				m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_STM_Manual_Dec_", m_strmotor_no), value);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		public void		Set_Controls_WMX_Servo(Form basefrom)
		{
			try
			{
				xGU_Label				xgu_label_alarm_no			= new xGU_Label();
				xGU_Label				xgu_label_position			= new xGU_Label();
				xGU_Button				xgu_button_position			= new xGU_Button();
				xGU_Button				xgu_button_accel			= new xGU_Button();
				xGU_Button				xgu_button_dccel			= new xGU_Button();
				xGU_Button				xgu_button_vel				= new xGU_Button();
				xGU_Button_Seq_Status	xgu_button_seq_servo_on		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_servo_off	= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_home			= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_alarm		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_Clear		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_absolute		= new xGU_Button_Seq_Status();
				xGU_Button_Seq_Status	xgu_button_seq_index_move	= new xGU_Button_Seq_Status();
				xGU_LED					xgu_led_limit_plus			= new xGU_LED();
				xGU_LED					xgu_led_limit_minus			= new xGU_LED();
				xGU_LED					xgu_led_servo_state			= new xGU_LED();
				xGU_LED					xgu_led_Alram_state			= new xGU_LED();
				xGU_LED					xgu_led_Home_state			= new xGU_LED();
				xGU_LED					xgu_led_inpos_state			= new xGU_LED();

				xgu_label_alarm_no._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "siSVM_Alarm_No_", m_strmotor_no), lb_alarm_no, 100);
				xgu_label_position._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aiSVM_Actual_Position_", m_strmotor_no), lb_cur_position, 100);



				xgu_button_position._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Position_", m_strmotor_no), btn_move_position, 100);
				xgu_button_vel._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Vel_", m_strmotor_no), btn_move_velocity, 100);
				xgu_button_accel._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Acc_", m_strmotor_no), btn_move_accel, 100);
				xgu_button_dccel._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Dec_", m_strmotor_no), btn_move_decel, 100);

				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true  &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_servo_on._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_servo_on._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "ServoOn");
				xgu_button_seq_servo_on._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_servo_on, 100, Color.White, Color.Red, "Run", "Abort", "SV On", "Abort", "SV On\nDo you want to execute ?");

				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_servo_off._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_servo_off._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "ServoOff");
				xgu_button_seq_servo_off._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_servo_off, 100, Color.White, Color.Red, "Run", "Abort", "SV Off", "Abort", "SV Off\nDo you want to execute ?");

				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_home._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_home._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "Home");
				xgu_button_seq_home._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_home, 100, Color.White, Color.Red, "Run", "Abort", "Home", "Abort", "Home\nDo you want to execute ?");

				xgu_button_seq_alarm._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "AlarmReset");
				xgu_button_seq_alarm._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_alarm_reset, 100, Color.White, Color.Red, "Run", "Abort", "Reset", "Abort");
			
				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_absolute._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Position_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Position_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Vel_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Vel_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Acc_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Acc_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Dec_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Manual_Dec_", m_strmotor_no));
				xgu_button_seq_absolute._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "MoveAbsManual");               
				xgu_button_seq_absolute._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_move_absolute, 100, Color.White, Color.Red, "Run", "Abort", "Move Abs", "Abort", "Move Absolute\nDo you want to execute ?");
				
				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)
				{
					xgu_button_seq_index_move._Run_Before_Set_IO(m_io, string.Format("{0}+{1}", "SEQ", m_strio_current_position), m_strio_current_position_unknown_text);
				}
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Position_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Index_Position_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Vel_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Index_Vel_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Acc_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Index_Acc_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_IO_Copy(m_io, string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Move_Dec_", m_strmotor_no), string.Format("{0}+{1}{2}", "SEQ", "aSEQ_SVM_Index_Dec_", m_strmotor_no));
				xgu_button_seq_index_move._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "MoveAbsManual");
				xgu_button_seq_index_move._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_move_index, 100, Color.White, Color.Red, "Run", "Abort", "Move Index", "Abort", "Move Index\nDo you want to execute ?");

				xgu_button_seq_Clear._Run_Before_Set_Mode(m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Mode_", m_strmotor_no), "ClearPos");
				xgu_button_seq_Clear._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "dSEQ_SVM_Status_", m_strmotor_no), btn_pos_clear, 100, Color.White, Color.Red, "Run", "Abort", "Clear Pos", "Abort");



				xgu_led_limit_plus._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Switch_Limit_Positive_", m_strmotor_no), led_limit_plus, "Detect", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_limit_minus._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Switch_Limit_Negative_", m_strmotor_no), led_limit_minus, "Detect", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_servo_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_ServoOn_", m_strmotor_no), led_Servo_State, "Yes", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_Alram_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Alarm_", m_strmotor_no), led_Alarm_State, "NotAlarm", Color.Black, Color.Red, 100);
				xgu_led_Home_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Switch_Home_", m_strmotor_no), led_Home_State, "Yes", Color.FromArgb(153, 255, 54), Color.Black, 100);
				xgu_led_inpos_state._Set_Start(basefrom, m_io, string.Format("{0}+{1}{2}", "SEQ", "diSVM_Inposition_", m_strmotor_no), led_InPos_State, "Yes", Color.FromArgb(153, 255, 54), Color.Black, 100);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("({0}) Fail", this.Name));
			}
		}

		public void		UpdateMoveVel()
		{
			try
			{
				btn_move_velocity.Text	= _Index_Vel;
				btn_move_accel.Text		= _Index_Accel;
				btn_move_decel.Text		= _Index_Decel;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("({0}) Fail", this.Name));
			}
		}
		


		private void	Motor_Control_Load(object sender, EventArgs e)
		{
			try
			{
				if (m_teunit_decel_acel == teUNIT_DECEL_ACEL.mm_per_sec_2)	
				{
					lb_unit_accel.Text	= "mm/sec\u00B2";
					lb_unit_decel.Text	= "mm/sec\u00B2";
				}
				else
				{
					lb_unit_accel.Text	= "msec";
					lb_unit_decel.Text	= "msec";
				}

				if (m_teunit_vel == teUNIT_VEL.mm_per_sec)			lb_unit_vel.Text = "mm/sec";
				else												lb_unit_vel.Text = "degree/sec";

				lb_cur_position.BackColor	= this.BackColor;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("({0}) Fail", this.Name));
			}

		}

		private void	mouse_down(object sender, MouseEventArgs e)
		{
			try
			{
				Button button	= sender as Button;
				var dir			= button.Tag.ToString();

				if (_ServoType == true)
				{
					if (rd_Jog.Checked)
					{
						if (e.Button == MouseButtons.Left)
                        {
							Current_Position_Unknown_Change();

							m_io._Set("SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Vel_", m_strmotor_no), btn_move_velocity.Text);
							m_io._Set("SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Acc_", m_strmotor_no), btn_move_accel.Text);
							m_io._Set("SEQ", string.Format("{0}{1}", "aSVM_Set_Move_Dec_", m_strmotor_no), btn_move_decel.Text);
							m_io._Set("SEQ", string.Format("{0}{1}", "doSVM_Control_Jog_", m_strmotor_no), dir == "CCW" ? "Minus" : "Plus");
						}
						
					}
				}
				else
				{
					if (rd_Jog.Checked)
					{
						m_io._Set("SEQ", string.Format("{0}{1}", "aSTM_Set_Move_Vel_",	m_strmotor_no), m_io._Get("SEQ", string.Format("{0}{1}", "aSEQ_STM_Manual_Vel_", m_strmotor_no)));
						m_io._Set("SEQ", string.Format("{0}{1}", "dSTM_Set_Jog_Direction_",	m_strmotor_no), dir == "CCW" ? "Minus" : "Plus");
						m_io._Set("SEQ", string.Format("{0}{1}", "doSTM_Control_Motor_",	m_strmotor_no), "MoveJog");
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, "[GUI.Screen.RecipeMotor.CAN]Popup_IO_Motion_Loader.grid_svm__grid_event_mouse_down() Fail");
			}
		}

		private void	mouse_up(object sender, MouseEventArgs e)
		{
			try
			{
				if (_ServoType == true)
				{
					if (rd_Jog.Checked)
					{
						if (e.Button == MouseButtons.Left)			m_io._Set("SEQ", string.Format("{0}{1}", "doSVM_Control_Jog_", m_strmotor_no), "Stop");
					}
					else
					{
						var state = m_io._Get("SEQ", "dSEQ_SVM_Status_"+m_strmotor_no);

						if (state != "Run")
						{
							Current_Position_Unknown_Change();

							Button button	= sender as Button;
							var dir			= button.Tag.ToString();
							var value		= double.Parse(btn_move_position.Text);
							var Mvalue		= Math.Abs(value);

							if (dir.IndexOf("CCW") >= 0) Mvalue *= -1;

							m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_SVM_Move_Position_",	m_strmotor_no), Mvalue.ToString());    
							m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_SVM_Move_Vel_",		m_strmotor_no), btn_move_velocity.Text);
							m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_SVM_Move_Acc_",		m_strmotor_no), btn_move_accel.Text);
							m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_SVM_Move_Dec_",		m_strmotor_no), btn_move_decel.Text);
							m_io._Set("SEQ", string.Format("{0}{1}", "dSEQ_SVM_Mode_",			m_strmotor_no), "MoveRelManual");
							m_io._Set("SEQ", string.Format("{0}{1}", "dSEQ_SVM_Status_",		m_strmotor_no), "Run");
						}
					}
				}
				else
				{
					if (rd_Jog.Checked)
					{
						if (e.Button == MouseButtons.Left)	m_io._Set("SEQ", string.Format("{0}{1}", "doSTM_Control_Motor_", m_strmotor_no), "Stop");
					}
					else
					{
						var state = m_io._Get("SEQ", string.Format("{0}{1}", "dSEQ_STM_Status_", m_strmotor_no));

						if (state != "Run" &&
							state != "Abort")
						{
							Button button	= sender as Button;
							var dir			= button.Tag.ToString();
							var value		= m_io._Get_Analog_Double("SEQ", string.Format("{0}{1}", "aSEQ_STM_Manual_Position_", m_strmotor_no));
							var Mvalue		= Math.Abs(value);

							if (dir == "CCW") Mvalue *= -1;

							m_io._Set("SEQ", string.Format("{0}{1}", "aSEQ_STM_Move_Position_", m_strmotor_no), Mvalue.ToString());
							m_io._Set("SEQ", string.Format("{0}{1}", "dSEQ_STM_Mode_", m_strmotor_no), "MoveRel");
							m_io._Set("SEQ", string.Format("{0}{1}", "dSEQ_STM_Status_", m_strmotor_no), "Run");
						}
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void    rd_Rel_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				btn_move_absolute.Enabled = rd_Rel.Checked != true;
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	Motor_Control_VisibleChanged(object sender, EventArgs e)
		{
			try
			{
				if (m_io != null  &&  this.Visible == true)			Button_Interlock_CW_CCW();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	btn_Move_Vel_TextChanged(object sender, EventArgs e)
		{
			try
			{
				Button_Interlock_CW_CCW();
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	Button_Interlock_CW_CCW()
		{
			try
			{
				if (m_benable_all_button == false)			return;

			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	Current_Position_Unknown_Change()
		{
			try
			{
				if (string.IsNullOrWhiteSpace(m_strio_current_position) != true &&
					string.IsNullOrWhiteSpace(m_strio_current_position_unknown_text) != true)	m_io._Set("SEQ", m_strio_current_position, m_strio_current_position_unknown_text);
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void	btn_SetIndex_Click(object sender, EventArgs e)
		{
			try
			{
				if (eventSetIndex == null)			return;

				eventSetIndex(_MotorName, _PosName, double.Parse(lb_cur_position.Text));
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void    SetDirectionImage()
		{
			try
			{
				#region Image
				switch (this._Image_DirectionImage)
				{
					case DirectionImageValue.None:
						this.pn_Direction_Image.BackgroundImage = null;
						break;
					case DirectionImageValue.X:
						this.pn_Direction_Image.BackgroundImage = Properties.Resources.motor_x;
						break;
					case DirectionImageValue.Y:
						this.pn_Direction_Image.BackgroundImage = Properties.Resources.motor_y;
						break;
					case DirectionImageValue.Z:
						this.pn_Direction_Image.BackgroundImage = Properties.Resources.motor_z;
						break;
					case DirectionImageValue.R1:
						this.pn_Direction_Image.BackgroundImage = Properties.Resources.motor_r1;
						break;
					case DirectionImageValue.R2:
						this.pn_Direction_Image.BackgroundImage = Properties.Resources.motor_r2;
						break;
				}
				this.pn_Direction_Image.Visible = this.pn_Direction_Image.BackgroundImage != null;
				#endregion

				#region Label
				this.label_Plus_NoHome.Visible = this.label_Minus_NoHome.Visible = this.label_Plus_Home.Visible = this.label_Minus_Home.Visible = false;
				if (this._Image_DirectionImage != DirectionImageValue.None)
				{
					this.label_Plus_NoHome.Visible = this._Image_HomeDirection != HomeDirectionValue.Plus;
					this.label_Minus_NoHome.Visible = this._Image_HomeDirection != HomeDirectionValue.Minus;

					this.label_Plus_Home.Visible = this._Image_HomeDirection == HomeDirectionValue.Plus;
					this.label_Minus_Home.Visible = this._Image_HomeDirection == HomeDirectionValue.Minus;

					switch (this._Image_DirectionImage)
					{
						case DirectionImageValue.X:
							this.Register_Image_Control(this._Image_DirectionImage, true,      new Point(7, 24),    new Point(46, 24));
							this.Register_Image_Control(this._Image_DirectionImage, false,     new Point(12, 24),    new Point(58, 24));
							break;
						case DirectionImageValue.Y:
							this.Register_Image_Control(this._Image_DirectionImage, true,      new Point(45, 12),    new Point(29, 41));
							this.Register_Image_Control(this._Image_DirectionImage, false,     new Point(48, 11),    new Point(28, 44));
							break;
						case DirectionImageValue.Z:
							this.Register_Image_Control(this._Image_DirectionImage, true,      new Point(40, 41),    new Point(40, 7));
							this.Register_Image_Control(this._Image_DirectionImage, false,     new Point(39, 41),    new Point(39, 9));
							break;
						case DirectionImageValue.R1:
							this.Register_Image_Control(this._Image_DirectionImage, true,		new Point(45, 17), new Point(29, 45));
							this.Register_Image_Control(this._Image_DirectionImage, false,		new Point(62, 11), new Point(33, 44));
							break;
						case DirectionImageValue.R2:
							//this.Register_Image_Control(this._Image_DirectionImage, true,      new Point(17, 5),    new Point(4, 32));
							this.Register_Image_Control(this._Image_DirectionImage, true, new Point(45, 17), new Point(29, 45));
							//this.Register_Image_Control(this._Image_DirectionImage, false,     new Point(37, 5),    new Point(9, 38));
							this.Register_Image_Control(this._Image_DirectionImage, false, new Point(62, 11), new Point(33, 44));
							break;
					}
				}
				#endregion
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

		private void    Register_Image_Control(DirectionImageValue direction, bool isHome, Point plus, Point minus)
		{
			try
			{
				Point pPlus, pMinus;

				if (this._Image_DirectionReverse == true)
				{
					pPlus = minus;
					pMinus = plus;
				}
				else
				{
					pPlus = plus;
					pMinus = minus;
				}

				if (isHome == true)
				{
					this.label_Plus_Home.Location = pPlus;
					this.label_Minus_Home.Location = pMinus;
				}
				else
				{
					this.label_Plus_NoHome.Location = pPlus;
					this.label_Minus_NoHome.Location = pMinus;
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_log, ex, xCommon.Make_Log_Msg("() Fail"));
			}
		}

    }
}
