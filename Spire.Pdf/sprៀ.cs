using System;
using System.Collections;
using System.Threading;

// Token: 0x020008E1 RID: 2273
internal class spr\u17C0 : sprᠩ
{
	// Token: 0x06004607 RID: 17927 RVA: 0x0037F0F8 File Offset: 0x0037E0F8
	public spr\u17C0()
	{
		this.ᜀ = new spr\u19DE();
	}

	// Token: 0x06004608 RID: 17928 RVA: 0x0037F124 File Offset: 0x0037E124
	public spr\u19DE ᜁ()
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

	// Token: 0x06004609 RID: 17929 RVA: 0x0037F168 File Offset: 0x0037E168
	public override spr\u2391 ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num;
			object obj;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_02CA:
				try
				{
					num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							spr\u2391 spr_u;
							try
							{
								num = 3;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0240;
									case 1:
										goto IL_024C;
									case 2:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										spr\u1BA9 spr_u1BA = (spr\u1BA9)enumerator.Current;
										sprἳ sprἳ = spr_u1BA.ᜀ();
										IEnumerator enumerator2 = spr_u1BA.ᜁ().ᜀ().ᜀ()
											.GetEnumerator();
										num = 4;
										continue;
									}
									case 4:
										try
										{
											num = 1;
											for (;;)
											{
												switch (num)
												{
												case 0:
													num = 3;
													continue;
												case 3:
													goto IL_01F2;
												case 4:
												{
													IEnumerator enumerator2;
													if (!enumerator2.MoveNext())
													{
														num = 0;
														continue;
													}
													sprẏ sprẏ = (sprẏ)enumerator2.Current;
													sprẏ sprẏ2 = (sprẏ)sprẏ.Clone();
													sprἳ sprἳ;
													sprẏ2.ᜀ(sprἳ);
													spr_u.ᜀ().ᜀ(sprẏ2);
													num = 2;
													continue;
												}
												}
												IL_01CC:
												num = 4;
												continue;
												goto IL_01CC;
											}
											IL_01F2:
											break;
										}
										finally
										{
											for (;;)
											{
												IEnumerator enumerator2;
												IDisposable disposable = enumerator2 as IDisposable;
												num = 1;
												for (;;)
												{
													switch (num)
													{
													case 0:
														goto IL_023D;
													case 1:
														if (disposable != null)
														{
															num = 2;
															continue;
														}
														goto IL_023F;
													case 2:
														disposable.Dispose();
														num = 0;
														continue;
													}
													break;
												}
											}
											IL_023D:
											IL_023F:;
										}
										goto IL_0240;
									}
									IL_0147:
									num = 2;
									continue;
									goto IL_0147;
									IL_0240:
									num = 1;
								}
								IL_024C:
								goto IL_00AF;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable2 = enumerator as IDisposable;
									num = 2;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_0297;
										case 1:
											disposable2.Dispose();
											num = 0;
											continue;
										case 2:
											if (disposable2 != null)
											{
												num = 1;
												continue;
											}
											goto IL_0299;
										}
										break;
									}
								}
								IL_0297:
								IL_0299:;
							}
							goto IL_029A;
							IL_00AF:
							this.ᜀ = spr_u;
							this.ᜁ = true;
							num = 2;
							continue;
						}
						case 1:
							goto IL_02A6;
						case 2:
							goto IL_029A;
						case 3:
						{
							spr\u2391 spr_u = new spr\u2391();
							IEnumerator enumerator = this.ᜁ().GetEnumerator();
							num = 0;
							continue;
						}
						}
						if (!this.ᜁ)
						{
							num = 3;
							continue;
						}
						IL_029A:
						num = 1;
					}
					IL_02A6:
					goto IL_02CF;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_02B0;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				IL_003D:
				switch (num)
				{
				case 0:
					goto IL_02CA;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					goto IL_006E;
				}
				if (this.ᜁ)
				{
					goto IL_02CF;
				}
				num = 2;
			}
			IL_006E:
			IL_02B0:
			Monitor.Enter(obj = this.ᜂ);
			num = 0;
			goto IL_003D;
			IL_02CF:
			return this.ᜀ;
		}
		}
	}

	// Token: 0x0400328E RID: 12942
	private new spr\u19DE ᜀ;

	// Token: 0x0400328F RID: 12943
	private new bool ᜁ;

	// Token: 0x04003290 RID: 12944
	private object ᜂ = new object();
}
