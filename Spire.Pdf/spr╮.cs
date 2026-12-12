using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x02000518 RID: 1304
internal class spr\u256E
{
	// Token: 0x06002362 RID: 9058 RVA: 0x001B4F80 File Offset: 0x001B3F80
	internal static void ᜆ(spr\u23D0 A_0)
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
		spr\u1DBB spr_u1DBB = new spr\u1DBB();
		spr\u256E.ᜈ(A_0, spr_u1DBB);
	}

	// Token: 0x06002363 RID: 9059 RVA: 0x001B4FC8 File Offset: 0x001B3FC8
	internal static void ᜈ(spr\u23D0 A_0, spr\u1DBB A_1)
	{
		for (;;)
		{
			IEnumerator enumerator = A_0.GetEnumerator();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.ᜊ())
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					if (true)
					{
					}
					try
					{
						num = 7;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0164;
							case 2:
							{
								sprᠡ sprᠡ;
								spr\u256E.ᜆ((spr\u23D0)sprᠡ.ᜇ());
								num = 1;
								continue;
							}
							case 3:
							{
								sprᠡ sprᠡ;
								if (!A_1.ᜀ(sprᠡ))
								{
									num = 8;
									continue;
								}
								break;
							}
							case 4:
								num = 0;
								continue;
							case 5:
							{
								sprᠡ sprᠡ;
								if (sprᠡ.ᜇ() is spr\u23D0)
								{
									num = 2;
									continue;
								}
								break;
							}
							case 6:
								if (!enumerator.MoveNext())
								{
									num = 4;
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
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num = 3;
									continue;
								}
								}
								break;
							case 8:
								num = 9;
								continue;
							case 9:
							{
								sprᠡ sprᠡ;
								if (sprᠡ.ᜇ().ᜊ())
								{
									num = 10;
									continue;
								}
								break;
							}
							case 10:
								num = 5;
								continue;
							}
							IL_00EF:
							num = 6;
							continue;
							IL_008D:
							goto IL_00EF;
							goto IL_008D;
						}
						IL_0164:
						goto IL_0031;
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
									goto IL_01A9;
								case 1:
									disposable.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_01A7;
								}
								break;
							}
						}
						IL_01A7:
						IL_01A9:;
					}
					goto IL_01AA;
					IL_0031:
					num = 0;
					continue;
				case 2:
					return;
				case 3:
					goto IL_01AA;
				}
				break;
				IL_01AA:
				spr\u256E.ᜇ(A_0, A_1);
				num = 2;
			}
		}
	}

	// Token: 0x06002364 RID: 9060 RVA: 0x001B51BC File Offset: 0x001B41BC
	internal static void ᜅ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1DBB spr_u1DBB = new spr\u1DBB();
				IEnumerator enumerator = A_0.GetEnumerator();
				int num = 7;
				for (;;)
				{
					bool flag;
					switch (num)
					{
					case 0:
						if (A_0.ᜊ())
						{
							num = 6;
							continue;
						}
						return;
					case 1:
						goto IL_0227;
					case 2:
						if (flag)
						{
							num = 4;
							continue;
						}
						goto IL_0227;
					case 3:
						if (!flag)
						{
							num = 8;
							continue;
						}
						goto IL_0072;
					case 4:
						A_0.ᜢ();
						num = 1;
						continue;
					case 5:
						return;
					case 6:
						goto IL_0072;
					case 7:
						try
						{
							num = 8;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									sprᠡ sprᠡ;
									if (!spr_u1DBB.ᜀ(sprᠡ))
									{
										num = 9;
										continue;
									}
									break;
								}
								case 1:
									num = 2;
									continue;
								case 2:
									goto IL_01DD;
								case 3:
								{
									sprᠡ sprᠡ;
									if (sprᠡ.ᜇ() is spr\u23D0)
									{
										num = 6;
										continue;
									}
									break;
								}
								case 5:
								{
									if (!enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num = 0;
									continue;
								}
								case 6:
								{
									sprᠡ sprᠡ;
									spr\u256E.ᜅ((spr\u23D0)sprᠡ.ᜇ());
									num = 4;
									continue;
								}
								case 7:
								{
									sprᠡ sprᠡ;
									if (sprᠡ.ᜇ().ᜊ())
									{
										num = 10;
										continue;
									}
									break;
								}
								case 9:
									num = 7;
									continue;
								case 10:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										num = 3;
										continue;
									}
									break;
								}
								IL_0167:
								num = 5;
								continue;
								IL_00F9:
								goto IL_0167;
								goto IL_00F9;
							}
							IL_01DD:
							goto IL_0252;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_0224;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_0226;
									}
									break;
								}
							}
							IL_0224:
							IL_0226:;
						}
						goto IL_0227;
						IL_0252:
						num = 0;
						continue;
					case 8:
						if (true)
						{
						}
						spr\u256E.ᜅ(A_0, spr_u1DBB);
						spr\u256E.ᜄ(A_0, spr_u1DBB);
						num = 5;
						continue;
					}
					break;
					IL_0072:
					flag = false;
					flag |= spr\u256E.ᜀ(A_0, spr_u1DBB, true);
					num = 2;
					continue;
					IL_0227:
					num = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06002365 RID: 9061 RVA: 0x001B545C File Offset: 0x001B445C
	internal static sprἂ ᜀ(sprἂ A_0, ref bool A_1)
	{
		sprἂ sprἂ;
		for (;;)
		{
			IL_002C:
			sprἂ = null;
			for (;;)
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00B2;
					case 1:
						return sprἂ;
					case 2:
						goto IL_0038;
					case 3:
						if (A_0.ᜦ() is spr\u23D0)
						{
							num = 8;
							continue;
						}
						sprἂ = spr\u256E.ᜀ(A_0.ᜦ(), ref A_1);
						num = 6;
						continue;
					case 4:
						num = 7;
						continue;
					case 5:
						if (A_0.ᜦ() != null)
						{
							num = 4;
							continue;
						}
						return sprἂ;
					case 6:
						goto IL_0038;
					case 7:
						if (A_1)
						{
							num = 0;
							continue;
						}
						num = 3;
						continue;
					case 8:
						A_1 = true;
						sprἂ = A_0.ᜦ();
						num = 1;
						continue;
					}
					goto IL_002C;
					IL_0038:
					num = 5;
				}
				IL_00B2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00C8;
				}
			}
		}
		IL_00C8:
		if (false)
		{
		}
		if (true)
		{
		}
		return sprἂ;
	}

	// Token: 0x06002366 RID: 9062 RVA: 0x001B555C File Offset: 0x001B455C
	internal static sprឫ ᜄ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
		{
			sprឫ sprឫ = new sprឫ();
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
					{
						sprᠡ sprᠡ;
						if (!(sprᠡ.ᜇ() is spr\u23D0))
						{
							sprឫ.ᜀ(sprᠡ.ᜇ());
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num = 4;
								continue;
							}
						}
						num = 3;
						continue;
					}
					case 2:
						goto IL_0113;
					case 3:
					{
						sprᠡ sprᠡ;
						spr\u23D0 spr_u23D = (spr\u23D0)sprᠡ.ᜇ();
						sprឫ sprឫ2 = spr\u256E.ᜄ(spr_u23D);
						sprឫ.ᜀ(sprឫ2);
						num = 5;
						continue;
					}
					case 6:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 1;
						continue;
					}
					}
					IL_008A:
					num = 6;
					continue;
					goto IL_008A;
				}
				IL_0113:;
			}
			finally
			{
				for (;;)
				{
					if (true)
					{
					}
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
							goto IL_0165;
						case 2:
							goto IL_0163;
						}
						break;
					}
				}
				IL_0163:
				IL_0165:;
			}
			return sprឫ;
		}
		}
	}

	// Token: 0x06002367 RID: 9063 RVA: 0x001B56E0 File Offset: 0x001B46E0
	private static void ᜇ(spr\u23D0 A_0, spr\u1DBB A_1)
	{
		for (;;)
		{
			for (;;)
			{
				IL_001C:
				bool flag;
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0094:
					if (!flag)
					{
						goto IL_00A4;
					}
					num = 1;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					flag = false;
					flag |= spr\u256E.ᜀ(A_0, A_1);
					flag |= spr\u256E.ᜀ(A_0, A_1, false);
					flag |= spr\u256E.ᜁ(A_0, A_1);
					flag |= spr\u256E.ᜆ(A_0, A_1);
					flag |= spr\u256E.ᜃ(A_0, A_1);
					flag |= spr\u256E.ᜂ(A_0, A_1);
					num = 3;
					break;
				}
				for (;;)
				{
					IL_0002:
					switch (num)
					{
					case 0:
						goto IL_00C0;
					case 1:
						A_0.ᜢ();
						num = 4;
						continue;
					case 2:
						if (!flag)
						{
							num = 0;
							continue;
						}
						break;
					case 3:
						goto IL_0094;
					case 4:
						goto IL_00D4;
					}
					goto IL_001C;
				}
				IL_00D4:
				IL_00A4:
				num = 2;
				goto IL_0002;
			}
		}
		IL_00C0:
		spr\u256E.ᜅ(A_0, A_1);
		spr\u256E.ᜄ(A_0, A_1);
	}

	// Token: 0x06002368 RID: 9064 RVA: 0x001B57D4 File Offset: 0x001B47D4
	private static bool ᜀ(spr\u23D0 A_0, spr\u1DBB A_1, bool A_2)
	{
		switch (0)
		{
		default:
		{
			bool flag = false;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 18;
				for (;;)
				{
					sprᠡ sprᠡ;
					spr\u1924 spr_u;
					spr\u1DBB spr_u1DBB2;
					switch (num)
					{
					case 0:
						goto IL_0421;
					case 1:
						if (A_2)
						{
							num = 3;
							continue;
						}
						goto IL_01F7;
					case 2:
						if (!(sprᠡ.ᜇ() is spr\u23D0))
						{
							num = 4;
							continue;
						}
						break;
					case 3:
						num = 24;
						continue;
					case 4:
						num = 15;
						continue;
					case 5:
						if (spr_u != null)
						{
							num = 11;
							continue;
						}
						break;
					case 6:
					{
						spr\u1DBB spr_u1DBB;
						if (spr_u1DBB.ᜐ() <= 2)
						{
							num = 14;
							continue;
						}
						break;
					}
					case 8:
						spr_u = sprᠡ.ᜇ() as spr\u1924;
						num = 5;
						continue;
					case 9:
						num = 0;
						continue;
					case 10:
						if (!(spr_u1DBB2.ᜁ(0).ᜇ() is spr\u23D0))
						{
							num = 13;
							continue;
						}
						break;
					case 11:
						spr_u1DBB2 = A_0.ᜅ(sprᠡ, spr\u256E.ᜀ, 0f);
						num = 21;
						continue;
					case 12:
						num = 16;
						continue;
					case 13:
						num = 22;
						continue;
					case 14:
					{
						spr\u1DBB spr_u1DBB;
						float num2 = Math.Max(spr_u1DBB.ᜁ(0).ᜇ().ᜆ()
							.Height, spr_u1DBB.ᜁ(1).ᜇ().ᜆ()
							.Height);
						float num3 = Math.Min(spr_u1DBB.ᜁ(0).ᜇ().ᜆ()
							.Height, spr_u1DBB.ᜁ(1).ᜇ().ᜆ()
							.Height);
						num = 1;
						continue;
					}
					case 15:
						goto IL_02D9;
					case 16:
						if (spr_u1DBB2.ᜁ(0).ᜇ().ᜊ())
						{
							num = 20;
							continue;
						}
						break;
					case 17:
						goto IL_015A;
					case 19:
						spr_u = spr\u256E.ᜀ(spr_u, sprᠡ, A_0);
						num = 17;
						continue;
					case 20:
					{
						spr\u1DBB spr_u1DBB = A_0.ᜂ(RectangleF.Union(spr_u.ᜆ(), spr_u1DBB2.ᜁ(0).ᜇ().ᜆ()));
						num = 6;
						continue;
					}
					case 21:
						if (spr_u1DBB2.ᜐ() == 1)
						{
							num = 26;
							continue;
						}
						break;
					case 22:
						if (!(spr_u1DBB2.ᜁ(0).ᜇ() is spr\u24C1))
						{
							num = 12;
							continue;
						}
						break;
					case 23:
						if (!A_1.ᜀ(sprᠡ))
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02D9;
							default:
								if (false)
								{
								}
								num = 27;
								continue;
							}
						}
						break;
					case 24:
					{
						float num2;
						float num3;
						if ((double)(num2 / num3) < 2.5)
						{
							num = 25;
							continue;
						}
						break;
					}
					case 25:
						goto IL_01F7;
					case 26:
						num = 10;
						continue;
					case 27:
						num = 2;
						continue;
					case 28:
						if (spr_u is spr\u24C1)
						{
							num = 19;
							continue;
						}
						goto IL_015A;
					case 29:
						if (!enumerator.MoveNext())
						{
							num = 9;
							continue;
						}
						sprᠡ = (sprᠡ)enumerator.Current;
						num = 23;
						continue;
					}
					goto IL_00B1;
					IL_015A:
					flag = true;
					spr_u.ᜀ(spr_u1DBB2.ᜁ(0).ᜇ());
					spr_u1DBB2.ᜁ(0).ᜆ();
					num = 7;
					continue;
					IL_01F7:
					num = 28;
					continue;
					IL_021F:
					num = 29;
					continue;
					IL_02D9:
					if (sprᠡ.ᜇ().ᜊ())
					{
						num = 8;
						continue;
					}
					IL_00B1:
					goto IL_021F;
				}
				IL_0421:;
			}
			finally
			{
				for (;;)
				{
					if (true)
					{
					}
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0471;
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
							goto IL_0473;
						}
						break;
					}
				}
				IL_0471:
				IL_0473:;
			}
			return flag;
		}
		}
	}

	// Token: 0x06002369 RID: 9065 RVA: 0x001B5C74 File Offset: 0x001B4C74
	private static spr\u1924 ᜀ(spr\u1924 A_0, sprᠡ A_1, spr\u23D0 A_2)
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
		sprἂ sprἂ = A_0;
		sprឫ sprឫ = new sprឫ();
		sprឫ.ᜅ(A_2);
		sprឫ.ᜀ(sprἂ);
		A_1.ᜀ(sprឫ);
		A_0 = (spr\u1924)A_1.ᜇ();
		return A_0;
	}

	// Token: 0x0600236A RID: 9066 RVA: 0x001B5CDC File Offset: 0x001B4CDC
	private static bool ᜆ(spr\u23D0 A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag;
			for (;;)
			{
				IL_003D:
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_03E7:
					try
					{
						num = 10;
						for (;;)
						{
							IEnumerator enumerator;
							spr\u1DBB spr_u1DBB;
							switch (num)
							{
							case 0:
								num = 5;
								continue;
							case 1:
								goto IL_032F;
							case 2:
								num = 8;
								continue;
							case 3:
								goto IL_032F;
							case 4:
							{
								sprᠡ sprᠡ;
								if (sprᠡ.ᜇ().ᜊ())
								{
									num = 0;
									continue;
								}
								break;
							}
							case 5:
							{
								sprᠡ sprᠡ;
								if (!A_1.ᜀ(sprᠡ))
								{
									num = 2;
									continue;
								}
								break;
							}
							case 6:
								try
								{
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 1:
											goto IL_02D5;
										case 2:
										{
											if (!enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											sprᠡ sprᠡ2 = (sprᠡ)enumerator.Current;
											num = 5;
											continue;
										}
										case 3:
											num = 6;
											continue;
										case 4:
											goto IL_02D5;
										case 5:
										{
											sprᠡ sprᠡ2;
											if (sprᠡ2.ᜇ().ᜊ())
											{
												num = 3;
												continue;
											}
											break;
										}
										case 6:
										{
											sprᠡ sprᠡ;
											sprᠡ sprᠡ2;
											if (spr\u256E.ᜀ(sprᠡ2, sprᠡ, A_0.ᜃ()))
											{
												num = 8;
												continue;
											}
											break;
										}
										case 7:
											goto IL_02E1;
										case 8:
											flag = true;
											num = 4;
											continue;
										}
										IL_02B2:
										num = 2;
										continue;
										goto IL_02B2;
										IL_02D5:
										num = 7;
									}
									IL_02E1:
									break;
								}
								finally
								{
									for (;;)
									{
										IDisposable disposable = enumerator as IDisposable;
										num = 1;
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
												goto IL_032E;
											case 2:
												goto IL_032C;
											}
											break;
										}
									}
									IL_032C:
									IL_032E:;
								}
								goto IL_032F;
							case 7:
							{
								IEnumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									num = 12;
									continue;
								}
								sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
								num = 4;
								continue;
							}
							case 8:
							{
								if (A_0.ᜃ())
								{
									num = 11;
									continue;
								}
								sprᠡ sprᠡ;
								spr_u1DBB = A_0.ᜀ(sprᠡ, 0f, A_0.ᜆ().Height);
								spr_u1DBB.ᜀ(A_0.ᜅ(sprᠡ, 0f, A_0.ᜆ().Height));
								num = 1;
								continue;
							}
							case 9:
								goto IL_035D;
							case 11:
							{
								sprᠡ sprᠡ;
								spr_u1DBB = A_0.ᜃ(sprᠡ, A_0.ᜆ().Width, 0f);
								spr_u1DBB.ᜀ(A_0.ᜆ(sprᠡ, A_0.ᜆ().Width, 0f));
								num = 3;
								continue;
							}
							case 12:
								num = 9;
								continue;
							}
							IL_00CF:
							num = 7;
							continue;
							goto IL_00CF;
							IL_032F:
							spr_u1DBB.ᜁ(A_1);
							enumerator = spr_u1DBB.ᜎ();
							num = 6;
						}
						IL_035D:
						return flag;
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
									disposable2.Dispose();
									num = 1;
									continue;
								case 1:
									goto IL_03A8;
								case 2:
									if (disposable2 != null)
									{
										num = 0;
										continue;
									}
									goto IL_03AA;
								}
								break;
							}
						}
						IL_03A8:
						IL_03AA:;
					}
					goto IL_03AB;
				default:
					if (false)
					{
					}
					A_0.ᜢ();
					flag = false;
					num = 1;
					break;
				}
				for (;;)
				{
					IL_0022:
					PageElementSortDimensionEnum pageElementSortDimensionEnum;
					switch (num)
					{
					case 0:
						pageElementSortDimensionEnum = PageElementSortDimensionEnum.Left;
						goto IL_03C9;
					case 1:
						if (!A_0.ᜃ())
						{
							num = 3;
							continue;
						}
						goto IL_03AB;
					case 2:
						goto IL_03E7;
					case 3:
						num = 4;
						continue;
					case 4:
						pageElementSortDimensionEnum = PageElementSortDimensionEnum.Top;
						goto IL_03C9;
					}
					goto IL_003D;
					IL_03C9:
					PageElementSortDimensionEnum pageElementSortDimensionEnum2 = pageElementSortDimensionEnum;
					spr\u1DBB spr_u1DBB2 = A_0.ᜀ(pageElementSortDimensionEnum2, false);
					IEnumerator enumerator2 = spr_u1DBB2.ᜎ();
					num = 2;
				}
				IL_03AB:
				num = 0;
				goto IL_0022;
			}
			return flag;
		}
		}
	}

	// Token: 0x0600236B RID: 9067 RVA: 0x001B610C File Offset: 0x001B510C
	private static bool ᜀ(sprᠡ A_0, sprᠡ A_1, bool A_2)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 4;
			for (;;)
			{
				bool flag2;
				bool flag3;
				switch (num)
				{
				case 0:
					flag2 = spr\u2499.ᜌ(A_1.ᜇ(), A_0.ᜇ());
					goto IL_0101;
				case 1:
					((spr\u23D0)A_1.ᜇ()).ᜀ(A_0.ᜇ());
					A_0.ᜆ();
					flag = true;
					if (true)
					{
					}
					num = 7;
					continue;
				case 2:
					num = 0;
					continue;
				case 3:
					if (flag3)
					{
						num = 1;
						continue;
					}
					return flag;
				case 4:
					if (A_1.ᜇ() is spr\u23D0)
					{
						num = 8;
						continue;
					}
					return flag;
				case 5:
					if (!A_2)
					{
						goto IL_00B0;
					}
					num = 6;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B0;
					default:
						if (false)
						{
						}
						flag2 = spr\u2499.ᜎ(A_1.ᜇ(), A_0.ᜇ());
						goto IL_0101;
					}
					break;
				case 7:
					return flag;
				case 8:
					num = 5;
					continue;
				}
				break;
				IL_00B0:
				num = 2;
				continue;
				IL_0101:
				flag3 = flag2;
				num = 3;
			}
		}
		return flag;
	}

	// Token: 0x0600236C RID: 9068 RVA: 0x001B623C File Offset: 0x001B523C
	private static void ᜅ(spr\u23D0 A_0, spr\u1DBB A_1)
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
			switch (0)
			{
			default:
			{
				spr\u1DBB spr_u1DBB = A_0.ᜀ(PageElementSortDimensionEnum.Top, false);
				IEnumerator enumerator = spr_u1DBB.ᜎ();
				try
				{
					int num = 8;
					for (;;)
					{
						sprᠡ sprᠡ;
						IEnumerator enumerator2;
						switch (num)
						{
						case 0:
							try
							{
								num = 3;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0255;
									case 1:
										num = 12;
										continue;
									case 2:
										num = 9;
										continue;
									case 4:
									{
										spr\u23D0 spr_u23D;
										if (spr_u23D.ᜃ())
										{
											num = 11;
											continue;
										}
										break;
									}
									case 6:
									{
										spr\u23D0 spr_u23D = (spr\u23D0)sprᠡ.ᜇ();
										num = 4;
										continue;
									}
									case 7:
									{
										sprᠡ sprᠡ2;
										if (sprᠡ2.ᜇ().ᜊ())
										{
											num = 1;
											continue;
										}
										break;
									}
									case 8:
									{
										if (!enumerator2.MoveNext())
										{
											num = 10;
											continue;
										}
										sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
										num = 7;
										continue;
									}
									case 9:
									{
										sprᠡ sprᠡ2;
										if (sprᠡ2.ᜇ() is sprឫ)
										{
											num = 6;
											continue;
										}
										break;
									}
									case 10:
										num = 0;
										continue;
									case 11:
									{
										spr\u23D0 spr_u23D;
										sprᠡ sprᠡ2;
										spr_u23D.ᜀ(sprᠡ2.ᜇ());
										sprᠡ2.ᜆ();
										num = 5;
										continue;
									}
									case 12:
										if (sprᠡ.ᜇ() is spr\u23D0)
										{
											num = 2;
											continue;
										}
										break;
									}
									IL_0170:
									num = 8;
									continue;
									goto IL_0170;
								}
								IL_0255:
								break;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator2 as IDisposable;
									num = 1;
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
											goto IL_02A2;
										case 2:
											goto IL_02A0;
										}
										break;
									}
								}
								IL_02A0:
								IL_02A2:;
							}
							goto IL_02A3;
						case 1:
							num = 3;
							continue;
						case 2:
							num = 5;
							continue;
						case 3:
							goto IL_02EB;
						case 4:
							goto IL_02A3;
						case 5:
							if (sprᠡ.ᜇ().ᜊ())
							{
								num = 4;
								continue;
							}
							break;
						case 6:
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							sprᠡ = (sprᠡ)enumerator.Current;
							num = 7;
							continue;
						case 7:
							if (!A_1.ᜀ(sprᠡ))
							{
								num = 2;
								continue;
							}
							break;
						}
						IL_00B1:
						num = 6;
						continue;
						goto IL_00B1;
						IL_02A3:
						spr\u1DBB spr_u1DBB2 = A_0.ᜃ(sprᠡ, 0f, A_0.ᜆ().Width);
						spr_u1DBB2.ᜁ(A_1);
						enumerator2 = spr_u1DBB2.ᜎ();
						num = 0;
					}
					IL_02EB:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable2.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable2 != null)
								{
									num = 0;
									continue;
								}
								goto IL_0335;
							case 2:
								goto IL_0333;
							}
							break;
						}
					}
					IL_0333:
					IL_0335:;
				}
				break;
			}
			}
			break;
		}
	}

	// Token: 0x0600236D RID: 9069 RVA: 0x001B65B4 File Offset: 0x001B55B4
	private static void ᜄ(spr\u23D0 A_0, spr\u1DBB A_1)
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
			switch (0)
			{
			default:
			{
				spr\u1DBB spr_u1DBB = A_0.ᜀ(PageElementSortDimensionEnum.Left, false);
				IEnumerator enumerator = spr_u1DBB.ᜎ();
				try
				{
					int num = 4;
					for (;;)
					{
						sprᠡ sprᠡ;
						IEnumerator enumerator2;
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 1:
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							sprᠡ = (sprᠡ)enumerator.Current;
							num = 6;
							continue;
						case 2:
							goto IL_03CB;
						case 3:
							goto IL_0413;
						case 5:
							num = 7;
							continue;
						case 6:
							if (!A_1.ᜀ(sprᠡ))
							{
								num = 5;
								continue;
							}
							break;
						case 7:
							if (sprᠡ.ᜇ().ᜊ())
							{
								num = 2;
								continue;
							}
							break;
						case 8:
							try
							{
								num = 14;
								for (;;)
								{
									switch (num)
									{
									case 0:
										num = 10;
										continue;
									case 1:
									{
										if (!enumerator2.MoveNext())
										{
											num = 3;
											continue;
										}
										sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
										num = 8;
										continue;
									}
									case 2:
									{
										try
										{
											num = 3;
											for (;;)
											{
												switch (num)
												{
												case 0:
													num = 4;
													continue;
												case 1:
												{
													IEnumerator enumerator3;
													if (!enumerator3.MoveNext())
													{
														num = 0;
														continue;
													}
													sprᠡ sprᠡ3 = (sprᠡ)enumerator3.Current;
													spr\u23D0 spr_u23D;
													spr_u23D.ᜀ(sprᠡ3.ᜇ());
													sprᠡ3.ᜆ();
													num = 2;
													continue;
												}
												case 4:
													goto IL_0323;
												}
												IL_02FD:
												num = 1;
												continue;
												goto IL_02FD;
											}
											IL_0323:
											goto IL_0185;
										}
										finally
										{
											for (;;)
											{
												IEnumerator enumerator3;
												IDisposable disposable = enumerator3 as IDisposable;
												num = 1;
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
														goto IL_0370;
													case 2:
														goto IL_036E;
													}
													break;
												}
											}
											IL_036E:
											IL_0370:;
										}
										goto IL_0371;
										IL_0185:
										sprᠡ sprᠡ2;
										sprᠡ2.ᜆ();
										num = 9;
										continue;
									}
									case 3:
										goto IL_0371;
									case 4:
										num = 7;
										continue;
									case 5:
									{
										spr\u23D0 spr_u23D = (spr\u23D0)sprᠡ.ᜇ();
										sprᠡ sprᠡ2;
										spr\u23D0 spr_u23D2 = (spr\u23D0)sprᠡ2.ᜇ();
										num = 13;
										continue;
									}
									case 6:
										goto IL_037D;
									case 7:
									{
										spr\u23D0 spr_u23D2;
										if (spr_u23D2.ᜃ())
										{
											num = 12;
											continue;
										}
										break;
									}
									case 8:
									{
										sprᠡ sprᠡ2;
										if (sprᠡ2.ᜇ().ᜊ())
										{
											num = 0;
											continue;
										}
										break;
									}
									case 10:
										if (sprᠡ.ᜇ() is spr\u23D0)
										{
											num = 15;
											continue;
										}
										break;
									case 11:
									{
										sprᠡ sprᠡ2;
										if (sprᠡ2.ᜇ() is spr\u23D0)
										{
											num = 5;
											continue;
										}
										break;
									}
									case 12:
									{
										spr\u23D0 spr_u23D2;
										IEnumerator enumerator3 = spr_u23D2.GetEnumerator();
										num = 2;
										continue;
									}
									case 13:
									{
										spr\u23D0 spr_u23D;
										if (spr_u23D.ᜃ())
										{
											num = 4;
											continue;
										}
										break;
									}
									case 15:
										num = 11;
										continue;
									}
									IL_0199:
									num = 1;
									continue;
									goto IL_0199;
									IL_0371:
									num = 6;
								}
								IL_037D:
								break;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable2 = enumerator2 as IDisposable;
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_03C8;
										case 1:
											if (disposable2 != null)
											{
												num = 2;
												continue;
											}
											goto IL_03CA;
										case 2:
											disposable2.Dispose();
											num = 0;
											continue;
										}
										break;
									}
								}
								IL_03C8:
								IL_03CA:;
							}
							goto IL_03CB;
						}
						IL_00B1:
						num = 1;
						continue;
						goto IL_00B1;
						IL_03CB:
						spr\u1DBB spr_u1DBB2 = A_0.ᜆ(sprᠡ, 0f, A_0.ᜆ().Width);
						spr_u1DBB2.ᜁ(A_1);
						enumerator2 = spr_u1DBB2.ᜎ();
						num = 8;
					}
					IL_0413:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable3 = enumerator as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable3 != null)
								{
									num = 1;
									continue;
								}
								goto IL_045D;
							case 1:
								disposable3.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_045B;
							}
							break;
						}
					}
					IL_045B:
					IL_045D:;
				}
				break;
			}
			}
			break;
		}
	}

	// Token: 0x0600236E RID: 9070 RVA: 0x001B6A6C File Offset: 0x001B5A6C
	private static bool ᜃ(spr\u23D0 A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = 1;
				for (;;)
				{
					IEnumerator enumerator;
					PageElementSortDimensionEnum pageElementSortDimensionEnum;
					switch (num)
					{
					case 0:
						try
						{
							num = 6;
							for (;;)
							{
								spr\u1DBB spr_u1DBB;
								IEnumerator enumerator2;
								switch (num)
								{
								case 0:
								{
									sprᠡ sprᠡ;
									spr_u1DBB = A_0.ᜆ(sprᠡ, 0f, A_0.ᜆ().Width);
									goto IL_0478;
								}
								case 1:
								{
									sprᠡ sprᠡ;
									spr_u1DBB = A_0.ᜅ(sprᠡ, A_0.ᜆ().Height, 0f);
									goto IL_0478;
								}
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = 10;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num = 5;
									continue;
								}
								case 3:
									num = 12;
									continue;
								case 4:
									goto IL_04A8;
								case 5:
								{
									sprᠡ sprᠡ;
									if (!A_1.ᜀ(sprᠡ))
									{
										num = 3;
										continue;
									}
									break;
								}
								case 7:
									num = 8;
									continue;
								case 8:
									if (!A_0.ᜃ())
									{
										num = 11;
										continue;
									}
									num = 0;
									continue;
								case 9:
									try
									{
										num = 7;
										for (;;)
										{
											bool flag2;
											bool flag3;
											switch (num)
											{
											case 0:
											{
												sprᠡ sprᠡ2;
												if (sprᠡ2.ᜇ() is spr\u23D0)
												{
													num = 23;
													continue;
												}
												goto IL_02B8;
											}
											case 1:
											{
												sprᠡ sprᠡ;
												sprᠡ sprᠡ2;
												if (!spr\u2499.ᜅ(sprᠡ.ᜇ(), sprᠡ2.ᜇ()))
												{
													num = 16;
													continue;
												}
												num = 13;
												continue;
											}
											case 2:
												num = 1;
												continue;
											case 3:
											{
												sprᠡ sprᠡ;
												if (sprᠡ.ᜇ() is spr\u23D0)
												{
													num = 9;
													continue;
												}
												goto IL_02B8;
											}
											case 4:
												if (flag2)
												{
													num = 19;
													continue;
												}
												break;
											case 5:
												num = 8;
												continue;
											case 6:
											{
												sprᠡ sprᠡ2;
												if (sprᠡ2.ᜇ().ᜊ())
												{
													num = 10;
													continue;
												}
												break;
											}
											case 8:
											{
												sprᠡ sprᠡ2;
												if (!(sprᠡ2.ᜇ() is spr\u23D0))
												{
													num = 22;
													continue;
												}
												goto IL_03FD;
											}
											case 9:
												num = 0;
												continue;
											case 10:
												flag2 = false;
												num = 3;
												continue;
											case 11:
												goto IL_03FD;
											case 13:
												flag3 = true;
												goto IL_033A;
											case 14:
												if (!A_0.ᜃ())
												{
													num = 2;
													continue;
												}
												goto IL_03FD;
											case 15:
											{
												sprᠡ sprᠡ;
												sprᠡ sprᠡ2;
												flag3 = spr\u256E.ᜀ(sprᠡ.ᜇ(), sprᠡ2.ᜇ());
												goto IL_033A;
											}
											case 16:
												num = 15;
												continue;
											case 17:
												num = 18;
												continue;
											case 18:
												goto IL_042A;
											case 19:
											{
												sprᠡ sprᠡ;
												sprᠡ sprᠡ2;
												flag = spr\u256E.ᜀ(sprᠡ, sprᠡ2);
												num = 12;
												continue;
											}
											case 20:
											{
												if (!enumerator2.MoveNext())
												{
													num = 17;
													continue;
												}
												sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
												num = 6;
												continue;
											}
											case 21:
												goto IL_03FD;
											case 22:
												num = 14;
												continue;
											case 23:
											{
												sprᠡ sprᠡ;
												sprᠡ sprᠡ2;
												flag = spr\u256E.ᜀ(sprᠡ, sprᠡ2, A_0);
												num = 21;
												continue;
											}
											case 24:
											{
												sprᠡ sprᠡ;
												if (!(sprᠡ.ᜇ() is spr\u23D0))
												{
													num = 5;
													continue;
												}
												goto IL_03FD;
											}
											}
											goto IL_0219;
											IL_02B8:
											num = 24;
											continue;
											IL_033A:
											flag2 = flag3;
											num = 11;
											continue;
											IL_03D7:
											num = 20;
											continue;
											IL_0219:
											goto IL_03D7;
											IL_03FD:
											num = 4;
										}
										IL_042A:
										break;
									}
									finally
									{
										for (;;)
										{
											IDisposable disposable = enumerator2 as IDisposable;
											num = 1;
											for (;;)
											{
												switch (num)
												{
												case 0:
													goto IL_0475;
												case 1:
													if (disposable != null)
													{
														num = 2;
														continue;
													}
													goto IL_0477;
												case 2:
													disposable.Dispose();
													num = 0;
													continue;
												}
												break;
											}
										}
										IL_0475:
										IL_0477:;
									}
									goto IL_0478;
								case 10:
									num = 4;
									continue;
								case 11:
									num = 1;
									continue;
								case 12:
								{
									sprᠡ sprᠡ;
									if (sprᠡ.ᜇ().ᜊ())
									{
										num = 7;
										continue;
									}
									break;
								}
								}
								IL_00AC:
								num = 2;
								continue;
								goto IL_00AC;
								IL_0478:
								spr\u1DBB spr_u1DBB2 = spr_u1DBB;
								spr_u1DBB2.ᜁ(A_1);
								enumerator2 = spr_u1DBB2.ᜎ();
								num = 9;
							}
							IL_04A8:
							return flag;
						}
						finally
						{
							for (;;)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0511;
								default:
								{
									if (false)
									{
									}
									IDisposable disposable2 = enumerator as IDisposable;
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_050F;
										case 1:
											if (disposable2 != null)
											{
												num = 2;
												continue;
											}
											goto IL_0511;
										case 2:
											disposable2.Dispose();
											num = 0;
											continue;
										}
										break;
									}
									break;
								}
								}
							}
							IL_050F:
							IL_0511:;
						}
						goto IL_0512;
					case 1:
						if (!A_0.ᜃ())
						{
							num = 2;
							continue;
						}
						goto IL_0512;
					case 2:
						if (true)
						{
						}
						num = 4;
						continue;
					case 3:
						pageElementSortDimensionEnum = PageElementSortDimensionEnum.Left;
						goto IL_0530;
					case 4:
						pageElementSortDimensionEnum = PageElementSortDimensionEnum.Top;
						goto IL_0530;
					}
					break;
					IL_0512:
					num = 3;
					continue;
					IL_0530:
					PageElementSortDimensionEnum pageElementSortDimensionEnum2 = pageElementSortDimensionEnum;
					spr\u1DBB spr_u1DBB3 = A_0.ᜀ(pageElementSortDimensionEnum2, false);
					enumerator = spr_u1DBB3.ᜎ();
					num = 0;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x0600236F RID: 9071 RVA: 0x001B7004 File Offset: 0x001B6004
	private static bool ᜂ(spr\u23D0 A_0, spr\u1DBB A_1)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			bool flag = false;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr\u1DBB spr_u1DBB;
						if (spr_u1DBB.ᜐ() == 1)
						{
							num = 3;
							continue;
						}
						goto IL_025C;
					}
					case 1:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									sprᠡ sprᠡ;
									spr\u1924 spr_u;
									if (spr\u2499.\u1712(sprᠡ.ᜇ(), spr_u))
									{
										num = 6;
										continue;
									}
									break;
								}
								case 1:
									goto IL_0162;
								case 3:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 5;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
									num = 0;
									continue;
								}
								case 5:
									num = 1;
									continue;
								case 6:
								{
									sprᠡ sprᠡ;
									spr\u1924 spr_u;
									spr_u.ᜀ(sprᠡ.ᜇ());
									sprᠡ.ᜆ();
									flag = true;
									num = 4;
									continue;
								}
								}
								IL_0133:
								num = 3;
								continue;
								goto IL_0133;
							}
							IL_0162:
							break;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								num = 1;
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
										goto IL_01AF;
									case 2:
										goto IL_01AD;
									}
									break;
								}
							}
							IL_01AD:
							IL_01AF:;
						}
						goto IL_01B0;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 6;
							continue;
						}
						sprᠡ sprᠡ2 = (sprᠡ)enumerator.Current;
						num = 13;
						continue;
					}
					case 3:
						num = 8;
						continue;
					case 4:
					{
						spr\u1DBB spr_u1DBB;
						IEnumerator enumerator2 = ((sprឫ)spr_u1DBB.ᜁ(0).ᜇ()).GetEnumerator();
						num = 1;
						continue;
					}
					case 5:
					{
						sprᠡ sprᠡ2;
						if (sprᠡ2.ᜇ() is spr\u23D0)
						{
							num = 15;
							continue;
						}
						break;
					}
					case 6:
						goto IL_03D0;
					case 7:
						goto IL_03DC;
					case 8:
					{
						spr\u1DBB spr_u1DBB;
						if (spr_u1DBB.ᜁ(0).ᜇ() is sprឫ)
						{
							num = 10;
							continue;
						}
						goto IL_025C;
					}
					case 10:
					{
						sprᠡ sprᠡ2;
						IEnumerator enumerator3 = ((spr\u23D0)sprᠡ2.ᜇ()).GetEnumerator();
						num = 11;
						continue;
					}
					case 11:
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0382;
								case 2:
								{
									spr\u1DBB spr_u1DBB;
									sprᠡ sprᠡ3;
									if (spr\u2499.ᜎ(sprᠡ3.ᜇ(), spr_u1DBB.ᜁ(0).ᜇ()))
									{
										num = 5;
										continue;
									}
									break;
								}
								case 3:
									goto IL_0376;
								case 4:
									goto IL_0376;
								case 5:
								{
									sprᠡ sprᠡ3;
									spr\u1924 spr_u = sprᠡ3.ᜇ() as spr\u1924;
									num = 3;
									continue;
								}
								case 6:
								{
									IEnumerator enumerator3;
									if (!enumerator3.MoveNext())
									{
										num = 4;
										continue;
									}
									sprᠡ sprᠡ3 = (sprᠡ)enumerator3.Current;
									num = 2;
									continue;
								}
								}
								IL_0302:
								num = 6;
								continue;
								goto IL_0302;
								IL_0376:
								num = 0;
							}
							IL_0382:
							goto IL_025C;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator3;
								IDisposable disposable2 = enumerator3 as IDisposable;
								num = 0;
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
										goto IL_03CF;
									case 1:
										disposable2.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_03CD;
									}
									break;
								}
							}
							IL_03CD:
							IL_03CF:;
						}
						goto IL_03D0;
					case 12:
					{
						spr\u1924 spr_u;
						if (spr_u != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					case 13:
					{
						sprᠡ sprᠡ2;
						if (!A_1.ᜀ(sprᠡ2))
						{
							num = 14;
							continue;
						}
						break;
					}
					case 14:
						goto IL_01B0;
					case 15:
					{
						spr\u1924 spr_u = null;
						sprᠡ sprᠡ2;
						spr\u1DBB spr_u1DBB = A_0.ᜅ(sprᠡ2, 0.5f, 0f);
						num = 0;
						continue;
					}
					}
					goto IL_0074;
					IL_01B0:
					num = 5;
					continue;
					IL_0206:
					num = 2;
					continue;
					IL_0074:
					goto IL_0206;
					IL_025C:
					num = 12;
					continue;
					IL_03D0:
					num = 7;
				}
				IL_03DC:;
			}
			finally
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0442;
					default:
					{
						if (false)
						{
						}
						IDisposable disposable3 = enumerator as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable3.Dispose();
								num = 1;
								continue;
							case 1:
								goto IL_0440;
							case 2:
								if (disposable3 != null)
								{
									num = 0;
									continue;
								}
								goto IL_0442;
							}
							break;
						}
						break;
					}
					}
				}
				IL_0440:
				IL_0442:;
			}
			return flag;
		}
		}
	}

	// Token: 0x06002370 RID: 9072 RVA: 0x001B74AC File Offset: 0x001B64AC
	private static bool ᜀ(spr\u23D0 A_0, spr\u23D0 A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag = true;
			spr\u1DBB spr_u1DBB = A_0.ᜀ(PageElementSortDimensionEnum.Left, false);
			spr\u1DBB spr_u1DBB2 = A_1.ᜀ(PageElementSortDimensionEnum.Left, false);
			int num = 0;
			IEnumerator enumerator = spr_u1DBB.ᜎ();
			try
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_00CB;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 1;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num2 = 4;
						continue;
					}
					case 3:
						goto IL_00CB;
					case 4:
					{
						sprᠡ sprᠡ;
						if (!spr\u2499.ᜉ(sprᠡ.ᜇ(), spr_u1DBB2.ᜁ(num++).ᜇ()))
						{
							num2 = 6;
							continue;
						}
						break;
					}
					case 5:
						goto IL_00D7;
					case 6:
						flag = false;
						num2 = 3;
						continue;
					}
					IL_009E:
					num2 = 2;
					continue;
					goto IL_009E;
					IL_00CB:
					num2 = 5;
				}
				IL_00D7:;
			}
			finally
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013D;
					default:
					{
						if (false)
						{
						}
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (disposable != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_013D;
							case 1:
								disposable.Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_013B;
							}
							break;
						}
						break;
					}
					}
				}
				IL_013B:
				IL_013D:;
			}
			if (true)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x06002371 RID: 9073 RVA: 0x001B761C File Offset: 0x001B661C
	private static bool ᜀ(sprᠡ A_0, sprᠡ A_1, spr\u23D0 A_2)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				spr\u23D0 spr_u23D = (spr\u23D0)A_0.ᜇ();
				spr\u23D0 spr_u23D2 = (spr\u23D0)A_1.ᜇ();
				int num = 6;
				for (;;)
				{
					bool flag2;
					bool flag3;
					switch (num)
					{
					case 0:
						if (spr_u23D.\u171A() == spr_u23D2.\u171A())
						{
							num = 13;
							continue;
						}
						return flag;
					case 1:
					{
						int num2;
						if (num2 >= spr_u23D.\u171A())
						{
							num = 12;
							continue;
						}
						spr\u23D0 spr_u23D3 = new spr\u23D0(false);
						ArrayList arrayList;
						arrayList.Add(spr_u23D3);
						num2++;
						num = 7;
						continue;
					}
					case 2:
						num = 0;
						continue;
					case 3:
						if (!flag2)
						{
							num = 9;
							continue;
						}
						num = 8;
						continue;
					case 4:
					{
						spr\u23D0 spr_u23D5;
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 1:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									spr\u23D0 spr_u23D4 = (spr\u23D0)enumerator.Current;
									spr_u23D5.ᜀ(spr_u23D4);
									num = 0;
									continue;
								}
								case 3:
									goto IL_0142;
								case 4:
									num = 3;
									continue;
								}
								IL_011C:
								num = 1;
								continue;
								goto IL_011C;
							}
							IL_0142:
							goto IL_00A6;
						}
						finally
						{
							for (;;)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_01AB;
								default:
								{
									if (false)
									{
									}
									IEnumerator enumerator;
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
											goto IL_01AB;
										case 1:
											disposable.Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_01A9;
										}
										break;
									}
									break;
								}
								}
							}
							IL_01A9:
							IL_01AB:;
						}
						goto IL_01AC;
						IL_00A6:
						flag2 = spr\u256E.ᜃ(spr_u23D5);
						num = 3;
						continue;
					}
					case 5:
						if (spr_u23D2.ᜃ())
						{
							num = 2;
							continue;
						}
						return flag;
					case 6:
						if (spr_u23D.ᜃ())
						{
							num = 11;
							continue;
						}
						return flag;
					case 7:
						goto IL_031B;
					case 8:
						flag3 = true;
						goto IL_029D;
					case 9:
						num = 18;
						continue;
					case 10:
						if (spr\u256E.ᜀ(spr_u23D, spr_u23D2))
						{
							num = 17;
							continue;
						}
						return flag;
					case 11:
						num = 5;
						continue;
					case 12:
					{
						ArrayList arrayList;
						spr\u256E.ᜀ(spr_u23D, arrayList);
						spr\u256E.ᜀ(spr_u23D2, arrayList);
						IEnumerator enumerator = arrayList.GetEnumerator();
						num = 4;
						continue;
					}
					case 13:
						goto IL_01AC;
					case 14:
					{
						A_1.ᜆ();
						spr\u23D0 spr_u23D5;
						A_0.ᜀ(spr_u23D5);
						flag = true;
						num = 15;
						continue;
					}
					case 15:
						return flag;
					case 16:
						if (!flag2)
						{
							num = 14;
							continue;
						}
						return flag;
					case 17:
					{
						if (true)
						{
						}
						spr\u23D0 spr_u23D5 = new spr\u23D0(true);
						ArrayList arrayList = new ArrayList();
						int num2 = 0;
						num = 19;
						continue;
					}
					case 18:
					{
						spr\u23D0 spr_u23D5;
						flag3 = spr\u256E.ᜀ(spr_u23D5, A_2, A_0, A_1);
						goto IL_029D;
					}
					case 19:
						goto IL_031B;
					}
					break;
					IL_01AC:
					num = 10;
					continue;
					IL_029D:
					flag2 = flag3;
					num = 16;
					continue;
					IL_031B:
					num = 1;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06002372 RID: 9074 RVA: 0x001B797C File Offset: 0x001B697C
	private static void ᜀ(spr\u23D0 A_0, ArrayList A_1)
	{
		switch (0)
		{
		default:
		{
			int num = -1;
			spr\u1DBB spr_u1DBB = A_0.ᜀ(PageElementSortDimensionEnum.Left, false);
			IEnumerator enumerator = spr_u1DBB.ᜎ();
			try
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_00A7;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num++;
						spr\u23D0 spr_u23D = (spr\u23D0)A_1[num];
						spr_u23D.ᜀ(sprᠡ.ᜇ());
						num2 = 0;
						continue;
					}
					case 4:
						num2 = 1;
						continue;
					}
					IL_0081:
					num2 = 3;
					continue;
					goto IL_0081;
				}
				IL_00A7:;
			}
			finally
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010D;
					default:
					{
						if (false)
						{
						}
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								disposable.Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_010B;
							case 2:
								if (disposable != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_010D;
							}
							break;
						}
						break;
					}
					}
				}
				IL_010B:
				IL_010D:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06002373 RID: 9075 RVA: 0x001B7ABC File Offset: 0x001B6ABC
	private static bool ᜃ(spr\u23D0 A_0)
	{
		bool flag;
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
			switch (0)
			{
			default:
			{
				flag = false;
				spr\u1DBB spr_u1DBB = A_0.ᜀ(PageElementSortDimensionEnum.Left, false);
				sprᠡ sprᠡ = null;
				IEnumerator enumerator = spr_u1DBB.ᜎ();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							flag = true;
							num = 9;
							continue;
						case 1:
						{
							sprᠡ sprᠡ2;
							sprᠡ = sprᠡ2;
							num = 8;
							continue;
						}
						case 2:
						{
							sprᠡ sprᠡ2;
							if (spr\u2499.ᜆ(sprᠡ.ᜇ(), sprᠡ2.ᜇ()))
							{
								num = 0;
								continue;
							}
							break;
						}
						case 4:
							if (sprᠡ.ᜁ(sprᠡ, null))
							{
								num = 1;
								continue;
							}
							num = 2;
							continue;
						case 5:
							goto IL_0123;
						case 6:
						{
							if (!enumerator.MoveNext())
							{
								num = 5;
								continue;
							}
							sprᠡ sprᠡ2 = (sprᠡ)enumerator.Current;
							num = 4;
							continue;
						}
						case 7:
							goto IL_012F;
						case 9:
							goto IL_0123;
						}
						IL_009C:
						num = 6;
						continue;
						goto IL_009C;
						IL_0123:
						num = 7;
					}
					IL_012F:;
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
									num = 2;
									continue;
								}
								goto IL_0179;
							case 1:
								goto IL_0177;
							case 2:
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_0177:
					IL_0179:;
				}
				break;
			}
			}
			break;
		}
		return flag;
	}

	// Token: 0x06002374 RID: 9076 RVA: 0x001B7C54 File Offset: 0x001B6C54
	private static bool ᜀ(spr\u23D0 A_0, spr\u23D0 A_1, sprᠡ A_2, sprᠡ A_3)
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
		spr\u1DBB spr_u1DBB = A_1.ᜂ(A_0.ᜆ());
		spr_u1DBB.ᜂ(A_2);
		spr_u1DBB.ᜂ(A_3);
		return !spr_u1DBB.ᜇ();
	}

	// Token: 0x06002375 RID: 9077 RVA: 0x001B7CB4 File Offset: 0x001B6CB4
	private static bool ᜀ(sprᠡ A_0, sprᠡ A_1)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					sprឫ sprឫ;
					if (sprឫ.ᜀ(A_0.ᜇ()))
					{
						num = 4;
						continue;
					}
					goto IL_005A;
				}
				case 1:
				{
					sprឫ sprឫ;
					if (sprឫ.ᜀ(A_1.ᜇ()))
					{
						num = 3;
						continue;
					}
					return flag;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B1;
					default:
						goto IL_00DC;
					}
					break;
				case 3:
					A_1.ᜆ();
					flag = true;
					num = 2;
					continue;
				case 4:
				{
					sprឫ sprឫ;
					A_0.ᜀ(sprឫ);
					sprἂ sprἂ;
					sprឫ.ᜅ(sprἂ);
					flag = true;
					num = 5;
					continue;
				}
				case 5:
					goto IL_005A;
				case 6:
				{
					if (A_0.ᜇ() is sprឫ)
					{
						num = 7;
						continue;
					}
					if (true)
					{
					}
					sprឫ sprឫ = new sprឫ();
					sprἂ sprἂ = A_0.ᜇ().ᜦ();
					num = 0;
					continue;
				}
				case 7:
				{
					sprឫ sprឫ = (sprឫ)A_0.ᜇ();
					num = 8;
					continue;
				}
				case 8:
					goto IL_00B1;
				}
				break;
				IL_005A:
				num = 1;
				continue;
				IL_00B1:
				goto IL_005A;
			}
		}
		IL_00DC:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x06002376 RID: 9078 RVA: 0x001B7DEC File Offset: 0x001B6DEC
	private static bool ᜀ(sprἂ A_0, sprἂ A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				if (true)
				{
				}
				flag = false;
				int num = 8;
				for (;;)
				{
					bool flag2;
					bool flag3;
					switch (num)
					{
					case 0:
						num = 15;
						continue;
					case 1:
						flag2 = false;
						goto IL_01CD;
					case 2:
					{
						sprឫ sprឫ;
						if (sprឫ == null)
						{
							goto IL_01F1;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010B;
						default:
							if (false)
							{
							}
							num = 9;
							continue;
						}
						break;
					}
					case 3:
					{
						float num2;
						flag3 = (double)num2 >= spr\u2499.\u1713(A_0, A_1);
						goto IL_00C8;
					}
					case 4:
					{
						sprឫ sprឫ2 = A_1 as sprឫ;
						num = 7;
						continue;
					}
					case 5:
						if (A_0 is spr\u24C1)
						{
							num = 12;
							continue;
						}
						goto IL_01F1;
					case 6:
						goto IL_01DA;
					case 7:
					{
						sprឫ sprឫ2;
						if (sprឫ2 != null)
						{
							num = 11;
							continue;
						}
						goto IL_01F1;
					}
					case 8:
						if (A_0 is sprឫ)
						{
							num = 4;
							continue;
						}
						num = 5;
						continue;
					case 9:
					{
						sprឫ sprឫ;
						float num3 = sprឫ.ᜁ();
						goto IL_010B;
					}
					case 10:
						flag3 = false;
						goto IL_00C8;
					case 11:
					{
						sprឫ sprឫ2;
						float num2 = sprឫ2.ᜁ();
						num = 13;
						continue;
					}
					case 12:
					{
						sprឫ sprឫ = A_1 as sprឫ;
						num = 2;
						continue;
					}
					case 13:
					{
						float num2;
						if (num2 != 0f)
						{
							num = 14;
							continue;
						}
						num = 10;
						continue;
					}
					case 14:
						num = 3;
						continue;
					case 15:
						flag2 = spr\u2499.ᜈ(A_0, A_1);
						goto IL_01CD;
					case 16:
					{
						float num3;
						if ((double)num3 >= spr\u2499.\u1713(A_0, A_1))
						{
							num = 0;
							continue;
						}
						num = 1;
						continue;
					}
					case 17:
						goto IL_00D5;
					}
					break;
					IL_00C8:
					flag = flag3;
					num = 17;
					continue;
					IL_010B:
					num = 16;
					continue;
					IL_01CD:
					flag = flag2;
					num = 6;
				}
			}
			IL_00D5:
			IL_01DA:
			IL_01F1:
			return flag & (A_1.ᜍ() == A_0.ᜍ());
		}
		}
	}

	// Token: 0x06002377 RID: 9079 RVA: 0x001B7FFC File Offset: 0x001B6FFC
	private static bool ᜁ(spr\u23D0 A_0, spr\u1DBB A_1)
	{
		bool flag;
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
				flag = false;
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							sprᠡ sprᠡ;
							spr\u23D0 spr_u23D;
							sprᠡ.ᜀ(spr_u23D.ᜀ(0).ᜀ(0));
							sprᠡ.ᜇ().ᜅ(A_0);
							flag = true;
							num = 10;
							continue;
						}
						case 1:
							num = 5;
							continue;
						case 2:
							num = 6;
							continue;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
							num = 9;
							continue;
						}
						case 5:
						{
							sprᠡ sprᠡ;
							if (sprᠡ.ᜇ() is spr\u23D0)
							{
								num = 7;
								continue;
							}
							break;
						}
						case 6:
							goto IL_015B;
						case 7:
						{
							sprᠡ sprᠡ;
							spr\u23D0 spr_u23D = (spr\u23D0)sprᠡ.ᜇ();
							num = 8;
							continue;
						}
						case 8:
						{
							spr\u23D0 spr_u23D;
							if (spr_u23D.\u171A() == 1)
							{
								num = 0;
								continue;
							}
							break;
						}
						case 9:
						{
							sprᠡ sprᠡ;
							if (!A_1.ᜀ(sprᠡ))
							{
								num = 1;
								continue;
							}
							break;
						}
						}
						IL_00A0:
						num = 4;
						continue;
						goto IL_00A0;
					}
					IL_015B:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_01A2;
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
								goto IL_01A4;
							}
							break;
						}
					}
					IL_01A2:
					IL_01A4:
					if (true)
					{
					}
				}
				break;
			}
			}
			break;
		}
		return flag;
	}

	// Token: 0x06002378 RID: 9080 RVA: 0x001B81D4 File Offset: 0x001B71D4
	private static void ᜂ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				IEnumerator enumerator = A_0.GetEnumerator();
				int num = 12;
				for (;;)
				{
					int num2;
					bool flag;
					sprᠡ sprᠡ;
					IEnumerator enumerator2;
					ArrayList arrayList4;
					switch (num)
					{
					case 0:
						goto IL_006D;
					case 1:
						if (num2 >= arrayList.Count)
						{
							num = 4;
							continue;
						}
						goto IL_022E;
					case 2:
						try
						{
							num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									flag = true;
									ArrayList arrayList3;
									arrayList3.Add(sprᠡ);
									num = 6;
									continue;
								}
								case 1:
								{
									PointF pointF;
									sprἂ sprἂ;
									if (spr\u2499.ᜀ(pointF.Y, sprἂ.ᜂ().Y))
									{
										num = 0;
										continue;
									}
									break;
								}
								case 2:
									goto IL_01E0;
								case 3:
									goto IL_01D4;
								case 4:
								{
									if (!enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									ArrayList arrayList3 = (ArrayList)enumerator2.Current;
									sprἂ sprἂ2 = ((sprᠡ)arrayList3[0]).ᜇ();
									sprἂ sprἂ = sprᠡ.ᜇ();
									PointF pointF = sprἂ2.ᜂ();
									num = 1;
									continue;
								}
								case 6:
									goto IL_01D4;
								}
								IL_0196:
								num = 4;
								continue;
								goto IL_0196;
								IL_01D4:
								num = 2;
							}
							IL_01E0:
							goto IL_0081;
						}
						finally
						{
							for (;;)
							{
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
										goto IL_022D;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_022B;
									}
									break;
								}
							}
							IL_022B:
							IL_022D:;
						}
						goto IL_022E;
						IL_0081:
						num = 11;
						continue;
					case 3:
						arrayList4.Add(new ArrayList { sprᠡ });
						num = 5;
						continue;
					case 4:
					{
						IEnumerator enumerator3 = arrayList4.GetEnumerator();
						num = 9;
						continue;
					}
					case 5:
						goto IL_006D;
					case 6:
						goto IL_05C4;
					case 7:
						goto IL_05C4;
					case 8:
						arrayList4.Add(new ArrayList { sprᠡ });
						num = 0;
						continue;
					case 9:
						try
						{
							num = 1;
							for (;;)
							{
								int num3;
								sprឫ sprឫ;
								RectangleF rectangleF;
								IEnumerator enumerator4;
								sprᠡ sprᠡ3;
								switch (num)
								{
								case 0:
								{
									ArrayList arrayList5;
									if (arrayList5.Count >= 2)
									{
										num = 13;
										continue;
									}
									break;
								}
								case 2:
									goto IL_03EF;
								case 3:
									if (num3 == 0)
									{
										num = 12;
										continue;
									}
									goto IL_03BC;
								case 4:
									num = 16;
									continue;
								case 5:
									goto IL_052D;
								case 6:
								{
									IEnumerator enumerator3;
									if (!enumerator3.MoveNext())
									{
										num = 4;
										continue;
									}
									ArrayList arrayList5 = (ArrayList)enumerator3.Current;
									num = 0;
									continue;
								}
								case 7:
									num = 17;
									continue;
								case 8:
									goto IL_052D;
								case 9:
									goto IL_03EF;
								case 10:
									A_0.ᜀ(sprឫ);
									num = 15;
									continue;
								case 11:
									try
									{
										num = 1;
										for (;;)
										{
											switch (num)
											{
											case 0:
											{
												sprᠡ sprᠡ2;
												if (rectangleF.IntersectsWith(sprᠡ2.ᜇ().ᜆ()))
												{
													num = 2;
													continue;
												}
												break;
											}
											case 2:
												A_0.ᜀ(sprឫ);
												sprឫ = new sprឫ();
												num = 3;
												continue;
											case 3:
												goto IL_0362;
											case 4:
												goto IL_0362;
											case 5:
											{
												if (!enumerator4.MoveNext())
												{
													num = 4;
													continue;
												}
												sprᠡ sprᠡ2 = (sprᠡ)enumerator4.Current;
												num = 0;
												continue;
											}
											case 6:
												goto IL_036E;
											}
											IL_02F0:
											num = 5;
											continue;
											goto IL_02F0;
											IL_0362:
											num = 6;
										}
										IL_036E:
										goto IL_04AA;
									}
									finally
									{
										for (;;)
										{
											IDisposable disposable2 = enumerator4 as IDisposable;
											num = 0;
											for (;;)
											{
												switch (num)
												{
												case 0:
													if (disposable2 != null)
													{
														num = 2;
														continue;
													}
													goto IL_03BB;
												case 1:
													goto IL_03B9;
												case 2:
													disposable2.Dispose();
													num = 1;
													continue;
												}
												break;
											}
										}
										IL_03B9:
										IL_03BB:;
									}
									goto IL_03BC;
									IL_04AA:
									sprឫ.ᜀ(sprᠡ3.ᜇ());
									sprᠡ3.ᜆ();
									num = 8;
									continue;
								case 12:
									sprឫ.ᜀ(sprᠡ3.ᜇ());
									sprᠡ3.ᜆ();
									num = 5;
									continue;
								case 13:
									sprឫ = new sprឫ();
									num3 = 0;
									num = 9;
									continue;
								case 14:
								{
									ArrayList arrayList5;
									if (num3 >= arrayList5.Count)
									{
										num = 7;
										continue;
									}
									sprᠡ3 = (sprᠡ)arrayList5[num3];
									num = 3;
									continue;
								}
								case 16:
									goto IL_0576;
								case 17:
									if (sprឫ.\u171A() > 0)
									{
										num = 10;
										continue;
									}
									break;
								}
								goto IL_02BB;
								IL_03BC:
								rectangleF = RectangleF.Union(sprឫ.ᜆ(), sprᠡ3.ᜇ().ᜆ());
								enumerator4 = arrayList2.GetEnumerator();
								num = 11;
								continue;
								IL_03EF:
								num = 14;
								continue;
								IL_052D:
								num3++;
								num = 2;
								continue;
								IL_0544:
								num = 6;
								continue;
								IL_02BB:
								goto IL_0544;
							}
							IL_0576:
							return;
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
										disposable3.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_05C1;
									case 2:
										if (disposable3 != null)
										{
											num = 0;
											continue;
										}
										goto IL_05C3;
									}
									break;
								}
							}
							IL_05C1:
							IL_05C3:;
						}
						goto IL_05C4;
					case 10:
						if (num2 == 0)
						{
							num = 8;
							continue;
						}
						goto IL_08FA;
					case 11:
						if (!flag)
						{
							num = 3;
							continue;
						}
						goto IL_006D;
					case 12:
						try
						{
							num = 3;
							for (;;)
							{
								sprᠡ sprᠡ4;
								switch (num)
								{
								case 0:
								{
									if (sprᠡ4.ᜇ() is spr\u24C1)
									{
										if (true)
										{
										}
										num = 13;
										continue;
									}
									sprឫ sprឫ2 = sprᠡ4.ᜇ() as sprឫ;
									num = 7;
									continue;
								}
								case 1:
									goto IL_086B;
								case 5:
									num = 12;
									continue;
								case 6:
									num = 10;
									continue;
								case 7:
								{
									sprឫ sprឫ2;
									if (sprឫ2 != null)
									{
										num = 6;
										continue;
									}
									goto IL_086B;
								}
								case 8:
								{
									bool flag2;
									if (!flag2)
									{
										num = 1;
										continue;
									}
									break;
								}
								case 9:
									if (!enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									sprᠡ4 = (sprᠡ)enumerator.Current;
									num = 0;
									continue;
								case 10:
								{
									sprឫ sprឫ2;
									if (sprឫ2.\u171A() == 1)
									{
										num = 14;
										continue;
									}
									goto IL_086B;
								}
								case 11:
									try
									{
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 1:
											{
												arrayList.Add(sprᠡ4);
												bool flag2 = true;
												num = 5;
												continue;
											}
											case 2:
											{
												sprᠡ sprᠡ5;
												if (sprᠡ5.ᜇ() is spr\u24C1)
												{
													num = 1;
													continue;
												}
												break;
											}
											case 3:
												goto IL_0811;
											case 4:
											{
												IEnumerator enumerator5;
												if (!enumerator5.MoveNext())
												{
													num = 3;
													continue;
												}
												sprᠡ sprᠡ5 = (sprᠡ)enumerator5.Current;
												num = 2;
												continue;
											}
											case 5:
												goto IL_0811;
											case 6:
												goto IL_081D;
											}
											IL_07AB:
											num = 4;
											continue;
											goto IL_07AB;
											IL_0811:
											num = 6;
										}
										IL_081D:
										goto IL_073E;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator5;
											IDisposable disposable4 = enumerator5 as IDisposable;
											num = 1;
											for (;;)
											{
												switch (num)
												{
												case 0:
													disposable4.Dispose();
													num = 2;
													continue;
												case 1:
													if (disposable4 != null)
													{
														num = 0;
														continue;
													}
													goto IL_086A;
												case 2:
													goto IL_0868;
												}
												break;
											}
										}
										IL_0868:
										IL_086A:;
									}
									goto IL_086B;
									IL_073E:
									num = 8;
									continue;
								case 12:
									goto IL_0890;
								case 13:
									arrayList.Add(sprᠡ4);
									num = 2;
									continue;
								case 14:
								{
									bool flag2 = false;
									sprឫ sprឫ2;
									IEnumerator enumerator5 = sprឫ2.GetEnumerator();
									num = 11;
									continue;
								}
								}
								IL_06C3:
								num = 9;
								continue;
								goto IL_06C3;
								IL_086B:
								arrayList2.Add(sprᠡ4);
								num = 4;
							}
							IL_0890:
							goto IL_009C;
						}
						finally
						{
							for (;;)
							{
								IL_08AA:
								IDisposable disposable5 = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_08DB;
									case 1:
										disposable5.Dispose();
										num = 0;
										continue;
									case 2:
										if (disposable5 != null)
										{
											num = 1;
											continue;
										}
										goto IL_08DD;
									}
									goto IL_08AA;
								}
								IL_08DD:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									goto IL_08F3;
								}
								IL_08DB:
								goto IL_08DD;
							}
							IL_08F3:
							if (false)
							{
							}
						}
						goto IL_08FA;
						IL_009C:
						arrayList4 = new ArrayList();
						num2 = 0;
						num = 6;
						continue;
					}
					break;
					IL_006D:
					num2++;
					num = 7;
					continue;
					IL_022E:
					sprᠡ = (sprᠡ)arrayList[num2];
					num = 10;
					continue;
					IL_05C4:
					num = 1;
					continue;
					IL_08FA:
					flag = false;
					enumerator2 = arrayList4.GetEnumerator();
					num = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06002379 RID: 9081 RVA: 0x001B8B74 File Offset: 0x001B7B74
	private static bool ᜀ(spr\u23D0 A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num = 6;
					for (;;)
					{
						spr\u23D0 spr_u23D;
						sprᠡ sprᠡ;
						switch (num)
						{
						case 0:
							num = 5;
							continue;
						case 1:
							goto IL_027A;
						case 2:
						{
							sprឫ sprឫ = new sprឫ();
							sprឫ.ᜅ(spr_u23D.ᜦ());
							IEnumerator enumerator2 = spr_u23D.GetEnumerator();
							num = 14;
							continue;
						}
						case 4:
							if (!enumerator.MoveNext())
							{
								num = 11;
								continue;
							}
							sprᠡ = (sprᠡ)enumerator.Current;
							num = 7;
							continue;
						case 5:
							if (sprᠡ.ᜇ() is spr\u23D0)
							{
								num = 13;
								continue;
							}
							break;
						case 7:
							if (!A_1.ᜀ(sprᠡ))
							{
								num = 0;
								continue;
							}
							break;
						case 8:
							if (sprᠡ.ᜇ().ᜊ())
							{
								num = 10;
								continue;
							}
							break;
						case 10:
							goto IL_023A;
						case 11:
							num = 1;
							continue;
						case 12:
							if (spr\u256E.ᜀ(spr_u23D))
							{
								num = 2;
								continue;
							}
							spr\u256E.ᜂ(spr_u23D);
							num = 3;
							continue;
						case 13:
							num = 8;
							continue;
						case 14:
						{
							sprឫ sprឫ;
							try
							{
								num = 4;
								for (;;)
								{
									switch (num)
									{
									case 0:
										num = 3;
										continue;
									case 1:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
										sprឫ.ᜀ(sprᠡ2.ᜇ());
										sprᠡ2.ᜆ();
										num = 2;
										continue;
									}
									case 3:
										goto IL_01EC;
									}
									IL_01C6:
									num = 1;
									continue;
									goto IL_01C6;
								}
								IL_01EC:
								goto IL_0156;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator2;
									IDisposable disposable = enumerator2 as IDisposable;
									num = 1;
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
											goto IL_0239;
										case 2:
											goto IL_0237;
										}
										break;
									}
								}
								IL_0237:
								IL_0239:;
							}
							goto IL_023A;
							IL_0156:
							sprᠡ.ᜀ(sprឫ);
							flag = true;
							num = 9;
							continue;
						}
						}
						IL_00CF:
						num = 4;
						continue;
						goto IL_00CF;
						IL_023A:
						spr_u23D = (spr\u23D0)sprᠡ.ᜇ();
						num = 12;
					}
					IL_027A:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable2.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable2 != null)
								{
									num = 0;
									continue;
								}
								goto IL_02C4;
							case 2:
								goto IL_02C2;
							}
							break;
						}
					}
					IL_02C2:
					IL_02C4:;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x0600237A RID: 9082 RVA: 0x001B8EAC File Offset: 0x001B7EAC
	private static bool ᜁ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0221;
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 11;
								continue;
							}
							sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
							num = 4;
							continue;
						}
						case 2:
							goto IL_01EC;
						case 4:
						{
							sprᠡ sprᠡ;
							if (!(sprᠡ.ᜇ() is spr\u1758))
							{
								num = 8;
								continue;
							}
							break;
						}
						case 5:
						{
							sprឫ sprឫ;
							IEnumerator enumerator2 = sprឫ.GetEnumerator();
							num = 9;
							continue;
						}
						case 6:
						{
							sprឫ sprឫ;
							if (sprឫ.\u171A() > 0)
							{
								num = 5;
								continue;
							}
							goto IL_005E;
						}
						case 7:
						{
							sprឫ sprឫ;
							if (sprឫ != null)
							{
								num = 2;
								continue;
							}
							goto IL_005E;
						}
						case 8:
						{
							sprᠡ sprᠡ;
							sprឫ sprឫ = sprᠡ.ᜇ() as sprឫ;
							num = 7;
							continue;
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
										num = 3;
										continue;
									case 1:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
										num = 2;
										continue;
									}
									case 2:
									{
										sprᠡ sprᠡ2;
										if (!(sprᠡ2.ᜇ() is spr\u1758))
										{
											num = 6;
											continue;
										}
										break;
									}
									case 3:
										goto IL_019E;
									case 4:
										goto IL_0142;
									case 6:
										flag = false;
										num = 4;
										continue;
									}
									IL_0175:
									num = 1;
									continue;
									goto IL_0175;
								}
								IL_0142:
								goto IL_026F;
								IL_019E:
								break;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator2;
									IDisposable disposable = enumerator2 as IDisposable;
									num = 1;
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
											goto IL_01EB;
										case 2:
											goto IL_01E9;
										}
										break;
									}
								}
								IL_01E9:
								IL_01EB:;
							}
							goto IL_01EC;
						case 10:
							goto IL_0069;
						case 11:
							num = 0;
							continue;
						}
						goto IL_005C;
						IL_005E:
						flag = false;
						num = 10;
						continue;
						IL_009C:
						num = 1;
						continue;
						IL_005C:
						goto IL_009C;
						IL_01EC:
						num = 6;
					}
					IL_0069:
					goto IL_026F;
					IL_0221:
					break;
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
								goto IL_026E;
							case 1:
								disposable2.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_026C;
							}
							break;
						}
					}
					IL_026C:
					IL_026E:;
				}
				IL_026F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0285;
				}
			}
			return true;
			IL_0285:
			if (true)
			{
			}
			if (false)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x0600237B RID: 9083 RVA: 0x001B918C File Offset: 0x001B818C
	private static bool ᜀ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 9;
			bool flag2;
			for (;;)
			{
				bool flag;
				bool flag3;
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					if (spr\u2499.ᜀ(A_0.ᜀ(0).ᜀ(0)))
					{
						num = 4;
						continue;
					}
					goto IL_00C7;
				case 1:
					num = 2;
					continue;
				case 2:
					if (A_0.\u171A() >= 2)
					{
						num = 5;
						continue;
					}
					goto IL_00D9;
				case 3:
					num = 13;
					continue;
				case 4:
					num = 6;
					continue;
				case 5:
					num = 11;
					continue;
				case 6:
					flag = A_0.ᜇ();
					goto IL_02F1;
				case 7:
					if (!flag2)
					{
						num = 1;
						continue;
					}
					return flag2;
				case 8:
					flag3 = false;
					goto IL_0125;
				case 10:
					flag = false;
					goto IL_02F1;
				case 11:
					if (A_0.ᜄ())
					{
						num = 3;
						continue;
					}
					goto IL_00D9;
				case 12:
					return flag2;
				case 13:
					flag3 = !spr\u256E.ᜁ(A_0);
					goto IL_0125;
				case 14:
					goto IL_02A3;
				case 15:
					try
					{
						num = 8;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_024D;
							case 1:
								num = 7;
								continue;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
								num = 9;
								continue;
							}
							case 3:
								goto IL_024D;
							case 4:
								goto IL_0218;
							case 5:
								num = 6;
								continue;
							case 6:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_019C;
								default:
								{
									if (false)
									{
									}
									sprᠡ sprᠡ;
									if (!(sprᠡ.ᜇ() is spr\u23D0))
									{
										num = 1;
										continue;
									}
									goto IL_0218;
								}
								}
								break;
							case 7:
							{
								sprᠡ sprᠡ;
								if ((double)spr\u2499.ᜁ(sprᠡ.ᜇ()) >= 3.5)
								{
									num = 4;
									continue;
								}
								break;
							}
							case 9:
							{
								sprᠡ sprᠡ;
								if (!(sprᠡ.ᜇ() is sprឫ))
								{
									goto IL_019C;
								}
								goto IL_0218;
							}
							case 10:
								goto IL_0259;
							}
							goto IL_0175;
							IL_019C:
							num = 5;
							continue;
							IL_0218:
							flag2 = false;
							num = 0;
							continue;
							IL_0228:
							num = 2;
							continue;
							IL_0175:
							goto IL_0228;
							IL_024D:
							num = 10;
						}
						IL_0259:
						goto IL_009D;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									disposable.Dispose();
									num = 1;
									continue;
								case 1:
									goto IL_02A0;
								case 2:
									if (disposable != null)
									{
										num = 0;
										continue;
									}
									goto IL_02A2;
								}
								break;
							}
						}
						IL_02A0:
						IL_02A2:;
					}
					goto IL_02A3;
					IL_009D:
					num = 7;
					continue;
				}
				if (A_0.ᜃ())
				{
					if (true)
					{
					}
					num = 14;
					continue;
				}
				IL_00C7:
				num = 10;
				continue;
				IL_00D9:
				num = 8;
				continue;
				IL_0125:
				flag2 = flag3;
				num = 12;
				continue;
				IL_02A3:
				num = 0;
				continue;
				IL_02F1:
				flag2 = flag;
				enumerator = A_0.GetEnumerator();
				num = 15;
			}
			return flag2;
		}
		}
	}

	// Token: 0x0600237D RID: 9085 RVA: 0x001B94D4 File Offset: 0x001B84D4
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u256E()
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
		spr\u256E.ᜀ = 0.25f;
	}

	// Token: 0x04001DE5 RID: 7653
	private static readonly float ᜀ;
}
