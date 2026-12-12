using System;
using System.Collections;

// Token: 0x02000AA1 RID: 2721
internal class spr\u225A : sprᨵ
{
	// Token: 0x06005576 RID: 21878 RVA: 0x0044D88C File Offset: 0x0044C88C
	public spr\u225A(double[][] A_0, double[][] A_1)
	{
		this.ᜀ = new spr\u2475[A_0.Length];
		this.ᜁ = new spr\u2475[A_1.Length];
		for (int i = 0; i < A_0.Length; i++)
		{
			this.ᜀ[i] = new spr\u2475();
			for (int j = 0; j < A_0[i].Length; j++)
			{
				this.ᜀ[i].ᜀ(new spr\u2098(A_0[i][j], A_0[i][++j]));
			}
		}
		for (int k = 0; k < A_1.Length; k++)
		{
			this.ᜁ[k] = new spr\u2475();
			for (int l = 0; l < A_1[k].Length; l++)
			{
				this.ᜁ[k].ᜀ(new sprᜄ(A_1[k][l], A_1[k][++l]));
			}
		}
	}

	// Token: 0x06005577 RID: 21879 RVA: 0x0044D964 File Offset: 0x0044C964
	public spr\u2475[] ᜀ()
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

	// Token: 0x06005578 RID: 21880 RVA: 0x0044D9A8 File Offset: 0x0044C9A8
	public spr\u2475[] ᜁ()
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

