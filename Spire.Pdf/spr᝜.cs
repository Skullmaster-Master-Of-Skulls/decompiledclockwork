using System;
using System.IO;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x020007BD RID: 1981
[DefaultMember("Item")]
internal class spr\u175C
{
	// Token: 0x06003CE0 RID: 15584 RVA: 0x0031E474 File Offset: 0x0031D474
	public spr\u175C(byte[] A_0, int A_1, byte A_2, byte A_3)
	{
		int num = 3;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf380\uec82\uf284", num));
		}
		if (A_0.Length == 0)
		{
			throw new ArgumentException(PdfNamedAction.b("\uf380\uec82\uf284Ꞇ\ue088\uf88a권\uea8eﲐ\ue392\ue194\uee96", num));
		}
		if (A_1 <= 0)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf280\ue282\ue884\uf786\ue588\uee8a캌\ue08e\ue490ﶒ\ue194", num));
		}
		if (A_2 > 0)
		{
			if (A_2 <= 16)
			{
				while (A_3 > 0)
				{
					if (A_3 > 5)
					{
						break;
					}
					this.ᜀ = A_0;
					using (sprẬ sprẬ = new sprẬ(A_0))
					{
						this.ᜁ = new spr\u19F7[A_1];
						for (int i = 0; i < A_1; i++)
						{
							this.ᜁ[i] = new spr\u19F7(sprẬ, A_2, A_3);
						}
						return;
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue280\uec82\ue884\uf786\ue688\ue58a\ue88c\ue18e\ue590\ue092얔\uf296\ueb98좚ﲜ\uf29e토쾢삤", num));
			}
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue380\uea82\uf184\uf486\ud988\uee8aﾌ첎ﺐﺒ\ue594\uf896\uf798ﺚ\uf39c\ueb9e", num));
	}

	// Token: 0x06003CE1 RID: 15585 RVA: 0x0031E58C File Offset: 0x0031D58C
	internal spr\u175C(short[] A_0, byte A_1, byte A_2)
	{
		int num = 4;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf181\ue583\ueb85\uf887\ue689\ue98b춍ﾏﾑ\ue493秊\uf697ﾙ\uf29b\uea9d펟", num));
		}
		if (A_0.Length == 0)
		{
			throw new ArgumentException(PdfNamedAction.b("\uf081\ueb83\uf185ꢇ\ue389ﾋ꺍\uf58fﾑ\ue493\ue295\ue197", num));
		}
		if (A_1 > 0)
		{
			if (A_1 <= 16)
			{
				if (A_2 > 0)
				{
					if (A_2 <= 5)
					{
						int num2 = A_0.Length / (int)A_2;
						this.ᜁ = new spr\u19F7[num2];
						int num3 = 0;
						for (;;)
						{
							if (num3 >= num2)
							{
								using (sprẬ sprẬ = new sprẬ())
								{
									for (int i = 0; i < num2; i++)
									{
										for (int j = 0; j < (int)A_2; j++)
										{
											sprẬ.ᜀ((int)A_0[i * (int)A_2 + j], (int)A_1);
										}
									}
									this.ᜀ = new byte[sprẬ.ᜁ().Length];
									sprẬ.ᜁ().Seek(0L, SeekOrigin.Begin);
									sprẬ.ᜁ().Read(this.ᜀ, 0, (int)sprẬ.ᜁ().Length);
									break;
								}
							}
							else
							{
								short[] array = new short[(int)A_2];
								Buffer.BlockCopy(A_0, num3 * (int)A_2 * 2, array, 0, (int)(A_2 * 2));
								this.ᜁ[num3] = new spr\u19F7(array, A_1);
								num3++;
							}
						}
						return;
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue181\ueb83\ueb85\uf887\ue589\ue28b\ueb8dﺏ\ue691\ue793욕ﶗ\ue899쾛ﾝ춟튡좣쎥", num));
			}
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue081\ued83\uf285ﮇ\uda89\ue98bﲍ펏\ufd91煉\ue695\uf797\uf499鍊\uf09d풟", num));
	}

	// Token: 0x06003CE2 RID: 15586 RVA: 0x0031E72C File Offset: 0x0031D72C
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
		return this.ᜁ.Length;
	}

	// Token: 0x06003CE3 RID: 15587 RVA: 0x0031E770 File Offset: 0x0031D770
	public spr\u19F7 ᜀ(int A_0)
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
		return this.ᜁ(A_0);
	}

	// Token: 0x06003CE4 RID: 15588 RVA: 0x0031E7B4 File Offset: 0x0031D7B4
	public spr\u19F7 ᜁ(int A_0)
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
		return this.ᜁ[A_0];
	}

	// Token: 0x06003CE5 RID: 15589 RVA: 0x0031E7F8 File Offset: 0x0031D7F8
	public byte[] ᜀ()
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

	// Token: 0x04002BD8 RID: 11224
	private byte[] ᜀ;

	// Token: 0x04002BD9 RID: 11225
	private spr\u19F7[] ᜁ;
}
