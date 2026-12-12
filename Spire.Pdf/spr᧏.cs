using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;

// Token: 0x0200090C RID: 2316
internal class spr\u19CF
{
	// Token: 0x0600476F RID: 18287 RVA: 0x0038C240 File Offset: 0x0038B240
	private static PdfBrush ᜄ()
	{
		PdfBrush pdfBrush;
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
			lock (spr\u19CF.ᜄ)
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_008F;
					case 2:
						spr\u19CF.ᜀ = PdfBrushes.White;
						num = 3;
						continue;
					case 3:
						goto IL_0081;
					}
					if (spr\u19CF.ᜀ == null)
					{
						num = 2;
						continue;
					}
					IL_0081:
					pdfBrush = spr\u19CF.ᜀ;
					num = 0;
				}
				IL_008F:;
			}
			break;
		}
		return pdfBrush;
	}

	// Token: 0x06004770 RID: 18288 RVA: 0x0038C2F8 File Offset: 0x0038B2F8
	private static PdfBrush ᜃ()
	{
		PdfBrush pdfBrush;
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
			lock (spr\u19CF.ᜄ)
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0081;
					case 1:
						spr\u19CF.ᜁ = PdfBrushes.Black;
						num = 0;
						continue;
					case 2:
						goto IL_008F;
					}
					if (spr\u19CF.ᜁ == null)
					{
						num = 1;
						continue;
					}
					IL_0081:
					pdfBrush = spr\u19CF.ᜁ;
					num = 2;
				}
				IL_008F:;
			}
			break;
		}
		return pdfBrush;
	}

	// Token: 0x06004771 RID: 18289 RVA: 0x0038C3B0 File Offset: 0x0038B3B0
	private static PdfBrush ᜂ()
	{
		PdfBrush pdfBrush;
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
			Dictionary<string, PdfPen> dictionary;
			Monitor.Enter(dictionary = spr\u19CF.ᜄ);
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0079;
					case 1:
						goto IL_0087;
					case 3:
						spr\u19CF.ᜃ = PdfBrushes.Gray;
						num = 0;
						continue;
					}
					if (spr\u19CF.ᜃ == null)
					{
						num = 3;
						continue;
					}
					IL_0079:
					pdfBrush = spr\u19CF.ᜃ;
					num = 1;
				}
				IL_0087:;
			}
			finally
			{
				if (true)
				{
				}
				Monitor.Exit(dictionary);
			}
			break;
		}
		}
		return pdfBrush;
	}

	// Token: 0x06004772 RID: 18290 RVA: 0x0038C468 File Offset: 0x0038B468
	private static PdfBrush ᜁ()
	{
		PdfBrush pdfBrush;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			lock (spr\u19CF.ᜄ)
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_008F;
					case 1:
						goto IL_0081;
					case 2:
						spr\u19CF.ᜂ = PdfBrushes.Silver;
						num = 1;
						continue;
					}
					if (true)
					{
					}
					if (spr\u19CF.ᜂ == null)
					{
						num = 2;
						continue;
					}
					IL_0081:
					pdfBrush = spr\u19CF.ᜂ;
					num = 0;
				}
				IL_008F:;
			}
			break;
		}
		return pdfBrush;
	}

	// Token: 0x06004773 RID: 18291 RVA: 0x0038C520 File Offset: 0x0038B520
	private static PdfStringFormat ᜀ()
	{
		PdfStringFormat pdfStringFormat;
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
			lock (spr\u19CF.ᜄ)
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						spr\u19CF.ᜅ = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
						num = 1;
						continue;
					case 1:
						goto IL_0083;
					case 2:
						goto IL_0091;
					}
					if (spr\u19CF.ᜅ == null)
					{
						num = 0;
						continue;
					}
					IL_0083:
					pdfStringFormat = spr\u19CF.ᜅ;
					num = 2;
				}
				IL_0091:;
			}
			break;
		}
		return pdfStringFormat;
	}

	// Token: 0x06004774 RID: 18292 RVA: 0x0038C5D8 File Offset: 0x0038B5D8
	public static void ᜁ(PdfCanvas A_0, sprἥ A_1, string A_2, PdfFontBase A_3, PdfStringFormat A_4)
	{
		int num = 18;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 4;
				continue;
			case 1:
				goto IL_00B9;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F1;
				default:
					goto IL_0090;
				}
				break;
			case 3:
				goto IL_0044;
			case 4:
				if (A_2 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 6;
				continue;
			case 5:
				goto IL_00FC;
			case 6:
				if (A_3 == null)
				{
					goto IL_00F1;
				}
				goto IL_0112;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 0;
			continue;
			IL_00F1:
			num2 = 5;
		}
		IL_0044:
		throw new ArgumentNullException(PdfNamedAction.b("\uf78f", num));
		IL_0090:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue48f\uf791\uec93\ue295", num));
		IL_00B9:
		throw new ArgumentNullException(PdfNamedAction.b("\ue08f\uf391ﶓ\uf895\uec97쪙ﶛ\uec9d솟쾡힣", num));
		IL_00FC:
		throw new ArgumentNullException(PdfNamedAction.b("\uf68f\ufd91望\ue295", num));
		IL_0112:
		spr\u19CF.ᜀ(A_0, A_1);
		A_0.DrawString(A_2, A_3, A_1.ᜆ(), new RectangleF(new PointF(A_1.ᜇ().X, A_1.ᜇ().Y), A_1.ᜇ().Size), A_4);
	}

	// Token: 0x06004775 RID: 18293 RVA: 0x0038C744 File Offset: 0x0038B744
	public static void ᜀ(PdfCanvas A_0, sprἥ A_1, string A_2, PdfFontBase A_3, PdfStringFormat A_4)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			for (;;)
			{
				PdfBorderStyle pdfBorderStyle2;
				switch (num2)
				{
				case 0:
					goto IL_010B;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006B;
					default:
						goto IL_0295;
					}
					break;
				case 2:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 11;
					continue;
				case 3:
					A_0.DrawRectangle(A_1.ᜂ(), A_1.ᜇ());
					num2 = 6;
					continue;
				case 4:
				{
					PdfBorderStyle pdfBorderStyle;
					if (pdfBorderStyle == PdfBorderStyle.Inset)
					{
						num2 = 3;
						continue;
					}
					A_0.DrawRectangle(A_1.ᜃ(), A_1.ᜇ());
					num2 = 0;
					continue;
				}
				case 5:
					goto IL_0074;
				case 6:
					goto IL_010B;
				case 7:
				{
					if (A_3 == null)
					{
						num2 = 13;
						continue;
					}
					PdfBorderStyle pdfBorderStyle = A_1.ᜁ();
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				case 8:
					num2 = 10;
					continue;
				case 9:
					goto IL_0109;
				case 10:
					goto IL_00E6;
				case 11:
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 7;
					continue;
				case 13:
					goto IL_02E1;
				case 14:
					switch (pdfBorderStyle2)
					{
					case PdfBorderStyle.Beveled:
						goto IL_01BF;
					case PdfBorderStyle.Inset:
						goto IL_0223;
					default:
						num2 = 8;
						continue;
					}
					break;
				}
				goto IL_0065;
				IL_006B:
				num2 = 5;
				continue;
				IL_0065:
				if (A_0 == null)
				{
					goto IL_006B;
				}
				num2 = 2;
				continue;
				IL_010B:
				spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜀ(), A_1.ᜁ(), A_1.ᜄ());
				RectangleF rectangleF = new RectangleF(A_1.ᜄ(), A_1.ᜄ(), A_1.ᜇ().Size.Width - A_1.ᜄ(), A_1.ᜇ().Size.Height - A_1.ᜄ());
				A_0.DrawString(A_2, A_3, A_1.ᜆ(), rectangleF, A_4);
				pdfBorderStyle2 = A_1.ᜁ();
				num2 = 14;
			}
			IL_0074:
			throw new ArgumentNullException(PdfNamedAction.b("\ue680", num));
			IL_00E6:
			spr\u19CF.ᜁ(A_0, A_1.ᜇ(), A_1.ᜄ(), A_1.ᜂ());
			return;
			IL_0109:
			throw new ArgumentNullException(PdfNamedAction.b("\uf180\ue282\uec84\ue986ﶈ\udb8a\uec8cﶎ\uf090ﺒ\ue694", num));
			IL_01BF:
			spr\u19CF.ᜁ(A_0, A_1.ᜇ(), A_1.ᜄ(), A_1.ᜂ());
			spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜄ());
			return;
			IL_0223:
			spr\u19CF.ᜁ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜂ());
			spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜁ());
			return;
			IL_0295:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf580\ue682ﶄ\uf386", num));
			IL_02E1:
			throw new ArgumentNullException(PdfNamedAction.b("\ue780\uec82\ueb84\uf386", num));
		}
		}
	}

	// Token: 0x06004776 RID: 18294 RVA: 0x0038CA50 File Offset: 0x0038BA50
	public static void ᜀ(PdfCanvas A_0, sprἥ A_1, string A_2, PdfFontBase A_3, PdfStringFormat A_4, bool A_5, bool A_6)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			RectangleF rectangleF;
			PdfGraphicsState pdfGraphicsState;
			for (;;)
			{
				float num4;
				float num5;
				float num3;
				spr\u1C3E spr_u1C3E;
				float num6;
				float num7;
				bool flag;
				bool flag2;
				float num8;
				bool flag3;
				switch (num2)
				{
				case 0:
					goto IL_0640;
				case 1:
					num2 = 12;
					continue;
				case 2:
					A_0.TranslateTransform(A_0.Size.Height, 0f);
					num2 = 64;
					continue;
				case 3:
					num2 = 56;
					continue;
				case 4:
					num3 = num4 - (A_3.Height + num5);
					goto IL_06AD;
				case 6:
					num2 = 39;
					continue;
				case 7:
					goto IL_014E;
				case 8:
					num2 = 38;
					continue;
				case 9:
					num2 = 20;
					continue;
				case 10:
					A_0.RotateTransform((float)(-(float)A_1.ᜅ()));
					num2 = 40;
					continue;
				case 11:
					if (spr_u1C3E != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0865;
				case 12:
					if (spr_u1C3E == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_01EE;
				case 13:
					goto IL_017C;
				case 14:
					if (A_1.ᜅ() == 270)
					{
						num2 = 61;
						continue;
					}
					goto IL_0640;
				case 15:
					if (A_0.Layer != null)
					{
						num2 = 26;
						continue;
					}
					goto IL_0153;
				case 16:
					if (A_0.Page != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0153;
				case 17:
					num2 = 65;
					continue;
				case 18:
					if (spr_u1C3E != null)
					{
						num2 = 27;
						continue;
					}
					goto IL_0153;
				case 19:
					A_0.TranslateTransform(0f, A_0.Size.Width);
					num2 = 0;
					continue;
				case 20:
					num6 = A_4.LineSpacing;
					goto IL_06E2;
				case 21:
					rectangleF.Y -= num7;
					num2 = 13;
					continue;
				case 22:
					if (A_4.LineSpacing != 0f)
					{
						num2 = 9;
						continue;
					}
					goto IL_0516;
				case 23:
					goto IL_01A7;
				case 24:
					if (rectangleF.Location != PointF.Empty)
					{
						num2 = 21;
						continue;
					}
					rectangleF.Y = -(rectangleF.Y - num7);
					num2 = 46;
					continue;
				case 25:
					if (A_4 != null)
					{
						num2 = 63;
						continue;
					}
					num2 = 32;
					continue;
				case 26:
					num2 = 16;
					continue;
				case 27:
					num2 = 31;
					continue;
				case 28:
				{
					pdfGraphicsState = A_0.Save();
					float x = rectangleF.X;
					rectangleF.X = -(rectangleF.Y + rectangleF.Height);
					rectangleF.Y = x;
					float height = rectangleF.Height;
					rectangleF.Height = rectangleF.Width;
					rectangleF.Width = height;
					num2 = 50;
					continue;
				}
				case 29:
					goto IL_02A5;
				case 30:
					A_0.TranslateTransform(A_0.Size.Height, A_0.Size.Width);
					num2 = 59;
					continue;
				case 31:
					if (spr_u1C3E.ᜆ(PdfNamedAction.b("펀\uec82\uf184\ue686ﶈ\uee8a", num)))
					{
						num2 = 45;
						continue;
					}
					goto IL_0153;
				case 32:
					flag = false;
					goto IL_0415;
				case 33:
					goto IL_05AD;
				case 34:
					flag = A_4.SubSuperScript == PdfSubSuperScript.SubScript;
					goto IL_0415;
				case 35:
					flag2 = true;
					num2 = 60;
					continue;
				case 36:
					num6 = A_3.Height;
					goto IL_06E2;
				case 37:
					if (A_1 == null)
					{
						num2 = 33;
						continue;
					}
					num2 = 42;
					continue;
				case 38:
					if (A_4 != null)
					{
						goto IL_03AB;
					}
					goto IL_0516;
				case 39:
					num3 = num4 - num8;
					goto IL_06AD;
				case 40:
					goto IL_0310;
				case 41:
					goto IL_0239;
				case 42:
					if (A_2 == null)
					{
						num2 = 49;
						continue;
					}
					num2 = 53;
					continue;
				case 43:
					if (A_5)
					{
						num2 = 8;
						continue;
					}
					goto IL_017C;
				case 44:
					if (A_1.ᜅ() == 180)
					{
						num2 = 58;
						continue;
					}
					goto IL_02C9;
				case 45:
					flag2 = true;
					num2 = 55;
					continue;
				case 46:
					goto IL_017C;
				case 47:
					num2 = 51;
					continue;
				case 48:
					if (spr_u1C3E == null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0640;
				case 49:
					goto IL_07A8;
				case 50:
					if (A_1.ᜅ() == 90)
					{
						num2 = 1;
						continue;
					}
					goto IL_01EE;
				case 51:
					if (flag2)
					{
						num2 = 28;
						continue;
					}
					goto IL_08B6;
				case 52:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03AB;
					default:
						if (false)
						{
						}
						if (spr_u1C3E == null)
						{
							num2 = 30;
							continue;
						}
						goto IL_02C9;
					}
					break;
				case 53:
					if (A_3 == null)
					{
						num2 = 41;
						continue;
					}
					spr\u19CF.ᜀ(A_0, A_1);
					rectangleF = A_1.ᜇ();
					num2 = 66;
					continue;
				case 54:
					num2 = 22;
					continue;
				case 55:
					goto IL_0153;
				case 56:
					if (A_0.Page.Dictionary.ᜆ(PdfNamedAction.b("펀\uec82\uf184\ue686ﶈ\uee8a", num)))
					{
						num2 = 35;
						continue;
					}
					spr_u1C3E = new spr\u1C3E();
					spr_u1C3E = (A_0.Page.Dictionary.ᜈ(PdfNamedAction.b("톀\ue282\uf784\ue286\ue788ﾊ", num)) as spr\u1736).ᜅ() as spr\u1C3E;
					num2 = 18;
					continue;
				case 57:
					if (A_1.ᜅ() > 0)
					{
						num2 = 47;
						continue;
					}
					goto IL_08B6;
				case 58:
					num2 = 52;
					continue;
				case 59:
					goto IL_02C9;
				case 60:
					goto IL_0153;
				case 61:
					num2 = 48;
					continue;
				case 62:
					if (!flag3)
					{
						num2 = 6;
						continue;
					}
					num2 = 4;
					continue;
				case 63:
					num2 = 34;
					continue;
				case 64:
					goto IL_01EE;
				case 65:
					if (A_1.ᜁ() == PdfBorderStyle.Inset)
					{
						num2 = 23;
						continue;
					}
					rectangleF.X += 2f * A_1.ᜄ();
					rectangleF.Width -= 4f * A_1.ᜄ();
					num2 = 67;
					continue;
				case 66:
					if (A_1.ᜁ() != PdfBorderStyle.Beveled)
					{
						num2 = 17;
						continue;
					}
					goto IL_01A7;
				case 67:
					goto IL_02A5;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 37;
				continue;
				IL_0153:
				num2 = 57;
				continue;
				IL_017C:
				flag2 = false;
				spr_u1C3E = null;
				num2 = 15;
				continue;
				IL_01A7:
				rectangleF.X += 4f * A_1.ᜄ();
				rectangleF.Width -= 8f * A_1.ᜄ();
				num2 = 29;
				continue;
				IL_01EE:
				num2 = 44;
				continue;
				IL_02A5:
				num2 = 43;
				continue;
				IL_02C9:
				num2 = 14;
				continue;
				IL_03AB:
				num2 = 54;
				continue;
				IL_0415:
				flag3 = flag;
				num8 = A_3.Metrics.ᜀ(A_4);
				num5 = A_3.Metrics.ᜄ(A_4);
				num2 = 62;
				continue;
				IL_0516:
				num2 = 36;
				continue;
				IL_0640:
				num2 = 11;
				continue;
				IL_06AD:
				num7 = num3;
				num2 = 24;
				continue;
				IL_06E2:
				num4 = num6;
				if (true)
				{
				}
				num2 = 25;
			}
			IL_014E:
			throw new ArgumentNullException(PdfNamedAction.b("\ue680", num));
			IL_0239:
			throw new ArgumentNullException(PdfNamedAction.b("\ue780\uec82\ueb84\uf386", num));
			IL_0310:
			goto IL_0865;
			IL_05AD:
			throw new ArgumentNullException(PdfNamedAction.b("\uf180\ue282\uec84\ue986ﶈ\udb8a\uec8cﶎ\uf090ﺒ\ue694", num));
			IL_07A8:
			throw new ArgumentNullException(PdfNamedAction.b("\uf580\ue682ﶄ\uf386", num));
			IL_0865:
			A_0.DrawString(A_2, A_3, A_1.ᜆ(), rectangleF, A_4);
			A_0.Restore(pdfGraphicsState);
			return;
			IL_08B6:
			A_0.DrawString(A_2, A_3, A_1.ᜆ(), rectangleF, A_4);
			return;
		}
		}
	}

	// Token: 0x06004777 RID: 18295 RVA: 0x0038D324 File Offset: 0x0038C324
	public static void ᜀ(PdfCanvas A_0, sprἥ A_1, PdfListFieldItemCollection A_2, int[] A_3, PdfFontBase A_4, PdfStringFormat A_5)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				string text;
				PointF empty;
				float num3;
				int num4;
				float num5;
				bool flag;
				bool flag2;
				RectangleF rectangleF;
				int num6;
				float num8;
				float num9;
				bool flag3;
				switch (num2)
				{
				case 1:
					if (A_1.ᜁ() != PdfBorderStyle.Inset)
					{
						num2 = 37;
						continue;
					}
					num2 = 26;
					continue;
				case 2:
					goto IL_0313;
				case 3:
					goto IL_00EF;
				case 4:
					goto IL_00EF;
				case 5:
				{
					PdfListFieldItem pdfListFieldItem;
					text = pdfListFieldItem.Value;
					goto IL_0565;
				}
				case 6:
					empty.X = 2f * num3;
					empty.Y = (float)(num4 + 2) * num5 + A_4.Size * (float)num4;
					num2 = 34;
					continue;
				case 7:
					goto IL_0511;
				case 8:
					flag = A_1.ᜁ() == PdfBorderStyle.Beveled;
					goto IL_03D1;
				case 9:
					if (flag2)
					{
						num2 = 7;
						continue;
					}
					goto IL_0346;
				case 10:
					goto IL_0117;
				case 11:
					goto IL_01E0;
				case 12:
					num2 = 9;
					continue;
				case 13:
					goto IL_0534;
				case 14:
					if (A_2 == null)
					{
						num2 = 17;
						continue;
					}
					num2 = 27;
					continue;
				case 15:
				{
					PdfListFieldItem pdfListFieldItem;
					text = pdfListFieldItem.Text;
					goto IL_0565;
				}
				case 16:
					rectangleF.Height -= num3;
					num2 = 28;
					continue;
				case 17:
					goto IL_01DB;
				case 18:
					goto IL_0346;
				case 19:
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 14;
					continue;
				case 20:
					flag2 = true;
					num2 = 11;
					continue;
				case 21:
				{
					if (num6 >= A_3.Length)
					{
						num2 = 12;
						continue;
					}
					int num7 = A_3[num6];
					num2 = 25;
					continue;
				}
				case 22:
					return;
				case 23:
					num8 += num5;
					num9 -= num3;
					num2 = 35;
					continue;
				case 24:
					goto IL_0490;
				case 25:
				{
					int num7;
					if (num7 == num4)
					{
						num2 = 20;
						continue;
					}
					goto IL_01E0;
				}
				case 26:
					flag = true;
					goto IL_03D1;
				case 27:
				{
					if (A_4 == null)
					{
						num2 = 2;
						continue;
					}
					spr\u19CF.ᜀ(A_0, A_1);
					num4 = 0;
					int count = A_2.Count;
					num2 = 30;
					continue;
				}
				case 28:
					goto IL_0117;
				case 29:
					if (flag3)
					{
						num2 = 16;
						continue;
					}
					rectangleF.Height -= num5;
					num2 = 10;
					continue;
				case 30:
					goto IL_0267;
				case 31:
					num2 = 5;
					continue;
				case 32:
				{
					int count;
					if (num4 >= count)
					{
						num2 = 22;
						continue;
					}
					PdfListFieldItem pdfListFieldItem = A_2[num4];
					empty = PointF.Empty;
					num5 = A_1.ᜄ();
					num3 = 2f * num5;
					num2 = 1;
					continue;
				}
				case 33:
					goto IL_0267;
				case 34:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0511;
					default:
						if (false)
						{
						}
						goto IL_0490;
					}
					break;
				case 35:
					goto IL_0155;
				case 36:
					if (flag3)
					{
						num2 = 23;
						continue;
					}
					goto IL_0155;
				case 37:
					num2 = 8;
					continue;
				case 38:
				{
					PdfListFieldItem pdfListFieldItem;
					if (pdfListFieldItem.Text == null)
					{
						num2 = 31;
						continue;
					}
					num2 = 15;
					continue;
				}
				case 39:
					goto IL_00E2;
				case 40:
					if (flag3)
					{
						num2 = 6;
						continue;
					}
					empty.X = num3;
					empty.Y = (float)(num4 + 1) * num5 + A_4.Size * (float)num4;
					num2 = 24;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 39;
					continue;
				}
				num2 = 19;
				continue;
				IL_00EF:
				num2 = 21;
				continue;
				IL_0117:
				A_0.SetClip(rectangleF, PdfFillMode.Winding);
				flag2 = false;
				num6 = 0;
				num2 = 4;
				continue;
				IL_0155:
				PdfBrush pdfBrush = new PdfSolidBrush(new PdfRGBColor(byte.MaxValue, 51, 153, byte.MaxValue));
				A_0.DrawRectangle(pdfBrush, num8, empty.Y, num9, A_4.Height);
				pdfBrush = new PdfSolidBrush(new PdfRGBColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				num2 = 18;
				continue;
				IL_01E0:
				num6++;
				num2 = 3;
				continue;
				IL_0267:
				num2 = 32;
				continue;
				IL_0346:
				num2 = 38;
				continue;
				IL_03D1:
				flag3 = flag;
				num2 = 40;
				continue;
				IL_0490:
				pdfBrush = A_1.ᜆ();
				RectangleF rectangleF2 = A_1.ᜇ();
				num9 = rectangleF2.Width - num3;
				rectangleF = rectangleF2;
				num2 = 29;
				continue;
				IL_0511:
				num8 = rectangleF2.X + num5;
				num2 = 36;
				continue;
				IL_0565:
				string text2 = text;
				RectangleF rectangleF3 = new RectangleF(empty.X, empty.Y, num9 - empty.X, A_4.Height);
				A_0.DrawString(text2, A_4, pdfBrush, rectangleF3, A_5);
				num4++;
				num2 = 33;
			}
			IL_00E2:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue98d", num));
			IL_01DB:
			throw new ArgumentNullException(PdfNamedAction.b("\ue78d\ue48f\uf791煉\ue595", num));
			IL_0313:
			throw new ArgumentNullException(PdfNamedAction.b("\ue88dﾏﲑ\ue093", num));
			IL_0534:
			throw new ArgumentNullException(PdfNamedAction.b("ﺍ\uf18fﮑ望\ue295좗ﮙ\uee9bﾝ춟톡", num));
		}
		}
	}

	// Token: 0x06004778 RID: 18296 RVA: 0x0038D8E4 File Offset: 0x0038C8E4
	public static void ᜁ(PdfCanvas A_0, sprἥ A_1, string A_2, PdfCheckFieldState A_3)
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
		spr\u19CF.ᜀ(A_0, A_1, A_2, A_3, null);
	}

	// Token: 0x06004779 RID: 18297 RVA: 0x0038D92C File Offset: 0x0038C92C
	public static void ᜀ(PdfCanvas A_0, sprἥ A_1, string A_2, PdfCheckFieldState A_3, PdfFontBase A_4)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 19;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_03BC;
				case 1:
					goto IL_025B;
				case 2:
					if (A_1.ᜁ() == PdfBorderStyle.Underline)
					{
						num2 = 10;
						continue;
					}
					A_0.DrawRectangle(A_1.ᜂ(), A_1.ᜇ());
					num2 = 31;
					continue;
				case 3:
					num2 = 29;
					continue;
				case 4:
				{
					int num3 = (int)((double)A_1.ᜇ().Height * 0.4);
					A_4 = new PdfFont(PdfFontFamily.ZapfDingbats, (float)num3);
					num2 = 1;
					continue;
				}
				case 5:
				{
					PdfBorderStyle pdfBorderStyle;
					switch (pdfBorderStyle)
					{
					case PdfBorderStyle.Beveled:
						spr\u19CF.ᜁ(A_0, A_1.ᜇ(), A_1.ᜄ(), A_1.ᜂ());
						spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜄ());
						num2 = 12;
						continue;
					case PdfBorderStyle.Inset:
						spr\u19CF.ᜁ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜃ());
						spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜄ());
						num2 = 11;
						continue;
					default:
						num2 = 27;
						continue;
					}
					break;
				}
				case 6:
					num2 = 20;
					continue;
				case 7:
				{
					PdfBorderStyle pdfBorderStyle2;
					switch (pdfBorderStyle2)
					{
					case PdfBorderStyle.Beveled:
						spr\u19CF.ᜁ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜄ());
						spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜄ(), A_1.ᜂ());
						num2 = 25;
						continue;
					case PdfBorderStyle.Inset:
						spr\u19CF.ᜁ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜂ());
						spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜁ());
						num2 = 32;
						continue;
					default:
						num2 = 6;
						continue;
					}
					break;
				}
				case 8:
					switch (A_3)
					{
					case PdfCheckFieldState.Checked:
					case PdfCheckFieldState.PressedChecked:
						num2 = 26;
						continue;
					case PdfCheckFieldState.PressedUnchecked:
						return;
					default:
						num2 = 35;
						continue;
					}
					break;
				case 9:
					goto IL_00CE;
				case 10:
					goto IL_0286;
				case 11:
					goto IL_018C;
				case 12:
					goto IL_018C;
				case 13:
					goto IL_018C;
				case 14:
					goto IL_03BC;
				case 15:
					goto IL_03BC;
				case 16:
					if (A_2 == null)
					{
						num2 = 28;
						continue;
					}
					num2 = 30;
					continue;
				case 17:
					if (A_3 != PdfCheckFieldState.PressedChecked)
					{
						num2 = 3;
						continue;
					}
					goto IL_0107;
				case 18:
					goto IL_04CF;
				case 20:
					goto IL_018C;
				case 21:
					if (A_1 == null)
					{
						num2 = 18;
						continue;
					}
					num2 = 16;
					continue;
				case 22:
					num2 = 2;
					continue;
				case 23:
					num2 = 0;
					continue;
				case 24:
					goto IL_0281;
				case 25:
					goto IL_018C;
				case 26:
					if (A_4 == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_025B;
				case 27:
					num2 = 13;
					continue;
				case 28:
					goto IL_01F1;
				case 29:
				{
					if (A_3 == PdfCheckFieldState.PressedUnchecked)
					{
						goto IL_0238;
					}
					PdfBorderStyle pdfBorderStyle2 = A_1.ᜁ();
					num2 = 7;
					continue;
				}
				case 30:
					switch (A_3)
					{
					case PdfCheckFieldState.Unchecked:
					case PdfCheckFieldState.Checked:
						A_0.DrawRectangle(A_1.ᜃ(), A_1.ᜇ());
						num2 = 14;
						continue;
					case PdfCheckFieldState.PressedUnchecked:
					case PdfCheckFieldState.PressedChecked:
						num2 = 33;
						continue;
					default:
						num2 = 23;
						continue;
					}
					break;
				case 31:
					goto IL_03BC;
				case 32:
					goto IL_018C;
				case 33:
					if (A_1.ᜁ() != PdfBorderStyle.Beveled)
					{
						num2 = 22;
						continue;
					}
					goto IL_0286;
				case 34:
					goto IL_0107;
				case 35:
					return;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 21;
				continue;
				IL_0107:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0238:
					num2 = 34;
					continue;
				default:
				{
					if (false)
					{
					}
					PdfBorderStyle pdfBorderStyle = A_1.ᜁ();
					num2 = 5;
					continue;
				}
				}
				IL_018C:
				if (true)
				{
				}
				num2 = 8;
				continue;
				IL_025B:
				A_0.DrawString(A_2, A_4, A_1.ᜆ(), A_1.ᜇ(), spr\u19CF.ᜀ());
				num2 = 24;
				continue;
				IL_0286:
				A_0.DrawRectangle(A_1.ᜃ(), A_1.ᜇ());
				num2 = 15;
				continue;
				IL_03BC:
				spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜀ(), A_1.ᜁ(), A_1.ᜄ());
				num2 = 17;
			}
			IL_00CE:
			throw new ArgumentNullException(PdfNamedAction.b("\ue88e", num));
			IL_01F1:
			throw new ArgumentNullException(PdfNamedAction.b("\uec8e戀\uf692\uf694ﲖ쪘\ue29a\uf09cﶞ캠쾢", num));
			IL_0281:
			return;
			IL_04CF:
			throw new ArgumentNullException(PdfNamedAction.b("ﾎ\uf090朗ﮔ\ue396즘漢\uef9cﺞ철킢", num));
		}
		}
	}

	// Token: 0x0600477A RID: 18298 RVA: 0x0038DE60 File Offset: 0x0038CE60
	public static void ᜂ(PdfCanvas A_0, sprἥ A_1)
	{
		int num = 19;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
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
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A1;
				}
				break;
			case 2:
				goto IL_008B;
			case 3:
				goto IL_0046;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0046:
		throw new ArgumentNullException(PdfNamedAction.b("\uf690", num));
		IL_008B:
		throw new ArgumentNullException(PdfNamedAction.b("\ue190\uf292ﲔ練\ued98쮚ﲜ\ued9e삠캢횤", num));
		IL_00A1:
		spr\u19CF.ᜀ(A_0, A_1);
	}

	// Token: 0x0600477B RID: 18299 RVA: 0x0038DF18 File Offset: 0x0038CF18
	public static void ᜀ(PdfCanvas A_0, sprἥ A_1, string A_2, PdfCheckFieldState A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 20;
				for (;;)
				{
					float num2;
					switch (num)
					{
					case 0:
						if (A_1.ᜁ() != PdfBorderStyle.Beveled)
						{
							num = 8;
							continue;
						}
						goto IL_029A;
					case 1:
						num = 4;
						continue;
					case 2:
					{
						PdfBorderStyle pdfBorderStyle;
						switch (pdfBorderStyle)
						{
						case PdfBorderStyle.Beveled:
						case PdfBorderStyle.Inset:
							num2 = (A_1.ᜇ().Height - 4f * A_1.ᜄ()) / 1.5f;
							num = 9;
							continue;
						default:
							num = 12;
							continue;
						}
						break;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D7;
						default:
							goto IL_0307;
						}
						break;
					case 4:
						goto IL_01D5;
					case 5:
						goto IL_01A3;
					case 6:
						goto IL_01D5;
					case 7:
						if (A_1.ᜇ() == RectangleF.Empty)
						{
							num = 11;
							continue;
						}
						goto IL_01A3;
					case 8:
						num = 10;
						continue;
					case 9:
						goto IL_00D7;
					case 10:
						if (A_1.ᜁ() == PdfBorderStyle.Underline)
						{
							num = 13;
							continue;
						}
						A_0.DrawEllipse(A_1.ᜂ(), A_1.ᜇ());
						num = 17;
						continue;
					case 11:
						num2 = 0f;
						num = 5;
						continue;
					case 12:
						if (true)
						{
						}
						num = 18;
						continue;
					case 13:
						goto IL_029A;
					case 14:
						goto IL_01D0;
					case 15:
						goto IL_013B;
					case 16:
						switch (A_3)
						{
						case PdfCheckFieldState.Checked:
						case PdfCheckFieldState.PressedChecked:
						{
							num2 = 0f;
							PdfBorderStyle pdfBorderStyle = A_1.ᜁ();
							num = 2;
							continue;
						}
						case PdfCheckFieldState.PressedUnchecked:
							return;
						default:
							num = 3;
							continue;
						}
						break;
					case 17:
						goto IL_01D5;
					case 18:
						num2 = (A_1.ᜇ().Height - 2f * A_1.ᜄ()) / 1.5f;
						num = 15;
						continue;
					case 19:
						goto IL_01D5;
					case 20:
						switch (A_3)
						{
						case PdfCheckFieldState.Unchecked:
						case PdfCheckFieldState.Checked:
							A_0.DrawEllipse(A_1.ᜃ(), A_1.ᜇ());
							num = 6;
							continue;
						case PdfCheckFieldState.PressedUnchecked:
						case PdfCheckFieldState.PressedChecked:
							num = 0;
							continue;
						default:
							num = 1;
							continue;
						}
						break;
					}
					break;
					IL_013B:
					num = 7;
					continue;
					IL_00D7:
					goto IL_013B;
					IL_01A3:
					PdfFontBase pdfFontBase = new PdfFont(PdfFontFamily.ZapfDingbats, num2);
					A_0.DrawString(A_2, pdfFontBase, A_1.ᜆ(), A_1.ᜇ(), spr\u19CF.ᜀ());
					num = 14;
					continue;
					IL_01D5:
					spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜀ(), A_1.ᜄ());
					spr\u19CF.ᜀ(A_0, A_1, A_3);
					num = 16;
					continue;
					IL_029A:
					A_0.DrawEllipse(A_1.ᜃ(), A_1.ᜇ());
					num = 19;
				}
			}
			IL_01D0:
			return;
			IL_0307:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x0600477C RID: 18300 RVA: 0x0038E234 File Offset: 0x0038D234
	public static void ᜁ(PdfCanvas A_0, sprἥ A_1)
	{
		int num = 4;
		int num2 = 2;
		RectangleF rectangleF;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				spr\u19CF.ᜀ(A_0, A_1);
				rectangleF = A_1.ᜇ();
				num2 = 1;
				continue;
			case 1:
				if (A_1.ᜁ() != PdfBorderStyle.Beveled)
				{
					num2 = 4;
					continue;
				}
				goto IL_0097;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				goto IL_004F;
			case 4:
				num2 = 6;
				continue;
			case 5:
				goto IL_010D;
			case 6:
				goto IL_0059;
			case 7:
				goto IL_006D;
			}
			if (A_0 == null)
			{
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
			IL_0059:
			if (A_1.ᜁ() != PdfBorderStyle.Inset)
			{
				goto IL_0147;
			}
			num2 = 7;
		}
		IL_004F:
		throw new ArgumentNullException(PdfNamedAction.b("\ue581", num));
		IL_006D:
		IL_0097:
		rectangleF.X += 4f * A_1.ᜄ();
		rectangleF.Width -= 8f * A_1.ᜄ();
		return;
		IL_010D:
		throw new ArgumentNullException(PdfNamedAction.b("\uf281\ue583\uef85\ue687ﺉ\udc8b\uef8d\ue28f\uf391煉\ue595", num));
		IL_0147:
		rectangleF.X += 2f * A_1.ᜄ();
		rectangleF.Width -= 4f * A_1.ᜄ();
	}

	// Token: 0x0600477D RID: 18301 RVA: 0x0038E3C0 File Offset: 0x0038D3C0
	private static void ᜀ(PdfCanvas A_0, RectangleF A_1, PdfPen A_2, PdfBorderStyle A_3, float A_4)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				if (A_3 == PdfBorderStyle.Underline)
				{
					num = 6;
					continue;
				}
				RectangleF rectangleF = new RectangleF(A_1.X + A_4 / 2f, A_1.Y + A_4 / 2f, A_1.Width - A_4, A_1.Height - A_4);
				A_0.DrawRectangle(A_2, rectangleF);
				num = 4;
				continue;
			}
			case 1:
			{
				if (true)
				{
				}
				PdfRGBColor color = A_2.Color;
				num = 8;
				continue;
			}
			case 3:
				if (A_4 > 0f)
				{
					num = 1;
					continue;
				}
				return;
			case 4:
				return;
			case 5:
				num = 3;
				continue;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BB;
				default:
					goto IL_005D;
				}
				break;
			case 7:
				goto IL_00BB;
			case 8:
			{
				PdfRGBColor color;
				if (!color.IsEmpty)
				{
					num = 7;
					continue;
				}
				return;
			}
			}
			if (A_2 != null)
			{
				num = 5;
				continue;
			}
			return;
			IL_00BB:
			num = 0;
		}
		IL_005D:
		if (false)
		{
		}
		A_0.DrawLine(A_2, A_1.X, A_1.Y + A_1.Height - A_4 / 2f, A_1.X + A_1.Width, A_1.Y + A_1.Height - A_4 / 2f);
	}

	// Token: 0x0600477E RID: 18302 RVA: 0x0038E554 File Offset: 0x0038D554
	private static void ᜀ(PdfCanvas A_0, RectangleF A_1, PdfPen A_2, float A_3)
	{
		for (;;)
		{
			IL_003A:
			if (true)
			{
			}
			RectangleF rectangleF = A_1;
			for (;;)
			{
				IL_0044:
				int num = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0044;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							return;
						case 1:
							rectangleF = new RectangleF(A_1.X + A_3 / 2f, A_1.Y + A_3 / 2f, A_1.Width - A_3, A_1.Height - A_3);
							A_0.DrawEllipse(A_2, rectangleF);
							num = 0;
							continue;
						case 2:
							if (rectangleF != RectangleF.Empty)
							{
								num = 1;
								continue;
							}
							return;
						}
						goto IL_003A;
					}
				}
			}
		}
	}

	// Token: 0x0600477F RID: 18303 RVA: 0x0038E610 File Offset: 0x0038D610
	private static void ᜀ(PdfCanvas A_0, sprἥ A_1)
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
			A_0.DrawRectangle(A_1.ᜃ(), A_1.ᜇ());
			spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜀ(), A_1.ᜁ(), A_1.ᜄ());
			switch (A_1.ᜁ())
			{
			case PdfBorderStyle.Beveled:
				break;
			case PdfBorderStyle.Inset:
				spr\u19CF.ᜁ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜂ());
				spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜁ());
				return;
			default:
				return;
			}
			break;
		}
		if (true)
		{
		}
		spr\u19CF.ᜁ(A_0, A_1.ᜇ(), A_1.ᜄ(), spr\u19CF.ᜄ());
		spr\u19CF.ᜀ(A_0, A_1.ᜇ(), A_1.ᜄ(), A_1.ᜂ());
	}

	// Token: 0x06004780 RID: 18304 RVA: 0x0038E6F4 File Offset: 0x0038D6F4
	private static void ᜁ(PdfCanvas A_0, RectangleF A_1, float A_2, PdfBrush A_3)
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
		PdfPath pdfPath = new PdfPath();
		pdfPath.AddPolygon(new PointF[]
		{
			new PointF(A_1.X + A_2, A_1.Y + A_2),
			new PointF(A_1.X + A_2, A_1.Bottom - A_2),
			new PointF(A_1.X + 2f * A_2, A_1.Bottom - 2f * A_2),
			new PointF(A_1.X + 2f * A_2, A_1.Y + 2f * A_2),
			new PointF(A_1.Right - 2f * A_2, A_1.Y + 2f * A_2),
			new PointF(A_1.Right - A_2, A_1.Y + A_2)
		});
		A_0.DrawPath(A_3, pdfPath);
	}

	// Token: 0x06004781 RID: 18305 RVA: 0x0038E844 File Offset: 0x0038D844
	private static void ᜀ(PdfCanvas A_0, RectangleF A_1, float A_2, PdfBrush A_3)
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
		PdfPath pdfPath = new PdfPath();
		pdfPath.AddPolygon(new PointF[]
		{
			new PointF(A_1.X + A_2, A_1.Bottom - A_2),
			new PointF(A_1.X + 2f * A_2, A_1.Bottom - 2f * A_2),
			new PointF(A_1.Right - 2f * A_2, A_1.Bottom - 2f * A_2),
			new PointF(A_1.Right - 2f * A_2, A_1.Y + 2f * A_2),
			new PointF(A_1.X + A_1.Width - A_2, A_1.Y + A_2),
			new PointF(A_1.Right - A_2, A_1.Bottom - A_2)
		});
		A_0.DrawPath(A_3, pdfPath);
	}

	// Token: 0x06004782 RID: 18306 RVA: 0x0038E99C File Offset: 0x0038D99C
	private static void ᜀ(PdfCanvas A_0, sprἥ A_1, PdfCheckFieldState A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				float num = A_1.ᜄ();
				RectangleF rectangleF = A_1.ᜇ();
				rectangleF.Inflate(-1.5f * num, -1.5f * num);
				PdfPen pdfPen = null;
				PdfPen pdfPen2 = null;
				PdfSolidBrush pdfSolidBrush = (PdfSolidBrush)A_1.ᜂ();
				PdfRGBColor color = pdfSolidBrush.Color;
				PdfBorderStyle pdfBorderStyle = A_1.ᜁ();
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0247;
					case 1:
						num2 = 16;
						continue;
					case 2:
						if (pdfPen2 != null)
						{
							num2 = 15;
							continue;
						}
						return;
					case 3:
						goto IL_0247;
					case 4:
						goto IL_0247;
					case 5:
						return;
					case 6:
						goto IL_0134;
					case 7:
						if (pdfPen != null)
						{
							num2 = 17;
							continue;
						}
						return;
					case 8:
						goto IL_0247;
					case 9:
						switch (A_2)
						{
						case PdfCheckFieldState.Unchecked:
						case PdfCheckFieldState.Checked:
							pdfPen = spr\u19CF.ᜀ(new PdfRGBColor(byte.MaxValue, byte.MaxValue, byte.MaxValue), num);
							pdfPen2 = spr\u19CF.ᜀ(color, num);
							num2 = 3;
							continue;
						case PdfCheckFieldState.PressedUnchecked:
						case PdfCheckFieldState.PressedChecked:
							pdfPen = spr\u19CF.ᜀ(color, num);
							pdfPen2 = spr\u19CF.ᜀ(new PdfRGBColor(byte.MaxValue, byte.MaxValue, byte.MaxValue), num);
							num2 = 4;
							continue;
						default:
							num2 = 6;
							continue;
						}
						break;
					case 10:
						switch (pdfBorderStyle)
						{
						case PdfBorderStyle.Beveled:
							num2 = 9;
							continue;
						case PdfBorderStyle.Inset:
							num2 = 14;
							continue;
						default:
							num2 = 11;
							continue;
						}
						break;
					case 11:
						num2 = 13;
						continue;
					case 12:
						goto IL_0247;
					case 13:
						goto IL_0247;
					case 14:
						switch (A_2)
						{
						case PdfCheckFieldState.Unchecked:
						case PdfCheckFieldState.Checked:
							pdfPen = spr\u19CF.ᜀ(new PdfRGBColor(byte.MaxValue, 128, 128, 128), num);
							pdfPen2 = spr\u19CF.ᜀ(new PdfRGBColor(byte.MaxValue, 192, 192, 192), num);
							num2 = 8;
							continue;
						case PdfCheckFieldState.PressedUnchecked:
						case PdfCheckFieldState.PressedChecked:
							pdfPen = spr\u19CF.ᜀ(new PdfRGBColor(0, 0, 0), num);
							pdfPen2 = spr\u19CF.ᜀ(new PdfRGBColor(0, 0, 0), num);
							num2 = 12;
							continue;
						default:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0134;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					case 15:
						A_0.DrawArc(pdfPen, rectangleF, 135f, 180f);
						A_0.DrawArc(pdfPen2, rectangleF, -45f, 180f);
						num2 = 5;
						continue;
					case 16:
						goto IL_0247;
					case 17:
						num2 = 2;
						continue;
					}
					break;
					IL_0134:
					num2 = 0;
					continue;
					IL_0247:
					num2 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x06004783 RID: 18307 RVA: 0x0038ECA4 File Offset: 0x0038DCA4
	private static PdfPen ᜀ(PdfRGBColor A_0, float A_1)
	{
		int num = 13;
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
			switch (0)
			{
			}
			break;
		}
		PdfPen pdfPen3;
		lock (spr\u19CF.ᜄ)
		{
			for (;;)
			{
				string text = string.Format(PdfNamedAction.b("\uf08a붌\uf28e\uea90ꊒ\ue894", num), A_0, A_1);
				int num2 = 4;
				for (;;)
				{
					PdfPen pdfPen;
					PdfPen pdfPen2;
					switch (num2)
					{
					case 0:
						pdfPen = new PdfPen(A_0, A_1);
						spr\u19CF.ᜄ[text] = pdfPen;
						num2 = 7;
						continue;
					case 1:
						goto IL_0130;
					case 2:
						pdfPen2 = null;
						goto IL_0104;
					case 3:
						num2 = 2;
						continue;
					case 4:
						if (!spr\u19CF.ᜄ.ContainsKey(text))
						{
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					case 5:
						pdfPen2 = spr\u19CF.ᜄ[text];
						goto IL_0104;
					case 6:
						if (pdfPen == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0122;
					case 7:
						goto IL_0122;
					}
					break;
					IL_0104:
					pdfPen = pdfPen2;
					num2 = 6;
					continue;
					IL_0122:
					pdfPen3 = pdfPen;
					num2 = 1;
				}
			}
			IL_0130:;
		}
		return pdfPen3;
	}

	// Token: 0x06004785 RID: 18309 RVA: 0x0038EE10 File Offset: 0x0038DE10
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u19CF()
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
		spr\u19CF.ᜀ = null;
		spr\u19CF.ᜁ = null;
		spr\u19CF.ᜂ = null;
		spr\u19CF.ᜃ = null;
		spr\u19CF.ᜄ = new Dictionary<string, PdfPen>();
		spr\u19CF.ᜅ = null;
	}

	// Token: 0x0400330B RID: 13067
	private static PdfBrush ᜀ;

	// Token: 0x0400330C RID: 13068
	private static PdfBrush ᜁ;

	// Token: 0x0400330D RID: 13069
	private static PdfBrush ᜂ;

	// Token: 0x0400330E RID: 13070
	private static PdfBrush ᜃ;

	// Token: 0x0400330F RID: 13071
	private static Dictionary<string, PdfPen> ᜄ;

	// Token: 0x04003310 RID: 13072
	private static PdfStringFormat ᜅ;
}
