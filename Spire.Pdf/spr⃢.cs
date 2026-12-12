using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x020003F7 RID: 1015
internal class spr\u20E2
{
	// Token: 0x060019AB RID: 6571 RVA: 0x0014A224 File Offset: 0x00149224
	internal static double ᜁ(ArrayList A_0, out int A_1)
	{
		double num;
		for (;;)
		{
			spr\u20E2.ᜂ(A_0);
			A_1 = -1;
			num = double.NegativeInfinity;
			int num2 = 0;
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0043;
				case 1:
					if ((double)A_0[num2] > num)
					{
						num3 = 6;
						continue;
					}
					goto IL_0043;
				case 2:
					goto IL_0097;
				case 3:
					goto IL_0097;
				case 4:
					if (num2 >= A_0.Count)
					{
						goto IL_00AB;
					}
					num3 = 1;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AB;
					}
					goto Block_2;
				case 6:
					num = (double)A_0[num2];
					A_1 = num2;
					num3 = 0;
					continue;
				}
				break;
				IL_0043:
				num2++;
				if (true)
				{
				}
				num3 = 3;
				continue;
				IL_0097:
				num3 = 4;
				continue;
				IL_00AB:
				num3 = 5;
			}
		}
		Block_2:
		if (false)
		{
		}
		return num;
	}

	// Token: 0x060019AC RID: 6572 RVA: 0x0014A310 File Offset: 0x00149310
	internal static void ᜂ(ArrayList A_0)
	{
		int num = 11;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0086;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 3:
				if (A_0.Count == 0)
				{
					num2 = 0;
					continue;
				}
				return;
			}
			if (A_0 == null)
			{
				break;
			}
			if (true)
			{
			}
			num2 = 1;
		}
		IL_003E:
		throw new ArgumentException(PdfNamedAction.b("ꦈ캊\ue08cﾎ\ue590\uea92떔\uf896ﮘ\ue89a\uf89c\ued9e힠슢톤캦욨얪\udeac辮잰횲횴쎶횸즺鎼", num));
		IL_0086:
		goto IL_003E;
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x0014A3B0 File Offset: 0x001493B0
	internal static double ᜁ(ArrayList A_0)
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
		int num;
		return spr\u20E2.ᜁ(A_0, out num);
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x0014A3F4 File Offset: 0x001493F4
	internal static double ᜀ(ArrayList A_0)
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
		int num;
		return spr\u20E2.ᜀ(A_0, out num);
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x0014A438 File Offset: 0x00149438
	internal static double ᜀ(ArrayList A_0, out int A_1)
	{
		double num;
		for (;;)
		{
			spr\u20E2.ᜂ(A_0);
			A_1 = -1;
			num = double.PositiveInfinity;
			int num2 = 0;
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num = (double)A_0[num2];
					A_1 = num2;
					num3 = 6;
					continue;
				case 1:
					goto IL_008F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AB;
					}
					goto Block_2;
				case 3:
					goto IL_008F;
				case 4:
					if (num2 >= A_0.Count)
					{
						goto IL_00AB;
					}
					num3 = 5;
					continue;
				case 5:
					if ((double)A_0[num2] < num)
					{
						num3 = 0;
						continue;
					}
					goto IL_0043;
				case 6:
					goto IL_0043;
				}
				break;
				IL_0043:
				num2++;
				num3 = 3;
				continue;
				IL_008F:
				if (true)
				{
				}
				num3 = 4;
				continue;
				IL_00AB:
				num3 = 2;
			}
		}
		Block_2:
		if (false)
		{
		}
		return num;
	}

	// Token: 0x060019B0 RID: 6576 RVA: 0x0014A524 File Offset: 0x00149524
	internal static double ᜀ(double[] A_0, out int A_1)
	{
		double num;
		for (;;)
		{
			A_1 = -1;
			num = double.PositiveInfinity;
			int num2 = 0;
			int num3 = 6;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (A_0[num2] < num)
					{
						num3 = 4;
						continue;
					}
					goto IL_003D;
				case 1:
					goto IL_007C;
				case 2:
					if (num2 >= A_0.Length)
					{
						goto IL_008D;
					}
					num3 = 0;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008D;
					}
					goto Block_2;
				case 4:
					num = A_0[num2];
					A_1 = num2;
					num3 = 5;
					continue;
				case 5:
					goto IL_003D;
				case 6:
					goto IL_007C;
				}
				break;
				IL_003D:
				num2++;
				if (true)
				{
				}
				num3 = 1;
				continue;
				IL_007C:
				num3 = 2;
				continue;
				IL_008D:
				num3 = 3;
			}
		}
		Block_2:
		if (false)
		{
		}
		return num;
	}
}
