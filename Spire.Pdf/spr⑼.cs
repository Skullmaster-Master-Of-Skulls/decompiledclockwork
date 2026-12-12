using System;
using System.IO;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x020007C0 RID: 1984
internal class spr\u247C : sprᣱ
{
	// Token: 0x06003CFD RID: 15613 RVA: 0x0031EF80 File Offset: 0x0031DF80
	public spr\u247C(spr\u1A55 A_0)
	{
		this.ᜁ = A_0;
		this.ᜃ = new byte[4096];
	}

	// Token: 0x06003CFE RID: 15614 RVA: 0x0031EFAC File Offset: 0x0031DFAC
	public void ᜀ(Stream A_0)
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
		this.ᜂ = A_0;
		this.ᜂ.Seek(0L, SeekOrigin.Begin);
		base.ᜁ(null, 0);
	}

	// Token: 0x06003CFF RID: 15615 RVA: 0x0031F008 File Offset: 0x0031E008
	public override void ᜀ()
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
		this.ᜄ = true;
	}

	// Token: 0x06003D00 RID: 15616 RVA: 0x0031F04C File Offset: 0x0031E04C
	public override bool ᜁ()
	{
		int num;
		for (;;)
		{
			num = this.ᜂ.Read(this.ᜃ, 0, 4096);
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_INPUT_EMPTY);
					goto IL_00B0;
				case 2:
					if (true)
					{
					}
					if (this.ᜄ)
					{
						num2 = 1;
						continue;
					}
					goto IL_006D;
				case 3:
					goto IL_00A1;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B0;
					default:
						if (false)
						{
						}
						if (num <= 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_00EF;
					}
					break;
				case 5:
					goto IL_006D;
				}
				break;
				IL_006D:
				this.ᜁ.ᜁ(J_MESSAGE_CODE.JWRN_JPEG_EOF);
				this.ᜃ[0] = byte.MaxValue;
				this.ᜃ[1] = 217;
				num = 2;
				num2 = 3;
				continue;
				IL_00B0:
				num2 = 5;
			}
		}
		IL_00A1:
		IL_00EF:
		base.ᜁ(this.ᜃ, num);
		this.ᜄ = false;
		return true;
	}

	// Token: 0x04002BEF RID: 11247
	private new const int ᜀ = 4096;

	// Token: 0x04002BF0 RID: 11248
	private new spr\u1A55 ᜁ;

	// Token: 0x04002BF1 RID: 11249
	private new Stream ᜂ;

	// Token: 0x04002BF2 RID: 11250
	private new byte[] ᜃ;

	// Token: 0x04002BF3 RID: 11251
	private bool ᜄ;
}
