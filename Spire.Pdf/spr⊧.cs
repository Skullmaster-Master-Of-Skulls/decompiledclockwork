using System;

// Token: 0x0200045E RID: 1118
internal class spr\u22A7
{
	// Token: 0x06001CB4 RID: 7348 RVA: 0x0015E360 File Offset: 0x0015D360
	internal static int[] ᜀ(spr\u25CD A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u2450 spr_u;
			for (;;)
			{
				spr_u = new spr\u2450();
				int num = 10;
				for (;;)
				{
					short num3;
					int num4;
					switch (num)
					{
					case 0:
					{
						bool flag = true;
						int num2 = (int)A_0.ᜃ();
						num = 9;
						continue;
					}
					case 1:
						if (num3 >= 184)
						{
							num = 8;
							continue;
						}
						goto IL_021C;
					case 2:
					{
						bool flag = false;
						int num2 = (int)A_0.ᜃ();
						num = 11;
						continue;
					}
					case 3:
						goto IL_01B1;
					case 4:
						goto IL_023C;
					case 5:
						if (num3 == 65)
						{
							num = 0;
							continue;
						}
						num = 3;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B1;
						default:
							if (false)
							{
							}
							num = 23;
							continue;
						}
						break;
					case 7:
						if (num3 == 64)
						{
							num = 2;
							continue;
						}
						num = 5;
						continue;
					case 8:
						if (true)
						{
						}
						num = 21;
						continue;
					case 9:
						goto IL_020B;
					case 10:
						goto IL_015A;
					case 11:
						goto IL_020B;
					case 12:
					{
						bool flag;
						spr_u.ᜂ((int)(flag ? A_0.ᜅ() : A_0.ᜃ()));
						num4++;
						num = 17;
						continue;
					}
					case 13:
						goto IL_0248;
					case 14:
					{
						int num2;
						if (num4 >= num2)
						{
							num = 15;
							continue;
						}
						num = 12;
						continue;
					}
					case 15:
						num = 22;
						continue;
					case 16:
					{
						bool flag = true;
						int num2 = (int)(num3 - 184 + 1);
						num = 19;
						continue;
					}
					case 17:
						goto IL_0248;
					case 18:
					{
						bool flag = false;
						int num2 = (int)(num3 - 176 + 1);
						num = 20;
						continue;
					}
					case 19:
						goto IL_020B;
					case 20:
						goto IL_020B;
					case 21:
						if (num3 <= 191)
						{
							num = 16;
							continue;
						}
						goto IL_021C;
					case 22:
						goto IL_015A;
					case 23:
						if (num3 <= 183)
						{
							num = 18;
							continue;
						}
						goto IL_008B;
					}
					break;
					IL_008B:
					num = 1;
					continue;
					IL_01B1:
					if (num3 >= 176)
					{
						num = 6;
						continue;
					}
					goto IL_008B;
					IL_015A:
					num3 = A_0.ᜃ();
					num = 7;
					continue;
					IL_020B:
					num4 = 0;
					num = 13;
					continue;
					IL_021C:
					A_0.ᜂ().Position -= 1L;
					num = 4;
					continue;
					IL_0248:
					num = 14;
				}
			}
			IL_023C:
			return spr_u.ᜌ();
		}
		}
	}

	// Token: 0x06001CB5 RID: 7349 RVA: 0x0015E62C File Offset: 0x0015D62C
	public static void ᜀ(spr\u24E2 A_0, short[] A_1)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if (num3 >= num4)
					{
						num2 = 6;
						continue;
					}
					A_0.ᜁ((int)A_1[num++]);
					num3++;
					num2 = 3;
					continue;
				case 1:
					goto IL_003D;
				case 2:
					goto IL_00BB;
				case 3:
					goto IL_003D;
				case 4:
					goto IL_00C6;
				case 5:
					return;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C6;
					default:
						if (false)
						{
						}
						goto IL_00BB;
					}
					break;
				}
				break;
				IL_003D:
				num2 = 0;
				continue;
				IL_00C6:
				if (num >= A_1.Length)
				{
					num2 = 5;
					continue;
				}
				num4 = Math.Min(255, A_1.Length - num);
				spr\u22A7.ᜀ(A_0, num4);
				num3 = 0;
				num2 = 1;
				continue;
				IL_00BB:
				num2 = 4;
			}
		}
	}

	// Token: 0x06001CB6 RID: 7350 RVA: 0x0015E714 File Offset: 0x0015D714
	private static void ᜀ(spr\u24E2 A_0, int A_1)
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
		A_0.ᜀ(65);
		A_0.ᜀ((byte)A_1);
	}

	// Token: 0x04001966 RID: 6502
	private const short ᜀ = 64;

	// Token: 0x04001967 RID: 6503
	private const short ᜁ = 65;

	// Token: 0x04001968 RID: 6504
	private const short ᜂ = 176;

	// Token: 0x04001969 RID: 6505
	private const short ᜃ = 183;

	// Token: 0x0400196A RID: 6506
	private const short ᜄ = 184;

	// Token: 0x0400196B RID: 6507
	private const short ᜅ = 191;
}
