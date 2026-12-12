using System;

// Token: 0x0200063B RID: 1595
internal abstract class sprᠠ
{
	// Token: 0x06002DF3 RID: 11763
	public abstract void ᜀ();

	// Token: 0x06002DF4 RID: 11764
	public abstract bool ᜂ();

	// Token: 0x06002DF5 RID: 11765
	public abstract void ᜁ();

	// Token: 0x06002DF6 RID: 11766 RVA: 0x002410FC File Offset: 0x002400FC
	public virtual bool ᜁ(int A_0)
	{
		for (;;)
		{
			this.ᜀ[this.ᜁ] = (byte)A_0;
			this.ᜁ++;
			int num = --this.ᜂ;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004D;
					default:
						goto IL_0078;
					}
					break;
				case 1:
					num2 = 2;
					continue;
				case 2:
					if (!this.ᜂ())
					{
						num2 = 0;
						continue;
					}
					return true;
				case 3:
					goto IL_004D;
				}
				break;
				IL_004D:
				if (true)
				{
				}
				if (num != 0)
				{
					return true;
				}
				num2 = 1;
			}
		}
		IL_0078:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06002DF7 RID: 11767 RVA: 0x002411B4 File Offset: 0x002401B4
	protected void ᜀ(byte[] A_0, int A_1)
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
		this.ᜂ = A_0.Length - A_1;
		this.ᜁ = A_1;
	}

	// Token: 0x06002DF8 RID: 11768 RVA: 0x00241208 File Offset: 0x00240208
	protected int ᜃ()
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

	// Token: 0x0400245C RID: 9308
	private byte[] ᜀ;

	// Token: 0x0400245D RID: 9309
	private int ᜁ;

	// Token: 0x0400245E RID: 9310
	private int ᜂ;
}
