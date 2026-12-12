using System;
using System.Collections;

// Token: 0x020006A4 RID: 1700
internal abstract class spr\u230F : spr\u24CC
{
	// Token: 0x060031A2 RID: 12706 RVA: 0x0028E6F8 File Offset: 0x0028D6F8
	protected spr\u230F(Hashtable A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060031A3 RID: 12707 RVA: 0x0028E714 File Offset: 0x0028D714
	internal override void ᜀ(ArrayList A_0)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList = new ArrayList();
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 1:
					{
						int num2;
						if (this.ᜀ.ContainsKey(num2))
						{
							num = 6;
							continue;
						}
						break;
					}
					case 3:
						goto IL_01AA;
					case 5:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						int num2 = (int)enumerator.Current;
						num = 1;
						continue;
					}
					case 6:
					{
						int num2;
						arrayList.Add(this.ᜀ[num2]);
						num = 2;
						continue;
					}
					}
					IL_017C:
					num = 5;
					continue;
					goto IL_017C;
				}
				IL_01AA:
				goto IL_00E9;
			}
			finally
			{
				for (;;)
				{
					IL_01C4:
					IDisposable disposable = enumerator as IDisposable;
					for (;;)
					{
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_01F4;
							case 1:
								disposable.Dispose();
								num = 0;
								continue;
							case 2:
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_0212;
							}
							goto IL_01C4;
						}
						IL_01F4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_020A;
						}
					}
				}
				IL_020A:
				if (false)
				{
				}
				IL_0212:;
			}
			return;
			for (;;)
			{
				IL_00E9:
				IEnumerator enumerator2 = arrayList.GetEnumerator();
				try
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							if (!enumerator2.MoveNext())
							{
								num = 3;
								continue;
							}
							int num3 = (int)enumerator2.Current;
							A_0.Add(num3);
							num = 1;
							continue;
						}
						case 1:
							goto IL_0050;
						case 3:
							num = 4;
							continue;
						case 4:
							goto IL_009B;
						}
						goto IL_0046;
						IL_0050:
						num = 0;
						continue;
						IL_0046:
						if (true)
						{
						}
						goto IL_0050;
					}
					IL_009B:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable2 != null)
								{
									num = 1;
									continue;
								}
								goto IL_00E8;
							case 1:
								disposable2.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_00E6;
							}
							break;
						}
					}
					IL_00E6:
					IL_00E8:;
				}
			}
			return;
		}
		}
	}

	// Token: 0x0400276E RID: 10094
	private new readonly Hashtable ᜀ;
}
