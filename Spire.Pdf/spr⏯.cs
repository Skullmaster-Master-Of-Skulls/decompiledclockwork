using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.Renderers;

// Token: 0x0200097F RID: 2431
internal abstract class spr\u23EF : sprṆ
{
	// Token: 0x06004AAA RID: 19114 RVA: 0x003BA1A4 File Offset: 0x003B91A4
	internal spr\u23EF(spr\u25BE A_0, spr\u25BE A_1, sprᝨ A_2, RectangleF A_3)
	{
		int num = 8;
		base..ctor();
		if (A_0.ᜈ() != A_1.ᜢ())
		{
			throw new ArgumentException(PdfNamedAction.b("입\uea87黎\uef8b\ue78d\ue38f\ue191\uf593뚕\uf597\uef99\uef9b\uea9d肟송횣즥\udba7\ud9a9貫솭슯횱\uddb3\ud8b5\ud9b7캹\ud9bb邽", num));
		}
		this.ᜂ = A_2;
		this.ᜈ = A_1.ᜑ();
		this.ᜀ = (this.ᜈ ? A_0 : A_1);
		this.ᜇ = (this.ᜈ ? A_1 : A_0);
		this.ᜊ = A_3;
		this.ᜋ = spr\u1806.ᜁ(this.ᜀ.\u1734(), this.ᜂ, false);
		this.ᜐ = spr\u1806.ᜁ(this.ᜇ.\u1734(), this.ᜂ, false);
		this.ᜁ = this.ᜋ / 4f;
		this.ᜉ = this.ᜐ / 4f;
		this.ᜅ = this.ᜐ / 2f;
		this.ᜆ = this.ᜋ / 2f;
		this.ᜃ = this.ᜁ + this.ᜋ * ((float)this.ᜀ.ᜤ() / 200f);
		this.ᜄ = this.ᜉ + this.ᜐ * ((float)this.ᜇ.ᜤ() / 200f);
	}

