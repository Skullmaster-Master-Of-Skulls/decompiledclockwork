using System;
using System.IO;

// Token: 0x02000460 RID: 1120
internal abstract class spr\u24AF
{
	// Token: 0x06001CBC RID: 7356 RVA: 0x0015E8B0 File Offset: 0x0015D8B0
	protected spr\u24AF(int A_0, int A_1, sprᢚ A_2)
	{
		this.ᜂ = A_0;
		this.ᜁ = A_1;
		this.ᜀ = A_2;
	}

	// Token: 0x06001CBD RID: 7357 RVA: 0x0015E8D8 File Offset: 0x0015D8D8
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

	// Token: 0x06001CBE RID: 7358 RVA: 0x0015E91C File Offset: 0x0015D91C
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
		return this.ᜂ;
	}

	// Token: 0x06001CBF RID: 7359 RVA: 0x0015E960 File Offset: 0x0015D960
	public sprᢚ ᜃ()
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

	// Token: 0x06001CC0 RID: 7360
	public abstract void ᜀ(spr\u24E2 A_0);

	// Token: 0x06001CC1 RID: 7361 RVA: 0x0015E9A4 File Offset: 0x0015D9A4
	public byte[] ᜄ()
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] array;
		try
		{
			spr\u24E2 spr_u24E = new spr\u24E2(memoryStream);
			this.ᜀ(spr_u24E);
			array = memoryStream.ToArray();
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0072;
				case 1:
					((IDisposable)memoryStream).Dispose();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0074;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 1;
			}
			IL_0072:
			IL_0074:;
		}
		if (true)
		{
		}
		return array;
	}

	// Token: 0x04001971 RID: 6513
	private readonly sprᢚ ᜀ;

	// Token: 0x04001972 RID: 6514
	private readonly int ᜁ;

	// Token: 0x04001973 RID: 6515
	private readonly int ᜂ;
}
