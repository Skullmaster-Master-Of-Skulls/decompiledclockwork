using System;
using System.Collections;

namespace System.Web.UI
{
	/// <summary>Defines the metadata attribute that Web server controls use to indicate support for event validation. This class cannot be inherited.</summary>
	// Token: 0x02000303 RID: 771
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class SupportsEventValidationAttribute : Attribute
	{
		// Token: 0x060023B7 RID: 9143 RVA: 0x00074388 File Offset: 0x00072588
		internal static bool SupportsEventValidation(Type type)
		{
			object obj = SupportsEventValidationAttribute._typesSupportsEventValidation[type];
			if (obj != null)
			{
				return (bool)obj;
			}
			object[] customAttributes = type.GetCustomAttributes(typeof(SupportsEventValidationAttribute), false);
			bool flag = customAttributes != null && customAttributes.Length != 0;
			SupportsEventValidationAttribute._typesSupportsEventValidation[type] = flag;
			return flag;
		}

		// Token: 0x04001CC5 RID: 7365
		private static Hashtable _typesSupportsEventValidation = Hashtable.Synchronized(new Hashtable());
	}
}
