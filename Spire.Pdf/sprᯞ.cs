using System;
using System.Drawing;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.HtmlToPdf;

// Token: 0x02000AFD RID: 2813
internal class sprᯞ : spr\u232A
{
	// Token: 0x0600581C RID: 22556 RVA: 0x00468144 File Offset: 0x00467144
	public sprᯞ(PdfShapeWidget A_0)
		: base(A_0)
	{
	}

	// Token: 0x0600581D RID: 22557 RVA: 0x00468158 File Offset: 0x00467158
	public new PdfShapeWidget ᜂ()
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
		return base.ᜂ() as PdfShapeWidget;
	}

	// Token: 0x0600581E RID: 22558 RVA: 0x004681A0 File Offset: 0x004671A0
	protected override PdfLayoutResult ᜀ(PdfLayoutParams A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			sprᯞ.ᜀ ᜀ;
			for (;;)
			{
				EndPageLayoutEventArgs e;
				bool flag;
				PdfPageBase pdfPageBase;
				RectangleF rectangleF;
				RectangleF rectangleF2;
				PdfPageBase pdfPageBase2;
				bool flag2;
				switch (num2)
				{
				case 0:
					goto IL_0091;
				case 1:
					goto IL_008C;
				case 2:
					goto IL_0091;
				case 3:
					num2 = 14;
					continue;
				case 4:
					num2 = 15;
					continue;
				case 5:
					goto IL_0234;
				case 6:
					if (e != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0125;
				case 7:
					if (!flag)
					{
						num2 = 20;
						continue;
					}
					goto IL_0295;
				case 8:
					ᜀ = this.ᜁ(pdfPageBase, rectangleF, rectangleF2, A_0);
					e = this.ᜀ(ᜀ);
					num2 = 11;
					continue;
				case 9:
					if (!flag)
					{
						num2 = 8;
						continue;
					}
					goto IL_0228;
				case 10:
					pdfPageBase2 = base.ᜀ(pdfPageBase);
					goto IL_0216;
				case 11:
					if (e != null)
					{
						num2 = 13;
						continue;
					}
					num2 = 18;
					continue;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0234;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 19;
						continue;
					}
					break;
				case 14:
					pdfPageBase2 = e.NextPage;
					goto IL_0216;
				case 15:
					if (e.NextPage != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0125;
				case 16:
					goto IL_0228;
				case 17:
					num2 = 7;
					continue;
				case 18:
					flag2 = false;
					goto IL_0172;
				case 19:
					flag2 = e.Cancel;
					goto IL_0172;
				case 20:
					rectangleF = base.ᜂ(A_0);
					rectangleF2 = this.ᜀ(rectangleF2, ᜀ);
					num2 = 6;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				pdfPageBase = A_0.Page;
				rectangleF = A_0.Bounds;
				rectangleF2 = this.ᜂ().GetBounds();
				rectangleF2.Location = PointF.Empty;
				ᜀ = default(sprᯞ.ᜀ);
				ᜀ.ᜀ = pdfPageBase;
				num2 = 0;
				continue;
				IL_0091:
				flag = this.ᜀ(pdfPageBase, ref rectangleF);
				e = null;
				num2 = 9;
				continue;
				IL_0125:
				num2 = 10;
				continue;
				IL_0172:
				flag = flag2;
				num2 = 16;
				continue;
				IL_0216:
				pdfPageBase = pdfPageBase2;
				num2 = 2;
				continue;
				IL_0228:
				num2 = 5;
				continue;
				IL_0234:
				if (ᜀ.ᜂ)
				{
					goto IL_0295;
				}
				num2 = 17;
			}
			IL_008C:
			throw new ArgumentNullException(PdfNamedAction.b("ﲋ\uef8d\ue28f\uf391煉", num));
			IL_0295:
			return this.ᜁ(ᜀ);
		}
		}
	}

	// Token: 0x0600581F RID: 22559 RVA: 0x0046844C File Offset: 0x0046744C
	protected override PdfLayoutResult ᜀ(HtmlToPdfLayoutParams A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 20;
			PdfLayoutParams pdfLayoutParams;
			for (;;)
			{
				RectangleF rectangleF;
				int num3;
				RectangleF rectangleF2;
				PdfPageBase pdfPageBase;
				float num4;
				EndPageLayoutEventArgs e;
				sprᯞ.ᜀ ᜀ;
				PdfPageBase pdfPageBase2;
				float num6;
				float num7;
				bool flag;
				PdfPageBase pdfPageBase3;
				bool flag2;
				int num8;
				float[] verticalOffsets;
				PdfLayoutResult pdfLayoutResult;
				int num9;
				switch (num2)
				{
				case 0:
					num2 = 18;
					continue;
				case 1:
					goto IL_08CF;
				case 2:
					goto IL_07D0;
				case 3:
					rectangleF = RectangleF.Empty;
					num2 = 1;
					continue;
				case 4:
					if (sprᯞ.ᜀ == num3)
					{
						num2 = 28;
						continue;
					}
					goto IL_0741;
				case 5:
					goto IL_022A;
				case 6:
					num4 = this.ᜀ(rectangleF, rectangleF2, pdfPageBase);
					rectangleF.Height -= rectangleF.Height - num4;
					num2 = 29;
					continue;
				case 7:
					goto IL_094B;
				case 8:
					if (e != null)
					{
						num2 = 50;
						continue;
					}
					goto IL_037F;
				case 9:
					if (e.NextPage != null)
					{
						num2 = 51;
						continue;
					}
					goto IL_076E;
				case 10:
					if (e != null)
					{
						num2 = 25;
						continue;
					}
					num2 = 64;
					continue;
				case 11:
					ᜀ = this.ᜁ(pdfPageBase, rectangleF, rectangleF2, pdfLayoutParams);
					e = this.ᜀ(ᜀ);
					num2 = 10;
					continue;
				case 12:
					if (e != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_076E;
				case 13:
				{
					float num5;
					if (num5 < pdfPageBase.GetClientSize().Height)
					{
						num2 = 0;
						continue;
					}
					goto IL_0271;
				}
				case 14:
					num2 = 9;
					continue;
				case 15:
					sprᯞ.ᜂ = false;
					sprᯞ.ᜀ = 0;
					sprᯞ.ᜁ = 0f;
					num2 = 69;
					continue;
				case 16:
					pdfPageBase2 = base.ᜀ(pdfPageBase);
					goto IL_036D;
				case 17:
					if (num6 + sprᯞ.ᜁ > pdfPageBase.GetClientSize().Height)
					{
						num2 = 71;
						continue;
					}
					goto IL_0867;
				case 18:
					if (num6 + num7 > pdfPageBase.GetClientSize().Height)
					{
						num2 = 6;
						continue;
					}
					goto IL_0271;
				case 19:
					rectangleF = base.ᜂ(pdfLayoutParams);
					rectangleF2 = this.ᜀ(rectangleF2, ᜀ);
					num2 = 8;
					continue;
				case 21:
					pdfPageBase2 = e.NextPage;
					goto IL_036D;
				case 22:
					goto IL_0741;
				case 23:
					if (rectangleF.Height > pdfPageBase.GetClientSize().Height)
					{
						num2 = 53;
						continue;
					}
					num7 = 0f;
					num2 = 74;
					continue;
				case 24:
					num2 = 39;
					continue;
				case 25:
					num2 = 42;
					continue;
				case 26:
				{
					float num5;
					rectangleF = new RectangleF(0f, A_0.Bounds.Y, 0f, num5 - A_0.Bounds.Y);
					sprᯞ.ᜁ -= num5 - A_0.Bounds.Y;
					num2 = 54;
					continue;
				}
				case 27:
					goto IL_06B9;
				case 28:
					sprᯞ.ᜀ--;
					sprᯞ.ᜂ = true;
					sprᯞ.ᜁ = 0f;
					num2 = 22;
					continue;
				case 29:
					goto IL_0271;
				case 30:
					goto IL_07D0;
				case 31:
					if (!flag)
					{
						goto IL_0284;
					}
					goto IL_0818;
				case 32:
					goto IL_094B;
				case 33:
					pdfPageBase3 = base.ᜀ(pdfPageBase);
					goto IL_0339;
				case 34:
					sprᯞ.ᜁ = 0f;
					num7 = 0f;
					num2 = 35;
					continue;
				case 35:
					goto IL_0867;
				case 36:
					if (!ᜀ.ᜂ)
					{
						num2 = 24;
						continue;
					}
					goto IL_08FB;
				case 37:
				{
					float num5;
					if (A_0.VerticalOffsets[sprᯞ.ᜀ] != num5)
					{
						num2 = 2;
						continue;
					}
					num2 = 59;
					continue;
				}
				case 38:
					if (e.NextPage != null)
					{
						num2 = 63;
						continue;
					}
					goto IL_037F;
				case 39:
					if (!flag)
					{
						num2 = 19;
						continue;
					}
					goto IL_08FB;
				case 40:
					goto IL_0818;
				case 41:
					if (sprᯞ.ᜁ > 0f)
					{
						num2 = 58;
						continue;
					}
					goto IL_06B9;
				case 42:
					flag2 = e.Cancel;
					goto IL_0697;
				case 43:
					num8++;
					num2 = 7;
					continue;
				case 44:
					if (sprᯞ.ᜁ > pdfPageBase.GetClientSize().Height)
					{
						num2 = 56;
						continue;
					}
					rectangleF = new RectangleF(0f, 0f, 0f, sprᯞ.ᜁ);
					num2 = 47;
					continue;
				case 45:
					if (A_0.Page.Section.Count == 1)
					{
						num2 = 15;
						continue;
					}
					goto IL_09B7;
				case 46:
				{
					float num5;
					if (num5 < pdfPageBase.GetClientSize().Height)
					{
						num2 = 73;
						continue;
					}
					goto IL_0867;
				}
				case 47:
					goto IL_04A2;
				case 48:
					goto IL_04A2;
				case 49:
				{
					if (num8 >= verticalOffsets.Length)
					{
						num2 = 52;
						continue;
					}
					float num5 = verticalOffsets[num8];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0284;
					default:
						if (false)
						{
						}
						num2 = 70;
						continue;
					}
					break;
				}
				case 50:
					num2 = 38;
					continue;
				case 51:
					num2 = 21;
					continue;
				case 52:
					return pdfLayoutResult;
				case 53:
					num7 = rectangleF.Height - pdfPageBase.GetClientSize().Height;
					rectangleF.Height = pdfPageBase.GetClientSize().Height;
					num2 = 5;
					continue;
				case 54:
					goto IL_08CF;
				case 55:
					goto IL_066C;
				case 56:
					rectangleF = new RectangleF(0f, 0f, 0f, pdfPageBase.GetClientSize().Height);
					num2 = 48;
					continue;
				case 57:
					if (!ᜀ.ᜂ)
					{
						num2 = 43;
						continue;
					}
					return pdfLayoutResult;
				case 58:
					rectangleF.Height += sprᯞ.ᜁ;
					num2 = 27;
					continue;
				case 59:
					if (num9 == 0)
					{
						num2 = 26;
						continue;
					}
					num2 = 62;
					continue;
				case 60:
					pdfPageBase3 = e.NextPage;
					goto IL_0339;
				case 61:
					goto IL_05F0;
				case 62:
				{
					if (sprᯞ.ᜂ)
					{
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					float num5;
					rectangleF = new RectangleF(0f, 0f, 0f, num5);
					num2 = 66;
					continue;
				}
				case 63:
					num2 = 60;
					continue;
				case 64:
					flag2 = false;
					goto IL_0697;
				case 65:
					if (A_0.VerticalOffsets.Length == 1)
					{
						num2 = 55;
						continue;
					}
					pdfPageBase = A_0.Page;
					rectangleF = A_0.Bounds;
					rectangleF2 = this.ᜂ().GetBounds();
					rectangleF2.Location = PointF.Empty;
					pdfLayoutResult = null;
					ᜀ = default(sprᯞ.ᜀ);
					ᜀ.ᜀ = pdfPageBase;
					num2 = 45;
					continue;
				case 66:
					goto IL_08CF;
				case 67:
					if (sprᯞ.ᜁ <= 0f)
					{
						num2 = 34;
						continue;
					}
					num2 = 44;
					continue;
				case 68:
					goto IL_016A;
				case 69:
					goto IL_09B7;
				case 70:
					goto IL_0741;
				case 71:
					sprᯞ.ᜁ += num6 - num4;
					num2 = 61;
					continue;
				case 72:
					goto IL_05F0;
				case 73:
					num2 = 17;
					continue;
				case 74:
					goto IL_022A;
				}
				if (A_0 == null)
				{
					num2 = 68;
					continue;
				}
				pdfLayoutParams = new PdfLayoutParams();
				pdfLayoutParams.Bounds = A_0.Bounds;
				pdfLayoutParams.Format = A_0.Format;
				pdfLayoutParams.Page = A_0.Page;
				num2 = 65;
				continue;
				IL_022A:
				num6 = rectangleF.Height;
				flag = this.ᜀ(pdfPageBase, ref rectangleF);
				e = null;
				num2 = 13;
				continue;
				IL_0271:
				num2 = 31;
				continue;
				IL_0284:
				num2 = 11;
				continue;
				IL_0339:
				pdfPageBase = pdfPageBase3;
				num2 = 46;
				continue;
				IL_036D:
				pdfPageBase = pdfPageBase2;
				num2 = 72;
				continue;
				IL_037F:
				num2 = 33;
				continue;
				IL_04A2:
				ᜀ = this.ᜁ(pdfPageBase, rectangleF, rectangleF2, pdfLayoutParams);
				rectangleF2.Y += ᜀ.ᜁ.Height;
				rectangleF2.Height -= ᜀ.ᜁ.Height;
				sprᯞ.ᜁ -= ᜀ.ᜁ.Height;
				sprᯞ.ᜁ = (float)Math.Round((double)sprᯞ.ᜁ);
				num2 = 12;
				continue;
				IL_05F0:
				num2 = 67;
				continue;
				IL_0697:
				flag = flag2;
				num2 = 40;
				continue;
				IL_06B9:
				num2 = 23;
				continue;
				IL_0741:
				num2 = 37;
				continue;
				IL_076E:
				num2 = 16;
				continue;
				IL_07D0:
				num2 = 57;
				continue;
				IL_0818:
				sprᯞ.ᜁ = rectangleF.Height - ᜀ.ᜁ.Height;
				sprᯞ.ᜁ += num7;
				num2 = 36;
				continue;
				IL_0867:
				sprᯞ.ᜀ++;
				num9++;
				num2 = 4;
				continue;
				IL_08CF:
				num2 = 41;
				continue;
				IL_08FB:
				pdfLayoutResult = this.ᜁ(ᜀ);
				num2 = 30;
				continue;
				IL_094B:
				num2 = 49;
				continue;
				IL_09B7:
				num9 = 0;
				num7 = 0f;
				num6 = 0f;
				num4 = 0f;
				num3 = A_0.VerticalOffsets.Length;
				verticalOffsets = A_0.VerticalOffsets;
				num8 = 0;
				num2 = 32;
			}
			IL_016A:
			throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue686ﮈ\uea8a\ue08c", num));
			IL_066C:
			return this.ᜀ(pdfLayoutParams);
		}
		}
	}

	// Token: 0x06005820 RID: 22560 RVA: 0x00468ED4 File Offset: 0x00467ED4
	protected virtual RectangleF ᜀ(PdfPageBase A_0, RectangleF A_1, RectangleF A_2, PdfLayoutParams A_3)
	{
		int num = 0;
		if (true)
		{
		}
		int num2 = 1;
		SizeF clientSize;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_1.Width = ((A_1.Width > 0f) ? A_1.Width : (clientSize.Width - A_1.X));
				num2 = 3;
				continue;
			case 2:
				goto IL_0058;
			case 3:
				goto IL_00C8;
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
					num2 = 2;
					break;
				}
			}
			else
			{
				clientSize = A_0.Canvas.ClientSize;
				num2 = 0;
			}
		}
		IL_0058:
		throw new ArgumentNullException(PdfNamedAction.b("ᵽ\uf57f\uf081\uf683\ue385\ue687ﺉ\udc8b\uef8d\uf78f\uf791", num));
		IL_00C8:
		A_1.Height = ((A_1.Height > 0f) ? A_1.Height : (clientSize.Height - A_1.Y));
		return A_1;
	}

	// Token: 0x06005821 RID: 22561 RVA: 0x00468FDC File Offset: 0x00467FDC
	private PdfLayoutResult ᜁ(sprᯞ.ᜀ A_0)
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
		return new PdfLayoutResult(A_0.ᜀ, A_0.ᜁ);
	}

	// Token: 0x06005822 RID: 22562 RVA: 0x0046902C File Offset: 0x0046802C
	private sprᯞ.ᜀ ᜁ(PdfPageBase A_0, RectangleF A_1, RectangleF A_2, PdfLayoutParams A_3)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			sprᯞ.ᜀ ᜀ;
			bool flag3;
			for (;;)
			{
				bool flag2;
				bool flag4;
				switch (num2)
				{
				case 0:
					goto IL_008D;
				case 1:
				{
					if (A_3 == null)
					{
						num2 = 10;
						continue;
					}
					ᜀ = default(sprᯞ.ᜀ);
					A_1 = this.ᜀ(A_0, A_1, A_2, A_3);
					bool flag = this.ᜂ(A_1, A_2);
					num2 = 3;
					continue;
				}
				case 2:
					num2 = 8;
					continue;
				case 3:
					goto IL_012A;
				case 5:
					goto IL_0210;
				case 6:
					flag2 = A_0 != A_3.Page;
					goto IL_00DD;
				case 7:
					goto IL_00C4;
				case 8:
				{
					bool flag;
					if (!flag)
					{
						num2 = 14;
						continue;
					}
					goto IL_00CE;
				}
				case 9:
					flag2 = true;
					goto IL_00DD;
				case 10:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 11:
				{
					RectangleF rectangleF = this.ᜁ(A_1, A_2);
					this.ᜀ(A_0.Canvas, A_1, rectangleF);
					ᜀ.ᜁ = this.ᜀ(A_1, A_2);
					flag3 = A_1.Height >= A_2.Height;
					num2 = 12;
					continue;
				}
				case 12:
					goto IL_00B8;
				case 13:
					if (flag4)
					{
						num2 = 11;
						continue;
					}
					goto IL_00B8;
				case 14:
					num2 = 6;
					continue;
				}
				if (A_0 != null)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012A;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				IL_00B8:
				num2 = 7;
				continue;
				IL_00CE:
				num2 = 9;
				continue;
				IL_012A:
				if (A_3.Format.Break == PdfLayoutBreakType.FitElement)
				{
					num2 = 2;
					continue;
				}
				goto IL_00CE;
				IL_00DD:
				flag4 = flag2;
				flag3 = false;
				num2 = 13;
			}
			IL_008D:
			throw new ArgumentNullException(PdfNamedAction.b("\ue280\uf682\uf784\uf586\uec88\ue58a歷\udf8e\uf090\uf492\uf094", num));
			IL_00C4:
			ᜀ.ᜂ = flag3 || A_3.Format.Layout == PdfLayoutType.OnePage;
			ᜀ.ᜀ = A_0;
			return ᜀ;
			IL_0210:
			throw new ArgumentNullException(PdfNamedAction.b("\uf180\ue282\uf784\ue686\ue488", num));
		}
		}
	}

	// Token: 0x06005823 RID: 22563 RVA: 0x00469270 File Offset: 0x00468270
	private RectangleF ᜀ(RectangleF A_0, sprᯞ.ᜀ A_1)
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
		RectangleF rectangleF = A_1.ᜁ;
		A_0.Y += rectangleF.Height;
		A_0.Height -= rectangleF.Height;
		return A_0;
	}

	// Token: 0x06005824 RID: 22564 RVA: 0x004692E0 File Offset: 0x004682E0
	private bool ᜂ(RectangleF A_0, RectangleF A_1)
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
		return A_1.Height <= A_0.Height;
	}

	// Token: 0x06005825 RID: 22565 RVA: 0x00469330 File Offset: 0x00468330
	private RectangleF ᜁ(RectangleF A_0, RectangleF A_1)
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
		RectangleF rectangleF = A_0;
		rectangleF.Y -= A_1.Y;
		rectangleF.Height += A_1.Y;
		return rectangleF;
	}

	// Token: 0x06005826 RID: 22566 RVA: 0x00469398 File Offset: 0x00468398
	private RectangleF ᜀ(RectangleF A_0, RectangleF A_1)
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
		RectangleF rectangleF = A_0;
		rectangleF.Height = Math.Min(rectangleF.Height, A_1.Height);
		return rectangleF;
	}

	// Token: 0x06005827 RID: 22567 RVA: 0x004693F0 File Offset: 0x004683F0
	private void ᜀ(PdfCanvas A_0, RectangleF A_1, RectangleF A_2)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			PdfGraphicsState pdfGraphicsState;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_0038;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0095;
				default:
					if (false)
					{
					}
					try
					{
						A_0.SetClip(A_1);
						this.ᜂ().Draw(A_0, A_2.Location);
						return;
					}
					finally
					{
						A_0.Restore(pdfGraphicsState);
					}
					goto IL_005E;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			IL_005E:
			pdfGraphicsState = A_0.Save();
			num2 = 2;
		}
		IL_0038:
		IL_0095:
		throw new ArgumentNullException(PdfNamedAction.b("\uec8a", num));
	}

	// Token: 0x06005828 RID: 22568 RVA: 0x004694B8 File Offset: 0x004684B8
	private EndPageLayoutEventArgs ᜀ(sprᯞ.ᜀ A_0)
	{
		EndPageLayoutEventArgs e;
		for (;;)
		{
			e = null;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					PdfLayoutResult pdfLayoutResult = this.ᜁ(A_0);
					e = new EndPageLayoutEventArgs(pdfLayoutResult);
					this.ᜂ().ᜀ(e);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return e;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				case 1:
					return e;
				case 2:
					if (true)
					{
					}
					if (this.ᜂ().RaiseEndPageLayout)
					{
						num = 0;
						continue;
					}
					return e;
				}
				break;
			}
		}
		return e;
	}

	// Token: 0x06005829 RID: 22569 RVA: 0x00469554 File Offset: 0x00468554
	private bool ᜀ(PdfPageBase A_0, ref RectangleF A_1)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					if (this.ᜂ().RaiseBeginPageLayout)
					{
						num = 2;
						continue;
					}
					return flag;
				case 2:
				{
					BeginPageLayoutEventArgs e = new BeginPageLayoutEventArgs(A_1, A_0);
					this.ᜂ().ᜀ(e);
					flag = e.Cancel;
					A_1 = e.Bounds;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return flag;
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
				break;
			}
		}
		return flag;
	}

	// Token: 0x0600582A RID: 22570 RVA: 0x00469600 File Offset: 0x00468600
	protected virtual float ᜀ(RectangleF A_0, RectangleF A_1, PdfPageBase A_2)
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
		return A_0.Height;
	}

	// Token: 0x0600582B RID: 22571 RVA: 0x00469644 File Offset: 0x00468644
	// Note: this type is marked as 'beforefieldinit'.
	static sprᯞ()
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
	}

	// Token: 0x04003E2B RID: 15915
	private new static int ᜀ;

	// Token: 0x04003E2C RID: 15916
	private new static float ᜁ;

	// Token: 0x04003E2D RID: 15917
	private new static bool ᜂ;

	// Token: 0x02000AFE RID: 2814
	private new struct ᜀ
	{
		// Token: 0x04003E2E RID: 15918
		public PdfPageBase ᜀ;

		// Token: 0x04003E2F RID: 15919
		public RectangleF ᜁ;

		// Token: 0x04003E30 RID: 15920
		public bool ᜂ;
	}
}
