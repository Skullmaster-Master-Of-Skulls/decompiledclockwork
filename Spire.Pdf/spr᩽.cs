using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;

// Token: 0x0200067F RID: 1663
internal class spr\u1A7D : sprᢿ
{
	// Token: 0x0600304D RID: 12365 RVA: 0x00281880 File Offset: 0x00280880
	static spr\u1A7D()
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
		spr\u1A7D.ᜀ = new StringFormat(StringFormat.GenericTypographic);
		spr\u1A7D.ᜀ.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
	}

	// Token: 0x0600304E RID: 12366 RVA: 0x002818E0 File Offset: 0x002808E0
	public spr\u1A7D()
		: this(null)
	{
	}

	// Token: 0x0600304F RID: 12367 RVA: 0x002818F4 File Offset: 0x002808F4
	public spr\u1A7D(sprά A_0)
	{
		this.ᜄ = ((A_0 != null) ? A_0 : spr᭐.ᜀ);
	}

	// Token: 0x06003050 RID: 12368 RVA: 0x00281940 File Offset: 0x00280940
	public void ᜀ(spr᪑ A_0, Graphics A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			GraphicsUnit pageUnit;
			float pageScale;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0109;
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					pageUnit = A_1.PageUnit;
					A_1.PageUnit = GraphicsUnit.Point;
					pageScale = A_1.PageScale;
					A_1.PageScale = 1f;
					this.ᜅ = A_1;
					spr\u2058 spr_u = (this.ᜆ = new spr\u2058());
					num2 = 3;
					continue;
				}
				case 3:
					goto IL_014D;
				case 4:
					goto IL_005E;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 4;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_005E:
			throw new ArgumentNullException(PdfNamedAction.b("\ue687\ue589\ue88b\ueb8d", num));
			IL_00C6:
			throw new ArgumentNullException(PdfNamedAction.b("\uef87\uf889\ued8bﺍ\uf88fﮑ\uf793\ue595", num));
			IL_0109:
			goto IL_00C6;
			IL_014D:
			try
			{
				A_0.ᜀ(this);
				goto IL_0152;
			}
			finally
			{
				num2 = 2;
				for (;;)
				{
					spr\u2058 spr_u;
					switch (num2)
					{
					case 0:
						goto IL_00C3;
					case 1:
						((IDisposable)spr_u).Dispose();
						num2 = 0;
						continue;
					case 2:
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
						break;
					}
					if (spr_u == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_00C3:;
			}
			goto IL_00C6;
			IL_0152:
			A_1.PageScale = pageScale;
			A_1.PageUnit = pageUnit;
			return;
		}
		}
	}

	// Token: 0x06003051 RID: 12369 RVA: 0x00281AC0 File Offset: 0x00280AC0
	public SizeF ᜀ(spr᪑ A_0, SizeF A_1, Graphics A_2, float A_3, float A_4, float A_5)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_2 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 2;
				continue;
			case 2:
				if (A_5 <= 0f)
				{
					num2 = 5;
					continue;
				}
				goto IL_00E7;
			case 3:
				goto IL_00E5;
			case 4:
				goto IL_003F;
			case 5:
				goto IL_005D;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_003F:
		goto IL_008F;
		IL_005D:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008F:
			throw new ArgumentNullException(PdfNamedAction.b("ﾎ\ue290", num));
		default:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﲎ\uf290\uf292璉\uf296", num));
		}
		IL_00E5:
		throw new ArgumentNullException(PdfNamedAction.b("\ue88e\ue390\uf292\ue594ﾖ\uf098\uf89a\uee9c", num));
		IL_00E7:
		Matrix matrix = spr\u1A7D.ᜀ(A_2, A_3, A_4);
		matrix.Scale(A_5, A_5, MatrixOrder.Prepend);
		Matrix transform = A_2.Transform;
		A_2.Transform = matrix;
		this.ᜀ(A_0, A_2);
		A_2.Transform = transform;
		PointF pointF = spr\u1A7D.ᜀ(A_1.ToPointF(), A_2);
		return new SizeF(pointF.X * A_5, pointF.Y * A_5);
	}

	// Token: 0x06003052 RID: 12370 RVA: 0x00281C10 File Offset: 0x00280C10
	public float ᜀ(spr᪑ A_0, SizeF A_1, Graphics A_2, float A_3, float A_4, float A_5, float A_6)
	{
		int num = 16;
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
					goto IL_005F;
				case 1:
					goto IL_00A7;
				case 3:
					goto IL_0090;
				case 4:
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 7;
					continue;
				case 5:
					goto IL_00F2;
				case 6:
					if (A_6 <= 0f)
					{
						num2 = 5;
						continue;
					}
					goto IL_012C;
				case 7:
					if (A_5 <= 0f)
					{
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 4;
				}
			}
			IL_005F:
			throw new ArgumentNullException(PdfNamedAction.b("ﺍ\ue38f", num));
			IL_0090:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("轢憐\uf691\ue093ﺕ", num));
			IL_00A7:
			throw new ArgumentNullException(PdfNamedAction.b("\ue98d\ue28f\uf391\ue493ﺕ\uf197蓮\uef9b", num));
			IL_00F2:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_012C:
				Matrix matrix = spr\u1A7D.ᜀ(A_2, A_3, A_4);
				PointF pointF = spr\u1A7D.ᜁ(new PointF(A_5, A_6), A_2);
				float num3 = pointF.X / A_1.Width;
				float num4 = pointF.Y / A_1.Height;
				float num5 = Math.Min(num3, num4);
				matrix.Scale(num5, num5, MatrixOrder.Prepend);
				Matrix transform = A_2.Transform;
				A_2.Transform = matrix;
				this.ᜀ(A_0, A_2);
				A_2.Transform = transform;
				return num5;
			}
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue68d\uf58fﮑ\uf393ﺕ\uec97", num));
			}
			break;
		}
		}
	}

	// Token: 0x06003053 RID: 12371 RVA: 0x00281DBC File Offset: 0x00280DBC
	private static Matrix ᜀ(Graphics A_0, float A_1, float A_2)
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
		Matrix transform = A_0.Transform;
		PointF pointF = spr\u1A7D.ᜁ(new PointF(transform.OffsetX, transform.OffsetY), A_0);
		float[] elements = transform.Elements;
		Matrix matrix = new Matrix(elements[0], elements[1], elements[2], elements[3], pointF.X, pointF.Y);
		PointF pointF2 = spr\u1A7D.ᜁ(new PointF(A_1, A_2), A_0);
		matrix.Translate(pointF2.X, pointF2.Y, MatrixOrder.Prepend);
		return matrix;
	}

	// Token: 0x06003054 RID: 12372 RVA: 0x00281E64 File Offset: 0x00280E64
	private static PointF ᜁ(PointF A_0, Graphics A_1)
	{
		int num = 2;
		for (;;)
		{
			GraphicsUnit pageUnit = A_1.PageUnit;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (A_1.DpiY >= 300f)
					{
						if (true)
						{
						}
						num2 = 11;
						continue;
					}
					goto IL_0083;
				case 2:
					switch (pageUnit)
					{
					case GraphicsUnit.World:
					case GraphicsUnit.Point:
						goto IL_02C4;
					case GraphicsUnit.Display:
						num2 = 7;
						continue;
					case GraphicsUnit.Pixel:
						A_0.X = (float)spr\u1AD4.ᜄ((double)A_0.X, (double)A_1.DpiX);
						A_0.Y = (float)spr\u1AD4.ᜄ((double)A_0.Y, (double)A_1.DpiY);
						num2 = 10;
						continue;
					case GraphicsUnit.Inch:
						A_0.X = (float)spr\u1AD4.\u1717((double)A_0.X);
						A_0.Y = (float)spr\u1AD4.\u1717((double)A_0.Y);
						num2 = 4;
						continue;
					case GraphicsUnit.Document:
						A_0.X = (float)spr\u1AD4.ᜄ((double)A_0.X, 300.0);
						A_0.Y = (float)spr\u1AD4.ᜄ((double)A_0.Y, 300.0);
						num2 = 3;
						continue;
					case GraphicsUnit.Millimeter:
						A_0.X = (float)spr\u1AD4.\u1715((double)A_0.X);
						A_0.Y = (float)spr\u1AD4.\u1715((double)A_0.Y);
						num2 = 9;
						continue;
					default:
						num2 = 5;
						continue;
					}
					break;
				case 3:
					goto IL_017C;
				case 4:
					goto IL_0130;
				case 5:
					goto IL_0181;
				case 6:
					goto IL_00C6;
				case 7:
					if (A_1.DpiX >= 300f)
					{
						num2 = 0;
						continue;
					}
					goto IL_0083;
				case 8:
					goto IL_01F4;
				case 9:
					goto IL_0294;
				case 10:
					goto IL_0250;
				case 11:
					A_0.X = (float)spr\u1AD4.ᜄ((double)A_0.X, 100.0);
					A_0.Y = (float)spr\u1AD4.ᜄ((double)A_0.Y, 100.0);
					num2 = 8;
					continue;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0181;
					default:
						goto IL_01A2;
					}
					break;
				}
				break;
				IL_0083:
				A_0.X = (float)spr\u1AD4.ᜄ((double)A_0.X, (double)A_1.DpiX);
				A_0.Y = (float)spr\u1AD4.ᜄ((double)A_0.Y, (double)A_1.DpiY);
				num2 = 6;
				continue;
				IL_0181:
				num2 = 12;
			}
		}
		IL_00C6:
		IL_0130:
		IL_017C:
		goto IL_02C4;
		IL_01A2:
		if (false)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("핿\uec81\uef83\ue885\ue787ﶉ\ue28b꺍\uf78f\ue091\uf593\ue695\uf097\uf399ﾛ\ued9d肟힡쪣쾥\udca7蒩", num));
		IL_01F4:
		IL_0250:
		IL_0294:
		IL_02C4:
		return new PointF(A_0.X * A_1.PageScale, A_0.Y * A_1.PageScale);
	}

	// Token: 0x06003055 RID: 12373 RVA: 0x00282158 File Offset: 0x00281158
	private static PointF ᜀ(PointF A_0, Graphics A_1)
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
		PointF pointF = spr\u1A7D.ᜁ(new PointF(1f, 1f), A_1);
		return new PointF(A_0.X / pointF.X, A_0.Y / pointF.Y);
	}

	// Token: 0x06003056 RID: 12374 RVA: 0x002821CC File Offset: 0x002811CC
	public override void ᜀ(spr\u23EB A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			for (;;)
			{
				PointF pointF;
				GraphicsPath graphicsPath;
				switch (num)
				{
				case 0:
					if (A_0.ᜐ().ᜍ())
					{
						if (true)
						{
						}
						num = 7;
						continue;
					}
					goto IL_028E;
				case 1:
					if (spr\u2262.ᜀ(A_0.\u1714(), spr\u2262.ទ))
					{
						num = 4;
						continue;
					}
					goto IL_006F;
				case 2:
					try
					{
						Matrix matrix;
						this.ᜅ.MultiplyTransform(matrix, MatrixOrder.Prepend);
						goto IL_028E;
					}
					finally
					{
						num = 2;
						for (;;)
						{
							Matrix matrix;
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
									goto IL_0326;
								case 1:
									goto IL_0315;
								}
								if (matrix != null)
								{
									num = 1;
									continue;
								}
								goto IL_0328;
							}
							IL_0315:
							((IDisposable)matrix).Dispose();
							num = 0;
						}
						IL_0326:
						IL_0328:;
					}
					goto IL_0329;
				case 4:
				{
					spr\u253E spr_u253E = new spr\u253E(A_0.\u1714());
					Brush brush = spr\u23C3.ᜀ(spr_u253E);
					num = 5;
					continue;
				}
				case 5:
					try
					{
						Font font = spr\u1CC9.ᜀ(A_0.ᜐ(), this.ᜆ);
						try
						{
							Brush brush;
							this.ᜅ.DrawString(A_0.ᜈ(), font, brush, pointF, spr\u1A7D.ᜀ);
						}
						finally
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_03AF;
								case 2:
									((IDisposable)font).Dispose();
									num = 1;
									continue;
								}
								if (font == null)
								{
									break;
								}
								num = 2;
							}
							IL_03AF:;
						}
						goto IL_006F;
					}
					finally
					{
						num = 0;
						for (;;)
						{
							Brush brush;
							switch (num)
							{
							case 1:
								goto IL_03F2;
							case 2:
								((IDisposable)brush).Dispose();
								num = 1;
								continue;
							}
							if (brush == null)
							{
								break;
							}
							num = 2;
						}
						IL_03F2:;
					}
					return;
				case 6:
					goto IL_0329;
				case 7:
				{
					Matrix matrix = spr\u20AD.ᜁ(A_0.ᜋ());
					num = 2;
					continue;
				}
				case 8:
					return;
				case 9:
					try
					{
						for (;;)
						{
							Font font2 = spr\u1CC9.ᜀ(A_0.ᜐ(), this.ᜆ);
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									try
									{
										Pen pen;
										this.ᜅ.DrawPath(pen, graphicsPath);
									}
									finally
									{
										num = 1;
										for (;;)
										{
											Pen pen;
											switch (num)
											{
											case 0:
												((IDisposable)pen).Dispose();
												num = 2;
												continue;
											case 2:
												goto IL_01EF;
											}
											if (pen == null)
											{
												break;
											}
											num = 0;
										}
										IL_01EF:;
									}
									num = 1;
									continue;
								case 1:
									goto IL_01FE;
								case 2:
								{
									try
									{
										graphicsPath.AddString(A_0.\u1712(), font2.FontFamily, (int)font2.Style, A_0.ᜐ().ᜐ(), pointF, spr\u1A7D.ᜀ);
									}
									finally
									{
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 1:
												((IDisposable)font2).Dispose();
												num = 2;
												continue;
											case 2:
												goto IL_017A;
											}
											if (font2 == null)
											{
												break;
											}
											num = 1;
										}
										IL_017A:;
									}
									spr\u23F1 spr_u23F = new spr\u23F1(A_0.ᜌ());
									Pen pen = spr\u24C2.ᜀ(spr_u23F);
									num = 0;
									continue;
								}
								}
								break;
							}
						}
						IL_01FE:
						goto IL_03F6;
					}
					finally
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0240;
							case 1:
								((IDisposable)graphicsPath).Dispose();
								num = 0;
								continue;
							}
							if (graphicsPath == null)
							{
								break;
							}
							num = 1;
						}
						IL_0240:;
					}
					goto IL_0243;
				case 10:
					if (spr\u2262.ᜀ(A_0.ᜌ(), spr\u2262.ទ))
					{
						num = 6;
						continue;
					}
					goto IL_03F6;
				}
				if (A_0.ᜐ().ᜐ() < 0.1f)
				{
					num = 8;
					continue;
				}
				goto IL_0243;
				IL_006F:
				num = 10;
				continue;
				IL_0243:
				this.ᜂ(A_0);
				pointF = this.ᜃ(A_0);
				num = 0;
				continue;
				IL_028E:
				num = 1;
				continue;
				IL_0329:
				graphicsPath = new GraphicsPath();
				num = 9;
			}
			return;
			IL_03F6:
			this.ᜁ(A_0);
			A_0.ᜐ().ᜊ().ᜎ();
			return;
		}
		}
	}

	// Token: 0x06003057 RID: 12375 RVA: 0x0028267C File Offset: 0x0028167C
	private PointF ᜃ(spr\u23EB A_0)
	{
		int num = 6;
		PointF pointF;
		for (;;)
		{
			if (true)
			{
			}
			pointF = new PointF(A_0.ᜍ(), A_0.ᜉ());
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0040;
				case 1:
					return pointF;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0040;
					default:
						if (false)
						{
						}
						pointF.Y = -(A_0.ᜐ().ᜐ() + A_0.ᜐ().ᜃ() * 2f - A_0.ᜐ().ᜑ());
						num2 = 1;
						continue;
					}
					break;
				}
				break;
				IL_0040:
				if (!(A_0.ᜐ().ᜀ() == PdfNamedAction.b("잃\ue785\ue587\ue889ﺋ\ue78d\uf18f늑\ud993\uf795\uec97\uf299", num)))
				{
					return pointF;
				}
				num2 = 2;
			}
		}
		return pointF;
	}

	// Token: 0x06003058 RID: 12376 RVA: 0x00282758 File Offset: 0x00281758
	public override void ᜀ(spr\u24A6 A_0)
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
		this.ᜁ(A_0);
	}

	// Token: 0x06003059 RID: 12377 RVA: 0x0028279C File Offset: 0x0028179C
	public override void ᜁ(spr\u24A6 A_0)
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
		this.ᜀ(A_0);
	}

	// Token: 0x0600305A RID: 12378 RVA: 0x002827E0 File Offset: 0x002817E0
	public override void ᜀ(spr\u1B70 A_0)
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
		this.ᜁ(A_0);
		this.ᜃ.ᜀ(A_0);
	}

	// Token: 0x0600305B RID: 12379 RVA: 0x00282830 File Offset: 0x00281830
	public override void ᜂ(spr\u1B70 A_0)
	{
		this.ᜃ.ᜂ(A_0);
		GraphicsPath graphicsPath = this.ᜃ.ᜀ();
		try
		{
			int num = 1;
			for (;;)
			{
				Brush brush;
				switch (num)
				{
				case 0:
				{
					Pen pen = spr\u24C2.ᜀ(A_0.ᜆ());
					num = 6;
					continue;
				}
				case 2:
					try
					{
						if (true)
						{
						}
						this.ᜅ.FillPath(brush, graphicsPath);
						goto IL_0152;
					}
					finally
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_00AF;
							case 2:
								((IDisposable)brush).Dispose();
								num = 1;
								continue;
							}
							if (brush == null)
							{
								break;
							}
							num = 2;
						}
						IL_00AF:;
					}
					goto Block_4;
				case 3:
					if (A_0.ᜆ() != null)
					{
						num = 0;
						continue;
					}
					goto IL_0172;
				case 4:
					goto IL_017D;
				case 5:
					goto IL_011A;
				case 6:
					goto IL_00B2;
				}
				if (A_0.ᜅ() != null)
				{
					num = 5;
					continue;
				}
				goto IL_0152;
				IL_011A:
				brush = spr\u23C3.ᜀ(A_0.ᜅ());
				num = 2;
				continue;
				Block_4:
				try
				{
					IL_00B2:
					Pen pen;
					this.ᜅ.DrawPath(pen, graphicsPath);
					goto IL_0172;
				}
				finally
				{
					num = 1;
					for (;;)
					{
						Pen pen;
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
								goto IL_0107;
							case 2:
								goto IL_0117;
							}
							if (pen != null)
							{
								num = 0;
								continue;
							}
							goto IL_0119;
						}
						IL_0107:
						((IDisposable)pen).Dispose();
						num = 2;
					}
					IL_0117:
					IL_0119:;
				}
				goto IL_011A;
				IL_0152:
				num = 3;
				continue;
				IL_0172:
				num = 4;
			}
			IL_017D:;
		}
		finally
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_01B6;
				case 2:
					((IDisposable)graphicsPath).Dispose();
					num = 0;
					continue;
				}
				if (graphicsPath == null)
				{
					break;
				}
				num = 2;
			}
			IL_01B6:;
		}
		this.ᜀ(A_0);
	}

	// Token: 0x0600305C RID: 12380 RVA: 0x00282A54 File Offset: 0x00281A54
	public override void ᜀ(spr\u1926 A_0)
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
		this.ᜃ.ᜀ(A_0);
	}

	// Token: 0x0600305D RID: 12381 RVA: 0x00282A9C File Offset: 0x00281A9C
	public override void ᜁ(spr\u1926 A_0)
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
		this.ᜃ.ᜁ(A_0);
	}

	// Token: 0x0600305E RID: 12382 RVA: 0x00282AE4 File Offset: 0x00281AE4
	public override void ᜀ(sprᴎ A_0)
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
		this.ᜃ.ᜀ(A_0);
	}

	// Token: 0x0600305F RID: 12383 RVA: 0x00282B2C File Offset: 0x00281B2C
	public override void ᜀ(spr\u17F0 A_0)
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
		this.ᜃ.ᜀ(A_0);
	}

	// Token: 0x06003060 RID: 12384 RVA: 0x00282B74 File Offset: 0x00281B74
	public override void ᜀ(spr\u1DB3 A_0)
	{
		try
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
			this.ᜁ(A_0);
		}
		catch
		{
			this.ᜁ(spr\u1DB3.ᜀ(A_0));
		}
	}

	// Token: 0x06003061 RID: 12385 RVA: 0x00282BD8 File Offset: 0x00281BD8
	private void ᜁ(spr\u1DB3 A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u1F99.ᜀ(A_0, A_0.ᜃ());
			Image image = Image.FromStream(new MemoryStream(A_0.ᜅ()));
			try
			{
				for (;;)
				{
					sprᢕ sprᢕ = A_0.ᜆ();
					ImageAttributes imageAttributes = null;
					int num = 2;
					for (;;)
					{
						RectangleF rectangleF;
						switch (num)
						{
						case 0:
							goto IL_00D3;
						case 1:
							goto IL_019A;
						case 2:
							if (A_0.ᜈ() != null)
							{
								num = 6;
								continue;
							}
							goto IL_00D3;
						case 3:
							if (!sprᢕ.ᜀ(sprᢕ))
							{
								num = 5;
								continue;
							}
							goto IL_017C;
						case 4:
							goto IL_017C;
						case 5:
							rectangleF = sprᢕ.ᜀ(rectangleF);
							num = 4;
							continue;
						case 6:
							imageAttributes = new ImageAttributes();
							imageAttributes.SetColorKey(A_0.ᜈ().ᜂ().ᜈ(), A_0.ᜈ().ᜁ().ᜈ());
							num = 0;
							continue;
						}
						break;
						IL_00D3:
						GraphicsUnit graphicsUnit = GraphicsUnit.Pixel;
						rectangleF = image.GetBounds(ref graphicsUnit);
						RectangleF rectangleF2 = A_0.ᜉ();
						PointF[] array = new PointF[]
						{
							rectangleF2.Location,
							new PointF(rectangleF2.X + rectangleF2.Width, rectangleF2.Y),
							new PointF(rectangleF2.X, rectangleF2.Y + rectangleF2.Height)
						};
						num = 3;
						continue;
						IL_017C:
						this.ᜅ.DrawImage(image, array, rectangleF, graphicsUnit, imageAttributes);
						num = 1;
					}
				}
				IL_019A:;
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C6;
						default:
							goto IL_01ED;
						}
						break;
					case 1:
						goto IL_01C6;
					}
					if (image != null)
					{
						num = 1;
						continue;
					}
					goto IL_01F5;
					IL_01C6:
					((IDisposable)image).Dispose();
					num = 0;
				}
				IL_01ED:
				if (false)
				{
				}
				IL_01F5:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06003062 RID: 12386 RVA: 0x00282E00 File Offset: 0x00281E00
	private void ᜁ(spr\u24F9 A_0)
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
		this.ᜀ(A_0, spr\u2066.ᜁ(A_0), spr\u2066.ᜀ(A_0));
	}

	// Token: 0x06003063 RID: 12387 RVA: 0x00282E50 File Offset: 0x00281E50
	private void ᜂ(spr\u23EB A_0)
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
		this.ᜀ(A_0, true, spr\u2066.ᜀ(A_0));
	}

	// Token: 0x06003064 RID: 12388 RVA: 0x00282E9C File Offset: 0x00281E9C
	private void ᜁ(spr\u23EB A_0)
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
		this.ᜀ(true, spr\u2066.ᜀ(A_0));
	}

	// Token: 0x06003065 RID: 12389 RVA: 0x00282EE4 File Offset: 0x00281EE4
	private void ᜀ(spr\u24F9 A_0, bool A_1, bool A_2)
	{
		int num = 5;
		for (;;)
		{
			spr\u25FD spr_u25FD;
			Matrix matrix;
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				spr_u25FD = new spr\u25FD();
				goto IL_0161;
			case 1:
				goto IL_00F2;
			case 2:
				if (!spr\u25FD.ᜁ(A_0.ᜀ(), null))
				{
					num = 4;
					continue;
				}
				num = 0;
				continue;
			case 3:
				if (A_2)
				{
					num = 6;
					continue;
				}
				return;
			case 4:
				num = 9;
				continue;
			case 6:
			{
				this.ᜁ.Push(this.ᜅ.Clip.Clone());
				A_0.ᜁ().ᜀ(this.ᜃ);
				GraphicsPath graphicsPath = this.ᜃ.ᜀ();
				num = 7;
				continue;
			}
			case 7:
				try
				{
					GraphicsPath graphicsPath;
					this.ᜅ.SetClip(graphicsPath, CombineMode.Intersect);
					return;
				}
				finally
				{
					num = 0;
					for (;;)
					{
						GraphicsPath graphicsPath;
						switch (num)
						{
						case 1:
							goto IL_00EF;
						case 2:
							((IDisposable)graphicsPath).Dispose();
							num = 1;
							continue;
						}
						if (graphicsPath == null)
						{
							break;
						}
						num = 2;
					}
					IL_00EF:;
				}
				goto IL_00F2;
			case 8:
				try
				{
					this.ᜅ.MultiplyTransform(matrix, MatrixOrder.Prepend);
					goto IL_0140;
				}
				finally
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01C6;
							default:
								goto IL_01EC;
							}
							break;
						case 2:
							goto IL_01C6;
						}
						if (matrix != null)
						{
							num = 2;
							continue;
						}
						goto IL_01F4;
						IL_01C6:
						((IDisposable)matrix).Dispose();
						num = 1;
					}
					IL_01EC:
					if (false)
					{
					}
					IL_01F4:;
				}
				return;
			case 9:
				spr_u25FD = A_0.ᜀ();
				goto IL_0161;
			}
			if (A_1)
			{
				num = 1;
				continue;
			}
			goto IL_0140;
			IL_00F2:
			this.ᜂ.Push(this.ᜅ.Transform.Clone());
			num = 2;
			continue;
			IL_0140:
			num = 3;
			continue;
			IL_0161:
			spr\u25FD spr_u25FD2 = spr_u25FD;
			matrix = spr\u20AD.ᜁ(spr_u25FD2);
			num = 8;
		}
	}

	// Token: 0x06003066 RID: 12390 RVA: 0x00283104 File Offset: 0x00282104
	private void ᜀ(spr\u24F9 A_0)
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
		this.ᜀ(spr\u2066.ᜁ(A_0), spr\u2066.ᜀ(A_0));
	}

	// Token: 0x06003067 RID: 12391 RVA: 0x00283154 File Offset: 0x00282154
	private void ᜀ(bool A_0, bool A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0)
				{
					num = 4;
					continue;
				}
				return;
			case 1:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					this.ᜅ.Clip = (Region)this.ᜁ.Pop();
					num = 5;
					continue;
				}
				break;
			case 4:
				this.ᜅ.Transform = (Matrix)this.ᜂ.Pop();
				num = 1;
				continue;
			case 5:
				goto IL_005A;
			}
			if (A_1)
			{
				num = 2;
				continue;
			}
			IL_005A:
			num = 0;
		}
	}

	// Token: 0x06003068 RID: 12392 RVA: 0x00283228 File Offset: 0x00282228
	private void ᜀ(WarningTypeCore A_0, string A_1, string A_2)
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
		this.ᜄ.ᜀ(A_0, WarningSourceCore.Image, A_1, A_2);
	}

	// Token: 0x04002728 RID: 10024
	private new static readonly StringFormat ᜀ;

	// Token: 0x04002729 RID: 10025
	private new readonly Stack ᜁ = new Stack();

	// Token: 0x0400272A RID: 10026
	private new readonly Stack ᜂ = new Stack();

	// Token: 0x0400272B RID: 10027
	private readonly spr\u22F8 ᜃ = new spr\u22F8();

	// Token: 0x0400272C RID: 10028
	private readonly sprά ᜄ;

	// Token: 0x0400272D RID: 10029
	private Graphics ᜅ;

	// Token: 0x0400272E RID: 10030
	private spr\u2058 ᜆ;
}
