using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using EF.Log;
using EF.Utility;



namespace GUI.Screen.RecipeMotor.CAN
{
	public class xRecipe_CAN
	{
		private xLog m_xlog					= new xLog();
		private xUtility_Path m_xpath		= new xUtility_Path();
		private xUtility_Split m_xsplit		= new xUtility_Split();

		private string m_strfolder_recipe	= "";



		/// <summary>
		/// CAN 검사기 Recipe File Read 함수 호출 전 설정 함수
		/// </summary>
		/// <param name="strFolder_Recipe">레시피 스크린 설정 파일에 기록된 레시피 폴더 경로 설정</param>
		/// <returns>> 0 : OK, < 0 : NG</returns>
		public int	_Set_Start(string strFolder_Recipe)
		{
			if (m_xlog._Started() != true)
			{
				m_xlog._Set_Start("log\\xrecipe_can\\", xLog.teINTERVAL.HOUR, xLog.teHEADER.TIME);
			}
			else
			{
				return 1;
			}

			try
			{
				m_xpath._Make_Path(strFolder_Recipe, out m_strfolder_recipe);
				m_strfolder_recipe = (m_strfolder_recipe + "\\").Replace("\\\\", "\\");
				if (m_xpath._Is_Directory(m_strfolder_recipe) < 0)
				{
					m_xpath._Make_Directory(m_strfolder_recipe);
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Msg_Box_And_Log._Error(m_xlog, ex, "[GUI.Screen.RecipeMotor.CAN]xRecipe_CAN._Set_Start({0}) Fail", strFolder_Recipe);

				return -1;
			}

			return 1;
		}

		/// <summary>
		/// CAN 검사기 Recipe File Read 함수
		/// </summary>
		/// <param name="strRecipe_File_Name">확장자 제거한 레시피 파일명</param>
		/// <param name="dtRecipe_Body_Data">결과값 리턴. Key : 레시피 스크린 설정 파일에 기록된 KeyName, Value : KeyName에 해당하는 값</param>
		/// <returns>> 0 : OK, < 0 : NG</returns>
		public int	_Recipe_Read(string strRecipe_File_Name, out Dictionary<string, string> dtRecipe_Body_Data)
		{
			dtRecipe_Body_Data = new Dictionary<string, string>();

			try
			{
				string strfile = string.Format(xCommon.cFORMAT_FILE_PATH, m_strfolder_recipe, strRecipe_File_Name);
				if (m_xpath._Is_File(strfile) < 0)
				{
					throw new Exception("File not exist");
				}

				using (StreamReader sr = new StreamReader(strfile, Encoding.Default))
				{
					string strget;
					List<string> ltsplit;
					while ((strget = sr.ReadLine()) != null)
					{
						if		(strget.Length < 1)
						{
							continue;
						}
						else if (m_xsplit._Set_Split(strget.Trim(), xCommon.cRECIPE_FILE_DATA_SPLIT_CHAR, StringSplitOptions.None, out ltsplit) != 2)
						{
							throw new Exception(string.Format("Recipe file read text : {0}\nSyntax error", strget));
						}

						dtRecipe_Body_Data[ltsplit[0].Trim()] = ltsplit[1].Trim();
					}
				}
			}
			catch (Exception ex)
			{
				xUtility_Ex_Log._Write(m_xlog, ex, "[GUI.Screen.RecipeMotor.CAN]xRecipe_CAN._Recipe_Read({0}) Fail", strRecipe_File_Name);

				return -1;
			}

			return 1;
		}
	}
}
