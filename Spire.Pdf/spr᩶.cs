using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Token: 0x02000892 RID: 2194
internal class spr\u1A76
{
	// Token: 0x060043AB RID: 17323 RVA: 0x00363E90 File Offset: 0x00362E90
	public byte[] ᜁ(Bitmap A_0)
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
		spr\u2196 spr_u = spr\u1A76.ᜀ(A_0);
		int num = spr_u.ᜂ() / 8 + ((spr_u.ᜂ() % 8 > 0) ? 1 : 0);
		return this.ᜀ(spr_u, num);
	}

	// Token: 0x060043AC RID: 17324 RVA: 0x00363EF8 File Offset: 0x00362EF8
	public Bitmap ᜂ(Bitmap A_0)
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
		this.ᜁ = true;
		spr\u2196 spr_u = spr\u1A76.ᜀ(A_0);
		Bitmap bitmap = new Bitmap(A_0.Width, A_0.Height, PixelFormat.Format1bppIndexed);
		bitmap.SetResolution(A_0.HorizontalResolution, A_0.VerticalResolution);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.WriteOnly, PixelFormat.Format1bppIndexed);
		byte[] array = this.ᜀ(spr_u, bitmapData.Stride);
		Marshal.Copy(array, 0, bitmapData.Scan0, array.Length);
		bitmap.UnlockBits(bitmapData);
		return bitmap;
	}

	// Token: 0x060043AD RID: 17325 RVA: 0x00363FB0 File Offset: 0x00362FB0
	private byte[] ᜀ(spr\u2196 A_0, int A_1)
	{
		int num;
		int num2;
		spr\u1D37 spr_u1D;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0070:
			if (num >= A_0.ᜀ())
			{
				num2 = 1;
			}
			else
			{
				if (true)
				{
				}
				int num3 = num * A_0.ᜁ();
				spr_u1D.ᜀ(num * A_1);
				this.ᜀ(A_0, spr_u1D, num3);
				num++;
				num2 = 2;
			}
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0043;
			}
			break;
		}
		for (;;)
		{
			IL_002C:
			switch (num2)
			{
			case 0:
				goto IL_0070;
			case 1:
				goto IL_0082;
			case 2:
				goto IL_0067;
			case 3:
				goto IL_0067;
			}
			goto IL_0043;
			IL_0067:
			num2 = 0;
		}
		IL_0082:
		spr_u1D.ᜄ();
		byte[] array;
		return array;
		IL_0043:
		int num4 = A_1 * A_0.ᜀ();
		array = new byte[num4];
		spr_u1D = new spr\u1D37(array);
		num = 0;
		num2 = 3;
		goto IL_002C;
	}

	// Token: 0x060043AE RID: 17326 RVA: 0x0036408C File Offset: 0x0036308C
	private void ᜀ(spr\u2196 A_0, spr\u1D37 A_1, int A_2)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 9;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
				{
					int num3;
					flag = num3 < 500;
					goto IL_011F;
				}
				case 1:
					num2 = 0;
					continue;
				case 2:
				{
					int num3;
					flag = num3 > 500;
					goto IL_011F;
				}
				case 3:
					A_1.ᜃ();
					num2 = 6;
					continue;
				case 4:
					goto IL_0065;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						if (false)
						{
						}
						if (num >= A_0.ᜂ())
						{
							num2 = 8;
							continue;
						}
						int num3 = (int)(A_0.ᜃ()[A_2] + A_0.ᜃ()[A_2 + 1] + A_0.ᜃ()[A_2 + 2]);
						num2 = 10;
						continue;
					}
					}
					break;
				case 6:
					goto IL_00AC;
				case 7:
					if (flag2)
					{
						num2 = 3;
						continue;
					}
					goto IL_00AC;
				case 8:
					return;
				case 9:
					goto IL_0065;
				case 10:
					if (!this.ᜁ)
					{
						num2 = 1;
						continue;
					}
					num2 = 2;
					continue;
				}
				break;
				IL_0065:
				num2 = 5;
				continue;
				IL_00AC:
				A_1.ᜆ();
				A_2 += 4;
				num++;
				num2 = 4;
				continue;
				IL_011F:
				flag2 = flag;
				if (true)
				{
				}
				num2 = 7;
			}
		}
	}

	// Token: 0x060043AF RID: 17327 RVA: 0x003641E4 File Offset: 0x003631E4
	private static spr\u2196 ᜀ(Bitmap A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0034;
		}
		if (false)
		{
		}
		switch (0)
		{
		default:
		{
			IL_0034:
			Bitmap bitmap = null;
			spr\u2196 spr_u2;
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						bitmap = new Bitmap(A_0.Width, A_0.Height, PixelFormat.Format32bppArgb);
						bitmap.SetResolution(A_0.HorizontalResolution, A_0.VerticalResolution);
						Graphics graphics = spr\u205F.ᜀ(bitmap);
						num = 2;
						continue;
					}
					case 1:
						goto IL_0112;
					case 2:
						try
						{
							Graphics graphics;
							graphics.DrawImageUnscaled(A_0, 0, 0);
						}
						finally
						{
							num = 0;
							for (;;)
							{
								Graphics graphics;
								switch (num)
								{
								case 1:
									goto IL_010F;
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
							IL_010F:;
						}
						goto IL_0112;
					case 3:
						goto IL_014F;
					}
					if (A_0.PixelFormat != PixelFormat.Format32bppArgb)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					bitmap = A_0;
					num = 1;
					continue;
					IL_0112:
					BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
					spr\u2196 spr_u = new spr\u2196(bitmapData);
					bitmap.UnlockBits(bitmapData);
					spr_u2 = spr_u;
					num = 3;
				}
				IL_014F:;
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						num = 3;
						continue;
					case 2:
						goto IL_0195;
					case 3:
						if (bitmap != null)
						{
							num = 4;
							continue;
						}
						goto IL_01AE;
					case 4:
						bitmap.Dispose();
						num = 2;
						continue;
					}
					if (bitmap == A_0)
					{
						break;
					}
					num = 1;
				}
				IL_0195:
				IL_01AE:;
			}
			return spr_u2;
		}
		}
	}

	// Token: 0x040030CF RID: 12495
	private const int ᜀ = 500;

	// Token: 0x040030D0 RID: 12496
	private bool ᜁ;
}
