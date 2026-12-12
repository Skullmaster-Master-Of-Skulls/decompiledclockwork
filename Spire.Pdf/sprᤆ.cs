using System;
using System.Drawing;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

// Token: 0x02000476 RID: 1142
internal class sprᤆ : spr\u232A
{
	// Token: 0x06001DB3 RID: 7603 RVA: 0x0016BDC4 File Offset: 0x0016ADC4
	public sprᤆ(PdfTextWidget A_0)
		: base(A_0)
	{
	}

	// Token: 0x06001DB4 RID: 7604 RVA: 0x0016BDD8 File Offset: 0x0016ADD8
	public new PdfTextWidget ᜂ()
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
		return base.ᜂ() as PdfTextWidget;
	}

	// Token: 0x06001DB5 RID: 7605 RVA: 0x0016BE20 File Offset: 0x0016AE20
	protected override PdfLayoutResult ᜀ(PdfLayoutParams A_0)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			sprᤆ.ᜀ ᜀ;
			for (;;)
			{
				PdfPageBase pdfPageBase2;
				PdfPageBase pdfPageBase;
				bool flag;
				RectangleF rectangleF;
				EndTextPageLayoutEventArgs e;
				bool flag2;
				switch (num2)
				{
				case 0:
					pdfPageBase = base.ᜀ(pdfPageBase2);
					goto IL_00A4;
				case 1:
					if (!flag)
					{
						num2 = 14;
						continue;
					}
					goto IL_02E0;
				case 2:
					num2 = 8;
					continue;
				case 3:
					num2 = 20;
					continue;
				case 4:
					goto IL_0224;
				case 5:
					goto IL_008D;
				case 6:
					if (!ᜀ.ᜂ)
					{
						num2 = 19;
						continue;
					}
					goto IL_02E0;
				case 7:
				{
					string text;
					ᜀ = this.ᜀ(text, pdfPageBase2, rectangleF, A_0);
					e = this.ᜀ(ᜀ);
					num2 = 21;
					continue;
				}
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B6;
					default:
						if (false)
						{
						}
						if (e.NextPage != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_026B;
					}
					break;
				case 9:
					num2 = 16;
					continue;
				case 10:
					flag2 = false;
					goto IL_02CD;
				case 11:
					if (e != null)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_026B;
				case 12:
				{
					this.ᜀ = ((this.ᜂ().StringFormat != null) ? ((PdfStringFormat)this.ᜂ().StringFormat.Clone()) : null);
					pdfPageBase2 = A_0.Page;
					rectangleF = A_0.Bounds;
					string text = this.ᜂ().Value;
					ᜀ = default(sprᤆ.ᜀ);
					ᜀ.ᜀ = pdfPageBase2;
					ᜀ.ᜃ = text;
					num2 = 15;
					continue;
				}
				case 14:
				{
					rectangleF = base.ᜂ(A_0);
					string text = ᜀ.ᜃ;
					num2 = 11;
					continue;
				}
				case 15:
					goto IL_0196;
				case 16:
					flag2 = e.Cancel;
					goto IL_02CD;
				case 17:
					if (!flag)
					{
						num2 = 7;
						continue;
					}
					goto IL_0224;
				case 18:
					goto IL_0196;
				case 19:
					num2 = 1;
					continue;
				case 20:
					pdfPageBase = e.NextPage;
					goto IL_00A4;
				case 21:
					if (e != null)
					{
						num2 = 9;
						continue;
					}
					num2 = 10;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_00B6;
				IL_00A4:
				pdfPageBase2 = pdfPageBase;
				num2 = 18;
				continue;
				IL_00B6:
				num2 = 12;
				continue;
				IL_0196:
				flag = this.ᜀ(pdfPageBase2, ref rectangleF);
				e = null;
				num2 = 17;
				continue;
				IL_0224:
				num2 = 6;
				continue;
				IL_026B:
				num2 = 0;
				continue;
				IL_02CD:
				flag = flag2;
				num2 = 4;
			}
			IL_008D:
			throw new ArgumentNullException(PdfNamedAction.b("\ue190\uf292\ue794\uf696\uf498", num));
			IL_02E0:
			return this.ᜁ(ᜀ);
		}
		}
	}

	// Token: 0x06001DB6 RID: 7606 RVA: 0x0016C118 File Offset: 0x0016B118
	private PdfTextLayoutResult ᜁ(sprᤆ.ᜀ A_0)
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
		return new PdfTextLayoutResult(A_0.ᜀ, A_0.ᜁ, A_0.ᜃ, A_0.ᜄ);
	}

	// Token: 0x06001DB7 RID: 7607 RVA: 0x0016C178 File Offset: 0x0016B178
	private sprᤆ.ᜀ ᜀ(string A_0, PdfPageBase A_1, RectangleF A_2, PdfLayoutParams A_3)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			bool flag7;
			sprᤆ.ᜀ ᜀ;
			bool flag8;
			for (;;)
			{
				bool flag;
				bool flag2;
				PdfStringLayoutResult pdfStringLayoutResult;
				bool flag3;
				bool flag4;
				bool flag5;
				bool flag6;
				switch (num2)
				{
				case 0:
					if (!flag)
					{
						goto IL_03A7;
					}
					num2 = 5;
					continue;
				case 1:
					flag2 = false;
					goto IL_0323;
				case 2:
					if (!A_1.IsConvertFromXps)
					{
						num2 = 24;
						continue;
					}
					goto IL_00DF;
				case 3:
					flag3 = pdfStringLayoutResult.Remainder.Length == 0;
					goto IL_04B5;
				case 4:
					if (A_3.Format.Break == PdfLayoutBreakType.FitElement)
					{
						num2 = 14;
						continue;
					}
					goto IL_01BD;
				case 5:
					flag4 = false;
					goto IL_048F;
				case 7:
					goto IL_0331;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03A7;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 9:
					flag2 = A_1 != A_3.Page;
					goto IL_0323;
				case 10:
					num2 = 31;
					continue;
				case 11:
					if (pdfStringLayoutResult.Remainder != null)
					{
						num2 = 8;
						continue;
					}
					num2 = 37;
					continue;
				case 12:
					if (A_3.Format.Break == PdfLayoutBreakType.FitElement)
					{
						num2 = 34;
						continue;
					}
					num2 = 1;
					continue;
				case 13:
					if (flag5)
					{
						num2 = 36;
						continue;
					}
					goto IL_033F;
				case 14:
					num2 = 27;
					continue;
				case 15:
					flag4 = !pdfStringLayoutResult.Empty;
					goto IL_048F;
				case 16:
					if (pdfStringLayoutResult.Empty)
					{
						num2 = 10;
						continue;
					}
					num2 = 23;
					continue;
				case 17:
					flag6 = !flag7;
					goto IL_0392;
				case 18:
					goto IL_033F;
				case 19:
					goto IL_019E;
				case 20:
					if (A_3 == null)
					{
						num2 = 30;
						continue;
					}
					ᜀ = default(sprᤆ.ᜀ);
					ᜀ.ᜃ = A_0;
					ᜀ.ᜀ = A_1;
					A_2 = this.ᜀ(A_1, A_2);
					num2 = 33;
					continue;
				case 21:
					if (A_1 == null)
					{
						num2 = 19;
						continue;
					}
					num2 = 20;
					continue;
				case 22:
					flag2 = true;
					goto IL_0323;
				case 23:
					flag2 = false;
					goto IL_0323;
				case 24:
				{
					A_1 = base.ᜀ(A_1);
					PdfMargins margins = A_1.Section.PageSettings.Margins;
					ᜀ.ᜀ = A_1;
					A_2 = new RectangleF(A_2.X, margins.Top, A_2.Width, A_2.Height);
					num2 = 38;
					continue;
				}
				case 25:
					goto IL_00DA;
				case 26:
					num2 = 17;
					continue;
				case 27:
					if (A_1 == A_3.Page)
					{
						num2 = 26;
						continue;
					}
					goto IL_01BD;
				case 28:
					num2 = 12;
					continue;
				case 29:
					flag6 = false;
					goto IL_0392;
				case 30:
					goto IL_0521;
				case 31:
					if (A_3.Format.Break == PdfLayoutBreakType.FitElement)
					{
						num2 = 28;
						continue;
					}
					num2 = 22;
					continue;
				case 32:
					num2 = 2;
					continue;
				case 33:
					if (A_2.Height < 0f)
					{
						num2 = 32;
						continue;
					}
					goto IL_00DF;
				case 34:
					num2 = 9;
					continue;
				case 35:
					num2 = 15;
					continue;
				case 36:
				{
					PdfCanvas canvas = A_1.Canvas;
					canvas.ᜀ(pdfStringLayoutResult, this.ᜂ().Font, this.ᜂ().Pen, this.ᜂ().ᜀ(), A_2, this.ᜀ);
					LineInfo lineInfo = pdfStringLayoutResult.Lines[pdfStringLayoutResult.LineCount - 1];
					ᜀ.ᜄ = canvas.ᜀ(pdfStringLayoutResult.LineCount - 1, pdfStringLayoutResult, this.ᜂ().Font, A_2, this.ᜀ);
					ᜀ.ᜁ = this.ᜀ(A_1, A_2, pdfStringLayoutResult);
					ᜀ.ᜃ = pdfStringLayoutResult.Remainder;
					this.ᜀ(lineInfo);
					num2 = 18;
					continue;
				}
				case 37:
					flag3 = true;
					goto IL_04B5;
				case 38:
					goto IL_00DF;
				}
				if (A_0 == null)
				{
					num2 = 25;
					continue;
				}
				num2 = 21;
				continue;
				IL_00DF:
				PdfStringLayouter pdfStringLayouter = new PdfStringLayouter();
				pdfStringLayoutResult = pdfStringLayouter.ᜁ(A_0, this.ᜂ().Font, this.ᜀ, A_2, A_1.GetClientSize().Height);
				num2 = 11;
				continue;
				IL_01BD:
				num2 = 29;
				continue;
				IL_0323:
				flag8 = flag2;
				num2 = 7;
				continue;
				IL_033F:
				num2 = 16;
				continue;
				IL_0392:
				flag = flag6;
				num2 = 0;
				continue;
				IL_03A7:
				num2 = 35;
				continue;
				IL_048F:
				flag5 = flag4;
				num2 = 13;
				continue;
				IL_04B5:
				flag7 = flag3;
				num2 = 4;
			}
			IL_00DA:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\u0b7e\ue480ﮂ\uf184", num));
			IL_019E:
			throw new ArgumentNullException(PdfNamedAction.b("᱾\uf480\uf182\uf784\ue286\ue788ﾊ\udd8c\uee8e\uf690\uf692", num));
			IL_0331:
			ᜀ.ᜂ = flag7 || flag8 || A_3.Format.Layout == PdfLayoutType.OnePage;
			return ᜀ;
			IL_0521:
			throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue080\uf182\ue484\uea86", num));
		}
		}
	}

	// Token: 0x06001DB8 RID: 7608 RVA: 0x0016C71C File Offset: 0x0016B71C
	private RectangleF ᜀ(PdfPageBase A_0, RectangleF A_1)
	{
		int num = 15;
		int num2 = 2;
		SizeF clientSize;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_007E;
			case 1:
				goto IL_004C;
			}
			if (A_0 == null)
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
					num2 = 1;
					continue;
				}
			}
			clientSize = A_0.Canvas.ClientSize;
			if (true)
			{
			}
			num2 = 0;
		}
		IL_004C:
		throw new ArgumentNullException(PdfNamedAction.b("\uee8c搜\ue390\ue192\uf094練\ued98쮚ﲜ\uf89e쒠", num));
		IL_007E:
		A_1.Height = ((A_1.Height > 0f) ? A_1.Height : (clientSize.Height - A_1.Y));
		return A_1;
	}

	// Token: 0x06001DB9 RID: 7609 RVA: 0x0016C7E4 File Offset: 0x0016B7E4
	private RectangleF ᜀ(PdfPageBase A_0, RectangleF A_1, PdfStringLayoutResult A_2)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			float num3;
			SizeF actualSize;
			float num5;
			float num6;
			float height;
			for (;;)
			{
				RectangleF rectangleF;
				float num4;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D9;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 1:
					num3 = rectangleF.Y;
					num2 = 11;
					continue;
				case 2:
					if (A_1.Width <= 0f)
					{
						num2 = 0;
						continue;
					}
					num2 = 5;
					continue;
				case 3:
					if (A_1.Width <= 0f)
					{
						num2 = 10;
						continue;
					}
					goto IL_00BF;
				case 4:
					goto IL_006D;
				case 5:
					num4 = A_1.Width;
					goto IL_00FE;
				case 6:
					if (A_1.Height <= 0f)
					{
						num2 = 1;
						continue;
					}
					goto IL_0205;
				case 7:
					num4 = actualSize.Width;
					goto IL_00FE;
				case 8:
					goto IL_00BA;
				case 9:
					if (A_2 == null)
					{
						num2 = 8;
						continue;
					}
					actualSize = A_2.ActualSize;
					num5 = A_1.X;
					num3 = A_1.Y;
					num2 = 2;
					continue;
				case 10:
					num5 = rectangleF.X;
					num2 = 13;
					continue;
				case 11:
					goto IL_0176;
				case 13:
					goto IL_00BF;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				num2 = 9;
				continue;
				IL_00BF:
				num2 = 6;
				continue;
				IL_00FE:
				num6 = num4;
				height = actualSize.Height;
				rectangleF = A_0.Canvas.ᜀ(actualSize, A_1.X, A_1.Y, this.ᜀ);
				num2 = 3;
			}
			IL_006D:
			throw new ArgumentNullException(PdfNamedAction.b("\ue989曆ﲍ\ue28f\uf791望\ue295좗ﮙﮛﮝ", num));
			IL_00BA:
			goto IL_01D9;
			IL_0176:
			goto IL_0205;
			IL_01D9:
			throw new ArgumentNullException(PdfNamedAction.b("黎\uf88bﲍ憐ﲑ\uf393쒕ﶗ\ue999\ue99b\uf29d풟", num));
			IL_0205:
			float num7 = A_0.Canvas.ᜁ(actualSize.Height, A_1.Height, this.ᜀ);
			num3 += num7;
			RectangleF rectangleF2 = new RectangleF(num5, num3, num6, height);
			return rectangleF2;
		}
		}
	}

	// Token: 0x06001DBA RID: 7610 RVA: 0x0016CA2C File Offset: 0x0016BA2C
	private EndTextPageLayoutEventArgs ᜀ(sprᤆ.ᜀ A_0)
	{
		EndTextPageLayoutEventArgs e;
		for (;;)
		{
			e = null;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return e;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0063;
					default:
						if (false)
						{
						}
						if (this.ᜂ().RaiseEndPageLayout)
						{
							num = 2;
							continue;
						}
						return e;
					}
					break;
				case 2:
					goto IL_0063;
				}
				break;
				IL_0063:
				PdfTextLayoutResult pdfTextLayoutResult = this.ᜁ(A_0);
				e = new EndTextPageLayoutEventArgs(pdfTextLayoutResult);
				this.ᜂ().ᜀ(e);
				num = 0;
			}
		}
		return e;
	}

	// Token: 0x06001DBB RID: 7611 RVA: 0x0016CAC8 File Offset: 0x0016BAC8
	private bool ᜀ(PdfPageBase A_0, ref RectangleF A_1)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					goto IL_0063;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0063;
					default:
						if (false)
						{
						}
						if (this.ᜂ().RaiseBeginPageLayout)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						return flag;
					}
					break;
				}
				break;
				IL_0063:
				BeginPageLayoutEventArgs e = new BeginPageLayoutEventArgs(A_1, A_0);
				this.ᜂ().ᜀ(e);
				flag = e.Cancel;
				A_1 = e.Bounds;
				num = 0;
			}
		}
		return flag;
	}

	// Token: 0x06001DBC RID: 7612 RVA: 0x0016CB74 File Offset: 0x0016BB74
	private void ᜀ(LineInfo A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				num = 3;
				continue;
			case 3:
				goto IL_006B;
			}
			if (this.ᜀ == null)
			{
				break;
			}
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
				num = 2;
				continue;
			}
			IL_006B:
			this.ᜀ.FirstLineIndent = (((A_0.LineType & LineType.NewLineBreak) > LineType.None) ? this.ᜂ().StringFormat.FirstLineIndent : 0f);
			num = 1;
		}
	}

	// Token: 0x040019B4 RID: 6580
	private new PdfStringFormat ᜀ;

	// Token: 0x02000477 RID: 1143
	private new struct ᜀ
	{
		// Token: 0x040019B5 RID: 6581
		public PdfPageBase ᜀ;

		// Token: 0x040019B6 RID: 6582
		public RectangleF ᜁ;

		// Token: 0x040019B7 RID: 6583
		public bool ᜂ;

		// Token: 0x040019B8 RID: 6584
		public string ᜃ;

		// Token: 0x040019B9 RID: 6585
		public RectangleF ᜄ;
	}
}
