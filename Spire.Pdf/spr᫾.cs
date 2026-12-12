using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using Spire.Pdf.Actions;

// Token: 0x0200050E RID: 1294
internal class spr\u1AFE
{
	// Token: 0x060022F6 RID: 8950 RVA: 0x001AFA44 File Offset: 0x001AEA44
	public static float[] ᜁ(float[] A_0)
	{
		switch (0)
		{
		default:
		{
			double num6;
			double num10;
			double num11;
			for (;;)
			{
				float num = A_0[0];
				float num2 = A_0[1];
				float num3 = A_0[2];
				double num4 = (double)num / 255.0;
				double num5 = (double)num2 / 255.0;
				num6 = (double)num3 / 255.0;
				int num7 = 5;
				for (;;)
				{
					double num8;
					double num9;
					switch (num7)
					{
					case 0:
						num8 = num4 / 12.92;
						goto IL_018C;
					case 1:
						num7 = 9;
						continue;
					case 2:
						num8 = Math.Pow((num4 + 0.055) / 1.055, 2.2);
						goto IL_018C;
					case 3:
						num7 = 0;
						continue;
					case 4:
						if (num5 <= 0.04045)
						{
							num7 = 7;
							continue;
						}
						num7 = 6;
						continue;
					case 5:
						if (num4 > 0.04045)
						{
							num7 = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E9;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num7 = 3;
							continue;
						}
						break;
					case 6:
						num9 = Math.Pow((num5 + 0.055) / 1.055, 2.2);
						goto IL_01E7;
					case 7:
						num7 = 11;
						continue;
					case 8:
						if (num6 <= 0.04045)
						{
							num7 = 1;
							continue;
						}
						num7 = 10;
						continue;
					case 9:
						goto IL_013B;
					case 10:
						goto IL_0106;
					case 11:
						num9 = num5 / 12.92;
						goto IL_01E7;
					}
					break;
					IL_018C:
					num10 = num8;
					num7 = 4;
					continue;
					IL_01E9:
					num7 = 8;
					continue;
					IL_01E7:
					num11 = num9;
					goto IL_01E9;
				}
			}
			IL_0106:
			double num12 = Math.Pow((num6 + 0.055) / 1.055, 2.2);
			goto IL_0216;
			IL_013B:
			num12 = num6 / 12.92;
			IL_0216:
			double num13 = num12;
			return new float[]
			{
				(float)(num10 * 0.4124 + num11 * 0.3576 + num13 * 0.1805),
				(float)(num10 * 0.2126 + num11 * 0.7152 + num13 * 0.0722),
				(float)(num10 * 0.0193 + num11 * 0.1192 + num13 * 0.9505)
			};
		}
		}
	}

