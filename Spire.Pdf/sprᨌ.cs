using System;

// Token: 0x0200092E RID: 2350
internal struct sprᨌ
{
	// Token: 0x0600480D RID: 18445 RVA: 0x0039A8E0 File Offset: 0x003998E0
	internal sprᨌ(object A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x0600480E RID: 18446 RVA: 0x0039A8F4 File Offset: 0x003998F4
	internal static sprᨌ[] ᜀ(params object[] A_0)
	{
		sprᨌ[] array;
		for (;;)
		{
			array = new sprᨌ[A_0.Length];
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0[num] is sprᨌ)
					{
						num2 = 7;
						continue;
					}
					array[num] = new sprᨌ(A_0[num]);
					num2 = 1;
					continue;
				case 1:
					goto IL_003D;
				case 2:
					if (num >= A_0.Length)
					{
						num2 = 3;
						continue;
					}
					num2 = 0;
					continue;
				case 3:
					return array;
				case 4:
					goto IL_00B9;
				case 5:
					goto IL_00B9;
				case 6:
					goto IL_003D;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						array[num] = new sprᨌ(((sprᨌ)A_0[num]).ᜍ());
						num2 = 6;
						continue;
					}
					break;
				}
				break;
				IL_003D:
				num++;
				if (true)
				{
				}
				num2 = 5;
				continue;
				IL_00B9:
				num2 = 2;
			}
		}
		return array;
	}

	// Token: 0x0600480F RID: 18447 RVA: 0x0039AA0C File Offset: 0x00399A0C
	internal void ᜀ(object A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06004810 RID: 18448 RVA: 0x0039AA50 File Offset: 0x00399A50
	public object ᜍ()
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
		return this.ᜀ;
	}

	// Token: 0x06004811 RID: 18449 RVA: 0x0039AA94 File Offset: 0x00399A94
	public byte ᜂ()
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
		return Convert.ToByte(this.ᜀ);
	}

	// Token: 0x06004812 RID: 18450 RVA: 0x0039AADC File Offset: 0x00399ADC
	public short ᜄ()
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
		return Convert.ToInt16(this.ᜀ);
	}

	// Token: 0x06004813 RID: 18451 RVA: 0x0039AB24 File Offset: 0x00399B24
	public ushort ᜅ()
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
		return Convert.ToUInt16(this.ᜀ);
	}

	// Token: 0x06004814 RID: 18452 RVA: 0x0039AB6C File Offset: 0x00399B6C
	public int ᜋ()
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
		return Convert.ToInt32(this.ᜀ);
	}

	// Token: 0x06004815 RID: 18453 RVA: 0x0039ABB4 File Offset: 0x00399BB4
	public uint ᜆ()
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
		return Convert.ToUInt32(this.ᜀ);
	}

	// Token: 0x06004816 RID: 18454 RVA: 0x0039ABFC File Offset: 0x00399BFC
	public float ᜇ()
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
		return Convert.ToSingle(this.ᜀ);
	}

	// Token: 0x06004817 RID: 18455 RVA: 0x0039AC44 File Offset: 0x00399C44
	public double ᜁ()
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
		return Convert.ToDouble(this.ᜀ);
	}

	// Token: 0x06004818 RID: 18456 RVA: 0x0039AC8C File Offset: 0x00399C8C
	public string ᜎ()
	{
		if (true)
		{
		}
		if (this.ᜀ is byte[])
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
				break;
			}
			return sprὋ.\u171E.GetString(this.ᜀ as byte[]);
		}
		return Convert.ToString(this.ᜀ);
	}

	// Token: 0x06004819 RID: 18457 RVA: 0x0039ACF8 File Offset: 0x00399CF8
	public byte[] ᜃ()
	{
		switch (0)
		{
		default:
		{
			int num = 18;
			for (;;)
			{
				Type type;
				switch (num)
				{
				case 0:
					if (this.ᜀ is int[])
					{
						num = 7;
						continue;
					}
					num = 14;
					continue;
				case 1:
					if (this.ᜀ is double[])
					{
						num = 4;
						continue;
					}
					goto IL_036C;
				case 2:
					if (this.ᜀ is byte[])
					{
						num = 17;
						continue;
					}
					num = 19;
					continue;
				case 3:
					if (this.ᜀ is ushort[])
					{
						num = 10;
						continue;
					}
					num = 0;
					continue;
				case 4:
					goto IL_0251;
				case 5:
					if (type.IsArray)
					{
						num = 12;
						continue;
					}
					num = 13;
					continue;
				case 6:
					goto IL_00B8;
				case 7:
					goto IL_01DE;
				case 8:
					if (this.ᜀ is float[])
					{
						num = 6;
						continue;
					}
					num = 1;
					continue;
				case 9:
					goto IL_0367;
				case 10:
					goto IL_0294;
				case 11:
					goto IL_0224;
				case 12:
					if (true)
					{
					}
					num = 2;
					continue;
				case 13:
					goto IL_0195;
				case 14:
					if (this.ᜀ is uint[])
					{
						num = 9;
						continue;
					}
					num = 8;
					continue;
				case 15:
					goto IL_01B1;
				case 16:
					goto IL_008E;
				case 17:
					goto IL_02C0;
				case 19:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0195;
					default:
						if (false)
						{
						}
						if (this.ᜀ is short[])
						{
							num = 11;
							continue;
						}
						num = 3;
						continue;
					}
					break;
				}
				if (this.ᜀ == null)
				{
					num = 16;
					continue;
				}
				type = this.ᜀ.GetType();
				num = 5;
				continue;
				IL_0195:
				if (!(this.ᜀ is string))
				{
					goto IL_036C;
				}
				num = 15;
			}
			IL_008E:
			return null;
			IL_00B8:
			float[] array = this.ᜀ as float[];
			byte[] array2 = new byte[array.Length * 4];
			Buffer.BlockCopy(array, 0, array2, 0, array2.Length);
			return array2;
			IL_01B1:
			return sprὋ.\u171E.GetBytes(this.ᜀ as string);
			IL_01DE:
			int[] array3 = this.ᜀ as int[];
			byte[] array4 = new byte[array3.Length * 4];
			Buffer.BlockCopy(array3, 0, array4, 0, array4.Length);
			return array4;
			IL_0224:
			short[] array5 = this.ᜀ as short[];
			byte[] array6 = new byte[array5.Length * 2];
			Buffer.BlockCopy(array5, 0, array6, 0, array6.Length);
			return array6;
			IL_0251:
			double[] array7 = this.ᜀ as double[];
			byte[] array8 = new byte[array7.Length * 8];
			Buffer.BlockCopy(array7, 0, array8, 0, array8.Length);
			return array8;
			IL_0294:
			ushort[] array9 = this.ᜀ as ushort[];
			byte[] array10 = new byte[array9.Length * 2];
			Buffer.BlockCopy(array9, 0, array10, 0, array10.Length);
			return array10;
			IL_02C0:
			return this.ᜀ as byte[];
			IL_0367:
			uint[] array11 = this.ᜀ as uint[];
			byte[] array12 = new byte[array11.Length * 4];
			Buffer.BlockCopy(array11, 0, array12, 0, array12.Length);
			return array12;
			IL_036C:
			return null;
		}
		}
	}

	// Token: 0x0600481A RID: 18458 RVA: 0x0039B074 File Offset: 0x0039A074
	public byte[] ᜉ()
	{
		switch (0)
		{
		default:
		{
			int num = 21;
			for (;;)
			{
				Type type;
				switch (num)
				{
				case 0:
					goto IL_0354;
				case 1:
				{
					int num2;
					uint[] array;
					if (num2 >= array.Length)
					{
						num = 6;
						continue;
					}
					byte[] array2;
					array2[num2] = (byte)array[num2];
					num2++;
					num = 3;
					continue;
				}
				case 2:
				{
					byte[] array3;
					return array3;
				}
				case 3:
					goto IL_01DF;
				case 4:
				{
					int num3;
					ushort[] array4;
					if (num3 >= array4.Length)
					{
						num = 2;
						continue;
					}
					byte[] array3;
					array3[num3] = (byte)array4[num3];
					num3++;
					num = 28;
					continue;
				}
				case 5:
					goto IL_0166;
				case 6:
				{
					byte[] array2;
					return array2;
				}
				case 7:
					goto IL_01DF;
				case 8:
					if (this.ᜀ is uint[])
					{
						num = 14;
						continue;
					}
					goto IL_0417;
				case 9:
					if (type.IsArray)
					{
						num = 25;
						continue;
					}
					num = 30;
					continue;
				case 10:
					goto IL_0161;
				case 11:
				{
					byte[] array5;
					return array5;
				}
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0207;
					default:
					{
						if (false)
						{
						}
						int num4;
						short[] array6;
						if (num4 >= array6.Length)
						{
							num = 11;
							continue;
						}
						byte[] array5;
						array5[num4] = (byte)array6[num4];
						num4++;
						num = 20;
						continue;
					}
					}
					break;
				case 13:
				{
					short[] array6 = this.ᜀ as short[];
					byte[] array5 = new byte[array6.Length];
					int num4 = 0;
					num = 0;
					continue;
				}
				case 14:
				{
					uint[] array = this.ᜀ as uint[];
					byte[] array2 = new byte[array.Length];
					int num2 = 0;
					num = 7;
					continue;
				}
				case 15:
				{
					ushort[] array4 = this.ᜀ as ushort[];
					byte[] array3 = new byte[array4.Length];
					int num3 = 0;
					num = 29;
					continue;
				}
				case 16:
				{
					byte[] array7;
					return array7;
				}
				case 17:
					goto IL_0166;
				case 18:
					if (this.ᜀ is ushort[])
					{
						num = 15;
						continue;
					}
					num = 27;
					continue;
				case 19:
					if (this.ᜀ is byte[])
					{
						num = 10;
						continue;
					}
					num = 31;
					continue;
				case 20:
					goto IL_0354;
				case 22:
				{
					if (true)
					{
					}
					int num5;
					int[] array8;
					if (num5 >= array8.Length)
					{
						num = 16;
						continue;
					}
					byte[] array7;
					array7[num5] = (byte)array8[num5];
					num5++;
					num = 5;
					continue;
				}
				case 23:
					goto IL_00BA;
				case 24:
					goto IL_01BE;
				case 25:
					num = 19;
					continue;
				case 26:
				{
					int[] array8 = this.ᜀ as int[];
					byte[] array7 = new byte[array8.Length];
					int num5 = 0;
					num = 17;
					continue;
				}
				case 27:
					if (this.ᜀ is int[])
					{
						num = 26;
						continue;
					}
					num = 8;
					continue;
				case 28:
					goto IL_03CD;
				case 29:
					goto IL_03CD;
				case 30:
					if (this.ᜀ is string)
					{
						num = 24;
						continue;
					}
					goto IL_0417;
				case 31:
					if (this.ᜀ is short[])
					{
						num = 13;
						continue;
					}
					num = 18;
					continue;
				}
				if (this.ᜀ == null)
				{
					num = 23;
					continue;
				}
				type = this.ᜀ.GetType();
				num = 9;
				continue;
				IL_0166:
				num = 22;
				continue;
				IL_01DF:
				num = 1;
				continue;
				IL_0354:
				num = 12;
				continue;
				IL_03CD:
				num = 4;
			}
			IL_00BA:
			return null;
			IL_0161:
			return this.ᜀ as byte[];
			IL_01BE:
			IL_0207:
			return sprὋ.\u171E.GetBytes(this.ᜀ as string);
			IL_0417:
			return null;
		}
		}
	}

	// Token: 0x0600481B RID: 18459 RVA: 0x0039B4A4 File Offset: 0x0039A4A4
	public short[] ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 10;
			short[] array2;
			for (;;)
			{
				Type type;
				switch (num)
				{
				case 0:
					if (type.IsArray)
					{
						num = 11;
						continue;
					}
					goto IL_0419;
				case 1:
					goto IL_023F;
				case 2:
				{
					int num2;
					ushort[] array;
					if (num2 >= array.Length)
					{
						num = 6;
						continue;
					}
					array2[num2] = (short)array[num2];
					num2++;
					num = 24;
					continue;
				}
				case 3:
					goto IL_00BA;
				case 4:
					goto IL_00E1;
				case 5:
				{
					short[] array3;
					return array3;
				}
				case 6:
					goto IL_0104;
				case 7:
				{
					int num3;
					int[] array4;
					if (num3 >= array4.Length)
					{
						num = 20;
						continue;
					}
					short[] array5;
					array5[num3] = (short)array4[num3];
					num3++;
					num = 15;
					continue;
				}
				case 8:
					if (this.ᜀ is ushort[])
					{
						num = 23;
						continue;
					}
					num = 22;
					continue;
				case 9:
				{
					byte[] array6;
					if (array6.Length % 2 != 0)
					{
						num = 18;
						continue;
					}
					int num4 = array6.Length / 2;
					short[] array7 = new short[num4];
					int num5 = 0;
					int num6 = 0;
					num = 1;
					continue;
				}
				case 11:
					num = 14;
					continue;
				case 12:
					goto IL_01CA;
				case 13:
					if (this.ᜀ is byte[])
					{
						num = 31;
						continue;
					}
					num = 8;
					continue;
				case 14:
					if (this.ᜀ is short[])
					{
						num = 19;
						continue;
					}
					num = 13;
					continue;
				case 15:
					goto IL_02C9;
				case 16:
					goto IL_01CA;
				case 17:
				{
					int[] array4 = this.ᜀ as int[];
					short[] array5 = new short[array4.Length];
					int num3 = 0;
					if (true)
					{
					}
					num = 26;
					continue;
				}
				case 18:
					goto IL_0137;
				case 19:
					goto IL_0191;
				case 20:
				{
					short[] array5;
					return array5;
				}
				case 21:
				{
					int num4;
					int num6;
					if (num6 >= num4)
					{
						num = 28;
						continue;
					}
					byte[] array6;
					int num5;
					short num7 = BitConverter.ToInt16(array6, num5);
					short[] array7;
					array7[num6] = num7;
					num5 += 2;
					num6++;
					num = 27;
					continue;
				}
				case 22:
					if (this.ᜀ is int[])
					{
						num = 17;
						continue;
					}
					num = 25;
					continue;
				case 23:
				{
					ushort[] array = this.ᜀ as ushort[];
					array2 = new short[array.Length];
					int num2 = 0;
					num = 4;
					continue;
				}
				case 24:
					goto IL_00E1;
				case 25:
					if (this.ᜀ is uint[])
					{
						num = 30;
						continue;
					}
					goto IL_0419;
				case 26:
					goto IL_02C9;
				case 27:
					goto IL_023F;
				case 28:
				{
					short[] array7;
					return array7;
				}
				case 29:
				{
					int num8;
					uint[] array8;
					if (num8 >= array8.Length)
					{
						num = 5;
						continue;
					}
					short[] array3;
					array3[num8] = (short)array8[num8];
					num8++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array2;
					default:
						if (false)
						{
						}
						num = 16;
						continue;
					}
					break;
				}
				case 30:
				{
					uint[] array8 = this.ᜀ as uint[];
					short[] array3 = new short[array8.Length];
					int num8 = 0;
					num = 12;
					continue;
				}
				case 31:
				{
					byte[] array6 = this.ᜀ as byte[];
					num = 9;
					continue;
				}
				}
				if (this.ᜀ == null)
				{
					num = 3;
					continue;
				}
				type = this.ᜀ.GetType();
				num = 0;
				continue;
				IL_00E1:
				num = 2;
				continue;
				IL_01CA:
				num = 29;
				continue;
				IL_023F:
				num = 21;
				continue;
				IL_02C9:
				num = 7;
			}
			IL_00BA:
			return null;
			IL_0104:
			return array2;
			IL_0137:
			return null;
			IL_0191:
			return this.ᜀ as short[];
			IL_0419:
			return null;
		}
		}
	}

	// Token: 0x0600481C RID: 18460 RVA: 0x0039B8CC File Offset: 0x0039A8CC
	public ushort[] ᜐ()
	{
		switch (0)
		{
		default:
		{
			int num = 20;
			ushort[] array5;
			for (;;)
			{
				Type type;
				switch (num)
				{
				case 0:
					goto IL_00BA;
				case 1:
					if (this.ᜀ is short[])
					{
						num = 10;
						continue;
					}
					num = 15;
					continue;
				case 2:
					goto IL_023F;
				case 3:
				{
					ushort[] array;
					return array;
				}
				case 4:
					goto IL_00E1;
				case 5:
				{
					int num2;
					int[] array2;
					if (num2 >= array2.Length)
					{
						num = 13;
						continue;
					}
					ushort[] array3;
					array3[num2] = (ushort)array2[num2];
					num2++;
					num = 30;
					continue;
				}
				case 6:
					if (this.ᜀ is uint[])
					{
						num = 23;
						continue;
					}
					goto IL_0419;
				case 7:
					goto IL_023F;
				case 8:
					if (this.ᜀ is ushort[])
					{
						num = 25;
						continue;
					}
					num = 9;
					continue;
				case 9:
					if (this.ᜀ is byte[])
					{
						num = 14;
						continue;
					}
					num = 1;
					continue;
				case 10:
				{
					short[] array4 = this.ᜀ as short[];
					array5 = new ushort[array4.Length];
					int num3 = 0;
					num = 12;
					continue;
				}
				case 11:
				{
					ushort[] array6;
					return array6;
				}
				case 12:
					goto IL_00E1;
				case 13:
				{
					ushort[] array3;
					return array3;
				}
				case 14:
				{
					byte[] array7 = this.ᜀ as byte[];
					num = 29;
					continue;
				}
				case 15:
					if (this.ᜀ is int[])
					{
						num = 16;
						continue;
					}
					num = 6;
					continue;
				case 16:
				{
					int[] array2 = this.ᜀ as int[];
					ushort[] array3 = new ushort[array2.Length];
					int num2 = 0;
					num = 21;
					continue;
				}
				case 17:
					goto IL_0104;
				case 18:
					num = 8;
					continue;
				case 19:
					goto IL_0137;
				case 21:
					goto IL_02C9;
				case 22:
					goto IL_01C2;
				case 23:
				{
					uint[] array8 = this.ᜀ as uint[];
					ushort[] array6 = new ushort[array8.Length];
					int num4 = 0;
					num = 27;
					continue;
				}
				case 24:
					if (type.IsArray)
					{
						num = 18;
						continue;
					}
					goto IL_0419;
				case 25:
					goto IL_0191;
				case 26:
				{
					short[] array4;
					int num3;
					if (num3 >= array4.Length)
					{
						num = 17;
						continue;
					}
					array5[num3] = (ushort)array4[num3];
					num3++;
					num = 4;
					continue;
				}
				case 27:
					if (true)
					{
					}
					goto IL_01C2;
				case 28:
				{
					int num5;
					int num6;
					if (num5 >= num6)
					{
						num = 3;
						continue;
					}
					byte[] array7;
					int num8;
					ushort num7 = BitConverter.ToUInt16(array7, num8);
					ushort[] array;
					array[num5] = num7;
					num8 += 2;
					num5++;
					num = 2;
					continue;
				}
				case 29:
				{
					byte[] array7;
					if (array7.Length % 2 != 0)
					{
						num = 19;
						continue;
					}
					int num6 = array7.Length / 2;
					ushort[] array = new ushort[num6];
					int num8 = 0;
					int num5 = 0;
					num = 7;
					continue;
				}
				case 30:
					goto IL_02C9;
				case 31:
				{
					uint[] array8;
					int num4;
					if (num4 >= array8.Length)
					{
						num = 11;
						continue;
					}
					ushort[] array6;
					array6[num4] = (ushort)array8[num4];
					num4++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array5;
					default:
						if (false)
						{
						}
						num = 22;
						continue;
					}
					break;
				}
				}
				if (this.ᜀ == null)
				{
					num = 0;
					continue;
				}
				type = this.ᜀ.GetType();
				num = 24;
				continue;
				IL_00E1:
				num = 26;
				continue;
				IL_01C2:
				num = 31;
				continue;
				IL_023F:
				num = 28;
				continue;
				IL_02C9:
				num = 5;
			}
			IL_00BA:
			return null;
			IL_0104:
			return array5;
			IL_0137:
			return null;
			IL_0191:
			return this.ᜀ as ushort[];
			IL_0419:
			return null;
		}
		}
	}

	// Token: 0x0600481D RID: 18461 RVA: 0x0039BCF4 File Offset: 0x0039ACF4
	public int[] ᜊ()
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			for (;;)
			{
				IL_0026:
				Type type;
				switch (num)
				{
				case 0:
					goto IL_00F2;
				case 1:
					if (this.ᜀ is uint[])
					{
						num = 10;
						continue;
					}
					goto IL_0416;
				case 2:
				{
					int[] array;
					return array;
				}
				case 3:
					goto IL_00F2;
				case 4:
				{
					ushort[] array2 = this.ᜀ as ushort[];
					int[] array3 = new int[array2.Length];
					int num2 = 0;
					num = 22;
					continue;
				}
				case 5:
					goto IL_01A2;
				case 6:
					goto IL_02D1;
				case 7:
					if (this.ᜀ is ushort[])
					{
						num = 4;
						continue;
					}
					num = 1;
					continue;
				case 9:
					goto IL_0247;
				case 10:
				{
					uint[] array4 = this.ᜀ as uint[];
					int[] array5 = new int[array4.Length];
					int i = 0;
					num = 15;
					continue;
				}
				case 11:
				{
					uint[] array4;
					int i;
					while (i < array4.Length)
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
							int[] array5;
							array5[i] = (int)array4[i];
							i++;
							num = 30;
							goto IL_0026;
						}
						}
					}
					num = 28;
					continue;
				}
				case 12:
				{
					int num3;
					short[] array6;
					if (num3 >= array6.Length)
					{
						num = 19;
						continue;
					}
					int[] array7;
					array7[num3] = (int)array6[num3];
					num3++;
					num = 0;
					continue;
				}
				case 13:
					if (type.IsArray)
					{
						num = 17;
						continue;
					}
					goto IL_0416;
				case 14:
					goto IL_0148;
				case 15:
					goto IL_01D3;
				case 16:
				{
					byte[] array8 = this.ᜀ as byte[];
					num = 26;
					continue;
				}
				case 17:
					num = 31;
					continue;
				case 18:
					if (this.ᜀ is byte[])
					{
						num = 16;
						continue;
					}
					num = 29;
					continue;
				case 19:
				{
					int[] array7;
					return array7;
				}
				case 20:
				{
					int num4;
					int num5;
					if (num4 >= num5)
					{
						num = 2;
						continue;
					}
					byte[] array8;
					int num7;
					int num6 = BitConverter.ToInt32(array8, num7);
					int[] array;
					array[num4] = num6;
					num7 += 4;
					num4++;
					num = 9;
					continue;
				}
				case 21:
				{
					ushort[] array2;
					int num2;
					if (num2 >= array2.Length)
					{
						num = 27;
						continue;
					}
					int[] array3;
					array3[num2] = (int)array2[num2];
					num2++;
					num = 6;
					continue;
				}
				case 22:
					goto IL_02D1;
				case 23:
				{
					short[] array6 = this.ᜀ as short[];
					int[] array7 = new int[array6.Length];
					int num3 = 0;
					num = 3;
					continue;
				}
				case 24:
					goto IL_0247;
				case 25:
					goto IL_00CC;
				case 26:
				{
					byte[] array8;
					if (array8.Length % 4 != 0)
					{
						num = 14;
						continue;
					}
					int num5 = array8.Length / 4;
					int[] array = new int[num5];
					int num7 = 0;
					int num4 = 0;
					num = 24;
					continue;
				}
				case 27:
				{
					int[] array3;
					return array3;
				}
				case 28:
				{
					int[] array5;
					return array5;
				}
				case 29:
					if (this.ᜀ is short[])
					{
						num = 23;
						continue;
					}
					num = 7;
					continue;
				case 30:
					goto IL_01D3;
				case 31:
					if (this.ᜀ is int[])
					{
						num = 5;
						continue;
					}
					num = 18;
					continue;
				}
				if (true)
				{
				}
				if (this.ᜀ == null)
				{
					num = 25;
					continue;
				}
				type = this.ᜀ.GetType();
				num = 13;
				continue;
				IL_00F2:
				num = 12;
				continue;
				IL_01D3:
				num = 11;
				continue;
				IL_0247:
				num = 20;
				continue;
				IL_02D1:
				num = 21;
			}
			IL_00CC:
			return null;
			IL_0148:
			return null;
			IL_01A2:
			return this.ᜀ as int[];
			IL_0416:
			return null;
		}
		}
	}

	// Token: 0x0600481E RID: 18462 RVA: 0x0039C118 File Offset: 0x0039B118
	public uint[] ᜌ()
	{
		switch (0)
		{
		default:
		{
			int num = 18;
			for (;;)
			{
				IL_0026:
				Type type;
				switch (num)
				{
				case 0:
					goto IL_023F;
				case 1:
				{
					uint[] array;
					return array;
				}
				case 2:
					goto IL_01CB;
				case 3:
				{
					int[] array2 = this.ᜀ as int[];
					uint[] array = new uint[array2.Length];
					int i = 0;
					num = 20;
					continue;
				}
				case 4:
					goto IL_019A;
				case 5:
					num = 29;
					continue;
				case 6:
					goto IL_00EA;
				case 7:
					goto IL_02C9;
				case 8:
					if (this.ᜀ is ushort[])
					{
						num = 23;
						continue;
					}
					num = 9;
					continue;
				case 9:
					if (this.ᜀ is int[])
					{
						num = 3;
						continue;
					}
					goto IL_0416;
				case 10:
				{
					uint[] array3;
					return array3;
				}
				case 11:
				{
					uint[] array4;
					return array4;
				}
				case 12:
				{
					byte[] array5 = this.ᜀ as byte[];
					num = 19;
					continue;
				}
				case 13:
				{
					uint[] array6;
					return array6;
				}
				case 14:
					if (this.ᜀ is short[])
					{
						num = 16;
						continue;
					}
					num = 8;
					continue;
				case 15:
					goto IL_00EA;
				case 16:
				{
					short[] array7 = this.ᜀ as short[];
					uint[] array4 = new uint[array7.Length];
					int num2 = 0;
					num = 15;
					continue;
				}
				case 17:
					goto IL_023F;
				case 19:
				{
					byte[] array5;
					if (array5.Length % 4 != 0)
					{
						num = 22;
						continue;
					}
					int num3 = array5.Length / 4;
					uint[] array3 = new uint[num3];
					int num4 = 0;
					int num5 = 0;
					num = 0;
					continue;
				}
				case 20:
					goto IL_01CB;
				case 21:
				{
					int num6;
					ushort[] array8;
					if (num6 >= array8.Length)
					{
						num = 13;
						continue;
					}
					uint[] array6;
					array6[num6] = (uint)array8[num6];
					num6++;
					num = 27;
					continue;
				}
				case 22:
					goto IL_0140;
				case 23:
				{
					ushort[] array8 = this.ᜀ as ushort[];
					uint[] array6 = new uint[array8.Length];
					int num6 = 0;
					num = 7;
					continue;
				}
				case 24:
				{
					int[] array2;
					int i;
					while (i < array2.Length)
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
							uint[] array;
							array[i] = (uint)array2[i];
							i++;
							num = 2;
							goto IL_0026;
						}
						}
					}
					num = 1;
					continue;
				}
				case 25:
				{
					int num3;
					int num5;
					if (num5 >= num3)
					{
						num = 10;
						continue;
					}
					byte[] array5;
					int num4;
					uint num7 = BitConverter.ToUInt32(array5, num4);
					uint[] array3;
					array3[num5] = num7;
					num4 += 4;
					num5++;
					num = 17;
					continue;
				}
				case 26:
				{
					short[] array7;
					int num2;
					if (num2 >= array7.Length)
					{
						num = 11;
						continue;
					}
					uint[] array4;
					array4[num2] = (uint)array7[num2];
					num2++;
					num = 6;
					continue;
				}
				case 27:
					goto IL_02C9;
				case 28:
					if (true)
					{
					}
					if (type.IsArray)
					{
						num = 5;
						continue;
					}
					goto IL_0416;
				case 29:
					if (this.ᜀ is uint[])
					{
						num = 4;
						continue;
					}
					num = 31;
					continue;
				case 30:
					goto IL_00C4;
				case 31:
					if (this.ᜀ is byte[])
					{
						num = 12;
						continue;
					}
					num = 14;
					continue;
				}
				if (this.ᜀ == null)
				{
					num = 30;
					continue;
				}
				type = this.ᜀ.GetType();
				num = 28;
				continue;
				IL_00EA:
				num = 26;
				continue;
				IL_01CB:
				num = 24;
				continue;
				IL_023F:
				num = 25;
				continue;
				IL_02C9:
				num = 21;
			}
			IL_00C4:
			return null;
			IL_0140:
			return null;
			IL_019A:
			return this.ᜀ as uint[];
			IL_0416:
			return null;
		}
		}
	}

	// Token: 0x0600481F RID: 18463 RVA: 0x0039C53C File Offset: 0x0039B53C
	public float[] ᜈ()
	{
		switch (0)
		{
		default:
		{
			int num = 9;
			for (;;)
			{
				Type type;
				switch (num)
				{
				case 0:
					if (this.ᜀ is double[])
					{
						num = 2;
						continue;
					}
					num = 13;
					continue;
				case 1:
				{
					int num2;
					int num3;
					if (num2 >= num3)
					{
						num = 4;
						continue;
					}
					byte[] array;
					int num5;
					float num4 = BitConverter.ToSingle(array, num5);
					float[] array2;
					array2[num2] = num4;
					num5 += 4;
					num2++;
					num = 8;
					continue;
				}
				case 2:
				{
					double[] array3 = this.ᜀ as double[];
					float[] array4 = new float[array3.Length];
					int num6 = 0;
					num = 3;
					continue;
				}
				case 3:
					goto IL_015F;
				case 4:
				{
					float[] array2;
					return array2;
				}
				case 5:
					goto IL_01AD;
				case 6:
				{
					double[] array3;
					int num6;
					if (num6 >= array3.Length)
					{
						num = 10;
						continue;
					}
					float[] array4;
					array4[num6] = (float)array3[num6];
					num6++;
					num = 14;
					continue;
				}
				case 7:
				{
					byte[] array = this.ᜀ as byte[];
					if (true)
					{
					}
					num = 17;
					continue;
				}
				case 8:
					goto IL_01B2;
				case 10:
				{
					float[] array4;
					return array4;
				}
				case 11:
					if (this.ᜀ is float[])
					{
						num = 5;
						continue;
					}
					num = 0;
					continue;
				case 12:
					goto IL_0157;
				case 13:
					if (this.ᜀ is byte[])
					{
						num = 7;
						continue;
					}
					goto IL_0291;
				case 14:
					goto IL_015F;
				case 15:
					goto IL_0081;
				case 16:
					goto IL_01B2;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0222;
					default:
					{
						if (false)
						{
						}
						byte[] array;
						if (array.Length % 4 != 0)
						{
							num = 12;
							continue;
						}
						int num5 = 0;
						int num3 = array.Length / 4;
						float[] array2 = new float[num3];
						int num2 = 0;
						num = 16;
						continue;
					}
					}
					break;
				case 18:
					num = 11;
					continue;
				case 19:
					if (type.IsArray)
					{
						num = 18;
						continue;
					}
					goto IL_0291;
				}
				if (this.ᜀ == null)
				{
					num = 15;
					continue;
				}
				type = this.ᜀ.GetType();
				num = 19;
				continue;
				IL_015F:
				num = 6;
				continue;
				IL_01B2:
				num = 1;
			}
			IL_0081:
			goto IL_0222;
			IL_0157:
			return null;
			IL_01AD:
			return this.ᜀ as float[];
			IL_0222:
			return null;
			IL_0291:
			return null;
		}
		}
	}

	// Token: 0x06004820 RID: 18464 RVA: 0x0039C7DC File Offset: 0x0039B7DC
	public double[] ᜏ()
	{
		switch (0)
		{
		default:
		{
			int num = 12;
			for (;;)
			{
				Type type;
				switch (num)
				{
				case 0:
				{
					float[] array = this.ᜀ as float[];
					double[] array2 = new double[array.Length];
					int num2 = 0;
					num = 3;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0217;
					default:
					{
						if (false)
						{
						}
						byte[] array3;
						if (array3.Length % 8 != 0)
						{
							num = 6;
							continue;
						}
						int num3 = 0;
						int num4 = array3.Length / 8;
						double[] array4 = new double[num4];
						int num5 = 0;
						num = 10;
						continue;
					}
					}
					break;
				case 2:
				{
					double[] array2;
					return array2;
				}
				case 3:
					goto IL_0154;
				case 4:
					if (type.IsArray)
					{
						num = 5;
						continue;
					}
					goto IL_0286;
				case 5:
					num = 17;
					continue;
				case 6:
					goto IL_014C;
				case 7:
					if (this.ᜀ is float[])
					{
						num = 0;
						continue;
					}
					num = 16;
					continue;
				case 8:
					goto IL_0154;
				case 9:
				{
					float[] array;
					int num2;
					if (num2 >= array.Length)
					{
						num = 2;
						continue;
					}
					double[] array2;
					array2[num2] = (double)array[num2];
					num2++;
					num = 8;
					continue;
				}
				case 10:
					goto IL_01A7;
				case 11:
					goto IL_0081;
				case 13:
				{
					double[] array4;
					return array4;
				}
				case 14:
				{
					byte[] array3 = this.ᜀ as byte[];
					num = 1;
					continue;
				}
				case 15:
					goto IL_01A2;
				case 16:
					if (this.ᜀ is byte[])
					{
						num = 14;
						continue;
					}
					goto IL_0286;
				case 17:
					if (this.ᜀ is double[])
					{
						num = 15;
						continue;
					}
					num = 7;
					continue;
				case 18:
					goto IL_01A7;
				case 19:
				{
					int num4;
					int num5;
					if (num5 >= num4)
					{
						num = 13;
						continue;
					}
					byte[] array3;
					int num3;
					double num6 = BitConverter.ToDouble(array3, num3);
					double[] array4;
					array4[num5] = num6;
					num3 += 8;
					num5++;
					num = 18;
					continue;
				}
				}
				if (this.ᜀ == null)
				{
					num = 11;
					continue;
				}
				type = this.ᜀ.GetType();
				num = 4;
				continue;
				IL_0154:
				num = 9;
				continue;
				IL_01A7:
				num = 19;
			}
			IL_0081:
			goto IL_0217;
			IL_014C:
			return null;
			IL_01A2:
			return this.ᜀ as double[];
			IL_0217:
			return null;
			IL_0286:
			if (true)
			{
			}
			return null;
		}
		}
	}

	// Token: 0x0400346F RID: 13423
	private object ᜀ;
}
