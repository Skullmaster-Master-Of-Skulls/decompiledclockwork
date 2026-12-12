using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000926 RID: 2342
internal class sprK
{
	// Token: 0x060047BE RID: 18366 RVA: 0x0039270C File Offset: 0x0039170C
	internal sprK()
	{
	}

	// Token: 0x060047BF RID: 18367 RVA: 0x0039272C File Offset: 0x0039172C
	internal MemoryStream ᜁ()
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
		this.ᜃ = new int[] { 1, 3 };
		this.ᜄ = new int[] { 0, 1 };
		this.ᜅ = new int[] { 20, 131102 };
		this.ᜂ();
		this.ᜀ();
		this.ᜃ();
		this.ᜄ();
		return this.ᜀ;
	}

	// Token: 0x060047C0 RID: 18368 RVA: 0x003927C8 File Offset: 0x003917C8
	internal void ᜀ()
	{
		for (;;)
		{
			IL_0034:
			if (true)
			{
			}
			this.ᜀ(0);
			this.ᜀ(2);
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (num >= 2)
						{
							num2 = 0;
							continue;
						}
						this.ᜀ((short)this.ᜃ[num]);
						this.ᜀ((short)this.ᜄ[num]);
						this.ᜀ(this.ᜅ[num]);
						num++;
						num2 = 3;
						continue;
					case 2:
						goto IL_0060;
					case 3:
						goto IL_0060;
					}
					goto IL_0034;
					IL_0060:
					num2 = 1;
					break;
				}
			}
		}
	}

	// Token: 0x060047C1 RID: 18369 RVA: 0x00392888 File Offset: 0x00391888
	internal void ᜃ()
	{
		for (;;)
		{
			IL_0034:
			this.ᜀ(6);
			this.ᜈ /= 4;
			this.ᜀ((short)this.ᜈ);
			this.ᜀ(0);
			this.ᜀ((short)this.ᜆ);
			this.ᜀ((short)this.ᜇ);
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						if (num >= this.ᜁ.Length)
						{
							num2 = 1;
							continue;
						}
						if (true)
						{
						}
						this.ᜀ((short)this.ᜁ[num]);
						num++;
						num2 = 3;
						continue;
					case 1:
						return;
					case 2:
						goto IL_0090;
					case 3:
						goto IL_0090;
					}
					goto IL_0034;
					IL_0090:
					num2 = 0;
					break;
				}
			}
		}
	}

	// Token: 0x060047C2 RID: 18370 RVA: 0x00392970 File Offset: 0x00391970
	internal void ᜂ()
	{
		for (;;)
		{
			Dictionary<double, double> dictionary = new Dictionary<double, double>();
			int num = 0;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= 65535)
					{
						goto IL_013B;
					}
					dictionary.Add((double)num, (double)num);
					num++;
					num2 = 6;
					continue;
				case 1:
				{
					dictionary.Add(65535.0, 1.0);
					new List<int>();
					this.ᜆ = 0;
					this.ᜇ = dictionary.Count;
					this.ᜁ = new int[this.ᜆ + this.ᜇ];
					int num3 = 0;
					num2 = 4;
					continue;
				}
				case 2:
				{
					int num3;
					if (num3 >= this.ᜁ.Length)
					{
						num2 = 3;
						continue;
					}
					this.ᜁ[num3] = (int)dictionary[(double)num3];
					num3++;
					num2 = 7;
					continue;
				}
				case 3:
					goto IL_011E;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013B;
					default:
						if (false)
						{
						}
						goto IL_00FA;
					}
					break;
				case 5:
					goto IL_0120;
				case 6:
					goto IL_0120;
				case 7:
					goto IL_00FA;
				}
				break;
				IL_00FA:
				num2 = 2;
				continue;
				IL_0120:
				if (true)
				{
				}
				num2 = 0;
				continue;
				IL_013B:
				num2 = 1;
			}
		}
		IL_011E:
		this.ᜈ = (this.ᜇ - this.ᜆ) * 2 + 10;
		this.ᜅ[1] = this.ᜅ[0] + this.ᜈ;
	}

	// Token: 0x060047C3 RID: 18371 RVA: 0x00392AF8 File Offset: 0x00391AF8
	internal void ᜄ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 1;
				List<int> list = new List<int>();
				int num2 = 0;
				int num3 = 33;
				for (;;)
				{
					int num8;
					switch (num3)
					{
					case 0:
					{
						num /= 2;
						int num4 = 2 * num;
						int num5 = (int)Math.Log((double)(num4 / 2), 2.0);
						int count;
						int num6 = 2 * count - num4;
						int[] array = new int[count];
						int[] array2 = new int[count];
						int[] array3 = new int[count];
						int[] array4 = new int[count];
						int num7 = -1;
						Dictionary<int, int> dictionary = new Dictionary<int, int>();
						num8 = 0;
						num3 = 28;
						continue;
					}
					case 1:
					{
						int count;
						int[] array2;
						array2[count - 1] = 65535;
						int[] array;
						array[count - 1] = 65535;
						int num9 = 16 + 8 * count;
						this.ᜀ(4);
						this.ᜀ((short)num9);
						this.ᜀ(0);
						int num10;
						this.ᜀ((short)num10);
						int num4;
						this.ᜀ((short)num4);
						int num5;
						this.ᜀ((short)num5);
						int num6;
						this.ᜀ((short)num6);
						int num11 = 0;
						num3 = 44;
						continue;
					}
					case 2:
					{
						int count;
						int num12;
						if (num12 >= count)
						{
							num3 = 20;
							continue;
						}
						int[] array4;
						array4[num12] = 0;
						num12++;
						num3 = 36;
						continue;
					}
					case 3:
						goto IL_04FA;
					case 4:
					{
						int count;
						if (num > count)
						{
							num3 = 0;
							continue;
						}
						num *= 2;
						num3 = 23;
						continue;
					}
					case 5:
					{
						int num13;
						if (list.Contains(num13))
						{
							num3 = 15;
							continue;
						}
						goto IL_0525;
					}
					case 6:
					{
						int count;
						int num14;
						if (num14 >= count)
						{
							num3 = 19;
							continue;
						}
						int[] array4;
						this.ᜀ((short)array4[num14]);
						num14++;
						num3 = 40;
						continue;
					}
					case 7:
					{
						this.ᜀ(0);
						int num15 = 0;
						num3 = 31;
						continue;
					}
					case 8:
						goto IL_04FA;
					case 9:
						goto IL_010C;
					case 10:
					{
						int num14 = 0;
						num3 = 24;
						continue;
					}
					case 11:
						goto IL_030E;
					case 12:
						goto IL_0525;
					case 13:
						if (this.ᜁ[num2] != 0)
						{
							num3 = 34;
							continue;
						}
						goto IL_0539;
					case 14:
					{
						int count;
						int num16;
						if (num16 >= count)
						{
							num3 = 10;
							continue;
						}
						int[] array3;
						this.ᜀ((short)array3[num16]);
						num16++;
						num3 = 37;
						continue;
					}
					case 15:
					{
						Dictionary<int, int> dictionary;
						int num13;
						dictionary.Add(num8, num13);
						num3 = 12;
						continue;
					}
					case 16:
					{
						int count = list.Count;
						int num10 = count * 2;
						num3 = 11;
						continue;
					}
					case 17:
					{
						int num13;
						list.Add(num13);
						num3 = 39;
						continue;
					}
					case 18:
						goto IL_0373;
					case 19:
						return;
					case 20:
					{
						int num17 = 0;
						num3 = 3;
						continue;
					}
					case 21:
						goto IL_04CE;
					case 22:
					{
						if (num8 >= this.ᜁ.Length)
						{
							num3 = 32;
							continue;
						}
						int num13 = num8 - this.ᜁ[num8];
						num3 = 5;
						continue;
					}
					case 23:
						goto IL_030E;
					case 24:
						goto IL_02A1;
					case 25:
					{
						int num17;
						if (num17 >= list.Count)
						{
							num3 = 1;
							continue;
						}
						int[] array3;
						array3[num17] = 65536 - list[num17];
						num17++;
						num3 = 8;
						continue;
					}
					case 26:
						if (num2 >= this.ᜁ.Length)
						{
							num3 = 16;
							continue;
						}
						num3 = 13;
						continue;
					case 27:
						goto IL_062E;
					case 28:
						goto IL_04CE;
					case 29:
						goto IL_0550;
					case 30:
					{
						try
						{
							num3 = 4;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									num3 = 2;
									continue;
								case 1:
								{
									Dictionary<int, int>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num3 = 0;
										continue;
									}
									KeyValuePair<int, int> keyValuePair = enumerator.Current;
									num3 = 3;
									continue;
								}
								case 2:
									goto IL_04BB;
								case 3:
									try
									{
										num3 = 2;
										for (;;)
										{
											int num7;
											int num13;
											KeyValuePair<int, int> keyValuePair;
											switch (num3)
											{
											case 0:
												goto IL_0484;
											case 1:
												IL_044E:
												goto IL_0450;
											case 3:
											{
												num7++;
												int[] array2;
												array2[num7] = keyValuePair.Key;
												num13 = keyValuePair.Value;
												num3 = 1;
												continue;
											}
											}
											if (num13 != keyValuePair.Value)
											{
												num3 = 3;
												continue;
											}
											IL_0450:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_044E;
											default:
											{
												if (false)
												{
												}
												int[] array;
												array[num7] = keyValuePair.Key;
												num3 = 0;
												break;
											}
											}
										}
										IL_0484:;
									}
									catch
									{
									}
									break;
								}
								IL_0489:
								num3 = 1;
								continue;
								goto IL_0489;
							}
							IL_04BB:
							goto IL_0693;
						}
						finally
						{
							Dictionary<int, int>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_04CE;
						IL_0693:
						int num12 = 0;
						num3 = 9;
						continue;
					}
					case 31:
						goto IL_0550;
					case 32:
					{
						int num13 = -1;
						Dictionary<int, int> dictionary;
						Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator();
						num3 = 30;
						continue;
					}
					case 33:
						goto IL_015C;
					case 34:
					{
						int num13 = num2 - this.ᜁ[num2];
						num3 = 41;
						continue;
					}
					case 35:
					{
						int count;
						int num15;
						if (num15 >= count)
						{
							num3 = 38;
							continue;
						}
						int[] array2;
						this.ᜀ((short)array2[num15]);
						num15++;
						num3 = 29;
						continue;
					}
					case 36:
						goto IL_010C;
					case 37:
						goto IL_0373;
					case 38:
					{
						int num16 = 0;
						num3 = 18;
						continue;
					}
					case 39:
						goto IL_0539;
					case 40:
						goto IL_02A1;
					case 41:
					{
						int num13;
						if (!list.Contains(num13))
						{
							num3 = 17;
							continue;
						}
						goto IL_0539;
					}
					case 42:
					{
						int count;
						int num11;
						if (num11 >= count)
						{
							num3 = 7;
							continue;
						}
						int[] array;
						this.ᜀ((short)array[num11]);
						num11++;
						num3 = 27;
						continue;
					}
					case 43:
						goto IL_015C;
					case 44:
						goto IL_062E;
					}
					break;
					IL_010C:
					num3 = 2;
					continue;
					IL_015C:
					num3 = 26;
					continue;
					IL_02A1:
					num3 = 6;
					continue;
					IL_030E:
					num3 = 4;
					continue;
					IL_0373:
					num3 = 14;
					continue;
					IL_04CE:
					num3 = 22;
					continue;
					IL_04FA:
					num3 = 25;
					continue;
					IL_0525:
					num8++;
					num3 = 21;
					continue;
					IL_0539:
					num2++;
					num3 = 43;
					continue;
					IL_0550:
					if (true)
					{
					}
					num3 = 35;
					continue;
					IL_062E:
					num3 = 42;
				}
			}
			return;
		}
	}

	// Token: 0x060047C4 RID: 18372 RVA: 0x00393204 File Offset: 0x00392204
	private void ᜀ(short A_0)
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
		byte[] array = new byte[]
		{
			0,
			(byte)A_0
		};
		array[0] = (byte)(A_0 >> 8);
		this.ᜀ.Write(array, 0, 2);
	}

	// Token: 0x060047C5 RID: 18373 RVA: 0x00393260 File Offset: 0x00392260
	private void ᜀ(int A_0)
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
		byte[] array = new byte[]
		{
			0,
			0,
			0,
			(byte)A_0
		};
		array[2] = (byte)(A_0 >> 8);
		array[1] = (byte)(A_0 >> 16);
		array[0] = (byte)(A_0 >> 24);
		this.ᜀ.Write(array, 0, 4);
	}

	// Token: 0x060047C6 RID: 18374 RVA: 0x003932CC File Offset: 0x003922CC
	private void ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				array = new byte[A_0.Length];
				int num = 0;
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0062;
						default:
							if (false)
							{
							}
							goto IL_004F;
						}
						break;
					case 1:
					{
						if (num2 >= A_0.Length)
						{
							goto IL_0062;
						}
						if (true)
						{
						}
						char c = A_0[num2];
						array[num] = (byte)c;
						num++;
						num2++;
						num3 = 0;
						continue;
					}
					case 2:
						goto IL_004F;
					case 3:
						goto IL_006B;
					}
					break;
					IL_004F:
					num3 = 1;
					continue;
					IL_0062:
					num3 = 3;
				}
			}
			IL_006B:
			this.ᜀ.Write(array, 0, 4);
			return;
		}
		}
	}

	// Token: 0x060047C7 RID: 18375 RVA: 0x0039339C File Offset: 0x0039239C
	public void ᜀ(byte[] A_0)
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
		this.ᜀ.Write(A_0, 0, A_0.Length);
	}

	// Token: 0x040033E6 RID: 13286
	private MemoryStream ᜀ = new MemoryStream();

	// Token: 0x040033E7 RID: 13287
	private int[] ᜁ;

	// Token: 0x040033E8 RID: 13288
	private int[] ᜂ;

	// Token: 0x040033E9 RID: 13289
	private int[] ᜃ;

	// Token: 0x040033EA RID: 13290
	private int[] ᜄ;

	// Token: 0x040033EB RID: 13291
	private int[] ᜅ;

	// Token: 0x040033EC RID: 13292
	private int ᜆ;

	// Token: 0x040033ED RID: 13293
	private int ᜇ;

	// Token: 0x040033EE RID: 13294
	private int ᜈ;
}
