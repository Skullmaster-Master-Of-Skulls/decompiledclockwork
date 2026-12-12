using System;
using System.Collections;
using System.Drawing;
using System.IO;

// Token: 0x02000BBB RID: 3003
internal class spr\u1AD6
{
	// Token: 0x06005E24 RID: 24100 RVA: 0x004AF940 File Offset: 0x004AE940
	internal spr\u1AD6(spr\u25CD A_0, bool A_1)
	{
		this.ᜁ = A_0;
		this.ᜀ = A_1;
	}

	// Token: 0x06005E25 RID: 24101 RVA: 0x004AF964 File Offset: 0x004AE964
	internal MemoryStream ᜃ()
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
		return this.ᜄ;
	}

	// Token: 0x06005E26 RID: 24102 RVA: 0x004AF9A8 File Offset: 0x004AE9A8
	internal MemoryStream ᜂ()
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
		return this.ᜂ;
	}

	// Token: 0x06005E27 RID: 24103 RVA: 0x004AF9EC File Offset: 0x004AE9EC
	internal MemoryStream ᜄ()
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
		return this.ᜃ;
	}

	// Token: 0x06005E28 RID: 24104 RVA: 0x004AFA30 File Offset: 0x004AEA30
	internal int ᜀ(spr\u22EB A_0, spr\u22EB A_1, spr\u2186 A_2, sprᢚ A_3)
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
		this.ᜀ(A_0);
		this.ᜀ(A_1, A_2, A_3);
		this.ᜀ();
		return this.ᜅ.ᜂ().ᜆ() - 1;
	}

	// Token: 0x06005E29 RID: 24105 RVA: 0x004AFA94 File Offset: 0x004AEA94
	internal Hashtable ᜀ(spr\u22EB A_0, spr\u22EB A_1, sprᢚ A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			Hashtable hashtable;
			for (;;)
			{
				IL_004D:
				this.ᜀ(A_0);
				hashtable = new Hashtable();
				sprᢚ sprᢚ = spr\u1AD6.ᜀ(A_2);
				int num = 0;
				for (;;)
				{
					IL_0063:
					int num2 = 3;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0063;
						}
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							return hashtable;
						case 1:
							goto IL_006E;
						case 2:
						{
							if (num >= sprᢚ.ᜁ())
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							spr\u2388 spr_u = new spr\u2388(A_3);
							int num3 = (int)sprᢚ.ᜁ(num);
							this.ᜀ(num3, A_1, spr_u, null);
							hashtable[num] = spr_u;
							num++;
							num2 = 1;
							continue;
						}
						case 3:
							goto IL_006E;
						}
						goto IL_004D;
						IL_006E:
						num2 = 2;
					}
				}
			}
			return hashtable;
		}
		}
	}

	// Token: 0x06005E2A RID: 24106 RVA: 0x004AFB78 File Offset: 0x004AEB78
	private void ᜀ(int A_0, spr\u22EB A_1, spr\u2388 A_2, spr\u25FD A_3)
	{
		for (;;)
		{
			this.ᜁ.ᜂ().Position = (long)((ulong)A_1.ᜃ + (ulong)((long)this.ᜆ.ᜂ().ᜅ(A_0)));
			short num = this.ᜁ.ᜅ();
			this.ᜁ.ᜂ().Position -= 2L;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					A_3 = new spr\u25FD();
					goto IL_00CA;
				case 1:
					if (num < 0)
					{
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CA;
					default:
						goto IL_00ED;
					}
					break;
				case 2:
					if (spr\u25FD.ᜁ(A_3, null))
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_00A7;
				case 3:
					goto IL_00C1;
				case 4:
					goto IL_00A7;
				}
				break;
				IL_00A7:
				num2 = 1;
				continue;
				IL_00CA:
				num2 = 4;
			}
		}
		IL_00C1:
		this.ᜀ(A_2, A_1, A_3);
		return;
		IL_00ED:
		if (false)
		{
		}
		this.ᜀ(A_2, A_3);
	}

	// Token: 0x06005E2B RID: 24107 RVA: 0x004AFC84 File Offset: 0x004AEC84
	private void ᜀ(spr\u2388 A_0, spr\u22EB A_1, spr\u25FD A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜁ.ᜅ();
				this.ᜁ.ᜅ();
				this.ᜁ.ᜅ();
				this.ᜁ.ᜅ();
				this.ᜁ.ᜅ();
				int num = 19;
				for (;;)
				{
					spr\u1AD6.GlyphFlags glyphFlags;
					switch (num)
					{
					case 0:
						if ((glyphFlags & spr\u1AD6.GlyphFlags.WeHaveAnXAndYScale) != (spr\u1AD6.GlyphFlags)0)
						{
							num = 1;
							continue;
						}
						num = 14;
						continue;
					case 1:
						this.ᜁ();
						this.ᜁ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011D;
						default:
							if (false)
							{
							}
							num = 13;
							continue;
						}
						break;
					case 2:
						return;
					case 3:
						this.ᜁ();
						this.ᜁ();
						this.ᜁ();
						this.ᜁ();
						num = 20;
						continue;
					case 4:
						num = 17;
						continue;
					case 5:
						this.ᜁ();
						num = 11;
						continue;
					case 6:
					{
						short num2 = this.ᜁ.ᜅ();
						short num3 = this.ᜁ.ᜅ();
						num = 8;
						continue;
					}
					case 7:
						goto IL_0221;
					case 8:
						goto IL_0221;
					case 9:
					{
						int num4 = (int)this.ᜁ.ᜆ();
						this.ᜁ.ᜁ(num4);
						num = 2;
						continue;
					}
					case 10:
					{
						if ((glyphFlags & spr\u1AD6.GlyphFlags.Arg1And2AreWords) != (spr\u1AD6.GlyphFlags)0)
						{
							num = 6;
							continue;
						}
						short num2 = this.ᜁ.ᜃ();
						short num3 = this.ᜁ.ᜃ();
						goto IL_011D;
					}
					case 11:
						goto IL_012E;
					case 12:
						if ((glyphFlags & spr\u1AD6.GlyphFlags.MoreComponents) == (spr\u1AD6.GlyphFlags)0)
						{
							num = 4;
							continue;
						}
						goto IL_02C9;
					case 13:
						goto IL_012E;
					case 14:
						if ((glyphFlags & spr\u1AD6.GlyphFlags.WeHaveATwoByTwo) != (spr\u1AD6.GlyphFlags)0)
						{
							num = 3;
							continue;
						}
						goto IL_012E;
					case 15:
						if ((glyphFlags & spr\u1AD6.GlyphFlags.ArgsAreXYValues) != (spr\u1AD6.GlyphFlags)0)
						{
							num = 16;
							continue;
						}
						goto IL_0306;
					case 16:
					{
						short num2;
						short num3;
						A_2.ᜀ((float)num2, (float)num3);
						num = 18;
						continue;
					}
					case 17:
						if ((glyphFlags & spr\u1AD6.GlyphFlags.WeHaveInstructions) != (spr\u1AD6.GlyphFlags)0)
						{
							num = 9;
							continue;
						}
						return;
					case 18:
						goto IL_0306;
					case 19:
						goto IL_02C9;
					case 20:
						goto IL_012E;
					case 21:
						if ((glyphFlags & spr\u1AD6.GlyphFlags.WeHaveAScale) != (spr\u1AD6.GlyphFlags)0)
						{
							num = 5;
							continue;
						}
						num = 0;
						continue;
					}
					break;
					IL_011D:
					num = 7;
					continue;
					IL_012E:
					if (true)
					{
					}
					long position = this.ᜁ.ᜂ().Position;
					int num5;
					this.ᜀ(num5, A_1, A_0, A_2);
					this.ᜁ.ᜂ().Position = position;
					num = 12;
					continue;
					IL_0221:
					num = 15;
					continue;
					IL_02C9:
					glyphFlags = (spr\u1AD6.GlyphFlags)this.ᜁ.ᜆ();
					num5 = (int)this.ᜁ.ᜆ();
					num = 10;
					continue;
					IL_0306:
					num = 21;
				}
			}
			return;
		}
	}

	// Token: 0x06005E2C RID: 24108 RVA: 0x004AFFBC File Offset: 0x004AEFBC
	private void ᜀ(spr\u2388 A_0, spr\u25FD A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)this.ᜁ.ᜅ();
				this.ᜁ.ᜅ();
				this.ᜁ.ᜅ();
				this.ᜁ.ᜅ();
				this.ᜁ.ᜅ();
				int[] array = new int[num];
				int num2 = 0;
				int num3 = 5;
				for (;;)
				{
					int num5;
					int num6;
					int[] array3;
					int[] array4;
					int num8;
					int num9;
					bool flag;
					int num12;
					int num13;
					bool[] array8;
					switch (num3)
					{
					case 0:
					{
						int num4 = (int)this.ᜁ.ᜆ();
						this.ᜁ.ᜁ(num4);
						byte[] array2 = new byte[num5];
						num6 = 0;
						num3 = 34;
						continue;
					}
					case 1:
					{
						int num7;
						if (num7 >= array.Length)
						{
							num3 = 0;
							continue;
						}
						num3 = 2;
						continue;
					}
					case 2:
					{
						int num7;
						num5 = 1 + ((num5 < array[num7]) ? array[num7] : num5);
						num7++;
						num3 = 32;
						continue;
					}
					case 3:
						goto IL_04B9;
					case 4:
						goto IL_02B9;
					case 5:
						goto IL_0151;
					case 6:
						goto IL_053F;
					case 7:
						return;
					case 8:
						goto IL_05EE;
					case 9:
					{
						PointF pointF = new PointF((float)array3[0], (float)array4[0]);
						pointF = A_1.ᜀ(pointF);
						array3[0] = (int)pointF.X;
						array4[0] = (int)pointF.Y;
						num3 = 6;
						continue;
					}
					case 10:
						num3 = 45;
						continue;
					case 11:
						goto IL_04B9;
					case 12:
						if (num2 >= num)
						{
							num3 = 14;
							continue;
						}
						array[num2] = (int)this.ᜁ.ᜆ();
						num2++;
						num3 = 24;
						continue;
					case 13:
						goto IL_04A5;
					case 14:
					{
						num5 = 0;
						int num7 = 0;
						num3 = 43;
						continue;
					}
					case 15:
					{
						bool[] array5;
						array4[num8] = (array5[5] ? array4[num8] : ((int)this.ᜁ.ᜅ()));
						num3 = 13;
						continue;
					}
					case 16:
					{
						bool[] array6;
						array3[num9] = (int)(this.ᜁ.ᜃ() * (array6[4] ? 1 : -1));
						num3 = 46;
						continue;
					}
					case 17:
						goto IL_05BA;
					case 18:
						if (flag)
						{
							num3 = 28;
							continue;
						}
						goto IL_05BA;
					case 19:
					{
						int num10 = (int)this.ᜁ.ᜃ();
						int num11 = 0;
						num3 = 48;
						continue;
					}
					case 20:
					{
						bool[] array7;
						if (array7[3])
						{
							num3 = 19;
							continue;
						}
						goto IL_02B9;
					}
					case 21:
						goto IL_02CD;
					case 22:
						num3 = 16;
						continue;
					case 23:
					{
						bool[] array6;
						if (array6[1])
						{
							num3 = 22;
							continue;
						}
						num3 = 38;
						continue;
					}
					case 24:
						goto IL_0151;
					case 25:
						array3 = new int[num5];
						num9 = 0;
						num3 = 33;
						continue;
					case 26:
						goto IL_03AB;
					case 27:
					{
						if (num9 >= num5)
						{
							num3 = 41;
							continue;
						}
						byte[] array2;
						bool[] array6 = spr\u1CC6.ᜀ(array2[num9]);
						num3 = 23;
						continue;
					}
					case 28:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03DF;
						default:
							if (false)
							{
							}
							num12++;
							num3 = 17;
							continue;
						}
						break;
					case 29:
						goto IL_0299;
					case 30:
						goto IL_04A5;
					case 31:
						goto IL_05EE;
					case 32:
						goto IL_01C1;
					case 33:
						goto IL_03BF;
					case 34:
						goto IL_02CD;
					case 35:
					{
						bool[] array5;
						if (array5[2])
						{
							num3 = 47;
							continue;
						}
						num3 = 15;
						continue;
					}
					case 36:
					{
						if (num6 >= num5)
						{
							num3 = 25;
							continue;
						}
						byte b = (byte)this.ᜁ.ᜃ();
						byte[] array2;
						array2[num6] = b;
						bool[] array7 = spr\u1CC6.ᜀ(array2[num6]);
						num3 = 20;
						continue;
					}
					case 37:
					{
						int num10;
						int num11;
						if (num11 >= num10)
						{
							num3 = 4;
							continue;
						}
						num6++;
						byte[] array2;
						byte b;
						array2[num6] = b;
						num11++;
						num3 = 29;
						continue;
					}
					case 38:
					{
						bool[] array6;
						array3[num9] = (array6[4] ? array3[num9] : ((int)this.ᜁ.ᜅ()));
						num3 = 26;
						continue;
					}
					case 39:
					{
						if (num13 >= num5)
						{
							num3 = 7;
							continue;
						}
						byte[] array2;
						array8 = spr\u1CC6.ᜀ(array2[num13]);
						flag = array[num12] == num13;
						num3 = 18;
						continue;
					}
					case 40:
					{
						if (num8 >= num5)
						{
							num3 = 10;
							continue;
						}
						byte[] array2;
						bool[] array5 = spr\u1CC6.ᜀ(array2[num8]);
						if (true)
						{
						}
						num3 = 35;
						continue;
					}
					case 41:
						goto IL_03DF;
					case 42:
					{
						bool[] array5;
						array4[num8] = (int)(this.ᜁ.ᜃ() * (array5[5] ? 1 : -1));
						num3 = 30;
						continue;
					}
					case 43:
						goto IL_01C1;
					case 44:
						goto IL_03BF;
					case 45:
						if (spr\u25FD.ᜀ(A_1, null))
						{
							num3 = 9;
							continue;
						}
						goto IL_053F;
					case 46:
						goto IL_03AB;
					case 47:
						num3 = 42;
						continue;
					case 48:
						goto IL_0299;
					}
					break;
					IL_0151:
					num3 = 12;
					continue;
					IL_01C1:
					num3 = 1;
					continue;
					IL_0299:
					num3 = 37;
					continue;
					IL_02B9:
					num6++;
					num3 = 21;
					continue;
					IL_02CD:
					num3 = 36;
					continue;
					IL_03AB:
					num9++;
					num3 = 44;
					continue;
					IL_03BF:
					num3 = 27;
					continue;
					IL_03DF:
					array4 = new int[num5];
					num8 = 0;
					num3 = 3;
					continue;
					IL_04A5:
					num8++;
					num3 = 11;
					continue;
					IL_04B9:
					num3 = 40;
					continue;
					IL_053F:
					num12 = 0;
					num13 = 0;
					num3 = 31;
					continue;
					IL_05BA:
					A_0.ᜁ().ᜀ(array3[num13], array4[num13], array8[0], flag, num13 == 0);
					num13++;
					num3 = 8;
					continue;
					IL_05EE:
					num3 = 39;
				}
			}
			return;
		}
	}

	// Token: 0x06005E2D RID: 24109 RVA: 0x004B05DC File Offset: 0x004AF5DC
	private float ᜁ()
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
		short num = this.ᜁ.ᜅ();
		int num2 = num >> 14;
		float num3 = (float)((num & 16383) / 16383);
		return (float)num2 + num3;
	}

	// Token: 0x06005E2E RID: 24110 RVA: 0x004B063C File Offset: 0x004AF63C
	private void ᜀ(spr\u22EB A_0)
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
		this.ᜁ.ᜂ().Position = (long)((ulong)A_0.ᜃ);
		this.ᜆ = sprᾳ.ᜀ(this.ᜁ, A_0.ᜂ, this.ᜀ);
	}

	// Token: 0x06005E2F RID: 24111 RVA: 0x004B06AC File Offset: 0x004AF6AC
	private void ᜀ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜄ = new MemoryStream();
		spr\u24E2 spr_u24E = new spr\u24E2(this.ᜄ);
		this.ᜅ.ᜀ(spr_u24E);
	}

	// Token: 0x06005E30 RID: 24112 RVA: 0x004B070C File Offset: 0x004AF70C
	private void ᜀ(spr\u22EB A_0, spr\u2186 A_1, sprᢚ A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u24E2 spr_u24E;
			for (;;)
			{
				sprᢚ sprᢚ = spr\u1AD6.ᜀ(A_2);
				this.ᜅ = new sprᾳ(this.ᜀ);
				this.ᜂ = new MemoryStream();
				spr_u24E = new spr\u24E2(this.ᜂ);
				this.ᜃ = new MemoryStream();
				spr\u24E2 spr_u24E2 = new spr\u24E2(this.ᜃ);
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					spr\u1AD6.GlyphFlags glyphFlags;
					object obj;
					int num6;
					int num7;
					int num8;
					switch (num2)
					{
					case 0:
						goto IL_01F0;
					case 1:
					{
						int num3;
						if (num3 > 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_02B6;
					}
					case 2:
					{
						short num4 = this.ᜁ.ᜅ();
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					case 3:
						spr_u24E.ᜀ(0);
						num2 = 21;
						continue;
					case 4:
						if (spr\u1CC6.ᜀ(spr_u24E.ᜀ().Position))
						{
							num2 = 3;
							continue;
						}
						goto IL_02B6;
					case 5:
						goto IL_01F0;
					case 6:
						if ((glyphFlags & spr\u1AD6.GlyphFlags.WeHaveInstructions) != (spr\u1AD6.GlyphFlags)0)
						{
							num2 = 16;
							continue;
						}
						goto IL_01BE;
					case 7:
						goto IL_0219;
					case 8:
						goto IL_0219;
					case 9:
					{
						short num4;
						if (num4 < 0)
						{
							num2 = 19;
							continue;
						}
						this.ᜁ.ᜂ().Position -= 2L;
						int num3;
						byte[] array = this.ᜁ.ᜁ(num3);
						spr_u24E.ᜀ(array, 0, array.Length);
						num2 = 20;
						continue;
					}
					case 10:
					{
						if (obj != null)
						{
							num2 = 15;
							continue;
						}
						int num5 = sprᢚ.ᜅ(sprᢚ.ᜁ() - 1);
						num6 = num5 + 1;
						A_2.ᜂ(num7, num6);
						sprᢚ.ᜂ(num6, num7);
						num2 = 8;
						continue;
					}
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_030E;
						default:
							goto IL_0442;
						}
						break;
					case 12:
					{
						if (num >= sprᢚ.ᜁ())
						{
							num2 = 11;
							continue;
						}
						this.ᜅ.ᜂ().ᜂ((int)spr_u24E.ᜀ().Position);
						num8 = (int)sprᢚ.ᜁ(num);
						this.ᜁ.ᜂ().Position = (long)((ulong)A_0.ᜃ + (ulong)((long)this.ᜆ.ᜂ().ᜅ(num8)));
						int num3 = this.ᜆ.ᜂ().ᜅ(num8 + 1) - this.ᜆ.ᜂ().ᜅ(num8);
						num2 = 1;
						continue;
					}
					case 13:
						if ((glyphFlags & spr\u1AD6.GlyphFlags.MoreComponents) == (spr\u1AD6.GlyphFlags)0)
						{
							num2 = 18;
							continue;
						}
						goto IL_0269;
					case 14:
						goto IL_0269;
					case 15:
						num6 = (int)obj;
						num2 = 7;
						continue;
					case 16:
					{
						int num9 = (int)this.ᜁ.ᜆ();
						byte[] array2 = this.ᜁ.ᜁ(num9);
						spr_u24E.ᜃ(num9);
						spr_u24E.ᜀ(array2, 0, array2.Length);
						goto IL_030E;
					}
					case 17:
						goto IL_01BE;
					case 18:
						num2 = 6;
						continue;
					case 19:
					{
						short num4;
						spr_u24E.ᜃ((int)num4);
						byte[] array3 = this.ᜁ.ᜁ(8);
						spr_u24E.ᜀ(array3, 0, array3.Length);
						num2 = 14;
						continue;
					}
					case 20:
						goto IL_01BE;
					case 21:
						goto IL_02B6;
					}
					break;
					IL_01BE:
					num2 = 4;
					continue;
					IL_01F0:
					num2 = 12;
					continue;
					IL_0219:
					byte[] array4 = this.ᜁ.ᜁ(spr\u1AD6.ᜀ(glyphFlags));
					spr_u24E.ᜃ(num6);
					spr_u24E.ᜀ(array4, 0, array4.Length);
					num2 = 13;
					continue;
					IL_0269:
					glyphFlags = (spr\u1AD6.GlyphFlags)this.ᜁ.ᜆ();
					spr_u24E.ᜃ((int)glyphFlags);
					num7 = (int)this.ᜁ.ᜆ();
					obj = A_2.ᜇ(num7);
					num2 = 10;
					continue;
					IL_02B6:
					A_1.ᜀ(num8).ᜀ(spr_u24E2);
					num++;
					num2 = 0;
					continue;
					IL_030E:
					num2 = 17;
				}
			}
			IL_0442:
			if (false)
			{
			}
			this.ᜅ.ᜂ().ᜂ((int)spr_u24E.ᜀ().Position);
			return;
		}
		}
	}

	// Token: 0x06005E31 RID: 24113 RVA: 0x004B0B80 File Offset: 0x004AFB80
	private static int ᜀ(spr\u1AD6.GlyphFlags A_0)
	{
		int num = 0;
		int num2;
		for (;;)
		{
			int num3;
			switch (num)
			{
			case 1:
				return num2;
			case 2:
				num3 = 2;
				goto IL_010C;
			case 3:
				num2 += 4;
				goto IL_0057;
			case 4:
				num = 2;
				continue;
			case 5:
				if ((A_0 & spr\u1AD6.GlyphFlags.WeHaveAScale) != (spr\u1AD6.GlyphFlags)0)
				{
					num = 9;
					continue;
				}
				if (true)
				{
				}
				num = 6;
				continue;
			case 6:
				if ((A_0 & spr\u1AD6.GlyphFlags.WeHaveAnXAndYScale) != (spr\u1AD6.GlyphFlags)0)
				{
					num = 3;
					continue;
				}
				num = 7;
				continue;
			case 7:
				if ((A_0 & spr\u1AD6.GlyphFlags.WeHaveATwoByTwo) != (spr\u1AD6.GlyphFlags)0)
				{
					num = 10;
					continue;
				}
				return num2;
			case 8:
				return num2;
			case 9:
				num2 += 2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0057;
				default:
					if (false)
					{
					}
					num = 12;
					continue;
				}
				break;
			case 10:
				num2 += 8;
				num = 1;
				continue;
			case 11:
				num3 = 4;
				goto IL_010C;
			case 12:
				return num2;
			}
			if ((A_0 & spr\u1AD6.GlyphFlags.Arg1And2AreWords) == (spr\u1AD6.GlyphFlags)0)
			{
				num = 4;
				continue;
			}
			num = 11;
			continue;
			IL_0057:
			num = 8;
			continue;
			IL_010C:
			num2 = num3;
			num = 5;
		}
		return num2;
	}

	// Token: 0x06005E32 RID: 24114 RVA: 0x004B0CBC File Offset: 0x004AFCBC
	private static sprᢚ ᜀ(sprᢚ A_0)
	{
		switch (0)
		{
		default:
		{
			sprᢚ sprᢚ;
			for (;;)
			{
				for (;;)
				{
					sprᢚ = new sprᢚ();
					int num = 0;
					if (true)
					{
					}
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return sprᢚ;
						case 1:
							goto IL_0042;
						case 2:
							if (num >= A_0.ᜁ())
							{
								num2 = 0;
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
								int num4 = (int)A_0.ᜁ(num);
								sprᢚ.ᜂ(num4, num3);
								num++;
								num2 = 3;
								continue;
							}
							}
							break;
						case 3:
							goto IL_0042;
						}
						break;
						IL_0042:
						num2 = 2;
					}
				}
			}
			return sprᢚ;
		}
		}
	}

	// Token: 0x0400406E RID: 16494
	private readonly bool ᜀ;

	// Token: 0x0400406F RID: 16495
	private readonly spr\u25CD ᜁ;

	// Token: 0x04004070 RID: 16496
	private MemoryStream ᜂ;

	// Token: 0x04004071 RID: 16497
	private MemoryStream ᜃ;

	// Token: 0x04004072 RID: 16498
	private MemoryStream ᜄ;

	// Token: 0x04004073 RID: 16499
	private sprᾳ ᜅ;

	// Token: 0x04004074 RID: 16500
	private sprᾳ ᜆ;

	// Token: 0x02000BBC RID: 3004
	[Flags]
	private enum GlyphFlags
	{
		// Token: 0x04004076 RID: 16502
		Arg1And2AreWords = 1,
		// Token: 0x04004077 RID: 16503
		ArgsAreXYValues = 2,
		// Token: 0x04004078 RID: 16504
		RoundXYToGrid = 4,
		// Token: 0x04004079 RID: 16505
		WeHaveAScale = 8,
		// Token: 0x0400407A RID: 16506
		MoreComponents = 32,
		// Token: 0x0400407B RID: 16507
		WeHaveAnXAndYScale = 64,
		// Token: 0x0400407C RID: 16508
		WeHaveATwoByTwo = 128,
		// Token: 0x0400407D RID: 16509
		WeHaveInstructions = 256,
		// Token: 0x0400407E RID: 16510
		UseMyMetrics = 512
	}
}
