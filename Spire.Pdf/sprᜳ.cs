using System;

// Token: 0x02000B3C RID: 2876
internal class spr\u1733
{
	// Token: 0x060059ED RID: 23021 RVA: 0x004844AC File Offset: 0x004834AC
	public spr\u1733()
	{
		this.ᜀ = 0.0;
	}

	// Token: 0x060059EE RID: 23022 RVA: 0x004844D0 File Offset: 0x004834D0
	public spr\u1733(double A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060059EF RID: 23023 RVA: 0x004844EC File Offset: 0x004834EC
	public double ᜄ()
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

	// Token: 0x060059F0 RID: 23024 RVA: 0x00484530 File Offset: 0x00483530
	public double ᜃ()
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
		return spr\u1AD4.ᜃ(this.ᜄ());
	}

	// Token: 0x060059F1 RID: 23025 RVA: 0x00484578 File Offset: 0x00483578
	public double ᜂ()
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
		return spr\u1AD4.ᜀ(this.ᜄ());
	}

	// Token: 0x060059F2 RID: 23026 RVA: 0x004845C0 File Offset: 0x004835C0
	public static spr\u1733 ᜁ(double A_0)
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
		spr\u1733 spr_u = new spr\u1733(A_0);
		spr_u.ᜀ();
		return spr_u;
	}

	// Token: 0x060059F3 RID: 23027 RVA: 0x0048460C File Offset: 0x0048360C
	public static spr\u1733 ᜀ(double A_0)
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
		return new spr\u1733(spr\u1AD4.ᜁ(A_0));
	}

	// Token: 0x060059F4 RID: 23028 RVA: 0x00484654 File Offset: 0x00483654
	public bool ᜀ(spr\u1733 A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (!object.ReferenceEquals(this, A_0))
				{
					goto IL_0080;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 2:
				return false;
			case 3:
				return true;
			}
			IL_0020:
			if (object.ReferenceEquals(null, A_0))
			{
				if (true)
				{
				}
				num = 2;
				continue;
			}
			num = 1;
			continue;
			goto IL_0020;
		}
		return false;
		IL_0080:
		return A_0.ᜀ.Equals(this.ᜀ);
	}

	// Token: 0x060059F5 RID: 23029 RVA: 0x004846F4 File Offset: 0x004836F4
	public virtual bool ᜀ(object A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return false;
			case 1:
				return false;
			case 2:
				if (object.ReferenceEquals(this, A_0))
				{
					num = 5;
					continue;
				}
				num = 4;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 4:
				if (A_0.GetType() != typeof(spr\u1733))
				{
					num = 1;
					continue;
				}
				goto IL_00AE;
			case 5:
				return true;
			}
			if (true)
			{
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 0;
				continue;
			}
			IL_0093:
			num = 2;
		}
		return false;
		IL_00AE:
		return this.ᜀ((spr\u1733)A_0);
	}

	// Token: 0x060059F6 RID: 23030 RVA: 0x004847BC File Offset: 0x004837BC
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
		return this.ᜀ.GetHashCode();
	}

	// Token: 0x060059F7 RID: 23031 RVA: 0x00484804 File Offset: 0x00483804
	private void ᜀ()
	{
		for (;;)
		{
			IL_0046:
			if (true)
			{
			}
			double num = spr\u1AD4.ᜁ(360.0);
			int num2 = 4;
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
					switch (num2)
					{
					case 0:
						goto IL_007D;
					case 1:
						this.ᜀ %= num;
						num2 = 0;
						continue;
					case 2:
						goto IL_00BF;
					case 3:
						return;
					case 4:
						if (Math.Abs(this.ᜀ) > num)
						{
							num2 = 1;
							continue;
						}
						goto IL_007D;
					case 5:
						if (this.ᜀ >= 0.0)
						{
							num2 = 3;
							continue;
						}
						this.ᜀ += num;
						num2 = 2;
						continue;
					}
					goto IL_0046;
				}
				IL_007D:
				num2 = 5;
				continue;
				IL_00BF:
				goto IL_007D;
			}
		}
	}

	// Token: 0x04003F14 RID: 16148
	private double ᜀ;
}
