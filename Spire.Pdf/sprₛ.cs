using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Analysis;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;
using spr;

// Token: 0x02000B19 RID: 2841
internal class spr\u209B : sprᯊ
{
	// Token: 0x060058F7 RID: 22775 RVA: 0x00479034 File Offset: 0x00478034
	internal spr\u209B(sprᯊ A_0, sprḎ A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060058F8 RID: 22776 RVA: 0x00479054 File Offset: 0x00478054
	internal spr\u209B(sprḎ A_0)
		: base(new spr\u1CCB(A_0), A_0)
	{
	}

	// Token: 0x060058F9 RID: 22777 RVA: 0x0047907C File Offset: 0x0047807C
	internal override bool ᜀ(sprἂ A_0)
	{
		bool flag;
		for (;;)
		{
			for (;;)
			{
				flag = false;
				spr\u17EA spr_u17EA = A_0 as spr\u17EA;
				this.ᜁ = TableCreationStatusType.None;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00C0;
					case 1:
						goto IL_00BE;
					case 2:
						if (spr_u17EA != null)
						{
							num = 5;
							continue;
						}
						goto IL_00C0;
					case 3:
						sprᯊ.ᜀ(A_0, this.ᜁ);
						num = 1;
						continue;
					case 4:
						if (!flag)
						{
							num = 8;
							continue;
						}
						if (true)
						{
						}
						num = 7;
						continue;
					case 5:
						flag = this.ᜇ(spr_u17EA);
						num = 0;
						continue;
					case 6:
						goto IL_0086;
					case 7:
						if (A_0.ᜦ() != null)
						{
							num = 3;
							continue;
						}
						goto IL_00DB;
					case 8:
						flag = base.ᜀ(A_0);
						num = 6;
						continue;
					}
					break;
					IL_00C0:
					num = 4;
				}
			}
			IL_00DB:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_00F1;
			}
			IL_0086:
			IL_00BE:
			goto IL_00DB;
		}
		IL_00F1:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x060058FA RID: 22778 RVA: 0x00479184 File Offset: 0x00478184
	private bool ᜇ(spr\u17EA A_0)
	{
		bool flag;
		for (;;)
		{
			A_0.ᜢ();
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0060;
				case 1:
					flag = this.ᜆ(A_0);
					num = 2;
					continue;
				case 2:
					return flag;
				case 3:
					if (true)
					{
					}
					if (A_0.ᜀ().ᜉ() != 0)
					{
						num = 1;
						continue;
					}
					flag = this.ᜄ(A_0);
					num = 0;
					continue;
				}
				break;
			}
		}
		IL_0060:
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
		return flag;
	}

	// Token: 0x060058FB RID: 22779 RVA: 0x00479228 File Offset: 0x00478228
	private bool ᜆ(spr\u17EA A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				IL_0063:
				flag = true;
				this.ᜀ(this.ᜁ(A_0), this.ᜀ(A_0), this.ᜃ(A_0));
				for (;;)
				{
					IL_0080:
					int num = 11;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							if (A_0.ᜀ().ᜁ())
							{
								num = 8;
								continue;
							}
							this.ᜀ(A_0.ᜀ().ᜀ(0).ᜅ()
								.Height);
							int num2 = 0;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0080;
							default:
								if (false)
								{
								}
								num = 12;
								continue;
							}
							break;
						}
						case 1:
						{
							int num2;
							if (num2 >= A_0.ᜀ().ᜉ())
							{
								num = 15;
								continue;
							}
							this.ᜀ(A_0.ᜀ().ᜀ(num2).ᜅ()
								.Width, A_0.ᜀ().ᜀ(num2).ᜀ());
							flag &= this.ᜇ((spr\u17EA)A_0.ᜀ().ᜀ(num2).ᜃ());
							this.ᜀ();
							num = 2;
							continue;
						}
						case 2:
							if (flag)
							{
								num = 17;
								continue;
							}
							goto IL_01E7;
						case 3:
						{
							int num3;
							if (num3 >= A_0.ᜀ().ᜉ())
							{
								num = 18;
								continue;
							}
							this.ᜀ(A_0.ᜀ().ᜀ(num3).ᜅ()
								.Height);
							this.ᜀ(A_0.ᜀ().ᜀ(num3).ᜅ()
								.Width, A_0.ᜀ().ᜀ(num3).ᜀ());
							flag &= this.ᜇ((spr\u17EA)A_0.ᜀ().ᜀ(num3).ᜃ());
							this.ᜀ();
							this.ᜁ();
							num = 10;
							continue;
						}
						case 4:
						{
							int num3;
							num3++;
							num = 14;
							continue;
						}
						case 5:
							goto IL_0143;
						case 6:
							goto IL_0248;
						case 7:
							goto IL_012B;
						case 8:
						{
							int num3 = 0;
							num = 6;
							continue;
						}
						case 9:
							goto IL_022E;
						case 10:
							if (flag)
							{
								num = 4;
								continue;
							}
							goto IL_031C;
						case 11:
							if (this.ᜂ(A_0))
							{
								num = 13;
								continue;
							}
							num = 0;
							continue;
						case 12:
							goto IL_0143;
						case 13:
							flag = this.ᜅ(A_0);
							num = 9;
							continue;
						case 14:
							goto IL_0248;
						case 15:
							goto IL_01E7;
						case 16:
							goto IL_01F9;
						case 17:
						{
							int num2;
							num2++;
							num = 5;
							continue;
						}
						case 18:
							num = 7;
							continue;
						}
						goto IL_0063;
						IL_0143:
						num = 1;
						continue;
						IL_01E7:
						this.ᜁ();
						num = 16;
						continue;
						IL_0248:
						if (true)
						{
						}
						num = 3;
					}
				}
			}
			IL_012B:
			IL_01F9:
			IL_022E:
			IL_031C:
			this.ᜂ();
			return flag;
		}
		}
	}

	// Token: 0x060058FC RID: 22780 RVA: 0x00479558 File Offset: 0x00478558
	private bool ᜅ(spr\u17EA A_0)
	{
		bool flag;
		for (;;)
		{
			flag = true;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.ᜀ().ᜁ())
					{
						num = 2;
						continue;
					}
					flag = this.ᜀ(A_0, flag);
					num = 3;
					continue;
				case 1:
					return flag;
				case 2:
					flag = this.ᜁ(A_0, flag);
					if (true)
					{
					}
					num = 1;
					continue;
				case 3:
					goto IL_0054;
				}
				break;
			}
		}
		IL_0054:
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
		return flag;
	}

	// Token: 0x060058FD RID: 22781 RVA: 0x004795F4 File Offset: 0x004785F4
	private new bool ᜁ(spr\u17EA A_0, bool A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 10;
						continue;
					case 1:
						num++;
						num2 = 12;
						continue;
					case 2:
						if (num >= A_0.ᜀ().ᜉ())
						{
							num2 = 3;
							continue;
						}
						this.ᜀ(A_0.ᜀ().ᜀ(num).ᜅ()
							.Height);
						num2 = 7;
						continue;
					case 3:
						return A_1;
					case 4:
					{
						int num3 = 0;
						num2 = 13;
						continue;
					}
					case 5:
						if (A_1)
						{
							num2 = 1;
							continue;
						}
						return A_1;
					case 6:
						if (A_1)
						{
							num2 = 14;
							continue;
						}
						goto IL_0067;
					case 7:
						if (A_0.ᜀ().ᜀ(num).ᜉ() != 0)
						{
							num2 = 4;
							continue;
						}
						this.ᜀ(A_0.ᜀ().ᜀ(num).ᜅ()
							.Width, A_0.ᜀ().ᜀ(num).ᜀ());
						A_1 &= this.ᜄ((spr\u17EA)A_0.ᜀ().ᜀ(num).ᜃ());
						this.ᜀ();
						num2 = 11;
						continue;
					case 8:
						goto IL_0254;
					case 9:
						goto IL_017E;
					case 10:
						goto IL_0067;
					case 11:
						goto IL_0067;
					case 12:
						goto IL_017E;
					case 13:
						goto IL_0254;
					case 14:
					{
						int num3;
						num3++;
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					case 15:
					{
						int num3;
						if (num3 >= A_0.ᜀ().ᜀ(num).ᜉ())
						{
							num2 = 0;
							continue;
						}
						this.ᜀ(A_0.ᜀ().ᜀ(num).ᜀ(num3)
							.ᜅ()
							.Width, A_0.ᜀ().ᜀ(num).ᜀ(num3)
							.ᜀ());
						A_1 &= this.ᜄ((spr\u17EA)A_0.ᜀ().ᜀ(num).ᜀ(num3)
							.ᜃ());
						this.ᜀ();
						num2 = 6;
						continue;
					}
					}
					break;
					IL_0067:
					this.ᜁ();
					num2 = 5;
					continue;
					IL_017E:
					num2 = 2;
					continue;
					IL_0254:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return A_1;
					default:
						if (false)
						{
						}
						num2 = 15;
						break;
					}
				}
			}
			return A_1;
		}
	}

	// Token: 0x060058FE RID: 22782 RVA: 0x004798A8 File Offset: 0x004788A8
	private new bool ᜀ(spr\u17EA A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 25;
			for (;;)
			{
				float num4;
				sprἂ sprἂ;
				int num5;
				float num6;
				$UNNAMED_TYPE$ $UNNAMED_TYPE$2;
				float num7;
				RectangleF rectangleF2;
				switch (num)
				{
				case 0:
					if (A_1)
					{
						num = 1;
						continue;
					}
					goto IL_0288;
				case 1:
				{
					int num2;
					num2++;
					num = 47;
					continue;
				}
				case 2:
					return A_1;
				case 3:
					goto IL_0686;
				case 4:
				{
					$UNNAMED_TYPE$ $UNNAMED_TYPE$;
					RectangleF rectangleF = $UNNAMED_TYPE$.ᜅ();
					num = 34;
					continue;
				}
				case 5:
				{
					int num3;
					if (num3 >= A_0.ᜀ().ᜀ(0).ᜉ())
					{
						num = 15;
						continue;
					}
					this.ᜀ(A_0.ᜀ().ᜀ(0).ᜀ(num3)
						.ᜅ()
						.Height);
					int num2 = 0;
					num = 28;
					continue;
				}
				case 6:
					this.ᜀ(num4, true);
					this.ᜁ.ᜄ().ᜀ(sprᯊ.ᜀ());
					this.ᜀ();
					num = 33;
					continue;
				case 7:
					goto IL_0665;
				case 8:
					num = 51;
					continue;
				case 9:
					if (!(sprἂ is spr\u17EA))
					{
						num = 18;
						continue;
					}
					goto IL_06D4;
				case 10:
					goto IL_0665;
				case 11:
					if (num5 + 1 != A_0.ᜀ().ᜉ())
					{
						num = 31;
						continue;
					}
					goto IL_02B1;
				case 12:
					num5++;
					num = 16;
					continue;
				case 13:
					goto IL_06F8;
				case 14:
					goto IL_06D4;
				case 15:
					num = 2;
					continue;
				case 16:
					goto IL_06F8;
				case 17:
					if (num6 > num4)
					{
						num = 38;
						continue;
					}
					num4 -= num6;
					num = 35;
					continue;
				case 18:
					sprἂ = sprἂ.ᜦ();
					num = 7;
					continue;
				case 19:
					goto IL_0374;
				case 20:
				{
					int num2;
					int num3;
					this.ᜀ(A_0.ᜀ().ᜀ(num2).ᜀ(num3)
						.ᜅ()
						.Width, A_0.ᜀ().ᜀ(num2).ᜀ(num3)
						.ᜀ());
					A_1 &= this.ᜄ((spr\u17EA)A_0.ᜀ().ᜀ(num2).ᜀ(num3)
						.ᜃ());
					num = 45;
					continue;
				}
				case 21:
					if (A_1)
					{
						num = 12;
						continue;
					}
					goto IL_02C8;
				case 22:
					goto IL_02B1;
				case 23:
					return A_1;
				case 24:
					num = 17;
					continue;
				case 26:
				{
					$UNNAMED_TYPE$ $UNNAMED_TYPE$;
					num6 = $UNNAMED_TYPE$.ᜅ().Width - 1f;
					num = 22;
					continue;
				}
				case 27:
					if (num5 >= A_0.ᜀ().ᜉ())
					{
						num = 50;
						continue;
					}
					num = 32;
					continue;
				case 28:
					goto IL_015F;
				case 29:
					if ($UNNAMED_TYPE$2.ᜂ())
					{
						num = 24;
						continue;
					}
					num6 = 4f;
					num = 11;
					continue;
				case 30:
					goto IL_0686;
				case 31:
				{
					$UNNAMED_TYPE$ $UNNAMED_TYPE$ = A_0.ᜀ().ᜀ(num5 + 1);
					num = 54;
					continue;
				}
				case 32:
					if (num5 == 0)
					{
						num = 49;
						continue;
					}
					goto IL_061C;
				case 33:
					goto IL_061C;
				case 34:
				{
					RectangleF rectangleF;
					if (rectangleF.Width > num6)
					{
						num = 26;
						continue;
					}
					goto IL_02B1;
				}
				case 35:
					goto IL_0686;
				case 36:
					if (sprἂ == null)
					{
						num = 8;
						continue;
					}
					goto IL_013E;
				case 37:
					goto IL_0374;
				case 38:
					num4 = 1f;
					num = 3;
					continue;
				case 39:
					if (A_1)
					{
						num = 52;
						continue;
					}
					return A_1;
				case 40:
					if (num4 > 1f)
					{
						num = 6;
						continue;
					}
					goto IL_061C;
				case 41:
				{
					int num2;
					if (num2 >= A_0.ᜀ().ᜉ())
					{
						num = 42;
						continue;
					}
					num = 48;
					continue;
				}
				case 42:
					goto IL_0288;
				case 43:
					if (sprἂ == null)
					{
						num = 14;
						continue;
					}
					num = 9;
					continue;
				case 44:
				{
					int num3 = 0;
					num = 37;
					continue;
				}
				case 45:
					goto IL_034E;
				case 46:
					goto IL_034E;
				case 47:
					goto IL_015F;
				case 48:
				{
					int num2;
					int num3;
					if (num3 < A_0.ᜀ().ᜀ(num2).ᜉ())
					{
						num = 20;
						continue;
					}
					this.ᜀ(A_0.ᜀ().ᜀ(num2).ᜅ()
						.Width, A_0.ᜀ().ᜀ(num2).ᜀ());
					A_1 &= this.ᜄ((spr\u17EA)A_0.ᜀ().ᜀ(num2).ᜃ());
					num = 46;
					continue;
				}
				case 49:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013E;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						sprἂ = A_0.ᜦ();
						num = 10;
						continue;
					}
					break;
				case 50:
					goto IL_02C8;
				case 51:
					num7 = (float)this.ᜁ.ᜃ().ᜇ().ᜂ(FormatAttributeEnum.LeftMargin);
					goto IL_05A7;
				case 52:
				{
					int num3;
					num3++;
					num = 19;
					continue;
				}
				case 53:
					num7 = rectangleF2.Left;
					goto IL_05A7;
				case 54:
				{
					$UNNAMED_TYPE$ $UNNAMED_TYPE$;
					if ($UNNAMED_TYPE$.ᜂ())
					{
						num = 4;
						continue;
					}
					goto IL_02B1;
				}
				}
				if (A_0.ᜀ().ᜀ(0).ᜉ() != 0)
				{
					num = 44;
					continue;
				}
				this.ᜀ(A_0.ᜀ().ᜅ().Height);
				num6 = 0f;
				num5 = 0;
				num = 13;
				continue;
				IL_013E:
				rectangleF2 = sprἂ.ᜆ();
				num = 53;
				continue;
				IL_015F:
				num = 41;
				continue;
				IL_0288:
				this.ᜁ();
				num = 39;
				continue;
				IL_02B1:
				num4 += num6;
				num = 30;
				continue;
				IL_02C8:
				this.ᜁ();
				num = 23;
				continue;
				IL_034E:
				this.ᜀ();
				num = 0;
				continue;
				IL_0374:
				num = 5;
				continue;
				IL_05A7:
				float num8 = num7;
				num4 = A_0.ᜆ().Left - num8;
				num = 40;
				continue;
				IL_061C:
				$UNNAMED_TYPE$2 = A_0.ᜀ().ᜀ(num5);
				num4 = $UNNAMED_TYPE$2.ᜅ().Width;
				num = 29;
				continue;
				IL_0665:
				num = 43;
				continue;
				IL_0686:
				this.ᜀ(num4, $UNNAMED_TYPE$2.ᜀ());
				A_1 &= this.ᜄ((spr\u17EA)$UNNAMED_TYPE$2.ᜃ());
				this.ᜀ();
				num = 21;
				continue;
				IL_06D4:
				num = 36;
				continue;
				IL_06F8:
				num = 27;
			}
			return A_1;
		}
		}
	}

	// Token: 0x060058FF RID: 22783 RVA: 0x0047A028 File Offset: 0x00479028
	private bool ᜄ(spr\u17EA A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				bool flag2 = this.ᜁ != TableCreationStatusType.Cell;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_03EB;
					case 1:
						goto IL_0380;
					case 2:
						try
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 2:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									flag = base.ᜀ(sprᠡ.ᜇ());
									num2 = 1;
									continue;
								}
								case 3:
									num2 = 4;
									continue;
								case 4:
									goto IL_0113;
								}
								IL_00C6:
								num2 = 2;
								continue;
								goto IL_00C6;
							}
							IL_0113:
							goto IL_03EB;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_015E;
									case 2:
										if (disposable != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_0160;
									}
									break;
								}
							}
							IL_015E:
							IL_0160:;
						}
						goto IL_0161;
					case 3:
						if (A_0.\u171A() != 0)
						{
							num2 = 6;
							continue;
						}
						flag = true;
						if (true)
						{
						}
						num2 = 16;
						continue;
					case 4:
						if (flag2)
						{
							num2 = 1;
							continue;
						}
						goto IL_0161;
					case 5:
						num2 = 9;
						continue;
					case 6:
					{
						spr\u23D0 spr_u23D = A_0.ᜀ(0).ᜀ(0) as spr\u23D0;
						num2 = 12;
						continue;
					}
					case 7:
						if (A_0.ᜀ().ᜉ() != 0)
						{
							num2 = 10;
							continue;
						}
						num2 = 4;
						continue;
					case 8:
						return flag;
					case 9:
					{
						spr\u23D0 spr_u23D;
						if (!spr_u23D.ᜟ())
						{
							num2 = 14;
							continue;
						}
						this.ᜁ.ᜄ().ᜀ(sprᯊ.ᜀ());
						flag = true;
						num2 = 0;
						continue;
					}
					case 10:
						goto IL_0099;
					case 11:
						try
						{
							num2 = 5;
							for (;;)
							{
								spr\u1DBB spr_u1DBB;
								sprᠡ sprᠡ2;
								switch (num2)
								{
								case 0:
									if (!spr_u1DBB.ᜀ(sprᠡ2))
									{
										num2 = 3;
										continue;
									}
									break;
								case 1:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 9;
										continue;
									}
									sprᠡ2 = (sprᠡ)enumerator2.Current;
									num2 = 0;
									continue;
								}
								case 2:
									if (!flag)
									{
										num2 = 4;
										continue;
									}
									goto IL_029C;
								case 3:
									flag = base.ᜀ(sprᠡ2.ᜇ());
									num2 = 2;
									continue;
								case 4:
								{
									spr\u23D0 spr_u23D;
									sprឫ sprឫ = spr\u256E.ᜄ(spr_u23D);
									spr\u256E.ᜈ(spr_u23D, spr_u1DBB);
									sprឫ.ᜅ(A_0);
									flag = base.ᜀ(sprឫ);
									num2 = 6;
									continue;
								}
								case 6:
									goto IL_029C;
								case 8:
									goto IL_0316;
								case 9:
									num2 = 8;
									continue;
								}
								goto IL_0244;
								IL_029C:
								spr_u1DBB.ᜄ(sprᠡ2);
								num2 = 7;
								continue;
								IL_02E7:
								num2 = 1;
								continue;
								IL_0244:
								goto IL_02E7;
							}
							IL_0316:
							goto IL_03EB;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable2 = enumerator2 as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_037D;
									case 1:
										disposable2.Dispose();
										num2 = 0;
										continue;
									case 2:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_037F;
										default:
											if (false)
											{
											}
											if (disposable2 != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_037F;
										}
										break;
									}
									break;
								}
							}
							IL_037D:
							IL_037F:;
						}
						goto IL_0380;
					case 12:
					{
						spr\u23D0 spr_u23D;
						if (spr_u23D != null)
						{
							num2 = 5;
							continue;
						}
						IEnumerator enumerator = A_0.GetEnumerator();
						num2 = 2;
						continue;
					}
					case 13:
						this.ᜀ();
						this.ᜁ();
						this.ᜂ();
						num2 = 8;
						continue;
					case 14:
					{
						spr\u1DBB spr_u1DBB = new spr\u1DBB();
						spr\u23D0 spr_u23D;
						IEnumerator enumerator2 = spr_u23D.GetEnumerator();
						num2 = 11;
						continue;
					}
					case 15:
						if (flag2)
						{
							num2 = 13;
							continue;
						}
						return flag;
					case 16:
						goto IL_03EB;
					case 17:
						goto IL_0161;
					}
					break;
					IL_0161:
					num2 = 3;
					continue;
					IL_0380:
					this.ᜀ(this.ᜁ(A_0), this.ᜀ(A_0), this.ᜃ(A_0));
					this.ᜀ(A_0.ᜀ().ᜅ().Height);
					this.ᜀ(A_0.ᜀ().ᜅ().Width, A_0.ᜀ().ᜀ());
					num2 = 17;
					continue;
					IL_03EB:
					num2 = 15;
				}
			}
			IL_0099:
			throw new ArgumentException(PdfNamedAction.b("\uda89\ued8b\ue98d\uf58f늑\ue693\uf395ﮗ\uf599ﮛ\uf09d즟횡춣즥욧誩쪫쾭\ud9af\udeb1톳튵隷", num));
		}
	}

	// Token: 0x06005900 RID: 22784 RVA: 0x0047A52C File Offset: 0x0047952C
	private float ᜃ(spr\u17EA A_0)
	{
		switch (0)
		{
		default:
		{
			float num;
			for (;;)
			{
				num = 0f;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
						goto IL_0042;
					case 2:
					{
						RectangleF rectangleF;
						if (rectangleF.Top - A_0.ᜆ().Top == 0f)
						{
							num2 = 0;
							continue;
						}
						return num;
					}
					case 3:
						if (A_0.ᜦ() != null)
						{
							num2 = 5;
							continue;
						}
						return num;
					case 4:
						return num;
					case 5:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0042;
						default:
							if (false)
							{
							}
							num = A_0.ᜦ().ᜂ(new PointF(A_0.ᜆ().Left, A_0.ᜆ().Top)).Y - this.ᜁ.ᜂ();
							num2 = 4;
							continue;
						}
						break;
					case 6:
					{
						RectangleF rectangleF = A_0.ᜁ();
						num2 = 2;
						continue;
					}
					}
					break;
					IL_0042:
					if (A_0.ᜦ() is spr\u17EA)
					{
						return num;
					}
					num2 = 6;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06005901 RID: 22785 RVA: 0x0047A684 File Offset: 0x00479684
	private new void ᜀ(HorizontalAlignmentEnum A_0, float A_1, float A_2)
	{
		sprẵ sprẵ;
		for (;;)
		{
			sprẵ = new sprẵ();
			sprẵ.ᜇ().ᜀ(FormatAttributeEnum.HorizontalAlignment, A_0);
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0094;
				case 1:
					if (A_2 > 1f)
					{
						num = 2;
						continue;
					}
					goto IL_00DF;
				case 2:
					sprẵ.ᜇ().ᜀ(FormatAttributeEnum.TopMargin, A_2);
					num = 0;
					continue;
				case 3:
					sprẵ.ᜇ().ᜀ(FormatAttributeEnum.LeftMargin, A_1);
					num = 5;
					continue;
				case 4:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_1 <= 0f)
						{
							goto IL_0096;
						}
						break;
					}
					num = 3;
					continue;
				case 5:
					goto IL_0096;
				}
				break;
				IL_0096:
				num = 1;
			}
		}
		IL_0094:
		IL_00DF:
		this.ᜁ.ᜄ().ᜀ(sprẵ);
		this.ᜀ.Push(this.ᜁ.ᜄ());
		this.ᜁ.ᜀ(sprẵ);
		this.ᜁ = TableCreationStatusType.Table;
	}

	// Token: 0x06005902 RID: 22786 RVA: 0x0047A7AC File Offset: 0x004797AC
	private void ᜂ()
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
		this.ᜁ.ᜀ((sprត)this.ᜀ.Pop());
		this.ᜁ = TableCreationStatusType.None;
	}

	// Token: 0x06005903 RID: 22787 RVA: 0x0047A80C File Offset: 0x0047980C
	private new void ᜀ(float A_0)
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
		spr\u20E4 spr_u20E = new spr\u20E4(sprᯒ.ᜁ(A_0, this.ᜁ.ᜃ().ᜀ().Height));
		this.ᜁ.ᜄ().ᜀ(spr_u20E);
		this.ᜀ.Push(this.ᜁ.ᜄ());
		this.ᜁ.ᜀ(spr_u20E);
		this.ᜁ = TableCreationStatusType.Row;
	}

	// Token: 0x06005904 RID: 22788 RVA: 0x0047A8A8 File Offset: 0x004798A8
	private new void ᜁ()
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
		this.ᜁ.ᜀ((sprត)this.ᜀ.Pop());
		this.ᜁ = TableCreationStatusType.Table;
	}

	// Token: 0x06005905 RID: 22789 RVA: 0x0047A908 File Offset: 0x00479908
	private new void ᜀ(float A_0, bool A_1)
	{
		float num;
		for (;;)
		{
			num = sprᯒ.ᜁ(A_0, this.ᜁ.ᜃ().ᜀ().Width);
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0096;
				case 1:
					num2 = 0;
					continue;
				case 2:
					goto IL_0082;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0096;
					default:
						if (false)
						{
						}
						if (!A_1)
						{
							num2 = 1;
							continue;
						}
						num2 = 2;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0082:
		spr\u243F spr_u243F = new spr\u243F(num, true);
		goto IL_009F;
		IL_0096:
		spr_u243F = new spr\u243F(num, false);
		IL_009F:
		spr\u243F spr_u243F2 = spr_u243F;
		this.ᜁ.ᜄ().ᜀ(spr_u243F2);
		this.ᜀ.Push(this.ᜁ.ᜄ());
		this.ᜁ.ᜀ(spr_u243F2);
		this.ᜁ = TableCreationStatusType.Cell;
	}

	// Token: 0x06005906 RID: 22790 RVA: 0x0047A9F0 File Offset: 0x004799F0
	private new void ᜀ()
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
		this.ᜁ.ᜀ((sprត)this.ᜀ.Pop());
		this.ᜁ = TableCreationStatusType.Row;
	}

	// Token: 0x06005907 RID: 22791 RVA: 0x0047AA50 File Offset: 0x00479A50
	private bool ᜂ(spr\u17EA A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				IL_00BE:
				flag = true;
				int num = -1;
				ArrayList arrayList = new ArrayList();
				int num2 = 0;
				for (;;)
				{
					IL_00CA:
					int num3 = 34;
					for (;;)
					{
						float num4;
						float num5;
						int num6;
						int num7;
						switch (num3)
						{
						case 0:
							if (A_0.ᜀ().ᜀ(num2).ᜉ() != 0)
							{
								num3 = 10;
								continue;
							}
							goto IL_01EB;
						case 1:
						{
							PointF pointF;
							num4 = pointF.X;
							goto IL_0336;
						}
						case 2:
							flag = false;
							num3 = 20;
							continue;
						case 3:
							goto IL_0392;
						case 4:
							goto IL_0536;
						case 5:
						{
							PointF pointF2;
							num4 = pointF2.Y;
							goto IL_0336;
						}
						case 6:
							goto IL_0426;
						case 7:
							goto IL_03EB;
						case 8:
							flag = false;
							num3 = 7;
							continue;
						case 9:
							if (!spr\u259F.ᜀ(num5, (float)arrayList[num6]))
							{
								num3 = 2;
								continue;
							}
							num6++;
							num3 = 21;
							continue;
						case 10:
							num3 = 18;
							continue;
						case 11:
							num7 = 0;
							num3 = 35;
							continue;
						case 12:
							goto IL_0459;
						case 13:
							goto IL_0426;
						case 14:
							flag = false;
							num3 = 12;
							continue;
						case 15:
							goto IL_03EB;
						case 16:
							return flag;
						case 17:
							goto IL_0490;
						case 18:
							if (num != A_0.ᜀ().ᜀ(num2).ᜉ())
							{
								num3 = 14;
								continue;
							}
							goto IL_01EB;
						case 19:
							if (num6 >= A_0.ᜀ().ᜀ(num2).ᜉ() - 1)
							{
								num3 = 24;
								continue;
							}
							num3 = 32;
							continue;
						case 20:
							goto IL_0536;
						case 21:
							goto IL_04C7;
						case 22:
						{
							if (num7 >= A_0.ᜀ().ᜉ())
							{
								num3 = 16;
								continue;
							}
							int num8 = 0;
							num3 = 6;
							continue;
						}
						case 23:
							if (num2 >= A_0.ᜀ().ᜉ())
							{
								num3 = 36;
								continue;
							}
							num3 = 25;
							continue;
						case 24:
							goto IL_0536;
						case 25:
							if (num == -1)
							{
								num3 = 31;
								continue;
							}
							num3 = 0;
							continue;
						case 26:
						{
							int num8;
							if (num8 >= A_0.ᜀ().ᜀ(num7).ᜉ())
							{
								num3 = 15;
								continue;
							}
							num3 = 27;
							continue;
						}
						case 27:
						{
							int num8;
							if (A_0.ᜀ().ᜀ(num7).ᜀ(num8)
								.ᜉ() != 0)
							{
								num3 = 8;
								continue;
							}
							num8++;
							num3 = 13;
							continue;
						}
						case 28:
							if (flag)
							{
								num3 = 11;
								continue;
							}
							return flag;
						case 29:
						{
							int num9;
							if (num9 >= A_0.ᜀ().ᜀ(num2).ᜉ() - 1)
							{
								num3 = 33;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CA;
							default:
								if (false)
								{
								}
								num3 = 38;
								continue;
							}
							break;
						}
						case 30:
						{
							PointF pointF2 = A_0.ᜀ().ᜀ(num2).ᜀ(num6)
								.ᜄ()
								.ᜃ();
							num3 = 5;
							continue;
						}
						case 31:
						{
							num = A_0.ᜀ().ᜀ(num2).ᜉ();
							int num9 = 0;
							num3 = 40;
							continue;
						}
						case 32:
						{
							if (true)
							{
							}
							if (!A_0.ᜀ().ᜁ())
							{
								num3 = 30;
								continue;
							}
							PointF pointF = A_0.ᜀ().ᜀ(num2).ᜀ(num6)
								.ᜈ()
								.ᜃ();
							num3 = 1;
							continue;
						}
						case 33:
							num3 = 4;
							continue;
						case 34:
							goto IL_0392;
						case 35:
							goto IL_026D;
						case 36:
							goto IL_0459;
						case 37:
							goto IL_026D;
						case 38:
						{
							int num9;
							arrayList.Add(A_0.ᜀ().ᜁ() ? A_0.ᜀ().ᜀ(num2).ᜀ(num9)
								.ᜈ()
								.ᜃ()
								.X : A_0.ᜀ().ᜀ(num2).ᜀ(num9)
								.ᜄ()
								.ᜃ()
								.Y);
							num9++;
							num3 = 17;
							continue;
						}
						case 39:
							goto IL_04C7;
						case 40:
							goto IL_0490;
						}
						goto IL_00BE;
						IL_01EB:
						num6 = 0;
						num3 = 39;
						continue;
						IL_026D:
						num3 = 22;
						continue;
						IL_0336:
						num5 = num4;
						num3 = 9;
						continue;
						IL_0392:
						num3 = 23;
						continue;
						IL_03EB:
						num7++;
						num3 = 37;
						continue;
						IL_0426:
						num3 = 26;
						continue;
						IL_0459:
						num3 = 28;
						continue;
						IL_0490:
						num3 = 29;
						continue;
						IL_04C7:
						num3 = 19;
						continue;
						IL_0536:
						num2++;
						num3 = 3;
					}
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06005908 RID: 22792 RVA: 0x0047AFAC File Offset: 0x00479FAC
	private new HorizontalAlignmentEnum ᜁ(spr\u17EA A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			HorizontalAlignmentEnum horizontalAlignmentEnum;
			for (;;)
			{
				horizontalAlignmentEnum = HorizontalAlignmentEnum.Center;
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (A_0.ᜦ() == null)
						{
							return horizontalAlignmentEnum;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 1:
					{
						RectangleF rectangleF = A_0.ᜦ().ᜆ();
						num2 = 2;
						continue;
					}
					case 2:
					{
						RectangleF rectangleF;
						if (!rectangleF.IsEmpty)
						{
							num2 = 7;
							continue;
						}
						return horizontalAlignmentEnum;
					}
					case 3:
						num2 = 5;
						continue;
					case 4:
					{
						int num3;
						switch (num3)
						{
						case 0:
							horizontalAlignmentEnum = HorizontalAlignmentEnum.Left;
							num2 = 8;
							continue;
						case 1:
							horizontalAlignmentEnum = HorizontalAlignmentEnum.Right;
							num2 = 9;
							continue;
						case 2:
							horizontalAlignmentEnum = HorizontalAlignmentEnum.Center;
							num2 = 6;
							continue;
						default:
							num2 = 3;
							continue;
						}
						break;
					}
					case 5:
						goto IL_0211;
					case 6:
						goto IL_01F9;
					case 7:
					{
						int num4;
						spr\u20E2.ᜀ(new ArrayList(3)
						{
							(double)Math.Abs(A_0.ᜁ().Left - A_0.ᜦ().ᜆ().Left),
							(double)Math.Abs(A_0.ᜁ().Right - A_0.ᜦ().ᜆ().Right),
							(double)Math.Abs(sprᯒ.ᜀ(A_0.ᜁ()).X - sprᯒ.ᜀ(A_0.ᜦ().ᜆ()).X)
						}, out num4);
						int num3 = num4;
						num2 = 4;
						continue;
					}
					case 8:
						goto IL_00B1;
					case 9:
						goto IL_009E;
					}
					break;
				}
			}
			IL_009E:
			IL_00B1:
			IL_01F9:
			return horizontalAlignmentEnum;
			IL_0211:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\u2e7d\ue17f\ue581\ue183ꚅ慎\uef89\uef8b\ue18d\uf78fﲑﶓ\ue295\uf197\uf599\uf29b뺝욟쎡춣쪥춧캩芫", num));
		}
		}
	}

	// Token: 0x06005909 RID: 22793 RVA: 0x0047B1D0 File Offset: 0x0047A1D0
	private new float ᜀ(spr\u17EA A_0)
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
		return A_0.ᜆ().Left - A_0.ᜁ().Left;
	}

	// Token: 0x04003E98 RID: 16024
	private new readonly Stack ᜀ = new Stack();

	// Token: 0x04003E99 RID: 16025
	private new TableCreationStatusType ᜁ;
}
