using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Common;

// Token: 0x02000865 RID: 2149
internal class sprᱯ : spr៤
{
	// Token: 0x06004226 RID: 16934 RVA: 0x00353428 File Offset: 0x00352428
	public sprᱯ(spr\u20DA A_0)
		: base(A_0)
	{
	}

	// Token: 0x06004227 RID: 16935 RVA: 0x00353460 File Offset: 0x00352460
	public sprᱯ(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
		: base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x06004228 RID: 16936 RVA: 0x0035349C File Offset: 0x0035249C
	public virtual bool ᜀ(int A_0)
	{
		if (A_0 >= 0)
		{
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
				break;
			}
			return A_0 < (int)base.ᜣ().ᜇ().ᜁ();
		}
		return false;
	}

	// Token: 0x06004229 RID: 16937 RVA: 0x003534F4 File Offset: 0x003524F4
	public virtual sprᠩ ᜁ(int A_0)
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
		return this.ᜂ(A_0);
	}

	// Token: 0x0600422A RID: 16938 RVA: 0x00353538 File Offset: 0x00352538
	public void ᜀ(int A_0, spr\u1FF1 A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u2545 spr_u = new spr\u2545(base.ᜥ().ᜀ().ᜁ());
			try
			{
				for (;;)
				{
					uint num = base.ᜣ().ᜏ().ᜀ()
						.ᜀ(A_0);
					uint num2 = base.ᜣ().ᜏ().ᜀ()
						.ᜀ(A_0 + 1);
					int num3 = 17;
					for (;;)
					{
						int num4;
						spr\u20B8 spr_u20B;
						ushort num6;
						switch (num3)
						{
						case 0:
							goto IL_02EA;
						case 1:
							num4 += 4;
							num3 = 11;
							continue;
						case 2:
							goto IL_0234;
						case 3:
							goto IL_030D;
						case 4:
							num4 = 4;
							num3 = 0;
							continue;
						case 5:
							goto IL_01CA;
						case 6:
							num3 = 19;
							continue;
						case 7:
							num3 = 13;
							continue;
						case 8:
							num4 += 2;
							num3 = 5;
							continue;
						case 9:
							num3 = 22;
							continue;
						case 10:
							num4 += 8;
							num3 = 27;
							continue;
						case 11:
							goto IL_01CA;
						case 12:
							goto IL_02EA;
						case 13:
							goto IL_014A;
						case 14:
							A_1.ᜄ(spr_u20B);
							num3 = 3;
							continue;
						case 15:
							if (!A_1.ᜂ(spr_u20B))
							{
								num3 = 14;
								continue;
							}
							goto IL_030D;
						case 16:
							num3 = 2;
							continue;
						case 17:
						{
							if (Math.Abs((long)((ulong)(num2 - num))) <= 0L)
							{
								num3 = 6;
								continue;
							}
							spr_u.ᜀ((long)((ulong)(base.ᜨ() + num)));
							short num5 = spr_u.ᜎ();
							num3 = 21;
							continue;
						}
						case 18:
							if ((num6 & 128) != 0)
							{
								num3 = 10;
								continue;
							}
							goto IL_01F1;
						case 19:
							goto IL_0245;
						case 20:
							if ((num6 & 32) == 0)
							{
								num3 = 9;
								continue;
							}
							goto IL_018B;
						case 21:
						{
							short num5;
							if (num5 >= 0)
							{
								num3 = 7;
								continue;
							}
							spr_u.ᜀ(spr_u.ᜊ() + 8L);
							num3 = 24;
							continue;
						}
						case 22:
							goto IL_036D;
						case 23:
							if ((num6 & 64) != 0)
							{
								num3 = 1;
								continue;
							}
							goto IL_01CA;
						case 24:
							goto IL_018B;
						case 25:
							if ((num6 & 8) != 0)
							{
								num3 = 8;
								continue;
							}
							num3 = 23;
							continue;
						case 26:
							if ((num6 & 1) != 0)
							{
								num3 = 4;
								continue;
							}
							num4 = 2;
							num3 = 12;
							continue;
						case 27:
							goto IL_01F1;
						case 28:
							if ((num6 & 32) != 0)
							{
								num3 = 26;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_014A;
							default:
								if (false)
								{
								}
								num3 = 16;
								continue;
							}
							break;
						}
						break;
						IL_018B:
						num6 = spr_u.ᜄ();
						spr_u20B = new spr\u20B8((int)spr_u.ᜄ());
						num3 = 15;
						continue;
						IL_01CA:
						num3 = 18;
						continue;
						IL_01F1:
						spr_u.ᜀ(spr_u.ᜊ() + (long)num4);
						num3 = 20;
						continue;
						IL_02EA:
						num3 = 25;
						continue;
						IL_030D:
						num3 = 28;
					}
				}
				IL_014A:
				IL_0234:
				IL_0245:
				IL_036D:;
			}
			finally
			{
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_03AA;
					case 1:
						((IDisposable)spr_u).Dispose();
						num3 = 0;
						continue;
					}
					if (spr_u == null)
					{
						break;
					}
					num3 = 1;
				}
				IL_03AA:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x0600422B RID: 16939 RVA: 0x00353918 File Offset: 0x00352918
	private sprᠩ ᜂ(int A_0)
	{
		int num = 14;
		spr\u2545 spr_u = new spr\u2545(base.ᜥ().ᜀ().ᜁ());
		sprᠩ sprᠩ;
		try
		{
			this.ᜀ(spr_u, A_0, out sprᠩ, 0);
			sprᠩ.ᜀ((int)base.ᜣ().ᜁ().ᜌ());
		}
		catch (EndOfStreamException ex)
		{
			spr\u2358.ᜀ(string.Format(PdfNamedAction.b("ﲋ\uef8d\ue28f\ue191ﶓ\uf895ﾗ몙\uf39b\uf89d肟얡좣\udfa5\ud8a7슩辫햭肯쾱钳킵\ud9b7펹킻\udbbd꒿\uecc1\ue4c3ꏅ냇꧉꧋뻍\ua4cf믑믓룕\ue2d7龎ꟛ\uefdd鷟", num), A_0, ex.ToString()));
			sprᠩ = new sprᠩ();
			sprᠩ.ᜀ((int)base.ᜣ().ᜁ().ᜌ());
			sprᠩ.ᜀ(GliphStateEnum.ParsedWithErrors);
		}
		finally
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_00E3;
				case 2:
					((IDisposable)spr_u).Dispose();
					num2 = 1;
					continue;
				}
				if (spr_u == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E5;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
			}
			IL_00E3:
			IL_00E5:;
		}
		if (true)
		{
		}
		return sprᠩ;
	}

	// Token: 0x0600422C RID: 16940 RVA: 0x00353A3C File Offset: 0x00352A3C
	private void ᜀ(spr\u2545 A_0, int A_1, out sprᠩ A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			double num3;
			double num4;
			spr\u224C spr_u224C;
			double num5;
			double num6;
			for (;;)
			{
				uint num = base.ᜣ().ᜏ().ᜀ()
					.ᜀ(A_1);
				uint num2 = base.ᜣ().ᜏ().ᜀ()
					.ᜀ(A_1 + 1);
				num3 = 0.0;
				num4 = 0.0;
				spr_u224C = new spr\u224C();
				num5 = 0.0;
				num6 = 0.0;
				int num7 = 4;
				for (;;)
				{
					switch (num7)
					{
					case 0:
						goto IL_0211;
					case 1:
						goto IL_013A;
					case 2:
						if (A_1 <= base.ᜣ().ᜈ().ᜁ()
							.ᜀ() - 1)
						{
							num7 = 8;
							continue;
						}
						num3 = (double)base.ᜣ().ᜅ().ᜂ();
						num5 = (double)base.ᜣ().ᜈ().ᜀ()[A_1 - base.ᜣ().ᜈ().ᜁ()
							.ᜀ()];
						num7 = 1;
						continue;
					case 3:
						goto IL_013A;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0211;
						default:
							if (false)
							{
							}
							if (base.ᜣ().ᜈ().ᜁ()
								.ᜀ() == 1)
							{
								num7 = 7;
								continue;
							}
							num7 = 2;
							continue;
						}
						break;
					case 5:
					{
						A_2 = new sprᠩ();
						short num8;
						this.ᜀ(A_0, A_1, A_2, num, num8);
						num7 = 10;
						continue;
					}
					case 6:
						if (Math.Abs((long)((ulong)(num2 - num))) > 0L)
						{
							num7 = 13;
							continue;
						}
						A_2 = new sprᠩ();
						A_2.ᜀ(new sprᠩ.ᜀ(base.ᜥ(), new spr\u20B8(A_1), new byte[0]));
						num7 = 12;
						continue;
					case 7:
						num3 = (double)base.ᜣ().ᜈ().ᜁ()
							.ᜀ(0)
							.ᜀ;
						num5 = (double)base.ᜣ().ᜈ().ᜀ()[0];
						num7 = 0;
						continue;
					case 8:
						num3 = (double)base.ᜣ().ᜈ().ᜁ()
							.ᜀ(A_1)
							.ᜀ;
						num5 = (double)base.ᜣ().ᜈ().ᜁ()
							.ᜀ(A_1)
							.ᜁ;
						num7 = 3;
						continue;
					case 9:
						goto IL_01CE;
					case 10:
						goto IL_0135;
					case 11:
					{
						short num8;
						if (num8 > -1)
						{
							num7 = 5;
							continue;
						}
						spr\u17C0 spr_u17C = new spr\u17C0();
						A_2 = spr_u17C;
						this.ᜀ(A_0, A_1, A_3, spr_u17C);
						num7 = 9;
						continue;
					}
					case 12:
						goto IL_02DF;
					case 13:
					{
						A_0.ᜀ((long)((ulong)(base.ᜨ() + num)));
						short num8 = A_0.ᜎ();
						short num9 = A_0.ᜏ();
						short num10 = A_0.ᜏ();
						short num11 = A_0.ᜏ();
						short num12 = A_0.ᜏ();
						spr_u224C = new spr\u224C();
						spr_u224C.ᜀ = (double)num9;
						spr_u224C.ᜂ = (double)num11;
						spr_u224C.ᜁ = (double)num10;
						spr_u224C.ᜃ = (double)num12;
						num4 = (double)num10;
						if (true)
						{
						}
						num7 = 11;
						continue;
					}
					}
					break;
					IL_013A:
					num7 = 6;
					continue;
					IL_0211:
					goto IL_013A;
				}
			}
			IL_0135:
			IL_01CE:
			IL_02DF:
			A_2.ᜂ(num5);
			A_2.ᜁ(num6);
			A_2.ᜀ(num3);
			A_2.ᜃ(num4);
			A_2.ᜀ(spr_u224C);
			return;
		}
		}
	}

	// Token: 0x0600422D RID: 16941 RVA: 0x00353DF4 File Offset: 0x00352DF4
	private void ᜀ(spr\u2545 A_0, int A_1, sprᠩ A_2, uint A_3, short A_4)
	{
		switch (0)
		{
		default:
		{
			int num = 13;
			for (;;)
			{
				int num2;
				ushort[] array;
				int num5;
				double[] array3;
				int num10;
				int num11;
				double[] array4;
				int num13;
				short[] array6;
				int num14;
				double num17;
				double num18;
				int num21;
				bool flag;
				int num24;
				double num25;
				double num26;
				int num27;
				int num28;
				int num29;
				switch (num)
				{
				case 0:
					num = 98;
					continue;
				case 1:
					goto IL_03A2;
				case 2:
				{
					int num3;
					if (num2 == (int)(array[num3] + 1))
					{
						num = 86;
						continue;
					}
					num = 89;
					continue;
				}
				case 3:
				{
					int num4;
					if (num2 == num4 + 1)
					{
						num = 82;
						continue;
					}
					goto IL_01FF;
				}
				case 4:
					goto IL_0ABB;
				case 5:
				{
					if (true)
					{
					}
					short[] array2;
					array2[num5] = (short)A_0.ᜇ();
					num = 8;
					continue;
				}
				case 6:
				{
					int num6 = (int)A_0.ᜇ();
					int num7 = 0;
					num = 14;
					continue;
				}
				case 7:
				{
					if (num5 == 0)
					{
						num = 100;
						continue;
					}
					short[] array2;
					array3[num5] = (double)array2[num5] + array3[num5 - 1];
					num = 110;
					continue;
				}
				case 8:
					goto IL_0B4A;
				case 9:
					num = 15;
					continue;
				case 10:
					goto IL_0965;
				case 11:
					goto IL_0FF3;
				case 12:
					goto IL_0E3E;
				case 14:
					goto IL_0CA5;
				case 15:
				{
					int num9;
					int num8 = num9 + num10;
					A_2.ᜀ().ᜀ().ᜀ(new spr\u2275((array3[num11] + 2.0 * array3[num9 + 1]) / 3.0, (array4[num11] + 2.0 * array4[num9 + 1]) / 3.0, (5.0 * array3[num9 + 1] + array3[num9 + 2]) / 6.0, (5.0 * array4[num9 + 1] + array4[num9 + 2]) / 6.0, (array3[num9 + 1] + array3[num9 + 2]) / 2.0, (array4[num9 + 1] + array4[num9 + 2]) / 2.0));
					int num12 = num9 + 2;
					num = 37;
					continue;
				}
				case 16:
				{
					byte[] array5;
					if ((array5[num13] & 32) != 0)
					{
						num = 28;
						continue;
					}
					array6[num13] = A_0.ᜎ();
					num = 42;
					continue;
				}
				case 17:
					goto IL_12C7;
				case 18:
				{
					int num9;
					num14 = num9;
					goto IL_10CE;
				}
				case 19:
					num = 22;
					continue;
				case 20:
				{
					byte[] array5;
					if ((array5[num2] & 1) == 0)
					{
						num = 19;
						continue;
					}
					goto IL_1136;
				}
				case 21:
					num = 20;
					continue;
				case 22:
				{
					int num3;
					byte[] array5;
					if ((array5[(int)array[num3]] & 1) != 0)
					{
						num = 72;
						continue;
					}
					goto IL_1136;
				}
				case 23:
					goto IL_0E3E;
				case 24:
				{
					byte[] array5;
					if ((array5[num13] & 4) != 0)
					{
						num = 73;
						continue;
					}
					num = 16;
					continue;
				}
				case 25:
				{
					int num15;
					ushort num16;
					if (num15 < (int)num16)
					{
						num = 35;
						continue;
					}
					goto IL_028A;
				}
				case 26:
					goto IL_0E3E;
				case 27:
					goto IL_0FBA;
				case 28:
					array6[num13] = 0;
					num = 75;
					continue;
				case 29:
					array4[num13] = (double)array6[num13];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0D20;
					default:
						if (false)
						{
						}
						num = 43;
						continue;
					}
					break;
				case 30:
					goto IL_0B4A;
				case 31:
					goto IL_0256;
				case 32:
				{
					int num3;
					int num4 = (int)array[num3];
					A_2.ᜀ().ᜀ().ᜀ(new spr\u2522(num17, num18));
					num3++;
					num = 63;
					continue;
				}
				case 33:
					goto IL_12A1;
				case 34:
				{
					int num15;
					short[] array2 = new short[num15];
					array3 = new double[num15];
					num5 = 0;
					num = 64;
					continue;
				}
				case 35:
				{
					ushort num16;
					int num15 = (int)num16;
					num = 60;
					continue;
				}
				case 36:
				{
					ushort num19 = A_0.ᜄ();
					byte[] array7 = new byte[(int)num19];
					int num20 = 0;
					num = 70;
					continue;
				}
				case 37:
					goto IL_0A60;
				case 38:
				{
					int num15 = 0;
					ushort[] array8 = array;
					num21 = 0;
					num = 94;
					continue;
				}
				case 39:
					goto IL_0A1D;
				case 40:
					goto IL_0FBA;
				case 41:
					goto IL_0CA5;
				case 42:
					goto IL_0965;
				case 43:
					goto IL_0FF3;
				case 44:
					goto IL_0AE5;
				case 45:
					goto IL_0ABB;
				case 46:
					if (!flag)
					{
						num = 21;
						continue;
					}
					goto IL_01FF;
				case 47:
					goto IL_0D20;
				case 48:
				{
					int num15;
					if (num13 >= num15)
					{
						num = 78;
						continue;
					}
					num = 24;
					continue;
				}
				case 49:
				{
					int num15;
					int num22;
					if (num22 >= num15)
					{
						num = 79;
						continue;
					}
					byte[] array5;
					byte[] array9 = array5;
					int num23 = num22;
					array9[num23] &= 1;
					num22++;
					num = 92;
					continue;
				}
				case 50:
					goto IL_0A60;
				case 51:
				{
					ushort num19;
					int num20;
					if (num20 >= (int)num19)
					{
						num = 38;
						continue;
					}
					byte[] array7;
					array7[num20] = A_0.ᜇ();
					num20++;
					num = 44;
					continue;
				}
				case 52:
				{
					int num15;
					num15++;
					byte[] array5 = new byte[num15];
					num24 = 0;
					num = 55;
					continue;
				}
				case 53:
					num = 18;
					continue;
				case 54:
					goto IL_12E9;
				case 55:
					goto IL_0876;
				case 56:
					goto IL_0B4A;
				case 57:
				{
					short[] array2;
					array2[num5] = 0;
					num = 107;
					continue;
				}
				case 58:
				{
					int num3;
					if (num2 > (int)array[num3])
					{
						num = 32;
						continue;
					}
					num = 3;
					continue;
				}
				case 59:
					goto IL_09BF;
				case 60:
					goto IL_028A;
				case 61:
					goto IL_0E3E;
				case 62:
				{
					byte b;
					if ((b & 8) != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0256;
				}
				case 63:
					goto IL_12C7;
				case 64:
					goto IL_09BF;
				case 65:
					goto IL_0B92;
				case 66:
					goto IL_04AA;
				case 67:
					num25 = array3[num2];
					num26 = array4[num2];
					A_2.ᜀ().ᜀ().ᜀ(new spr\u2440(num25, num26));
					num = 83;
					continue;
				case 68:
				{
					int num8;
					int num12;
					if (num12 > num8 - 1)
					{
						num = 108;
						continue;
					}
					A_2.ᜀ().ᜀ().ᜀ(new spr\u2275((array3[num12 - 1] + 5.0 * array3[num12]) / 6.0, (array4[num12 - 1] + 5.0 * array4[num12]) / 6.0, (5.0 * array3[num12] + array3[num12 + 1]) / 6.0, (5.0 * array4[num12] + array4[num12 + 1]) / 6.0, (array3[num12] + array3[num12 + 1]) / 2.0, (array4[num12] + array4[num12 + 1]) / 2.0));
					num12++;
					num = 50;
					continue;
				}
				case 69:
				{
					int num15;
					if (num24 >= num15)
					{
						num = 34;
						continue;
					}
					byte b = A_0.ᜇ();
					byte[] array5;
					array5[num24] = b;
					num = 62;
					continue;
				}
				case 70:
					goto IL_0AE5;
				case 71:
					goto IL_0E3E;
				case 72:
				{
					int num3;
					num25 = array3[(int)array[num3]];
					num26 = array4[(int)array[num3]];
					num17 = num25;
					num18 = num26;
					A_2.ᜀ().ᜀ().ᜀ(new spr\u17BD(num25, num26));
					num2--;
					num = 90;
					continue;
				}
				case 73:
					num = 74;
					continue;
				case 74:
				{
					byte[] array5;
					if ((array5[num13] & 32) != 0)
					{
						num = 47;
						continue;
					}
					array6[num13] = (short)(-(short)A_0.ᜇ());
					num = 84;
					continue;
				}
				case 75:
					goto IL_0965;
				case 76:
				{
					int num15;
					array6 = new short[num15];
					array4 = new double[num15];
					num13 = 0;
					num = 104;
					continue;
				}
				case 77:
					goto IL_04AA;
				case 78:
				{
					int num4 = -1;
					int num22 = 0;
					num = 1;
					continue;
				}
				case 79:
				{
					int num3 = 0;
					num = 17;
					continue;
				}
				case 80:
				{
					int num15;
					if (num5 >= num15)
					{
						num = 76;
						continue;
					}
					num = 93;
					continue;
				}
				case 81:
				{
					int num6;
					int num7;
					if (num7 >= num6)
					{
						num = 31;
						continue;
					}
					num24++;
					byte[] array5;
					byte b;
					array5[num24] = b;
					num7++;
					num = 41;
					continue;
				}
				case 82:
					num = 46;
					continue;
				case 83:
					goto IL_0E3E;
				case 84:
					goto IL_0965;
				case 85:
					num27 = num2;
					num = 65;
					continue;
				case 86:
				{
					int num4;
					num27 = num4 + 1;
					num = 103;
					continue;
				}
				case 87:
				{
					int num4;
					int num9;
					if (num9 != num4)
					{
						num = 53;
						continue;
					}
					num = 91;
					continue;
				}
				case 88:
					goto IL_0876;
				case 89:
				{
					byte[] array5;
					if ((array5[num2] & 1) != 0)
					{
						num = 85;
						continue;
					}
					num2++;
					num10++;
					num = 45;
					continue;
				}
				case 90:
					goto IL_02A1;
				case 91:
				{
					int num3;
					num14 = (int)array[num3];
					goto IL_10CE;
				}
				case 92:
					goto IL_03A2;
				case 93:
				{
					byte[] array5;
					if ((array5[num5] & 2) != 0)
					{
						num = 0;
						continue;
					}
					num = 109;
					continue;
				}
				case 94:
					goto IL_0A1D;
				case 95:
					switch (num28)
					{
					case 0:
						num25 = array3[num27];
						num26 = array4[num27];
						A_2.ᜀ().ᜀ().ᜀ(new spr\u2440(num25, num26));
						num = 101;
						continue;
					case 1:
					{
						num25 = array3[num27];
						num26 = array4[num27];
						int num9;
						A_2.ᜀ().ᜀ().ᜀ(new spr\u2275((array3[num11] + 2.0 * array3[num9 + 1]) / 3.0, (array4[num11] + 2.0 * array4[num9 + 1]) / 3.0, (2.0 * array3[num9 + 1] + array3[num27]) / 3.0, (2.0 * array4[num9 + 1] + array4[num27]) / 3.0, num25, num26));
						num = 71;
						continue;
					}
					case 2:
					{
						num25 = array3[num27];
						num26 = array4[num27];
						int num9;
						A_2.ᜀ().ᜀ().ᜀ(new spr\u2275((-array3[num11] + 4.0 * array3[num9 + 1]) / 3.0, (-array4[num11] + 4.0 * array4[num9 + 1]) / 3.0, (4.0 * array3[num9 + 2] - array3[num27]) / 3.0, (4.0 * array4[num9 + 2] - array4[num27]) / 3.0, array3[num27], array4[num27]));
						num = 12;
						continue;
					}
					case 3:
					{
						int num9;
						A_2.ᜀ().ᜀ().ᜀ(new spr\u2275((array3[num11] + 2.0 * array3[num9 + 1]) / 3.0, (array4[num11] + 2.0 * array4[num9 + 1]) / 3.0, (5.0 * array3[num9 + 1] + array3[num9 + 2]) / 6.0, (5.0 * array4[num9 + 1] + array4[num9 + 2]) / 6.0, (array3[num9 + 1] + array3[num9 + 2]) / 2.0, (array4[num9 + 1] + array4[num9 + 2]) / 2.0));
						A_2.ᜀ().ᜀ().ᜀ(new spr\u2275((array3[num9 + 1] + 5.0 * array3[num9 + 2]) / 6.0, (array4[num9 + 1] + 5.0 * array4[num9 + 2]) / 6.0, (5.0 * array3[num9 + 2] + array3[num9 + 3]) / 6.0, (5.0 * array4[num9 + 2] + array4[num9 + 3]) / 6.0, (array3[num9 + 3] + array3[num9 + 2]) / 2.0, (array4[num9 + 3] + array4[num9 + 2]) / 2.0));
						num25 = array3[num27];
						num26 = array4[num27];
						A_2.ᜀ().ᜀ().ᜀ(new spr\u2275((array3[num9 + 2] + 5.0 * array3[num9 + 3]) / 6.0, (array4[num9 + 2] + 5.0 * array4[num9 + 3]) / 6.0, (2.0 * array3[num9 + 3] + array3[num27]) / 3.0, (2.0 * array4[num9 + 3] + array4[num27]) / 3.0, num25, num26));
						num = 23;
						continue;
					}
					default:
						num = 9;
						continue;
					}
					break;
				case 96:
				{
					int num3;
					if (num3 >= array.Length)
					{
						num = 54;
						continue;
					}
					num17 = 0.0;
					num18 = 0.0;
					flag = false;
					int num4;
					num2 = num4 + 1;
					num = 66;
					continue;
				}
				case 97:
					goto IL_02A1;
				case 98:
				{
					byte[] array5;
					if ((array5[num5] & 16) != 0)
					{
						num = 5;
						continue;
					}
					short[] array2;
					array2[num5] = (short)(-(short)A_0.ᜇ());
					num = 30;
					continue;
				}
				case 99:
					if (num13 == 0)
					{
						num = 29;
						continue;
					}
					array4[num13] = (double)array6[num13] + array4[num13 - 1];
					num = 11;
					continue;
				case 100:
				{
					short[] array2;
					array3[num5] = (double)array2[num5];
					num = 106;
					continue;
				}
				case 101:
					goto IL_0E3E;
				case 102:
					return;
				case 103:
					goto IL_0B92;
				case 104:
					goto IL_12A1;
				case 105:
				{
					byte[] array5;
					if ((array5[num2] & 1) != 0)
					{
						num = 67;
						continue;
					}
					int num9 = num2 - 1;
					num = 87;
					continue;
				}
				case 106:
					goto IL_111F;
				case 107:
					goto IL_0B4A;
				case 108:
				{
					num25 = array3[num27];
					num26 = array4[num27];
					int num8;
					A_2.ᜀ().ᜀ().ᜀ(new spr\u2275((array3[num8 - 1] + 5.0 * array3[num8]) / 6.0, (array4[num8 - 1] + 5.0 * array4[num8]) / 6.0, (2.0 * array3[num8] + array3[num27]) / 3.0, (2.0 * array4[num8] + array4[num27]) / 3.0, num25, num26));
					num = 61;
					continue;
				}
				case 109:
				{
					byte[] array5;
					if ((array5[num5] & 16) != 0)
					{
						num = 57;
						continue;
					}
					short[] array2;
					array2[num5] = A_0.ᜎ();
					num = 56;
					continue;
				}
				case 110:
					goto IL_111F;
				case 111:
				{
					ushort[] array8;
					if (num21 >= array8.Length)
					{
						num = 52;
						continue;
					}
					ushort num16 = array8[num21];
					num = 25;
					continue;
				}
				case 112:
					if (num29 >= (int)A_4)
					{
						num = 36;
						continue;
					}
					array[num29] = A_0.ᜄ();
					num29++;
					num = 40;
					continue;
				}
				if (A_4 == 0)
				{
					num = 102;
					continue;
				}
				array = new ushort[(int)A_4];
				num29 = 0;
				num = 27;
				continue;
				IL_01FF:
				num = 105;
				continue;
				IL_0256:
				num24++;
				num = 88;
				continue;
				IL_028A:
				num21++;
				num = 39;
				continue;
				IL_02A1:
				flag = true;
				num = 26;
				continue;
				IL_03A2:
				num = 49;
				continue;
				IL_04AA:
				num = 58;
				continue;
				IL_0876:
				num = 69;
				continue;
				IL_0965:
				num = 99;
				continue;
				IL_09BF:
				num = 80;
				continue;
				IL_0A1D:
				num = 111;
				continue;
				IL_0A60:
				num = 68;
				continue;
				IL_0ABB:
				num = 2;
				continue;
				IL_0AE5:
				num = 51;
				continue;
				IL_0B4A:
				num = 7;
				continue;
				IL_0B92:
				num28 = num10;
				num = 95;
				continue;
				IL_0CA5:
				num = 81;
				continue;
				IL_0D20:
				array6[num13] = (short)A_0.ᜇ();
				num = 10;
				continue;
				IL_0E3E:
				num2++;
				num = 77;
				continue;
				IL_0FBA:
				num = 112;
				continue;
				IL_0FF3:
				num13++;
				num = 33;
				continue;
				IL_10CE:
				num11 = num14;
				num27 = 0;
				num10 = 0;
				num = 4;
				continue;
				IL_111F:
				num5++;
				num = 59;
				continue;
				IL_1136:
				num25 = array3[num2];
				num26 = array4[num2];
				num17 = num25;
				num18 = num26;
				A_2.ᜀ().ᜀ().ᜀ(new spr\u17BD(num25, num26));
				num = 97;
				continue;
				IL_12A1:
				num = 48;
				continue;
				IL_12C7:
				num = 96;
			}
			return;
			IL_12E9:
			uint num30 = (uint)A_0.ᜊ();
			A_0.ᜀ((long)((ulong)(base.ᜨ() + A_3)));
			byte[] array10 = A_0.ᜁ((int)(num30 - (base.ᜨ() + A_3)));
			A_2.ᜀ(new sprᠩ.ᜀ(base.ᜥ(), new spr\u20B8(A_1), array10));
			return;
		}
		}
	}

	// Token: 0x0600422E RID: 16942 RVA: 0x00355134 File Offset: 0x00354134
	internal bool ᜂ(sprᠩ A_0)
	{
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
			if (A_0.ᜅ() != sprᠩ.ᜀ.ᜃ)
			{
				string text = sprᱯ.ᜀ(A_0);
				return this.ᜄ.ContainsKey(text);
			}
			break;
		}
		return false;
	}

	// Token: 0x0600422F RID: 16943 RVA: 0x00355194 File Offset: 0x00354194
	public ushort ᜁ(sprᠩ A_0)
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
		string text = sprᱯ.ᜀ(A_0);
		return (ushort)this.ᜄ[text];
	}

	// Token: 0x06004230 RID: 16944 RVA: 0x003551EC File Offset: 0x003541EC
	private void ᜀ(spr\u2545 A_0, int A_1, int A_2, spr\u17C0 A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					ushort num = A_0.ᜄ();
					ushort num2 = A_0.ᜄ();
					sprἳ sprἳ = new sprἳ();
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if ((num & 8) != 0)
							{
								num3 = 19;
								continue;
							}
							num3 = 21;
							continue;
						case 1:
							num3 = 6;
							continue;
						case 2:
						{
							int num4 = (int)A_0.ᜎ();
							int num5 = (int)A_0.ᜎ();
							num3 = 29;
							continue;
						}
						case 3:
							if ((num & 1) == 0)
							{
								int num4 = (int)A_0.ᜌ();
								int num5 = (int)A_0.ᜌ();
								num3 = 31;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0207;
							default:
								if (false)
								{
								}
								num3 = 2;
								continue;
							}
							break;
						case 4:
							goto IL_02CD;
						case 5:
						{
							sprᠩ sprᠩ;
							this.ᜀ(A_0, (int)num2, out sprᠩ, A_2 + 1);
							A_3.ᜁ().ᜀ(new spr\u1BA9(sprᠩ, sprἳ));
							num3 = 26;
							continue;
						}
						case 6:
							if ((num & 256) != 0)
							{
								num3 = 20;
								continue;
							}
							goto IL_04E6;
						case 7:
							goto IL_02AA;
						case 8:
							if ((num & 2) != 0)
							{
								num3 = 32;
								continue;
							}
							goto IL_00F4;
						case 9:
							goto IL_0382;
						case 10:
							goto IL_0382;
						case 11:
							if ((num & 128) != 0)
							{
								num3 = 24;
								continue;
							}
							goto IL_0382;
						case 12:
						{
							int num6;
							byte[] array;
							if (num6 >= array.Length)
							{
								num3 = 4;
								continue;
							}
							array[num6] = A_0.ᜇ();
							num6++;
							goto IL_0207;
						}
						case 13:
							goto IL_04B7;
						case 14:
							goto IL_00F4;
						case 15:
							if (A_2 < 50)
							{
								num3 = 5;
								continue;
							}
							goto IL_0410;
						case 16:
							sprἳ.ᜃ(2.0 * sprἳ.ᜀ());
							num3 = 22;
							continue;
						case 17:
							goto IL_02AA;
						case 18:
							sprἳ.ᜄ(2.0 * sprἳ.ᜁ());
							num3 = 13;
							continue;
						case 19:
							sprἳ.ᜀ(A_0.ᜁ());
							sprἳ.ᜅ(sprἳ.ᜂ());
							num3 = 28;
							continue;
						case 20:
						{
							byte[] array = new byte[(int)A_0.ᜎ()];
							int num6 = 0;
							num3 = 7;
							continue;
						}
						case 21:
							if ((num & 64) != 0)
							{
								num3 = 30;
								continue;
							}
							num3 = 11;
							continue;
						case 22:
							goto IL_0218;
						case 23:
							if (Math.Abs(Math.Abs(sprἳ.ᜂ()) - Math.Abs(sprἳ.ᜃ())) <= 0.0)
							{
								num3 = 16;
								continue;
							}
							goto IL_0218;
						case 24:
							sprἳ.ᜀ(A_0.ᜁ());
							sprἳ.ᜂ(A_0.ᜁ());
							sprἳ.ᜁ(A_0.ᜁ());
							sprἳ.ᜅ(A_0.ᜁ());
							num3 = 10;
							continue;
						case 25:
							if (Math.Abs(Math.Abs(sprἳ.ᜃ()) - Math.Abs(sprἳ.ᜆ())) <= 0.0)
							{
								num3 = 18;
								continue;
							}
							goto IL_04B7;
						case 26:
							goto IL_0410;
						case 27:
							if ((num & 32) == 0)
							{
								num3 = 1;
								continue;
							}
							break;
						case 28:
							goto IL_0382;
						case 29:
							goto IL_01A1;
						case 30:
							if (true)
							{
							}
							sprἳ.ᜀ(A_0.ᜁ());
							sprἳ.ᜅ(A_0.ᜁ());
							num3 = 9;
							continue;
						case 31:
							goto IL_01A1;
						case 32:
						{
							sprἳ sprἳ2 = sprἳ;
							int num4;
							sprἳ2.ᜃ(sprἳ2.ᜀ() * (double)num4);
							sprἳ sprἳ3 = sprἳ;
							int num5;
							sprἳ3.ᜄ(sprἳ3.ᜁ() * (double)num5);
							num3 = 14;
							continue;
						}
						}
						break;
						IL_00F4:
						long num7 = A_0.ᜊ();
						num3 = 15;
						continue;
						IL_01A1:
						num3 = 0;
						continue;
						IL_0207:
						num3 = 17;
						continue;
						IL_0218:
						num3 = 25;
						continue;
						IL_02AA:
						num3 = 12;
						continue;
						IL_0382:
						sprἳ.ᜃ(Math.Max(Math.Abs(sprἳ.ᜂ()), Math.Abs(sprἳ.ᜄ())));
						sprἳ.ᜄ(Math.Max(Math.Abs(sprἳ.ᜃ()), Math.Abs(sprἳ.ᜆ())));
						num3 = 23;
						continue;
						IL_0410:
						A_0.ᜀ(num7);
						num3 = 27;
						continue;
						IL_04B7:
						num3 = 8;
					}
				}
			}
			IL_02CD:
			IL_04E6:
			A_3.ᜀ(new sprᠩ.ᜀ(base.ᜥ(), new spr\u20B8(A_1), null));
			return;
		}
	}

	// Token: 0x06004231 RID: 16945 RVA: 0x003556F8 File Offset: 0x003546F8
	public void ᜀ(sprᠩ A_0, out byte[] A_1)
	{
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = sprᱯ.ᜀ(A_0);
				int num = 14;
				for (;;)
				{
					sprᱯ.ᜂ ᜂ;
					int num2;
					int num3;
					IEnumerator enumerator;
					ArrayList arrayList;
					switch (num)
					{
					case 0:
					{
						try
						{
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (ᜂ == null)
									{
										num = 18;
										continue;
									}
									goto IL_029C;
								case 2:
								{
									spr\u2440 spr_u;
									this.ᜀ(ᜂ, (int)spr_u.ᜃ(), (int)spr_u.ᜂ(), 1, ref num2, ref num3);
									num = 9;
									continue;
								}
								case 3:
									ᜂ = null;
									num = 1;
									continue;
								case 5:
								{
									sprẏ sprẏ;
									if (sprẏ is spr\u2522)
									{
										num = 3;
										continue;
									}
									num = 0;
									continue;
								}
								case 6:
									goto IL_03F0;
								case 7:
								{
									spr\u17BD spr_u17BD;
									this.ᜀ(ᜂ, (int)spr_u17BD.ᜃ(), (int)spr_u17BD.ᜂ(), 1, ref num2, ref num3);
									num = 13;
									continue;
								}
								case 8:
								{
									sprẏ sprẏ;
									spr\u2275 spr_u2;
									if ((spr_u2 = sprẏ as spr\u2275) != null)
									{
										num = 14;
										continue;
									}
									break;
								}
								case 11:
								{
									spr\u2440 spr_u;
									sprẏ sprẏ;
									if ((spr_u = sprẏ as spr\u2440) != null)
									{
										num = 2;
										continue;
									}
									num = 8;
									continue;
								}
								case 12:
									num = 6;
									continue;
								case 14:
								{
									int num4 = num2;
									int num5 = num3;
									spr\u2275 spr_u2;
									this.ᜀ(ᜂ, (int)((spr_u2.ᜈ() * 3.0 + (double)num4) / 4.0), (int)((spr_u2.ᜇ() * 3.0 + (double)num5) / 4.0), 0, ref num2, ref num3);
									this.ᜀ(ᜂ, (int)((spr_u2.ᜅ() * 3.0 + spr_u2.ᜆ()) / 4.0), (int)((spr_u2.ᜄ() * 3.0 + spr_u2.ᜂ()) / 4.0), 0, ref num2, ref num3);
									this.ᜀ(ᜂ, (int)spr_u2.ᜆ(), (int)spr_u2.ᜂ(), 1, ref num2, ref num3);
									num = 10;
									continue;
								}
								case 15:
								{
									sprẏ sprẏ;
									spr\u17BD spr_u17BD;
									if ((spr_u17BD = sprẏ as spr\u17BD) != null)
									{
										num = 7;
										continue;
									}
									num = 11;
									continue;
								}
								case 16:
								{
									if (!enumerator.MoveNext())
									{
										num = 12;
										continue;
									}
									sprẏ sprẏ = (sprẏ)enumerator.Current;
									num = 5;
									continue;
								}
								case 17:
									goto IL_029C;
								case 18:
									ᜂ = new sprᱯ.ᜂ();
									arrayList.Add(ᜂ);
									num = 17;
									continue;
								}
								goto IL_018A;
								IL_029C:
								num = 15;
								continue;
								IL_03BE:
								num = 16;
								continue;
								IL_018A:
								goto IL_03BE;
							}
							IL_03F0:
							goto IL_0F1D;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_043D;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_043B;
									}
									break;
								}
							}
							IL_043B:
							IL_043D:;
						}
						goto IL_043E;
						IL_0F1D:
						MemoryStream memoryStream = new MemoryStream();
						num = 12;
						continue;
					}
					case 1:
						try
						{
							MemoryStream memoryStream2;
							spr\u21CE spr_u21CE = new spr\u21CE(memoryStream2);
							try
							{
								for (;;)
								{
									spr_u21CE.ᜀ(-1);
									spr_u21CE.ᜀ((short)A_0.ᜋ().ᜀ);
									spr_u21CE.ᜀ((short)A_0.ᜋ().ᜁ);
									spr_u21CE.ᜀ((short)A_0.ᜋ().ᜂ);
									spr_u21CE.ᜀ((short)A_0.ᜋ().ᜃ);
									int num6 = 0;
									num = 0;
									for (;;)
									{
										spr\u17C0 spr_u17C;
										spr\u1BA9 spr_u1BA;
										ushort num7;
										switch (num)
										{
										case 0:
											goto IL_05DE;
										case 1:
											goto IL_05DE;
										case 2:
											goto IL_060E;
										case 3:
											if (num6 >= spr_u17C.ᜁ().Count)
											{
												num = 7;
												continue;
											}
											spr_u1BA = spr_u17C.ᜁ().ᜀ(num6);
											num7 = 0;
											num7 |= 1;
											num7 |= 128;
											num7 |= 2;
											num = 4;
											continue;
										case 4:
											if (num6 < spr_u17C.ᜁ().Count - 1)
											{
												num = 5;
												continue;
											}
											goto IL_060E;
										case 5:
											num7 |= 32;
											num = 2;
											continue;
										case 6:
											goto IL_06F7;
										case 7:
											num = 6;
											continue;
										}
										break;
										IL_05DE:
										num = 3;
										continue;
										IL_060E:
										spr_u21CE.ᜁ(num7);
										string text2 = sprᱯ.ᜀ(spr_u17C.ᜁ().ᜀ(num6).ᜁ());
										ushort num8 = (ushort)this.ᜄ[text2];
										spr_u21CE.ᜁ(num8);
										int num9 = (int)spr_u1BA.ᜀ().ᜀ();
										int num10 = (int)spr_u1BA.ᜀ().ᜁ();
										spr_u21CE.ᜀ((short)num9);
										spr_u21CE.ᜀ((short)num10);
										spr_u21CE.ᜀ(spr_u1BA.ᜀ().ᜂ());
										spr_u21CE.ᜀ(spr_u1BA.ᜀ().ᜄ());
										spr_u21CE.ᜀ(spr_u1BA.ᜀ().ᜃ());
										spr_u21CE.ᜀ(spr_u1BA.ᜀ().ᜆ());
										num6++;
										num = 1;
									}
								}
								IL_06F7:;
							}
							finally
							{
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 1:
										((IDisposable)spr_u21CE).Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0736;
									}
									if (spr_u21CE == null)
									{
										break;
									}
									num = 1;
								}
								IL_0736:;
							}
							memoryStream2.Close();
							A_1 = memoryStream2.ToArray();
							goto IL_0466;
						}
						finally
						{
							num = 1;
							for (;;)
							{
								MemoryStream memoryStream2;
								switch (num)
								{
								case 0:
									goto IL_078B;
								case 2:
									((IDisposable)memoryStream2).Dispose();
									num = 0;
									continue;
								}
								if (memoryStream2 == null)
								{
									break;
								}
								num = 2;
							}
							IL_078B:;
						}
						goto IL_078E;
					case 2:
						num = 10;
						continue;
					case 3:
						goto IL_0EDB;
					case 4:
						goto IL_078E;
					case 5:
						num = 7;
						continue;
					case 6:
						if (!(A_0 is spr\u17C0))
						{
							num = 5;
							continue;
						}
						goto IL_043E;
					case 7:
						if (base.ᜥ().ᜂ() != null)
						{
							num = 2;
							continue;
						}
						goto IL_043E;
					case 8:
						try
						{
							MemoryStream memoryStream3;
							spr\u21CE spr_u21CE2 = new spr\u21CE(memoryStream3);
							try
							{
								A_1 = A_0.ᜅ().ᜁ();
								spr_u21CE2.ᜀ(A_1);
							}
							finally
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										((IDisposable)spr_u21CE2).Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_0869;
									}
									if (spr_u21CE2 == null)
									{
										break;
									}
									num = 0;
								}
								IL_0869:;
							}
							goto IL_0466;
						}
						finally
						{
							num = 0;
							for (;;)
							{
								MemoryStream memoryStream3;
								switch (num)
								{
								case 1:
									((IDisposable)memoryStream3).Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_08AE;
								}
								if (memoryStream3 == null)
								{
									break;
								}
								num = 1;
							}
							IL_08AE:;
						}
						goto Block_11;
					case 9:
						num = 17;
						continue;
					case 10:
						if (A_0.ᜅ() != sprᠩ.ᜀ.ᜃ)
						{
							num = 9;
							continue;
						}
						goto IL_043E;
					case 11:
						return;
					case 12:
						goto IL_08B1;
					case 13:
						goto IL_043E;
					case 14:
						if (text != null)
						{
							num = 4;
							continue;
						}
						goto IL_0EDB;
					case 15:
					{
						spr\u17C0 spr_u17C = (spr\u17C0)A_0;
						MemoryStream memoryStream2 = new MemoryStream();
						num = 1;
						continue;
					}
					case 16:
						goto IL_0492;
					case 17:
					{
						if (base.ᜥ().ᜂ() != A_0.ᜅ().ᜂ())
						{
							num = 13;
							continue;
						}
						MemoryStream memoryStream3 = new MemoryStream();
						num = 8;
						continue;
					}
					case 18:
						if (A_0 is spr\u17C0)
						{
							num = 15;
							continue;
						}
						goto IL_0EAE;
					case 19:
					{
						if (!this.ᜄ.ContainsKey(text))
						{
							num = 3;
							continue;
						}
						ushort num11 = (ushort)this.ᜄ[text];
						A_1 = (byte[])this.ᜂ[(int)num11];
						num = 11;
						continue;
					}
					case 20:
						if (text != null)
						{
							num = 16;
							continue;
						}
						return;
					}
					break;
					IL_043E:
					num = 18;
					continue;
					IL_0466:
					this.ᜂ.Add(A_1);
					num = 20;
					continue;
					Block_11:
					try
					{
						IL_08B1:
						MemoryStream memoryStream;
						spr\u21CE spr_u21CE3 = new spr\u21CE(memoryStream);
						try
						{
							num = 5;
							for (;;)
							{
								IEnumerator enumerator4;
								int num14;
								switch (num)
								{
								case 0:
									goto IL_0A3B;
								case 1:
								{
									try
									{
										num = 4;
										for (;;)
										{
											switch (num)
											{
											case 0:
												goto IL_0C8A;
											case 1:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num = 7;
													continue;
												}
												sprᱯ.ᜂ ᜂ2 = (sprᱯ.ᜂ)enumerator2.Current;
												int num12 = 0;
												num = 5;
												continue;
											}
											case 2:
											{
												sprᱯ.ᜂ ᜂ2;
												int num12;
												if (num12 >= ᜂ2.ᜀ())
												{
													num = 6;
													continue;
												}
												spr_u21CE3.ᜀ(ᜂ2.ᜀ(num12).ᜀ);
												num12++;
												num = 0;
												continue;
											}
											case 3:
												goto IL_0D21;
											case 5:
												goto IL_0C8A;
											case 7:
												num = 3;
												continue;
											}
											goto IL_0C88;
											IL_0C8A:
											num = 2;
											continue;
											IL_0CF2:
											num = 1;
											continue;
											IL_0C88:
											goto IL_0CF2;
										}
										IL_0D21:
										goto IL_0DEA;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator2;
											IDisposable disposable2 = enumerator2 as IDisposable;
											num = 2;
											for (;;)
											{
												switch (num)
												{
												case 0:
													goto IL_0D6C;
												case 1:
													disposable2.Dispose();
													num = 0;
													continue;
												case 2:
													if (disposable2 != null)
													{
														num = 1;
														continue;
													}
													goto IL_0D6E;
												}
												break;
											}
										}
										IL_0D6C:
										IL_0D6E:;
									}
									goto IL_0D6F;
									IL_0DEA:
									IEnumerator enumerator3 = arrayList.GetEnumerator();
									num = 4;
									continue;
								}
								case 2:
									goto IL_0E0F;
								case 3:
									goto IL_0D6F;
								case 4:
									try
									{
										num = 5;
										for (;;)
										{
											switch (num)
											{
											case 0:
											{
												int num13;
												sprᱯ.ᜂ ᜂ3;
												if (num13 >= ᜂ3.ᜀ())
												{
													num = 6;
													continue;
												}
												spr_u21CE3.ᜀ((short)ᜂ3.ᜀ(num13).ᜁ);
												num13++;
												num = 2;
												continue;
											}
											case 1:
												goto IL_0938;
											case 2:
												goto IL_0938;
											case 3:
												goto IL_09D1;
											case 4:
												num = 3;
												continue;
											case 7:
											{
												IEnumerator enumerator3;
												if (!enumerator3.MoveNext())
												{
													num = 4;
													continue;
												}
												sprᱯ.ᜂ ᜂ3 = (sprᱯ.ᜂ)enumerator3.Current;
												int num13 = 0;
												num = 1;
												continue;
											}
											}
											goto IL_0936;
											IL_0938:
											num = 0;
											continue;
											IL_09A2:
											num = 7;
											continue;
											IL_0936:
											goto IL_09A2;
										}
										IL_09D1:
										goto IL_0B53;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator3;
											IDisposable disposable3 = enumerator3 as IDisposable;
											num = 2;
											for (;;)
											{
												switch (num)
												{
												case 0:
													switch ((1 == 1) ? 1 : 0)
													{
													case 0:
													case 2:
														goto IL_0A0C;
													default:
														goto IL_0A32;
													}
													break;
												case 1:
													goto IL_0A0C;
												case 2:
													if (disposable3 != null)
													{
														num = 1;
														continue;
													}
													goto IL_0A3A;
												}
												break;
												IL_0A0C:
												disposable3.Dispose();
												num = 0;
											}
										}
										IL_0A32:
										if (false)
										{
										}
										IL_0A3A:;
									}
									goto Block_36;
								case 6:
								{
									try
									{
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 2:
												num = 3;
												continue;
											case 3:
												goto IL_0BEC;
											case 4:
											{
												if (!enumerator4.MoveNext())
												{
													num = 2;
													continue;
												}
												sprᱯ.ᜂ ᜂ4 = (sprᱯ.ᜂ)enumerator4.Current;
												num14 += ᜂ4.ᜀ();
												spr_u21CE3.ᜁ((ushort)(num14 - 1));
												num = 1;
												continue;
											}
											}
											IL_0B94:
											num = 4;
											continue;
											goto IL_0B94;
										}
										IL_0BEC:;
									}
									finally
									{
										for (;;)
										{
											IDisposable disposable4 = enumerator4 as IDisposable;
											num = 0;
											for (;;)
											{
												switch (num)
												{
												case 0:
													if (disposable4 != null)
													{
														num = 2;
														continue;
													}
													goto IL_0C36;
												case 1:
													goto IL_0C34;
												case 2:
													disposable4.Dispose();
													num = 1;
													continue;
												}
												break;
											}
										}
										IL_0C34:
										IL_0C36:;
									}
									spr_u21CE3.ᜁ(0);
									IEnumerator enumerator2 = arrayList.GetEnumerator();
									num = 1;
									continue;
								}
								}
								if (arrayList.Count > 0)
								{
									num = 3;
									continue;
								}
								goto IL_0E03;
								IL_0B53:
								IEnumerator enumerator5 = arrayList.GetEnumerator();
								num = 0;
								continue;
								Block_36:
								try
								{
									IL_0A3B:
									num = 7;
									for (;;)
									{
										switch (num)
										{
										case 0:
											num = 6;
											continue;
										case 2:
										{
											int num15;
											sprᱯ.ᜂ ᜂ5;
											if (num15 >= ᜂ5.ᜀ())
											{
												num = 1;
												continue;
											}
											spr_u21CE3.ᜀ((short)ᜂ5.ᜀ(num15).ᜂ);
											num15++;
											num = 5;
											continue;
										}
										case 3:
										{
											if (!enumerator5.MoveNext())
											{
												num = 0;
												continue;
											}
											sprᱯ.ᜂ ᜂ5 = (sprᱯ.ᜂ)enumerator5.Current;
											int num15 = 0;
											num = 4;
											continue;
										}
										case 4:
											goto IL_0A6F;
										case 5:
											goto IL_0A6F;
										case 6:
											goto IL_0B05;
										}
										goto IL_0A6D;
										IL_0A6F:
										num = 2;
										continue;
										IL_0A8E:
										num = 3;
										continue;
										IL_0A6D:
										goto IL_0A8E;
									}
									IL_0B05:
									goto IL_0E03;
								}
								finally
								{
									for (;;)
									{
										IDisposable disposable5 = enumerator5 as IDisposable;
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 0:
												if (disposable5 != null)
												{
													num = 2;
													continue;
												}
												goto IL_0B52;
											case 1:
												goto IL_0B50;
											case 2:
												disposable5.Dispose();
												num = 1;
												continue;
											}
											break;
										}
									}
									IL_0B50:
									IL_0B52:;
								}
								goto IL_0B53;
								IL_0D6F:
								spr_u21CE3.ᜀ((short)arrayList.Count);
								spr_u21CE3.ᜀ((short)A_0.ᜋ().ᜀ);
								spr_u21CE3.ᜀ((short)A_0.ᜋ().ᜁ);
								spr_u21CE3.ᜀ((short)A_0.ᜋ().ᜂ);
								spr_u21CE3.ᜀ((short)A_0.ᜋ().ᜃ);
								num14 = 0;
								enumerator4 = arrayList.GetEnumerator();
								num = 6;
								continue;
								IL_0E03:
								num = 2;
							}
							IL_0E0F:;
						}
						finally
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0E4E;
								case 1:
									((IDisposable)spr_u21CE3).Dispose();
									num = 0;
									continue;
								}
								if (spr_u21CE3 == null)
								{
									break;
								}
								num = 1;
							}
							IL_0E4E:;
						}
						memoryStream.Close();
						A_1 = memoryStream.ToArray();
						goto IL_0466;
					}
					finally
					{
						if (true)
						{
						}
						num = 1;
						for (;;)
						{
							MemoryStream memoryStream;
							switch (num)
							{
							case 0:
								((IDisposable)memoryStream).Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_0EAB;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 0;
						}
						IL_0EAB:;
					}
					goto IL_0EAE;
					IL_078E:
					num = 19;
					continue;
					IL_0EAE:
					enumerator = A_0.ᜀ().ᜀ().GetEnumerator();
					num = 0;
					continue;
					IL_0EDB:
					arrayList = new ArrayList();
					ᜂ = null;
					num2 = 0;
					num3 = 0;
					this.ᜃ.Add(A_0);
					num = 6;
				}
			}
			IL_0492:
			this.ᜄ[text] = (ushort)(this.ᜂ.Count - 1);
			return;
		}
		}
	}

	// Token: 0x06004232 RID: 16946 RVA: 0x00356748 File Offset: 0x00355748
	private static string ᜀ(sprᠩ A_0)
	{
		int num = 7;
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
			if (A_0.ᜅ() != sprᠩ.ᜀ.ᜃ)
			{
				int hashCode = A_0.ᜅ().ᜂ().GetHashCode();
				int num2 = ((spr\u20B8)A_0.ᜅ().ᜀ()).ᜂ();
				return string.Format(PdfNamedAction.b("ﺄ랆\uf488Ꚋ\uf68c뺎\uec90", num), hashCode, num2);
			}
			break;
		}
		return null;
	}

	// Token: 0x06004233 RID: 16947 RVA: 0x003567E4 File Offset: 0x003557E4
	private void ᜀ(sprᱯ.ᜂ A_0, int A_1, int A_2, byte A_3, ref int A_4, ref int A_5)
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
		sprᱯ.ᜁ ᜁ = default(sprᱯ.ᜁ);
		ᜁ.ᜀ |= A_3;
		ᜁ.ᜁ = A_1 - A_4;
		ᜁ.ᜂ = A_2 - A_5;
		A_0.ᜀ(ᜁ);
		A_4 = A_1;
		A_5 = A_2;
	}

	// Token: 0x06004234 RID: 16948 RVA: 0x00356860 File Offset: 0x00355860
	internal override void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 0:
					goto IL_0052;
				case 1:
					try
					{
						spr\u21CE spr_u21CE = new spr\u21CE(memoryStream, true);
						try
						{
							IEnumerator enumerator = this.ᜂ.GetEnumerator();
							try
							{
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 1:
										num = 2;
										continue;
									case 2:
										goto IL_00DA;
									case 3:
									{
										if (!enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										byte[] array = (byte[])enumerator.Current;
										spr_u21CE.ᜀ(array);
										num = 4;
										continue;
									}
									}
									IL_00B5:
									num = 3;
									continue;
									goto IL_00B5;
								}
								IL_00DA:;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 0:
											if (disposable != null)
											{
												num = 1;
												continue;
											}
											goto IL_0123;
										case 1:
											disposable.Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_0121;
										}
										break;
									}
								}
								IL_0121:
								IL_0123:;
							}
							base.ᜀ(spr_u21CE, memoryStream, out A_0, out A_1, out A_2);
						}
						finally
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_016C;
								case 2:
									((IDisposable)spr_u21CE).Dispose();
									num = 1;
									continue;
								}
								if (spr_u21CE == null)
								{
									break;
								}
								num = 2;
							}
							IL_016C:;
						}
						return;
					}
					finally
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_01C8;
							case 1:
								((IDisposable)memoryStream).Dispose();
								num = 0;
								continue;
							}
							if (memoryStream == null)
							{
								break;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01C8;
							default:
								if (false)
								{
								}
								num = 1;
								break;
							}
						}
						IL_01C8:;
					}
					goto IL_01CB;
				}
				if (true)
				{
				}
				if (!base.ᜤ())
				{
					num = 0;
					continue;
				}
				IL_01CB:
				memoryStream = new MemoryStream();
				num = 1;
			}
			IL_0052:
			base.ᜀ(out A_0, out A_1, out A_2);
			return;
		}
		}
	}

	// Token: 0x04003022 RID: 12322
	public new const string ᜀ = "glyf";

	// Token: 0x04003023 RID: 12323
	public new const string ᜁ = "glyf";

	// Token: 0x04003024 RID: 12324
	private ArrayList ᜂ = new ArrayList();

	// Token: 0x04003025 RID: 12325
	private ArrayList ᜃ = new ArrayList();

	// Token: 0x04003026 RID: 12326
	private Hashtable ᜄ = new Hashtable();

	// Token: 0x02000866 RID: 2150
	private new struct ᜀ
	{
		// Token: 0x06004235 RID: 16949 RVA: 0x00356AA8 File Offset: 0x00355AA8
		public ᜀ(sprᱯ.ᜂ A_0)
		{
			this.ᜀ = A_0;
		}

		// Token: 0x04003027 RID: 12327
		private sprᱯ.ᜂ ᜀ;
	}

	// Token: 0x02000867 RID: 2151
	[DefaultMember("Item")]
	private class ᜂ : CollectionBase
	{
		// Token: 0x06004236 RID: 16950 RVA: 0x00356ABC File Offset: 0x00355ABC
		public void ᜀ(sprᱯ.ᜁ A_0)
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
			this.ᜀ.Add(A_0);
		}

		// Token: 0x06004237 RID: 16951 RVA: 0x00356B04 File Offset: 0x00355B04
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
			return this.ᜀ.Count;
		}

		// Token: 0x06004238 RID: 16952 RVA: 0x00356B4C File Offset: 0x00355B4C
		public sprᱯ.ᜁ ᜀ(int A_0)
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
			return this.ᜀ[A_0];
		}

		// Token: 0x04003028 RID: 12328
		private List<sprᱯ.ᜁ> ᜀ = new List<sprᱯ.ᜁ>();
	}

	// Token: 0x02000868 RID: 2152
	private new struct ᜁ
	{
		// Token: 0x04003029 RID: 12329
		public byte ᜀ;

		// Token: 0x0400302A RID: 12330
		public int ᜁ;

		// Token: 0x0400302B RID: 12331
		public int ᜂ;
	}

	// Token: 0x02000869 RID: 2153
	[Flags]
	private enum OutlineFlagsEnum : byte
	{
		// Token: 0x0400302D RID: 12333
		OnCurve = 1,
		// Token: 0x0400302E RID: 12334
		XShortVector = 2,
		// Token: 0x0400302F RID: 12335
		YShortVector = 4,
		// Token: 0x04003030 RID: 12336
		Repeat = 8,
		// Token: 0x04003031 RID: 12337
		PositiveXShortVector = 16,
		// Token: 0x04003032 RID: 12338
		PositiveYShortVector = 32
	}

	// Token: 0x0200086A RID: 2154
	[Flags]
	private enum ComponentFlagsEnum : ushort
	{
		// Token: 0x04003034 RID: 12340
		ARG_1_AND_2_ARE_WORDS = 1,
		// Token: 0x04003035 RID: 12341
		ARGS_ARE_XY_VALUES = 2,
		// Token: 0x04003036 RID: 12342
		ROUND_XY_TO_GRID = 4,
		// Token: 0x04003037 RID: 12343
		WE_HAVE_A_SCALE = 8,
		// Token: 0x04003038 RID: 12344
		MORE_COMPONENTS = 32,
		// Token: 0x04003039 RID: 12345
		WE_HAVE_AN_X_AND_Y_SCALE = 64,
		// Token: 0x0400303A RID: 12346
		WE_HAVE_A_TWO_BY_TWO = 128,
		// Token: 0x0400303B RID: 12347
		WE_HAVE_INSTRUCTIONS = 256,
		// Token: 0x0400303C RID: 12348
		USE_MY_METRICS = 512,
		// Token: 0x0400303D RID: 12349
		OVERLAP_COMPOUND = 1024
	}
}
