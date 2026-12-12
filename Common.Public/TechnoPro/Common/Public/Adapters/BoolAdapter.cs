using System;

namespace TechnoPro.Common.Public.Adapters
{
	// Token: 0x020005E8 RID: 1512
	public static class BoolAdapter
	{
		// Token: 0x060030C4 RID: 12484 RVA: 0x00042640 File Offset: 0x00040840
		public static bool? ConvertStringToBool(this string s)
		{
			bool flag = string.IsNullOrEmpty(s);
			bool? flag2;
			if (flag)
			{
				flag2 = null;
			}
			else
			{
				bool flag4;
				bool flag3 = !bool.TryParse(s, out flag4);
				if (flag3)
				{
					flag2 = null;
				}
				else
				{
					flag2 = new bool?(flag4);
				}
			}
			return flag2;
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x0004268C File Offset: 0x0004088C
		public static bool ConvertStringToBool(this string s, bool defaultValue)
		{
			return s.ConvertStringToBool() ?? defaultValue;
		}
	}
}
