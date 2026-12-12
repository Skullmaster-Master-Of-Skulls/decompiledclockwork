using System;
using System.Collections;

// Token: 0x020009F6 RID: 2550
internal class sprᭋ
{
	// Token: 0x06004E86 RID: 20102 RVA: 0x003F58C0 File Offset: 0x003F48C0
	internal spr\u244B ᜀ()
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

	// Token: 0x06004E87 RID: 20103 RVA: 0x003F5904 File Offset: 0x003F4904
	public spr\u2494 ᜁ()
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜂ = new spr\u2494();
					num = 2;
					continue;
				case 2:
					goto IL_006F;
				}
				if (true)
				{
				}
				if (this.ᜂ != null)
				{
					goto IL_0071;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
			}
		}
		IL_006F:
		IL_0071:
		return this.ᜂ;
	}

	// Token: 0x06004E88 RID: 20104 RVA: 0x003F5988 File Offset: 0x003F4988
	internal void ᜀ(spr\u253D A_0)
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
		this.ᜁ[A_0.ᜎ()] = A_0;
	}

	// Token: 0x06004E89 RID: 20105 RVA: 0x003F59DC File Offset: 0x003F49DC
	internal spr\u253D ᜀ(int A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
				{
					spr\u253D spr_u253D = new spr\u253D(this.ᜀ);
					spr_u253D.ᜀ(A_0);
					this.ᜁ[A_0] = spr_u253D;
					if (true)
					{
					}
					num = 2;
					continue;
				}
				case 2:
					goto IL_0094;
				}
				if (this.ᜁ[A_0] != null)
				{
					goto IL_0096;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
			}
		}
		IL_0094:
		IL_0096:
		return (spr\u253D)this.ᜁ[A_0];
	}

	// Token: 0x04003889 RID: 14473
	private readonly spr\u244B ᜀ = new spr\u244B();

	// Token: 0x0400388A RID: 14474
	private readonly Hashtable ᜁ = new Hashtable();

	// Token: 0x0400388B RID: 14475
	private spr\u2494 ᜂ;
}
