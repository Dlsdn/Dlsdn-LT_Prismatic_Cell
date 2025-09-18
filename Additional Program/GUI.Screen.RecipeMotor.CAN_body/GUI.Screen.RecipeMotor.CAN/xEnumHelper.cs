using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Reflection;
using System.ComponentModel;

namespace SEQ
{
	public static class xEnumHelper
    {
        public static string GetDescription(Enum en)
        {

            Type type = en.GetType();
            MemberInfo[] memInfo = type.GetMember(en.ToString());

            if (memInfo != null && memInfo.Length > 0)
            {
                //해당 text 값을 배열로 추출해 옵니다.
                object[] attrs = memInfo[0].GetCustomAttributes(typeof(DefaultValueAttribute), false);

                if (attrs != null && attrs.Length > 0)
                {
                    return ((DefaultValueAttribute)attrs[0]).Value.ToString();
                }
            }
            return en.ToString();
        }

        public static string GetCategory(Enum en)
        {
            Type type = en.GetType();
            MemberInfo[] memInfo = type.GetMember(en.ToString());

            if (memInfo != null && memInfo.Length > 0)
            {
                //해당 text 값을 배열로 추출해 옵니다.
                object[] attrs = memInfo[0].GetCustomAttributes(typeof(DefaultValueAttribute), false);

                if (attrs != null && attrs.Length > 0)
                {
                    return ((DefaultValueAttribute)attrs[0]).Value.ToString();
                }
            }
            return en.ToString();
        }

        public static object GetDefaultValue(Enum en)
        {
            Type type = en.GetType();
            MemberInfo[] memInfo = type.GetMember(en.ToString());

            if (memInfo != null && memInfo.Length > 0)
            {
                //해당 값을 배열로 추출해 옵니다.
                object[] attrs = memInfo[0].GetCustomAttributes(typeof(DefaultValueAttribute), false);

                if (attrs != null && attrs.Length > 0)
                {
                    return ((DefaultValueAttribute)attrs[0]).Value;
                }
            }
            return en.ToString();
        }

        public static T GetValueFromDescription<T>(string description)
        {
            var type = typeof(T);
            if (!type.IsEnum) throw new InvalidOperationException();
            foreach (var field in type.GetFields())
            {
                var attribute = Attribute.GetCustomAttribute(field,
                    typeof(DefaultValueAttribute)) as DefaultValueAttribute;
                if (attribute != null)
                {
                    if (attribute.Value.ToString() == description)
                        return (T)field.GetValue(null);
                }
                else
                {
                    if (field.Name == description)
                        return (T)field.GetValue(null);
                }
            }
            throw new ArgumentException("Not found.", description);
            // or return default(T);
        }

    }
}
