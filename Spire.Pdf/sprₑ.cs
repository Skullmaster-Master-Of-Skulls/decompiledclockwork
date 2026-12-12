using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;
using Spire.Pdf.General.Paper.Drawing;
using Spire.Pdf.General.Paper.Drawing.Images;

// Token: 0x02000A61 RID: 2657
[SecuritySafeCritical]
internal class spr\u2091 : IDisposable
{
	// Token: 0x06005271 RID: 21105 RVA: 0x00420D78 File Offset: 0x0041FD78
	public spr\u2091(int A_0, int A_1)
		: this(A_0, A_1, 96f, 96f)
	{
	}

	// Token: 0x06005272 RID: 21106 RVA: 0x00420D98 File Offset: 0x0041FD98
	public spr\u2091(int A_0, int A_1, float A_2, float A_3)
		: this(A_0, A_1, A_2, A_3, PixelFormat.Format32bppArgb)
	{
	}

	// Token: 0x06005273 RID: 21107 RVA: 0x00420DB8 File Offset: 0x0041FDB8
	public spr\u2091(int A_0, int A_1, float A_2, float A_3, PixelFormat A_4)
	{
		if (spr\u2091.ᜀ(A_4) == ColorModel.Indexed)
		{
			A_4 = PixelFormat.Format32bppArgb;
		}
		Bitmap bitmap = new Bitmap(A_0, A_1, A_4);
		bitmap.SetResolution(A_2, A_3);
		this.ᜀ(bitmap);
	}

	// Token: 0x06005274 RID: 21108 RVA: 0x00420DFC File Offset: 0x0041FDFC
	public spr\u2091(int A_0, int A_1, int A_2, PixelFormat A_3, byte[] A_4, spr\u2262[] A_5)
	{
		Bitmap bitmap = new Bitmap(A_0, A_1, A_3);
		try
		{
			if (A_5 == null)
			{
				goto IL_005D;
			}
			IL_0059:
			for (int i = 0; i < bitmap.Palette.Entries.Length; i++)
			{
				if (i >= A_5.Length)
				{
					break;
				}
				bitmap.Palette.Entries[i] = A_5[i].ᜈ();
			}
			IL_005D:
			Rectangle rectangle = new Rectangle(0, 0, A_0, A_1);
			BitmapData bitmapData = bitmap.LockBits(rectangle, ImageLockMode.WriteOnly, A_3);
			try
			{
				Marshal.Copy(A_4, 0, bitmapData.Scan0, A_4.Length);
				goto IL_0090;
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
			goto IL_0059;
			IL_0090:
			this.ᜀ(bitmap);
		}
		catch
		{
			bitmap.Dispose();
			throw;
		}
	}

	// Token: 0x06005275 RID: 21109 RVA: 0x00420EC8 File Offset: 0x0041FEC8
	public spr\u2091(byte[] A_0)
	{
		try
		{
			this.ᜀ(new Bitmap(new MemoryStream(A_0)));
		}
		catch (ArgumentException)
		{
			if (!spr\u2075.ᜇ(A_0))
			{
				throw;
			}
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(A_0));
			A_0 = spr\u2075.ᜀ(binaryReader, A_0.Length);
			this.ᜀ(new Bitmap(new MemoryStream(A_0)));
		}
		this.ᜇ = spr\u2075.\u171A(A_0).ᜈ();
	}

	// Token: 0x06005276 RID: 21110 RVA: 0x00420F4C File Offset: 0x0041FF4C
	public spr\u2091(spr\u1BE7 A_0)
	{
		int num = 7;
		base..ctor();
		if (A_0.ᜋ() != PsBrushType.Texture)
		{
			throw new ArgumentException(PdfNamedAction.b("톄\ue286\uf188ﾊ\uf88cﶎ\uf490뎒\uf794\ue596\uec98\ue89a\uf59c뾞좠킢薤슦톨\udbaa좬첮얰횲톴馶", num));
		}
		for (;;)
		{
			using (TextureBrush textureBrush = (TextureBrush)spr\u23C3.ᜀ(A_0))
			{
				this.ᜀ((Bitmap)textureBrush.Image);
				this.ᜇ = spr\u2075.\u171A(A_0.ᜁ()).ᜈ() || spr\u2075.ᜂ(A_0.ᜁ());
				break;
			}
		}
	}

