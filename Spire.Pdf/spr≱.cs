using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.General.Paper.Drawing.Images;

// Token: 0x0200088E RID: 2190
internal class spr\u2271 : IDisposable
{
	// Token: 0x0600437E RID: 17278 RVA: 0x00362928 File Offset: 0x00361928
	static spr\u2271()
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
		spr\u2271.ᜀ = new Hashtable();
		spr\u2271.ᜀ.Add(TiffCompressionCore.None, EncoderValue.CompressionNone);
		spr\u2271.ᜀ.Add(TiffCompressionCore.Rle, EncoderValue.CompressionRle);
		spr\u2271.ᜀ.Add(TiffCompressionCore.Lzw, EncoderValue.CompressionLZW);
		spr\u2271.ᜀ.Add(TiffCompressionCore.Ccitt3, EncoderValue.CompressionCCITT3);
		spr\u2271.ᜀ.Add(TiffCompressionCore.Ccitt4, EncoderValue.CompressionCCITT4);
	}

	// Token: 0x0600437F RID: 17279 RVA: 0x003629DC File Offset: 0x003619DC
	public void ᜀ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0064:
			this.ᜃ.Dispose();
			this.ᜃ = null;
			num = 2;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		for (;;)
		{
			IL_0030:
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				num = 1;
				continue;
			case 1:
				if (this.ᜃ != null)
				{
					num = 4;
					continue;
				}
				goto IL_009A;
			case 2:
				goto IL_007E;
			case 4:
				goto IL_0098;
			}
			if (!this.ᜄ)
			{
				break;
			}
			num = 0;
		}
		IL_007E:
		goto IL_009A;
		IL_0098:
		goto IL_0064;
		IL_009A:
		GC.SuppressFinalize(this);
		return;
		IL_0020:
		if (false)
		{
		}
		num = 3;
		goto IL_0030;
	}

	// Token: 0x06004380 RID: 17280 RVA: 0x00362A8C File Offset: 0x00361A8C
	public void ᜀ(Bitmap A_0, Stream A_1, TiffCompressionCore A_2, bool A_3)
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
		this.ᜁ = A_2;
		this.ᜃ = spr\u2271.ᜀ(A_0, A_2);
		ImageCodecInfo imageCodecInfo = sprᵱ.ᜀ(ImageFormat.Tiff);
		this.ᜂ = spr\u2271.ᜀ(A_2, A_3);
		this.ᜃ.Save(A_1, imageCodecInfo, this.ᜂ);
		this.ᜄ = this.ᜃ != A_0;
	}

	// Token: 0x06004381 RID: 17281 RVA: 0x00362B1C File Offset: 0x00361B1C
	public void ᜀ(spr\u2091 A_0)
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
		Bitmap bitmap = spr\u2271.ᜀ(A_0.ᜊ(), this.ᜁ);
		this.ᜂ.Param[0] = new EncoderParameter(this.ᜂ.Param[0].Encoder, 23L);
		this.ᜃ.SaveAdd(bitmap, this.ᜂ);
	}

	// Token: 0x06004382 RID: 17282 RVA: 0x00362BA4 File Offset: 0x00361BA4
	public void ᜁ()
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
		this.ᜂ.Param[0] = new EncoderParameter(this.ᜂ.Param[0].Encoder, 20L);
		this.ᜃ.SaveAdd(this.ᜂ);
	}

	// Token: 0x06004383 RID: 17283 RVA: 0x00362C18 File Offset: 0x00361C18
	private static Bitmap ᜀ(Bitmap A_0, TiffCompressionCore A_1)
	{
		for (;;)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return A_0;
				case 1:
					if (spr\u1DA1.ᜈ())
					{
						return A_0;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B8;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 2:
					return A_0;
				case 3:
					if (true)
					{
					}
					num = 7;
					continue;
				case 4:
					switch (A_1)
					{
					case TiffCompressionCore.Ccitt3:
					case TiffCompressionCore.Ccitt4:
						num = 1;
						continue;
					default:
						num = 5;
						continue;
					}
					break;
				case 5:
					num = 2;
					continue;
				case 6:
					goto IL_00B8;
				case 7:
					if (A_0.PixelFormat != PixelFormat.Format1bppIndexed)
					{
						num = 6;
						continue;
					}
					return A_0;
				}
				break;
				IL_00B8:
				A_0 = new spr\u1A76().ᜂ(A_0);
				num = 0;
			}
		}
		return A_0;
	}

	// Token: 0x06004384 RID: 17284 RVA: 0x00362D04 File Offset: 0x00361D04
	private static EncoderParameters ᜀ(TiffCompressionCore A_0, bool A_1)
	{
		EncoderParameter encoderParameter;
		for (;;)
		{
			encoderParameter = new EncoderParameter(Encoder.Compression, (long)spr\u2271.ᜀ(A_0));
			if (A_1)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0066;
			}
		}
		if (true)
		{
		}
		EncoderParameters encoderParameters = new EncoderParameters(2);
		encoderParameters.Param[0] = new EncoderParameter(Encoder.SaveFlag, 18L);
		encoderParameters.Param[1] = encoderParameter;
		return encoderParameters;
		IL_0066:
		if (false)
		{
		}
		EncoderParameters encoderParameters2 = new EncoderParameters();
		encoderParameters2.Param[0] = encoderParameter;
		return encoderParameters2;
	}

	// Token: 0x06004385 RID: 17285 RVA: 0x00362D90 File Offset: 0x00361D90
	private static EncoderValue ᜀ(TiffCompressionCore A_0)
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
		return (EncoderValue)spr\u2271.ᜀ[A_0];
	}

	// Token: 0x040030BB RID: 12475
	private static readonly Hashtable ᜀ;

	// Token: 0x040030BC RID: 12476
	private TiffCompressionCore ᜁ;

	// Token: 0x040030BD RID: 12477
	private EncoderParameters ᜂ;

	// Token: 0x040030BE RID: 12478
	private Image ᜃ;

	// Token: 0x040030BF RID: 12479
	private bool ᜄ;
}
