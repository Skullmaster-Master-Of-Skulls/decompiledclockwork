using System;

namespace Spire.Xls
{
	// Token: 0x02000049 RID: 73
	public class LicenseProvider
	{
		// Token: 0x06000501 RID: 1281 RVA: 0x00029740 File Offset: 0x00028740
		public static void Register(string userName, string code)
		{
			try
			{
				int num = 4;
				for (;;)
				{
					string text;
					string text2;
					switch (num)
					{
					case 0:
						text = userName;
						goto IL_009C;
					case 1:
						if (code != null)
						{
							num = 8;
							continue;
						}
						num = 6;
						continue;
					case 2:
						goto IL_008E;
					case 3:
						text = "";
						goto IL_009C;
					case 5:
						goto IL_00CC;
					case 6:
						text2 = "";
						goto IL_00BC;
					case 7:
						text2 = code;
						goto IL_00BC;
					case 8:
						num = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_008E:
						num = 0;
						continue;
					default:
						if (false)
						{
						}
						if (userName != null)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						num = 3;
						continue;
					}
					IL_009C:
					spr\u2067.ᜁ = text;
					num = 1;
					continue;
					IL_00BC:
					spr\u2067.ᜂ = text2;
					num = 5;
				}
				IL_00CC:;
			}
			catch
			{
			}
		}
	}
}
