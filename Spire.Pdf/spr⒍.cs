using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations;
using Spire.Pdf.Exporting.XPS.Schema;
using Spire.Pdf.Graphics;

// Token: 0x020007AC RID: 1964
internal class spr\u248D : IDisposable
{
	// Token: 0x06003BDA RID: 15322 RVA: 0x00307428 File Offset: 0x00306428
	public spr\u248D(PdfPageBase A_0, spr\u1DED A_1)
	{
		int num = 1;
		this.ᜄ = new char[] { ',' };
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue080\ue482\ue084", num));
		}
		this.ᜁ = A_0;
		this.ᜀ = A_0.Canvas;
		this.ᜂ = new PdfUnitConvertor();
		this.ᜃ = A_1;
	}

	// Token: 0x06003BDB RID: 15323 RVA: 0x00307498 File Offset: 0x00306498
	internal PdfCanvas ᜂ()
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
		return this.ᜀ;
	}

	// Token: 0x06003BDC RID: 15324 RVA: 0x003074DC File Offset: 0x003064DC
	internal PrivateFontCollection ᜁ()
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
		return PdfDocumentBase.PrivateFonts;
	}

	// Token: 0x06003BDD RID: 15325 RVA: 0x0030751C File Offset: 0x0030651C
	public void ᜁ(Glyphs A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				PdfGraphicsState pdfGraphicsState = this.ᜀ.Save();
				int num2 = 82;
				for (;;)
				{
					bool flag;
					PdfPen pdfPen;
					PdfBrush pdfBrush;
					PointF empty;
					PdfStringFormat pdfStringFormat;
					float num3;
					int num4;
					PdfLayoutResult pdfLayoutResult;
					PdfGraphicsState pdfGraphicsState2;
					int num5;
					PdfStringLayoutResult pdfStringLayoutResult;
					string text;
					PdfTextWidget pdfTextWidget;
					switch (num2)
					{
					case 0:
					{
						PdfFontBase pdfFontBase;
						if (!pdfFontBase.Metrics.ᜄ.Contains(PdfNamedAction.b("㝽\uf47f\ue381\ue883\uef85\ueb87", num)))
						{
							num2 = 99;
							continue;
						}
						goto IL_048F;
					}
					case 1:
						num2 = 107;
						continue;
					case 2:
						goto IL_0E67;
					case 3:
						if (A_0.GlyphsFill != null)
						{
							num2 = 45;
							continue;
						}
						goto IL_06CA;
					case 4:
					{
						if (!flag)
						{
							num2 = 30;
							continue;
						}
						PdfFontBase pdfFontBase;
						this.ᜀ.DrawString(A_0.UnicodeString, pdfFontBase, pdfPen, pdfBrush, empty, pdfStringFormat);
						num2 = 2;
						continue;
					}
					case 5:
					{
						PdfFontBase pdfFontBase;
						if (num3 > pdfFontBase.GetCharWidth(A_0.UnicodeString[num4], pdfStringFormat))
						{
							num2 = 55;
							continue;
						}
						goto IL_09D8;
					}
					case 6:
						goto IL_07DE;
					case 7:
						if (A_0.Clip != null)
						{
							num2 = 74;
							continue;
						}
						goto IL_095E;
					case 8:
						num2 = 79;
						continue;
					case 9:
						goto IL_06CA;
					case 10:
						goto IL_04CB;
					case 11:
					{
						PdfFontBase pdfFontBase;
						char c;
						PointF pointF;
						this.ᜀ.DrawString(c.ToString(), pdfFontBase, pdfBrush, pointF, pdfStringFormat);
						num2 = 33;
						continue;
					}
					case 12:
						goto IL_02CE;
					case 13:
						if (pdfLayoutResult != null)
						{
							num2 = 108;
							continue;
						}
						goto IL_023A;
					case 14:
						num2 = 53;
						continue;
					case 15:
						if (pdfGraphicsState2 != null)
						{
							num2 = 68;
							continue;
						}
						goto IL_0408;
					case 16:
						return;
					case 17:
						num2 = 5;
						continue;
					case 18:
						goto IL_0E67;
					case 19:
						if (!A_0.Indices.Contains(PdfNamedAction.b("噽", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_0F84;
					case 20:
					{
						if (!flag)
						{
							num2 = 11;
							continue;
						}
						PdfFontBase pdfFontBase;
						char c;
						PointF pointF;
						this.ᜀ.DrawString(c.ToString(), pdfFontBase, pdfPen, pdfBrush, pointF, pdfStringFormat);
						num2 = 59;
						continue;
					}
					case 21:
						if (A_0.GlyphsRenderTransform != null)
						{
							num2 = 110;
							continue;
						}
						goto IL_0EDD;
					case 22:
						num2 = 19;
						continue;
					case 23:
						goto IL_0959;
					case 24:
						goto IL_0408;
					case 25:
					{
						char[] array;
						if (num5 >= array.Length)
						{
							num2 = 61;
							continue;
						}
						char c = array[num5];
						PdfStringLayouter pdfStringLayouter = new PdfStringLayouter();
						PdfFontBase pdfFontBase;
						pdfStringLayoutResult = pdfStringLayouter.Layout(c.ToString(), pdfFontBase, pdfStringFormat, default(SizeF));
						PointF pointF = empty;
						pointF.X = -empty.Y - pdfStringLayoutResult.ActualSize.Width / 2f;
						pointF.Y = empty.X;
						num2 = 20;
						continue;
					}
					case 26:
						num2 = 114;
						continue;
					case 27:
						num2 = 86;
						continue;
					case 28:
						goto IL_0EDD;
					case 29:
						if (A_0.StyleSimulations == StyleSimulations.BoldItalicSimulation)
						{
							num2 = 10;
							continue;
						}
						goto IL_048F;
					case 30:
					{
						PdfFontBase pdfFontBase;
						this.ᜀ.DrawString(A_0.UnicodeString, pdfFontBase, pdfBrush, empty, pdfStringFormat);
						num2 = 44;
						continue;
					}
					case 31:
						num2 = 98;
						continue;
					case 32:
						if (A_0.StyleSimulations == StyleSimulations.BoldItalicSimulation)
						{
							num2 = 67;
							continue;
						}
						goto IL_09F9;
					case 33:
						goto IL_03CC;
					case 34:
						num2 = 73;
						continue;
					case 35:
						goto IL_083C;
					case 36:
						if (!A_0.IsSideways)
						{
							num2 = 83;
							continue;
						}
						goto IL_02CE;
					case 37:
						if (A_0.Indices != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0F84;
					case 38:
						if (num3 > 0f)
						{
							num2 = 17;
							continue;
						}
						goto IL_09D8;
					case 39:
						num2 = 29;
						continue;
					case 40:
					{
						string[] array2;
						if (array2.Length > 0)
						{
							num2 = 26;
							continue;
						}
						goto IL_0F84;
					}
					case 41:
						if (A_0.IsSideways)
						{
							num2 = 105;
							continue;
						}
						num2 = 4;
						continue;
					case 42:
					{
						PdfFontBase pdfFontBase;
						this.ᜀ.DrawString(text, pdfFontBase, pdfBrush, empty, pdfStringFormat);
						num2 = 52;
						continue;
					}
					case 43:
						goto IL_06CA;
					case 44:
						goto IL_0E67;
					case 45:
						num2 = 97;
						continue;
					case 46:
						pdfTextWidget.Pen = pdfPen;
						num2 = 93;
						continue;
					case 47:
						goto IL_0D77;
					case 48:
						goto IL_048F;
					case 49:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_048F;
						default:
							if (false)
							{
							}
							if (A_0.StyleSimulations != StyleSimulations.ItalicSimulation)
							{
								num2 = 39;
								continue;
							}
							goto IL_04CB;
						}
						break;
					case 50:
						this.ᜀ.Restore(pdfGraphicsState);
						num2 = 16;
						continue;
					case 51:
						this.ᜀ.Restore(pdfGraphicsState);
						num2 = 23;
						continue;
					case 52:
						goto IL_0223;
					case 53:
						if (A_0.Indices.Contains(PdfNamedAction.b("剽", num)))
						{
							num2 = 22;
							continue;
						}
						goto IL_0F84;
					case 54:
					{
						empty = new PointF(this.ᜀ(A_0.OriginX), this.ᜀ(A_0.OriginY));
						PdfFontBase pdfFontBase = this.ᜀ(A_0);
						PdfStringFormat pdfStringFormat2 = new PdfStringFormat();
						pdfFontBase.Metrics.ᜀ(pdfStringFormat2);
						float size = pdfFontBase.Size;
						num2 = 36;
						continue;
					}
					case 55:
						pdfLayoutResult = pdfTextWidget.Draw(this.ᜁ as PdfNewPage, empty, num3, new PdfTextLayout());
						num2 = 47;
						continue;
					case 56:
						goto IL_06CA;
					case 57:
						num4 = 0;
						num2 = 60;
						continue;
					case 58:
						goto IL_095E;
					case 59:
						goto IL_03CC;
					case 60:
						goto IL_0F5C;
					case 61:
						this.ᜀ.RotateTransform(90f);
						num2 = 18;
						continue;
					case 62:
						flag = true;
						pdfPen = new PdfPen(pdfBrush);
						pdfPen.Width = 0.3f;
						num2 = 76;
						continue;
					case 63:
						if (A_0.StyleSimulations != StyleSimulations.BoldSimulation)
						{
							num2 = 88;
							continue;
						}
						goto IL_08D8;
					case 64:
						goto IL_0B07;
					case 65:
						pdfBrush = this.ᜀ(A_0.GlyphsFill.Item as Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush);
						num2 = 9;
						continue;
					case 66:
						pdfBrush = this.ᜀ(A_0.GlyphsFill.Item as RadialGradientBrush);
						num2 = 56;
						continue;
					case 67:
						goto IL_08D8;
					case 68:
						this.ᜀ.Restore(pdfGraphicsState2);
						pdfGraphicsState2 = null;
						num2 = 24;
						continue;
					case 69:
						if (!A_0.Indices.Contains(PdfNamedAction.b("偽", num)))
						{
							num2 = 34;
							continue;
						}
						goto IL_0F84;
					case 70:
						goto IL_0F5C;
					case 71:
					{
						PdfFontBase pdfFontBase;
						if (!pdfFontBase.Metrics.ᜄ.Contains(PdfNamedAction.b("㱽\uef7f\uee81\ue083", num)))
						{
							num2 = 62;
							continue;
						}
						goto IL_09F9;
					}
					case 72:
						if (A_0.UnicodeString != null)
						{
							num2 = 94;
							continue;
						}
						goto IL_0408;
					case 73:
						if (!A_0.Indices.Contains(PdfNamedAction.b("卽", num)))
						{
							num2 = 111;
							continue;
						}
						goto IL_0F84;
					case 74:
					{
						PdfPath pdfPath = this.ᜊ(A_0.Clip);
						this.ᜀ.SetClip(pdfPath);
						num2 = 58;
						continue;
					}
					case 75:
					{
						string[] array2;
						if (array2[num4].Length > 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_0B07;
					}
					case 76:
						goto IL_09F9;
					case 77:
						num2 = 3;
						continue;
					case 78:
						if (pdfGraphicsState != null)
						{
							num2 = 51;
							continue;
						}
						return;
					case 79:
					{
						string[] array2;
						if (array2[num4].Contains(PdfNamedAction.b("剽", num)))
						{
							num2 = 81;
							continue;
						}
						goto IL_0B07;
					}
					case 80:
					{
						string[] array2 = A_0.Indices.Split(new char[] { ';' });
						pdfTextWidget = new PdfTextWidget();
						pdfLayoutResult = null;
						num3 = 0f;
						num2 = 40;
						continue;
					}
					case 81:
					{
						string[] array2;
						array2[num4] = array2[num4].Split(new char[] { ',' })[1];
						int num6 = 0;
						int.TryParse(array2[num4], out num6);
						num3 = (float)((double)num6 * A_0.FontRenderingEmSize / 100.0);
						num3 = this.ᜀ((double)num3);
						num2 = 64;
						continue;
					}
					case 82:
						if (A_0.RenderTransform != null)
						{
							num2 = 100;
							continue;
						}
						goto IL_0886;
					case 83:
					{
						float size;
						empty.Y -= size;
						num2 = 12;
						continue;
					}
					case 84:
					{
						string[] array2;
						if (num4 >= array2.Length)
						{
							num2 = 31;
							continue;
						}
						pdfTextWidget.Text = A_0.UnicodeString[num4].ToString();
						PdfFontBase pdfFontBase;
						pdfTextWidget.Font = pdfFontBase;
						pdfTextWidget.Brush = pdfBrush;
						num2 = 103;
						continue;
					}
					case 85:
						if (A_0.Fill == null)
						{
							num2 = 77;
							continue;
						}
						goto IL_06CA;
					case 86:
						if (!A_0.Indices.Contains(PdfNamedAction.b("᭽", num)))
						{
							num2 = 80;
							continue;
						}
						goto IL_0F84;
					case 87:
						if (pdfGraphicsState != null)
						{
							num2 = 50;
							continue;
						}
						return;
					case 88:
						num2 = 32;
						continue;
					case 89:
					{
						if (!flag)
						{
							if (true)
							{
							}
							num2 = 42;
							continue;
						}
						PdfFontBase pdfFontBase;
						this.ᜀ.DrawString(text, pdfFontBase, pdfPen, pdfBrush, empty, pdfStringFormat);
						num2 = 101;
						continue;
					}
					case 90:
						if (A_0.GlyphsFill.Item is RadialGradientBrush)
						{
							num2 = 66;
							continue;
						}
						goto IL_06CA;
					case 91:
						num2 = 69;
						continue;
					case 92:
						if (A_0.GlyphsFill.Item is Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush)
						{
							num2 = 65;
							continue;
						}
						num2 = 90;
						continue;
					case 93:
						goto IL_0DD4;
					case 94:
						num2 = 109;
						continue;
					case 95:
						goto IL_023A;
					case 96:
						goto IL_0886;
					case 97:
						if (A_0.GlyphsFill.Item is SolidColorBrush)
						{
							num2 = 102;
							continue;
						}
						num2 = 92;
						continue;
					case 98:
						if (pdfGraphicsState2 != null)
						{
							num2 = 106;
							continue;
						}
						goto IL_07DE;
					case 99:
						pdfGraphicsState2 = this.ᜀ.Save();
						this.ᜀ.TranslateTransform(empty.X, empty.Y);
						this.ᜀ.SkewTransform(0f, -10f);
						empty = PointF.Empty;
						num2 = 48;
						continue;
					case 100:
						pdfGraphicsState = this.ᜀ.Save();
						this.ᜉ(A_0.RenderTransform);
						num2 = 96;
						continue;
					case 101:
						goto IL_0223;
					case 102:
						pdfBrush = new PdfSolidBrush(this.ᜂ((A_0.GlyphsFill.Item as SolidColorBrush).Color));
						num2 = 43;
						continue;
					case 103:
						if (flag)
						{
							num2 = 46;
							continue;
						}
						goto IL_0DD4;
					case 104:
						goto IL_083C;
					case 105:
					{
						this.ᜀ.RotateTransform(-90f);
						char[] array3 = A_0.UnicodeString.ToCharArray();
						char[] array = array3;
						num5 = 0;
						num2 = 35;
						continue;
					}
					case 106:
						this.ᜀ.Restore(pdfGraphicsState2);
						pdfGraphicsState2 = null;
						num2 = 6;
						continue;
					case 107:
						if (!A_0.Indices.Contains(PdfNamedAction.b("坽", num)))
						{
							num2 = 91;
							continue;
						}
						goto IL_0F84;
					case 108:
						empty.X = pdfLayoutResult.Bounds.Right;
						num2 = 95;
						continue;
					case 109:
						if (A_0.FontRenderingEmSize > 0.0)
						{
							num2 = 54;
							continue;
						}
						goto IL_0408;
					case 110:
						pdfGraphicsState = this.ᜀ.Save();
						this.ᜉ(A_0.GlyphsRenderTransform.MatrixTransform.Matrix);
						num2 = 28;
						continue;
					case 111:
						num2 = 112;
						continue;
					case 112:
						if (!A_0.Indices.Contains(PdfNamedAction.b("㭽", num)))
						{
							num2 = 27;
							continue;
						}
						goto IL_0F84;
					case 113:
						goto IL_0D77;
					case 114:
					{
						string[] array2;
						if (array2.Length <= A_0.UnicodeString.Length)
						{
							num2 = 57;
							continue;
						}
						goto IL_0F84;
					}
					}
					break;
					IL_0223:
					num4++;
					num2 = 70;
					continue;
					IL_023A:
					num2 = 75;
					continue;
					IL_02CE:
					pdfGraphicsState2 = null;
					num2 = 49;
					continue;
					IL_03CC:
					empty.X += this.ᜀ((double)pdfStringLayoutResult.ActualSize.Height);
					num5++;
					num2 = 104;
					continue;
					IL_0408:
					num2 = 87;
					continue;
					IL_048F:
					pdfBrush = this.ᜄ(A_0.Fill);
					pdfPen = null;
					flag = false;
					num2 = 85;
					continue;
					IL_04CB:
					num2 = 0;
					continue;
					IL_06CA:
					num2 = 63;
					continue;
					IL_07DE:
					num2 = 78;
					continue;
					IL_083C:
					num2 = 25;
					continue;
					IL_0886:
					num2 = 21;
					continue;
					IL_08D8:
					num2 = 71;
					continue;
					IL_095E:
					num2 = 72;
					continue;
					IL_09D8:
					pdfLayoutResult = pdfTextWidget.Draw(this.ᜁ, empty);
					num2 = 113;
					continue;
					IL_09F9:
					pdfStringFormat = new PdfStringFormat();
					pdfStringFormat.MeasureTrailingSpaces = true;
					num2 = 37;
					continue;
					IL_0B07:
					num2 = 38;
					continue;
					IL_0D77:
					text = A_0.UnicodeString.Substring(num4, 1);
					num2 = 89;
					continue;
					IL_0DD4:
					pdfTextWidget.StringFormat = pdfStringFormat;
					num3 = 0f;
					num2 = 13;
					continue;
					IL_0E67:
					num2 = 15;
					continue;
					IL_0EDD:
					num2 = 7;
					continue;
					IL_0F5C:
					num2 = 84;
					continue;
					IL_0F84:
					num2 = 41;
				}
			}
			return;
			IL_0959:
			return;
		}
	}

	// Token: 0x06003BDE RID: 15326 RVA: 0x003084F0 File Offset: 0x003074F0
	public PdfPath ᜊ(string A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 18;
			GraphicsPath graphicsPath;
			PdfPath pdfPath;
			PathGeometry pathGeometry;
			for (;;)
			{
				List<PointF> list;
				spr\u2592 spr_u;
				PointF pointF;
				PointF pointF4;
				List<PointF> list2;
				PointF[] array2;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0340;
					default:
						if (false)
						{
						}
						num2 = 60;
						continue;
					}
					break;
				case 1:
					num2 = 15;
					continue;
				case 2:
				{
					char c;
					switch (c)
					{
					case 'A':
						num2 = 20;
						continue;
					case 'B':
						goto IL_0AEB;
					case 'C':
						list = new List<PointF>();
						num2 = 33;
						continue;
					default:
						num2 = 29;
						continue;
					}
					break;
				}
				case 3:
				{
					float num3;
					if (spr_u.ᜀ(out num3))
					{
						num2 = 8;
						continue;
					}
					goto IL_0AEB;
				}
				case 4:
				{
					char c;
					if (c != 'z')
					{
						num2 = 82;
						continue;
					}
					goto IL_0A9F;
				}
				case 5:
					num2 = 35;
					continue;
				case 6:
					goto IL_0AEB;
				case 7:
					goto IL_0AEB;
				case 8:
				{
					float num3;
					float num4 = this.ᜀ((double)num3);
					graphicsPath.AddLine(pointF, new PointF(pointF.X, num4));
					pointF = new PointF(pointF.X, num4);
					num2 = 59;
					continue;
				}
				case 9:
				{
					PointF pointF2;
					if (!spr_u.ᜀ(out pointF2))
					{
						num2 = 28;
						continue;
					}
					PointF pointF3;
					graphicsPath.AddLine(pointF3, this.ᜀ(pointF2));
					pointF4 = (pointF3 = this.ᜀ(pointF2));
					num2 = 54;
					continue;
				}
				case 10:
				{
					float num5;
					if (spr_u.ᜀ(out num5))
					{
						num2 = 21;
						continue;
					}
					goto IL_0AEB;
				}
				case 11:
					goto IL_0340;
				case 12:
				{
					char c;
					if (c <= 'h')
					{
						num2 = 61;
						continue;
					}
					num2 = 24;
					continue;
				}
				case 13:
					goto IL_0656;
				case 14:
					goto IL_0AEB;
				case 15:
					goto IL_0AEB;
				case 16:
				{
					char c;
					if (c != 'v')
					{
						num2 = 79;
						continue;
					}
					num2 = 68;
					continue;
				}
				case 17:
					goto IL_0656;
				case 19:
					goto IL_0AEB;
				case 20:
				{
					PointF pointF2;
					if (spr_u.ᜀ(out pointF2))
					{
						num2 = 50;
						continue;
					}
					goto IL_0AEB;
				}
				case 21:
				{
					float num5;
					float num6 = this.ᜀ((double)num5);
					graphicsPath.AddLine(pointF, new PointF(num6, pointF.Y));
					pointF = new PointF(num6, pointF.Y);
					num2 = 23;
					continue;
				}
				case 22:
				{
					char c2;
					if ((c2 = spr_u.ᜄ()) == '\0')
					{
						num2 = 42;
						continue;
					}
					char c = c2;
					num2 = 65;
					continue;
				}
				case 23:
					goto IL_0AEB;
				case 24:
				{
					char c;
					if (c != 'l')
					{
						num2 = 91;
						continue;
					}
					goto IL_054C;
				}
				case 25:
					if (graphicsPath.PathData.Points.LongLength > 0L)
					{
						num2 = 39;
						continue;
					}
					goto IL_0B85;
				case 26:
					goto IL_0AEB;
				case 27:
				{
					char c;
					switch (c)
					{
					case 'F':
						num2 = 96;
						continue;
					case 'G':
						goto IL_0AEB;
					case 'H':
						num2 = 10;
						continue;
					default:
						num2 = 11;
						continue;
					}
					break;
				}
				case 28:
					num2 = 14;
					continue;
				case 29:
					num2 = 27;
					continue;
				case 30:
				{
					PointF pointF2;
					if (spr_u.ᜀ(out pointF2))
					{
						num2 = 83;
						continue;
					}
					goto IL_0AEB;
				}
				case 31:
					if (list2.Count >= 0)
					{
						num2 = 63;
						continue;
					}
					goto IL_0AEB;
				case 32:
					goto IL_0A61;
				case 33:
					if (pointF4 != PointF.Empty)
					{
						num2 = 88;
						continue;
					}
					list.Add(pointF);
					num2 = 13;
					continue;
				case 34:
				{
					PointF pointF2;
					PointF pointF5;
					float num7;
					float num8;
					float num9;
					list2 = this.ᜀ(pointF, pointF5, pointF2.X, pointF2.Y, (double)num7, (double)num8 == 1.0, (double)num9 != 1.0);
					num2 = 37;
					continue;
				}
				case 35:
				{
					char c;
					if (c != 'V')
					{
						num2 = 1;
						continue;
					}
					num2 = 3;
					continue;
				}
				case 36:
					num2 = 2;
					continue;
				case 37:
					if (true)
					{
					}
					if (list2.Count == 0)
					{
						num2 = 43;
						continue;
					}
					num2 = 31;
					continue;
				case 38:
					goto IL_0AEB;
				case 39:
					pdfPath = new PdfPath(graphicsPath.PathPoints, graphicsPath.PathTypes);
					num2 = 58;
					continue;
				case 40:
				{
					char c;
					if (c != 'Z')
					{
						num2 = 45;
						continue;
					}
					goto IL_0A9F;
				}
				case 41:
					if (spr_u.ᜂ())
					{
						num2 = 64;
						continue;
					}
					graphicsPath.CloseFigure();
					num2 = 51;
					continue;
				case 42:
					num2 = 25;
					continue;
				case 43:
				{
					PointF pointF5;
					graphicsPath.AddLine(pointF, pointF5);
					pointF = pointF5;
					num2 = 32;
					continue;
				}
				case 44:
				{
					float num5;
					float num10 = this.ᜀ((double)num5);
					graphicsPath.AddLine(pointF, new PointF(pointF.X + num10, pointF.Y));
					pointF = new PointF(pointF.X + num10, pointF.Y);
					num2 = 6;
					continue;
				}
				case 45:
					num2 = 87;
					continue;
				case 46:
					goto IL_06AF;
				case 47:
					goto IL_05C7;
				case 48:
				{
					float num3;
					float num11 = this.ᜀ((double)num3);
					graphicsPath.AddLine(pointF, new PointF(pointF.X, pointF.Y + num11));
					pointF = new PointF(pointF.X, pointF.Y + num11);
					num2 = 81;
					continue;
				}
				case 49:
				{
					int num12;
					PointF[] array;
					if (num12 >= array.Length)
					{
						num2 = 75;
						continue;
					}
					PointF pointF6 = array[num12];
					list.Add(this.ᜀ(pointF6));
					num12++;
					num2 = 46;
					continue;
				}
				case 50:
				{
					float num7;
					spr_u.ᜀ(out num7);
					float num8;
					spr_u.ᜀ(out num8);
					float num9;
					spr_u.ᜀ(out num9);
					PointF pointF5;
					spr_u.ᜀ(out pointF5);
					PointF pointF2 = this.ᜀ(pointF2);
					pointF5 = this.ᜀ(pointF5);
					num2 = 34;
					continue;
				}
				case 51:
					goto IL_0AEB;
				case 52:
					goto IL_05C7;
				case 53:
					goto IL_0AEB;
				case 54:
					goto IL_05C7;
				case 55:
					goto IL_0240;
				case 56:
				{
					float num5;
					if (spr_u.ᜀ(out num5))
					{
						num2 = 44;
						continue;
					}
					goto IL_0AEB;
				}
				case 57:
					if ((list.Count - 1) % 3 == 0)
					{
						num2 = 72;
						continue;
					}
					graphicsPath.AddLines(list.ToArray());
					num2 = 71;
					continue;
				case 58:
					goto IL_0B63;
				case 59:
					goto IL_0AEB;
				case 60:
				{
					char c;
					if (c <= 'H')
					{
						num2 = 36;
						continue;
					}
					num2 = 66;
					continue;
				}
				case 61:
					num2 = 40;
					continue;
				case 62:
					goto IL_06D1;
				case 63:
					goto IL_0A61;
				case 64:
					graphicsPath.CloseAllFigures();
					num2 = 19;
					continue;
				case 65:
				{
					char c;
					if (c <= 'V')
					{
						num2 = 0;
						continue;
					}
					num2 = 12;
					continue;
				}
				case 66:
				{
					char c;
					switch (c)
					{
					case 'L':
						goto IL_054C;
					case 'M':
						num2 = 30;
						continue;
					default:
						num2 = 5;
						continue;
					}
					break;
				}
				case 67:
					goto IL_0AEB;
				case 68:
				{
					float num3;
					if (spr_u.ᜀ(out num3))
					{
						num2 = 48;
						continue;
					}
					goto IL_0AEB;
				}
				case 69:
					goto IL_06AF;
				case 70:
					num2 = 86;
					continue;
				case 71:
					goto IL_0754;
				case 72:
					graphicsPath.AddBeziers(list.ToArray());
					num2 = 92;
					continue;
				case 73:
					if (pathGeometry.Figures != null)
					{
						num2 = 74;
						continue;
					}
					goto IL_0238;
				case 74:
					A_0 = pathGeometry.Figures;
					num2 = 55;
					continue;
				case 75:
					goto IL_06D1;
				case 76:
					goto IL_01BF;
				case 77:
					goto IL_0AEB;
				case 78:
					num2 = 57;
					continue;
				case 79:
					num2 = 4;
					continue;
				case 80:
				{
					if (!spr_u.ᜀ(out array2))
					{
						num2 = 78;
						continue;
					}
					PointF[] array = array2;
					int num12 = 0;
					num2 = 69;
					continue;
				}
				case 81:
					goto IL_0AEB;
				case 82:
					num2 = 67;
					continue;
				case 83:
				{
					graphicsPath.StartFigure();
					PointF pointF2;
					pointF = this.ᜀ(pointF2);
					pointF4 = PointF.Empty;
					num2 = 90;
					continue;
				}
				case 84:
					if (A_0.Contains(PdfNamedAction.b("퍿\uf681\ue583\uf285\ue187\ue989\ude8b\ueb8d\ue38f\ufd91\ue193\ue495ﮗﾙ", num)))
					{
						num2 = 89;
						continue;
					}
					goto IL_0240;
				case 85:
					goto IL_0AEB;
				case 86:
				{
					float num13;
					graphicsPath.FillMode = ((num13 == 0f) ? FillMode.Alternate : FillMode.Winding);
					num2 = 26;
					continue;
				}
				case 87:
				{
					char c;
					if (c != 'h')
					{
						num2 = 95;
						continue;
					}
					num2 = 56;
					continue;
				}
				case 88:
					list.Add(pointF4);
					num2 = 17;
					continue;
				case 89:
					pathGeometry = this.ᜆ(A_0) as PathGeometry;
					num2 = 73;
					continue;
				case 90:
					goto IL_0AEB;
				case 91:
					num2 = 16;
					continue;
				case 92:
					goto IL_0754;
				case 93:
				{
					if (pointF4 != PointF.Empty)
					{
						num2 = 94;
						continue;
					}
					PointF pointF3 = pointF;
					num2 = 47;
					continue;
				}
				case 94:
				{
					PointF pointF3 = pointF4;
					num2 = 52;
					continue;
				}
				case 95:
					num2 = 7;
					continue;
				case 96:
				{
					float num13;
					if (spr_u.ᜀ(out num13))
					{
						num2 = 70;
						continue;
					}
					goto IL_0AEB;
				}
				}
				if (A_0 == null)
				{
					num2 = 76;
					continue;
				}
				num2 = 84;
				continue;
				IL_0240:
				A_0 = A_0.Trim();
				spr_u = new spr\u2592(A_0);
				spr_u.ᜀ(0);
				pointF = PointF.Empty;
				pointF4 = PointF.Empty;
				graphicsPath = new GraphicsPath();
				num2 = 38;
				continue;
				IL_0340:
				num2 = 85;
				continue;
				IL_054C:
				list = new List<PointF>();
				num2 = 93;
				continue;
				IL_05C7:
				num2 = 9;
				continue;
				IL_0656:
				array2 = null;
				num2 = 62;
				continue;
				IL_06AF:
				num2 = 49;
				continue;
				IL_06D1:
				num2 = 80;
				continue;
				IL_0754:
				pointF4 = list[list.Count - 1];
				list.Clear();
				num2 = 53;
				continue;
				IL_0A61:
				graphicsPath.AddBeziers(list2.ToArray());
				pointF = list2[list2.Count - 1];
				list2.Clear();
				num2 = 77;
				continue;
				IL_0A9F:
				num2 = 41;
				continue;
				IL_0AEB:
				num2 = 22;
			}
			IL_01BF:
			return null;
			IL_0238:
			return this.ᜀ(pathGeometry);
			IL_0B63:
			pdfPath.FillMode = ((graphicsPath.FillMode == FillMode.Alternate) ? PdfFillMode.Alternate : PdfFillMode.Winding);
			pdfPath.CloseAllFigures();
			return pdfPath;
			IL_0B85:
			return new PdfPath();
		}
		}
	}

	// Token: 0x06003BDF RID: 15327 RVA: 0x00309088 File Offset: 0x00308088
	private List<PointF> ᜀ(PointF A_0, PointF A_1, float A_2, float A_3, double A_4, bool A_5, bool A_6)
	{
		switch (0)
		{
		default:
		{
			List<PointF> list;
			Matrix matrix;
			PointF pointF3;
			PointF pointF4;
			double num16;
			PointF empty;
			PointF pointF5;
			PointF empty2;
			PointF[] array;
			PointF pointF6;
			for (;;)
			{
				list = new List<PointF>();
				list.Add(A_0);
				bool flag = false;
				matrix = new Matrix();
				double num = (double)((A_1.X - A_0.X) / 2f);
				double num2 = (double)((A_1.Y - A_0.Y) / 2f);
				PointF pointF = new PointF(A_1.X - A_0.X, A_1.Y - A_0.Y);
				double num3 = Math.Sqrt((double)(pointF.X * pointF.X + pointF.Y * pointF.Y)) / 2.0;
				A_4 = -A_4 * 0.017453292519943295;
				double num4 = Math.Cos(A_4);
				double num5 = Math.Sin(A_4);
				double num6 = num * num4 - num2 * num5;
				num2 = num * num5 + num2 * num4;
				num = num6;
				num /= (double)A_2;
				num2 /= (double)A_3;
				num3 = num * num + num2 * num2;
				int num7 = 16;
				for (;;)
				{
					double num8;
					double num9;
					double num10;
					double num11;
					int num12;
					int num13;
					double num14;
					double num15;
					switch (num7)
					{
					case 0:
						num8 = -num6 * num2;
						num9 = num6 * num;
						num7 = 10;
						continue;
					case 1:
						if (flag)
						{
							if (true)
							{
							}
							num7 = 13;
							continue;
						}
						num7 = 9;
						continue;
					case 2:
						goto IL_0410;
					case 3:
						goto IL_0384;
					case 4:
						goto IL_057B;
					case 5:
						goto IL_055A;
					case 6:
						if (flag)
						{
							num7 = 2;
							continue;
						}
						num7 = 18;
						continue;
					case 7:
						goto IL_03C4;
					case 8:
						goto IL_055A;
					case 9:
						num10 = -num5 * (double)A_3 * num8 + num4 * (double)A_3 * num9;
						goto IL_0487;
					case 10:
						goto IL_03C4;
					case 11:
						num11 = 0.0;
						goto IL_0415;
					case 12:
						num6 = Math.Sqrt(num3);
						A_2 *= (float)num6;
						A_3 *= (float)num6;
						num9 = (num8 = 0.0);
						flag = true;
						num /= num6;
						num2 /= num6;
						num7 = 14;
						continue;
					case 13:
						num7 = 19;
						continue;
					case 14:
						goto IL_03C4;
					case 15:
					{
						if (num12 >= num13)
						{
							num7 = 4;
							continue;
						}
						PointF pointF2 = new PointF((float)((double)pointF3.X * num14 - (double)pointF3.Y * num15), (float)((double)pointF3.X * num15 + (double)pointF3.Y * num14));
						pointF4 = new PointF((float)(-(float)num16) * pointF2.Y, (float)num16 * pointF2.X);
						empty = new PointF(pointF3.X + pointF5.X, pointF3.Y + pointF5.Y);
						empty2 = new PointF(pointF2.X - pointF4.X, pointF2.Y - pointF4.Y);
						array = new PointF[] { empty, empty2, pointF2 };
						matrix.TransformPoints(array);
						list.AddRange(array);
						pointF3 = pointF2;
						pointF5 = pointF4;
						num12++;
						num7 = 8;
						continue;
					}
					case 16:
						if (num3 > 1.0)
						{
							num7 = 12;
							continue;
						}
						num6 = Math.Sqrt((1.0 - num3) / num3);
						num7 = 17;
						continue;
					case 17:
						if (A_5 == A_6)
						{
							num7 = 0;
							continue;
						}
						num8 = num6 * num2;
						num9 = -num6 * num;
						num7 = 7;
						continue;
					case 18:
						num11 = num4 * (double)A_2 * num8 + num5 * (double)A_2 * num9;
						goto IL_0415;
					case 19:
						num10 = 0.0;
						goto IL_0487;
					case 20:
						num16 = -num16;
						num7 = 3;
						continue;
					case 21:
						if (!A_6)
						{
							goto IL_0384;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0410;
						default:
							if (false)
							{
							}
							num7 = 20;
							continue;
						}
						break;
					}
					break;
					IL_0384:
					pointF5 = new PointF((float)(-(float)num16) * pointF3.Y, (float)num16 * pointF3.X);
					empty = PointF.Empty;
					empty2 = PointF.Empty;
					num12 = 1;
					num7 = 5;
					continue;
					IL_03C4:
					pointF3 = new PointF((float)(-(float)num - num8), (float)(-(float)num2 - num9));
					pointF6 = new PointF((float)(num - num8), (float)(num2 - num9));
					num7 = 6;
					continue;
					IL_0410:
					num7 = 11;
					continue;
					IL_0415:
					double num17 = num11;
					num7 = 1;
					continue;
					IL_0487:
					double num18 = num10;
					matrix = new Matrix((float)num4 * A_2, (float)(-(float)num5) * A_2, (float)num5 * A_3, (float)num4 * A_3, (float)num17 + (A_1.X + A_0.X) / 2f, (float)num18 + (A_1.Y + A_0.Y) / 2f);
					this.ᜀ(pointF3, pointF6, A_5, A_6, out num14, out num15, out num13);
					num16 = this.ᜀ(num14, 1.0);
					num7 = 21;
					continue;
					IL_055A:
					num7 = 15;
				}
			}
			IL_057B:
			pointF4 = new PointF((float)(-(float)num16) * pointF6.Y, (float)num16 * pointF6.X);
			empty = new PointF(pointF3.X + pointF5.X, pointF3.Y + pointF5.Y);
			empty2 = new PointF(pointF6.X - pointF4.X, pointF6.Y - pointF4.Y);
			array = new PointF[] { empty, empty2 };
			matrix.TransformPoints(array);
			list.AddRange(array);
			list.Add(new PointF(A_1.X, A_1.Y));
			return list;
		}
		}
	}

	// Token: 0x06003BE0 RID: 15328 RVA: 0x003096D4 File Offset: 0x003086D4
	private void ᜀ(PointF A_0, PointF A_1, bool A_2, bool A_3, out double A_4, out double A_5, out int A_6)
	{
		double num2;
		for (;;)
		{
			A_4 = (double)(A_0.X * A_1.X + A_0.Y * A_1.Y);
			A_5 = (double)(A_0.X * A_1.Y - A_0.Y * A_1.X);
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num2 -= 6.283185307179586;
					num = 5;
					continue;
				case 1:
					goto IL_01C8;
				case 2:
					num2 += 6.283185307179586;
					num = 12;
					continue;
				case 3:
					num = 8;
					continue;
				case 4:
					goto IL_01C8;
				case 5:
					goto IL_01B0;
				case 6:
					if (num2 > 0.0)
					{
						num = 0;
						continue;
					}
					goto IL_0214;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013F;
					default:
						if (false)
						{
						}
						A_6 = 4;
						if (true)
						{
						}
						num = 15;
						continue;
					}
					break;
				case 8:
					if (num2 < 0.0)
					{
						num = 2;
						continue;
					}
					goto IL_0214;
				case 9:
					goto IL_013F;
				case 10:
					if (A_4 >= 0.0)
					{
						num = 9;
						continue;
					}
					num = 14;
					continue;
				case 11:
					if (!A_3)
					{
						num = 3;
						continue;
					}
					num = 6;
					continue;
				case 12:
					goto IL_018D;
				case 13:
					A_6 = 3;
					num = 1;
					continue;
				case 14:
					if (A_2)
					{
						num = 13;
						continue;
					}
					A_6 = 2;
					num = 4;
					continue;
				case 15:
					goto IL_01C8;
				case 16:
					if (A_2)
					{
						num = 7;
						continue;
					}
					goto IL_01C3;
				}
				break;
				IL_013F:
				num = 16;
				continue;
				IL_01C8:
				num2 = Math.Atan2(A_5, A_4);
				num = 11;
			}
		}
		IL_018D:
		IL_01B0:
		goto IL_0214;
		IL_01C3:
		A_6 = 1;
		return;
		IL_0214:
		num2 /= (double)A_6;
		A_4 = Math.Cos(num2);
		A_5 = Math.Sin(num2);
	}

	// Token: 0x06003BE1 RID: 15329 RVA: 0x00309910 File Offset: 0x00308910
	private double ᜀ(double A_0, double A_1)
	{
		switch (0)
		{
		default:
		{
			double num2;
			for (;;)
			{
				IL_0053:
				double num = A_1 * A_1;
				num2 = 0.0;
				double num3 = (num + A_0) / 2.0;
				int num4 = 4;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B0;
					default:
						if (false)
						{
						}
						switch (num4)
						{
						case 0:
							goto IL_00B0;
						case 1:
							return num2;
						case 2:
							return num2;
						case 3:
							goto IL_00DF;
						case 4:
						{
							if (true)
							{
							}
							if (num3 < 0.0)
							{
								num4 = 1;
								continue;
							}
							double num5 = num - num3;
							num4 = 7;
							continue;
						}
						case 5:
							num2 = 0.0;
							num4 = 0;
							continue;
						case 6:
						{
							double num5;
							if (num2 <= num5 * 1E-06)
							{
								num4 = 5;
								continue;
							}
							num2 = 4.0 * (A_1 - num3) / num5 / 3.0;
							num4 = 3;
							continue;
						}
						case 7:
						{
							double num5;
							if (num5 <= 0.0)
							{
								num4 = 2;
								continue;
							}
							num5 = Math.Sqrt(num5);
							num3 = Math.Sqrt(num3);
							num2 = 4.0 * (A_1 - num3) / 3.0;
							num4 = 6;
							continue;
						}
						}
						goto IL_0053;
					}
				}
			}
			return num2;
			IL_00B0:
			IL_00DF:
			return num2;
		}
		}
	}

	// Token: 0x06003BE2 RID: 15330 RVA: 0x00309A8C File Offset: 0x00308A8C
	private void ᜀ()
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

	// Token: 0x06003BE3 RID: 15331 RVA: 0x00309AC8 File Offset: 0x00308AC8
	public void ᜀ(Spire.Pdf.Exporting.XPS.Schema.Path A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				float[] array = null;
				PdfPen pdfPen = null;
				PdfBrush pdfBrush = null;
				Image image = null;
				SizeF sizeF = SizeF.Empty;
				PdfGraphicsState pdfGraphicsState = this.ᜂ().Save();
				int num2 = 27;
				for (;;)
				{
					PdfPath pdfPath;
					PdfUriAnnotation pdfUriAnnotation;
					double num3;
					double num4;
					string text;
					string[] array2;
					int num5;
					switch (num2)
					{
					case 0:
						num2 = 123;
						continue;
					case 1:
						goto IL_1530;
					case 2:
						if (A_0.PathStroke.Item is Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush)
						{
							num2 = 43;
							continue;
						}
						num2 = 56;
						continue;
					case 3:
					{
						VisualBrush visualBrush;
						Glyphs glyphs = visualBrush.VisualBrushVisual.Item as Glyphs;
						sizeF = new SizeF(pdfPath.Points[1].X - pdfPath.Points[0].X, pdfPath.Points[2].Y - pdfPath.Points[0].Y);
						RectangleF rectangleF = this.ᜇ(visualBrush.Viewport);
						RectangleF rectangleF2 = this.ᜇ(visualBrush.Viewbox);
						PdfFontBase pdfFontBase = this.ᜀ(glyphs);
						PdfTilingBrush pdfTilingBrush = new PdfTilingBrush(new SizeF(rectangleF.Width, rectangleF.Height));
						PdfBrush pdfBrush2 = new PdfSolidBrush(ColorTranslator.FromHtml(glyphs.Fill));
						pdfTilingBrush.Graphics.ScaleTransform(rectangleF.Width / rectangleF2.Width, rectangleF.Height / rectangleF2.Height);
						pdfTilingBrush.Graphics.DrawString(glyphs.UnicodeString, pdfFontBase, pdfBrush2, default(PointF));
						PdfPen pdfPen2 = new PdfPen(pdfTilingBrush, (float)A_0.StrokeThickness);
						this.ᜂ().DrawRectangle(pdfPen2, new RectangleF(pdfPath.Points[0], sizeF));
						num2 = 47;
						continue;
					}
					case 4:
					{
						ImageBrush imageBrush;
						this.ᜉ(imageBrush.Transform);
						num2 = 102;
						continue;
					}
					case 5:
					{
						RadialGradientBrush radialGradientBrush = A_0.PathStroke.Item as RadialGradientBrush;
						PdfBrush pdfBrush3 = this.ᜀ(radialGradientBrush);
						pdfPen = new PdfPen(pdfBrush3, (float)A_0.StrokeThickness);
						num2 = 9;
						continue;
					}
					case 6:
						goto IL_0706;
					case 7:
						if (A_0.PathFill.Item is ImageBrush)
						{
							num2 = 0;
							continue;
						}
						goto IL_17CA;
					case 8:
						(this.ᜁ as PdfNewPage).Annotations.Add(pdfUriAnnotation);
						num2 = 1;
						continue;
					case 9:
						goto IL_02F2;
					case 10:
						if (A_0.FixedPageNavigateUri != null)
						{
							num2 = 115;
							continue;
						}
						goto IL_16AE;
					case 11:
					{
						VisualBrush visualBrush = A_0.PathStroke.Item as VisualBrush;
						num2 = 24;
						continue;
					}
					case 12:
						goto IL_143A;
					case 13:
						goto IL_170B;
					case 14:
						if (pdfPath.PointCount > 0)
						{
							num2 = 48;
							continue;
						}
						goto IL_17CA;
					case 15:
						if (A_0.PathFill != null)
						{
							num2 = 83;
							continue;
						}
						goto IL_0BA9;
					case 16:
						if (A_0.PathData != null)
						{
							num2 = 81;
							continue;
						}
						goto IL_1415;
					case 17:
						num2 = 35;
						continue;
					case 18:
						goto IL_0BA9;
					case 19:
						if (this.ᜁ is PdfNewPage)
						{
							num2 = 8;
							continue;
						}
						(this.ᜁ as PdfPageWidget).AnnotationsWidget.Add(pdfUriAnnotation);
						num2 = 87;
						continue;
					case 20:
						if (A_0.StrokeDashArray != null)
						{
							num2 = 54;
							continue;
						}
						goto IL_148B;
					case 21:
						if (array != null)
						{
							num2 = 65;
							continue;
						}
						goto IL_1979;
					case 22:
						pdfPen.LineJoin = (PdfLineJoin)Enum.Parse(typeof(PdfLineJoin), Enum.GetName(typeof(Spire.Pdf.Exporting.XPS.Schema.LineJoin), A_0.StrokeLineJoin));
						num2 = 71;
						continue;
					case 23:
						this.ᜂ().DrawPath(pdfPen, pdfPath);
						num2 = 77;
						continue;
					case 24:
					{
						VisualBrush visualBrush;
						if (visualBrush.VisualBrushVisual.Item is Glyphs)
						{
							num2 = 3;
							continue;
						}
						this.ᜀ(visualBrush);
						num2 = 46;
						continue;
					}
					case 25:
						if (A_0.Fill.Contains(PdfNamedAction.b("\ude8cﮎ\uf090\ue792ﲔ\uf496쮘ﺚ\uee9c\uf09e풠톢욤슦", num)))
						{
							num2 = 44;
							continue;
						}
						num2 = 49;
						continue;
					case 26:
						num2 = 16;
						continue;
					case 27:
						if (A_0.RenderTransform != null)
						{
							num2 = 50;
							continue;
						}
						goto IL_02C0;
					case 28:
						goto IL_0D86;
					case 29:
						num2 = 25;
						continue;
					case 30:
						pdfBrush = null;
						num2 = 12;
						continue;
					case 31:
						num2 = 2;
						continue;
					case 32:
						goto IL_02C0;
					case 33:
						goto IL_1415;
					case 34:
						if (A_0.Fill != null)
						{
							num2 = 29;
							continue;
						}
						goto IL_143A;
					case 35:
					{
						if (A_0.Stroke.Contains(PdfNamedAction.b("\ude8cﮎ\uf090\ue792ﲔ\uf496쮘ﺚ\uee9c\uf09e풠톢욤슦", num)))
						{
							num2 = 106;
							continue;
						}
						Color color = this.ᜂ(A_0.Stroke);
						pdfPen = new PdfPen(new PdfRGBColor(color), this.ᜀ(A_0.StrokeThickness));
						num2 = 88;
						continue;
					}
					case 36:
						goto IL_02F2;
					case 37:
						num2 = 121;
						continue;
					case 38:
						if (image != null)
						{
							num2 = 70;
							continue;
						}
						return;
					case 39:
						goto IL_1907;
					case 40:
						if (pdfPen != null)
						{
							num2 = 79;
							continue;
						}
						goto IL_17A2;
					case 41:
						if (num3 < 1.0)
						{
							num2 = 119;
							continue;
						}
						goto IL_0D86;
					case 42:
						num4 = 1.0;
						goto IL_19CB;
					case 43:
					{
						Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush linearGradientBrush = A_0.PathStroke.Item as Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush;
						PdfBrush pdfBrush4 = this.ᜀ(linearGradientBrush);
						pdfPen = new PdfPen(pdfBrush4, (float)A_0.StrokeThickness);
						num2 = 76;
						continue;
					}
					case 44:
						A_0.PathFill = this.ᜆ(A_0.Fill) as Spire.Pdf.Exporting.XPS.Schema.Brush;
						num2 = 116;
						continue;
					case 45:
						goto IL_143A;
					case 46:
						goto IL_02F2;
					case 47:
						goto IL_02F2;
					case 48:
						this.ᜂ().DrawImage(PdfImage.FromImage(image), new RectangleF(new PointF(pdfPath.Points[0].X, pdfPath.Points[0].Y), sizeF));
						num2 = 91;
						continue;
					case 49:
					{
						if (A_0.Fill.Contains(PdfNamedAction.b("\ue48c\uec8e\uf290", num)))
						{
							num2 = 30;
							continue;
						}
						Color color2 = this.ᜂ(A_0.Fill);
						num2 = 67;
						continue;
					}
					case 50:
						text = A_0.RenderTransform;
						num2 = 61;
						continue;
					case 51:
						goto IL_17A2;
					case 52:
						goto IL_1592;
					case 53:
					{
						PdfBrush pdfBrush5 = new PdfSolidBrush(ColorTranslator.FromHtml((A_0.PathStroke.Item as SolidColorBrush).Color));
						pdfPen = new PdfPen(pdfBrush5, (float)A_0.StrokeThickness);
						num2 = 36;
						continue;
					}
					case 54:
					{
						spr\u2592 spr_u = new spr\u2592(A_0.StrokeDashArray);
						spr_u.ᜀ(out array2);
						array = new float[array2.Length];
						num5 = 0;
						num2 = 99;
						continue;
					}
					case 55:
					{
						ImageBrush imageBrush2 = A_0.PathFill.Item as ImageBrush;
						num2 = 101;
						continue;
					}
					case 56:
						if (A_0.PathStroke.Item is ImageBrush)
						{
							num2 = 84;
							continue;
						}
						num2 = 73;
						continue;
					case 57:
						goto IL_0BA9;
					case 58:
						goto IL_1530;
					case 59:
						if (A_0.PathFill.Item is VisualBrush)
						{
							num2 = 108;
							continue;
						}
						goto IL_0BA9;
					case 60:
						goto IL_0381;
					case 61:
						if (text.Contains(PdfNamedAction.b("\ude8cﮎ\uf090\ue792ﲔ\uf496쮘ﺚ\uee9c\uf09e풠톢욤슦", num)))
						{
							num2 = 98;
							continue;
						}
						goto IL_170B;
					case 62:
						goto IL_1979;
					case 63:
						if (pdfPath == null)
						{
							num2 = 26;
							continue;
						}
						goto IL_1415;
					case 64:
						if (A_0.PathFill.Item is ImageBrush)
						{
							num2 = 55;
							continue;
						}
						num2 = 89;
						continue;
					case 65:
						pdfPen.DashStyle = PdfDashStyle.Dash;
						pdfPen.DashPattern = array;
						num2 = 107;
						continue;
					case 66:
					{
						Color color2;
						num4 = (double)color2.A / 256.0;
						goto IL_19CB;
					}
					case 67:
						if (A_0.Fill.Contains(PdfNamedAction.b("ﺌ\uec8e느", num)))
						{
							num2 = 37;
							continue;
						}
						goto IL_0D86;
					case 68:
						num2 = 7;
						continue;
					case 69:
						pdfPen.LineCap = (PdfLineCap)Enum.Parse(typeof(PdfLineCap), Enum.GetName(typeof(Spire.Pdf.Exporting.XPS.Schema.LineCap), A_0.StrokeStartLineCap));
						num2 = 51;
						continue;
					case 70:
						image.Dispose();
						num2 = 82;
						continue;
					case 71:
						goto IL_19A1;
					case 72:
						if (this.ᜆ != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_16AE;
					case 73:
						if (A_0.PathStroke.Item is SolidColorBrush)
						{
							num2 = 53;
							continue;
						}
						num2 = 96;
						continue;
					case 74:
					{
						PdfPath pdfPath2 = this.ᜊ(A_0.Clip);
						this.ᜂ().SetClip(pdfPath2);
						num2 = 39;
						continue;
					}
					case 75:
						this.ᜂ().SetTransparency((float)A_0.Opacity);
						num2 = 120;
						continue;
					case 76:
						goto IL_02F2;
					case 77:
						goto IL_1530;
					case 78:
						if (A_0.Clip != null)
						{
							num2 = 74;
							continue;
						}
						goto IL_1907;
					case 79:
						num2 = 104;
						continue;
					case 80:
						if (A_0.PathStroke.Item is VisualBrush)
						{
							num2 = 11;
							continue;
						}
						goto IL_02F2;
					case 81:
						pdfPath = this.ᜀ(A_0.PathData.PathGeometry);
						num2 = 33;
						continue;
					case 82:
						return;
					case 83:
						num2 = 64;
						continue;
					case 84:
					{
						ImageBrush imageBrush = A_0.PathStroke.Item as ImageBrush;
						num2 = 93;
						continue;
					}
					case 85:
					{
						Color color2;
						pdfBrush = new PdfSolidBrush(color2);
						num2 = 45;
						continue;
					}
					case 86:
						if (A_0.PathFill != null)
						{
							num2 = 68;
							continue;
						}
						goto IL_17CA;
					case 87:
						goto IL_1530;
					case 88:
						pdfPen.LineJoin = ((A_0.StrokeLineJoin == Spire.Pdf.Exporting.XPS.Schema.LineJoin.Bevel) ? PdfLineJoin.Bevel : ((A_0.StrokeLineJoin == Spire.Pdf.Exporting.XPS.Schema.LineJoin.Miter) ? PdfLineJoin.Miter : PdfLineJoin.Round));
						num2 = 21;
						continue;
					case 89:
						if (A_0.PathFill.Item is SolidColorBrush)
						{
							num2 = 94;
							continue;
						}
						num2 = 112;
						continue;
					case 90:
						num2 = 42;
						continue;
					case 91:
						if (pdfPen != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_1530;
					case 92:
						if (pdfPen != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_19A1;
					case 93:
					{
						ImageBrush imageBrush;
						if (!string.IsNullOrEmpty(imageBrush.Transform))
						{
							num2 = 4;
							continue;
						}
						goto IL_0E17;
					}
					case 94:
						pdfBrush = new PdfSolidBrush(ColorTranslator.FromHtml((A_0.PathFill.Item as SolidColorBrush).Color));
						num2 = 18;
						continue;
					case 95:
						goto IL_148B;
					case 96:
						if (A_0.PathStroke.Item is RadialGradientBrush)
						{
							num2 = 5;
							continue;
						}
						num2 = 80;
						continue;
					case 97:
						if (A_0.Stroke != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_1979;
					case 98:
					{
						MatrixTransform matrixTransform = this.ᜆ(text) as MatrixTransform;
						text = matrixTransform.Matrix;
						num2 = 13;
						continue;
					}
					case 99:
						goto IL_1592;
					case 100:
						if (A_0.PathStroke != null)
						{
							num2 = 31;
							continue;
						}
						goto IL_02F2;
					case 101:
					{
						ImageBrush imageBrush2;
						if (!string.IsNullOrEmpty(imageBrush2.Transform))
						{
							num2 = 110;
							continue;
						}
						goto IL_0381;
					}
					case 102:
						goto IL_0E17;
					case 103:
					{
						RadialGradientBrush radialGradientBrush2 = A_0.PathFill.Item as RadialGradientBrush;
						pdfBrush = this.ᜀ(radialGradientBrush2);
						num2 = 118;
						continue;
					}
					case 104:
						if (A_0.StrokeStartLineCap != Spire.Pdf.Exporting.XPS.Schema.LineCap.Triangle)
						{
							num2 = 69;
							continue;
						}
						goto IL_17A2;
					case 105:
						if (num5 >= array2.Length)
						{
							num2 = 95;
							continue;
						}
						goto IL_11D7;
					case 106:
						A_0.PathStroke = this.ᜆ(A_0.Stroke) as Spire.Pdf.Exporting.XPS.Schema.Brush;
						num2 = 62;
						continue;
					case 107:
						goto IL_1979;
					case 108:
						this.ᜀ(A_0.PathFill.Item as VisualBrush);
						num2 = 114;
						continue;
					case 109:
						if (true)
						{
						}
						if (A_0.Opacity < 1.0)
						{
							num2 = 75;
							continue;
						}
						goto IL_177A;
					case 110:
					{
						ImageBrush imageBrush2;
						this.ᜉ(imageBrush2.Transform);
						num2 = 60;
						continue;
					}
					case 111:
						num2 = 14;
						continue;
					case 112:
						if (A_0.PathFill.Item is Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush)
						{
							num2 = 117;
							continue;
						}
						num2 = 113;
						continue;
					case 113:
						if (A_0.PathFill.Item is RadialGradientBrush)
						{
							num2 = 103;
							continue;
						}
						num2 = 59;
						continue;
					case 114:
						goto IL_0BA9;
					case 115:
						num2 = 72;
						continue;
					case 116:
						goto IL_143A;
					case 117:
					{
						Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush linearGradientBrush2 = A_0.PathFill.Item as Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush;
						pdfBrush = this.ᜀ(linearGradientBrush2);
						num2 = 57;
						continue;
					}
					case 118:
						goto IL_0BA9;
					case 119:
						this.ᜂ().SetTransparency((float)num3);
						num2 = 28;
						continue;
					case 120:
						goto IL_177A;
					case 121:
					{
						Color color2;
						if (color2.A >= 255)
						{
							num2 = 90;
							continue;
						}
						num2 = 66;
						continue;
					}
					case 122:
					{
						Color color2;
						if (color2.A != 0)
						{
							num2 = 85;
							continue;
						}
						goto IL_143A;
					}
					case 123:
						if (image != null)
						{
							num2 = 111;
							continue;
						}
						goto IL_17CA;
					}
					break;
					IL_02C0:
					pdfPath = this.ᜊ(A_0.Data);
					num2 = 63;
					continue;
					IL_02F2:
					num2 = 34;
					continue;
					try
					{
						IL_0E17:
						for (;;)
						{
							ImageBrush imageBrush;
							image = Image.FromStream(this.ᜃ.ᜃ(imageBrush.ImageSource));
							SizeF sizeF2 = new SizeF(this.ᜀ((double)image.Size.Width), this.ᜀ((double)image.Size.Height));
							num2 = 18;
							for (;;)
							{
								PdfImage pdfImage;
								PdfTilingBrush pdfTilingBrush2;
								switch (num2)
								{
								case 0:
									goto IL_0EDB;
								case 1:
									goto IL_1094;
								case 2:
									goto IL_1192;
								case 3:
									sizeF = new SizeF(pdfPath.Points[1].X - pdfPath.Points[0].X, pdfPath.Points[2].Y - pdfPath.Points[0].Y);
									num2 = 5;
									continue;
								case 4:
									num2 = 10;
									continue;
								case 5:
									goto IL_0FF4;
								case 6:
									goto IL_0EDB;
								case 7:
								{
									RectangleF rectangleF3 = RectangleF.Empty;
									RectangleF rectangleF4 = RectangleF.Empty;
									pdfImage = PdfImage.FromImage(image);
									num2 = 11;
									continue;
								}
								case 8:
									goto IL_11CC;
								case 9:
								{
									RectangleF rectangleF4 = this.ᜇ(imageBrush.Viewbox);
									num2 = 1;
									continue;
								}
								case 10:
								{
									RectangleF rectangleF3;
									if (rectangleF3.Height > 0.75f)
									{
										num2 = 15;
										continue;
									}
									goto IL_1042;
								}
								case 11:
									if (!string.IsNullOrEmpty(imageBrush.Viewport))
									{
										num2 = 16;
										continue;
									}
									goto IL_1192;
								case 12:
									if (!string.IsNullOrEmpty(imageBrush.Viewbox))
									{
										num2 = 9;
										continue;
									}
									goto IL_1094;
								case 13:
									if (imageBrush.TileMode == TileMode.None)
									{
										goto IL_11C0;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0FF4;
									default:
										if (false)
										{
										}
										num2 = 7;
										continue;
									}
									break;
								case 14:
									goto IL_11C0;
								case 15:
								{
									RectangleF rectangleF4;
									pdfTilingBrush2 = new PdfTilingBrush(rectangleF4, this.ᜁ as PdfNewPage);
									RectangleF rectangleF3;
									pdfTilingBrush2.Graphics.ScaleTransform(rectangleF3.Width / rectangleF4.Width, rectangleF3.Height / rectangleF4.Height);
									rectangleF3.X -= rectangleF4.X;
									rectangleF3.Y -= rectangleF4.Y;
									rectangleF3.Width = (float)pdfImage.Width;
									rectangleF3.Height = (float)pdfImage.Height;
									pdfTilingBrush2.Graphics.DrawImage(pdfImage, rectangleF4);
									PdfPen pdfPen3 = new PdfPen(pdfTilingBrush2, (float)A_0.StrokeThickness);
									this.ᜂ().DrawRectangle(pdfPen3, new RectangleF(pdfPath.Points[0], sizeF));
									num2 = 6;
									continue;
								}
								case 16:
								{
									RectangleF rectangleF3 = this.ᜇ(imageBrush.Viewport);
									num2 = 2;
									continue;
								}
								case 17:
								{
									RectangleF rectangleF3;
									if (rectangleF3.Width > 0.75f)
									{
										num2 = 4;
										continue;
									}
									goto IL_1042;
								}
								case 18:
									if (pdfPath != null)
									{
										num2 = 3;
										continue;
									}
									goto IL_0FF4;
								}
								break;
								IL_0EDB:
								image = null;
								num2 = 14;
								continue;
								IL_0FF4:
								pdfTilingBrush2 = new PdfTilingBrush(sizeF2);
								num2 = 13;
								continue;
								IL_1042:
								this.ᜂ().DrawImage(pdfImage, new RectangleF(pdfPath.Points[0], sizeF));
								num2 = 0;
								continue;
								IL_1094:
								num2 = 17;
								continue;
								IL_1192:
								num2 = 12;
								continue;
								IL_11C0:
								num2 = 8;
							}
						}
						IL_11CC:
						goto IL_02F2;
					}
					catch (Exception)
					{
						goto IL_02F2;
					}
					goto IL_11D7;
					IL_0706:
					sizeF = new SizeF((pdfPath.Points[2].X - pdfPath.Points[0].X) * this.ᜆ.ᜄ().Elements[0], (pdfPath.Points[2].Y - pdfPath.Points[0].Y) * this.ᜆ.ᜄ().Elements[3]);
					pdfUriAnnotation = new PdfUriAnnotation(new RectangleF(new PointF(pdfPath.Points[0].X * this.ᜆ.ᜄ().Elements[0], pdfPath.Points[0].Y * this.ᜆ.ᜄ().Elements[3]), sizeF));
					pdfUriAnnotation.Uri = A_0.FixedPageNavigateUri;
					pdfUriAnnotation.Color = new PdfRGBColor(Color.Transparent);
					num2 = 19;
					continue;
					try
					{
						IL_0381:
						for (;;)
						{
							ImageBrush imageBrush2;
							image = Image.FromStream(this.ᜃ.ᜃ(imageBrush2.ImageSource));
							SizeF sizeF3 = new SizeF(this.ᜀ((double)image.Size.Width), this.ᜀ((double)image.Size.Height));
							num2 = 10;
							for (;;)
							{
								PdfImage pdfImage2;
								PdfTilingBrush pdfTilingBrush3;
								switch (num2)
								{
								case 0:
									goto IL_0442;
								case 1:
									if (!string.IsNullOrEmpty(imageBrush2.Viewport))
									{
										num2 = 16;
										continue;
									}
									goto IL_066B;
								case 2:
									goto IL_04A3;
								case 3:
									goto IL_06FB;
								case 4:
								{
									RectangleF rectangleF5;
									if (rectangleF5.Width > 0.75f)
									{
										num2 = 11;
										continue;
									}
									goto IL_0474;
								}
								case 5:
								{
									RectangleF rectangleF5;
									if (rectangleF5.Height > 0.75f)
									{
										num2 = 18;
										continue;
									}
									goto IL_0474;
								}
								case 6:
									goto IL_06C4;
								case 7:
									goto IL_04A3;
								case 8:
									goto IL_06EF;
								case 9:
									if (!string.IsNullOrEmpty(imageBrush2.Viewbox))
									{
										num2 = 17;
										continue;
									}
									goto IL_06C4;
								case 10:
									if (pdfPath != null)
									{
										num2 = 13;
										continue;
									}
									goto IL_0442;
								case 11:
									num2 = 5;
									continue;
								case 12:
									goto IL_066B;
								case 13:
									sizeF = new SizeF(pdfPath.Points[1].X - pdfPath.Points[0].X, pdfPath.Points[2].Y - pdfPath.Points[0].Y);
									num2 = 0;
									continue;
								case 14:
								{
									RectangleF rectangleF5 = RectangleF.Empty;
									RectangleF rectangleF6 = RectangleF.Empty;
									pdfImage2 = PdfImage.FromImage(image);
									num2 = 1;
									continue;
								}
								case 15:
									if (imageBrush2.TileMode != TileMode.None)
									{
										num2 = 14;
										continue;
									}
									goto IL_06EF;
								case 16:
								{
									RectangleF rectangleF5 = this.ᜇ(imageBrush2.Viewport);
									num2 = 12;
									continue;
								}
								case 17:
								{
									RectangleF rectangleF6 = this.ᜇ(imageBrush2.Viewbox);
									num2 = 6;
									continue;
								}
								case 18:
								{
									RectangleF rectangleF5;
									pdfTilingBrush3 = new PdfTilingBrush(rectangleF5, this.ᜁ as PdfNewPage);
									RectangleF rectangleF6;
									pdfTilingBrush3.Graphics.ScaleTransform(rectangleF5.Width / rectangleF6.Width, rectangleF5.Height / rectangleF6.Height);
									rectangleF5.X -= rectangleF6.X;
									rectangleF5.Y -= rectangleF6.Y;
									rectangleF5.Width = (float)pdfImage2.Width;
									rectangleF5.Height = (float)pdfImage2.Height;
									pdfTilingBrush3.Graphics.DrawImage(pdfImage2, rectangleF5);
									this.ᜂ().DrawRectangle(pdfTilingBrush3, new RectangleF(pdfPath.Points[0], sizeF));
									num2 = 2;
									continue;
								}
								}
								break;
								IL_0442:
								pdfTilingBrush3 = new PdfTilingBrush(sizeF3);
								num2 = 15;
								continue;
								IL_0474:
								this.ᜂ().DrawImage(pdfImage2, new RectangleF(pdfPath.Points[0], sizeF));
								num2 = 7;
								continue;
								IL_04A3:
								image = null;
								num2 = 8;
								continue;
								IL_066B:
								num2 = 9;
								continue;
								IL_06C4:
								num2 = 4;
								continue;
								IL_06EF:
								num2 = 3;
							}
						}
						IL_06FB:
						goto IL_0BA9;
					}
					catch (Exception)
					{
						goto IL_0BA9;
					}
					goto IL_0706;
					IL_0BA9:
					double opacity = A_0.Opacity;
					num2 = 109;
					continue;
					IL_0D86:
					num2 = 122;
					continue;
					IL_11D7:
					array[num5] = this.ᜀ((double)spr\u248D.ᜁ(array2[num5]));
					num5++;
					num2 = 52;
					continue;
					IL_1415:
					num2 = 20;
					continue;
					IL_143A:
					num2 = 15;
					continue;
					IL_148B:
					num2 = 97;
					continue;
					IL_1530:
					this.ᜂ().Restore(pdfGraphicsState);
					num2 = 38;
					continue;
					IL_1592:
					num2 = 105;
					continue;
					IL_16AE:
					num2 = 86;
					continue;
					IL_170B:
					this.ᜉ(text);
					num2 = 32;
					continue;
					IL_177A:
					num2 = 78;
					continue;
					IL_17A2:
					num2 = 10;
					continue;
					IL_17CA:
					this.ᜂ().DrawPath(pdfPen, pdfBrush, pdfPath);
					num2 = 58;
					continue;
					IL_1907:
					Spire.Pdf.Exporting.XPS.Schema.LineJoin strokeLineJoin = A_0.StrokeLineJoin;
					num2 = 92;
					continue;
					IL_1979:
					num2 = 100;
					continue;
					IL_19A1:
					Spire.Pdf.Exporting.XPS.Schema.LineCap strokeStartLineCap = A_0.StrokeStartLineCap;
					num2 = 40;
					continue;
					IL_19CB:
					num3 = num4;
					num2 = 41;
				}
			}
			return;
		}
	}

	// Token: 0x06003BE4 RID: 15332 RVA: 0x0030B504 File Offset: 0x0030A504
	private void ᜀ(VisualBrush A_0)
	{
		int num = 18;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0184:
			if (A_0.Transform == null)
			{
				goto IL_0247;
			}
			num2 = 10;
			break;
		default:
			if (false)
			{
			}
			num2 = 20;
			break;
		}
		object obj;
		for (;;)
		{
			IL_002F:
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_0.VisualBrushVisual != null)
				{
					num2 = 11;
					continue;
				}
				num2 = 19;
				continue;
			case 1:
				num2 = 7;
				continue;
			case 2:
				if (obj is Spire.Pdf.Exporting.XPS.Schema.Path)
				{
					num2 = 18;
					continue;
				}
				return;
			case 3:
				goto IL_013B;
			case 4:
				goto IL_01ED;
			case 5:
				goto IL_0122;
			case 6:
				return;
			case 7:
				if (A_0.Visual.Contains(PdfNamedAction.b("쎏\ue691\uf593\ue295\uf197蓮캛ﮝ펟춡톣풥쮧쾩", num)))
				{
					num2 = 15;
					continue;
				}
				goto IL_0299;
			case 8:
				if (obj != null)
				{
					num2 = 16;
					continue;
				}
				return;
			case 9:
				if (obj is Canvas)
				{
					num2 = 5;
					continue;
				}
				num2 = 13;
				continue;
			case 10:
				this.ᜉ(A_0.Transform);
				num2 = 22;
				continue;
			case 11:
				obj = A_0.VisualBrushVisual.Item;
				num2 = 21;
				continue;
			case 12:
				goto IL_0184;
			case 13:
				if (obj is Glyphs)
				{
					num2 = 4;
					continue;
				}
				num2 = 2;
				continue;
			case 14:
				goto IL_0299;
			case 15:
				obj = this.ᜆ(A_0.Visual);
				num2 = 14;
				continue;
			case 16:
				num2 = 9;
				continue;
			case 17:
				if (A_0.Key == PdfNamedAction.b("햏ﾑ\ue493\ue295\ue197\ud899\uee9b\ueb9d펟쪡", num))
				{
					num2 = 6;
					continue;
				}
				goto IL_0179;
			case 18:
				this.ᜀ(obj as Spire.Pdf.Exporting.XPS.Schema.Path);
				num2 = 3;
				continue;
			case 19:
				if (!string.IsNullOrEmpty(A_0.Visual))
				{
					num2 = 1;
					continue;
				}
				goto IL_0299;
			case 21:
				goto IL_0299;
			case 22:
				goto IL_00EE;
			case 23:
				num2 = 17;
				continue;
			}
			if (A_0.Key != null)
			{
				num2 = 23;
				continue;
			}
			IL_0179:
			num2 = 12;
			continue;
			IL_0299:
			num2 = 8;
		}
		IL_00EE:
		goto IL_0247;
		IL_0122:
		this.ᜀ(obj as Canvas);
		return;
		IL_013B:
		return;
		IL_01ED:
		this.ᜁ(obj as Glyphs);
		return;
		IL_0247:
		obj = null;
		num2 = 0;
		goto IL_002F;
	}

	// Token: 0x06003BE5 RID: 15333 RVA: 0x0030B7C8 File Offset: 0x0030A7C8
	private PdfLinearGradientBrush ᜀ(Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush A_0)
	{
		switch (0)
		{
		default:
		{
			List<PdfRGBColor> list2;
			float[] array;
			PdfLinearGradientBrush pdfLinearGradientBrush;
			for (;;)
			{
				spr\u2592 spr_u = new spr\u2592(A_0.StartPoint);
				PointF pointF;
				spr_u.ᜀ(out pointF);
				PointF pointF2 = new PointF(this.ᜀ((double)pointF.X), this.ᜀ((double)pointF.Y));
				spr_u = new spr\u2592(A_0.EndPoint);
				spr_u.ᜀ(out pointF);
				PointF pointF3 = new PointF(this.ᜀ((double)pointF.X), this.ᜀ((double)pointF.Y));
				List<object> list;
				this.ᜀ(A_0.LinearGradientBrushGradientStops, out list, out list2);
				array = new float[list.Count];
				int num = 0;
				List<object>.Enumerator enumerator = list.GetEnumerator();
				int num2 = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0142;
					case 1:
						goto IL_0103;
					case 2:
						pdfLinearGradientBrush.Extend = PdfExtend.None;
						num2 = 0;
						continue;
					case 3:
						try
						{
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_01CA;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 4;
										continue;
									}
									object obj = enumerator.Current;
									array[num] = spr\u248D.ᜁ(obj.ToString());
									num++;
									num2 = 0;
									continue;
								}
								case 4:
									num2 = 1;
									continue;
								}
								IL_01A4:
								num2 = 2;
								continue;
								goto IL_01A4;
							}
							IL_01CA:
							goto IL_0235;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_01DA;
						IL_0235:
						pdfLinearGradientBrush = new PdfLinearGradientBrush(pointF2, pointF3, list2[0], list2[list2.Count - 1]);
						num2 = 7;
						continue;
					case 4:
						if (A_0.SpreadMethod == SpreadMethod.Repeat)
						{
							num2 = 5;
							continue;
						}
						goto IL_01DA;
					case 5:
						pdfLinearGradientBrush.Extend = PdfExtend.None;
						num2 = 1;
						continue;
					case 6:
						if (A_0.SpreadMethod == SpreadMethod.Reflect)
						{
							num2 = 2;
							continue;
						}
						goto IL_027B;
					case 7:
						if (A_0.SpreadMethod == SpreadMethod.Pad)
						{
							goto IL_026D;
						}
						num2 = 4;
						continue;
					case 8:
						goto IL_0233;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_026D;
						default:
							if (false)
							{
							}
							pdfLinearGradientBrush.Extend = PdfExtend.Both;
							num2 = 8;
							continue;
						}
						break;
					}
					break;
					IL_01DA:
					num2 = 6;
					continue;
					IL_026D:
					num2 = 9;
				}
			}
			IL_0103:
			IL_0142:
			IL_0233:
			IL_027B:
			pdfLinearGradientBrush.InterpolationColors = new PdfColorBlend(pdfLinearGradientBrush)
			{
				Positions = array,
				Colors = list2.ToArray()
			};
			return pdfLinearGradientBrush;
		}
		}
	}

	// Token: 0x06003BE6 RID: 15334 RVA: 0x0030BA8C File Offset: 0x0030AA8C
	private PdfRadialGradientBrush ᜀ(RadialGradientBrush A_0)
	{
		switch (0)
		{
		default:
		{
			List<PdfRGBColor> list2;
			float[] array;
			PdfRadialGradientBrush pdfRadialGradientBrush;
			for (;;)
			{
				float num = (float)A_0.RadiusX;
				float num2 = (float)A_0.RadiusY;
				spr\u2592 spr_u = new spr\u2592(A_0.GradientOrigin);
				PointF pointF;
				spr_u.ᜀ(out pointF);
				PointF pointF2 = new PointF(this.ᜀ((double)pointF.X), this.ᜀ((double)pointF.Y));
				spr_u = new spr\u2592(A_0.Center);
				spr_u.ᜀ(out pointF);
				PointF pointF3 = new PointF(this.ᜀ((double)pointF.X), this.ᜀ((double)pointF.Y));
				List<object> list;
				this.ᜀ(A_0.RadialGradientBrushGradientStops, out list, out list2);
				array = new float[list.Count];
				int num3 = 0;
				List<object>.Enumerator enumerator = list.GetEnumerator();
				int num4 = 7;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (A_0.SpreadMethod == SpreadMethod.Pad)
						{
							goto IL_0281;
						}
						num4 = 3;
						continue;
					case 1:
						pdfRadialGradientBrush.Extend = PdfExtend.None;
						num4 = 5;
						continue;
					case 2:
						goto IL_0243;
					case 3:
						if (true)
						{
						}
						if (A_0.SpreadMethod == SpreadMethod.Repeat)
						{
							num4 = 1;
							continue;
						}
						goto IL_01EA;
					case 4:
						goto IL_0152;
					case 5:
						goto IL_010B;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0281;
						default:
							if (false)
							{
							}
							pdfRadialGradientBrush.Extend = PdfExtend.Both;
							num4 = 2;
							continue;
						}
						break;
					case 7:
						try
						{
							num4 = 2;
							for (;;)
							{
								switch (num4)
								{
								case 0:
									goto IL_01DA;
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num4 = 4;
										continue;
									}
									object obj = enumerator.Current;
									array[num3] = spr\u248D.ᜁ(obj.ToString());
									num3++;
									num4 = 3;
									continue;
								}
								case 4:
									num4 = 0;
									continue;
								}
								IL_01B4:
								num4 = 1;
								continue;
								goto IL_01B4;
							}
							IL_01DA:
							goto IL_0245;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_01EA;
						IL_0245:
						pdfRadialGradientBrush = new PdfRadialGradientBrush(pointF3, num, pointF2, num2, list2[0], list2[list2.Count - 1]);
						num4 = 0;
						continue;
					case 8:
						pdfRadialGradientBrush.Extend = PdfExtend.None;
						num4 = 4;
						continue;
					case 9:
						if (A_0.SpreadMethod == SpreadMethod.Reflect)
						{
							num4 = 8;
							continue;
						}
						goto IL_028F;
					}
					break;
					IL_01EA:
					num4 = 9;
					continue;
					IL_0281:
					num4 = 6;
				}
			}
			IL_010B:
			IL_0152:
			IL_0243:
			IL_028F:
			pdfRadialGradientBrush.InterpolationColors = new PdfColorBlend(pdfRadialGradientBrush)
			{
				Positions = array,
				Colors = list2.ToArray()
			};
			return pdfRadialGradientBrush;
		}
		}
	}

	// Token: 0x06003BE7 RID: 15335 RVA: 0x0030BD64 File Offset: 0x0030AD64
	private PdfPath ᜀ(PathGeometry A_0)
	{
		switch (0)
		{
		default:
		{
			PdfPath pdfPath;
			for (;;)
			{
				pdfPath = null;
				int num = 39;
				for (;;)
				{
					List<PointF> list;
					string[] array;
					bool flag;
					PointF pointF2;
					int num3;
					int num4;
					PointF pointF3;
					PointF pointF4;
					ArcSegment arcSegment;
					List<PointF> list2;
					int num5;
					string[] array3;
					PointF pointF5;
					switch (num)
					{
					case 0:
					{
						object obj;
						PolyBezierSegment polyBezierSegment = obj as PolyBezierSegment;
						list = new List<PointF>();
						array = polyBezierSegment.Points.Split(new char[] { ' ' });
						num = 17;
						continue;
					}
					case 1:
						goto IL_0236;
					case 2:
					{
						GraphicsPath graphicsPath;
						graphicsPath.AddBeziers(list.ToArray());
						num = 41;
						continue;
					}
					case 3:
						flag = true;
						num = 4;
						continue;
					case 4:
						goto IL_0663;
					case 5:
						goto IL_0380;
					case 6:
					{
						int num2;
						string[] array2;
						if (num2 >= array2.Length)
						{
							num = 28;
							continue;
						}
						string text = array2[num2];
						PointF pointF = this.ᜈ(text);
						GraphicsPath graphicsPath;
						graphicsPath.AddLine(pointF2, pointF);
						pointF2 = pointF;
						num2++;
						num = 34;
						continue;
					}
					case 7:
						if (A_0.Figures != null)
						{
							num = 37;
							continue;
						}
						num = 46;
						continue;
					case 8:
						goto IL_0459;
					case 9:
						goto IL_0814;
					case 10:
					{
						PathFigure[] pathFigure = A_0.PathFigure;
						GraphicsPath graphicsPath = new GraphicsPath();
						num3 = 0;
						num = 33;
						continue;
					}
					case 11:
						goto IL_0459;
					case 12:
						goto IL_0757;
					case 13:
						num = 18;
						continue;
					case 14:
					{
						object[] items;
						if (num4 >= items.Length)
						{
							num = 49;
							continue;
						}
						object obj = items[num4];
						num = 64;
						continue;
					}
					case 15:
					{
						GraphicsPath graphicsPath;
						graphicsPath.AddLine(pointF3, pointF4);
						num = 52;
						continue;
					}
					case 16:
						goto IL_0663;
					case 17:
						if (pointF2 != PointF.Empty)
						{
							num = 62;
							continue;
						}
						list.Add(pointF3);
						num = 38;
						continue;
					case 18:
					{
						GraphicsPath graphicsPath;
						if (graphicsPath.PointCount > 0)
						{
							num = 65;
							continue;
						}
						num = 35;
						continue;
					}
					case 19:
					{
						PathFigure pathFigure2;
						if (pathFigure2.IsClosed)
						{
							num = 48;
							continue;
						}
						goto IL_0380;
					}
					case 20:
						goto IL_01A3;
					case 21:
					{
						object obj;
						if (obj is ArcSegment)
						{
							num = 31;
							continue;
						}
						num = 42;
						continue;
					}
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02C6;
						default:
							if (false)
							{
							}
							num = 32;
							continue;
						}
						break;
					case 23:
					{
						PathFigure[] pathFigure;
						if (num3 >= pathFigure.Length)
						{
							num = 13;
							continue;
						}
						PathFigure pathFigure2 = pathFigure[num3];
						pointF3 = this.ᜈ(pathFigure2.StartPoint);
						pointF2 = pointF3;
						object[] items = pathFigure2.Items;
						num4 = 0;
						num = 53;
						continue;
					}
					case 24:
						return pdfPath;
					case 25:
						num = 27;
						continue;
					case 26:
						goto IL_0459;
					case 27:
						if (arcSegment.IsStroked)
						{
							num = 15;
							continue;
						}
						goto IL_0221;
					case 28:
						num = 26;
						continue;
					case 29:
						if (list2.Count > 0)
						{
							num = 22;
							continue;
						}
						goto IL_0459;
					case 30:
					{
						if (num5 >= array3.Length)
						{
							num = 45;
							continue;
						}
						string text2 = array3[num5];
						list.Add(this.ᜈ(text2));
						num5++;
						num = 51;
						continue;
					}
					case 31:
					{
						object obj;
						arcSegment = obj as ArcSegment;
						pointF4 = this.ᜈ(arcSegment.Point);
						pointF5 = this.ᜈ(arcSegment.Size);
						flag = false;
						num = 67;
						continue;
					}
					case 32:
						if (arcSegment.IsStroked)
						{
							num = 55;
							continue;
						}
						goto IL_02A1;
					case 33:
						goto IL_01A3;
					case 34:
						goto IL_0757;
					case 35:
						if (pdfPath == null)
						{
							num = 61;
							continue;
						}
						return pdfPath;
					case 36:
						if (arcSegment.SweepDirection == SweepDirection.Counterclockwise)
						{
							num = 3;
							continue;
						}
						goto IL_0663;
					case 37:
						pdfPath = this.ᜊ(A_0.Figures);
						num = 50;
						continue;
					case 38:
						goto IL_07FC;
					case 39:
						if (A_0 == null)
						{
							num = 24;
							continue;
						}
						num = 7;
						continue;
					case 40:
						goto IL_02C6;
					case 41:
						goto IL_054D;
					case 42:
					{
						object obj;
						if (!(obj is PolyQuadraticBezierSegment))
						{
							num = 63;
							continue;
						}
						goto IL_0459;
					}
					case 43:
						return pdfPath;
					case 44:
						return pdfPath;
					case 45:
						num = 59;
						continue;
					case 46:
						if (A_0.PathFigure != null)
						{
							num = 10;
							continue;
						}
						return pdfPath;
					case 47:
					{
						GraphicsPath graphicsPath;
						pdfPath.FillMode = ((graphicsPath.FillMode == FillMode.Alternate) ? PdfFillMode.Alternate : PdfFillMode.Winding);
						pdfPath.CloseAllFigures();
						num = 43;
						continue;
					}
					case 48:
					{
						GraphicsPath graphicsPath;
						graphicsPath.CloseFigure();
						graphicsPath.StartFigure();
						pointF2 = PointF.Empty;
						num = 5;
						continue;
					}
					case 49:
						num = 19;
						continue;
					case 50:
						return pdfPath;
					case 51:
						goto IL_0236;
					case 52:
						goto IL_0221;
					case 53:
						goto IL_0814;
					case 54:
						goto IL_07FC;
					case 55:
					{
						GraphicsPath graphicsPath;
						graphicsPath.AddBeziers(list2.ToArray());
						num = 66;
						continue;
					}
					case 56:
					{
						object obj;
						PolyLineSegment polyLineSegment = obj as PolyLineSegment;
						string[] array4 = polyLineSegment.Points.Split(new char[] { ' ' });
						string[] array2 = array4;
						int num2 = 0;
						num = 12;
						continue;
					}
					case 57:
					{
						object obj;
						if (obj is PolyBezierSegment)
						{
							num = 0;
							continue;
						}
						goto IL_0459;
					}
					case 58:
						flag = false;
						num = 16;
						continue;
					case 59:
					{
						PolyBezierSegment polyBezierSegment;
						if (polyBezierSegment.IsStroked)
						{
							num = 2;
							continue;
						}
						goto IL_054D;
					}
					case 60:
						if (list2.Count == 0)
						{
							num = 25;
							continue;
						}
						num = 29;
						continue;
					case 61:
						pdfPath = new PdfPath();
						num = 44;
						continue;
					case 62:
						list.Add(pointF2);
						if (true)
						{
						}
						num = 54;
						continue;
					case 63:
						num = 57;
						continue;
					case 64:
					{
						object obj;
						if (obj is PolyLineSegment)
						{
							num = 56;
							continue;
						}
						num = 21;
						continue;
					}
					case 65:
					{
						GraphicsPath graphicsPath;
						pdfPath = new PdfPath(graphicsPath.PathPoints, graphicsPath.PathTypes);
						num = 47;
						continue;
					}
					case 66:
						goto IL_02A1;
					case 67:
						if (arcSegment.SweepDirection == SweepDirection.Clockwise)
						{
							num = 58;
							continue;
						}
						num = 36;
						continue;
					}
					break;
					IL_01A3:
					num = 23;
					continue;
					IL_0221:
					pointF3 = pointF4;
					num = 8;
					continue;
					IL_0236:
					num = 30;
					continue;
					IL_02A1:
					pointF2 = list2[list2.Count - 1];
					list2.Clear();
					num = 40;
					continue;
					IL_0380:
					num3++;
					num = 20;
					continue;
					IL_0459:
					num4++;
					num = 9;
					continue;
					IL_02C6:
					goto IL_0459;
					IL_054D:
					pointF2 = list[list.Count - 1];
					list.Clear();
					num = 11;
					continue;
					IL_0663:
					list2 = this.ᜀ(pointF2, pointF4, pointF5.X, pointF5.Y, (double)((float)arcSegment.RotationAngle), arcSegment.IsLargeArc, flag);
					num = 60;
					continue;
					IL_0757:
					num = 6;
					continue;
					IL_07FC:
					array3 = array;
					num5 = 0;
					num = 1;
					continue;
					IL_0814:
					num = 14;
				}
			}
			return pdfPath;
		}
		}
	}

	// Token: 0x06003BE8 RID: 15336 RVA: 0x0030C5DC File Offset: 0x0030B5DC
	private PointF ᜈ(string A_0)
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
		string[] array = A_0.Split(new char[] { ',' });
		PointF pointF = new PointF(spr\u248D.ᜁ(array[0]), spr\u248D.ᜁ(array[1]));
		return this.ᜀ(pointF);
	}

	// Token: 0x06003BE9 RID: 15337 RVA: 0x0030C64C File Offset: 0x0030B64C
	private RectangleF ᜇ(string A_0)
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
		string[] array = A_0.Split(new char[] { ',' });
		PointF pointF = new PointF(spr\u248D.ᜁ(array[0]), spr\u248D.ᜁ(array[1]));
		PointF pointF2 = new PointF(spr\u248D.ᜁ(array[2]), spr\u248D.ᜁ(array[3]));
		pointF = this.ᜀ(pointF);
		pointF2 = this.ᜀ(pointF2);
		SizeF sizeF = new SizeF(pointF2.X, pointF2.Y);
		return new RectangleF(pointF, sizeF);
	}

	// Token: 0x06003BEA RID: 15338 RVA: 0x0030C6F8 File Offset: 0x0030B6F8
	private void ᜀ(GradientStop[] A_0, out List<object> A_1, out List<PdfRGBColor> A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_1 = new List<object>();
				A_2 = new List<PdfRGBColor>();
				float num = -1f;
				PdfRGBColor pdfRGBColor = PdfRGBColor.Empty;
				int num2 = 0;
				int num3 = 39;
				for (;;)
				{
					object obj;
					object obj2;
					object obj3;
					object obj4;
					switch (num3)
					{
					case 0:
						goto IL_0328;
					case 1:
					{
						int num4;
						if (num4 > -1)
						{
							num3 = 38;
							continue;
						}
						goto IL_0311;
					}
					case 2:
					{
						int count = A_1.Count;
						A_1.Add(1f);
						pdfRGBColor = A_2[count - 1];
						A_2.Add(pdfRGBColor);
						num3 = 43;
						continue;
					}
					case 3:
					{
						int num4;
						int num5;
						if (num4 == num5)
						{
							num3 = 63;
							continue;
						}
						goto IL_08C2;
					}
					case 4:
					{
						A_1.Add(1f);
						PdfRGBColor pdfRGBColor2;
						A_2.Add(pdfRGBColor2);
						num3 = 18;
						continue;
					}
					case 5:
						if (obj != null)
						{
							num3 = 24;
							continue;
						}
						goto IL_0328;
					case 6:
					{
						if (obj == null)
						{
							num3 = 4;
							continue;
						}
						int num6 = A_1.IndexOf(obj);
						A_1.RemoveAt(num6);
						A_2.RemoveAt(num6);
						obj = A_1.Find(new Predicate<object>(spr\u248D.ᜀ));
						num3 = 56;
						continue;
					}
					case 7:
						num3 = 12;
						continue;
					case 8:
						goto IL_0204;
					case 9:
						if (obj2 != null)
						{
							num3 = 31;
							continue;
						}
						goto IL_0328;
					case 10:
					{
						A_1.Insert(0, 0f);
						PdfRGBColor pdfRGBColor3;
						A_2.Insert(0, pdfRGBColor3);
						num3 = 51;
						continue;
					}
					case 11:
						if (!A_1.Contains(1f))
						{
							num3 = 20;
							continue;
						}
						return;
					case 12:
					{
						int num4;
						int num5;
						if (num4 == num5)
						{
							num3 = 60;
							continue;
						}
						goto IL_0483;
					}
					case 13:
					{
						if (obj3 == null)
						{
							num3 = 10;
							continue;
						}
						int num7 = A_1.IndexOf(obj3);
						A_1.RemoveAt(num7);
						A_2.RemoveAt(num7);
						obj3 = A_1.Find(new Predicate<object>(spr\u248D.ᜃ));
						num3 = 27;
						continue;
					}
					case 14:
						goto IL_0311;
					case 15:
					{
						PdfRGBColor pdfRGBColor2 = A_2[0];
						num3 = 17;
						continue;
					}
					case 16:
					{
						if (obj == null)
						{
							num3 = 37;
							continue;
						}
						int num8 = A_1.IndexOf(obj);
						A_1.RemoveAt(num8);
						A_2.RemoveAt(num8);
						obj = A_1.Find(new Predicate<object>(spr\u248D.ᜀ));
						num3 = 28;
						continue;
					}
					case 17:
						goto IL_0922;
					case 18:
						return;
					case 19:
					{
						int num5 = A_1.LastIndexOf(num);
						A_1.RemoveAt(num5);
						A_2.RemoveAt(num5);
						A_1.Insert(num5, num);
						A_2.Insert(num5, pdfRGBColor);
						num3 = 23;
						continue;
					}
					case 20:
						obj2 = A_1.FindLast(new Predicate<object>(spr\u248D.ᜁ));
						obj = A_1.Find(new Predicate<object>(spr\u248D.ᜀ));
						num3 = 45;
						continue;
					case 21:
					{
						if (num2 >= A_0.Length)
						{
							num3 = 55;
							continue;
						}
						GradientStop gradientStop = A_0[num2];
						num = (float)gradientStop.Offset;
						pdfRGBColor = new PdfRGBColor(this.ᜂ(gradientStop.Color));
						int num4 = A_1.IndexOf(num);
						int num5 = A_1.LastIndexOf(num);
						num3 = 42;
						continue;
					}
					case 22:
					{
						A_1.Insert(0, 0f);
						PdfRGBColor pdfRGBColor4;
						A_2.Insert(0, pdfRGBColor4);
						num3 = 48;
						continue;
					}
					case 23:
						goto IL_0311;
					case 24:
						num3 = 9;
						continue;
					case 25:
						if (obj4 == null)
						{
							num3 = 49;
							continue;
						}
						goto IL_096A;
					case 26:
						if (obj != null)
						{
							num3 = 59;
							continue;
						}
						return;
					case 27:
						goto IL_0946;
					case 28:
						goto IL_0204;
					case 29:
						goto IL_0946;
					case 30:
						goto IL_0772;
					case 31:
					{
						PdfRGBColor pdfRGBColor5 = A_2[A_1.IndexOf(obj2)];
						PdfRGBColor pdfRGBColor6 = A_2[A_1.IndexOf(obj)];
						PdfRGBColor pdfRGBColor7 = A_2[A_1.IndexOf(obj)];
						pdfRGBColor7 = PdfBlendBase.ᜀ(0.5, pdfRGBColor5, pdfRGBColor6, PdfColorSpace.RGB);
						num3 = 8;
						continue;
					}
					case 32:
						num3 = 25;
						continue;
					case 33:
						goto IL_06E6;
					case 34:
						goto IL_0772;
					case 35:
					{
						PdfRGBColor pdfRGBColor8 = A_2[A_1.IndexOf(obj3)];
						PdfRGBColor pdfRGBColor9 = A_2[A_1.IndexOf(obj4)];
						PdfRGBColor pdfRGBColor3 = A_2[A_1.IndexOf(obj3)];
						pdfRGBColor3 = PdfBlendBase.ᜀ(0.5, pdfRGBColor8, pdfRGBColor9, PdfColorSpace.RGB);
						num3 = 29;
						continue;
					}
					case 36:
						goto IL_0620;
					case 37:
					{
						A_1.Add(1f);
						PdfRGBColor pdfRGBColor7;
						A_2.Add(pdfRGBColor7);
						num3 = 0;
						continue;
					}
					case 38:
						num3 = 61;
						continue;
					case 39:
						goto IL_0620;
					case 40:
						if (!A_1.Contains(0f))
						{
							num3 = 47;
							continue;
						}
						goto IL_096A;
					case 41:
						num3 = 3;
						continue;
					case 42:
					{
						int num4;
						if (num4 == -1)
						{
							num3 = 41;
							continue;
						}
						goto IL_08C2;
					}
					case 43:
						if (true)
						{
						}
						goto IL_09E7;
					case 44:
					{
						IL_08CE:
						int num4;
						if (num4 > -1)
						{
							num3 = 7;
							continue;
						}
						goto IL_0483;
					}
					case 45:
						if ((float)A_1[A_1.Count - 1] < 1f)
						{
							num3 = 2;
							continue;
						}
						goto IL_09E7;
					case 46:
						if (obj3 != null)
						{
							num3 = 32;
							continue;
						}
						goto IL_096A;
					case 47:
						obj3 = A_1.FindLast(new Predicate<object>(spr\u248D.ᜃ));
						obj4 = A_1.Find(new Predicate<object>(spr\u248D.ᜂ));
						num3 = 57;
						continue;
					case 48:
						goto IL_096A;
					case 49:
					{
						PdfRGBColor pdfRGBColor4 = A_2[A_2.Count - 1];
						num3 = 30;
						continue;
					}
					case 50:
						A_1.Insert(0, 0f);
						pdfRGBColor = A_2[0];
						A_2.Insert(0, pdfRGBColor);
						num3 = 33;
						continue;
					case 51:
						goto IL_0834;
					case 52:
						if (obj4 != null)
						{
							num3 = 35;
							continue;
						}
						goto IL_0834;
					case 53:
						goto IL_0311;
					case 54:
						if (obj3 != null)
						{
							num3 = 58;
							continue;
						}
						goto IL_0834;
					case 55:
						num3 = 40;
						continue;
					case 56:
						goto IL_0922;
					case 57:
						if ((float)A_1[0] > 0f)
						{
							num3 = 50;
							continue;
						}
						goto IL_06E6;
					case 58:
						num3 = 52;
						continue;
					case 59:
						num3 = 64;
						continue;
					case 60:
					{
						A_1.Add(num);
						A_1.Sort();
						int num5 = A_1.LastIndexOf(num);
						A_2.Insert(num5, pdfRGBColor);
						num3 = 53;
						continue;
					}
					case 61:
					{
						int num4;
						int num5;
						if (num4 != num5)
						{
							num3 = 19;
							continue;
						}
						goto IL_0311;
					}
					case 62:
					{
						if (obj3 == null)
						{
							num3 = 22;
							continue;
						}
						int num9 = A_1.IndexOf(obj3);
						A_1.RemoveAt(num9);
						A_2.RemoveAt(num9);
						obj3 = A_1.Find(new Predicate<object>(spr\u248D.ᜃ));
						num3 = 34;
						continue;
					}
					case 63:
					{
						A_1.Add(num);
						A_1.Sort();
						int num4 = A_1.IndexOf(num);
						A_2.Insert(num4, pdfRGBColor);
						num3 = 14;
						continue;
					}
					case 64:
						if (obj2 == null)
						{
							num3 = 15;
							continue;
						}
						return;
					}
					break;
					IL_0204:
					num3 = 16;
					continue;
					IL_0311:
					num2++;
					num3 = 36;
					continue;
					IL_0328:
					obj2 = A_1.FindLast(new Predicate<object>(spr\u248D.ᜁ));
					obj = A_1.Find(new Predicate<object>(spr\u248D.ᜀ));
					num3 = 26;
					continue;
					IL_0483:
					num3 = 1;
					continue;
					IL_096A:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_08CE;
					default:
						if (false)
						{
						}
						num3 = 11;
						continue;
					}
					IL_0620:
					num3 = 21;
					continue;
					IL_06E6:
					obj3 = A_1.FindLast(new Predicate<object>(spr\u248D.ᜃ));
					obj4 = A_1.Find(new Predicate<object>(spr\u248D.ᜂ));
					num3 = 54;
					continue;
					IL_0772:
					num3 = 62;
					continue;
					IL_0834:
					obj3 = A_1.FindLast(new Predicate<object>(spr\u248D.ᜃ));
					obj4 = A_1.Find(new Predicate<object>(spr\u248D.ᜂ));
					num3 = 46;
					continue;
					IL_08C2:
					num3 = 44;
					continue;
					IL_0922:
					num3 = 6;
					continue;
					IL_0946:
					num3 = 13;
					continue;
					IL_09E7:
					obj2 = A_1.FindLast(new Predicate<object>(spr\u248D.ᜁ));
					obj = A_1.Find(new Predicate<object>(spr\u248D.ᜀ));
					num3 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06003BEB RID: 15339 RVA: 0x0030D138 File Offset: 0x0030C138
	private static bool ᜃ(object A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0037;
		}
		if (false)
		{
		}
		float num = (float)A_0;
		if (num >= 0f)
		{
			return false;
		}
		IL_0037:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x06003BEC RID: 15340 RVA: 0x0030D188 File Offset: 0x0030C188
	private static bool ᜂ(object A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return true;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		float num = (float)A_0;
		if (num <= 0f)
		{
			return false;
		}
		return true;
	}

	// Token: 0x06003BED RID: 15341 RVA: 0x0030D1D8 File Offset: 0x0030C1D8
	private static bool ᜁ(object A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return true;
		}
		if (false)
		{
		}
		float num = (float)A_0;
		if (num >= 1f)
		{
			if (true)
			{
			}
			return false;
		}
		return true;
	}

	// Token: 0x06003BEE RID: 15342 RVA: 0x0030D228 File Offset: 0x0030C228
	private static bool ᜀ(object A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return true;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		float num = (float)A_0;
		if (num <= 1f)
		{
			return false;
		}
		return true;
	}

	// Token: 0x06003BEF RID: 15343 RVA: 0x0030D278 File Offset: 0x0030C278
	private object ᜆ(string A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00F9:
				num2 = 4;
				break;
			case 1:
				goto IL_0037;
			default:
				goto IL_0037;
			}
			object obj;
			object[] array;
			int num3;
			for (;;)
			{
				IL_003F:
				switch (num2)
				{
				case 0:
					num2 = 7;
					continue;
				case 1:
				{
					Canvas canvas = this.ᜇ;
					num2 = 15;
					continue;
				}
				case 2:
					if (obj == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_010A;
				case 3:
					if (array == null)
					{
						num2 = 0;
						continue;
					}
					return obj;
				case 4:
					array = this.ᜀ(this.ᜇ.CanvasResources);
					obj = this.ᜀ(array, A_0);
					if (true)
					{
					}
					num2 = 16;
					continue;
				case 5:
					num2 = 11;
					continue;
				case 6:
					if (this.ᜇ != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_010A;
				case 7:
					if (this.ᜃ.ᜈ()[num3].FixedPageResources != null)
					{
						num2 = 10;
						continue;
					}
					return obj;
				case 8:
					goto IL_01F6;
				case 9:
				{
					Canvas canvas;
					if (canvas.ᜑ == null)
					{
						num2 = 12;
						continue;
					}
					canvas = canvas.ᜑ as Canvas;
					array = this.ᜀ(canvas.CanvasResources);
					obj = this.ᜀ(array, A_0);
					num2 = 2;
					continue;
				}
				case 10:
					array = this.ᜀ(this.ᜃ.ᜈ()[num3].FixedPageResources);
					obj = this.ᜀ(array, A_0);
					num2 = 14;
					continue;
				case 11:
					if (obj == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_010A;
				case 12:
					goto IL_010A;
				case 13:
					if (this.ᜇ != null)
					{
						goto IL_00F9;
					}
					goto IL_016C;
				case 14:
					return obj;
				case 15:
					goto IL_01F6;
				case 16:
					goto IL_016C;
				}
				goto IL_008A;
				IL_010A:
				num2 = 3;
				continue;
				IL_016C:
				num2 = 6;
				continue;
				IL_01F6:
				num2 = 9;
			}
			return obj;
			IL_0037:
			if (false)
			{
			}
			IL_008A:
			A_0 = A_0.Trim(new char[] { '{', '}' }).Replace(PdfNamedAction.b("풆ﶈ\uea8a歷\ue68e\uf290솒\uf094\ue496\uf698\uee9a\uef9cﲞ쒠莢", num), string.Empty);
			obj = null;
			num3 = this.ᜁ.Section.Parent.IndexOf(this.ᜁ.Section);
			array = null;
			num2 = 13;
			goto IL_003F;
		}
		}
	}

	// Token: 0x06003BF0 RID: 15344 RVA: 0x0030D50C File Offset: 0x0030C50C
	private object[] ᜀ(Resources A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			for (;;)
			{
				ResourceDictionary resourceDictionary;
				switch (num)
				{
				case 0:
					num = 6;
					continue;
				case 1:
					goto IL_015E;
				case 2:
					goto IL_006D;
				case 3:
					if (resourceDictionary != null)
					{
						num = 4;
						continue;
					}
					goto IL_006D;
				case 4:
					num = 14;
					continue;
				case 5:
					num = 12;
					continue;
				case 6:
					if (A_0.ResourceDictionary == null)
					{
						num = 11;
						continue;
					}
					goto IL_01CD;
				case 8:
					if (A_0 != null)
					{
						num = 0;
						continue;
					}
					goto IL_00FA;
				case 9:
					num = 1;
					continue;
				case 10:
					resourceDictionary = A_0.ResourceDictionary;
					num = 3;
					continue;
				case 11:
					goto IL_0150;
				case 12:
					if (true)
					{
					}
					if (resourceDictionary.Source == null)
					{
						goto IL_006D;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015E;
					default:
						if (false)
						{
						}
						num = 9;
						continue;
					}
					break;
				case 13:
				{
					Stream stream = this.ᜃ.ᜂ(resourceDictionary.Source);
					TextReader textReader = new StreamReader(stream);
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(ResourceDictionary));
					resourceDictionary = (ResourceDictionary)xmlSerializer.Deserialize(textReader);
					A_0.ResourceDictionary = resourceDictionary;
					num = 2;
					continue;
				}
				case 14:
					if (resourceDictionary.Items == null)
					{
						num = 5;
						continue;
					}
					goto IL_006D;
				}
				if (A_0 != null)
				{
					num = 10;
					continue;
				}
				IL_006D:
				num = 8;
				continue;
				IL_015E:
				if (!(resourceDictionary.Source != string.Empty))
				{
					goto IL_006D;
				}
				num = 13;
			}
			IL_00FA:
			return null;
			IL_0150:
			goto IL_00FA;
			IL_01CD:
			return A_0.ResourceDictionary.Items;
		}
		}
	}

	// Token: 0x06003BF1 RID: 15345 RVA: 0x0030D6F4 File Offset: 0x0030C6F4
	private object ᜀ(object[] A_0, string A_1)
	{
		object obj;
		Spire.Pdf.Exporting.XPS.Schema.Brush brush;
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				obj = null;
				brush = new Spire.Pdf.Exporting.XPS.Schema.Brush();
				new PathGeometry();
				int num = 12;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (obj is VisualBrush)
						{
							num = 5;
							continue;
						}
						goto IL_02E8;
					case 1:
						num = 18;
						continue;
					case 2:
						if ((obj as VisualBrush).Key == A_1)
						{
							num = 30;
							continue;
						}
						goto IL_015B;
					case 3:
						num = 13;
						continue;
					case 4:
						if (obj is RadialGradientBrush)
						{
							num = 19;
							continue;
						}
						goto IL_03BF;
					case 5:
						num = 7;
						continue;
					case 6:
						if (obj is ImageBrush)
						{
							num = 28;
							continue;
						}
						goto IL_027B;
					case 7:
						if ((obj as VisualBrush).Key == A_1)
						{
							num = 10;
							continue;
						}
						goto IL_02E8;
					case 8:
						if ((obj as MatrixTransform).Key == A_1)
						{
							num = 31;
							continue;
						}
						goto IL_0107;
					case 9:
						if ((obj as ImageBrush).Key == A_1)
						{
							num = 33;
							continue;
						}
						goto IL_027B;
					case 10:
						goto IL_01CC;
					case 11:
						num2 = 0;
						num = 34;
						continue;
					case 12:
						if (A_0 != null)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						return obj;
					case 13:
						if ((obj as Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush).Key == A_1)
						{
							num = 17;
							continue;
						}
						goto IL_0349;
					case 14:
						if (obj is MatrixTransform)
						{
							num = 16;
							continue;
						}
						goto IL_0107;
					case 15:
						if (num2 >= A_0.Length)
						{
							num = 25;
							continue;
						}
						obj = A_0[num2];
						num = 6;
						continue;
					case 16:
						num = 8;
						continue;
					case 17:
						goto IL_0252;
					case 18:
						if (A_0.Length > 0)
						{
							num = 11;
							continue;
						}
						return obj;
					case 19:
						num = 24;
						continue;
					case 20:
						num = 2;
						continue;
					case 21:
						if (obj is Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush)
						{
							num = 3;
							continue;
						}
						goto IL_0349;
					case 22:
						num = 35;
						continue;
					case 23:
						if (obj is VisualBrush)
						{
							num = 20;
							continue;
						}
						goto IL_015B;
					case 24:
						if ((obj as RadialGradientBrush).Key == A_1)
						{
							num = 29;
							continue;
						}
						goto IL_03BF;
					case 25:
						goto IL_0221;
					case 26:
						goto IL_0202;
					case 27:
						goto IL_0398;
					case 28:
						num = 9;
						continue;
					case 29:
						goto IL_019B;
					case 30:
						goto IL_01FD;
					case 31:
						goto IL_033E;
					case 32:
						if (obj is PathGeometry)
						{
							num = 22;
							continue;
						}
						goto IL_00D2;
					case 33:
						goto IL_02E3;
					case 34:
						goto IL_0202;
					case 35:
						if ((obj as PathGeometry).Key == A_1)
						{
							num = 27;
							continue;
						}
						goto IL_00D2;
					}
					break;
					IL_00D2:
					num = 14;
					continue;
					IL_0107:
					num = 23;
					continue;
					IL_015B:
					num2++;
					num = 26;
					continue;
					IL_0202:
					num = 15;
					continue;
					IL_027B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					IL_02E8:
					num = 21;
					continue;
					IL_0349:
					num = 4;
					continue;
					IL_03BF:
					num = 32;
				}
			}
		}
		IL_019B:
		brush.Item = obj;
		return brush;
		IL_01CC:
		brush.Item = obj;
		return brush;
		IL_01FD:
		return obj as VisualBrush;
		IL_0221:
		return obj;
		IL_0252:
		brush.Item = obj;
		return brush;
		IL_02E3:
		brush.Item = obj;
		return brush;
		IL_033E:
		return obj as MatrixTransform;
		IL_0398:
		return obj as PathGeometry;
	}

	// Token: 0x06003BF2 RID: 15346 RVA: 0x0030DAF0 File Offset: 0x0030CAF0
	public void ᜀ(Canvas A_0)
	{
		switch (0)
		{
		default:
		{
			PdfGraphicsState pdfGraphicsState;
			object obj;
			for (;;)
			{
				pdfGraphicsState = this.ᜂ().Save();
				this.ᜁ(A_0);
				int num = 7;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_013F;
					case 1:
						goto IL_00DC;
					case 2:
						A_0.ᜑ = this.ᜇ;
						num = 6;
						continue;
					case 3:
						this.ᜁ((Glyphs)obj);
						num = 1;
						continue;
					case 4:
						if (obj is Canvas)
						{
							num = 15;
							continue;
						}
						num = 17;
						continue;
					case 5:
					{
						object[] items;
						if (num2 >= items.Length)
						{
							num = 10;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C3;
						default:
							if (false)
							{
							}
							obj = items[num2];
							num = 4;
							continue;
						}
						break;
					}
					case 6:
						goto IL_00EE;
					case 7:
						if (this.ᜇ != null)
						{
							num = 2;
							continue;
						}
						goto IL_00EE;
					case 8:
						if (obj is Glyphs)
						{
							num = 3;
							continue;
						}
						goto IL_01A9;
					case 9:
						this.ᜀ((Spire.Pdf.Exporting.XPS.Schema.Path)obj);
						num = 12;
						continue;
					case 10:
						goto IL_0160;
					case 11:
						goto IL_013F;
					case 12:
						goto IL_00C3;
					case 13:
					{
						object[] items = A_0.Items;
						num2 = 0;
						num = 0;
						continue;
					}
					case 14:
						goto IL_00DC;
					case 15:
						this.ᜀ((Canvas)obj);
						num = 14;
						continue;
					case 16:
						if (A_0.Items != null)
						{
							num = 13;
							continue;
						}
						goto IL_022F;
					case 17:
						if (true)
						{
						}
						if (obj is Spire.Pdf.Exporting.XPS.Schema.Path)
						{
							num = 9;
							continue;
						}
						num = 8;
						continue;
					}
					break;
					IL_00DC:
					num2++;
					num = 11;
					continue;
					IL_00C3:
					goto IL_00DC;
					IL_00EE:
					this.ᜇ = A_0;
					num = 16;
					continue;
					IL_013F:
					num = 5;
				}
			}
			IL_0160:
			goto IL_022F;
			IL_01A9:
			throw new NotImplementedException(obj.GetType().ToString());
			IL_022F:
			this.ᜇ = (Canvas)this.ᜇ.ᜑ;
			this.ᜂ().Restore(pdfGraphicsState);
			return;
		}
		}
	}

	// Token: 0x06003BF3 RID: 15347 RVA: 0x0030DD50 File Offset: 0x0030CD50
	public void ᜁ(Canvas A_0)
	{
		int num = 15;
		for (;;)
		{
			IL_0009:
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00EC;
				case 1:
					return;
				case 2:
					this.ᜉ(A_0.CanvasRenderTransform.MatrixTransform.Matrix);
					num2 = 4;
					continue;
				case 3:
					if (A_0.CanvasRenderTransform != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_006E;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						goto IL_006E;
					}
					break;
				case 5:
				{
					PdfPath pdfPath = this.ᜊ(A_0.Clip);
					this.ᜂ().SetClip(pdfPath);
					num2 = 1;
					continue;
				}
				case 7:
					this.ᜉ(A_0.RenderTransform);
					num2 = 0;
					continue;
				case 8:
					if (A_0.RenderTransform != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_00EC;
				case 9:
					if (A_0.Clip != null)
					{
						num2 = 5;
						continue;
					}
					return;
				case 10:
					goto IL_0050;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 3;
				continue;
				IL_006E:
				num2 = 8;
				continue;
				IL_00EC:
				num2 = 9;
			}
		}
		IL_0050:
		throw new ArgumentNullException(PdfNamedAction.b("캌\uee8eﾐ\ue592\uf494\ue496", num));
	}

	// Token: 0x06003BF4 RID: 15348 RVA: 0x0030DEB4 File Offset: 0x0030CEB4
	public void ᜀ(string A_0, PdfCanvas A_1)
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
		Matrix matrix = this.ᜅ(A_0);
		spr᱄ spr᱄ = this.ᜀ(matrix);
		this.ᜂ().ᜁ(spr᱄);
	}

	// Token: 0x06003BF5 RID: 15349 RVA: 0x0030DF0C File Offset: 0x0030CF0C
	public void ᜉ(string A_0)
	{
		int num = 14;
		Matrix matrix;
		for (;;)
		{
			matrix = null;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0065;
					default:
						goto IL_00A8;
					}
					break;
				case 1:
					goto IL_0065;
				case 2:
					goto IL_0063;
				case 3:
					if (true)
					{
					}
					if (A_0.Contains(PdfNamedAction.b("\udf8b揄\uf18f\ue691ﶓ\uf595쪗ﾙ\uef9b\uf19d햟킡잣쎥", num)))
					{
						num2 = 1;
						continue;
					}
					matrix = this.ᜅ(A_0);
					num2 = 2;
					continue;
				}
				break;
				IL_0065:
				matrix = this.ᜅ((this.ᜆ(A_0) as MatrixTransform).Matrix);
				num2 = 0;
			}
		}
		IL_0063:
		goto IL_00B0;
		IL_00A8:
		if (false)
		{
		}
		IL_00B0:
		spr᱄ spr᱄ = this.ᜀ(matrix);
		this.ᜂ().Matrix.ᜀ(spr᱄);
		this.ᜂ().ᜁ(spr᱄);
		this.ᜆ = spr᱄;
	}

	// Token: 0x06003BF6 RID: 15350 RVA: 0x0030DFF8 File Offset: 0x0030CFF8
	private spr᱄ ᜀ(Matrix A_0)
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
		spr᱄ spr᱄ = new spr᱄();
		spr᱄ spr᱄2 = new spr᱄();
		spr᱄2.ᜀ(A_0);
		spr᱄.ᜂ(1f, -1f);
		spr᱄.ᜀ(spr᱄2);
		spr᱄.ᜂ(1f, -1f);
		return spr᱄;
	}

	// Token: 0x06003BF7 RID: 15351 RVA: 0x0030E070 File Offset: 0x0030D070
	private Matrix ᜅ(string A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			float[] array;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0069;
				case 2:
				{
					if (true)
					{
					}
					int num3;
					if (num3 >= array.Length)
					{
						num2 = 4;
						continue;
					}
					string[] array2;
					array[num3] = spr\u248D.ᜁ(array2[num3]);
					num3++;
					num2 = 5;
					continue;
				}
				case 3:
					goto IL_00C7;
				case 4:
					goto IL_00ED;
				case 5:
					goto IL_00C7;
				}
				if (A_0 != null)
				{
					array = new float[6];
					string[] array2 = A_0.Split(this.ᜄ);
					int num3 = 0;
					num2 = 3;
					continue;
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
					num2 = 0;
					continue;
				}
				IL_00C7:
				num2 = 2;
			}
			IL_0069:
			throw new ArgumentNullException(PdfNamedAction.b("᭾\ue080\uf782\ue484", num));
			IL_00ED:
			return new Matrix(array[0], array[1], array[2], array[3], this.ᜀ((double)array[4]), this.ᜀ((double)array[5]));
		}
		}
	}

	// Token: 0x06003BF8 RID: 15352 RVA: 0x0030E194 File Offset: 0x0030D194
	private PdfFontBase ᜀ(Glyphs A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			PdfTrueTypeFont pdfTrueTypeFont;
			float num2;
			Stream stream;
			for (;;)
			{
				Font font = null;
				pdfTrueTypeFont = null;
				num2 = this.ᜀ(A_0.FontRenderingEmSize);
				FontStyle fontStyle = this.ᜀ(A_0.StyleSimulations);
				int num3 = 13;
				for (;;)
				{
					spr\u1F9D spr_u1F9D;
					int num5;
					List<FontFamily> list;
					switch (num3)
					{
					case 0:
					{
						bool flag;
						if (!flag)
						{
							num3 = 7;
							continue;
						}
						bool flag2 = spr_u1F9D.\u1712().ᜀ();
						bool flag3 = spr_u1F9D.\u1712().ᜁ();
						stream.Position = 0L;
						int num4 = (int)stream.Length;
						IntPtr intPtr = Marshal.AllocCoTaskMem(num4);
						byte[] array = new byte[num4];
						stream.Read(array, 0, num4);
						num3 = 1;
						continue;
					}
					case 1:
					{
						try
						{
							try
							{
								int num4;
								IntPtr intPtr;
								byte[] array;
								Marshal.Copy(array, 0, intPtr, num4);
								this.ᜁ().AddMemoryFont(intPtr, num4);
							}
							catch
							{
							}
							goto IL_045A;
						}
						finally
						{
							IntPtr intPtr;
							Marshal.FreeCoTaskMem(intPtr);
						}
						goto IL_034B;
						IL_045A:
						FontStyle fontStyle2 = FontStyle.Regular;
						num3 = 3;
						continue;
					}
					case 2:
						goto IL_0219;
					case 3:
					{
						bool flag2;
						if (flag2)
						{
							num3 = 14;
							continue;
						}
						goto IL_011D;
					}
					case 4:
					{
						Font font2 = new Font(A_0.DeviceFontName, num2, this.ᜀ(A_0.StyleSimulations));
						pdfTrueTypeFont = new PdfTrueTypeFont(font2, true);
						num3 = 22;
						continue;
					}
					case 5:
						num3 = 33;
						continue;
					case 6:
						if (A_0.FontUri != null)
						{
							num3 = 5;
							continue;
						}
						num3 = 20;
						continue;
					case 7:
						goto IL_03D7;
					case 8:
						goto IL_0481;
					case 9:
						num3 = 27;
						continue;
					case 10:
						goto IL_026B;
					case 11:
						goto IL_011D;
					case 12:
					{
						bool flag3;
						if (flag3)
						{
							num3 = 32;
							continue;
						}
						goto IL_0481;
					}
					case 13:
						if (A_0.UnicodeString != null)
						{
							num3 = 21;
							continue;
						}
						goto IL_058B;
					case 14:
					{
						FontStyle fontStyle2;
						fontStyle2 |= FontStyle.Bold;
						num3 = 11;
						continue;
					}
					case 15:
						pdfTrueTypeFont = this.ᜃ.ᜄ()[A_0.FontUri];
						pdfTrueTypeFont = new PdfTrueTypeFont(pdfTrueTypeFont, num2);
						num3 = 29;
						continue;
					case 16:
						goto IL_026B;
					case 17:
						goto IL_02B1;
					case 18:
						goto IL_058B;
					case 19:
						try
						{
							num3 = 1;
							for (;;)
							{
								switch (num3)
								{
								case 0:
								{
									bool flag = true;
									num3 = 5;
									continue;
								}
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_0200;
									}
									break;
								case 3:
								{
									FontFamily fontFamily;
									if (fontFamily.Name == spr_u1F9D.\u1712().ᜇ)
									{
										num3 = 0;
										continue;
									}
									break;
								}
								case 4:
								{
									List<FontFamily>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num3 = 6;
										continue;
									}
									FontFamily fontFamily = enumerator.Current;
									num3 = 3;
									continue;
								}
								case 5:
									goto IL_01DE;
								case 6:
									goto IL_01DE;
								}
								IL_01BE:
								num3 = 4;
								continue;
								goto IL_01BE;
								IL_01DE:
								num3 = 2;
							}
							IL_0200:
							if (false)
							{
							}
							goto IL_03B8;
						}
						finally
						{
							List<FontFamily>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0219;
						IL_03B8:
						num3 = 0;
						continue;
					case 20:
						if (A_0.DeviceFontName != null)
						{
							num3 = 4;
							continue;
						}
						return pdfTrueTypeFont;
					case 21:
						goto IL_034B;
					case 22:
						goto IL_0319;
					case 23:
						if (A_0.StyleSimulations == StyleSimulations.None)
						{
							num3 = 9;
							continue;
						}
						goto IL_02CD;
					case 24:
						goto IL_028E;
					case 25:
						if (font != null)
						{
							num3 = 31;
							continue;
						}
						return pdfTrueTypeFont;
					case 26:
					{
						FontStyle fontStyle2;
						font = new Font(this.ᜁ().Families[num5], 1f, fontStyle2);
						num3 = 10;
						continue;
					}
					case 27:
						if (font.Style != FontStyle.Regular)
						{
							num3 = 2;
							continue;
						}
						goto IL_02CD;
					case 28:
						goto IL_028E;
					case 29:
						goto IL_026B;
					case 30:
					{
						if (num5 >= 0)
						{
							num3 = 26;
							continue;
						}
						FontStyle fontStyle2;
						font = new Font(PdfNamedAction.b("킃\uef85\ue587\uef89ﾋ꺍\ude8f\uf791\ue393뚕쪗\uf599\uf19bﾝ즟첡", num), 1f, fontStyle2);
						num3 = 16;
						continue;
					}
					case 31:
						fontStyle |= font.Style;
						num3 = 23;
						continue;
					case 32:
					{
						if (true)
						{
						}
						FontStyle fontStyle2;
						fontStyle2 |= FontStyle.Italic;
						num3 = 8;
						continue;
					}
					case 33:
					{
						if (this.ᜃ.ᜄ().ContainsKey(A_0.FontUri))
						{
							num3 = 15;
							continue;
						}
						stream = (MemoryStream)this.ᜃ.ᜄ(A_0.FontUri);
						stream.Position = 0L;
						BinaryReader binaryReader = new BinaryReader(stream);
						spr_u1F9D = new spr\u1F9D(binaryReader);
						bool flag = false;
						List<FontFamily>.Enumerator enumerator = list.GetEnumerator();
						num3 = 19;
						continue;
					}
					}
					break;
					IL_011D:
					num3 = 12;
					continue;
					IL_0219:
					pdfTrueTypeFont = new PdfTrueTypeFont(new Font(font, font.Style), num2, true);
					num3 = 24;
					continue;
					IL_026B:
					num3 = 25;
					continue;
					IL_028E:
					this.ᜃ.ᜄ().Add(A_0.FontUri, pdfTrueTypeFont);
					num3 = 17;
					continue;
					IL_02CD:
					pdfTrueTypeFont = new PdfTrueTypeFont(new Font(font, fontStyle), num2, true);
					num3 = 28;
					continue;
					IL_034B:
					sprᡧ.ᜄ(A_0.UnicodeString);
					num3 = 18;
					continue;
					IL_0481:
					num5 = this.ᜃ(spr_u1F9D.\u1712().ᜇ);
					num3 = 30;
					continue;
					IL_058B:
					list = new List<FontFamily>(FontFamily.Families);
					num3 = 6;
				}
			}
			IL_02B1:
			IL_0319:
			return pdfTrueTypeFont;
			IL_03D7:
			stream.Position = 0L;
			pdfTrueTypeFont = new PdfTrueTypeFont(stream, num2);
			this.ᜃ.ᜄ().Add(A_0.FontUri, pdfTrueTypeFont);
			return pdfTrueTypeFont;
		}
		}
	}

	// Token: 0x06003BF9 RID: 15353 RVA: 0x0030E7CC File Offset: 0x0030D7CC
	private byte[] ᜀ(byte[] A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			byte[] array = A_0;
			sprᜠ sprᜠ = (sprᜠ)spr\u20B9.ᜀ().ᜃ().ᜀ(spr\u25A2.ᜁ(), new spr\u1AD9(array));
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				spr\u19AE spr_u19AE = spr\u19AE.ᜀ(sprᜠ, memoryStream);
				spr_u19AE.ᜀ();
				memoryStream.Close();
				A_0 = memoryStream.ToArray();
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_00B5;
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
							((IDisposable)memoryStream).Dispose();
							num = 1;
							continue;
						}
						break;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 2;
				}
				IL_00B5:;
			}
			return A_0;
		}
		}
	}

	// Token: 0x06003BFA RID: 15354 RVA: 0x0030E8AC File Offset: 0x0030D8AC
	private PdfBrush ᜄ(string A_0)
	{
		int num = 14;
		int num2 = 9;
		PdfBrush pdfBrush;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				Spire.Pdf.Exporting.XPS.Schema.Brush brush;
				if (brush.Item is Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush)
				{
					num2 = 6;
					continue;
				}
				num2 = 8;
				continue;
			}
			case 1:
				goto IL_00EF;
			case 2:
			{
				Spire.Pdf.Exporting.XPS.Schema.Brush brush;
				pdfBrush = new PdfSolidBrush(this.ᜂ((brush.Item as SolidColorBrush).Color));
				num2 = 4;
				continue;
			}
			case 3:
			{
				pdfBrush = PdfBrushes.Transparent;
				Spire.Pdf.Exporting.XPS.Schema.Brush brush = this.ᜆ(A_0) as Spire.Pdf.Exporting.XPS.Schema.Brush;
				num2 = 11;
				continue;
			}
			case 4:
				goto IL_0148;
			case 5:
				goto IL_0110;
			case 6:
			{
				Spire.Pdf.Exporting.XPS.Schema.Brush brush;
				pdfBrush = this.ᜀ(brush.Item as Spire.Pdf.Exporting.XPS.Schema.LinearGradientBrush);
				num2 = 5;
				continue;
			}
			case 7:
			{
				Spire.Pdf.Exporting.XPS.Schema.Brush brush;
				pdfBrush = this.ᜀ(brush.Item as RadialGradientBrush);
				num2 = 1;
				continue;
			}
			case 8:
			{
				Spire.Pdf.Exporting.XPS.Schema.Brush brush;
				if (brush.Item is RadialGradientBrush)
				{
					num2 = 7;
					continue;
				}
				return pdfBrush;
			}
			case 10:
				goto IL_00AC;
			case 11:
			{
				Spire.Pdf.Exporting.XPS.Schema.Brush brush;
				if (!(brush.Item is SolidColorBrush))
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AC;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			}
			case 12:
				goto IL_0058;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 10;
			continue;
			IL_00AC:
			if (!A_0.Contains(PdfNamedAction.b("\udf8b揄\uf18f\ue691ﶓ\uf595쪗ﾙ\uef9b\uf19d햟킡잣쎥", num)))
			{
				goto IL_01AE;
			}
			num2 = 3;
		}
		IL_0058:
		return null;
		IL_00EF:
		return pdfBrush;
		IL_0110:
		if (true)
		{
		}
		return pdfBrush;
		IL_0148:
		return pdfBrush;
		IL_01AE:
		return new PdfSolidBrush(new PdfRGBColor(ColorTranslator.FromHtml(A_0)));
	}

	// Token: 0x06003BFB RID: 15355 RVA: 0x0030EA78 File Offset: 0x0030DA78
	private FontStyle ᜀ(StyleSimulations A_0)
	{
		FontStyle fontStyle;
		for (;;)
		{
			IL_0020:
			fontStyle = FontStyle.Regular;
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0068;
				case 1:
					goto IL_005C;
				case 2:
					num = 3;
					continue;
				case 3:
					goto IL_007C;
				case 4:
					goto IL_008B;
				case 5:
					switch (A_0)
					{
					case StyleSimulations.ItalicSimulation:
						fontStyle = FontStyle.Italic;
						num = 4;
						continue;
					case StyleSimulations.BoldSimulation:
						fontStyle = FontStyle.Bold;
						num = 1;
						continue;
					case StyleSimulations.BoldItalicSimulation:
						fontStyle = FontStyle.Bold | FontStyle.Italic;
						num = 0;
						continue;
					default:
						if (true)
						{
						}
						num = 2;
						continue;
					}
					break;
				}
				goto IL_0020;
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
			IL_0068:
			IL_005C:
			IL_007C:
			IL_008B:
			goto IL_008D;
		}
		IL_00A3:
		if (false)
		{
		}
		return fontStyle;
	}

	// Token: 0x06003BFC RID: 15356 RVA: 0x0030EB30 File Offset: 0x0030DB30
	private FontStyle ᜀ(PdfFontStyle A_0)
	{
		FontStyle fontStyle;
		for (;;)
		{
			fontStyle = FontStyle.Regular;
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					fontStyle |= FontStyle.Underline;
					num = 11;
					continue;
				case 1:
					if ((A_0 & PdfFontStyle.Strikeout) == PdfFontStyle.Strikeout)
					{
						num = 3;
						continue;
					}
					goto IL_00E5;
				case 2:
					goto IL_009D;
				case 3:
					goto IL_009B;
				case 4:
					if ((A_0 & PdfFontStyle.Underline) == PdfFontStyle.Underline)
					{
						num = 0;
						continue;
					}
					return fontStyle;
				case 5:
					goto IL_007F;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009B;
					default:
						if (false)
						{
						}
						goto IL_00E5;
					}
					break;
				case 7:
					fontStyle |= FontStyle.Bold;
					num = 2;
					continue;
				case 8:
					fontStyle |= FontStyle.Italic;
					num = 5;
					continue;
				case 9:
					if ((A_0 & PdfFontStyle.Italic) == PdfFontStyle.Italic)
					{
						num = 8;
						continue;
					}
					goto IL_007F;
				case 10:
					if ((A_0 & PdfFontStyle.Bold) == PdfFontStyle.Bold)
					{
						num = 7;
						continue;
					}
					goto IL_009D;
				case 11:
					return fontStyle;
				}
				break;
				IL_007F:
				num = 1;
				continue;
				IL_009B:
				fontStyle |= FontStyle.Strikeout;
				num = 6;
				continue;
				IL_009D:
				if (true)
				{
				}
				num = 9;
				continue;
				IL_00E5:
				num = 4;
			}
		}
		return fontStyle;
	}

	// Token: 0x06003BFD RID: 15357 RVA: 0x0030EC60 File Offset: 0x0030DC60
	private float ᜀ(double A_0)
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
		return this.ᜂ.ConvertFromPixels((float)A_0, PdfGraphicsUnit.Point);
	}

	// Token: 0x06003BFE RID: 15358 RVA: 0x0030ECAC File Offset: 0x0030DCAC
	private PointF ᜀ(PointF A_0)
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
		return new PointF(this.ᜀ((double)A_0.X), this.ᜀ((double)A_0.Y));
	}

	// Token: 0x06003BFF RID: 15359 RVA: 0x0030ED08 File Offset: 0x0030DD08
	private int ᜃ(string A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0070;
				case 1:
					goto IL_0093;
				case 2:
					return num;
				case 3:
					goto IL_0070;
				case 4:
					if (this.ᜁ().Families[num].Name == A_0)
					{
						num2 = 2;
						continue;
					}
					num++;
					num2 = 0;
					continue;
				case 5:
					if (num >= this.ᜁ().Families.Length)
					{
						num2 = 1;
						continue;
					}
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				break;
				IL_0070:
				num2 = 5;
			}
		}
		return num;
		IL_0093:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return num;
		default:
			if (false)
			{
			}
			return -1;
		}
	}

	// Token: 0x06003C00 RID: 15360 RVA: 0x0030EDD4 File Offset: 0x0030DDD4
	private Color ᜂ(string A_0)
	{
		int num = 17;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			Color color;
			for (;;)
			{
				string text = A_0.Replace(PdfNamedAction.b("ﲎ\uf290낒", num), string.Empty);
				string[] array = text.Split(new char[] { ',' });
				color = Color.Empty;
				int num2 = 17;
				for (;;)
				{
					int num3;
					int num4;
					double[] array2;
					int num6;
					int num7;
					switch (num2)
					{
					case 0:
						num3 = (int)255.0;
						goto IL_0240;
					case 1:
						num4 = (int)255.0;
						goto IL_01E1;
					case 2:
						num3 = (int)(array2[1] * 256.0);
						goto IL_0240;
					case 3:
						num2 = 10;
						continue;
					case 4:
						return color;
					case 5:
						if (array2[1] != 1.0)
						{
							num2 = 18;
							continue;
						}
						num2 = 0;
						continue;
					case 6:
					{
						int num5;
						array2[0] = ((array.Length == 4) ? spr\u248D.ᜀ(array[num5++]) : 1.0);
						array2[1] = spr\u248D.ᜀ(array[num5++]);
						array2[2] = spr\u248D.ᜀ(array[num5++]);
						array2[3] = spr\u248D.ᜀ(array[num5++]);
						num2 = 7;
						continue;
					}
					case 7:
						goto IL_0175;
					case 8:
						num2 = 21;
						continue;
					case 9:
						num2 = 19;
						continue;
					case 10:
						num6 = (int)(array2[3] * 256.0);
						goto IL_0308;
					case 11:
						if (array2[3] != 1.0)
						{
							num2 = 3;
							continue;
						}
						num2 = 12;
						continue;
					case 12:
						num6 = (int)255.0;
						goto IL_0308;
					case 13:
						num7 = (int)255.0;
						goto IL_029F;
					case 14:
						if (array2[2] != 1.0)
						{
							num2 = 8;
							continue;
						}
						num2 = 13;
						continue;
					case 15:
						num2 = 16;
						continue;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0175;
						default:
							if (false)
							{
							}
							num4 = (int)(array2[0] * 256.0);
							goto IL_01E1;
						}
						break;
					case 17:
						if (array != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0327;
					case 18:
						num2 = 2;
						continue;
					case 19:
						if (array.Length > 1)
						{
							num2 = 22;
							continue;
						}
						goto IL_0327;
					case 20:
						return color;
					case 21:
						num7 = (int)(array2[2] * 256.0);
						goto IL_029F;
					case 22:
					{
						int num5 = 0;
						array2 = new double[4];
						num2 = 6;
						continue;
					}
					}
					break;
					IL_0175:
					if (array2[0] != 1.0)
					{
						num2 = 15;
						continue;
					}
					num2 = 1;
					continue;
					IL_01E1:
					int num8 = num4;
					num2 = 5;
					continue;
					IL_0240:
					int num9 = num3;
					num2 = 14;
					continue;
					IL_029F:
					int num10 = num7;
					num2 = 11;
					continue;
					IL_0308:
					int num11 = num6;
					color = Color.FromArgb(num8, num9, num10, num11);
					num2 = 20;
					continue;
					IL_0327:
					color = ColorTranslator.FromHtml(A_0);
					num2 = 4;
				}
			}
			return color;
		}
		}
	}

	// Token: 0x06003C01 RID: 15361 RVA: 0x0030F120 File Offset: 0x0030E120
	internal static float ᜁ(string A_0)
	{
		float num;
		for (;;)
		{
			num = 0f;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return num;
				case 1:
					num = float.Parse(A_0, CultureInfo.InvariantCulture);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					if (false)
					{
					}
					num2 = 0;
					continue;
				case 2:
					if (true)
					{
					}
					if (float.TryParse(A_0, NumberStyles.Any, CultureInfo.InvariantCulture, out num))
					{
						num2 = 1;
						continue;
					}
					return num;
				}
				break;
			}
		}
		return num;
	}

	// Token: 0x06003C02 RID: 15362 RVA: 0x0030F1B4 File Offset: 0x0030E1B4
	internal static double ᜀ(string A_0)
	{
		double num;
		for (;;)
		{
			num = 0.0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = double.Parse(A_0, CultureInfo.InvariantCulture);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					if (double.TryParse(A_0, NumberStyles.Any, CultureInfo.InvariantCulture, out num))
					{
						num2 = 0;
						continue;
					}
					return num;
				case 2:
					goto IL_007E;
				}
				break;
			}
		}
		IL_007E:
		if (true)
		{
		}
		return num;
	}

	// Token: 0x06003C03 RID: 15363 RVA: 0x0030F24C File Offset: 0x0030E24C
	public void ᜃ()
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
	}

	// Token: 0x04002B78 RID: 11128
	private PdfCanvas ᜀ;

	// Token: 0x04002B79 RID: 11129
	private PdfPageBase ᜁ;

	// Token: 0x04002B7A RID: 11130
	private PdfUnitConvertor ᜂ;

	// Token: 0x04002B7B RID: 11131
	private spr\u1DED ᜃ;

	// Token: 0x04002B7C RID: 11132
	private char[] ᜄ;

	// Token: 0x04002B7D RID: 11133
	private bool ᜅ;

	// Token: 0x04002B7E RID: 11134
	private spr᱄ ᜆ;

	// Token: 0x04002B7F RID: 11135
	private Canvas ᜇ;
}
