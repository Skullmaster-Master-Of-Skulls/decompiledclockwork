using System;
using System.Globalization;

// Token: 0x02000751 RID: 1873
internal static class sprΰ
{
	// Token: 0x06003894 RID: 14484 RVA: 0x002DDF48 File Offset: 0x002DCF48
	public static bool ᜀ(string A_0, string A_1, int A_2)
	{
		string text;
		for (;;)
		{
			text = A_0.ToLower(CultureInfo.InvariantCulture);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return false;
				case 1:
					if (true)
					{
					}
					if (text.Length > A_1.Length)
					{
						num = 0;
						continue;
					}
					num = 2;
					continue;
				case 2:
					goto IL_005C;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005C;
					default:
						goto IL_0092;
					}
					break;
				}
				break;
				IL_005C:
				if (text.Length != A_1.Length)
				{
					goto IL_009C;
				}
				num = 3;
			}
		}
		return false;
		IL_0092:
		if (false)
		{
		}
		return text == A_1;
		IL_009C:
		return text == A_1.Substring(0, A_2);
	}
}
