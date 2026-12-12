using System;
using System.Collections;

// Token: 0x02000787 RID: 1927
internal class sprᲑ : spr\u20DC
{
	// Token: 0x06003A55 RID: 14933 RVA: 0x002F2B64 File Offset: 0x002F1B64
	public sprᲑ(spr\u2150 A_0, spr\u1B7F A_1)
	{
		this.ᜁ = new spr\u1DDE(A_0.ᜂ());
		this.ᜀ = sprᲑ.ᜀ(A_0, A_1);
	}

	// Token: 0x06003A56 RID: 14934 RVA: 0x002F2B98 File Offset: 0x002F1B98
	public sprᢲ[] ᜀ()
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

	// Token: 0x06003A57 RID: 14935 RVA: 0x002F2BDC File Offset: 0x002F1BDC
	public spr\u1BFF ᜁ()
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

	// Token: 0x06003A58 RID: 14936 RVA: 0x002F2C20 File Offset: 0x002F1C20
	private static sprᢲ[] ᜀ(spr\u2150 A_0, spr\u1B7F A_1)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList = new ArrayList();
			IEnumerator enumerator = A_0.ᜁ().GetEnumerator();
			try
			{
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 6;
						continue;
					case 1:
					{
						spr\u2619 spr_u;
						if (spr_u is spr\u239F)
						{
							num = 8;
							continue;
						}
						break;
					}
					case 2:
					{
						spr\u2619 spr_u;
						if (spr_u is spr\u1CC0)
						{
							num = 9;
							continue;
						}
						num = 1;
						continue;
					}
					case 5:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						spr\u2619 spr_u = (spr\u2619)enumerator.Current;
						num = 2;
						continue;
					}
					case 6:
						goto IL_013A;
					case 8:
					{
						spr\u2619 spr_u;
						arrayList.Add(new spr\u1C3F((spr\u239F)spr_u, A_1));
						num = 4;
						continue;
					}
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							spr\u2619 spr_u;
							arrayList.Add(new sprᦸ((spr\u1CC0)spr_u, A_1));
							num = 3;
							continue;
						}
						}
						break;
					}
					IL_0098:
					num = 5;
					continue;
					IL_005C:
					goto IL_0098;
					goto IL_005C;
				}
				IL_013A:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_0180;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_017E;
						}
						break;
					}
				}
				IL_017E:
				IL_0180:;
			}
			if (true)
			{
			}
			return (sprᢲ[])arrayList.ToArray(typeof(sprᢲ));
		}
		}
	}

	// Token: 0x04002B09 RID: 11017
	private readonly sprᢲ[] ᜀ;

	// Token: 0x04002B0A RID: 11018
	private readonly spr\u1DDE ᜁ;
}
