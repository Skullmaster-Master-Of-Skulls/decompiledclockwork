using System;

// Token: 0x020008DF RID: 2271
internal class spr\u20B8 : sprᥲ
{
	// Token: 0x060045FC RID: 17916 RVA: 0x0037EBB8 File Offset: 0x0037DBB8
	public spr\u20B8(int A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x060045FD RID: 17917 RVA: 0x0037EBD4 File Offset: 0x0037DBD4
	public int ᜂ()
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

	// Token: 0x060045FE RID: 17918 RVA: 0x0037EC18 File Offset: 0x0037DC18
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

	// Token: 0x060045FF RID: 17919 RVA: 0x0037EC5C File Offset: 0x0037DC5C
	public virtual string ᜁ()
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
		return this.ᜁ.ToString();
	}

	// Token: 0x06004600 RID: 17920 RVA: 0x0037ECA4 File Offset: 0x0037DCA4
	public override bool ᜀ(object A_0)
	{
		spr\u20B8 spr_u20B;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			spr_u20B = A_0 as spr\u20B8;
			if (spr_u20B == null)
			{
				return false;
			}
			break;
		}
		if (true)
		{
		}
		return this.ᜁ == spr_u20B.ᜁ;
	}

	// Token: 0x06004601 RID: 17921 RVA: 0x0037ECFC File Offset: 0x0037DCFC
	public static bool ᜁ(spr\u20B8 A_0, object A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0035;
			case 1:
				return true;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_1 == null)
					{
						num = 1;
						continue;
					}
					return false;
				}
				break;
			}
			if (A_0 != null)
			{
				num = 0;
			}
			else
			{
				num = 3;
			}
		}
		IL_0035:
		return A_0.Equals(A_1);
	}

	// Token: 0x06004602 RID: 17922 RVA: 0x0037ED84 File Offset: 0x0037DD84
	public static bool ᜀ(spr\u20B8 A_0, object A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return false;
			case 1:
				goto IL_003D;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num = 0;
						continue;
					}
					return true;
				}
				break;
			}
			if (A_0 != null)
			{
				if (true)
				{
				}
				num = 1;
			}
			else
			{
				num = 3;
			}
		}
		IL_003D:
		return !A_0.Equals(A_1);
	}

	// Token: 0x06004603 RID: 17923 RVA: 0x0037EE10 File Offset: 0x0037DE10
	public virtual int ᜀ()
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
		return this.ᜁ.GetHashCode();
	}

	// Token: 0x06004604 RID: 17924 RVA: 0x0037EE58 File Offset: 0x0037DE58
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u20B8()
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
		spr\u20B8.ᜀ = new spr\u20B8(0);
	}

	// Token: 0x0400328C RID: 12940
	public new static spr\u20B8 ᜀ;

	// Token: 0x0400328D RID: 12941
	private int ᜁ;
}
