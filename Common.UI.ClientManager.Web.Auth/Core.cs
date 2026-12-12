using System;

namespace TechnoPro.Common.UI.ClientManager.Web.Auth
{
	// Token: 0x0200000B RID: 11
	public class Core
	{
		// Token: 0x06000053 RID: 83 RVA: 0x0000485C File Offset: 0x00002A5C
		public static bool ParseBooleanAttribute(string s, bool defaultValue)
		{
			bool flag = string.IsNullOrEmpty(s);
			bool flag2;
			if (flag)
			{
				flag2 = defaultValue;
			}
			else
			{
				bool flag3 = s.Equals("0");
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = s.Equals("1");
					bool flag5;
					flag2 = flag4 || (bool.TryParse(s, out flag5) ? flag5 : defaultValue);
				}
			}
			return flag2;
		}
	}
}
