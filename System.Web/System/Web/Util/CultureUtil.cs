using System;
using System.Globalization;

namespace System.Web.Util
{
	// Token: 0x020001CC RID: 460
	internal static class CultureUtil
	{
		// Token: 0x06001765 RID: 5989 RVA: 0x000495CF File Offset: 0x000477CF
		public static CultureInfo CreateReadOnlyCulture(string cultureName, bool requireSpecific)
		{
			if (requireSpecific)
			{
				return HttpServerUtility.CreateReadOnlySpecificCultureInfo(cultureName);
			}
			return HttpServerUtility.CreateReadOnlyCultureInfo(cultureName);
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x000495E1 File Offset: 0x000477E1
		public static CultureInfo CreateReadOnlyCulture(string[] cultureNames, bool requireSpecific)
		{
			return CultureUtil.ExtractCultureImpl(cultureNames, requireSpecific, AppSettings.MaxAcceptLanguageFallbackCount);
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x000495F0 File Offset: 0x000477F0
		internal static CultureInfo ExtractCultureImpl(string[] cultureNames, bool requireSpecific, int maxCount)
		{
			int num = Math.Min(cultureNames.Length, maxCount) - 1;
			for (int i = 0; i < cultureNames.Length; i++)
			{
				string text = CultureUtil.StripQValue(cultureNames[i]);
				try
				{
					return CultureUtil.CreateReadOnlyCulture(text, requireSpecific);
				}
				catch (CultureNotFoundException)
				{
					if (i == num)
					{
						throw;
					}
				}
			}
			return null;
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x00049648 File Offset: 0x00047848
		private static string StripQValue(string input)
		{
			if (input != null)
			{
				int num = input.IndexOf(';');
				if (num >= 0)
				{
					return input.Substring(0, num);
				}
			}
			return input;
		}
	}
}
