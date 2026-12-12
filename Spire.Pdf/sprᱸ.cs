using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000941 RID: 2369
internal class spr\u1C78
{
	// Token: 0x0600489C RID: 18588 RVA: 0x003A49B8 File Offset: 0x003A39B8
	internal void ᜀ(ref ArrayList A_0, spr\u25AB A_1)
	{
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
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A4;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						spr\u250B spr_u250B = (spr\u250B)enumerator.Current;
						spr\u23D0 spr_u23D = sprᲛ.ᜀ(spr_u250B, A_1.ᜀ());
						this.ᜀ(spr_u23D, spr_u250B, 1);
						num = 4;
						continue;
					}
					case 3:
						num = 0;
						continue;
					}
					IL_007F:
					num = 2;
					continue;
					goto IL_007F;
				}
				IL_00A4:;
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
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0106;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								num = 2;
								continue;
							}
							break;
						case 1:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_0106;
						case 2:
							goto IL_0104;
						}
						break;
					}
				}
				IL_0104:
				IL_0106:;
			}
			return;
		}
		}
	}

	// Token: 0x0600489D RID: 18589 RVA: 0x003A4ADC File Offset: 0x003A3ADC
	private void ᜀ(sprἂ A_0, spr\u250B A_1, int A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u23D0 spr_u23D = A_0 as spr\u23D0;
				int num2 = 3;
				for (;;)
				{
					IEnumerator enumerator;
					int num3;
					sprᠽ sprᠽ;
					sprᝊ sprᝊ;
					float num4;
					PointF pointF;
					string text;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										num2 = 1;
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
										num3++;
										this.ᜀ(sprᠡ.ᜇ(), A_1, num3);
										break;
									}
									}
									num2 = 4;
									continue;
								case 1:
									num2 = 3;
									continue;
								case 3:
									goto IL_00FF;
								}
								IL_0088:
								num2 = 0;
								continue;
								goto IL_0088;
							}
							IL_00FF:
							goto IL_01F3;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_014C;
									case 1:
										goto IL_014A;
									case 2:
										disposable.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_014A:
							IL_014C:;
						}
						goto IL_014D;
					case 1:
						try
						{
							spr\u2058 spr_u;
							num4 = sprᠽ.ᜀ(' ', spr\u1CC9.ᜀ(sprᝊ, spr_u));
							goto IL_014D;
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								spr\u2058 spr_u;
								switch (num2)
								{
								case 0:
									((IDisposable)spr_u).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_01F0;
								}
								if (spr_u == null)
								{
									break;
								}
								num2 = 0;
							}
							IL_01F0:;
						}
						goto IL_01F3;
					case 2:
						return;
					case 3:
						if (spr_u23D != null)
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						return;
					case 4:
					{
						spr\u1B70 spr_u1B = spr\u1B70.ᜀ(spr_u23D.ᜆ());
						spr_u1B.ᜀ(new spr\u23F1(spr\u2262.\u1775, 2f));
						A_1.ᜁ(spr_u1B);
						sprᝊ = spr\u1ABE.ᜁ().ᜀ(PdfNamedAction.b("\udf8a\ue48c\ue28e\uf490\ue092떔\ud996ﲘ\uec9a붜춞캠캢쒤즦", num), 8f, FontStyle.Regular);
						pointF = new PointF(spr_u23D.ᜆ().Left, spr_u23D.ᜆ().Top);
						text = spr_u23D.ᜋ() + A_2.ToString();
						sprᠽ = new sprᠽ();
						spr\u2058 spr_u = new spr\u2058();
						num2 = 1;
						continue;
					}
					}
					break;
					IL_014D:
					SizeF sizeF = sprᠽ.ᜀ(text, sprᝊ);
					sprᠽ.ᜁ();
					spr\u23EB spr_u23EB = new spr\u23EB(sprᝊ, spr\u2262.ᜋ, spr\u2262.ᜋ, pointF, text, sizeF, num4);
					A_1.ᜁ(spr_u23EB);
					num3 = 0;
					enumerator = spr_u23D.GetEnumerator();
					num2 = 0;
					continue;
					IL_01F3:
					this.ᜀ(spr_u23D, A_1, Color.Blue, false);
					spr\u1C78.ᜂ(spr_u23D, A_1, Color.Green);
					spr\u1C78.ᜁ(spr_u23D, A_1, Color.Red);
					spr\u1C78.ᜀ(spr_u23D, A_1, Color.Blue);
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x0600489E RID: 18590 RVA: 0x003A4DE8 File Offset: 0x003A3DE8
	private void ᜀ(spr\u1924 A_0, spr\u250B A_1, Color A_2, bool A_3)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 8;
				for (;;)
				{
					IEnumerator enumerator2;
					sprឫ sprឫ;
					switch (num)
					{
					case 0:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is sprឫ)
						{
							num = 7;
							continue;
						}
						break;
					}
					case 1:
						num = 3;
						continue;
					case 2:
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator2.MoveNext())
									{
										num = 2;
										continue;
									}
									sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
									spr\u24C1 spr_u24C = (spr\u24C1)sprᠡ2.ᜇ();
									spr\u1B70 spr_u1B = spr\u1B70.ᜀ(spr_u24C.ᜆ());
									spr_u1B.ᜀ(new spr\u23F1(spr\u2262.\u1736, 1f));
									A_1.ᜁ(spr_u1B);
									num = 4;
									continue;
								}
								case 2:
									num = 3;
									continue;
								case 3:
									goto IL_0214;
								}
								IL_01E8:
								num = 0;
								continue;
								goto IL_01E8;
							}
							IL_0214:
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
										goto IL_025F;
									case 1:
										if (disposable != null)
										{
											num = 2;
											continue;
										}
										goto IL_0261;
									case 2:
										disposable.Dispose();
										num = 0;
										continue;
									}
									break;
								}
							}
							IL_025F:
							IL_0261:;
						}
						goto IL_0262;
					case 3:
						goto IL_0287;
					case 4:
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
					case 5:
						if (A_3)
						{
							num = 6;
							continue;
						}
						break;
					case 6:
						goto IL_0262;
					case 7:
					{
						sprᠡ sprᠡ;
						sprឫ = (sprឫ)sprᠡ.ᜇ();
						spr\u1B70 spr_u1B = spr\u1B70.ᜀ(sprឫ.ᜆ());
						spr_u1B.ᜀ(new spr\u23F1(spr\u1777.ᜀ(A_2), 1f));
						A_1.ᜁ(spr_u1B);
						PointF pointF = new PointF(sprឫ.ᜂ().X + 2f, sprឫ.ᜂ().Y);
						spr\u1B70 spr_u1B2 = spr\u1B70.ᜀ(sprឫ.ᜂ(), pointF);
						spr_u1B2.ᜀ(new spr\u23F1(spr\u2262.ᜡ, 2f));
						A_1.ᜁ(spr_u1B2);
						num = 5;
						continue;
					}
					}
					IL_010C:
					num = 4;
					continue;
					goto IL_010C;
					IL_0262:
					enumerator2 = sprឫ.GetEnumerator();
					num = 2;
				}
				IL_0287:;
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
								num = 2;
								continue;
							}
							goto IL_02ED;
						case 1:
							goto IL_02EB;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02ED;
							default:
								if (false)
								{
								}
								disposable2.Dispose();
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_02EB:
				IL_02ED:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x0600489F RID: 18591 RVA: 0x003A5120 File Offset: 0x003A4120
	internal static void ᜂ(spr\u1924 A_0, spr\u250B A_1, Color A_2)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 5;
						continue;
					}
					case 3:
						goto IL_00EA;
					case 5:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is spr\u24C1)
						{
							num = 6;
							continue;
						}
						break;
					}
					case 6:
					{
						sprᠡ sprᠡ;
						spr\u24C1 spr_u24C = (spr\u24C1)sprᠡ.ᜇ();
						spr\u1B70 spr_u1B = spr\u1B70.ᜀ(spr_u24C.ᜆ());
						spr_u1B.ᜀ(new spr\u23F1(spr\u1777.ᜀ(A_2), 1f));
						A_1.ᜁ(spr_u1B);
						num = 4;
						continue;
					}
					}
					IL_007E:
					num = 2;
					continue;
					goto IL_007E;
				}
				IL_00EA:;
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
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_014F;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								num = 2;
								continue;
							}
							break;
						case 1:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_014F;
						case 2:
							goto IL_014D;
						}
						break;
					}
				}
				IL_014D:
				IL_014F:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060048A0 RID: 18592 RVA: 0x003A5298 File Offset: 0x003A4298
	internal static void ᜁ(spr\u1924 A_0, spr\u250B A_1, Color A_2)
	{
		switch (0)
		{
		default:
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
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 2;
						continue;
					}
					case 2:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is sprᾖ)
						{
							num = 6;
							continue;
						}
						break;
					}
					case 4:
						num = 5;
						continue;
					case 5:
						goto IL_00E0;
					case 6:
					{
						sprᠡ sprᠡ;
						sprᾖ sprᾖ = (sprᾖ)sprᠡ.ᜇ();
						spr\u1B70 spr_u1B = spr\u1B70.ᜀ(sprᾖ.ᜆ());
						spr_u1B.ᜀ(new spr\u23F1(spr\u1777.ᜀ(A_2), 1f));
						A_1.ᜁ(spr_u1B);
						num = 1;
						continue;
					}
					}
					IL_0074:
					num = 0;
					continue;
					goto IL_0074;
				}
				IL_00E0:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					if (true)
					{
					}
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_014D;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						case 1:
							goto IL_014B;
						case 2:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_014D;
						}
						break;
					}
				}
				IL_014B:
				IL_014D:;
			}
			return;
		}
		}
	}

	// Token: 0x060048A1 RID: 18593 RVA: 0x003A5410 File Offset: 0x003A4410
	internal static void ᜀ(spr\u1924 A_0, spr\u250B A_1, Color A_2)
	{
		int num = 14;
		sprᠽ sprᠽ;
		for (;;)
		{
			switch (0)
			{
			default:
			{
				sprᠽ = new sprᠽ();
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 5;
								continue;
							}
							if (true)
							{
							}
							sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
							sprᝊ sprᝊ = spr\u1ABE.ᜁ().ᜀ(PdfNamedAction.b("\ud88b\ue78dﶏ\uf791\ue793뚕횗ﾙ\ueb9b뺝\uf29f춡즣장욧", num), 8f, FontStyle.Regular);
							PointF pointF = new PointF(sprᠡ.ᜇ().ᜆ().Left, sprᠡ.ᜇ().ᜆ().Top);
							string text = sprᠡ.ᜇ().ᜐ().ToString();
							SizeF sizeF = sprᠽ.ᜀ(text, sprᝊ);
							spr\u2058 spr_u = new spr\u2058();
							num2 = 2;
							continue;
						}
						case 2:
						{
							sprᝊ sprᝊ;
							float num3;
							try
							{
								spr\u2058 spr_u;
								num3 = sprᠽ.ᜀ(' ', spr\u1CC9.ᜀ(sprᝊ, spr_u));
								goto IL_0172;
							}
							finally
							{
								num2 = 1;
								for (;;)
								{
									spr\u2058 spr_u;
									switch (num2)
									{
									case 0:
										((IDisposable)spr_u).Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_00AA;
									}
									if (spr_u == null)
									{
										break;
									}
									num2 = 0;
								}
								IL_00AA:;
							}
							break;
							IL_0172:
							PointF pointF;
							string text;
							SizeF sizeF;
							spr\u23EB spr_u23EB = new spr\u23EB(sprᝊ, spr\u1777.ᜀ(A_2), spr\u2262.ᜋ, pointF, text, sizeF, num3);
							A_1.ᜁ(spr_u23EB);
							num2 = 1;
							continue;
						}
						case 3:
							goto IL_01B2;
						case 5:
							num2 = 3;
							continue;
						}
						IL_00AD:
						num2 = 0;
						continue;
						goto IL_00AD;
					}
					IL_01B2:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_01FA;
							case 1:
								if (disposable != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_01FC;
							case 2:
								disposable.Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
					IL_01FA:
					IL_01FC:;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0213;
				}
				break;
			}
			}
		}
		IL_0213:
		if (false)
		{
		}
		sprᠽ.ᜁ();
	}
}