	// Token: 0x06005277 RID: 21111 RVA: 0x00420FF0 File Offset: 0x0041FFF0
	private spr\u2091(Bitmap A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x06005278 RID: 21112 RVA: 0x0042100C File Offset: 0x0042000C
	private void ᜀ(Bitmap A_0)
	{
		for (;;)
		{
			IL_0014:
			this.ᜅ = A_0;
			for (;;)
			{
				IL_001B:
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ();
						num = 1;
						continue;
					case 1:
						goto IL_0071;
					case 2:
						if (!this.ᜋ())
						{
							goto IL_0073;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001B;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					goto IL_0014;
				}
			}
		}
		IL_0071:
		IL_0073:
		this.ᜆ = spr\u2091.ᜀ(this.ᜅ.RawFormat);
	}

	// Token: 0x06005279 RID: 21113 RVA: 0x004210A4 File Offset: 0x004200A4
	public void ᜇ()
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
		this.ᜆ();
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600527A RID: 21114 RVA: 0x004210EC File Offset: 0x004200EC
	public void ᜆ()
	{
		int num = 0;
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
				case 1:
					return;
				case 2:
					this.ᜅ.Dispose();
					this.ᜅ = null;
					if (true)
					{
					}
					num = 1;
					continue;
				}
				if (this.ᜅ == null)
				{
					return;
				}
				break;
			}
			num = 2;
		}
	}

	// Token: 0x0600527B RID: 21115 RVA: 0x00421174 File Offset: 0x00420174
	public int ᜃ()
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
		return this.ᜅ.Width;
	}

	// Token: 0x0600527C RID: 21116 RVA: 0x004211BC File Offset: 0x004201BC
	public int ᜍ()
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
		return this.ᜅ.Height;
	}

	// Token: 0x0600527D RID: 21117 RVA: 0x00421204 File Offset: 0x00420204
	public float ᜅ()
	{
		while (!this.ᜇ)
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
				return this.ᜅ.HorizontalResolution;
			}
		}
		return 96f;
	}

	// Token: 0x0600527E RID: 21118 RVA: 0x0042125C File Offset: 0x0042025C
	public float ᜈ()
	{
		while (!this.ᜇ)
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
				return this.ᜅ.VerticalResolution;
			}
		}
		return 96f;
	}

	// Token: 0x0600527F RID: 21119 RVA: 0x004212B4 File Offset: 0x004202B4
	public FileFormat ᜎ()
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

	// Token: 0x06005280 RID: 21120 RVA: 0x004212F8 File Offset: 0x004202F8
	public ColorModel ᜄ()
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
		return spr\u2091.ᜀ(spr\u2091.ᜁ(this.ᜅ.PixelFormat));
	}

	// Token: 0x06005281 RID: 21121 RVA: 0x00421348 File Offset: 0x00420348
	public Bitmap ᜊ()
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
		return this.ᜅ;
	}

	// Token: 0x06005282 RID: 21122 RVA: 0x0042138C File Offset: 0x0042038C
	public void ᜀ(int A_0, int A_1, spr\u2262 A_2)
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
		this.ᜅ.SetPixel(A_0, A_1, A_2.ᜈ());
	}

	// Token: 0x06005283 RID: 21123 RVA: 0x004213DC File Offset: 0x004203DC
	public int ᜀ(int A_0, int A_1)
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
		return this.ᜅ.GetPixel(A_0, A_1).ToArgb();
	}

	// Token: 0x06005284 RID: 21124 RVA: 0x0042142C File Offset: 0x0042042C
	public void ᜀ(Rectangle A_0, spr\u2091 A_1, Rectangle A_2)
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
			Graphics graphics = Graphics.FromImage(A_1.ᜅ);
			try
			{
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.DrawImage(this.ᜅ, A_2, A_0, GraphicsUnit.Pixel);
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)graphics).Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_008B;
					}
					if (graphics == null)
					{
						break;
					}
					num = 0;
				}
				IL_008B:;
			}
			break;
		}
		}
	}

	// Token: 0x06005285 RID: 21125 RVA: 0x004214D8 File Offset: 0x004204D8
	public spr\u2091 ᜀ(Rectangle A_0)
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
		spr\u2091 spr_u = new spr\u2091(A_0.Width, A_0.Height, this.ᜅ(), this.ᜈ(), this.ᜅ.PixelFormat);
		this.ᜀ(A_0, spr_u, spr_u.ᜌ());
		return spr_u;
	}

	// Token: 0x06005286 RID: 21126 RVA: 0x00421550 File Offset: 0x00420550
	public spr\u2091 ᜀ(int A_0, int A_1, float A_2, float A_3)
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
		spr\u2091 spr_u = new spr\u2091(A_0, A_1, A_2, A_3, this.ᜅ.PixelFormat);
		this.ᜀ(this.ᜌ(), spr_u, spr_u.ᜌ());
		return spr_u;
	}

	// Token: 0x06005287 RID: 21127 RVA: 0x004215B8 File Offset: 0x004205B8
	public Rectangle ᜌ()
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
		return new Rectangle(0, 0, this.ᜅ.Width, this.ᜅ.Height);
	}

	// Token: 0x06005288 RID: 21128 RVA: 0x00421610 File Offset: 0x00420610
	public void ᜀ(string A_0, FileFormat A_1)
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
			Stream stream = File.Create(A_0);
			try
			{
				this.ᜀ(stream, A_1);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						((IDisposable)stream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0078;
					}
					if (true)
					{
					}
					if (stream == null)
					{
						break;
					}
					num = 1;
				}
				IL_0078:;
			}
			break;
		}
		}
	}

	// Token: 0x06005289 RID: 21129 RVA: 0x004216A8 File Offset: 0x004206A8
	public void ᜀ(Stream A_0, FileFormat A_1)
	{
		int num = 19;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0063;
				case 1:
					switch (A_1)
					{
					case FileFormat.Jpeg:
						goto IL_0049;
					case FileFormat.Png:
						goto IL_0053;
					case FileFormat.Bmp:
						goto IL_0065;
					case FileFormat.Tiff:
						goto IL_006D;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 2:
					num2 = 0;
					continue;
				}
				break;
			}
		}
		for (;;)
		{
			IL_0063:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0096;
			}
		}
		IL_0096:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("튐\uf292ﮔ練\uf698\uef9a붜\uec9e삠햢삤螦삨얪趬\udbae\ud9b0\udab2운鞶킸횺\udcbc\ud8be꓀\ue3c2ꏄ\ua8c6믈ꛊ곌믎\uffd0", num));
		IL_0049:
		this.ᜀ(A_0, 80);
		return;
		IL_0053:
		this.ᜁ(A_0);
		return;
		IL_0065:
		this.ᜂ(A_0);
		return;
		IL_006D:
		this.ᜀ(A_0, TiffCompressionCore.Lzw);
	}

	// Token: 0x0600528A RID: 21130 RVA: 0x0042176C File Offset: 0x0042076C
	public void ᜀ(Stream A_0, int A_1)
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
		this.ᜂ();
		spr\u2091.ᜀ(this.ᜅ, A_0, A_1);
	}

	// Token: 0x0600528B RID: 21131 RVA: 0x004217BC File Offset: 0x004207BC
	public void ᜁ(Stream A_0)
	{
		for (;;)
		{
			this.ᜂ();
			if (spr\u1DA1.ᜊ() != Platform.Windows)
			{
				goto IL_004A;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002F;
			}
		}
		IL_002F:
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u2091.ᜂ(this.ᜅ, A_0);
		return;
		IL_004A:
		Stream stream = new MemoryStream();
		spr\u2091.ᜂ(this.ᜅ, stream);
		spr\u2091.ᜀ(stream, A_0, (double)this.ᜅ(), (double)this.ᜈ());
	}

	// Token: 0x0600528C RID: 21132 RVA: 0x0042183C File Offset: 0x0042083C
	public void ᜂ(Stream A_0)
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
		this.ᜂ();
		spr\u2091.ᜁ(this.ᜅ, A_0);
	}

	// Token: 0x0600528D RID: 21133 RVA: 0x0042188C File Offset: 0x0042088C
	public void ᜀ(Stream A_0, TiffCompressionCore A_1)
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
		{
			if (false)
			{
			}
			this.ᜂ();
			spr\u2271 spr_u = new spr\u2271();
			try
			{
				spr_u.ᜀ(this.ᜅ, A_0, A_1, false);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)spr_u).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0084;
					}
					if (spr_u == null)
					{
						break;
					}
					num = 0;
				}
				IL_0084:;
			}
			break;
		}
		}
	}

	// Token: 0x0600528E RID: 21134 RVA: 0x00421930 File Offset: 0x00420930
	private static void ᜀ(Image A_0, Stream A_1, int A_2)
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
			ImageCodecInfo imageCodecInfo = sprᵱ.ᜀ(ImageFormat.Jpeg);
			EncoderParameters encoderParameters = new EncoderParameters();
			encoderParameters.Param[0] = new EncoderParameter(global::System.Drawing.Imaging.Encoder.Quality, (long)A_2);
			try
			{
				A_0.Save(A_1, imageCodecInfo, encoderParameters);
			}
			catch (ExternalException)
			{
				A_1.Position = 0L;
				Bitmap bitmap = new Bitmap(A_0);
				try
				{
					bitmap.Save(A_1, imageCodecInfo, encoderParameters);
				}
				finally
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00AC;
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
					IL_00AC:;
				}
				if (true)
				{
				}
			}
			break;
		}
		}
	}

	// Token: 0x0600528F RID: 21135 RVA: 0x00421A14 File Offset: 0x00420A14
	private static void ᜂ(Image A_0, Stream A_1)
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
		A_0.Save(A_1, sprᵱ.ᜀ(ImageFormat.Png), null);
	}

	// Token: 0x06005290 RID: 21136 RVA: 0x00421A64 File Offset: 0x00420A64
	private static void ᜁ(Image A_0, Stream A_1)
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
		A_0.Save(A_1, sprᵱ.ᜀ(ImageFormat.Bmp), null);
	}

	// Token: 0x06005291 RID: 21137 RVA: 0x00421AB4 File Offset: 0x00420AB4
	private void ᜂ()
	{
		int num = 1;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					return;
				case 2:
				{
					if (true)
					{
					}
					Bitmap bitmap = new Bitmap(this.ᜅ);
					bitmap.SetResolution(96f, 96f);
					this.ᜅ.Dispose();
					this.ᜅ = bitmap;
					this.ᜇ = false;
					num = 0;
					continue;
				}
				}
				if (!this.ᜇ)
				{
					return;
				}
				num = 2;
				break;
			}
		}
	}

	// Token: 0x06005292 RID: 21138 RVA: 0x00421B60 File Offset: 0x00420B60
	public static byte[] ᜀ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 9;
			for (;;)
			{
				uint num2;
				bool flag;
				bool flag2;
				int num6;
				switch (num)
				{
				case 0:
					if (num2 == 16U)
					{
						num = 10;
						continue;
					}
					return A_0;
				case 1:
					flag = false;
					goto IL_0369;
				case 2:
					if (A_0[0] == 66)
					{
						num = 6;
						continue;
					}
					num = 1;
					continue;
				case 3:
					flag = A_0[1] == 77;
					goto IL_0369;
				case 4:
					try
					{
						Image image2;
						Image image = (Image)image2.Clone();
						try
						{
							Graphics graphics = spr\u205F.ᜀ(image);
							try
							{
								byte[] array;
								for (;;)
								{
									image2.RotateFlip(RotateFlipType.Rotate180FlipX);
									uint num4;
									uint num3 = num4;
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 0:
											if (num3 != 54U)
											{
												num = 4;
												continue;
											}
											graphics.DrawImage(image2, new Point(-(image2.Width - 6), -1));
											graphics.DrawImage(image2, new Point(6, 0));
											num = 6;
											continue;
										case 1:
											num = 8;
											continue;
										case 2:
											if (num3 != 66U)
											{
												num = 1;
												continue;
											}
											graphics.DrawImage(image2, Point.Empty);
											num = 9;
											continue;
										case 3:
											num = 10;
											continue;
										case 4:
											num = 2;
											continue;
										case 5:
											goto IL_023C;
										case 6:
											goto IL_023C;
										case 7:
											goto IL_0261;
										case 8:
											if (num3 != 70U)
											{
												num = 3;
												continue;
											}
											graphics.DrawImage(image2, new Point(image2.Width - 8, 1));
											graphics.DrawImage(image2, new Point(-8, 0));
											num = 5;
											continue;
										case 9:
											goto IL_023C;
										case 10:
											goto IL_023C;
										}
										break;
										IL_023C:
										MemoryStream memoryStream = new MemoryStream();
										spr\u2091.ᜁ(image, memoryStream);
										array = memoryStream.ToArray();
										num = 7;
									}
								}
								IL_0261:
								return array;
							}
							finally
							{
								num = 0;
								for (;;)
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_02C1;
									default:
										if (false)
										{
										}
										switch (num)
										{
										case 1:
											goto IL_02BF;
										case 2:
											((IDisposable)graphics).Dispose();
											num = 1;
											continue;
										}
										if (graphics == null)
										{
											goto IL_02C1;
										}
										num = 2;
										break;
									}
								}
								IL_02BF:
								IL_02C1:;
							}
						}
						finally
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_02FF;
								case 2:
									((IDisposable)image).Dispose();
									num = 1;
									continue;
								}
								if (image == null)
								{
									break;
								}
								num = 2;
							}
							IL_02FF:;
						}
					}
					finally
					{
						num = 1;
						for (;;)
						{
							Image image2;
							switch (num)
							{
							case 0:
								goto IL_033F;
							case 2:
								((IDisposable)image2).Dispose();
								num = 0;
								continue;
							}
							if (image2 == null)
							{
								break;
							}
							num = 2;
						}
						IL_033F:;
					}
					goto IL_0342;
				case 5:
					return A_0;
				case 6:
					num = 3;
					continue;
				case 7:
				{
					if (!flag2)
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					uint num4 = (uint)BitConverter.ToUInt16(A_0, 10);
					uint num5 = BitConverter.ToUInt32(A_0, 14);
					bool flag3 = num5 == 12U;
					num = 11;
					continue;
				}
				case 8:
					return A_0;
				case 10:
				{
					Image image2 = Image.FromStream(new MemoryStream(A_0));
					num = 4;
					continue;
				}
				case 11:
				{
					bool flag3;
					if (!flag3)
					{
						num6 = 28;
						goto IL_0395;
					}
					goto IL_0342;
				}
				}
				if (spr\u1DA1.ᜊ() == Platform.Windows)
				{
					num = 8;
					continue;
				}
				num = 2;
				continue;
				IL_0369:
				flag2 = flag;
				num = 7;
				continue;
				IL_0395:
				num2 = (uint)BitConverter.ToUInt16(A_0, num6);
				num = 0;
				continue;
				IL_0342:
				num6 = 24;
				goto IL_0395;
			}
			return A_0;
		}
		}
	}

	// Token: 0x06005293 RID: 21139 RVA: 0x00421F80 File Offset: 0x00420F80
	public spr\u2262[] ᜉ()
	{
		spr\u2262[] array;
		for (;;)
		{
			if (true)
			{
			}
			Color[] entries = this.ᜅ.Palette.Entries;
			array = new spr\u2262[entries.Length];
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= entries.Length)
					{
						num2 = 1;
						continue;
					}
					array[num] = spr\u2262.ᜀ(entries[num]);
					num++;
					num2 = 2;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0046;
					default:
						goto IL_00A0;
					}
					break;
				case 2:
					goto IL_0046;
				case 3:
					goto IL_0046;
				}
				break;
				IL_0046:
				num2 = 0;
			}
		}
		IL_00A0:
		if (false)
		{
		}
		return array;
	}

	// Token: 0x06005294 RID: 21140 RVA: 0x00422034 File Offset: 0x00421034
	public spr᠖ ᜀ(bool A_0, bool A_1)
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
		return this.ᜀ(A_0, A_1, null);
	}

	// Token: 0x06005295 RID: 21141 RVA: 0x00422078 File Offset: 0x00421078
	public spr᠖ ᜀ(bool A_0, bool A_1, spr\u22DC A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				BitmapData bitmapData;
				switch (num2)
				{
				case 0:
					try
					{
						spr᠖ spr᠖;
						for (;;)
						{
							PixelFormat pixelFormat = spr\u2091.ᜁ(this.ᜅ.PixelFormat);
							bitmapData = this.ᜅ.LockBits(new Rectangle(0, 0, this.ᜅ.Width, this.ᜅ.Height), ImageLockMode.ReadOnly, pixelFormat);
							ColorModel colorModel = spr\u2091.ᜀ(pixelFormat);
							num2 = 4;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_014D;
								case 1:
									num2 = 2;
									continue;
								case 2:
									goto IL_00E0;
								case 3:
									goto IL_0116;
								case 4:
									switch (colorModel)
									{
									case ColorModel.Rgb:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0152;
										default:
											if (false)
											{
											}
											spr᠖ = spr\u2091.ᜀ(bitmapData, A_1, A_2);
											num2 = 0;
											continue;
										}
										break;
									case ColorModel.Indexed:
										spr᠖ = spr\u2091.ᜀ(bitmapData, this.ᜅ.Palette, A_2);
										num2 = 3;
										continue;
									case ColorModel.GrayScale:
										goto IL_00E2;
									default:
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						IL_00E0:
						goto IL_0152;
						IL_00E2:
						throw new InvalidOperationException(PdfNamedAction.b("㙽\ue17f\uf481\ue183ꚅ\ue687\ue589\uf88b꺍\ue38f\uf791\uf193\uf895뢗ﮙ\uf29b\ue79d肟얡횣장톧誩\udfab춭톯\udeb1톳隵톷ힹ\uddbb\ud9bdꖿ뇁\ue4c3뿅귇뻉\ue2cb", num));
						IL_0116:
						IL_014D:
						return spr᠖;
						IL_0152:
						throw new InvalidOperationException(PdfNamedAction.b("⭽\uee7f\ue981\uea83\ue985ﾇ\ue489겋\ued8dﾏﺑﮓ\ue495뢗\ue999\uec9bﾝ쎟잡誣", num));
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								this.ᜅ.UnlockBits(bitmapData);
								num2 = 2;
								continue;
							case 2:
								goto IL_01AF;
							}
							if (true)
							{
							}
							if (bitmapData == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_01AF:;
					}
					goto IL_01B2;
				case 1:
					goto IL_0044;
				}
				if (A_0)
				{
					num2 = 1;
					continue;
				}
				IL_01B2:
				bitmapData = null;
				num2 = 0;
			}
			IL_0044:
			spr\u1A76 spr_u1A = new spr\u1A76();
			byte[] array = spr_u1A.ᜁ(this.ᜅ);
			return new spr᠖(array, null, false, ColorModel.GrayScale, 1);
		}
		}
	}

	// Token: 0x06005296 RID: 21142 RVA: 0x00422290 File Offset: 0x00421290
	public spr᠖ ᜏ()
	{
		spr᠖ spr᠖;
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
			if (true)
			{
			}
			spr\u2091 spr_u = null;
			try
			{
				spr_u = this.ᜀ();
				spr᠖ = spr_u.ᜀ(false, false);
			}
			finally
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (spr_u != null)
						{
							num = 3;
							continue;
						}
						goto IL_009B;
					case 1:
						num = 0;
						continue;
					case 2:
						goto IL_0099;
					case 3:
						spr_u.ᜇ();
						num = 2;
						continue;
					}
					if (spr_u == this)
					{
						break;
					}
					num = 1;
				}
				IL_0099:
				IL_009B:;
			}
			break;
		}
		}
		return spr᠖;
	}

	// Token: 0x06005297 RID: 21143 RVA: 0x0042234C File Offset: 0x0042134C
	private static PixelFormat ᜁ(PixelFormat A_0)
	{
		for (;;)
		{
			int num = 23;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 19;
					continue;
				case 1:
					num = 11;
					continue;
				case 2:
					num = 12;
					continue;
				case 3:
					if (A_0 != PixelFormat.Format64bppArgb)
					{
						num = 21;
						continue;
					}
					return PixelFormat.Format32bppArgb;
				case 4:
					num = 7;
					continue;
				case 5:
					num = 33;
					continue;
				case 6:
					if (A_0 != PixelFormat.Format1bppIndexed)
					{
						num = 27;
						continue;
					}
					return A_0;
				case 7:
					if (A_0 != PixelFormat.Format48bppRgb)
					{
						num = 5;
						continue;
					}
					return PixelFormat.Format24bppRgb;
				case 8:
					num = 37;
					continue;
				case 9:
					num = 30;
					continue;
				case 10:
					if (A_0 != PixelFormat.Format8bppIndexed)
					{
						num = 2;
						continue;
					}
					return A_0;
				case 11:
					if (A_0 != PixelFormat.Format16bppArgb1555)
					{
						num = 8;
						continue;
					}
					return PixelFormat.Format32bppArgb;
				case 12:
					return PixelFormat.Format32bppArgb;
				case 13:
					num = 18;
					continue;
				case 14:
					if (A_0 != PixelFormat.Format16bppGrayScale)
					{
						num = 38;
						continue;
					}
					return PixelFormat.Format24bppRgb;
				case 15:
					if (A_0 != PixelFormat.Format32bppArgb)
					{
						num = 17;
						continue;
					}
					return A_0;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BF;
					default:
						if (false)
						{
						}
						num = 25;
						continue;
					}
					break;
				case 17:
					num = 3;
					continue;
				case 18:
					if (true)
					{
					}
					if (A_0 != PixelFormat.Format32bppRgb)
					{
						num = 22;
						continue;
					}
					return A_0;
				case 19:
					if (A_0 != PixelFormat.Format24bppRgb)
					{
						num = 13;
						continue;
					}
					return A_0;
				case 20:
					if (A_0 <= PixelFormat.Format16bppGrayScale)
					{
						num = 1;
						continue;
					}
					num = 32;
					continue;
				case 21:
					num = 28;
					continue;
				case 22:
					num = 26;
					continue;
				case 23:
					if (A_0 <= PixelFormat.Format8bppIndexed)
					{
						goto IL_00BF;
					}
					num = 20;
					continue;
				case 24:
					num = 14;
					continue;
				case 25:
					goto IL_016F;
				case 26:
					goto IL_010D;
				case 27:
					num = 31;
					continue;
				case 28:
					goto IL_011D;
				case 29:
					goto IL_00FD;
				case 30:
					if (A_0 <= PixelFormat.Format32bppRgb)
					{
						num = 36;
						continue;
					}
					num = 6;
					continue;
				case 31:
					if (A_0 != PixelFormat.Format4bppIndexed)
					{
						num = 34;
						continue;
					}
					return A_0;
				case 32:
					if (A_0 <= PixelFormat.Format64bppPArgb)
					{
						num = 4;
						continue;
					}
					num = 15;
					continue;
				case 33:
					if (A_0 != PixelFormat.Format64bppPArgb)
					{
						num = 16;
						continue;
					}
					return PixelFormat.Format32bppArgb;
				case 34:
					num = 10;
					continue;
				case 35:
					switch (A_0)
					{
					case PixelFormat.Format16bppRgb555:
					case PixelFormat.Format16bppRgb565:
						return PixelFormat.Format24bppRgb;
					default:
						num = 0;
						continue;
					}
					break;
				case 36:
					num = 35;
					continue;
				case 37:
					if (A_0 != PixelFormat.Format32bppPArgb)
					{
						num = 24;
						continue;
					}
					return A_0;
				case 38:
					num = 29;
					continue;
				}
				break;
				IL_00BF:
				num = 9;
			}
		}
		IL_00FD:
		IL_010D:
		IL_011D:
		IL_016F:
		return PixelFormat.Format32bppArgb;
	}

	// Token: 0x06005298 RID: 21144 RVA: 0x00422700 File Offset: 0x00421700
	private static ColorModel ᜀ(PixelFormat A_0)
	{
		int num = 0;
		for (;;)
		{
			int num2 = 35;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0 <= PixelFormat.Format32bppRgb)
					{
						num2 = 23;
						continue;
					}
					num2 = 13;
					continue;
				case 1:
					if (A_0 != PixelFormat.Format4bppIndexed)
					{
						num2 = 18;
						continue;
					}
					return ColorModel.Indexed;
				case 2:
					goto IL_0106;
				case 3:
					if (A_0 != PixelFormat.Format16bppGrayScale)
					{
						num2 = 31;
						continue;
					}
					return ColorModel.GrayScale;
				case 4:
					goto IL_012E;
				case 5:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 6:
					num2 = 3;
					continue;
				case 7:
					num2 = 24;
					continue;
				case 8:
					num2 = 0;
					continue;
				case 9:
					if (A_0 != PixelFormat.Format64bppArgb)
					{
						num2 = 5;
						continue;
					}
					return ColorModel.Rgb;
				case 10:
					goto IL_017D;
				case 11:
					if (A_0 != PixelFormat.Format48bppRgb)
					{
						num2 = 38;
						continue;
					}
					return ColorModel.Rgb;
				case 12:
					num2 = 1;
					continue;
				case 13:
					if (A_0 != PixelFormat.Format1bppIndexed)
					{
						num2 = 12;
						continue;
					}
					return ColorModel.Indexed;
				case 14:
					switch (A_0)
					{
					case PixelFormat.Format16bppRgb555:
					case PixelFormat.Format16bppRgb565:
						return ColorModel.Rgb;
					default:
						num2 = 22;
						continue;
					}
					break;
				case 15:
					if (A_0 != PixelFormat.Format32bppArgb)
					{
						num2 = 32;
						continue;
					}
					return ColorModel.Rgb;
				case 16:
					if (A_0 <= PixelFormat.Format16bppGrayScale)
					{
						num2 = 33;
						continue;
					}
					num2 = 26;
					continue;
				case 17:
					if (A_0 != PixelFormat.Format16bppArgb1555)
					{
						num2 = 30;
						continue;
					}
					return ColorModel.Rgb;
				case 18:
					num2 = 37;
					continue;
				case 19:
					num2 = 20;
					continue;
				case 20:
					if (A_0 != PixelFormat.Format32bppRgb)
					{
						num2 = 7;
						continue;
					}
					return ColorModel.Rgb;
				case 21:
					num2 = 11;
					continue;
				case 22:
					num2 = 29;
					continue;
				case 23:
					num2 = 14;
					continue;
				case 24:
					goto IL_0116;
				case 25:
					num2 = 27;
					continue;
				case 26:
					if (A_0 <= PixelFormat.Format64bppPArgb)
					{
						num2 = 21;
						continue;
					}
					num2 = 15;
					continue;
				case 27:
					goto IL_01E0;
				case 28:
					if (A_0 != PixelFormat.Format32bppPArgb)
					{
						num2 = 6;
						continue;
					}
					return ColorModel.Rgb;
				case 29:
					if (A_0 != PixelFormat.Format24bppRgb)
					{
						num2 = 19;
						continue;
					}
					return ColorModel.Rgb;
				case 30:
					num2 = 28;
					continue;
				case 31:
					num2 = 2;
					continue;
				case 32:
					num2 = 9;
					continue;
				case 33:
					num2 = 17;
					continue;
				case 34:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C8;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				case 35:
					if (A_0 <= PixelFormat.Format8bppIndexed)
					{
						goto IL_00C8;
					}
					num2 = 16;
					continue;
				case 36:
					if (A_0 != PixelFormat.Format64bppPArgb)
					{
						num2 = 34;
						continue;
					}
					return ColorModel.Rgb;
				case 37:
					if (A_0 != PixelFormat.Format8bppIndexed)
					{
						num2 = 25;
						continue;
					}
					return ColorModel.Indexed;
				case 38:
					num2 = 36;
					continue;
				}
				break;
				IL_00C8:
				num2 = 8;
			}
		}
		IL_0106:
		IL_0116:
		IL_012E:
		IL_017D:
		IL_01E0:
		throw new InvalidOperationException(PdfNamedAction.b("⭽\uee7f\ue981\uea83\ue985ﾇ\ue489겋ﺍ憐\uea91\uf193歹뢗ﲙ\uf39b\uec9d춟쎡킣袥", num));
	}

	// Token: 0x06005299 RID: 21145 RVA: 0x00422AC4 File Offset: 0x00421AC4
	private static spr᠖ ᜀ(BitmapData A_0, bool A_1, spr\u22DC A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			byte[] array;
			byte[] array2;
			bool flag2;
			bool flag6;
			for (;;)
			{
				PixelFormat pixelFormat = A_0.PixelFormat;
				int num2 = 44;
				for (;;)
				{
					int num3;
					bool flag;
					long num7;
					int num8;
					byte b2;
					byte b;
					int num9;
					byte[] array3;
					int num11;
					bool flag4;
					bool flag5;
					switch (num2)
					{
					case 0:
						goto IL_0308;
					case 1:
						goto IL_016E;
					case 2:
						num3 = 0;
						goto IL_032B;
					case 3:
						if (flag)
						{
							num2 = 55;
							continue;
						}
						goto IL_0629;
					case 4:
						goto IL_0681;
					case 5:
						num2 = 45;
						continue;
					case 6:
						num2 = 7;
						continue;
					case 7:
						if (pixelFormat != PixelFormat.Format32bppRgb)
						{
							num2 = 17;
							continue;
						}
						goto IL_0173;
					case 8:
					{
						int num4;
						if (num4 >= array.Length)
						{
							num2 = 10;
							continue;
						}
						float num5 = 1f - (float)(array[num4] ^ byte.MaxValue) / 255f;
						int num6 = num4 * 3;
						array2[num6] = (byte)spr\u2262.ᜀ(255, (int)array2[num6], num5);
						array2[num6 + 1] = (byte)spr\u2262.ᜀ(255, (int)array2[num6 + 1], num5);
						array2[num6 + 2] = (byte)spr\u2262.ᜀ(255, (int)array2[num6 + 2], num5);
						num4++;
						num2 = 21;
						continue;
					}
					case 9:
						num7 += (long)A_0.Stride;
						num8++;
						num2 = 29;
						continue;
					case 10:
						array = sprὊ.ᜀ;
						flag2 = false;
						num2 = 22;
						continue;
					case 11:
						b = b2;
						goto IL_0501;
					case 12:
						if (pixelFormat != PixelFormat.Format32bppPArgb)
						{
							num2 = 51;
							continue;
						}
						goto IL_0173;
					case 13:
					{
						if (A_0.Stride < 0)
						{
							num2 = 23;
							continue;
						}
						array2 = new byte[A_0.Width * A_0.Height * 3];
						bool flag3 = (A_0.PixelFormat & PixelFormat.Alpha) != PixelFormat.Undefined;
						num2 = 35;
						continue;
					}
					case 14:
						goto IL_0629;
					case 15:
						goto IL_02EF;
					case 16:
					{
						byte b3;
						byte b4;
						byte b5;
						if (!A_2.ᜀ((int)b3, (int)b4, (int)b5))
						{
							num2 = 53;
							continue;
						}
						num2 = 37;
						continue;
					}
					case 17:
						num2 = 1;
						continue;
					case 18:
					{
						if (num9 >= A_0.Width)
						{
							num2 = 9;
							continue;
						}
						int num10;
						byte b5 = array3[num10++];
						byte b4 = array3[num10++];
						byte b3 = array3[num10++];
						array2[num11 + 2] = b5;
						array2[num11 + 1] = b4;
						array2[num11] = b3;
						num11 += 3;
						b2 = byte.MaxValue;
						num2 = 54;
						continue;
					}
					case 19:
						goto IL_01EE;
					case 20:
						flag2 = true;
						num2 = 19;
						continue;
					case 21:
						goto IL_0640;
					case 22:
						goto IL_06BF;
					case 23:
						goto IL_0197;
					case 24:
						num2 = 16;
						continue;
					case 25:
						if (flag2)
						{
							num2 = 43;
							continue;
						}
						goto IL_070C;
					case 26:
						num2 = 25;
						continue;
					case 27:
						goto IL_01AF;
					case 28:
						if (b2 < 255)
						{
							num2 = 20;
							continue;
						}
						goto IL_01EE;
					case 29:
						goto IL_01C7;
					case 30:
						flag4 = true;
						goto IL_04DD;
					case 31:
						goto IL_0308;
					case 32:
					{
						int num10;
						b2 = array3[num10++];
						num2 = 31;
						continue;
					}
					case 33:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01AF;
						default:
						{
							if (false)
							{
							}
							int num10;
							num10++;
							num2 = 0;
							continue;
						}
						}
						break;
					case 34:
						if (!flag)
						{
							num2 = 42;
							continue;
						}
						num2 = 40;
						continue;
					case 35:
					{
						bool flag3;
						if (!flag3)
						{
							num2 = 27;
							continue;
						}
						num2 = 30;
						continue;
					}
					case 36:
						goto IL_01C7;
					case 37:
						b = 0;
						goto IL_0501;
					case 38:
						if (A_1)
						{
							num2 = 26;
							continue;
						}
						goto IL_070C;
					case 39:
						if (flag5)
						{
							num2 = 33;
							continue;
						}
						goto IL_0308;
					case 40:
						num3 = A_0.Width * A_0.Height;
						goto IL_032B;
					case 41:
						if (pixelFormat != PixelFormat.Format32bppArgb)
						{
							num2 = 15;
							continue;
						}
						goto IL_0173;
					case 42:
						num2 = 2;
						continue;
					case 43:
					{
						int num4 = 0;
						num2 = 52;
						continue;
					}
					case 44:
						if (pixelFormat <= PixelFormat.Format32bppRgb)
						{
							num2 = 5;
							continue;
						}
						num2 = 12;
						continue;
					case 45:
						if (pixelFormat != PixelFormat.Format24bppRgb)
						{
							num2 = 6;
							continue;
						}
						goto IL_0173;
					case 46:
					{
						if (num8 >= A_0.Height)
						{
							num2 = 49;
							continue;
						}
						Marshal.Copy(new IntPtr(num7), array3, 0, array3.Length);
						int num10 = 0;
						num9 = 0;
						num2 = 48;
						continue;
					}
					case 47:
						goto IL_0138;
					case 48:
						goto IL_0138;
					case 49:
						flag6 = flag2;
						num2 = 38;
						continue;
					case 50:
						flag4 = A_2 != null;
						goto IL_04DD;
					case 51:
						num2 = 41;
						continue;
					case 52:
						goto IL_0640;
					case 53:
						num2 = 11;
						continue;
					case 54:
					{
						if (true)
						{
						}
						bool flag3;
						if (flag3)
						{
							num2 = 32;
							continue;
						}
						num2 = 39;
						continue;
					}
					case 55:
						num2 = 56;
						continue;
					case 56:
						if (A_2 != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_0681;
					}
					break;
					IL_0138:
					num2 = 18;
					continue;
					IL_0173:
					num2 = 13;
					continue;
					IL_01AF:
					num2 = 50;
					continue;
					IL_01C7:
					num2 = 46;
					continue;
					IL_01EE:
					int num12;
					array[num12++] = b2;
					num2 = 14;
					continue;
					IL_0308:
					num2 = 3;
					continue;
					IL_032B:
					array = new byte[num3];
					flag2 = false;
					num11 = 0;
					num12 = 0;
					array3 = new byte[A_0.Stride];
					num7 = A_0.Scan0.ToInt64();
					flag5 = A_0.PixelFormat == PixelFormat.Format32bppRgb;
					num8 = 0;
					num2 = 36;
					continue;
					IL_04DD:
					flag = flag4;
					num2 = 34;
					continue;
					IL_0501:
					b2 = b;
					num2 = 4;
					continue;
					IL_0629:
					num9++;
					num2 = 47;
					continue;
					IL_0640:
					num2 = 8;
					continue;
					IL_0681:
					num2 = 28;
				}
			}
			IL_016E:
			goto IL_055B;
			IL_0197:
			throw new InvalidOperationException(PdfNamedAction.b("솎\uf490\uf492\uf494\ue396\uf098\ued9a\uf89c뾞튠힢\ud7a4캦춨캪趬욮슰鎲\udbb4\ud8b6춸鮺쒼\udabe뗀\ue3c2뛄닆마믊ꋌ뷎ꗐ뛒뇔淪", num));
			IL_02EF:
			IL_055B:
			throw new InvalidOperationException(PdfNamedAction.b("첎\uf090ﶒﮔ\uf896\ued98뮚\ued9cﺞ펠킢삤螦\udda8쎪쒬\udcae醰쎲\udcb4쾶\udcb8ힺ鶼\ud9be껀뇂\ua8c4ꛆ뷈\ue5ca", num));
			IL_06BF:
			IL_070C:
			return new spr᠖(array2, array, flag2, flag6, ColorModel.Rgb, 8);
		}
		}
	}

	// Token: 0x0600529A RID: 21146 RVA: 0x004231EC File Offset: 0x004221EC
	private static spr᠖ ᜀ(BitmapData A_0, ColorPalette A_1, spr\u22DC A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			byte[] array;
			int num4;
			bool flag2;
			byte[] array2;
			for (;;)
			{
				PixelFormat pixelFormat = A_0.PixelFormat;
				int num2 = 20;
				for (;;)
				{
					int num3;
					int num5;
					byte b;
					byte b2;
					bool flag;
					int num6;
					long num7;
					int num8;
					int num9;
					bool flag3;
					switch (num2)
					{
					case 0:
						num2 = 26;
						continue;
					case 1:
						num2 = 31;
						continue;
					case 2:
						goto IL_01CA;
					case 3:
						num2 = 39;
						continue;
					case 4:
					{
						if (num3 >= A_0.Width)
						{
							num2 = 9;
							continue;
						}
						spr\u2262 spr_u = spr\u2091.ᜀ(array, num4, A_1, num5, num3);
						b = (byte)spr_u.ᜁ();
						num2 = 18;
						continue;
					}
					case 5:
						b2 = 0;
						goto IL_0218;
					case 6:
						goto IL_0239;
					case 7:
						num2 = 35;
						continue;
					case 8:
						num2 = 25;
						continue;
					case 9:
						goto IL_0305;
					case 10:
						flag = true;
						goto IL_038D;
					case 11:
						goto IL_0239;
					case 12:
						if (num6 >= A_0.Height)
						{
							num2 = 38;
							continue;
						}
						Marshal.Copy(new IntPtr(num7), array, num5, num8);
						num2 = 33;
						continue;
					case 13:
						goto IL_048C;
					case 14:
						if (pixelFormat != PixelFormat.Format8bppIndexed)
						{
							num2 = 0;
							continue;
						}
						num4 = 8;
						num2 = 6;
						continue;
					case 15:
						num9 = A_0.Width * A_0.Height;
						goto IL_03BB;
					case 16:
						flag2 = true;
						num2 = 29;
						continue;
					case 17:
						goto IL_025D;
					case 18:
						if (A_2 != null)
						{
							num2 = 36;
							continue;
						}
						goto IL_02D3;
					case 19:
						goto IL_01CA;
					case 20:
						if (pixelFormat != PixelFormat.Format1bppIndexed)
						{
							goto IL_00EB;
						}
						num4 = 1;
						num2 = 32;
						continue;
					case 21:
						num2 = 14;
						continue;
					case 22:
						if (b < 255)
						{
							num2 = 16;
							continue;
						}
						goto IL_017D;
					case 23:
						num3 = 0;
						num2 = 19;
						continue;
					case 24:
						if (A_0.Stride < 0)
						{
							num2 = 17;
							continue;
						}
						num8 = (int)Math.Ceiling((double)((float)A_0.Width * (float)num4 / 8f));
						array = new byte[num8 * A_0.Height];
						num2 = 27;
						continue;
					case 25:
						num9 = 0;
						goto IL_03BB;
					case 26:
						goto IL_0237;
					case 27:
						if (A_2 == null)
						{
							num2 = 7;
							continue;
						}
						num2 = 10;
						continue;
					case 28:
						goto IL_048C;
					case 29:
						goto IL_017D;
					case 30:
						goto IL_02D3;
					case 31:
						if (pixelFormat != PixelFormat.Format4bppIndexed)
						{
							num2 = 21;
							continue;
						}
						num4 = 4;
						num2 = 11;
						continue;
					case 32:
						goto IL_0239;
					case 33:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EB;
						default:
							if (false)
							{
							}
							if (flag3)
							{
								num2 = 23;
								continue;
							}
							goto IL_0305;
						}
						break;
					case 34:
						if (!flag3)
						{
							num2 = 8;
							continue;
						}
						num2 = 15;
						continue;
					case 35:
						flag = spr\u2091.ᜀ(A_1);
						goto IL_038D;
					case 36:
						num2 = 37;
						continue;
					case 37:
					{
						spr\u2262 spr_u;
						if (!A_2.ᜀ(spr_u))
						{
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					}
					case 38:
						goto IL_04B1;
					case 39:
						b2 = b;
						goto IL_0218;
					}
					break;
					IL_00EB:
					num2 = 1;
					continue;
					IL_017D:
					num3++;
					num2 = 2;
					continue;
					IL_01CA:
					num2 = 4;
					continue;
					IL_0218:
					b = b2;
					num2 = 30;
					continue;
					IL_0239:
					num2 = 24;
					continue;
					IL_02D3:
					int num10;
					array2[num10++] = b;
					num2 = 22;
					continue;
					IL_0305:
					num5 += num8;
					num7 += (long)A_0.Stride;
					num6++;
					num2 = 28;
					continue;
					IL_038D:
					flag3 = flag;
					num2 = 34;
					continue;
					IL_03BB:
					array2 = new byte[num9];
					num10 = 0;
					flag2 = false;
					num5 = 0;
					num7 = A_0.Scan0.ToInt64();
					num6 = 0;
					num2 = 13;
					continue;
					IL_048C:
					num2 = 12;
				}
			}
			IL_0237:
			throw new InvalidOperationException(PdfNamedAction.b("욄\ue686\ue788\ue58a\ue28cﮎ놐\ue392\uf494\ue596\uea98ﺚ붜\ueb9e즠쪢횤螦\ud9a8슪햬쪮\uddb0鎲펴\ud8b6쮸횺\udcbc쮾\uefc0", num));
			IL_025D:
			throw new InvalidOperationException(PdfNamedAction.b("쮄\ue286\uee88\uea8a歷\ue68e\ue790\uf692떔\ue496\ued98\ue99a\uf49cﮞ쒠莢첤풦覨얪슬\udbae醰쪲킴쎶馸좺좼쾾뇀곂럄돆곈꿊\ue3cc", num));
			IL_04B1:
			return new spr᠖(array, array2, flag2, ColorModel.Indexed, num4);
		}
		}
	}

	// Token: 0x0600529B RID: 21147 RVA: 0x004236B8 File Offset: 0x004226B8
	private static bool ᜀ(ColorPalette A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0033:
				Color[] entries = A_0.Entries;
				int num = 0;
				for (;;)
				{
					IL_003C:
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							bool flag;
							return flag;
						}
						case 1:
							goto IL_0047;
						case 2:
							goto IL_0047;
						case 3:
						{
							Color color;
							if (color.A != 255)
							{
								num2 = 4;
								continue;
							}
							num++;
							num2 = 1;
							continue;
						}
						case 4:
						{
							bool flag = true;
							num2 = 0;
							continue;
						}
						case 5:
							if (num < entries.Length)
							{
								Color color = entries[num];
								num2 = 3;
								continue;
							}
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003C;
							default:
								if (false)
								{
								}
								num2 = 6;
								continue;
							}
							break;
						case 6:
							return false;
						}
						goto IL_0033;
						IL_0047:
						num2 = 5;
					}
				}
			}
			return false;
		}
	}

	// Token: 0x0600529C RID: 21148 RVA: 0x004237B0 File Offset: 0x004227B0
	private static spr\u2262 ᜀ(byte[] A_0, int A_1, ColorPalette A_2, int A_3, int A_4)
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
		int num = (int)Math.Floor((double)((float)A_4 * (float)A_1 / 8f));
		byte b = A_0[A_3 + num];
		int num2 = A_4 * A_1 % 8;
		int num3 = (1 << A_1) - 1;
		int num4 = ((int)b & (num3 << num2)) >> num2;
		return spr\u2262.ᜀ(A_2.Entries[num4]);
	}

	// Token: 0x0600529D RID: 21149 RVA: 0x0042383C File Offset: 0x0042283C
	public static Image ᜀ(Stream A_0)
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
		return Image.FromStream(A_0);
	}

	// Token: 0x0600529E RID: 21150 RVA: 0x00423880 File Offset: 0x00422880
	public static void ᜀ(Image A_0, Stream A_1)
	{
		for (;;)
		{
			IL_0030:
			FileFormat fileFormat = spr\u2091.ᜀ(A_0.RawFormat);
			int num = 1;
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
						goto IL_00C0;
					case 1:
						if (true)
						{
						}
						switch (fileFormat)
						{
						case FileFormat.Emf:
						case FileFormat.Wmf:
							goto IL_00A8;
						case FileFormat.Pict:
						case FileFormat.Png:
						case FileFormat.Bmp:
						case FileFormat.Tiff:
						case FileFormat.Gif:
							goto IL_00C2;
						case FileFormat.Jpeg:
							goto IL_008B;
						default:
							num = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0089;
					}
					goto IL_0030;
				}
				IL_0089:
				num = 0;
			}
		}
		IL_008B:
		spr\u2091 spr_u = new spr\u2091((Bitmap)A_0);
		spr_u.ᜀ(A_1, 80);
		spr_u.ᜅ = null;
		return;
		IL_00A8:
		spr\u2091.ᜀ((Metafile)A_0, A_1);
		return;
		IL_00C0:
		IL_00C2:
		spr\u2091 spr_u2 = new spr\u2091((Bitmap)A_0);
		spr_u2.ᜁ(A_1);
		spr_u2.ᜅ = null;
	}

	// Token: 0x0600529F RID: 21151 RVA: 0x0042396C File Offset: 0x0042296C
	private static void ᜀ(Metafile A_0, Stream A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u2091 spr_u = new spr\u2091(1, 1);
			try
			{
				spr_u.ᜊ().SetResolution(A_0.HorizontalResolution, A_0.VerticalResolution);
				Graphics graphics = spr\u205F.ᜀ(spr_u.ᜊ());
				try
				{
					IntPtr hdc = graphics.GetHdc();
					try
					{
						Metafile metafile = new Metafile(A_1, hdc, EmfType.EmfPlusDual);
						try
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
								Graphics graphics2 = spr\u205F.ᜀ(metafile);
								try
								{
									Rectangle bounds = A_0.GetMetafileHeader().Bounds;
									graphics2.DrawImageUnscaled(A_0, bounds);
								}
								finally
								{
									int num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											((IDisposable)graphics2).Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_00D7;
										}
										if (graphics2 == null)
										{
											break;
										}
										num = 0;
									}
									IL_00D7:;
								}
								break;
							}
							}
							A_1.Flush();
						}
						finally
						{
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_011D;
								case 2:
									((IDisposable)metafile).Dispose();
									num = 1;
									continue;
								}
								if (metafile == null)
								{
									break;
								}
								num = 2;
							}
							IL_011D:;
						}
					}
					finally
					{
						graphics.ReleaseHdc(hdc);
					}
				}
				finally
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_016F;
						case 1:
							((IDisposable)graphics).Dispose();
							num = 0;
							continue;
						}
						if (graphics == null)
						{
							break;
						}
						if (true)
						{
						}
						num = 1;
					}
					IL_016F:;
				}
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_01AF;
					case 1:
						((IDisposable)spr_u).Dispose();
						num = 0;
						continue;
					}
					if (spr_u == null)
					{
						break;
					}
					num = 1;
				}
				IL_01AF:;
			}
			return;
		}
		}
	}

	// Token: 0x060052A0 RID: 21152 RVA: 0x00423BA8 File Offset: 0x00422BA8
	private static void ᜀ(Stream A_0, Stream A_1, double A_2, double A_3)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			spr\u24E2 spr_u24E;
			for (;;)
			{
				A_0.Position = 0L;
				spr\u25CD spr_u25CD = new spr\u25CD(A_0);
				spr_u24E = new spr\u24E2(A_1);
				byte[] array = spr_u25CD.ᜁ(8);
				spr_u24E.ᜀ(array, 0, 8);
				bool flag = false;
				int num2 = 1;
				for (;;)
				{
					string @string;
					switch (num2)
					{
					case 0:
						goto IL_00FB;
					case 1:
						goto IL_0132;
					case 2:
						flag = true;
						num2 = 0;
						continue;
					case 3:
						spr_u24E.ᜀ(9U);
						spr_u24E.ᜀ(new byte[] { 112, 72, 89, 115 }, 0, 4);
						spr_u24E.ᜀ(Convert.ToUInt32(Math.Round(A_2 / 0.0254)));
						spr_u24E.ᜀ(Convert.ToUInt32(Math.Round(A_3 / 0.0254)));
						spr_u24E.ᜀ(1);
						spr_u24E.ᜀ(0U);
						flag = true;
						num2 = 9;
						continue;
					case 4:
						if (!flag)
						{
							num2 = 3;
							continue;
						}
						goto IL_01A2;
					case 5:
						if (@string == PdfNamedAction.b("쥿잁쪃슅", num))
						{
							num2 = 6;
							continue;
						}
						goto IL_0132;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0191;
						default:
							goto IL_020F;
						}
						break;
					case 7:
						if (@string == PdfNamedAction.b("\uf07f쪁\udd83\uf585", num))
						{
							goto IL_0191;
						}
						goto IL_00FB;
					case 8:
						if (@string == PdfNamedAction.b("쥿욁얃튅", num))
						{
							num2 = 10;
							continue;
						}
						goto IL_01A2;
					case 9:
						goto IL_01A2;
					case 10:
						num2 = 4;
						continue;
					}
					break;
					IL_00FB:
					num2 = 8;
					continue;
					IL_0132:
					if (true)
					{
					}
					uint num3 = spr_u25CD.ᜄ();
					byte[] array2 = spr_u25CD.ᜁ(4);
					byte[] array3 = spr_u25CD.ᜁ((int)num3);
					uint num4 = spr_u25CD.ᜄ();
					@string = Encoding.ASCII.GetString(array2);
					num2 = 7;
					continue;
					IL_0191:
					num2 = 2;
					continue;
					IL_01A2:
					spr_u24E.ᜀ(num3);
					spr_u24E.ᜀ(array2, 0, 4);
					spr_u24E.ᜀ(array3, 0, (int)num3);
					spr_u24E.ᜀ(num4);
					num2 = 5;
				}
			}
			IL_020F:
			if (false)
			{
			}
			spr_u24E.ᜁ();
			return;
		}
		}
	}

	// Token: 0x060052A1 RID: 21153 RVA: 0x00423E14 File Offset: 0x00422E14
	private void ᜁ()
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
		spr\u2091 spr_u = new spr\u2091(this.ᜃ(), this.ᜍ(), this.ᜅ(), this.ᜈ(), PixelFormat.Format24bppRgb);
		Rectangle rectangle = this.ᜌ();
		this.ᜀ(rectangle, spr_u, rectangle);
		this.ᜅ.Dispose();
		this.ᜅ = spr_u.ᜅ;
		spr_u.ᜅ = null;
	}

	// Token: 0x060052A2 RID: 21154 RVA: 0x00423EA0 File Offset: 0x00422EA0
	private spr\u2091 ᜀ()
	{
		int num = 1;
		spr\u2091 spr_u;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return spr_u;
			case 2:
			{
				spr_u = new spr\u2091(this.ᜃ(), this.ᜍ(), this.ᜅ(), this.ᜈ(), PixelFormat.Format32bppArgb);
				Rectangle rectangle = this.ᜌ();
				this.ᜀ(rectangle, spr_u, rectangle);
				num = 0;
				continue;
			}
			case 3:
				return spr_u;
			}
			if (true)
			{
			}
			if (this.ᜅ.PixelFormat != PixelFormat.Format32bppArgb)
			{
				num = 2;
			}
			else
			{
				spr_u = this;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return spr_u;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
			}
		}
		return spr_u;
	}

	// Token: 0x060052A3 RID: 21155 RVA: 0x00423F64 File Offset: 0x00422F64
	public void ᜀ(spr\u22DC A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u2091 spr_u;
			for (;;)
			{
				Color color = Color.FromArgb(0, 0, 0, 0);
				Color black = Color.Black;
				spr_u = new spr\u2091(this.ᜃ(), this.ᜍ(), this.ᜅ(), this.ᜈ(), PixelFormat.Format32bppArgb);
				int num = 0;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						spr\u2262 spr_u2;
						spr_u.ᜅ.SetPixel(num, num3, A_0.ᜀ(spr_u2) ? color : black);
						num3++;
						num2 = 4;
						continue;
					}
					case 1:
						num++;
						num2 = 6;
						continue;
					case 2:
					{
						int num3;
						if (num3 >= this.ᜅ.Height)
						{
							num2 = 1;
							continue;
						}
						spr\u2262 spr_u2 = spr\u2262.ᜀ(this.ᜅ.GetPixel(num, num3));
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_00DF;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0112;
						default:
							if (false)
							{
							}
							goto IL_014C;
						}
						break;
					case 5:
					{
						if (num >= this.ᜅ.Width)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						int num3 = 0;
						num2 = 7;
						continue;
					}
					case 6:
						goto IL_00B1;
					case 7:
						goto IL_0112;
					case 8:
						goto IL_00B1;
					}
					break;
					IL_00B1:
					num2 = 5;
					continue;
					IL_014C:
					num2 = 2;
					continue;
					IL_0112:
					goto IL_014C;
				}
			}
			IL_00DF:
			this.ᜅ.Dispose();
			this.ᜅ = spr_u.ᜅ;
			spr_u.ᜅ = null;
			return;
		}
		}
	}

	// Token: 0x060052A4 RID: 21156 RVA: 0x0042410C File Offset: 0x0042310C
	public void ᜁ(sprᜨ A_0)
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
		this.ᜅ = spr\u2091.ᜀ(this.ᜅ, A_0);
	}

	// Token: 0x060052A5 RID: 21157 RVA: 0x0042415C File Offset: 0x0042315C
	public bool ᜋ()
	{
		for (;;)
		{
			ImageFlags flags = (ImageFlags)this.ᜅ.Flags;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if ((flags & ImageFlags.ColorSpaceCmyk) != ImageFlags.ColorSpaceCmyk)
					{
						num = 3;
						continue;
					}
					goto IL_003E;
				case 1:
					if ((flags & ImageFlags.ColorSpaceYcck) == ImageFlags.ColorSpaceYcck)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					goto IL_0091;
				case 2:
					goto IL_008F;
				case 3:
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_003E:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0091:
			return this.ᜅ.PixelFormat == (PixelFormat)8207;
		}
		if (false)
		{
		}
		return true;
		IL_008F:
		goto IL_003E;
	}

	// Token: 0x060052A6 RID: 21158 RVA: 0x0042420C File Offset: 0x0042320C
	private static ColorMap[] ᜀ(sprῤ[] A_0)
	{
		ColorMap[] array;
		for (;;)
		{
			array = new ColorMap[A_0.Length];
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num < A_0.Length)
					{
						array[num] = new ColorMap
						{
							OldColor = A_0[num].ᜀ().ᜈ(),
							NewColor = A_0[num].ᜁ().ᜈ()
						};
						num++;
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 1:
					return array;
				case 2:
					goto IL_002D;
				case 3:
					goto IL_002D;
				}
				break;
				IL_002D:
				num2 = 0;
			}
		}
		return array;
	}

	// Token: 0x060052A7 RID: 21159 RVA: 0x004242D4 File Offset: 0x004232D4
	private static void ᜀ(ImageAttributes A_0, spr\u22DC A_1)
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
		A_0.SetColorKey(A_1.ᜂ().ᜈ(), A_1.ᜁ().ᜈ());
	}

	// Token: 0x060052A8 RID: 21160 RVA: 0x0042432C File Offset: 0x0042332C
	private static ColorMatrix ᜀ(sprᬨ A_0)
	{
		ColorMatrix colorMatrix;
		for (;;)
		{
			colorMatrix = new ColorMatrix();
			int num = 0;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0048;
				case 1:
				{
					if (num >= 5)
					{
						num2 = 7;
						continue;
					}
					int num3 = 0;
					num2 = 4;
					continue;
				}
				case 2:
					num++;
					num2 = 5;
					continue;
				case 3:
				{
					int num3;
					if (num3 >= 5)
					{
						num2 = 2;
						continue;
					}
					colorMatrix[num, num3] = A_0.ᜀ(num, num3);
					num3++;
					num2 = 0;
					continue;
				}
				case 4:
					goto IL_0048;
				case 5:
					goto IL_0089;
				case 6:
					goto IL_0089;
				case 7:
					goto IL_00AD;
				}
				break;
				IL_0048:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				IL_0089:
				num2 = 1;
			}
		}
		IL_00AD:
		if (true)
		{
		}
		return colorMatrix;
	}

	// Token: 0x060052A9 RID: 21161 RVA: 0x00424418 File Offset: 0x00423418
	public void ᜀ(spr\u2010 A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00A4;
			case 2:
				goto IL_0045;
			case 3:
			{
				bool flag;
				if (flag)
				{
					if (true)
					{
					}
					num = 0;
					continue;
				}
				goto IL_00A7;
			}
			}
			if (spr\u2075.ᜀ(this.ᜅ.Width, this.ᜅ.Height))
			{
				num = 2;
			}
			else
			{
				bool flag = A_0.ᜂ() == ImageColorModeCore.BlackAndWhite;
				num = 3;
			}
		}
		IL_0045:
		return;
		IL_00A4:
		Bitmap bitmap = spr\u2091.ᜀ(this.ᜅ, A_0.ᜃ(), A_0.ᜁ());
		this.ᜅ = spr\u2091.ᜀ(bitmap, A_0.ᜂ());
		return;
		IL_00A7:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
		{
			if (false)
			{
			}
			Bitmap bitmap2 = spr\u2091.ᜀ(this.ᜅ, A_0.ᜂ());
			this.ᜅ = spr\u2091.ᜀ(bitmap2, A_0.ᜃ(), A_0.ᜁ());
			return;
		}
		}
	}

	// Token: 0x060052AA RID: 21162 RVA: 0x00424514 File Offset: 0x00423514
	private static Bitmap ᜀ(Bitmap A_0, ImageColorModeCore A_1)
	{
		int num = 17;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 1:
					switch (A_1)
					{
					case ImageColorModeCore.None:
						return A_0;
					case ImageColorModeCore.Grayscale:
						goto IL_00A4;
					case ImageColorModeCore.BlackAndWhite:
						goto IL_004B;
					default:
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_00A2;
				}
				break;
			}
		}
		IL_004B:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00BD:
			throw new InvalidOperationException(PdfNamedAction.b("\uda8eﾐ\uf892ﮔ\uf896\uee98\uf59a붜ﲞ캠쾢쪤햦覨욪슬쮮풰鶲", num));
		default:
		{
			if (false)
			{
			}
			sprᜨ sprᜨ = new sprᜨ();
			sprᜨ.ᜀ(spr\u1ACE.ᜀ());
			sprᜨ.ᜀ(0.5f);
			return spr\u2091.ᜀ(A_0, sprᜨ);
		}
		}
		return A_0;
		IL_00A2:
		goto IL_00BD;
		IL_00A4:
		sprᜨ sprᜨ2 = new sprᜨ();
		sprᜨ2.ᜀ(spr\u1ACE.ᜀ());
		return spr\u2091.ᜀ(A_0, sprᜨ2);
	}

	// Token: 0x060052AB RID: 21163 RVA: 0x004245F4 File Offset: 0x004235F4
	private static Bitmap ᜀ(Bitmap A_0, float A_1, float A_2)
	{
		int num = 3;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007C;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					return A_0;
				case 1:
					num = 2;
					continue;
				case 2:
					if (spr\u2010.ᜁ(A_1))
					{
						num = 0;
						continue;
					}
					goto IL_007C;
				}
				if (!spr\u2010.ᜀ(A_2))
				{
					goto IL_007C;
				}
				num = 1;
				break;
			}
		}
		return A_0;
		IL_007C:
		sprᜨ sprᜨ = new sprᜨ();
		sprᜨ.ᜀ(spr\u1ACE.ᜀ(A_1, A_2));
		return spr\u2091.ᜀ(A_0, sprᜨ);
	}

	// Token: 0x060052AC RID: 21164 RVA: 0x00424698 File Offset: 0x00423698
	private static Bitmap ᜀ(Bitmap A_0, sprᜨ A_1)
	{
		if (true)
		{
		}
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
			ImageAttributes imageAttributes = spr\u2091.ᜀ(A_1);
			bitmap = new Bitmap(A_0.Width, A_0.Height);
			bitmap.SetResolution(A_0.HorizontalResolution, A_0.VerticalResolution);
			Graphics graphics = spr\u205F.ᜀ(bitmap);
			try
			{
				graphics.DrawImage(A_0, new Rectangle(0, 0, A_0.Width, A_0.Height), 0, 0, A_0.Width, A_0.Height, GraphicsUnit.Pixel, imageAttributes);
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
						goto IL_00C5;
					}
					if (graphics == null)
					{
						break;
					}
					num = 1;
				}
				IL_00C5:;
			}
			break;
		}
		}
		A_0.Dispose();
		return bitmap;
	}

	// Token: 0x060052AD RID: 21165 RVA: 0x00424784 File Offset: 0x00423784
	private static ImageAttributes ᜀ(sprᜨ A_0)
	{
		ImageAttributes imageAttributes;
		for (;;)
		{
			imageAttributes = new ImageAttributes();
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return imageAttributes;
				case 1:
					imageAttributes.SetThreshold(A_0.ᜃ());
					num = 3;
					continue;
				case 2:
					if (!A_0.ᜅ().ᜀ())
					{
						num = 4;
						continue;
					}
					goto IL_00FD;
				case 3:
					goto IL_00A5;
				case 4:
					imageAttributes.SetColorMatrix(spr\u2091.ᜀ(A_0.ᜅ()));
					num = 5;
					continue;
				case 5:
					goto IL_00FD;
				case 6:
					if (A_0.ᜀ())
					{
						num = 1;
						continue;
					}
					goto IL_00A5;
				case 7:
					if (A_0.ᜄ() != null)
					{
						num = 11;
						continue;
					}
					return imageAttributes;
				case 8:
					goto IL_0079;
				case 9:
					goto IL_00C6;
				case 10:
					if (A_0.ᜁ().Length > 0)
					{
						num = 9;
						continue;
					}
					goto IL_0079;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C6;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						spr\u2091.ᜀ(imageAttributes, A_0.ᜄ());
						num = 0;
						continue;
					}
					break;
				}
				break;
				IL_0079:
				num = 2;
				continue;
				IL_00A5:
				num = 10;
				continue;
				IL_00C6:
				imageAttributes.SetRemapTable(spr\u2091.ᜀ(A_0.ᜁ()));
				num = 8;
				continue;
				IL_00FD:
				num = 7;
			}
		}
		return imageAttributes;
	}

	// Token: 0x060052AE RID: 21166 RVA: 0x004248F4 File Offset: 0x004238F4
	private static FileFormat ᜀ(ImageFormat A_0)
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return FileFormat.Png;
			case 1:
				if (A_0.Equals(ImageFormat.Wmf))
				{
					num = 2;
					continue;
				}
				num = 11;
				continue;
			case 2:
				return FileFormat.Wmf;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_014B;
				default:
					goto IL_0179;
				}
				break;
			case 4:
				if (A_0.Equals(ImageFormat.Emf))
				{
					num = 9;
					continue;
				}
				num = 1;
				continue;
			case 5:
				if (A_0.Equals(ImageFormat.Tiff))
				{
					num = 8;
					continue;
				}
				return FileFormat.Unknown;
			case 6:
				if (A_0.Equals(ImageFormat.Gif))
				{
					num = 10;
					continue;
				}
				num = 5;
				continue;
			case 8:
				return FileFormat.Tiff;
			case 9:
				return FileFormat.Emf;
			case 10:
				return FileFormat.Gif;
			case 11:
				if (A_0.Equals(ImageFormat.Bmp))
				{
					goto IL_014B;
				}
				num = 6;
				continue;
			case 12:
				return FileFormat.Bmp;
			case 13:
				if (A_0.Equals(ImageFormat.Png))
				{
					num = 0;
					continue;
				}
				num = 4;
				continue;
			}
			if (A_0.Equals(ImageFormat.Jpeg))
			{
				num = 3;
				continue;
			}
			num = 13;
			continue;
			IL_014B:
			if (true)
			{
			}
			num = 12;
		}
		return FileFormat.Gif;
		IL_0179:
		if (false)
		{
		}
		return FileFormat.Jpeg;
	}

	// Token: 0x04003B10 RID: 15120
	private const double ᜀ = 0.0254;

	// Token: 0x04003B11 RID: 15121
	private const int ᜁ = 1;

	// Token: 0x04003B12 RID: 15122
	private const int ᜂ = 2;

	// Token: 0x04003B13 RID: 15123
	private const int ᜃ = 4;

	// Token: 0x04003B14 RID: 15124
	private const int ᜄ = 8207;

	// Token: 0x04003B15 RID: 15125
	private Bitmap ᜅ;

	// Token: 0x04003B16 RID: 15126
	private FileFormat ᜆ;

	// Token: 0x04003B17 RID: 15127
	private bool ᜇ;
}
