using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.Graphics.Images.Metafiles;

// Token: 0x020007B6 RID: 1974
internal class spr\u251D : spr\u19EC
{
	// Token: 0x06003C48 RID: 15432 RVA: 0x00312978 File Offset: 0x00311978
	public override MetafileType ᜁ()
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
		return this.ᜉ;
	}

	// Token: 0x06003C49 RID: 15433 RVA: 0x003129BC File Offset: 0x003119BC
	private new spr\u1B6E ᜄ()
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
		return this.ᜆ;
	}

	// Token: 0x06003C4A RID: 15434 RVA: 0x00312A00 File Offset: 0x00311A00
	public spr\u251D(MetafileType A_0, SizeF A_1)
		: base(A_1)
	{
		this.ᜉ = A_0;
		this.ᜇ = new PdfUnitConvertor(A_1.Width);
		this.ᜈ = new PdfUnitConvertor(A_1.Height);
	}

	// Token: 0x06003C4B RID: 15435 RVA: 0x00312A4C File Offset: 0x00311A4C
	public spr\u251D(spr\u1C3A A_0, SizeF A_1)
		: base(A_0)
	{
		this.ᜇ = new PdfUnitConvertor(A_1.Width);
		this.ᜈ = new PdfUnitConvertor(A_1.Height);
	}

	// Token: 0x06003C4C RID: 15436 RVA: 0x00312A90 File Offset: 0x00311A90
	protected override Graphics.EnumerateMetafileProc ᜀ()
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
		return new Graphics.EnumerateMetafileProc(this.ᜁ);
	}

	// Token: 0x06003C4D RID: 15437 RVA: 0x00312AD8 File Offset: 0x00311AD8
	private new bool ᜁ(EmfPlusRecordType A_0, int A_1, int A_2, IntPtr A_3, PlayRecordCallback A_4)
	{
		int num = 0;
		for (;;)
		{
			byte[] array = new byte[A_2];
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_3 != IntPtr.Zero)
					{
						num2 = 1;
						continue;
					}
					goto IL_07EC;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						Marshal.Copy(A_3, array, 0, A_2);
						num2 = 3;
						continue;
					}
					break;
				case 2:
					try
					{
						for (;;)
						{
							num2 = 57;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_07DC;
								case 1:
									num2 = 7;
									continue;
								case 2:
									if (!base.ᜂ(A_0, A_1, A_2, A_3, A_4))
									{
										num2 = 58;
										continue;
									}
									goto IL_07DC;
								case 3:
									goto IL_07DC;
								case 4:
									goto IL_07DC;
								case 5:
									goto IL_07DC;
								case 6:
									base.ᜏ().ᜁ(true);
									this.ᜂ(array, A_1);
									num2 = 43;
									continue;
								case 7:
									if (A_0 != EmfPlusRecordType.EmfEof)
									{
										num2 = 60;
										continue;
									}
									goto IL_0724;
								case 8:
									goto IL_07DC;
								case 9:
									goto IL_07DC;
								case 10:
									goto IL_07DC;
								case 11:
									goto IL_07DC;
								case 12:
									goto IL_07DC;
								case 13:
									goto IL_07DC;
								case 14:
									goto IL_07DC;
								case 15:
									goto IL_07DC;
								case 16:
									goto IL_07DC;
								case 17:
									goto IL_07DC;
								case 18:
									goto IL_07DC;
								case 19:
									goto IL_07DC;
								case 20:
									goto IL_07DC;
								case 21:
									goto IL_07DC;
								case 22:
									goto IL_07DC;
								case 23:
									goto IL_07DC;
								case 24:
									goto IL_07DC;
								case 25:
									goto IL_07DC;
								case 26:
									goto IL_07DC;
								case 27:
									goto IL_07DC;
								case 28:
									goto IL_07DC;
								case 29:
									goto IL_07DC;
								case 30:
									goto IL_07DC;
								case 31:
									goto IL_07DC;
								case 32:
									goto IL_07DC;
								case 33:
									goto IL_07DC;
								case 34:
									goto IL_07DC;
								case 35:
									goto IL_07DC;
								case 36:
									goto IL_07E7;
								case 37:
									num2 = 39;
									continue;
								case 38:
									switch (A_0)
									{
									case EmfPlusRecordType.Header:
										this.ᜣ(array, A_1);
										num2 = 48;
										continue;
									case EmfPlusRecordType.EndOfFile:
										goto IL_0724;
									case EmfPlusRecordType.Comment:
									case EmfPlusRecordType.GetDC:
									case EmfPlusRecordType.MultiFormatStart:
									case EmfPlusRecordType.MultiFormatSection:
									case EmfPlusRecordType.MultiFormatEnd:
										goto IL_021D;
									case EmfPlusRecordType.Object:
										this.ᜌ(array, A_1);
										num2 = 30;
										continue;
									case EmfPlusRecordType.Clear:
										this.ᜈ(array);
										num2 = 15;
										continue;
									case EmfPlusRecordType.FillRects:
										this.ᜏ(array, A_1);
										num2 = 17;
										continue;
									case EmfPlusRecordType.DrawRects:
										this.\u1717(array, A_1);
										num2 = 18;
										continue;
									case EmfPlusRecordType.FillPolygon:
										this.ᜐ(array, A_1);
										num2 = 10;
										continue;
									case EmfPlusRecordType.DrawLines:
										this.\u171A(array, A_1);
										num2 = 29;
										continue;
									case EmfPlusRecordType.FillEllipse:
										this.\u1713(array, A_1);
										num2 = 54;
										continue;
									case EmfPlusRecordType.DrawEllipse:
										this.\u171D(array, A_1);
										num2 = 42;
										continue;
									case EmfPlusRecordType.FillPie:
										this.ᜑ(array, A_1);
										num2 = 51;
										continue;
									case EmfPlusRecordType.DrawPie:
										this.\u1718(array, A_1);
										num2 = 44;
										continue;
									case EmfPlusRecordType.DrawArc:
										this.ᜡ(array, A_1);
										num2 = 16;
										continue;
									case EmfPlusRecordType.FillRegion:
										this.ᜎ(array, A_1);
										num2 = 46;
										continue;
									case EmfPlusRecordType.FillPath:
										this.\u1712(array, A_1);
										num2 = 26;
										continue;
									case EmfPlusRecordType.DrawPath:
										this.\u1719(array, A_1);
										num2 = 53;
										continue;
									case EmfPlusRecordType.FillClosedCurve:
										this.\u1714(array, A_1);
										num2 = 33;
										continue;
									case EmfPlusRecordType.DrawClosedCurve:
										this.ᜟ(array, A_1);
										num2 = 14;
										continue;
									case EmfPlusRecordType.DrawCurve:
										this.\u171E(array, A_1);
										num2 = 0;
										continue;
									case EmfPlusRecordType.DrawBeziers:
										this.ᜠ(array, A_1);
										num2 = 61;
										continue;
									case EmfPlusRecordType.DrawImage:
										this.\u171C(array, A_1);
										num2 = 35;
										continue;
									case EmfPlusRecordType.DrawImagePoints:
										this.\u171B(array, A_1);
										num2 = 4;
										continue;
									case EmfPlusRecordType.DrawString:
										this.\u1716(array, A_1);
										num2 = 32;
										continue;
									case EmfPlusRecordType.SetRenderingOrigin:
										this.ᜁ(array);
										num2 = 13;
										continue;
									case EmfPlusRecordType.SetAntiAliasMode:
										this.ᜉ(array, A_1);
										num2 = 45;
										continue;
									case EmfPlusRecordType.SetTextRenderingHint:
										this.ᜆ(A_1);
										num2 = 20;
										continue;
									case EmfPlusRecordType.SetTextContrast:
										this.ᜇ(A_1);
										num2 = 34;
										continue;
									case EmfPlusRecordType.SetInterpolationMode:
										this.ᜃ(array, A_1);
										num2 = 21;
										continue;
									case EmfPlusRecordType.SetPixelOffsetMode:
										this.ᜁ(array, A_1);
										num2 = 11;
										continue;
									case EmfPlusRecordType.SetCompositingMode:
										this.ᜅ(array, A_1);
										num2 = 52;
										continue;
									case EmfPlusRecordType.SetCompositingQuality:
										this.ᜄ(array, A_1);
										num2 = 12;
										continue;
									case EmfPlusRecordType.Save:
										this.ᜂ(array);
										num2 = 47;
										continue;
									case EmfPlusRecordType.Restore:
										this.ᜃ(array);
										num2 = 5;
										continue;
									case EmfPlusRecordType.BeginContainer:
										this.ᜢ(array, A_1);
										num2 = 31;
										continue;
									case EmfPlusRecordType.BeginContainerNoParams:
										this.ᜉ(array);
										num2 = 3;
										continue;
									case EmfPlusRecordType.EndContainer:
										this.ᜇ(array);
										num2 = 50;
										continue;
									case EmfPlusRecordType.SetWorldTransform:
										this.ᜀ(array);
										num2 = 9;
										continue;
									case EmfPlusRecordType.ResetWorldTransform:
										this.ᜄ(array);
										num2 = 49;
										continue;
									case EmfPlusRecordType.MultiplyWorldTransform:
										this.ᜍ(array, A_1);
										num2 = 24;
										continue;
									case EmfPlusRecordType.TranslateWorldTransform:
										this.ᜀ(array, A_1);
										num2 = 27;
										continue;
									case EmfPlusRecordType.ScaleWorldTransform:
										this.ᜊ(array, A_1);
										num2 = 23;
										continue;
									case EmfPlusRecordType.RotateWorldTransform:
										this.ᜋ(array, A_1);
										num2 = 28;
										continue;
									case EmfPlusRecordType.SetPageTransform:
										num2 = 56;
										continue;
									case EmfPlusRecordType.ResetClip:
										this.ᜅ(array);
										num2 = 59;
										continue;
									case EmfPlusRecordType.SetClipRect:
										this.ᜇ(array, A_1);
										num2 = 40;
										continue;
									case EmfPlusRecordType.SetClipPath:
										this.ᜈ(array, A_1);
										num2 = 41;
										continue;
									case EmfPlusRecordType.SetClipRegion:
										this.ᜆ(array, A_1);
										num2 = 55;
										continue;
									case EmfPlusRecordType.OffsetClip:
										this.ᜆ(array);
										num2 = 19;
										continue;
									case EmfPlusRecordType.DrawDriverString:
										this.\u1715(array, A_1);
										num2 = 8;
										continue;
									default:
										num2 = 37;
										continue;
									}
									break;
								case 39:
									goto IL_021D;
								case 40:
									goto IL_07DC;
								case 41:
									goto IL_07DC;
								case 42:
									goto IL_07DC;
								case 43:
									goto IL_07DC;
								case 44:
									goto IL_07DC;
								case 45:
									goto IL_07DC;
								case 46:
									goto IL_07DC;
								case 47:
									goto IL_07DC;
								case 48:
									goto IL_07DC;
								case 49:
									goto IL_07DC;
								case 50:
									goto IL_07DC;
								case 51:
									goto IL_07DC;
								case 52:
									goto IL_07DC;
								case 53:
									goto IL_07DC;
								case 54:
									goto IL_07DC;
								case 55:
									goto IL_07DC;
								case 56:
									if (!base.ᜏ().ᜑ())
									{
										num2 = 6;
										continue;
									}
									goto IL_07DC;
								case 57:
									if (A_0 != EmfPlusRecordType.EmfHeader)
									{
										num2 = 1;
										continue;
									}
									this.ᜊ(array);
									num2 = 25;
									continue;
								case 58:
									goto IL_0245;
								case 59:
									goto IL_07DC;
								case 60:
									num2 = 38;
									continue;
								case 61:
									goto IL_07DC;
								}
								break;
								IL_021D:
								num2 = 2;
								continue;
								IL_0724:
								this.ᜂ();
								num2 = 22;
								continue;
								IL_07DC:
								num2 = 36;
							}
						}
						IL_0245:
						throw new Exception(PdfNamedAction.b("ⱽ\ue57f\ue181\ueb83\uf485\uec87ꪉ\ue28b\ue18d\ue48f늑\ue493\ue495\uf797\uea99鍊\uec9d첟\udba1蒣쾥얧\udaa9삫쮭\uddafힱ\udab3습\uddb7\udeb9", num));
						IL_07E7:
						return true;
					}
					catch
					{
						return true;
					}
					goto IL_07EC;
				case 3:
					goto IL_07EC;
				}
				break;
				IL_07EC:
				this.ᜀ(A_0, A_1, A_2, A_3, A_4);
				num2 = 2;
			}
		}
		return true;
	}

	// Token: 0x06003C4E RID: 15438 RVA: 0x00313334 File Offset: 0x00312334
	private void ᜣ(byte[] A_0, int A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0056;
			case 1:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					if (false)
					{
					}
					base.ᜏ().ᜁ(base.ᜊ());
					num = 0;
					continue;
				}
				break;
			case 2:
				base.ᜏ().ᜀ(base.ᜌ());
				goto IL_004C;
			case 4:
				return;
			case 5:
				if (base.ᜌ() != 1f)
				{
					num = 2;
					continue;
				}
				return;
			}
			if (base.ᜊ() != GraphicsUnit.Display)
			{
				num = 1;
				continue;
			}
			goto IL_0056;
			IL_004C:
			num = 4;
			continue;
			IL_0056:
			num = 5;
		}
	}

	// Token: 0x06003C4F RID: 15439 RVA: 0x00313404 File Offset: 0x00312404
	private void ᜊ(byte[] A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				float num3;
				SizeF sizeF;
				PointF pointF;
				Rectangle rectangle;
				float num4;
				float num5;
				float num6;
				PointF empty;
				float num7;
				float num8;
				SizeF sizeF2;
				switch (num2)
				{
				case 1:
					num3 = 1f;
					goto IL_0514;
				case 2:
					num4 = (sizeF.Height + pointF.Y) / (float)rectangle.Height;
					goto IL_055D;
				case 3:
					goto IL_04AF;
				case 4:
					num5 = 1f;
					goto IL_0527;
				case 5:
					if (pointF.Y >= 0f)
					{
						num2 = 11;
						continue;
					}
					goto IL_05C7;
				case 6:
					if (pointF != PointF.Empty)
					{
						if (true)
						{
						}
						num2 = 20;
						continue;
					}
					goto IL_016C;
				case 7:
					num2 = 36;
					continue;
				case 8:
					num2 = 18;
					continue;
				case 9:
					num6 = sizeF.Width / (float)rectangle.Width;
					goto IL_0570;
				case 10:
					num2 = 9;
					continue;
				case 11:
					base.ᜏ().ᜀ(empty, new SizeF(num7, num8));
					num2 = 3;
					continue;
				case 12:
					sizeF2 = rectangle.Size;
					goto IL_02E8;
				case 13:
					num6 = 1f;
					goto IL_0570;
				case 14:
					goto IL_00E4;
				case 15:
					num2 = 5;
					continue;
				case 16:
					if (sizeF.Width + pointF.Y != (float)rectangle.Height)
					{
						num2 = 34;
						continue;
					}
					num2 = 19;
					continue;
				case 17:
					num5 = sizeF.Height / (float)rectangle.Height;
					goto IL_0527;
				case 18:
					num3 = (sizeF.Width + pointF.X) / (float)rectangle.Width;
					goto IL_0514;
				case 19:
					num4 = 1f;
					goto IL_055D;
				case 20:
					rectangle.Width++;
					rectangle.Height++;
					rectangle.Location = Point.Empty;
					num2 = 37;
					continue;
				case 21:
					if (sizeF.Width != (float)rectangle.Width)
					{
						num2 = 10;
						continue;
					}
					num2 = 13;
					continue;
				case 22:
					if (!base.ᜏ().ᜟ())
					{
						num2 = 27;
						continue;
					}
					num2 = 12;
					continue;
				case 23:
					if (pointF.Y < 0f)
					{
						num2 = 33;
						continue;
					}
					goto IL_03A3;
				case 24:
					goto IL_03D2;
				case 25:
					goto IL_03A3;
				case 26:
					if (sizeF.Height + pointF.Y != (float)rectangle.Height)
					{
						num2 = 30;
						continue;
					}
					num2 = 4;
					continue;
				case 27:
					num2 = 35;
					continue;
				case 28:
					goto IL_03F8;
				case 29:
					num2 = 31;
					continue;
				case 30:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03D2;
					default:
						if (false)
						{
						}
						num2 = 17;
						continue;
					}
					break;
				case 31:
					if (sizeF.Width + pointF.X != (float)rectangle.Width)
					{
						num2 = 8;
						continue;
					}
					num2 = 1;
					continue;
				case 32:
					if (pointF.X >= 0f)
					{
						num2 = 15;
						continue;
					}
					goto IL_05C7;
				case 33:
					num2 = 16;
					continue;
				case 34:
					num2 = 2;
					continue;
				case 35:
					sizeF2 = base.ᜏ().\u171E().Size;
					goto IL_02E8;
				case 36:
					if (pointF.X < 0f)
					{
						num2 = 29;
						continue;
					}
					goto IL_03F8;
				case 37:
					goto IL_016C;
				case 38:
					if (pointF != PointF.Empty)
					{
						num2 = 7;
						continue;
					}
					goto IL_01CD;
				}
				if (A_0 == null)
				{
					num2 = 14;
					continue;
				}
				int num9 = sprἈ.ᜂ;
				int num10 = 0;
				rectangle = this.ᜀ(A_0, ref num10);
				this.ᜀ(A_0, ref num10);
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				BitConverter.ToInt32(A_0, num10);
				num10 += num9;
				pointF = rectangle.Location;
				num2 = 6;
				continue;
				IL_016C:
				new GraphicsPath();
				num2 = 22;
				continue;
				IL_01CD:
				num2 = 32;
				continue;
				IL_03D2:
				goto IL_01CD;
				IL_02E8:
				sizeF = sizeF2;
				num2 = 21;
				continue;
				IL_03A3:
				empty = new PointF(-pointF.X + 2f, -pointF.Y + 2f);
				num2 = 24;
				continue;
				IL_03F8:
				num2 = 23;
				continue;
				IL_0514:
				num7 = num3;
				num2 = 28;
				continue;
				IL_0527:
				num8 = num5;
				empty = PointF.Empty;
				num2 = 38;
				continue;
				IL_055D:
				num8 = num4;
				num2 = 25;
				continue;
				IL_0570:
				num7 = num6;
				num2 = 26;
			}
			IL_00E4:
			throw new ArgumentNullException(PdfNamedAction.b("᭾\ue080\uf782\ue484", num));
			IL_04AF:
			IL_05C7:
			this.ᜃ();
			return;
		}
		}
	}

	// Token: 0x06003C50 RID: 15440 RVA: 0x003139E0 File Offset: 0x003129E0
	private new void ᜃ()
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
		base.ᜏ().\u1717();
	}

	// Token: 0x06003C51 RID: 15441 RVA: 0x00313A28 File Offset: 0x00312A28
	private new void ᜂ()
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
		base.ᜏ().\u1714();
	}

	// Token: 0x06003C52 RID: 15442 RVA: 0x00313A70 File Offset: 0x00312A70
	private void ᜢ(byte[] A_0, int A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (A_0 == null)
					{
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004E;
					default:
						goto IL_009B;
					}
					break;
				case 3:
					goto IL_0082;
				}
				goto IL_0039;
				IL_004E:
				num2 = 0;
				continue;
				IL_0039:
				if (true)
				{
				}
				if (base.ᜏ().ᜟ())
				{
					goto IL_004E;
				}
				num2 = 1;
			}
			return;
			IL_0082:
			throw new ArgumentNullException(PdfNamedAction.b("\uef8a\uec8cﮎ\uf090", num));
			IL_009B:
			if (false)
			{
			}
			int num3 = 0;
			int num4 = sprἈ.ᜄ;
			RectangleF rectangleF = this.ᜅ(A_0, ref num3, num4);
			RectangleF rectangleF2 = this.ᜅ(A_0, ref num3, num4);
			GraphicsContainer graphicsContainer = base.ᜏ().ᜀ(rectangleF, rectangleF2, (GraphicsUnit)A_1);
			this.ᜂ(A_0, ref num3);
			this.ᜄ().ᜁ(num3, graphicsContainer);
			return;
		}
		}
	}

	// Token: 0x06003C53 RID: 15443 RVA: 0x00313B74 File Offset: 0x00312B74
	private void ᜉ(byte[] A_0)
	{
		int num = 14;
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
				GraphicsContainer graphicsContainer = base.ᜏ().\u1719();
				int num2 = 0;
				int num3 = this.ᜂ(A_0, ref num2);
				this.ᜄ().ᜁ(num3, graphicsContainer);
				return;
			}
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue88b\uef8d\ue48f\uf391", num));
	}

	// Token: 0x06003C54 RID: 15444 RVA: 0x00313BF8 File Offset: 0x00312BF8
	private void ᜈ(byte[] A_0)
	{
		int num = 6;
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
			{
				if (false)
				{
				}
				int num2 = 0;
				Color color = this.ᜁ(A_0, ref num2);
				base.ᜏ().ᜀ(color);
				return;
			}
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue083\ue785ﲇ\ueb89", num));
	}

	// Token: 0x06003C55 RID: 15445 RVA: 0x00313C70 File Offset: 0x00312C70
	private void ᜡ(byte[] A_0, int A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				Pen pen;
				switch (num2)
				{
				case 0:
					goto IL_0049;
				case 1:
					if (pen == null)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0056;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 2:
					return;
				case 4:
					goto IL_0056;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				pen = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Pen;
				num2 = 1;
				continue;
				IL_0056:
				int num3 = sprἈ.ᜄ;
				int num4 = 0;
				float num5 = base.ᜀ(A_0, num4, num3);
				num4 += num3;
				float num6 = base.ᜀ(A_0, num4, num3);
				num4 += num3;
				num3 = this.ᜅ(A_1);
				RectangleF rectangleF = this.ᜅ(A_0, ref num4, num3);
				base.ᜏ().ᜁ(pen, rectangleF, num5, num6);
				num2 = 2;
			}
			IL_0049:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue782\ue484\uf386\ue888", num));
		}
		}
	}

	// Token: 0x06003C56 RID: 15446 RVA: 0x00313DA0 File Offset: 0x00312DA0
	private void ᜠ(byte[] A_0, int A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				Pen pen;
				switch (num2)
				{
				case 0:
					if (pen == null)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0056;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 1:
					goto IL_0051;
				case 3:
					goto IL_0056;
				case 4:
					return;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				pen = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Pen;
				num2 = 0;
				continue;
				IL_0056:
				int num3 = 0;
				int num4 = sprἈ.ᜂ;
				int num5 = BitConverter.ToInt32(A_0, num3);
				num3 += num4;
				num4 = this.ᜅ(A_1);
				PointF[] array = this.ᜀ(A_0, ref num3, num5, num4);
				base.ᜏ().ᜂ(pen, array);
				num2 = 4;
			}
			IL_0051:
			throw new ArgumentNullException(PdfNamedAction.b("\u1a7d\ue17f\uf681\ue583", num));
		}
		}
	}

	// Token: 0x06003C57 RID: 15447 RVA: 0x00313EB8 File Offset: 0x00312EB8
	private void ᜟ(byte[] A_0, int A_1)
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
		Pen pen = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Pen;
		int num = 0;
		float num2 = base.ᜀ(A_0, num, sprἈ.ᜂ);
		num += sprἈ.ᜂ;
		int num3 = BitConverter.ToInt32(A_0, num);
		num += sprἈ.ᜂ;
		PointF[] array = this.ᜀ(A_0, ref num, num3, this.ᜅ(A_1));
		PdfFillMode pdfFillMode = PdfFillMode.Winding;
		base.ᜏ().ᜀ(pen, array, num2, pdfFillMode);
	}

	// Token: 0x06003C58 RID: 15448 RVA: 0x00313F5C File Offset: 0x00312F5C
	private void \u171E(byte[] A_0, int A_1)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			Pen pen;
			float num4;
			float num5;
			PointF[] array;
			PointF[] array2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004E;
				case 1:
					if (this.ᜋ == null)
					{
						goto IL_0154;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004E;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 3:
					goto IL_0049;
				case 4:
					goto IL_006C;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				pen = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Pen;
				int num3 = 0;
				num4 = base.ᜀ(A_0, num3, sprἈ.ᜂ);
				num3 += sprἈ.ᜂ;
				num5 = base.ᜀ(A_0, num3, sprἈ.ᜂ);
				num3 += sprἈ.ᜂ;
				base.ᜀ(A_0, num3, sprἈ.ᜂ);
				num3 += sprἈ.ᜂ;
				int num6 = BitConverter.ToInt32(A_0, num3);
				num3 += sprἈ.ᜂ;
				array = this.ᜀ(A_0, ref num3, num6, this.ᜅ(A_1));
				array2 = null;
				num2 = 1;
				continue;
				IL_004E:
				array2 = this.ᜋ.PathPoints;
				if (true)
				{
				}
				num2 = 4;
			}
			IL_0049:
			throw new ArgumentNullException(PdfNamedAction.b("\uf590\uf292\ue194\uf696", num));
			IL_006C:
			IL_0154:
			base.ᜏ().ᜀ(pen, array, array2, (int)num5, 1, num4);
			return;
		}
		}
	}

	// Token: 0x06003C59 RID: 15449 RVA: 0x003140D4 File Offset: 0x003130D4
	private void \u171D(byte[] A_0, int A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 4;
			for (;;)
			{
				Pen pen;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_0053;
				case 2:
					if (pen == null)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0053;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					goto IL_0051;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				pen = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Pen;
				num2 = 2;
				continue;
				IL_0053:
				int num3 = 0;
				int num4 = this.ᜅ(A_1);
				RectangleF rectangleF = this.ᜅ(A_0, ref num3, num4);
				base.ᜏ().ᜀ(pen, rectangleF);
				num2 = 0;
			}
			IL_0051:
			throw new ArgumentNullException(PdfNamedAction.b("\ue98c\uee8e\ue590\uf292", num));
		}
		}
	}

	// Token: 0x06003C5A RID: 15450 RVA: 0x003141D0 File Offset: 0x003131D0
	private void \u171C(byte[] A_0, int A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			Image image;
			MemoryStream memoryStream;
			RectangleF rectangleF;
			RectangleF rectangleF2;
			GraphicsUnit graphicsUnit;
			for (;;)
			{
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
					if (image != null)
					{
						num2 = 5;
						continue;
					}
					return;
				case 1:
				{
					int num3;
					this.ᜄ().ᜄ(num3);
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				case 2:
					if (memoryStream != null)
					{
						num2 = 7;
						continue;
					}
					base.ᜏ().ᜀ(image, rectangleF, rectangleF2, graphicsUnit);
					num2 = 8;
					continue;
				case 3:
					goto IL_008F;
				case 4:
					goto IL_0071;
				case 5:
				{
					num4 = 0;
					num5 = sprἈ.ᜂ;
					int num3 = BitConverter.ToInt32(A_0, num4);
					num2 = 6;
					continue;
				}
				case 6:
				{
					int num3;
					if (num3 >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_008F;
				}
				case 7:
					goto IL_008A;
				case 8:
					return;
				case 9:
					this.ᜀ(image, out memoryStream);
					num2 = 4;
					continue;
				case 11:
					if (image is Bitmap)
					{
						num2 = 9;
						continue;
					}
					goto IL_0071;
				case 12:
					goto IL_006C;
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					image = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Image;
					num2 = 0;
					continue;
				}
				IL_0071:
				num2 = 2;
				continue;
				IL_008F:
				num4 += num5;
				int num6 = BitConverter.ToInt32(A_0, num4);
				graphicsUnit = (GraphicsUnit)num6;
				num4 += num5;
				num5 = sprἈ.ᜄ;
				rectangleF2 = this.ᜅ(A_0, ref num4, num5);
				num5 = this.ᜅ(A_1);
				rectangleF = this.ᜅ(A_0, ref num4, num5);
				memoryStream = null;
				num2 = 11;
			}
			IL_006C:
			throw new ArgumentNullException(PdfNamedAction.b("\ued88\uea8a歷\uee8e", num));
			IL_008A:
			image = Image.FromStream(memoryStream);
			base.ᜏ().ᜀ(image, rectangleF, rectangleF2, graphicsUnit);
			memoryStream.Dispose();
			return;
		}
		}
	}

	// Token: 0x06003C5B RID: 15451 RVA: 0x003143F8 File Offset: 0x003133F8
	private void \u171B(byte[] A_0, int A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			MemoryStream memoryStream;
			Image image;
			PointF[] array;
			RectangleF rectangleF;
			GraphicsUnit graphicsUnit;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					if (memoryStream != null)
					{
						num2 = 2;
						continue;
					}
					base.ᜏ().ᜀ(image, array, rectangleF, graphicsUnit);
					num2 = 1;
					continue;
				case 1:
					return;
				case 2:
					goto IL_008A;
				case 4:
					if (image != null)
					{
						num2 = 6;
						continue;
					}
					return;
				case 5:
					if (true)
					{
					}
					if (image is Bitmap)
					{
						num2 = 11;
						continue;
					}
					goto IL_0071;
				case 6:
				{
					num3 = 0;
					num4 = sprἈ.ᜂ;
					int num5 = BitConverter.ToInt32(A_0, num3);
					num3 += num4;
					num2 = 12;
					continue;
				}
				case 7:
					goto IL_008F;
				case 8:
				{
					int num5;
					this.ᜄ().ᜄ(num5);
					num2 = 7;
					continue;
				}
				case 9:
					goto IL_0071;
				case 10:
					goto IL_006C;
				case 11:
					this.ᜀ(image, out memoryStream);
					num2 = 9;
					continue;
				case 12:
				{
					int num5;
					if (num5 >= 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_008F;
				}
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					image = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Image;
					num2 = 4;
					continue;
				}
				IL_0071:
				num2 = 0;
				continue;
				IL_008F:
				int num6 = BitConverter.ToInt32(A_0, num3);
				num3 += num4;
				graphicsUnit = (GraphicsUnit)num6;
				num4 = sprἈ.ᜄ;
				rectangleF = this.ᜅ(A_0, ref num3, num4);
				int num7 = BitConverter.ToInt32(A_0, num3);
				num3 += num4;
				num4 = this.ᜅ(A_1);
				array = this.ᜀ(A_0, ref num3, num7, num4);
				memoryStream = null;
				num2 = 5;
			}
			IL_006C:
			throw new ArgumentNullException(PdfNamedAction.b("\ued88\uea8a歷\uee8e", num));
			IL_008A:
			image = Image.FromStream(memoryStream);
			base.ᜏ().ᜀ(image, array, rectangleF, graphicsUnit);
			memoryStream.Dispose();
			return;
		}
		}
	}

	// Token: 0x06003C5C RID: 15452 RVA: 0x00314634 File Offset: 0x00313634
	private void \u171A(byte[] A_0, int A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				Pen pen;
				switch (num2)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A8;
					default:
						goto IL_0069;
					}
					break;
				case 2:
					if (pen != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_00FF;
				case 3:
					goto IL_00B4;
				case 4:
				{
					int num3 = 0;
					int num4 = sprἈ.ᜂ;
					int num5 = BitConverter.ToInt32(A_0, num3);
					num3 += num4;
					num4 = this.ᜅ(A_1);
					PointF[] array = this.ᜀ(A_0, ref num3, num5, num4);
					base.ᜏ().ᜀ(pen, array);
					goto IL_00A8;
				}
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				pen = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Pen;
				num2 = 2;
				continue;
				IL_00A8:
				num2 = 3;
			}
			IL_0069:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uea8d\uf18f\ue691\uf593", num));
			IL_00B4:
			IL_00FF:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06003C5D RID: 15453 RVA: 0x00314748 File Offset: 0x00313748
	private void \u1719(byte[] A_0, int A_1)
	{
		int num = 10;
		for (;;)
		{
			IL_0009:
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
				{
					Pen pen;
					GraphicsPath graphicsPath;
					base.ᜏ().ᜀ(pen, graphicsPath);
					num2 = 4;
					continue;
				}
				case 2:
				{
					GraphicsPath graphicsPath;
					if (graphicsPath != null)
					{
						num2 = 1;
						continue;
					}
					return;
				}
				case 3:
					num2 = 2;
					continue;
				case 4:
					return;
				case 5:
				{
					Pen pen;
					if (pen != null)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				case 6:
					goto IL_0048;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 6;
				}
				else
				{
					int num3 = BitConverter.ToInt32(A_0, 0);
					Pen pen = this.ᜄ().ᜄ(num3) as Pen;
					GraphicsPath graphicsPath = this.ᜄ().ᜄ(this.ᜂ(A_1)) as GraphicsPath;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 5;
						break;
					}
				}
			}
		}
		IL_0048:
		throw new ArgumentNullException(PdfNamedAction.b("\uec87\ueb89\uf88b\uef8d", num));
	}

	// Token: 0x06003C5E RID: 15454 RVA: 0x00314864 File Offset: 0x00313864
	private void \u1718(byte[] A_0, int A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				Pen pen;
				switch (num2)
				{
				case 1:
				{
					int num3 = 0;
					int num4 = sprἈ.ᜄ;
					float num5 = base.ᜀ(A_0, num3, num4);
					num3 += num4;
					float num6 = base.ᜀ(A_0, num3, num4);
					num3 += num4;
					num4 = this.ᜅ(A_1);
					RectangleF rectangleF = this.ᜅ(A_0, ref num3, num4);
					base.ᜏ().ᜀ(pen, rectangleF, num5, num6);
					goto IL_00C1;
				}
				case 2:
					if (pen != null)
					{
						num2 = 1;
						continue;
					}
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C1;
					default:
						goto IL_006C;
					}
					break;
				case 4:
					goto IL_00CD;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				pen = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Pen;
				num2 = 2;
				continue;
				IL_00C1:
				num2 = 4;
			}
			IL_006C:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue681\ue583\uf285\ue987", num));
			IL_00CD:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06003C5F RID: 15455 RVA: 0x00314994 File Offset: 0x00313994
	private void \u1717(byte[] A_0, int A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				Pen pen;
				switch (num2)
				{
				case 0:
					goto IL_005E;
				case 1:
					if (pen != null)
					{
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					return;
				case 2:
					goto IL_005E;
				case 3:
					return;
				case 4:
					for (;;)
					{
						RectangleF[] array;
						base.ᜏ().ᜀ(pen, array);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						break;
					}
					IL_00F1:
					if (false)
					{
					}
					num2 = 3;
					continue;
					goto IL_00F1;
				case 5:
					goto IL_005C;
				case 7:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num2 = 4;
						continue;
					}
					int num5;
					int num6;
					RectangleF rectangleF = this.ᜅ(A_0, ref num5, num6);
					RectangleF[] array;
					array[num3] = rectangleF;
					num3++;
					num2 = 0;
					continue;
				}
				case 8:
				{
					int num5 = 0;
					int num6 = sprἈ.ᜂ;
					int num4 = BitConverter.ToInt32(A_0, num5);
					num5 += num6;
					num6 = this.ᜅ(A_1);
					RectangleF[] array = new RectangleF[num4];
					int num3 = 0;
					num2 = 2;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				pen = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Pen;
				num2 = 1;
				continue;
				IL_005E:
				num2 = 7;
			}
			IL_005C:
			throw new ArgumentNullException(PdfNamedAction.b("\uf48f\uf391\ue093\uf795", num));
		}
		}
	}

	// Token: 0x06003C60 RID: 15456 RVA: 0x00314B1C File Offset: 0x00313B1C
	private void \u1716(byte[] A_0, int A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			string text;
			Font font;
			RectangleF rectangleF;
			StringFormat stringFormat;
			Brush brush;
			for (;;)
			{
				bool flag;
				Bitmap bitmap;
				int num5;
				StringFormat stringFormat2;
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					if (!flag)
					{
						num2 = 15;
						continue;
					}
					GraphicsPath graphicsPath = new GraphicsPath();
					graphicsPath.AddString(text, font.FontFamily, (int)font.Style, font.Size, rectangleF, stringFormat);
					base.ᜏ().ᜀ(brush, graphicsPath);
					graphicsPath.Dispose();
					num2 = 0;
					continue;
				}
				case 2:
					goto IL_0274;
				case 3:
					goto IL_045C;
				case 4:
					if (this.ᜀ(rectangleF))
					{
						num2 = 2;
						continue;
					}
					goto IL_022F;
				case 5:
					try
					{
						for (;;)
						{
							Graphics graphics = Graphics.FromImage(bitmap);
							SizeF sizeF = graphics.MeasureString(text, font);
							SizeF sizeF2 = new PdfTrueTypeFont(font).MeasureString(text);
							float num3 = sizeF.Height - (float)font.Height;
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_01AD;
								case 1:
									goto IL_0174;
								case 2:
									if (sizeF.Height - num3 <= sizeF2.Height)
									{
										num2 = 4;
										continue;
									}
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
										float num4 = font.Size + 0.5f;
										font = new Font(font.Name, num4, font.Style);
										sizeF2 = new PdfTrueTypeFont(font).MeasureString(text);
										break;
									}
									}
									num2 = 1;
									continue;
								case 3:
									goto IL_0174;
								case 4:
									num2 = 0;
									continue;
								}
								break;
								IL_0174:
								num2 = 2;
							}
						}
						IL_01AD:
						goto IL_036C;
					}
					finally
					{
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)bitmap).Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_01EF;
							}
							if (bitmap == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_01EF:;
					}
					goto IL_01F2;
				case 6:
					if (rectangleF.Height == 0f)
					{
						num2 = 25;
						continue;
					}
					goto IL_036C;
				case 7:
					if (num5 < 0)
					{
						num2 = 27;
						continue;
					}
					num2 = 14;
					continue;
				case 8:
					if (stringFormat != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_022F;
				case 9:
					goto IL_02DD;
				case 10:
					goto IL_00B7;
				case 11:
					try
					{
						new PdfTrueTypeFont(font);
						goto IL_0307;
					}
					finally
					{
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_042B;
							case 2:
								if (font.Name.ToLower().Equals(PdfNamedAction.b("\ue08c\ue68e\uf290\ue192杖\ue496\uf698ﶚ\ue99c뾞튠슢쮤풦覨\ud8aa좬\uddae\ud8b0햲", num)))
								{
									num2 = 4;
									continue;
								}
								goto IL_045B;
							case 3:
								font = new Font(PdfNamedAction.b("\ud98c\ue68eﲐ\uf692\ue694랖힘ﺚ\uea9c뾞\uf3a0첢좤욦잨", num), font.Size, font.Style);
								num2 = 5;
								continue;
							case 4:
								font = new Font(PdfNamedAction.b("첌ﶎ\uf890\uf292璉랖처\uf59a\uf49cﲞ캠잢삤螦\ue4a8\uf8aa", num), font.Size, font.Style);
								num2 = 1;
								continue;
							case 5:
								goto IL_0459;
							}
							if ((stringFormat.FormatFlags & StringFormatFlags.DirectionRightToLeft) != (StringFormatFlags)0)
							{
								num2 = 3;
							}
							else
							{
								num2 = 2;
							}
						}
						IL_042B:
						IL_0459:
						IL_045B:;
					}
					goto IL_045C;
					IL_0307:
					flag = this.ᜀ(text);
					num2 = 9;
					continue;
				case 13:
					stringFormat2 = null;
					goto IL_04AD;
				case 14:
					stringFormat2 = this.ᜄ().ᜄ(num5) as StringFormat;
					goto IL_04AD;
				case 15:
					num2 = 8;
					continue;
				case 16:
					if (sprᡧ.ᜄ(text))
					{
						num2 = 11;
						continue;
					}
					goto IL_02DD;
				case 17:
					if (font != null)
					{
						num2 = 22;
						continue;
					}
					goto IL_022F;
				case 18:
					if (font != null)
					{
						num2 = 21;
						continue;
					}
					return;
				case 19:
					if (this.ᜀ(rectangleF))
					{
						num2 = 23;
						continue;
					}
					return;
				case 20:
					if (rectangleF.Width == 0f)
					{
						num2 = 24;
						continue;
					}
					goto IL_036C;
				case 21:
					num2 = 19;
					continue;
				case 22:
					num2 = 4;
					continue;
				case 23:
					num2 = 20;
					continue;
				case 24:
					num2 = 6;
					continue;
				case 25:
					num2 = 28;
					continue;
				case 26:
					goto IL_01F2;
				case 27:
					num2 = 13;
					continue;
				case 28:
					if (font.Name.ToLower().Equals(PdfNamedAction.b("\ue08c\ue68e\uf290\ue192杖\ue496\uf698ﶚ\ue99c뾞튠슢쮤풦覨\ud8aa좬\uddae\ud8b0햲", num)))
					{
						num2 = 26;
						continue;
					}
					goto IL_036C;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				int num6 = 0;
				int num7 = sprἈ.ᜄ;
				flag = false;
				font = this.ᜄ().ᜂ(this.ᜂ(A_1));
				brush = this.ᜀ(A_0, ref num6, A_1);
				num5 = BitConverter.ToInt32(A_0, num6);
				num6 += sprἈ.ᜂ;
				num2 = 7;
				continue;
				IL_01F2:
				bitmap = new Bitmap(1, 1);
				num2 = 5;
				continue;
				IL_022F:
				num2 = 18;
				continue;
				IL_02DD:
				num2 = 1;
				continue;
				IL_045C:
				num2 = 17;
				continue;
				IL_04AD:
				stringFormat = stringFormat2;
				int num8 = BitConverter.ToInt32(A_0, num6);
				num6 += sprἈ.ᜂ;
				rectangleF = this.ᜅ(A_0, ref num6, num7);
				char[] chars = Encoding.Unicode.GetChars(A_0, num6, num8 * 2);
				text = new string(chars);
				num2 = 16;
			}
			IL_00B7:
			throw new ArgumentNullException(PdfNamedAction.b("\ue98c\uee8e\ue590\uf292", num));
			IL_0274:
			base.ᜏ().ᜀ(text, font, brush, rectangleF, stringFormat);
			return;
			IL_036C:
			base.ᜏ().ᜀ(text, font, brush, rectangleF);
			return;
		}
		}
	}

	// Token: 0x06003C61 RID: 15457 RVA: 0x00315140 File Offset: 0x00314140
	private void \u1715(byte[] A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					Font font = this.ᜄ().ᜂ(this.ᜂ(A_1));
					int num = 0;
					int num2 = sprἈ.ᜄ;
					Brush brush = this.ᜀ(A_0, ref num, A_1);
					BitConverter.ToInt32(A_0, num);
					num += sprἈ.ᜂ;
					BitConverter.ToInt32(A_0, num);
					num += sprἈ.ᜂ;
					int num3 = BitConverter.ToInt32(A_0, num);
					num += sprἈ.ᜂ;
					char[] chars = Encoding.Unicode.GetChars(A_0, num, num3 * 2);
					new string(chars);
					num += num3 * 2;
					PointF pointF = default(PointF);
					char[] array = chars;
					int num4 = 0;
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
						int num5 = 3;
						for (;;)
						{
							switch (num5)
							{
							case 0:
								goto IL_00D8;
							case 1:
								return;
							case 2:
							{
								if (num4 >= array.Length)
								{
									num5 = 1;
									continue;
								}
								if (true)
								{
								}
								char c = array[num4];
								pointF = this.ᜆ(A_0, ref num, num2);
								RectangleF rectangleF = new RectangleF(pointF.X, pointF.Y - font.SizeInPoints, 0f, 0f);
								base.ᜏ().ᜀ(c.ToString(), font, brush, rectangleF);
								num4++;
								num5 = 0;
								continue;
							}
							case 3:
								goto IL_00D8;
							}
							break;
							IL_00D8:
							num5 = 2;
						}
						break;
					}
					}
				}
			}
			return;
		}
	}

	// Token: 0x06003C62 RID: 15458 RVA: 0x003152C0 File Offset: 0x003142C0
	private void ᜇ(byte[] A_0)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0090;
			case 1:
				goto IL_008D;
			case 2:
				return;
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
				if (base.ᜏ().ᜟ())
				{
					num2 = 2;
				}
				else
				{
					num2 = 0;
				}
				break;
			}
		}
		return;
		IL_008D:
		throw new ArgumentNullException(PdfNamedAction.b("\ue681\ue583\uf285\ue987", num));
		IL_0090:
		if (true)
		{
		}
		int num3 = BitConverter.ToInt32(A_0, 0);
		GraphicsContainer graphicsContainer = this.ᜄ().ᜃ(num3) as GraphicsContainer;
		base.ᜏ().ᜀ(graphicsContainer);
	}

	// Token: 0x06003C63 RID: 15459 RVA: 0x0031538C File Offset: 0x0031438C
	private void \u1714(byte[] A_0, int A_1)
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
		FillMode fillMode = this.ᜀ(A_1);
		int num = 0;
		Brush brush = this.ᜀ(A_0, ref num, A_1);
		float num2 = base.ᜀ(A_0, num, sprἈ.ᜄ);
		int num3 = BitConverter.ToInt32(A_0, num);
		num += sprἈ.ᜂ;
		int num4 = this.ᜅ(A_1);
		PointF[] array = this.ᜀ(A_0, ref num, num3, num4);
		base.ᜏ().ᜀ(brush, array, fillMode, num2);
	}

	// Token: 0x06003C64 RID: 15460 RVA: 0x00315424 File Offset: 0x00314424
	private void \u1713(byte[] A_0, int A_1)
	{
		int num = 5;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0050;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue782\ue484\uf386\ue888", num));
		}
		IL_0050:
		int num2 = 0;
		Brush brush = this.ᜀ(A_0, ref num2, A_1);
		int num3 = this.ᜅ(A_1);
		RectangleF rectangleF = this.ᜅ(A_0, ref num2, num3);
		base.ᜏ().ᜀ(brush, rectangleF);
	}

	// Token: 0x06003C65 RID: 15461 RVA: 0x003154B0 File Offset: 0x003144B0
	private void \u1712(byte[] A_0, int A_1)
	{
		int num = 9;
		int num2 = 2;
		for (;;)
		{
			Brush brush;
			GraphicsPath graphicsPath;
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0051;
				default:
					goto IL_00A9;
				}
				break;
			case 1:
				if (true)
				{
				}
				base.ᜏ().ᜀ(brush, graphicsPath);
				num2 = 4;
				continue;
			case 3:
				if (graphicsPath != null)
				{
					num2 = 1;
					continue;
				}
				return;
			case 4:
				goto IL_004F;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_0051:
			graphicsPath = this.ᜄ().ᜄ(this.ᜂ(A_1)) as GraphicsPath;
			int num3 = 0;
			brush = this.ᜀ(A_0, ref num3, A_1);
			num2 = 3;
		}
		IL_004F:
		return;
		IL_00A9:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue386\ue888ﾊ\uec8c", num));
	}

	// Token: 0x06003C66 RID: 15462 RVA: 0x0031558C File Offset: 0x0031458C
	private void ᜑ(byte[] A_0, int A_1)
	{
		int num = 11;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0050;
		}
		if (false)
		{
		}
		if (A_0 == null)
		{
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ued88\uea8a歷\uee8e", num));
		}
		IL_0050:
		int num2 = 0;
		Brush brush = this.ᜀ(A_0, ref num2, A_1);
		int num3 = sprἈ.ᜄ;
		float num4 = base.ᜀ(A_0, num2, num3);
		num2 += num3;
		float num5 = base.ᜀ(A_0, num2, num3);
		num2 += num3;
		num3 = this.ᜅ(A_1);
		RectangleF rectangleF = this.ᜅ(A_0, ref num2, num3);
		base.ᜏ().ᜀ(brush, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height, num4, num5);
	}

	// Token: 0x06003C67 RID: 15463 RVA: 0x00315658 File Offset: 0x00314658
	private void ᜐ(byte[] A_0, int A_1)
	{
		int num = 0;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0050;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\u1a7d\ue17f\uf681\ue583", num));
		}
		IL_0050:
		int num2 = 0;
		Brush brush = this.ᜀ(A_0, ref num2, A_1);
		int num3 = sprἈ.ᜂ;
		int num4 = BitConverter.ToInt32(A_0, num2);
		num2 += num3;
		num3 = this.ᜅ(A_1);
		this.ᜀ(A_1);
		PointF[] array = this.ᜀ(A_0, ref num2, num4, num3);
		base.ᜏ().ᜀ(brush, array);
	}

	// Token: 0x06003C68 RID: 15464 RVA: 0x00315700 File Offset: 0x00314700
	private void ᜏ(byte[] A_0, int A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 5;
			RectangleF[] array;
			Brush brush;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				int num6;
				switch (num2)
				{
				case 0:
					goto IL_00E2;
				case 1:
					goto IL_005F;
				case 2:
					goto IL_011E;
				case 3:
					goto IL_00E2;
				case 4:
				{
					if (num3 >= num4)
					{
						num2 = 2;
						continue;
					}
					RectangleF rectangleF = this.ᜅ(A_0, ref num5, num6);
					array[num3] = rectangleF;
					num3++;
					num2 = 3;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num5 = 0;
				brush = this.ᜀ(A_0, ref num5, A_1);
				num6 = sprἈ.ᜂ;
				num4 = BitConverter.ToInt32(A_0, num5);
				num5 += num6;
				num6 = this.ᜅ(A_1);
				array = new RectangleF[num4];
				num3 = 0;
				num2 = 0;
				continue;
				IL_00E2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0120;
				default:
					if (false)
					{
					}
					num2 = 4;
					break;
				}
			}
			IL_005F:
			throw new ArgumentNullException(PdfNamedAction.b("\ued88\uea8a歷\uee8e", num));
			IL_011E:
			IL_0120:
			base.ᜏ().ᜀ(brush, array);
			return;
		}
		}
	}

	// Token: 0x06003C69 RID: 15465 RVA: 0x0031583C File Offset: 0x0031483C
	private void ᜎ(byte[] A_0, int A_1)
	{
		int num = 16;
		int num2 = 1;
		for (;;)
		{
			Brush brush;
			Region region;
			switch (num2)
			{
			case 0:
				base.ᜏ().ᜀ(brush, region);
				num2 = 4;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0051;
				default:
					goto IL_00A9;
				}
				break;
			case 3:
				if (true)
				{
				}
				if (region != null)
				{
					num2 = 0;
					continue;
				}
				return;
			case 4:
				goto IL_004F;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_0051:
			int num3 = 0;
			brush = this.ᜀ(A_0, ref num3, A_1);
			region = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Region;
			num2 = 3;
		}
		IL_004F:
		return;
		IL_00A9:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uea8d\uf18f\ue691\uf593", num));
	}

	// Token: 0x06003C6A RID: 15466 RVA: 0x00315918 File Offset: 0x00314918
	private void ᜍ(byte[] A_0, int A_1)
	{
		int num = 16;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0050;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uea8d\uf18f\ue691\uf593", num));
		}
		IL_0050:
		int num2 = 0;
		int num3 = sprἈ.ᜄ;
		Matrix matrix = this.ᜄ(A_0, ref num2, num3);
		MatrixOrder matrixOrder = this.ᜃ(A_1);
		base.ᜏ().ᜀ(matrix, matrixOrder);
	}

	// Token: 0x06003C6B RID: 15467 RVA: 0x003159A0 File Offset: 0x003149A0
	private void ᜌ(byte[] A_0, int A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			for (;;)
			{
				object obj;
				ObjectType objectType;
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					num2 = 19;
					continue;
				case 1:
					if (obj != null)
					{
						num2 = 10;
						continue;
					}
					return;
				case 2:
					if (objectType != ObjectType.Font)
					{
						num2 = 24;
						continue;
					}
					obj = this.ᜋ(A_0, ref num3);
					num2 = 7;
					continue;
				case 3:
					goto IL_0191;
				case 4:
					num2 = 32;
					continue;
				case 5:
					goto IL_0191;
				case 6:
					return;
				case 7:
					goto IL_0191;
				case 8:
					num2 = 5;
					continue;
				case 9:
					goto IL_0191;
				case 10:
					this.ᜄ().ᜀ(num4, obj);
					num2 = 6;
					continue;
				case 11:
					goto IL_0191;
				case 12:
					goto IL_0191;
				case 13:
					goto IL_00C2;
				case 14:
					num2 = 30;
					continue;
				case 15:
					if (objectType != ObjectType.Pen)
					{
						num2 = 23;
						continue;
					}
					obj = this.ᜏ(A_0, ref num3);
					num2 = 3;
					continue;
				case 17:
					num2 = 11;
					continue;
				case 18:
					num2 = 9;
					continue;
				case 19:
					if (objectType != ObjectType.Image)
					{
						num2 = 8;
						continue;
					}
					obj = this.ᜎ(A_0, ref num3);
					num2 = 29;
					continue;
				case 20:
					if (objectType <= ObjectType.Image)
					{
						num2 = 4;
						continue;
					}
					num2 = 2;
					continue;
				case 21:
					if (objectType != ObjectType.StringFormat)
					{
						num2 = 18;
						continue;
					}
					obj = this.ᜊ(A_0, ref num3);
					num2 = 12;
					continue;
				case 22:
					if (objectType != ObjectType.Path)
					{
						num2 = 17;
						continue;
					}
					obj = this.ᜍ(A_0, ref num3);
					num2 = 27;
					continue;
				case 23:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 22;
						continue;
					}
					break;
				case 24:
					num2 = 21;
					continue;
				case 25:
					if (true)
					{
					}
					goto IL_0191;
				case 26:
					if (objectType <= ObjectType.Path)
					{
						num2 = 14;
						continue;
					}
					num2 = 20;
					continue;
				case 27:
					goto IL_0191;
				case 28:
					num2 = 15;
					continue;
				case 29:
					goto IL_0191;
				case 30:
					if (objectType != ObjectType.Brush)
					{
						num2 = 28;
						continue;
					}
					obj = this.ᜉ(A_0, ref num3);
					num2 = 25;
					continue;
				case 31:
					goto IL_0191;
				case 32:
					if (objectType != ObjectType.Region)
					{
						num2 = 0;
						continue;
					}
					obj = this.ᜌ(A_0, ref num3);
					num2 = 31;
					continue;
				}
				IL_00B0:
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				int num5 = A_1 & 65280;
				ObjectType objectType2 = (ObjectType)num5;
				num4 = this.ᜂ(A_1);
				num3 = 0;
				obj = null;
				objectType = objectType2;
				num2 = 26;
				continue;
				goto IL_00B0;
				IL_0191:
				num2 = 1;
			}
			IL_00C2:
			throw new ArgumentNullException(PdfNamedAction.b("\ue285\ue987ﺉ\ued8b", num));
		}
		}
	}

	// Token: 0x06003C6C RID: 15468 RVA: 0x00315D68 File Offset: 0x00314D68
	private void ᜆ(byte[] A_0)
	{
		int num = 13;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0050;
		}
		if (false)
		{
		}
		if (true)
		{
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uef8a\uec8cﮎ\uf090", num));
		}
		IL_0050:
		int num2 = 0;
		int num3 = sprἈ.ᜄ;
		float num4 = base.ᜀ(A_0, num2, num3);
		num2 += num3;
		float num5 = base.ᜀ(A_0, num2, num3);
		num2 += num3;
		base.ᜏ().ᜀ(num4, num5);
	}

	// Token: 0x06003C6D RID: 15469 RVA: 0x00315DF8 File Offset: 0x00314DF8
	private void ᜅ(byte[] A_0)
	{
		int num = 13;
		if (A_0 == null)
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
				if (false)
				{
				}
				base.ᜏ().\u1713();
				return;
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uef8a\uec8cﮎ\uf090", num));
	}

	// Token: 0x06003C6E RID: 15470 RVA: 0x00315E60 File Offset: 0x00314E60
	private new void ᜄ(byte[] A_0)
	{
		int num = 19;
		if (A_0 != null)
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
				base.ᜏ().\u171A();
				return;
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf590\uf292\ue194\uf696", num));
	}

	// Token: 0x06003C6F RID: 15471 RVA: 0x00315EC8 File Offset: 0x00314EC8
	private new void ᜃ(byte[] A_0)
	{
		int num = 12;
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
			{
				if (false)
				{
				}
				int num2 = BitConverter.ToInt32(A_0, 0);
				GraphicsState graphicsState = this.ᜄ().ᜃ(num2) as GraphicsState;
				base.ᜏ().ᜀ(graphicsState);
				return;
			}
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uee89\ued8b揄\uf18f", num));
	}

	// Token: 0x06003C70 RID: 15472 RVA: 0x00315F4C File Offset: 0x00314F4C
	private void ᜋ(byte[] A_0, int A_1)
	{
		int num = 1;
		if (A_0 != null)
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
				int num2 = 0;
				int num3 = sprἈ.ᜄ;
				float num4 = base.ᜀ(A_0, num2, num3);
				MatrixOrder matrixOrder = this.ᜃ(A_1);
				base.ᜏ().ᜀ(num4, matrixOrder);
				return;
			}
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("᭾\ue080\uf782\ue484", num));
	}

	// Token: 0x06003C71 RID: 15473 RVA: 0x00315FD0 File Offset: 0x00314FD0
	private new void ᜂ(byte[] A_0)
	{
		int num = 1;
		if (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_000E;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			int num2 = BitConverter.ToInt32(A_0, 0);
			this.ᜄ().ᜁ(num2, base.ᜏ().ᜠ());
			return;
		}
		IL_000E:
		throw new ArgumentNullException(PdfNamedAction.b("᭾\ue080\uf782\ue484", num));
	}

	// Token: 0x06003C72 RID: 15474 RVA: 0x0031604C File Offset: 0x0031504C
	private void ᜊ(byte[] A_0, int A_1)
	{
		int num = 3;
		if (A_0 == null)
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
				int num2 = 0;
				int num3 = sprἈ.ᜄ;
				float num4 = base.ᜀ(A_0, num2, num3);
				num2 += num3;
				float num5 = base.ᜀ(A_0, num2, num3);
				num2 += num3;
				MatrixOrder matrixOrder = this.ᜃ(A_1);
				base.ᜏ().ᜁ(num4, num5, matrixOrder);
				return;
			}
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue580\ue282\uf184\ue686", num));
	}

	// Token: 0x06003C73 RID: 15475 RVA: 0x003160E8 File Offset: 0x003150E8
	private void ᜉ(byte[] A_0, int A_1)
	{
		int num = 2;
		if (A_0 != null)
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
				return;
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue47f\ue381\uf083\ue785", num));
	}

	// Token: 0x06003C74 RID: 15476 RVA: 0x00316148 File Offset: 0x00315148
	private void ᜈ(byte[] A_0, int A_1)
	{
		int num = 14;
		int num2 = 4;
		for (;;)
		{
			GraphicsPath graphicsPath;
			CombineMode combineMode;
			switch (num2)
			{
			case 0:
				if (graphicsPath != null)
				{
					num2 = 3;
					continue;
				}
				return;
			case 1:
				goto IL_0059;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007B;
				default:
					goto IL_00AE;
				}
				break;
			case 3:
				base.ᜏ().ᜀ(graphicsPath, combineMode);
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			combineMode = this.ᜄ(A_1);
			graphicsPath = this.ᜄ().ᜄ(this.ᜂ(A_1)) as GraphicsPath;
			IL_007B:
			if (true)
			{
			}
			num2 = 0;
		}
		IL_0059:
		return;
		IL_00AE:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue88b\uef8d\ue48f\uf391", num));
	}

	// Token: 0x06003C75 RID: 15477 RVA: 0x00316220 File Offset: 0x00315220
	private void ᜇ(byte[] A_0, int A_1)
	{
		int num = 4;
		if (A_0 != null)
		{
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
			int num2 = 0;
			int num3 = sprἈ.ᜄ;
			RectangleF rectangleF = this.ᜅ(A_0, ref num2, num3);
			CombineMode combineMode = this.ᜄ(A_1);
			base.ᜏ().ᜀ(rectangleF, combineMode);
			return;
		}
		IL_000E:
		throw new ArgumentNullException(PdfNamedAction.b("\ue681\ue583\uf285\ue987", num));
	}

	// Token: 0x06003C76 RID: 15478 RVA: 0x003162A8 File Offset: 0x003152A8
	private void ᜆ(byte[] A_0, int A_1)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			Region region;
			CombineMode combineMode;
			switch (num2)
			{
			case 1:
				base.ᜏ().ᜀ(region, combineMode);
				num2 = 4;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0083;
				default:
					goto IL_00AE;
				}
				break;
			case 3:
				if (region != null)
				{
					num2 = 1;
					continue;
				}
				return;
			case 4:
				goto IL_0059;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			combineMode = this.ᜄ(A_1);
			region = this.ᜄ().ᜄ(this.ᜂ(A_1)) as Region;
			IL_0083:
			num2 = 3;
		}
		IL_0059:
		if (true)
		{
		}
		return;
		IL_00AE:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf48f\uf391\ue093\uf795", num));
	}

	// Token: 0x06003C77 RID: 15479 RVA: 0x00316380 File Offset: 0x00315380
	private void ᜅ(byte[] A_0, int A_1)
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

	// Token: 0x06003C78 RID: 15480 RVA: 0x003163BC File Offset: 0x003153BC
	private new void ᜄ(byte[] A_0, int A_1)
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

	// Token: 0x06003C79 RID: 15481 RVA: 0x003163F8 File Offset: 0x003153F8
	private new void ᜃ(byte[] A_0, int A_1)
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

	// Token: 0x06003C7A RID: 15482 RVA: 0x00316434 File Offset: 0x00315434
	private new void ᜂ(byte[] A_0, int A_1)
	{
		int num = 2;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
			{
				base.ᜏ().ᜁ((GraphicsUnit)((A_1 == 3) ? A_1 : 2));
				float num3;
				base.ᜏ().ᜀ(base.ᜏ().\u1718() * num3);
				num2 = 0;
				continue;
			}
			case 2:
				goto IL_003C;
			case 3:
				if (A_1 != 0)
				{
					num2 = 5;
					continue;
				}
				return;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				float num3 = BitConverter.ToSingle(A_0, 0);
				if (true)
				{
				}
				num2 = 3;
			}
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\ue47f\ue381\uf083\ue785", num));
	}

	// Token: 0x06003C7B RID: 15483 RVA: 0x00316528 File Offset: 0x00315528
	private new void ᜁ(byte[] A_0, int A_1)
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
	}

	// Token: 0x06003C7C RID: 15484 RVA: 0x00316564 File Offset: 0x00315564
	private new void ᜁ(byte[] A_0)
	{
		int num = 15;
		if (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_000E;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			int num2 = 0;
			int num3 = sprἈ.ᜂ;
			int num4 = BitConverter.ToInt32(A_0, num2);
			num2 += num3;
			int num5 = BitConverter.ToInt32(A_0, num2);
			Point point = new Point(num4, num5);
			base.ᜏ().ᜀ(point);
			return;
		}
		IL_000E:
		throw new ArgumentNullException(PdfNamedAction.b("\ue98c\uee8e\ue590\uf292", num));
	}

	// Token: 0x06003C7D RID: 15485 RVA: 0x003165F4 File Offset: 0x003155F4
	private void ᜇ(int A_0)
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

	// Token: 0x06003C7E RID: 15486 RVA: 0x00316630 File Offset: 0x00315630
	private void ᜆ(int A_0)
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
		base.ᜏ().\u1716().TextRenderingHint = (TextRenderingHint)A_0;
	}

	// Token: 0x06003C7F RID: 15487 RVA: 0x00316680 File Offset: 0x00315680
	private new void ᜀ(byte[] A_0)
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
		int num = 0;
		int num2 = sprἈ.ᜄ;
		Matrix matrix = this.ᜄ(A_0, ref num, num2);
		base.ᜏ().ᜁ(matrix);
	}

	// Token: 0x06003C80 RID: 15488 RVA: 0x003166DC File Offset: 0x003156DC
	private new void ᜀ(byte[] A_0, int A_1)
	{
		int num = 9;
		if (A_0 != null)
		{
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
			int num2 = 0;
			int num3 = sprἈ.ᜄ;
			float num4 = base.ᜀ(A_0, num2, num3);
			num2 += num3;
			float num5 = base.ᜀ(A_0, num2, num3);
			num2 += num3;
			MatrixOrder matrixOrder = this.ᜃ(A_1);
			base.ᜏ().ᜀ(num4, num5, matrixOrder);
			return;
		}
		IL_000E:
		throw new ArgumentNullException(PdfNamedAction.b("\ue386\ue888ﾊ\uec8c", num));
	}

	// Token: 0x06003C81 RID: 15489 RVA: 0x00316778 File Offset: 0x00315778
	private Pen ᜏ(byte[] A_0, ref int A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 34;
			Pen pen;
			for (;;)
			{
				PenFlags penFlags;
				int num3;
				int num5;
				float num10;
				switch (num2)
				{
				case 0:
					if ((penFlags & PenFlags.StartCap) != PenFlags.Default)
					{
						num2 = 27;
						continue;
					}
					goto IL_014D;
				case 1:
				{
					BitConverter.ToInt32(A_0, A_1);
					A_1 += sprἈ.ᜂ;
					A_1 += sprἈ.ᜂ;
					A_1 += sprἈ.ᜂ;
					A_1 += sprἈ.ᜂ;
					LineCap lineCap = (LineCap)BitConverter.ToInt32(A_0, A_1);
					num3 = 0;
					num2 = 33;
					continue;
				}
				case 2:
					if ((penFlags & PenFlags.CompoundArray) != PenFlags.Default)
					{
						num2 = 25;
						continue;
					}
					goto IL_03ED;
				case 3:
				{
					float num4 = BitConverter.ToSingle(A_0, A_1);
					A_1 += sprἈ.ᜄ;
					pen.DashOffset = num4;
					num2 = 42;
					continue;
				}
				case 4:
				{
					Matrix matrix = this.ᜄ(A_0, ref A_1, sprἈ.ᜄ);
					pen.Transform = matrix;
					num2 = 16;
					continue;
				}
				case 5:
					if (num3 == num5)
					{
						num2 = 30;
						continue;
					}
					goto IL_0629;
				case 6:
					goto IL_00EE;
				case 7:
					goto IL_0257;
				case 8:
				{
					float num6 = BitConverter.ToSingle(A_0, A_1);
					A_1 += sprἈ.ᜄ;
					pen.MiterLimit = num6;
					num2 = 28;
					continue;
				}
				case 9:
					if ((penFlags & PenFlags.LineJoin) != PenFlags.Default)
					{
						num2 = 31;
						continue;
					}
					goto IL_03C6;
				case 10:
				{
					int num7 = BitConverter.ToInt32(A_0, A_1);
					A_1 += sprἈ.ᜂ;
					DashStyle dashStyle = (DashStyle)num7;
					pen.DashStyle = dashStyle;
					num2 = 22;
					continue;
				}
				case 11:
					goto IL_014D;
				case 12:
				{
					int num8 = BitConverter.ToInt32(A_0, A_1);
					A_1 += sprἈ.ᜂ;
					LineCap lineCap2 = (LineCap)num8;
					pen.EndCap = lineCap2;
					num2 = 13;
					continue;
				}
				case 13:
					goto IL_0281;
				case 14:
					if ((penFlags & PenFlags.Alignment) != PenFlags.Default)
					{
						num2 = 23;
						continue;
					}
					goto IL_0417;
				case 15:
				{
					float[] array = this.ᜃ(A_0, ref A_1, sprἈ.ᜄ);
					pen.DashPattern = array;
					num2 = 18;
					continue;
				}
				case 16:
					goto IL_01BB;
				case 17:
					if ((penFlags & PenFlags.DashCap) != PenFlags.Default)
					{
						num2 = 29;
						continue;
					}
					goto IL_0257;
				case 18:
					goto IL_01DE;
				case 19:
					goto IL_0417;
				case 20:
					if ((penFlags & PenFlags.MiterLimit) != PenFlags.Default)
					{
						num2 = 8;
						continue;
					}
					goto IL_0317;
				case 21:
					goto IL_02A7;
				case 22:
					goto IL_0547;
				case 23:
				{
					PenAlignment penAlignment = (PenAlignment)BitConverter.ToInt32(A_0, A_1);
					A_1 += sprἈ.ᜂ;
					pen.Alignment = penAlignment;
					num2 = 19;
					continue;
				}
				case 24:
					goto IL_03C6;
				case 25:
				{
					float[] array2 = this.ᜃ(A_0, ref A_1, sprἈ.ᜄ);
					pen.CompoundArray = array2;
					num2 = 39;
					continue;
				}
				case 26:
					if ((penFlags & PenFlags.Transform) != PenFlags.Default)
					{
						num2 = 4;
						continue;
					}
					goto IL_01BB;
				case 27:
				{
					int num9 = BitConverter.ToInt32(A_0, A_1);
					A_1 += sprἈ.ᜂ;
					LineCap lineCap3 = (LineCap)num9;
					pen.StartCap = lineCap3;
					num2 = 11;
					continue;
				}
				case 28:
					goto IL_0317;
				case 29:
				{
					DashCap dashCap = (DashCap)BitConverter.ToInt32(A_0, A_1);
					A_1 += sprἈ.ᜂ;
					pen.DashCap = dashCap;
					num2 = 7;
					continue;
				}
				case 30:
				{
					GraphicsPath graphicsPath = this.ᜈ(A_0, ref A_1, (int)penFlags);
					this.ᜋ = new GraphicsPath(graphicsPath.PathPoints, graphicsPath.PathTypes);
					pen.Width = num10;
					LineCap lineCap;
					pen.EndCap = lineCap;
					num2 = 40;
					continue;
				}
				case 31:
					goto IL_04C6;
				case 32:
					if ((penFlags & PenFlags.CustomEndCap) != PenFlags.Default)
					{
						num2 = 1;
						continue;
					}
					goto IL_0687;
				case 33:
					goto IL_0629;
				case 35:
					if ((penFlags & PenFlags.EndCap) != PenFlags.Default)
					{
						num2 = 12;
						continue;
					}
					goto IL_0281;
				case 36:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_04C6;
					default:
					{
						if (false)
						{
						}
						int num11 = BitConverter.ToInt32(A_0, A_1);
						A_1 += sprἈ.ᜂ;
						A_1 += num11;
						num2 = 21;
						continue;
					}
					}
					break;
				case 37:
					if ((penFlags & PenFlags.CustomStartCap) != PenFlags.Default)
					{
						num2 = 36;
						continue;
					}
					goto IL_02A7;
				case 38:
					if ((penFlags & PenFlags.DashPattern) != PenFlags.Default)
					{
						num2 = 15;
						continue;
					}
					goto IL_01DE;
				case 39:
					goto IL_03ED;
				case 40:
					goto IL_0312;
				case 41:
					if ((penFlags & PenFlags.DashOffset) != PenFlags.Default)
					{
						num2 = 3;
						continue;
					}
					goto IL_049C;
				case 42:
					goto IL_049C;
				case 43:
					if ((penFlags & PenFlags.DashStyle) != PenFlags.Default)
					{
						if (true)
						{
						}
						num2 = 10;
						continue;
					}
					goto IL_0547;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				this.ᜋ = null;
				pen = null;
				num5 = BitConverter.ToInt32(A_0, A_1);
				A_1 += sprἈ.ᜂ;
				A_1 += sprἈ.ᜂ;
				int num12 = sprἈ.ᜄ;
				int num13 = BitConverter.ToInt32(A_0, A_1);
				A_1 += sprἈ.ᜂ;
				penFlags = (PenFlags)num13;
				A_1 += sprἈ.ᜂ;
				num10 = base.ᜀ(A_0, A_1, num12);
				A_1 += num12;
				pen = new Pen(Color.Empty, num10);
				num2 = 26;
				continue;
				IL_014D:
				num2 = 35;
				continue;
				IL_01BB:
				num2 = 0;
				continue;
				IL_01DE:
				num2 = 14;
				continue;
				IL_0257:
				num2 = 41;
				continue;
				IL_0281:
				num2 = 9;
				continue;
				IL_02A7:
				num2 = 32;
				continue;
				IL_0317:
				num2 = 43;
				continue;
				IL_03C6:
				num2 = 20;
				continue;
				IL_03ED:
				num2 = 37;
				continue;
				IL_0417:
				num2 = 2;
				continue;
				IL_049C:
				num2 = 38;
				continue;
				IL_04C6:
				int num14 = BitConverter.ToInt32(A_0, A_1);
				A_1 += sprἈ.ᜂ;
				LineJoin lineJoin = (LineJoin)num14;
				pen.LineJoin = lineJoin;
				num2 = 24;
				continue;
				IL_0547:
				num2 = 17;
				continue;
				IL_0629:
				A_1 += sprἈ.ᜂ;
				num3 = BitConverter.ToInt32(A_0, A_1);
				num2 = 5;
			}
			IL_00EE:
			throw new ArgumentNullException(PdfNamedAction.b("\ue681\ue583\uf285\ue987", num));
			IL_0312:
			IL_0687:
			Brush brush = this.ᜉ(A_0, ref A_1);
			pen.Brush = brush;
			return pen;
		}
		}
	}

	// Token: 0x06003C82 RID: 15490 RVA: 0x00316E20 File Offset: 0x00315E20
	private GraphicsPath ᜈ(byte[] A_0, ref int A_1, int A_2)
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
		A_1 += sprἈ.ᜂ;
		int num = BitConverter.ToInt32(A_0, A_1);
		A_1 += sprἈ.ᜂ;
		BitConverter.ToInt32(A_0, A_1);
		PointF[] array = new PointF[num];
		A_1 += sprἈ.ᜂ;
		array = this.ᜀ(A_0, ref A_1, num, this.ᜅ(A_2));
		byte[] array2 = new byte[num];
		Array.Copy(A_0, A_1, array2, 0, num);
		GraphicsPath graphicsPath = new GraphicsPath(array, array2);
		A_1 += num;
		return graphicsPath;
	}

	// Token: 0x06003C83 RID: 15491 RVA: 0x00316ECC File Offset: 0x00315ECC
	private Image ᜎ(byte[] A_0, ref int A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				Image image;
				bool flag;
				bool flag2;
				int num5;
				ObjectImageFormat objectImageFormat;
				int num7;
				switch (num2)
				{
				case 0:
					return image;
				case 1:
					num2 = 5;
					continue;
				case 2:
					if (true)
					{
					}
					break;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0107;
					default:
					{
						if (false)
						{
						}
						int num3;
						flag = num3 != 0;
						goto IL_02CA;
					}
					}
					break;
				case 4:
					if (!flag2)
					{
						num2 = 12;
						continue;
					}
					return image;
				case 5:
				{
					int num4;
					if (num4 != 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_028E;
				}
				case 6:
					goto IL_0098;
				case 7:
					num2 = 3;
					continue;
				case 8:
					if (flag2)
					{
						num2 = 15;
						continue;
					}
					num5 = A_0.Length - A_1;
					num2 = 19;
					continue;
				case 9:
					if (objectImageFormat == ObjectImageFormat.Unknown)
					{
						num2 = 0;
						continue;
					}
					flag2 = false;
					num5 = 0;
					num2 = 13;
					continue;
				case 10:
				{
					int num6 = BitConverter.ToInt32(A_0, A_1);
					A_1 += num7;
					int num4 = BitConverter.ToInt32(A_0, A_1);
					A_1 += num7;
					int num3 = BitConverter.ToInt32(A_0, A_1);
					A_1 += num7;
					int num8 = BitConverter.ToInt32(A_0, A_1);
					PixelFormat pixelFormat = (PixelFormat)num8;
					A_1 += num7;
					num2 = 16;
					continue;
				}
				case 11:
					if (objectImageFormat == ObjectImageFormat.Metafile)
					{
						num2 = 14;
						continue;
					}
					goto IL_00C7;
				case 12:
				{
					MemoryStream memoryStream = new MemoryStream(A_0, A_1, num5);
					image = Image.FromStream(memoryStream);
					num2 = 21;
					continue;
				}
				case 13:
					if (objectImageFormat == ObjectImageFormat.Bitmap)
					{
						num2 = 10;
						continue;
					}
					num2 = 11;
					continue;
				case 14:
					goto IL_0107;
				case 15:
				{
					int num3;
					int num4;
					num5 = num3 * num4;
					byte[] array = new byte[num5];
					Array.Copy(A_0, A_1, array, 0, num5);
					IntPtr intPtr = Marshal.AllocHGlobal(num5);
					Marshal.Copy(array, 0, intPtr, num5);
					int num6;
					PixelFormat pixelFormat;
					image = new Bitmap(num6, num4, num3, pixelFormat, intPtr);
					num2 = 18;
					continue;
				}
				case 16:
				{
					int num6;
					if (num6 != 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_028E;
				}
				case 17:
					goto IL_00C7;
				case 18:
					goto IL_00C7;
				case 19:
					goto IL_00C7;
				case 20:
					flag = false;
					goto IL_02CA;
				case 21:
					return image;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				A_1 += sprἈ.ᜂ;
				num7 = sprἈ.ᜂ;
				image = null;
				int num9 = BitConverter.ToInt32(A_0, A_1);
				A_1 += num7;
				objectImageFormat = (ObjectImageFormat)num9;
				num2 = 9;
				continue;
				IL_00C7:
				num2 = 4;
				continue;
				IL_0107:
				A_1 += sprἈ.ᜂ;
				num5 = BitConverter.ToInt32(A_0, A_1);
				A_1 += sprἈ.ᜂ;
				num2 = 17;
				continue;
				IL_028E:
				num2 = 20;
				continue;
				IL_02CA:
				flag2 = flag;
				A_1 += sprἈ.ᜂ;
				num2 = 8;
			}
			IL_0098:
			throw new ArgumentNullException(PdfNamedAction.b("\uf48f\uf391\ue093\uf795", num));
		}
		}
	}

	// Token: 0x06003C84 RID: 15492 RVA: 0x00317200 File Offset: 0x00316200
	private GraphicsPath ᜍ(byte[] A_0, ref int A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			GraphicsPath graphicsPath;
			FillMode fillMode;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 > 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0188;
				}
				case 1:
					goto IL_0183;
				case 2:
					goto IL_007E;
				case 3:
				{
					int num3;
					A_1 += 4 - num3;
					num2 = 4;
					continue;
				}
				case 4:
					goto IL_0092;
				case 5:
					if (true)
					{
					}
					if (num4 > 0)
					{
						num2 = 1;
						continue;
					}
					graphicsPath = new GraphicsPath();
					num2 = 6;
					continue;
				case 6:
					goto IL_011C;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0183:
					int num6;
					int num5 = this.ᜅ(num6);
					PointF[] array = this.ᜀ(A_0, ref A_1, num4, num5);
					byte[] array2 = new byte[num4];
					Array.Copy(A_0, A_1, array2, 0, num4);
					graphicsPath = new GraphicsPath(array, array2);
					A_1 += num4;
					int num3 = num4 % 4;
					num2 = 0;
					break;
				}
				default:
					if (false)
					{
					}
					if (A_0 == null)
					{
						num2 = 2;
					}
					else
					{
						A_1 += sprἈ.ᜂ;
						graphicsPath = null;
						int num5 = sprἈ.ᜄ;
						num4 = BitConverter.ToInt32(A_0, A_1);
						A_1 += sprἈ.ᜂ;
						int num6 = BitConverter.ToInt32(A_0, A_1);
						A_1 += sprἈ.ᜂ;
						fillMode = this.ᜀ(num6);
						num2 = 5;
					}
					break;
				}
			}
			IL_007E:
			throw new ArgumentNullException(PdfNamedAction.b("\uea8d\uf18f\ue691\uf593", num));
			IL_0092:
			IL_011C:
			IL_0188:
			graphicsPath.FillMode = fillMode;
			return graphicsPath;
		}
		}
	}

	// Token: 0x06003C85 RID: 15493 RVA: 0x003173A0 File Offset: 0x003163A0
	private Region ᜌ(byte[] A_0, ref int A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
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
					Region region;
					CombineMode[] array;
					int num4;
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
					{
						int num3 = 0;
						num2 = 6;
						continue;
					}
					case 1:
						if (A_1 < A_0.Length)
						{
							goto IL_0219;
						}
						return region;
					case 2:
						if (A_1 < A_0.Length)
						{
							num2 = 3;
							continue;
						}
						return region;
					case 3:
					{
						int num3;
						CombineMode combineMode = array[num3];
						Region region2 = this.ᜁ(A_0, ref A_1, num4);
						region = this.ᜀ(region, region2, combineMode);
						num3++;
						num2 = 11;
						continue;
					}
					case 4:
						goto IL_0091;
					case 5:
						goto IL_0197;
					case 6:
						goto IL_0170;
					case 8:
						num2 = 10;
						continue;
					case 9:
						return region;
					case 10:
						if (array.Length > 0)
						{
							num2 = 0;
							continue;
						}
						return region;
					case 11:
						goto IL_0170;
					case 12:
						region = this.ᜁ(A_0, ref A_1, num4);
						num2 = 1;
						continue;
					case 13:
					{
						int num3;
						if (num3 >= array.Length)
						{
							num2 = 9;
							continue;
						}
						num2 = 2;
						continue;
					}
					case 14:
					{
						if (num5 >= num6)
						{
							num2 = 12;
							continue;
						}
						if (true)
						{
						}
						int num7 = BitConverter.ToInt32(A_0, A_1);
						A_1 += num4;
						CombineMode combineMode2 = (CombineMode)num7;
						array[array.Length - 1 - num5] = combineMode2;
						num5++;
						num2 = 5;
						continue;
					}
					case 15:
						goto IL_0197;
					}
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					region = null;
					A_1 += sprἈ.ᜂ;
					num4 = sprἈ.ᜂ;
					num6 = BitConverter.ToInt32(A_0, A_1);
					A_1 += num4;
					num6 /= 2;
					array = new CombineMode[num6];
					num5 = 0;
					num2 = 15;
					continue;
					IL_0170:
					num2 = 13;
					continue;
					IL_0197:
					num2 = 14;
					continue;
				}
				}
				IL_0219:
				num2 = 8;
			}
			IL_0091:
			throw new ArgumentNullException(PdfNamedAction.b("\ue98c\uee8e\ue590\uf292", num));
		}
		}
	}

	// Token: 0x06003C86 RID: 15494 RVA: 0x003175D8 File Offset: 0x003165D8
	private Font ᜋ(byte[] A_0, ref int A_1)
	{
		int num = 16;
		for (;;)
		{
			if (true)
			{
			}
			if (A_0 != null)
			{
				goto IL_0050;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002C;
			}
		}
		IL_002C:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uea8d\uf18f\ue691\uf593", num));
		IL_0050:
		A_1 += sprἈ.ᜂ;
		int num2 = sprἈ.ᜄ;
		float num3 = base.ᜀ(A_0, A_1, num2);
		A_1 += num2;
		num3 /= base.ᜏ().\u1718();
		int num4 = BitConverter.ToInt32(A_0, A_1);
		A_1 += sprἈ.ᜂ;
		GraphicsUnit graphicsUnit = (GraphicsUnit)num4;
		int num5 = BitConverter.ToInt32(A_0, A_1);
		A_1 += sprἈ.ᜂ;
		FontStyle fontStyle = (FontStyle)num5;
		A_1 += sprἈ.ᜂ;
		int num6 = BitConverter.ToInt32(A_0, A_1);
		A_1 += sprἈ.ᜂ;
		int num7 = num6 << 1;
		char[] chars = Encoding.Unicode.GetChars(A_0, A_1, num7);
		A_1 += num7;
		string text = new string(chars);
		return new Font(text, num3, fontStyle, graphicsUnit);
	}

	// Token: 0x06003C87 RID: 15495 RVA: 0x003176E8 File Offset: 0x003166E8
	private StringFormat ᜊ(byte[] A_0, ref int A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				StringFormat stringFormat;
				float num3;
				int num5;
				int num9;
				switch (num2)
				{
				case 0:
				{
					float[] array;
					stringFormat.SetTabStops(num3, array);
					num2 = 2;
					continue;
				}
				case 1:
					goto IL_02A4;
				case 2:
					goto IL_02E1;
				case 3:
				{
					CharacterRange[] array2;
					stringFormat.SetMeasurableCharacterRanges(array2);
					num2 = 6;
					continue;
				}
				case 4:
				{
					int num4;
					if (num4 >= num5)
					{
						num2 = 3;
						continue;
					}
					int num6 = BitConverter.ToInt32(A_0, A_1);
					A_1 += sprἈ.ᜂ;
					int num7 = BitConverter.ToInt32(A_0, A_1);
					A_1 += sprἈ.ᜂ;
					CharacterRange[] array2;
					array2[num4] = new CharacterRange(num6, num7 - num6);
					num4++;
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
						num2 = 15;
						continue;
					}
					break;
				}
				case 5:
				{
					CharacterRange[] array2 = new CharacterRange[num5];
					int num4 = 0;
					num2 = 7;
					continue;
				}
				case 6:
					return stringFormat;
				case 7:
					goto IL_01D7;
				case 8:
				{
					int num8;
					if (num8 >= num9)
					{
						num2 = 0;
						continue;
					}
					float[] array;
					array[num8] = BitConverter.ToSingle(A_0, A_1);
					A_1 += sprἈ.ᜄ;
					num8++;
					num2 = 1;
					continue;
				}
				case 9:
					goto IL_0075;
				case 10:
					goto IL_02A4;
				case 11:
					if (num9 > 0)
					{
						num2 = 12;
						continue;
					}
					goto IL_02E1;
				case 12:
				{
					float[] array = new float[num9];
					int num8 = 0;
					num2 = 10;
					continue;
				}
				case 13:
					if (num5 > 0)
					{
						num2 = 5;
						continue;
					}
					return stringFormat;
				case 15:
					goto IL_01D7;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				A_1 += sprἈ.ᜂ;
				int num10 = sprἈ.ᜂ;
				int num11 = BitConverter.ToInt32(A_0, A_1);
				A_1 += num10;
				StringFormatFlags stringFormatFlags = (StringFormatFlags)num11;
				stringFormat = new StringFormat(stringFormatFlags);
				A_1 += num10;
				num11 = BitConverter.ToInt32(A_0, A_1);
				A_1 += num10;
				StringAlignment stringAlignment = (StringAlignment)num11;
				stringFormat.Alignment = stringAlignment;
				num11 = BitConverter.ToInt32(A_0, A_1);
				A_1 += num10;
				StringAlignment stringAlignment2 = (StringAlignment)num11;
				stringFormat.LineAlignment = stringAlignment2;
				num11 = BitConverter.ToInt32(A_0, A_1);
				A_1 += num10;
				StringDigitSubstitute stringDigitSubstitute = (StringDigitSubstitute)num11;
				int num12 = BitConverter.ToInt32(A_0, A_1) & 65535;
				A_1 += num10;
				stringFormat.SetDigitSubstitution(num12, stringDigitSubstitute);
				num3 = BitConverter.ToSingle(A_0, A_1);
				A_1 += sprἈ.ᜄ;
				num11 = BitConverter.ToInt32(A_0, A_1);
				A_1 += num10;
				HotkeyPrefix hotkeyPrefix = (HotkeyPrefix)num11;
				stringFormat.HotkeyPrefix = hotkeyPrefix;
				A_1 += 12;
				num11 = BitConverter.ToInt32(A_0, A_1);
				A_1 += num10;
				StringTrimming stringTrimming = (StringTrimming)num11;
				stringFormat.Trimming = stringTrimming;
				num9 = BitConverter.ToInt32(A_0, A_1);
				A_1 += num10;
				num5 = BitConverter.ToInt32(A_0, A_1);
				A_1 += num10;
				num2 = 11;
				continue;
				IL_01D7:
				num2 = 4;
				continue;
				IL_02A4:
				num2 = 8;
				continue;
				IL_02E1:
				num2 = 13;
			}
			IL_0075:
			throw new ArgumentNullException(PdfNamedAction.b("\uea8d\uf18f\ue691\uf593", num));
		}
		}
	}

	// Token: 0x06003C88 RID: 15496 RVA: 0x00317A34 File Offset: 0x00316A34
	private Brush ᜉ(byte[] A_0, ref int A_1)
	{
		switch (0)
		{
		default:
		{
			Brush brush;
			for (;;)
			{
				A_1 += sprἈ.ᜂ;
				BrushType brushType = (BrushType)BitConverter.ToInt32(A_0, A_1);
				A_1 += sprἈ.ᜂ;
				brush = null;
				BrushType brushType2 = brushType;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00D0;
					case 1:
						num = 0;
						continue;
					case 2:
						goto IL_009B;
					case 3:
						switch (brushType2)
						{
						case BrushType.SolidBrush:
						{
							Color color = this.ᜁ(A_0, ref A_1);
							brush = new SolidBrush(color);
							num = 7;
							continue;
						}
						case BrushType.HatchBrush:
							if (true)
							{
							}
							brush = this.ᜈ(A_0, ref A_1);
							num = 6;
							continue;
						case BrushType.TextureBrush:
							brush = this.ᜅ(A_0, ref A_1);
							num = 4;
							continue;
						case BrushType.PathGradientBrush:
							brush = this.ᜆ(A_0, ref A_1);
							num = 5;
							continue;
						case BrushType.LienarGradientBrush:
							goto IL_0086;
						default:
							num = 1;
							continue;
						}
						break;
					case 4:
						goto IL_00B5;
					case 5:
						goto IL_00E7;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0086;
						default:
							goto IL_013A;
						}
						break;
					case 7:
						goto IL_0105;
					}
					break;
					IL_0086:
					brush = this.ᜇ(A_0, ref A_1);
					num = 2;
				}
			}
			IL_009B:
			IL_00B5:
			IL_00D0:
			IL_00E7:
			IL_0105:
			return brush;
			IL_013A:
			if (false)
			{
			}
			return brush;
		}
		}
	}

	// Token: 0x06003C89 RID: 15497 RVA: 0x00317B84 File Offset: 0x00316B84
	private Brush ᜈ(byte[] A_0, ref int A_1)
	{
		int num = 13;
		for (;;)
		{
			if (true)
			{
			}
			if (A_0 != null)
			{
				goto IL_0050;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002C;
			}
		}
		IL_002C:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uef8a\uec8cﮎ\uf090", num));
		IL_0050:
		int num2 = sprἈ.ᜂ;
		int num3 = BitConverter.ToInt32(A_0, A_1);
		A_1 += num2;
		HatchStyle hatchStyle = (HatchStyle)num3;
		Color color = this.ᜁ(A_0, ref A_1);
		Color color2 = this.ᜁ(A_0, ref A_1);
		return new HatchBrush(hatchStyle, color, color2);
	}

	// Token: 0x06003C8A RID: 15498 RVA: 0x00317C18 File Offset: 0x00316C18
	private Brush ᜇ(byte[] A_0, ref int A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			GradientBrushFlags gradientBrushFlags;
			LinearGradientBrush linearGradientBrush;
			for (;;)
			{
				int num3;
				int num4;
				Color[] array;
				RectangleF rectangleF;
				WrapMode wrapMode;
				int num5;
				switch (num2)
				{
				case 0:
					if ((gradientBrushFlags & GradientBrushFlags.Blend) > GradientBrushFlags.Default)
					{
						num2 = 14;
						continue;
					}
					goto IL_0169;
				case 1:
					goto IL_0079;
				case 2:
					if (A_1 < A_0.Length)
					{
						num2 = 6;
						continue;
					}
					goto IL_02BC;
				case 3:
					num2 = 2;
					continue;
				case 4:
				{
					if (num3 >= num4)
					{
						num2 = 9;
						continue;
					}
					if (true)
					{
					}
					Color color = this.ᜁ(A_0, ref A_1);
					array[num3] = color;
					num3++;
					num2 = 7;
					continue;
				}
				case 5:
					goto IL_029A;
				case 6:
				{
					ColorBlend colorBlend = this.ᜇ(A_0, ref A_1, sprἈ.ᜄ);
					linearGradientBrush.InterpolationColors = colorBlend;
					num2 = 16;
					continue;
				}
				case 7:
					goto IL_029A;
				case 8:
					if ((gradientBrushFlags & GradientBrushFlags.ColorBlend) <= GradientBrushFlags.Default)
					{
						goto IL_02BC;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0295;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 9:
				{
					linearGradientBrush = new LinearGradientBrush(rectangleF, array[0], array[1], 0f);
					Blend blend = new Blend();
					linearGradientBrush.Blend = blend;
					linearGradientBrush.WrapMode = wrapMode;
					num2 = 13;
					continue;
				}
				case 10:
					goto IL_026A;
				case 11:
					goto IL_0169;
				case 12:
				{
					Matrix matrix = this.ᜄ(A_0, ref A_1, num5);
					linearGradientBrush.Transform = matrix;
					num2 = 10;
					continue;
				}
				case 13:
					if ((gradientBrushFlags & GradientBrushFlags.Matrix) > GradientBrushFlags.Default)
					{
						num2 = 12;
						continue;
					}
					goto IL_026A;
				case 14:
					goto IL_0295;
				case 16:
					goto IL_01CC;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num4 = 4;
				num5 = sprἈ.ᜂ;
				gradientBrushFlags = this.ᜃ(A_0, ref A_1);
				wrapMode = this.ᜄ(A_0, ref A_1);
				num5 = sprἈ.ᜄ;
				rectangleF = this.ᜅ(A_0, ref A_1, num5);
				array = new Color[num4];
				num3 = 0;
				num2 = 5;
				continue;
				IL_0169:
				num2 = 8;
				continue;
				IL_026A:
				num2 = 0;
				continue;
				IL_0295:
				float[] array2;
				float[] array3;
				A_1 = this.ᜀ(A_0, A_1, sprἈ.ᜄ, out array2, out array3);
				linearGradientBrush.Blend = new Blend
				{
					Factors = array3,
					Positions = array2
				};
				num2 = 11;
				continue;
				IL_029A:
				num2 = 4;
			}
			IL_0079:
			throw new ArgumentNullException(PdfNamedAction.b("\ue47f\ue381\uf083\ue785", num));
			IL_01CC:
			IL_02BC:
			linearGradientBrush.GammaCorrection = (gradientBrushFlags & GradientBrushFlags.GammaCorrection) > GradientBrushFlags.Default;
			return linearGradientBrush;
		}
		}
	}

	// Token: 0x06003C8B RID: 15499 RVA: 0x00317EF4 File Offset: 0x00316EF4
	private Brush ᜆ(byte[] A_0, ref int A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				GradientBrushFlags gradientBrushFlags;
				int num3;
				int num4;
				Color[] array;
				WrapMode wrapMode;
				Color color2;
				PointF pointF2;
				switch (num2)
				{
				case 0:
				{
					A_1 += sprἈ.ᜂ;
					PointF pointF = this.ᜆ(A_0, ref A_1, sprἈ.ᜄ);
					PathGradientBrush pathGradientBrush;
					pathGradientBrush.FocusScales = pointF;
					num2 = 5;
					continue;
				}
				case 1:
				{
					if ((gradientBrushFlags & GradientBrushFlags.FocusScales) != GradientBrushFlags.Default)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					PathGradientBrush pathGradientBrush;
					return pathGradientBrush;
				}
				case 2:
					goto IL_02E6;
				case 3:
					if ((gradientBrushFlags & GradientBrushFlags.ColorBlend) != GradientBrushFlags.Default)
					{
						num2 = 14;
						continue;
					}
					goto IL_0101;
				case 4:
					if ((gradientBrushFlags & GradientBrushFlags.Blend) != GradientBrushFlags.Default)
					{
						num2 = 16;
						continue;
					}
					goto IL_008F;
				case 5:
				{
					PathGradientBrush pathGradientBrush;
					return pathGradientBrush;
				}
				case 6:
					goto IL_008A;
				case 8:
				{
					if (num3 >= num4)
					{
						num2 = 13;
						continue;
					}
					Color color = this.ᜁ(A_0, ref A_1);
					array[num3] = color;
					num3++;
					num2 = 9;
					continue;
				}
				case 9:
					goto IL_02E6;
				case 10:
				{
					Matrix matrix = this.ᜄ(A_0, ref A_1, sprἈ.ᜄ);
					PathGradientBrush pathGradientBrush;
					pathGradientBrush.Transform = matrix;
					num2 = 12;
					continue;
				}
				case 11:
					if ((gradientBrushFlags & GradientBrushFlags.Matrix) != GradientBrushFlags.Default)
					{
						num2 = 10;
						continue;
					}
					goto IL_00AE;
				case 12:
					goto IL_00AE;
				case 13:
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
						BitConverter.ToInt32(A_0, A_1);
						A_1 += sprἈ.ᜂ;
						GraphicsPath graphicsPath = this.ᜍ(A_0, ref A_1);
						PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath.PathPoints, wrapMode);
						pathGradientBrush.CenterColor = color2;
						pathGradientBrush.CenterPoint = pointF2;
						pathGradientBrush.SurroundColors = array;
						Blend blend = new Blend();
						pathGradientBrush.Blend = blend;
						num2 = 11;
						continue;
					}
					}
					break;
				case 14:
				{
					ColorBlend colorBlend = this.ᜇ(A_0, ref A_1, sprἈ.ᜄ);
					PathGradientBrush pathGradientBrush;
					pathGradientBrush.InterpolationColors = colorBlend;
					num2 = 17;
					continue;
				}
				case 15:
					goto IL_008F;
				case 16:
				{
					float[] array2;
					float[] array3;
					A_1 = this.ᜀ(A_0, A_1, sprἈ.ᜄ, out array2, out array3);
					PathGradientBrush pathGradientBrush;
					pathGradientBrush.Blend = new Blend
					{
						Factors = array3,
						Positions = array2
					};
					num2 = 15;
					continue;
				}
				case 17:
					goto IL_0101;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				int num5 = sprἈ.ᜂ;
				gradientBrushFlags = this.ᜃ(A_0, ref A_1);
				wrapMode = this.ᜄ(A_0, ref A_1);
				color2 = this.ᜁ(A_0, ref A_1);
				pointF2 = this.ᜆ(A_0, ref A_1, sprἈ.ᜄ);
				num4 = BitConverter.ToInt32(A_0, A_1);
				A_1 += sprἈ.ᜂ;
				array = new Color[num4];
				num3 = 0;
				num2 = 2;
				continue;
				IL_008F:
				num2 = 3;
				continue;
				IL_00AE:
				num2 = 4;
				continue;
				IL_0101:
				num2 = 1;
				continue;
				IL_02E6:
				num2 = 8;
			}
			IL_008A:
			throw new ArgumentNullException(PdfNamedAction.b("\ue386\ue888ﾊ\uec8c", num));
		}
		}
	}

	// Token: 0x06003C8C RID: 15500 RVA: 0x0031822C File Offset: 0x0031722C
	private Brush ᜅ(byte[] A_0, ref int A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			TextureBrush textureBrush;
			for (;;)
			{
				IL_005D:
				int num = BitConverter.ToInt32(A_0, A_1);
				A_1 += sprἈ.ᜂ;
				bool flag = (num & 2) != 0;
				WrapMode wrapMode = this.ᜄ(A_0, ref A_1);
				Matrix matrix = null;
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return textureBrush;
					default:
					{
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							if (flag)
							{
								num2 = 2;
								continue;
							}
							return textureBrush;
						case 1:
							if (flag)
							{
								num2 = 3;
								continue;
							}
							goto IL_00B2;
						case 2:
							textureBrush.Transform = matrix;
							num2 = 5;
							continue;
						case 3:
							matrix = this.ᜄ(A_0, ref A_1, sprἈ.ᜄ);
							num2 = 4;
							continue;
						case 4:
							goto IL_00B2;
						case 5:
							return textureBrush;
						}
						goto IL_005D;
						IL_00B2:
						Image image = this.ᜎ(A_0, ref A_1);
						textureBrush = new TextureBrush(image, wrapMode);
						num2 = 0;
						break;
					}
					}
				}
			}
			return textureBrush;
		}
		}
	}

	// Token: 0x06003C8D RID: 15501 RVA: 0x0031833C File Offset: 0x0031733C
	private int ᜅ(int A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		default:
			if (false)
			{
			}
			num = 3;
			break;
		}
		for (;;)
		{
			IL_0026:
			switch (num)
			{
			case 0:
				goto IL_0078;
			case 1:
				num = 0;
				continue;
			case 2:
				goto IL_0061;
			}
			goto IL_003C;
		}
		IL_0061:
		if (true)
		{
		}
		return sprἈ.ᜄ;
		IL_0078:
		return sprἈ.ᜃ;
		IL_003C:
		if ((A_0 & 16384) != 0)
		{
			num = 1;
			goto IL_0026;
		}
		num = 2;
		goto IL_0026;
	}

	// Token: 0x06003C8E RID: 15502 RVA: 0x003183CC File Offset: 0x003173CC
	private new WrapMode ᜄ(byte[] A_0, ref int A_1)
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
		int num = BitConverter.ToInt32(A_0, A_1);
		A_1 += sprἈ.ᜂ;
		return (WrapMode)num;
	}

	// Token: 0x06003C8F RID: 15503 RVA: 0x00318420 File Offset: 0x00317420
	private new GradientBrushFlags ᜃ(byte[] A_0, ref int A_1)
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
		int num = BitConverter.ToInt32(A_0, A_1);
		A_1 += sprἈ.ᜂ;
		return (GradientBrushFlags)num;
	}

	// Token: 0x06003C90 RID: 15504 RVA: 0x00318474 File Offset: 0x00317474
	private new int ᜀ(byte[] A_0, int A_1, int A_2, out float[] A_3, out float[] A_4)
	{
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				IL_005D:
				int num = BitConverter.ToInt32(A_0, A_1);
				num2 = A_1 + sprἈ.ᜂ;
				A_3 = new float[num];
				A_4 = new float[num];
				int num3 = 0;
				int num4 = 7;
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
						switch (num4)
						{
						case 0:
							goto IL_011F;
						case 1:
							goto IL_0101;
						case 2:
						{
							int num5;
							if (num5 >= num)
							{
								num4 = 6;
								continue;
							}
							A_4[num5] = base.ᜀ(A_0, num2, sprἈ.ᜄ);
							num2 += sprἈ.ᜄ;
							num5++;
							num4 = 1;
							continue;
						}
						case 3:
							if (true)
							{
							}
							goto IL_0101;
						case 4:
						{
							int num5 = 0;
							num4 = 3;
							continue;
						}
						case 5:
							if (num3 >= num)
							{
								num4 = 4;
								continue;
							}
							A_3[num3] = base.ᜀ(A_0, num2, sprἈ.ᜄ);
							num2 += sprἈ.ᜄ;
							num3++;
							num4 = 0;
							continue;
						case 6:
							goto IL_011D;
						case 7:
							goto IL_008C;
						}
						goto IL_005D;
						IL_0101:
						num4 = 2;
						continue;
					}
					IL_011F:
					num4 = 5;
					continue;
					IL_008C:
					goto IL_011F;
				}
			}
			IL_011D:
			Array.Sort<float, float>(A_3, A_4);
			return num2;
		}
		}
	}

	// Token: 0x06003C91 RID: 15505 RVA: 0x003185CC File Offset: 0x003175CC
	private ColorBlend ᜇ(byte[] A_0, ref int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num;
			float[] array;
			Color[] array2;
			for (;;)
			{
				IL_005D:
				num = BitConverter.ToInt32(A_0, A_1);
				A_1 += sprἈ.ᜂ;
				array = new float[num];
				int num2 = 0;
				int num3 = 7;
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
						switch (num3)
						{
						case 0:
						{
							if (num2 >= num)
							{
								num3 = 6;
								continue;
							}
							float num4 = base.ᜀ(A_0, A_1, A_2);
							A_1 += A_2;
							array[num2] = num4;
							num2++;
							num3 = 5;
							continue;
						}
						case 1:
							goto IL_00F5;
						case 2:
							goto IL_00F5;
						case 3:
							goto IL_0112;
						case 4:
						{
							int num5;
							if (num5 >= num)
							{
								num3 = 3;
								continue;
							}
							Color color = this.ᜁ(A_0, ref A_1);
							array2[num5] = color;
							num5++;
							num3 = 2;
							continue;
						}
						case 5:
							goto IL_011C;
						case 6:
						{
							array2 = new Color[num];
							int num5 = 0;
							num3 = 1;
							continue;
						}
						case 7:
							goto IL_0082;
						}
						goto IL_005D;
						IL_00F5:
						num3 = 4;
						continue;
					}
					IL_011C:
					num3 = 0;
					continue;
					IL_0082:
					goto IL_011C;
				}
			}
			IL_0112:
			if (true)
			{
			}
			ColorBlend colorBlend = new ColorBlend(num);
			Array.Sort<float, Color>(array, array2);
			colorBlend.Positions = array;
			colorBlend.Colors = array2;
			return colorBlend;
		}
		}
	}

	// Token: 0x06003C92 RID: 15506 RVA: 0x0031873C File Offset: 0x0031773C
	private new PointF[] ᜀ(byte[] A_0, ref int A_1, int A_2, int A_3)
	{
		if (true)
		{
		}
		PointF[] array;
		for (;;)
		{
			IL_0046:
			array = new PointF[A_2];
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0046;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0059;
				case 1:
					if (num >= A_2)
					{
						num2 = 3;
						continue;
					}
					array[num] = this.ᜆ(A_0, ref A_1, A_3);
					num++;
					num2 = 2;
					continue;
				case 2:
					goto IL_0059;
				case 3:
					return array;
				}
				break;
				IL_0059:
				num2 = 1;
			}
		}
		return array;
	}

	// Token: 0x06003C93 RID: 15507 RVA: 0x003187E0 File Offset: 0x003177E0
	private PointF ᜆ(byte[] A_0, ref int A_1, int A_2)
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
		float num = base.ᜀ(A_0, A_1, A_2);
		A_1 += A_2;
		float num2 = base.ᜀ(A_0, A_1, A_2);
		A_1 += A_2;
		PointF pointF = new PointF(num, num2);
		return pointF;
	}

	// Token: 0x06003C94 RID: 15508 RVA: 0x00318848 File Offset: 0x00317848
	private RectangleF ᜅ(byte[] A_0, ref int A_1, int A_2)
	{
		int num = 7;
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
				throw new ArgumentNullException(PdfNamedAction.b("\ue184\ue686ﶈ\uea8a", num));
			}
			break;
		}
		if (true)
		{
		}
		float num2 = base.ᜀ(A_0, A_1, A_2);
		A_1 += A_2;
		float num3 = base.ᜀ(A_0, A_1, A_2);
		A_1 += A_2;
		float num4 = base.ᜀ(A_0, A_1, A_2);
		A_1 += A_2;
		float num5 = base.ᜀ(A_0, A_1, A_2);
		A_1 += A_2;
		return new RectangleF(num2, num3, num4, num5);
	}

	// Token: 0x06003C95 RID: 15509 RVA: 0x003188F4 File Offset: 0x003178F4
	private new int ᜂ(byte[] A_0, ref int A_1)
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
		return BitConverter.ToInt32(A_0, A_1);
	}

	// Token: 0x06003C96 RID: 15510 RVA: 0x0031893C File Offset: 0x0031793C
	private new Color ᜁ(byte[] A_0, ref int A_1)
	{
		int num = 4;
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
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue681\ue583\uf285\ue987", num));
			}
			break;
		}
		byte b = A_0[A_1];
		A_1++;
		byte b2 = A_0[A_1];
		A_1++;
		byte b3 = A_0[A_1];
		A_1++;
		byte b4 = A_0[A_1];
		A_1++;
		return Color.FromArgb((int)b4, (int)b3, (int)b2, (int)b);
	}

	// Token: 0x06003C97 RID: 15511 RVA: 0x003189D4 File Offset: 0x003179D4
	private new Matrix ᜄ(byte[] A_0, ref int A_1, int A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			float[] array;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0073;
				case 1:
					goto IL_00CC;
				case 2:
					goto IL_00CC;
				case 3:
					goto IL_00EA;
				case 4:
				{
					int num3;
					if (num3 >= array.Length)
					{
						num2 = 3;
						continue;
					}
					float num4 = base.ᜀ(A_0, A_1, A_2);
					A_1 += A_2;
					array[num3] = num4;
					num3++;
					num2 = 2;
					continue;
				}
				}
				IL_004B:
				if (A_0 != null)
				{
					array = new float[6];
					int num3 = 0;
					num2 = 1;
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
				goto IL_004B;
				IL_00CC:
				num2 = 4;
			}
			IL_0073:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ued88\uea8a歷\uee8e", num));
			IL_00EA:
			return new Matrix(array[0], array[1], array[2], array[3], array[4], array[5]);
		}
		}
	}

	// Token: 0x06003C98 RID: 15512 RVA: 0x00318AE8 File Offset: 0x00317AE8
	private new CombineMode ᜄ(int A_0)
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
		return (CombineMode)((A_0 >> 8) & 255);
	}

	// Token: 0x06003C99 RID: 15513 RVA: 0x00318B30 File Offset: 0x00317B30
	private new MatrixOrder ᜃ(int A_0)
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
			if ((A_0 & 8192) != 0)
			{
				return MatrixOrder.Append;
			}
			break;
		}
		return MatrixOrder.Prepend;
	}

	// Token: 0x06003C9A RID: 15514 RVA: 0x00318B7C File Offset: 0x00317B7C
	private new float[] ᜃ(byte[] A_0, ref int A_1, int A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num2 = 2;
						continue;
					}
					if (true)
					{
					}
					float num5 = base.ᜀ(A_0, A_1, A_2);
					A_1 += A_2;
					float[] array;
					array[num3] = num5;
					num3++;
					num2 = 5;
					continue;
				}
				case 2:
				{
					float[] array;
					return array;
				}
				case 3:
					goto IL_00DF;
				case 4:
					goto IL_0073;
				case 5:
					goto IL_00DF;
				}
				IL_004B:
				if (A_0 != null)
				{
					int num4 = BitConverter.ToInt32(A_0, A_1);
					A_1 += sprἈ.ᜂ;
					float[] array = new float[num4];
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
					num2 = 4;
					continue;
				}
				goto IL_004B;
				IL_00DF:
				num2 = 1;
			}
			IL_0073:
			throw new ArgumentNullException(PdfNamedAction.b("\uef8a\uec8cﮎ\uf090", num));
		}
		}
	}

	// Token: 0x06003C9B RID: 15515 RVA: 0x00318C88 File Offset: 0x00317C88
	private new void ᜀ(byte[] A_0, EmfPlusRecordType A_1)
	{
		for (;;)
		{
			IL_0046:
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0046;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0052;
				case 1:
					if (num >= A_0.Length)
					{
						num2 = 2;
						continue;
					}
					num++;
					num2 = 3;
					continue;
				case 2:
					return;
				case 3:
					goto IL_0052;
				}
				break;
				IL_0052:
				num2 = 1;
			}
		}
	}

	// Token: 0x06003C9C RID: 15516 RVA: 0x00318D10 File Offset: 0x00317D10
	private new GraphicsPath ᜂ(byte[] A_0, ref int A_1, int A_2)
	{
		int num = 6;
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
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue083\ue785ﲇ\ueb89", num));
			}
			break;
		}
		BitConverter.ToInt32(A_0, A_1);
		A_1 += sprἈ.ᜂ;
		return this.ᜍ(A_0, ref A_1);
	}

	// Token: 0x06003C9D RID: 15517 RVA: 0x00318D8C File Offset: 0x00317D8C
	private new Region ᜁ(byte[] A_0, ref int A_1, int A_2)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				ObjectRegionInitState objectRegionInitState;
				Region region;
				switch (num2)
				{
				case 0:
					switch (objectRegionInitState)
					{
					case ObjectRegionInitState.Rectangle:
					{
						RectangleF rectangleF = this.ᜅ(A_0, ref A_1, A_2);
						region = new Region(rectangleF);
						num2 = 4;
						continue;
					}
					case ObjectRegionInitState.GraphpicsPath:
					{
						GraphicsPath graphicsPath = this.ᜂ(A_0, ref A_1, A_2);
						num2 = 8;
						continue;
					}
					case ObjectRegionInitState.Empty:
						region = new Region(RectangleF.Empty);
						region.MakeEmpty();
						num2 = 3;
						continue;
					case ObjectRegionInitState.Infinity:
						region = new Region();
						region.MakeInfinite();
						num2 = 10;
						continue;
					default:
						num2 = 7;
						continue;
					}
					break;
				case 1:
					return region;
				case 3:
					return region;
				case 4:
					return region;
				case 5:
					return region;
				case 6:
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
						GraphicsPath graphicsPath;
						region = new Region(graphicsPath);
						num2 = 1;
						continue;
					}
					}
					break;
				case 7:
					num2 = 5;
					continue;
				case 8:
				{
					GraphicsPath graphicsPath;
					if (graphicsPath != null)
					{
						num2 = 6;
						continue;
					}
					return region;
				}
				case 9:
					goto IL_0069;
				case 10:
					return region;
				}
				IL_005D:
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				region = null;
				int num3 = BitConverter.ToInt32(A_0, A_1);
				A_1 += sprἈ.ᜂ;
				ObjectRegionInitState objectRegionInitState2 = (ObjectRegionInitState)num3;
				objectRegionInitState = objectRegionInitState2;
				num2 = 0;
				continue;
				goto IL_005D;
			}
			IL_0069:
			throw new ArgumentNullException(PdfNamedAction.b("\ue782\ue484\uf386\ue888", num));
		}
		}
	}

	// Token: 0x06003C9E RID: 15518 RVA: 0x00318F3C File Offset: 0x00317F3C
	private new Region ᜀ(Region A_0, Region A_1, CombineMode A_2)
	{
		int num = 4;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch (A_2)
				{
				case CombineMode.Replace:
					A_0 = A_1.Clone();
					num2 = 6;
					continue;
				case CombineMode.Intersect:
					A_0.Intersect(A_1);
					num2 = 7;
					continue;
				case CombineMode.Union:
					A_0.Union(A_1);
					num2 = 11;
					continue;
				case CombineMode.Xor:
					A_0.Xor(A_1);
					num2 = 12;
					continue;
				case CombineMode.Exclude:
					A_0.Exclude(A_1);
					num2 = 10;
					continue;
				case CombineMode.Complement:
					A_0.Complement(A_1);
					num2 = 3;
					continue;
				default:
					num2 = 4;
					continue;
				}
				break;
			case 2:
				goto IL_00B0;
			case 3:
				goto IL_0087;
			case 4:
				num2 = 5;
				continue;
			case 5:
				goto IL_0117;
			case 6:
				goto IL_00F0;
			case 7:
				goto IL_0073;
			case 8:
				goto IL_0062;
			case 9:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 0;
				continue;
			case 10:
				goto IL_0142;
			case 11:
				goto IL_00C4;
			case 12:
				goto IL_0107;
			}
			if (A_0 == null)
			{
				num2 = 8;
			}
			else
			{
				num2 = 9;
			}
		}
		IL_0062:
		throw new ArgumentNullException(PdfNamedAction.b("\uf181\uf683\ue585\uda87\uef89\ueb8b\ue78dﾏﲑ", num));
		IL_0073:
		return A_0;
		IL_0087:
		if (true)
		{
		}
		return A_0;
		IL_00B0:
		throw new ArgumentNullException(PdfNamedAction.b("\ue681\uf783\uf285\uda87\uef89\ueb8b\ue78dﾏﲑ", num));
		IL_00C4:
		IL_00F0:
		IL_0107:
		IL_0117:
		return A_0;
		IL_0142:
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
		return A_0;
	}

	// Token: 0x06003C9F RID: 15519 RVA: 0x003190E8 File Offset: 0x003180E8
	private new int ᜂ(int A_0)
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
		return A_0 & 255;
	}

	// Token: 0x06003CA0 RID: 15520 RVA: 0x0031912C File Offset: 0x0031812C
	private new bool ᜁ(int A_0)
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
		return (A_0 & 32768) > 0;
	}

	// Token: 0x06003CA1 RID: 15521 RVA: 0x00319174 File Offset: 0x00318174
	private new FillMode ᜀ(int A_0)
	{
		int num = 1;
		FillMode fillMode;
		for (;;)
		{
			switch (num)
			{
			case 0:
				fillMode = FillMode.Winding;
				num = 3;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			case 2:
				return fillMode;
			case 3:
				return fillMode;
			}
			if ((A_0 & 8192) != 0)
			{
				num = 0;
			}
			else
			{
				fillMode = FillMode.Alternate;
				num = 2;
			}
		}
		return fillMode;
	}

	// Token: 0x06003CA2 RID: 15522 RVA: 0x003191FC File Offset: 0x003181FC
	private new Brush ᜀ(byte[] A_0, ref int A_1, int A_2)
	{
		Brush brush;
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					return brush;
				case 2:
				{
					Color color = this.ᜁ(A_0, ref A_1);
					brush = new SolidBrush(color);
					if (true)
					{
					}
					num = 3;
					continue;
				}
				case 3:
					return brush;
				}
				if (this.ᜁ(A_2))
				{
					num = 2;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
					{
						if (false)
						{
						}
						int num2 = BitConverter.ToInt32(A_0, A_1);
						A_1 += sprἈ.ᜂ;
						brush = this.ᜄ().ᜀ(num2);
						num = 1;
						break;
					}
					}
				}
			}
		}
		return brush;
	}

	// Token: 0x06003CA3 RID: 15523 RVA: 0x003192B4 File Offset: 0x003182B4
	private new Rectangle ᜀ(byte[] A_0, ref int A_1)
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
		int num = sprἈ.ᜂ;
		int num2 = BitConverter.ToInt32(A_0, A_1);
		A_1 += num;
		int num3 = BitConverter.ToInt32(A_0, A_1);
		A_1 += num;
		int num4 = BitConverter.ToInt32(A_0, A_1);
		A_1 += num;
		int num5 = BitConverter.ToInt32(A_0, A_1);
		A_1 += num;
		Rectangle rectangle = new Rectangle(num2, num3, num4, num5);
		return rectangle;
	}

	// Token: 0x06003CA4 RID: 15524 RVA: 0x00319340 File Offset: 0x00318340
	private new void ᜀ(EmfPlusRecordType A_0, int A_1, int A_2, IntPtr A_3, PlayRecordCallback A_4)
	{
		int num = 11;
		for (;;)
		{
			bool flag;
			bool flag2;
			switch (num)
			{
			case 0:
				num = 10;
				continue;
			case 1:
				if (A_0 >= EmfPlusRecordType.EmfHeader)
				{
					num = 0;
					continue;
				}
				if (true)
				{
				}
				num = 3;
				continue;
			case 2:
				goto IL_00B4;
			case 3:
				flag = false;
				goto IL_0112;
			case 4:
				if (this.ᜊ)
				{
					num = 5;
					continue;
				}
				return;
			case 5:
				num = 1;
				continue;
			case 6:
				if (this.ᜁ() != MetafileType.EmfPlusDual)
				{
					num = 2;
					continue;
				}
				goto IL_00BE;
			case 7:
				goto IL_0054;
			case 8:
				if (!flag2)
				{
					num = 12;
					continue;
				}
				base.ᜂ(A_0, A_1, A_2, A_3, A_4);
				num = 9;
				continue;
			case 9:
				goto IL_0074;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0054;
				default:
					if (false)
					{
					}
					flag = A_0 <= EmfPlusRecordType.EmfCreateColorSpaceW;
					goto IL_0112;
				}
				break;
			case 12:
				goto IL_0139;
			}
			if (A_0 == EmfPlusRecordType.GetDC)
			{
				num = 7;
				continue;
			}
			goto IL_00BE;
			IL_0054:
			num = 6;
			continue;
			IL_00BE:
			num = 4;
			continue;
			IL_0112:
			flag2 = flag;
			num = 8;
		}
		IL_0074:
		return;
		IL_00B4:
		this.ᜊ = true;
		return;
		IL_0139:
		this.ᜊ = false;
	}

	// Token: 0x06003CA5 RID: 15525 RVA: 0x003194A4 File Offset: 0x003184A4
	private new bool ᜀ(RectangleF A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 5;
				continue;
			case 1:
				if (!float.IsNaN(A_0.Y))
				{
					num = 0;
					continue;
				}
				return false;
			case 2:
				goto IL_009F;
			case 3:
				if (true)
				{
				}
				num = 1;
				continue;
			case 5:
				if (!float.IsNaN(A_0.Width))
				{
					num = 2;
					continue;
				}
				return false;
			}
			IL_0028:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0028;
			default:
				if (false)
				{
				}
				if (float.IsNaN(A_0.X))
				{
					return false;
				}
				num = 3;
				break;
			}
		}
		IL_009F:
		return !float.IsNaN(A_0.Height);
	}

	// Token: 0x06003CA6 RID: 15526 RVA: 0x0031957C File Offset: 0x0031857C
	private new void ᜀ(Image A_0, out MemoryStream A_1)
	{
		int num = 15;
		try
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0068:
					global::System.Drawing.Imaging.Encoder quality = global::System.Drawing.Imaging.Encoder.Quality;
					int num2 = 100;
					EncoderParameter encoderParameter = new EncoderParameter(quality, (long)num2);
					EncoderParameters encoderParameters = new EncoderParameters(1);
					encoderParameters.Param[0] = encoderParameter;
					ImageCodecInfo[] imageEncoders = ImageCodecInfo.GetImageEncoders();
					ImageCodecInfo imageCodecInfo = null;
					A_1 = new MemoryStream();
					ImageCodecInfo[] array = imageEncoders;
					int num3 = 0;
					int num4 = 3;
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
							switch (num4)
							{
							case 0:
								goto IL_00BF;
							case 1:
							{
								if (num3 >= array.Length)
								{
									num4 = 9;
									continue;
								}
								ImageCodecInfo imageCodecInfo2 = array[num3];
								if (true)
								{
								}
								num4 = 6;
								continue;
							}
							case 2:
								goto IL_015B;
							case 3:
								goto IL_015B;
							case 4:
								goto IL_00B3;
							case 5:
								A_0.Save(A_1, imageCodecInfo, encoderParameters);
								num4 = 7;
								continue;
							case 6:
							{
								ImageCodecInfo imageCodecInfo2;
								if (imageCodecInfo2.MimeType == PdfNamedAction.b("\ue48c\ue28e\uf090\uf492\uf094뢖\ue998\uf59a煮", num))
								{
									num4 = 10;
									continue;
								}
								num3++;
								num4 = 2;
								continue;
							}
							case 7:
								goto IL_0183;
							case 8:
								goto IL_018F;
							case 9:
								goto IL_00B3;
							case 10:
							{
								ImageCodecInfo imageCodecInfo2;
								imageCodecInfo = imageCodecInfo2;
								num4 = 4;
								continue;
							}
							}
							goto IL_0068;
							IL_00B3:
							num4 = 0;
							continue;
							IL_015B:
							num4 = 1;
							continue;
						}
						IL_00BF:
						if (imageCodecInfo != null)
						{
							num4 = 5;
							continue;
						}
						IL_0183:
						num4 = 8;
					}
				}
				IL_018F:
				break;
			}
		}
		catch (Exception)
		{
			A_1 = null;
		}
	}

	// Token: 0x06003CA7 RID: 15527 RVA: 0x00319748 File Offset: 0x00318748
	private new bool ᜀ(string A_0)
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
				IL_0098:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				goto IL_0057;
			}
			int num2;
			char c;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					if (num2 >= A_0.Length)
					{
						num = 8;
						continue;
					}
					goto IL_0090;
				case 1:
				{
					bool flag;
					return flag;
				}
				case 2:
					if (c >= '\u0900')
					{
						num = 3;
						continue;
					}
					goto IL_00E3;
				case 3:
					num = 4;
					continue;
				case 4:
					if (c <= 'ॿ')
					{
						num = 6;
						continue;
					}
					goto IL_00E3;
				case 5:
					goto IL_0066;
				case 6:
				{
					if (true)
					{
					}
					bool flag = true;
					num = 1;
					continue;
				}
				case 7:
					goto IL_0066;
				case 8:
					return false;
				}
				goto IL_0057;
				IL_0066:
				num = 0;
				continue;
				IL_00E3:
				num2++;
				num = 5;
			}
			return false;
			IL_0090:
			c = A_0[num2];
			goto IL_0098;
			IL_0057:
			num2 = 0;
			num = 7;
			goto IL_002C;
		}
		}
	}

	// Token: 0x04002BA3 RID: 11171
	private new const int ᜀ = 268435456;

	// Token: 0x04002BA4 RID: 11172
	private new const int ᜁ = 65280;

	// Token: 0x04002BA5 RID: 11173
	private new const int ᜂ = 255;

	// Token: 0x04002BA6 RID: 11174
	private new const int ᜃ = 8192;

	// Token: 0x04002BA7 RID: 11175
	private new const int ᜄ = 32768;

	// Token: 0x04002BA8 RID: 11176
	private new const int ᜅ = 16384;

	// Token: 0x04002BA9 RID: 11177
	private spr\u1B6E ᜆ = new spr\u1B6E();

	// Token: 0x04002BAA RID: 11178
	private PdfUnitConvertor ᜇ;

	// Token: 0x04002BAB RID: 11179
	private PdfUnitConvertor ᜈ;

	// Token: 0x04002BAC RID: 11180
	private MetafileType ᜉ;

	// Token: 0x04002BAD RID: 11181
	private bool ᜊ;

	// Token: 0x04002BAE RID: 11182
	private GraphicsPath ᜋ;
}
