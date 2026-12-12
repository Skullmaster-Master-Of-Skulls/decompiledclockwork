using System;
using System.Drawing;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.Tables;

// Token: 0x0200046A RID: 1130
internal class sprᝧ : spr\u232A
{
	// Token: 0x06001D08 RID: 7432 RVA: 0x0016262C File Offset: 0x0016162C
	public PdfTable ᜁ()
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
		return base.ᜂ() as PdfTable;
	}

	// Token: 0x06001D09 RID: 7433 RVA: 0x00162674 File Offset: 0x00161674
	internal sprᝧ(PdfTable A_0)
		: base(A_0)
	{
	}

	// Token: 0x06001D0A RID: 7434 RVA: 0x00162688 File Offset: 0x00161688
	public void ᜀ(PdfCanvas A_0, PointF A_1)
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
		RectangleF rectangleF = new RectangleF(A_1, SizeF.Empty);
		this.ᜀ(A_0, rectangleF);
	}

	// Token: 0x06001D0B RID: 7435 RVA: 0x001626D8 File Offset: 0x001616D8
	public void ᜀ(PdfCanvas A_0, RectangleF A_1)
	{
		int num = 18;
		if (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				float width = A_0.ClientSize.Width;
				float x = A_1.X;
				PdfLayoutParams pdfLayoutParams = new PdfLayoutParams();
				pdfLayoutParams.Bounds = A_1;
				this.ᜅ = A_0;
				this.ᜀ(pdfLayoutParams);
				return;
			}
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf78f\ue091\uf593\ue695\uf097\uf399ﾛ\ued9d", num));
	}

	// Token: 0x06001D0C RID: 7436 RVA: 0x00162768 File Offset: 0x00161768
	protected override PdfLayoutResult ᜀ(PdfLayoutParams A_0)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 48;
			for (;;)
			{
				bool flag;
				bool flag2;
				sprᝧ.ᜀ ᜀ;
				int num4;
				LightTableEndPageLayoutEventArgs e;
				bool flag3;
				PdfTableLayoutFormat pdfTableLayoutFormat;
				PdfTableStyle style;
				int num5;
				PdfTableLayoutResult pdfTableLayoutResult;
				switch (num2)
				{
				case 0:
					num2 = 22;
					continue;
				case 1:
				{
					float num3 = this.ᜄ.Width - this.ᜆ.X;
					num2 = 5;
					continue;
				}
				case 2:
				{
					if (this.ᜋ < this.ᜊ)
					{
						num2 = 34;
						continue;
					}
					int count = this.ᜁ().Columns.Count;
					num2 = 38;
					continue;
				}
				case 3:
					goto IL_0173;
				case 4:
					goto IL_029C;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_04DB;
					default:
					{
						if (false)
						{
						}
						float num3;
						if (num3 < 0f)
						{
							num2 = 26;
							continue;
						}
						this.ᜆ.Width = num3;
						num2 = 41;
						continue;
					}
					}
					break;
				case 6:
				{
					int count;
					if (this.ᜊ < count)
					{
						num2 = 43;
						continue;
					}
					goto IL_029E;
				}
				case 7:
					flag = false;
					goto IL_0550;
				case 8:
					if (this.ᜋ == 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_01BB;
				case 9:
					if (A_0.Format.UsePaginateBounds)
					{
						num2 = 39;
						continue;
					}
					goto IL_0379;
				case 10:
					this.ᜄ = ((this.ᜃ != null) ? this.ᜃ.GetClientSize() : this.ᜅ.ClientSize);
					flag2 = false;
					num4 = ᜀ.ᜄ;
					this.ᜆ = base.ᜂ(A_0);
					num2 = 49;
					continue;
				case 11:
					this.ᜋ = this.ᜁ().Columns.Count - 1;
					num2 = 17;
					continue;
				case 12:
					if (e != null)
					{
						num2 = 35;
						continue;
					}
					num2 = 7;
					continue;
				case 13:
					if (!flag3)
					{
						num2 = 33;
						continue;
					}
					goto IL_0560;
				case 14:
					if (!flag3)
					{
						num2 = 23;
						continue;
					}
					goto IL_05A8;
				case 15:
					goto IL_0560;
				case 16:
					this.ᜊ = pdfTableLayoutFormat.StartColumnIndex;
					this.ᜋ = pdfTableLayoutFormat.EndColumnIndex;
					num2 = 3;
					continue;
				case 17:
					goto IL_01BB;
				case 18:
					num2 = 9;
					continue;
				case 19:
					num5 = style.HeaderRowCount;
					goto IL_049D;
				case 20:
					if (ᜀ.ᜂ)
					{
						num2 = 31;
						continue;
					}
					this.ᜃ = base.ᜀ(this.ᜃ);
					num2 = 10;
					continue;
				case 21:
					if (pdfTableLayoutFormat != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_0173;
				case 22:
					num5 = 0;
					goto IL_049D;
				case 23:
					if (true)
					{
					}
					num2 = 20;
					continue;
				case 24:
					num2 = 6;
					continue;
				case 25:
					goto IL_0379;
				case 26:
					goto IL_03FE;
				case 27:
					goto IL_04C2;
				case 28:
					flag = e.Cancel;
					goto IL_0550;
				case 29:
					num2 = 46;
					continue;
				case 30:
					this.ᜆ.Y = 0f;
					num2 = 27;
					continue;
				case 31:
					goto IL_05A8;
				case 32:
					if (style.HeaderSource != PdfHeaderSource.Rows)
					{
						num2 = 0;
						continue;
					}
					num2 = 19;
					continue;
				case 33:
					ᜀ = this.ᜀ(num4, A_0, flag2);
					e = this.ᜀ(ᜀ);
					num2 = 12;
					continue;
				case 34:
					goto IL_01E1;
				case 35:
					num2 = 28;
					continue;
				case 36:
					this.ᜄ = ((this.ᜃ != null) ? this.ᜃ.GetClientSize() : this.ᜅ.ClientSize);
					this.ᜆ = A_0.Bounds;
					pdfTableLayoutResult = null;
					ᜀ = null;
					num2 = 45;
					continue;
				case 37:
				{
					int count;
					if (this.ᜋ < count)
					{
						num2 = 29;
						continue;
					}
					goto IL_029E;
				}
				case 38:
					if (this.ᜊ >= 0)
					{
						num2 = 24;
						continue;
					}
					goto IL_029E;
				case 39:
					this.ᜆ = base.ᜂ(A_0);
					num2 = 25;
					continue;
				case 40:
					goto IL_0103;
				case 41:
					goto IL_042F;
				case 42:
					return pdfTableLayoutResult;
				case 43:
					num2 = 37;
					continue;
				case 44:
					if (this.ᜆ.Width <= 0f)
					{
						num2 = 1;
						continue;
					}
					goto IL_042F;
				case 45:
					if (pdfTableLayoutFormat != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_0379;
				case 46:
				{
					int count;
					if (this.ᜋ - this.ᜊ > count)
					{
						num2 = 4;
						continue;
					}
					this.ᜉ = -2;
					this.ᜀ = null;
					this.ᜁ = null;
					this.ᜃ = A_0.Page;
					num2 = 36;
					continue;
				}
				case 47:
					goto IL_04C2;
				case 49:
					if (this.ᜆ.Height == 0f)
					{
						num2 = 30;
						continue;
					}
					goto IL_04C2;
				}
				if (A_0 == null)
				{
					num2 = 40;
					continue;
				}
				pdfTableLayoutFormat = this.ᜀ(A_0.Format);
				num2 = 21;
				continue;
				IL_0173:
				num2 = 8;
				continue;
				IL_01BB:
				num2 = 2;
				continue;
				IL_0379:
				num2 = 44;
				continue;
				IL_042F:
				A_0.Bounds = this.ᜆ;
				style = this.ᜁ().Style;
				this.ᜇ = style.CellSpacing;
				num2 = 32;
				continue;
				IL_049D:
				num4 = num5;
				this.ᜂ = this.ᜀ(A_0.Bounds);
				flag2 = true;
				num2 = 47;
				continue;
				IL_04DB:
				num2 = 13;
				continue;
				IL_04C2:
				flag3 = this.ᜀ(this.ᜃ, ref this.ᜆ, ref num4);
				e = null;
				goto IL_04DB;
				IL_0550:
				flag3 = flag;
				num2 = 15;
				continue;
				IL_0560:
				num2 = 14;
				continue;
				IL_05A8:
				pdfTableLayoutResult = this.ᜁ(ᜀ);
				num2 = 42;
			}
			IL_0103:
			throw new ArgumentNullException(PdfNamedAction.b("\uf685\ue987\uf889\ued8b\ue38d", num));
			IL_01E1:
			throw new PdfTableException(PdfNamedAction.b("쎅\ue687\uee89겋\ued8dﾏﺑ\ue193ﮕ\uf697몙\uf59b\uf09d쒟잡\udca3蚥솧\ud9a9貫슭햯솱잳隵첷특\uddbb킽\ue0bf뇁냃Ʂ뫇뻉\ueccb귍뿏뻑ꇓ믕뛗龎뗛냝蓟蟡鳣죥", num));
			IL_029C:
			IL_029E:
			throw new PdfTableException(PdfNamedAction.b("튅\ue087\uef89겋ﶍ\uf58fﺑ\uf193\uf595\uec97ﾙ\uf89b뺝쎟춡좣펥얧쒩\udfab躭톯삱톳隵ힷ쾹좻麽꾿꓁\ue4c3닅ꃇ꿉\ueccbꯍ꣏믑ꟓꋕ뇗듙믛ﻝ鋟菡諣臥跧쓩", num));
			IL_03FE:
			throw new PdfTableException(PdfNamedAction.b("\ue585\ue987\ue489겋\ue08dﾏ\ue691뒓\uf295\uea97ﮙ\ueb9b뺝풟쎡욣쪥춧誩쎫\udbad쒯솱\uddb3튵\uddb7骹펻\ud8bd\ue0bf뛁곃ꏅ\ue8c7뫉귋꧍뗏ﳑ", num));
		}
		}
	}

	// Token: 0x06001D0D RID: 7437 RVA: 0x00162DE8 File Offset: 0x00161DE8
	private PdfTableLayoutFormat ᜀ(PdfTextLayout A_0)
	{
		PdfTableLayoutFormat pdfTableLayoutFormat;
		for (;;)
		{
			IL_001C:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_004A:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				pdfTableLayoutFormat = A_0 as PdfTableLayoutFormat;
				num = 4;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					goto IL_0063;
				case 2:
					if (pdfTableLayoutFormat == null)
					{
						num = 3;
						continue;
					}
					return pdfTableLayoutFormat;
				case 3:
					pdfTableLayoutFormat = new PdfTableLayoutFormat(A_0);
					num = 1;
					continue;
				case 4:
					goto IL_0047;
				}
				goto IL_001C;
			}
			IL_0047:
			if (A_0 != null)
			{
				goto IL_004A;
			}
			return pdfTableLayoutFormat;
		}
		IL_0063:
		if (true)
		{
		}
		return pdfTableLayoutFormat;
	}

	// Token: 0x06001D0E RID: 7438 RVA: 0x00162E84 File Offset: 0x00161E84
	private PdfTableLayoutResult ᜁ(sprᝧ.ᜀ A_0)
	{
		int num = 2;
		PdfPageBase pdfPageBase2;
		for (;;)
		{
			PdfPageBase pdfPageBase;
			switch (num)
			{
			case 0:
				if (A_0 == null)
				{
					num = 3;
					continue;
				}
				num = 7;
				continue;
			case 1:
				num = 5;
				continue;
			case 3:
				num = 4;
				continue;
			case 4:
				goto IL_0069;
			case 5:
				pdfPageBase = this.ᜃ;
				goto IL_00AD;
			case 6:
				pdfPageBase = A_0.ᜀ;
				goto IL_00AD;
			case 7:
				goto IL_0078;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0069;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num = 1;
					continue;
				}
				num = 6;
				continue;
			}
			IL_00AD:
			pdfPageBase2 = pdfPageBase;
			num = 0;
		}
		IL_0069:
		RectangleF empty = RectangleF.Empty;
		goto IL_00C9;
		IL_0078:
		empty = A_0.ᜁ;
		IL_00C9:
		RectangleF rectangleF = empty;
		return new PdfTableLayoutResult(pdfPageBase2, rectangleF, A_0.ᜄ, this.ᜁ);
	}

	// Token: 0x06001D0F RID: 7439 RVA: 0x00162F70 File Offset: 0x00161F70
	private sprᝧ.ᜀ ᜀ(int A_0, PdfLayoutParams A_1, bool A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = A_0;
				RectangleF rectangleF = this.ᜆ;
				int num3 = 24;
				for (;;)
				{
					PdfTableStyle style;
					bool flag;
					bool flag2;
					RectangleF rectangleF2;
					PdfPen borderPen;
					float num4;
					bool flag3;
					bool flag4;
					bool flag5;
					string[] array;
					string[] array2;
					PdfCanvas canvas;
					PdfCanvas pdfCanvas;
					bool flag7;
					int headerRowCount;
					sprᝧ.ᜀ ᜀ;
					switch (num3)
					{
					case 0:
						flag = style.RepeatHeader;
						goto IL_02DD;
					case 1:
						goto IL_0924;
					case 2:
						goto IL_04D0;
					case 3:
						if (flag2)
						{
							num3 = 29;
							continue;
						}
						goto IL_04B8;
					case 4:
						rectangleF2.Height -= borderPen.Width / 2f;
						num3 = 10;
						continue;
					case 5:
						num3 = 48;
						continue;
					case 6:
						if (borderPen != null)
						{
							num3 = 52;
							continue;
						}
						goto IL_0869;
					case 7:
						if (A_1.Format == null)
						{
							num3 = 47;
							continue;
						}
						num3 = 43;
						continue;
					case 8:
						if (!flag2)
						{
							num3 = 46;
							continue;
						}
						goto IL_0371;
					case 9:
						goto IL_084B;
					case 10:
						goto IL_0727;
					case 11:
						goto IL_0869;
					case 12:
						if (num4 > 0f)
						{
							num3 = 21;
							continue;
						}
						goto IL_0634;
					case 13:
						if (!flag3)
						{
							num3 = 28;
							continue;
						}
						goto IL_0926;
					case 14:
						flag3 |= num4 <= 0f && (A_0 == num2 || flag4);
						flag5 = flag5 || flag3;
						num3 = 45;
						continue;
					case 15:
						num3 = 73;
						continue;
					case 16:
						rectangleF.Height = this.ᜄ.Height - rectangleF.Y;
						num3 = 50;
						continue;
					case 17:
						if (flag4)
						{
							num3 = 56;
							continue;
						}
						goto IL_0413;
					case 18:
						flag4 = false;
						num2 = A_0;
						this.ᜀ = array;
						num3 = 40;
						continue;
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04A0;
						default:
						{
							if (false)
							{
							}
							rectangleF.Y += this.ᜇ;
							rectangleF.Height -= this.ᜇ;
							bool flag6 = this.ᜀ(A_1, ref num2, array2, rectangleF, out num4, flag4, out flag5);
							rectangleF.Y += num4;
							rectangleF.Height -= num4;
							flag5 = flag5 || flag6;
							num3 = 14;
							continue;
						}
						}
						break;
					case 20:
						canvas = this.ᜅ;
						goto IL_0403;
					case 21:
						rectangleF.Y += this.ᜇ;
						num3 = 74;
						continue;
					case 22:
						if (this.ᜃ == null)
						{
							num3 = 60;
							continue;
						}
						num3 = 71;
						continue;
					case 23:
						num2 = 0;
						num3 = 34;
						continue;
					case 24:
						if (rectangleF.Height == 0f)
						{
							num3 = 66;
							continue;
						}
						goto IL_01E2;
					case 25:
						rectangleF = sprᝧ.ᜀ(rectangleF, borderPen, style.BorderOverlapStyle);
						num3 = 79;
						continue;
					case 26:
						if (true)
						{
						}
						if (flag4)
						{
							num3 = 77;
							continue;
						}
						goto IL_03B4;
					case 27:
						num3 = 0;
						continue;
					case 28:
						num3 = 75;
						continue;
					case 29:
						num2 = -1;
						array2 = this.ᜁ().ᜆ();
						num3 = 39;
						continue;
					case 30:
						if (flag4)
						{
							num3 = 53;
							continue;
						}
						goto IL_04B8;
					case 31:
						if (borderPen != null)
						{
							num3 = 5;
							continue;
						}
						goto IL_0741;
					case 32:
						if (flag5)
						{
							num3 = 70;
							continue;
						}
						num3 = 17;
						continue;
					case 33:
						if (!A_2)
						{
							num3 = 27;
							continue;
						}
						num3 = 35;
						continue;
					case 34:
						goto IL_0371;
					case 35:
						flag = true;
						goto IL_02DD;
					case 36:
						flag = false;
						goto IL_02DD;
					case 37:
					{
						float num5 = (float)borderPen.Color.A / 255f;
						pdfCanvas.Save();
						pdfCanvas.SetTransparency(num5);
						pdfCanvas.DrawRectangle(borderPen, rectangleF2);
						pdfCanvas.Restore();
						num3 = 11;
						continue;
					}
					case 38:
						if (style.ShowHeader)
						{
							num3 = 61;
							continue;
						}
						num3 = 36;
						continue;
					case 39:
						if (array2 == null)
						{
							num3 = 18;
							continue;
						}
						goto IL_04A0;
					case 40:
						goto IL_0413;
					case 41:
						goto IL_04D0;
					case 42:
						goto IL_0413;
					case 43:
						flag7 = A_1.Format.Layout == PdfLayoutType.OnePage;
						goto IL_08B6;
					case 44:
						if (borderPen != null)
						{
							num3 = 25;
							continue;
						}
						goto IL_0233;
					case 45:
						goto IL_05CE;
					case 46:
						num3 = 54;
						continue;
					case 47:
						num3 = 80;
						continue;
					case 48:
						if (style.BorderOverlapStyle == PdfBorderOverlapStyle.Overlap)
						{
							num3 = 4;
							continue;
						}
						goto IL_0727;
					case 49:
						rectangleF.Y += borderPen.Width;
						num3 = 58;
						continue;
					case 50:
						goto IL_01E2;
					case 51:
						goto IL_0371;
					case 52:
						num3 = 72;
						continue;
					case 53:
						num3 = 3;
						continue;
					case 54:
						if (headerRowCount > 0)
						{
							num3 = 23;
							continue;
						}
						flag4 = false;
						num3 = 51;
						continue;
					case 55:
						goto IL_05CE;
					case 56:
						num3 = 76;
						continue;
					case 57:
						if (borderPen != null)
						{
							num3 = 49;
							continue;
						}
						goto IL_0675;
					case 58:
						goto IL_0675;
					case 59:
						goto IL_03B4;
					case 60:
						num3 = 20;
						continue;
					case 61:
						num3 = 33;
						continue;
					case 62:
						goto IL_0413;
					case 63:
						num3 = 8;
						continue;
					case 64:
						if (array2 != null)
						{
							num3 = 19;
							continue;
						}
						ᜀ.ᜂ = true;
						num3 = 55;
						continue;
					case 65:
						goto IL_0741;
					case 66:
						num3 = 69;
						continue;
					case 67:
						num3 = 78;
						continue;
					case 68:
						if (flag4)
						{
							num3 = 63;
							continue;
						}
						goto IL_0371;
					case 69:
						if (this.ᜃ != null)
						{
							num3 = 16;
							continue;
						}
						goto IL_01E2;
					case 70:
						num3 = 12;
						continue;
					case 71:
						canvas = this.ᜃ.Canvas;
						goto IL_0403;
					case 72:
						if (rectangleF2.Bottom < this.ᜄ.Height)
						{
							num3 = 37;
							continue;
						}
						goto IL_0869;
					case 73:
						if (num2 >= headerRowCount)
						{
							num3 = 9;
							continue;
						}
						goto IL_0413;
					case 74:
						goto IL_0634;
					case 75:
						if (this.ᜀ != null)
						{
							num3 = 67;
							continue;
						}
						return ᜀ;
					case 76:
						if (!flag2)
						{
							num3 = 15;
							continue;
						}
						goto IL_084B;
					case 77:
						this.ᜀ = null;
						num3 = 59;
						continue;
					case 78:
						if (flag4)
						{
							num3 = 1;
							continue;
						}
						return ᜀ;
					case 79:
						goto IL_0233;
					case 80:
						flag7 = true;
						goto IL_08B6;
					}
					break;
					IL_01E2:
					RectangleF rectangleF3 = rectangleF;
					style = this.ᜁ().Style;
					borderPen = style.BorderPen;
					num3 = 44;
					continue;
					IL_0233:
					rectangleF.Height -= this.ᜇ;
					rectangleF.Width -= this.ᜇ;
					num4 = 0f;
					ᜀ = new sprᝧ.ᜀ();
					flag3 = false;
					num3 = 38;
					continue;
					IL_02DD:
					flag4 = flag;
					flag2 = style.HeaderSource != PdfHeaderSource.Rows;
					headerRowCount = style.HeaderRowCount;
					num3 = 68;
					continue;
					IL_0371:
					array = this.ᜀ;
					num3 = 26;
					continue;
					IL_03B4:
					num3 = 22;
					continue;
					IL_0403:
					pdfCanvas = canvas;
					num3 = 42;
					continue;
					IL_0413:
					array2 = null;
					num3 = 30;
					continue;
					IL_04A0:
					array2 = this.ᜀ(array2);
					num3 = 2;
					continue;
					IL_04B8:
					array2 = this.ᜀ(num2, A_1);
					num3 = 41;
					continue;
					IL_04D0:
					flag5 = array2 == null;
					num3 = 64;
					continue;
					IL_05CE:
					num3 = 32;
					continue;
					IL_0634:
					num3 = 57;
					continue;
					IL_0675:
					ᜀ.ᜀ = this.ᜃ;
					ᜀ.ᜃ = A_0;
					ᜀ.ᜄ = num2;
					ᜀ.ᜁ = rectangleF3;
					ᜀ.ᜁ.Height = rectangleF.Y - rectangleF3.Y;
					rectangleF2 = ᜀ.ᜁ;
					num3 = 31;
					continue;
					IL_0727:
					rectangleF2 = sprᝧ.ᜀ(rectangleF2, borderPen, PdfBorderOverlapStyle.Overlap);
					num3 = 65;
					continue;
					IL_0741:
					num3 = 6;
					continue;
					IL_084B:
					flag4 = false;
					num2 = A_0;
					this.ᜀ = array;
					num3 = 62;
					continue;
					IL_0869:
					num3 = 7;
					continue;
					IL_08B6:
					bool flag8 = flag7;
					ᜀ.ᜂ = flag8;
					num3 = 13;
				}
			}
			IL_0924:
			IL_0926:
			throw new PdfTableException(PdfNamedAction.b("ᵽ\ue17f\uec81ꒃ\ue885\ue787ﺉ겋\uea8d\ue28f\uf391\ue393뚕\uec97ﮙﺛ\uf29d얟躡蒣쒥춧즩춫\udbad쎯ힱ钳습킷\udfb9캻\udbbd\ue0bfꯁ럃\ue6c5ꛇꗉ룋\ueecd뗏병믓ꏕ뿗닙ﳛ귝郟菡蟣菥죧賩菫鳭탯鯱胳\ud8f5", num));
		}
	}

	// Token: 0x06001D10 RID: 7440 RVA: 0x001638BC File Offset: 0x001628BC
	private string[] ᜀ(string[] A_0)
	{
		string[] array;
		for (;;)
		{
			array = A_0;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜋ == 0)
					{
						num = 3;
						continue;
					}
					goto IL_0064;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0062;
					default:
						if (false)
						{
						}
						if (A_0 != null)
						{
							num = 4;
							continue;
						}
						return array;
					}
					break;
				case 2:
					goto IL_0064;
				case 3:
					if (true)
					{
					}
					num = 6;
					continue;
				case 4:
					goto IL_0062;
				case 5:
					return array;
				case 6:
					if (this.ᜊ != 0)
					{
						num = 2;
						continue;
					}
					return array;
				}
				break;
				IL_0062:
				num = 0;
				continue;
				IL_0064:
				int num2 = this.ᜋ - this.ᜊ + 1;
				array = new string[num2];
				Array.Copy(A_0, this.ᜊ, array, 0, num2);
				num = 5;
			}
		}
		return array;
	}

	// Token: 0x06001D11 RID: 7441 RVA: 0x001639AC File Offset: 0x001629AC
	private static RectangleF ᜀ(RectangleF A_0, PdfPen A_1, PdfBorderOverlapStyle A_2)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_2 == PdfBorderOverlapStyle.Inside)
				{
					goto IL_00DD;
				}
				goto IL_010F;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DD;
				default:
					goto IL_00C3;
				}
				break;
			case 2:
			{
				if (true)
				{
				}
				float width;
				float num3 = width * 2f;
				A_0.X += width;
				A_0.Y += width;
				A_0.Width -= num3;
				A_0.Height -= num3;
				num2 = 1;
				continue;
			}
			case 4:
				if (A_2 == PdfBorderOverlapStyle.Overlap)
				{
					num2 = 6;
					continue;
				}
				num2 = 0;
				continue;
			case 5:
				return A_0;
			case 6:
			{
				float width;
				float num4 = width / 2f;
				A_0.X += num4;
				A_0.Y += num4;
				A_0.Width -= width;
				A_0.Height -= width;
				num2 = 5;
				continue;
			}
			case 7:
			{
				float width = A_1.Width;
				num2 = 4;
				continue;
			}
			}
			if (A_1 != null)
			{
				num2 = 7;
				continue;
			}
			return A_0;
			IL_00DD:
			num2 = 2;
		}
		IL_00C3:
		if (false)
		{
		}
		return A_0;
		IL_010F:
		throw new ArgumentException(PdfNamedAction.b("힁\uea83\uf585ﶇ憎ﲋ\ue18d\ue28f\ue691\uf193\uf295뢗\uf599\uea9bﮝ튟캡얣횥袧\ud9a9\ud8ab\ud7ad\udcafힱ骳", num));
	}

	// Token: 0x06001D12 RID: 7442 RVA: 0x00163B30 File Offset: 0x00162B30
	private bool ᜀ(PdfLayoutParams A_0, ref int A_1, string[] A_2, RectangleF A_3, out float A_4, bool A_5, out bool A_6)
	{
		switch (0)
		{
		default:
		{
			PdfStringLayoutResult[] array;
			bool flag7;
			for (;;)
			{
				int num = this.ᜂ.Length;
				array = null;
				bool flag;
				PdfCellStyle pdfCellStyle = this.ᜀ(A_1, A_5, out flag);
				BeginRowLayoutEventArgs e = this.ᜀ(A_1, pdfCellStyle);
				bool flag2 = false;
				this.ᜈ = null;
				A_4 = 0f;
				int num2 = 50;
				for (;;)
				{
					PdfCanvas canvas;
					RectangleF rectangleF;
					PdfCanvas pdfCanvas;
					int num3;
					string text;
					bool flag3;
					bool flag4;
					bool flag5;
					bool flag6;
					int num5;
					PdfStringLayoutResult pdfStringLayoutResult;
					string remainder;
					switch (num2)
					{
					case 0:
						goto IL_0448;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0345;
						default:
							if (false)
							{
							}
							this.ᜀ = null;
							A_1++;
							num2 = 72;
							continue;
						}
						break;
					case 2:
						canvas = this.ᜃ.Canvas;
						goto IL_02FD;
					case 3:
					{
						rectangleF.X += this.ᜇ;
						BeginCellLayoutEventArgs e2 = this.ᜁ(pdfCanvas, A_1, num3, rectangleF, text);
						num2 = 61;
						continue;
					}
					case 4:
						if (flag)
						{
							num2 = 18;
							continue;
						}
						goto IL_0778;
					case 5:
						A_4 = 0f;
						num2 = 63;
						continue;
					case 6:
						rectangleF.X += rectangleF.Width;
						num2 = 8;
						continue;
					case 7:
						num2 = 51;
						continue;
					case 8:
						goto IL_0868;
					case 9:
						A_6 = e.Cancel;
						flag2 = e.Skip;
						this.ᜈ = e.ColumnSpanMap;
						pdfCellStyle = e.CellStyle;
						this.ᜀ();
						A_4 = Math.Max(e.MinimalHeight, A_4);
						num2 = 73;
						continue;
					case 10:
						flag3 = false;
						goto IL_07ED;
					case 11:
					{
						float num4;
						if (num4 > this.ᜄ.Height)
						{
							num2 = 26;
							continue;
						}
						goto IL_02D1;
					}
					case 12:
						goto IL_0400;
					case 13:
						goto IL_0540;
					case 14:
						num2 = 29;
						continue;
					case 15:
						goto IL_033F;
					case 16:
						if (num3 >= num)
						{
							num2 = 48;
							continue;
						}
						rectangleF.Width = this.ᜀ(num3);
						num2 = 22;
						continue;
					case 17:
						if (!flag2)
						{
							num2 = 66;
							continue;
						}
						A_4 = 0f;
						num2 = 58;
						continue;
					case 18:
						flag4 = true;
						num2 = 74;
						continue;
					case 19:
						if (!flag5)
						{
							num2 = 6;
							continue;
						}
						goto IL_0868;
					case 20:
						if (flag6)
						{
							num2 = 49;
							continue;
						}
						goto IL_0448;
					case 21:
						if (!flag5)
						{
							num2 = 75;
							continue;
						}
						goto IL_0540;
					case 22:
						if (this.ᜈ != null)
						{
							num2 = 71;
							continue;
						}
						num2 = 10;
						continue;
					case 23:
						goto IL_0673;
					case 24:
						if (num5 == num)
						{
							num2 = 5;
							continue;
						}
						goto IL_023A;
					case 25:
						flag4 = false;
						num2 = 27;
						continue;
					case 26:
						num2 = 44;
						continue;
					case 27:
						if (e != null)
						{
							num2 = 46;
							continue;
						}
						goto IL_06D2;
					case 28:
						if (this.ᜃ == null)
						{
							num2 = 14;
							continue;
						}
						num2 = 2;
						continue;
					case 29:
						canvas = this.ᜅ;
						goto IL_02FD;
					case 30:
						num2 = 36;
						continue;
					case 31:
						goto IL_0724;
					case 32:
						if (A_5)
						{
							num2 = 38;
							continue;
						}
						goto IL_0778;
					case 33:
						flag7 = true;
						num2 = 15;
						continue;
					case 34:
						if (!flag7)
						{
							num2 = 1;
							continue;
						}
						this.ᜀ = A_2;
						num2 = 69;
						continue;
					case 35:
					{
						BeginCellLayoutEventArgs e2;
						flag6 = e2.Skip;
						num2 = 52;
						continue;
					}
					case 36:
						if (!pdfStringLayoutResult.Empty)
						{
							num2 = 25;
							continue;
						}
						goto IL_081C;
					case 37:
						goto IL_05B3;
					case 38:
						num2 = 4;
						continue;
					case 39:
						if (A_4 > 0f)
						{
							num2 = 7;
							continue;
						}
						goto IL_06F6;
					case 40:
						if (remainder != string.Empty)
						{
							num2 = 33;
							continue;
						}
						goto IL_033F;
					case 41:
						return true;
					case 42:
						num2 = 47;
						continue;
					case 43:
						goto IL_0627;
					case 44:
						if (this.ᜃ != null)
						{
							num2 = 41;
							continue;
						}
						goto IL_02D1;
					case 45:
						goto IL_06D2;
					case 46:
						flag4 = e.IgnoreColumnFormat;
						num2 = 45;
						continue;
					case 47:
						if (!flag6)
						{
							num2 = 30;
							continue;
						}
						goto IL_081C;
					case 48:
						if (true)
						{
						}
						num2 = 70;
						continue;
					case 49:
						num5++;
						num2 = 0;
						continue;
					case 50:
						if (e != null)
						{
							num2 = 9;
							continue;
						}
						A_6 = false;
						num2 = 37;
						continue;
					case 51:
					{
						if (A_6)
						{
							num2 = 23;
							continue;
						}
						A_3.Height = A_4;
						float num4 = A_3.Y + A_3.Height;
						num2 = 11;
						continue;
					}
					case 52:
						goto IL_01A3;
					case 53:
						goto IL_0724;
					case 54:
					{
						float num6 = this.ᜀ(A_0, A_1, A_2, A_3, out array, pdfCellStyle);
						num2 = 64;
						continue;
					}
					case 55:
						num2 = 40;
						continue;
					case 56:
						if (!flag5)
						{
							num2 = 3;
							continue;
						}
						goto IL_0448;
					case 57:
						if (remainder != null)
						{
							num2 = 55;
							continue;
						}
						goto IL_033F;
					case 58:
						goto IL_04F1;
					case 59:
						if (!A_6)
						{
							num2 = 54;
							continue;
						}
						goto IL_0400;
					case 60:
						if (!flag2)
						{
							num2 = 42;
							continue;
						}
						goto IL_081C;
					case 61:
					{
						BeginCellLayoutEventArgs e2;
						if (e2 != null)
						{
							num2 = 35;
							continue;
						}
						goto IL_01A3;
					}
					case 62:
						goto IL_0627;
					case 63:
						goto IL_023A;
					case 64:
					{
						float num6;
						if (num6 > 0f)
						{
							num2 = 65;
							continue;
						}
						A_4 = num6;
						num2 = 43;
						continue;
					}
					case 65:
					{
						float num6;
						A_4 = Math.Max(num6, A_4);
						num2 = 62;
						continue;
					}
					case 66:
						num3 = 0;
						num2 = 53;
						continue;
					case 67:
						goto IL_081C;
					case 68:
						flag3 = this.ᜈ[num3] < 0;
						goto IL_07ED;
					case 69:
						goto IL_053B;
					case 70:
						goto IL_04F1;
					case 71:
						num2 = 68;
						continue;
					case 72:
						goto IL_0590;
					case 73:
						goto IL_05B3;
					case 74:
						goto IL_0778;
					case 75:
						this.ᜀ(pdfCanvas, A_1, num3, rectangleF, text);
						num2 = 13;
						continue;
					}
					break;
					IL_01A3:
					num2 = 20;
					continue;
					IL_023A:
					num2 = 34;
					continue;
					IL_02D1:
					flag7 = false;
					rectangleF = A_3;
					num2 = 28;
					continue;
					IL_02FD:
					pdfCanvas = canvas;
					num5 = 0;
					num2 = 17;
					continue;
					IL_0345:
					num2 = 19;
					continue;
					IL_033F:
					A_2[num3] = remainder;
					goto IL_0345;
					IL_0400:
					num2 = 39;
					continue;
					IL_0448:
					pdfStringLayoutResult = array[num3];
					num2 = 60;
					continue;
					IL_04F1:
					num2 = 24;
					continue;
					IL_0540:
					remainder = pdfStringLayoutResult.Remainder;
					num2 = 57;
					continue;
					IL_05B3:
					num2 = 59;
					continue;
					IL_0627:
					this.ᜁ = array;
					num2 = 12;
					continue;
					IL_06D2:
					num2 = 32;
					continue;
					IL_0724:
					num2 = 16;
					continue;
					IL_0778:
					pdfStringLayoutResult = this.ᜀ(pdfStringLayoutResult, rectangleF, A_1, num3, pdfCellStyle, flag4);
					num2 = 67;
					continue;
					IL_07ED:
					flag5 = flag3;
					text = A_2[num3];
					flag6 = false;
					num2 = 56;
					continue;
					IL_081C:
					num2 = 21;
					continue;
					IL_0868:
					num3++;
					num2 = 31;
				}
			}
			IL_053B:
			IL_0590:
			goto IL_08D3;
			IL_0673:
			IL_06F6:
			bool flag8 = this.ᜀ(array);
			return flag8 | (this.ᜄ.Height - A_3.Y <= 0f);
			IL_08D3:
			A_6 = this.ᜀ(A_1, !flag7, A_3);
			return flag7;
		}
		}
	}

	// Token: 0x06001D13 RID: 7443 RVA: 0x00164424 File Offset: 0x00163424
	private void ᜀ()
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				if (true)
				{
				}
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_01B1;
				case 1:
					num2 = 13;
					continue;
				case 2:
					return;
				case 3:
					goto IL_015E;
				case 4:
				{
					int num4;
					if (num3 < num4)
					{
						num2 = 1;
						continue;
					}
					goto IL_01B1;
				}
				case 5:
					goto IL_00AE;
				case 6:
					goto IL_00FE;
				case 8:
				{
					int num5;
					if (num3 >= num5)
					{
						goto IL_014D;
					}
					int num6 = this.ᜈ[num3];
					num2 = 15;
					continue;
				}
				case 9:
					goto IL_013D;
				case 10:
				{
					int num5 = this.ᜈ.Length;
					num3 = 0;
					num2 = 9;
					continue;
				}
				case 11:
					goto IL_015E;
				case 12:
					goto IL_013D;
				case 13:
				{
					int num5;
					if (num3 >= num5)
					{
						num2 = 0;
						continue;
					}
					this.ᜈ[num3] = -1;
					num3++;
					num2 = 3;
					continue;
				}
				case 14:
				{
					int num6;
					if (num6 < 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_00FE;
				}
				case 15:
				{
					int num6;
					if (num6 > 1)
					{
						num2 = 16;
						continue;
					}
					num2 = 14;
					continue;
				}
				case 16:
				{
					int num6;
					int num4 = num6 + num3;
					num3++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014D;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				}
				}
				if (this.ᜈ != null)
				{
					num2 = 10;
					continue;
				}
				return;
				IL_00FE:
				num3++;
				num2 = 12;
				continue;
				IL_013D:
				num2 = 8;
				continue;
				IL_014D:
				num2 = 2;
				continue;
				IL_015E:
				num2 = 4;
				continue;
				IL_01B1:
				num3--;
				num2 = 6;
			}
			IL_00AE:
			throw new PdfTableException(PdfNamedAction.b("㙾\uef80\uf582\ue484\ueb86\ue088\uef8a권ﲎ\ue190\uf292ﮔ랖\uf498漢\ued9c놞", num));
		}
		}
	}

	// Token: 0x06001D14 RID: 7444 RVA: 0x00164618 File Offset: 0x00163618
	private bool ᜀ(PdfStringLayoutResult[] A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = 8;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_0064;
					case 1:
					{
						PdfStringLayoutResult pdfStringLayoutResult;
						if (pdfStringLayoutResult.Remainder != string.Empty)
						{
							num = 4;
							continue;
						}
						goto IL_007E;
					}
					case 2:
					{
						PdfStringLayoutResult pdfStringLayoutResult;
						if (pdfStringLayoutResult.Remainder != null)
						{
							num = 9;
							continue;
						}
						goto IL_007E;
					}
					case 3:
					{
						if (num2 >= A_0.Length)
						{
							num = 7;
							continue;
						}
						PdfStringLayoutResult pdfStringLayoutResult = A_0[num2];
						num = 2;
						continue;
					}
					case 4:
						flag = true;
						num = 6;
						continue;
					case 5:
						return flag;
					case 6:
						return flag;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return flag;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					case 8:
						if (A_0 != null)
						{
							num = 11;
							continue;
						}
						flag = true;
						num = 10;
						continue;
					case 9:
						num = 1;
						continue;
					case 10:
						return flag;
					case 11:
						num2 = 0;
						num = 0;
						continue;
					case 12:
						goto IL_0064;
					}
					break;
					IL_0064:
					num = 3;
					continue;
					IL_007E:
					if (true)
					{
					}
					num2++;
					num = 12;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001D15 RID: 7445 RVA: 0x0016477C File Offset: 0x0016377C
	private float ᜀ(PdfLayoutParams A_0, int A_1, string[] A_2, RectangleF A_3, out PdfStringLayoutResult[] A_4, PdfCellStyle A_5)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			float num3;
			for (;;)
			{
				int num2 = A_2.Length;
				num3 = 0f;
				int num4 = 18;
				for (;;)
				{
					float cellPadding;
					int num5;
					string text;
					SizeF sizeF;
					PdfStringFormat pdfStringFormat;
					bool flag;
					string remainder;
					bool flag2;
					PdfStringLayoutResult pdfStringLayoutResult;
					switch (num4)
					{
					case 0:
						num4 = 4;
						continue;
					case 1:
						goto IL_0248;
					case 2:
						goto IL_04FC;
					case 3:
						if (cellPadding > 0f)
						{
							num4 = 53;
							continue;
						}
						goto IL_054F;
					case 4:
						if (this.ᜈ[num5] < 0)
						{
							num4 = 32;
							continue;
						}
						goto IL_0176;
					case 5:
						if (text != null)
						{
							num4 = 16;
							continue;
						}
						text = string.Empty;
						num4 = 48;
						continue;
					case 6:
						goto IL_03CA;
					case 7:
						this.ᜀ(A_4, num2, A_2);
						this.ᜉ = A_1;
						num3 = 0f;
						num4 = 39;
						continue;
					case 8:
						goto IL_01CA;
					case 9:
						goto IL_01CA;
					case 10:
						goto IL_04FC;
					case 11:
						num4 = 27;
						continue;
					case 12:
						return num3;
					case 13:
						goto IL_04FC;
					case 14:
						num4 = 26;
						continue;
					case 15:
						sizeF.Width = sprᝧ.ᜀ(sizeF.Width, cellPadding, false);
						num4 = 25;
						continue;
					case 16:
						num4 = 38;
						continue;
					case 17:
						if (cellPadding > 0f)
						{
							num4 = 15;
							continue;
						}
						goto IL_04DB;
					case 18:
						if (this.ᜃ != null)
						{
							num4 = 45;
							continue;
						}
						goto IL_05BC;
					case 19:
						pdfStringFormat = A_5.StringFormat;
						num4 = 24;
						continue;
					case 20:
						goto IL_0721;
					case 21:
						goto IL_05BC;
					case 22:
						text = PdfNamedAction.b("놐", num);
						num4 = 36;
						continue;
					case 23:
						num3 = sprᝧ.ᜀ(num3, -cellPadding, false);
						num4 = 35;
						continue;
					case 24:
						goto IL_041F;
					case 25:
						goto IL_04DB;
					case 26:
						flag = A_0.Format.Break == PdfLayoutBreakType.FitElement;
						goto IL_06A6;
					case 27:
						if (this.ᜃ != null)
						{
							num4 = 49;
							continue;
						}
						goto IL_0248;
					case 28:
						if (this.ᜁ().AllowCrossPages)
						{
							num4 = 33;
							continue;
						}
						flag2 = !string.IsNullOrEmpty(remainder);
						num4 = 44;
						continue;
					case 29:
						if (num5 >= num2)
						{
							num4 = 6;
							continue;
						}
						pdfStringLayoutResult = null;
						num4 = 40;
						continue;
					case 30:
						goto IL_0598;
					case 31:
						if (this.ᜉ != A_1)
						{
							num4 = 7;
							continue;
						}
						goto IL_021A;
					case 32:
						pdfStringLayoutResult = new PdfStringLayoutResult();
						pdfStringLayoutResult.ᜂ = SizeF.Empty;
						num4 = 10;
						continue;
					case 33:
						flag2 &= !string.IsNullOrEmpty(remainder);
						if (true)
						{
						}
						num4 = 30;
						continue;
					case 34:
						if (this.ᜃ == null)
						{
							num4 = 20;
							continue;
						}
						pdfStringLayoutResult = new PdfStringLayoutResult();
						pdfStringLayoutResult.ᜁ = text;
						pdfStringLayoutResult.ᜂ = SizeF.Empty;
						num4 = 13;
						continue;
					case 35:
						goto IL_02E8;
					case 36:
						goto IL_045C;
					case 37:
						num4 = 31;
						continue;
					case 38:
						if (text.Equals(string.Empty))
						{
							num4 = 22;
							continue;
						}
						goto IL_045C;
					case 39:
						goto IL_03CA;
					case 40:
						if (this.ᜈ != null)
						{
							num4 = 0;
							continue;
						}
						goto IL_0176;
					case 41:
						if (num3 > 0f)
						{
							num4 = 11;
							continue;
						}
						return num3;
					case 42:
						if (cellPadding > 0f)
						{
							num4 = 23;
							continue;
						}
						goto IL_02E8;
					case 43:
						IL_0243:
						num4 = 34;
						continue;
					case 44:
						goto IL_0598;
					case 45:
						num3 = Math.Min(this.ᜄ.Height - A_3.Y, A_3.Height);
						num4 = 21;
						continue;
					case 46:
						if (pdfStringFormat == null)
						{
							num4 = 19;
							continue;
						}
						goto IL_041F;
					case 47:
						goto IL_054F;
					case 48:
						goto IL_045C;
					case 49:
						num3 = Math.Min(A_3.Height, num3);
						num4 = 1;
						continue;
					case 50:
						if (flag2)
						{
							num4 = 37;
							continue;
						}
						goto IL_021A;
					case 51:
						if (sizeF.Height <= 0f)
						{
							num4 = 43;
							continue;
						}
						goto IL_0721;
					case 52:
						flag = false;
						goto IL_06A6;
					case 53:
						sizeF.Height = sprᝧ.ᜀ(sizeF.Height, cellPadding, false);
						num4 = 47;
						continue;
					case 54:
						if (A_0.Format != null)
						{
							num4 = 14;
							continue;
						}
						num4 = 52;
						continue;
					}
					break;
					IL_0176:
					text = A_2[num5];
					sizeF.Width = this.ᜀ(num5);
					float width;
					bool flag3;
					sizeF.Width = sprᝧ.ᜀ(sizeF.Width, width, flag3);
					num4 = 17;
					continue;
					IL_01CA:
					num4 = 29;
					continue;
					IL_021A:
					num4 = 51;
					continue;
					IL_04FC:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0243;
					default:
						if (false)
						{
						}
						A_4[num5] = pdfStringLayoutResult;
						num5++;
						num4 = 9;
						continue;
					}
					IL_0248:
					num4 = 42;
					continue;
					IL_02E8:
					num3 = sprᝧ.ᜀ(num3, -width, flag3);
					num4 = 12;
					continue;
					IL_03CA:
					num4 = 41;
					continue;
					IL_041F:
					PdfStringLayouter pdfStringLayouter;
					pdfStringLayoutResult = pdfStringLayouter.Layout(text, A_5.Font, pdfStringFormat, sizeF);
					num4 = 54;
					continue;
					IL_045C:
					pdfStringLayouter = new PdfStringLayouter();
					PdfColumnCollection columns;
					pdfStringFormat = columns[num5].StringFormat;
					num4 = 46;
					continue;
					IL_04DB:
					num4 = 5;
					continue;
					IL_054F:
					A_4 = new PdfStringLayoutResult[num2];
					columns = this.ᜁ().Columns;
					num5 = 0;
					num4 = 8;
					continue;
					IL_0598:
					num4 = 50;
					continue;
					IL_05BC:
					sizeF = new SizeF(this.ᜂ[0], num3);
					width = A_5.BorderPen.Width;
					cellPadding = this.ᜁ().Style.CellPadding;
					flag3 = this.ᜁ().Style.BorderOverlapStyle == PdfBorderOverlapStyle.Overlap;
					num3 = 0f;
					sizeF.Height = sprᝧ.ᜀ(sizeF.Height, width, flag3);
					num4 = 3;
					continue;
					IL_06A6:
					flag2 = flag;
					remainder = pdfStringLayoutResult.Remainder;
					num4 = 28;
					continue;
					IL_0721:
					num3 = Math.Max(pdfStringLayoutResult.ActualSize.Height, num3);
					num4 = 2;
				}
			}
			return num3;
		}
		}
	}

	// Token: 0x06001D16 RID: 7446 RVA: 0x00164ED4 File Offset: 0x00163ED4
	private void ᜀ(PdfStringLayoutResult[] A_0, int A_1, string[] A_2)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= A_1)
					{
						num2 = 3;
						continue;
					}
					A_0[num] = new PdfStringLayoutResult
					{
						ᜁ = A_2[num],
						ᜂ = SizeF.Empty
					};
					num++;
					num2 = 1;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					default:
						if (false)
						{
						}
						goto IL_0036;
					}
					break;
				case 2:
					if (true)
					{
					}
					goto IL_0036;
				case 3:
					return;
				}
				break;
				IL_0036:
				num2 = 0;
			}
		}
	}

	// Token: 0x06001D17 RID: 7447 RVA: 0x00164F78 File Offset: 0x00163F78
	private float ᜀ(int A_0)
	{
		switch (0)
		{
		default:
		{
			float num;
			for (;;)
			{
				IL_0047:
				num = this.ᜂ[A_0];
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_008A:
					num2 = 8;
					break;
				default:
					if (false)
					{
					}
					num2 = 6;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 2;
						continue;
					case 1:
					{
						int num3 = this.ᜈ[A_0];
						num2 = 9;
						continue;
					}
					case 2:
					{
						int num4;
						int num5;
						if (num4 >= num5)
						{
							num2 = 11;
							continue;
						}
						float cellSpacing;
						num += this.ᜂ[num4] + cellSpacing;
						this.ᜈ[num4] = -1;
						num4++;
						num2 = 10;
						continue;
					}
					case 3:
						goto IL_0098;
					case 4:
					{
						int num4;
						int num6;
						if (num4 < num6)
						{
							num2 = 0;
							continue;
						}
						return num;
					}
					case 5:
						if (this.ᜈ.Length == this.ᜂ.Length)
						{
							num2 = 1;
							continue;
						}
						return num;
					case 6:
						goto IL_0075;
					case 7:
					{
						if (true)
						{
						}
						int num5 = this.ᜈ.Length;
						int num3;
						int num6 = num3 + A_0;
						float cellSpacing = this.ᜁ().Style.CellSpacing;
						int num4 = A_0 + 1;
						num2 = 3;
						continue;
					}
					case 8:
						num2 = 5;
						continue;
					case 9:
					{
						int num3;
						if (num3 > 1)
						{
							num2 = 7;
							continue;
						}
						return num;
					}
					case 10:
						goto IL_0098;
					case 11:
						return num;
					}
					goto IL_0047;
					IL_0098:
					num2 = 4;
				}
				IL_0075:
				if (this.ᜈ != null)
				{
					goto IL_008A;
				}
				break;
			}
			return num;
		}
		}
	}

	// Token: 0x06001D18 RID: 7448 RVA: 0x00165124 File Offset: 0x00164124
	private static float ᜀ(float A_0, float A_1, bool A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				if (A_0 < 0f)
				{
					num = 2;
					continue;
				}
				return A_0;
			case 2:
				A_0 = 0f;
				num = 5;
				continue;
			case 3:
				goto IL_004B;
			case 4:
				goto IL_0097;
			case 5:
				return A_0;
			case 6:
				A_0 -= A_1;
				num = 3;
				continue;
			}
			if (A_2)
			{
				num = 6;
				continue;
			}
			A_0 -= A_1 * 2f;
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
			IL_004B:
			num = 1;
			continue;
			IL_0097:
			goto IL_004B;
		}
		return A_0;
	}

	// Token: 0x06001D19 RID: 7449 RVA: 0x001651F4 File Offset: 0x001641F4
	private PdfStringLayoutResult ᜀ(PdfStringLayoutResult A_0, RectangleF A_1, int A_2, int A_3, PdfCellStyle A_4, bool A_5)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				RectangleF rectangleF;
				RectangleF rectangleF2;
				float cellPadding;
				PdfCanvas pdfCanvas;
				PdfStringFormat pdfStringFormat;
				PdfStringFormat pdfStringFormat2;
				int num2;
				PdfPen borderPen;
				PdfBrush backgroundBrush;
				bool flag;
				PdfCanvas canvas;
				switch (num)
				{
				case 1:
					goto IL_034A;
				case 2:
					if (this.ᜈ != null)
					{
						num = 6;
						continue;
					}
					goto IL_013B;
				case 3:
					rectangleF.Y = rectangleF2.Y;
					rectangleF.Height = rectangleF2.Height;
					num = 36;
					continue;
				case 4:
					num = 37;
					continue;
				case 5:
					if (cellPadding > 0f)
					{
						num = 31;
						continue;
					}
					goto IL_025A;
				case 6:
					if (true)
					{
					}
					num = 28;
					continue;
				case 7:
					goto IL_03FD;
				case 8:
					goto IL_056F;
				case 9:
					rectangleF.X = rectangleF2.X;
					rectangleF.Width = rectangleF2.Width;
					num = 17;
					continue;
				case 10:
					return A_0;
				case 11:
					goto IL_0527;
				case 12:
					pdfCanvas.ᜀ(A_0, A_4.Font, A_4.TextPen, A_4.TextBrush, rectangleF, pdfStringFormat);
					num = 10;
					continue;
				case 13:
					goto IL_01D3;
				case 14:
					pdfStringFormat2 = A_4.StringFormat;
					goto IL_0584;
				case 15:
					goto IL_025A;
				case 16:
					if (num2 >= A_0.Lines.Length)
					{
						num = 12;
						continue;
					}
					A_0.Lines[num2].Text = PdfFont.ᜀ(A_0.Lines[num2].Text);
					num2++;
					num = 11;
					continue;
				case 17:
					goto IL_03A5;
				case 18:
				{
					float num3 = (float)borderPen.Color.A / 255f;
					pdfCanvas.Save();
					pdfCanvas.SetTransparency(num3);
					pdfCanvas.DrawRectangle(borderPen, null, A_1);
					pdfCanvas.Restore();
					num = 7;
					continue;
				}
				case 19:
				{
					float num4 = this.ᜀ(backgroundBrush);
					pdfCanvas.Save();
					pdfCanvas.SetTransparency(num4);
					pdfCanvas.DrawRectangle(null, backgroundBrush, A_1);
					pdfCanvas.Restore();
					num = 25;
					continue;
				}
				case 20:
					if (borderPen != null)
					{
						num = 18;
						continue;
					}
					goto IL_03FD;
				case 21:
					pdfStringFormat = A_4.StringFormat;
					num = 13;
					continue;
				case 22:
					if (rectangleF.Width <= 0f)
					{
						num = 9;
						continue;
					}
					goto IL_03A5;
				case 23:
					if (!A_5)
					{
						num = 8;
						continue;
					}
					num = 14;
					continue;
				case 24:
					goto IL_0527;
				case 25:
					goto IL_0504;
				case 26:
					if (flag)
					{
						goto IL_034A;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_056F;
					default:
						if (false)
						{
						}
						num = 39;
						continue;
					}
					break;
				case 27:
					if (pdfStringFormat == null)
					{
						num = 21;
						continue;
					}
					goto IL_01D3;
				case 28:
					if (this.ᜈ[A_3] == -1)
					{
						num = 29;
						continue;
					}
					goto IL_013B;
				case 29:
					goto IL_01CE;
				case 30:
				{
					PdfColumn pdfColumn = this.ᜁ().Columns[A_3];
					num = 23;
					continue;
				}
				case 31:
					A_1.X += cellPadding;
					A_1.Y += cellPadding;
					A_1.Width -= cellPadding * 2f;
					A_1.Height -= cellPadding * 2f;
					num = 15;
					continue;
				case 32:
					if (!A_0.Empty)
					{
						num = 30;
						continue;
					}
					return A_0;
				case 33:
					if (rectangleF.Height <= 0f)
					{
						num = 3;
						continue;
					}
					goto IL_029D;
				case 34:
					canvas = this.ᜃ.Canvas;
					goto IL_049D;
				case 35:
					if (backgroundBrush != null)
					{
						num = 19;
						continue;
					}
					goto IL_0504;
				case 36:
					goto IL_029D;
				case 37:
					canvas = this.ᜅ;
					goto IL_049D;
				case 38:
				{
					PdfColumn pdfColumn;
					pdfStringFormat2 = pdfColumn.StringFormat;
					goto IL_0584;
				}
				case 39:
					A_1 = sprᝧ.ᜀ(A_1, borderPen, PdfBorderOverlapStyle.Overlap);
					num = 1;
					continue;
				}
				if (this.ᜃ == null)
				{
					num = 4;
					continue;
				}
				num = 34;
				continue;
				IL_013B:
				num = 26;
				continue;
				IL_01D3:
				rectangleF = A_1;
				rectangleF2 = pdfCanvas.ᜀ(A_0.ActualSize, rectangleF.X, rectangleF.Y, pdfStringFormat);
				num = 22;
				continue;
				IL_025A:
				num = 32;
				continue;
				IL_029D:
				num2 = 0;
				num = 24;
				continue;
				IL_034A:
				num = 35;
				continue;
				IL_03A5:
				num = 33;
				continue;
				IL_03FD:
				A_1 = sprᝧ.ᜀ(A_1, borderPen, PdfBorderOverlapStyle.Overlap);
				num = 5;
				continue;
				IL_049D:
				pdfCanvas = canvas;
				flag = this.ᜁ().Style.BorderOverlapStyle == PdfBorderOverlapStyle.Overlap;
				cellPadding = this.ᜁ().Style.CellPadding;
				borderPen = A_4.BorderPen;
				backgroundBrush = A_4.BackgroundBrush;
				num = 2;
				continue;
				IL_0504:
				num = 20;
				continue;
				IL_0527:
				num = 16;
				continue;
				IL_056F:
				num = 38;
				continue;
				IL_0584:
				pdfStringFormat = pdfStringFormat2;
				num = 27;
			}
			IL_01CE:
			return new PdfStringLayoutResult();
		}
		}
	}

	// Token: 0x06001D1A RID: 7450 RVA: 0x001657AC File Offset: 0x001647AC
	private PdfCellStyle ᜀ(int A_0, bool A_1, out bool A_2)
	{
		PdfCellStyle pdfCellStyle;
		for (;;)
		{
			PdfTableStyle style = this.ᜁ().Style;
			A_2 = false;
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0061;
				case 1:
					if (pdfCellStyle == null)
					{
						num = 8;
						continue;
					}
					return pdfCellStyle;
				case 2:
					goto IL_0061;
				case 3:
					goto IL_0061;
				case 4:
					pdfCellStyle = style.HeaderStyle;
					A_2 = true;
					num = 2;
					continue;
				case 5:
					pdfCellStyle = style.AlternateStyle;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EA;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 6:
					goto IL_00EA;
				case 7:
					return pdfCellStyle;
				case 8:
					if (true)
					{
					}
					pdfCellStyle = style.DefaultStyle;
					A_2 = false;
					num = 7;
					continue;
				case 9:
					if (A_1)
					{
						num = 4;
						continue;
					}
					num = 6;
					continue;
				}
				break;
				IL_0061:
				num = 1;
				continue;
				IL_00EA:
				if ((A_0 & 1) > 0)
				{
					num = 5;
				}
				else
				{
					pdfCellStyle = style.DefaultStyle;
					num = 3;
				}
			}
		}
		return pdfCellStyle;
	}

	// Token: 0x06001D1B RID: 7451 RVA: 0x001658D0 File Offset: 0x001648D0
	private float[] ᜀ(RectangleF A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			PdfTableStyle style;
			float num4;
			for (;;)
			{
				num = this.ᜋ - this.ᜊ + 1;
				style = this.ᜁ().Style;
				PdfPen borderPen = style.BorderPen;
				int num2 = 1;
				for (;;)
				{
					float num3;
					switch (num2)
					{
					case 0:
						goto IL_00B8;
					case 1:
						if (borderPen != null)
						{
							num2 = 4;
							continue;
						}
						num2 = 2;
						continue;
					case 2:
						num3 = 0f;
						goto IL_00BA;
					case 3:
						num3 = borderPen.Width;
						goto IL_00BA;
					case 4:
						num2 = 3;
						continue;
					case 5:
						num4 *= 2f;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B8;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 6:
						if (style.BorderOverlapStyle == PdfBorderOverlapStyle.Inside)
						{
							num2 = 5;
							continue;
						}
						goto IL_00F1;
					}
					break;
					IL_00BA:
					num4 = num3;
					num2 = 6;
				}
			}
			IL_00B8:
			IL_00F1:
			if (true)
			{
			}
			float num5 = A_0.Width - style.CellSpacing * (float)(num + 1) - num4;
			return this.ᜁ().Columns.ᜀ(num5, this.ᜊ, this.ᜋ);
		}
		}
	}

	// Token: 0x06001D1C RID: 7452 RVA: 0x00165A10 File Offset: 0x00164A10
	private string[] ᜀ(int A_0, PdfLayoutParams A_1)
	{
		int num = 1;
		string[] array;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_0062;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0042;
				default:
					goto IL_0089;
				}
				break;
			case 3:
				goto IL_0042;
			}
			if (this.ᜀ != null)
			{
				num = 3;
				continue;
			}
			array = this.ᜁ().ᜀ(ref A_0);
			array = this.ᜀ(array);
			num = 0;
			continue;
			IL_0042:
			array = this.ᜀ;
			num = 2;
		}
		IL_0062:
		return array;
		IL_0089:
		if (false)
		{
		}
		return array;
	}

	// Token: 0x06001D1D RID: 7453 RVA: 0x00165AB0 File Offset: 0x00164AB0
	private float ᜀ(PdfBrush A_0)
	{
		switch (0)
		{
		default:
		{
			float num;
			for (;;)
			{
				PdfSolidBrush pdfSolidBrush = A_0 as PdfSolidBrush;
				PdfLinearGradientBrush pdfLinearGradientBrush = A_0 as PdfLinearGradientBrush;
				num = 1f;
				int num2 = 10;
				for (;;)
				{
					PdfRGBColor pdfRGBColor;
					switch (num2)
					{
					case 0:
					{
						pdfRGBColor = new PdfRGBColor(0, 0, 0);
						PdfRGBColor pdfRGBColor2 = new PdfRGBColor(0, 0, 0);
						PdfRGBColor[] linearColors = pdfLinearGradientBrush.LinearColors;
						num2 = 3;
						continue;
					}
					case 1:
					{
						PdfRGBColor pdfRGBColor2;
						if (!pdfRGBColor2.IsEmpty)
						{
							num2 = 6;
							continue;
						}
						goto IL_00F9;
					}
					case 2:
					{
						PdfRGBColor[] linearColors;
						pdfRGBColor = linearColors[0];
						PdfRGBColor pdfRGBColor2 = linearColors[1];
						num2 = 5;
						continue;
					}
					case 3:
					{
						PdfRGBColor[] linearColors;
						if (linearColors != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_021C;
					}
					case 4:
						if (pdfLinearGradientBrush != null)
						{
							num2 = 0;
							continue;
						}
						return num;
					case 5:
						goto IL_021C;
					case 6:
						goto IL_00D4;
					case 7:
						if (pdfRGBColor.IsEmpty)
						{
							num2 = 16;
							continue;
						}
						goto IL_014A;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D4;
						default:
							goto IL_01A9;
						}
						break;
					case 9:
						goto IL_0145;
					case 10:
						if (pdfSolidBrush != null)
						{
							num2 = 17;
							continue;
						}
						num2 = 4;
						continue;
					case 11:
					{
						PdfRGBColor pdfRGBColor2;
						if (pdfRGBColor2.A == 0)
						{
							num2 = 13;
							continue;
						}
						goto IL_0170;
					}
					case 12:
						num2 = 11;
						continue;
					case 13:
						goto IL_00F9;
					case 14:
						if (pdfRGBColor.A == 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_0170;
					case 15:
						goto IL_0170;
					case 16:
						num2 = 1;
						continue;
					case 17:
						num = (float)pdfSolidBrush.Color.A / 255f;
						num2 = 9;
						continue;
					}
					break;
					IL_00F9:
					PdfColorBlend interpolationColors = pdfLinearGradientBrush.InterpolationColors;
					pdfRGBColor = interpolationColors.Colors[0];
					num2 = 15;
					continue;
					IL_014A:
					num2 = 14;
					continue;
					IL_00D4:
					goto IL_014A;
					IL_0170:
					num = (float)pdfRGBColor.A / 255f;
					if (true)
					{
					}
					num2 = 8;
					continue;
					IL_021C:
					num2 = 7;
				}
			}
			IL_0145:
			return num;
			IL_01A9:
			if (false)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x06001D1E RID: 7454 RVA: 0x00165D10 File Offset: 0x00164D10
	private bool ᜀ(PdfPageBase A_0, ref RectangleF A_1, ref int A_2)
	{
		bool flag;
		for (;;)
		{
			IL_0014:
			flag = false;
			for (;;)
			{
				IL_0016:
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (base.ᜂ().RaiseBeginPageLayout)
						{
							num = 1;
							continue;
						}
						return flag;
					case 1:
					{
						LightTableBeginPageLayoutEventArgs e = new LightTableBeginPageLayoutEventArgs(A_1, A_0, A_2);
						base.ᜂ().ᜀ(e);
						flag = e.Cancel;
						A_1 = e.Bounds;
						A_2 = e.StartRowIndex;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0016;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 2;
							continue;
						}
						break;
					}
					case 2:
						return flag;
					}
					goto IL_0014;
				}
			}
		}
		return flag;
	}

	// Token: 0x06001D1F RID: 7455 RVA: 0x00165DC4 File Offset: 0x00164DC4
	private LightTableEndPageLayoutEventArgs ᜀ(sprᝧ.ᜀ A_0)
	{
		LightTableEndPageLayoutEventArgs e;
		for (;;)
		{
			for (;;)
			{
				e = null;
				int num = 5;
				for (;;)
				{
					if (true)
					{
					}
					PdfTableLayoutResult pdfTableLayoutResult;
					int num2;
					switch (num)
					{
					case 0:
						return e;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							pdfTableLayoutResult = this.ᜁ(A_0);
							num2 = A_0.ᜄ;
							num = 4;
							continue;
						}
						break;
					case 2:
						goto IL_0068;
					case 3:
						num2--;
						num = 2;
						continue;
					case 4:
						if (this.ᜀ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0068;
					case 5:
						if (base.ᜂ().RaiseEndPageLayout)
						{
							num = 1;
							continue;
						}
						return e;
					}
					break;
					IL_0068:
					e = new LightTableEndPageLayoutEventArgs(pdfTableLayoutResult, A_0.ᜃ, num2);
					base.ᜂ().ᜀ(e);
					num = 0;
				}
			}
		}
		return e;
	}

	// Token: 0x06001D20 RID: 7456 RVA: 0x00165EAC File Offset: 0x00164EAC
	private BeginRowLayoutEventArgs ᜀ(int A_0, PdfCellStyle A_1)
	{
		BeginRowLayoutEventArgs e;
		for (;;)
		{
			IL_0014:
			e = null;
			for (;;)
			{
				IL_0016:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return e;
					case 1:
						e = new BeginRowLayoutEventArgs(A_0, A_1);
						this.ᜁ().ᜀ(e);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0016;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 2:
						if (this.ᜁ().RaiseBeginRowLayout)
						{
							num = 1;
							continue;
						}
						return e;
					}
					goto IL_0014;
				}
			}
		}
		return e;
	}

	// Token: 0x06001D21 RID: 7457 RVA: 0x00165F3C File Offset: 0x00164F3C
	private bool ᜀ(int A_0, bool A_1, RectangleF A_2)
	{
		bool flag;
		for (;;)
		{
			IL_0014:
			flag = false;
			for (;;)
			{
				IL_0016:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007F;
					case 1:
					{
						EndRowLayoutEventArgs e = new EndRowLayoutEventArgs(A_0, A_1, A_2);
						this.ᜁ().ᜀ(e);
						flag = e.Cancel;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0016;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					case 2:
						if (this.ᜁ().RaiseEndRowLayout)
						{
							num = 1;
							continue;
						}
						goto IL_0081;
					}
					goto IL_0014;
				}
			}
		}
		IL_007F:
		IL_0081:
		if (true)
		{
		}
		return flag;
	}

	// Token: 0x06001D22 RID: 7458 RVA: 0x00165FD4 File Offset: 0x00164FD4
	private BeginCellLayoutEventArgs ᜁ(PdfCanvas A_0, int A_1, int A_2, RectangleF A_3, string A_4)
	{
		BeginCellLayoutEventArgs e;
		for (;;)
		{
			IL_0014:
			e = null;
			for (;;)
			{
				IL_0016:
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007C;
					case 1:
						if (this.ᜁ().RaiseBeginCellLayout)
						{
							num = 2;
							continue;
						}
						return e;
					case 2:
						e = new BeginCellLayoutEventArgs(A_0, A_1, A_2, A_3, A_4);
						this.ᜁ().ᜀ(e);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0016;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					goto IL_0014;
				}
			}
		}
		IL_007C:
		if (true)
		{
		}
		return e;
	}

	// Token: 0x06001D23 RID: 7459 RVA: 0x00166068 File Offset: 0x00165068
	private void ᜀ(PdfCanvas A_0, int A_1, int A_2, RectangleF A_3, string A_4)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
			{
				EndCellLayoutEventArgs e = new EndCellLayoutEventArgs(A_0, A_1, A_2, A_3, A_4);
				this.ᜁ().ᜀ(e);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			}
			if (true)
			{
			}
			if (!this.ᜁ().RaiseEndCellLayout)
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x04001983 RID: 6531
	private new string[] ᜀ;

	// Token: 0x04001984 RID: 6532
	private new PdfStringLayoutResult[] ᜁ;

	// Token: 0x04001985 RID: 6533
	private new float[] ᜂ;

	// Token: 0x04001986 RID: 6534
	private new PdfPageBase ᜃ;

	// Token: 0x04001987 RID: 6535
	private SizeF ᜄ;

	// Token: 0x04001988 RID: 6536
	private PdfCanvas ᜅ;

	// Token: 0x04001989 RID: 6537
	private RectangleF ᜆ;

	// Token: 0x0400198A RID: 6538
	private float ᜇ;

	// Token: 0x0400198B RID: 6539
	private int[] ᜈ;

	// Token: 0x0400198C RID: 6540
	private int ᜉ;

	// Token: 0x0400198D RID: 6541
	private int ᜊ;

	// Token: 0x0400198E RID: 6542
	private int ᜋ;

	// Token: 0x0200046B RID: 1131
	private new class ᜀ
	{
		// Token: 0x0400198F RID: 6543
		public PdfPageBase ᜀ;

		// Token: 0x04001990 RID: 6544
		public RectangleF ᜁ;

		// Token: 0x04001991 RID: 6545
		public bool ᜂ;

		// Token: 0x04001992 RID: 6546
		public int ᜃ;

		// Token: 0x04001993 RID: 6547
		public int ᜄ;
	}
}
