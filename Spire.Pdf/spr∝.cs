using System;

// Token: 0x0200045D RID: 1117
internal struct spr\u221D
{
	// Token: 0x06001CB1 RID: 7345 RVA: 0x0015E2CC File Offset: 0x0015D2CC
	public spr\u221D(short A_0, short A_1, short A_2)
	{
		this.ᜁ = A_0;
		this.ᜀ = A_1;
		this.ᜂ = A_2;
	}

	// Token: 0x06001CB2 RID: 7346 RVA: 0x0015E2F0 File Offset: 0x0015D2F0
	public spr\u221D(int A_0, int A_1, int A_2)
	{
		this = new spr\u221D((short)A_0, (short)A_1, (short)A_2);
	}

	// Token: 0x06001CB3 RID: 7347 RVA: 0x0015E30C File Offset: 0x0015D30C
	public static spr\u221D ᜀ(short[] A_0, int A_1)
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
		int num = A_1 * 3;
		return new spr\u221D(A_0[num], A_0[num + 1], A_0[num + 2]);
	}

	// Token: 0x04001963 RID: 6499
	public readonly short ᜀ;

	// Token: 0x04001964 RID: 6500
	public readonly short ᜁ;

	// Token: 0x04001965 RID: 6501
	public readonly short ᜂ;
}
