using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Text;
using System.Threading.Tasks;
using EF.Log;

namespace GUI.Screen.RecipeMotor.CAN
{
	internal class xCommon
	{
		public static string	Make_Log_Msg(string strFormat, params object[] aoArgs)
		{
			try
			{
				System.Diagnostics.StackFrame sf = new System.Diagnostics.StackFrame(1, true);
				string	tmpComp = string.Empty;
				int		nLine	= 0;

				if (sf != null)
				{
					nLine	= sf.GetFileLineNumber();

					if (string.IsNullOrEmpty(sf.GetFileName()) == false)
					{
						string[] fn = sf.GetFileName().Split(new char[] { '\\' });

						if (fn.Count() > 0)			tmpComp = fn[fn.Count() - 1];
						else						tmpComp = string.Format("{0}.{1}", sf.GetMethod().ReflectedType.Name, sf.GetMethod().Name);
					}
					else
					{
						tmpComp = string.Format("{0}.{1}", sf.GetMethod().ReflectedType.Name, sf.GetMethod().Name);
					}
				}
				
				return string.Format("[GUI.Screen.RecipeMotor.CAN]{0}{1}", tmpComp, string.Format(strFormat, aoArgs));
			}
			catch (Exception ex)
			{
				return string.Format(strFormat, aoArgs);
			}
		}

		public static List<Control> GetAllControls(Control parent)
		{
			List<Control> controlList = new List<Control>();

			foreach (Control control in parent.Controls)
			{
				controlList.Add(control);
				controlList.AddRange(GetAllControls(control)); // 자식 컨트롤 탐색
			}

			return controlList;
		}
	}
}
