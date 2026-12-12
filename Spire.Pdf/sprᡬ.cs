using System;
using System.Collections;
using System.Collections.Specialized;

// Token: 0x020006A6 RID: 1702
internal class sprᡬ : spr\u1ABD
{
	// Token: 0x060031A8 RID: 12712 RVA: 0x0028EB54 File Offset: 0x0028DB54
	public sprᡬ(string A_0, bool A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x060031A9 RID: 12713 RVA: 0x0028EB78 File Offset: 0x0028DB78
	public string ᜂ()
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

	// Token: 0x060031AA RID: 12714 RVA: 0x0028EBBC File Offset: 0x0028DBBC
	public bool ᜁ()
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

	// Token: 0x060031AB RID: 12715 RVA: 0x0028EC00 File Offset: 0x0028DC00
	internal override sprᣒ[] ᜀ()
	{
		sprᣒ[] array;
		try
		{
			switch (0)
			{
			default:
			{
				int num = 4;
				for (;;)
				{
					StringEnumerator enumerator;
					ArrayList arrayList;
					switch (num)
					{
					case 0:
						array = new sprᣒ[0];
						num = 2;
						continue;
					case 1:
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									string text = enumerator.Current;
									arrayList.Add(new spr\u1A6C(text));
									num = 4;
									continue;
								}
								case 2:
									goto IL_00DA;
								case 3:
									goto IL_00CF;
								case 4:
									goto IL_00B5;
								}
								goto IL_0078;
								IL_00B5:
								num = 0;
								continue;
								IL_0078:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_00CF:
									num = 2;
									break;
								default:
									if (false)
									{
									}
									goto IL_00B5;
								}
							}
							IL_00DA:
							goto IL_016A;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_0124;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_0126;
									}
									break;
								}
							}
							IL_0124:
							IL_0126:;
						}
						goto IL_0127;
						IL_016A:
						array = (sprᣒ[])arrayList.ToArray(typeof(sprᣒ));
						num = 3;
						continue;
					case 2:
						goto IL_0168;
					case 3:
						goto IL_018C;
					}
					if (!spr\u1CC6.ᜋ(this.ᜀ))
					{
						num = 0;
						continue;
					}
					IL_0127:
					arrayList = new ArrayList();
					enumerator = spr\u1CC6.ᜀ(this.ᜀ, this.ᜁ).GetEnumerator();
					num = 1;
				}
				IL_0168:
				IL_018C:
				break;
			}
			}
		}
		catch (Exception)
		{
			array = new sprᣒ[0];
		}
		if (true)
		{
		}
		return array;
	}

	// Token: 0x04002773 RID: 10099
	private new readonly string ᜀ;

	// Token: 0x04002774 RID: 10100
	private readonly bool ᜁ;
}
