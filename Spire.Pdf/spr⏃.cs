using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;
using Spire.Pdf.General.Paper.Drawing;

// Token: 0x0200079B RID: 1947
internal class spr\u23C3
{
	// Token: 0x06003AEE RID: 15086 RVA: 0x002FEF80 File Offset: 0x002FDF80
	private spr\u23C3()
	{
	}

	// Token: 0x06003AEF RID: 15087 RVA: 0x002FEF94 File Offset: 0x002FDF94
	public static Brush ᜀ(sprᤕ A_0)
	{
		int num = 10;
		for (;;)
		{
			PsBrushType psBrushType = A_0.ᜋ();
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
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
						switch (psBrushType)
						{
						case PsBrushType.Solid:
							goto IL_00AF;
						case PsBrushType.Hatch:
							goto IL_0080;
						case PsBrushType.Texture:
							goto IL_00BB;
						case PsBrushType.LinearGradient:
							goto IL_0074;
						case PsBrushType.PathGradient:
							goto IL_00A3;
						}
						break;
					}
					num2 = 2;
					continue;
				case 1:
					goto IL_00A1;
				case 2:
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_0074:
		return spr\u23C3.ᜀ((spr\u201C)A_0);
		IL_0080:
		return spr\u23C3.ᜀ((spr᮷)A_0);
		IL_00A1:
		throw new InvalidOperationException(PdfNamedAction.b("\udd87\ue489\ue78b\ue08dﾏ\ue591望뚕流\ue899\ue99b\ued9d좟芡킣\udfa5\ud8a7쾩芫", num));
		IL_00A3:
		return spr\u23C3.ᜁ((spr\u1D5C)A_0);
		IL_00AF:
		return spr\u23C3.ᜀ((spr\u253E)A_0);
		IL_00BB:
		return spr\u23C3.ᜀ((spr\u1BE7)A_0);
	}

