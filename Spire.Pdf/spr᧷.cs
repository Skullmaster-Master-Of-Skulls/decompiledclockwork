using System;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x0200083E RID: 2110
[DefaultMember("Item")]
internal class spr\u19F7
{
	// Token: 0x060040BF RID: 16575 RVA: 0x0034374C File Offset: 0x0034274C
	internal spr\u19F7(sprẬ A_0, byte A_1, byte A_2)
	{
		int num = 16;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uec8d憐\ue691잓\ue295\uea97ﾙﶛ\uf39d", num));
		}
		if (A_1 > 0)
		{
			if (A_1 <= 16)
			{
				if (A_2 > 0)
				{
					if (A_2 <= 5)
					{
						this.ᜁ = A_1;
						this.ᜀ = new short[(int)A_2];
						for (short num2 = 0; num2 < (short)A_2; num2 += 1)
						{
							this.ᜀ[(int)num2] = (short)A_0.ᜃ((int)A_1);
						}
						return;
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ued8dﾏﾑ\ue493秊\uf697ﾙ\uf29b\uea9d\ue39f춡톣좥\udca7", num));
			}
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uec8d憐\ue691\ue793욕ﶗ\ue899\udf9b\uf19d춟튡쮣좥춧쒩\ud8ab", num));
	}

	// Token: 0x060040C0 RID: 16576 RVA: 0x003437F8 File Offset: 0x003427F8
	internal spr\u19F7(short[] A_0, byte A_1)
	{
		int num = 19;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf290ﲒ\uf894\ue796\uf698\uf59a\uf89c\uf19e햠킢", num));
		}
		if (A_0.Length != 0)
		{
			if (A_0.Length <= 5)
			{
				if (A_1 > 0)
				{
					if (A_1 <= 16)
					{
						this.ᜁ = A_1;
						this.ᜀ = new short[A_0.Length];
						Buffer.BlockCopy(A_0, 0, this.ᜀ, 0, A_0.Length * 2);
						return;
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf390朗\ue194\ue496즘ﺚ\uef9c\udc9e캠캢햤좦잨캪쎬\udbae", num));
			}
		}
		throw new ArgumentException(PdfNamedAction.b("\uf290ﲒ\uf894\ue796\uf698\uf59a\uf89c\uf19e햠킢薤쪦\udca8\ud8aa\ud9ac辮펰횲閴\ud9b6횸쾺鶼\udabe곀돂뇄뻆\ue9c8\uaacaꏌꯎ\uf1d0냒뫔맖귘뫚드뇞쇠迢胤铦髨쯪駬蟮郰鷲헴싶\ud9f8黺釼髾氀昂欄猆稈", num));
	}

	// Token: 0x060040C1 RID: 16577 RVA: 0x0034389C File Offset: 0x0034289C
	public byte ᜀ()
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

	// Token: 0x060040C2 RID: 16578 RVA: 0x003438E0 File Offset: 0x003428E0
	public byte ᜁ()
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
		return (byte)this.ᜀ.Length;
	}

	// Token: 0x060040C3 RID: 16579 RVA: 0x00343924 File Offset: 0x00342924
	public short ᜀ(int A_0)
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
		return this.ᜁ(A_0);
	}

	// Token: 0x060040C4 RID: 16580 RVA: 0x00343968 File Offset: 0x00342968
	public short ᜁ(int A_0)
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
		return this.ᜀ[A_0];
	}

	// Token: 0x04002E22 RID: 11810
	private short[] ᜀ;

	// Token: 0x04002E23 RID: 11811
	private byte ᜁ;
}
