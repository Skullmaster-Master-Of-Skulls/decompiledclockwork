using System;
using System.IO;

// Token: 0x020005B8 RID: 1464
internal class spr\u2526 : sprᲾ, spr\u1D57
{
	// Token: 0x06002A45 RID: 10821 RVA: 0x00212DB4 File Offset: 0x00211DB4
	public spr\u20E1 ᜀ()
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

	// Token: 0x06002A46 RID: 10822 RVA: 0x00212DF8 File Offset: 0x00211DF8
	public void ᜀ(spr\u20E1 A_0)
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

	// Token: 0x06002A47 RID: 10823 RVA: 0x00212E3C File Offset: 0x00211E3C
	public sprṿ ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x06002A48 RID: 10824 RVA: 0x00212E80 File Offset: 0x00211E80
	public void ᜀ(sprṿ A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06002A49 RID: 10825 RVA: 0x00212EC4 File Offset: 0x00211EC4
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_006D;
			case 2:
				this.ᜂ.ᜉ(A_0);
				num = 1;
				continue;
			case 3:
				if (this.ᜀ > 1)
				{
					num = 2;
					continue;
				}
				goto IL_006D;
			case 5:
				if (this.ᜀ > 2)
				{
					num = 8;
					continue;
				}
				return;
			case 6:
				this.ᜁ.ᜉ(A_0);
				num = 7;
				continue;
			case 7:
				goto IL_00BB;
			case 8:
				this.ᜃ.ᜉ(A_0);
				num = 0;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00BB:
				if (true)
				{
				}
				goto IL_00DE;
			default:
				if (false)
				{
				}
				if (this.ᜀ > 0)
				{
					num = 6;
					continue;
				}
				goto IL_00DE;
			}
			IL_006D:
			num = 5;
			continue;
			IL_00DE:
			num = 3;
		}
	}

	// Token: 0x06002A4A RID: 10826 RVA: 0x00212FD4 File Offset: 0x00211FD4
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00C3;
			case 1:
				if (true)
				{
				}
				this.ᜁ.ᜉ(A_0);
				num = 0;
				continue;
			case 2:
				this.ᜂ.ᜉ(A_0);
				num = 7;
				continue;
			case 3:
				this.ᜃ.ᜉ(A_0);
				num = 4;
				continue;
			case 4:
				return;
			case 5:
				if (this.ᜀ > 1)
				{
					num = 2;
					continue;
				}
				goto IL_0075;
			case 6:
				if (this.ᜀ > 2)
				{
					num = 3;
					continue;
				}
				return;
			case 7:
				goto IL_0075;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C3:
				goto IL_00DE;
			default:
				if (false)
				{
				}
				if (this.ᜀ > 0)
				{
					num = 1;
					continue;
				}
				goto IL_00DE;
			}
			IL_0075:
			num = 6;
			continue;
			IL_00DE:
			num = 5;
		}
	}

	// Token: 0x06002A4B RID: 10827 RVA: 0x002130E0 File Offset: 0x002120E0
	public void ᜀ(short A_0)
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

	// Token: 0x04002191 RID: 8593
	private new short ᜀ = 3;

	// Token: 0x04002192 RID: 8594
	private spr\u20E1 ᜁ = new spr\u20E1();

	// Token: 0x04002193 RID: 8595
	private sprṿ ᜂ = new sprṿ();

	// Token: 0x04002194 RID: 8596
	private sprᢥ ᜃ = new sprᢥ();
}
