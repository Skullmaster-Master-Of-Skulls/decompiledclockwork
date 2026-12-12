using System;
using System.Threading;

// Token: 0x02000864 RID: 2148
internal class sprᥝ : sprᮗ, spr\u1B3D, spr\u1FEE, spr\u25F2
{
	// Token: 0x0600421F RID: 16927 RVA: 0x0035301C File Offset: 0x0035201C
	public sprᥝ(sprᮗ A_0)
		: base(A_0.ᜥ(), 0U, 0U, 0U)
	{
		this.ᜃ = new sprᮗ.ᜀ(A_0.ᜀ().ᜀ());
		for (int i = 0; i < A_0.ᜀ().ᜀ(); i++)
		{
			this.ᜃ.ᜁ(0);
		}
		this.ᜄ = A_0;
	}

	// Token: 0x06004220 RID: 16928 RVA: 0x00353090 File Offset: 0x00352090
	internal new void ᜀ(spr\u2435 A_0)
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
		A_0.ᜇ().ᜀ.ᜁ(this);
		A_0.ᜇ().ᜁ.ᜁ(this);
		A_0.ᜇ().ᜂ.ᜁ(this);
	}

	// Token: 0x06004221 RID: 16929 RVA: 0x00353108 File Offset: 0x00352108
	internal override sprᮗ.ᜀ ᜀ()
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
		this.ᜁ();
		return this.ᜃ;
	}

	// Token: 0x06004222 RID: 16930 RVA: 0x00353150 File Offset: 0x00352150
	private new void ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
				{
					if (false)
					{
					}
					object obj;
					switch (num)
					{
					case 0:
						goto IL_01B0;
					case 1:
						try
						{
							num = 8;
							for (;;)
							{
								int num3;
								switch (num)
								{
								case 0:
									this.ᜂ = false;
									num = 3;
									continue;
								case 1:
									goto IL_00B5;
								case 2:
								{
									uint num2 = 0U;
									num3 = 0;
									num = 1;
									continue;
								}
								case 3:
									goto IL_019A;
								case 4:
								{
									if (num3 >= this.ᜃ.ᜀ())
									{
										num = 0;
										continue;
									}
									uint num2;
									this.ᜃ.ᜀ(num3, num2);
									num = 7;
									continue;
								}
								case 5:
									goto IL_00E9;
								case 6:
								{
									uint num2;
									this.ᜃ.ᜀ(num3, num2);
									uint num4 = this.ᜄ.ᜀ().ᜀ(num3);
									uint num5 = this.ᜄ.ᜀ().ᜀ(num3 + 1) - num4;
									num2 += num5;
									num = 5;
									continue;
								}
								case 7:
									if (this.ᜀ.ᜈ().ᜀ(num3))
									{
										num = 6;
										continue;
									}
									goto IL_00E9;
								case 9:
									goto IL_01A6;
								case 10:
									goto IL_00B5;
								}
								if (this.ᜂ)
								{
									num = 2;
									continue;
								}
								goto IL_019A;
								IL_00B5:
								num = 4;
								continue;
								IL_00E9:
								num3++;
								num = 10;
								continue;
								IL_019A:
								num = 9;
							}
							IL_01A6:
							return;
						}
						finally
						{
							Monitor.Exit(obj);
						}
						goto IL_01B0;
					}
					if (this.ᜂ)
					{
						num = 0;
						break;
					}
					return;
					IL_01B0:
					if (true)
					{
					}
					Monitor.Enter(obj = this.ᜁ);
					num = 1;
					break;
				}
				}
			}
			return;
		}
		}
	}

	// Token: 0x06004223 RID: 16931 RVA: 0x0035335C File Offset: 0x0035235C
	public new void ᜀ(object A_0, spr᮲ A_1)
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
		this.ᜂ = true;
	}

	// Token: 0x06004224 RID: 16932 RVA: 0x003533A0 File Offset: 0x003523A0
	public new void ᜀ(object A_0)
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
		this.ᜂ = true;
	}

	// Token: 0x06004225 RID: 16933 RVA: 0x003533E4 File Offset: 0x003523E4
	public new void ᜁ(object A_0, spr᮲ A_1)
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
		this.ᜂ = true;
	}

	// Token: 0x0400301D RID: 12317
	private new spr\u2435 ᜀ;

	// Token: 0x0400301E RID: 12318
	private new object ᜁ = new object();

	// Token: 0x0400301F RID: 12319
	private bool ᜂ = true;

	// Token: 0x04003020 RID: 12320
	private sprᮗ.ᜀ ᜃ;

	// Token: 0x04003021 RID: 12321
	private sprᮗ ᜄ;
}
