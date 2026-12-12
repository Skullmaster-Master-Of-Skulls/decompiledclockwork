using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000065 RID: 101
	internal static class ValidationUtils
	{
		// Token: 0x060005D5 RID: 1493 RVA: 0x0001912C File Offset: 0x0001732C
		public static void ArgumentNotNull(object value, string parameterName)
		{
			if (value == null)
			{
				throw new ArgumentNullException(parameterName);
			}
		}
	}
}
