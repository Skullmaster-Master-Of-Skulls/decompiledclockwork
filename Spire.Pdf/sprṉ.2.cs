using System;
using System.Collections;

// Token: 0x020009DF RID: 2527
internal class sprṉ : sprᲗ
{
	// Token: 0x06004DD6 RID: 19926 RVA: 0x003F075C File Offset: 0x003EF75C
	public sprṉ(sprᱣ A_0, spr\u1B7F A_1)
	{
		this.ᜁ = new spr\u1714(A_0.ᜁ());
		this.ᜀ = sprṉ.ᜀ(A_0, A_1);
	}

	// Token: 0x06004DD7 RID: 19927 RVA: 0x003F0790 File Offset: 0x003EF790
	public spr\u20DC[] ᜀ()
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

	// Token: 0x06004DD8 RID: 19928 RVA: 0x003F07D4 File Offset: 0x003EF7D4
	public spr\u1B65 ᜁ()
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

	// Token: 0x06004DD9 RID: 19929 RVA: 0x003F0818 File Offset: 0x003EF818
	private static spr\u20DC[] ᜀ(sprᱣ A_0, spr\u1B7F A_1)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList = new ArrayList();
			IEnumerator enumerator = A_0.ᜂ().GetEnumerator();
			try
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						num = 2;
						continue;
					case 2:
						goto IL_0094;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						spr\u2150 spr_u = (spr\u2150)enumerator.Current;
						arrayList.Add(new sprᲑ(spr_u, A_1));
						num = 4;
						continue;
					}
					}
					IL_006F:
					num = 3;
					continue;
					goto IL_006F;
				}
				IL_0094:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00F4;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00F6;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								num = 0;
								continue;
							}
							break;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_00F6;
						}
						break;
					}
				}
				IL_00F4:
				IL_00F6:;
			}
			if (true)
			{
			}
			return (spr\u20DC[])arrayList.ToArray(typeof(spr\u20DC));
		}
		}
	}

	// Token: 0x04003851 RID: 14417
	private readonly spr\u20DC[] ᜀ;

	// Token: 0x04003852 RID: 14418
	private readonly spr\u1714 ᜁ;
}
