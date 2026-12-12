using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000701 RID: 1793
internal class sprᬗ
{
	// Token: 0x060034B1 RID: 13489 RVA: 0x002B0800 File Offset: 0x002AF800
	public sprᬗ(sprᰅ A_0)
	{
		this.ᜁ = A_0;
		RectangleF rectangleF = this.ᜁ.ᜀ().ᜍ();
		this.ᜂ = this.ᜁ.ᜈ().ᜁ.Width / rectangleF.Width;
	}

	// Token: 0x060034B2 RID: 13490 RVA: 0x002B085C File Offset: 0x002AF85C
	public sprᩃ ᜀ()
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
		return this.ᜁ.ᜃ();
	}

	// Token: 0x060034B3 RID: 13491 RVA: 0x002B08A4 File Offset: 0x002AF8A4
	public spr\u24A6 ᜀ(sprᡐ A_0, int A_1, RectangleF A_2, EmfPlusUnitType A_3, RectangleF A_4)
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
		A_2 = this.ᜁ.ᜁ().ᜀ(A_2, A_3);
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr_u24A.ᜁ(A_0.ᜂ());
		spr_u24A.ᜀ(spr\u25FD.ᜀ(A_2, A_4));
		spr_u24A.ᜀ(spr\u1B70.ᜀ(A_2));
		return spr_u24A;
	}

	// Token: 0x060034B4 RID: 13492 RVA: 0x002B0924 File Offset: 0x002AF924
	public spr\u24A6 ᜀ(sprᡐ A_0, int A_1, RectangleF A_2, EmfPlusUnitType A_3, PointF[] A_4)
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
		A_2 = this.ᜁ.ᜁ().ᜀ(A_2, A_3);
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr_u24A.ᜁ(A_0.ᜂ());
		spr_u24A.ᜀ(spr\u25FD.ᜀ(A_2, A_4));
		spr_u24A.ᜀ(spr\u1B70.ᜀ(A_2));
		return spr_u24A;
	}

	// Token: 0x060034B5 RID: 13493 RVA: 0x002B09A4 File Offset: 0x002AF9A4
	public spr\u24A6 ᜀ(string A_0, RectangleF A_1, int A_2, sprᾣ A_3, int A_4)
	{
		int num = 4;
		switch (0)
		{
		default:
			for (;;)
			{
				sprᝊ sprᝊ = (sprᝊ)this.ᜀ().ᜀ(A_4);
				int num2 = 15;
				for (;;)
				{
					spr\u24A6 spr_u24A;
					spr\u2382 spr_u;
					string text;
					RectangleF rectangleF;
					switch (num2)
					{
					case 0:
						goto IL_0360;
					case 1:
						if (spr\u25FD.ᜁ(spr_u24A.ᜀ(), null))
						{
							num2 = 17;
							continue;
						}
						goto IL_0152;
					case 2:
						num2 = 8;
						continue;
					case 3:
						if (true)
						{
						}
						spr_u = new spr\u2382();
						num2 = 18;
						continue;
					case 4:
						if (!A_1.IsEmpty)
						{
							num2 = 10;
							continue;
						}
						return spr_u24A;
					case 5:
						goto IL_00FA;
					case 6:
						if (this.ᜂ != 1f)
						{
							num2 = 20;
							continue;
						}
						goto IL_0360;
					case 7:
						this.ᜁ.ᜀ(PdfNamedAction.b("킁\ued83\ue185\ue087ﺉ겋揄ﾏ늑\uf893\uf395ﺗ\uee99벛瞧즟킡솣얥\udca7쎩쎫삭邯풱\udbb3쒵颷鶹잻躽붿\ue5c1\ue4c3듅귇꧉ꏋ볍듏\uf2d1뷓ꗕ\uf8d7듙돛ꫝ샟釡釣雥飧藩黫髭闯雱\udaf3", num), text);
						num2 = 5;
						continue;
					case 8:
						if (spr_u.ᜃ())
						{
							num2 = 30;
							continue;
						}
						goto IL_0221;
					case 9:
						if (spr_u.ᜆ())
						{
							num2 = 28;
							continue;
						}
						goto IL_044E;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return spr_u24A;
						default:
						{
							if (false)
							{
							}
							spr\u24A6 spr_u24A2 = new spr\u24A6();
							spr_u24A2.ᜀ(spr\u1B70.ᜀ(A_1));
							spr_u24A2.ᜁ(spr_u24A);
							spr_u24A = spr_u24A2;
							num2 = 26;
							continue;
						}
						}
						break;
					case 11:
						if (spr_u.ᜆ())
						{
							num2 = 22;
							continue;
						}
						goto IL_0193;
					case 12:
						goto IL_0152;
					case 13:
						goto IL_0221;
					case 14:
						if (!A_1.IsEmpty)
						{
							num2 = 2;
							continue;
						}
						goto IL_02B3;
					case 15:
						if (sprᝊ == null)
						{
							num2 = 25;
							continue;
						}
						num2 = 6;
						continue;
					case 16:
						goto IL_044E;
					case 17:
						spr_u24A.ᜀ(new spr\u25FD());
						num2 = 12;
						continue;
					case 18:
						goto IL_01E6;
					case 19:
						goto IL_0193;
					case 20:
						num2 = 27;
						continue;
					case 21:
						sprᝊ.ᜁ(this.ᜂ);
						num2 = 0;
						continue;
					case 22:
						rectangleF = new RectangleF(rectangleF.Location, new SizeF(rectangleF.Height, rectangleF.Width));
						num2 = 19;
						continue;
					case 23:
						num2 = 4;
						continue;
					case 24:
						if (spr_u.ᜉ())
						{
							num2 = 7;
							continue;
						}
						goto IL_00FA;
					case 25:
						goto IL_00D8;
					case 26:
						return spr_u24A;
					case 27:
						if (!sprᝊ.ᜌ())
						{
							num2 = 21;
							continue;
						}
						goto IL_0360;
					case 28:
						num2 = 1;
						continue;
					case 29:
						spr_u24A.ᜀ().ᜀ((A_1.Width > 0f) ? A_1.Width : sprᝊ.ᜇ(), 0f, MatrixOrder.Append);
						num2 = 16;
						continue;
					case 30:
						goto IL_02B3;
					case 31:
						if (spr_u == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_01E6;
					case 32:
						if (!spr_u.ᜀ())
						{
							num2 = 23;
							continue;
						}
						return spr_u24A;
					}
					break;
					IL_00FA:
					sprᤕ sprᤕ;
					spr\u1716 spr_u2 = new spr\u1716(A_0, spr_u, sprᤕ, sprᝊ, A_1.IsEmpty);
					rectangleF = A_1;
					num2 = 14;
					continue;
					IL_0152:
					spr_u24A.ᜀ().ᜀ(90f, A_1.Location);
					num2 = 29;
					continue;
					IL_0193:
					sprὩ sprὩ = new sprὩ();
					sprὩ.ᜀ(spr_u2, rectangleF, new spr\u233C(), this.ᜁ.ᜉ());
					spr_u24A = sprὩ.ᜁ();
					num2 = 9;
					continue;
					IL_01E6:
					sprᤕ = A_3.ᜁ();
					text = spr\u261D.ᜀ(GdiEmfPlusRecordType.EmfPlusDrawString);
					num2 = 24;
					continue;
					IL_0221:
					num2 = 11;
					continue;
					IL_02B3:
					rectangleF = new RectangleF(A_1.Location, new SizeF(float.MaxValue, float.MaxValue));
					num2 = 13;
					continue;
					IL_0360:
					spr_u = (spr\u2382)this.ᜀ().ᜀ(A_2);
					num2 = 31;
					continue;
					IL_044E:
					num2 = 32;
				}
			}
			IL_00D8:
			return null;
		}
	}

	// Token: 0x060034B6 RID: 13494 RVA: 0x002B0E50 File Offset: 0x002AFE50
	public spr\u24A6 ᜀ(string A_0, sprᝊ A_1, PointF[] A_2, sprᾣ A_3, EmfPlusDriverStringOptions A_4, spr\u25FD A_5)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				int num = 7;
				for (;;)
				{
					ArrayList arrayList;
					spr\u24A6 spr_u24A;
					IEnumerator enumerator3;
					int num7;
					switch (num)
					{
					case 0:
					{
						PointF pointF = A_2[0];
						IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
						num = 2;
						continue;
					}
					case 1:
					{
						if (!spr\u1CC6.ᜋ(A_0))
						{
							num = 8;
							continue;
						}
						sprᤕ sprᤕ = A_3.ᜁ();
						num = 11;
						continue;
					}
					case 2:
						try
						{
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									int num2 = (int)enumerator.Current;
									PointF pointF;
									arrayList.Add(pointF);
									float num3 = A_1.ᜀ(num2);
									pointF = new PointF(pointF.X + num3, pointF.Y);
									num = 2;
									continue;
								}
								case 1:
									goto IL_046A;
								case 3:
									num = 1;
									continue;
								}
								IL_03FC:
								num = 0;
								continue;
								goto IL_03FC;
							}
							IL_046A:
							goto IL_0169;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_04B5;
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
										goto IL_04B7;
									}
									break;
								}
							}
							IL_04B5:
							IL_04B7:;
						}
						return spr_u24A;
					case 3:
						goto IL_006E;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
							if (false)
							{
							}
							try
							{
								num = 4;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num = 3;
											continue;
										}
										int num4 = (int)enumerator2.Current;
										int num5;
										arrayList.Add(A_2[num5]);
										num = 2;
										continue;
									}
									case 1:
										goto IL_011C;
									case 2:
									{
										int num4;
										int num5;
										num5 += (sprᝅ.ᜀ(num4) ? 2 : 1);
										num = 5;
										continue;
									}
									case 3:
										num = 1;
										continue;
									}
									IL_00DC:
									num = 0;
									continue;
									goto IL_00DC;
								}
								IL_011C:
								goto IL_0169;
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
											goto IL_0164;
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
											goto IL_0166;
										}
										break;
									}
								}
								IL_0164:
								IL_0166:;
							}
							goto IL_0167;
						}
						break;
					case 5:
						goto IL_039B;
					case 6:
					{
						if ((A_4 & EmfPlusDriverStringOptions.RealizedAdvance) != (EmfPlusDriverStringOptions)0)
						{
							num = 0;
							continue;
						}
						int num5 = 0;
						IEnumerator enumerator2 = new spr\u2333(A_0).ᜂ();
						num = 4;
						continue;
					}
					case 8:
						goto IL_01BA;
					case 9:
						if (true)
						{
						}
						goto IL_0354;
					case 10:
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
									goto IL_0306;
								case 4:
								{
									if (!enumerator3.MoveNext())
									{
										num = 2;
										continue;
									}
									int num6 = (int)enumerator3.Current;
									PointF pointF2 = (PointF)arrayList[num7++];
									sprᤕ sprᤕ;
									spr\u23EB spr_u23EB = new spr\u23EB(A_1, sprᤕ, pointF2, sprᝅ.ᜂ(num6), 0f);
									spr_u24A.ᜁ(spr_u23EB);
									num = 1;
									continue;
								}
								}
								IL_02DA:
								num = 4;
								continue;
								goto IL_02DA;
							}
							IL_0306:
							return spr_u24A;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable3 = enumerator3 as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0351;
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
										goto IL_0353;
									}
									break;
								}
							}
							IL_0351:
							IL_0353:;
						}
						goto IL_0354;
					case 11:
						if ((A_4 & EmfPlusDriverStringOptions.Vertical) != (EmfPlusDriverStringOptions)0)
						{
							num = 9;
							continue;
						}
						goto IL_039B;
					}
					if (A_5.\u1715() == 0.0)
					{
						num = 3;
						continue;
					}
					num = 1;
					continue;
					IL_0169:
					spr_u24A = new spr\u24A6();
					spr_u24A.ᜀ(A_5);
					num7 = 0;
					enumerator3 = new spr\u2333(A_0).ᜂ();
					num = 10;
					continue;
					IL_0354:
					A_5.ᜀ(90f);
					new spr\u25FD(1f, 0f, 0f, 1f, -A_1.ᜑ(), 0f).ᜀ(A_2);
					num = 5;
					continue;
					IL_039B:
					A_5.\u1713().ᜀ(A_2);
					arrayList = new ArrayList();
					num = 6;
				}
			}
			IL_006E:
			return null;
			IL_0167:
			return null;
			IL_01BA:
			goto IL_0167;
		}
	}

	// Token: 0x060034B7 RID: 13495 RVA: 0x002B1340 File Offset: 0x002B0340
	public spr\u1B70 ᜀ(PointF[] A_0, int A_1, int A_2, float A_3, int A_4)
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
		spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, A_1, A_2, A_3);
		this.ᜀ(spr_u1B, A_4, null);
		return spr_u1B;
	}

	// Token: 0x060034B8 RID: 13496 RVA: 0x002B1394 File Offset: 0x002B0394
	public spr\u1B70 ᜀ(PointF[] A_0, float A_1, int A_2, sprᾣ A_3)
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
		spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, A_1);
		this.ᜀ(spr_u1B, A_2, A_3);
		return spr_u1B;
	}

	// Token: 0x060034B9 RID: 13497 RVA: 0x002B13E4 File Offset: 0x002B03E4
	public spr\u1B70 ᜀ(PointF[] A_0, int A_1, sprᾣ A_2)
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
		spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0);
		this.ᜀ(spr_u1B, A_1, A_2);
		return spr_u1B;
	}

	// Token: 0x060034BA RID: 13498 RVA: 0x002B1430 File Offset: 0x002B0430
	public spr\u1B70 ᜁ(RectangleF A_0, float A_1, float A_2, int A_3, sprᾣ A_4)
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
		spr\u1B70 spr_u1B = spr\u21B4.ᜁ(A_0, A_1, A_2);
		this.ᜀ(spr_u1B, A_3, A_4);
		return spr_u1B;
	}

	// Token: 0x060034BB RID: 13499 RVA: 0x002B1480 File Offset: 0x002B0480
	public spr\u1B70 ᜀ(RectangleF A_0, float A_1, float A_2, int A_3, sprᾣ A_4)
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
		spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, A_1, A_2);
		this.ᜀ(spr_u1B, A_3, A_4);
		return spr_u1B;
	}

	// Token: 0x060034BC RID: 13500 RVA: 0x002B14D0 File Offset: 0x002B04D0
	public spr\u1B70 ᜀ(RectangleF A_0, int A_1, sprᾣ A_2)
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
		spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0);
		this.ᜀ(spr_u1B, A_1, A_2);
		return spr_u1B;
	}

	// Token: 0x060034BD RID: 13501 RVA: 0x002B151C File Offset: 0x002B051C
	public spr\u1B70 ᜀ(int A_0, int A_1, sprᾣ A_2)
	{
		spr\u1B70 spr_u1B = (spr\u1B70)this.ᜀ().ᜀ(A_0);
		if (spr_u1B != null)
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
				spr_u1B = spr_u1B.ᜀ();
				this.ᜀ(spr_u1B, A_1, A_2);
				return spr_u1B;
			}
		}
		if (true)
		{
		}
		return null;
	}

	// Token: 0x060034BE RID: 13502 RVA: 0x002B1584 File Offset: 0x002B0584
	public spr\u1B70 ᜀ(int A_0, sprᾣ A_1)
	{
		Region region = (Region)this.ᜀ().ᜀ(A_0);
		if (region == null)
		{
			if (true)
			{
			}
		}
		else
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
				spr\u1B70 spr_u1B = spr\u2606.ᜀ(region);
				spr_u1B.ᜀ(this.ᜀ(A_1));
				return spr_u1B;
			}
			}
		}
		return null;
	}

	// Token: 0x060034BF RID: 13503 RVA: 0x002B15F0 File Offset: 0x002B05F0
	public spr\u1B70 ᜀ(PointF[] A_0, bool A_1, int A_2, sprᾣ A_3)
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
		spr\u1B70 spr_u1B = spr\u21B4.ᜀ(A_0, A_1);
		this.ᜀ(spr_u1B, A_2, A_3);
		return spr_u1B;
	}

	// Token: 0x060034C0 RID: 13504 RVA: 0x002B1640 File Offset: 0x002B0640
	public spr\u1B70 ᜀ(RectangleF[] A_0, int A_1, sprᾣ A_2)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006A:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_004D;
			}
			int num2;
			spr\u1B70 spr_u1B;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					goto IL_0068;
				case 1:
				{
					if (num2 >= A_0.Length)
					{
						num = 3;
						continue;
					}
					RectangleF rectangleF = A_0[num2];
					spr_u1B.ᜁ(spr\u1926.ᜀ(rectangleF));
					num2++;
					num = 2;
					continue;
				}
				case 2:
					goto IL_00AB;
				case 3:
					goto IL_0082;
				}
				goto IL_004D;
			}
			IL_0068:
			goto IL_006A;
			IL_0082:
			this.ᜀ(spr_u1B, A_1, A_2);
			return spr_u1B;
			IL_00AB:
			goto IL_006A;
			IL_004D:
			spr_u1B = new spr\u1B70();
			num2 = 0;
			if (true)
			{
			}
			num = 0;
			goto IL_002C;
		}
		}
	}

	// Token: 0x060034C1 RID: 13505 RVA: 0x002B1704 File Offset: 0x002B0704
	private void ᜀ(spr\u1B70 A_0, int A_1, sprᾣ A_2)
	{
		if (true)
		{
		}
		if (A_0 != null)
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
				A_0.ᜀ(this.ᜀ(A_1));
				A_0.ᜀ(this.ᜀ(A_2));
				return;
			}
		}
	}

	// Token: 0x060034C2 RID: 13506 RVA: 0x002B1760 File Offset: 0x002B0760
	private sprᤕ ᜀ(sprᾣ A_0)
	{
		if (A_0 != null)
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
				return A_0.ᜁ();
			}
		}
		return null;
	}

	// Token: 0x060034C3 RID: 13507 RVA: 0x002B17A8 File Offset: 0x002B07A8
	private spr\u23F1 ᜀ(int A_0)
	{
		if (A_0 != 2147483647)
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
				return (spr\u23F1)this.ᜀ().ᜀ(A_0);
			}
		}
		if (true)
		{
		}
		return null;
	}

	// Token: 0x040028BE RID: 10430
	public const int ᜀ = 2147483647;

	// Token: 0x040028BF RID: 10431
	private readonly sprᰅ ᜁ;

	// Token: 0x040028C0 RID: 10432
	private readonly float ᜂ = 1f;
}
