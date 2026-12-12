using System;
using System.Collections.Generic;
using System.ComponentModel;
using Spire.License;
using Spire.Pdf.Actions;

// Token: 0x02000585 RID: 1413
internal class spr\u20FA
{
	// Token: 0x06002777 RID: 10103 RVA: 0x001E3468 File Offset: 0x001E2468
	static spr\u20FA()
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u20FA.ᜀ = new List<string>
		{
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ햌쎎슐", num),
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ햌쎎슐붒슔\ue796ﾘ", num),
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ즌\ue08e\uf290", num),
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ즌\ue08e\uf290붒슔\ue796ﾘ", num),
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ\udd8c\ueb8e\uf790얒ﲔ\uf296\uee98ﺚ\uef9c놞\uf6a0펢쎤", num),
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ\udd8c\ueb8e\uf790얒ﲔ\uf296\uee98ﺚ\uef9c놞\ue7a0첢\ud7a4쪦\udaa8", num),
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ\udd8c\ueb8e\uf790얒ﲔ\uf296\uee98ﺚ\uef9c놞\uf2a0\uefa2", num),
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ즌\ue08e\uf290얒ﲔ\uf296\uee98ﺚ\uef9c놞\uf6a0펢쎤", num),
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ즌\ue08e\uf290얒ﲔ\uf296\uee98ﺚ\uef9c놞\ue7a0첢\ud7a4쪦\udaa8", num),
			PdfNamedAction.b("튀\uf382\uec84\uf586\uec88ꖊ즌\ue08e\uf290얒ﲔ\uf296\uee98ﺚ\uef9c놞\uf2a0\uefa2", num)
		};
	}

	// Token: 0x06002778 RID: 10104 RVA: 0x001E3580 File Offset: 0x001E2580
	internal static bool ᜀ(InternalLicense A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 9;
			for (;;)
			{
				bool flag;
				switch (num)
				{
				case 0:
					goto IL_00FD;
				case 1:
					goto IL_00B7;
				case 2:
					num = 8;
					continue;
				case 3:
					goto IL_017E;
				case 4:
					num = 6;
					continue;
				case 5:
					goto IL_00FD;
				case 6:
					if (A_0.AssemblyList != null)
					{
						num = 11;
						continue;
					}
					return false;
				case 7:
				{
					string text;
					if (spr\u20FA.ᜀ.Contains(text))
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					int num2;
					num2++;
					num = 0;
					continue;
				}
				case 8:
					if ((A_0.LicenseType & LicenseType.Runtime) == LicenseType.Runtime)
					{
						num = 4;
						continue;
					}
					return false;
				case 10:
				{
					int num2;
					string[] assemblyList;
					if (num2 >= assemblyList.Length)
					{
						num = 12;
						continue;
					}
					string text = assemblyList[num2];
					num = 7;
					continue;
				}
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B7;
					default:
						if (false)
						{
						}
						num = 13;
						continue;
					}
					break;
				case 12:
					return false;
				case 13:
				{
					if (A_0.AssemblyList.Length == 0)
					{
						num = 3;
						continue;
					}
					string[] assemblyList = A_0.AssemblyList;
					int num2 = 0;
					num = 5;
					continue;
				}
				case 14:
					return flag;
				}
				if (A_0 != null)
				{
					num = 2;
					continue;
				}
				return false;
				IL_00B7:
				flag = true;
				num = 14;
				continue;
				IL_00FD:
				num = 10;
			}
			return false;
			IL_017E:
			return false;
		}
		}
	}

	// Token: 0x06002779 RID: 10105 RVA: 0x001E3728 File Offset: 0x001E2728
	internal static LicenseType ᜀ(License A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003D;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 1:
				return LicenseType.Demo;
			case 2:
				if (((LicenseInfo)A_0).IsUpdateRightExpired)
				{
					num = 7;
					continue;
				}
				goto IL_003D;
			case 3:
				if (A_0.GetType() == typeof(LicenseInfo))
				{
					num = 0;
					continue;
				}
				return LicenseType.None;
			case 5:
				if (((LicenseInfo)A_0).Type != LicenseType.Runtime)
				{
					num = 1;
					continue;
				}
				return LicenseType.Runtime;
			case 6:
				num = 3;
				continue;
			case 7:
				goto IL_00DF;
			}
			if (A_0 != null)
			{
				num = 6;
				continue;
			}
			return LicenseType.None;
			IL_003D:
			num = 5;
		}
		return LicenseType.Demo;
		IL_00DF:
		return LicenseType.None;
	}

	// Token: 0x04001FB1 RID: 8113
	private static List<string> ᜀ;
}
