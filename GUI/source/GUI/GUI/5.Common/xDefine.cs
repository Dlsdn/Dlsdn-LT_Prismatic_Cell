using System.Drawing;
using System.Collections.Generic;



namespace GUI
{
	class xDefine
	{

        #region const define

        
        public const int cCAN_HANDLING_COUNT_IN             = 1;
        public const int cCAN_HANDLING_COUNT_OUT            = 1;


        public const int cSVM_COUNT                         = 2;
        public const int cIO_COUNT                          = 32;

        public const int cIO_EMO_COUNT                      = 6;
        public const int cIO_DOOR_COUNT                     = 9;
        public const int cIO_FAN_COUNT                      = 4;


        public const string cDB_CAN_ID_EXIST                = "1";
        public const string cDB_CAN_ID_NOT_EXIST            = "0";
        public const string cDB_CAN_JUDGE_OK                = "0";
        public const string cDB_CAN_JUDGE_NG                = "1";
        public const string cDB_CAN_INFO_CLEAR              = "";
        


        public const string cJUDGE_NOT_PROCESS_DONE         = "NOT_PROCESS_DONE";

        public static Color cCOLOR_DB_CAN_ID_EXIST          = Color.FromArgb(255, 192, 128);
        public static Color cCOLOR_DB_CAN_JUDGE_NG          = Color.FromArgb(255, 128, 128);
        public static Color cCOLOR_DB_CAN_ID_NOT_EXIST      = Color.White;

        public static Color cCOLOR_CYLINDER_2_UNKNOW        = Color.Yellow;
        public static Color cCOLOR_CYLINDER_2_FWD           = Color.Blue;
        public static Color cCOLOR_CYLINDER_2_BWD           = Color.Black;
        public static Color cCOLOR_CYLINDER_2_ERROR         = Color.Red;

        public static Color cCOLOR_LED_ON                   = Color.FromArgb(153, 255, 54);
        public static Color cCOLOR_LED_OFF                  = Color.Black;

        public static Color cCOLOR_MODULE_RUN               = Color.FromArgb(128, 255, 128);
        public static Color cCOLOR_MODULE_STOP              = Color.FromArgb(224, 224, 224);

        #endregion

        public enum teAxis_NO
        {
            INS_Stage_X = 0,           // 0
            INS_Stage_Z,               // 1
        }


	}
}
