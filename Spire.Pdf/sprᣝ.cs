using System;
using System.IO;

// Token: 0x02000B4D RID: 2893
internal class sprᣝ : sprᣒ
{
	// Token: 0x06005AAE RID: 23214 RVA: 0x0048B6E8 File Offset: 0x0048A6E8
	public sprᣝ(byte[] A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06005AAF RID: 23215 RVA: 0x0048B704 File Offset: 0x0048A704
	public byte[] ᜃ()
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

	// Token: 0x06005AB0 RID: 23216 RVA: 0x0048B748 File Offset: 0x0048A748
	public override Stream ᜁ()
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
		return new MemoryStream(this.ᜃ());
	}

	// Token: 0x06005AB1 RID: 23217 RVA: 0x0048B790 File Offset: 0x0048A790
	public override int ᜂ()
	{
		while (!this.ᜀ())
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
				if (true)
				{
				}
				return 0;
			}
		}
		return this.ᜃ().Length;
	}

	// Token: 0x06005AB2 RID: 23218 RVA: 0x0048B7E0 File Offset: 0x0048A7E0
	public override bool ᜀ()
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
		return this.ᜃ() != null;
	}

	// Token: 0x04003F56 RID: 16214
	private new readonly byte[] ᜀ;
}
