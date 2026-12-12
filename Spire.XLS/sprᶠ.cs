using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003DF RID: 991
internal class spr\u1DA0 : spr\u1AAC
{
	// Token: 0x06003BE1 RID: 15329 RVA: 0x00217024 File Offset: 0x00216024
	public spr\u1DA0(sprᝮ[] A_0, Dictionary<string, string> A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06003BE2 RID: 15330 RVA: 0x0021703C File Offset: 0x0021603C
	public static spr\u1DA0 ᜀ(IWorkbook A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			sprᝮ[] array;
			Dictionary<string, string> dictionary;
			for (;;)
			{
				array = new sprᝮ[A_0.Worksheets.Count];
				int num2 = 0;
				int num3 = 4;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num3)
					{
					case 0:
						goto IL_016A;
					case 1:
						goto IL_01CD;
					case 2:
						if (num2 >= A_0.Worksheets.Count)
						{
							num3 = 0;
							continue;
						}
						array[num2] = new sprᝮ(A_0.Worksheets[num2]);
						array[num2].ᜂ(A_0.Worksheets[num2].Name);
						num2++;
						num3 = 1;
						continue;
					case 3:
						for (;;)
						{
							try
							{
								num3 = 4;
								for (;;)
								{
									switch (num3)
									{
									case 1:
										goto IL_011C;
									case 2:
										num3 = 1;
										continue;
									case 3:
									{
										if (!enumerator.MoveNext())
										{
											num3 = 2;
											continue;
										}
										INamedRange namedRange = (INamedRange)enumerator.Current;
										dictionary.Add(namedRange.Scope + RecordTableEnumerator.b("筀", num) + namedRange.Name, namedRange.Value.Replace(RecordTableEnumerator.b("晀", num), ""));
										num3 = 0;
										continue;
									}
									}
									IL_0091:
									num3 = 3;
									continue;
									goto IL_0091;
								}
								IL_011C:
								goto IL_01F8;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num3 = 2;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											goto IL_0167;
										case 1:
											disposable.Dispose();
											num3 = 0;
											continue;
										case 2:
											if (disposable != null)
											{
												num3 = 1;
												continue;
											}
											goto IL_0169;
										}
										break;
									}
								}
								IL_0167:
								IL_0169:;
							}
							goto IL_016A;
							IL_01F8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_020E;
							}
						}
						break;
					case 4:
						if (true)
						{
						}
						goto IL_01CD;
					}
					break;
					IL_016A:
					dictionary = new Dictionary<string, string>();
					enumerator = A_0.Names.GetEnumerator();
					num3 = 3;
					continue;
					IL_01CD:
					num3 = 2;
				}
			}
			IL_020E:
			if (false)
			{
			}
			return new spr\u1DA0(array, dictionary);
		}
		}
	}

	// Token: 0x04001A09 RID: 6665
	public new IWorkbook ᜀ;
}
