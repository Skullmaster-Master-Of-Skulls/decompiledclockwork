using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x02000759 RID: 1881
internal class spr\u1CCB : sprᯊ
{
	// Token: 0x060038E1 RID: 14561 RVA: 0x002E3C20 File Offset: 0x002E2C20
	internal spr\u1CCB(sprᯊ A_0, sprḎ A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060038E2 RID: 14562 RVA: 0x002E3C38 File Offset: 0x002E2C38
	internal spr\u1CCB(sprḎ A_0)
		: this(null, A_0)
	{
	}

	// Token: 0x060038E3 RID: 14563 RVA: 0x002E3C50 File Offset: 0x002E2C50
	internal override bool ᜀ(sprἂ A_0)
	{
		bool flag;
		for (;;)
		{
			IL_0042:
			if (true)
			{
			}
			flag = this.ᜀ(A_0, out this.ᜂ);
			for (;;)
			{
				IL_0058:
				int num = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0058;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							if (flag)
							{
								num = 4;
								continue;
							}
							return flag;
						case 1:
							if (this.ᜀ)
							{
								num = 2;
								continue;
							}
							return flag;
						case 2:
							this.ᜁ.ᜄ().ᜀ(this.ᜂ);
							num = 3;
							continue;
						case 3:
							return flag;
						case 4:
							num = 1;
							continue;
						}
						goto IL_0042;
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x060038E4 RID: 14564 RVA: 0x002E3D10 File Offset: 0x002E2D10
	internal new bool ᜀ(sprἂ A_0, out sprត A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			sprឫ sprឫ;
			IEnumerator enumerator;
			for (;;)
			{
				A_1 = null;
				flag = true;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						sprឫ = new sprឫ();
						sprឫ.ᜅ(A_0.ᜦ());
						spr\u24C1 spr_u24C;
						enumerator = spr_u24C.GetEnumerator();
						num = 5;
						continue;
					}
					case 1:
						return flag;
					case 2:
						this.ᜀ((spr\u1758)A_0, ref A_1);
						this.ᜀ = true;
						num = 8;
						continue;
					case 3:
						if (spr\u1CCB.ᜂ(A_0))
						{
							num = 6;
							continue;
						}
						num = 9;
						continue;
					case 4:
						return flag;
					case 5:
						goto IL_00BC;
					case 6:
					{
						spr\u24C1 spr_u24C = A_0 as spr\u24C1;
						num = 7;
						continue;
					}
					case 7:
					{
						spr\u24C1 spr_u24C;
						if (spr_u24C != null)
						{
							num = 0;
							continue;
						}
						sprឫ sprឫ2 = (sprឫ)A_0;
						sprឫ2.ᜢ();
						spr\u244F spr_u244F = this.ᜀ(sprឫ2);
						A_1 = new spr\u1AD0(spr_u244F);
						this.ᜂ = A_1;
						ArrayList arrayList = this.ᜁ(sprឫ2);
						this.ᜀ(arrayList, ref A_1);
						this.ᜀ = true;
						num = 1;
						continue;
					}
					case 8:
						return flag;
					case 9:
						if (true)
						{
						}
						if (spr\u1CCB.ᜁ(A_0))
						{
							num = 2;
							continue;
						}
						flag = base.ᜀ(A_0);
						this.ᜀ = false;
						num = 4;
						continue;
					}
					break;
				}
			}
			IL_00BC:
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_01FD;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						sprឫ.ᜀ(sprᠡ.ᜇ());
						num = 0;
						continue;
					}
					case 4:
						num = 1;
						continue;
					}
					IL_01B2:
					num = 2;
					continue;
					goto IL_01B2;
				}
				IL_01FD:
				goto IL_008D;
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
							goto IL_0266;
						case 1:
							goto IL_0264;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0264:
				IL_0266:;
			}
			return flag;
			IL_008D:
			return this.ᜀ(sprឫ, out A_1);
		}
		}
	}

	// Token: 0x060038E5 RID: 14565 RVA: 0x002E3F98 File Offset: 0x002E2F98
	private new static spr\u244F ᜀ(spr\u1758 A_0)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			HorizontalAlignmentEnum horizontalAlignmentEnum;
			for (;;)
			{
				double[] array = new double[3];
				bool flag = false;
				sprἂ sprἂ = spr\u256E.ᜀ(A_0, ref flag);
				array[0] = (double)Math.Abs(A_0.ᜆ().Left - sprἂ.ᜆ().Left);
				array[1] = (double)Math.Abs(A_0.ᜆ().Right - sprἂ.ᜆ().Right);
				array[2] = (double)Math.Abs(A_0.ᜧ().X - sprἂ.ᜧ().X);
				int num2;
				spr\u20E2.ᜀ(array, out num2);
				int num3 = num2;
				int num4 = 3;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						num4 = 1;
						continue;
					case 1:
						goto IL_014E;
					case 2:
						goto IL_0140;
					case 3:
						switch (num3)
						{
						case 0:
							horizontalAlignmentEnum = HorizontalAlignmentEnum.Left;
							num4 = 5;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0140;
							default:
								if (false)
								{
								}
								horizontalAlignmentEnum = HorizontalAlignmentEnum.Right;
								num4 = 2;
								continue;
							}
							break;
						case 2:
							horizontalAlignmentEnum = HorizontalAlignmentEnum.Center;
							num4 = 4;
							continue;
						default:
							num4 = 0;
							continue;
						}
						break;
					case 4:
						goto IL_0114;
					case 5:
						goto IL_017A;
					}
					break;
				}
			}
			IL_0114:
			IL_0140:
			goto IL_017C;
			IL_014E:
			if (true)
			{
			}
			throw new InvalidOperationException(PdfNamedAction.b("튁\ue583\ue185\ued87ꪉﺋ\ueb8d\uf38f\ufd91\uf393\uf895\uf197\uee99\uf59b\uf19d캟芡슣장솧용즫쪭", num));
			IL_017A:
			IL_017C:
			spr\u244F spr_u244F = new spr\u244F();
			spr_u244F.ᜀ(FormatAttributeEnum.HorizontalAlignment, horizontalAlignmentEnum);
			return spr_u244F;
		}
		}
	}

	// Token: 0x060038E6 RID: 14566 RVA: 0x002E413C File Offset: 0x002E313C
	private static bool ᜃ(sprἂ A_0)
	{
		while (!(A_0.ᜦ() is spr\u23D0))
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
				return false;
			}
		}
		return !((spr\u23D0)A_0.ᜦ()).ᜃ();
	}

	// Token: 0x060038E7 RID: 14567 RVA: 0x002E419C File Offset: 0x002E319C
	private new void ᜀ(ArrayList A_0, ref sprត A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1D31 spr_u1D = null;
				spr\u1D31 spr_u1D2 = null;
				float num2 = 0f;
				int num3 = 0;
				int num4 = 0;
				for (;;)
				{
					spr\u1758 spr_u;
					spr\u1D31 spr_u1D3;
					switch (num4)
					{
					case 0:
						goto IL_00B1;
					case 1:
						if (spr_u1D.ᜃ().IndexOf(PdfNamedAction.b("螉", num)) == -1)
						{
							num4 = 17;
							continue;
						}
						goto IL_0328;
					case 2:
						num4 = 22;
						continue;
					case 3:
						num4 = 13;
						continue;
					case 4:
					{
						string text;
						if (text == PdfNamedAction.b("ꪉ", num))
						{
							num4 = 18;
							continue;
						}
						goto IL_027F;
					}
					case 5:
						if (spr_u != null)
						{
							num4 = 26;
							continue;
						}
						goto IL_01D1;
					case 6:
						spr_u1D.ᜀ(spr_u1D.ᜃ() + spr_u1D3.ᜃ());
						num4 = 11;
						continue;
					case 7:
						if (spr_u1D != null)
						{
							num4 = 21;
							continue;
						}
						goto IL_00DA;
					case 8:
						if (num3 >= A_0.Count)
						{
							num4 = 28;
							continue;
						}
						if (true)
						{
						}
						spr_u1D3 = A_0[num3] as spr\u1D31;
						num4 = 15;
						continue;
					case 9:
						goto IL_01D1;
					case 10:
					{
						string text = spr_u1D.ᜀ(spr_u1D2.ᜉ().Right, -1f, ref num2);
						num4 = 4;
						continue;
					}
					case 11:
						goto IL_01D1;
					case 12:
						goto IL_01D1;
					case 13:
						if (spr_u1D != null)
						{
							num4 = 16;
							continue;
						}
						spr_u1D2 = spr_u1D;
						spr_u1D = spr_u1D3;
						num4 = 12;
						continue;
					case 14:
						goto IL_00B1;
					case 15:
						if (spr_u1D3 != null)
						{
							num4 = 3;
							continue;
						}
						num4 = 7;
						continue;
					case 16:
						num4 = 1;
						continue;
					case 17:
						num4 = 19;
						continue;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0386;
						default:
						{
							if (false)
							{
							}
							string text;
							spr_u1D.ᜀ(text + spr_u1D.ᜃ());
							spr\u1D31 spr_u1D4 = spr_u1D;
							spr_u1D4.ᜀ(spr_u1D4.ᜈ() + 1);
							num4 = 25;
							continue;
						}
						}
						break;
					case 19:
						if (spr_u1D3.ᜀ(spr_u1D))
						{
							num4 = 6;
							continue;
						}
						goto IL_0328;
					case 20:
						goto IL_01D1;
					case 21:
						A_1.ᜀ(this.ᜀ(spr_u1D));
						spr_u1D = null;
						num4 = 24;
						continue;
					case 22:
						if (spr_u1D2 != null)
						{
							num4 = 10;
							continue;
						}
						goto IL_027F;
					case 23:
						return;
					case 24:
						goto IL_00DA;
					case 25:
						goto IL_027F;
					case 26:
						this.ᜀ(spr_u, ref A_1);
						num4 = 9;
						continue;
					case 27:
						if (spr_u1D != null)
						{
							goto IL_0386;
						}
						return;
					case 28:
						num4 = 27;
						continue;
					}
					break;
					IL_00B1:
					num4 = 8;
					continue;
					IL_00DA:
					spr_u = A_0[num3] as spr\u1758;
					num4 = 5;
					continue;
					IL_01D1:
					num3++;
					num4 = 14;
					continue;
					IL_027F:
					spr\u2406 spr_u2 = this.ᜀ(spr_u1D);
					A_1.ᜀ(spr_u2);
					num4 = 23;
					continue;
					IL_0328:
					spr\u2406 spr_u3 = this.ᜀ(spr_u1D);
					this.ᜂ.ᜀ(spr_u3);
					spr_u1D2 = spr_u1D;
					spr_u1D = spr_u1D3;
					num4 = 20;
					continue;
					IL_0386:
					num4 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x060038E8 RID: 14568 RVA: 0x002E455C File Offset: 0x002E355C
	private new void ᜀ(spr\u1758 A_0, ref sprត A_1)
	{
		switch (0)
		{
		default:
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
				if (true)
				{
				}
				spr\u1BA4 spr_u1BA = new spr\u1BA4(A_0, !spr\u1CCB.ᜃ(A_0), this.ᜁ, A_0.\u1712(), spr\u1CCB.ᜀ(A_0));
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00AE;
					case 1:
						if (A_1 == null)
						{
							num = 2;
							continue;
						}
						A_1.ᜀ(spr_u1BA);
						num = 3;
						continue;
					case 2:
						A_1 = spr_u1BA;
						num = 0;
						continue;
					case 3:
						goto IL_00A0;
					}
					break;
				}
			}
			IL_00A0:
			IL_00AE:
			bool flag = false;
			sprἂ sprἂ = spr\u256E.ᜀ(A_0, ref flag);
			PointF pointF = sprἂ.ᜂ(new PointF(A_0.ᜆ().Left, A_0.ᜆ().Bottom));
			this.ᜁ.ᜀ(pointF.Y);
			return;
		}
		}
	}

	// Token: 0x060038E9 RID: 14569 RVA: 0x002E4660 File Offset: 0x002E3660
	private new spr\u2406 ᜀ(spr\u1D31 A_0)
	{
		spr\u244F spr_u244F;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00C4;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				spr_u244F = new spr\u244F();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜁ.ᜆ)
						{
							num = 1;
							continue;
						}
						spr_u244F.ᜀ(FormatAttributeEnum.FontFace, A_0.ᜇ());
						spr_u244F.ᜀ(FormatAttributeEnum.FontStyle, A_0.ᜅ());
						spr_u244F.ᜀ(FormatAttributeEnum.FontSize, A_0.ᜁ());
						num = 2;
						continue;
					case 1:
						spr_u244F.ᜀ(FormatAttributeEnum.Font, A_0.ᜂ());
						num = 3;
						continue;
					case 2:
						goto IL_009F;
					case 3:
						goto IL_00C4;
					}
					break;
				}
				break;
			}
			}
		}
		IL_009F:
		IL_00C4:
		spr_u244F.ᜀ(FormatAttributeEnum.Color, A_0.ᜋ());
		return new spr\u2406(A_0.ᜃ(), A_0.ᜊ(), spr_u244F, A_0.ᜈ());
	}

	// Token: 0x060038EA RID: 14570 RVA: 0x002E475C File Offset: 0x002E375C
	private new ArrayList ᜁ(sprឫ A_0)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					ArrayList arrayList2;
					int num3;
					spr\u1758 spr_u;
					switch (num2)
					{
					case 0:
						goto IL_0231;
					case 1:
					{
						sprώ sprώ;
						if (sprώ.\u171A() > 1)
						{
							num2 = 2;
							continue;
						}
						goto IL_02C8;
					}
					case 2:
					{
						sprώ sprώ;
						sprώ.ᜀ(PageElementSortDimensionEnum.Left, false);
						num2 = 16;
						continue;
					}
					case 3:
						goto IL_0326;
					case 4:
						goto IL_02F2;
					case 5:
						goto IL_0109;
					case 6:
					{
						if (true)
						{
						}
						spr\u1D31 spr_u1D = arrayList2[arrayList2.Count - 1] as spr\u1D31;
						num2 = 25;
						continue;
					}
					case 7:
						return arrayList;
					case 8:
						goto IL_0109;
					case 9:
					{
						sprώ sprώ;
						if (num3 >= sprώ.\u171A())
						{
							num2 = 21;
							continue;
						}
						spr\u24C1 spr_u24C = sprώ.ᜀ(num3) as spr\u24C1;
						num2 = 11;
						continue;
					}
					case 10:
						num2 = 22;
						continue;
					case 11:
					{
						spr\u24C1 spr_u24C;
						if (spr_u24C == null)
						{
							num2 = 24;
							continue;
						}
						num2 = 23;
						continue;
					}
					case 12:
					{
						if (num >= A_0.\u1712())
						{
							num2 = 7;
							continue;
						}
						sprώ sprώ = A_0.ᜀ(num);
						num2 = 1;
						continue;
					}
					case 13:
						if (spr_u != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0109;
					case 14:
						if (arrayList2.Count != 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_0109;
					case 15:
						goto IL_0231;
					case 16:
						goto IL_02C8;
					case 17:
						goto IL_02F2;
					case 18:
					{
						spr\u1D31 spr_u1D;
						spr_u1D.ᜀ(spr_u1D.ᜃ() + ((!this.ᜁ.ᜅ) ? ' ' : '\r'));
						spr\u1D31 spr_u1D2 = spr_u1D;
						spr_u1D2.ᜀ(spr_u1D2.ᜈ() + 1);
						num2 = 3;
						continue;
					}
					case 19:
						num2 = 18;
						continue;
					case 20:
						goto IL_0132;
					case 21:
						num++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0132;
						default:
							if (false)
							{
							}
							num2 = 17;
							continue;
						}
						break;
					case 22:
						if (num != A_0.\u1712() - 1)
						{
							num2 = 19;
							continue;
						}
						goto IL_0326;
					case 23:
					{
						spr\u24C1 spr_u24C;
						arrayList2 = spr_u24C.ᜀ(this.ᜁ.ᜆ, this.ᜁ.ᜇ, A_0.ᜆ().Left, (this.ᜁ.ᜇ == RecognitionMode.Textbox) ? (-1f) : A_0.ᜆ().Right);
						num2 = 14;
						continue;
					}
					case 24:
					{
						sprώ sprώ;
						spr_u = sprώ.ᜀ(num3) as spr\u1758;
						num2 = 13;
						continue;
					}
					case 25:
					{
						spr\u1D31 spr_u1D;
						if (spr_u1D != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0326;
					}
					}
					break;
					IL_0109:
					num3++;
					num2 = 15;
					continue;
					IL_0132:
					arrayList.Add(spr_u);
					num2 = 8;
					continue;
					IL_0231:
					num2 = 9;
					continue;
					IL_02C8:
					num3 = 0;
					num2 = 0;
					continue;
					IL_02F2:
					num2 = 12;
					continue;
					IL_0326:
					arrayList.AddRange(arrayList2);
					num2 = 5;
				}
			}
			return arrayList;
		}
		}
	}

	// Token: 0x060038EB RID: 14571 RVA: 0x002E4AE4 File Offset: 0x002E3AE4
	private new spr\u244F ᜀ(sprឫ A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u244F spr_u244F;
			for (;;)
			{
				spr_u244F = new spr\u244F();
				float num = A_0.ᜉ();
				bool flag = true;
				int num2 = 69;
				for (;;)
				{
					float num3;
					float num5;
					RectangleF rectangleF;
					float num6;
					sprἂ sprἂ;
					sprἂ sprἂ2;
					float num8;
					PointF pointF;
					spr\u24C1 spr_u24C;
					switch (num2)
					{
					case 0:
						if (num3 >= A_0.ᜍ())
						{
							num2 = 6;
							continue;
						}
						num2 = 12;
						continue;
					case 1:
						goto IL_03E5;
					case 2:
						num2 = 18;
						continue;
					case 3:
						goto IL_027B;
					case 4:
						if (flag)
						{
							num2 = 33;
							continue;
						}
						num2 = 52;
						continue;
					case 5:
						goto IL_0251;
					case 6:
						goto IL_0A29;
					case 7:
					{
						float num4 = Math.Max(A_0.ᜍ(), (this.ᜃ != null) ? this.ᜃ.ᜍ() : A_0.ᜍ());
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					case 8:
						goto IL_0551;
					case 9:
					{
						float num4;
						if (num4 > 10f)
						{
							num2 = 25;
							continue;
						}
						num2 = 48;
						continue;
					}
					case 10:
						spr_u244F.ᜀ(FormatAttributeEnum.TopMargin, (num5 < 0f) ? 0f : ((float)Math.Floor((double)num5)));
						num2 = 46;
						continue;
					case 11:
						goto IL_027B;
					case 12:
						num6 = this.ᜁ.ᜂ() - rectangleF.Top;
						goto IL_0A5D;
					case 13:
						num2 = 23;
						continue;
					case 14:
					{
						float num7 = A_0.ᜦ().ᜆ().Right - num - A_0.ᜆ().X;
						num2 = 24;
						continue;
					}
					case 15:
						num2 = 68;
						continue;
					case 16:
						goto IL_0713;
					case 17:
						goto IL_0678;
					case 18:
						if (sprἂ is spr\u17EA)
						{
							num2 = 72;
							continue;
						}
						spr_u244F.ᜀ(FormatAttributeEnum.LineInterval, 1f);
						num2 = 1;
						continue;
					case 19:
						goto IL_0572;
					case 20:
						goto IL_0678;
					case 21:
						goto IL_0AB4;
					case 22:
						if (sprἂ2 == null)
						{
							num2 = 19;
							continue;
						}
						num2 = 49;
						continue;
					case 23:
						if (this.ᜁ.ᜀ.ᜋ() == A_0.ᜦ().ᜋ())
						{
							num2 = 77;
							continue;
						}
						goto IL_023C;
					case 24:
					{
						float num7;
						spr_u244F.ᜀ(FormatAttributeEnum.RightMargin, (num7 < 0f) ? 0f : num7);
						num2 = 37;
						continue;
					}
					case 25:
						num2 = 26;
						continue;
					case 26:
					{
						float num4;
						num8 = num4;
						goto IL_0399;
					}
					case 27:
						if (A_0.\u171A() > 0)
						{
							num2 = 63;
							continue;
						}
						goto IL_05CB;
					case 28:
						goto IL_053A;
					case 29:
						if (this.ᜁ.ᜀ.ᜆ() == A_0.ᜦ().ᜆ())
						{
							num2 = 13;
							continue;
						}
						goto IL_023C;
					case 30:
						pointF.X = 0f;
						num2 = 16;
						continue;
					case 31:
						if (pointF.X >= (float)this.ᜁ.ᜄ().ᜇ().ᜂ(FormatAttributeEnum.Width))
						{
							num2 = 30;
							continue;
						}
						goto IL_0713;
					case 32:
						if (spr_u24C != null)
						{
							num2 = 34;
							continue;
						}
						goto IL_0AB6;
					case 33:
					{
						spr\u17EA spr_u17EA = sprἂ as spr\u17EA;
						num2 = 73;
						continue;
					}
					case 34:
						num2 = 43;
						continue;
					case 35:
					{
						RectangleF rectangleF2 = A_0.ᜦ().ᜆ();
						num2 = 41;
						continue;
					}
					case 36:
						num2 = 61;
						continue;
					case 37:
						goto IL_088A;
					case 38:
						num2 = 64;
						continue;
					case 39:
						num2 = 71;
						continue;
					case 40:
						num2 = 27;
						continue;
					case 41:
					{
						RectangleF rectangleF2;
						if (rectangleF2.Width < (float)this.ᜁ.ᜄ().ᜇ().ᜂ(FormatAttributeEnum.Width))
						{
							num2 = 14;
							continue;
						}
						goto IL_088A;
					}
					case 42:
						num2 = 31;
						continue;
					case 43:
						if (!spr_u24C.ᜇ())
						{
							num2 = 76;
							continue;
						}
						goto IL_0974;
					case 44:
						if (this.ᜁ.ᜄ().ᜇ().ᜀ(FormatAttributeEnum.Width))
						{
							num2 = 35;
							continue;
						}
						goto IL_088A;
					case 45:
						goto IL_03E5;
					case 46:
						goto IL_0678;
					case 47:
						if (!this.ᜁ.ᜅ)
						{
							num2 = 60;
							continue;
						}
						goto IL_088A;
					case 48:
						num8 = 10f;
						goto IL_0399;
					case 49:
						if (sprἂ2.ᜆ() == sprἂ.ᜆ())
						{
							num2 = 15;
							continue;
						}
						goto IL_053A;
					case 50:
						if (flag)
						{
							num2 = 2;
							continue;
						}
						goto IL_030B;
					case 51:
						if (this.ᜁ.ᜄ().ᜇ().ᜀ(FormatAttributeEnum.Width))
						{
							num2 = 42;
							continue;
						}
						goto IL_0713;
					case 52:
						if (this.ᜁ.ᜇ != RecognitionMode.Textbox)
						{
							num2 = 36;
							continue;
						}
						goto IL_0678;
					case 53:
						num6 = 0f;
						goto IL_0A5D;
					case 54:
						goto IL_02BF;
					case 55:
						num2 = 29;
						continue;
					case 56:
					{
						float y;
						spr_u244F.ᜀ(FormatAttributeEnum.TopMargin, (num5 > 1f && sprἂ2 != null) ? num5 : ((float)Math.Floor((double)(y - sprἂ.ᜆ().Y))));
						num2 = 17;
						continue;
					}
					case 57:
						if (spr_u24C.ᜃ())
						{
							num2 = 66;
							continue;
						}
						rectangleF = spr_u24C.ᜆ();
						num2 = 74;
						continue;
					case 58:
						goto IL_0551;
					case 59:
						goto IL_09B1;
					case 60:
						num2 = 44;
						continue;
					case 61:
						spr_u244F.ᜀ(FormatAttributeEnum.TopMargin, (num5 < 0f) ? 0f : ((float)Math.Floor((double)num5)));
						num2 = 20;
						continue;
					case 62:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_022C;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 63:
					{
						float y = A_0.ᜀ(0).ᜆ().Y;
						sprἂ2 = this.ᜁ.ᜀ;
						num2 = 58;
						continue;
					}
					case 64:
						if (!(sprἂ.ᜦ() is spr\u17EA))
						{
							num2 = 54;
							continue;
						}
						sprἂ = sprἂ.ᜦ();
						num2 = 11;
						continue;
					case 65:
						if (num3 > 0f)
						{
							num2 = 62;
							continue;
						}
						goto IL_0A29;
					case 66:
						goto IL_0974;
					case 67:
						num2 = 47;
						continue;
					case 68:
						if (!(sprἂ2.ᜋ() == sprἂ.ᜋ()))
						{
							num2 = 28;
							continue;
						}
						goto IL_0572;
					case 69:
						if (this.ᜁ.ᜀ != null)
						{
							num2 = 39;
							continue;
						}
						goto IL_023C;
					case 70:
						goto IL_0251;
					case 71:
						if (A_0.ᜦ() != null)
						{
							num2 = 55;
							continue;
						}
						goto IL_023C;
					case 72:
						goto IL_030B;
					case 73:
					{
						spr\u17EA spr_u17EA;
						if (spr_u17EA != null)
						{
							num2 = 40;
							continue;
						}
						goto IL_05CB;
					}
					case 74:
						goto IL_09B1;
					case 75:
						if (A_0.\u1712() > 1)
						{
							num2 = 67;
							continue;
						}
						goto IL_088A;
					case 76:
						num2 = 57;
						continue;
					case 77:
						goto IL_022C;
					case 78:
						if (sprἂ != null)
						{
							num2 = 38;
							continue;
						}
						goto IL_02BF;
					}
					break;
					IL_022C:
					flag = false;
					num2 = 70;
					continue;
					IL_023C:
					this.ᜃ = null;
					num2 = 5;
					continue;
					IL_0251:
					sprἂ = A_0.ᜦ();
					num2 = 3;
					continue;
					IL_027B:
					num2 = 78;
					continue;
					IL_02BF:
					num2 = 50;
					continue;
					IL_030B:
					float num9 = A_0.ᜄ();
					num2 = 7;
					continue;
					IL_0399:
					float num10 = num8;
					num9 += (num9 - num10) / num10;
					spr_u244F.ᜀ(FormatAttributeEnum.LineInterval, num9);
					num2 = 45;
					continue;
					IL_03E5:
					spr_u244F.ᜀ(FormatAttributeEnum.HorizontalAlignment, A_0.ᜇ());
					pointF = A_0.ᜦ().ᜂ(new PointF(A_0.ᜆ().Left, A_0.ᜆ().Top));
					num5 = pointF.Y - this.ᜁ.ᜂ();
					num2 = 4;
					continue;
					IL_053A:
					sprἂ2 = sprἂ2.ᜦ();
					num2 = 8;
					continue;
					IL_0551:
					num2 = 22;
					continue;
					IL_0572:
					num2 = 56;
					continue;
					IL_05CB:
					num2 = 10;
					continue;
					IL_0678:
					this.ᜁ.ᜀ = A_0.ᜦ();
					num2 = 51;
					continue;
					IL_0713:
					spr_u244F.ᜀ(FormatAttributeEnum.LeftMargin, pointF.X);
					PointF pointF2 = A_0.ᜦ().ᜂ(new PointF(A_0.ᜆ().Right, A_0.ᜆ().Bottom));
					num2 = 75;
					continue;
					IL_088A:
					float num11 = 1f + (A_0.ᜆ().Width / num - 1f) / 5f;
					sprḎ sprḎ = this.ᜁ;
					sprḎ.ᜁ(sprḎ.ᜀ() + (A_0.ᜆ().Height - A_0.ᜆ().Height / num11));
					this.ᜁ.ᜀ(pointF2.Y);
					sprἂ sprἂ3 = A_0.ᜁ(0, 0).ᜇ();
					spr_u24C = sprἂ3 as spr\u24C1;
					num2 = 32;
					continue;
					IL_0974:
					sprᠡ sprᠡ = spr_u24C.ᜁ(0);
					rectangleF = sprᠡ.ᜇ().ᜆ();
					num2 = 59;
					continue;
					IL_09B1:
					num3 = this.ᜁ.ᜂ() - rectangleF.Top;
					num2 = 65;
					continue;
					IL_0A29:
					num2 = 53;
					continue;
					IL_0A5D:
					float num12 = num6;
					spr_u244F.ᜀ(FormatAttributeEnum.Y, rectangleF.Y + num12);
					spr_u244F.ᜀ(FormatAttributeEnum.X, rectangleF.X);
					spr_u244F.ᜀ(FormatAttributeEnum.Height, rectangleF.Height + A_0.ᜍ() * 1.5f);
					num2 = 21;
				}
			}
			IL_0AB4:
			IL_0AB6:
			this.ᜃ = A_0;
			return spr_u244F;
		}
		}
	}

	// Token: 0x060038EC RID: 14572 RVA: 0x002E55B0 File Offset: 0x002E45B0
	private static bool ᜂ(sprἂ A_0)
	{
		while (A_0 is sprឫ)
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
				return true;
			}
		}
		return A_0 is spr\u24C1;
	}

	// Token: 0x060038ED RID: 14573 RVA: 0x002E5600 File Offset: 0x002E4600
	private new static bool ᜁ(sprἂ A_0)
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
		return A_0 is spr\u1758;
	}

	// Token: 0x060038EE RID: 14574 RVA: 0x002E5644 File Offset: 0x002E4644
	internal new void ᜀ(bool A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x04002A80 RID: 10880
	private new bool ᜀ;

	// Token: 0x04002A81 RID: 10881
	private new bool ᜁ;

	// Token: 0x04002A82 RID: 10882
	private sprត ᜂ;

	// Token: 0x04002A83 RID: 10883
	private sprឫ ᜃ;
}
