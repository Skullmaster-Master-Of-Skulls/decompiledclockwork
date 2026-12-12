using System;
using System.Drawing.Drawing2D;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player.MfObjects;

// Token: 0x020006F6 RID: 1782
internal class spr\u1BAD : spr\u1D6A
{
	// Token: 0x0600345F RID: 13407 RVA: 0x002AEDB8 File Offset: 0x002ADDB8
	internal spr\u1BAD()
	{
		this.ᜆ = GdiBrushStyle.Solid;
		this.ᜂ = spr\u2262.ឌ;
		this.ᜀ = spr\u2262.ទ;
		this.ᜄ = GdiHatchStyle.Horizontal;
	}

	// Token: 0x06003460 RID: 13408 RVA: 0x002AEDF0 File Offset: 0x002ADDF0
	internal GdiBrushStyle ᜅ()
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

	// Token: 0x06003461 RID: 13409 RVA: 0x002AEE34 File Offset: 0x002ADE34
	internal void ᜀ(GdiBrushStyle A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06003462 RID: 13410 RVA: 0x002AEE78 File Offset: 0x002ADE78
	internal spr\u2262 ᜀ()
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
		return this.ᜂ;
	}

	// Token: 0x06003463 RID: 13411 RVA: 0x002AEEBC File Offset: 0x002ADEBC
	internal void ᜁ(spr\u2262 A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06003464 RID: 13412 RVA: 0x002AEF00 File Offset: 0x002ADF00
	internal spr\u2262 ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x06003465 RID: 13413 RVA: 0x002AEF44 File Offset: 0x002ADF44
	internal void ᜀ(spr\u2262 A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06003466 RID: 13414 RVA: 0x002AEF88 File Offset: 0x002ADF88
	internal GdiHatchStyle ᜄ()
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
		return this.ᜄ;
	}

	// Token: 0x06003467 RID: 13415 RVA: 0x002AEFCC File Offset: 0x002ADFCC
	internal void ᜀ(GdiHatchStyle A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06003468 RID: 13416 RVA: 0x002AF010 File Offset: 0x002AE010
	MfGdiObjectType spr\u1D6A.ᜂ()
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
		return MfGdiObjectType.Brush;
	}

	// Token: 0x06003469 RID: 13417 RVA: 0x002AF04C File Offset: 0x002AE04C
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
		return this.ᜃ;
	}

	// Token: 0x0600346A RID: 13418 RVA: 0x002AF090 File Offset: 0x002AE090
	public void ᜀ(int A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x0600346B RID: 13419 RVA: 0x002AF0D4 File Offset: 0x002AE0D4
	internal void ᜂ(spr\u1B34 A_0)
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
		this.ᜆ = (GdiBrushStyle)A_0.ReadInt16();
		this.ᜂ = A_0.ᜉ();
		this.ᜄ = (GdiHatchStyle)A_0.ReadInt16();
	}