	// Token: 0x06004AAB RID: 19115 RVA: 0x003BA2FC File Offset: 0x003B92FC
	internal float ᜢ()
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
		return this.ᜊ.Width - (this.ᜡ() + this.ᜟ());
	}

	// Token: 0x06004AAC RID: 19116 RVA: 0x003BA354 File Offset: 0x003B9354
	internal float ᜤ()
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
		return this.ᜊ.Height - (this.ᜥ() + this.ᜧ());
	}

	// Token: 0x06004AAD RID: 19117
	public abstract PointF ᜈ(float A_0, float A_1);

	// Token: 0x06004AAE RID: 19118 RVA: 0x003BA3AC File Offset: 0x003B93AC
	public PointF[] ᜀ(spr\u1F8A A_0)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E5;
					case 1:
						goto IL_0051;
					case 2:
						goto IL_0110;
					case 3:
						goto IL_00E5;
					case 4:
					{
						sprᡯ sprᡯ;
						if (sprᡯ != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0051;
					}
					case 5:
						num2 = 4;
						continue;
					case 6:
					{
						if (num >= A_0.ᜉ())
						{
							num2 = 2;
							continue;
						}
						sprᡯ sprᡯ2 = A_0.ᜎ().ᜀ(num);
						sprᡯ sprᡯ = A_0.ᜌ().ᜀ(num);
						num2 = 7;
						continue;
					}
					case 7:
					{
						sprᡯ sprᡯ2;
						if (sprᡯ2 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0051;
					}
					case 8:
						for (;;)
						{
							sprᡯ sprᡯ;
							sprᡯ sprᡯ2;
							arrayList.Add(this.ᜈ(sprᡯ2.ᜀ(), sprᡯ.ᜀ()));
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0097;
							}
						}
						IL_0097:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
					IL_0051:
					num++;
					num2 = 3;
					continue;
					IL_00E5:
					num2 = 6;
				}
			}
			IL_0110:
			if (true)
			{
			}
			PointF[] array = new PointF[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}
		}
	}

	// Token: 0x06004AAF RID: 19119
	public abstract PointF ᜉ();

	// Token: 0x06004AB0 RID: 19120 RVA: 0x003BA510 File Offset: 0x003B9510
	public void ᜠ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜄ();
				num = 4;
				continue;
			case 2:
				goto IL_00C4;
			case 3:
				goto IL_0042;
			case 4:
				goto IL_00AF;
			case 5:
				return;
			case 6:
				this.ᜀ();
				num = 3;
				continue;
			case 7:
				if (this.ᜇ.\u1715())
				{
					goto IL_00E1;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C4;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (this.ᜌ)
			{
				num = 5;
				continue;
			}
			if (true)
			{
			}
			num = 2;
			continue;
			IL_0042:
			num = 7;
			continue;
			IL_00C4:
			if (this.ᜀ.\u1715())
			{
				goto IL_0042;
			}
			num = 6;
		}
		return;
		IL_00AF:
		IL_00E1:
		this.ᜌ = true;
	}

	// Token: 0x06004AB1 RID: 19121 RVA: 0x003BA608 File Offset: 0x003B9608
	public void ᜦ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				if (this.ᜇ.\u1715())
				{
					goto IL_00E7;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CA;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				break;
			case 3:
				goto IL_00BD;
			case 4:
				this.ᜃ();
				num = 6;
				continue;
			case 5:
				goto IL_00CA;
			case 6:
				goto IL_0045;
			case 7:
				if (true)
				{
				}
				this.ᜁ();
				num = 3;
				continue;
			}
			if (this.ᜎ)
			{
				num = 0;
				continue;
			}
			num = 5;
			continue;
			IL_0045:
			num = 2;
			continue;
			IL_00CA:
			if (this.ᜀ.\u1715())
			{
				goto IL_0045;
			}
			num = 4;
		}
		return;
		IL_00BD:
		IL_00E7:
		this.ᜎ = true;
	}

	// Token: 0x06004AB2 RID: 19122 RVA: 0x003BA704 File Offset: 0x003B9704
	public void ᜀ(float A_0, float A_1, float A_2, float A_3)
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
		this.ᜏ = Math.Max(this.ᜏ, A_0);
		this.ᜑ = Math.Max(this.ᜑ, A_1);
		this.\u1712 = Math.Max(this.\u1712, A_2);
		this.ᜍ = Math.Max(this.ᜍ, A_3);
	}

	// Token: 0x06004AB3 RID: 19123 RVA: 0x003BA788 File Offset: 0x003B9788
	public virtual RectangleF ᜣ()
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
		return new RectangleF(this.ᜏ, this.\u1712, this.ᜢ(), this.ᜤ());
	}

	// Token: 0x06004AB4 RID: 19124 RVA: 0x003BA7E0 File Offset: 0x003B97E0
	public float ᜡ()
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
		return this.ᜏ;
	}

	// Token: 0x06004AB5 RID: 19125 RVA: 0x003BA824 File Offset: 0x003B9824
	public float ᜟ()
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
		return this.ᜑ;
	}

	// Token: 0x06004AB6 RID: 19126 RVA: 0x003BA868 File Offset: 0x003B9868
	public float ᜥ()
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
		return this.\u1712;
	}

	// Token: 0x06004AB7 RID: 19127 RVA: 0x003BA8AC File Offset: 0x003B98AC
	public float ᜧ()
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
		return this.ᜍ;
	}

	// Token: 0x06004AB8 RID: 19128
	public abstract DmlChartPlaneType ᜊ();

	// Token: 0x06004AB9 RID: 19129
	protected abstract void ᜀ();

	// Token: 0x06004ABA RID: 19130
	protected abstract void ᜄ();

	// Token: 0x06004ABB RID: 19131 RVA: 0x003BA8F0 File Offset: 0x003B98F0
	protected void ᜁ(sprᡯ A_0, bool A_1)
	{
		int num = 7;
		for (;;)
		{
			spr\u25BE spr_u25BE;
			spr\u25BE spr_u25BE2;
			switch (num)
			{
			case 0:
				return;
			case 1:
				spr_u25BE = this.ᜇ;
				goto IL_0065;
			case 2:
				if (spr_u25BE2.ᜄ())
				{
					num = 0;
					continue;
				}
				num = 3;
				continue;
			case 3:
				if (!spr\u1CC6.ᜋ(A_0.ᜁ()))
				{
					num = 5;
					continue;
				}
				goto IL_00D0;
			case 4:
				IL_003B:
				num = 6;
				continue;
			case 5:
				return;
			case 6:
				if (true)
				{
				}
				spr_u25BE = this.ᜀ;
				goto IL_0065;
			}
			if (!A_1)
			{
				num = 4;
				continue;
			}
			num = 1;
			continue;
			IL_0065:
			spr_u25BE2 = spr_u25BE;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003B;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
		}
		return;
		IL_00D0:
		this.ᜀ(A_0, A_1);
	}

	// Token: 0x06004ABC RID: 19132
	protected abstract void ᜀ(sprᡯ A_0, bool A_1);

	// Token: 0x06004ABD RID: 19133
	protected abstract void ᜃ();

	// Token: 0x06004ABE RID: 19134
	protected abstract void ᜁ();

	// Token: 0x06004ABF RID: 19135 RVA: 0x003BA9D8 File Offset: 0x003B99D8
	protected void ᜂ(bool A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜂ();
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01EC;
						default:
							if (false)
							{
							}
							this.ᜏ = ((this.ᜏ > this.ᜊ.X) ? (this.ᜏ - this.ᜊ.X) : 0f);
							num = 4;
							continue;
						}
						break;
					case 1:
						this.ᜍ = ((this.ᜍ > this.ᜂ.ᜂ().Height - this.ᜊ.Bottom) ? (this.ᜍ - (this.ᜂ.ᜂ().Height - this.ᜊ.Bottom)) : 0f);
						goto IL_01EC;
					case 2:
						return;
					case 3:
						if (A_0)
						{
							num = 6;
							continue;
						}
						return;
					case 4:
						this.\u1712 = ((this.\u1712 > this.ᜊ.Y) ? (this.\u1712 - this.ᜊ.Y) : 0f);
						num = 5;
						continue;
					case 5:
						this.ᜑ = ((this.ᜑ > this.ᜂ.ᜂ().Width - this.ᜊ.Right) ? (this.ᜑ - (this.ᜂ.ᜂ().Width - this.ᜊ.Right)) : 0f);
						num = 1;
						continue;
					case 6:
						num = 0;
						continue;
					}
					break;
					IL_01EC:
					num = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06004AC0 RID: 19136
	protected abstract void ᜂ();

	// Token: 0x06004AC1 RID: 19137 RVA: 0x003BABEC File Offset: 0x003B9BEC
	protected void ᜀ(PointF A_0, PointF A_1, spr\u2494 A_2)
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
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(A_0, A_1);
		spr_u1B.ᜀ(spr\u1806.ᜀ(A_2, this.ᜂ.ᜃ().ᜁ(), 0));
		this.ᜂ.ᜄ().ᜁ(spr_u1B);
	}

	// Token: 0x06004AC2 RID: 19138 RVA: 0x003BAC60 File Offset: 0x003B9C60
	protected void ᜀ(PointF A_0, PointF A_1, spr\u2494 A_2, bool A_3)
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
		this.ᜁ(new PointF[] { A_0, A_1 }, A_2, A_3);
	}

	// Token: 0x06004AC3 RID: 19139 RVA: 0x003BACC8 File Offset: 0x003B9CC8
	protected void ᜁ(PointF[] A_0, spr\u2494 A_1, bool A_2)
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
		this.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x06004AC4 RID: 19140 RVA: 0x003BAD0C File Offset: 0x003B9D0C
	private void ᜀ(PointF[] A_0, spr\u2494 A_1, bool A_2)
	{
		int num = 3;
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
					goto IL_007D;
				case 1:
					goto IL_005B;
				case 2:
					if (true)
					{
					}
					num = 0;
					continue;
				}
				if (!A_2)
				{
					num = 2;
					continue;
				}
				break;
			}
			num = 1;
		}
		IL_005B:
		spr\u209E spr_u209E = this.ᜂ.ᜃ().ᜂ();
		goto IL_008F;
		IL_007D:
		spr_u209E = this.ᜂ.ᜃ().ᜄ();
		IL_008F:
		spr\u209E spr_u209E2 = spr_u209E;
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(A_0, false);
		spr_u1B.ᜀ(spr\u1806.ᜀ(A_1, spr_u209E2, 0));
		this.ᜂ.ᜄ().ᜁ(spr_u1B);
	}

	// Token: 0x0400357C RID: 13692
	protected readonly spr\u25BE ᜀ;

	// Token: 0x0400357D RID: 13693
	protected readonly float ᜁ;

	// Token: 0x0400357E RID: 13694
	protected readonly sprᝨ ᜂ;

	// Token: 0x0400357F RID: 13695
	protected readonly float ᜃ;

	// Token: 0x04003580 RID: 13696
	protected readonly float ᜄ;

	// Token: 0x04003581 RID: 13697
	protected readonly float ᜅ;

	// Token: 0x04003582 RID: 13698
	protected readonly float ᜆ;

	// Token: 0x04003583 RID: 13699
	protected readonly spr\u25BE ᜇ;

	// Token: 0x04003584 RID: 13700
	protected readonly bool ᜈ;

	// Token: 0x04003585 RID: 13701
	protected readonly float ᜉ;

	// Token: 0x04003586 RID: 13702
	protected readonly RectangleF ᜊ;

	// Token: 0x04003587 RID: 13703
	protected float ᜋ;

	// Token: 0x04003588 RID: 13704
	private bool ᜌ;

	// Token: 0x04003589 RID: 13705
	protected float ᜍ;

	// Token: 0x0400358A RID: 13706
	private bool ᜎ;

	// Token: 0x0400358B RID: 13707
	protected float ᜏ;

	// Token: 0x0400358C RID: 13708
	protected float ᜐ;

	// Token: 0x0400358D RID: 13709
	protected float ᜑ;

	// Token: 0x0400358E RID: 13710
	protected float \u1712;
}
