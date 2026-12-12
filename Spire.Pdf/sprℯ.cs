using System;
using System.Collections;

// Token: 0x0200093D RID: 2365
internal class sprℯ
{
	// Token: 0x06004890 RID: 18576 RVA: 0x003A4230 File Offset: 0x003A3230
	internal static double ᜀ(ArrayList A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u20E2.ᜂ(A_0);
			double num = 0.0;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0097;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						double num3 = (double)enumerator.Current;
						num += num3;
						num2 = 3;
						continue;
					}
					case 4:
						num2 = 0;
						continue;
					}
					IL_0072:
					num2 = 2;
					continue;
					goto IL_0072;
				}
				IL_0097:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								break;
							}
							num2 = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00F9;
						case 2:
							goto IL_00F7;
						}
						break;
					}
				}
				IL_00F7:
				IL_00F9:;
			}
			return num / (double)A_0.Count;
		}
		}
	}

	// Token: 0x06004891 RID: 18577 RVA: 0x003A435C File Offset: 0x003A335C
	internal static void ᜁ(ArrayList A_0, out double A_1, out double A_2)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				spr\u20E2.ᜂ(A_0);
				arrayList = new ArrayList(A_0.Count);
				IEnumerator enumerator = A_0.GetEnumerator();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0.Count - 1 == 0)
						{
							num = 1;
							continue;
						}
						goto IL_0180;
					case 1:
						num = 3;
						continue;
					case 2:
						if (true)
						{
						}
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									double num2 = (double)enumerator.Current;
									arrayList.Add(num2 * num2);
									num = 0;
									continue;
								}
								case 3:
									goto IL_0117;
								case 4:
									num = 3;
									continue;
								}
								IL_00CC:
								num = 1;
								continue;
								goto IL_00CC;
							}
							IL_0117:
							goto IL_0078;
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
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											break;
										default:
											if (false)
											{
											}
											disposable.Dispose();
											break;
										}
										num = 1;
										continue;
									case 1:
										goto IL_017D;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_017F;
									}
									break;
								}
							}
							IL_017D:
							IL_017F:;
						}
						goto IL_0180;
						IL_0078:
						A_1 = sprℯ.ᜀ(A_0);
						num = 0;
						continue;
					case 3:
						goto IL_006A;
					case 4:
						goto IL_018C;
					}
					break;
					IL_0180:
					num = 4;
				}
			}
			IL_006A:
			double num3 = double.MaxValue;
			goto IL_019E;
			IL_018C:
			num3 = (double)(A_0.Count / (A_0.Count - 1));
			IL_019E:
			double num4 = num3;
			A_2 = Math.Sqrt((sprℯ.ᜀ(arrayList) - A_1 * A_1) * num4);
			return;
		}
		}
	}

	// Token: 0x06004892 RID: 18578 RVA: 0x003A4530 File Offset: 0x003A3530
	internal static double ᜀ(ArrayList A_0, out double A_1, out double A_2)
	{
		sprℯ.ᜁ(A_0, out A_1, out A_2);
		if (A_1 == 0.0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return 1.0;
			}
		}
		return A_2 / A_1;
	}
}
