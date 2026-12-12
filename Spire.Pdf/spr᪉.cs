using System;

// Token: 0x020009EA RID: 2538
internal class spr᪉
{
	// Token: 0x06004E1F RID: 19999 RVA: 0x003F2350 File Offset: 0x003F1350
	public spr᪉()
	{
	}

	// Token: 0x06004E20 RID: 20000 RVA: 0x003F2364 File Offset: 0x003F1364
	public spr᪉(double A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06004E21 RID: 20001 RVA: 0x003F2380 File Offset: 0x003F1380
	public double ᜂ()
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

	// Token: 0x06004E22 RID: 20002 RVA: 0x003F23C4 File Offset: 0x003F13C4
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
		return this.ᜁ / 100000.0;
	}

	// Token: 0x06004E23 RID: 20003 RVA: 0x003F2410 File Offset: 0x003F1410
	public static spr᪉ ᜀ(double A_0)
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
		return new spr᪉(A_0 * 100000.0);
	}

	// Token: 0x06004E24 RID: 20004 RVA: 0x003F245C File Offset: 0x003F145C
	public bool ᜀ(spr᪉ A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006A;
			case 1:
				return false;
			case 3:
				if (object.ReferenceEquals(this, A_0))
				{
					num = 0;
					continue;
				}
				goto IL_0076;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0076;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
			}
			else
			{
				num = 3;
			}
		}
		return false;
		IL_006A:
		if (true)
		{
		}
		return true;
		IL_0076:
		return A_0.ᜁ.Equals(this.ᜁ);
	}

	// Token: 0x06004E25 RID: 20005 RVA: 0x003F2500 File Offset: 0x003F1500
	public virtual bool ᜀ(object A_0)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (object.ReferenceEquals(this, A_0))
				{
					num = 2;
					continue;
				}
				goto IL_0045;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0045;
				default:
					goto IL_007D;
				}
				break;
			case 2:
				return true;
			case 3:
				goto IL_0043;
			case 4:
				if (A_0.GetType() != typeof(spr᪉))
				{
					num = 1;
					continue;
				}
				goto IL_00B4;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 3;
				continue;
			}
			num = 0;
			continue;
			IL_0045:
			num = 4;
		}
		IL_0043:
		if (true)
		{
		}
		return false;
		IL_007D:
		if (false)
		{
		}
		return false;
		IL_00B4:
		return this.ᜀ((spr᪉)A_0);
	}

	// Token: 0x06004E26 RID: 20006 RVA: 0x003F25D0 File Offset: 0x003F15D0
	public virtual int ᜁ()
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

	// Token: 0x0400386A RID: 14442
	private const double ᜀ = 100000.0;

	// Token: 0x0400386B RID: 14443
	private readonly double ᜁ;
}
