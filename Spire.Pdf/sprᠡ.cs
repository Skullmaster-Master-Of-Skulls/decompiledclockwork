using System;

// Token: 0x02000516 RID: 1302
internal class sprᠡ
{
	// Token: 0x0600234D RID: 9037 RVA: 0x001B453C File Offset: 0x001B353C
	internal sprᠡ(int A_0, int A_1, sprᱦ A_2)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
	}

	// Token: 0x0600234E RID: 9038 RVA: 0x001B457C File Offset: 0x001B357C
	internal void ᜆ()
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
		this.ᜀ(new sprṛ());
		this.ᜇ().\u1715();
	}

	// Token: 0x0600234F RID: 9039 RVA: 0x001B45D0 File Offset: 0x001B35D0
	internal void ᜁ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				if (true)
				{
				}
				spr\u1924 spr_u = (spr\u1924)this.ᜇ();
				num = 2;
				continue;
			}
			case 1:
				goto IL_0051;
			case 2:
			{
				spr\u1924 spr_u;
				if (spr_u.\u171A() == 0)
				{
					num = 4;
					continue;
				}
				return;
			}
			case 4:
				this.ᜆ();
				num = 1;
				continue;
			}
			if (!(this.ᜇ() is spr\u1924))
			{
				return;
			}
			num = 0;
		}
		IL_0051:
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
	}

	// Token: 0x06002350 RID: 9040 RVA: 0x001B4680 File Offset: 0x001B3680
	internal bool ᜅ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜁ >= 0)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				return false;
			case 1:
				goto IL_0091;
			case 2:
				return false;
			}
			if (this.ᜂ())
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
					num = 0;
					continue;
				}
			}
			num = 2;
		}
		return false;
		IL_0091:
		return this.ᜁ < this.ᜂ.ᜀ(this.ᜀ).Count;
	}

	// Token: 0x06002351 RID: 9041 RVA: 0x001B4730 File Offset: 0x001B3730
	internal bool ᜂ()
	{
		if (this.ᜀ < 0)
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
		return this.ᜀ < this.ᜂ.ᜋ();
	}

	// Token: 0x06002352 RID: 9042 RVA: 0x001B478C File Offset: 0x001B378C
	internal sprἂ ᜇ()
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
		return (sprἂ)this.ᜂ.ᜀ(this.ᜀ)[this.ᜁ];
	}

	// Token: 0x06002353 RID: 9043 RVA: 0x001B47E8 File Offset: 0x001B37E8
	internal void ᜀ(sprἂ A_0)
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
		this.ᜂ.ᜀ(this.ᜀ)[this.ᜁ] = A_0;
	}

	// Token: 0x06002354 RID: 9044 RVA: 0x001B4840 File Offset: 0x001B3840
	internal sprώ ᜃ()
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
		return new sprώ(this.ᜂ.ᜀ(this.ᜀ));
	}

	// Token: 0x06002355 RID: 9045 RVA: 0x001B4894 File Offset: 0x001B3894
	public virtual bool ᜀ(object A_0)
	{
		int num = 9;
		sprᠡ sprᠡ;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (object.ReferenceEquals(A_0 as sprᠡ, null))
				{
					if (true)
					{
					}
					num = 5;
					continue;
				}
				sprᠡ = A_0 as sprᠡ;
				num = 7;
				continue;
			case 1:
				num = 0;
				continue;
			case 2:
				if (this.ᜂ == sprᠡ.ᜂ)
				{
					num = 4;
					continue;
				}
				return false;
			case 3:
				goto IL_0112;
			case 4:
				num = 6;
				continue;
			case 5:
				goto IL_00B5;
			case 6:
				if (this.ᜀ() == sprᠡ.ᜀ())
				{
					num = 8;
					continue;
				}
				return false;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0112;
				}
				if (false)
				{
				}
				if (sprᠡ.ᜀ(sprᠡ, null))
				{
					num = 3;
					continue;
				}
				return false;
			case 8:
				goto IL_0063;
			}
			if (A_0 != null)
			{
				num = 1;
				continue;
			}
			return false;
			IL_0112:
			num = 2;
		}
		IL_0063:
		return this.ᜈ() == sprᠡ.ᜈ();
		IL_00B5:
		return false;
	}

	// Token: 0x06002356 RID: 9046 RVA: 0x001B49BC File Offset: 0x001B39BC
	public virtual int ᜄ()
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
		return this.ᜀ().GetHashCode() ^ this.ᜈ().GetHashCode() ^ this.ᜂ.GetHashCode();
	}

	// Token: 0x06002357 RID: 9047 RVA: 0x001B4A20 File Offset: 0x001B3A20
	public static bool ᜁ(sprᠡ A_0, sprᠡ A_1)
	{
		if (A_0 == null)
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
				return A_1 == null;
			}
		}
		return A_0.Equals(A_1);
	}

	// Token: 0x06002358 RID: 9048 RVA: 0x001B4A6C File Offset: 0x001B3A6C
	public static bool ᜀ(sprᠡ A_0, sprᠡ A_1)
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
		return !sprᠡ.ᜁ(A_0, A_1);
	}

	// Token: 0x06002359 RID: 9049 RVA: 0x001B4AB4 File Offset: 0x001B3AB4
	internal int ᜀ()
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

	// Token: 0x0600235A RID: 9050 RVA: 0x001B4AF8 File Offset: 0x001B3AF8
	internal int ᜈ()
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

	// Token: 0x0600235B RID: 9051 RVA: 0x001B4B3C File Offset: 0x001B3B3C
	// Note: this type is marked as 'beforefieldinit'.
	static sprᠡ()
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
		sprᠡ.ᜃ = -1;
	}

	// Token: 0x04001DDC RID: 7644
	private int ᜀ = sprᠡ.ᜃ;

	// Token: 0x04001DDD RID: 7645
	private int ᜁ = sprᠡ.ᜃ;

	// Token: 0x04001DDE RID: 7646
	private sprᱦ ᜂ;

	// Token: 0x04001DDF RID: 7647
	private static readonly int ᜃ;
}
