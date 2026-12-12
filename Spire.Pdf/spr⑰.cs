using System;
using System.Collections;

// Token: 0x02000C8F RID: 3215
internal class spr\u2470 : IComparer
{
	// Token: 0x060063F1 RID: 25585 RVA: 0x004F4858 File Offset: 0x004F3858
	static spr\u2470()
	{
		for (;;)
		{
			IL_0034:
			if (true)
			{
			}
			spr\u2470.ᜀ = new spr\u2470();
			spr\u2470.ᜁ = new Hashtable();
			spr\u2470.ᜂ = new int[]
			{
				33, 34, 35, 36, 37, 38, 40, 41, 42, 44,
				46, 47, 58, 59, 63, 64, 91, 92, 39, 45,
				93, 94, 95, 96, 123, 124, 125, 126, 43, 60,
				61, 62
			};
			int[] array = spr\u2470.ᜂ;
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0083;
					case 1:
						goto IL_00D3;
					case 2:
					{
						if (num >= array.Length)
						{
							num2 = 3;
							continue;
						}
						int num3 = array[num];
						spr\u2470.ᜁ.Add(num3, spr\u2470.ᜁ.Count);
						num++;
						num2 = 1;
						continue;
					}
					case 3:
						return;
					}
					goto IL_0034;
				}
				IL_0083:
				num2 = 2;
				continue;
				IL_00D3:
				goto IL_0083;
			}
		}
	}

	// Token: 0x060063F2 RID: 25586 RVA: 0x004F493C File Offset: 0x004F393C
	private spr\u2470()
	{
	}

	// Token: 0x060063F3 RID: 25587 RVA: 0x004F4950 File Offset: 0x004F3950
	public int ᜀ(object A_0, object A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			int length;
			int num3;
			int num4;
			int length2;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2 >= length)
					{
						goto IL_01B3;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0092;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				}
				case 1:
					goto IL_00CB;
				case 2:
				{
					if (num3 != num4)
					{
						num = 3;
						continue;
					}
					int num2;
					num2++;
					int num5;
					num5++;
					num = 11;
					continue;
				}
				case 3:
					goto IL_018E;
				case 4:
					goto IL_014C;
				case 6:
					if (true)
					{
					}
					if (A_0 == null)
					{
						num = 9;
						continue;
					}
					num = 8;
					continue;
				case 7:
					num = 12;
					continue;
				case 8:
				{
					if (A_1 == null)
					{
						num = 13;
						continue;
					}
					string text = (string)A_0;
					string text2 = (string)A_1;
					length = text.Length;
					length2 = text2.Length;
					int num2 = 0;
					int num5 = 0;
					goto IL_0092;
				}
				case 9:
					return -1;
				case 10:
					return 0;
				case 11:
					goto IL_00CB;
				case 12:
				{
					int num5;
					if (num5 >= length2)
					{
						num = 4;
						continue;
					}
					int num2;
					string text;
					num3 = spr\u2470.ᜀ(text[num2]);
					string text2;
					num4 = spr\u2470.ᜀ(text2[num5]);
					num = 2;
					continue;
				}
				case 13:
					return 1;
				}
				if (A_0 == A_1)
				{
					num = 10;
					continue;
				}
				num = 6;
				continue;
				IL_0092:
				num = 1;
				continue;
				IL_00CB:
				num = 0;
			}
			return 0;
			IL_014C:
			goto IL_01B3;
			IL_018E:
			return num3 - num4;
			IL_01B3:
			return length - length2;
		}
		}
	}

	// Token: 0x060063F4 RID: 25588 RVA: 0x004F4B14 File Offset: 0x004F3B14
	private static int ᜀ(char A_0)
	{
		int num = 3;
		object obj;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0030;
			case 1:
				goto IL_0090;
			case 2:
				if (obj == null)
				{
					return 0;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0030;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			if (!char.IsLetterOrDigit(A_0))
			{
				num = 0;
				continue;
			}
			goto IL_0092;
			IL_0030:
			obj = spr\u2470.ᜁ[(int)A_0];
			num = 2;
		}
		return 0;
		IL_0090:
		return (int)obj;
		IL_0092:
		return (int)(char.ToLower(A_0) - '0') + spr\u2470.ᜁ.Count;
	}

	// Token: 0x040044D2 RID: 17618
	public static readonly IComparer ᜀ;

	// Token: 0x040044D3 RID: 17619
	private static readonly Hashtable ᜁ;

	// Token: 0x040044D4 RID: 17620
	private static readonly int[] ᜂ;
}
