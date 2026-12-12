using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Spire.Pdf.Graphics;
using Spire.Xls;
using Spire.Xls.Core;

// Token: 0x02000011 RID: 17
internal class sprᯏ
{
	// Token: 0x06000062 RID: 98 RVA: 0x00004EF8 File Offset: 0x000030F8
	public static Metafile ᜀ(string A_0)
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
		return sprᯏ.ᜀ.ᜀ(A_0);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00004F3C File Offset: 0x0000313C
	private void ᜀ(PdfCanvas A_0, RectangleF A_1, Color A_2, Color A_3, GradientVariantsType A_4, PdfLinearGradientMode A_5)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			RectangleF empty;
			RectangleF empty2;
			PdfLinearGradientMode pdfLinearGradientMode2;
			for (;;)
			{
				PdfLinearGradientMode pdfLinearGradientMode;
				switch (num)
				{
				case 0:
					pdfLinearGradientMode = A_5;
					goto IL_02BC;
				case 1:
					goto IL_030B;
				case 2:
					pdfLinearGradientMode = PdfLinearGradientMode.Vertical;
					goto IL_02BC;
				case 3:
					num = 1;
					continue;
				case 4:
					goto IL_02FA;
				case 5:
					num = 4;
					continue;
				case 6:
					goto IL_0261;
				case 8:
					switch (A_5)
					{
					case PdfLinearGradientMode.BackwardDiagonal:
					case PdfLinearGradientMode.ForwardDiagonal:
						empty = new RectangleF(A_1.Left, A_1.Top, A_1.Width, A_1.Height / 2f + 1f);
						empty2 = new RectangleF(A_1.Left, A_1.Top + A_1.Height / 2f - 1f, A_1.Width, A_1.Height / 2f + 1f);
						num = 11;
						continue;
					case PdfLinearGradientMode.Horizontal:
						empty = new RectangleF(A_1.Left, A_1.Top, A_1.Width / 2f, A_1.Height);
						empty2 = new RectangleF(A_1.Left + A_1.Width / 2f, A_1.Top, A_1.Width / 2f, A_1.Height);
						num = 12;
						continue;
					case PdfLinearGradientMode.Vertical:
						empty = new RectangleF(A_1.Left, A_1.Top, A_1.Width, A_1.Height / 2f);
						empty2 = new RectangleF(A_1.Left, A_1.Top + A_1.Height / 2f, A_1.Width, A_1.Height / 2f);
						num = 6;
						continue;
					default:
						num = 5;
						continue;
					}
					break;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 10:
					switch (A_4)
					{
					case GradientVariantsType.ShadingVariants2:
						goto IL_029E;
					case GradientVariantsType.ShadingVariants3:
						empty = RectangleF.Empty;
						empty2 = RectangleF.Empty;
						num = 8;
						continue;
					default:
						num = 3;
						continue;
					}
					break;
				case 11:
					goto IL_01DE;
				case 12:
					goto IL_00F2;
				}
				if (A_5 != PdfLinearGradientMode.Horizontal)
				{
					num = 9;
					continue;
				}
				num = 0;
				continue;
				IL_02BC:
				pdfLinearGradientMode2 = pdfLinearGradientMode;
				num = 10;
			}
			IL_00F2:
			if (true)
			{
			}
			IL_01DE:
			IL_0261:
			IL_0263:
			PdfBrush pdfBrush = new PdfLinearGradientBrush(empty, A_2, A_3, pdfLinearGradientMode2);
			A_0.DrawRectangle(pdfBrush, empty);
			pdfBrush = new PdfLinearGradientBrush(empty2, A_3, A_2, pdfLinearGradientMode2);
			A_0.DrawRectangle(pdfBrush, empty2);
			return;
			IL_029E:
			pdfBrush = new PdfLinearGradientBrush(A_1, A_3, A_2, pdfLinearGradientMode2);
			A_0.DrawRectangle(pdfBrush, A_1);
			return;
			IL_02FA:
			goto IL_0263;
			IL_030B:
			pdfBrush = new PdfLinearGradientBrush(A_1, A_2, A_3, pdfLinearGradientMode2);
			A_0.DrawRectangle(pdfBrush, A_1);
			return;
		}
		}
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00005278 File Offset: 0x00003478
	public void ᜀ(spr\u192F A_0, RectangleF A_1, PdfCanvas A_2)
	{
		switch (0)
		{
		default:
		{
			IGradient gradient;
			Color backColor;
			Color foreColor;
			for (;;)
			{
				gradient = A_0.ᝐ();
				backColor = gradient.BackColor;
				foreColor = gradient.ForeColor;
				GradientStyleType gradientStyle = gradient.GradientStyle;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (gradient.GradientStyle == GradientStyleType.Diagonl_Up)
						{
							num = 1;
							continue;
						}
						double num2;
						A_2.RotateTransform((float)num2);
						float num3;
						A_2.TranslateTransform(0f, -num3);
						RectangleF rectangleF;
						this.ᜀ(A_2, rectangleF, backColor, foreColor, gradient.GradientVariant, PdfLinearGradientMode.BackwardDiagonal);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0074;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					}
					case 1:
					{
						double num2;
						A_2.RotateTransform(-(float)num2);
						float num4;
						A_2.TranslateTransform(-num4, 0f);
						RectangleF rectangleF;
						this.ᜀ(A_2, rectangleF, backColor, foreColor, gradient.GradientVariant, PdfLinearGradientMode.ForwardDiagonal);
						num = 4;
						continue;
					}
					case 2:
						return;
					case 3:
						switch (gradientStyle)
						{
						case GradientStyleType.Horizontal:
							goto IL_01A5;
						case GradientStyleType.Vertical:
							goto IL_0223;
						case GradientStyleType.Diagonl_Up:
						case GradientStyleType.Diagonl_Down:
						{
							double num2 = Math.Tanh((double)(A_1.Height / A_1.Width));
							double num5 = Math.Cos(num2);
							double num6 = Math.Sin(num2);
							float num7 = (float)((double)A_1.Width * num5 + (double)A_1.Height * num6);
							float num8 = (float)((double)A_1.Width * num6 + (double)A_1.Height * num5);
							float num4 = (float)((double)A_1.Height * num6);
							float num3 = (float)((double)A_1.Height * num5);
							RectangleF rectangleF = new RectangleF(0f, 0f, num7, num8);
							num2 = num2 / 3.141592653589793 * 180.0;
							A_2.Save();
							A_2.SetClip(A_1);
							A_2.TranslateTransform(A_1.X, A_1.Y);
							num = 0;
							continue;
						}
						case GradientStyleType.From_Corner:
						case GradientStyleType.From_Center:
							goto IL_0235;
						}
						goto IL_0074;
					case 4:
						goto IL_00B7;
					case 5:
						goto IL_0221;
					}
					break;
					IL_0074:
					num = 2;
				}
			}
			return;
			IL_00B7:
			goto IL_01B7;
			IL_01A5:
			this.ᜀ(A_2, A_1, backColor, foreColor, gradient.GradientVariant, PdfLinearGradientMode.Vertical);
			return;
			IL_01B7:
			A_2.Restore();
			return;
			IL_0221:
			goto IL_01B7;
			IL_0223:
			this.ᜀ(A_2, A_1, backColor, foreColor, gradient.GradientVariant, PdfLinearGradientMode.Horizontal);
			return;
			IL_0235:
			this.ᜀ(A_2, A_1, gradient.GradientStyle, gradient.GradientVariant, backColor, foreColor);
			return;
		}
		}
	}

	// Token: 0x06000065 RID: 101 RVA: 0x000054D0 File Offset: 0x000036D0
	public void ᜀ(PdfCanvas A_0, RectangleF A_1, GradientStyleType A_2, GradientVariantsType A_3, Color A_4, Color A_5)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Color color = A_4;
				A_4 = A_5;
				A_5 = color;
				float num = 2f;
				float num2 = 1f;
				A_0.Save();
				A_0.SetClip(A_1);
				RectangleF rectangleF = new RectangleF(A_1.Left - 1f, A_1.Top - 1f, A_1.Width + 2f, A_1.Height + 2f);
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch (A_3)
						{
						case GradientVariantsType.ShadingVariants1:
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
								PointF location = rectangleF.Location;
								PointF pointF = new PointF(rectangleF.Right, rectangleF.Top);
								PointF pointF2 = new PointF(rectangleF.Right, rectangleF.Bottom);
								PointF pointF3 = new PointF(rectangleF.Left, rectangleF.Bottom);
								PdfRadialGradientBrush pdfRadialGradientBrush = new PdfRadialGradientBrush(pointF2, num, location, num, A_4, A_5);
								A_0.DrawLine(new PdfPen(pdfRadialGradientBrush, num2), pointF2, location);
								PdfLinearGradientBrush pdfLinearGradientBrush = new PdfLinearGradientBrush(rectangleF, A_5, A_4, PdfLinearGradientMode.Horizontal);
								A_0.DrawPolygon(pdfLinearGradientBrush, new PointF[] { location, pointF, pointF2 });
								PdfLinearGradientBrush pdfLinearGradientBrush2 = new PdfLinearGradientBrush(rectangleF, A_5, A_4, PdfLinearGradientMode.Vertical);
								A_0.DrawPolygon(pdfLinearGradientBrush2, new PointF[] { location, pointF2, pointF3 });
								num3 = 3;
								continue;
							}
							}
							break;
						case GradientVariantsType.ShadingVariants2:
						{
							PointF location2 = rectangleF.Location;
							PointF pointF4 = new PointF(rectangleF.Right, rectangleF.Top);
							PointF pointF5 = new PointF(rectangleF.Right, rectangleF.Bottom);
							PointF pointF6 = new PointF(rectangleF.Left, rectangleF.Bottom);
							PdfRadialGradientBrush pdfRadialGradientBrush2 = new PdfRadialGradientBrush(pointF6, num, pointF4, num, A_4, A_5);
							A_0.DrawLine(new PdfPen(pdfRadialGradientBrush2, num2), pointF6, pointF4);
							PdfLinearGradientBrush pdfLinearGradientBrush3 = new PdfLinearGradientBrush(rectangleF, A_4, A_5, PdfLinearGradientMode.Horizontal);
							A_0.DrawPolygon(pdfLinearGradientBrush3, new PointF[] { location2, pointF4, pointF6 });
							PdfLinearGradientBrush pdfLinearGradientBrush4 = new PdfLinearGradientBrush(rectangleF, A_5, A_4, PdfLinearGradientMode.Vertical);
							A_0.DrawPolygon(pdfLinearGradientBrush4, new PointF[] { pointF4, pointF5, pointF6 });
							break;
						}
						case GradientVariantsType.ShadingVariants3:
						{
							if (true)
							{
							}
							PointF location3 = rectangleF.Location;
							PointF pointF7 = new PointF(rectangleF.Right, rectangleF.Top);
							PointF pointF8 = new PointF(rectangleF.Right, rectangleF.Bottom);
							PointF pointF9 = new PointF(rectangleF.Left, rectangleF.Bottom);
							PdfRadialGradientBrush pdfRadialGradientBrush3 = new PdfRadialGradientBrush(pointF7, num, pointF9, num, A_4, A_5);
							A_0.DrawLine(new PdfPen(pdfRadialGradientBrush3, num2), pointF7, pointF9);
							PdfLinearGradientBrush pdfLinearGradientBrush5 = new PdfLinearGradientBrush(rectangleF, A_4, A_5, PdfLinearGradientMode.Vertical);
							A_0.DrawPolygon(pdfLinearGradientBrush5, new PointF[] { location3, pointF7, pointF9 });
							PdfLinearGradientBrush pdfLinearGradientBrush6 = new PdfLinearGradientBrush(rectangleF, A_5, A_4, PdfLinearGradientMode.Horizontal);
							A_0.DrawPolygon(pdfLinearGradientBrush6, new PointF[] { pointF7, pointF8, pointF9 });
							num3 = 5;
							continue;
						}
						case GradientVariantsType.ShadingVariants4:
						{
							PointF location4 = rectangleF.Location;
							PointF pointF10 = new PointF(rectangleF.Right, rectangleF.Top);
							PointF pointF11 = new PointF(rectangleF.Right, rectangleF.Bottom);
							PointF pointF12 = new PointF(rectangleF.Left, rectangleF.Bottom);
							PdfRadialGradientBrush pdfRadialGradientBrush4 = new PdfRadialGradientBrush(location4, num, pointF11, num, A_4, A_5);
							A_0.DrawLine(new PdfPen(pdfRadialGradientBrush4, num2), location4, pointF11);
							PdfLinearGradientBrush pdfLinearGradientBrush7 = new PdfLinearGradientBrush(rectangleF, A_4, A_5, PdfLinearGradientMode.Horizontal);
							A_0.DrawPolygon(pdfLinearGradientBrush7, new PointF[] { location4, pointF11, pointF12 });
							PdfLinearGradientBrush pdfLinearGradientBrush8 = new PdfLinearGradientBrush(rectangleF, A_4, A_5, PdfLinearGradientMode.Vertical);
							A_0.DrawPolygon(pdfLinearGradientBrush8, new PointF[] { location4, pointF11, pointF10 });
							num3 = 8;
							continue;
						}
						default:
							num3 = 9;
							continue;
						}
						num3 = 6;
						continue;
					case 1:
						goto IL_07F1;
					case 2:
						if (A_2 == GradientStyleType.From_Center)
						{
							num3 = 4;
							continue;
						}
						num3 = 0;
						continue;
					case 3:
						goto IL_0347;
					case 4:
					{
						RectangleF rectangleF2 = new RectangleF(rectangleF.Left, rectangleF.Top, rectangleF.Width / 2f, rectangleF.Height);
						RectangleF rectangleF3 = new RectangleF(rectangleF.Left, rectangleF.Top, rectangleF.Width, rectangleF.Height / 2f);
						RectangleF rectangleF4 = new RectangleF(rectangleF.Left + rectangleF.Width / 2f, rectangleF.Top, rectangleF.Width / 2f, rectangleF.Height);
						RectangleF rectangleF5 = new RectangleF(rectangleF.Left, rectangleF.Top + rectangleF.Height / 2f, rectangleF.Width, rectangleF.Height / 2f);
						PointF pointF13 = new PointF(rectangleF4.Left, rectangleF3.Bottom);
						PointF location5 = rectangleF2.Location;
						PointF pointF14 = new PointF(rectangleF3.Right, rectangleF3.Top);
						PointF pointF15 = new PointF(rectangleF4.Right, rectangleF4.Bottom);
						PointF pointF16 = new PointF(rectangleF5.Left, rectangleF5.Bottom);
						PdfRadialGradientBrush pdfRadialGradientBrush5 = new PdfRadialGradientBrush(location5, num, pointF13, num, A_4, A_5);
						A_0.DrawLine(new PdfPen(pdfRadialGradientBrush5, num2), location5, pointF13);
						PdfRadialGradientBrush pdfRadialGradientBrush6 = new PdfRadialGradientBrush(pointF14, num, pointF13, num, A_4, A_5);
						A_0.DrawLine(new PdfPen(pdfRadialGradientBrush6, num2), pointF14, pointF13);
						PdfRadialGradientBrush pdfRadialGradientBrush7 = new PdfRadialGradientBrush(pointF15, num, pointF13, num, A_4, A_5);
						A_0.DrawLine(new PdfPen(pdfRadialGradientBrush7, num2), pointF15, pointF13);
						PdfRadialGradientBrush pdfRadialGradientBrush8 = new PdfRadialGradientBrush(pointF16, num, pointF13, num, A_4, A_5);
						A_0.DrawLine(new PdfPen(pdfRadialGradientBrush8, num2), pointF16, pointF13);
						PdfLinearGradientBrush pdfLinearGradientBrush9 = new PdfLinearGradientBrush(rectangleF2, A_4, A_5, PdfLinearGradientMode.Horizontal);
						A_0.DrawPolygon(pdfLinearGradientBrush9, new PointF[] { pointF13, location5, pointF16 });
						PdfLinearGradientBrush pdfLinearGradientBrush10 = new PdfLinearGradientBrush(rectangleF3, A_4, A_5, PdfLinearGradientMode.Vertical);
						A_0.DrawPolygon(pdfLinearGradientBrush10, new PointF[] { pointF13, location5, pointF14 });
						PdfLinearGradientBrush pdfLinearGradientBrush11 = new PdfLinearGradientBrush(rectangleF4, A_5, A_4, PdfLinearGradientMode.Horizontal);
						A_0.DrawPolygon(pdfLinearGradientBrush11, new PointF[] { pointF13, pointF14, pointF15 });
						PdfLinearGradientBrush pdfLinearGradientBrush12 = new PdfLinearGradientBrush(rectangleF5, A_5, A_4, PdfLinearGradientMode.Vertical);
						A_0.DrawPolygon(pdfLinearGradientBrush12, new PointF[] { pointF13, pointF15, pointF16 });
						num3 = 1;
						continue;
					}
					case 5:
						goto IL_092B;
					case 6:
						goto IL_01F9;
					case 7:
						goto IL_093C;
					case 8:
						goto IL_04B3;
					case 9:
						num3 = 7;
						continue;
					}
					break;
				}
			}
			IL_01F9:
			IL_0347:
			IL_04B3:
			IL_07F1:
			IL_092B:
			IL_093C:
			A_0.Restore();
			return;
		}
	}

	// Token: 0x02000012 RID: 18
	private class ᜀ : RichTextBox
	{
		// Token: 0x06000067 RID: 103
		[DllImport("USER32.dll")]
		private static extern IntPtr SendMessage(IntPtr A_0, int A_1, IntPtr A_2, IntPtr A_3);

		// Token: 0x06000068 RID: 104 RVA: 0x00005E38 File Offset: 0x00004038
		public int ᜀ(Graphics A_0)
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
			sprᯏ.ᜀ.ᜀ ᜀ = default(sprᯏ.ᜀ.ᜀ);
			ᜀ.ᜁ = 0;
			ᜀ.ᜃ = 16777216;
			ᜀ.ᜀ = 0;
			ᜀ.ᜂ = 16777216;
			IntPtr hdc = A_0.GetHdc();
			sprᯏ.ᜀ.ᜃ ᜃ;
			ᜃ.ᜄ.ᜁ = this.TextLength;
			ᜃ.ᜄ.ᜀ = 0;
			ᜃ.ᜀ = hdc;
			ᜃ.ᜁ = hdc;
			ᜃ.ᜂ = ᜀ;
			ᜃ.ᜃ = ᜀ;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			zero = new IntPtr(1);
			IntPtr intPtr2 = IntPtr.Zero;
			intPtr2 = Marshal.AllocCoTaskMem(Marshal.SizeOf(ᜃ));
			Marshal.StructureToPtr(ᜃ, intPtr2, false);
			intPtr = sprᯏ.ᜀ.SendMessage(base.Handle, 1081, zero, intPtr2);
			Marshal.FreeCoTaskMem(intPtr2);
			A_0.ReleaseHdc(hdc);
			return intPtr.ToInt32();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00005F50 File Offset: 0x00004150
		public static Metafile ᜀ(string A_0)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				Metafile metafile3;
				lock (sprᯏ.ᜀ.ᜃ)
				{
					sprᯏ.ᜀ.ᜃ.Rtf = A_0;
					Bitmap bitmap = new Bitmap(1, 1);
					try
					{
						Graphics graphics = Graphics.FromImage(bitmap);
						try
						{
							IntPtr hdc = graphics.GetHdc();
							Metafile metafile = null;
							Metafile metafile2 = null;
							try
							{
								metafile = new Metafile(hdc, EmfType.EmfOnly);
								metafile2 = new Metafile(hdc, EmfType.EmfOnly);
							}
							finally
							{
								graphics.ReleaseHdc(hdc);
							}
							try
							{
								Graphics graphics2 = Graphics.FromImage(metafile);
								try
								{
									sprᯏ.ᜀ.ᜃ.ᜀ(graphics2);
								}
								finally
								{
									int num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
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
											((IDisposable)graphics2).Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_00E8;
										}
										if (graphics2 == null)
										{
											break;
										}
										num = 0;
									}
									IL_00E8:;
								}
								sprᯏ.ᜀ.ᜁ.ᜀ(metafile, metafile2);
								metafile3 = metafile2;
							}
							finally
							{
								metafile.Dispose();
							}
						}
						finally
						{
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_013E;
								case 2:
									((IDisposable)graphics).Dispose();
									num = 0;
									continue;
								}
								if (graphics == null)
								{
									break;
								}
								num = 2;
							}
							IL_013E:;
						}
					}
					finally
					{
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								((IDisposable)bitmap).Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_017C;
							}
							if (bitmap == null)
							{
								break;
							}
							num = 0;
						}
						IL_017C:;
					}
				}
				return metafile3;
			}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00006190 File Offset: 0x00004390
		// Note: this type is marked as 'beforefieldinit'.
		static ᜀ()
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
			sprᯏ.ᜀ.ᜃ = new sprᯏ.ᜀ();
		}

		// Token: 0x0400002B RID: 43
		private const double ᜀ = 14.4;

		// Token: 0x0400002C RID: 44
		private const int ᜁ = 1024;

		// Token: 0x0400002D RID: 45
		private const int ᜂ = 1081;

		// Token: 0x0400002E RID: 46
		private static readonly sprᯏ.ᜀ ᜃ;

		// Token: 0x02000013 RID: 19
		private struct ᜀ
		{
			// Token: 0x0400002F RID: 47
			public int ᜀ;

			// Token: 0x04000030 RID: 48
			public int ᜁ;

			// Token: 0x04000031 RID: 49
			public int ᜂ;

			// Token: 0x04000032 RID: 50
			public int ᜃ;
		}

		// Token: 0x02000014 RID: 20
		private struct ᜂ
		{
			// Token: 0x04000033 RID: 51
			public int ᜀ;

			// Token: 0x04000034 RID: 52
			public int ᜁ;
		}

		// Token: 0x02000015 RID: 21
		private struct ᜃ
		{
			// Token: 0x04000035 RID: 53
			public IntPtr ᜀ;

			// Token: 0x04000036 RID: 54
			public IntPtr ᜁ;

			// Token: 0x04000037 RID: 55
			public sprᯏ.ᜀ.ᜀ ᜂ;

			// Token: 0x04000038 RID: 56
			public sprᯏ.ᜀ.ᜀ ᜃ;

			// Token: 0x04000039 RID: 57
			public sprᯏ.ᜀ.ᜂ ᜄ;
		}

		// Token: 0x02000016 RID: 22
		private class ᜁ
		{
			// Token: 0x0600006C RID: 108 RVA: 0x000061D8 File Offset: 0x000043D8
			private ᜁ(Metafile A_0, Metafile A_1)
			{
				this.ᜀ = A_0;
				this.ᜁ = A_1;
			}

			// Token: 0x0600006D RID: 109 RVA: 0x000061FC File Offset: 0x000043FC
			private void ᜀ()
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
					Graphics graphics = Graphics.FromImage(this.ᜁ);
					try
					{
						graphics.EnumerateMetafile(this.ᜀ, Point.Empty, new Graphics.EnumerateMetafileProc(this.ᜀ));
					}
					finally
					{
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0092;
							case 1:
								((IDisposable)graphics).Dispose();
								num = 0;
								continue;
							}
							if (graphics == null)
							{
								break;
							}
							num = 1;
						}
						IL_0092:;
					}
					break;
				}
				}
			}

			// Token: 0x0600006E RID: 110 RVA: 0x000062B0 File Offset: 0x000044B0
			public static void ᜀ(Metafile A_0, Metafile A_1)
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
				sprᯏ.ᜀ.ᜁ ᜁ = new sprᯏ.ᜀ.ᜁ(A_0, A_1);
				ᜁ.ᜀ();
			}

			// Token: 0x0600006F RID: 111 RVA: 0x000062FC File Offset: 0x000044FC
			private bool ᜀ(EmfPlusRecordType A_0, int A_1, int A_2, IntPtr A_3, PlayRecordCallback A_4)
			{
				int num = 2;
				for (;;)
				{
					byte[] array;
					int num2;
					switch (num)
					{
					case 0:
						goto IL_006A;
					case 1:
						if (A_0 == EmfPlusRecordType.EmfExtTextOutW)
						{
							goto IL_011B;
						}
						this.ᜀ.PlayRecord(A_0, A_1, A_2, array);
						num = 7;
						continue;
					case 3:
						if (A_0 != EmfPlusRecordType.EmfExtTextOutA)
						{
							num = 9;
							continue;
						}
						goto IL_006F;
					case 4:
						goto IL_006F;
					case 5:
						if (num2 != 0)
						{
							num = 6;
							continue;
						}
						return true;
					case 6:
						this.ᜀ.PlayRecord(A_0, A_1, A_2, array);
						num = 0;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011B;
						default:
							goto IL_00FB;
						}
						break;
					case 8:
						array = new byte[A_2];
						Marshal.Copy(A_3, array, 0, A_2);
						num = 3;
						continue;
					case 9:
						num = 1;
						continue;
					}
					if (A_3 != IntPtr.Zero)
					{
						num = 8;
						continue;
					}
					break;
					IL_006F:
					num2 = BitConverter.ToInt32(array, 36);
					num = 5;
					continue;
					IL_011B:
					num = 4;
				}
				IL_006A:
				return true;
				IL_00FB:
				if (false)
				{
				}
				if (true)
				{
				}
				return true;
			}

			// Token: 0x0400003A RID: 58
			private Metafile ᜀ;

			// Token: 0x0400003B RID: 59
			private Metafile ᜁ;
		}
	}
}
