using System;
using System.Text.RegularExpressions;

namespace System.Web.Util
{
	// Token: 0x020001C8 RID: 456
	internal class RegexUtil
	{
		// Token: 0x0600174F RID: 5967 RVA: 0x00049220 File Offset: 0x00047420
		public static bool IsMatch(string stringToMatch, string pattern, RegexOptions regOption, int? timeoutInMillsec)
		{
			int regexTimeout = RegexUtil.GetRegexTimeout(timeoutInMillsec);
			if (regexTimeout > 0 || timeoutInMillsec != null)
			{
				return Regex.IsMatch(stringToMatch, pattern, regOption, TimeSpan.FromMilliseconds((double)regexTimeout));
			}
			return Regex.IsMatch(stringToMatch, pattern, regOption);
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0004925C File Offset: 0x0004745C
		public static Match Match(string stringToMatch, string pattern, RegexOptions regOption, int? timeoutInMillsec)
		{
			int regexTimeout = RegexUtil.GetRegexTimeout(timeoutInMillsec);
			if (regexTimeout > 0 || timeoutInMillsec != null)
			{
				return Regex.Match(stringToMatch, pattern, regOption, TimeSpan.FromMilliseconds((double)regexTimeout));
			}
			return Regex.Match(stringToMatch, pattern, regOption);
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x00049298 File Offset: 0x00047498
		public static Regex CreateRegex(string pattern, RegexOptions option, int? timeoutInMillsec)
		{
			int regexTimeout = RegexUtil.GetRegexTimeout(timeoutInMillsec);
			if (regexTimeout > 0 || timeoutInMillsec != null)
			{
				return new Regex(pattern, option, TimeSpan.FromMilliseconds((double)regexTimeout));
			}
			return new Regex(pattern, option);
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x000492D0 File Offset: 0x000474D0
		internal static Regex CreateRegex(string pattern, RegexOptions option)
		{
			return RegexUtil.CreateRegex(pattern, option, null);
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001753 RID: 5971 RVA: 0x000492F0 File Offset: 0x000474F0
		private static bool IsRegexTimeoutSetInAppDomain
		{
			get
			{
				if (RegexUtil._isRegexTimeoutSetInAppDomain == null)
				{
					bool flag = false;
					try
					{
						flag = AppDomain.CurrentDomain.GetData("REGEX_DEFAULT_MATCH_TIMEOUT") != null;
					}
					catch
					{
					}
					RegexUtil._isRegexTimeoutSetInAppDomain = new bool?(flag);
				}
				return RegexUtil._isRegexTimeoutSetInAppDomain.Value;
			}
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x00049348 File Offset: 0x00047548
		private static int GetRegexTimeout(int? timeoutInMillsec)
		{
			int num = -1;
			if (timeoutInMillsec != null)
			{
				num = timeoutInMillsec.Value;
			}
			else if (!RegexUtil.IsRegexTimeoutSetInAppDomain && BinaryCompatibility.Current.TargetsAtLeastFramework461)
			{
				num = 2000;
			}
			return num;
		}

		// Token: 0x04001701 RID: 5889
		private static bool? _isRegexTimeoutSetInAppDomain;
	}
}
