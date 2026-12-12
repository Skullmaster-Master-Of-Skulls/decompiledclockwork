using System;
using System.Collections;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x020009F2 RID: 2546
[DefaultMember("Item")]
internal class spr\u2461
{
	// Token: 0x06004E53 RID: 20051 RVA: 0x003F3E84 File Offset: 0x003F2E84
	internal spr\u2367 ᜀ(int A_0)
	{
		int num = 12;
		int num2 = 11;
		object obj;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_00C4;
			case 1:
				num3 = 1;
				num2 = 3;
				continue;
			case 2:
				num2 = 12;
				continue;
			case 3:
				goto IL_00C4;
			case 4:
				goto IL_0121;
			case 5:
				if (true)
				{
				}
				if (this.ᜀ[num3] != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0123;
			case 6:
				obj = this.ᜀ[num3];
				num2 = 9;
				continue;
			case 7:
				goto IL_0104;
			case 8:
				if (obj == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0170;
			case 9:
				goto IL_0123;
			case 10:
				if (num3 > A_0)
				{
					num2 = 7;
					continue;
				}
				num2 = 5;
				continue;
			case 11:
				IL_0011:
				break;
			case 12:
				if (A_0 > 48)
				{
					num2 = 4;
					continue;
				}
				obj = this.ᜀ[A_0];
				num2 = 8;
				continue;
			}
			if (A_0 >= 1)
			{
				num2 = 2;
				continue;
			}
			break;
			IL_00C4:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0011;
			default:
				if (false)
				{
				}
				num2 = 10;
				continue;
			}
			IL_0123:
			num3++;
			num2 = 0;
		}
		IL_00B0:
		throw new ArgumentException(PdfNamedAction.b("\ud989\uf88b\uf78dﲏ\uf791뒓ﮕ\ued97\ue999\ue89b뺝슟잡蒣쾥욧誩캫쮭쒯얱톳펵횷骹趻麽ꆿ곁ꃃ\ue6c5ﳇ\uf2c9\ue2cb", num));
		IL_0104:
		goto IL_0170;
		IL_0121:
		goto IL_00B0;
		IL_0170:
		return (spr\u2367)obj;
	}

	// Token: 0x06004E54 RID: 20052 RVA: 0x003F4008 File Offset: 0x003F3008
	internal void ᜀ(int A_0, spr\u2367 A_1)
	{
		int num = 14;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0072;
			case 1:
				num2 = 3;
				continue;
			case 3:
				if (A_0 <= 48)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_008A;
					}
				}
				num2 = 0;
				continue;
			}
			if (A_0 < 1)
			{
				break;
			}
			if (true)
			{
			}
			num2 = 1;
		}
		IL_0049:
		throw new ArgumentException(PdfNamedAction.b("\udf8b揄\ue98fﺑ\uf193뚕\uf597\uef99\uef9b\uea9d肟삡솣蚥쪧쾩\ud8ab\ud9ad햯ힱ\udab3隵覷骹\uddbb킽꒿\ue2c1\uf0c3ﻅ\ue6c7", num));
		IL_0072:
		goto IL_0049;
		IL_008A:
		if (false)
		{
		}
		this.ᜀ[A_0] = A_1;
	}

	// Token: 0x04003874 RID: 14452
	private readonly Hashtable ᜀ = new Hashtable();
}
