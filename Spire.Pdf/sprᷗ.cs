using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

// Token: 0x020009E4 RID: 2532
internal class spr\u1DD7 : sprᥨ
{
	// Token: 0x06004DE8 RID: 19944 RVA: 0x003F0EBC File Offset: 0x003EFEBC
	public spr\u1DD7(double A_0, double A_1, spr\u226C A_2, spr\u2473 A_3, sprᶃ A_4, sprᝯ A_5)
	{
		this.ᜅ = A_0;
		this.ᜄ = A_1;
		this.ᜃ = A_2;
		this.ᜁ = A_3;
		this.ᜀ = A_4;
		this.ᜂ = A_5;
	}

	// Token: 0x06004DE9 RID: 19945 RVA: 0x003F0F08 File Offset: 0x003EFF08
	public double ᜅ()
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
		return this.ᜈ;
	}

	// Token: 0x06004DEA RID: 19946 RVA: 0x003F0F4C File Offset: 0x003EFF4C
	public double ᜆ()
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
		return this.ᜇ;
	}

	// Token: 0x06004DEB RID: 19947 RVA: 0x003F0F90 File Offset: 0x003EFF90
	public sprᶃ ᜇ()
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
		return this.ᜀ;
	}

	// Token: 0x06004DEC RID: 19948 RVA: 0x003F0FD4 File Offset: 0x003EFFD4
	public void ᜀ(double A_0, double A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_005C;
			case 1:
				goto IL_00A6;
			case 2:
				if (true)
				{
				}
				if (this.ᜅ() > 0.0)
				{
					num = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005C;
				default:
					if (false)
					{
					}
					this.ᜉ = 0.0;
					num = 1;
					continue;
				}
				break;
			case 4:
				this.ᜉ = this.ᜀ() / this.ᜅ();
				num = 5;
				continue;
			case 5:
				goto IL_00A6;
			case 6:
				goto IL_0186;
			case 7:
				if (this.ᜆ() > 0.0)
				{
					num = 8;
					continue;
				}
				this.ᜊ = 0.0;
				num = 6;
				continue;
			case 8:
				this.ᜊ = this.ᜂ() / this.ᜆ();
				num = 9;
				continue;
			case 9:
				goto IL_00F0;
			}
			this.ᜈ = ((A_0 == -1.0) ? this.ᜅ : A_0);
			num = 0;
			continue;
			IL_005C:
			this.ᜇ = ((A_1 == -1.0) ? this.ᜄ : A_1);
			num = 2;
			continue;
			IL_00A6:
			num = 7;
		}
		IL_00F0:
		IL_0186:
		this.ᜀ(PointF.Empty);
	}

	// Token: 0x06004DED RID: 19949 RVA: 0x003F1174 File Offset: 0x003F0174
	public PointF ᜀ(spr\u181B A_0)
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
		return new PointF((float)this.ᜀ(A_0.ᜀ(), true), (float)this.ᜀ(A_0.ᜁ(), false));
	}

	// Token: 0x06004DEE RID: 19950 RVA: 0x003F11D0 File Offset: 0x003F01D0
	public double ᜀ(spr\u18FE A_0, bool A_1)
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
		return Math.Round(A_0.ᜀ(this.ᜁ()) * (A_1 ? this.ᜉ : this.ᜊ));
	}

	// Token: 0x06004DEF RID: 19951 RVA: 0x003F1234 File Offset: 0x003F0234
	public spr\u23F1 ᜃ()
	{
		spr\u23F1 spr_u23F;
		for (;;)
		{
			IL_001C:
			spr_u23F = this.ᜃ.ᜀ(this.ᜇ());
			for (;;)
			{
				IL_002E:
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						spr_u23F.ᜀ(PenAlignment.Outset);
						num = 2;
						continue;
					case 1:
						num = 3;
						continue;
					case 2:
						return spr_u23F;
					case 3:
						if (spr_u23F != null)
						{
							num = 0;
							continue;
						}
						return spr_u23F;
					case 4:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002E;
						default:
							if (false)
							{
							}
							if (this.ᜄ())
							{
								num = 1;
								continue;
							}
							return spr_u23F;
						}
						break;
					}
					goto IL_001C;
				}
			}
		}
		return spr_u23F;
	}

	// Token: 0x06004DF0 RID: 19952 RVA: 0x003F12E8 File Offset: 0x003F02E8
	public sprᤕ ᜀ(sprᲥ A_0, spr\u1B70 A_1)
	{
		sprᤕ sprᤕ;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			sprᲥ sprᲥ = this.ᜇ().ᜇ();
			spr\u1B70 spr_u1B = this.ᜇ().ᜆ();
			try
			{
				if (true)
				{
				}
				this.ᜇ().ᜀ(A_0);
				this.ᜇ().ᜀ(A_1);
				sprᤕ = this.ᜁ.ᜁ(this.ᜇ());
			}
			finally
			{
				this.ᜇ().ᜀ(sprᲥ);
				this.ᜇ().ᜀ(spr_u1B);
			}
			break;
		}
		}
		return sprᤕ;
	}

	// Token: 0x06004DF1 RID: 19953 RVA: 0x003F1394 File Offset: 0x003F0394
	public double ᜀ()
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
		return this.ᜅ;
	}

	// Token: 0x06004DF2 RID: 19954 RVA: 0x003F13D8 File Offset: 0x003F03D8
	public double ᜂ()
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
		return this.ᜄ;
	}

	// Token: 0x06004DF3 RID: 19955 RVA: 0x003F141C File Offset: 0x003F041C
	public PointF ᜈ()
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

	// Token: 0x06004DF4 RID: 19956 RVA: 0x003F1460 File Offset: 0x003F0460
	public void ᜀ(PointF A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06004DF5 RID: 19957 RVA: 0x003F14A4 File Offset: 0x003F04A4
	public sprᝯ ᜁ()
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

	// Token: 0x06004DF6 RID: 19958 RVA: 0x003F14E8 File Offset: 0x003F04E8
	[CompilerGenerated]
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
		return this.ᜋ;
	}

	// Token: 0x06004DF7 RID: 19959 RVA: 0x003F152C File Offset: 0x003F052C
	[CompilerGenerated]
	public void ᜀ(bool A_0)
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
		this.ᜋ = A_0;
	}

	// Token: 0x04003858 RID: 14424
	private readonly sprᶃ ᜀ;

	// Token: 0x04003859 RID: 14425
	private readonly spr\u2473 ᜁ;

	// Token: 0x0400385A RID: 14426
	private readonly sprᝯ ᜂ;

	// Token: 0x0400385B RID: 14427
	private readonly spr\u226C ᜃ;

	// Token: 0x0400385C RID: 14428
	private readonly double ᜄ;

	// Token: 0x0400385D RID: 14429
	private readonly double ᜅ;

	// Token: 0x0400385E RID: 14430
	private PointF ᜆ = PointF.Empty;

	// Token: 0x0400385F RID: 14431
	private double ᜇ;

	// Token: 0x04003860 RID: 14432
	private double ᜈ;

	// Token: 0x04003861 RID: 14433
	private double ᜉ;

	// Token: 0x04003862 RID: 14434
	private double ᜊ;

	// Token: 0x04003863 RID: 14435
	[CompilerGenerated]
	private bool ᜋ;
}
