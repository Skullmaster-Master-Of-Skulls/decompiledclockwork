using System;
using System.Drawing;

// Token: 0x020007F8 RID: 2040
internal class spr\u250B : spr\u248A
{
	// Token: 0x06003E51 RID: 15953 RVA: 0x00327824 File Offset: 0x00326824
	public spr\u250B(float A_0, float A_1)
		: this(new SizeF(A_0, A_1), 0)
	{
	}

	// Token: 0x06003E52 RID: 15954 RVA: 0x00327840 File Offset: 0x00326840
	public spr\u250B(SizeF A_0, int A_1)
	{
		this.ᜂ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06003E53 RID: 15955 RVA: 0x0032786C File Offset: 0x0032686C
	public SizeF ᜂ()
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

	// Token: 0x06003E54 RID: 15956 RVA: 0x003278B0 File Offset: 0x003268B0
	public void ᜀ(SizeF A_0)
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
	}

	// Token: 0x06003E55 RID: 15957 RVA: 0x003278F4 File Offset: 0x003268F4
	public float ᜅ()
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
		return this.ᜂ.Width;
	}

	// Token: 0x06003E56 RID: 15958 RVA: 0x0032793C File Offset: 0x0032693C
	public float ᜁ()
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
		return this.ᜂ.Height;
	}

	// Token: 0x06003E57 RID: 15959 RVA: 0x00327984 File Offset: 0x00326984
	public int ᜀ()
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
		return spr\u1AD4.\u171B((double)this.ᜅ());
	}

	// Token: 0x06003E58 RID: 15960 RVA: 0x003279CC File Offset: 0x003269CC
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
		return spr\u1AD4.\u171B((double)this.ᜁ());
	}

	// Token: 0x06003E59 RID: 15961 RVA: 0x00327A14 File Offset: 0x00326A14
	public int ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06003E5A RID: 15962 RVA: 0x00327A58 File Offset: 0x00326A58
	public override void ᜀ(sprᢿ A_0)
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
		A_0.ᜀ(this);
		base.ᜀ(A_0);
		A_0.ᜁ(this);
	}

	// Token: 0x04002C95 RID: 11413
	private new const int ᜀ = 0;

	// Token: 0x04002C96 RID: 11414
	private new readonly int ᜁ;

	// Token: 0x04002C97 RID: 11415
	private SizeF ᜂ = SizeF.Empty;
}
