using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000A6C RID: 2668
internal class sprᜥ
{
	// Token: 0x0600531A RID: 21274 RVA: 0x0042BDD8 File Offset: 0x0042ADD8
	public static byte[] ᜀ(byte[] A_0, byte[] A_1, byte[] A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream(A_0);
			byte[] array;
			try
			{
				spr\u244D spr_u244D = new spr\u244D(memoryStream);
				spr_u244D.ᜃ();
				spr_u244D.ᜁ(PdfNamedAction.b("\uee85\ued87\ueb89\ue88b", num));
				spr\u24AA spr_u24AA = spr\u24AA.ᜀ(spr_u244D.ᜁ());
				spr_u244D.ᜁ(PdfNamedAction.b("\ueb85\ue987\uf289ﲋ", num));
				spr᭔ spr᭔ = new spr᭔(spr_u244D.ᜁ());
				spr_u244D.ᜁ(PdfNamedAction.b("\uee85\ue087\uef89\ued8b", num));
				spr\u21B6 spr_u21B = new spr\u21B6(spr_u244D.ᜁ());
				spr_u244D.ᜁ(PdfNamedAction.b("\uee85\ue587ﺉ\uf48b", num));
				spr\u2186 spr_u = new spr\u2186(spr_u244D.ᜁ(), (int)spr_u21B.ᜊ, (int)spr᭔.ᜍ);
				spr\u17D6 spr_u17D = new spr\u17D6(spr_u244D.ᜅ().ᜃ);
				IEnumerator enumerator = spr_u244D.ᜂ().GetValueList().GetEnumerator();
				try
				{
					int num2 = 0;
					for (;;)
					{
						spr\u22EB spr_u22EB;
						switch (num2)
						{
						case 2:
							if (!enumerator.MoveNext())
							{
								num2 = 15;
								continue;
							}
							spr_u22EB = (spr\u22EB)enumerator.Current;
							num2 = 8;
							continue;
						case 3:
							goto IL_03F0;
						case 4:
							goto IL_02A9;
						case 5:
							spr᱅.\u1B7C = new Dictionary<string, int>(6)
							{
								{
									PdfNamedAction.b("\uee85\uec87\ue789\uf48b", num),
									0
								},
								{
									PdfNamedAction.b("킅첇잉풋", num),
									1
								},
								{
									PdfNamedAction.b("\ue585ﺇﺉ겋", num),
									2
								},
								{
									PdfNamedAction.b("\uea85\ue787\ue989\ued8b", num),
									3
								},
								{
									PdfNamedAction.b("\ue185\ue487\uf389\uea8b", num),
									4
								},
								{
									PdfNamedAction.b("\uee85\ued87\ueb89\ue88b", num),
									5
								}
							};
							num2 = 12;
							continue;
						case 6:
						{
							string text;
							int num3;
							if (spr᱅.\u1B7C.TryGetValue(text, out num3))
							{
								num2 = 16;
								continue;
							}
							goto IL_02A9;
						}
						case 7:
							if (spr᱅.\u1B7C == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0370;
						case 8:
						{
							string text;
							if ((text = spr_u22EB.ᜄ) != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_02A9;
						}
						case 11:
							num2 = 4;
							continue;
						case 12:
							goto IL_0370;
						case 13:
						{
							int num3;
							switch (num3)
							{
							case 0:
								spr_u17D.ᜀ(spr_u22EB.ᜄ, sprᜥ.ᜀ(spr_u244D.ᜀ(spr_u22EB.ᜄ), spr᭔.ᜍ, spr_u24AA.ᜋ, spr_u));
								num2 = 17;
								continue;
							case 1:
								spr_u17D.ᜀ(spr_u22EB.ᜄ, sprᜥ.ᜀ(spr_u244D.ᜀ(spr_u22EB.ᜄ)));
								num2 = 10;
								continue;
							case 2:
								spr_u17D.ᜀ(spr_u22EB.ᜄ, sprᜥ.ᜁ(spr_u244D.ᜀ(spr_u22EB.ᜄ)));
								num2 = 9;
								continue;
							case 3:
							case 5:
								break;
							case 4:
								sprᮽ.ᜀ(spr_u17D, spr_u244D.ᜀ(spr_u22EB.ᜄ), A_1, A_2, spr_u24AA);
								num2 = 1;
								continue;
							default:
								num2 = 11;
								continue;
							}
							break;
						}
						case 15:
							num2 = 3;
							continue;
						case 16:
							num2 = 13;
							continue;
						case 18:
							num2 = 7;
							continue;
						}
						IL_01A8:
						num2 = 2;
						continue;
						goto IL_01A8;
						IL_02A9:
						spr_u17D.ᜀ(spr_u22EB.ᜄ, spr_u244D.ᜀ(spr_u22EB.ᜄ));
						num2 = 14;
						continue;
						IL_0370:
						num2 = 6;
					}
					IL_03F0:;
				}
				finally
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
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0454;
							case 1:
								if (disposable != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_0456;
							case 2:
								disposable.Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
					IL_0454:
					IL_0456:;
				}
				spr_u17D.ᜀ(PdfNamedAction.b("\uee85\ued87\ueb89\ue88b", num), spr_u24AA.ᜃ());
				array = spr_u17D.ᜀ();
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num2 = 1;
						continue;
					case 1:
						goto IL_04B8;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_04B8:;
			}
			return array;
		}
		}
	}

