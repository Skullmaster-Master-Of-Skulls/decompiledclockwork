using System;
using Spire.Pdf.Actions;

// Token: 0x02000A13 RID: 2579
internal class sprḳ
{
	// Token: 0x06004FB7 RID: 20407 RVA: 0x00403BEC File Offset: 0x00402BEC
	static sprḳ()
	{
		int num = 2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			sprḳ.ᜀ = 15;
			try
			{
				for (;;)
				{
					byte[] array = new byte[288];
					int num2 = 0;
					int num3 = 7;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_011C;
						case 1:
							num3 = 9;
							continue;
						case 2:
							if (num2 >= 256)
							{
								num3 = 14;
								continue;
							}
							array[num2++] = 9;
							num3 = 4;
							continue;
						case 3:
							if (num2 >= 144)
							{
								num3 = 20;
								continue;
							}
							array[num2++] = 8;
							num3 = 12;
							continue;
						case 4:
							goto IL_01CF;
						case 5:
							goto IL_011C;
						case 6:
							if (num2 >= 32)
							{
								num3 = 8;
								continue;
							}
							array[num2++] = 5;
							num3 = 0;
							continue;
						case 7:
							goto IL_00E4;
						case 8:
							sprḳ.ᜃ = new sprḳ(array);
							num3 = 16;
							continue;
						case 9:
							goto IL_0184;
						case 10:
							goto IL_01CF;
						case 11:
							sprḳ.ᜂ = new sprḳ(array);
							array = new byte[32];
							num2 = 0;
							num3 = 5;
							continue;
						case 12:
							goto IL_00E4;
						case 13:
							goto IL_013C;
						case 14:
							num3 = 18;
							continue;
						case 15:
							if (num2 >= 288)
							{
								num3 = 11;
								continue;
							}
							array[num2++] = 8;
							num3 = 17;
							continue;
						case 16:
							goto IL_0230;
						case 17:
							goto IL_0184;
						case 18:
							goto IL_013C;
						case 19:
							if (num2 >= 280)
							{
								num3 = 1;
								continue;
							}
							array[num2++] = 7;
							num3 = 13;
							continue;
						case 20:
							num3 = 10;
							continue;
						}
						break;
						IL_00E4:
						num3 = 3;
						continue;
						IL_011C:
						num3 = 6;
						continue;
						IL_013C:
						num3 = 19;
						continue;
						IL_0184:
						num3 = 15;
						continue;
						IL_01CF:
						num3 = 2;
					}
				}
				IL_0230:;
			}
			catch (Exception ex)
			{
				throw new Exception(PdfNamedAction.b("쑿\ue781\ue783\ue985\ue587憎ﺋ\ueb8d\ue38f\ue191ﮓ\ue495킗\uef99瀞\uf89d춟쎡쪣\uf2a5\udaa7쾩즫钭邯풱\uddb3캵\uddb7\udeb9鲻쪽늿ꟁꇃ뗅\ue8c7귉꧋ꃍ뗏ꃑ뗓ꋕ뇗뗙닛ﻝ蛟菡跣諥跧軩", num), ex);
			}
			break;
		}
	}

	// Token: 0x06004FB8 RID: 20408 RVA: 0x00403E68 File Offset: 0x00402E68
	public sprḳ(byte[] A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x06004FB9 RID: 20409 RVA: 0x00403E84 File Offset: 0x00402E84
	private int ᜀ(int[] A_0, int[] A_1, byte[] A_2, out int A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				IL_006B:
				num = 0;
				A_3 = 512;
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						int num5;
						switch (num3)
						{
						case 0:
							return num;
						case 1:
							goto IL_01B7;
						case 2:
							goto IL_0191;
						case 3:
						{
							int num4;
							A_0[num4]++;
							num3 = 1;
							continue;
						}
						case 4:
						{
							int num4;
							if (num4 > 0)
							{
								num3 = 3;
								continue;
							}
							goto IL_01B7;
						}
						case 5:
							if (num5 >= 10)
							{
								num3 = 8;
								continue;
							}
							goto IL_0104;
						case 6:
							if (num5 > sprḳ.ᜀ)
							{
								num3 = 0;
								continue;
							}
							A_1[num5] = num;
							num += A_0[num5] << 16 - num5;
							num3 = 5;
							continue;
						case 7:
							goto IL_0104;
						case 8:
						{
							int num6 = A_1[num5] & 130944;
							int num7 = num & 130944;
							A_3 += num7 - num6 >> 16 - num5;
							num3 = 7;
							continue;
						}
						case 9:
						{
							if (num2 >= A_2.Length)
							{
								num3 = 10;
								continue;
							}
							int num4 = (int)A_2[num2];
							num3 = 4;
							continue;
						}
						case 10:
							num5 = 1;
							if (true)
							{
							}
							num3 = 13;
							continue;
						case 11:
							goto IL_0191;
						case 12:
							goto IL_016F;
						case 13:
							goto IL_016F;
						}
						goto IL_006B;
						IL_0104:
						num5++;
						num3 = 12;
						continue;
						IL_016F:
						num3 = 6;
						continue;
						IL_01B7:
						num2++;
						num3 = 11;
						continue;
					}
					}
					IL_0191:
					num3 = 9;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06004FBA RID: 20410 RVA: 0x0040405C File Offset: 0x0040305C
	private short[] ᜀ(int[] A_0, int[] A_1, byte[] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			short[] array;
			for (;;)
			{
				array = new short[A_4];
				int num = 512;
				int num2 = 128;
				int num3 = sprḳ.ᜀ;
				int num4 = 4;
				for (;;)
				{
					int num5;
					int num6;
					int num9;
					int num10;
					switch (num4)
					{
					case 0:
						return array;
					case 1:
						goto IL_0109;
					case 2:
						if (num5 >= A_2.Length)
						{
							num4 = 0;
							continue;
						}
						num6 = (int)A_2[num5];
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E8;
						default:
							if (false)
							{
							}
							num4 = 8;
							continue;
						}
						break;
					case 3:
						num3--;
						num4 = 15;
						continue;
					case 4:
						goto IL_0263;
					case 5:
					{
						int num7;
						int num8;
						if (num7 >= num8)
						{
							num4 = 3;
							continue;
						}
						array[(int)sprᥓ.ᜀ(num7)] = (short)((-num << 4) | num3);
						num += 1 << num3 - 9;
						num7 += num2;
						num4 = 1;
						continue;
					}
					case 6:
						goto IL_018C;
					case 7:
						goto IL_0222;
					case 8:
						if (num6 != 0)
						{
							goto IL_01E8;
						}
						goto IL_020B;
					case 9:
						A_3 = A_1[num6];
						num9 = (int)sprᥓ.ᜀ(A_3);
						num4 = 12;
						continue;
					case 10:
						num5 = 0;
						num4 = 6;
						continue;
					case 11:
						goto IL_012C;
					case 12:
					{
						if (num6 <= 9)
						{
							num4 = 21;
							continue;
						}
						num10 = (int)array[num9 & 511];
						int num11 = 1 << (num10 & 15);
						num10 = -(num10 >> 4);
						num4 = 7;
						continue;
					}
					case 13:
					{
						if (num3 < 10)
						{
							num4 = 10;
							continue;
						}
						if (true)
						{
						}
						int num8 = A_3 & 130944;
						A_3 -= A_0[num3] << 16 - num3;
						int num12 = A_3 & 130944;
						int num7 = num12;
						num4 = 20;
						continue;
					}
					case 14:
						if (num9 >= 512)
						{
							num4 = 17;
							continue;
						}
						goto IL_00CE;
					case 15:
						goto IL_0263;
					case 16:
						goto IL_018C;
					case 17:
						num4 = 18;
						continue;
					case 18:
						goto IL_012C;
					case 19:
						goto IL_020B;
					case 20:
						goto IL_0109;
					case 21:
						goto IL_00CE;
					case 22:
					{
						int num11;
						if (num9 >= num11)
						{
							num4 = 11;
							continue;
						}
						goto IL_0222;
					}
					}
					break;
					IL_00CE:
					array[num9] = (short)((num5 << 4) | num6);
					num9 += 1 << num6;
					num4 = 14;
					continue;
					IL_0109:
					num4 = 5;
					continue;
					IL_012C:
					A_1[num6] = A_3 + (1 << 16 - num6);
					num4 = 19;
					continue;
					IL_018C:
					num4 = 2;
					continue;
					IL_01E8:
					num4 = 9;
					continue;
					IL_020B:
					num5++;
					num4 = 16;
					continue;
					IL_0222:
					array[num10 | (num9 >> 9)] = (short)((num5 << 4) | num6);
					num9 += 1 << num6;
					num4 = 22;
					continue;
					IL_0263:
					num4 = 13;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06004FBB RID: 20411 RVA: 0x00404380 File Offset: 0x00403380
	private void ᜀ(byte[] A_0)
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
		int[] array = new int[sprḳ.ᜀ + 1];
		int[] array2 = new int[sprḳ.ᜀ + 1];
		int num2;
		int num = this.ᜀ(array, array2, A_0, out num2);
		this.ᜁ = this.ᜀ(array, array2, A_0, num, num2);
	}

	// Token: 0x06004FBC RID: 20412 RVA: 0x004043F4 File Offset: 0x004033F4
	public int ᜀ(spr\u21D3 A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			int num3;
			int num2;
			int num4;
			for (;;)
			{
				int num6;
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01CE;
					default:
						goto IL_00D4;
					}
					break;
				case 1:
					goto IL_01DA;
				case 2:
				{
					if ((num2 = (int)this.ᜁ[num3]) >= 0)
					{
						num = 0;
						continue;
					}
					num4 = -(num2 >> 4);
					int num5 = num2 & 15;
					num = 9;
					continue;
				}
				case 3:
					num = 2;
					continue;
				case 4:
					goto IL_010B;
				case 5:
					if (num2 >= 0)
					{
						num = 8;
						continue;
					}
					return -1;
				case 7:
					if ((num2 & 15) <= num6)
					{
						num = 4;
						continue;
					}
					return -1;
				case 8:
					num = 7;
					continue;
				case 9:
				{
					int num5;
					if ((num3 = A_0.ᜀ(num5)) >= 0)
					{
						num = 11;
						continue;
					}
					int num7 = A_0.ᜁ();
					num3 = A_0.ᜀ(num7);
					num2 = (int)this.ᜁ[num4 | (num3 >> 9)];
					num = 10;
					continue;
				}
				case 10:
				{
					int num7;
					if ((num2 & 15) <= num7)
					{
						goto IL_01CE;
					}
					return -1;
				}
				case 11:
					goto IL_0196;
				}
				if ((num3 = A_0.ᜀ(9)) >= 0)
				{
					num = 3;
					continue;
				}
				num6 = A_0.ᜁ();
				num3 = A_0.ᜀ(num6);
				num2 = (int)this.ᜁ[num3];
				num = 5;
				continue;
				IL_01CE:
				num = 1;
			}
			IL_00D4:
			if (false)
			{
			}
			A_0.ᜁ(num2 & 15);
			return num2 >> 4;
			IL_010B:
			if (true)
			{
			}
			A_0.ᜁ(num2 & 15);
			return num2 >> 4;
			IL_0196:
			num2 = (int)this.ᜁ[num4 | (num3 >> 9)];
			A_0.ᜁ(num2 & 15);
			return num2 >> 4;
			IL_01DA:
			A_0.ᜁ(num2 & 15);
			return num2 >> 4;
		}
		}
	}

	// Token: 0x06004FBD RID: 20413 RVA: 0x004045E4 File Offset: 0x004035E4
	public static sprḳ ᜁ()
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
		return sprḳ.ᜂ;
	}

	// Token: 0x06004FBE RID: 20414 RVA: 0x00404624 File Offset: 0x00403624
	public static sprḳ ᜀ()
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
		return sprḳ.ᜃ;
	}

	// Token: 0x04003981 RID: 14721
	private static int ᜀ;

	// Token: 0x04003982 RID: 14722
	private short[] ᜁ;

	// Token: 0x04003983 RID: 14723
	private static sprḳ ᜂ;

	// Token: 0x04003984 RID: 14724
	private static sprḳ ᜃ;
}
