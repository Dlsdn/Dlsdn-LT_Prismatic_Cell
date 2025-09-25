namespace SEQ
{
	class xDefine
	{
        #region const define
        public const string AJIN_DLLPath                            = @"SystemDLL\AXL.dll";

        public const int cCAN_HANDLING_COUNT_IN                     = 1;
        public const int cCAN_HANDLING_COUNT_OUT                    = 1;

        public const int    cSVM_COUNT                              = 2;
        public const int    cIO_COUNT                               = 32;
        
        public const int    cIO_EMO_COUNT                           = 6;
        public const int    cIO_DOOR_COUNT                          = 9;
        public const int    cIO_FAN_COUNT                           = 4;

        public const double cDOUBLE_SENSOR_READ_FAIL                = -9999.0;

        public const string cLONG_DISPLACEMENTA_JUDGE_OK            = "1111";
        public const string cSHORT_DISPLACEMENTA_JUDGE_OK           = "11111";
        
        public const string cSTRING_DECIMAL_PLACE                   = "F3";

        public const string cDB_CAN_ID_EXIST						= "1";
        public const string cDB_CAN_ID_NOT_EXIST					= "0";
        public const string cDB_CAN_JUDGE_OK						= "0";
        public const string cDB_CAN_JUDGE_NG						= "1";
        public const string cDB_CAN_INFO_CLEAR						= "";

        public const string cIMAGE_PATH_CLEAR                       = "";

        public const string cJUDGE_NOT_PROCESS_DONE					= "NOT_PROCESS_DONE";        
        public const string cJUDGE_UNKNOWN                          = "UNKNOWN";
        #endregion

        public enum teAxis_NO
        {
            INS_Stage_X = 0,           // 0
            INS_Stage_Z,               // 1            
        }

        public enum teALARM_NO
		{
            SEQ_SVM_INTERNAL						= 5,

			SEQ_SVM_OFFSET_00						= 0,
			SEQ_SVM_CONDITION_FAIL_00,
			SEQ_SVM_ACTION_TIMEOUT_00,
			SEQ_SVM_OEM_PARAMETER_SETTING_ERROR_00,
			SEQ_SVM_SOFTWARE_MOVE_POSITION_LIMIT_DETECT_00,
            SEQ_SVM_FOLLOW_ERROR_00,

            #region SVM OFFSET
            SEQ_SVM_OFFSET_01 = 5,
            SEQ_SVM_OFFSET_02 = 10,
            #endregion


            MNG_INS_STAGE_CONDITION_FAIL        = 101,
            MNG_INS_STAGE_ACTION_TIMEOUT,
            MNG_INS_STAGE_TIMEOUT_RECIPE_ACK,
            MNG_INS_STAGE_TIMEOUT_GRAB_DONE,

            CTL_MODE_CONDITION_FAIL				= 201,			

            MON_EMS								= 301,
            MON_DOOR_OPEN,
            MON_FAN,
            MON_MAIN_AIR_PRESSURE_LOW,
            MON_MC_OFF_STATUS,
            MON_SERVO_MC_OFF_STATUS,
            MON_SERVO_MOTOR_LOCK,
            MON_DEVICENET_OFFLINE,					
            MON_DEVICENET_NODE_OFFLINE,
            MON_SERVO_MOTOR_NODE_OFFLINE,
            MON_SVM_INTERNAL_ALARM_EXIST,
            MON_SVM_LIMIT_PLUS_DETECT,
            MON_SVM_LIMIT_MINUS_DETECT,
            MON_EC_FAN_ALARM,
            MON_EC_TEMP_ALARM,
            
            MON_LONGA_SENSOR_OFFLINE = 701,
            MON_LONGB_SENSOR_OFFLINE,
            MON_SHORTA_SENSOR_OFFLINE,
            MON_SHORTB_SENSOR_OFFLINE,


            SCH_DB_DISCONNECT = 1001,
            SCH_DB_UPDATE_ERROR,
            SCH_DEADLOCK_OCCUR,
            SCH_RECIPE_OPEN_ERROR,
            SCH_CAN_ID_DB_ERROR,
            
            SOFTWARE_EXCEPTION_OCCUR                = 9999,
		}



		public struct tsSEQ_STEP
		{
			public const int END		= 10000;
			public const int NG			= 10000;
			public const int OK			= 20000;
		}

		public struct tsModule_List
		{
            public const string INS_STAGEA          = "INS_STAGEA";
            public const string INS_STAGEB          = "INS_STAGEB";
        }
	}
}
