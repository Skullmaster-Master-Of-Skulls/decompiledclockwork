using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000629 RID: 1577
	internal static class ValueProviderUtil
	{
		// Token: 0x06004ECE RID: 20174 RVA: 0x0011217E File Offset: 0x0011037E
		public static string CreateSubPropertyName(string prefix, string propertyName)
		{
			if (string.IsNullOrEmpty(prefix))
			{
				return propertyName;
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				return prefix;
			}
			return prefix + "." + propertyName;
		}
	}
}
