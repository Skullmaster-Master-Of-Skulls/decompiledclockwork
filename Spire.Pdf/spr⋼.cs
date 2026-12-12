using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020009CB RID: 2507
internal class spr\u22FC
{
	// Token: 0x06004D3A RID: 19770 RVA: 0x003EBA44 File Offset: 0x003EAA44
	static spr\u22FC()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u22FC.ᜀ = new Random();
	}

	// Token: 0x06004D3B RID: 19771 RVA: 0x003EBA8C File Offset: 0x003EAA8C
	public static string ᜀ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return spr\u22FC.ᜀ() + A_0;
	}

	// Token: 0x06004D3C RID: 19772 RVA: 0x003EBAD4 File Offset: 0x003EAAD4
	public static string ᜀ()
	{
		int num = 15;
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num2 = 0;
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0033;
				case 1:
					goto IL_0063;
				case 2:
					if (num2 >= 6)
					{
						num3 = 1;
						continue;
					}
					if (true)
					{
					}
					stringBuilder.Append((char)(spr\u22FC.ᜀ.NextDouble() * 26.0 + 65.0));
					num2++;
					num3 = 0;
					continue;
				case 3:
					goto IL_0033;
				}
				break;
				IL_0033:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num3 = 2;
					break;
				}
			}
		}
		IL_0063:
		stringBuilder.Append(PdfNamedAction.b("Ꚍ", num));
		return stringBuilder.ToString();
	}

	// Token: 0x04003811 RID: 14353
	private static Random ᜀ;
}
