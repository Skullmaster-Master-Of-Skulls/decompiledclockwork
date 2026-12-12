using System;
using Spire.Pdf.Actions;

// Token: 0x020007C6 RID: 1990
internal class spr\u25FB
{
	// Token: 0x06003D4C RID: 15692 RVA: 0x00321994 File Offset: 0x00320994
	internal static double[] ᜁ(double[] A_0)
	{
		double[] array;
		for (;;)
		{
			spr\u25FB.ᜀ(A_0);
			array = null;
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2 >= A_0.Length)
					{
						num = 5;
						continue;
					}
					array[num2 - 1] = A_0[num2] - A_0[num2 - 1];
					num2++;
					num = 2;
					continue;
				}
				case 1:
					goto IL_004B;
				case 2:
					goto IL_004B;
				case 3:
				{
					array = new double[A_0.Length - 1];
					int num2 = 1;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				case 4:
					if (A_0.Length > 1)
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					return array;
				case 5:
					return array;
				}
				break;
				IL_004B:
				num = 0;
			}
		}
		return array;
	}

	// Token: 0x06003D4D RID: 15693 RVA: 0x00321A64 File Offset: 0x00320A64
	private static void ᜀ(double[] A_0)
	{
		int num = 11;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				if (A_0.Length == 0)
				{
					num2 = 2;
					continue;
				}
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					goto IL_0087;
				}
				break;
			}
			goto IL_0029;
			IL_002C:
			if (true)
			{
			}
			num2 = 0;
			continue;
			IL_0029:
			if (A_0 != null)
			{
				goto IL_002C;
			}
			break;
		}
		IL_003E:
		throw new ArgumentException(PdfNamedAction.b("ꦈ캊\ue08cﾎ\ue590\uea92떔\uf896ﮘ\ue89a\uf89c\ued9e힠슢톤캦욨얪\udeac辮잰횲횴쎶횸즺鎼", num));
		IL_0087:
		if (false)
		{
		}
		goto IL_003E;
	}
}