	// Token: 0x06003AF0 RID: 15088 RVA: 0x002FF07C File Offset: 0x002FE07C
	private static Brush ᜁ(spr\u1D5C A_0)
	{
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
			switch (0)
			{
			}
			break;
		}
		spr\u22F8 spr_u22F = new spr\u22F8();
		A_0.ᜂ().ᜀ(spr_u22F);
		GraphicsPath graphicsPath = spr_u22F.ᜀ();
		Brush brush;
		try
		{
			for (;;)
			{
				PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
				pathGradientBrush.CenterPoint = A_0.ᜁ();
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0127;
					case 1:
						pathGradientBrush.InterpolationColors = spr\u23C3.ᜀ(A_0, true);
						num = 0;
						continue;
					case 2:
						if (A_0.ᜇ() != null)
						{
							num = 1;
							continue;
						}
						goto IL_0127;
					case 3:
						if (spr\u2262.ᜀ(A_0.ᜀ(), null))
						{
							num = 5;
							continue;
						}
						goto IL_00E8;
					case 4:
						goto IL_00E8;
					case 5:
						pathGradientBrush.CenterColor = A_0.ᜀ().ᜈ();
						num = 4;
						continue;
					case 6:
						goto IL_013C;
					}
					break;
					IL_00E8:
					pathGradientBrush.MultiplyTransform(spr\u20AD.ᜁ(A_0.ᜉ()));
					pathGradientBrush.WrapMode = A_0.ᜊ();
					num = 2;
					continue;
					IL_0127:
					spr\u23C3.ᜀ(A_0, pathGradientBrush);
					brush = pathGradientBrush;
					num = 6;
				}
			}
			IL_013C:;
		}
		finally
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0179;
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
			IL_0179:;
		}
		return brush;
	}

	// Token: 0x06003AF1 RID: 15089 RVA: 0x002FF218 File Offset: 0x002FE218
	private static void ᜀ(spr\u1D5C A_0, PathGradientBrush A_1)
	{
		int num = 5;
		Color[] array;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_004E;
				}
				break;
			case 1:
				if (true)
				{
				}
				if (num2 >= A_0.ᜃ().Length)
				{
					num = 4;
					continue;
				}
				array[num2] = A_0.ᜃ()[num2].ᜈ();
				num2++;
				num = 3;
				continue;
			case 2:
				goto IL_009B;
			case 3:
				goto IL_009B;
			case 4:
				goto IL_00CE;
			}
			IL_0028:
			if (A_0.ᜃ() == null)
			{
				num = 0;
				continue;
			}
			array = new Color[A_0.ᜃ().Length];
			num2 = 0;
			num = 2;
			continue;
			goto IL_0028;
			IL_009B:
			num = 1;
		}
		IL_004E:
		if (false)
		{
		}
		return;
		IL_00CE:
		A_1.SurroundColors = array;
	}

	// Token: 0x06003AF2 RID: 15090 RVA: 0x002FF2FC File Offset: 0x002FE2FC
	private static Brush ᜀ(spr\u201C A_0)
	{
		LinearGradientBrush linearGradientBrush;
		for (;;)
		{
			linearGradientBrush = new LinearGradientBrush(A_0.ᜅ(), A_0.ᜀ().ᜈ(), A_0.ᜁ().ᜈ(), 0f, A_0.ᜂ());
			linearGradientBrush.MultiplyTransform(spr\u20AD.ᜁ(A_0.ᜉ()));
			linearGradientBrush.WrapMode = A_0.ᜊ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					linearGradientBrush.InterpolationColors = spr\u23C3.ᜀ(A_0, false);
					num = 2;
					continue;
				case 1:
					if (A_0.ᜈ() == null)
					{
						goto IL_00BD;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 2:
					return linearGradientBrush;
				case 3:
					goto IL_00BD;
				case 4:
					if (A_0.ᜇ() != null)
					{
						num = 0;
						continue;
					}
					return linearGradientBrush;
				case 5:
					if (true)
					{
					}
					linearGradientBrush.Blend = spr\u23C3.ᜀ(A_0);
					num = 3;
					continue;
				}
				break;
				IL_00BD:
				num = 4;
			}
		}
		return linearGradientBrush;
	}

	// Token: 0x06003AF3 RID: 15091 RVA: 0x002FF414 File Offset: 0x002FE414
	private static ColorBlend ᜀ(spr\u1F58 A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			Color[] array;
			float[] array2;
			for (;;)
			{
				array = new Color[A_0.ᜇ().Length];
				array2 = new float[A_0.ᜇ().Length];
				int num = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E0;
				}
				if (false)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= A_0.ᜇ().Length)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						array[num] = A_0.ᜇ()[num].ᜀ().ᜈ();
						array2[num] = A_0.ᜇ()[num].ᜁ();
						num++;
						num2 = 2;
						continue;
					case 1:
						goto IL_0076;
					case 2:
						goto IL_0076;
					case 3:
						goto IL_009E;
					}
					break;
					IL_0076:
					num2 = 0;
				}
			}
			IL_009E:
			IL_00E0:
			return new ColorBlend
			{
				Colors = array,
				Positions = array2
			};
		}
		}
	}

	// Token: 0x06003AF4 RID: 15092 RVA: 0x002FF518 File Offset: 0x002FE518
	private static Blend ᜀ(spr\u1F58 A_0)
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
		return new Blend
		{
			Factors = A_0.ᜈ(),
			Positions = A_0.ᜆ()
		};
	}

	// Token: 0x06003AF5 RID: 15093 RVA: 0x002FF574 File Offset: 0x002FE574
	private static Brush ᜀ(spr\u1BE7 A_0)
	{
		TextureBrush textureBrush;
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
			ImageAttributes imageAttributes = new ImageAttributes();
			spr\u23C3.ᜁ(A_0, imageAttributes);
			spr\u23C3.ᜀ(A_0, imageAttributes);
			Image image = Image.FromStream(new MemoryStream(A_0.ᜁ()));
			RectangleF rectangleF = spr\u23C3.ᜀ(A_0, image);
			try
			{
				textureBrush = new TextureBrush(image, rectangleF, imageAttributes);
			}
			catch (Exception)
			{
				textureBrush = spr\u23C3.ᜀ(image, rectangleF, imageAttributes);
			}
			break;
		}
		}
		textureBrush.Transform = spr\u20AD.ᜁ(A_0.ᜉ());
		textureBrush.WrapMode = A_0.ᜊ();
		return textureBrush;
	}

	// Token: 0x06003AF6 RID: 15094 RVA: 0x002FF624 File Offset: 0x002FE624
	private static TextureBrush ᜀ(Image A_0, RectangleF A_1, ImageAttributes A_2)
	{
		Bitmap bitmap;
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
			bitmap = new Bitmap(A_0.Width, A_0.Height);
			bitmap.SetResolution(A_0.HorizontalResolution, A_0.VerticalResolution);
			Graphics graphics = Graphics.FromImage(bitmap);
			try
			{
				if (true)
				{
				}
				graphics.DrawImage(A_0, 0, 0, A_0.Width, A_0.Height);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_00A9;
					case 2:
						((IDisposable)graphics).Dispose();
						num = 1;
						continue;
					}
					if (graphics == null)
					{
						break;
					}
					num = 2;
				}
				IL_00A9:;
			}
			break;
		}
		}
		return new TextureBrush(bitmap, A_1, A_2);
	}

	// Token: 0x06003AF7 RID: 15095 RVA: 0x002FF6F8 File Offset: 0x002FE6F8
	private static void ᜁ(spr\u1BE7 A_0, ImageAttributes A_1)
	{
		int num = 2;
		ColorMap[] array;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				goto IL_00EE;
			case 1:
				if (num2 >= array.Length)
				{
					num = 0;
					continue;
				}
				array[num2] = new ColorMap
				{
					OldColor = A_0.ᜃ()[num2 * 2].ᜈ(),
					NewColor = A_0.ᜃ()[num2 * 2 + 1].ᜈ()
				};
				num2++;
				num = 5;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_004E;
				}
				break;
			case 4:
				goto IL_00BD;
			case 5:
				goto IL_00BD;
			}
			IL_0028:
			if (A_0.ᜃ() == null)
			{
				num = 3;
				continue;
			}
			array = new ColorMap[A_0.ᜃ().Length / 2];
			num2 = 0;
			num = 4;
			continue;
			goto IL_0028;
			IL_00BD:
			if (true)
			{
			}
			num = 1;
		}
		IL_004E:
		if (false)
		{
		}
		return;
		IL_00EE:
		A_1.SetRemapTable(array);
	}

	// Token: 0x06003AF8 RID: 15096 RVA: 0x002FF7FC File Offset: 0x002FE7FC
	private static void ᜀ(spr\u1BE7 A_0, ImageAttributes A_1)
	{
		int num = 9;
		ColorMatrix colorMatrix;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_0100;
			case 1:
				num = 4;
				continue;
			case 2:
			{
				int num2 = 0;
				num = 8;
				continue;
			}
			case 3:
			{
				int num2;
				if (num2 >= 4)
				{
					num = 1;
					continue;
				}
				colorMatrix[num2, num2] = A_0.ᜂ();
				num2++;
				num = 5;
				continue;
			}
			case 4:
				goto IL_010E;
			case 5:
				goto IL_0080;
			case 6:
			{
				FileFormat fileFormat;
				if (fileFormat == FileFormat.Gif)
				{
					num = 2;
					continue;
				}
				colorMatrix[3, 3] = A_0.ᜂ();
				num = 0;
				continue;
			}
			case 7:
				return;
			case 8:
				goto IL_0080;
			}
			IL_004A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004A;
			default:
			{
				if (false)
				{
				}
				if (A_0.ᜂ() == -3.4028235E+38f)
				{
					num = 7;
					continue;
				}
				colorMatrix = new ColorMatrix();
				FileFormat fileFormat = spr\u2075.\u171B(A_0.ᜁ());
				num = 6;
				continue;
			}
			}
			IL_0080:
			num = 3;
		}
		return;
		IL_0100:
		IL_010E:
		A_1.SetColorMatrix(colorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
	}

	// Token: 0x06003AF9 RID: 15097 RVA: 0x002FF934 File Offset: 0x002FE934
	private static RectangleF ᜀ(spr\u1BE7 A_0, Image A_1)
	{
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
			if (A_0.ᜀ() == RectangleF.Empty)
			{
				return new RectangleF(0f, 0f, (float)A_1.Width, (float)A_1.Height);
			}
			break;
		}
		return A_0.ᜀ();
	}

	// Token: 0x06003AFA RID: 15098 RVA: 0x002FF9A8 File Offset: 0x002FE9A8
	private static Brush ᜀ(spr᮷ A_0)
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
		return new HatchBrush(A_0.ᜀ(), A_0.ᜂ().ᜈ(), A_0.ᜁ().ᜈ());
	}

	// Token: 0x06003AFB RID: 15099 RVA: 0x002FFA04 File Offset: 0x002FEA04
	private static Brush ᜀ(spr\u253E A_0)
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
		return new SolidBrush(A_0.ᜀ().ᜈ());
	}

	// Token: 0x06003AFC RID: 15100 RVA: 0x002FFA50 File Offset: 0x002FEA50
	public static spr\u1BE7 ᜀ(spr\u1D5C A_0)
	{
		switch (0)
		{
		default:
		{
			PathGradientBrush pathGradientBrush = (PathGradientBrush)spr\u23C3.ᜀ(A_0);
			spr\u1BE7 spr_u1BE2;
			try
			{
				if (true)
				{
				}
				RectangleF rectangle = pathGradientBrush.Rectangle;
				Bitmap bitmap = new Bitmap(100, 100);
				try
				{
					for (;;)
					{
						bitmap.SetResolution(96f, 96f);
						spr\u25FD spr_u25FD = spr\u25FD.ᜀ(rectangle, new RectangleF(0f, 0f, (float)bitmap.Width, (float)bitmap.Height));
						Graphics graphics = Graphics.FromImage(bitmap);
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0193;
							case 1:
								goto IL_0100;
							case 2:
								try
								{
									graphics.PageUnit = GraphicsUnit.Pixel;
									graphics.Transform = spr\u20AD.ᜁ(spr_u25FD);
									graphics.FillRectangle(pathGradientBrush, rectangle);
									goto IL_0158;
								}
								finally
								{
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											((IDisposable)graphics).Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_00FD;
										}
										if (graphics == null)
										{
											break;
										}
										num = 0;
									}
									IL_00FD:;
								}
								goto Block_4;
							}
							break;
							IL_0158:
							MemoryStream memoryStream = new MemoryStream();
							num = 1;
							continue;
							Block_4:
							byte[] array;
							try
							{
								IL_0100:
								bitmap.Save(memoryStream, ImageFormat.Png);
								array = spr\u1CC6.ᜀ(memoryStream);
								goto IL_016D;
							}
							finally
							{
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 1:
										((IDisposable)memoryStream).Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0155;
									}
									if (memoryStream == null)
									{
										break;
									}
									num = 1;
								}
								IL_0155:;
							}
							goto IL_0158;
							IL_016D:
							spr\u1BE7 spr_u1BE = new spr\u1BE7(array);
							spr_u1BE.ᜀ(spr_u25FD.\u1713());
							spr_u1BE2 = spr_u1BE;
							num = 0;
						}
					}
					IL_0193:;
				}
				finally
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_01D3;
						case 2:
							((IDisposable)bitmap).Dispose();
							num = 0;
							continue;
						}
						if (bitmap == null)
						{
							break;
						}
						num = 2;
					}
					IL_01D3:;
				}
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_022D;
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
							((IDisposable)pathGradientBrush).Dispose();
							num = 1;
							continue;
						}
						break;
					}
					if (pathGradientBrush == null)
					{
						break;
					}
					num = 2;
				}
				IL_022D:;
			}
			return spr_u1BE2;
		}
		}
	}
}