	// Token: 0x06005579 RID: 21881 RVA: 0x0044D9EC File Offset: 0x0044C9EC
	public bool ᜀ(double A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2475[] array = this.ᜀ;
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 0;
							bool flag;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									num2 = 4;
									continue;
								case 2:
								{
									spr\u2098 spr_u;
									if (spr_u.ᜂ(A_0))
									{
										num2 = 5;
										continue;
									}
									break;
								}
								case 3:
									goto IL_00F9;
								case 4:
									goto IL_0127;
								case 5:
									flag = true;
									num2 = 3;
									continue;
								case 6:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 1;
										continue;
									}
									spr\u2098 spr_u = (spr\u2098)enumerator.Current;
									num2 = 2;
									continue;
								}
								}
								IL_00FE:
								num2 = 6;
								continue;
								goto IL_00FE;
							}
							IL_00F9:
							return flag;
							IL_0127:
							goto IL_02FB;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0172;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_0174;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_0172:
							IL_0174:;
						}
						goto Block_3;
						IL_02FB:
						num++;
						num2 = 1;
						continue;
					case 1:
						goto IL_0275;
					case 2:
						return false;
					case 3:
						goto IL_0074;
					case 4:
					{
						if (num >= array.Length)
						{
							num2 = 5;
							continue;
						}
						spr\u2475 spr_u2 = array[num];
						IEnumerator enumerator = spr_u2.GetEnumerator();
						num2 = 0;
						continue;
					}
					case 5:
					{
						if (true)
						{
						}
						spr\u2475[] array2 = this.ᜁ;
						num3 = 0;
						num2 = 3;
						continue;
					}
					case 6:
						goto IL_0275;
					case 7:
						goto IL_0175;
					case 8:
					{
						spr\u2475[] array2;
						if (num3 >= array2.Length)
						{
							num2 = 2;
							continue;
						}
						spr\u2475 spr_u3 = array2[num3];
						IEnumerator enumerator2 = spr_u3.GetEnumerator();
						num2 = 7;
						continue;
					}
					case 9:
						goto IL_0074;
					}
					break;
					IL_0074:
					num2 = 8;
					continue;
					IL_0275:
					num2 = 4;
					continue;
					Block_3:
					try
					{
						IL_0175:
						num2 = 3;
						bool flag;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 5;
								continue;
							case 1:
								goto IL_01F8;
							case 2:
							{
								spr\u2098 spr_u4;
								if (spr_u4.ᜂ(A_0))
								{
									num2 = 4;
									continue;
								}
								break;
							}
							case 4:
								flag = true;
								num2 = 1;
								continue;
							case 5:
								goto IL_0209;
							case 6:
							{
								IEnumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									num2 = 0;
									continue;
								}
								spr\u2098 spr_u4 = (spr\u2098)enumerator2.Current;
								num2 = 2;
								continue;
							}
							}
							IL_01CF:
							num2 = 6;
							continue;
							goto IL_01CF;
						}
						IL_01F8:
						return flag;
						IL_0209:
						goto IL_02C0;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator2;
							IDisposable disposable2 = enumerator2 as IDisposable;
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0242;
								case 1:
									if (disposable2 != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_0272;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0242;
									default:
										goto IL_026A;
									}
									break;
								}
								break;
								IL_0242:
								disposable2.Dispose();
								num2 = 2;
							}
						}
						IL_026A:
						if (false)
						{
						}
						IL_0272:;
					}
					return false;
					IL_02C0:
					num3++;
					num2 = 9;
				}
			}
			return false;
		}
	}

	// Token: 0x0600557A RID: 21882 RVA: 0x0044DD2C File Offset: 0x0044CD2C
	public double ᜁ(double A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2475[] array = this.ᜀ;
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0284;
					case 1:
						goto IL_0074;
					case 2:
						try
						{
							num2 = 1;
							double num3;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0130;
								case 2:
									goto IL_00FF;
								case 3:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 6;
										continue;
									}
									spr\u2098 spr_u = (spr\u2098)enumerator.Current;
									num2 = 5;
									continue;
								}
								case 4:
								{
									spr\u2098 spr_u;
									num3 = spr_u.ᜄ(A_0);
									num2 = 2;
									continue;
								}
								case 5:
								{
									spr\u2098 spr_u;
									if (spr_u.ᜂ(A_0))
									{
										num2 = 4;
										continue;
									}
									break;
								}
								case 6:
									num2 = 0;
									continue;
								}
								IL_0104:
								num2 = 3;
								continue;
								goto IL_0104;
							}
							IL_00FF:
							return num3;
							IL_0130:
							goto IL_030A;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_017D;
									case 1:
										goto IL_017B;
									case 2:
										disposable.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_017B:
							IL_017D:;
						}
						goto Block_3;
						IL_030A:
						num++;
						num2 = 3;
						continue;
					case 3:
						goto IL_0284;
					case 4:
						return A_0;
					case 5:
						goto IL_017E;
					case 6:
					{
						spr\u2475[] array2 = this.ᜁ;
						num4 = 0;
						if (true)
						{
						}
						num2 = 7;
						continue;
					}
					case 7:
						goto IL_0074;
					case 8:
					{
						if (num >= array.Length)
						{
							num2 = 6;
							continue;
						}
						spr\u2475 spr_u2 = array[num];
						IEnumerator enumerator = spr_u2.GetEnumerator();
						num2 = 2;
						continue;
					}
					case 9:
					{
						spr\u2475[] array2;
						if (num4 >= array2.Length)
						{
							num2 = 4;
							continue;
						}
						spr\u2475 spr_u3 = array2[num4];
						IEnumerator enumerator2 = spr_u3.GetEnumerator();
						num2 = 5;
						continue;
					}
					}
					break;
					IL_0074:
					num2 = 9;
					continue;
					IL_0284:
					num2 = 8;
					continue;
					Block_3:
					try
					{
						IL_017E:
						num2 = 2;
						double num3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								spr\u2098 spr_u4;
								num3 = spr_u4.ᜄ(A_0);
								num2 = 1;
								continue;
							}
							case 1:
								goto IL_0207;
							case 3:
								num2 = 6;
								continue;
							case 4:
							{
								IEnumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									num2 = 3;
									continue;
								}
								spr\u2098 spr_u4 = (spr\u2098)enumerator2.Current;
								num2 = 5;
								continue;
							}
							case 5:
							{
								spr\u2098 spr_u4;
								if (spr_u4.ᜂ(A_0))
								{
									num2 = 0;
									continue;
								}
								break;
							}
							case 6:
								goto IL_0218;
							}
							IL_01D8:
							num2 = 4;
							continue;
							goto IL_01D8;
						}
						IL_0207:
						return num3;
						IL_0218:
						goto IL_02CF;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator2;
							IDisposable disposable2 = enumerator2 as IDisposable;
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (disposable2 != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_0281;
								case 1:
									goto IL_0251;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0251;
									default:
										goto IL_0279;
									}
									break;
								}
								break;
								IL_0251:
								disposable2.Dispose();
								num2 = 2;
							}
						}
						IL_0279:
						if (false)
						{
						}
						IL_0281:;
					}
					return A_0;
					IL_02CF:
					num4++;
					num2 = 1;
				}
			}
			return A_0;
		}
	}

	// Token: 0x04003D08 RID: 15624
	private spr\u2475[] ᜀ;

	// Token: 0x04003D09 RID: 15625
	private spr\u2475[] ᜁ;
}
