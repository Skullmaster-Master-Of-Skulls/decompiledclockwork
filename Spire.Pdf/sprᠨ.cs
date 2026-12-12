using System;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player.MfObjects;

// Token: 0x0200087E RID: 2174
internal class sprᠨ : spr\u1D6A
{
	// Token: 0x060042FC RID: 17148 RVA: 0x0035EB7C File Offset: 0x0035DB7C
	internal sprᠨ()
	{
		this.ᜅ = GdiPenStyle.Solid;
		this.ᜆ = 1f;
		this.ᜀ = spr\u2262.ᜋ;
		this.ᜂ = GdiHatchStyle.Horizontal;
		this.ᜄ = sprᠨ.PenType.Solid;
	}

	// Token: 0x060042FD RID: 17149 RVA: 0x0035EBBC File Offset: 0x0035DBBC
	internal void ᜀ(GdiPenStyle A_0)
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
		this.ᜅ = A_0;
		this.ᜀ();
	}

	// Token: 0x060042FE RID: 17150 RVA: 0x0035EC04 File Offset: 0x0035DC04
	internal void ᜁ(spr\u2262 A_0)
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

	// Token: 0x060042FF RID: 17151 RVA: 0x0035EC48 File Offset: 0x0035DC48
	MfGdiObjectType spr\u1D6A.ᜂ()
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
		return MfGdiObjectType.Pen;
	}

	// Token: 0x06004300 RID: 17152 RVA: 0x0035EC84 File Offset: 0x0035DC84
	public int ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x06004301 RID: 17153 RVA: 0x0035ECC8 File Offset: 0x0035DCC8
	public void ᜀ(int A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004302 RID: 17154 RVA: 0x0035ED0C File Offset: 0x0035DD0C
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
		this.ᜅ = (GdiPenStyle)A_0.ReadInt16();
		this.ᜆ = (float)Math.Max(A_0.ReadInt16(), 1);
		A_0.ReadInt16();
		this.ᜀ = A_0.ᜉ();
		this.ᜀ();
	}

	// Token: 0x06004303 RID: 17155 RVA: 0x0035ED80 File Offset: 0x0035DD80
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
		this.ᜁ = A_0.ReadInt32();
		this.ᜅ = (GdiPenStyle)A_0.ReadInt32();
		this.ᜆ = (float)Math.Max(A_0.ReadInt32(), 1);
		A_0.ReadInt32();
		this.ᜀ = A_0.ᜁ();
		this.ᜀ();
	}

	// Token: 0x06004304 RID: 17156 RVA: 0x0035EE00 File Offset: 0x0035DE00
	internal void ᜀ(sprὯ A_0)
	{
		for (;;)
		{
			this.ᜁ = A_0.ReadInt32();
			A_0.ReadInt32();
			int num = A_0.ReadInt32();
			A_0.ReadInt32();
			int num2 = A_0.ReadInt32();
			this.ᜅ = (GdiPenStyle)A_0.ReadUInt32();
			this.ᜆ = (float)Math.Max(A_0.ReadInt32(), 1);
			GdiBrushStyle gdiBrushStyle = (GdiBrushStyle)A_0.ReadUInt32();
			int num3 = 7;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if ((gdiBrushStyle & GdiBrushStyle.Hatched) == GdiBrushStyle.Hatched)
					{
						num3 = 4;
						continue;
					}
					goto IL_017A;
				case 1:
					this.ᜄ = sprᠨ.PenType.Brushed;
					A_0.ReadInt32();
					this.ᜃ = spr\u2075.ᜀ(A_0, num, num2);
					num3 = 11;
					continue;
				case 2:
					if (true)
					{
					}
					if (gdiBrushStyle == GdiBrushStyle.Hatched)
					{
						num3 = 9;
						continue;
					}
					A_0.ReadInt32();
					num3 = 3;
					continue;
				case 3:
					goto IL_00BB;
				case 4:
					this.ᜄ = sprᠨ.PenType.Hatched;
					num3 = 8;
					continue;
				case 5:
					if (gdiBrushStyle == GdiBrushStyle.DibPatternPt)
					{
						num3 = 1;
						continue;
					}
					goto IL_01B7;
				case 6:
					goto IL_00FF;
				case 7:
					if (gdiBrushStyle != GdiBrushStyle.Solid)
					{
						num3 = 10;
						continue;
					}
					goto IL_00E8;
				case 8:
					goto IL_017A;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FF;
					default:
						if (false)
						{
						}
						goto IL_00E8;
					}
					break;
				case 10:
					num3 = 2;
					continue;
				case 11:
					goto IL_0128;
				}
				break;
				IL_00BB:
				this.ᜂ = (GdiHatchStyle)A_0.ReadInt32();
				num3 = 0;
				continue;
				IL_00FF:
				goto IL_00BB;
				IL_00E8:
				this.ᜀ = A_0.ᜁ();
				num3 = 6;
				continue;
				IL_017A:
				A_0.ᜀ();
				num3 = 5;
			}
		}
		IL_0128:
		IL_01B7:
		this.ᜀ();
	}

	// Token: 0x06004305 RID: 17157 RVA: 0x0035EFCC File Offset: 0x0035DFCC
	internal spr\u23F1 ᜀ(spr\u2262 A_0)
	{
		spr\u23F1 spr_u23F;
		for (;;)
		{
			spr_u23F = null;
			sprᠨ.PenType penType = this.ᜄ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					sprᤕ sprᤕ;
					for (;;)
					{
						switch (penType)
						{
						case sprᠨ.PenType.None:
							return spr_u23F;
						case sprᠨ.PenType.Solid:
							goto IL_00E0;
						case sprᠨ.PenType.Hatched:
							sprᤕ = new spr᮷((HatchStyle)this.ᜂ, this.ᜀ, A_0);
							spr_u23F = new spr\u23F1(sprᤕ, this.ᜆ);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_00C0;
							}
							break;
						case sprᠨ.PenType.Brushed:
							goto IL_0063;
						}
						break;
					}
					if (true)
					{
					}
					num = 1;
					continue;
					IL_0063:
					sprᤕ = new spr\u1BE7(this.ᜃ, WrapMode.Tile);
					spr_u23F = new spr\u23F1(sprᤕ, this.ᜆ);
					num = 5;
					continue;
					IL_00C0:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				case 1:
					num = 2;
					continue;
				case 2:
					goto IL_00E0;
				case 3:
					goto IL_00D1;
				case 4:
					goto IL_00FD;
				case 5:
					goto IL_0088;
				}
				break;
				IL_00E0:
				spr_u23F = new spr\u23F1(this.ᜀ, this.ᜆ);
				num = 4;
			}
		}
		IL_0088:
		IL_00D1:
		IL_00FD:
		sprᠨ.ᜂ(spr_u23F, this.ᜅ & GdiPenStyle.StyleMask);
		sprᠨ.ᜁ(spr_u23F, this.ᜅ & GdiPenStyle.EndCapMask);
		sprᠨ.ᜀ(spr_u23F, this.ᜅ & GdiPenStyle.JoinMask);
		return spr_u23F;
	}

	// Token: 0x06004306 RID: 17158 RVA: 0x0035F110 File Offset: 0x0035E110
	private void ᜀ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0041;
			case 1:
				this.ᜄ = sprᠨ.PenType.None;
				num = 0;
				continue;
			}
			if ((this.ᜅ & GdiPenStyle.StyleMask) != GdiPenStyle.Null)
			{
				return;
			}
			num = 1;
		}
		IL_0041:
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
			break;
		}
	}

	// Token: 0x06004307 RID: 17159 RVA: 0x0035F190 File Offset: 0x0035E190
	private static void ᜂ(spr\u23F1 A_0, GdiPenStyle A_1)
	{
		if (true)
		{
		}
		switch (A_1)
		{
		case GdiPenStyle.Solid:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				A_0.ᜀ(DashStyle.Solid);
				return;
			}
			break;
		case GdiPenStyle.Dash:
			A_0.ᜀ(DashStyle.Dash);
			return;
		case GdiPenStyle.Dot:
			A_0.ᜀ(DashStyle.Dot);
			return;
		case GdiPenStyle.DashDot:
			A_0.ᜀ(DashStyle.DashDot);
			return;
		case GdiPenStyle.DashDotDot:
			break;
		default:
			return;
		}
		A_0.ᜀ(DashStyle.DashDotDot);
	}

	// Token: 0x06004308 RID: 17160 RVA: 0x0035F214 File Offset: 0x0035E214
	private static void ᜁ(spr\u23F1 A_0, GdiPenStyle A_1)
	{
		int num = 9;
		LineCap lineCap;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 != GdiPenStyle.Solid)
					{
						num2 = 9;
						continue;
					}
					lineCap = LineCap.Round;
					num2 = 7;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0051;
					default:
						goto IL_0102;
					}
					break;
				case 2:
					if (A_1 != GdiPenStyle.EndCapFlat)
					{
						num2 = 4;
						continue;
					}
					lineCap = LineCap.Flat;
					num2 = 3;
					continue;
				case 3:
					goto IL_00DF;
				case 4:
					num2 = 1;
					continue;
				case 5:
					goto IL_005B;
				case 6:
					num2 = 2;
					continue;
				case 7:
					goto IL_007C;
				case 8:
					if (A_1 != GdiPenStyle.EndCapSquare)
					{
						num2 = 6;
						continue;
					}
					goto IL_0051;
				case 9:
					num2 = 8;
					continue;
				}
				break;
				IL_0051:
				lineCap = LineCap.Square;
				num2 = 5;
			}
		}
		IL_005B:
		if (true)
		{
		}
		IL_007C:
		IL_00DF:
		goto IL_010A;
		IL_0102:
		if (false)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("튆\ue788\ue08a\ue38c\ue08e\ue690ﶒ떔\ue796ﲘ\uf59a붜爵쾠잢薤쒦좨\udbaa趬\udcae얰쪲\ud9b4튶鞸", num));
		IL_010A:
		A_0.ᜀ(lineCap);
		A_0.ᜁ(lineCap);
	}

	// Token: 0x06004309 RID: 17161 RVA: 0x0035F33C File Offset: 0x0035E33C
	private static void ᜀ(spr\u23F1 A_0, GdiPenStyle A_1)
	{
		int num = 13;
		for (;;)
		{
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 != GdiPenStyle.JoinBevel)
					{
						goto IL_008B;
					}
					goto IL_0069;
				case 1:
					goto IL_0079;
				case 2:
					num2 = 1;
					continue;
				case 3:
					num2 = 4;
					continue;
				case 4:
					if (A_1 != GdiPenStyle.JoinMiter)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A2;
				case 5:
					num2 = 0;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008B;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (A_1 != GdiPenStyle.Solid)
						{
							num2 = 5;
							continue;
						}
						goto IL_00CA;
					}
					break;
				}
				break;
				IL_008B:
				num2 = 3;
			}
		}
		IL_0069:
		A_0.ᜀ(LineJoin.Bevel);
		return;
		IL_0079:
		throw new InvalidOperationException(PdfNamedAction.b("\ude8a\ue38c\ue48eﾐﲒ\ue294練릘\ueb9a\uf89c\uf19e膠즢쪤캦잨讪\udeac\udbae좰\udfb2킴馶", num));
		IL_00A2:
		A_0.ᜀ(LineJoin.Miter);
		return;
		IL_00CA:
		A_0.ᜀ(LineJoin.Round);
	}

	// Token: 0x0400308E RID: 12430
	private spr\u2262 ᜀ;

	// Token: 0x0400308F RID: 12431
	private int ᜁ;

	// Token: 0x04003090 RID: 12432
	private GdiHatchStyle ᜂ;

	// Token: 0x04003091 RID: 12433
	private byte[] ᜃ;

	// Token: 0x04003092 RID: 12434
	private sprᠨ.PenType ᜄ;

	// Token: 0x04003093 RID: 12435
	private GdiPenStyle ᜅ;

	// Token: 0x04003094 RID: 12436
	private float ᜆ;

	// Token: 0x0200087F RID: 2175
	private enum PenType
	{
		// Token: 0x04003096 RID: 12438
		None,
		// Token: 0x04003097 RID: 12439
		Solid,
		// Token: 0x04003098 RID: 12440
		Hatched,
		// Token: 0x04003099 RID: 12441
		Brushed
	}
}
