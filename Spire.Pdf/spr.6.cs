using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// Token: 0x02000AE8 RID: 2792
internal class spr\u205F
{
	// Token: 0x06005772 RID: 22386 RVA: 0x0045E638 File Offset: 0x0045D638
	private spr\u205F()
	{
	}

	// Token: 0x06005773 RID: 22387 RVA: 0x0045E64C File Offset: 0x0045D64C
	public static byte[] ᜀ(byte[] A_0, SizeF A_1)
	{
		byte[] array;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				array = spr\u205F.ᜀ(memoryStream, A_1);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						((IDisposable)memoryStream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_006E;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 1;
				}
				IL_006E:;
			}
			break;
		}
		}
		return array;
	}

	// Token: 0x06005774 RID: 22388 RVA: 0x0045E6E8 File Offset: 0x0045D6E8
	public static byte[] ᜀ(Stream A_0, SizeF A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			Image image = Image.FromStream(A_0);
			try
			{
				for (;;)
				{
					int num = 300;
					int num2 = 0;
					for (;;)
					{
						int num3;
						int num4;
						switch (num2)
						{
						case 0:
							goto IL_0057;
						case 1:
							goto IL_01D1;
						case 2:
							try
							{
								Bitmap bitmap;
								bitmap.SetResolution((float)num, (float)num);
								Graphics graphics = spr\u205F.ᜀ(bitmap);
								for (;;)
								{
									try
									{
										graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
										graphics.DrawImage(image, 0, 0);
									}
									finally
									{
										num2 = 1;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												goto IL_0182;
											case 2:
												((IDisposable)graphics).Dispose();
												num2 = 0;
												continue;
											}
											if (graphics == null)
											{
												break;
											}
											num2 = 2;
										}
										IL_0182:;
									}
									MemoryStream memoryStream = new MemoryStream();
									try
									{
										bitmap.Save(memoryStream, ImageFormat.Png);
										return spr\u1CC6.ᜀ(memoryStream);
									}
									finally
									{
										num2 = 1;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												((IDisposable)memoryStream).Dispose();
												num2 = 2;
												continue;
											case 2:
												goto IL_012E;
											}
											if (memoryStream == null)
											{
												break;
											}
											num2 = 0;
										}
										IL_012E:;
									}
								}
							}
							finally
							{
								num2 = 1;
								for (;;)
								{
									Bitmap bitmap;
									switch (num2)
									{
									case 0:
										((IDisposable)bitmap).Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_01CE;
									}
									if (bitmap == null)
									{
										break;
									}
									num2 = 0;
								}
								IL_01CE:;
							}
							goto IL_01D1;
						case 3:
						{
							IL_00A2:
							if (spr\u2075.ᜀ(num3, num4))
							{
								num2 = 1;
								continue;
							}
							Bitmap bitmap = new Bitmap(num3, num4);
							num2 = 2;
							continue;
						}
						case 4:
							goto IL_0057;
						}
						break;
						IL_0057:
						float num5 = (float)num / A_1.Height;
						float num6 = (float)num / A_1.Width;
						num3 = (int)((float)image.Size.Width * num6);
						num4 = (int)((float)image.Size.Height * num5);
						num2 = 3;
						continue;
						IL_01D1:
						num /= 2;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A2;
						default:
							if (false)
							{
							}
							num2 = 4;
							break;
						}
					}
				}
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)image).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_0257;
					}
					if (image == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_0257:;
			}
			byte[] array;
			return array;
		}
		}
	}

	// Token: 0x06005775 RID: 22389 RVA: 0x0045E9B8 File Offset: 0x0045D9B8
	public static Graphics ᜀ(Image A_0)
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
		return Graphics.FromImage(A_0);
	}
}
