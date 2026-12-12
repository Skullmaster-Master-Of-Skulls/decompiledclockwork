using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.Lists;

// Token: 0x02000733 RID: 1843
internal class sprῺ : spr\u232A
{
	// Token: 0x06003663 RID: 13923 RVA: 0x002BECA4 File Offset: 0x002BDCA4
	public PdfListBase ᜀ()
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
		return base.ᜂ() as PdfListBase;
	}

	// Token: 0x06003664 RID: 13924 RVA: 0x002BECEC File Offset: 0x002BDCEC
	public sprῺ(PdfListBase A_0)
		: base(A_0)
	{
	}

	// Token: 0x06003665 RID: 13925 RVA: 0x002BED14 File Offset: 0x002BDD14
	public void ᜀ(PdfCanvas A_0, float A_1, float A_2)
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
		PointF pointF = new PointF(A_1, A_2);
		RectangleF rectangleF = new RectangleF(pointF, SizeF.Empty);
		this.ᜀ(A_0, rectangleF);
	}

	// Token: 0x06003666 RID: 13926 RVA: 0x002BED70 File Offset: 0x002BDD70
	public void ᜀ(PdfCanvas A_0, PointF A_1)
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
		RectangleF rectangleF = new RectangleF(A_1, SizeF.Empty);
		this.ᜀ(A_0, rectangleF);
	}

	// Token: 0x06003667 RID: 13927 RVA: 0x002BEDC0 File Offset: 0x002BDDC0
	public void ᜀ(PdfCanvas A_0, RectangleF A_1)
	{
		int num = 6;
		while (A_0 == null)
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
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue383\uf485\ue987憎\ue48b\ue78d\uf38f\ue191", num));
			}
		}
		this.ᜀ = A_0;
		this.ᜀ(new PdfLayoutParams
		{
			Bounds = A_1,
			Format = new PdfTextLayout(),
			Format = 
			{
				Layout = PdfLayoutType.OnePage
			}
		});
	}

	// Token: 0x06003668 RID: 13928 RVA: 0x002BEE50 File Offset: 0x002BDE50
	protected override PdfLayoutResult ᜀ(PdfLayoutParams A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u1843 spr_u;
			for (;;)
			{
				this.ᜈ = A_0.Page;
				this.ᜇ = A_0.Bounds;
				RectangleF bounds = A_0.Bounds;
				int num = 10;
				for (;;)
				{
					bool flag;
					RectangleF bounds2;
					bool flag2;
					bool flag3;
					switch (num)
					{
					case 0:
					{
						ListEndPageLayoutEventArgs e;
						if (e != null)
						{
							num = 16;
							continue;
						}
						num = 44;
						continue;
					}
					case 1:
					{
						if (this.ᜁ)
						{
							num = 18;
							continue;
						}
						flag = this.ᜀ(this.ᜇ, this.ᜈ, this.ᜂ);
						spr_u.ᜁ = this.ᜇ.Y;
						ListEndPageLayoutEventArgs e = null;
						num = 7;
						continue;
					}
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0511;
						default:
							if (false)
							{
							}
							this.ᜀ = this.ᜈ.Canvas;
							num = 49;
							continue;
						}
						break;
					case 3:
						if (this.ᜀ().Brush == null)
						{
							num = 50;
							continue;
						}
						goto IL_0184;
					case 4:
						goto IL_05D5;
					case 5:
						num = 48;
						continue;
					case 6:
					{
						ListEndPageLayoutEventArgs e;
						this.ᜈ = e.NextPage;
						num = 17;
						continue;
					}
					case 7:
						if (!flag)
						{
							num = 39;
							continue;
						}
						goto IL_029B;
					case 8:
						if (!this.ᜁ)
						{
							num = 5;
							continue;
						}
						goto IL_030E;
					case 9:
						if (this.ᜊ)
						{
							num = 29;
							continue;
						}
						goto IL_030E;
					case 10:
						if (bounds.Size == SizeF.Empty)
						{
							num = 47;
							continue;
						}
						goto IL_0561;
					case 11:
						num = 37;
						continue;
					case 12:
						if (this.ᜀ().Font == null)
						{
							num = 41;
							continue;
						}
						goto IL_05D5;
					case 13:
						if (bounds2.Size == SizeF.Empty)
						{
							num = 33;
							continue;
						}
						goto IL_0460;
					case 14:
					{
						ListEndPageLayoutEventArgs e;
						flag2 = e.Cancel;
						goto IL_0611;
					}
					case 15:
					{
						ListEndPageLayoutEventArgs e;
						if (e.NextPage != null)
						{
							num = 6;
							continue;
						}
						goto IL_0488;
					}
					case 16:
						num = 14;
						continue;
					case 17:
						goto IL_0589;
					case 18:
						goto IL_0331;
					case 19:
						goto IL_0511;
					case 20:
						goto IL_0561;
					case 21:
						if (this.ᜈ != null)
						{
							num = 27;
							continue;
						}
						goto IL_0561;
					case 22:
						if (this.ᜈ != null)
						{
							num = 19;
							continue;
						}
						goto IL_030E;
					case 23:
						goto IL_0184;
					case 24:
						goto IL_0460;
					case 25:
						if (this.ᜂ is PdfSortedList)
						{
							num = 38;
							continue;
						}
						goto IL_0541;
					case 26:
						goto IL_029B;
					case 27:
						this.ᜇ.Size = this.ᜈ.GetClientSize();
						this.ᜇ.Width = this.ᜇ.Width - this.ᜇ.X;
						this.ᜇ.Height = this.ᜇ.Height - this.ᜇ.Y;
						num = 20;
						continue;
					case 28:
						goto IL_0589;
					case 29:
						this.ᜇ = A_0.Format.PaginateBounds;
						num = 46;
						continue;
					case 30:
						num = 15;
						continue;
					case 31:
						num = 9;
						continue;
					case 32:
						num = 43;
						continue;
					case 33:
						this.ᜇ.Size = this.ᜈ.GetClientSize();
						this.ᜇ.Width = this.ᜇ.Width - this.ᜇ.X;
						this.ᜇ.Height = this.ᜇ.Height - this.ᜇ.Y;
						num = 24;
						continue;
					case 34:
						goto IL_030E;
					case 35:
						goto IL_0541;
					case 36:
						if (A_0.Format != null)
						{
							num = 11;
							continue;
						}
						goto IL_030E;
					case 37:
						if (A_0.Format.UsePaginateBounds)
						{
							num = 31;
							continue;
						}
						goto IL_030E;
					case 38:
						this.ᜏ = this.ᜀ(this.ᜂ as PdfSortedList, this.ᜃ);
						num = 35;
						continue;
					case 39:
					{
						spr_u = this.ᜀ(spr_u);
						ListEndPageLayoutEventArgs e = this.ᜁ(this.ᜇ, this.ᜈ, this.ᜂ);
						num = 0;
						continue;
					}
					case 40:
						if (!flag3)
						{
							num = 32;
							continue;
						}
						goto IL_06EB;
					case 41:
						this.ᜍ = PdfNewDocument.DefaultFont;
						num = 4;
						continue;
					case 42:
						num = 22;
						continue;
					case 43:
						if (!flag)
						{
							num = 42;
							continue;
						}
						goto IL_06EB;
					case 44:
						flag2 = false;
						goto IL_0611;
					case 45:
						if (this.ᜈ != null)
						{
							num = 2;
							continue;
						}
						goto IL_03BE;
					case 46:
						goto IL_030E;
					case 47:
						num = 21;
						continue;
					case 48:
					{
						ListEndPageLayoutEventArgs e;
						if (e != null)
						{
							num = 30;
							continue;
						}
						goto IL_0488;
					}
					case 49:
						goto IL_03BE;
					case 50:
						this.ᜋ = PdfBrushes.Black;
						num = 23;
						continue;
					}
					break;
					IL_0184:
					num = 12;
					continue;
					IL_029B:
					num = 40;
					continue;
					IL_030E:
					num = 1;
					continue;
					IL_03BE:
					spr_u = new spr\u1843();
					spr_u.ᜀ = false;
					spr_u.ᜁ = this.ᜇ.Y;
					this.ᜂ = this.ᜀ();
					this.ᜅ = this.ᜀ().Indent;
					this.ᜀ(this.ᜀ());
					num = 3;
					continue;
					IL_0460:
					num = 36;
					continue;
					IL_0488:
					this.ᜈ = base.ᜀ(this.ᜈ);
					num = 28;
					continue;
					IL_0511:
					if (true)
					{
					}
					num = 8;
					continue;
					IL_0541:
					flag3 = A_0.Format.Layout == PdfLayoutType.OnePage;
					num = 34;
					continue;
					IL_0561:
					num = 45;
					continue;
					IL_0589:
					this.ᜀ = this.ᜈ.Canvas;
					bounds2 = A_0.Bounds;
					num = 13;
					continue;
					IL_05D5:
					num = 25;
					continue;
					IL_0611:
					flag = flag2;
					num = 26;
				}
			}
			IL_0331:
			IL_06EB:
			this.ᜃ.Clear();
			RectangleF rectangleF = new RectangleF(this.ᜇ.X, spr_u.ᜁ, this.ᜇ.Width, this.ᜆ);
			return new PdfLayoutResult(this.ᜈ, rectangleF);
		}
		}
	}

	// Token: 0x06003669 RID: 13929 RVA: 0x002BF590 File Offset: 0x002BE590
	private float ᜀ(PdfSortedList A_0, Stack<spr\u25F5> A_1)
	{
		switch (0)
		{
		default:
		{
			float num;
			for (;;)
			{
				IL_003D:
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0072:
					goto IL_00EF;
				default:
					if (false)
					{
					}
					num = -1f;
					num2 = 0;
					if (true)
					{
					}
					num3 = 6;
					break;
				}
				for (;;)
				{
					IL_001A:
					switch (num3)
					{
					case 0:
						goto IL_0074;
					case 1:
					{
						PdfStringLayoutResult pdfStringLayoutResult;
						if (num < pdfStringLayoutResult.ActualSize.Width)
						{
							num3 = 4;
							continue;
						}
						goto IL_0074;
					}
					case 2:
						goto IL_0081;
					case 3:
						return num;
					case 4:
					{
						PdfStringLayoutResult pdfStringLayoutResult;
						num = pdfStringLayoutResult.ActualSize.Width;
						num3 = 0;
						continue;
					}
					case 5:
					{
						if (num2 >= A_0.Items.Count)
						{
							num3 = 3;
							continue;
						}
						PdfStringLayoutResult pdfStringLayoutResult = this.ᜀ(A_0, A_0.Items[num2], num2 + A_0.Marker.StartNumber, A_1, true);
						num3 = 1;
						continue;
					}
					case 6:
						goto IL_0072;
					}
					goto IL_003D;
					IL_0074:
					num2++;
					num3 = 2;
				}
				IL_0081:
				IL_00EF:
				num3 = 5;
				goto IL_001A;
			}
			return num;
		}
		}
	}

	// Token: 0x0600366A RID: 13930 RVA: 0x002BF6B8 File Offset: 0x002BE6B8
	private void ᜀ(PdfListBase A_0)
	{
		int num = 10;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜋ = A_0.Brush;
				num = 4;
				continue;
			case 1:
				goto IL_0069;
			case 2:
				this.ᜎ = A_0.StringFormat;
				num = 3;
				continue;
			case 3:
				return;
			case 4:
				goto IL_0096;
			case 5:
				if (A_0.StringFormat != null)
				{
					num = 2;
					continue;
				}
				return;
			case 6:
				if (A_0.Font != null)
				{
					num = 8;
					continue;
				}
				goto IL_010E;
			case 7:
				goto IL_006E;
			case 8:
				this.ᜍ = A_0.Font;
				num = 1;
				continue;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0069;
				default:
					if (false)
					{
					}
					if (A_0.Pen != null)
					{
						num = 11;
						continue;
					}
					goto IL_006E;
				}
				break;
			case 11:
				this.ᜌ = A_0.Pen;
				num = 7;
				continue;
			}
			if (A_0.Brush != null)
			{
				num = 0;
				continue;
			}
			goto IL_0096;
			IL_006E:
			if (true)
			{
			}
			num = 6;
			continue;
			IL_0096:
			num = 9;
			continue;
			IL_010E:
			num = 5;
			continue;
			IL_0069:
			goto IL_010E;
		}
	}

	// Token: 0x0600366B RID: 13931 RVA: 0x002BF810 File Offset: 0x002BE810
	private void ᜀ(PdfListItem A_0)
	{
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_006E;
			case 2:
				this.ᜋ = A_0.Brush;
				num = 4;
				continue;
			case 3:
				goto IL_0069;
			case 4:
				goto IL_008B;
			case 5:
				this.ᜍ = A_0.Font;
				num = 3;
				continue;
			case 7:
				if (A_0.StringFormat != null)
				{
					num = 9;
					continue;
				}
				return;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0069;
				default:
					if (false)
					{
					}
					if (A_0.Pen != null)
					{
						num = 10;
						continue;
					}
					goto IL_006E;
				}
				break;
			case 9:
				if (true)
				{
				}
				this.ᜎ = A_0.StringFormat;
				num = 0;
				continue;
			case 10:
				this.ᜌ = A_0.Pen;
				num = 1;
				continue;
			case 11:
				if (A_0.Font != null)
				{
					num = 5;
					continue;
				}
				goto IL_010B;
			}
			if (A_0.Brush != null)
			{
				num = 2;
				continue;
			}
			goto IL_008B;
			IL_006E:
			num = 11;
			continue;
			IL_008B:
			num = 8;
			continue;
			IL_010B:
			num = 7;
			continue;
			IL_0069:
			goto IL_010B;
		}
	}

	// Token: 0x0600366C RID: 13932 RVA: 0x002BF964 File Offset: 0x002BE964
	private spr\u1843 ᜀ(spr\u1843 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				float num = 0f;
				float num2 = 0f;
				float y = this.ᜇ.Y;
				float x = this.ᜇ.X;
				this.ᜉ = this.ᜇ.Size;
				this.ᜉ.Width = this.ᜉ.Width - this.ᜅ;
				int num3 = 15;
				for (;;)
				{
					PdfListItem pdfListItem;
					switch (num3)
					{
					case 0:
						goto IL_050D;
					case 1:
						if (this.ᜈ != null)
						{
							num3 = 10;
							continue;
						}
						goto IL_01EE;
					case 2:
						if (pdfListItem.SubList.Items.Count > 0)
						{
							num3 = 5;
							continue;
						}
						goto IL_04EE;
					case 3:
					{
						if (this.ᜂ is PdfSortedList)
						{
							num3 = 21;
							continue;
						}
						spr\u25F5 spr_u25F = new spr\u25F5(this.ᜂ, this.ᜄ);
						spr_u25F.ᜀ(this.ᜋ);
						spr_u25F.ᜀ(this.ᜍ);
						spr_u25F.ᜀ(this.ᜎ);
						spr_u25F.ᜀ(this.ᜌ);
						this.ᜃ.Push(spr_u25F);
						num3 = 0;
						continue;
					}
					case 4:
						num3 = 2;
						continue;
					case 5:
						num3 = 3;
						continue;
					case 6:
						this.ᜁ(pdfListItem, this.ᜈ);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0332;
						default:
							if (false)
							{
							}
							num3 = 17;
							continue;
						}
						break;
					case 7:
						goto IL_00F0;
					case 8:
						this.ᜏ = this.ᜀ(this.ᜂ as PdfSortedList, this.ᜃ);
						num3 = 7;
						continue;
					case 9:
						goto IL_01EE;
					case 10:
						num3 = 20;
						continue;
					case 11:
						if (A_0.ᜀ)
						{
							num3 = 23;
							continue;
						}
						num3 = 14;
						continue;
					case 12:
						goto IL_024B;
					case 13:
						goto IL_050D;
					case 14:
						if (this.ᜈ != null)
						{
							num3 = 6;
							continue;
						}
						goto IL_03FD;
					case 15:
						goto IL_024B;
					case 16:
						if (this.ᜂ is PdfSortedList)
						{
							num3 = 8;
							continue;
						}
						goto IL_00F0;
					case 17:
						goto IL_03FD;
					case 18:
						return A_0;
					case 19:
						this.ᜆ = num2;
						this.ᜁ = true;
						num3 = 18;
						continue;
					case 20:
						if (!A_0.ᜀ)
						{
							num3 = 29;
							continue;
						}
						goto IL_01EE;
					case 21:
					{
						PdfSortedList pdfSortedList = this.ᜂ as PdfSortedList;
						pdfSortedList.Marker.CurrentIndex = this.ᜄ;
						spr\u25F5 spr_u25F2 = new spr\u25F5(this.ᜂ, this.ᜄ, pdfSortedList.Marker.ᜀ());
						spr_u25F2.ᜀ(this.ᜋ);
						spr_u25F2.ᜀ(this.ᜍ);
						spr_u25F2.ᜀ(this.ᜎ);
						spr_u25F2.ᜀ(this.ᜌ);
						spr_u25F2.ᜇ = this.ᜏ;
						this.ᜃ.Push(spr_u25F2);
						num3 = 13;
						continue;
					}
					case 22:
						goto IL_024B;
					case 23:
						return A_0;
					case 24:
						num3 = 26;
						continue;
					case 25:
						goto IL_04EE;
					case 26:
						goto IL_0332;
					case 27:
						if (pdfListItem.SubList != null)
						{
							num3 = 4;
							continue;
						}
						goto IL_04EE;
					case 28:
						if (this.ᜄ >= this.ᜂ.Items.Count)
						{
							num3 = 24;
							continue;
						}
						pdfListItem = this.ᜂ.Items[this.ᜄ];
						num3 = 1;
						continue;
					case 29:
						if (true)
						{
						}
						this.ᜀ(pdfListItem, this.ᜈ);
						num3 = 9;
						continue;
					}
					break;
					IL_00F0:
					this.ᜄ = -1;
					this.ᜅ += this.ᜂ.Indent;
					this.ᜉ.Width = this.ᜉ.Width - this.ᜂ.Indent;
					this.ᜀ(pdfListItem);
					this.ᜀ(this.ᜂ);
					num3 = 25;
					continue;
					IL_01EE:
					this.ᜀ(ref A_0, x, this.ᜂ, this.ᜄ, this.ᜅ, this.ᜃ, pdfListItem, ref num, ref y);
					num2 += num;
					num3 = 11;
					continue;
					IL_024B:
					num3 = 28;
					continue;
					IL_0332:
					if (this.ᜃ.Count == 0)
					{
						num3 = 19;
						continue;
					}
					spr\u25F5 spr_u25F3 = this.ᜃ.Pop();
					this.ᜄ = spr_u25F3.ᜁ() + 1;
					this.ᜅ -= this.ᜂ.Indent;
					this.ᜉ.Width = this.ᜉ.Width + this.ᜂ.Indent;
					this.ᜏ = spr_u25F3.ᜇ;
					this.ᜋ = spr_u25F3.ᜄ();
					this.ᜌ = spr_u25F3.ᜀ();
					this.ᜍ = spr_u25F3.ᜅ();
					this.ᜎ = spr_u25F3.ᜆ();
					this.ᜂ = spr_u25F3.ᜃ();
					num3 = 12;
					continue;
					IL_03FD:
					A_0.ᜄ = false;
					num3 = 27;
					continue;
					IL_04EE:
					this.ᜄ++;
					num3 = 22;
					continue;
					IL_050D:
					this.ᜂ = pdfListItem.SubList;
					num3 = 16;
				}
			}
			return A_0;
		}
	}

	// Token: 0x0600366D RID: 13933 RVA: 0x002BFF5C File Offset: 0x002BEF5C
	private void ᜀ(ref spr\u1843 A_0, float A_1, PdfListBase A_2, int A_3, float A_4, Stack<spr\u25F5> A_5, PdfListItem A_6, ref float A_7, ref float A_8)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			PdfStringLayoutResult pdfStringLayoutResult;
			float num2;
			bool flag2;
			for (;;)
			{
				PdfStringLayouter pdfStringLayouter = new PdfStringLayouter();
				pdfStringLayoutResult = null;
				PdfStringLayoutResult pdfStringLayoutResult2 = null;
				float textIndent = A_2.TextIndent;
				num2 = A_7 + A_8;
				float num3 = A_4 + A_1;
				float num4 = 0f;
				float num5 = 0f;
				SizeF sizeF = this.ᜉ;
				string text = A_6.Text;
				string text2 = null;
				PdfBrush brush = this.ᜋ;
				int num6 = 52;
				for (;;)
				{
					bool flag;
					PdfStringFormat pdfStringFormat;
					PdfFontBase font;
					PdfPen pen;
					PdfMarkerBase pdfMarkerBase;
					float num7;
					switch (num6)
					{
					case 0:
						goto IL_0E79;
					case 1:
						if (this.ᜉ.Width > 0f)
						{
							num6 = 70;
							continue;
						}
						goto IL_0DC0;
					case 2:
						if (!flag)
						{
							num6 = 25;
							continue;
						}
						A_0.ᜂ = null;
						num6 = 15;
						continue;
					case 3:
						if (pdfStringFormat != null)
						{
							num6 = 90;
							continue;
						}
						goto IL_03D1;
					case 4:
						flag = num5 < this.ᜉ.Height;
						num6 = 71;
						continue;
					case 5:
						if (A_6.TextIndent == 0f)
						{
							num6 = 106;
							continue;
						}
						sizeF.Width -= A_6.TextIndent;
						num6 = 23;
						continue;
					case 6:
						flag = num5 < this.ᜉ.Height;
						num6 = 145;
						continue;
					case 7:
						A_0.ᜂ = pdfStringLayoutResult2.Remainder;
						num6 = 143;
						continue;
					case 8:
						goto IL_1088;
					case 9:
						goto IL_0FD4;
					case 10:
						if (flag)
						{
							num6 = 140;
							continue;
						}
						goto IL_02FA;
					case 11:
						A_7 = ((num4 < num5) ? num5 : num4);
						num6 = 126;
						continue;
					case 12:
						num6 = 130;
						continue;
					case 13:
						goto IL_0E56;
					case 14:
						goto IL_0620;
					case 15:
						goto IL_0E9C;
					case 16:
						if (pdfStringFormat.Alignment != PdfTextAlignment.Right)
						{
							num6 = 121;
							continue;
						}
						goto IL_0751;
					case 17:
						num6 = 85;
						continue;
					case 18:
						goto IL_08FE;
					case 19:
						if (this.ᜉ.Width < font.Size)
						{
							num6 = 40;
							continue;
						}
						goto IL_0E16;
					case 20:
						goto IL_116A;
					case 21:
						if (pdfStringLayoutResult != null)
						{
							num6 = 38;
							continue;
						}
						return;
					case 22:
						goto IL_049C;
					case 23:
						goto IL_05AB;
					case 24:
						if (pdfStringLayoutResult.Empty)
						{
							num6 = 26;
							continue;
						}
						goto IL_0620;
					case 25:
						A_0.ᜂ = A_6.Text;
						num6 = 94;
						continue;
					case 26:
						flag = false;
						num6 = 14;
						continue;
					case 27:
						if (pdfStringLayoutResult != null)
						{
							num6 = 81;
							continue;
						}
						A_0.ᜃ = null;
						num6 = 51;
						continue;
					case 28:
						A_0.ᜆ = num3;
						num6 = 114;
						continue;
					case 29:
						goto IL_05FC;
					case 30:
						A_0.ᜆ += textIndent;
						num6 = 65;
						continue;
					case 31:
						pen = A_6.Pen;
						num6 = 142;
						continue;
					case 32:
						num6 = 89;
						continue;
					case 33:
						if (pdfMarkerBase.RightToLeft)
						{
							num6 = 110;
							continue;
						}
						goto IL_03D1;
					case 34:
						if (A_6.TextIndent == 0f)
						{
							num6 = 30;
							continue;
						}
						A_0.ᜆ += A_6.TextIndent;
						num6 = 63;
						continue;
					case 35:
						num6 = 69;
						continue;
					case 36:
						flag = false;
						num6 = 137;
						continue;
					case 37:
						num6 = 10;
						continue;
					case 38:
						goto IL_113A;
					case 39:
						if (A_2 is PdfSortedList)
						{
							num6 = 22;
							continue;
						}
						A_0.ᜅ = (pdfMarkerBase as PdfMarker).Size.Width;
						num6 = 47;
						continue;
					case 40:
						goto IL_0DC0;
					case 41:
						goto IL_0951;
					case 42:
						if (text != null)
						{
							num6 = 37;
							continue;
						}
						goto IL_02FA;
					case 43:
						if (!A_0.ᜄ)
						{
							num6 = 45;
							continue;
						}
						return;
					case 44:
						if (A_6.TextIndent == 0f)
						{
							num6 = 56;
							continue;
						}
						num7 += A_6.TextIndent;
						num6 = 54;
						continue;
					case 45:
						flag2 = this.ᜀ(A_2, A_6, pdfStringLayoutResult, num2, A_0.ᜆ);
						A_0.ᜄ = flag2;
						num6 = 39;
						continue;
					case 46:
						num6 = 43;
						continue;
					case 47:
						return;
					case 48:
						if (pdfStringFormat.Alignment == PdfTextAlignment.Center)
						{
							num6 = 111;
							continue;
						}
						goto IL_03D1;
					case 49:
						if (sprῺ.ᜀ(pdfStringLayoutResult2.Remainder))
						{
							num6 = 109;
							continue;
						}
						goto IL_0CC9;
					case 50:
						if (this.ᜈ != null)
						{
							num6 = 113;
							continue;
						}
						goto IL_0E16;
					case 51:
						goto IL_07EE;
					case 52:
						if (A_6.Brush != null)
						{
							num6 = 98;
							continue;
						}
						goto IL_0DE5;
					case 53:
						goto IL_07EE;
					case 54:
						goto IL_0FD4;
					case 55:
						goto IL_0B22;
					case 56:
						num7 += textIndent;
						num6 = 135;
						continue;
					case 57:
						num6 = 49;
						continue;
					case 58:
						num6 = 120;
						continue;
					case 59:
						if (pdfStringFormat.Alignment == PdfTextAlignment.Center)
						{
							num6 = 100;
							continue;
						}
						goto IL_0FD4;
					case 60:
						if (A_6.Pen != null)
						{
							num6 = 31;
							continue;
						}
						goto IL_0769;
					case 61:
						if (pdfMarkerBase is PdfMarker)
						{
							num6 = 12;
							continue;
						}
						goto IL_0316;
					case 62:
						if (!flag)
						{
							num6 = 118;
							continue;
						}
						A_0.ᜀ = false;
						num6 = 20;
						continue;
					case 63:
						goto IL_043C;
					case 64:
						if (pdfStringFormat != null)
						{
							num6 = 80;
							continue;
						}
						goto IL_0FD4;
					case 65:
						goto IL_043C;
					case 66:
						if (pdfStringLayoutResult != null)
						{
							num6 = 58;
							continue;
						}
						num3 += (pdfMarkerBase as PdfMarker).Size.Width;
						A_0.ᜅ = (pdfMarkerBase as PdfMarker).Size.Width;
						num5 = (pdfMarkerBase as PdfMarker).Size.Height;
						num6 = 141;
						continue;
					case 67:
						goto IL_0F87;
					case 68:
						text = A_0.ᜂ;
						text2 = A_0.ᜃ;
						num6 = 86;
						continue;
					case 69:
						if (text2 == string.Empty)
						{
							num6 = 87;
							continue;
						}
						goto IL_07CA;
					case 70:
						num6 = 19;
						continue;
					case 71:
						goto IL_0620;
					case 72:
						if (sizeF.Width > 0f)
						{
							num6 = 77;
							continue;
						}
						goto IL_0E56;
					case 73:
						if (pdfStringFormat.Alignment != PdfTextAlignment.Right)
						{
							num6 = 74;
							continue;
						}
						goto IL_0A7B;
					case 74:
						num6 = 48;
						continue;
					case 75:
						if (A_6.Font != null)
						{
							num6 = 84;
							continue;
						}
						goto IL_0F87;
					case 76:
						goto IL_0620;
					case 77:
						num6 = 139;
						continue;
					case 78:
						if (!pdfMarkerBase.RightToLeft)
						{
							num6 = 127;
							continue;
						}
						num7 -= A_0.ᜅ;
						num6 = 64;
						continue;
					case 79:
						goto IL_08FE;
					case 80:
						num6 = 16;
						continue;
					case 81:
						A_0.ᜃ = pdfStringLayoutResult.Remainder;
						num6 = 53;
						continue;
					case 82:
						goto IL_066C;
					case 83:
						if (this.ᜈ == null)
						{
							num6 = 108;
							continue;
						}
						goto IL_0B22;
					case 84:
						font = A_6.Font;
						num6 = 67;
						continue;
					case 85:
						if ((pdfMarkerBase as PdfMarker).Style == PdfUnorderedMarkerStyle.CustomString)
						{
							num6 = 116;
							continue;
						}
						goto IL_11B1;
					case 86:
						goto IL_0983;
					case 87:
						goto IL_113F;
					case 88:
					{
						PdfTextAlignment alignment = pdfStringFormat.Alignment;
						num6 = 95;
						continue;
					}
					case 89:
						goto IL_066C;
					case 90:
						num6 = 73;
						continue;
					case 91:
						num6 = 61;
						continue;
					case 92:
						num3 += this.ᜏ;
						A_0.ᜅ = this.ᜏ;
						num6 = 101;
						continue;
					case 93:
						if (flag)
						{
							num6 = 46;
							continue;
						}
						return;
					case 94:
						goto IL_0E9C;
					case 95:
					{
						PdfTextAlignment alignment;
						switch (alignment)
						{
						case PdfTextAlignment.Center:
							A_0.ᜆ = num3 + sizeF.Width / 2f - pdfStringLayoutResult2.ActualSize.Width / 2f;
							num6 = 117;
							continue;
						case PdfTextAlignment.Right:
							A_0.ᜆ = num3 + sizeF.Width - pdfStringLayoutResult2.ActualSize.Width;
							num6 = 82;
							continue;
						default:
							num6 = 32;
							continue;
						}
						break;
					}
					case 96:
						goto IL_0DE5;
					case 97:
						if (sprῺ.ᜀ(pdfStringLayoutResult.Remainder))
						{
							num6 = 29;
							continue;
						}
						goto IL_0CC9;
					case 98:
						brush = A_6.Brush;
						num6 = 96;
						continue;
					case 99:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0992;
						default:
							if (false)
							{
							}
							goto IL_05AB;
						}
						break;
					case 100:
						goto IL_0751;
					case 101:
						goto IL_1088;
					case 102:
						pdfStringFormat = (PdfStringFormat)pdfStringFormat.Clone();
						pdfStringFormat.Alignment = PdfTextAlignment.Left;
						num6 = 55;
						continue;
					case 103:
						if (this.ᜈ != null)
						{
							num6 = 0;
							continue;
						}
						goto IL_0BD0;
					case 104:
						num6 = 97;
						continue;
					case 105:
						goto IL_02FA;
					case 106:
						sizeF.Width -= textIndent;
						num6 = 99;
						continue;
					case 107:
						if (pdfStringFormat != null)
						{
							num6 = 102;
							continue;
						}
						goto IL_0B22;
					case 108:
						num6 = 107;
						continue;
					case 109:
						goto IL_0F23;
					case 110:
						A_0.ᜆ += pdfStringLayoutResult2.ActualSize.Width;
						num6 = 34;
						continue;
					case 111:
						goto IL_0A7B;
					case 112:
						pdfMarkerBase = (A_2 as PdfList).Marker;
						num6 = 18;
						continue;
					case 113:
						goto IL_0DE0;
					case 114:
						if (pdfStringFormat != null)
						{
							num6 = 88;
							continue;
						}
						goto IL_066C;
					case 115:
						goto IL_116A;
					case 116:
						num6 = 21;
						continue;
					case 117:
						goto IL_066C;
					case 118:
						goto IL_0CC9;
					case 119:
						if (pdfStringLayoutResult2 != null)
						{
							num6 = 7;
							continue;
						}
						num6 = 2;
						continue;
					case 120:
						if (A_2 is PdfSortedList)
						{
							num6 = 92;
							continue;
						}
						num3 += pdfStringLayoutResult.ActualSize.Width;
						A_0.ᜅ = pdfStringLayoutResult.ActualSize.Width;
						num6 = 8;
						continue;
					case 121:
						num6 = 59;
						continue;
					case 122:
						pdfStringFormat = A_6.StringFormat;
						num6 = 41;
						continue;
					case 123:
						if (text2 != null)
						{
							num6 = 35;
							continue;
						}
						goto IL_113F;
					case 124:
						if (pdfMarkerBase is PdfMarker)
						{
							num6 = 17;
							continue;
						}
						goto IL_11B1;
					case 125:
						goto IL_03D1;
					case 126:
						if (pdfStringLayoutResult2 != null)
						{
							num6 = 57;
							continue;
						}
						goto IL_0F23;
					case 127:
						num6 = 44;
						continue;
					case 128:
						pdfStringLayoutResult = pdfStringLayouter.Layout(text2, this.ᜃ(pdfMarkerBase, A_6), this.ᜂ(pdfMarkerBase, A_6), this.ᜉ);
						num3 += pdfStringLayoutResult.ActualSize.Width;
						A_0.ᜅ = pdfStringLayoutResult.ActualSize.Width;
						num5 = pdfStringLayoutResult.ActualSize.Height;
						flag = true;
						num6 = 76;
						continue;
					case 129:
						if (this.ᜈ != null)
						{
							num6 = 6;
							continue;
						}
						goto IL_0729;
					case 130:
						if ((pdfMarkerBase as PdfMarker).Style == PdfUnorderedMarkerStyle.CustomString)
						{
							num6 = 128;
							continue;
						}
						goto IL_0316;
					case 131:
						goto IL_07CA;
					case 132:
						if (pdfStringLayoutResult != null)
						{
							num6 = 104;
							continue;
						}
						goto IL_05FC;
					case 133:
						if (A_0.ᜀ)
						{
							num6 = 68;
							continue;
						}
						goto IL_0983;
					case 134:
						if (A_2 is PdfList)
						{
							num6 = 112;
							continue;
						}
						pdfMarkerBase = (A_2 as PdfSortedList).Marker;
						num6 = 79;
						continue;
					case 135:
						goto IL_0FD4;
					case 136:
						goto IL_0992;
					case 137:
						goto IL_0E9C;
					case 138:
						if (A_6.StringFormat != null)
						{
							num6 = 122;
							continue;
						}
						goto IL_0951;
					case 139:
						if (sizeF.Width < font.Size)
						{
							num6 = 13;
							continue;
						}
						goto IL_0BD0;
					case 140:
						sizeF = this.ᜉ;
						sizeF.Width -= A_0.ᜅ;
						num6 = 5;
						continue;
					case 141:
						if (this.ᜈ != null)
						{
							num6 = 4;
							continue;
						}
						goto IL_0620;
					case 142:
						goto IL_0769;
					case 143:
						if (pdfStringLayoutResult2.Remainder == A_6.Text)
						{
							num6 = 36;
							continue;
						}
						goto IL_0E9C;
					case 144:
						if (pdfStringLayoutResult2 != null)
						{
							num6 = 28;
							continue;
						}
						goto IL_03D1;
					case 145:
						goto IL_0729;
					}
					break;
					IL_02FA:
					num6 = 11;
					continue;
					IL_0316:
					pdfStringLayoutResult = this.ᜀ(A_3, A_2, A_5, A_6);
					num6 = 66;
					continue;
					IL_0992:
					if (text2 != null)
					{
						num6 = 91;
						continue;
					}
					goto IL_0316;
					IL_03D1:
					num6 = 124;
					continue;
					IL_043C:
					num6 = 3;
					continue;
					IL_05AB:
					num6 = 72;
					continue;
					IL_05FC:
					num6 = 62;
					continue;
					IL_0620:
					num6 = 123;
					continue;
					IL_066C:
					num6 = 33;
					continue;
					IL_0729:
					num6 = 24;
					continue;
					IL_0751:
					num7 -= A_4;
					num6 = 9;
					continue;
					IL_0769:
					font = this.ᜍ;
					num6 = 75;
					continue;
					IL_07CA:
					num6 = 42;
					continue;
					IL_07EE:
					A_0.ᜀ = true;
					A_0.ᜁ = 0f;
					this.ᜇ.Y = 0f;
					num6 = 115;
					continue;
					IL_08FE:
					num6 = 133;
					continue;
					IL_0951:
					num6 = 1;
					continue;
					IL_0983:
					flag = true;
					num6 = 136;
					continue;
					IL_0A7B:
					A_0.ᜆ -= A_4;
					num6 = 125;
					continue;
					IL_0B22:
					pdfStringLayoutResult2 = pdfStringLayouter.Layout(text, font, pdfStringFormat, sizeF);
					RectangleF rectangleF = new RectangleF(num7, num2, sizeF.Width, sizeF.Height);
					this.ᜀ.ᜀ(pdfStringLayoutResult2, font, pen, brush, rectangleF, pdfStringFormat);
					A_8 = num2;
					num4 = pdfStringLayoutResult2.ActualSize.Height;
					num6 = 105;
					continue;
					IL_0BD0:
					num7 = num3;
					num6 = 78;
					continue;
					IL_0CC9:
					A_8 = 0f;
					A_7 = 0f;
					num6 = 119;
					continue;
					IL_0DC0:
					num6 = 50;
					continue;
					IL_0DE5:
					pen = this.ᜌ;
					num6 = 60;
					continue;
					IL_0E16:
					this.ᜉ.Height = this.ᜉ.Height - A_7;
					pdfMarkerBase = null;
					num6 = 134;
					continue;
					IL_0E56:
					num6 = 103;
					continue;
					IL_0E9C:
					num6 = 27;
					continue;
					IL_0F23:
					num6 = 132;
					continue;
					IL_0F87:
					pdfStringFormat = this.ᜎ;
					if (true)
					{
					}
					num6 = 138;
					continue;
					IL_0FD4:
					num6 = 83;
					continue;
					IL_1088:
					num5 = pdfStringLayoutResult.ActualSize.Height;
					num6 = 129;
					continue;
					IL_113F:
					flag = true;
					num6 = 131;
					continue;
					IL_116A:
					num6 = 144;
					continue;
					IL_11B1:
					num6 = 93;
				}
			}
			IL_049C:
			A_0.ᜅ = pdfStringLayoutResult.ActualSize.Width;
			return;
			IL_0DE0:
			throw new Exception(PdfNamedAction.b("튅\ue087\uef89ﺋ\ueb8d낏ﮑ\ue793뚕\uf697\uf599\ue89b뺝얟첡쮣펥쾧슩貫\uddad삯펱ힳ펵颷캹펻麽겿ꏁ뷃꧅뷇뻉\ueccbꋍ맏ꇑꃓ\uf8d5", num));
			IL_0E79:
			throw new Exception(PdfNamedAction.b("튅\ue087\uef89ﺋ\ueb8d낏ﮑ\ue793뚕\uf697\uf599\ue89b뺝얟첡쮣펥쾧슩貫\uddad삯펱ힳ펵颷캹펻麽겿ꏁ뷃꧅뷇뻉\ueccb뫍룏럑\uf4d3뿕곗뿙뇛ﻝ铟蟡鳣鋥웧쫩ꇫ迭苯駱釳蓵\ud8f7鏹迻\udefd瓿洁欃★搇攉戋植』紑易㘕気爙礛氝䔟ȡ䴣唥\u0827䐩䌫อ唯就嬳䌵強刹᰻䴽〿⍁❃⍅桇㹉⍋湍㑏⁑㕓⅕硗㍙⡛灝", num));
			IL_113A:
			flag2 = this.ᜀ(A_2, A_6, pdfStringLayoutResult, num2, A_0.ᜆ);
			A_0.ᜄ = true;
			A_0.ᜅ = pdfStringLayoutResult.ActualSize.Width;
			return;
		}
		}
	}

	// Token: 0x0600366E RID: 13934 RVA: 0x002C11CC File Offset: 0x002C01CC
	private static bool ᜀ(string A_0)
	{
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
			if (A_0 == null)
			{
				return true;
			}
			break;
		}
		return A_0 == string.Empty;
	}

	// Token: 0x0600366F RID: 13935 RVA: 0x002C121C File Offset: 0x002C021C
	private void ᜁ(PdfListItem A_0, PdfPageBase A_1)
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
		EndItemLayoutEventArgs e = new EndItemLayoutEventArgs(A_0, A_1);
		this.ᜀ().ᜀ(e);
	}

	// Token: 0x06003670 RID: 13936 RVA: 0x002C126C File Offset: 0x002C026C
	private void ᜀ(PdfListItem A_0, PdfPageBase A_1)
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
		BeginItemLayoutEventArgs e = new BeginItemLayoutEventArgs(A_0, A_1);
		this.ᜀ().ᜀ(e);
	}

	// Token: 0x06003671 RID: 13937 RVA: 0x002C12BC File Offset: 0x002C02BC
	private ListEndPageLayoutEventArgs ᜁ(RectangleF A_0, PdfPageBase A_1, PdfListBase A_2)
	{
		ListEndPageLayoutEventArgs e;
		for (;;)
		{
			IL_001C:
			e = null;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					PdfLayoutResult pdfLayoutResult = new PdfLayoutResult(A_1, A_0);
					e = new ListEndPageLayoutEventArgs(pdfLayoutResult, A_2);
					this.ᜀ().ᜀ(e);
					num = 1;
					continue;
				}
				case 1:
					goto IL_0069;
				case 2:
					num = 4;
					continue;
				case 3:
					if (this.ᜀ().RaiseEndPageLayout)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					goto IL_008D;
				case 4:
					if (A_1 != null)
					{
						num = 0;
						continue;
					}
					goto IL_008D;
				}
				goto IL_001C;
			}
			IL_008D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_00A3;
			}
			IL_0069:
			goto IL_008D;
		}
		IL_00A3:
		if (false)
		{
		}
		return e;
	}

	// Token: 0x06003672 RID: 13938 RVA: 0x002C1374 File Offset: 0x002C0374
	private bool ᜀ(RectangleF A_0, PdfPageBase A_1, PdfListBase A_2)
	{
		bool flag;
		for (;;)
		{
			IL_001C:
			flag = false;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_1 != null)
					{
						num = 3;
						continue;
					}
					goto IL_00A3;
				case 1:
					if (this.ᜀ().RaiseBeginPageLayout)
					{
						num = 4;
						continue;
					}
					goto IL_00A3;
				case 2:
					goto IL_007C;
				case 3:
				{
					if (true)
					{
					}
					ListBeginPageLayoutEventArgs e = new ListBeginPageLayoutEventArgs(A_0, A_1, A_2);
					this.ᜀ().ᜀ(e);
					flag = e.Cancel;
					this.ᜇ = e.Bounds;
					this.ᜊ = false;
					num = 2;
					continue;
				}
				case 4:
					num = 0;
					continue;
				}
				goto IL_001C;
			}
			IL_00A3:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_00B9;
			}
			IL_007C:
			goto IL_00A3;
		}
		IL_00B9:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x06003673 RID: 13939 RVA: 0x002C1444 File Offset: 0x002C0444
	private PdfStringLayoutResult ᜀ(int A_0, PdfListBase A_1, Stack<spr\u25F5> A_2, PdfListItem A_3)
	{
		PdfStringLayoutResult pdfStringLayoutResult;
		for (;;)
		{
			pdfStringLayoutResult = null;
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
				{
					if (A_1 is PdfSortedList)
					{
						num = 2;
						continue;
					}
					SizeF empty = SizeF.Empty;
					pdfStringLayoutResult = this.ᜀ(A_1, A_3, ref empty);
					num = 1;
					continue;
				}
				case 1:
					goto IL_0079;
				case 2:
					pdfStringLayoutResult = this.ᜀ(A_1, A_3, A_0, A_2, false);
					num = 3;
					continue;
				case 3:
					goto IL_0079;
				}
				break;
				IL_0079:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_008F;
				}
			}
		}
		IL_008F:
		if (false)
		{
		}
		return pdfStringLayoutResult;
	}

	// Token: 0x06003674 RID: 13940 RVA: 0x002C14E8 File Offset: 0x002C04E8
	private PdfStringLayoutResult ᜀ(PdfListBase A_0, PdfListItem A_1, ref SizeF A_2)
	{
		switch (0)
		{
		default:
		{
			PdfStringLayoutResult pdfStringLayoutResult;
			for (;;)
			{
				PdfMarker marker = (A_0 as PdfList).Marker;
				pdfStringLayoutResult = null;
				PdfFontBase pdfFontBase = this.ᜃ(marker, A_1);
				PdfStringFormat pdfStringFormat = this.ᜂ(marker, A_1);
				PdfStringLayouter pdfStringLayouter = new PdfStringLayouter();
				PdfUnorderedMarkerStyle style = marker.Style;
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return pdfStringLayoutResult;
					case 1:
					{
						PdfFont pdfFont = new PdfFont(PdfFontFamily.ZapfDingbats, pdfFontBase.Size);
						pdfStringLayoutResult = pdfStringLayouter.Layout(marker.ᜀ(), pdfFont, null, this.ᜉ);
						marker.Size = pdfStringLayoutResult.ActualSize;
						num = 7;
						continue;
					}
					case 2:
						return pdfStringLayoutResult;
					case 3:
						pdfStringLayoutResult.ᜂ = new SizeF(pdfStringLayoutResult.ActualSize.Width + 2f * marker.Pen.Width, pdfStringLayoutResult.ActualSize.Height + 2f * marker.Pen.Width);
						num = 0;
						continue;
					case 4:
						return pdfStringLayoutResult;
					case 5:
						return pdfStringLayoutResult;
					case 6:
						switch (style)
						{
						case PdfUnorderedMarkerStyle.CustomString:
							pdfStringLayoutResult = pdfStringLayouter.Layout(marker.Text, pdfFontBase, pdfStringFormat, this.ᜉ);
							num = 4;
							continue;
						case PdfUnorderedMarkerStyle.CustomImage:
							A_2 = new SizeF(pdfFontBase.Size, pdfFontBase.Size);
							marker.Size = A_2;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return pdfStringLayoutResult;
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
						case PdfUnorderedMarkerStyle.CustomTemplate:
							A_2 = new SizeF(pdfFontBase.Size, pdfFontBase.Size);
							marker.Size = A_2;
							num = 5;
							continue;
						default:
							num = 8;
							continue;
						}
						break;
					case 7:
						if (marker.Pen != null)
						{
							num = 3;
							continue;
						}
						return pdfStringLayoutResult;
					case 8:
						num = 1;
						continue;
					}
					break;
				}
			}
			return pdfStringLayoutResult;
		}
		}
	}

	// Token: 0x06003675 RID: 13941 RVA: 0x002C1714 File Offset: 0x002C0714
	private PdfStringLayoutResult ᜀ(PdfListBase A_0, PdfListItem A_1, int A_2, Stack<spr\u25F5> A_3, bool A_4)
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
				IL_0125:
				num = 16;
				break;
			default:
				if (false)
				{
				}
				goto IL_007B;
			}
			SizeF sizeF;
			PdfOrderedMarker pdfOrderedMarker;
			PdfStringFormat pdfStringFormat;
			PdfSortedList pdfSortedList;
			string text;
			PdfStringLayouter pdfStringLayouter;
			PdfFontBase pdfFontBase;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					sizeF.Width = this.ᜏ;
					pdfStringFormat = this.ᜀ(pdfOrderedMarker, pdfStringFormat);
					num = 12;
					continue;
				case 1:
					goto IL_015B;
				case 2:
				{
					object[] array = A_3.ToArray();
					int num2 = 0;
					num = 9;
					continue;
				}
				case 3:
					if (pdfSortedList.MarkerHierarchy)
					{
						num = 2;
						continue;
					}
					goto IL_015B;
				case 4:
				{
					pdfOrderedMarker = pdfSortedList.Marker;
					spr\u25F5 spr_u25F;
					text = spr_u25F.ᜂ() + pdfOrderedMarker.Delimiter + text;
					num = 7;
					continue;
				}
				case 5:
					goto IL_0136;
				case 6:
					num = 13;
					continue;
				case 7:
					if (true)
					{
					}
					if (pdfSortedList.MarkerHierarchy)
					{
						goto IL_0125;
					}
					goto IL_015B;
				case 8:
					if (!A_4)
					{
						num = 0;
						continue;
					}
					goto IL_02B0;
				case 9:
					goto IL_00C0;
				case 10:
					if (pdfSortedList != null)
					{
						num = 6;
						continue;
					}
					goto IL_015B;
				case 11:
				{
					object[] array;
					int num2;
					if (num2 >= array.Length)
					{
						num = 1;
						continue;
					}
					spr\u25F5 spr_u25F = (spr\u25F5)array[num2];
					pdfSortedList = spr_u25F.ᜃ() as PdfSortedList;
					num = 10;
					continue;
				}
				case 12:
					goto IL_022A;
				case 13:
					if (pdfSortedList.Marker.Style != PdfNumberStyle.None)
					{
						num = 4;
						continue;
					}
					goto IL_015B;
				case 14:
					if (pdfSortedList.Marker.Style != PdfNumberStyle.None)
					{
						num = 17;
						continue;
					}
					goto IL_0136;
				case 15:
					goto IL_00C0;
				case 16:
				{
					int num2;
					num2++;
					num = 15;
					continue;
				}
				case 17:
					text = pdfSortedList.Marker.ᜀ() + pdfSortedList.Marker.Suffix;
					num = 5;
					continue;
				}
				goto IL_007B;
				IL_00C0:
				num = 11;
				continue;
				IL_0136:
				num = 3;
				continue;
				IL_015B:
				pdfStringLayouter = new PdfStringLayouter();
				pdfSortedList = A_0 as PdfSortedList;
				pdfOrderedMarker = pdfSortedList.Marker;
				pdfFontBase = this.ᜃ(pdfOrderedMarker, A_1);
				pdfStringFormat = this.ᜂ(pdfOrderedMarker, A_1);
				sizeF = new SizeF(this.ᜉ.Width, this.ᜉ.Height);
				num = 8;
			}
			IL_022A:
			IL_02B0:
			return pdfStringLayouter.Layout(text, pdfFontBase, pdfStringFormat, sizeF);
			IL_007B:
			pdfSortedList = A_0 as PdfSortedList;
			pdfOrderedMarker = pdfSortedList.Marker;
			pdfOrderedMarker.CurrentIndex = A_2;
			text = string.Empty;
			num = 14;
			goto IL_002C;
		}
		}
	}

	// Token: 0x06003676 RID: 13942 RVA: 0x002C19E4 File Offset: 0x002C09E4
	private PdfStringFormat ᜀ(PdfOrderedMarker A_0, PdfStringFormat A_1)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				A_1 = (PdfStringFormat)A_1.Clone();
				A_1.Alignment = PdfTextAlignment.Left;
				num = 13;
				continue;
			case 2:
				A_1.Alignment = PdfTextAlignment.Right;
				num = 6;
				continue;
			case 3:
				if (A_0.StringFormat == null)
				{
					num = 2;
					continue;
				}
				goto IL_0055;
			case 4:
				A_1 = new PdfStringFormat();
				num = 7;
				continue;
			case 5:
				num = 10;
				continue;
			case 6:
				if (A_0.RightToLeft)
				{
					num = 9;
					continue;
				}
				goto IL_0055;
			case 7:
				goto IL_0146;
			case 8:
				goto IL_0055;
			case 9:
				A_1.Alignment = PdfTextAlignment.Left;
				num = 8;
				continue;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009B;
				default:
					if (false)
					{
					}
					if (A_1 != null)
					{
						num = 0;
						continue;
					}
					goto IL_0169;
				}
				break;
			case 11:
				goto IL_009B;
			case 12:
				if (this.ᜈ == null)
				{
					num = 5;
					continue;
				}
				goto IL_0169;
			case 13:
				goto IL_00C9;
			}
			if (A_1 == null)
			{
				num = 4;
				continue;
			}
			A_1 = (PdfStringFormat)A_1.Clone();
			num = 11;
			continue;
			IL_0055:
			num = 12;
			continue;
			IL_0146:
			num = 3;
			continue;
			IL_009B:
			goto IL_0146;
		}
		IL_00C9:
		IL_0169:
		if (true)
		{
		}
		return A_1;
	}

	// Token: 0x06003677 RID: 13943 RVA: 0x002C1B64 File Offset: 0x002C0B64
	private bool ᜀ(PdfListBase A_0, PdfListItem A_1, PdfStringLayoutResult A_2, float A_3, float A_4)
	{
		int num = 17;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return true;
			case 1:
				if (A_2 != null)
				{
					num = 12;
					continue;
				}
				goto IL_0236;
			case 2:
				if (A_2 != null)
				{
					num = 7;
					continue;
				}
				goto IL_019F;
			case 3:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01AD;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				break;
			case 4:
				num = 2;
				continue;
			case 5:
				if (A_0.Font != null)
				{
					num = 11;
					continue;
				}
				goto IL_0236;
			case 6:
				if (A_0.Font.Size > A_2.ᜂ.Height)
				{
					num = 8;
					continue;
				}
				goto IL_0236;
			case 7:
				num = 16;
				continue;
			case 8:
				A_3 += A_0.Font.Size / 2f - A_2.ᜂ.Height / 2f;
				A_2.ᜂ.Height = A_2.ᜂ.Height + A_3;
				num = 13;
				continue;
			case 9:
				if (A_0.Font != null)
				{
					num = 4;
					continue;
				}
				goto IL_019F;
			case 10:
				goto IL_019F;
			case 11:
				num = 1;
				continue;
			case 12:
				num = 6;
				continue;
			case 13:
				goto IL_0236;
			case 14:
				A_3 += A_0.Font.Size / 2f - A_2.ᜂ.Height / 2f;
				A_2.ᜂ.Height = A_2.ᜂ.Height + A_3;
				num = 10;
				continue;
			case 15:
				return true;
			case 16:
				if (A_0.Font.Size > A_2.ᜂ.Height)
				{
					num = 14;
					continue;
				}
				goto IL_019F;
			}
			if (A_0 is PdfSortedList)
			{
				num = 3;
				continue;
			}
			num = 9;
			continue;
			IL_01AD:
			num = 15;
			continue;
			IL_019F:
			this.ᜁ(A_0, A_2, A_1, A_4, A_3);
			goto IL_01AD;
			IL_0236:
			this.ᜀ(A_0, A_2, A_1, A_4, A_3);
			num = 0;
		}
		return true;
	}

	// Token: 0x06003678 RID: 13944 RVA: 0x002C1DC4 File Offset: 0x002C0DC4
	private PdfStringLayoutResult ᜁ(PdfListBase A_0, PdfStringLayoutResult A_1, PdfListItem A_2, float A_3, float A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				PdfList pdfList = A_0 as PdfList;
				PdfMarker marker = pdfList.Marker;
				PdfFontBase pdfFontBase = this.ᜃ(marker, A_2);
				PdfPen pdfPen = this.ᜁ(marker, A_2);
				PdfBrush pdfBrush = this.ᜀ(marker, A_2);
				PdfStringFormat pdfStringFormat = this.ᜂ(marker, A_2);
				int num = 2;
				for (;;)
				{
					PointF pointF;
					switch (num)
					{
					case 0:
						goto IL_00BF;
					case 1:
						if (marker.Style == PdfUnorderedMarkerStyle.CustomString)
						{
							num = 0;
							continue;
						}
						marker.UnicodeFont = new PdfFont(PdfFontFamily.ZapfDingbats, pdfFontBase.Size);
						marker.ᜀ(this.ᜀ, pointF, pdfBrush, pdfPen);
						num = 3;
						continue;
					case 2:
					{
						if (A_1 != null)
						{
							num = 4;
							continue;
						}
						marker.Size = new SizeF(pdfFontBase.Size, pdfFontBase.Size);
						PointF pointF2 = new PointF(A_3 - pdfFontBase.Size, A_4);
						marker.ᜀ(this.ᜀ, pointF2, pdfBrush, pdfPen);
						num = 5;
						continue;
					}
					case 3:
						goto IL_00BA;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BF;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							pointF = new PointF(A_3 - A_1.ActualSize.Width, A_4);
							marker.Size = A_1.ActualSize;
							num = 1;
							continue;
						}
						break;
					case 5:
						goto IL_01AD;
					case 6:
						goto IL_00EE;
					}
					break;
					IL_00BF:
					RectangleF rectangleF = new RectangleF(pointF, A_1.ActualSize);
					this.ᜀ.ᜀ(A_1, pdfFontBase, pdfPen, pdfBrush, rectangleF, pdfStringFormat);
					num = 6;
				}
			}
			IL_00BA:
			IL_00EE:
			IL_01AD:
			return null;
		}
	}

	// Token: 0x06003679 RID: 13945 RVA: 0x002C1F84 File Offset: 0x002C0F84
	private PdfStringLayoutResult ᜀ(PdfListBase A_0, PdfStringLayoutResult A_1, PdfListItem A_2, float A_3, float A_4)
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
		PdfSortedList pdfSortedList = A_0 as PdfSortedList;
		PdfOrderedMarker marker = pdfSortedList.Marker;
		PdfFontBase pdfFontBase = this.ᜃ(marker, A_2);
		PdfStringFormat pdfStringFormat = this.ᜂ(marker, A_2);
		PdfPen pdfPen = this.ᜁ(marker, A_2);
		PdfBrush pdfBrush = this.ᜀ(marker, A_2);
		PointF pointF = new PointF(A_3 - this.ᜏ, A_4);
		RectangleF rectangleF = new RectangleF(pointF, A_1.ActualSize);
		rectangleF.Width = this.ᜏ;
		pdfStringFormat = this.ᜀ(marker, pdfStringFormat);
		this.ᜀ.ᜀ(A_1, pdfFontBase, pdfPen, pdfBrush, rectangleF, pdfStringFormat);
		return A_1;
	}

	// Token: 0x0600367A RID: 13946 RVA: 0x002C2040 File Offset: 0x002C1040
	private PdfFontBase ᜃ(PdfMarkerBase A_0, PdfListItem A_1)
	{
		PdfFontBase pdfFontBase;
		for (;;)
		{
			IL_0040:
			pdfFontBase = A_0.Font;
			int num = 2;
			for (;;)
			{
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
					switch (num)
					{
					case 0:
						goto IL_0070;
					case 1:
						goto IL_007C;
					case 2:
						if (A_0.Font == null)
						{
							num = 1;
							continue;
						}
						goto IL_00A3;
					case 3:
						if (A_1.Font == null)
						{
							num = 4;
							continue;
						}
						goto IL_00A3;
					case 4:
						pdfFontBase = this.ᜍ;
						num = 0;
						continue;
					}
					goto IL_0040;
				}
				IL_007C:
				pdfFontBase = A_1.Font;
				num = 3;
			}
		}
		IL_0070:
		IL_00A3:
		A_0.Font = pdfFontBase;
		return pdfFontBase;
	}

	// Token: 0x0600367B RID: 13947 RVA: 0x002C20F8 File Offset: 0x002C10F8
	private PdfStringFormat ᜂ(PdfMarkerBase A_0, PdfListItem A_1)
	{
		PdfStringFormat pdfStringFormat;
		for (;;)
		{
			IL_0038:
			pdfStringFormat = A_0.StringFormat;
			int num = 0;
			for (;;)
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
					switch (num)
					{
					case 0:
						if (A_0.StringFormat == null)
						{
							num = 3;
							continue;
						}
						return pdfStringFormat;
					case 1:
						if (A_1.StringFormat == null)
						{
							num = 2;
							continue;
						}
						return pdfStringFormat;
					case 2:
						pdfStringFormat = this.ᜎ;
						num = 4;
						continue;
					case 3:
						goto IL_006A;
					case 4:
						return pdfStringFormat;
					}
					goto IL_0038;
				}
				IL_006A:
				pdfStringFormat = A_1.StringFormat;
				if (true)
				{
				}
				num = 1;
			}
		}
		return pdfStringFormat;
	}

	// Token: 0x0600367C RID: 13948 RVA: 0x002C21AC File Offset: 0x002C11AC
	private PdfPen ᜁ(PdfMarkerBase A_0, PdfListItem A_1)
	{
		PdfPen pdfPen;
		for (;;)
		{
			IL_0038:
			pdfPen = A_0.Pen;
			int num = 1;
			for (;;)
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
					switch (num)
					{
					case 0:
						goto IL_006A;
					case 1:
						if (A_0.Pen == null)
						{
							num = 0;
							continue;
						}
						goto IL_009B;
					case 2:
						if (A_1.Pen == null)
						{
							num = 4;
							continue;
						}
						goto IL_009B;
					case 3:
						goto IL_0068;
					case 4:
						pdfPen = this.ᜌ;
						num = 3;
						continue;
					}
					goto IL_0038;
				}
				IL_006A:
				pdfPen = A_1.Pen;
				num = 2;
			}
		}
		IL_0068:
		IL_009B:
		if (true)
		{
		}
		return pdfPen;
	}

	// Token: 0x0600367D RID: 13949 RVA: 0x002C2260 File Offset: 0x002C1260
	private PdfBrush ᜀ(PdfMarkerBase A_0, PdfListItem A_1)
	{
		PdfBrush pdfBrush;
		for (;;)
		{
			IL_0038:
			pdfBrush = A_0.Brush;
			int num = 0;
			for (;;)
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
					switch (num)
					{
					case 0:
						if (A_0.Brush == null)
						{
							num = 4;
							continue;
						}
						return pdfBrush;
					case 1:
						return pdfBrush;
					case 2:
						pdfBrush = this.ᜋ;
						num = 1;
						continue;
					case 3:
						if (A_1.Brush == null)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						return pdfBrush;
					case 4:
						goto IL_006A;
					}
					goto IL_0038;
				}
				IL_006A:
				pdfBrush = A_1.Brush;
				num = 3;
			}
		}
		return pdfBrush;
	}

	// Token: 0x0400298D RID: 10637
	private new PdfCanvas ᜀ;

	// Token: 0x0400298E RID: 10638
	private new bool ᜁ;

	// Token: 0x0400298F RID: 10639
	private new PdfListBase ᜂ;

	// Token: 0x04002990 RID: 10640
	private new Stack<spr\u25F5> ᜃ = new Stack<spr\u25F5>();

	// Token: 0x04002991 RID: 10641
	private int ᜄ;

	// Token: 0x04002992 RID: 10642
	private float ᜅ;

	// Token: 0x04002993 RID: 10643
	private float ᜆ;

	// Token: 0x04002994 RID: 10644
	private RectangleF ᜇ;

	// Token: 0x04002995 RID: 10645
	private PdfPageBase ᜈ;

	// Token: 0x04002996 RID: 10646
	private SizeF ᜉ;

	// Token: 0x04002997 RID: 10647
	private bool ᜊ = true;

	// Token: 0x04002998 RID: 10648
	private PdfBrush ᜋ;

	// Token: 0x04002999 RID: 10649
	private PdfPen ᜌ;

	// Token: 0x0400299A RID: 10650
	private PdfFontBase ᜍ;

	// Token: 0x0400299B RID: 10651
	private PdfStringFormat ᜎ;

	// Token: 0x0400299C RID: 10652
	private float ᜏ;
}
