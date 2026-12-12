using System;
using System.Collections;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Effects;

// Token: 0x020008EB RID: 2283
internal class sprἧ
{
	// Token: 0x06004690 RID: 18064 RVA: 0x00383EFC File Offset: 0x00382EFC
	internal static ICollection ᜀ(ArrayList A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			SortedList sortedList;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					if (A_0.Count == 0)
					{
						num = 4;
						continue;
					}
					goto IL_01EE;
				case 1:
					try
					{
						num = 1;
						for (;;)
						{
							spr\u1945 spr_u;
							switch (num)
							{
							case 0:
								goto IL_0188;
							case 2:
								num = 4;
								continue;
							case 3:
								if (!enumerator.MoveNext())
								{
									num = 11;
									continue;
								}
								spr_u = (spr\u1945)enumerator.Current;
								num = 5;
								continue;
							case 4:
								if (sortedList.ContainsKey(spr_u.ᜀ()))
								{
									num = 10;
									continue;
								}
								goto IL_009E;
							case 5:
								if (spr_u.ᜀ() != DmlEffectOrder.UnsupportedEffect)
								{
									num = 2;
									continue;
								}
								break;
							case 6:
								if (!sprἧ.ᜀ(spr_u))
								{
									num = 8;
									continue;
								}
								break;
							case 7:
								goto IL_009E;
							case 8:
								sortedList.Remove(spr_u.ᜀ());
								num = 7;
								continue;
							case 10:
								num = 6;
								continue;
							case 11:
								num = 0;
								continue;
							}
							goto IL_009C;
							IL_009E:
							sortedList.Add(spr_u.ᜀ(), spr_u);
							num = 9;
							continue;
							IL_00BB:
							num = 3;
							continue;
							IL_009C:
							goto IL_00BB;
						}
						IL_0188:
						goto IL_0235;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									IL_01BE:
									disposable.Dispose();
									num = 2;
									continue;
								case 1:
									if (disposable != null)
									{
										num = 0;
										continue;
									}
									goto IL_01D1;
								case 2:
									goto IL_01D1;
								}
								break;
								IL_01D1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_01BE;
								default:
									goto IL_01E7;
								}
							}
						}
						IL_01E7:
						if (false)
						{
						}
					}
					goto IL_01EE;
				case 2:
					num = 0;
					continue;
				case 4:
					goto IL_022C;
				}
				if (true)
				{
				}
				if (A_0 != null)
				{
					num = 2;
					continue;
				}
				break;
				IL_01EE:
				sortedList = new SortedList();
				enumerator = A_0.GetEnumerator();
				num = 1;
			}
			IL_022C:
			return new ArrayList(0);
			IL_0235:
			return sortedList.Values;
		}
		}
	}

	// Token: 0x06004691 RID: 18065 RVA: 0x00384160 File Offset: 0x00383160
	private static bool ᜀ(spr\u1945 A_0)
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
		bool flag = A_0 is spr\u1B39;
		return !flag;
	}
}
