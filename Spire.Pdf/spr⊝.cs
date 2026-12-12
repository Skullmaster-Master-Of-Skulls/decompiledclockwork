using System;
using System.Collections;

// Token: 0x02000AAF RID: 2735
internal class spr\u229D : spr\u1AB0
{
	// Token: 0x060055D9 RID: 21977 RVA: 0x004513F8 File Offset: 0x004503F8
	public override void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2435 spr_u = (spr\u2435)this.ᜀ;
				int num = 4;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 1:
								{
									sprᥲ sprᥲ;
									if (!spr_u.ᜇ().ᜂ(sprᥲ))
									{
										num = 4;
										continue;
									}
									break;
								}
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									sprᥲ sprᥲ = (sprᥲ)enumerator.Current;
									num = 1;
									continue;
								}
								case 4:
								{
									sprᥲ sprᥲ;
									spr_u.ᜇ().ᜄ(sprᥲ);
									num = 0;
									continue;
								}
								case 5:
									num = 6;
									continue;
								case 6:
									goto IL_016F;
								}
								IL_0143:
								num = 2;
								continue;
								goto IL_0143;
							}
							IL_016F:
							goto IL_03FE;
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
										goto IL_01BA;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_01BC;
									}
									break;
								}
							}
							IL_01BA:
							IL_01BC:;
						}
						goto Block_3;
					case 1:
						goto IL_01BD;
					case 2:
						spr_u.ᜇ().ᜄ(spr\u20B8.ᜀ);
						num = 3;
						continue;
					case 3:
						goto IL_0078;
					case 4:
						if (true)
						{
						}
						if (!spr_u.ᜇ().ᜂ(spr\u20B8.ᜀ))
						{
							num = 2;
							continue;
						}
						goto IL_0078;
					}
					break;
					Block_3:
					spr\u1FF1 spr_u1FF;
					spr\u1FF1 spr_u1FF2;
					IEnumerator enumerator3;
					try
					{
						IL_01BD:
						num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								try
								{
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 1:
										{
											sprᥲ sprᥲ2;
											if (!spr_u.ᜇ().ᜂ(sprᥲ2))
											{
												num = 8;
												continue;
											}
											break;
										}
										case 3:
										{
											sprᥲ sprᥲ2;
											if (!spr_u1FF.ᜂ(sprᥲ2))
											{
												num = 4;
												continue;
											}
											break;
										}
										case 4:
										{
											sprᥲ sprᥲ2;
											spr_u1FF.ᜄ(sprᥲ2);
											num = 2;
											continue;
										}
										case 5:
										{
											IEnumerator enumerator2;
											if (!enumerator2.MoveNext())
											{
												num = 7;
												continue;
											}
											sprᥲ sprᥲ2 = (sprᥲ)enumerator2.Current;
											num = 1;
											continue;
										}
										case 6:
											goto IL_033A;
										case 7:
											num = 6;
											continue;
										case 8:
											num = 3;
											continue;
										}
										IL_02D7:
										num = 5;
										continue;
										goto IL_02D7;
									}
									IL_033A:
									break;
								}
								finally
								{
									for (;;)
									{
										IL_0354:
										IEnumerator enumerator2;
										IDisposable disposable2 = enumerator2 as IDisposable;
										for (;;)
										{
											IL_035D:
											num = 1;
											for (;;)
											{
												switch (num)
												{
												case 0:
													goto IL_03A1;
												case 1:
													if (disposable2 != null)
													{
														num = 2;
														continue;
													}
													goto IL_03A3;
												case 2:
													switch ((1 == 1) ? 1 : 0)
													{
													case 0:
													case 2:
														goto IL_035D;
													default:
														if (false)
														{
														}
														disposable2.Dispose();
														num = 0;
														continue;
													}
													break;
												}
												goto IL_0354;
											}
										}
									}
									IL_03A1:
									IL_03A3:;
								}
								goto IL_03A4;
							case 1:
								if (spr_u1FF2.ᜁ() > 0)
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								goto IL_03A4;
							case 3:
							{
								IEnumerator enumerator2 = spr_u1FF2.ᜂ();
								num = 0;
								continue;
							}
							case 5:
								goto IL_03B0;
							case 6:
							{
								if (!enumerator3.MoveNext())
								{
									num = 2;
									continue;
								}
								sprᥲ sprᥲ3 = (sprᥲ)enumerator3.Current;
								spr_u1FF2.ᜃ();
								((sprᜠ)spr_u.ᜉ()).ᜀ(sprᥲ3, spr_u1FF2);
								num = 1;
								continue;
							}
							}
							IL_01F0:
							num = 6;
							continue;
							goto IL_01F0;
							IL_03A4:
							num = 5;
						}
						IL_03B0:
						goto IL_0065;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable3 = enumerator3 as IDisposable;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (disposable3 != null)
									{
										num = 1;
										continue;
									}
									goto IL_03FD;
								case 1:
									disposable3.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_03FB;
								}
								break;
							}
						}
						IL_03FB:
						IL_03FD:;
					}
					goto IL_03FE;
					IL_0065:
					enumerator = spr_u1FF.ᜂ();
					num = 0;
					continue;
					IL_0078:
					spr_u1FF2 = new spr\u1FF1();
					spr_u1FF = new spr\u1FF1();
					enumerator3 = spr_u.ᜇ().ᜂ();
					num = 1;
				}
			}
			IL_03FE:
			base.ᜀ();
			return;
		}
	}
}
