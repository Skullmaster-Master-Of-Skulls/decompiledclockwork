using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x0200079D RID: 1949
internal class sprᝊ
{
	// Token: 0x06003B1D RID: 15133 RVA: 0x003006A0 File Offset: 0x002FF6A0
	public sprᝊ(float A_0, FontStyle A_1, spr\u24A2 A_2)
	{
		int num = 13;
		base..ctor();
		if (A_2 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("ﾊﾌ搜\uf490잒\uec94\ue796ﲘ\udd9a\uf29c\uf19e햠", num));
		}
		this.ᜂ = A_2;
		this.ᜃ = A_0;
		this.ᜄ = A_1;
		this.ᜅ = this.ᜂ.ᜀ((float)this.ᜂ.\u171A(), this.ᜃ);
		this.ᜆ = this.ᜂ.ᜀ((float)this.ᜂ.ᜆ(), this.ᜃ);
		this.ᜇ = this.ᜂ.ᜀ((float)this.ᜂ.ᜏ(), this.ᜃ);
	}

	// Token: 0x06003B1E RID: 15134 RVA: 0x00300754 File Offset: 0x002FF754
	public void ᜁ(float A_0)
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
		this.ᜃ *= A_0;
		this.ᜅ *= A_0;
		this.ᜆ *= A_0;
		this.ᜇ *= A_0;
		this.ᜁ = true;
	}

	// Token: 0x06003B1F RID: 15135 RVA: 0x003007D0 File Offset: 0x002FF7D0
	public spr\u24A2 ᜊ()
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
		return this.ᜂ;
	}

	// Token: 0x06003B20 RID: 15136 RVA: 0x00300814 File Offset: 0x002FF814
	public bool ᜌ()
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

	// Token: 0x06003B21 RID: 15137 RVA: 0x00300858 File Offset: 0x002FF858
	public FontStyle ᜂ()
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
		return this.ᜄ;
	}

	// Token: 0x06003B22 RID: 15138 RVA: 0x0030089C File Offset: 0x002FF89C
	public bool ᜏ()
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
		return (this.ᜄ & FontStyle.Bold) != FontStyle.Regular;
	}

	// Token: 0x06003B23 RID: 15139 RVA: 0x003008E8 File Offset: 0x002FF8E8
	public bool ᜄ()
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
		return (this.ᜄ & FontStyle.Italic) != FontStyle.Regular;
	}

	// Token: 0x06003B24 RID: 15140 RVA: 0x00300934 File Offset: 0x002FF934
	public bool ᜋ()
	{
		if (!this.ᜏ())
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
				return false;
			}
		}
		if (true)
		{
		}
		return !this.ᜂ.ᜁ();
	}

	// Token: 0x06003B25 RID: 15141 RVA: 0x0030098C File Offset: 0x002FF98C
	public bool ᜍ()
	{
		if (!this.ᜄ())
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
				return false;
			}
		}
		return !this.ᜂ.ᜈ();
	}

	// Token: 0x06003B26 RID: 15142 RVA: 0x003009E4 File Offset: 0x002FF9E4
	public string ᜀ()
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
		return this.ᜂ.\u1719();
	}

	// Token: 0x06003B27 RID: 15143 RVA: 0x00300A2C File Offset: 0x002FFA2C
	public float ᜐ()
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

	// Token: 0x06003B28 RID: 15144 RVA: 0x00300A70 File Offset: 0x002FFA70
	public void ᜀ(float A_0)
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

	// Token: 0x06003B29 RID: 15145 RVA: 0x00300AB4 File Offset: 0x002FFAB4
	public float ᜃ()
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
		return this.ᜅ;
	}

	// Token: 0x06003B2A RID: 15146 RVA: 0x00300AF8 File Offset: 0x002FFAF8
	public float ᜑ()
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

	// Token: 0x06003B2B RID: 15147 RVA: 0x00300B3C File Offset: 0x002FFB3C
	public float ᜇ()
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
		return this.ᜅ + this.ᜆ;
	}

	// Token: 0x06003B2C RID: 15148 RVA: 0x00300B84 File Offset: 0x002FFB84
	public int ᜆ()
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
		return spr\u1AD4.ᜆ((double)this.ᜅ);
	}

	// Token: 0x06003B2D RID: 15149 RVA: 0x00300BCC File Offset: 0x002FFBCC
	public int ᜉ()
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
		return spr\u1AD4.ᜆ((double)this.ᜆ);
	}

	// Token: 0x06003B2E RID: 15150 RVA: 0x00300C14 File Offset: 0x002FFC14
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
		return this.ᜆ() + this.ᜉ();
	}

	// Token: 0x06003B2F RID: 15151 RVA: 0x00300C5C File Offset: 0x002FFC5C
	public int ᜈ()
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
		return this.ᜅ() - this.ᜁ();
	}

	// Token: 0x06003B30 RID: 15152 RVA: 0x00300CA4 File Offset: 0x002FFCA4
	public int ᜅ()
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
		return spr\u1AD4.ᜆ((double)this.ᜇ);
	}

	// Token: 0x06003B31 RID: 15153 RVA: 0x00300CEC File Offset: 0x002FFCEC
	public float ᜎ()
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
		return this.ᜇ;
	}

	// Token: 0x06003B32 RID: 15154 RVA: 0x00300D30 File Offset: 0x002FFD30
	public float ᜀ(int A_0)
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
		return this.ᜂ.ᜀ(A_0, this.ᜃ);
	}

	// Token: 0x06003B33 RID: 15155 RVA: 0x00300D80 File Offset: 0x002FFD80
	public float ᜁ(string A_0)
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
		return this.ᜂ.ᜀ(A_0, this.ᜃ);
	}

	// Token: 0x06003B34 RID: 15156 RVA: 0x00300DD0 File Offset: 0x002FFDD0
	public SizeF ᜃ(string A_0)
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
		return new SizeF(this.ᜁ(A_0), this.ᜇ());
	}

	// Token: 0x06003B35 RID: 15157 RVA: 0x00300E20 File Offset: 0x002FFE20
	public int ᜁ(int A_0)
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
		return spr\u1AD4.ᜆ((double)this.ᜀ(A_0));
	}

	// Token: 0x06003B36 RID: 15158 RVA: 0x00300E68 File Offset: 0x002FFE68
	public int ᜂ(string A_0)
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
		return spr\u1AD4.ᜆ((double)this.ᜁ(A_0));
	}

	// Token: 0x06003B37 RID: 15159 RVA: 0x00300EB0 File Offset: 0x002FFEB0
	public static bool ᜀ(string A_0)
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return spr\u1CC6.ᜀ(A_0, PdfNamedAction.b("첀\uea82\ue684\uf586\ue688\uf88a\ue28c\ue98e\ue590뎒요\uf696\uf798\ue89a붜첞쒠톢첤솦", num));
	}

	// Token: 0x06003B38 RID: 15160 RVA: 0x00300F08 File Offset: 0x002FFF08
	public float ᜀ(int A_0, int A_1)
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
		return this.ᜂ.ᜀ(A_0, A_1, this.ᜃ);
	}

	// Token: 0x04002B38 RID: 11064
	public const float ᜀ = 0.34906587f;

	// Token: 0x04002B39 RID: 11065
	private bool ᜁ;

	// Token: 0x04002B3A RID: 11066
	private readonly spr\u24A2 ᜂ;

	// Token: 0x04002B3B RID: 11067
	private float ᜃ;

	// Token: 0x04002B3C RID: 11068
	private readonly FontStyle ᜄ;

	// Token: 0x04002B3D RID: 11069
	private float ᜅ;

	// Token: 0x04002B3E RID: 11070
	private float ᜆ;

	// Token: 0x04002B3F RID: 11071
	private float ᜇ;
}
