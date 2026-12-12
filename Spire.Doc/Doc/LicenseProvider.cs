using System;

namespace Spire.Doc
{
	// Token: 0x020000DB RID: 219
	public class LicenseProvider
	{
		// Token: 0x06000293 RID: 659 RVA: 0x0001B7D0 File Offset: 0x0001A7D0
		public static void Register(string userName, string code)
		{
			try
			{
				int num = 3;
				for (;;)
				{
					string text;
					string text2;
					switch (num)
					{
					case 0:
						if (code != null)
						{
							num = 5;
							continue;
						}
						num = 6;
						continue;
					case 1:
						text = "";
						goto IL_0099;
					case 2:
						num = 7;
						continue;
					case 4:
						goto IL_00C9;
					case 5:
						num = 8;
						continue;
					case 6:
						goto IL_005C;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005C;
						default:
							if (false)
							{
							}
							text = userName;
							goto IL_0099;
						}
						break;
					case 8:
						if (true)
						{
						}
						text2 = code;
						goto IL_00B9;
					}
					if (userName != null)
					{
						num = 2;
						continue;
					}
					num = 1;
					continue;
					IL_0099:
					spr\u2543.ᜀ = text;
					num = 0;
					continue;
					IL_00B9:
					spr\u2543.ᜁ = text2;
					num = 4;
					continue;
					IL_005C:
					text2 = "";
					goto IL_00B9;
				}
				IL_00C9:;
			}
			catch
			{
			}
		}
	}
}
