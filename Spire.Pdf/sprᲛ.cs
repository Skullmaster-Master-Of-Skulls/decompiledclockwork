using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment;

// Token: 0x02000C45 RID: 3141
internal class sprᲛ
{
	// Token: 0x06006170 RID: 24944 RVA: 0x004DA270 File Offset: 0x004D9270
	internal sprᲛ(spr\u25AB A_0)
	{
		this.ᜂ = A_0;
		spr\u197B.ᜀ(this.ᜂ.ᜆ());
		spr\u197B.ᜆ = this.ᜂ.ᜄ();
		if (this.ᜂ.ᜀ() != RecognitionMode.Flow)
		{
			this.ᜂ.ᜄ(true);
		}
		sprᜈ sprᜈ = new sprᜈ();
		this.ᜀ = new sprḎ(sprᜈ);
		this.ᜀ.ᜅ = this.ᜂ.ᜂ();
		this.ᜀ.ᜆ = this.ᜂ.ᜇ();
		this.ᜀ.ᜇ = this.ᜂ.ᜀ();
		this.ᜀ();
	}

	// Token: 0x06006171 RID: 24945 RVA: 0x004DA324 File Offset: 0x004D9324
	internal static spr\u23D0 ᜀ(spr\u250B A_0, RecognitionMode A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u23D0 spr_u23D;
			for (;;)
			{
				spr᮱ spr᮱ = new spr᮱(A_0);
				sprᦲ.ᜆ(spr᮱);
				spr᮱.ᜀ ᜀ = spr᮱.ᜂ(A_0);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (ᜀ.ᜁ().\u171A() > 500)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						goto IL_00DB;
					case 1:
						return spr_u23D;
					case 2:
					{
						sprᦲ.ᜅ(spr᮱);
						sprᲛ.ᜂ(ᜀ.ᜁ(), spr᮱);
						sprᦲ.ᜄ(spr᮱);
						sprᦲ.ᜃ(spr᮱);
						sprℶ sprℶ = new sprℶ();
						spr_u23D = sprℶ.ᜀ(spr᮱);
						spr\u256E.ᜆ(spr_u23D);
						spr_u23D.ᜀ(ᜀ.ᜁ());
						spr_u23D.ᜀ(ᜀ.ᜀ());
						num = 4;
						continue;
					}
					case 3:
						sprẕ.ᜀ(ᜀ.ᜁ());
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return spr_u23D;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						break;
					case 4:
						return spr_u23D;
					case 5:
						if (A_1 == RecognitionMode.Flow)
						{
							num = 2;
							continue;
						}
						sprᦲ.ᜅ(spr᮱);
						spr_u23D = sprᲛ.ᜀ(spr᮱, ᜀ.ᜁ());
						spr_u23D = sprᲛ.ᜁ(spr_u23D);
						spr_u23D.ᜀ(ᜀ.ᜀ());
						num = 1;
						continue;
					case 6:
						goto IL_00DB;
					}
					break;
					IL_00DB:
					num = 5;
				}
			}
			return spr_u23D;
		}
		}
	}

	// Token: 0x06006172 RID: 24946 RVA: 0x004DA498 File Offset: 0x004D9498
	private static spr\u23D0 ᜀ(spr᮱ A_0, spr᮱ A_1, spr᮱ A_2)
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
		sprᲛ.ᜂ(A_1, A_0);
		A_0.ᜀ(A_1);
		sprᦲ.ᜄ(A_0);
		sprᦲ.ᜃ(A_0);
		sprᲛ.ᜁ(A_0, A_2);
		A_0.ᜀ(A_2);
		sprℶ sprℶ = new sprℶ();
		spr\u23D0 spr_u23D = sprℶ.ᜀ(A_0);
		spr\u256E.ᜅ(spr_u23D);
		return spr_u23D;
	}

	// Token: 0x06006173 RID: 24947 RVA: 0x004DA510 File Offset: 0x004D9510
	private static void ᜂ(spr᮱ A_0, spr᮱ A_1)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						spr\u1758 spr_u = sprᠡ.ᜇ() as spr\u1758;
						num = 10;
						continue;
					}
					case 1:
						num = 5;
						continue;
					case 4:
					{
						spr\u1758 spr_u;
						spr_u.ᜀ(true);
						num = 3;
						continue;
					}
					case 5:
						goto IL_0144;
					case 6:
					{
						spr\u1DBB spr_u1DBB;
						if (!spr_u1DBB.ᜇ())
						{
							goto IL_012A;
						}
						break;
					}
					case 7:
					{
						spr\u1758 spr_u;
						RectangleF rectangleF = spr_u.ᜆ();
						num = 9;
						continue;
					}
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012A;
						default:
						{
							if (false)
							{
							}
							spr\u1758 spr_u;
							spr\u1DBB spr_u1DBB = A_1.ᜁ(spr_u.ᜆ(), 0.75f);
							num = 6;
							continue;
						}
						}
						break;
					case 9:
					{
						RectangleF rectangleF;
						if (!rectangleF.IsEmpty)
						{
							num = 8;
							continue;
						}
						break;
					}
					case 10:
					{
						spr\u1758 spr_u;
						if (spr_u != null)
						{
							num = 7;
							continue;
						}
						break;
					}
					}
					IL_007C:
					num = 0;
					continue;
					goto IL_007C;
					IL_012A:
					num = 4;
				}
				IL_0144:;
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
							goto IL_018D;
						case 1:
							goto IL_018B;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_018B:
				IL_018D:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06006174 RID: 24948 RVA: 0x004DA6DC File Offset: 0x004D96DC
	private static void ᜁ(spr᮱ A_0, spr᮱ A_1)
	{
		switch (0)
		{
		default:
		{
			spr᮱ spr᮱ = new spr᮱();
			IEnumerator enumerator = A_1.GetEnumerator();
			try
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_02A6;
					case 2:
						try
						{
							num = 3;
							for (;;)
							{
								sprᠡ sprᠡ2;
								IEnumerator enumerator3;
								spr\u1924 spr_u;
								switch (num)
								{
								case 1:
									try
									{
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 1:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num = 3;
													continue;
												}
												sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
												spr᮱.ᜀ(sprᠡ.ᜇ());
												num = 2;
												continue;
											}
											case 3:
												num = 4;
												continue;
											case 4:
												goto IL_016A;
											}
											IL_0144:
											num = 1;
											continue;
											goto IL_0144;
										}
										IL_016A:
										goto IL_01F3;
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
													goto IL_01B7;
												case 2:
													goto IL_01B5;
												}
												break;
											}
										}
										IL_01B5:
										IL_01B7:;
									}
									goto IL_01B8;
									IL_01F3:
									sprᠡ2.ᜆ();
									num = 0;
									continue;
								case 2:
									goto IL_0230;
								case 4:
									if (!enumerator3.MoveNext())
									{
										num = 6;
										continue;
									}
									goto IL_01B8;
								case 5:
								{
									IEnumerator enumerator2 = spr_u.GetEnumerator();
									num = 1;
									continue;
								}
								case 6:
									num = 2;
									continue;
								case 7:
									if (spr_u != null)
									{
										num = 5;
										continue;
									}
									break;
								}
								IL_00D2:
								num = 4;
								continue;
								goto IL_00D2;
								IL_01B8:
								sprᠡ2 = (sprᠡ)enumerator3.Current;
								spr_u = sprᠡ2.ᜇ() as spr\u1924;
								num = 7;
							}
							IL_0230:
							break;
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
											goto IL_0260;
										}
										goto IL_027D;
									case 1:
										goto IL_027D;
									case 2:
										disposable2.Dispose();
										num = 1;
										continue;
									}
									break;
									IL_0260:
									num = 2;
									continue;
									IL_027D:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0260;
									default:
										goto IL_0293;
									}
								}
							}
							IL_0293:
							if (false)
							{
							}
						}
						goto IL_029A;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						sprᠡ sprᠡ3 = (sprᠡ)enumerator.Current;
						spr\u1DBB spr_u1DBB = A_0.ᜂ(sprᠡ3.ᜇ().ᜆ());
						IEnumerator enumerator3 = spr_u1DBB.ᜎ();
						num = 2;
						continue;
					}
					case 4:
						goto IL_029A;
					}
					IL_007B:
					num = 3;
					continue;
					goto IL_007B;
					IL_029A:
					num = 1;
				}
				IL_02A6:;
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
							goto IL_02F0;
						case 1:
							disposable3.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_02EE;
						}
						break;
					}
				}
				IL_02EE:
				IL_02F0:;
			}
			if (true)
			{
			}
			A_0.ᜀ(spr᮱);
			return;
		}
		}
	}

	// Token: 0x06006175 RID: 24949 RVA: 0x004DAA40 File Offset: 0x004D9A40
	private static spr\u23D0 ᜀ(spr᮱ A_0, spr᮱ A_1)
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
		return sprᲛ.ᜀ(A_0, A_1, new spr᮱());
	}

	// Token: 0x06006176 RID: 24950 RVA: 0x004DAA88 File Offset: 0x004D9A88
	private void ᜀ()
	{
		int num = 18;
		for (;;)
		{
			RecognitionMode recognitionMode = this.ᜂ.ᜀ();
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (recognitionMode)
					{
					case RecognitionMode.Textbox:
						this.ᜁ = new spr\u234A(this.ᜀ);
						num2 = 2;
						continue;
					case RecognitionMode.Flow:
						this.ᜁ = new sprᝣ(this.ᜀ);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					default:
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 1:
					goto IL_00B6;
				case 2:
					goto IL_007C;
				case 3:
					num2 = 4;
					continue;
				case 4:
					goto IL_00C3;
				}
				break;
			}
		}
		IL_007C:
		IL_00B6:
		goto IL_00D9;
		IL_00C3:
		throw new InvalidOperationException(PdfNamedAction.b("삏\uf391\uf393\uf395뢗\ue899鍊ﶝ쾟얡쪣쾥\udca7쎩쎫삭邯풱햳\udfb5풷\udfb9\ud8bb邽", num));
		IL_00D9:
		this.ᜁ.ᜀ(this.ᜂ.ᜅ());
	}

	// Token: 0x06006177 RID: 24951 RVA: 0x004DAB84 File Offset: 0x004D9B84
	private spr\u23D0 ᜀ(spr\u250B A_0)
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
		return sprᲛ.ᜀ(A_0, this.ᜂ.ᜀ());
	}

	// Token: 0x06006178 RID: 24952 RVA: 0x004DABD0 File Offset: 0x004D9BD0
	private static spr\u23D0 ᜁ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u23D0 spr_u23D = new spr\u23D0(false);
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is spr\u23D0)
						{
							num = 4;
							continue;
						}
						spr_u23D.ᜀ(sprᠡ.ᜇ());
						num = 1;
						continue;
					}
					case 3:
						goto IL_00E6;
					case 4:
					{
						sprᠡ sprᠡ;
						spr_u23D.ᜀ(sprᲛ.ᜁ((spr\u23D0)sprᠡ.ᜇ()));
						num = 2;
						continue;
					}
					case 5:
						num = 3;
						continue;
					case 7:
					{
						if (!enumerator.MoveNext())
						{
							num = 5;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 0;
						continue;
					}
					}
					IL_007F:
					num = 7;
					continue;
					goto IL_007F;
				}
				IL_00E6:;
			}
			finally
			{
				for (;;)
				{
					if (true)
					{
					}
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								goto IL_0118;
							}
							goto IL_0134;
						case 1:
							goto IL_0134;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
						IL_0118:
						num = 2;
						continue;
						IL_0134:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0118;
						default:
							goto IL_014A;
						}
					}
				}
				IL_014A:
				if (false)
				{
				}
			}
			sprᲛ.ᜀ(spr_u23D);
			return spr_u23D;
		}
		}
	}

	// Token: 0x06006179 RID: 24953 RVA: 0x004DAD50 File Offset: 0x004D9D50
	private static void ᜀ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
		{
			spr᮱ spr᮱ = new spr᮱();
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 18;
				for (;;)
				{
					sprឫ sprឫ2;
					sprἂ sprἂ;
					sprώ sprώ;
					int num3;
					switch (num)
					{
					case 0:
						try
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
								{
									sprᠡ sprᠡ;
									if (sprᠡ.ᜇ() is spr\u1758)
									{
										num = 6;
										continue;
									}
									break;
								}
								case 2:
									goto IL_0187;
								case 3:
									goto IL_017B;
								case 4:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 5;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
									num = 1;
									continue;
								}
								case 5:
									goto IL_017B;
								case 6:
								{
									bool flag = true;
									num = 3;
									continue;
								}
								}
								IL_0151:
								num = 4;
								continue;
								goto IL_0151;
								IL_017B:
								num = 2;
							}
							IL_0187:
							goto IL_00A5;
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
										goto IL_01D2;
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
										goto IL_01D4;
									}
									break;
								}
							}
							IL_01D2:
							IL_01D4:;
						}
						goto IL_01D5;
						IL_00A5:
						num = 7;
						continue;
					case 1:
						goto IL_0214;
					case 2:
					{
						sprឫ sprឫ = new sprឫ();
						int num2 = 0;
						num = 13;
						continue;
					}
					case 3:
					{
						int num2;
						num2++;
						num = 4;
						continue;
					}
					case 4:
						goto IL_033D;
					case 5:
						goto IL_03B1;
					case 6:
						goto IL_01D5;
					case 7:
					{
						bool flag;
						if (flag)
						{
							num = 2;
							continue;
						}
						break;
					}
					case 8:
						num = 14;
						continue;
					case 9:
					{
						if (!enumerator.MoveNext())
						{
							num = 24;
							continue;
						}
						sprᠡ sprᠡ2 = (sprᠡ)enumerator.Current;
						sprឫ2 = sprᠡ2.ᜇ() as sprឫ;
						num = 23;
						continue;
					}
					case 10:
						goto IL_0200;
					case 11:
						goto IL_0415;
					case 12:
						goto IL_01D5;
					case 13:
						goto IL_033D;
					case 14:
					{
						sprឫ sprឫ;
						if (sprឫ.\u171A() != 0)
						{
							num = 19;
							continue;
						}
						goto IL_0200;
					}
					case 15:
					{
						if (sprἂ is spr\u1758)
						{
							num = 26;
							continue;
						}
						sprឫ sprឫ;
						sprឫ.ᜀ(sprἂ);
						num = 5;
						continue;
					}
					case 16:
					{
						sprឫ sprឫ;
						spr᮱.ᜀ(sprឫ);
						sprឫ = new sprឫ();
						num = 1;
						continue;
					}
					case 17:
						goto IL_03B1;
					case 19:
					{
						sprឫ sprឫ;
						spr᮱.ᜀ(sprឫ);
						num = 10;
						continue;
					}
					case 21:
					{
						bool flag = false;
						sprᠡ sprᠡ2;
						IEnumerator enumerator2 = ((sprឫ)sprᠡ2.ᜇ()).GetEnumerator();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E1;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					case 22:
					{
						sprឫ sprឫ;
						if (sprឫ.\u171A() != 0)
						{
							num = 16;
							continue;
						}
						goto IL_0214;
					}
					case 23:
						if (sprឫ2 != null)
						{
							num = 21;
							continue;
						}
						break;
					case 24:
						num = 11;
						continue;
					case 25:
						goto IL_01E1;
					case 26:
						num = 22;
						continue;
					case 27:
					{
						int num2;
						if (num2 >= sprឫ2.\u1712())
						{
							num = 8;
							continue;
						}
						sprώ = sprឫ2.ᜀ(num2);
						num3 = 0;
						num = 6;
						continue;
					}
					}
					goto IL_00A0;
					IL_01D5:
					num = 25;
					continue;
					IL_01E1:
					if (num3 >= sprώ.ᜌ())
					{
						num = 3;
						continue;
					}
					sprἂ = sprώ.ᜀ(num3);
					num = 15;
					continue;
					IL_0200:
					sprឫ2.\u171B();
					num = 20;
					continue;
					IL_0214:
					spr᮱.ᜀ(sprἂ);
					num = 17;
					continue;
					IL_0260:
					num = 9;
					continue;
					IL_00A0:
					goto IL_0260;
					IL_033D:
					num = 27;
					continue;
					IL_03B1:
					num3++;
					num = 12;
				}
				IL_0415:;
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
							goto IL_045F;
						case 2:
							goto IL_045D;
						}
						break;
					}
				}
				IL_045D:
				IL_045F:;
			}
			if (true)
			{
			}
			A_0.ᜢ();
			A_0.ᜀ(spr᮱);
			return;
		}
		}
	}

	// Token: 0x0600617A RID: 24954 RVA: 0x004DB214 File Offset: 0x004DA214
	internal void ᜁ(spr\u250B A_0)
	{
		int num = 3;
		if (true)
		{
		}
		spr\u23D0 spr_u23D = this.ᜀ(A_0);
		RectangleF rectangleF = spr_u23D.ᜆ();
		this.ᜁ.ᜁ(A_0.ᜂ(), rectangleF);
		if (this.ᜁ.ᜀ(spr_u23D))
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
				return;
			}
		}
		throw new InvalidOperationException(PdfNamedAction.b("톀\ue282\ue284\ue286ꦈ力\ue88c\uec8eﺐ\uf492ﮔﺖ\ued98\uf29a\uf29c\uf19e膠얢쒤캦얨캪즬膮", num));
	}

	// Token: 0x0600617B RID: 24955 RVA: 0x004DB2A0 File Offset: 0x004DA2A0
	internal sprᜈ ᜁ()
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
		return this.ᜀ.ᜅ();
	}

	// Token: 0x040043EB RID: 17387
	private sprḎ ᜀ;

	// Token: 0x040043EC RID: 17388
	private spr\u2252 ᜁ;

	// Token: 0x040043ED RID: 17389
	private spr\u25AB ᜂ;
}
