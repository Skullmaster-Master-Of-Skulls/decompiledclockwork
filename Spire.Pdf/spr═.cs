using System;

// Token: 0x02000651 RID: 1617
internal class spr\u2550 : spr\u192B
{
	// Token: 0x06002EA7 RID: 11943 RVA: 0x0024C9B4 File Offset: 0x0024B9B4
	public spr\u2550(spr\u1DAA A_0)
		: base(A_0, null)
	{
		base.ᜀ(new spr\u192B[]
		{
			new spr\u2600(A_0, this, true, true),
			new spr\u246F(A_0, this)
		});
		this.ᜂ = new byte[0][];
		this.ᜁ = new byte[0][];
	}

	// Token: 0x06002EA8 RID: 11944 RVA: 0x0024CA08 File Offset: 0x0024BA08
	public new byte[] ᜄ()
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

	// Token: 0x06002EA9 RID: 11945 RVA: 0x0024CA4C File Offset: 0x0024BA4C
	public void ᜀ(byte[] A_0)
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

	// Token: 0x06002EAA RID: 11946 RVA: 0x0024CA90 File Offset: 0x0024BA90
	public new spr\u2442 ᜃ()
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

	// Token: 0x06002EAB RID: 11947 RVA: 0x0024CAD4 File Offset: 0x0024BAD4
	public void ᜀ(spr\u2442 A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002EAC RID: 11948 RVA: 0x0024CB18 File Offset: 0x0024BB18
	public void ᜀ()
	{
		int num = 0;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					int num3;
					base.ᜁ(num2, out num3);
					num = 2;
					continue;
				}
				}
				break;
			case 2:
				return;
			}
			byte[] array;
			if (!this.ᜀ(0, out array, out num2))
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x06002EAD RID: 11949 RVA: 0x0024CB9C File Offset: 0x0024BB9C
	protected override bool ᜀ(int A_0, out byte[] A_1, out int A_2)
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
		A_2 = A_0;
		A_1 = new byte[0];
		return true;
	}

	// Token: 0x06002EAE RID: 11950 RVA: 0x0024CBE4 File Offset: 0x0024BBE4
	protected override byte[] ᜀ(int A_0, out int A_1)
	{
		for (;;)
		{
			A_1 = -1;
			if (A_0 != this.ᜄ.Length - 1)
			{
				goto IL_004A;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0030;
			}
		}
		IL_0030:
		if (false)
		{
		}
		A_1 = A_0;
		return new byte[0];
		IL_004A:
		return null;
	}

	// Token: 0x06002EAF RID: 11951 RVA: 0x0024CC3C File Offset: 0x0024BC3C
	public override void ᜁ()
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
		this.ᜀ(new spr\u2442());
		this.ᜀ(null);
		base.ᜁ();
	}

	// Token: 0x06002EB0 RID: 11952 RVA: 0x0024CC90 File Offset: 0x0024BC90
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
		base.ᜀ(A_0);
	}

	// Token: 0x06002EB1 RID: 11953 RVA: 0x0024CCD4 File Offset: 0x0024BCD4
	public override void ᜀ(object A_0)
	{
		int num = 5;
		for (;;)
		{
			spr\u2600 spr_u;
			switch (num)
			{
			case 0:
			{
				spr\u246F spr_u246F;
				if ((spr_u246F = A_0 as spr\u246F) != null)
				{
					num = 1;
					continue;
				}
				goto IL_00BD;
			}
			case 1:
			{
				spr\u246F spr_u246F;
				this.ᜀ(spr_u246F.ᜀ());
				num = 4;
				continue;
			}
			case 2:
				goto IL_0078;
			case 3:
				if (true)
				{
				}
				this.ᜃ().ᜀ(spr_u.ᜀ());
				goto IL_00B0;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B0;
				default:
					goto IL_0070;
				}
				break;
			}
			if ((spr_u = A_0 as spr\u2600) != null)
			{
				num = 3;
				continue;
			}
			IL_0078:
			num = 0;
			continue;
			IL_00B0:
			num = 2;
		}
		IL_0070:
		if (false)
		{
		}
		IL_00BD:
		base.ᜀ(A_0);
	}

	// Token: 0x040026AD RID: 9901
	private new byte[] ᜀ;

	// Token: 0x040026AE RID: 9902
	private new spr\u2442 ᜁ;
}