	// Token: 0x0600346C RID: 13420 RVA: 0x002AF134 File Offset: 0x002AE134
	internal void ᜀ(spr\u1B34 A_0)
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
		this.ᜆ = GdiBrushStyle.Textured;
		this.ᜇ = WrapMode.Tile;
		this.ᜅ = A_0.ReadBytes((int)A_0.BaseStream.Length);
	}

	// Token: 0x0600346D RID: 13421 RVA: 0x002AF19C File Offset: 0x002AE19C
	internal void ᜁ(spr\u1B34 A_0)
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
		this.ᜆ = GdiBrushStyle.Textured;
		this.ᜇ = WrapMode.Tile;
		int num = (int)(A_0.BaseStream.Length - A_0.BaseStream.Position);
		this.ᜅ = spr\u2075.ᜀ(A_0, num);
	}

	// Token: 0x0600346E RID: 13422 RVA: 0x002AF210 File Offset: 0x002AE210
	internal void ᜁ(sprὯ A_0)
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
		this.ᜃ = A_0.ReadInt32();
		this.ᜆ = (GdiBrushStyle)A_0.ReadUInt32();
		this.ᜂ = A_0.ᜁ();
		this.ᜄ = (GdiHatchStyle)A_0.ReadInt32();
	}

	// Token: 0x0600346F RID: 13423 RVA: 0x002AF27C File Offset: 0x002AE27C
	internal void ᜀ(sprὯ A_0)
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
		int num = (int)A_0.BaseStream.Position - 8;
		this.ᜃ = A_0.ReadInt32();
		this.ᜆ = GdiBrushStyle.Textured;
		this.ᜇ = WrapMode.Tile;
		A_0.ReadInt32();
		int num2 = A_0.ReadInt32();
		int num3 = A_0.ReadInt32();
		A_0.ReadInt32();
		int num4 = A_0.ReadInt32();
		A_0.BaseStream.Position = (long)(num + num2);
		this.ᜅ = spr\u2075.ᜀ(A_0, num3, num4);
	}

	// Token: 0x06003470 RID: 13424 RVA: 0x002AF324 File Offset: 0x002AE324
	internal void ᜀ(sprὯ A_0, spr\u2262 A_1, spr\u2262 A_2)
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
			int num = (int)A_0.BaseStream.Position - 8;
			this.ᜃ = A_0.ReadInt32();
			A_0.ReadInt32();
			int num2 = A_0.ReadInt32();
			A_0.ReadInt32();
			int num3 = A_0.ReadInt32();
			int num4 = A_0.ReadInt32();
			A_0.BaseStream.Position = (long)(num + num2);
			sprᡅ sprᡅ = new sprᡅ();
			sprᡅ.ᜀ(A_0);
			if (sprᡅ.ᜁ == 1)
			{
				spr\u2262[] array = new spr\u2262[] { A_1, A_2 };
				this.ᜆ = GdiBrushStyle.Textured;
				this.ᜇ = WrapMode.Tile;
				A_0.BaseStream.Position = (long)(num + num3);
				this.ᜅ = spr\u2075.ᜀ(sprᡅ, array, A_0, num4);
				return;
			}
			break;
		}
		}
		if (true)
		{
		}
	}

	// Token: 0x06003471 RID: 13425 RVA: 0x002AF410 File Offset: 0x002AE410
	internal sprᤕ ᜀ(spr\u25FD A_0)
	{
		for (;;)
		{
			IL_0028:
			GdiBrushStyle gdiBrushStyle = this.ᜆ;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 6;
					continue;
				case 1:
					goto IL_0117;
				case 2:
					goto IL_0142;
				case 3:
					switch (gdiBrushStyle)
					{
					case GdiBrushStyle.Solid:
						this.ᜁ = new spr\u253E(this.ᜂ);
						num = 2;
						continue;
					case GdiBrushStyle.Null:
						goto IL_00A4;
					case GdiBrushStyle.Hatched:
						this.ᜁ = new spr᮷((HatchStyle)this.ᜄ, this.ᜂ, this.ᜀ);
						if (true)
						{
						}
						num = 5;
						continue;
					case GdiBrushStyle.Pattern:
					case GdiBrushStyle.Indexed:
					case GdiBrushStyle.DibPattern:
					case GdiBrushStyle.DibPatternPt:
					case GdiBrushStyle.Pattern8x8:
					case GdiBrushStyle.DibPattern8x8:
					case GdiBrushStyle.MonoPattern:
						goto IL_0144;
					default:
						num = 7;
						continue;
					}
					break;
				case 4:
				{
					if (gdiBrushStyle != GdiBrushStyle.Textured)
					{
						num = 0;
						continue;
					}
					spr\u1BE7 spr_u1BE = new spr\u1BE7(this.ᜅ, this.ᜇ);
					spr_u1BE.ᜀ(A_0);
					this.ᜁ = spr_u1BE;
					num = 1;
					continue;
				}
				case 5:
					goto IL_009F;
				case 6:
					goto IL_0124;
				case 7:
					num = 4;
					continue;
				}
				goto IL_0028;
			}
			IL_00A4:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			goto Block_2;
		}
		IL_009F:
		goto IL_0144;
		Block_2:
		if (false)
		{
		}
		return null;
		IL_0117:
		IL_0124:
		IL_0142:
		IL_0144:
		return this.ᜁ;
	}

	// Token: 0x040028A5 RID: 10405
	private spr\u2262 ᜀ;

	// Token: 0x040028A6 RID: 10406
	private sprᤕ ᜁ;

	// Token: 0x040028A7 RID: 10407
	private spr\u2262 ᜂ;

	// Token: 0x040028A8 RID: 10408
	private int ᜃ;

	// Token: 0x040028A9 RID: 10409
	private GdiHatchStyle ᜄ;

	// Token: 0x040028AA RID: 10410
	private byte[] ᜅ;

	// Token: 0x040028AB RID: 10411
	private GdiBrushStyle ᜆ;

	// Token: 0x040028AC RID: 10412
	private WrapMode ᜇ;
}
