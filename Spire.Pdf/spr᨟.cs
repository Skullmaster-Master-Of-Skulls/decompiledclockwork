using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000551 RID: 1361
internal abstract class spr\u1A1F
{
	// Token: 0x06002527 RID: 9511 RVA: 0x001CA7F4 File Offset: 0x001C97F4
	protected spr\u1A1F()
	{
		this.ᜄ = default(PointF);
		this.ᜂ = default(PointF);
		this.ᜅ = new spr\u25FD();
	}

	// Token: 0x06002528 RID: 9512 RVA: 0x001CA82C File Offset: 0x001C982C
	public spr\u25FD ᜉ()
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
		spr\u25FD spr_u25FD = this.ᜇ();
		spr_u25FD.ᜀ(this.ᜅ, MatrixOrder.Prepend);
		return spr_u25FD;
	}

	// Token: 0x06002529 RID: 9513 RVA: 0x001CA87C File Offset: 0x001C987C
	public spr\u1A1F ᜈ()
	{
		spr\u1A1F spr_u1A1F;
		for (;;)
		{
			spr_u1A1F = (spr\u1A1F)base.MemberwiseClone();
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (spr\u25FD.ᜀ(this.ᜅ, null))
					{
						num = 2;
						continue;
					}
					return spr_u1A1F;
				case 1:
					return spr_u1A1F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						spr_u1A1F.ᜅ = this.ᜅ.ᜎ();
						break;
					}
					num = 1;
					continue;
				}
				break;
			}
		}
		return spr_u1A1F;
	}

	// Token: 0x0600252A RID: 9514 RVA: 0x001CA918 File Offset: 0x001C9918
	public virtual void ᜀ(GdiMapMode A_0)
	{
		int num = 8;
		int num2 = 4;
		for (;;)
		{
			GdiMapMode gdiMapMode;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				num2 = 3;
				continue;
			case 1:
				return;
			case 2:
				switch (gdiMapMode)
				{
				case GdiMapMode.Text:
					goto IL_0105;
				case GdiMapMode.LoMetric:
					goto IL_00E2;
				case GdiMapMode.HiMetric:
					goto IL_0047;
				case GdiMapMode.LoEnglish:
					goto IL_00FE;
				case GdiMapMode.HiEnglish:
					goto IL_0040;
				case GdiMapMode.Twips:
					goto IL_00AB;
				case GdiMapMode.Isotropic:
					goto IL_00A3;
				case GdiMapMode.Anisotropic:
					return;
				}
				goto IL_008C;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008C;
				default:
					goto IL_00C8;
				}
				break;
			}
			if (this.ᜀ == A_0)
			{
				num2 = 1;
				continue;
			}
			this.ᜀ = A_0;
			gdiMapMode = this.ᜀ;
			num2 = 2;
			continue;
			IL_008C:
			num2 = 0;
		}
		return;
		IL_0040:
		this.ᜀ();
		return;
		IL_0047:
		this.ᜅ();
		return;
		IL_00A3:
		this.ᜁ();
		return;
		IL_00AB:
		this.ᜂ();
		return;
		IL_00C8:
		if (false)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("펅\ue687\uef89\uf48bﺍ\uf58f\uf191\ue093\uf395ﲗ몙\uf19bﾝ킟芡즣즥첧쾩芫", num));
		IL_00E2:
		this.ᜁ();
		return;
		IL_00FE:
		this.ᜃ();
		return;
		IL_0105:
		this.ᜄ();
	}

	// Token: 0x0600252B RID: 9515
	protected abstract void ᜂ();

	// Token: 0x0600252C RID: 9516
	protected abstract void ᜀ();

	// Token: 0x0600252D RID: 9517
	protected abstract void ᜃ();

	// Token: 0x0600252E RID: 9518
	protected abstract void ᜅ();

	// Token: 0x0600252F RID: 9519
	protected abstract void ᜁ();

	// Token: 0x06002530 RID: 9520
	protected abstract void ᜄ();

	// Token: 0x06002531 RID: 9521
	public abstract void ᜁ(SizeF A_0);

	// Token: 0x06002532 RID: 9522
	public abstract void ᜀ(SizeF A_0);

	// Token: 0x06002533 RID: 9523
	public abstract void ᜀ(PointF A_0);

	// Token: 0x06002534 RID: 9524
	public abstract void ᜁ(PointF A_0);

	// Token: 0x06002535 RID: 9525 RVA: 0x001CAA34 File Offset: 0x001C9A34
	public virtual void ᜄ(SizeF A_0)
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
		this.ᜀ(spr\u1CC6.ᜀ(this.ᜄ, A_0));
	}

	// Token: 0x06002536 RID: 9526 RVA: 0x001CAA84 File Offset: 0x001C9A84
	public virtual void ᜅ(SizeF A_0)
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
		this.ᜁ(spr\u1CC6.ᜀ(this.ᜂ, A_0));
	}

	// Token: 0x06002537 RID: 9527 RVA: 0x001CAAD4 File Offset: 0x001C9AD4
	public virtual void ᜂ(spr\u2050 A_0)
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
		this.ᜁ(A_0.ᜀ(this.ᜃ));
	}

	// Token: 0x06002538 RID: 9528 RVA: 0x001CAB24 File Offset: 0x001C9B24
	public virtual void ᜀ(spr\u2050 A_0)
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
		this.ᜀ(A_0.ᜀ(this.ᜁ));
	}

	// Token: 0x06002539 RID: 9529 RVA: 0x001CAB74 File Offset: 0x001C9B74
	public void ᜀ(spr\u25FD A_0, GdiTransformMode A_1)
	{
		switch (A_1)
		{
		case GdiTransformMode.Identity:
			if (true)
			{
			}
			this.ᜅ = new spr\u25FD();
			return;
		case GdiTransformMode.LeftMultiply:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				this.ᜅ.ᜀ(A_0, MatrixOrder.Prepend);
				return;
			}
			break;
		case GdiTransformMode.RightMultiply:
			break;
		case GdiTransformMode.Set:
			this.ᜅ = A_0;
			return;
		default:
			return;
		}
		this.ᜅ.ᜀ(A_0, MatrixOrder.Append);
	}

	// Token: 0x0600253A RID: 9530 RVA: 0x001CABFC File Offset: 0x001C9BFC
	public RectangleF ᜀ(RectangleF A_0)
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
		return this.ᜉ().ᜀ(A_0);
	}

	// Token: 0x0600253B RID: 9531 RVA: 0x001CAC44 File Offset: 0x001C9C44
	public void ᜀ(PointF[] A_0)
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
		this.ᜉ().ᜀ(A_0);
	}

	// Token: 0x0600253C RID: 9532 RVA: 0x001CAC8C File Offset: 0x001C9C8C
	public PointF ᜂ(PointF A_0)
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
		return this.ᜉ().ᜀ(A_0);
	}

	// Token: 0x0600253D RID: 9533 RVA: 0x001CACD4 File Offset: 0x001C9CD4
	private spr\u25FD ᜇ()
	{
		float num3;
		for (;;)
		{
			this.ᜆ();
			int num = 1;
			for (;;)
			{
				float num2;
				switch (num)
				{
				case 0:
					if (this.ᜃ.Height != 0f)
					{
						num = 2;
						continue;
					}
					num = 6;
					continue;
				case 1:
					if (this.ᜃ.Width != 0f)
					{
						num = 4;
						continue;
					}
					num = 3;
					continue;
				case 2:
					if (true)
					{
					}
					num = 7;
					continue;
				case 3:
					goto IL_00B7;
				case 4:
					num = 5;
					continue;
				case 5:
					num2 = this.ᜁ.Width / this.ᜃ.Width;
					goto IL_00EC;
				case 6:
					goto IL_00A5;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B7;
					default:
						goto IL_0078;
					}
					break;
				}
				break;
				IL_00EC:
				num3 = num2;
				num = 0;
				continue;
				IL_00B7:
				num2 = 0f;
				goto IL_00EC;
			}
		}
		IL_0078:
		if (false)
		{
		}
		float num4 = this.ᜁ.Height / this.ᜃ.Height;
		goto IL_011A;
		IL_00A5:
		num4 = 0f;
		IL_011A:
		float num5 = num4;
		spr\u25FD spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜀ(-this.ᜄ.X, -this.ᜄ.Y, MatrixOrder.Append);
		spr_u25FD.ᜁ(num3, num5, MatrixOrder.Append);
		spr_u25FD.ᜀ(this.ᜂ.X, this.ᜂ.Y, MatrixOrder.Append);
		return spr_u25FD;
	}

	// Token: 0x0600253E RID: 9534 RVA: 0x001CAE48 File Offset: 0x001C9E48
	private void ᜆ()
	{
		int num = 5;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜁ.Height == 0f)
				{
					num2 = 1;
					continue;
				}
				return;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00A3;
				}
				break;
			case 3:
				goto IL_004B;
			}
			IL_0029:
			if (true)
			{
			}
			if (this.ᜁ.Width == 0f)
			{
				num2 = 3;
				continue;
			}
			num2 = 0;
			continue;
			goto IL_0029;
		}
		IL_004B:
		throw new InvalidOperationException(PdfNamedAction.b("햂\uec84\ue286ﺈﮊ\ue28cﶎ\ue590뎒\ue294ﺖﶘ\uef9a\uf59c뾞좠킢薤캦잨\uddaa첬쎮\ud8b0ힲ鮴", num));
		IL_00A3:
		if (false)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("햂\uec84\ue286ﺈﮊ\ue28cﶎ\ue590뎒ﶔ\uf296\uf098ﲚ\uf59c\ueb9e膠쪢횤螦삨얪\udbac캮\uddb0\udab2톴馶", num));
	}

	// Token: 0x04001ED3 RID: 7891
	protected GdiMapMode ᜀ;

	// Token: 0x04001ED4 RID: 7892
	protected SizeF ᜁ;

	// Token: 0x04001ED5 RID: 7893
	protected PointF ᜂ;

	// Token: 0x04001ED6 RID: 7894
	protected SizeF ᜃ;

	// Token: 0x04001ED7 RID: 7895
	protected PointF ᜄ;

	// Token: 0x04001ED8 RID: 7896
	protected spr\u25FD ᜅ;
}
