using System;

// Token: 0x02000A02 RID: 2562
internal class sprᭈ : spr\u24AF
{
	// Token: 0x06004ED8 RID: 20184 RVA: 0x003FA238 File Offset: 0x003F9238
	public sprᭈ(int A_0, int A_1, sprᢚ A_2, int A_3)
		: base(A_0, A_1, sprᭈ.ᜀ(A_2))
	{
		this.ᜀ = A_3;
	}

	// Token: 0x06004ED9 RID: 20185 RVA: 0x003FA25C File Offset: 0x003F925C
	public int ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x06004EDA RID: 20186 RVA: 0x003FA2A0 File Offset: 0x003F92A0
	private static sprᢚ ᜀ(sprᢚ A_0)
	{
		sprᢚ sprᢚ;
		for (;;)
		{
			sprᢚ = new sprᢚ();
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0032;
				case 1:
				{
					int num3;
					if (!sprᝅ.ᜀ(num3))
					{
						num2 = 5;
						continue;
					}
					return sprᢚ;
				}
				case 2:
					goto IL_0032;
				case 3:
					return sprᢚ;
				case 4:
					if (true)
					{
					}
					if (num >= A_0.ᜁ())
					{
						num2 = 3;
						continue;
					}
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
						int num3 = A_0.ᜅ(num);
						break;
					}
					}
					num2 = 1;
					continue;
				case 5:
				{
					int num3;
					sprᢚ.ᜂ(num3, A_0.ᜁ(num));
					num++;
					num2 = 2;
					continue;
				}
				}
				break;
				IL_0032:
				num2 = 4;
			}
		}
		return sprᢚ;
	}

	// Token: 0x06004EDB RID: 20187 RVA: 0x003FA370 File Offset: 0x003F9370
	public static sprᭈ ᜀ(spr\u25CD A_0, spr\u1978 A_1)
	{
		switch (0)
		{
		default:
		{
			sprᢚ sprᢚ;
			int num2;
			for (;;)
			{
				sprᢚ = new sprᢚ();
				A_0.ᜂ().Position = A_1.ᜃ();
				A_0.ᜆ();
				int num = (int)A_0.ᜆ();
				num2 = (int)A_0.ᜆ();
				int num3 = (int)A_0.ᜆ();
				A_0.ᜆ();
				A_0.ᜆ();
				A_0.ᜆ();
				int num4 = num3 / 2;
				int[] array = sprᭈ.ᜁ(A_0, num4);
				A_0.ᜆ();
				int[] array2 = sprᭈ.ᜁ(A_0, num4);
				int[] array3 = sprᭈ.ᜀ(A_0, num4);
				int[] array4 = sprᭈ.ᜁ(A_0, num4);
				int num5 = (int)A_1.ᜃ() + num;
				int num6 = num5 - (int)A_0.ᜂ().Position;
				int num7 = num6 / 2;
				int num8 = 11;
				for (;;)
				{
					int num9;
					int num10;
					int num11;
					int[] array5;
					switch (num8)
					{
					case 0:
						if (num9 != 0)
						{
							num8 = 10;
							continue;
						}
						goto IL_026B;
					case 1:
						goto IL_02B2;
					case 2:
						goto IL_01F9;
					case 3:
						if (num9 == 65535)
						{
							num8 = 24;
							continue;
						}
						goto IL_026B;
					case 4:
						goto IL_01F7;
					case 5:
						num8 = 13;
						continue;
					case 6:
						num7 += 2;
						num8 = 2;
						continue;
					case 7:
						if (num10 >= num4)
						{
							num8 = 1;
							continue;
						}
						num11 = array2[num10];
						num8 = 22;
						continue;
					case 8:
						num9 = 0;
						num8 = 21;
						continue;
					case 9:
						goto IL_026B;
					case 10:
						num9 = (num9 + array3[num10]) & 65535;
						num8 = 25;
						continue;
					case 11:
						if ((long)(num5 + 4) <= A_0.ᜂ().Length)
						{
							num8 = 6;
							continue;
						}
						goto IL_01F9;
					case 12:
						if (num11 > array[num10])
						{
							num8 = 4;
							continue;
						}
						num8 = 18;
						continue;
					case 13:
					{
						int num12 = num11 - array2[num10];
						int num13 = array4[num10] / 2 + num12 - num4 + num10;
						num9 = array5[num13];
						num8 = 0;
						continue;
					}
					case 14:
						goto IL_0291;
					case 15:
					{
						int num14;
						if (num14 != 0)
						{
							num8 = 16;
							continue;
						}
						num9 = (num11 + array3[num10]) & 65535;
						num8 = 3;
						continue;
					}
					case 16:
						if (true)
						{
						}
						num8 = 19;
						continue;
					case 17:
						goto IL_0291;
					case 18:
					{
						if (num11 == 65535)
						{
							num8 = 8;
							continue;
						}
						int num15 = array4[num10];
						int num14 = num15;
						num8 = 15;
						continue;
					}
					case 19:
					{
						int num14;
						if (num14 != 65535)
						{
							num8 = 5;
							continue;
						}
						num9 = 0;
						num8 = 23;
						continue;
					}
					case 20:
						goto IL_01D3;
					case 21:
						goto IL_026B;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F7;
						default:
							if (false)
							{
							}
							goto IL_01D3;
						}
						break;
					case 23:
						goto IL_026B;
					case 24:
						num9 = 0;
						num8 = 9;
						continue;
					case 25:
						goto IL_026B;
					}
					break;
					IL_01D3:
					num8 = 12;
					continue;
					IL_01F7:
					num10++;
					num8 = 17;
					continue;
					IL_01F9:
					array5 = sprᭈ.ᜁ(A_0, num7);
					num10 = 0;
					num8 = 14;
					continue;
					IL_026B:
					sprᢚ.ᜁ(num11, num9);
					num11++;
					num8 = 20;
					continue;
					IL_0291:
					num8 = 7;
				}
			}
			IL_02B2:
			return new sprᭈ(A_1.ᜂ(), A_1.ᜀ(), sprᢚ, num2);
		}
		}
	}

	// Token: 0x06004EDC RID: 20188 RVA: 0x003FA744 File Offset: 0x003F9744
	private static int[] ᜁ(spr\u25CD A_0, int A_1)
	{
		int[] array;
		for (;;)
		{
			array = new int[A_1];
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= A_1)
					{
						num2 = 3;
						continue;
					}
					array[num] = (int)A_0.ᜆ();
					num++;
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 1:
					goto IL_0029;
				case 2:
					goto IL_002B;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0029;
					default:
						goto IL_0055;
					}
					break;
				}
				break;
				IL_002B:
				num2 = 0;
				continue;
				IL_0029:
				goto IL_002B;
			}
		}
		IL_0055:
		if (false)
		{
		}
		return array;
	}

	// Token: 0x06004EDD RID: 20189 RVA: 0x003FA7DC File Offset: 0x003F97DC
	private static int[] ᜀ(spr\u25CD A_0, int A_1)
	{
		int[] array;
		for (;;)
		{
			array = new int[A_1];
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= A_1)
					{
						num2 = 2;
						continue;
					}
					array[num] = (int)A_0.ᜅ();
					num++;
					num2 = 1;
					continue;
				case 1:
					goto IL_002B;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0029;
					default:
						goto IL_0055;
					}
					break;
				case 3:
					goto IL_0029;
				}
				break;
				IL_002B:
				num2 = 0;
				continue;
				IL_0029:
				goto IL_002B;
			}
		}
		IL_0055:
		if (true)
		{
		}
		if (false)
		{
		}
		return array;
	}

	// Token: 0x06004EDE RID: 20190 RVA: 0x003FA874 File Offset: 0x003F9874
	public override void ᜀ(spr\u24E2 A_0)
	{
		switch (0)
		{
		default:
		{
			int num3;
			int num4;
			int num5;
			int num6;
			int[] array;
			int[] array2;
			int[] array3;
			int[] array4;
			int[] array5;
			for (;;)
			{
				long position = A_0.ᜀ().Position;
				A_0.ᜃ(4);
				bool flag = !base.ᜃ().ᜄ(65535);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2 = base.ᜃ().ᜁ() + (flag ? 1 : 0);
						num3 = num2 * 2;
						num4 = 2 << (int)Math.Floor(Math.Log((double)num2) / Math.Log(2.0));
						num5 = (int)(Math.Log((double)num4 / 2.0) / Math.Log(2.0));
						num6 = 2 * num2 - num4;
						array = new int[num2];
						array2 = new int[num2];
						array3 = new int[num2];
						array4 = new int[num2];
						array5 = new int[0];
						int num7 = 0;
						num = 7;
						continue;
					}
					case 1:
						goto IL_0087;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009F;
						default:
							goto IL_014D;
						}
						break;
					case 3:
						if (flag)
						{
							num = 4;
							continue;
						}
						goto IL_0209;
					case 4:
					{
						int num2;
						array[num2 - 1] = 65535;
						array2[num2 - 1] = 65535;
						array3[num2 - 1] = -65535;
						num = 2;
						continue;
					}
					case 5:
					{
						int num7;
						if (num7 >= base.ᜃ().ᜁ())
						{
							goto IL_009F;
						}
						int num8 = base.ᜃ().ᜅ(num7);
						int num9 = (int)base.ᜃ().ᜁ(num7);
						array[num7] = num8;
						array2[num7] = num8;
						array3[num7] = num9 - num8;
						num7++;
						num = 1;
						continue;
					}
					case 6:
						num = 3;
						continue;
					case 7:
						goto IL_0087;
					}
					break;
					IL_0087:
					num = 5;
					continue;
					IL_009F:
					if (true)
					{
					}
					num = 6;
				}
			}
			IL_014D:
			if (false)
			{
			}
			IL_0209:
			int num10 = 16 + num3 * 4 + array5.Length * 2;
			A_0.ᜃ(num10);
			A_0.ᜃ(this.ᜀ);
			A_0.ᜃ(num3);
			A_0.ᜃ(num4);
			A_0.ᜃ(num5);
			A_0.ᜃ(num6);
			sprᭈ.ᜀ(array, A_0);
			A_0.ᜃ(0);
			sprᭈ.ᜀ(array2, A_0);
			sprᭈ.ᜀ(array3, A_0);
			sprᭈ.ᜀ(array4, A_0);
			sprᭈ.ᜀ(array5, A_0);
			return;
		}
		}
	}

	// Token: 0x06004EDF RID: 20191 RVA: 0x003FAAFC File Offset: 0x003F9AFC
	private static void ᜀ(int[] A_0, spr\u24E2 A_1)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (num >= A_0.Length)
					{
						num2 = 3;
						continue;
					}
					int num3 = A_0[num];
					A_1.ᜃ(num3);
					num++;
					num2 = 2;
					continue;
				}
				case 1:
					goto IL_0024;
				case 2:
					goto IL_002E;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0024;
					default:
						goto IL_005A;
					}
					break;
				}
				break;
				IL_002E:
				num2 = 0;
				continue;
				IL_0024:
				if (true)
				{
				}
				goto IL_002E;
			}
		}
		IL_005A:
		if (false)
		{
		}
	}

	// Token: 0x04003944 RID: 14660
	private new readonly int ᜀ;
}
