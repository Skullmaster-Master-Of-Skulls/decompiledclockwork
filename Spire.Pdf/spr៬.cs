using System;
using System.Collections;

// Token: 0x02000A43 RID: 2627
internal class spr\u17EC
{
	// Token: 0x06005111 RID: 20753 RVA: 0x00415490 File Offset: 0x00414490
	public spr\u17EC(sprᠩ A_0, int A_1, double A_2)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
	}

	// Token: 0x06005112 RID: 20754 RVA: 0x004154B8 File Offset: 0x004144B8
	public spr\u2125 ᜀ()
	{
		switch (0)
		{
		default:
		{
			spr\u2125 spr_u;
			for (;;)
			{
				spr_u = new spr\u2125(this.ᜁ, this.ᜂ);
				int num = this.ᜀ.ᜄ();
				double num2 = spr_u.ᜄ();
				spr_u.ᜁ((int)(this.ᜀ.ᜈ() * num2) / num);
				spr_u.ᜂ((int)(this.ᜀ.ᜇ() * num2) / num);
				spr_u.ᜀ((int)(this.ᜀ.ᜃ() * num2) / num);
				int num3 = 6;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						try
						{
							num3 = 3;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									num3 = 2;
									continue;
								case 2:
									goto IL_0213;
								case 4:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num3 = 0;
										continue;
									}
									spr\u2475 spr_u2 = (spr\u2475)enumerator.Current;
									this.ᜀ(spr_u2, spr_u);
									num3 = 1;
									continue;
								}
								}
								IL_01CD:
								num3 = 4;
								continue;
								goto IL_01CD;
							}
							IL_0213:
							goto IL_00D3;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num3 = 1;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0255;
										default:
											goto IL_0274;
										}
										break;
									case 1:
										if (disposable != null)
										{
											num3 = 2;
											continue;
										}
										goto IL_027C;
									case 2:
										disposable.Dispose();
										goto IL_0255;
									}
									break;
									IL_0255:
									num3 = 0;
								}
							}
							IL_0274:
							if (false)
							{
							}
							IL_027C:;
						}
						return spr_u;
						IL_00D3:
						this.ᜀ(this.ᜀ.ᜀ().ᜀ());
						num3 = 7;
						continue;
					case 1:
					{
						IEnumerator enumerator = this.ᜀ.ᜆ().GetEnumerator();
						num3 = 0;
						continue;
					}
					case 2:
						if (true)
						{
						}
						num3 = 8;
						continue;
					case 3:
						return spr_u;
					case 4:
						this.ᜀ(this.ᜀ.ᜀ(), spr_u, num, num2);
						num3 = 3;
						continue;
					case 5:
						if (sprᨪ.ᜀ().ᜉ())
						{
							num3 = 4;
							continue;
						}
						return spr_u;
					case 6:
						if (sprᨪ.ᜀ().ᜈ())
						{
							num3 = 2;
							continue;
						}
						goto IL_0179;
					case 7:
						goto IL_0179;
					case 8:
						if (this.ᜀ.ᜆ().Count > 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_0179;
					}
					break;
					IL_0179:
					num3 = 5;
				}
			}
			return spr_u;
		}
		}
	}

	// Token: 0x06005113 RID: 20755 RVA: 0x00415754 File Offset: 0x00414754
	public double ᜀ(double A_0)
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
		double num = this.ᜂ * (double)this.ᜁ / 72.0;
		return (double)((int)(A_0 * num / (double)this.ᜀ.ᜄ()));
	}

	// Token: 0x06005114 RID: 20756 RVA: 0x004157BC File Offset: 0x004147BC
	private void ᜀ(spr\u2391 A_0, spr\u2125 A_1, int A_2, double A_3)
	{
		switch (0)
		{
		default:
		{
			double num = 0.0;
			double num2 = 0.0;
			IEnumerator enumerator = A_0.ᜀ().GetEnumerator();
			try
			{
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						sprẏ sprẏ;
						spr\u2522 spr_u;
						if ((spr_u = sprẏ as spr\u2522) != null)
						{
							num3 = 12;
							continue;
						}
						goto IL_0131;
					}
					case 1:
					{
						spr\u17BD spr_u17BD;
						num = spr_u17BD.ᜃ();
						num2 = spr_u17BD.ᜂ();
						num3 = 10;
						continue;
					}
					case 2:
						goto IL_024C;
					case 3:
					{
						spr\u2275 spr_u2;
						this.ᜀ(A_1, A_3, A_2, num, num2, spr_u2.ᜈ(), spr_u2.ᜇ(), spr_u2.ᜅ(), spr_u2.ᜄ(), spr_u2.ᜆ(), spr_u2.ᜂ());
						num = spr_u2.ᜆ();
						num2 = spr_u2.ᜂ();
						num3 = 15;
						continue;
					}
					case 5:
						goto IL_0183;
					case 6:
					{
						spr\u2440 spr_u3;
						this.ᜀ(A_1, A_3, A_2, num, num2, spr_u3.ᜃ(), spr_u3.ᜂ());
						num = spr_u3.ᜃ();
						num2 = spr_u3.ᜂ();
						num3 = 5;
						continue;
					}
					case 7:
					{
						if (!enumerator.MoveNext())
						{
							num3 = 8;
							continue;
						}
						sprẏ sprẏ = (sprẏ)enumerator.Current;
						num3 = 13;
						continue;
					}
					case 8:
						num3 = 2;
						continue;
					case 9:
					{
						sprẏ sprẏ;
						spr\u2275 spr_u2;
						if ((spr_u2 = sprẏ as spr\u2275) != null)
						{
							num3 = 3;
							continue;
						}
						break;
					}
					case 10:
						goto IL_01A9;
					case 11:
					{
						sprẏ sprẏ;
						spr\u2440 spr_u3;
						if ((spr_u3 = sprẏ as spr\u2440) != null)
						{
							num3 = 6;
							continue;
						}
						goto IL_0183;
					}
					case 12:
					{
						spr\u2522 spr_u;
						this.ᜀ(A_1, A_3, A_2, num, num2, spr_u.ᜃ(), spr_u.ᜂ());
						num = spr_u.ᜃ();
						num2 = spr_u.ᜂ();
						num3 = 14;
						continue;
					}
					case 13:
					{
						sprẏ sprẏ;
						spr\u17BD spr_u17BD;
						if ((spr_u17BD = sprẏ as spr\u17BD) != null)
						{
							num3 = 1;
							continue;
						}
						goto IL_01A9;
					}
					case 14:
						goto IL_0131;
					}
					goto IL_0083;
					IL_0131:
					num3 = 9;
					continue;
					IL_015A:
					num3 = 7;
					continue;
					IL_0083:
					goto IL_015A;
					IL_0183:
					num3 = 0;
					continue;
					IL_01A9:
					num3 = 11;
				}
				IL_024C:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_028B;
							default:
								goto IL_02AA;
							}
							break;
						case 1:
							if (disposable != null)
							{
								num3 = 2;
								continue;
							}
							goto IL_02B2;
						case 2:
							disposable.Dispose();
							goto IL_028B;
						}
						break;
						IL_028B:
						num3 = 0;
					}
				}
				IL_02AA:
				if (false)
				{
				}
				IL_02B2:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06005115 RID: 20757 RVA: 0x00415AAC File Offset: 0x00414AAC
	private void ᜀ(spr\u2125 A_0, double A_1, int A_2, double A_3, double A_4, double A_5, double A_6)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				double num = 0.0;
				double num2 = 0.0;
				int num3 = 0;
				int num4 = 12;
				for (;;)
				{
					double num5;
					double num6;
					bool flag;
					bool flag2;
					double num7;
					switch (num4)
					{
					case 0:
						return;
					case 1:
						return;
					case 2:
						if (A_5 <= A_3)
						{
							num4 = 7;
							continue;
						}
						num4 = 13;
						continue;
					case 3:
						num5 += ((A_6 > A_4) ? sprᨪ.ᜀ().ᜋ() : (-sprᨪ.ᜀ().ᜋ()));
						num4 = 22;
						continue;
					case 4:
						num4 = 23;
						continue;
					case 5:
						if (num3 > 1)
						{
							num4 = 18;
							continue;
						}
						goto IL_0140;
					case 6:
						num6 += ((A_5 > A_3) ? sprᨪ.ᜀ().ᜋ() : (-sprᨪ.ᜀ().ᜋ()));
						num4 = 17;
						continue;
					case 7:
						num4 = 8;
						continue;
					case 8:
						flag = num6 >= A_5;
						goto IL_01D3;
					case 9:
						goto IL_023F;
					case 10:
						flag2 = num5 <= A_6;
						goto IL_02DF;
					case 11:
						this.ᜁ(A_0, A_1, A_2, A_3, num5, A_3 > num, num5 > num2);
						num4 = 9;
						continue;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01FC;
						default:
							if (false)
							{
							}
							if (A_3 != A_5)
							{
								num4 = 19;
								continue;
							}
							num5 = A_4;
							num4 = 20;
							continue;
						}
						break;
					case 13:
						flag = num6 <= A_5;
						goto IL_01D3;
					case 14:
						goto IL_0140;
					case 15:
						if (A_6 <= A_4)
						{
							num4 = 4;
							continue;
						}
						num4 = 10;
						continue;
					case 16:
						goto IL_0187;
					case 17:
						goto IL_0187;
					case 18:
						this.ᜁ(A_0, A_1, A_2, num6, num7, num6 > num, num7 > num2);
						num4 = 14;
						continue;
					case 19:
						num6 = A_3;
						num4 = 16;
						continue;
					case 20:
						goto IL_0289;
					case 21:
						if (num3 > 1)
						{
							num4 = 11;
							continue;
						}
						goto IL_023F;
					case 22:
						goto IL_0289;
					case 23:
						flag2 = num5 >= A_6;
						goto IL_02DF;
					}
					break;
					IL_01D3:
					if (!flag)
					{
						num4 = 1;
						continue;
					}
					num7 = (A_6 - A_4) * ((num6 - A_3) / (A_5 - A_3)) + A_4;
					num4 = 5;
					continue;
					IL_0140:
					num = num6;
					num2 = num7;
					num3++;
					num4 = 6;
					continue;
					IL_0187:
					num4 = 2;
					continue;
					IL_01FC:
					num4 = 21;
					continue;
					IL_02DF:
					if (!flag2)
					{
						num4 = 0;
						continue;
					}
					goto IL_01FC;
					IL_023F:
					num = A_3;
					num2 = num5;
					num3++;
					num4 = 3;
					continue;
					IL_0289:
					if (true)
					{
					}
					num4 = 15;
				}
			}
			return;
		}
	}

	// Token: 0x06005116 RID: 20758 RVA: 0x00415DAC File Offset: 0x00414DAC
	public void ᜀ(spr\u2125 A_0, double A_1, int A_2, double A_3, double A_4, double A_5, double A_6, double A_7, double A_8, double A_9, double A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 3.0 * (A_5 - A_3);
				double num4 = 3.0 * (A_6 - A_4);
				double num5 = 3.0 * (A_7 - A_5) - num3;
				double num6 = 3.0 * (A_8 - A_6) - num4;
				double num7 = A_9 - A_3 - num3 - num5;
				double num8 = A_10 - A_4 - num4 - num6;
				int num9 = (int)sprᨪ.ᜀ().ᜅ();
				double num10 = 1.0 / ((double)num9 - 1.0);
				int num11 = 0;
				int num12;
				double num14;
				double num15;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01F2:
					if (num11 >= num9)
					{
						num12 = 3;
					}
					else
					{
						double num13 = (double)num11 * num10;
						num14 = num7 * Math.Pow(num13, 3.0) + num5 * Math.Pow(num13, 2.0) + num3 * num13 + A_3;
						num15 = num8 * Math.Pow(num13, 3.0) + num6 * Math.Pow(num13, 2.0) + num4 * num13 + A_4;
						num12 = 6;
					}
					break;
				default:
					if (false)
					{
					}
					num12 = 5;
					break;
				}
				for (;;)
				{
					switch (num12)
					{
					case 0:
						goto IL_01F2;
					case 1:
						goto IL_0103;
					case 2:
						this.ᜀ(A_0, A_1, A_2, num14, num15, num14 > num, num15 > num2);
						num12 = 1;
						continue;
					case 3:
						return;
					case 4:
						goto IL_01E6;
					case 5:
						goto IL_01E6;
					case 6:
						if (true)
						{
						}
						if (num11 > 1)
						{
							num12 = 2;
							continue;
						}
						goto IL_0103;
					}
					break;
					IL_0103:
					num = num14;
					num2 = num15;
					num11++;
					num12 = 4;
					continue;
					IL_01E6:
					num12 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06005117 RID: 20759 RVA: 0x00415FC4 File Offset: 0x00414FC4
	private void ᜁ(spr\u2125 A_0, double A_1, int A_2, double A_3, double A_4, bool A_5, bool A_6)
	{
		switch (0)
		{
		default:
		{
			int num = 13;
			double num3;
			double num4;
			for (;;)
			{
				double num2;
				double num5;
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					num = 18;
					continue;
				case 2:
					if (num2 < 0.5)
					{
						num = 8;
						continue;
					}
					return;
				case 3:
					num = 25;
					continue;
				case 4:
					goto IL_014A;
				case 5:
					A_5 = !A_5;
					A_6 = !A_6;
					num = 15;
					continue;
				case 6:
					num = 32;
					continue;
				case 7:
					A_0.ᜀ((int)num3, (int)num4);
					num = 10;
					continue;
				case 8:
					goto IL_00FA;
				case 9:
					if (A_5)
					{
						num = 20;
						continue;
					}
					goto IL_030F;
				case 10:
					goto IL_0251;
				case 11:
					if (A_6)
					{
						num = 21;
						continue;
					}
					goto IL_02C2;
				case 12:
					if (num5 < 0.7)
					{
						num = 0;
						continue;
					}
					return;
				case 14:
					goto IL_0386;
				case 15:
					goto IL_038B;
				case 16:
					if (num2 > 0.5)
					{
						num = 7;
						continue;
					}
					return;
				case 17:
					if (A_5)
					{
						num = 35;
						continue;
					}
					goto IL_02C2;
				case 18:
					if (!A_5)
					{
						num = 6;
						continue;
					}
					return;
				case 19:
					goto IL_02A2;
				case 20:
					num = 12;
					continue;
				case 21:
					num = 17;
					continue;
				case 22:
					num = 29;
					continue;
				case 23:
					if (num2 < 0.5)
					{
						num = 4;
						continue;
					}
					return;
				case 24:
					if (!A_6)
					{
						num = 1;
						continue;
					}
					return;
				case 25:
					if (!A_5)
					{
						num = 22;
						continue;
					}
					goto IL_00FF;
				case 26:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02A2;
					default:
						if (false)
						{
						}
						num = 16;
						continue;
					}
					break;
				case 27:
					num = 23;
					continue;
				case 28:
					num = 9;
					continue;
				case 29:
					if (num5 > 0.3)
					{
						num = 34;
						continue;
					}
					return;
				case 30:
					if (A_6)
					{
						num = 3;
						continue;
					}
					goto IL_00FF;
				case 31:
					if (num2 > 0.5)
					{
						num = 14;
						continue;
					}
					return;
				case 32:
					if (num5 < 0.9)
					{
						num = 26;
						continue;
					}
					return;
				case 33:
					if (!A_6)
					{
						num = 28;
						continue;
					}
					goto IL_030F;
				case 34:
					num = 31;
					continue;
				case 35:
					num = 19;
					continue;
				}
				if (sprᨪ.ᜀ().ᜆ())
				{
					num = 5;
					continue;
				}
				goto IL_038B;
				IL_00FF:
				num = 33;
				continue;
				IL_02A2:
				if (num5 > 0.2)
				{
					num = 27;
					continue;
				}
				return;
				IL_02C2:
				num = 30;
				continue;
				IL_030F:
				num = 24;
				continue;
				IL_038B:
				num3 = A_3 * A_1 / (double)A_2;
				num4 = A_4 * A_1 / (double)A_2;
				num5 = Math.Abs(num3 - (double)((int)num3));
				num2 = Math.Abs(num4 - (double)((int)num4));
				num = 11;
			}
			IL_00FA:
			if (true)
			{
			}
			A_0.ᜀ((int)num3, (int)num4);
			return;
			IL_014A:
			A_0.ᜀ((int)num3, (int)num4);
			return;
			IL_0251:
			return;
			IL_0386:
			A_0.ᜀ((int)num3, (int)num4);
			return;
		}
		}
	}

	// Token: 0x06005118 RID: 20760 RVA: 0x004163CC File Offset: 0x004153CC
	private void ᜀ(spr\u2125 A_0, double A_1, int A_2, double A_3, double A_4, bool A_5, bool A_6)
	{
		switch (0)
		{
		default:
		{
			int num = 24;
			double num4;
			double num5;
			for (;;)
			{
				double num2;
				double num3;
				switch (num)
				{
				case 0:
					num = 21;
					continue;
				case 1:
					num = 4;
					continue;
				case 2:
					num = 28;
					continue;
				case 3:
					if (!A_5)
					{
						num = 5;
						continue;
					}
					goto IL_03BD;
				case 4:
					if (num2 < 0.6)
					{
						num = 25;
						continue;
					}
					return;
				case 5:
					num = 39;
					continue;
				case 6:
					if (!A_6)
					{
						num = 33;
						continue;
					}
					goto IL_0339;
				case 7:
					if (num3 > 0.5)
					{
						num = 9;
						continue;
					}
					return;
				case 8:
					A_5 = !A_5;
					A_6 = !A_6;
					num = 30;
					continue;
				case 9:
					goto IL_0212;
				case 10:
					num = 3;
					continue;
				case 11:
					num = 7;
					continue;
				case 12:
					if (num2 > 0.2)
					{
						num = 27;
						continue;
					}
					goto IL_02BB;
				case 13:
					if (num2 < 0.7)
					{
						num = 32;
						continue;
					}
					return;
				case 14:
					goto IL_0264;
				case 15:
					if (num3 < 0.5)
					{
						num = 18;
						continue;
					}
					return;
				case 16:
					if (num3 < 0.3)
					{
						num = 19;
						continue;
					}
					goto IL_02BB;
				case 17:
					if (num2 > 0.5)
					{
						num = 0;
						continue;
					}
					return;
				case 18:
					goto IL_01B5;
				case 19:
					goto IL_0141;
				case 20:
					num = 38;
					continue;
				case 21:
					if (num3 < 0.3)
					{
						num = 26;
						continue;
					}
					return;
				case 22:
					num = 13;
					continue;
				case 23:
					num = 12;
					continue;
				case 25:
					num = 31;
					continue;
				case 26:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0159;
					default:
						goto IL_0289;
					}
					break;
				case 27:
					num = 16;
					continue;
				case 28:
					if (!A_5)
					{
						goto IL_0159;
					}
					return;
				case 29:
					if (!A_6)
					{
						num = 2;
						continue;
					}
					return;
				case 30:
					goto IL_03E1;
				case 31:
					if (num3 > 0.5)
					{
						num = 35;
						continue;
					}
					return;
				case 32:
					num = 15;
					continue;
				case 33:
					num = 34;
					continue;
				case 34:
					if (A_5)
					{
						num = 22;
						continue;
					}
					goto IL_0339;
				case 35:
					A_0.ᜀ((int)num4, (int)num5);
					num = 14;
					continue;
				case 36:
					if (A_6)
					{
						num = 10;
						continue;
					}
					goto IL_03BD;
				case 37:
					if (A_6)
					{
						num = 20;
						continue;
					}
					goto IL_039F;
				case 38:
					if (A_5)
					{
						num = 23;
						continue;
					}
					goto IL_039F;
				case 39:
					if (num2 > 0.5)
					{
						num = 11;
						continue;
					}
					return;
				}
				if (sprᨪ.ᜀ().ᜆ())
				{
					num = 8;
					continue;
				}
				goto IL_03E1;
				IL_0159:
				num = 1;
				continue;
				IL_02BB:
				num = 17;
				continue;
				IL_0339:
				num = 29;
				continue;
				IL_039F:
				num = 36;
				continue;
				IL_03BD:
				num = 6;
				continue;
				IL_03E1:
				num4 = A_3 * A_1 / (double)A_2;
				num5 = A_4 * A_1 / (double)A_2;
				num2 = Math.Abs(num4 - (double)((int)num4));
				num3 = Math.Abs(num5 - (double)((int)num5));
				num = 37;
			}
			IL_0141:
			A_0.ᜀ((int)num4, (int)num5);
			return;
			IL_01B5:
			if (true)
			{
			}
			A_0.ᜀ((int)num4, (int)num5);
			return;
			IL_0212:
			A_0.ᜀ((int)num4, (int)num5);
			return;
			IL_0264:
			return;
			IL_0289:
			if (false)
			{
			}
			A_0.ᜀ((int)num4, (int)num5 + 1);
			return;
		}
		}
	}

	// Token: 0x06005119 RID: 20761 RVA: 0x00416838 File Offset: 0x00415838
	private void ᜀ(spr\u2051 A_0)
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
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num = 7;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 11;
							continue;
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							sprẏ sprẏ = (sprẏ)enumerator.Current;
							num = 9;
							continue;
						}
						case 2:
						{
							spr\u2275 spr_u;
							spr_u.ᜃ(this.ᜀ(spr_u, spr_u.ᜇ()));
							spr_u.ᜄ(this.ᜀ(spr_u, spr_u.ᜈ(), spr_u.ᜇ(), this.ᜀ.ᜀ().ᜀ()));
							spr_u.ᜀ(this.ᜀ(spr_u, spr_u.ᜄ()));
							spr_u.ᜁ(this.ᜀ(spr_u, spr_u.ᜅ(), spr_u.ᜄ(), this.ᜀ.ᜀ().ᜀ()));
							spr_u.ᜅ(this.ᜀ(spr_u, spr_u.ᜂ()));
							spr_u.ᜂ(this.ᜀ(spr_u, spr_u.ᜆ(), spr_u.ᜂ(), this.ᜀ.ᜀ().ᜀ()));
							num = 17;
							continue;
						}
						case 3:
							num = 16;
							continue;
						case 4:
						{
							spr\u2522 spr_u2;
							spr_u2.ᜀ(this.ᜀ(spr_u2, spr_u2.ᜂ()));
							spr_u2.ᜁ(this.ᜀ(spr_u2, spr_u2.ᜃ(), spr_u2.ᜂ(), this.ᜀ.ᜀ().ᜀ()));
							num = 14;
							continue;
						}
						case 6:
						{
							spr\u2440 spr_u3;
							spr_u3.ᜀ(this.ᜀ(spr_u3, spr_u3.ᜂ()));
							spr_u3.ᜁ(this.ᜀ(spr_u3, spr_u3.ᜃ(), spr_u3.ᜂ(), this.ᜀ.ᜀ().ᜀ()));
							num = 5;
							continue;
						}
						case 8:
						{
							spr\u17BD spr_u17BD;
							spr_u17BD.ᜀ(this.ᜀ(spr_u17BD, spr_u17BD.ᜂ()));
							spr_u17BD.ᜁ(this.ᜀ(spr_u17BD, spr_u17BD.ᜃ(), spr_u17BD.ᜂ(), this.ᜀ.ᜀ().ᜀ()));
							num = 12;
							continue;
						}
						case 9:
						{
							sprẏ sprẏ;
							if (sprẏ.ᜀ() != null)
							{
								num = 3;
								continue;
							}
							break;
						}
						case 10:
						{
							sprẏ sprẏ;
							spr\u2522 spr_u2;
							if ((spr_u2 = sprẏ as spr\u2522) != null)
							{
								num = 4;
								continue;
							}
							break;
						}
						case 11:
							goto IL_0363;
						case 13:
						{
							sprẏ sprẏ;
							spr\u2440 spr_u3;
							if ((spr_u3 = sprẏ as spr\u2440) != null)
							{
								num = 6;
								continue;
							}
							num = 15;
							continue;
						}
						case 15:
						{
							sprẏ sprẏ;
							spr\u2275 spr_u;
							if ((spr_u = sprẏ as spr\u2275) != null)
							{
								num = 2;
								continue;
							}
							num = 10;
							continue;
						}
						case 16:
						{
							sprẏ sprẏ;
							spr\u17BD spr_u17BD;
							if ((spr_u17BD = sprẏ as spr\u17BD) != null)
							{
								num = 8;
								continue;
							}
							num = 13;
							continue;
						}
						}
						IL_022C:
						num = 1;
						continue;
						goto IL_022C;
					}
					IL_0363:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 0;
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
								goto IL_03AD;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_03AB;
							}
							break;
						}
					}
					IL_03AB:
					IL_03AD:;
				}
				break;
			}
			}
			break;
		}
	}

	// Token: 0x0600511A RID: 20762 RVA: 0x00416C10 File Offset: 0x00415C10
	private double ᜀ(sprẏ A_0, double A_1, double A_2, spr\u2051 A_3)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = A_0.ᜀ().GetEnumerator();
			double num4;
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						spr\u25B5 spr_u25B = (spr\u25B5)enumerator.Current;
						sprᜄ sprᜄ = spr_u25B as sprᜄ;
						num = 7;
						continue;
					}
					case 1:
						num = 9;
						continue;
					case 2:
						goto IL_05E9;
					case 3:
						num = 2;
						continue;
					case 5:
					{
						sprᜄ sprᜄ;
						double num2;
						bool flag;
						this.ᜀ(sprᜄ, A_1, out num2, out flag);
						IEnumerator enumerator2 = A_3.GetEnumerator();
						num = 6;
						continue;
					}
					case 6:
						try
						{
							num = 7;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_027D;
								case 1:
								{
									sprẏ sprẏ;
									if (sprẏ != A_0)
									{
										num = 26;
										continue;
									}
									break;
								}
								case 2:
									num = 27;
									continue;
								case 3:
								{
									spr\u2522 spr_u;
									if (spr\u1BF0.ᜀ(A_2, spr_u.ᜂ(), sprᨪ.ᜀ().ᜄ()))
									{
										num = 31;
										continue;
									}
									break;
								}
								case 4:
									num = 15;
									continue;
								case 5:
									goto IL_024D;
								case 6:
									goto IL_0419;
								case 8:
									num = 24;
									continue;
								case 9:
								{
									bool flag;
									bool flag2;
									if (flag != flag2)
									{
										num = 8;
										continue;
									}
									break;
								}
								case 10:
									num = 21;
									continue;
								case 11:
								{
									bool flag;
									bool flag2;
									if (flag != flag2)
									{
										num = 4;
										continue;
									}
									break;
								}
								case 12:
								{
									sprᜄ sprᜄ;
									bool flag2;
									spr\u17BD spr_u17BD;
									double num3;
									this.ᜀ(sprᜄ, spr_u17BD.ᜃ(), out num3, out flag2);
									num = 13;
									continue;
								}
								case 13:
								{
									bool flag;
									bool flag2;
									if (flag != flag2)
									{
										num = 29;
										continue;
									}
									break;
								}
								case 14:
								{
									sprᜄ sprᜄ;
									spr\u2522 spr_u;
									spr_u.ᜁ(spr_u.ᜃ() + sprᜄ.ᜃ());
									num4 = A_1 + sprᜄ.ᜃ();
									num = 0;
									continue;
								}
								case 15:
								{
									double num2;
									double num3;
									if (spr\u1BF0.ᜀ(Math.Abs(num2), Math.Abs(num3), sprᨪ.ᜀ().ᜄ()))
									{
										num = 17;
										continue;
									}
									break;
								}
								case 16:
									num = 3;
									continue;
								case 17:
								{
									sprᜄ sprᜄ;
									spr\u2440 spr_u2;
									spr_u2.ᜁ(spr_u2.ᜃ() + sprᜄ.ᜃ());
									num4 = A_1 + sprᜄ.ᜃ();
									num = 6;
									continue;
								}
								case 18:
								{
									spr\u2440 spr_u2;
									if (spr\u1BF0.ᜀ(A_2, spr_u2.ᜂ(), sprᨪ.ᜀ().ᜄ()))
									{
										num = 28;
										continue;
									}
									break;
								}
								case 19:
								{
									sprẏ sprẏ;
									spr\u2522 spr_u;
									if ((spr_u = sprẏ as spr\u2522) != null)
									{
										num = 16;
										continue;
									}
									break;
								}
								case 20:
								{
									sprᜄ sprᜄ;
									spr\u17BD spr_u17BD;
									spr_u17BD.ᜁ(spr_u17BD.ᜃ() + sprᜄ.ᜃ());
									num4 = A_1 + sprᜄ.ᜃ();
									num = 5;
									continue;
								}
								case 21:
								{
									spr\u17BD spr_u17BD;
									if (spr\u1BF0.ᜀ(A_2, spr_u17BD.ᜂ(), sprᨪ.ᜀ().ᜄ()))
									{
										num = 12;
										continue;
									}
									break;
								}
								case 22:
									num = 18;
									continue;
								case 23:
								{
									sprẏ sprẏ;
									spr\u2440 spr_u2;
									if ((spr_u2 = sprẏ as spr\u2440) != null)
									{
										num = 22;
										continue;
									}
									num = 19;
									continue;
								}
								case 24:
								{
									double num2;
									double num3;
									if (spr\u1BF0.ᜀ(Math.Abs(num2), Math.Abs(num3), sprᨪ.ᜀ().ᜄ()))
									{
										num = 14;
										continue;
									}
									break;
								}
								case 25:
								{
									sprẏ sprẏ;
									spr\u17BD spr_u17BD;
									if ((spr_u17BD = sprẏ as spr\u17BD) != null)
									{
										num = 10;
										continue;
									}
									num = 23;
									continue;
								}
								case 26:
									num = 25;
									continue;
								case 27:
									goto IL_04C1;
								case 28:
								{
									sprᜄ sprᜄ;
									bool flag2;
									double num3;
									spr\u2440 spr_u2;
									this.ᜀ(sprᜄ, spr_u2.ᜃ(), out num3, out flag2);
									num = 11;
									continue;
								}
								case 29:
									num = 32;
									continue;
								case 30:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 2;
										continue;
									}
									sprẏ sprẏ = (sprẏ)enumerator2.Current;
									num = 1;
									continue;
								}
								case 31:
								{
									sprᜄ sprᜄ;
									spr\u2522 spr_u;
									bool flag2;
									double num3;
									this.ᜀ(sprᜄ, spr_u.ᜃ(), out num3, out flag2);
									num = 9;
									continue;
								}
								case 32:
								{
									double num2;
									double num3;
									if (spr\u1BF0.ᜀ(Math.Abs(num2), Math.Abs(num3), sprᨪ.ᜀ().ᜄ()))
									{
										num = 20;
										continue;
									}
									break;
								}
								}
								IL_03C5:
								num = 30;
								continue;
								goto IL_03C5;
							}
							IL_024D:
							IL_027D:
							IL_0419:
							return num4;
							IL_04C1:;
						}
						finally
						{
							IDisposable disposable;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_04FD:
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0525;
									case 1:
										disposable.Dispose();
										num = 0;
										continue;
									case 2:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_0527;
									}
									goto IL_04F4;
								}
								IL_0525:
								IL_0527:
								goto EndFinally_25;
							default:
								if (false)
								{
								}
								break;
							}
							IL_04F4:
							IEnumerator enumerator2;
							disposable = enumerator2 as IDisposable;
							goto IL_04FD;
							EndFinally_25:;
						}
						break;
					case 7:
					{
						sprᜄ sprᜄ;
						if (sprᜄ != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					case 8:
						if (sprᨪ.ᜀ().ᜁ())
						{
							num = 5;
							continue;
						}
						break;
					case 9:
					{
						sprᜄ sprᜄ;
						if (sprᜄ.ᜁ(A_1))
						{
							num = 10;
							continue;
						}
						num = 8;
						continue;
					}
					case 10:
					{
						sprᜄ sprᜄ;
						num4 = sprᜄ.ᜀ(A_1);
						num = 11;
						continue;
					}
					case 11:
						goto IL_05D8;
					}
					IL_0528:
					num = 0;
					continue;
					goto IL_0528;
				}
				IL_05D8:
				return num4;
				IL_05E9:
				return A_1;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable2 != null)
							{
								num = 1;
								continue;
							}
							goto IL_0636;
						case 1:
							disposable2.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0634;
						}
						break;
					}
				}
				IL_0634:
				IL_0636:;
			}
			return num4;
		}
		}
	}

	// Token: 0x0600511B RID: 20763 RVA: 0x0041728C File Offset: 0x0041628C
	private void ᜀ(sprᜄ A_0, double A_1, out double A_2, out bool A_3)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_004C;
		}
		if (false)
		{
		}
		A_3 = false;
		if (A_1 < A_0.ᜁ())
		{
			if (true)
			{
			}
			A_3 = true;
			A_2 = A_0.ᜁ() - A_1;
			return;
		}
		IL_004C:
		A_2 = A_1 - (A_0.ᜁ() + A_0.ᜂ());
	}

	// Token: 0x0600511C RID: 20764 RVA: 0x004172F8 File Offset: 0x004162F8
	private double ᜀ(sprẏ A_0, double A_1)
	{
		if (true)
		{
		}
		double num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = A_0.ᜀ().GetEnumerator();
				try
				{
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 7;
							continue;
						case 1:
							num = 2;
							continue;
						case 2:
							goto IL_010F;
						case 3:
							goto IL_00DE;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							spr\u25B5 spr_u25B = (spr\u25B5)enumerator.Current;
							spr\u2098 spr_u = spr_u25B as spr\u2098;
							num = 8;
							continue;
						}
						case 5:
						{
							spr\u2098 spr_u;
							num2 = spr_u.ᜄ(A_1);
							num = 3;
							continue;
						}
						case 7:
						{
							spr\u2098 spr_u;
							if (spr_u.ᜂ(A_1))
							{
								num = 5;
								continue;
							}
							break;
						}
						case 8:
						{
							spr\u2098 spr_u;
							if (spr_u != null)
							{
								num = 0;
								continue;
							}
							break;
						}
						}
						IL_0084:
						num = 4;
						continue;
						goto IL_0084;
					}
					IL_00DE:
					break;
					IL_010F:
					return A_1;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_015B;
							case 2:
								goto IL_0159;
							}
							break;
						}
					}
					IL_0159:
					IL_015B:;
				}
				break;
			}
			}
			break;
		}
		return num2;
	}

	// Token: 0x0600511D RID: 20765 RVA: 0x00417474 File Offset: 0x00416474
	private void ᜀ(spr\u2475 A_0, spr\u2125 A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		switch (0)
		{
		default:
		{
			int num = this.ᜀ.ᜄ();
			double num2 = A_1.ᜄ();
			double num3 = (double)num / num2;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num4 = 25;
				for (;;)
				{
					double num5;
					double num7;
					double num9;
					sprᜄ sprᜄ;
					spr\u2098 spr_u;
					double num12;
					double num14;
					double num16;
					bool flag;
					bool flag2;
					switch (num4)
					{
					case 0:
						num5 = -num5;
						num4 = 54;
						continue;
					case 1:
					{
						double num6;
						double num8;
						if (Math.Abs(num6 - num7) < Math.Abs(num8 - num9))
						{
							num4 = 11;
							continue;
						}
						num4 = 9;
						continue;
					}
					case 2:
						sprᜄ.ᜂ(-sprᜄ.ᜄ());
						num4 = 7;
						continue;
					case 3:
						if (spr_u.ᜂ() > 0.0)
						{
							num4 = 39;
							continue;
						}
						goto IL_049C;
					case 4:
						goto IL_087C;
					case 5:
						num4 = 52;
						continue;
					case 6:
					{
						int num10;
						spr_u.ᜃ((double)num10 * num3 - sprᨪ.ᜀ().ᜄ());
						num4 = 16;
						continue;
					}
					case 7:
						goto IL_06BA;
					case 8:
					{
						double num11;
						double num13;
						if (Math.Abs(num11 - num12) < Math.Abs(num13 - num14))
						{
							num4 = 22;
							continue;
						}
						num4 = 3;
						continue;
					}
					case 9:
						if (sprᜄ.ᜄ() > 0.0)
						{
							num4 = 18;
							continue;
						}
						goto IL_06DE;
					case 10:
						num4 = 37;
						continue;
					case 11:
						num4 = 19;
						continue;
					case 12:
					{
						double num15;
						spr_u.ᜀ(spr_u.ᜄ() + ((spr_u.ᜃ() > 0.0) ? num15 : (-num15)));
						num4 = 21;
						continue;
					}
					case 13:
						if (sprᜄ != null)
						{
							num4 = 29;
							continue;
						}
						break;
					case 14:
					{
						int num10;
						if (num10 > 0)
						{
							num4 = 55;
							continue;
						}
						break;
					}
					case 15:
						if (sprᜄ.ᜂ() < 0.0)
						{
							num4 = 2;
							continue;
						}
						goto IL_06BA;
					case 16:
						if (spr_u.ᜃ() < 0.0)
						{
							num4 = 17;
							continue;
						}
						goto IL_05E4;
					case 17:
						spr_u.ᜃ(-spr_u.ᜂ());
						num4 = 57;
						continue;
					case 18:
						num5 = -num5;
						num4 = 51;
						continue;
					case 19:
						if (sprᜄ.ᜄ() < 0.0)
						{
							num4 = 0;
							continue;
						}
						goto IL_0596;
					case 20:
						num16 = -num16;
						num4 = 36;
						continue;
					case 22:
						num4 = 46;
						continue;
					case 23:
					{
						int num17;
						if (num17 > 0)
						{
							num4 = 5;
							continue;
						}
						break;
					}
					case 24:
					{
						if (!enumerator.MoveNext())
						{
							num4 = 48;
							continue;
						}
						spr\u25B5 spr_u25B = (spr\u25B5)enumerator.Current;
						spr_u = spr_u25B as spr\u2098;
						num4 = 26;
						continue;
					}
					case 26:
					{
						if (spr_u != null)
						{
							num4 = 41;
							continue;
						}
						spr\u25B5 spr_u25B;
						sprᜄ = spr_u25B as sprᜄ;
						num4 = 13;
						continue;
					}
					case 27:
						goto IL_0608;
					case 28:
						if (sprᨪ.ᜀ().ᜂ())
						{
							num4 = 34;
							continue;
						}
						break;
					case 29:
					{
						double num6 = sprᜄ.ᜁ() * num2 / (double)num;
						num7 = Math.Round(num6);
						double num8 = (sprᜄ.ᜁ() + sprᜄ.ᜄ()) * num2 / (double)num;
						num9 = Math.Round(num8);
						num5 = sprᨪ.ᜀ().ᜊ();
						flag = false;
						num4 = 1;
						continue;
					}
					case 30:
						if (sprᨪ.ᜀ().ᜂ())
						{
							num4 = 10;
							continue;
						}
						break;
					case 31:
						goto IL_049C;
					case 32:
						goto IL_0407;
					case 33:
					{
						double num18 = Math.Abs(sprᜄ.ᜂ() - sprᜄ.ᜄ());
						num4 = 56;
						continue;
					}
					case 34:
						num4 = 50;
						continue;
					case 35:
					{
						int num17;
						sprᜄ.ᜂ((double)num17 * num3 - sprᨪ.ᜀ().ᜄ());
						num4 = 15;
						continue;
					}
					case 36:
						goto IL_0835;
					case 37:
						if (Math.Abs(spr_u.ᜃ()) > num3)
						{
							num4 = 53;
							continue;
						}
						break;
					case 38:
						goto IL_0407;
					case 39:
						num16 = -num16;
						num4 = 31;
						continue;
					case 40:
						if (!flag)
						{
							num4 = 33;
							continue;
						}
						break;
					case 41:
					{
						double num11 = spr_u.ᜁ() * num2 / (double)num;
						num12 = Math.Round(num11);
						double num13 = (spr_u.ᜁ() + spr_u.ᜂ()) * num2 / (double)num;
						num14 = Math.Round(num13);
						num16 = sprᨪ.ᜀ().ᜊ();
						flag2 = false;
						num4 = 8;
						continue;
					}
					case 42:
					{
						int num17 = (int)(sprᜄ.ᜂ() / num3);
						num4 = 23;
						continue;
					}
					case 43:
					{
						double num15 = Math.Abs(spr_u.ᜃ() - spr_u.ᜂ());
						num4 = 12;
						continue;
					}
					case 44:
						goto IL_0608;
					case 45:
						if (!flag2)
						{
							num4 = 43;
							continue;
						}
						break;
					case 46:
						if (spr_u.ᜂ() < 0.0)
						{
							num4 = 20;
							continue;
						}
						goto IL_0835;
					case 48:
						num4 = 4;
						continue;
					case 49:
					{
						int num10;
						if (spr_u.ᜃ() - (double)num10 * num3 < num3 / 2.0)
						{
							num4 = 6;
							continue;
						}
						break;
					}
					case 50:
						if (Math.Abs(sprᜄ.ᜂ()) > num3)
						{
							num4 = 42;
							continue;
						}
						break;
					case 51:
						goto IL_06DE;
					case 52:
					{
						int num17;
						if (sprᜄ.ᜂ() - (double)num17 * num3 < num3 / 2.0)
						{
							num4 = 35;
							continue;
						}
						break;
					}
					case 53:
					{
						int num10 = (int)(spr_u.ᜃ() / num3);
						num4 = 14;
						continue;
					}
					case 54:
						goto IL_0596;
					case 55:
						num4 = 49;
						continue;
					case 56:
					{
						double num18;
						sprᜄ.ᜃ(sprᜄ.ᜀ() + ((sprᜄ.ᜂ() > 0.0) ? num18 : (-num18)));
						num4 = 47;
						continue;
					}
					case 57:
						goto IL_05E4;
					}
					IL_0160:
					num4 = 24;
					continue;
					goto IL_0160;
					IL_0407:
					num4 = 28;
					continue;
					IL_049C:
					spr_u.ᜀ((double)num * num14 / num2 - spr_u.ᜂ() + num16);
					spr_u.ᜁ(spr_u.ᜄ() - spr_u.ᜁ());
					flag2 = false;
					num4 = 27;
					continue;
					IL_0596:
					sprᜄ.ᜃ((double)num * num7 / num2 + num5);
					sprᜄ.ᜄ(sprᜄ.ᜀ() - sprᜄ.ᜁ());
					flag = true;
					num4 = 32;
					continue;
					IL_05E4:
					num4 = 45;
					continue;
					IL_0608:
					num4 = 30;
					continue;
					IL_06BA:
					num4 = 40;
					continue;
					IL_06DE:
					sprᜄ.ᜃ((double)num * num9 / num2 - sprᜄ.ᜄ() + num5);
					sprᜄ.ᜄ(sprᜄ.ᜀ() - sprᜄ.ᜁ());
					flag = false;
					num4 = 38;
					continue;
					IL_0835:
					spr_u.ᜀ((double)num * num12 / num2 + num16);
					spr_u.ᜁ(spr_u.ᜄ() - spr_u.ᜁ());
					flag2 = true;
					num4 = 44;
				}
				IL_087C:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num4 = 0;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (disposable != null)
							{
								num4 = 1;
								continue;
							}
							goto IL_08C6;
						case 1:
							disposable.Dispose();
							num4 = 2;
							continue;
						case 2:
							goto IL_08C4;
						}
						break;
					}
				}
				IL_08C4:
				IL_08C6:;
			}
			break;
		}
		}
	}

	// Token: 0x04003AC1 RID: 15041
	private sprᠩ ᜀ;

	// Token: 0x04003AC2 RID: 15042
	private int ᜁ;

	// Token: 0x04003AC3 RID: 15043
	private double ᜂ;
}
