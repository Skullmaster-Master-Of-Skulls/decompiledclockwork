using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020007FB RID: 2043
internal class spr\u24D9 : sprᨑ
{
	// Token: 0x06003E64 RID: 15972 RVA: 0x00327DF8 File Offset: 0x00326DF8
	public spr\u24D9(RectangleF A_0)
		: base(A_0)
	{
	}

	// Token: 0x06003E65 RID: 15973 RVA: 0x00327E0C File Offset: 0x00326E0C
	public void ᜂ()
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
		this.ᜀ = null;
		base.ᜄ();
	}

	// Token: 0x06003E66 RID: 15974 RVA: 0x00327E54 File Offset: 0x00326E54
	public new void ᜀ(Region A_0, GdiRegionMode A_1)
	{
		for (;;)
		{
			this.ᜀ(A_1);
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 4;
					continue;
				case 1:
					goto IL_007B;
				case 2:
					goto IL_00E0;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_010F;
					}
					break;
				case 4:
					goto IL_00AE;
				case 5:
					goto IL_0097;
				case 6:
					goto IL_00C7;
				case 7:
					switch (A_1)
					{
					case GdiRegionMode.And:
						this.ᜀ.Intersect(A_0);
						num = 5;
						continue;
					case GdiRegionMode.Or:
						this.ᜀ.Union(A_0);
						num = 2;
						continue;
					case GdiRegionMode.Xor:
						this.ᜀ.Xor(A_0);
						num = 3;
						continue;
					case GdiRegionMode.Diff:
						this.ᜀ.Exclude(A_0);
						if (true)
						{
						}
						num = 1;
						continue;
					case GdiRegionMode.Copy:
						this.ᜀ = A_0.Clone();
						num = 6;
						continue;
					default:
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_007B:
		IL_0097:
		IL_00AE:
		IL_00C7:
		IL_00E0:
		goto IL_0117;
		IL_010F:
		if (false)
		{
		}
		IL_0117:
		base.ᜄ();
	}

	// Token: 0x06003E67 RID: 15975 RVA: 0x00327F80 File Offset: 0x00326F80
	private new void ᜀ(GdiRegionMode A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0079;
			case 1:
				goto IL_0085;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
					goto IL_0059;
				}
				break;
			case 4:
				return;
			}
			if (this.ᜀ != null)
			{
				num = 3;
				continue;
			}
			num = 1;
			continue;
			IL_0085:
			if (true)
			{
			}
			switch (A_0)
			{
			case GdiRegionMode.And:
				goto IL_0036;
			case GdiRegionMode.Or:
			case GdiRegionMode.Xor:
			case GdiRegionMode.Diff:
				this.ᜀ = new Region(this.ᜀ);
				num = 0;
				break;
			case GdiRegionMode.Copy:
				return;
			default:
				num = 4;
				break;
			}
		}
		IL_0036:
		this.ᜀ = new Region();
		return;
		IL_0059:
		if (false)
		{
		}
		return;
		IL_0079:;
	}

	// Token: 0x06003E68 RID: 15976 RVA: 0x00328050 File Offset: 0x00327050
	public new void ᜀ(PointF A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_0068;
			case 2:
				if (this.ᜀ == null)
				{
					num = 1;
					continue;
				}
				goto IL_007D;
			}
			if (A_0.IsEmpty)
			{
				num = 0;
			}
			else
			{
				num = 2;
			}
		}
		return;
		IL_0068:
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_007D:
			this.ᜀ.Translate(A_0.X, A_0.Y);
			base.ᜄ();
			return;
		default:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06003E69 RID: 15977 RVA: 0x003280FC File Offset: 0x003270FC
	public void ᜃ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜁ = this.ᜀ;
				num = 2;
				continue;
			case 2:
				goto IL_0085;
			case 3:
				goto IL_006F;
			}
			if (this.ᜁ == null)
			{
				num = 0;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0091;
				default:
					if (false)
					{
					}
					this.ᜁ.Intersect(this.ᜀ);
					if (true)
					{
					}
					num = 3;
					break;
				}
			}
		}
		IL_006F:
		IL_0085:
		IL_0091:
		this.ᜀ = null;
	}

	// Token: 0x06003E6A RID: 15978 RVA: 0x003281A4 File Offset: 0x003271A4
	public spr\u24D9 ᜁ()
	{
		spr\u24D9 spr_u24D;
		for (;;)
		{
			spr_u24D = new spr\u24D9(this.ᜀ);
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return spr_u24D;
				case 1:
					if (true)
					{
					}
					goto IL_00A8;
				case 2:
					spr_u24D.ᜁ = this.ᜁ.Clone();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A8;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 3:
					if (this.ᜀ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0088;
				case 4:
					if (this.ᜁ != null)
					{
						num = 2;
						continue;
					}
					return spr_u24D;
				case 5:
					goto IL_0088;
				}
				break;
				IL_0088:
				num = 4;
				continue;
				IL_00A8:
				spr_u24D.ᜀ = this.ᜀ.Clone();
				num = 5;
			}
		}
		return spr_u24D;
	}

	// Token: 0x06003E6B RID: 15979 RVA: 0x00328284 File Offset: 0x00327284
	protected override Region ᜀ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0075;
			case 2:
				if (this.ᜀ == null)
				{
					num = 1;
					continue;
				}
				goto IL_0088;
			case 3:
				goto IL_0038;
			}
			if (this.ᜁ == null)
			{
				if (true)
				{
				}
				num = 3;
			}
			else
			{
				num = 2;
			}
		}
		IL_0038:
		return this.ᜀ;
		IL_0075:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_0088:
			Region region = this.ᜁ.Clone();
			region.Intersect(this.ᜀ);
			return region;
		}
		default:
			if (false)
			{
			}
			return this.ᜁ;
		}
	}

	// Token: 0x04002C9A RID: 11418
	private new Region ᜀ;

	// Token: 0x04002C9B RID: 11419
	private Region ᜁ;
}
