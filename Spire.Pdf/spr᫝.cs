using System;

// Token: 0x0200081F RID: 2079
internal class spr\u1ADD
{
	// Token: 0x06003F49 RID: 16201 RVA: 0x0032E5B8 File Offset: 0x0032D5B8
	public spr\u1ADD(int A_0, int A_1)
	{
		this.ᜁ = A_1;
		this.ᜀ = A_0;
	}

	// Token: 0x06003F4A RID: 16202 RVA: 0x0032E5DC File Offset: 0x0032D5DC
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
		return this.ᜀ;
	}

	// Token: 0x06003F4B RID: 16203 RVA: 0x0032E620 File Offset: 0x0032D620
	public int ᜁ()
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

	// Token: 0x06003F4C RID: 16204 RVA: 0x0032E664 File Offset: 0x0032D664
	public bool ᜀ(spr\u1ADD A_0)
	{
		int num = 2;
		for (;;)
		{
			IL_000A:
			switch (num)
			{
			case 0:
				return true;
			case 1:
				if (A_0.ᜁ == this.ᜁ)
				{
					num = 4;
					continue;
				}
				return false;
			case 3:
				return false;
			case 4:
				goto IL_0059;
			case 5:
				while (object.ReferenceEquals(this, A_0))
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
						num = 0;
						goto IL_000A;
					}
				}
				num = 1;
				continue;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 3;
			}
			else
			{
				num = 5;
			}
		}
		return false;
		IL_0059:
		return A_0.ᜀ == this.ᜀ;
	}

	// Token: 0x06003F4D RID: 16205 RVA: 0x0032E72C File Offset: 0x0032D72C
	public virtual bool ᜀ(object A_0)
	{
		int num = 0;
		for (;;)
		{
			IL_000A:
			switch (num)
			{
			case 1:
				return false;
			case 2:
				if (A_0.GetType() != typeof(spr\u1ADD))
				{
					num = 1;
					continue;
				}
				goto IL_00B1;
			case 3:
				return false;
			case 4:
				return true;
			case 5:
				while (object.ReferenceEquals(this, A_0))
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
						num = 4;
						goto IL_000A;
					}
				}
				num = 2;
				continue;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 3;
			}
			else
			{
				num = 5;
			}
		}
		return false;
		IL_00B1:
		return this.ᜀ((spr\u1ADD)A_0);
	}

	// Token: 0x06003F4E RID: 16206 RVA: 0x0032E7F8 File Offset: 0x0032D7F8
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
		return (this.ᜁ * 397) ^ this.ᜀ;
	}

	// Token: 0x04002D79 RID: 11641
	private readonly int ᜀ;

	// Token: 0x04002D7A RID: 11642
	private readonly int ᜁ;
}
