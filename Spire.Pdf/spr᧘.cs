using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment;
using spr;

// Token: 0x02000A25 RID: 2597
internal class spr᧘
{
	// Token: 0x0600502E RID: 20526 RVA: 0x0040BFCC File Offset: 0x0040AFCC
	internal spr᧘()
		: this(new spr\u25AB())
	{
	}

	// Token: 0x0600502F RID: 20527 RVA: 0x0040BFE4 File Offset: 0x0040AFE4
	internal spr᧘(spr\u25AB A_0)
	{
		this.ᜂ = A_0;
		if (this.ᜂ.ᜀ() != RecognitionMode.Flow)
		{
			this.ᜂ.ᜄ(true);
		}
		sprᜈ sprᜈ = new sprᜈ();
		this.ᜀ = new sprḎ(sprᜈ);
		this.ᜀ();
	}

	// Token: 0x06005030 RID: 20528 RVA: 0x0040C034 File Offset: 0x0040B034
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
				spr᮱ spr᮱2 = spr᮱.ᜁ(A_0);
				sprẕ.ᜀ(spr᮱2);
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr᮱ spr᮱3 = spr᧘.ᜃ(spr᮱, spr᮱2);
						sprᦲ.ᜅ(spr᮱);
						spr_u23D = spr᧘.ᜀ(spr᮱, spr᮱2, spr᮱3);
						num = 5;
						continue;
					}
					case 1:
						if (A_1 == RecognitionMode.Flow)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return spr_u23D;
						default:
							if (false)
							{
							}
							sprᦲ.ᜅ(spr᮱);
							spr_u23D = spr᧘.ᜀ(spr᮱, spr᮱2);
							spr_u23D = spr᧘.ᜀ(spr_u23D, A_0);
							num = 3;
							continue;
						}
						break;
					case 2:
						return spr_u23D;
					case 3:
						goto IL_006D;
					case 4:
						if (A_1 == RecognitionMode.Textbox)
						{
							num = 6;
							continue;
						}
						return spr_u23D;
					case 5:
						goto IL_006D;
					case 6:
						spr_u23D = spr᧘.ᜁ(spr_u23D);
						num = 2;
						continue;
					}
					break;
					IL_006D:
					num = 4;
				}
			}
			return spr_u23D;
		}
		}
	}

	// Token: 0x06005031 RID: 20529 RVA: 0x0040C150 File Offset: 0x0040B150
	private static spr\u23D0 ᜀ(spr\u23D0 A_0, spr\u250B A_1)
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
		spr\u20E6 spr_u20E = new spr\u20E6();
		A_0.ᜀ(spr_u20E);
		return A_0;
	}

	// Token: 0x06005032 RID: 20530 RVA: 0x0040C19C File Offset: 0x0040B19C
	private static spr᮱ ᜃ(spr᮱ A_0, spr᮱ A_1)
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
		return new spr᮱();
	}

	// Token: 0x06005033 RID: 20531 RVA: 0x0040C1E0 File Offset: 0x0040B1E0
	private static spr\u23D0 ᜀ(spr᮱ A_0, spr᮱ A_1, spr᮱ A_2)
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
		sprᦲ.ᜄ(A_0);
		spr᧘.ᜂ(A_1, A_0);
		A_0.ᜀ(A_1);
		sprᦲ.ᜃ(A_0);
		spr᧘.ᜁ(A_0, A_2);
		A_0.ᜀ(A_2);
		sprℶ sprℶ = new sprℶ();
		spr\u23D0 spr_u23D = sprℶ.ᜀ(A_0);
		spr\u256E.ᜆ(spr_u23D);
		return spr_u23D;
	}

	// Token: 0x06005034 RID: 20532 RVA: 0x0040C258 File Offset: 0x0040B258
	private static void ᜂ(spr᮱ A_0, spr᮱ A_1)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr\u1DBB spr_u1DBB;
						if (!spr_u1DBB.ᜇ())
						{
							num = 6;
							continue;
						}
						break;
					}
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							goto IL_0099;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						spr\u1758 spr_u = sprᠡ.ᜇ() as spr\u1758;
						num = 8;
						continue;
					}
					case 2:
					{
						spr\u1758 spr_u;
						spr\u1DBB spr_u1DBB = A_1.ᜁ(spr_u.ᜆ(), 0.75f);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0099;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					case 3:
						goto IL_0118;
					case 4:
						num = 3;
						continue;
					case 6:
					{
						spr\u1758 spr_u;
						spr_u.ᜀ(true);
						num = 5;
						continue;
					}
					case 8:
					{
						spr\u1758 spr_u;
						if (spr_u != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					}
					IL_0088:
					num = 1;
					continue;
					goto IL_0088;
					IL_0099:
					num = 4;
				}
				IL_0118:;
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
								num = 2;
								continue;
							}
							goto IL_0169;
						case 1:
							goto IL_0167;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0167:
				IL_0169:;
			}
			return;
		}
		}
	}

	// Token: 0x06005035 RID: 20533 RVA: 0x0040C3E0 File Offset: 0x0040B3E0
	private static void ᜁ(spr᮱ A_0, spr᮱ A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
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
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						spr\u1DBB spr_u1DBB = A_0.ᜂ(sprᠡ.ᜇ().ᜆ());
						IEnumerator enumerator2 = spr_u1DBB.ᜎ();
						num = 2;
						continue;
					}
					case 2:
						try
						{
							num = 1;
							for (;;)
							{
								IEnumerator enumerator2;
								sprᠡ sprᠡ3;
								spr\u1924 spr_u;
								switch (num)
								{
								case 0:
									goto IL_0242;
								case 2:
									try
									{
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 2:
												goto IL_017C;
											case 3:
												num = 2;
												continue;
											case 4:
											{
												IEnumerator enumerator3;
												if (!enumerator3.MoveNext())
												{
													num = 3;
													continue;
												}
												sprᠡ sprᠡ2 = (sprᠡ)enumerator3.Current;
												spr᮱.ᜀ(sprᠡ2.ᜇ());
												num = 1;
												continue;
											}
											}
											IL_0156:
											num = 4;
											continue;
											goto IL_0156;
										}
										IL_017C:
										goto IL_0205;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator3;
											IDisposable disposable = enumerator3 as IDisposable;
											num = 0;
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
													goto IL_01C9;
												case 1:
													goto IL_01C7;
												case 2:
													disposable.Dispose();
													num = 1;
													continue;
												}
												break;
											}
										}
										IL_01C7:
										IL_01C9:;
									}
									goto IL_01CA;
									IL_0205:
									sprᠡ3.ᜆ();
									num = 7;
									continue;
								case 3:
									num = 0;
									continue;
								case 4:
									if (!enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									goto IL_01CA;
								case 5:
									if (spr_u != null)
									{
										num = 6;
										continue;
									}
									break;
								case 6:
								{
									IEnumerator enumerator3 = spr_u.GetEnumerator();
									num = 2;
									continue;
								}
								}
								IL_00E4:
								num = 4;
								continue;
								goto IL_00E4;
								IL_01CA:
								sprᠡ3 = (sprᠡ)enumerator2.Current;
								spr_u = sprᠡ3.ᜇ() as spr\u1924;
								num = 5;
							}
							IL_0242:
							break;
						}
						finally
						{
							for (;;)
							{
								IL_025C:
								IEnumerator enumerator2;
								IDisposable disposable2 = enumerator2 as IDisposable;
								for (;;)
								{
									IL_0265:
									num = 2;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_02A9;
										case 1:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_0265;
											default:
												if (false)
												{
												}
												disposable2.Dispose();
												num = 0;
												continue;
											}
											break;
										case 2:
											if (disposable2 != null)
											{
												num = 1;
												continue;
											}
											goto IL_02AB;
										}
										goto IL_025C;
									}
								}
							}
							IL_02A9:
							IL_02AB:;
						}
						goto IL_02AC;
					case 3:
						goto IL_02B8;
					case 4:
						goto IL_02AC;
					}
					IL_008D:
					num = 1;
					continue;
					goto IL_008D;
					IL_02AC:
					num = 3;
				}
				IL_02B8:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable3 = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0300;
						case 1:
							disposable3.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable3 != null)
							{
								num = 1;
								continue;
							}
							goto IL_0302;
						}
						break;
					}
				}
				IL_0300:
				IL_0302:;
			}
			A_0.ᜀ(spr᮱);
			return;
		}
		}
	}

	// Token: 0x06005036 RID: 20534 RVA: 0x0040C744 File Offset: 0x0040B744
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
		return spr᧘.ᜀ(A_0, A_1, new spr᮱());
	}

	// Token: 0x06005037 RID: 20535 RVA: 0x0040C78C File Offset: 0x0040B78C
	private static spr\u17EA ᜀ($UNNAMED_TYPE$ A_0, spr᮱ A_1, spr᮱ A_2)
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
		spr\u17EA spr_u17EA = null;
		spr᧘.ᜀ(A_0, A_1, A_2, ref spr_u17EA);
		return spr_u17EA;
	}

	// Token: 0x06005038 RID: 20536 RVA: 0x0040C7D4 File Offset: 0x0040B7D4
	private static void ᜀ($UNNAMED_TYPE$ A_0, spr᮱ A_1, spr᮱ A_2, ref spr\u17EA A_3)
	{
		spr\u17EA spr_u17EA;
		for (;;)
		{
			spr_u17EA = new spr\u17EA(A_0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_00B3;
				case 2:
					if (A_3 == null)
					{
						num = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D4;
					default:
						if (false)
						{
						}
						A_3.ᜀ(spr_u17EA);
						num = 5;
						continue;
					}
					break;
				case 3:
				{
					if (A_0.ᜉ() == 0)
					{
						num = 4;
						continue;
					}
					int num2 = 0;
					num = 8;
					continue;
				}
				case 4:
					goto IL_0138;
				case 5:
					goto IL_0117;
				case 6:
					goto IL_00D4;
				case 7:
				{
					int num2;
					if (num2 >= A_0.ᜉ())
					{
						num = 0;
						continue;
					}
					spr᧘.ᜀ(A_0.ᜀ(num2), A_1, A_2, ref spr_u17EA);
					num2++;
					if (true)
					{
					}
					num = 1;
					continue;
				}
				case 8:
					goto IL_00B3;
				case 9:
					goto IL_0117;
				}
				break;
				IL_00B3:
				num = 7;
				continue;
				IL_00D4:
				A_3 = spr_u17EA;
				num = 9;
				continue;
				IL_0117:
				num = 3;
			}
		}
		return;
		IL_0138:
		spr_u17EA.ᜀ(spr᧘.ᜀ(A_1.ᜁ(A_0.ᜅ()), A_2.ᜁ(A_0.ᜅ())));
	}

	// Token: 0x06005039 RID: 20537 RVA: 0x0040C920 File Offset: 0x0040B920
	private void ᜀ()
	{
		int num = 18;
		for (;;)
		{
			RecognitionMode recognitionMode = this.ᜂ.ᜀ();
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_00AC;
				case 1:
					switch (recognitionMode)
					{
					case RecognitionMode.Textbox:
						this.ᜁ = new spr\u234A(this.ᜀ);
						num2 = 2;
						continue;
					case RecognitionMode.Flow:
						this.ᜁ = new sprᝣ(this.ᜀ);
						goto IL_00A1;
					default:
						num2 = 4;
						continue;
					}
					break;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A1;
					default:
						goto IL_0088;
					}
					break;
				case 3:
					goto IL_00B9;
				case 4:
					num2 = 3;
					continue;
				}
				break;
				IL_00A1:
				num2 = 0;
			}
		}
		IL_0088:
		if (false)
		{
		}
		IL_00AC:
		goto IL_00CF;
		IL_00B9:
		throw new InvalidOperationException(PdfNamedAction.b("삏\uf391\uf393\uf395뢗\ue899鍊ﶝ쾟얡쪣쾥\udca7쎩쎫삭邯풱햳\udfb5풷\udfb9\ud8bb邽", num));
		IL_00CF:
		this.ᜁ.ᜀ(this.ᜂ.ᜅ());
	}

	// Token: 0x0600503A RID: 20538 RVA: 0x0040CA1C File Offset: 0x0040BA1C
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
		return spr᧘.ᜀ(A_0, this.ᜂ.ᜀ());
	}

	// Token: 0x0600503B RID: 20539 RVA: 0x0040CA68 File Offset: 0x0040BA68
	private static spr\u23D0 ᜁ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u23D0 spr_u23D = new spr\u23D0(false);
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					sprᠡ sprᠡ;
					switch (num)
					{
					case 0:
						goto IL_008F;
					case 1:
						if (!enumerator.MoveNext())
						{
							num = 7;
							continue;
						}
						sprᠡ = (sprᠡ)enumerator.Current;
						num = 6;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008F;
						default:
							goto IL_010E;
						}
						break;
					case 6:
						if (sprᠡ.ᜇ() is spr\u23D0)
						{
							num = 0;
							continue;
						}
						spr_u23D.ᜀ(sprᠡ.ᜇ());
						num = 4;
						continue;
					case 7:
						num = 3;
						continue;
					}
					goto IL_0062;
					IL_008F:
					spr_u23D.ᜀ(spr᧘.ᜁ((spr\u23D0)sprᠡ.ᜇ()));
					num = 5;
					continue;
					IL_0091:
					num = 1;
					continue;
					IL_0062:
					goto IL_0091;
				}
				IL_010E:
				if (false)
				{
				}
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
							goto IL_0158;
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
							goto IL_015A;
						}
						break;
					}
				}
				IL_0158:
				IL_015A:;
			}
			spr᧘.ᜀ(spr_u23D);
			return spr_u23D;
		}
		}
	}

	// Token: 0x0600503C RID: 20540 RVA: 0x0040CBE8 File Offset: 0x0040BBE8
	private static void ᜀ(spr\u23D0 A_0)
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
			}
			break;
		}
		spr᮱ spr᮱ = new spr᮱();
		IEnumerator enumerator = A_0.GetEnumerator();
		try
		{
			int num = 13;
			for (;;)
			{
				sprឫ sprឫ2;
				sprἂ sprἂ;
				int num3;
				switch (num)
				{
				case 0:
				{
					sprឫ sprឫ;
					spr᮱.ᜀ(sprឫ);
					sprឫ = new sprឫ();
					num = 12;
					continue;
				}
				case 2:
					try
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_01B5;
							case 2:
							{
								IEnumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									num = 6;
									continue;
								}
								sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
								num = 3;
								continue;
							}
							case 3:
							{
								sprᠡ sprᠡ;
								if (sprᠡ.ᜇ() is spr\u1758)
								{
									num = 5;
									continue;
								}
								break;
							}
							case 4:
								goto IL_01A9;
							case 5:
							{
								bool flag = true;
								num = 4;
								continue;
							}
							case 6:
								goto IL_01A9;
							}
							IL_017F:
							num = 2;
							continue;
							goto IL_017F;
							IL_01A9:
							num = 1;
						}
						IL_01B5:
						goto IL_00D3;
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
									disposable.Dispose();
									num = 1;
									continue;
								case 1:
									goto IL_0200;
								case 2:
									if (disposable != null)
									{
										num = 0;
										continue;
									}
									goto IL_0202;
								}
								break;
							}
						}
						IL_0200:
						IL_0202:;
					}
					goto IL_0203;
					IL_00D3:
					num = 4;
					continue;
				case 3:
				{
					if (!enumerator.MoveNext())
					{
						num = 26;
						continue;
					}
					sprᠡ sprᠡ2 = (sprᠡ)enumerator.Current;
					sprឫ2 = sprᠡ2.ᜇ() as sprឫ;
					num = 22;
					continue;
				}
				case 4:
				{
					bool flag;
					if (flag)
					{
						num = 23;
						continue;
					}
					break;
				}
				case 5:
				{
					int num2;
					num2++;
					num = 14;
					continue;
				}
				case 6:
				{
					sprឫ sprឫ;
					if (sprឫ.\u171A() != 0)
					{
						num = 11;
						continue;
					}
					goto IL_022E;
				}
				case 7:
					goto IL_03DF;
				case 8:
				{
					if (sprἂ is spr\u1758)
					{
						num = 18;
						continue;
					}
					sprឫ sprឫ;
					sprឫ.ᜀ(sprἂ);
					num = 27;
					continue;
				}
				case 9:
					goto IL_036B;
				case 10:
					goto IL_0203;
				case 11:
				{
					sprឫ sprឫ;
					spr᮱.ᜀ(sprឫ);
					num = 16;
					continue;
				}
				case 12:
					goto IL_0242;
				case 14:
					goto IL_036B;
				case 15:
				{
					sprώ sprώ;
					if (num3 >= sprώ.ᜌ())
					{
						num = 5;
						continue;
					}
					sprἂ = sprώ.ᜀ(num3);
					num = 8;
					continue;
				}
				case 16:
					goto IL_022E;
				case 17:
					goto IL_0427;
				case 18:
					num = 20;
					continue;
				case 19:
					num = 6;
					continue;
				case 20:
				{
					sprឫ sprឫ;
					if (sprឫ.\u171A() != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0242;
				}
				case 21:
					goto IL_0203;
				case 22:
					if (sprឫ2 != null)
					{
						num = 25;
						continue;
					}
					break;
				case 23:
				{
					sprឫ sprឫ = new sprឫ();
					int num2 = 0;
					num = 9;
					continue;
				}
				case 24:
				{
					int num2;
					if (num2 >= sprឫ2.\u1712())
					{
						num = 19;
						continue;
					}
					sprώ sprώ = sprឫ2.ᜀ(num2);
					num3 = 0;
					num = 10;
					continue;
				}
				case 25:
				{
					bool flag = false;
					sprᠡ sprᠡ2;
					IEnumerator enumerator2 = ((sprឫ)sprᠡ2.ᜇ()).GetEnumerator();
					num = 2;
					continue;
				}
				case 26:
					num = 17;
					continue;
				case 27:
					goto IL_03DF;
				}
				goto IL_00CE;
				IL_0203:
				num = 15;
				continue;
				IL_022E:
				sprឫ2.\u171B();
				num = 1;
				continue;
				IL_0242:
				spr᮱.ᜀ(sprἂ);
				num = 7;
				continue;
				IL_028E:
				num = 3;
				continue;
				IL_00CE:
				goto IL_028E;
				IL_036B:
				num = 24;
				continue;
				IL_03DF:
				num3++;
				num = 21;
			}
			IL_0427:;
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
						goto IL_046F;
					case 1:
						if (disposable2 != null)
						{
							num = 2;
							continue;
						}
						goto IL_0471;
					case 2:
						disposable2.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_046F:
			IL_0471:;
		}
		A_0.ᜢ();
		A_0.ᜀ(spr᮱);
	}

	// Token: 0x0600503D RID: 20541 RVA: 0x0040D0AC File Offset: 0x0040C0AC
	internal void ᜁ(spr\u250B A_0)
	{
		int num = 11;
		for (;;)
		{
			spr\u23D0 spr_u23D = this.ᜀ(A_0);
			RectangleF rectangleF = spr_u23D.ᜆ();
			this.ᜁ.ᜁ(A_0.ᜂ(), rectangleF);
			if (this.ᜁ.ᜀ(spr_u23D))
			{
				return;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0058;
			}
		}
		IL_0058:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("\ud988\uea8a\uea8c\uea8e놐\ue192\uf094\uf496\uf698ﲚ\uf39c\uf69e햠쪢쪤즦覨춪첬욮\uddb0횲톴馶", num));
	}

	// Token: 0x0600503E RID: 20542 RVA: 0x0040D138 File Offset: 0x0040C138
	internal sprᜈ ᜁ()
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
		return this.ᜀ.ᜅ();
	}

	// Token: 0x040039E3 RID: 14819
	private sprḎ ᜀ;

	// Token: 0x040039E4 RID: 14820
	private spr\u2252 ᜁ;

	// Token: 0x040039E5 RID: 14821
	private spr\u25AB ᜂ;
}
