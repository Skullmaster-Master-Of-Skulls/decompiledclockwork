using System;
using System.Text;

// Token: 0x02000964 RID: 2404
internal class sprὄ : sprᲚ
{
	// Token: 0x060049C1 RID: 18881 RVA: 0x003B4B70 File Offset: 0x003B3B70
	public sprὄ(sprᲚ A_0, byte[] A_1)
		: base(A_0, A_1)
	{
		this.ᜂ = new byte[0][];
		this.ᜁ = new byte[0][];
		this.ᜁ = new StringBuilder();
	}

	// Token: 0x060049C2 RID: 18882 RVA: 0x003B4BA8 File Offset: 0x003B3BA8
	public double ᜀ()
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

	// Token: 0x060049C3 RID: 18883 RVA: 0x003B4BEC File Offset: 0x003B3BEC
	public void ᜀ(double A_0)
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

	// Token: 0x060049C4 RID: 18884 RVA: 0x003B4C30 File Offset: 0x003B3C30
	public override void ᜁ()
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
		this.ᜀ = double.MinValue;
		this.ᜁ = new StringBuilder();
		base.ᜁ();
	}

	// Token: 0x060049C5 RID: 18885 RVA: 0x003B4C8C File Offset: 0x003B3C8C
	protected override bool ᜀ(int A_0, out byte[] A_1, out int A_2)
	{
		A_2 = -1;
		A_1 = null;
		if (sprᲄ.ᜀ(this.ᜄ, A_0))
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
				break;
			}
			if (true)
			{
			}
			A_2 = A_0;
			A_1 = new byte[0];
			return true;
		}
		return false;
	}

	// Token: 0x060049C6 RID: 18886 RVA: 0x003B4CEC File Offset: 0x003B3CEC
	protected override byte[] ᜀ(int A_0, out int A_1)
	{
		A_1 = -1;
		if (!sprᲄ.ᜀ(this.ᜄ, A_0))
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
				if (true)
				{
				}
				break;
			}
			A_1 = A_0 - 1;
			return new byte[0];
		}
		return null;
	}

	// Token: 0x060049C7 RID: 18887 RVA: 0x003B4D48 File Offset: 0x003B3D48
	protected override void ᜀ(int A_0)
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
		this.ᜁ.Append(Encoding.ASCII.GetString(new byte[] { this.ᜄ[A_0] }));
		base.ᜀ(A_0);
	}

	// Token: 0x060049C8 RID: 18888 RVA: 0x003B4DB4 File Offset: 0x003B3DB4
	protected override void ᜂ()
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
		this.ᜀ = sprᲄ.ᜀ(this.ᜁ.ToString());
		base.ᜂ();
	}

	// Token: 0x04003540 RID: 13632
	private new double ᜀ;

	// Token: 0x04003541 RID: 13633
	private new StringBuilder ᜁ;
}