	// Token: 0x0600531B RID: 21275 RVA: 0x0042C2D8 File Offset: 0x0042B2D8
	private static byte[] ᜁ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream(A_0);
			byte[] array;
			try
			{
				spr\u25CD spr_u25CD = new spr\u25CD(memoryStream);
				ushort num = spr_u25CD.ᜆ();
				MemoryStream memoryStream2 = new MemoryStream((int)(num * 2));
				try
				{
					for (;;)
					{
						spr\u24E2 spr_u24E = new spr\u24E2(memoryStream2);
						short num2 = 0;
						int num3 = 0;
						int num4 = 10;
						for (;;)
						{
							int num8;
							switch (num4)
							{
							case 0:
								array = memoryStream2.ToArray();
								num4 = 19;
								continue;
							case 1:
								goto IL_02D4;
							case 2:
								goto IL_02D4;
							case 3:
							{
								short num5 = spr_u25CD.ᜃ();
								short num7;
								int num6 = (int)(238 * (num7 - 248 + 1) + num5);
								num8 = (int)num2 + num6;
								num4 = 20;
								continue;
							}
							case 4:
								if (num8 < -32768)
								{
									num4 = 24;
									continue;
								}
								num4 = 5;
								continue;
							case 5:
								if (num8 > 32767)
								{
									num4 = 22;
									continue;
								}
								goto IL_013F;
							case 6:
							{
								short num7;
								if (num7 >= 248)
								{
									num4 = 21;
									continue;
								}
								goto IL_021B;
							}
							case 7:
							{
								short num7;
								if (num7 < 238)
								{
									num4 = 12;
									continue;
								}
								num4 = 6;
								continue;
							}
							case 8:
								goto IL_013F;
							case 9:
							{
								if (num3 >= (int)num)
								{
									num4 = 0;
									continue;
								}
								short num7 = spr_u25CD.ᜃ();
								num4 = 7;
								continue;
							}
							case 10:
								goto IL_01F6;
							case 11:
							{
								short num7;
								if (num7 >= 239)
								{
									num4 = 18;
									continue;
								}
								goto IL_02BB;
							}
							case 12:
							{
								short num7;
								num8 = (int)(num2 + num7);
								num4 = 2;
								continue;
							}
							case 13:
								goto IL_02D4;
							case 14:
							{
								short num7;
								if (num7 <= 255)
								{
									num4 = 3;
									continue;
								}
								goto IL_021B;
							}
							case 15:
								goto IL_01F6;
							case 16:
							{
								short num7;
								if (num7 <= 247)
								{
									num4 = 23;
									continue;
								}
								goto IL_02BB;
							}
							case 17:
								goto IL_013F;
							case 18:
								num4 = 16;
								continue;
							case 19:
								goto IL_0311;
							case 20:
								goto IL_02D4;
							case 21:
								num4 = 14;
								continue;
							case 22:
								num8 -= 65536;
								num4 = 8;
								continue;
							case 23:
							{
								short num9 = spr_u25CD.ᜃ();
								short num7;
								int num10 = (int)(-(int)(238 * (num7 - 239) + num9));
								num8 = (int)num2 + num10;
								num4 = 1;
								continue;
							}
							case 24:
								num8 += 65536;
								num4 = 17;
								continue;
							}
							break;
							IL_013F:
							spr_u24E.ᜃ(num8);
							num2 = (short)num8;
							num3++;
							num4 = 15;
							continue;
							IL_01F6:
							num4 = 9;
							continue;
							IL_021B:
							num4 = 11;
							continue;
							IL_02BB:
							num8 = (int)(num2 + spr_u25CD.ᜅ());
							num4 = 13;
							continue;
							IL_02D4:
							num4 = 4;
						}
					}
					IL_0311:;
				}
				finally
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
						int num4 = 0;
						for (;;)
						{
							switch (num4)
							{
							case 1:
								goto IL_036D;
							case 2:
								((IDisposable)memoryStream2).Dispose();
								num4 = 1;
								continue;
							}
							if (memoryStream2 == null)
							{
								break;
							}
							num4 = 2;
						}
						IL_036D:
						break;
					}
					}
				}
			}
			finally
			{
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 1:
						goto IL_03AB;
					case 2:
						((IDisposable)memoryStream).Dispose();
						num4 = 1;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num4 = 2;
				}
				IL_03AB:;
			}
			return array;
		}
		}
	}

	// Token: 0x0600531C RID: 21276 RVA: 0x0042C6CC File Offset: 0x0042B6CC
	private static byte[] ᜀ(byte[] A_0, ushort A_1, ushort A_2, spr\u2186 A_3)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream = new MemoryStream(A_0);
			byte[] array;
			try
			{
				for (;;)
				{
					spr\u25CD spr_u25CD = new spr\u25CD(memoryStream);
					ushort num = spr_u25CD.ᜆ();
					int num2 = 8;
					for (;;)
					{
						spr\u2188 spr_u;
						int num3;
						sprᠥ sprᠥ;
						int num6;
						switch (num2)
						{
						case 0:
							goto IL_01A3;
						case 1:
							spr_u = new spr\u2188(memoryStream);
							num3 = 0;
							num2 = 5;
							continue;
						case 2:
							goto IL_02CA;
						case 3:
							goto IL_030C;
						case 4:
						{
							int num4;
							ushort num5;
							if (num4 >= (int)num5)
							{
								num2 = 1;
								continue;
							}
							sprᠿ sprᠿ = sprᠿ.ᜀ(spr_u25CD);
							spr\u1D3E spr_u1D3E = new spr\u1D3E();
							spr_u1D3E.ᜀ = sprᠿ.ᜀ;
							spr_u1D3E.ᜁ = sprᠿ.ᜁ;
							spr_u1D3E.ᜂ = new byte[(int)A_1];
							sprᠥ.ᜁ[num4] = spr_u1D3E;
							num4++;
							num2 = 10;
							continue;
						}
						case 5:
							goto IL_01A3;
						case 6:
							if (num6 >= (int)A_1)
							{
								num2 = 7;
								continue;
							}
							goto IL_013D;
						case 7:
							num3++;
							num2 = 0;
							continue;
						case 8:
						{
							if (num == 65535)
							{
								num2 = 15;
								continue;
							}
							sprᠥ = new sprᠥ();
							sprᠥ.ᜃ = num;
							sprᠥ.ᜂ = (int)A_1;
							ushort num5 = spr_u25CD.ᜆ();
							sprᠥ.ᜀ = spr_u25CD.ᜁ();
							sprᠥ.ᜁ = new spr\u1D3E[(int)num5];
							int num4 = 0;
							num2 = 2;
							continue;
						}
						case 9:
							goto IL_0090;
						case 10:
							goto IL_02CA;
						case 11:
							goto IL_0090;
						case 12:
							sprᠥ.ᜀ();
							array = sprᠥ.ᜃ();
							num2 = 3;
							continue;
						case 13:
							try
							{
								MemoryStream memoryStream2;
								spr\u24E2 spr_u24E = new spr\u24E2(memoryStream2);
								spr_u24E.ᜁ((int)(ushort.MaxValue - num));
								spr_u24E.ᜀ(A_0, 2, A_0.Length - 2);
								array = memoryStream2.ToArray();
								goto IL_034C;
							}
							finally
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
									num2 = 2;
									for (;;)
									{
										MemoryStream memoryStream2;
										switch (num2)
										{
										case 0:
											((IDisposable)memoryStream2).Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_013A;
										}
										if (memoryStream2 == null)
										{
											break;
										}
										num2 = 0;
									}
									IL_013A:
									break;
								}
							}
							goto IL_013D;
						case 14:
						{
							ushort num5;
							if (num3 >= (int)num5)
							{
								num2 = 12;
								continue;
							}
							num6 = 0;
							num2 = 11;
							continue;
						}
						case 15:
						{
							MemoryStream memoryStream2 = new MemoryStream();
							num2 = 13;
							continue;
						}
						}
						break;
						IL_0090:
						num2 = 6;
						continue;
						IL_013D:
						int num7 = (int)((((short)(64 * sprᠥ.ᜁ[num3].ᜁ) * A_3.ᜀ(num6).ᜀ + (short)(A_2 / 2)) / (short)A_2 + 32) / 64);
						short num8 = spr_u.ᜀ();
						sprᠥ.ᜁ[num3].ᜂ[num6] = (byte)(num7 + (int)num8);
						num6++;
						num2 = 9;
						continue;
						IL_01A3:
						num2 = 14;
						continue;
						IL_02CA:
						num2 = 4;
					}
				}
				IL_030C:;
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num2 = 1;
						continue;
					case 1:
						goto IL_0349;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_0349:;
			}
			IL_034C:
			if (true)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x0600531D RID: 21277 RVA: 0x0042CA70 File Offset: 0x0042BA70
	private static byte[] ᜀ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream = new MemoryStream(A_0);
			byte[] array;
			try
			{
				spr\u25CD spr_u25CD = new spr\u25CD(memoryStream);
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					for (;;)
					{
						spr\u24E2 spr_u24E = new spr\u24E2(memoryStream2);
						ushort num = spr_u25CD.ᜆ();
						int num2 = 7;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00CC;
							case 1:
								num2 = 13;
								continue;
							case 2:
								goto IL_009D;
							case 3:
							{
								int num3;
								ushort num4;
								if (num3 >= (int)num4)
								{
									num2 = 10;
									continue;
								}
								spr\u1941 spr_u;
								spr_u.ᜀ[num3] = new spr\u1DD6();
								spr\u2188 spr_u2;
								short num5 = spr_u2.ᜀ();
								short num6 = spr_u2.ᜀ();
								short num7 = spr_u2.ᜀ();
								ushort num8;
								spr_u.ᜀ[num3].ᜂ = num8 + (ushort)num5;
								short num10;
								int num9 = (int)((spr_u.ᜀ[num3].ᜂ * (ushort)num10 + 1024) / 2048);
								short num12;
								int num11 = (int)(-(spr_u.ᜀ[num3].ᜂ * (ushort)num12 + 1024) / 2048);
								spr_u.ᜀ[num3].ᜀ = (short)(num9 + (int)num6);
								spr_u.ᜀ[num3].ᜁ = (short)(num11 + (int)num7);
								num8 += 1;
								num3++;
								num2 = 9;
								continue;
							}
							case 4:
								goto IL_0158;
							case 5:
								goto IL_0132;
							case 6:
								goto IL_02F2;
							case 7:
								if (num != 65535)
								{
									num2 = 1;
									continue;
								}
								goto IL_009D;
							case 8:
							{
								int num13;
								ushort num14;
								if (num13 >= (int)num14)
								{
									num2 = 12;
									continue;
								}
								ushort num8 = 8;
								ushort num4 = spr_u25CD.ᜆ();
								short num10 = spr_u25CD.ᜅ();
								short num12 = spr_u25CD.ᜅ();
								spr\u1941 spr_u = new spr\u1941();
								spr_u.ᜀ = new spr\u1DD6[(int)num4];
								spr\u2188 spr_u2 = new spr\u2188(memoryStream);
								int num3 = 0;
								num2 = 5;
								continue;
							}
							case 9:
								goto IL_0132;
							case 10:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0179;
								default:
								{
									if (false)
									{
									}
									spr\u1941 spr_u;
									spr_u.ᜀ(spr_u24E);
									int num13;
									num13++;
									num2 = 11;
									continue;
								}
								}
								break;
							case 11:
								goto IL_0158;
							case 12:
								goto IL_0179;
							case 13:
							{
								if (num == 65534)
								{
									num2 = 2;
									continue;
								}
								ushort num14 = spr_u25CD.ᜆ();
								ushort num15 = spr_u25CD.ᜆ();
								spr_u24E.ᜁ((int)num);
								spr_u24E.ᜁ((int)num14);
								spr_u24E.ᜁ((int)num15);
								spr_u24E.ᜀ(spr_u25CD.ᜁ((int)(num15 * 6)));
								int num13 = 0;
								num2 = 4;
								continue;
							}
							}
							break;
							IL_009D:
							spr_u24E.ᜁ((int)(ushort.MaxValue - num));
							spr_u24E.ᜀ(A_0, 2, A_0.Length - 2);
							array = memoryStream2.ToArray();
							num2 = 0;
							continue;
							IL_0132:
							num2 = 3;
							continue;
							IL_0158:
							num2 = 8;
							continue;
							IL_0179:
							array = memoryStream2.ToArray();
							num2 = 6;
						}
					}
					IL_00CC:
					IL_02F2:;
				}
				finally
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_032F;
						case 1:
							((IDisposable)memoryStream2).Dispose();
							num2 = 0;
							continue;
						}
						if (memoryStream2 == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_032F:;
				}
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num2 = 1;
						continue;
					case 1:
						goto IL_036D;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_036D:;
			}
			if (true)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x04003B79 RID: 15225
	private const short ᜀ = 255;

	// Token: 0x04003B7A RID: 15226
	private const short ᜁ = 248;

	// Token: 0x04003B7B RID: 15227
	private const short ᜂ = 247;

	// Token: 0x04003B7C RID: 15228
	private const short ᜃ = 239;

	// Token: 0x04003B7D RID: 15229
	private const short ᜄ = 238;
}
