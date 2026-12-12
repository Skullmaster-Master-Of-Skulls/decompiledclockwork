using System;
using System.Collections;

// Token: 0x02000B39 RID: 2873
internal class spr\u232C
{
	// Token: 0x060059D4 RID: 22996 RVA: 0x0048347C File Offset: 0x0048247C
	internal static void ᜀ(spr\u1DB3 A_0, ArrayList A_1, sprᶃ A_2)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				if (true)
				{
				}
				ICollection collection = sprἧ.ᜀ(A_1);
				int num = 1;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (collection.Count == 0)
						{
							num = 0;
							continue;
						}
						goto IL_0146;
					case 2:
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									spr\u237C spr_u237C = (spr\u237C)enumerator.Current;
									spr\u25BF spr_u25BF = spr_u237C.ᜂ(A_2.ᜇ());
									arrayList.Add(spr_u25BF);
									num = 0;
									continue;
								}
								case 3:
									IL_00ED:
									num = 4;
									continue;
								case 4:
									goto IL_00FB;
								}
								IL_00B3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00ED;
								default:
									if (false)
									{
									}
									num = 2;
									continue;
								}
								goto IL_00B3;
							}
							IL_00FB:
							goto IL_0166;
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
										goto IL_0143;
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
										goto IL_0145;
									}
									break;
								}
							}
							IL_0143:
							IL_0145:;
						}
						goto IL_0146;
					}
					break;
					IL_0146:
					arrayList = new ArrayList();
					enumerator = collection.GetEnumerator();
					num = 2;
				}
			}
			return;
			IL_0166:
			spr\u232E[] array = new spr\u232E[arrayList.Count];
			arrayList.CopyTo(array);
			A_0.ᜀ(array);
			return;
		}
		}
	}
}
