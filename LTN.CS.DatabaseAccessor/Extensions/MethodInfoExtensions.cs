using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace LTN.CS.DatabaseAccessor.Extensions
{
    public static class MethodInfoExtensions
    {
        public static string GetFullName(this MethodInfo method)
        {
            if (method.DeclaringType == null)
            {
                return $@"{method.Name}";
            }

            return $"{method.DeclaringType.FullName}.{method.Name}";
        }
    }
}
