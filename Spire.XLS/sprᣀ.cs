using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004C2 RID: 1218
internal class sprᣀ
{
	// Token: 0x06004AF8 RID: 19192 RVA: 0x002D7C2C File Offset: 0x002D6C2C
	public Image ᜀ(XlsWorksheet A_0, int A_1, int A_2, int A_3, int A_4)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, A_4, ImageType.Bitmap, null);
	}

	// Token: 0x06004AF9 RID: 19193 RVA: 0x002D7C6C File Offset: 0x002D6C6C
	public Image ᜀ(XlsWorksheet A_0, int A_1, int A_2, int A_3, int A_4, EmfType A_5, Stream A_6)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, A_4, ImageType.Metafile, A_6, A_5);
	}

	// Token: 0x06004AFA RID: 19194 RVA: 0x002D7CBC File Offset: 0x002D6CBC
	public Image ᜀ(XlsWorksheet A_0, int A_1, int A_2, int A_3, int A_4, ImageType A_5, Stream A_6)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6, EmfType.EmfOnly);
	}

	// Token: 0x06004AFB RID: 19195 RVA: 0x002D7D0C File Offset: 0x002D6D0C
	public Image ᜀ(XlsWorksheet A_0, int A_1, int A_2, int A_3, int A_4, ImageType A_5, Stream A_6, EmfType A_7)
	{
		switch (0)
		{
		default:
		{
			Image image;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return image;
				default:
				{
					if (false)
					{
					}
					sprᱥ sprᱥ = new sprᱥ(new sprᱥ.ᜀ(A_0.GetRowHeightPixels));
					sprᱥ sprᱥ2 = new sprᱥ(new sprᱥ.ᜀ(A_0.GetColumnWidthPixels));
					int num = sprᱥ.ᜀ(A_1, A_3);
					int num2 = sprᱥ2.ᜀ(A_2, A_4);
					image = this.ᜀ(num2, num, A_5, A_6, A_7);
					this.ᜀ(image, A_0, A_1, A_2, A_3, A_4, sprᱥ, sprᱥ2, num2, num);
					int num3 = 4;
					for (;;)
					{
						ImageFormat imageFormat;
						switch (num3)
						{
						case 0:
							return image;
						case 1:
							num3 = 5;
							continue;
						case 2:
							if (!image.RawFormat.Equals(ImageFormat.MemoryBmp))
							{
								num3 = 8;
								continue;
							}
							num3 = 7;
							continue;
						case 3:
							if (true)
							{
							}
							num3 = 2;
							continue;
						case 4:
							if (A_5 == ImageType.Bitmap)
							{
								num3 = 1;
								continue;
							}
							return image;
						case 5:
							if (A_6 != null)
							{
								num3 = 3;
								continue;
							}
							return image;
						case 6:
							imageFormat = image.RawFormat;
							goto IL_0123;
						case 7:
							imageFormat = ImageFormat.Bmp;
							goto IL_0123;
						case 8:
							num3 = 6;
							continue;
						}
						break;
						IL_0123:
						ImageFormat imageFormat2 = imageFormat;
						image.Save(A_6, imageFormat2);
						num3 = 0;
					}
					break;
				}
				}
			}
			return image;
		}
		}
	}

	// Token: 0x06004AFC RID: 19196 RVA: 0x002D7E94 File Offset: 0x002D6E94
	private void ᜀ(Image A_0, XlsWorksheet A_1, int A_2, int A_3, int A_4, int A_5, sprᱥ A_6, sprᱥ A_7, int A_8, int A_9)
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
			Graphics graphics = Graphics.FromImage(A_0);
			try
			{
				if (true)
				{
				}
				graphics.FillRectangle(Brushes.White, new Rectangle(0, 0, A_8, A_9));
				this.ᜀ(A_1, A_2, A_3, A_4, A_5, graphics, A_6, A_7, A_8, A_9);
				this.ᜀ(A_1, A_2, A_3, A_4, A_5, graphics, A_6, A_7, new sprᣀ.ᜁ(this.ᜀ));
				this.ᜀ(A_1, A_2, A_3, A_4, A_5, graphics, A_6, A_7, new sprᣀ.ᜀ(this.ᜀ));
				this.ᜀ(A_1, A_2, A_3, A_4, A_5, graphics, A_6, A_7);
				this.ᜀ(A_1, A_2, A_3, A_4, A_5, graphics, A_6, A_7, new sprᣀ.ᜀ(this.ᜁ));
				this.ᜀ(A_1, graphics, A_2, A_3, A_4, A_5, A_6, A_7);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						((IDisposable)graphics).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0120;
					}
					if (graphics == null)
					{
						break;
					}
					num = 1;
				}
				IL_0120:;
			}
			break;
		}
		}
	}

	// Token: 0x06004AFD RID: 19197 RVA: 0x002D7FD4 File Offset: 0x002D6FD4
	private void ᜀ(XlsWorksheet A_0, int A_1, int A_2, int A_3, int A_4, Graphics A_5, sprᱥ A_6, sprᱥ A_7, sprᣀ.ᜀ A_8)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				int num = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						goto IL_0072;
					case 2:
						goto IL_0072;
					case 3:
					{
						List<spr\u25A6.ᜀ> list = new List<spr\u25A6.ᜀ>();
						spr\u1FBC spr_u1FBC = A_0.MergeCells;
						spr_u1FBC.ᜀ(A_0[A_1, A_2, A_3, A_4], list);
						int num2 = 0;
						int count = list.Count;
						num = 2;
						continue;
					}
					case 4:
						return;
					case 5:
					{
						int num2;
						int count;
						if (num2 >= count)
						{
							num = 4;
							continue;
						}
						List<spr\u25A6.ᜀ> list;
						A_8(A_0, list[num2], A_1, A_2, A_5, A_6, A_7);
						num2++;
						num = 1;
						continue;
					}
					}
					if (A_0.HasMergedCells)
					{
						num = 3;
						continue;
					}
					return;
					IL_0072:
					num = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06004AFE RID: 19198 RVA: 0x002D80D4 File Offset: 0x002D70D4
	private void ᜁ(XlsWorksheet A_0, spr\u25A6.ᜀ A_1, int A_2, int A_3, Graphics A_4, sprᱥ A_5, sprᱥ A_6)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				for (;;)
				{
					IL_0051:
					spr\u1FBC spr_u1FBC = A_0.MergeCells;
					spr\u192F spr_u192F = spr_u1FBC.ᜀ(A_1);
					Rectangle rectangle = this.ᜀ(A_0, A_1, A_2, A_3, A_5, A_6);
					IXLSRange ixlsrange = A_0[A_1.ᜂ() + 1, A_1.ᜅ() + 1];
					int num = 4;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
							if (false)
							{
							}
							switch (num)
							{
							case 0:
								num = 1;
								continue;
							case 1:
								if (rectangle.Width > 0)
								{
									num = 3;
									continue;
								}
								return;
							case 2:
								return;
							case 3:
								if (true)
								{
								}
								this.ᜀ(spr_u192F, ixlsrange, rectangle, rectangle, A_4);
								num = 2;
								continue;
							case 4:
								if (rectangle.Height > 0)
								{
									num = 0;
									continue;
								}
								return;
							}
							goto IL_0051;
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x06004AFF RID: 19199 RVA: 0x002D81D0 File Offset: 0x002D71D0
	private Rectangle ᜀ(XlsWorksheet A_0, spr\u25A6.ᜀ A_1, int A_2, int A_3, sprᱥ A_4, sprᱥ A_5)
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
		int num = A_4.ᜁ(A_1.ᜂ());
		int num2 = A_5.ᜁ(A_1.ᜅ());
		num -= A_4.ᜁ(A_2 - 1);
		num2 -= A_5.ᜁ(A_3 - 1);
		int num3 = A_4.ᜀ(A_1.ᜂ() + 1, A_1.ᜇ() + 1);
		int num4 = A_5.ᜀ(A_1.ᜅ() + 1, A_1.ᜃ() + 1);
		IXLSRange ixlsrange = A_0[A_1.ᜂ() + 1, A_1.ᜅ() + 1];
		return new Rectangle(num2, num, num4, num3);
	}

	// Token: 0x06004B00 RID: 19200 RVA: 0x002D8294 File Offset: 0x002D7294
	private void ᜀ(XlsWorksheet A_0, spr\u25A6.ᜀ A_1, int A_2, int A_3, Graphics A_4, sprᱥ A_5, sprᱥ A_6)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				for (;;)
				{
					IL_0051:
					spr\u1FBC spr_u1FBC = A_0.MergeCells;
					spr\u192F spr_u192F = spr_u1FBC.ᜀ(A_1);
					int num = A_5.ᜁ(A_1.ᜂ());
					int num2 = A_6.ᜁ(A_1.ᜅ());
					num -= A_5.ᜁ(A_2 - 1);
					num2 -= A_6.ᜁ(A_3 - 1);
					int num3 = A_5.ᜀ(A_1.ᜂ() + 1, A_1.ᜇ() + 1);
					int num4 = A_6.ᜀ(A_1.ᜅ() + 1, A_1.ᜃ() + 1);
					IXLSRange ixlsrange = A_0[A_1.ᜂ() + 1, A_1.ᜅ() + 1];
					Rectangle rectangle = new Rectangle(num2, num, num4, num3);
					int num5 = 3;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
							if (false)
							{
							}
							switch (num5)
							{
							case 0:
								this.ᜀ(spr_u192F, rectangle, A_4);
								num5 = 2;
								continue;
							case 1:
								if (true)
								{
								}
								if (num4 > 0)
								{
									num5 = 0;
									continue;
								}
								return;
							case 2:
								return;
							case 3:
								if (num3 > 0)
								{
									num5 = 4;
									continue;
								}
								return;
							case 4:
								num5 = 1;
								continue;
							}
							goto IL_0051;
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x06004B01 RID: 19201 RVA: 0x002D83F0 File Offset: 0x002D73F0
	private void ᜀ(XlsWorksheet A_0, int A_1, int A_2, int A_3, int A_4, Graphics A_5, sprᱥ A_6, sprᱥ A_7, sprᣀ.ᜁ A_8)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u24F1 spr_u24F = new spr\u24F1(A_0.AppImplementation, A_0);
				int num = A_1;
				int num2 = 7;
				for (;;)
				{
					if (true)
					{
					}
					int num3;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						if (num3 > 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_0064;
					case 1:
						if (num > A_3)
						{
							num2 = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0161;
						default:
							if (false)
							{
							}
							num4 = A_6.ᜀ(A_1, num - 1);
							num3 = A_6.ᜀ(num);
							num2 = 0;
							continue;
						}
						break;
					case 2:
						goto IL_0064;
					case 3:
						goto IL_0125;
					case 4:
						goto IL_0155;
					case 5:
						return;
					case 6:
						goto IL_0161;
					case 7:
						goto IL_0125;
					case 8:
						goto IL_0155;
					case 9:
						num5 = A_2;
						num2 = 4;
						continue;
					}
					break;
					IL_0064:
					num++;
					num2 = 3;
					continue;
					IL_0161:
					if (num5 > A_4)
					{
						num2 = 2;
						continue;
					}
					int num6 = A_7.ᜀ(A_2, num5 - 1);
					spr_u24F.ᜀ(num, num5);
					int num7 = A_7.ᜀ(num5);
					Rectangle rectangle = new Rectangle(num6, num4, num7, num3);
					A_8(spr_u24F, rectangle, A_5);
					num5++;
					num2 = 8;
					continue;
					IL_0125:
					num2 = 1;
					continue;
					IL_0155:
					num2 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06004B02 RID: 19202 RVA: 0x002D8578 File Offset: 0x002D7578
	private void ᜀ(XlsWorksheet A_0, int A_1, int A_2, int A_3, int A_4, Graphics A_5, sprᱥ A_6, sprᱥ A_7)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u24F1 spr_u24F = new spr\u24F1(A_0.AppImplementation, A_0);
				spr\u24F1 spr_u24F2 = new spr\u24F1(A_0.AppImplementation, A_0);
				int maxColumnCount = spr_u24F.Workbook.MaxColumnCount;
				int num = A_1;
				int num2 = 11;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0107;
					case 1:
					{
						int num3;
						if (num3 > 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0107;
					}
					case 2:
						if (!spr_u24F.HasMerged)
						{
							num2 = 10;
							continue;
						}
						goto IL_0152;
					case 3:
						num4 = A_2;
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 4:
						goto IL_0094;
					case 5:
						goto IL_0152;
					case 6:
					{
						if (num > A_3)
						{
							num2 = 13;
							continue;
						}
						int num5 = A_6.ᜀ(A_1, num - 1);
						int num3 = A_6.ᜀ(num);
						num2 = 1;
						continue;
					}
					case 7:
						goto IL_0094;
					case 8:
						goto IL_0169;
					case 9:
					{
						int num3;
						int num5;
						int num6;
						int num7;
						Rectangle rectangle = new Rectangle(num6, num5, num7, num3);
						Rectangle rectangle2 = this.ᜀ(spr_u24F, rectangle, A_7, A_2, spr_u24F2);
						this.ᜀ(spr_u24F, rectangle, rectangle2, A_5);
						num2 = 5;
						continue;
					}
					case 10:
					{
						int num7 = A_7.ᜀ(num4);
						num2 = 14;
						continue;
					}
					case 11:
						goto IL_0169;
					case 12:
					{
						if (num4 > A_4)
						{
							num2 = 0;
							continue;
						}
						int num6 = A_7.ᜀ(A_2, num4 - 1);
						spr_u24F.ᜀ(num, num4);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					}
					case 13:
						return;
					case 14:
					{
						int num7;
						if (num7 > 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_0152;
					}
					}
					break;
					IL_0094:
					num2 = 12;
					continue;
					IL_0107:
					num++;
					num2 = 8;
					continue;
					IL_0152:
					num4++;
					num2 = 7;
					continue;
					IL_0169:
					num2 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06004B03 RID: 19203 RVA: 0x002D879C File Offset: 0x002D779C
	private Rectangle ᜀ(IXLSRange A_0, Rectangle A_1, sprᱥ A_2, int A_3, spr\u24F1 A_4)
	{
		switch (0)
		{
		default:
		{
			Rectangle rectangle;
			for (;;)
			{
				rectangle = A_1;
				int num = 18;
				for (;;)
				{
					int num2;
					int num3;
					int num4;
					int num5;
					int row;
					int maxColumnCount;
					HorizontalAlignType horizontalAlignment;
					switch (num)
					{
					case 0:
						if (!A_0.HasString)
						{
							num = 15;
							continue;
						}
						goto IL_021B;
					case 1:
						if (true)
						{
						}
						if (A_0.FormulaStringValue == null)
						{
							return rectangle;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_030B;
						default:
							if (false)
							{
							}
							num = 12;
							continue;
						}
						break;
					case 2:
						if (num2 <= num3)
						{
							num = 23;
							continue;
						}
						num3 += A_2.ᜀ(A_4.Column);
						num4 += num5;
						A_4.ᜀ(row, num4 + num5);
						num = 4;
						continue;
					case 3:
						num = 2;
						continue;
					case 4:
						goto IL_0181;
					case 5:
						goto IL_0181;
					case 6:
						if (num4 > 0)
						{
							num = 3;
							continue;
						}
						goto IL_01A7;
					case 7:
						if (A_4.IsBlank)
						{
							num = 13;
							continue;
						}
						goto IL_01A7;
					case 8:
						if (!A_0.IsWrapText)
						{
							num = 21;
							continue;
						}
						return rectangle;
					case 9:
						num = 8;
						continue;
					case 10:
						num5 = -1;
						num = 17;
						continue;
					case 11:
						goto IL_030B;
					case 12:
						goto IL_021B;
					case 13:
						num = 16;
						continue;
					case 14:
						num = 6;
						continue;
					case 15:
						num = 1;
						continue;
					case 16:
						if (num4 < maxColumnCount)
						{
							num = 14;
							continue;
						}
						goto IL_01A7;
					case 17:
						goto IL_00C3;
					case 18:
						if (!A_0.IsBlank)
						{
							num = 9;
							continue;
						}
						return rectangle;
					case 19:
						if (horizontalAlignment == HorizontalAlignType.Right)
						{
							num = 10;
							continue;
						}
						goto IL_00C3;
					case 20:
						if (num2 > num3)
						{
							num = 11;
							continue;
						}
						return rectangle;
					case 21:
						num = 0;
						continue;
					case 22:
						return rectangle;
					case 23:
						goto IL_01A7;
					}
					break;
					IL_00C3:
					A_4.ᜀ(row, num4 + num5);
					num = 5;
					continue;
					IL_0181:
					num = 7;
					continue;
					IL_01A7:
					int num6 = Math.Min(num4, A_0.Column);
					int num7 = Math.Max(num4, A_0.Column);
					int num8 = A_2.ᜀ(A_3, num6 - 1);
					int num9 = A_2.ᜀ(num6, num7);
					rectangle = new Rectangle(num8, A_1.Y, num9, A_1.Height);
					num = 22;
					continue;
					IL_021B:
					row = A_0.Row;
					int column = A_0.Column;
					num4 = column;
					XlsWorksheet xlsWorksheet = A_0.Worksheet as XlsWorksheet;
					maxColumnCount = xlsWorksheet.ParentWorkbook.MaxColumnCount;
					SizeF sizeF = xlsWorksheet.ᜀ(A_0, false, false);
					num3 = A_2.ᜀ(column);
					num2 = (int)sizeF.Width;
					num = 20;
					continue;
					IL_030B:
					IStyle style = A_0.Style;
					horizontalAlignment = style.HorizontalAlignment;
					num5 = 1;
					num = 19;
				}
			}
			return rectangle;
		}
		}
	}

	// Token: 0x06004B04 RID: 19204 RVA: 0x002D8AF0 File Offset: 0x002D7AF0
	private void ᜀ(XlsWorksheet A_0, int A_1, int A_2, int A_3, int A_4, Graphics A_5, sprᱥ A_6, sprᱥ A_7, int A_8, int A_9)
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			for (;;)
			{
				Pen pen;
				int num4;
				int num5;
				Pen pen2;
				switch (num)
				{
				case 0:
					num = 11;
					continue;
				case 1:
					goto IL_0153;
				case 2:
				{
					A_5.DrawLine(pen, 0, 0, 0, A_9);
					int num2 = A_2;
					int num3 = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				case 3:
					if (num4 > A_3)
					{
						num = 2;
						continue;
					}
					num5 += A_6.ᜀ(num4);
					A_5.DrawLine(pen, 0, num5, A_8, num5);
					num4++;
					num = 5;
					continue;
				case 4:
					goto IL_00B8;
				case 5:
					goto IL_00B8;
				case 6:
					pen2 = new Pen(A_0.Workbook.GetPaletteColor(A_0.GridLineColor));
					goto IL_020B;
				case 7:
				{
					int num2;
					if (num2 > A_4)
					{
						num = 0;
						continue;
					}
					int num3;
					num3 += A_7.ᜀ(num2);
					A_5.DrawLine(pen, num3, 0, num3, A_9);
					num2++;
					num = 12;
					continue;
				}
				case 9:
					num = 10;
					continue;
				case 10:
					if (!A_0.DefaultGridlineColor)
					{
						num = 15;
						continue;
					}
					num = 16;
					continue;
				case 11:
					if (!A_0.DefaultGridlineColor)
					{
						num = 13;
						continue;
					}
					return;
				case 12:
					goto IL_0153;
				case 13:
					pen.Dispose();
					num = 14;
					continue;
				case 14:
					return;
				case 15:
					if (true)
					{
					}
					num = 6;
					continue;
				case 16:
					pen2 = Pens.LightGray;
					goto IL_020B;
				}
				if (A_0.GridLinesVisible)
				{
					num = 9;
					continue;
				}
				break;
				IL_00B8:
				num = 3;
				continue;
				IL_0153:
				num = 7;
				continue;
				IL_020B:
				pen = pen2;
				A_5.DrawLine(pen, 0, 0, A_8, 0);
				num4 = A_1;
				num5 = 0;
				num = 4;
			}
			return;
		}
		}
	}

	// Token: 0x06004B05 RID: 19205 RVA: 0x002D8D2C File Offset: 0x002D7D2C
	private void ᜀ(XlsWorksheet A_0, Graphics A_1, int A_2, int A_3, int A_4, int A_5, sprᱥ A_6, sprᱥ A_7)
	{
		switch (0)
		{
		default:
		{
			int num = 13;
			for (;;)
			{
				int num4;
				switch (num)
				{
				case 0:
				{
					IPictureShape pictureShape;
					int num2;
					if (pictureShape.Left + pictureShape.Width >= num2)
					{
						num = 12;
						continue;
					}
					goto IL_01C3;
				}
				case 1:
				{
					IPictureShape pictureShape;
					int num3;
					if (pictureShape.Top <= num3)
					{
						num = 8;
						continue;
					}
					goto IL_01C3;
				}
				case 2:
				{
					int count;
					if (num4 >= count)
					{
						num = 10;
						continue;
					}
					IPictures pictures;
					IPictureShape pictureShape = pictures[num4];
					if (true)
					{
					}
					num = 1;
					continue;
				}
				case 3:
					goto IL_014E;
				case 4:
				{
					IPictureShape pictureShape;
					int num5;
					if (pictureShape.Left <= num5)
					{
						num = 9;
						continue;
					}
					goto IL_01C3;
				}
				case 5:
					goto IL_014E;
				case 6:
					goto IL_01C3;
				case 7:
					num = 4;
					continue;
				case 8:
					num = 14;
					continue;
				case 9:
					num = 0;
					continue;
				case 10:
					return;
				case 11:
				{
					IPictures pictures = A_0.Pictures;
					int num2 = A_7.ᜁ(A_3 - 1);
					int num6 = A_6.ᜁ(A_2 - 1);
					int num5 = A_7.ᜁ(A_5);
					int num3 = A_6.ᜁ(A_4);
					num4 = 0;
					int count = pictures.Count;
					num = 3;
					continue;
				}
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0229;
					default:
					{
						if (false)
						{
						}
						IPictureShape pictureShape;
						Rectangle rectangle = new Rectangle(pictureShape.Left, pictureShape.Top, pictureShape.Width, pictureShape.Height);
						int num2;
						int num6;
						rectangle.Offset(-num2, -num6);
						A_1.DrawImage(pictureShape.Picture, rectangle);
						num = 6;
						continue;
					}
					}
					break;
				case 14:
				{
					IPictureShape pictureShape;
					int num6;
					if (pictureShape.Top + pictureShape.Height >= num6)
					{
						goto IL_0229;
					}
					goto IL_01C3;
				}
				}
				if (A_0.HasPictures)
				{
					num = 11;
					continue;
				}
				break;
				IL_014E:
				num = 2;
				continue;
				IL_01C3:
				num4++;
				num = 5;
				continue;
				IL_0229:
				num = 7;
			}
			return;
		}
		}
	}

	// Token: 0x06004B06 RID: 19206 RVA: 0x002D8F70 File Offset: 0x002D7F70
	private void ᜀ(spr\u24F1 A_0, Rectangle A_1, Rectangle A_2, Graphics A_3)
	{
		int num = 15;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_3 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0098;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				goto IL_003C;
			case 3:
				goto IL_0082;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0098;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("♄≆╈❊", num));
		IL_0082:
		throw new ArgumentNullException(RecordTableEnumerator.b("≄㕆⡈㭊╌♎㉐⁒", num));
		IL_0098:
		int extendedFormatIndex = (int)A_0.ExtendedFormatIndex;
		spr\u192F spr_u192F = A_0.Workbook.InnerExtFormats.ᜁ(extendedFormatIndex);
		this.ᜀ(spr_u192F, A_0, A_1, A_2, A_3);
	}

	// Token: 0x06004B07 RID: 19207 RVA: 0x002D9044 File Offset: 0x002D8044
	private void ᜀ(spr\u192F A_0, IXLSRange A_1, Rectangle A_2, Rectangle A_3, Graphics A_4)
	{
		switch (0)
		{
		default:
		{
			Brush brush;
			for (;;)
			{
				A_0 = this.ᜀ.ᜀ(A_1, A_0);
				IFont font = A_0.ᜀ();
				Color color = this.ᜀ(font.Color);
				brush = new SolidBrush(color);
				int num = 6;
				for (;;)
				{
					string text;
					Font font2;
					StringFormat stringFormat;
					StringFormatFlags stringFormatFlags;
					switch (num)
					{
					case 0:
						if (A_0.\u171B() != 255)
						{
							num = 1;
							continue;
						}
						goto IL_015A;
					case 1:
						num = 7;
						continue;
					case 2:
						goto IL_0183;
					case 3:
						goto IL_01A4;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015A;
						default:
							if (false)
							{
							}
							num = 8;
							continue;
						}
						break;
					case 5:
						this.ᜀ(A_3, A_0, A_1, text, A_4, font2, brush, stringFormat);
						num = 3;
						continue;
					case 6:
						if (!A_0.\u1733())
						{
							num = 4;
							continue;
						}
						num = 9;
						continue;
					case 7:
						if (A_0.\u171B() != 0)
						{
							num = 5;
							continue;
						}
						goto IL_015A;
					case 8:
						stringFormatFlags = StringFormatFlags.NoWrap;
						goto IL_00C3;
					case 9:
						stringFormatFlags = (StringFormatFlags)0;
						goto IL_00C3;
					}
					break;
					IL_00C3:
					StringFormatFlags stringFormatFlags2 = stringFormatFlags;
					stringFormat = new StringFormat(stringFormatFlags2);
					stringFormat.Alignment = this.ᜀ(A_0, A_1);
					stringFormat.LineAlignment = this.ᜀ(A_0);
					stringFormat.Trimming = StringTrimming.None;
					text = A_1.NumberText;
					text = this.ᜀ(text, A_0.\u171B());
					font2 = font.GenerateNativeFont();
					num = 0;
					continue;
					IL_015A:
					A_4.DrawString(text, font2, brush, A_3, stringFormat);
					if (true)
					{
					}
					num = 2;
				}
			}
			IL_0183:
			IL_01A4:
			brush.Dispose();
			this.ᜀ(A_0.ᜪ(), A_2, A_4, A_1);
			return;
		}
		}
	}

	// Token: 0x06004B08 RID: 19208 RVA: 0x002D9218 File Offset: 0x002D8218
	private void ᜀ(Rectangle A_0, spr\u192F A_1, IXLSRange A_2, string A_3, Graphics A_4, Font A_5, Brush A_6, StringFormat A_7)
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
		GraphicsState graphicsState = A_4.Save();
		int num = A_0.X;
		int num2 = A_0.Y;
		Matrix matrix = new Matrix();
		int num3 = this.ᜀ(A_1.\u171B());
		double num4 = (double)num3 * 3.141592653589793 / 180.0;
		int num5 = this.ᜀ(A_1.\u171B());
		XlsWorksheet xlsWorksheet = A_2.Worksheet as XlsWorksheet;
		SizeF sizeF = xlsWorksheet.ᜀ(A_2, false, false);
		float height = sizeF.Height;
		double num6 = (double)A_0.X;
		double num7 = (double)A_0.Y;
		matrix.RotateAt((float)num5, new PointF((float)num6, (float)num7));
		PointF[] array = new PointF[]
		{
			new PointF((float)num6, (float)num7)
		};
		matrix.TransformPoints(array);
		num = (int)Math.Round((double)array[0].X);
		num2 = (int)Math.Round((double)array[0].Y);
		array = this.ᜀ(sizeF, A_1.\u171B());
		PointF pointF = this.ᜀ(array, A_0, A_7.Alignment, A_7.LineAlignment);
		matrix.Translate(pointF.X, pointF.Y, MatrixOrder.Append);
		A_4.Transform = matrix;
		A_4.DrawString(A_3, A_5, A_6, (float)num, (float)num2, A_7);
		A_4.Restore(graphicsState);
	}

	// Token: 0x06004B09 RID: 19209 RVA: 0x002D93A8 File Offset: 0x002D83A8
	private PointF[] ᜀ(SizeF A_0, int A_1)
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
		Matrix matrix = new Matrix();
		PointF[] array = new PointF[]
		{
			new PointF(0f, 0f),
			new PointF(0f, A_0.Height),
			new PointF(A_0.Width, A_0.Height),
			new PointF(A_0.Width, 0f)
		};
		matrix.Rotate((float)A_1);
		matrix.TransformPoints(array);
		return array;
	}

	// Token: 0x06004B0A RID: 19210 RVA: 0x002D9478 File Offset: 0x002D8478
	private PointF ᜀ(PointF[] A_0, Rectangle A_1, StringAlignment A_2, StringAlignment A_3)
	{
		switch (0)
		{
		default:
		{
			float num;
			float num2;
			for (;;)
			{
				num = 0f;
				num2 = 0f;
				float num3 = float.MaxValue;
				float num4 = float.MaxValue;
				float num5 = float.MinValue;
				float num6 = float.MinValue;
				int num7 = 0;
				int num8 = A_0.Length;
				int num9 = 17;
				for (;;)
				{
					switch (num9)
					{
					case 0:
						goto IL_02F1;
					case 1:
						goto IL_01B4;
					case 2:
					{
						PointF pointF;
						num4 = pointF.Y;
						num9 = 24;
						continue;
					}
					case 3:
						switch (A_2)
						{
						case StringAlignment.Near:
							num = -num3;
							num9 = 6;
							continue;
						case StringAlignment.Center:
							num = ((float)A_1.Width - num5) / 2f;
							num9 = 16;
							continue;
						case StringAlignment.Far:
							num = (float)A_1.Width - num5;
							num9 = 0;
							continue;
						default:
							num9 = 15;
							continue;
						}
						break;
					case 4:
					{
						if (num7 >= num8)
						{
							num9 = 27;
							continue;
						}
						PointF pointF = A_0[num7];
						num9 = 9;
						continue;
					}
					case 5:
						goto IL_01DA;
					case 6:
						goto IL_0334;
					case 7:
					{
						PointF pointF;
						num6 = pointF.Y;
						num9 = 11;
						continue;
					}
					case 8:
					{
						PointF pointF;
						if (num4 > pointF.Y)
						{
							num9 = 2;
							continue;
						}
						goto IL_0336;
					}
					case 9:
					{
						PointF pointF;
						if (num3 > pointF.X)
						{
							num9 = 25;
							continue;
						}
						goto IL_0149;
					}
					case 10:
						switch (A_3)
						{
						case StringAlignment.Near:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0334;
							default:
								if (false)
								{
								}
								num2 = -num4;
								num9 = 12;
								continue;
							}
							break;
						case StringAlignment.Center:
							num2 = ((float)A_1.Height - num6) / 2f;
							num9 = 20;
							continue;
						case StringAlignment.Far:
							num = (float)A_1.Height - num6;
							num9 = 22;
							continue;
						default:
							num9 = 18;
							continue;
						}
						break;
					case 11:
						goto IL_02DA;
					case 12:
						goto IL_022F;
					case 13:
						goto IL_02F1;
					case 14:
					{
						PointF pointF;
						num5 = pointF.X;
						num9 = 5;
						continue;
					}
					case 15:
						num9 = 13;
						continue;
					case 16:
						goto IL_02F1;
					case 17:
						goto IL_01B4;
					case 18:
						num9 = 19;
						continue;
					case 19:
						goto IL_0144;
					case 20:
						goto IL_01AF;
					case 21:
					{
						PointF pointF;
						if (num5 < pointF.X)
						{
							num9 = 14;
							continue;
						}
						goto IL_01DA;
					}
					case 22:
						goto IL_024C;
					case 23:
					{
						PointF pointF;
						if (num6 < pointF.Y)
						{
							num9 = 7;
							continue;
						}
						goto IL_02DA;
					}
					case 24:
						goto IL_0336;
					case 25:
					{
						PointF pointF;
						num3 = pointF.X;
						num9 = 26;
						continue;
					}
					case 26:
						goto IL_0149;
					case 27:
						if (true)
						{
						}
						num9 = 3;
						continue;
					}
					break;
					IL_0149:
					num9 = 21;
					continue;
					IL_01B4:
					num9 = 4;
					continue;
					IL_01DA:
					num9 = 8;
					continue;
					IL_02DA:
					num7++;
					num9 = 1;
					continue;
					IL_02F1:
					num9 = 10;
					continue;
					IL_0334:
					goto IL_02F1;
					IL_0336:
					num9 = 23;
				}
			}
			IL_0144:
			IL_01AF:
			IL_022F:
			IL_024C:
			return new PointF(num, num2);
		}
		}
	}

	// Token: 0x06004B0B RID: 19211 RVA: 0x002D97F8 File Offset: 0x002D87F8
	private int ᜀ(int A_0)
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0045;
				case 1:
					return A_0;
				case 3:
					A_0 -= 90;
					num = 1;
					continue;
				}
				if (A_0 > 90)
				{
					num = 3;
				}
				else
				{
					A_0 = -A_0;
					num = 0;
				}
			}
			IL_0045:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_005B;
			}
		}
		IL_005B:
		if (true)
		{
		}
		if (false)
		{
		}
		return A_0;
	}

	// Token: 0x06004B0C RID: 19212 RVA: 0x002D9884 File Offset: 0x002D8884
	private string ᜀ(string A_0, int A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0078:
			num = 4;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		for (;;)
		{
			IL_003F:
			switch (num)
			{
			case 0:
				return A_0;
			case 1:
				goto IL_00CB;
			case 2:
			{
				StringBuilder stringBuilder;
				A_0 = stringBuilder.ToString();
				num = 0;
				continue;
			}
			case 4:
			{
				int num2;
				int length;
				if (num2 >= length)
				{
					num = 2;
					continue;
				}
				StringBuilder stringBuilder;
				int num3;
				stringBuilder.Insert(num3, '\n');
				num2++;
				num3 += 2;
				num = 5;
				continue;
			}
			case 5:
				goto IL_00AB;
			case 6:
			{
				StringBuilder stringBuilder = new StringBuilder(A_0);
				int num2 = 0;
				int num3 = 1;
				int length = A_0.Length;
				num = 1;
				continue;
			}
			}
			if (A_1 != 255)
			{
				return A_0;
			}
			num = 6;
		}
		IL_00AB:
		goto IL_0078;
		IL_00CB:
		if (true)
		{
		}
		goto IL_0078;
		IL_0020:
		if (false)
		{
		}
		switch (0)
		{
		default:
			num = 3;
			goto IL_003F;
		}
	}

	// Token: 0x06004B0D RID: 19213 RVA: 0x002D9980 File Offset: 0x002D8980
	private void ᜀ(IXLSRange A_0, Rectangle A_1, Graphics A_2)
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
		spr\u192F spr_u192F = ((spr\u21A0)(A_0.Style as CellStyle).Wrapped).Wrapped;
		spr_u192F = this.ᜀ.ᜀ(A_0, spr_u192F);
		this.ᜀ(spr_u192F, A_1, A_2);
	}

	// Token: 0x06004B0E RID: 19214 RVA: 0x002D99F0 File Offset: 0x002D89F0
	private void ᜀ(IInternalAddtionalFormat A_0, Rectangle A_1, Graphics A_2)
	{
		Brush brush;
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
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					if (A_1.Width > 0)
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					return;
				case 2:
					return;
				case 3:
					goto IL_00CE;
				case 5:
					num = 6;
					continue;
				case 6:
					if (A_0.FillPattern == ExcelPatternType.None)
					{
						num = 3;
						continue;
					}
					brush = this.ᜀ(A_0);
					A_2.FillRectangle(brush, A_1);
					brush.Dispose();
					num = 2;
					continue;
				}
				if (A_1.Height <= 0)
				{
					return;
				}
				num = 0;
			}
			IL_00CE:
			break;
		}
		}
		A_1.Offset(1, 1);
		A_1.Width--;
		A_1.Height--;
		IBorders borders = A_0.Borders;
		A_1 = this.ᜀ(A_1, borders);
		brush = Brushes.White;
		A_2.FillRectangle(brush, A_1);
	}

	// Token: 0x06004B0F RID: 19215 RVA: 0x002D9B1C File Offset: 0x002D8B1C
	private Rectangle ᜀ(Rectangle A_0, IBorders A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				goto IL_0081;
			case 2:
				goto IL_00A8;
			case 3:
				A_0.Offset(-1, 0);
				A_0.Width++;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0134;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 4:
				A_0.Offset(0, -1);
				A_0.Height++;
				num = 1;
				continue;
			case 5:
				A_0.Height++;
				num = 8;
				continue;
			case 6:
				if (A_1[BordersLineType.EdgeTop].LineStyle != LineStyleType.None)
				{
					num = 4;
					continue;
				}
				goto IL_0081;
			case 7:
				return A_0;
			case 8:
				goto IL_0134;
			case 9:
				if (A_1[BordersLineType.EdgeBottom].LineStyle != LineStyleType.None)
				{
					num = 5;
					continue;
				}
				goto IL_0134;
			case 10:
				A_0.Width++;
				num = 7;
				continue;
			case 11:
				if (A_1[BordersLineType.EdgeRight].LineStyle != LineStyleType.None)
				{
					num = 10;
					continue;
				}
				return A_0;
			}
			if (A_1[BordersLineType.EdgeLeft].LineStyle != LineStyleType.None)
			{
				num = 3;
				continue;
			}
			goto IL_00A8;
			IL_0081:
			num = 9;
			continue;
			IL_00A8:
			num = 6;
			continue;
			IL_0134:
			num = 11;
		}
		return A_0;
	}

	// Token: 0x06004B10 RID: 19216 RVA: 0x002D9CB8 File Offset: 0x002D8CB8
	private Brush ᜀ(IInternalAddtionalFormat A_0)
	{
		switch (0)
		{
		default:
		{
			Brush brush;
			for (;;)
			{
				brush = null;
				int num = 9;
				for (;;)
				{
					HatchStyle hatchStyle;
					switch (num)
					{
					case 0:
						return brush;
					case 1:
						goto IL_0170;
					case 2:
						goto IL_0170;
					case 3:
						goto IL_0170;
					case 4:
						goto IL_0170;
					case 5:
						goto IL_0170;
					case 6:
						if (true)
						{
						}
						goto IL_0170;
					case 7:
						goto IL_0170;
					case 8:
					{
						Color color = this.ᜀ(A_0.Color);
						brush = new SolidBrush(color);
						num = 23;
						continue;
					}
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0131;
						default:
						{
							if (false)
							{
							}
							if (A_0.FillPattern == ExcelPatternType.Solid)
							{
								num = 8;
								continue;
							}
							hatchStyle = HatchStyle.Percent05;
							ExcelPatternType fillPattern = A_0.FillPattern;
							num = 10;
							continue;
						}
						}
						break;
					case 10:
					{
						ExcelPatternType fillPattern;
						switch (fillPattern)
						{
						case ExcelPatternType.Percent50:
							hatchStyle = HatchStyle.Percent50;
							num = 21;
							continue;
						case ExcelPatternType.Percent70:
							hatchStyle = HatchStyle.Percent70;
							num = 20;
							continue;
						case ExcelPatternType.Percent25:
							hatchStyle = HatchStyle.Percent25;
							num = 16;
							continue;
						case ExcelPatternType.DarkHorizontal:
							hatchStyle = HatchStyle.DarkHorizontal;
							num = 17;
							continue;
						case ExcelPatternType.DarkVertical:
							hatchStyle = HatchStyle.DarkVertical;
							num = 1;
							continue;
						case ExcelPatternType.DarkDownwardDiagonal:
							hatchStyle = HatchStyle.DarkDownwardDiagonal;
							num = 19;
							continue;
						case ExcelPatternType.DarkUpwardDiagonal:
							hatchStyle = HatchStyle.DarkUpwardDiagonal;
							num = 5;
							continue;
						case ExcelPatternType.ForwardDiagonal:
							hatchStyle = HatchStyle.ForwardDiagonal;
							num = 18;
							continue;
						case ExcelPatternType.Percent75:
							hatchStyle = HatchStyle.Percent75;
							num = 15;
							continue;
						case ExcelPatternType.Horizontal:
							hatchStyle = HatchStyle.Horizontal;
							num = 7;
							continue;
						case ExcelPatternType.Vertical:
							hatchStyle = HatchStyle.Vertical;
							num = 2;
							continue;
						case ExcelPatternType.LightDownwardDiagonal:
							hatchStyle = HatchStyle.LightDownwardDiagonal;
							num = 13;
							continue;
						case ExcelPatternType.LightUpwardDiagonal:
							hatchStyle = HatchStyle.LightUpwardDiagonal;
							num = 4;
							continue;
						case ExcelPatternType.Angle:
							hatchStyle = HatchStyle.SmallGrid;
							num = 22;
							continue;
						case ExcelPatternType.Percent60:
							hatchStyle = HatchStyle.Percent60;
							num = 14;
							continue;
						case ExcelPatternType.Percent10:
							hatchStyle = HatchStyle.Percent10;
							num = 3;
							continue;
						case ExcelPatternType.Percent05:
							hatchStyle = HatchStyle.Percent05;
							num = 6;
							continue;
						default:
							num = 11;
							continue;
						}
						break;
					}
					case 11:
						num = 12;
						continue;
					case 12:
						goto IL_0170;
					case 13:
						goto IL_0170;
					case 14:
						goto IL_0170;
					case 15:
						goto IL_0170;
					case 16:
						goto IL_0170;
					case 17:
						goto IL_0170;
					case 18:
						goto IL_0170;
					case 19:
						goto IL_0170;
					case 20:
						goto IL_0170;
					case 21:
						goto IL_0170;
					case 22:
						goto IL_0131;
					case 23:
						return brush;
					}
					break;
					IL_0170:
					brush = new HatchBrush(hatchStyle, A_0.PatternColor, A_0.Color);
					num = 0;
					continue;
					IL_0131:
					goto IL_0170;
				}
			}
			return brush;
		}
		}
	}

	// Token: 0x06004B11 RID: 19217 RVA: 0x002D9F90 File Offset: 0x002D8F90
	private Color ᜀ(Color A_0)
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
		return Color.FromArgb(255, (int)A_0.R, (int)A_0.G, (int)A_0.B);
	}

	// Token: 0x06004B12 RID: 19218 RVA: 0x002D9FEC File Offset: 0x002D8FEC
	private StringAlignment ᜀ(IExtendedFormat A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006F:
			num = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0046;
		}
		StringAlignment stringAlignment;
		VerticalAlignType verticalAlignment;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				goto IL_009B;
			case 2:
				goto IL_0087;
			case 3:
				goto IL_007B;
			case 4:
				return stringAlignment;
			case 5:
				switch (verticalAlignment)
				{
				case VerticalAlignType.Top:
					stringAlignment = StringAlignment.Near;
					num = 3;
					continue;
				case VerticalAlignType.Center:
					stringAlignment = StringAlignment.Center;
					num = 2;
					continue;
				case VerticalAlignType.Bottom:
					goto IL_009B;
				default:
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0046;
			IL_009B:
			stringAlignment = StringAlignment.Far;
			num = 4;
		}
		IL_007B:
		return stringAlignment;
		IL_0087:
		if (true)
		{
		}
		return stringAlignment;
		IL_0046:
		verticalAlignment = A_0.VerticalAlignment;
		num = 5;
		goto IL_0028;
	}

	// Token: 0x06004B13 RID: 19219 RVA: 0x002DA0A4 File Offset: 0x002D90A4
	private StringAlignment ᜀ(IExtendedFormat A_0, IXLSRange A_1)
	{
		switch (0)
		{
		default:
		{
			StringAlignment stringAlignment2;
			for (;;)
			{
				IL_007B:
				HorizontalAlignType horizontalAlignment = A_0.HorizontalAlignment;
				for (;;)
				{
					IL_0083:
					int num = 6;
					for (;;)
					{
						StringAlignment stringAlignment;
						CellFormatType cellFormatType;
						switch (num)
						{
						case 0:
							num = 1;
							continue;
						case 1:
							goto IL_01A7;
						case 2:
							stringAlignment = StringAlignment.Near;
							goto IL_0124;
						case 3:
							if (true)
							{
							}
							stringAlignment2 = StringAlignment.Center;
							num = 22;
							continue;
						case 4:
							if (A_0.Rotation == 255)
							{
								num = 3;
								continue;
							}
							num = 16;
							continue;
						case 5:
							if (A_1.FormulaStringValue == null)
							{
								num = 14;
								continue;
							}
							goto IL_020E;
						case 6:
							switch (horizontalAlignment)
							{
							case HorizontalAlignType.General:
								num = 4;
								continue;
							case HorizontalAlignType.Left:
							case HorizontalAlignType.Fill:
							case HorizontalAlignType.Justify:
								goto IL_01A7;
							case HorizontalAlignType.Center:
							case HorizontalAlignType.CenterAcrossSelection:
								stringAlignment2 = StringAlignment.Center;
								num = 7;
								continue;
							case HorizontalAlignType.Right:
								stringAlignment2 = StringAlignment.Far;
								num = 8;
								continue;
							default:
								num = 0;
								continue;
							}
							break;
						case 7:
							return stringAlignment2;
						case 8:
							return stringAlignment2;
						case 9:
							num = 20;
							continue;
						case 10:
							return stringAlignment2;
						case 11:
							return stringAlignment2;
						case 12:
							return stringAlignment2;
						case 13:
							num = 24;
							continue;
						case 14:
							num = 21;
							continue;
						case 15:
							num = 18;
							continue;
						case 16:
							if (!A_1.HasNumber)
							{
								num = 9;
								continue;
							}
							goto IL_0153;
						case 17:
							if (cellFormatType != CellFormatType.Text)
							{
								num = 13;
								continue;
							}
							num = 2;
							continue;
						case 18:
							if (!A_1.HasFormulaBoolValue)
							{
								num = 23;
								continue;
							}
							goto IL_020E;
						case 19:
							num = 5;
							continue;
						case 20:
							if (A_1.HasFormula)
							{
								num = 19;
								continue;
							}
							goto IL_020E;
						case 21:
							if (!A_1.HasFormulaErrorValue)
							{
								num = 15;
								continue;
							}
							goto IL_020E;
						case 22:
							return stringAlignment2;
						case 23:
							goto IL_0153;
						case 24:
							stringAlignment = StringAlignment.Far;
							goto IL_0124;
						}
						goto IL_007B;
						IL_0124:
						stringAlignment2 = stringAlignment;
						num = 12;
						continue;
						IL_0153:
						XlsWorkbook xlsWorkbook = A_1.Worksheet.Workbook as XlsWorkbook;
						sprᤅ sprᤅ = xlsWorkbook.InnerFormats.ᜁ(A_0.NumberFormatIndex);
						cellFormatType = sprᤅ.ᜀ(A_1.NumberValue);
						num = 17;
						continue;
						IL_01A7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0083;
						default:
							if (false)
							{
							}
							stringAlignment2 = StringAlignment.Near;
							num = 11;
							continue;
						}
						IL_020E:
						stringAlignment2 = StringAlignment.Near;
						num = 10;
					}
				}
			}
			return stringAlignment2;
		}
		}
	}

	// Token: 0x06004B14 RID: 19220 RVA: 0x002DA384 File Offset: 0x002D9384
	private void ᜀ(IBorders A_0, Rectangle A_1, Graphics A_2, IXLSRange A_3)
	{
		IBorder border;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0132:
			this.ᜁ(A_0, border, A_1.Left, A_1.Top, A_1.Right, A_1.Bottom, A_2, A_3);
			num = 4;
			break;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			goto IL_004E;
		}
		for (;;)
		{
			IL_0030:
			switch (num)
			{
			case 0:
				if (border.ShowDiagonalLine)
				{
					num = 1;
					continue;
				}
				return;
			case 1:
				this.ᜁ(A_0, border, A_1.Left, A_1.Bottom, A_1.Right, A_1.Top, A_2, A_3);
				num = 3;
				continue;
			case 2:
				goto IL_0132;
			case 3:
				return;
			case 4:
				goto IL_0168;
			case 5:
				if (border.ShowDiagonalLine)
				{
					num = 2;
					continue;
				}
				goto IL_0168;
			}
			goto IL_004E;
			IL_0168:
			border = A_0[BordersLineType.DiagonalUp];
			num = 0;
		}
		return;
		IL_004E:
		border = A_0[BordersLineType.EdgeLeft];
		this.ᜁ(A_0, border, A_1.Left, A_1.Top, A_1.Left, A_1.Bottom, A_2, A_3);
		border = A_0[BordersLineType.EdgeRight];
		this.ᜁ(A_0, border, A_1.Right, A_1.Top, A_1.Right, A_1.Bottom, A_2, A_3);
		border = A_0[BordersLineType.EdgeTop];
		this.ᜁ(A_0, border, A_1.Left, A_1.Top, A_1.Right, A_1.Top, A_2, A_3);
		border = A_0[BordersLineType.EdgeBottom];
		this.ᜁ(A_0, border, A_1.Left, A_1.Bottom, A_1.Right, A_1.Bottom, A_2, A_3);
		border = A_0[BordersLineType.DiagonalDown];
		num = 5;
		goto IL_0030;
	}

	// Token: 0x06004B15 RID: 19221 RVA: 0x002DA558 File Offset: 0x002D9558
	private void ᜁ(IBorders A_0, IBorder A_1, int A_2, int A_3, int A_4, int A_5, Graphics A_6, IXLSRange A_7)
	{
		if (true)
		{
		}
		if (A_1.LineStyle == LineStyleType.Double)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0029;
				}
			}
			IL_0029:
			if (false)
			{
			}
			this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7);
			return;
		}
		this.ᜀ(A_1, A_2, A_3, A_4, A_5, A_6);
	}

	// Token: 0x06004B16 RID: 19222 RVA: 0x002DA5C4 File Offset: 0x002D95C4
	private void ᜀ(IBorders A_0, IBorder A_1, int A_2, int A_3, int A_4, int A_5, Graphics A_6, IXLSRange A_7)
	{
		switch (0)
		{
		default:
		{
			Pen pen;
			BordersLineType bordersLineType;
			int num2;
			int num3;
			for (;;)
			{
				pen = this.ᜂ(A_1);
				XlsBorder xlsBorder = A_1 as XlsBorder;
				bordersLineType = xlsBorder.BorderIndex;
				BordersLineType bordersLineType2 = bordersLineType;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_008C;
					case 1:
						switch (bordersLineType2)
						{
						case BordersLineType.EdgeLeft:
							num2 = -1;
							num3 = 0;
							num = 7;
							continue;
						case BordersLineType.EdgeTop:
							num2 = 0;
							num3 = -1;
							num = 0;
							continue;
						case BordersLineType.EdgeBottom:
							num2 = 0;
							num3 = 1;
							num = 5;
							continue;
						case BordersLineType.EdgeRight:
							num2 = 1;
							num3 = 0;
							num = 4;
							continue;
						default:
							num = 2;
							continue;
						}
						break;
					case 2:
						num = 6;
						continue;
					case 3:
						goto IL_00C1;
					case 4:
						goto IL_00F7;
					case 5:
						goto IL_00E5;
					case 6:
						num2 = 1;
						num3 = 1;
						num = 3;
						continue;
					case 7:
						goto IL_00A1;
					}
					break;
				}
			}
			IL_008C:
			IL_00A1:
			goto IL_0115;
			IL_00C1:
			if (true)
			{
			}
			IL_00E5:
			goto IL_0115;
			IL_00F7:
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
			IL_0115:
			this.ᜀ(A_6, pen, A_0, bordersLineType, A_2, A_3, A_4, A_5, num2, num3, A_7);
			this.ᜁ(A_6, pen, A_0, bordersLineType, A_2, A_3, A_4, A_5, num2, num3, A_7);
			return;
		}
		}
	}

	// Token: 0x06004B17 RID: 19223 RVA: 0x002DA714 File Offset: 0x002D9714
	private void ᜁ(Graphics A_0, Pen A_1, IBorders A_2, BordersLineType A_3, int A_4, int A_5, int A_6, int A_7, int A_8, int A_9, IXLSRange A_10)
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
		BordersLineType bordersLineType;
		BordersLineType bordersLineType2;
		this.ᜀ(A_3, out bordersLineType, out bordersLineType2);
		int num = A_8;
		int num2 = A_8;
		int num3 = A_9;
		int num4 = A_9;
		int num5 = A_10.Row + A_9;
		int num6 = A_10.Column + A_8;
		IBorders borders = A_10.Worksheet[num5, num6].Borders;
		this.ᜀ(A_10.Worksheet, num5, num6, A_8, A_9, ref num, ref num3, true, borders, bordersLineType2, bordersLineType, true);
		this.ᜀ(A_10.Worksheet, num5, num6, A_8, A_9, ref num2, ref num4, true, borders, bordersLineType, bordersLineType2, false);
		A_0.DrawLine(A_1, A_4 + num, A_5 + num3, A_6 + num2, A_7 + num4);
	}

	// Token: 0x06004B18 RID: 19224 RVA: 0x002DA7F0 File Offset: 0x002D97F0
	private void ᜀ(Graphics A_0, Pen A_1, IBorders A_2, BordersLineType A_3, int A_4, int A_5, int A_6, int A_7, int A_8, int A_9, IXLSRange A_10)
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
		BordersLineType bordersLineType;
		BordersLineType bordersLineType2;
		this.ᜀ(A_3, out bordersLineType, out bordersLineType2);
		int num = A_8;
		int num2 = A_8;
		int num3 = A_9;
		int num4 = A_9;
		int row = A_10.Row;
		int column = A_10.Column;
		IWorksheet worksheet = A_10.Worksheet;
		this.ᜀ(worksheet, row, column, -A_8, -A_9, ref num, ref num3, false, A_2, bordersLineType2, bordersLineType, true);
		this.ᜀ(worksheet, row, column, -A_8, -A_9, ref num2, ref num4, false, A_2, bordersLineType, bordersLineType2, false);
		A_0.DrawLine(A_1, A_4 - num, A_5 - num3, A_6 - num2, A_7 - num4);
	}

	// Token: 0x06004B19 RID: 19225 RVA: 0x002DA8B0 File Offset: 0x002D98B0
	private void ᜀ(IWorksheet A_0, int A_1, int A_2, int A_3, int A_4, ref int A_5, ref int A_6, bool A_7, IBorders A_8, BordersLineType A_9, BordersLineType A_10, bool A_11)
	{
		int num6;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					int num = A_1 + A_3;
					int num2 = A_2 + A_4;
					IWorkbook workbook = A_0.Workbook;
					int maxRowCount = workbook.MaxRowCount;
					int maxColumnCount = workbook.MaxColumnCount;
					int num3 = 21;
					for (;;)
					{
						int num4;
						bool flag;
						int num5;
						bool flag2;
						switch (num3)
						{
						case 0:
							if (A_8[A_10].LineStyle == LineStyleType.Double)
							{
								num3 = 7;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								num3 = 22;
								continue;
							}
							break;
						case 1:
							if (A_10 != (BordersLineType)(-1))
							{
								num3 = 6;
								continue;
							}
							goto IL_01B2;
						case 2:
							num4 = -1;
							goto IL_02E4;
						case 3:
							if (flag)
							{
								num3 = 10;
								continue;
							}
							goto IL_01B2;
						case 4:
							num5 = 1;
							goto IL_02C7;
						case 5:
							num3 = 15;
							continue;
						case 6:
							num3 = 3;
							continue;
						case 7:
							flag2 = true;
							goto IL_02A7;
						case 8:
							if (A_4 != 0)
							{
								num3 = 13;
								continue;
							}
							num3 = 23;
							continue;
						case 9:
							if (!A_11)
							{
								num3 = 26;
								continue;
							}
							num3 = 4;
							continue;
						case 10:
							num3 = 16;
							continue;
						case 11:
							if (true)
							{
							}
							flag = !flag;
							num3 = 30;
							continue;
						case 12:
							num3 = 29;
							continue;
						case 13:
							goto IL_0188;
						case 14:
							goto IL_016C;
						case 15:
							if (num2 > 0)
							{
								num3 = 27;
								continue;
							}
							return;
						case 16:
							if (!A_11)
							{
								num3 = 33;
								continue;
							}
							num3 = 2;
							continue;
						case 17:
							A_6 = num6;
							num3 = 19;
							continue;
						case 18:
						{
							if (num2 > maxColumnCount)
							{
								num3 = 20;
								continue;
							}
							IBorders borders = A_0[A_1 + A_3, A_2 + A_4].Borders;
							num3 = 0;
							continue;
						}
						case 19:
							goto IL_0251;
						case 20:
							goto IL_01AD;
						case 21:
							if (num > 0)
							{
								num3 = 12;
								continue;
							}
							return;
						case 22:
							num3 = 28;
							continue;
						case 23:
							if (A_3 != 0)
							{
								num3 = 17;
								continue;
							}
							return;
						case 24:
							num5 = -1;
							goto IL_02C7;
						case 25:
							num4 = 1;
							goto IL_02E4;
						case 26:
							num3 = 24;
							continue;
						case 27:
							num3 = 18;
							continue;
						case 28:
						{
							IBorders borders;
							flag2 = borders[A_9].LineStyle == LineStyleType.Double;
							goto IL_02A7;
						}
						case 29:
							if (num <= maxRowCount)
							{
								num3 = 5;
								continue;
							}
							return;
						case 30:
							goto IL_02F7;
						case 31:
							goto IL_016C;
						case 32:
							if (A_7)
							{
								num3 = 11;
								continue;
							}
							goto IL_02F7;
						case 33:
							num3 = 25;
							continue;
						}
						break;
						IL_016C:
						num3 = 8;
						continue;
						IL_01B2:
						num3 = 9;
						continue;
						IL_02A7:
						flag = flag2;
						num3 = 32;
						continue;
						IL_02C7:
						num6 = num5;
						num3 = 14;
						continue;
						IL_02E4:
						num6 = num4;
						num3 = 31;
						continue;
						IL_02F7:
						num3 = 1;
					}
				}
				break;
			}
		}
		IL_0188:
		A_5 = num6;
		return;
		IL_01AD:
		return;
		IL_0251:;
	}

	// Token: 0x06004B1A RID: 19226 RVA: 0x002DAC40 File Offset: 0x002D9C40
	private void ᜀ(BordersLineType A_0, out BordersLineType A_1, out BordersLineType A_2)
	{
		A_1 = (BordersLineType)(-1);
		A_2 = (BordersLineType)(-1);
		switch (A_0)
		{
		case BordersLineType.EdgeLeft:
		case BordersLineType.EdgeRight:
			A_1 = BordersLineType.EdgeTop;
			A_2 = BordersLineType.EdgeBottom;
			return;
		case BordersLineType.EdgeTop:
		case BordersLineType.EdgeBottom:
			break;
		default:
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
			break;
		}
		A_1 = BordersLineType.EdgeLeft;
		A_2 = BordersLineType.EdgeRight;
	}

	// Token: 0x06004B1B RID: 19227 RVA: 0x002DACB0 File Offset: 0x002D9CB0
	private void ᜀ(IBorder A_0, int A_1, int A_2, int A_3, int A_4, Graphics A_5)
	{
		for (;;)
		{
			IL_0014:
			Pen pen;
			int num;
			LineStyleType lineStyle;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A8:
				pen = this.ᜂ(A_0);
				num = 0;
				break;
			default:
				if (false)
				{
				}
				lineStyle = A_0.LineStyle;
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00BB;
				case 1:
					goto IL_0052;
				case 2:
					if (true)
					{
					}
					if (lineStyle != LineStyleType.None)
					{
						num = 1;
						continue;
					}
					return;
				}
				goto IL_0014;
			}
			IL_00BB:
			try
			{
				A_5.DrawLine(pen, A_1, A_2, A_3, A_4);
				break;
			}
			finally
			{
				num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						((IDisposable)pen).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_00A5;
					}
					if (pen == null)
					{
						break;
					}
					num = 1;
				}
				IL_00A5:;
			}
			IL_0052:
			goto IL_00A8;
		}
	}

	// Token: 0x06004B1C RID: 19228 RVA: 0x002DAD8C File Offset: 0x002D9D8C
	private Pen ᜂ(IBorder A_0)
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
		Color color = this.ᜀ(A_0.Color);
		return new Pen(color, this.ᜀ(A_0))
		{
			DashStyle = this.ᜁ(A_0)
		};
	}

	// Token: 0x06004B1D RID: 19229 RVA: 0x002DADF0 File Offset: 0x002D9DF0
	private DashStyle ᜁ(IBorder A_0)
	{
		DashStyle dashStyle;
		for (;;)
		{
			IL_0044:
			dashStyle = DashStyle.Solid;
			LineStyleType lineStyle = A_0.LineStyle;
			int num = 3;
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
						return dashStyle;
					case 1:
						return dashStyle;
					case 2:
						return dashStyle;
					case 3:
						switch (lineStyle)
						{
						case LineStyleType.Thin:
						case LineStyleType.Medium:
						case LineStyleType.Thick:
						case LineStyleType.Double:
						case LineStyleType.Hair:
							dashStyle = DashStyle.Solid;
							num = 0;
							continue;
						case LineStyleType.Dashed:
						case LineStyleType.MediumDashed:
							dashStyle = DashStyle.Dash;
							num = 1;
							continue;
						case LineStyleType.Dotted:
							dashStyle = DashStyle.Dot;
							num = 6;
							continue;
						case LineStyleType.DashDot:
						case LineStyleType.MediumDashDot:
						case LineStyleType.SlantedDashDot:
							goto IL_00B0;
						case LineStyleType.DashDotDot:
						case LineStyleType.MediumDashDotDot:
							dashStyle = DashStyle.DashDotDot;
							num = 4;
							continue;
						default:
							num = 7;
							continue;
						}
						break;
					case 4:
						return dashStyle;
					case 5:
						return dashStyle;
					case 6:
						return dashStyle;
					case 7:
						if (true)
						{
						}
						num = 5;
						continue;
					}
					goto IL_0044;
				}
				IL_00B0:
				dashStyle = DashStyle.DashDot;
				num = 2;
			}
		}
		return dashStyle;
	}

	// Token: 0x06004B1E RID: 19230 RVA: 0x002DAF08 File Offset: 0x002D9F08
	private float ᜀ(IBorder A_0)
	{
		float num;
		for (;;)
		{
			num = 0f;
			LineStyleType lineStyle = A_0.LineStyle;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					return num;
				case 2:
					return num;
				case 3:
					return num;
				case 4:
					return num;
				case 5:
					switch (lineStyle)
					{
					case LineStyleType.Thin:
					case LineStyleType.Dashed:
					case LineStyleType.Dotted:
					case LineStyleType.Double:
					case LineStyleType.DashDot:
					case LineStyleType.DashDotDot:
					case LineStyleType.SlantedDashDot:
						num = 1f;
						num2 = 6;
						continue;
					case LineStyleType.Medium:
					case LineStyleType.MediumDashed:
					case LineStyleType.MediumDashDot:
					case LineStyleType.MediumDashDotDot:
						num = 2f;
						num2 = 1;
						continue;
					case LineStyleType.Thick:
						num = 3f;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case LineStyleType.Hair:
						num = 0.5f;
						if (true)
						{
						}
						num2 = 4;
						continue;
					default:
						num2 = 0;
						continue;
					}
					break;
				case 6:
					return num;
				}
				break;
			}
		}
		return num;
	}

	// Token: 0x06004B1F RID: 19231 RVA: 0x002DB020 File Offset: 0x002DA020
	private Image ᜀ(int A_0, int A_1, ImageType A_2, Stream A_3, EmfType A_4)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			Image image;
			for (;;)
			{
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					Image image2;
					switch (num2)
					{
					case 0:
						A_3 = new MemoryStream();
						num2 = 7;
						continue;
					case 1:
						switch (A_2)
						{
						case ImageType.Bitmap:
							image = new Bitmap(A_0, A_1);
							num2 = 2;
							continue;
						case ImageType.Metafile:
							num2 = 6;
							continue;
						default:
							num2 = 3;
							continue;
						}
						break;
					case 2:
						goto IL_0176;
					case 3:
						num2 = 4;
						continue;
					case 4:
						goto IL_0198;
					case 5:
						try
						{
							Graphics graphics = Graphics.FromImage(image2);
							try
							{
								IntPtr hdc = graphics.GetHdc();
								Rectangle rectangle = new Rectangle(0, 0, A_0, A_1);
								image = new Metafile(A_3, hdc, rectangle, MetafileFrameUnit.Pixel, A_4);
								graphics.ReleaseHdc();
							}
							finally
							{
								num2 = 2;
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
										switch (num2)
										{
										case 0:
											goto IL_0103;
										case 1:
											((IDisposable)graphics).Dispose();
											num2 = 0;
											continue;
										}
										break;
									}
									IL_00E6:
									if (graphics != null)
									{
										num2 = 1;
										continue;
									}
									break;
									goto IL_00E6;
								}
								IL_0103:;
							}
							return image;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_0146;
								case 2:
									((IDisposable)image2).Dispose();
									num2 = 1;
									continue;
								}
								if (image2 == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_0146:;
						}
						goto IL_0149;
					case 6:
						if (A_3 == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0149;
					case 7:
						goto IL_0149;
					}
					break;
					IL_0149:
					image2 = new Bitmap(A_0, A_1);
					num2 = 5;
				}
			}
			IL_0176:
			return image;
			IL_0198:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷圹崻夽┿ᙁ㵃㙅ⵇ", num));
		}
		}
	}

	// Token: 0x06004B20 RID: 19232 RVA: 0x002DB218 File Offset: 0x002DA218
	private Image ᜀ(int A_0, int A_1, int A_2, int A_3, sprᱥ A_4, sprᱥ A_5)
	{
		for (;;)
		{
			switch (0)
			{
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0024;
				}
				break;
			}
		}
		IL_0024:
		if (false)
		{
		}
		if (true)
		{
		}
		int num = A_4.ᜀ(A_0, A_2);
		int num2 = A_5.ᜀ(A_1, A_3);
		Image image = new Bitmap(num2, num);
		Graphics graphics = Graphics.FromImage(image);
		try
		{
			graphics.FillRectangle(Brushes.White, new Rectangle(0, 0, num2, num));
		}
		finally
		{
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					((IDisposable)graphics).Dispose();
					num3 = 2;
					continue;
				case 2:
					goto IL_00B3;
				}
				if (graphics == null)
				{
					break;
				}
				num3 = 0;
			}
			IL_00B3:;
		}
		return image;
	}

	// Token: 0x04002203 RID: 8707
	private spr\u2310 ᜀ = new spr\u2310();

	// Token: 0x020004C3 RID: 1219
	// (Invoke) Token: 0x06004B23 RID: 19235
	private delegate void ᜀ(XlsWorksheet A_0, spr\u25A6.ᜀ A_1, int A_2, int A_3, Graphics A_4, sprᱥ A_5, sprᱥ A_6);

	// Token: 0x020004C4 RID: 1220
	// (Invoke) Token: 0x06004B27 RID: 19239
	private delegate void ᜁ(IXLSRange A_0, Rectangle A_1, Graphics A_2);
}
