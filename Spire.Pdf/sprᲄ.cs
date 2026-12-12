using System;
using System.Globalization;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020009C8 RID: 2504
internal class sprᲄ
{
	// Token: 0x06004D29 RID: 19753 RVA: 0x003EB174 File Offset: 0x003EA174
	public static bool ᜀ(byte[] A_0, int A_1)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 2:
					goto IL_0083;
				case 3:
					if (A_1 + 1 <= A_0.Length - 1)
					{
						num = 2;
						continue;
					}
					return false;
				}
				if (A_0[A_1] != 45)
				{
					goto IL_0055;
				}
				if (true)
				{
				}
				num = 1;
			}
		}
		IL_0055:
		return sprᲄ.ᜀ(A_0[A_1]);
		IL_0083:
		return sprᲄ.ᜀ(A_0[A_1 + 1]);
	}

	// Token: 0x06004D2A RID: 19754 RVA: 0x003EB214 File Offset: 0x003EA214
	public static string ᜁ(string A_0)
	{
		int num = 19;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return A_0.Replace(PdfNamedAction.b("뾐", num), CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator).Replace(PdfNamedAction.b("붐", num), CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator);
	}

	// Token: 0x06004D2B RID: 19755 RVA: 0x003EB2A0 File Offset: 0x003EA2A0
	public static double ᜀ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		double minValue = double.MinValue;
		double.TryParse(sprᲄ.ᜁ(A_0.ToString()), NumberStyles.Float, CultureInfo.InvariantCulture, out minValue);
		return minValue;
	}

	// Token: 0x06004D2C RID: 19756 RVA: 0x003EB304 File Offset: 0x003EA304
	private static bool ᜀ(byte A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		string @string = Encoding.ASCII.GetString(new byte[] { A_0 });
		double num;
		return double.TryParse(@string, out num);
	}
}