	// Token: 0x060022F7 RID: 8951 RVA: 0x001AFCF4 File Offset: 0x001AECF4
	internal static float[] ᜀ(float[] A_0)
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
		float num = A_0[0];
		float num2 = A_0[1];
		float num3 = A_0[2];
		double num4 = 3.240479 * (double)num - 1.53715 * (double)num2 - 0.498535 * (double)num3;
		double num5 = -0.969256 * (double)num + 1.875991 * (double)num2 + 0.041556 * (double)num3;
		double num6 = 0.055648 * (double)num - 0.204043 * (double)num2 + 1.057311 * (double)num3;
		return new float[]
		{
			(float)spr\u1AFE.ᜃ(num4),
			(float)spr\u1AFE.ᜃ(num5),
			(float)spr\u1AFE.ᜃ(num6)
		};
	}

	// Token: 0x060022F8 RID: 8952 RVA: 0x001AFDE0 File Offset: 0x001AEDE0
	internal static byte ᜀ(byte A_0, byte A_1, byte A_2, byte[] A_3)
	{
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 9;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007E;
				default:
					if (false)
					{
					}
					if (A_0 >= A_3[0])
					{
						num = 12;
						continue;
					}
					return byte.MaxValue;
				}
				break;
			case 2:
				num = 8;
				continue;
			case 3:
				num = 13;
				continue;
			case 4:
				if (A_2 >= A_3[4])
				{
					num = 2;
					continue;
				}
				return byte.MaxValue;
			case 5:
				goto IL_0114;
			case 7:
				num = 1;
				continue;
			case 8:
				if (A_2 > A_3[5])
				{
					if (true)
					{
					}
					num = 5;
					continue;
				}
				return 0;
			case 9:
				if (A_1 <= A_3[3])
				{
					goto IL_007E;
				}
				return byte.MaxValue;
			case 10:
				num = 4;
				continue;
			case 11:
				if (A_0 <= A_3[1])
				{
					num = 3;
					continue;
				}
				return byte.MaxValue;
			case 12:
				num = 11;
				continue;
			case 13:
				if (A_1 >= A_3[2])
				{
					num = 0;
					continue;
				}
				return byte.MaxValue;
			}
			if (A_3 != null)
			{
				num = 7;
				continue;
			}
			break;
			IL_007E:
			num = 10;
		}
		return byte.MaxValue;
		IL_0114:
		return byte.MaxValue;
	}

	// Token: 0x060022F9 RID: 8953 RVA: 0x001AFF28 File Offset: 0x001AEF28
	private static int ᜃ(double A_0)
	{
		if (A_0 <= 0.0031308)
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
				return (int)(spr\u1AFE.ᜂ(A_0 * 12.92) * 255.0 + 0.5);
			}
		}
		return (int)(spr\u1AFE.ᜂ(1.055 * Math.Pow(A_0, 0.4166666666666667) - 0.055) * 255.0 + 0.5);
	}

	// Token: 0x060022FA RID: 8954 RVA: 0x001AFFD4 File Offset: 0x001AEFD4
	private static double ᜂ(double A_0)
	{
		int num = 2;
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
					goto IL_005A;
				case 1:
					if (A_0 > 1.0)
					{
						num = 3;
						continue;
					}
					return A_0;
				case 3:
					goto IL_008A;
				}
				if (A_0 >= 0.0)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			num = 0;
		}
		IL_005A:
		return 0.0;
		IL_008A:
		return 1.0;
	}

	// Token: 0x060022FB RID: 8955 RVA: 0x001B0078 File Offset: 0x001AF078
	public static double ᜁ(double A_0)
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
		double num = 0.017453292519943295;
		return A_0 * num;
	}

	// Token: 0x060022FC RID: 8956 RVA: 0x001B00C0 File Offset: 0x001AF0C0
	public static double ᜀ(double A_0)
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
		double num = 57.29577951308232;
		return A_0 * num;
	}

	// Token: 0x060022FD RID: 8957 RVA: 0x001B0108 File Offset: 0x001AF108
	internal static Array ᜀ(Type A_0, int A_1, int A_2)
	{
		Array array;
		for (;;)
		{
			IL_0018:
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005B:
				goto IL_005D;
			default:
				if (false)
				{
				}
				array = Array.CreateInstance(Array.CreateInstance(A_0, 1).GetType(), A_1);
				num = 0;
				num2 = 3;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					goto IL_0098;
				case 1:
					return array;
				case 2:
					if (true)
					{
					}
					if (num >= A_1)
					{
						num2 = 1;
						continue;
					}
					array.SetValue(Array.CreateInstance(A_0, A_2), num);
					num++;
					num2 = 0;
					continue;
				case 3:
					goto IL_005B;
				}
				goto IL_0018;
			}
			IL_0098:
			IL_005D:
			num2 = 2;
			goto IL_0002;
		}
		return array;
	}

	// Token: 0x060022FE RID: 8958 RVA: 0x001B01B0 File Offset: 0x001AF1B0
	public static byte[] ᜀ(string A_0)
	{
		int num = 4;
		for (;;)
		{
			byte[] array;
			int num2;
			int length;
			switch (num)
			{
			case 0:
				goto IL_008E;
			case 1:
				return array;
			case 2:
				goto IL_003B;
			case 3:
				if (num2 >= length)
				{
					num = 1;
					continue;
				}
				array[num2] = (byte)A_0[num2];
				num2++;
				num = 5;
				continue;
			case 5:
				goto IL_008E;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num = 2;
				continue;
			}
			length = A_0.Length;
			array = new byte[length];
			num2 = 0;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 0;
				continue;
			}
			IL_008E:
			num = 3;
		}
		IL_003B:
		return null;
	}

	// Token: 0x060022FF RID: 8959 RVA: 0x001B0274 File Offset: 0x001AF274
	public static Matrix ᜁ(Matrix A_0, Matrix A_1)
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
		return new Matrix(A_0.Elements[0] * A_1.Elements[0] + A_0.Elements[1] * A_1.Elements[2], A_0.Elements[0] * A_1.Elements[1] + A_0.Elements[1] * A_1.Elements[3], A_0.Elements[2] * A_1.Elements[0] + A_0.Elements[3] * A_1.Elements[2], A_0.Elements[2] * A_1.Elements[1] + A_0.Elements[3] * A_1.Elements[3], A_0.OffsetX * A_1.Elements[0] + A_0.OffsetY * A_1.Elements[2] + A_1.OffsetX, A_0.OffsetX * A_1.Elements[1] + A_0.OffsetY * A_1.Elements[3] + A_1.OffsetY);
	}

	// Token: 0x06002300 RID: 8960 RVA: 0x001B038C File Offset: 0x001AF38C
	public static Matrix ᜀ(Matrix A_0, Matrix A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 7;
			float num3;
			for (;;)
			{
				float num2;
				switch (num)
				{
				case 0:
					num2 = A_0.Elements[1];
					goto IL_00DF;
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
						num = 6;
						continue;
					}
					break;
				case 2:
					num = 0;
					continue;
				case 3:
					num2 = -A_0.Elements[1];
					goto IL_00DF;
				case 4:
					if (A_0.Elements[2] == 0f)
					{
						num = 1;
						continue;
					}
					num = 5;
					continue;
				case 5:
					goto IL_00A7;
				case 6:
					goto IL_0091;
				}
				IL_0052:
				if (A_0.Elements[1] == 0f)
				{
					num = 2;
					continue;
				}
				num = 3;
				continue;
				goto IL_0052;
				IL_00DF:
				num3 = num2;
				num = 4;
			}
			IL_0091:
			float num4 = A_0.Elements[2];
			goto IL_010C;
			IL_00A7:
			num4 = -A_0.Elements[2];
			IL_010C:
			float num5 = num4;
			float num6 = A_1.Elements[1];
			float num7 = A_1.Elements[2];
			return new Matrix(A_0.Elements[0] * A_1.Elements[0] + num3 * num7, A_0.Elements[0] * num6 + num3 * A_1.Elements[3], num5 * A_1.Elements[0] + A_0.Elements[3] * num7, num5 * num6 + A_0.Elements[3] * A_1.Elements[3], A_0.OffsetX * A_1.Elements[0] + A_0.OffsetY * num7 + A_1.OffsetX, A_0.OffsetX * num6 + A_0.OffsetY * A_1.Elements[3] + A_1.OffsetY);
		}
		}
	}

	// Token: 0x06002301 RID: 8961 RVA: 0x001B0550 File Offset: 0x001AF550
	public static Matrix ᜀ(Matrix A_0)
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
		float num = A_0.Elements[0] * A_0.Elements[3] - A_0.Elements[1] * A_0.Elements[2];
		float num2 = (float)(1.0 / (double)num);
		return new Matrix(A_0.Elements[3] * num2, -A_0.Elements[1] * num2, -A_0.Elements[2] * num2, A_0.Elements[0] * num2, (A_0.Elements[2] * A_0.OffsetY - A_0.OffsetX * A_0.Elements[3]) * num2, (A_0.OffsetX * A_0.Elements[1] - A_0.Elements[0] * A_0.OffsetY) * num2);
	}

	// Token: 0x06002302 RID: 8962 RVA: 0x001B0630 File Offset: 0x001AF630
	public unsafe static Image ᜀ(Bitmap A_0, sprẀ A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			Rectangle rectangle = new Rectangle(0, 0, A_0.Width, A_0.Height);
			int width = A_0.Width;
			int height = A_0.Height;
			BitmapData bitmapData = A_0.LockBits(rectangle, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
			sprẀ sprẀ = new sprẀ(width, height);
			uint num = 4278190080U;
			try
			{
				for (;;)
				{
					int num2 = 0;
					int num3 = 2;
					for (;;)
					{
						int num4;
						byte* ptr;
						switch (num3)
						{
						case 0:
							num2++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0136;
							default:
								if (false)
								{
								}
								num3 = 5;
								continue;
							}
							break;
						case 1:
							num3 = 7;
							continue;
						case 2:
							goto IL_012A;
						case 3:
							goto IL_0136;
						case 4:
						{
							if (num4 >= width)
							{
								num3 = 0;
								continue;
							}
							byte b = ptr[4 * num4 + 2];
							byte b2 = ptr[4 * num4 + 1];
							byte b3 = ptr[(IntPtr)4 * (IntPtr)num4];
							int num5 = Color.FromArgb((int)b, (int)b2, (int)b3).ToArgb();
							int num6 = A_1.ᜂ(num4, num2).ToArgb();
							long num7 = (long)(((ulong)num6 & 18446744073692774400UL) | (ulong)(num5 & (int)(~(int)num)));
							sprẀ.ᜀ(num4, num2, Color.FromArgb((int)num7));
							num4++;
							num3 = 6;
							continue;
						}
						case 5:
							goto IL_012A;
						case 6:
							goto IL_01A5;
						case 7:
							goto IL_01D3;
						case 8:
							goto IL_01A5;
						}
						break;
						IL_012A:
						num3 = 3;
						continue;
						IL_0136:
						if (num2 >= height)
						{
							num3 = 1;
							continue;
						}
						ptr = (byte*)(void*)bitmapData.Scan0 + (IntPtr)num2 * (IntPtr)bitmapData.Stride;
						num4 = 0;
						num3 = 8;
						continue;
						IL_01A5:
						num3 = 4;
					}
				}
				IL_01D3:;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			A_0.UnlockBits(bitmapData);
			return Image.FromStream(sprẀ.ᜄ());
		}
		}
	}

	// Token: 0x06002303 RID: 8963 RVA: 0x001B0848 File Offset: 0x001AF848
	public unsafe static Image ᜀ(Bitmap A_0, float A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			BitmapData bitmapData;
			sprẀ sprẀ;
			for (;;)
			{
				int height;
				int width;
				switch (num)
				{
				case 1:
					try
					{
						for (;;)
						{
							int num2 = 0;
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00C1;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00C1;
									default:
										if (false)
										{
										}
										num2++;
										num = 7;
										continue;
									}
									break;
								case 2:
								{
									if (num2 >= height)
									{
										num = 6;
										continue;
									}
									byte* ptr = (byte*)(void*)bitmapData.Scan0 + (IntPtr)num2 * (IntPtr)bitmapData.Stride;
									int num3 = 0;
									num = 0;
									continue;
								}
								case 3:
									goto IL_00A2;
								case 4:
									goto IL_01A8;
								case 5:
									goto IL_00C1;
								case 6:
									num = 4;
									continue;
								case 7:
									goto IL_00A2;
								case 8:
								{
									int num3;
									if (num3 >= width)
									{
										num = 1;
										continue;
									}
									byte* ptr;
									byte b = ptr[4 * num3 + 3];
									b = (byte)((float)b * A_1);
									byte b2 = ptr[4 * num3 + 2];
									byte b3 = ptr[4 * num3 + 1];
									byte b4 = ptr[(IntPtr)4 * (IntPtr)num3];
									sprẀ.ᜀ(num3, num2, Color.FromArgb((int)b, (int)b2, (int)b3, (int)b4));
									num3++;
									num = 5;
									continue;
								}
								}
								break;
								IL_00A2:
								num = 2;
								continue;
								IL_00C1:
								num = 8;
							}
						}
						IL_01A8:
						goto IL_0249;
					}
					catch (Exception ex)
					{
						throw ex;
					}
					goto IL_01B2;
				case 2:
					goto IL_01B2;
				case 3:
					goto IL_01FE;
				case 4:
					if (A_1 > 1f)
					{
						num = 2;
						continue;
					}
					goto IL_01FE;
				case 5:
					goto IL_01DC;
				case 6:
					if (true)
					{
					}
					A_1 = 0f;
					num = 5;
					continue;
				}
				if (A_1 < 0f)
				{
					num = 6;
					continue;
				}
				goto IL_01DC;
				IL_01B2:
				A_1 = 1f;
				num = 3;
				continue;
				IL_01DC:
				num = 4;
				continue;
				IL_01FE:
				Rectangle rectangle = new Rectangle(0, 0, A_0.Width, A_0.Height);
				width = A_0.Width;
				height = A_0.Height;
				bitmapData = A_0.LockBits(rectangle, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
				sprẀ = new sprẀ(width, height);
				num = 1;
			}
			IL_0249:
			A_0.UnlockBits(bitmapData);
			return Image.FromStream(sprẀ.ᜄ());
		}
		}
	}

	// Token: 0x06002304 RID: 8964 RVA: 0x001B0AD0 File Offset: 0x001AFAD0
	internal static Bitmap ᜀ(Image A_0)
	{
		switch (0)
		{
		default:
		{
			Bitmap bitmap;
			Bitmap bitmap2;
			BitmapData bitmapData;
			BitmapData bitmapData2;
			for (;;)
			{
				bitmap = A_0 as Bitmap;
				int width = A_0.Width;
				int height = A_0.Height;
				bitmap2 = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
				bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, A_0.PixelFormat);
				bitmapData2 = bitmap2.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, bitmap2.PixelFormat);
				IntPtr scan = bitmapData2.Scan0;
				IntPtr scan2 = bitmapData.Scan0;
				int num = 0;
				int stride = bitmapData2.Stride;
				int stride2 = bitmapData.Stride;
				int num2 = stride - bitmap2.Width;
				int num3 = 0;
				int num4 = 0;
				int num5 = 9;
				for (;;)
				{
					int num6;
					switch (num5)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0194;
						default:
							goto IL_0226;
						}
						break;
					case 1:
						goto IL_0194;
					case 2:
						goto IL_01DA;
					case 3:
						goto IL_00FF;
					case 4:
						num += num2;
						num5 = 12;
						continue;
					case 5:
						num5 = 7;
						continue;
					case 6:
					{
						if (num3 >= height)
						{
							num5 = 0;
							continue;
						}
						num6 = 0;
						int num7 = width * 4;
						num5 = 1;
						continue;
					}
					case 7:
						if (stride != width)
						{
							num5 = 4;
							continue;
						}
						goto IL_015D;
					case 8:
					{
						int num7;
						if (num6 >= num7)
						{
							num5 = 5;
							continue;
						}
						byte b = Marshal.ReadByte(scan2, num4 + num6 + 3);
						num5 = 13;
						continue;
					}
					case 9:
						goto IL_01BB;
					case 10:
					{
						byte b;
						Marshal.WriteByte(scan, num, b);
						num5 = 2;
						continue;
					}
					case 11:
						goto IL_01BB;
					case 12:
						goto IL_015D;
					case 13:
					{
						byte b;
						if (b != 0)
						{
							num5 = 10;
							continue;
						}
						goto IL_01DA;
					}
					}
					break;
					IL_00FF:
					num5 = 8;
					continue;
					IL_0194:
					goto IL_00FF;
					IL_015D:
					num3++;
					num4 += stride2;
					if (true)
					{
					}
					num5 = 11;
					continue;
					IL_01BB:
					num5 = 6;
					continue;
					IL_01DA:
					num++;
					num6 += 4;
					num5 = 3;
				}
			}
			IL_0226:
			if (false)
			{
			}
			bitmap2.UnlockBits(bitmapData2);
			bitmap.UnlockBits(bitmapData);
			return bitmap2;
		}
		}
	}

	// Token: 0x06002305 RID: 8965 RVA: 0x001B0D1C File Offset: 0x001AFD1C
	private byte[] ᜂ(Bitmap A_0)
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
		BitmapData bitmapData = A_0.LockBits(new Rectangle(0, 0, A_0.Width, A_0.Height), ImageLockMode.WriteOnly, A_0.PixelFormat);
		byte[] array = new byte[bitmapData.Height * bitmapData.Stride];
		Marshal.Copy(bitmapData.Scan0, array, 0, array.Length);
		array[5 * bitmapData.Stride + 5] = 1;
		Marshal.Copy(array, 0, bitmapData.Scan0, array.Length);
		A_0.UnlockBits(bitmapData);
		return array;
	}

	// Token: 0x06002306 RID: 8966 RVA: 0x001B0DC0 File Offset: 0x001AFDC0
	internal static Bitmap ᜁ(Bitmap A_0)
	{
		switch (0)
		{
		default:
		{
			Bitmap bitmap;
			BitmapData bitmapData;
			for (;;)
			{
				int width = A_0.Width;
				int height = A_0.Height;
				bitmap = new Bitmap(width, height, PixelFormat.Format1bppIndexed);
				bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format1bppIndexed);
				byte[] array = new byte[(width + 7) / 8];
				int num = 0;
				int num2 = 7;
				for (;;)
				{
					int num3;
					Color pixel;
					switch (num2)
					{
					case 0:
						goto IL_01AE;
					case 1:
						goto IL_00A0;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0175;
						default:
							goto IL_021E;
						}
						break;
					case 3:
						goto IL_00A0;
					case 4:
						if (num3 % 8 == 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_01AE;
					case 5:
						if (num3 >= width)
						{
							num2 = 13;
							continue;
						}
						num2 = 4;
						continue;
					case 6:
						goto IL_0175;
					case 7:
						goto IL_018C;
					case 8:
						array[num3 / 8] = 0;
						num2 = 0;
						continue;
					case 9:
						if ((double)pixel.GetBrightness() >= 0.5)
						{
							num2 = 11;
							continue;
						}
						goto IL_0175;
					case 10:
						goto IL_018C;
					case 11:
					{
						if (true)
						{
						}
						byte[] array2 = array;
						int num4 = num3 / 8;
						array2[num4] |= (byte)(128 >> num3 % 8);
						num2 = 6;
						continue;
					}
					case 12:
						if (num >= height)
						{
							num2 = 2;
							continue;
						}
						num3 = 0;
						num2 = 1;
						continue;
					case 13:
						Marshal.Copy(array, 0, (IntPtr)((long)bitmapData.Scan0 + (long)(bitmapData.Stride * num)), array.Length);
						num++;
						num2 = 10;
						continue;
					}
					break;
					IL_00A0:
					num2 = 5;
					continue;
					IL_0175:
					num3++;
					num2 = 3;
					continue;
					IL_018C:
					num2 = 12;
					continue;
					IL_01AE:
					pixel = A_0.GetPixel(num3, num);
					num2 = 9;
				}
			}
			IL_021E:
			if (false)
			{
			}
			bitmap.UnlockBits(bitmapData);
			return bitmap;
		}
		}
	}

	// Token: 0x06002307 RID: 8967 RVA: 0x001B0FFC File Offset: 0x001AFFFC
	public static Bitmap ᜁ(Stream A_0)
	{
		Bitmap bitmap2;
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			Bitmap bitmap = new Bitmap(A_0);
			bitmap2 = bitmap;
		}
		catch (Exception)
		{
			bitmap2 = null;
		}
		if (true)
		{
		}
		return bitmap2;
	}

	// Token: 0x06002308 RID: 8968 RVA: 0x001B1058 File Offset: 0x001B0058
	public static void ᜀ(Bitmap A_0)
	{
		int num = 1;
		try
		{
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					string text;
					string text2;
					switch (num2)
					{
					case 1:
						goto IL_01EF;
					case 2:
						goto IL_00EA;
					case 3:
						if (Directory.Exists(text))
						{
							goto IL_0059;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EA;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 4:
						Directory.CreateDirectory(text);
						num2 = 6;
						continue;
					case 5:
					{
						text2 = DateTime.Now.ToShortDateString().Replace(PdfNamedAction.b("剾", num), "").Replace(PdfNamedAction.b("偾", num), "")
							.Replace(PdfNamedAction.b("兾", num), "");
						string directoryName = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
						text = directoryName + PdfNamedAction.b("⍾", num) + text2 + PdfNamedAction.b("⍾", num);
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					case 6:
						goto IL_0059;
					}
					if (A_0 != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_01E3;
					IL_0059:
					string text3 = DateTime.Now.ToLongTimeString().Replace(PdfNamedAction.b("䕾", num), "");
					FileStream fileStream = new FileStream(string.Concat(new string[]
					{
						text,
						PdfNamedAction.b("⭾\uf480펂\uec84\ue686\ue788풊", num),
						text2,
						text3,
						PdfNamedAction.b("兾\uf180\ued82\ue284", num)
					}), FileMode.Create);
					A_0.Save(fileStream, ImageFormat.Bmp);
					fileStream.Close();
					num2 = 2;
					continue;
					IL_01E3:
					num2 = 1;
					continue;
					IL_00EA:
					goto IL_01E3;
				}
				IL_01EF:
				break;
			}
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06002309 RID: 8969 RVA: 0x001B1280 File Offset: 0x001B0280
	public static void ᜀ(Stream A_0)
	{
		int num = 2;
		try
		{
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					string text;
					byte[] array;
					switch (num2)
					{
					case 0:
						goto IL_0059;
					case 1:
						if (Directory.Exists(text))
						{
							goto IL_0059;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CC;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 3:
						Directory.CreateDirectory(text);
						num2 = 0;
						continue;
					case 4:
						goto IL_01E6;
					case 5:
						goto IL_00CC;
					case 6:
					{
						array = new byte[A_0.Length];
						A_0.Read(array, 0, (int)A_0.Length);
						string text2 = DateTime.Now.ToShortDateString().Replace(PdfNamedAction.b("굿", num), "").Replace(PdfNamedAction.b("꽿", num), "")
							.Replace(PdfNamedAction.b("깿", num), "");
						string directoryName = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
						text = directoryName + PdfNamedAction.b("\udc7f", num) + text2 + PdfNamedAction.b("\udc7f", num);
						num2 = 1;
						continue;
					}
					}
					if (A_0 != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_01DA;
					IL_0059:
					string text3 = DateTime.Now.ToLongTimeString().Replace(PdfNamedAction.b("멿", num), "");
					FileStream fileStream = new FileStream(text + PdfNamedAction.b("퍿\uf681\uf683\ue385\ue987\ue789쪋\ue78dﲏ\uf791쮓", num) + text3 + PdfNamedAction.b("깿\ue081\ued83\ue885", num), FileMode.Create);
					fileStream.Write(array, 0, array.Length);
					fileStream.Close();
					num2 = 5;
					continue;
					IL_01DA:
					num2 = 4;
					continue;
					IL_00CC:
					goto IL_01DA;
				}
				IL_01E6:
				break;
			}
			}
		}
		catch (Exception)
		{
		}
		if (true)
		{
		}
	}

	// Token: 0x0600230A RID: 8970 RVA: 0x001B14A8 File Offset: 0x001B04A8
	internal static MemoryStream ᜀ(Stream A_0, CompressionMode A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			MemoryStream memoryStream;
			for (;;)
			{
				DeflateStream deflateStream = new DeflateStream(A_0, A_1, true);
				byte[] array = new byte[4096];
				memoryStream = new MemoryStream();
				int num = 5;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_00F6;
					case 1:
						if (num2 > 0)
						{
							num = 3;
							continue;
						}
						deflateStream.Close();
						memoryStream.Flush();
						num = 4;
						continue;
					case 2:
						return memoryStream;
					case 3:
						memoryStream.Write(array, 0, num2);
						num = 6;
						continue;
					case 4:
						if (memoryStream.Length > 0L)
						{
							num = 0;
							continue;
						}
						return memoryStream;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F6;
						default:
							if (false)
							{
							}
							goto IL_00C0;
						}
						break;
					case 6:
						goto IL_00C0;
					}
					break;
					IL_00C0:
					num2 = deflateStream.Read(array, 0, 4096);
					num = 1;
					continue;
					IL_00F6:
					memoryStream.Capacity = (int)memoryStream.Length;
					num = 2;
				}
			}
			return memoryStream;
		}
		}
	}

	// Token: 0x0600230B RID: 8971 RVA: 0x001B15C8 File Offset: 0x001B05C8
	internal static MemoryStream ᜁ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream2;
			for (;;)
			{
				MemoryStream memoryStream = new MemoryStream(A_0);
				memoryStream2 = new MemoryStream();
				DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Decompress, true);
				byte[] array = new byte[32768];
				int num = 2;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (memoryStream2.Length >= 0L)
						{
							num = 7;
							continue;
						}
						goto IL_0136;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0109;
						default:
							if (false)
							{
							}
							goto IL_009E;
						}
						break;
					case 2:
						goto IL_00BC;
					case 3:
						if (num2 > 0)
						{
							num = 5;
							continue;
						}
						goto IL_009E;
					case 4:
						if (num2 <= 0)
						{
							num = 6;
							continue;
						}
						goto IL_00BC;
					case 5:
						if (true)
						{
						}
						memoryStream2.Write(array, 0, num2);
						goto IL_0109;
					case 6:
						deflateStream.Close();
						memoryStream2.Flush();
						num = 0;
						continue;
					case 7:
						goto IL_009C;
					}
					break;
					IL_009E:
					num = 4;
					continue;
					IL_00BC:
					num2 = deflateStream.Read(array, 0, array.Length);
					num = 3;
					continue;
					IL_0109:
					num = 1;
				}
			}
			IL_009C:
			memoryStream2.Capacity = (int)memoryStream2.Length;
			return memoryStream2;
			IL_0136:
			return null;
		}
		}
	}

	// Token: 0x0600230C RID: 8972 RVA: 0x001B170C File Offset: 0x001B070C
	internal static spr\u23E2 ᜁ(spr\u23E2 A_0, string A_1)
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
				IL_00AA:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				goto IL_006F;
			}
			spr\u1C3E spr_u1C3E;
			spr\u1C3E spr_u1C3E2;
			spr\u2077 spr_u2;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					if (spr_u1C3E != null)
					{
						num = 4;
						continue;
					}
					goto IL_01CD;
				case 1:
					goto IL_011D;
				case 2:
				{
					spr\u1736 spr_u = A_0 as spr\u1736;
					num = 10;
					continue;
				}
				case 3:
				{
					spr\u1736 spr_u;
					spr_u1C3E2 = spr_u.ᜅ() as spr\u1C3E;
					num = 7;
					continue;
				}
				case 4:
					num = 8;
					continue;
				case 5:
					goto IL_01A3;
				case 6:
					if (spr_u1C3E2 != null)
					{
						num = 11;
						continue;
					}
					goto IL_0149;
				case 7:
					goto IL_01A8;
				case 8:
					if (spr_u1C3E.\u1714().ContainsKey(new spr\u2017(A_1)))
					{
						num = 1;
						continue;
					}
					goto IL_01CD;
				case 9:
					if (spr_u2 != null)
					{
						num = 14;
						continue;
					}
					goto IL_01CD;
				case 10:
				{
					spr\u1736 spr_u;
					if (spr\u1736.ᜀ(spr_u, null))
					{
						num = 3;
						continue;
					}
					goto IL_01A8;
				}
				case 11:
					if (true)
					{
					}
					num = 13;
					continue;
				case 12:
					if (spr_u1C3E2 == null)
					{
						num = 2;
						continue;
					}
					goto IL_01A8;
				case 13:
					if (spr_u1C3E2.ᜆ(A_1))
					{
						num = 5;
						continue;
					}
					goto IL_0149;
				case 14:
					goto IL_016B;
				}
				goto IL_006F;
				IL_0149:
				spr_u2 = A_0 as spr\u2077;
				num = 9;
				continue;
				IL_01A8:
				num = 6;
			}
			IL_011D:
			return spr_u1C3E.\u1714()[new spr\u2017(A_1)];
			IL_016B:
			spr_u1C3E = spr_u2.ᜂ(0) as spr\u1C3E;
			goto IL_00AA;
			IL_01A3:
			return spr_u1C3E2.ᜈ(A_1);
			IL_01CD:
			return null;
			IL_006F:
			spr_u1C3E2 = A_0 as spr\u1C3E;
			num = 12;
			goto IL_002C;
		}
		}
	}

	// Token: 0x0600230D RID: 8973 RVA: 0x001B18E8 File Offset: 0x001B08E8
	internal static string ᜀ(spr\u23E2 A_0, string A_1)
	{
		spr\u23E2 spr_u23E;
		for (;;)
		{
			spr\u1C3E spr_u1C3E = A_0 as spr\u1C3E;
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (spr_u23E is spr\u2017)
					{
						num = 6;
						continue;
					}
					num = 5;
					continue;
				case 1:
					spr_u1C3E = (A_0 as spr\u1736).ᜅ() as spr\u1C3E;
					num = 4;
					continue;
				case 2:
					if (spr_u1C3E.ᜆ(A_1))
					{
						num = 3;
						continue;
					}
					goto IL_00EB;
				case 3:
					goto IL_0065;
				case 4:
					goto IL_00B4;
				case 5:
					if (spr_u23E is sprᡧ)
					{
						num = 7;
						continue;
					}
					goto IL_00EB;
				case 6:
					goto IL_0088;
				case 7:
					goto IL_0063;
				case 8:
					if (spr_u1C3E == null)
					{
						num = 1;
						continue;
					}
					goto IL_00B4;
				}
				break;
				IL_0065:
				spr_u23E = spr_u1C3E.ᜈ(A_1);
				num = 0;
				continue;
				IL_00EB:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0065;
				default:
					goto IL_0109;
				}
				IL_00B4:
				num = 2;
			}
		}
		IL_0063:
		return (spr_u23E as sprᡧ).ᜋ();
		IL_0088:
		return (spr_u23E as spr\u2017).ᜅ();
		IL_0109:
		if (false)
		{
		}
		return null;
	}

	// Token: 0x0600230E RID: 8974 RVA: 0x001B1A08 File Offset: 0x001B0A08
	public static bool ᜂ(int A_0)
	{
		for (;;)
		{
			for (;;)
			{
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						switch (A_0)
						{
						case 60:
						case 62:
							return true;
						case 61:
							goto IL_0169;
						default:
							num = 0;
							continue;
						}
						break;
					case 2:
						switch (A_0)
						{
						case 91:
						case 93:
							return true;
						case 92:
							goto IL_0169;
						default:
							num = 6;
							continue;
						}
						break;
					case 3:
						num = 11;
						continue;
					case 4:
						goto IL_0167;
					case 5:
						num = 4;
						continue;
					case 6:
						num = 12;
						continue;
					case 7:
						num = 8;
						continue;
					case 8:
						switch (A_0)
						{
						case 37:
						case 40:
						case 41:
							return true;
						case 38:
						case 39:
							goto IL_0169;
						default:
							num = 13;
							continue;
						}
						break;
					case 9:
						if (A_0 <= 47)
						{
							num = 7;
							continue;
						}
						num = 1;
						continue;
					case 10:
						if (A_0 != 47)
						{
							num = 5;
							continue;
						}
						return true;
					case 11:
						goto IL_012A;
					case 12:
						switch (A_0)
						{
						case 123:
						case 125:
							return true;
						case 124:
							goto IL_0169;
						default:
							if (true)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 13:
						num = 10;
						continue;
					}
					break;
				}
			}
			IL_0169:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_017F;
			}
			IL_012A:
			IL_0167:
			goto IL_0169;
		}
		return true;
		IL_017F:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x0600230F RID: 8975 RVA: 0x001B1B9C File Offset: 0x001B0B9C
	public static bool ᜁ(int A_0)
	{
		if (!spr\u1AFE.ᜀ(A_0))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002A;
				}
			}
			IL_002A:
			if (false)
			{
			}
			if (true)
			{
			}
			return !spr\u1AFE.ᜂ(A_0);
		}
		return false;
	}

	// Token: 0x06002310 RID: 8976 RVA: 0x001B1BEC File Offset: 0x001B0BEC
	public static bool ᜀ(int A_0)
	{
		for (;;)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					goto IL_0059;
				case 2:
					switch (A_0)
					{
					case 9:
					case 10:
					case 12:
					case 13:
						return true;
					case 11:
						return false;
					default:
						num = 3;
						continue;
					}
					break;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 4:
					if (A_0 == 32)
					{
						num = 1;
						continue;
					}
					return false;
				case 5:
					if (A_0 != 0)
					{
						num = 0;
						continue;
					}
					return true;
				}
				break;
			}
		}
		return true;
		IL_0059:
		return true;
	}

	// Token: 0x06002311 RID: 8977 RVA: 0x001B1CA8 File Offset: 0x001B0CA8
	internal static byte[] ᜀ(byte[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				for (;;)
				{
					int num = A_0.Length;
					int num2 = 0;
					int num3 = 0;
					int num4 = 7;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (true)
							{
							}
							goto IL_01E6;
						case 1:
							goto IL_017D;
						case 2:
						{
							if (num3 >= num)
							{
								num4 = 14;
								continue;
							}
							byte b = A_0[num3];
							num4 = 11;
							continue;
						}
						case 3:
						{
							byte b;
							if (b == 32)
							{
								num4 = 13;
								continue;
							}
							goto IL_019E;
						}
						case 4:
						{
							int num5;
							if (num5 >= num2)
							{
								num4 = 16;
								continue;
							}
							byte[] array;
							A_0[num5] = array[num5];
							num5++;
							num4 = 0;
							continue;
						}
						case 5:
							if (num3 != num2)
							{
								num4 = 19;
								continue;
							}
							goto IL_00AE;
						case 6:
							num4 = 3;
							continue;
						case 7:
							goto IL_017D;
						case 8:
							goto IL_00AE;
						case 9:
							if (num2 < num)
							{
								num4 = 18;
								continue;
							}
							goto IL_00F5;
						case 10:
						{
							byte b;
							switch (b)
							{
							case 9:
							case 10:
							case 12:
							case 13:
								goto IL_0222;
							case 11:
								goto IL_019E;
							default:
								num4 = 6;
								continue;
							}
							break;
						}
						case 11:
						{
							byte b;
							if (b != 0)
							{
								num4 = 15;
								continue;
							}
							goto IL_0222;
						}
						case 12:
							goto IL_00AE;
						case 13:
							goto IL_0222;
						case 14:
							return A_0;
						case 15:
							num4 = 10;
							continue;
						case 16:
							goto IL_00F5;
						case 17:
							goto IL_01E6;
						case 18:
						{
							byte[] array = A_0;
							A_0 = new byte[num2];
							int num5 = 0;
							num4 = 17;
							continue;
						}
						case 19:
							A_0[num2] = A_0[num3];
							num4 = 8;
							continue;
						}
						break;
						IL_00AE:
						num4 = 9;
						continue;
						IL_00F5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
							if (false)
							{
							}
							num3++;
							num2++;
							num4 = 1;
							continue;
						}
						IL_017D:
						num4 = 2;
						continue;
						IL_019E:
						num4 = 5;
						continue;
						IL_01E6:
						num4 = 4;
						continue;
						IL_0222:
						num2--;
						num4 = 12;
					}
				}
			}
			return A_0;
		}
	}

	// Token: 0x06002312 RID: 8978 RVA: 0x001B1EF0 File Offset: 0x001B0EF0
	public static void ᜀ(ref int A_0)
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
		A_0 = 0;
	}

	// Token: 0x06002313 RID: 8979 RVA: 0x001B1F30 File Offset: 0x001B0F30
	public static byte ᜀ(byte[] A_0, ref int A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0070;
			case 1:
				if (A_1 != A_0.Length)
				{
					goto IL_0072;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return byte.MaxValue;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 2:
				num = 1;
				continue;
			}
			if (A_0.Length == 0)
			{
				break;
			}
			num = 2;
		}
		return byte.MaxValue;
		IL_0070:
		return byte.MaxValue;
		IL_0072:
		return A_0[A_1++];
	}

	// Token: 0x06002314 RID: 8980 RVA: 0x001B1FC4 File Offset: 0x001B0FC4
	public static bool ᜀ(byte[] A_0, int A_1)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006B;
			case 2:
				if (A_1 != A_0.Length)
				{
					return true;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 3:
				num = 2;
				continue;
			}
			if (true)
			{
			}
			if (A_0.Length == 0)
			{
				break;
			}
			num = 3;
		}
		return false;
		IL_006B:
		return false;
	}

	// Token: 0x06002315 RID: 8981 RVA: 0x001B204C File Offset: 0x001B104C
	internal static void ᜀ(double A_0, double A_1, double A_2, double A_3, out double A_4, out double A_5, out double A_6)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					num = 2;
					continue;
				case 1:
					if (A_1 != 0.0)
					{
						goto IL_0111;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0072;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					if (A_2 == 0.0)
					{
						num = 7;
						continue;
					}
					goto IL_0111;
				case 3:
					if (A_3 == 1.0)
					{
						goto IL_0072;
					}
					goto IL_0111;
				case 4:
					num = 1;
					continue;
				case 5:
					goto IL_0085;
				case 7:
					num = 3;
					continue;
				}
				if (A_0 == 0.0)
				{
					num = 4;
					continue;
				}
				goto IL_0111;
				IL_0072:
				num = 5;
			}
			IL_0085:
			A_4 = (A_5 = (A_6 = 0.0));
			return;
			IL_0111:
			double num2 = 1.0 - A_0;
			double num3 = 1.0 - A_1;
			double num4 = 1.0 - A_2;
			double num5 = 1.0 - A_3;
			double num6 = num2 * num3 * num4 * num5;
			A_4 = (A_5 = (A_6 = num6));
			num6 = num2 * num3 * num4 * A_3;
			A_4 += 0.1373 * num6;
			A_5 += 0.1216 * num6;
			A_6 += 0.1255 * num6;
			num6 = num2 * num3 * A_2 * num5;
			A_4 += num6;
			A_5 += 0.949 * num6;
			num6 = num2 * num3 * A_2 * A_3;
			A_4 += 0.1098 * num6;
			A_5 += 0.102 * num6;
			num6 = num2 * A_1 * num4 * num5;
			A_4 += 0.9255 * num6;
			A_6 += 0.549 * num6;
			num6 = num2 * A_1 * num4 * A_3;
			A_4 += 0.1412 * num6;
			num6 = num2 * A_1 * A_2 * num5;
			A_4 += 0.9294 * num6;
			A_5 += 0.1098 * num6;
			A_6 += 0.1412 * num6;
			num6 = num2 * A_1 * A_2 * A_3;
			A_4 += 0.1333 * num6;
			num6 = A_0 * num3 * num4 * num5;
			A_5 += 0.6784 * num6;
			A_6 += 0.9373 * num6;
			num6 = A_0 * num3 * num4 * A_3;
			A_5 += 0.0588 * num6;
			A_6 += 0.1412 * num6;
			num6 = A_0 * num3 * A_2 * num5;
			A_5 += 0.651 * num6;
			A_6 += 0.3137 * num6;
			num6 = A_0 * num3 * A_2 * A_3;
			A_5 += 0.0745 * num6;
			num6 = A_0 * A_1 * num4 * num5;
			A_4 += 0.1804 * num6;
			A_5 += 0.1922 * num6;
			A_6 += 0.5725 * num6;
			num6 = A_0 * A_1 * num4 * A_3;
			A_6 += 0.0078 * num6;
			num6 = A_0 * A_1 * A_2 * num5;
			A_4 += 0.2118 * num6;
			A_5 += 0.2119 * num6;
			A_6 += 0.2235 * num6;
			return;
		}
		}
	}

	// Token: 0x04001DA5 RID: 7589
	public const int ᜀ = 0;

	// Token: 0x04001DA6 RID: 7590
	public const int ᜁ = 12;

	// Token: 0x04001DA7 RID: 7591
	public const int ᜂ = 4;

	// Token: 0x04001DA8 RID: 7592
	public const int ᜃ = 4;

	// Token: 0x04001DA9 RID: 7593
	public const int ᜄ = 2;
}
