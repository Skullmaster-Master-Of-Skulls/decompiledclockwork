using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000756 RID: 1878
internal class spr\u2236
{
	// Token: 0x060038B9 RID: 14521 RVA: 0x002DF9A4 File Offset: 0x002DE9A4
	internal static void ᜂ(spr᮱ A_0)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				bool flag = false;
				flag |= spr\u2236.ᜀ(A_0, 1f);
				A_0.ᜢ();
				flag |= spr\u2236.ᜁ(A_0);
				flag |= spr\u2236.ᜀ(A_0);
				flag |= spr\u2236.ᜀ(A_0, 2f);
				A_0.ᜢ();
				if (!flag)
				{
					return;
				}
				break;
			}
			}
		}
	}

	// Token: 0x060038BA RID: 14522 RVA: 0x002DFA24 File Offset: 0x002DEA24
	private static bool ᜀ(spr᮱ A_0, float A_1)
	{
		bool flag;
		for (;;)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					flag = false;
					spr\u1DBB spr_u1DBB = new spr\u1DBB();
					spr᮱ spr᮱ = new spr᮱();
					IEnumerator enumerator = A_0.GetEnumerator();
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_01BF;
						case 1:
							if (!spr᮱.ᜟ())
							{
								num = 0;
								continue;
							}
							return flag;
						case 2:
							goto IL_01DC;
						case 3:
							if (true)
							{
							}
							try
							{
								num = 5;
								for (;;)
								{
									bool flag2;
									switch (num)
									{
									case 0:
										num = 8;
										continue;
									case 1:
										if (!spr_u1DBB.ᜇ())
										{
											num = 4;
											continue;
										}
										break;
									case 3:
										if (flag2)
										{
											num = 6;
											continue;
										}
										goto IL_00E6;
									case 4:
									{
										ArrayList arrayList = spr\u2236.ᜂ(spr_u1DBB);
										sprᠡ sprᠡ;
										spr_u1DBB.ᜃ(sprᠡ);
										flag2 = spr\u2236.ᜁ(spr_u1DBB);
										num = 3;
										continue;
									}
									case 6:
									{
										ArrayList arrayList;
										spr\u2236.ᜀ(spr᮱, arrayList, spr_u1DBB);
										num = 7;
										continue;
									}
									case 7:
										goto IL_00E6;
									case 8:
										goto IL_0171;
									case 9:
									{
										if (!enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
										spr_u1DBB.ᜅ();
										spr\u2236.ᜀ(spr_u1DBB, sprᠡ, A_0, A_1);
										num = 1;
										continue;
									}
									}
									goto IL_00AC;
									IL_00E6:
									flag = flag || flag2;
									num = 2;
									continue;
									IL_00F6:
									num = 9;
									continue;
									IL_00AC:
									goto IL_00F6;
								}
								IL_0171:
								goto IL_0050;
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
											goto IL_01BE;
										case 1:
											disposable.Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_01BC;
										}
										break;
									}
								}
								IL_01BC:
								IL_01BE:;
							}
							goto IL_01BF;
							IL_0050:
							num = 1;
							continue;
						}
						break;
						IL_01BF:
						A_0.ᜀ(spr᮱);
						num = 2;
					}
				}
				IL_01DC:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_01F2;
				}
				break;
			}
		}
		IL_01F2:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x060038BB RID: 14523 RVA: 0x002DFC48 File Offset: 0x002DEC48
	private static void ᜀ(spr᮱ A_0, ArrayList A_1, spr\u1DBB A_2)
	{
		for (;;)
		{
			IL_002C:
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0054:
				num++;
				num2 = 6;
				break;
			default:
				if (false)
				{
				}
				num = 0;
				num2 = 4;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (num >= A_1.Count)
					{
						num2 = 5;
						continue;
					}
					sprᠡ sprᠡ = A_2.ᜁ(num);
					num2 = 1;
					continue;
				}
				case 1:
				{
					sprᠡ sprᠡ;
					if (!(sprᠡ.ᜇ() is sprṛ))
					{
						num2 = 3;
						continue;
					}
					goto IL_0054;
				}
				case 2:
					goto IL_007D;
				case 3:
					num2 = 7;
					continue;
				case 4:
					goto IL_00B6;
				case 5:
					goto IL_00D5;
				case 6:
					goto IL_00B6;
				case 7:
				{
					sprᠡ sprᠡ;
					if (sprᠡ.ᜇ().ᜂ() != (PointF)A_1[num])
					{
						num2 = 8;
						continue;
					}
					goto IL_0054;
				}
				case 8:
				{
					sprᠡ sprᠡ;
					A_0.ᜀ(sprᠡ.ᜇ());
					sprᠡ.ᜆ();
					num2 = 2;
					continue;
				}
				}
				goto IL_002C;
				IL_00B6:
				num2 = 0;
			}
			IL_007D:
			goto IL_0054;
		}
		IL_00D5:
		if (true)
		{
		}
	}

	// Token: 0x060038BC RID: 14524 RVA: 0x002DFD70 File Offset: 0x002DED70
	private static ArrayList ᜂ(spr\u1DBB A_0)
	{
		ArrayList arrayList;
		for (;;)
		{
			arrayList = new ArrayList(A_0.ᜐ());
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_003A;
				case 1:
					return arrayList;
				case 2:
					goto IL_003A;
				case 3:
					if (num < A_0.ᜐ())
					{
						arrayList.Add(A_0.ᜁ(num).ᜇ().ᜂ());
						num++;
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003A;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				break;
				IL_003A:
				num2 = 3;
			}
		}
		return arrayList;
	}

	// Token: 0x060038BD RID: 14525 RVA: 0x002DFE28 File Offset: 0x002DEE28
	private static bool ᜁ(spr᮱ A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				spr᮱ spr᮱ = new spr᮱();
				IEnumerator enumerator = A_0.GetEnumerator();
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_032E;
					case 1:
						return flag;
					case 2:
						if (!spr᮱.ᜟ())
						{
							num = 0;
							continue;
						}
						return flag;
					case 3:
						try
						{
							num = 6;
							for (;;)
							{
								bool flag2;
								switch (num)
								{
								case 1:
									goto IL_02D4;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num = 3;
									continue;
								}
								case 3:
								{
									sprᠡ sprᠡ;
									if (sprᠡ.ᜇ() is sprឫ)
									{
										num = 8;
										continue;
									}
									break;
								}
								case 4:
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
										PointF pointF;
										sprឫ sprឫ;
										if (pointF != sprឫ.ᜂ())
										{
											num = 5;
											continue;
										}
										goto IL_0179;
									}
									}
									break;
								case 5:
								{
									sprឫ sprឫ;
									spr᮱.ᜀ(sprឫ);
									sprᠡ sprᠡ;
									sprᠡ.ᜆ();
									num = 10;
									continue;
								}
								case 7:
									try
									{
										num = 1;
										for (;;)
										{
											switch (num)
											{
											case 0:
												goto IL_0286;
											case 2:
												num = 0;
												continue;
											case 3:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num = 2;
													continue;
												}
												sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
												sprἂ sprἂ = sprᠡ2.ᜇ();
												num = 6;
												continue;
											}
											case 4:
											{
												sprឫ sprឫ;
												sprἂ sprἂ;
												sprឫ.ᜀ(sprἂ);
												sprᠡ sprᠡ2;
												sprᠡ2.ᜆ();
												flag2 = true;
												num = 5;
												continue;
											}
											case 6:
											{
												sprឫ sprឫ;
												sprἂ sprἂ;
												if (spr\u2499.ᜃ(sprἂ, sprឫ))
												{
													num = 4;
													continue;
												}
												break;
											}
											}
											IL_0257:
											num = 3;
											continue;
											goto IL_0257;
										}
										IL_0286:
										goto IL_018C;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator2;
											IDisposable disposable = enumerator2 as IDisposable;
											num = 2;
											for (;;)
											{
												switch (num)
												{
												case 0:
													goto IL_02D1;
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
													goto IL_02D3;
												}
												break;
											}
										}
										IL_02D1:
										IL_02D3:;
									}
									goto IL_02D4;
									IL_018C:
									num = 4;
									continue;
								case 8:
								{
									sprᠡ sprᠡ;
									sprឫ sprឫ = (sprឫ)sprᠡ.ᜇ();
									flag2 = false;
									spr\u1DBB spr_u1DBB = A_0.ᜅ(sprᠡ, 0f, 0f);
									PointF pointF = sprឫ.ᜂ();
									IEnumerator enumerator2 = spr_u1DBB.ᜎ();
									num = 7;
									continue;
								}
								case 9:
									goto IL_02E0;
								case 10:
									goto IL_0179;
								}
								IL_010E:
								if (true)
								{
								}
								num = 2;
								continue;
								goto IL_010E;
								IL_0179:
								flag = flag || flag2;
								num = 0;
								continue;
								IL_02D4:
								num = 9;
							}
							IL_02E0:
							goto IL_004C;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable2 = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_032B;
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
										goto IL_032D;
									}
									break;
								}
							}
							IL_032B:
							IL_032D:;
						}
						goto IL_032E;
						IL_004C:
						num = 2;
						continue;
					}
					break;
					IL_032E:
					A_0.ᜀ(spr᮱);
					num = 1;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060038BE RID: 14526 RVA: 0x002E01B0 File Offset: 0x002DF1B0
	private static bool ᜀ(spr᮱ A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				spr᮱ spr᮱ = new spr᮱();
				flag = false;
				IEnumerator enumerator = A_0.GetEnumerator();
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						try
						{
							num = 2;
							for (;;)
							{
								bool flag2;
								switch (num)
								{
								case 0:
									goto IL_0346;
								case 3:
								{
									sprᠡ sprᠡ;
									sprឫ sprឫ = (sprឫ)sprᠡ.ᜇ();
									PointF pointF = sprឫ.ᜂ();
									flag2 = false;
									spr\u1DBB spr_u1DBB = A_0.ᜅ(sprᠡ, 0f, 0f);
									IEnumerator enumerator2 = spr_u1DBB.ᜎ();
									num = 9;
									continue;
								}
								case 4:
								{
									sprᠡ sprᠡ;
									spr᮱.ᜀ(sprᠡ.ᜇ());
									sprᠡ.ᜆ();
									num = 10;
									continue;
								}
								case 5:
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
										sprᠡ sprᠡ;
										PointF pointF;
										if (sprᠡ.ᜇ().ᜂ() != pointF)
										{
											num = 4;
											continue;
										}
										goto IL_017E;
									}
									}
									break;
								case 6:
									goto IL_0352;
								case 7:
								{
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num = 8;
									continue;
								}
								case 8:
								{
									sprᠡ sprᠡ;
									if (sprᠡ.ᜇ() is sprឫ)
									{
										num = 3;
										continue;
									}
									break;
								}
								case 9:
									try
									{
										num = 5;
										for (;;)
										{
											switch (num)
											{
											case 0:
											{
												sprᠡ sprᠡ2;
												PointF pointF2;
												if (sprᠡ2.ᜇ().ᜂ() != pointF2)
												{
													num = 9;
													continue;
												}
												break;
											}
											case 1:
												goto IL_02F8;
											case 2:
											{
												sprឫ sprឫ;
												sprᠡ sprᠡ2;
												if (spr\u2499.ᜏ(sprᠡ2.ᜇ(), sprឫ))
												{
													num = 3;
													continue;
												}
												goto IL_0274;
											}
											case 3:
											{
												sprឫ sprឫ;
												sprᠡ sprᠡ2;
												flag2 = spr\u2236.ᜀ(sprឫ, sprᠡ2);
												num = 7;
												continue;
											}
											case 4:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num = 6;
													continue;
												}
												sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
												PointF pointF2 = sprᠡ2.ᜇ().ᜂ();
												num = 2;
												continue;
											}
											case 6:
												num = 1;
												continue;
											case 7:
												goto IL_0274;
											case 9:
											{
												sprᠡ sprᠡ2;
												spr᮱.ᜀ(sprᠡ2.ᜇ());
												sprᠡ2.ᜆ();
												num = 8;
												continue;
											}
											}
											goto IL_0218;
											IL_0274:
											num = 0;
											continue;
											IL_02C6:
											num = 4;
											continue;
											IL_0218:
											goto IL_02C6;
										}
										IL_02F8:
										goto IL_0191;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator2;
											IDisposable disposable = enumerator2 as IDisposable;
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
													goto IL_0345;
												case 1:
													disposable.Dispose();
													num = 2;
													continue;
												case 2:
													goto IL_0343;
												}
												break;
											}
										}
										IL_0343:
										IL_0345:;
									}
									goto IL_0346;
									IL_0191:
									num = 5;
									continue;
								case 10:
									goto IL_017E;
								}
								IL_011B:
								num = 7;
								continue;
								goto IL_011B;
								IL_017E:
								flag = flag || flag2;
								num = 1;
								continue;
								IL_0346:
								num = 6;
							}
							IL_0352:
							goto IL_0054;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable2 = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_039D;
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
										goto IL_039F;
									}
									break;
								}
							}
							IL_039D:
							IL_039F:;
						}
						goto IL_03A0;
						IL_0054:
						num = 3;
						continue;
					case 1:
						goto IL_03A0;
					case 2:
						return flag;
					case 3:
						if (!spr᮱.ᜟ())
						{
							num = 1;
							continue;
						}
						return flag;
					}
					break;
					IL_03A0:
					A_0.ᜀ(spr᮱);
					num = 2;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060038BF RID: 14527 RVA: 0x002E05A8 File Offset: 0x002DF5A8
	private static bool ᜀ(sprឫ A_0, sprᠡ A_1)
	{
		int num = 3;
		bool flag;
		for (;;)
		{
			flag = false;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					A_1.ᜆ();
					flag = true;
					num2 = 6;
					continue;
				case 1:
				{
					sprឫ sprឫ = (sprឫ)A_1.ᜇ();
					flag = spr\u2236.ᜀ(A_0, sprឫ);
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				case 2:
					if (A_1.ᜇ() is sprᾖ)
					{
						num2 = 4;
						continue;
					}
					goto IL_00DC;
				case 3:
					if (A_1.ᜇ() is sprឫ)
					{
						num2 = 1;
						continue;
					}
					num2 = 9;
					continue;
				case 4:
					goto IL_0118;
				case 5:
					goto IL_00DA;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0113;
					default:
						goto IL_0083;
					}
					break;
				case 7:
					if (spr\u2236.ᜀ(A_0, A_1.ᜇ()))
					{
						num2 = 0;
						continue;
					}
					return flag;
				case 8:
					goto IL_0113;
				case 9:
					if (!(A_1.ᜇ() is spr\u24C1))
					{
						num2 = 8;
						continue;
					}
					goto IL_0118;
				}
				break;
				IL_0113:
				num2 = 2;
				continue;
				IL_0118:
				num2 = 7;
			}
		}
		IL_0083:
		if (false)
		{
		}
		IL_00DA:
		return flag;
		IL_00DC:
		throw new InvalidOperationException(PdfNamedAction.b("ꆀ횂\ueb84\uec86\ue788\ue48a戴\ue18e놐쎒\uf494\uf096ﲘ\ude9a\uf19c爵철욢쮤펦覨춪슬\udaae\udfb0ힲ閴\udeb6ힸ鮺\ufbbc횾뗀迂\uaac4\ua8c6뫈껊鷌껎뛐뛒郔믖볘뛚룜뇞闠郢뇤裦軨軪駬蟮铰臲헴髶鳸迺闼郾攀ⴂ", num));
	}

	// Token: 0x060038C0 RID: 14528 RVA: 0x002E0704 File Offset: 0x002DF704
	private static bool ᜀ(sprឫ A_0, sprឫ A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				double num = (double)(A_0.ᜆ().Height * A_0.ᜆ().Width);
				double num2 = (double)(A_1.ᜆ().Height * A_1.ᜆ().Width);
				int num3 = 0;
				for (;;)
				{
					sprឫ sprឫ;
					sprឫ sprឫ2;
					IEnumerator enumerator;
					switch (num3)
					{
					case 0:
						if (num2 > num)
						{
							if (true)
							{
							}
							num3 = 2;
							continue;
						}
						goto IL_01B1;
					case 1:
						goto IL_0207;
					case 2:
						sprឫ = A_1;
						sprឫ2 = A_0;
						num3 = 1;
						continue;
					case 3:
						return flag;
					case 4:
						sprឫ2.ᜢ();
						num3 = 3;
						continue;
					case 5:
						try
						{
							num3 = 1;
							for (;;)
							{
								switch (num3)
								{
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num3 = 3;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num3 = 4;
									continue;
								}
								case 3:
									num3 = 6;
									continue;
								case 4:
								{
									sprᠡ sprᠡ;
									if (spr\u2236.ᜀ(sprឫ, sprᠡ.ᜇ()))
									{
										num3 = 5;
										continue;
									}
									break;
								}
								case 5:
								{
									sprᠡ sprᠡ;
									sprᠡ.ᜆ();
									flag = true;
									num3 = 0;
									continue;
								}
								case 6:
									goto IL_0147;
								}
								IL_011B:
								num3 = 2;
								continue;
								goto IL_011B;
							}
							IL_0147:
							goto IL_01EA;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_01AE;
								default:
									if (false)
									{
									}
									num3 = 0;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											if (disposable != null)
											{
												num3 = 1;
												continue;
											}
											goto IL_01B0;
										case 1:
											disposable.Dispose();
											num3 = 2;
											continue;
										case 2:
											goto IL_01AE;
										}
										break;
									}
									break;
								}
							}
							IL_01AE:
							IL_01B0:;
						}
						goto IL_01B1;
						IL_01EA:
						num3 = 6;
						continue;
					case 6:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						return flag;
					case 7:
						goto IL_0207;
					}
					break;
					IL_01B1:
					sprឫ = A_0;
					sprឫ2 = A_1;
					num3 = 7;
					continue;
					IL_0207:
					enumerator = sprឫ2.GetEnumerator();
					num3 = 5;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060038C1 RID: 14529 RVA: 0x002E094C File Offset: 0x002DF94C
	private static bool ᜀ(sprឫ A_0, sprἂ A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag = false;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0110;
					case 1:
					{
						PointF pointF;
						sprἂ sprἂ;
						if (spr\u2499.ᜀ(pointF.Y, sprἂ.ᜂ().Y))
						{
							num = 7;
							continue;
						}
						break;
					}
					case 2:
						goto IL_0104;
					case 4:
						if (spr\u2499.ᜎ(A_0, A_1))
						{
							num = 6;
							continue;
						}
						break;
					case 5:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						sprἂ sprἂ = sprᠡ.ᜇ();
						PointF pointF = A_1.ᜂ();
						num = 1;
						continue;
					}
					case 6:
						A_0.ᜀ(A_1);
						flag = true;
						num = 8;
						continue;
					case 7:
						num = 4;
						continue;
					case 8:
						goto IL_0104;
					}
					IL_00A7:
					num = 5;
					continue;
					goto IL_00A7;
					IL_0104:
					num = 0;
				}
				IL_0110:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0173;
					default:
					{
						if (false)
						{
						}
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0173;
							case 1:
								if (disposable != null)
								{
									num = 2;
									continue;
								}
								goto IL_0175;
							case 2:
								disposable.Dispose();
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
					}
				}
				IL_0173:
				IL_0175:;
			}
			if (true)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x060038C2 RID: 14530 RVA: 0x002E0AE8 File Offset: 0x002DFAE8
	private static void ᜀ(spr\u1DBB A_0, sprᠡ A_1, spr᮱ A_2, float A_3)
	{
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				spr\u24C1 spr_u24C = A_1.ᜇ() as spr\u24C1;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (spr_u24C.ᜌ() == 0)
						{
							num = 4;
							continue;
						}
						spr\u1DBB spr_u1DBB = A_2.ᜄ(A_1, A_3, spr\u2236.ᜁ);
						IEnumerator enumerator = spr_u1DBB.ᜎ();
						num = 2;
						continue;
					}
					case 1:
						if (spr_u24C == null)
						{
							num = 3;
							continue;
						}
						num = 0;
						continue;
					case 2:
						goto IL_0321;
					case 3:
						return;
					case 4:
						goto IL_02FD;
					}
					break;
				}
			}
			return;
			IL_02FD:
			return;
			IL_0321:
			try
			{
				int num = 2;
				for (;;)
				{
					bool flag;
					switch (num)
					{
					case 1:
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0227;
								case 2:
									flag = false;
									num = 0;
									continue;
								case 3:
									goto IL_0227;
								case 4:
									goto IL_0233;
								case 5:
								{
									sprᠡ sprᠡ;
									sprᠡ sprᠡ2;
									if (sprᠡ.ᜇ() == sprᠡ2.ᜇ())
									{
										num = 2;
										continue;
									}
									break;
								}
								case 6:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
									num = 5;
									continue;
								}
								}
								IL_020A:
								num = 6;
								continue;
								goto IL_020A;
								IL_0227:
								num = 4;
							}
							IL_0233:
							goto IL_010C;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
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
										goto IL_0280;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_027E;
									}
									break;
								}
							}
							IL_027E:
							IL_0280:;
						}
						goto IL_0281;
						IL_010C:
						num = 11;
						continue;
					case 3:
					{
						IEnumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = 6;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0118;
						default:
						{
							if (false)
							{
							}
							sprᠡ sprᠡ2 = (sprᠡ)enumerator.Current;
							spr\u24C1 spr_u24C2 = sprᠡ2.ᜇ() as spr\u24C1;
							num = 5;
							continue;
						}
						}
						break;
					}
					case 4:
					{
						sprᠡ sprᠡ2;
						A_0.ᜄ(sprᠡ2);
						spr\u2236.ᜀ(A_0, sprᠡ2, A_2, A_3);
						num = 0;
						continue;
					}
					case 5:
					{
						spr\u24C1 spr_u24C2;
						if (spr_u24C2 != null)
						{
							num = 10;
							continue;
						}
						break;
					}
					case 6:
						goto IL_0281;
					case 7:
					{
						spr\u24C1 spr_u24C;
						spr\u24C1 spr_u24C2;
						if (sprᦾ.ᜀ(spr_u24C, spr_u24C2, A_2))
						{
							num = 8;
							continue;
						}
						break;
					}
					case 8:
					{
						flag = true;
						IEnumerator enumerator2 = A_0.ᜎ();
						num = 1;
						continue;
					}
					case 9:
						goto IL_028D;
					case 10:
						num = 7;
						continue;
					case 11:
						goto IL_0118;
					}
					IL_00AD:
					num = 3;
					continue;
					goto IL_00AD;
					IL_0281:
					num = 9;
					continue;
					IL_0118:
					if (!flag)
					{
						goto IL_00AD;
					}
					num = 4;
				}
				IL_028D:
				return;
			}
			finally
			{
				for (;;)
				{
					IEnumerator enumerator;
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
							goto IL_02DA;
						case 1:
							disposable2.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_02D8;
						}
						break;
					}
				}
				IL_02D8:
				IL_02DA:;
			}
			return;
		}
	}

	// Token: 0x060038C3 RID: 14531 RVA: 0x002E0E50 File Offset: 0x002DFE50
	private static bool ᜁ(spr\u1DBB A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				ArrayList arrayList = spr\u2236.ᜀ(A_0);
				IEnumerator enumerator = A_0.ᜎ();
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					bool flag2;
					spr\u1DBB spr_u1DBB;
					float num3;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_00C3;
					case 1:
						return flag;
					case 2:
						if (!flag2)
						{
							num2 = 9;
							continue;
						}
						goto IL_00C3;
					case 3:
					{
						if (num >= arrayList.Count)
						{
							goto IL_01E5;
						}
						spr_u1DBB = new spr\u1DBB();
						enumerator.MoveNext();
						spr_u1DBB.ᜄ((sprᠡ)enumerator.Current);
						num3 = (float)arrayList[num];
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num4 = 1;
						num2 = 0;
						continue;
					}
					case 4:
						goto IL_01C3;
					case 5:
						goto IL_017E;
					case 6:
						goto IL_01C3;
					case 7:
						goto IL_011A;
					case 8:
					{
						sprᠡ sprᠡ;
						sprឫ sprឫ;
						sprᠡ.ᜀ(sprឫ);
						flag = true;
						num2 = 7;
						continue;
					}
					case 9:
						num2 = 11;
						continue;
					case 10:
						goto IL_017E;
					case 11:
						if (spr\u2236.ᜀ(num4, num, num3, arrayList))
						{
							num2 = 13;
							continue;
						}
						goto IL_011A;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E5;
						default:
						{
							if (false)
							{
							}
							IEnumerator enumerator2;
							if (!enumerator2.MoveNext())
							{
								num2 = 8;
								continue;
							}
							sprឫ sprឫ;
							sprឫ.ᜀ(((sprᠡ)enumerator2.Current).ᜇ());
							((sprᠡ)enumerator2.Current).ᜆ();
							num2 = 5;
							continue;
						}
						}
						break;
					case 13:
					{
						sprឫ sprឫ = new sprឫ();
						IEnumerator enumerator2 = spr_u1DBB.ᜎ();
						num2 = 10;
						continue;
					}
					}
					break;
					IL_00C3:
					flag2 = spr\u2236.ᜀ(num, num3, arrayList);
					num4++;
					enumerator.MoveNext();
					spr_u1DBB.ᜄ((sprᠡ)enumerator.Current);
					num++;
					if (true)
					{
					}
					num2 = 2;
					continue;
					IL_011A:
					num++;
					num2 = 4;
					continue;
					IL_017E:
					num2 = 12;
					continue;
					IL_01C3:
					num2 = 3;
					continue;
					IL_01E5:
					num2 = 1;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060038C4 RID: 14532 RVA: 0x002E109C File Offset: 0x002E009C
	private static ArrayList ᜀ(spr\u1DBB A_0)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				sprᠡ sprᠡ = null;
				sprᠡ sprᠡ2 = null;
				spr\u25AA spr_u25AA = A_0.ᜏ();
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_005E;
					case 1:
						goto IL_00E1;
					case 2:
						if (!spr_u25AA.ᜁ())
						{
							num = 5;
							continue;
						}
						num = 8;
						continue;
					case 3:
						spr_u25AA.ᜂ();
						sprᠡ = spr_u25AA.ᜃ();
						spr_u25AA.ᜁ();
						num = 0;
						continue;
					case 4:
						goto IL_005E;
					case 5:
						return arrayList;
					case 6:
						for (;;)
						{
							if (true)
							{
							}
							if (spr_u25AA.ᜂ())
							{
								goto IL_0129;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0090;
							}
						}
						IL_0090:
						if (false)
						{
						}
						num = 1;
						continue;
						IL_0129:
						sprᠡ2 = spr_u25AA.ᜃ();
						arrayList.Add(sprᠡ2.ᜇ().ᜂ().Y - sprᠡ.ᜇ().ᜂ().Y);
						num = 4;
						continue;
					case 7:
						goto IL_005E;
					case 8:
						if (sprᠡ.ᜁ(sprᠡ, null))
						{
							num = 3;
							continue;
						}
						sprᠡ = sprᠡ2;
						num = 7;
						continue;
					case 9:
						goto IL_00E1;
					}
					break;
					IL_005E:
					num = 6;
					continue;
					IL_00E1:
					num = 2;
				}
			}
			return arrayList;
		}
		}
	}

	// Token: 0x060038C5 RID: 14533 RVA: 0x002E1220 File Offset: 0x002E0220
	private static bool ᜀ(int A_0, int A_1, float A_2, ArrayList A_3)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					if (A_1 + 1 < A_3.Count)
					{
						num = 3;
						continue;
					}
					flag = true;
					num = 8;
					continue;
				case 2:
					flag = true;
					num = 7;
					continue;
				case 3:
				{
					float num2 = (float)A_3[A_1 + 1];
					num = 6;
					continue;
				}
				case 4:
					flag = true;
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A6;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 5:
					if (A_0 >= spr\u2236.ᜂ)
					{
						num = 2;
						continue;
					}
					num = 1;
					continue;
				case 6:
				{
					float num2;
					if (num2 > A_2)
					{
						goto IL_00A6;
					}
					return flag;
				}
				case 7:
					return flag;
				case 8:
					return flag;
				}
				break;
				IL_00A6:
				num = 4;
			}
		}
		return flag;
	}

	// Token: 0x060038C6 RID: 14534 RVA: 0x002E1324 File Offset: 0x002E0324
	private static bool ᜀ(int A_0, float A_1, ArrayList A_2)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					float num2 = (float)A_2[A_0 + 1];
					float num3 = Math.Abs(A_1 - num2) / A_1;
					num = 4;
					continue;
				}
				case 1:
					goto IL_0090;
				case 2:
					flag = true;
					if (true)
					{
					}
					num = 1;
					continue;
				case 3:
					if (A_0 + 1 < A_2.Count)
					{
						num = 0;
						continue;
					}
					goto IL_0090;
				case 4:
				{
					IL_007B:
					float num3;
					if (num3 < spr\u2236.ᜀ)
					{
						num = 2;
						continue;
					}
					goto IL_0090;
				}
				}
				break;
				IL_0090:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007B;
				default:
					goto IL_00A6;
				}
			}
		}
		IL_00A6:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x060038C8 RID: 14536 RVA: 0x002E13F4 File Offset: 0x002E03F4
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2236()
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
		spr\u2236.ᜀ = 0.34f;
		spr\u2236.ᜁ = 1f;
		spr\u2236.ᜂ = 3;
	}

	// Token: 0x04002A7A RID: 10874
	internal static readonly float ᜀ;

	// Token: 0x04002A7B RID: 10875
	internal static readonly float ᜁ;

	// Token: 0x04002A7C RID: 10876
	internal static readonly int ᜂ;
}
