using System;
using System.Collections;

// Token: 0x02000899 RID: 2201
internal class spr\u1DC0 : IComparer
{
	// Token: 0x060043DC RID: 17372 RVA: 0x003657B0 File Offset: 0x003647B0
	private spr\u1DC0()
	{
	}

	// Token: 0x060043DD RID: 17373 RVA: 0x003657C4 File Offset: 0x003647C4
	public int ᜀ(object A_0, object A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_01D9:
				num = 16;
				break;
			default:
				if (false)
				{
				}
				num = 14;
				break;
			}
			int num2;
			int num3;
			int length;
			int length2;
			for (;;)
			{
				int num4;
				int num5;
				switch (num)
				{
				case 0:
					if (num2 <= 122)
					{
						num = 23;
						continue;
					}
					goto IL_0341;
				case 1:
					num = 0;
					continue;
				case 2:
					if (A_0 == null)
					{
						num = 11;
						continue;
					}
					num = 22;
					continue;
				case 3:
					if (num3 != num2)
					{
						num = 27;
						continue;
					}
					goto IL_01A8;
				case 4:
					if (num3 <= 122)
					{
						num = 25;
						continue;
					}
					goto IL_014F;
				case 5:
					num = 30;
					continue;
				case 6:
					if (num2 >= 97)
					{
						num = 1;
						continue;
					}
					goto IL_0341;
				case 7:
					goto IL_014F;
				case 8:
					if (num3 != num2)
					{
						num = 20;
						continue;
					}
					goto IL_01A8;
				case 9:
				{
					if (num4 >= length)
					{
						goto IL_01D9;
					}
					string text;
					num3 = (int)text[num5];
					string text2;
					num2 = (int)text2[num4];
					num = 17;
					continue;
				}
				case 10:
					goto IL_0125;
				case 11:
					return -1;
				case 12:
					num = 9;
					continue;
				case 13:
					goto IL_0125;
				case 15:
					if (num5 < length2)
					{
						if (true)
						{
						}
						num = 12;
						continue;
					}
					goto IL_0394;
				case 16:
					goto IL_01E5;
				case 17:
					if ((num3 | num2) <= 127)
					{
						num = 5;
						continue;
					}
					num = 3;
					continue;
				case 18:
					if (num3 != num2)
					{
						num = 19;
						continue;
					}
					goto IL_01A8;
				case 19:
					goto IL_0362;
				case 20:
					num3 = (int)spr\u17C6.ᜁ((char)num3);
					num2 = (int)spr\u17C6.ᜁ((char)num2);
					num = 28;
					continue;
				case 21:
					return 1;
				case 22:
				{
					if (A_1 == null)
					{
						num = 21;
						continue;
					}
					string text = (string)A_0;
					string text2 = (string)A_1;
					length2 = text.Length;
					length = text2.Length;
					num5 = 0;
					num4 = 0;
					num = 13;
					continue;
				}
				case 23:
					num2 ^= 32;
					num = 24;
					continue;
				case 24:
					goto IL_0341;
				case 25:
					num3 ^= 32;
					num = 7;
					continue;
				case 26:
					return 0;
				case 27:
					num3 = (int)spr\u17C6.ᜂ((char)num3);
					num2 = (int)spr\u17C6.ᜂ((char)num2);
					num = 8;
					continue;
				case 28:
					if (num3 != num2)
					{
						num = 31;
						continue;
					}
					goto IL_01A8;
				case 29:
					num = 4;
					continue;
				case 30:
					if (num3 >= 97)
					{
						num = 29;
						continue;
					}
					goto IL_014F;
				case 31:
					goto IL_02CA;
				}
				if (A_0 == A_1)
				{
					num = 26;
					continue;
				}
				num = 2;
				continue;
				IL_0125:
				num = 15;
				continue;
				IL_014F:
				num = 6;
				continue;
				IL_01A8:
				num5++;
				num4++;
				num = 10;
				continue;
				IL_0341:
				num = 18;
			}
			return 0;
			IL_01E5:
			goto IL_0394;
			IL_02CA:
			return num3 - num2;
			IL_0362:
			return num3 - num2;
			IL_0394:
			return length2 - length;
		}
		}
	}

	// Token: 0x060043DE RID: 17374 RVA: 0x00365B68 File Offset: 0x00364B68
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1DC0()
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
		spr\u1DC0.ᜀ = new spr\u1DC0();
	}

	// Token: 0x040030DD RID: 12509
	public static readonly IComparer ᜀ;
}
