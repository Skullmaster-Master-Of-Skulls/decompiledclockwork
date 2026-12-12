using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;
using spr;

// Token: 0x02000497 RID: 1175
internal class spr\u23D0 : spr\u1924
{
	// Token: 0x06001FD1 RID: 8145 RVA: 0x0018FFB4 File Offset: 0x0018EFB4
	internal spr\u23D0(bool A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06001FD2 RID: 8146 RVA: 0x0018FFD0 File Offset: 0x0018EFD0
	internal spr\u17EA ᜁ()
	{
		switch (0)
		{
		default:
		{
			spr\u17EA spr_u17EA;
			for (;;)
			{
				this.ᜢ();
				$UNNAMED_TYPE$ $UNNAMED_TYPE$ = spr\u23D0.ᜀ(this.ᜆ(), !this.ᜃ());
				spr_u17EA = new spr\u17EA($UNNAMED_TYPE$);
				this.ᜀ();
				RectangleF rectangleF = RectangleF.Empty;
				if (true)
				{
				}
				int num = 3;
				for (;;)
				{
					IEnumerator enumerator;
					spr\u1DBB spr_u1DBB;
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
						try
						{
							num = 23;
							for (;;)
							{
								sprᠡ sprᠡ;
								float num2;
								RectangleF rectangleF4;
								float num3;
								switch (num)
								{
								case 0:
								{
									spr\u17EA spr_u17EA2 = (spr\u17EA)sprᠡ.ᜇ();
									num = 8;
									continue;
								}
								case 1:
									num = 3;
									continue;
								case 2:
								{
									if (!this.ᜃ())
									{
										num = 5;
										continue;
									}
									RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
									num = 14;
									continue;
								}
								case 3:
									goto IL_03DC;
								case 4:
								{
									spr\u17EA spr_u17EA2;
									spr_u17EA.ᜀ(spr_u17EA2);
									$UNNAMED_TYPE$.ᜀ(spr_u17EA2.ᜀ());
									num = 12;
									continue;
								}
								case 5:
								{
									RectangleF rectangleF3 = sprᠡ.ᜇ().ᜆ();
									num = 20;
									continue;
								}
								case 6:
									rectangleF4 = new RectangleF(rectangleF.Right, this.ᜆ().Top, num2, this.ᜆ().Height);
									goto IL_0296;
								case 8:
								{
									spr\u17EA spr_u17EA2;
									if ($UNNAMED_TYPE$.ᜁ() != spr_u17EA2.ᜀ().ᜁ())
									{
										num = 4;
										continue;
									}
									spr_u17EA.ᜀ(this.ᜀ(spr_u17EA2, $UNNAMED_TYPE$));
									num = 16;
									continue;
								}
								case 9:
									goto IL_0395;
								case 10:
									if (sprᠡ.ᜇ() is spr\u17EA)
									{
										num = 0;
										continue;
									}
									this.ᜀ(sprᠡ, spr_u17EA, $UNNAMED_TYPE$);
									num = 7;
									continue;
								case 11:
									if (num2 > 0f)
									{
										num = 17;
										continue;
									}
									goto IL_0395;
								case 13:
									if (!enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									sprᠡ = (sprᠡ)enumerator.Current;
									num = 21;
									continue;
								case 14:
								{
									RectangleF rectangleF2;
									num3 = rectangleF2.Left - rectangleF.Right;
									goto IL_0321;
								}
								case 15:
								{
									RectangleF rectangleF5;
									rectangleF4 = new RectangleF(rectangleF5.Left, rectangleF.Bottom, this.ᜆ().Width, num2);
									goto IL_0296;
								}
								case 17:
									num = 22;
									continue;
								case 18:
								{
									RectangleF rectangleF5 = this.ᜆ();
									num = 15;
									continue;
								}
								case 19:
									num = 2;
									continue;
								case 20:
								{
									RectangleF rectangleF3;
									num3 = rectangleF3.Top - rectangleF.Bottom;
									goto IL_0321;
								}
								case 21:
									if (rectangleF != RectangleF.Empty)
									{
										num = 19;
										continue;
									}
									goto IL_0395;
								case 22:
									if (!this.ᜃ())
									{
										num = 18;
										continue;
									}
									num = 6;
									continue;
								}
								IL_00FB:
								num = 13;
								continue;
								goto IL_00FB;
								IL_0296:
								RectangleF rectangleF6 = rectangleF4;
								$UNNAMED_TYPE$ $UNNAMED_TYPE$2 = spr\u23D0.ᜀ(rectangleF6, this.ᜃ());
								$UNNAMED_TYPE$2.ᜁ(true);
								$UNNAMED_TYPE$2.ᜀ(false);
								spr\u17EA spr_u17EA3 = new spr\u17EA($UNNAMED_TYPE$2);
								$UNNAMED_TYPE$.ᜀ($UNNAMED_TYPE$2);
								spr_u17EA.ᜀ(spr_u17EA3);
								num = 9;
								continue;
								IL_0321:
								num2 = num3;
								num = 11;
								continue;
								IL_0395:
								rectangleF = sprᠡ.ᜇ().ᜆ();
								num = 10;
							}
							IL_03DC:
							goto IL_048C;
						}
						finally
						{
							for (;;)
							{
								IL_03F6:
								IDisposable disposable;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_0433:
									disposable.Dispose();
									num = 0;
									break;
								default:
									if (false)
									{
									}
									disposable = enumerator as IDisposable;
									num = 1;
									break;
								}
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0443;
									case 1:
										if (disposable != null)
										{
											num = 2;
											continue;
										}
										goto IL_0445;
									case 2:
										goto IL_0431;
									}
									goto IL_03F6;
								}
								IL_0431:
								goto IL_0433;
							}
							IL_0443:
							IL_0445:;
						}
						goto IL_0446;
					case 2:
						spr_u1DBB = base.ᜀ(PageElementSortDimensionEnum.Left, false);
						goto IL_0472;
					case 3:
						if (!this.ᜃ())
						{
							num = 0;
							continue;
						}
						goto IL_0446;
					case 4:
						spr_u1DBB = base.ᜀ(PageElementSortDimensionEnum.Top, false);
						goto IL_0472;
					}
					break;
					IL_0446:
					num = 2;
					continue;
					IL_0472:
					spr\u1DBB spr_u1DBB2 = spr_u1DBB;
					enumerator = spr_u1DBB2.ᜎ();
					num = 1;
				}
			}
			IL_048C:
			spr_u17EA.ᜅ(base.ᜦ());
			return spr_u17EA;
		}
		}
	}

	// Token: 0x06001FD3 RID: 8147 RVA: 0x0019049C File Offset: 0x0018F49C
	private spr\u17EA ᜀ(spr\u17EA A_0, $UNNAMED_TYPE$ A_1)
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
		$UNNAMED_TYPE$ $UNNAMED_TYPE$ = spr\u23D0.ᜀ(A_0.ᜆ(), this.ᜃ());
		$UNNAMED_TYPE$.ᜀ(false);
		spr\u17EA spr_u17EA = new spr\u17EA($UNNAMED_TYPE$);
		A_1.ᜀ($UNNAMED_TYPE$);
		spr_u17EA.ᜀ(A_0);
		$UNNAMED_TYPE$.ᜀ(A_0.ᜀ());
		return spr_u17EA;
	}

	// Token: 0x06001FD4 RID: 8148 RVA: 0x00190514 File Offset: 0x0018F514
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				int num = 11;
				for (;;)
				{
					sprᠡ sprᠡ;
					spr\u1DBB spr_u1DBB;
					spr\u1924 spr_u;
					spr\u1DBB spr_u1DBB2;
					switch (num)
					{
					case 0:
						num = 14;
						continue;
					case 1:
						if (!(sprᠡ.ᜇ() is spr\u17EA))
						{
							num = 4;
							continue;
						}
						break;
					case 2:
					{
						IEnumerator enumerator2 = spr_u1DBB.ᜎ();
						num = 6;
						continue;
					}
					case 3:
						if (!this.ᜃ())
						{
							num = 8;
							continue;
						}
						num = 13;
						continue;
					case 4:
						num = 3;
						continue;
					case 5:
						goto IL_0241;
					case 6:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_01D7;
								case 3:
									num = 1;
									continue;
								case 4:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
									spr_u.ᜀ(sprᠡ2.ᜇ());
									sprᠡ2.ᜆ();
									num = 0;
									continue;
								}
								}
								IL_01B1:
								num = 4;
								continue;
								goto IL_01B1;
							}
							IL_01D7:
							break;
						}
						finally
						{
							for (;;)
							{
								IL_01F1:
								IDisposable disposable;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_022E:
									disposable.Dispose();
									num = 1;
									break;
								default:
								{
									if (false)
									{
									}
									IEnumerator enumerator2;
									disposable = enumerator2 as IDisposable;
									num = 0;
									break;
								}
								}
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
										goto IL_0240;
									case 1:
										goto IL_023E;
									case 2:
										goto IL_022C;
									}
									goto IL_01F1;
								}
								IL_022C:
								goto IL_022E;
							}
							IL_023E:
							IL_0240:;
						}
						goto IL_0241;
					case 7:
						if (!spr_u1DBB.ᜇ())
						{
							num = 5;
							continue;
						}
						break;
					case 8:
						num = 10;
						continue;
					case 9:
						if (spr_u != null)
						{
							num = 2;
							continue;
						}
						break;
					case 10:
						spr_u1DBB2 = base.ᜆ(sprᠡ, 0f, 0.5f);
						goto IL_00EB;
					case 12:
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						sprᠡ = (sprᠡ)enumerator.Current;
						num = 1;
						continue;
					case 13:
						spr_u1DBB2 = base.ᜅ(sprᠡ, 0.5f, 0f);
						goto IL_00EB;
					case 14:
						goto IL_029E;
					}
					IL_00C2:
					num = 12;
					continue;
					goto IL_00C2;
					IL_00EB:
					spr_u1DBB = spr_u1DBB2;
					spr_u1DBB.ᜁ(spr\u23D0.ᜀ(sprᠡ, this.ᜃ(), spr_u1DBB));
					num = 7;
					continue;
					IL_0241:
					spr_u = sprᠡ.ᜇ() as spr\u1924;
					num = 9;
				}
				IL_029E:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_02E6;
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
							goto IL_02E8;
						}
						break;
					}
				}
				IL_02E6:
				IL_02E8:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06001FD5 RID: 8149 RVA: 0x00190850 File Offset: 0x0018F850
	private static spr\u1DBB ᜀ(sprᠡ A_0, bool A_1, spr\u1DBB A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u1DBB spr_u1DBB = new spr\u1DBB();
			IEnumerator enumerator = A_2.ᜎ();
			try
			{
				int num = 7;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num)
					{
					case 0:
						if (flag)
						{
							num = 6;
							continue;
						}
						break;
					case 1:
					{
						sprᠡ sprᠡ;
						flag2 = spr\u2499.ᜋ(sprᠡ.ᜇ(), A_0.ᜇ());
						goto IL_00D3;
					}
					case 2:
						num = 10;
						continue;
					case 3:
						num = 5;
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
						flag2 = spr\u2499.ᜊ(sprᠡ.ᜇ(), A_0.ᜇ());
						goto IL_00D3;
					}
					case 6:
					{
						sprᠡ sprᠡ;
						spr_u1DBB.ᜄ(sprᠡ);
						num = 8;
						continue;
					}
					case 9:
						if (!A_1)
						{
							num = 3;
							continue;
						}
						num = 1;
						continue;
					case 10:
						goto IL_011C;
					}
					IL_0079:
					num = 4;
					continue;
					goto IL_0079;
					IL_00D3:
					flag = flag2;
					num = 0;
				}
				IL_011C:;
			}
			finally
			{
				for (;;)
				{
					IL_0133:
					int num;
					IDisposable disposable;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_016F:
						disposable.Dispose();
						num = 0;
						break;
					default:
						if (false)
						{
						}
						disposable = enumerator as IDisposable;
						num = 2;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_017F;
						case 1:
							goto IL_016D;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_0181;
						}
						goto IL_0133;
					}
					IL_016D:
					goto IL_016F;
				}
				IL_017F:
				IL_0181:;
			}
			if (true)
			{
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001FD6 RID: 8150 RVA: 0x00190A10 File Offset: 0x0018FA10
	private RectangleF ᜀ(RectangleF A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return A_0;
					case 1:
						return A_0;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						}
						if (true)
						{
						}
						if (false)
						{
						}
						A_0.Height = this.ᜆ().Height;
						A_0.Location = new PointF(A_0.Location.X, this.ᜆ().Location.Y);
						num = 1;
						continue;
					}
					if (this.ᜃ())
					{
						num = 3;
					}
					else
					{
						A_0.Width = this.ᜆ().Width;
						A_0.Location = new PointF(this.ᜆ().Location.X, A_0.Location.Y);
						num = 0;
					}
				}
			}
			return A_0;
		}
	}

	// Token: 0x06001FD7 RID: 8151 RVA: 0x00190B3C File Offset: 0x0018FB3C
	private void ᜀ(sprឫ A_0, spr\u1924 A_1)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList = sprṣ.ᜀ(A_0, false);
			spr᮱ spr᮱ = new spr᮱();
			IEnumerator enumerator = arrayList.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 1:
						num = 4;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						sprឫ sprឫ = (sprឫ)enumerator.Current;
						spr᮱.ᜀ(sprឫ);
						goto IL_0190;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0190;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 4:
						goto IL_01A4;
					}
					IL_015E:
					num = 2;
					continue;
					goto IL_015E;
					IL_0190:
					num = 0;
				}
				IL_01A4:
				goto IL_00F4;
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
							goto IL_01F1;
						case 1:
							goto IL_01EF;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_01EF:
				IL_01F1:;
			}
			return;
			for (;;)
			{
				IL_00F4:
				sprᨸ sprᨸ = new sprᨸ(spr᮱);
				spr᮱.ᜀ(sprᨸ.ᜇ());
				spr\u2236.ᜂ(spr᮱);
				IEnumerator enumerator2 = spr᮱.GetEnumerator();
				try
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
						{
							if (!enumerator2.MoveNext())
							{
								num = 4;
								continue;
							}
							sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
							A_1.ᜀ(sprᠡ.ᜇ());
							num = 2;
							continue;
						}
						case 2:
							goto IL_0059;
						case 3:
							goto IL_00A6;
						case 4:
							num = 3;
							continue;
						}
						goto IL_004F;
						IL_0059:
						num = 1;
						continue;
						IL_004F:
						if (true)
						{
						}
						goto IL_0059;
					}
					IL_00A6:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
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
								goto IL_00F3;
							case 1:
								goto IL_00F1;
							case 2:
								disposable2.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_00F1:
					IL_00F3:;
				}
			}
			return;
		}
		}
	}

	// Token: 0x06001FD8 RID: 8152 RVA: 0x00190D64 File Offset: 0x0018FD64
	private static float ᜀ(RectangleF A_0, RectangleF A_1)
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
		return RectangleF.Intersect(A_0, new RectangleF(A_1.X, A_0.Y, A_1.Width, A_0.Height)).Width;
	}

	// Token: 0x06001FD9 RID: 8153 RVA: 0x00190DD0 File Offset: 0x0018FDD0
	private void ᜀ(sprᠡ A_0, spr\u17EA A_1, $UNNAMED_TYPE$ A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			spr\u17EA spr_u17EA;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.ᜇ() is sprឫ)
					{
						num = 11;
						continue;
					}
					num = 3;
					continue;
				case 1:
					try
					{
						num = 3;
						for (;;)
						{
							IEnumerator enumerator;
							switch (num)
							{
							case 0:
								goto IL_025D;
							case 1:
								num = 0;
								continue;
							case 2:
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto IL_01EE;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_01EE;
								default:
									if (false)
									{
									}
									break;
								}
								break;
							}
							goto IL_01EC;
							IL_01EE:
							sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
							this.ᜂ.ᜀ(sprᠡ.ᜇ());
							num = 4;
							continue;
							IL_0234:
							num = 2;
							continue;
							IL_01EC:
							goto IL_0234;
						}
						IL_025D:
						return;
					}
					finally
					{
						for (;;)
						{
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
									goto IL_02AA;
								case 1:
									disposable.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_02A8;
								}
								break;
							}
						}
						IL_02A8:
						IL_02AA:;
					}
					goto Block_6;
				case 2:
					goto IL_01C0;
				case 3:
					if (A_0.ᜇ() is spr\u23D0)
					{
						num = 10;
						continue;
					}
					spr_u17EA.ᜀ(A_0.ᜇ());
					num = 2;
					continue;
				case 4:
					if (A_0.ᜇ() is sprឫ)
					{
						num = 7;
						continue;
					}
					goto IL_00B3;
				case 6:
					num = 4;
					continue;
				case 7:
				{
					float num2 = spr\u23D0.ᜀ(this.ᜂ.ᜆ(), A_0.ᜇ().ᜆ());
					num = 8;
					continue;
				}
				case 8:
				{
					float num2;
					if (num2 > 1f)
					{
						num = 13;
						continue;
					}
					goto IL_00B3;
				}
				case 9:
					goto IL_02AB;
				case 10:
				{
					spr\u23D0 spr_u23D = new spr\u23D0(true);
					spr_u23D.ᜅ(A_0.ᜇ().ᜦ());
					IEnumerator enumerator2 = A_0.ᜇ().GetEnumerator();
					num = 9;
					continue;
				}
				case 11:
					goto IL_03DE;
				case 12:
					goto IL_0401;
				case 13:
				{
					IEnumerator enumerator = A_0.ᜇ().GetEnumerator();
					num = 1;
					continue;
				}
				}
				if (this.ᜂ != null)
				{
					num = 6;
					continue;
				}
				IL_00B3:
				if (true)
				{
				}
				RectangleF rectangleF = this.ᜀ(A_0.ᜇ().ᜆ());
				$UNNAMED_TYPE$ $UNNAMED_TYPE$ = spr\u23D0.ᜀ(rectangleF, this.ᜃ());
				$UNNAMED_TYPE$.ᜀ(false);
				spr_u17EA = new spr\u17EA($UNNAMED_TYPE$);
				A_2.ᜀ($UNNAMED_TYPE$);
				num = 0;
				continue;
				IL_03DE:
				sprឫ sprឫ = (sprឫ)A_0.ᜇ();
				this.ᜀ(sprឫ, spr_u17EA);
				num = 12;
				continue;
				Block_6:
				try
				{
					IL_02AB:
					num = 2;
					for (;;)
					{
						spr\u23D0 spr_u23D;
						switch (num)
						{
						case 0:
							goto IL_0315;
						case 1:
						{
							sprឫ sprឫ2;
							if (sprឫ2 != null)
							{
								num = 3;
								continue;
							}
							sprᠡ sprᠡ2;
							spr_u23D.ᜀ(sprᠡ2.ᜇ());
							num = 8;
							continue;
						}
						case 3:
						{
							sprឫ sprឫ2;
							this.ᜀ(sprឫ2, spr_u23D);
							num = 0;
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
							sprឫ sprឫ2 = sprᠡ2.ᜇ() as sprឫ;
							num = 1;
							continue;
						}
						case 5:
							goto IL_0390;
						case 6:
							num = 5;
							continue;
						case 8:
							goto IL_0315;
						}
						IL_02F8:
						num = 4;
						continue;
						goto IL_02F8;
						IL_0315:
						spr_u17EA.ᜀ(spr_u23D);
						num = 7;
					}
					IL_0390:
					break;
				}
				finally
				{
					for (;;)
					{
						IEnumerator enumerator2;
						IDisposable disposable2 = enumerator2 as IDisposable;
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
								goto IL_03DD;
							case 1:
								goto IL_03DB;
							case 2:
								disposable2.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_03DB:
					IL_03DD:;
				}
				goto IL_03DE;
			}
			IL_01C0:
			IL_0401:
			A_1.ᜀ(spr_u17EA);
			this.ᜂ = spr_u17EA;
			return;
		}
		}
	}

	// Token: 0x06001FDA RID: 8154 RVA: 0x00191240 File Offset: 0x00190240
	private static $UNNAMED_TYPE$ ᜀ(RectangleF A_0, bool A_1)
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
		spr\u259F[] array = new spr\u20DF(A_0).ᜋ();
		return new $UNNAMED_TYPE$(array[3], array[0], array[1], array[2], A_1);
	}

	// Token: 0x06001FDB RID: 8155 RVA: 0x0019129C File Offset: 0x0019029C
	internal bool ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06001FDC RID: 8156 RVA: 0x001912E0 File Offset: 0x001902E0
	internal override void ᜀ(spr\u250B A_0)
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
		base.ᜀ(A_0);
		spr\u20CF.ᜀ(A_0, this.ᜆ(), spr\u20CF.ᜄ);
	}

	// Token: 0x06001FDD RID: 8157 RVA: 0x00191334 File Offset: 0x00190334
	internal new bool ᜇ()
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
				int num = 1;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						goto IL_0159;
					case 1:
						if (this.ᜃ())
						{
							num = 0;
							continue;
						}
						return flag;
					case 2:
						try
						{
							num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0106;
								case 1:
									goto IL_0104;
								case 2:
									goto IL_0112;
								case 3:
								{
									sprᠡ sprᠡ;
									if (spr\u2499.ᜁ(sprᠡ.ᜇ()) < 1.3f)
									{
										num = 5;
										continue;
									}
									goto IL_00A5;
								}
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num = 3;
									continue;
								}
								case 5:
									flag = true;
									num = 1;
									continue;
								}
								goto IL_0087;
								IL_00A5:
								num = 4;
								continue;
								IL_0087:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_0104:
									break;
								default:
									if (false)
									{
									}
									goto IL_00A5;
								}
								IL_0106:
								num = 2;
							}
							IL_0112:
							return flag;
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
										goto IL_0158;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0156;
									}
									break;
								}
							}
							IL_0156:
							IL_0158:;
						}
						goto IL_0159;
					}
					break;
					IL_0159:
					enumerator = this.GetEnumerator();
					num = 2;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001FDE RID: 8158 RVA: 0x001914C4 File Offset: 0x001904C4
	internal bool ᜄ()
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = true;
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						goto IL_0153;
					case 1:
						return flag;
					case 2:
						if (this.ᜃ())
						{
							num = 0;
							continue;
						}
						flag = false;
						num = 1;
						continue;
					case 3:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									sprᠡ sprᠡ;
									if (spr\u2499.ᜁ(sprᠡ.ᜇ()) > 1.3f)
									{
										num = 4;
										continue;
									}
									goto IL_00D1;
								}
								case 1:
									goto IL_010C;
								case 2:
									goto IL_0100;
								case 4:
									flag = false;
									num = 6;
									continue;
								case 5:
								{
									if (!enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num = 0;
									continue;
								}
								case 6:
									goto IL_00FE;
								}
								goto IL_0081;
								IL_00D1:
								num = 5;
								continue;
								IL_0081:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_00FE:
									break;
								default:
									if (false)
									{
									}
									goto IL_00D1;
								}
								IL_0100:
								num = 1;
							}
							IL_010C:
							return flag;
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
										goto IL_0150;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_0152;
									}
									break;
								}
							}
							IL_0150:
							IL_0152:;
						}
						goto IL_0153;
					}
					break;
					IL_0153:
					enumerator = this.GetEnumerator();
					num = 3;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001FDF RID: 8159 RVA: 0x00191668 File Offset: 0x00190668
	internal spr᮱ ᜌ()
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
		return this.ᜃ;
	}

	// Token: 0x06001FE0 RID: 8160 RVA: 0x001916AC File Offset: 0x001906AC
	internal void ᜀ(spr᮱ A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x04001B6C RID: 7020
	private new const float ᜀ = 1.3f;

	// Token: 0x04001B6D RID: 7021
	private new bool ᜁ;

	// Token: 0x04001B6E RID: 7022
	private new spr\u17EA ᜂ;

	// Token: 0x04001B6F RID: 7023
	private new spr᮱ ᜃ;
}
