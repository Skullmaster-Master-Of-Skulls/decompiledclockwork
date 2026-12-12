using System;
using System.IO;

// Token: 0x020009D6 RID: 2518
internal class sprὮ : spr\u19AE
{
	// Token: 0x06004D69 RID: 19817 RVA: 0x003EC9A0 File Offset: 0x003EB9A0
	public override void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				spr\u1AAA spr_u1AAA = this.ᜀ as spr\u1AAA;
				int num = 1;
				for (;;)
				{
					spr\u2232 spr_u2;
					switch (num)
					{
					case 0:
						try
						{
							for (;;)
							{
								spr\u1AAA spr_u1AAA2 = (spr\u1AAA)this.ᜀ;
								spr\u25F9 spr_u25F = (spr\u25F9)spr_u1AAA.ᜉ();
								num = 5;
								for (;;)
								{
									MemoryStream memoryStream;
									switch (num)
									{
									case 0:
									{
										try
										{
											spr\u20B2 spr_u20B = new spr\u20B2(this.ᜀ.ᜎ().ᜅ()[0].ᜁ(), 0L);
											try
											{
												spr\u2497 spr_u = new spr\u2497();
												byte[] array = spr_u20B.ᜁ(spr_u25F.ᜍ().ᜅ().ᜁ());
												memoryStream.Write(array, 0, array.Length);
												array = spr_u20B.ᜁ((int)(spr_u25F.ᜍ().ᜉ().ᜁ() - spr_u25F.ᜍ().ᜉ().ᜂ() + 1L));
												memoryStream.Write(array, 0, array.Length);
												sprᢰ sprᢰ = new sprᢰ(spr_u20B);
												sprὨ sprὨ = new sprὨ();
												sprᢰ.ᜀ(sprὨ);
												sprᲝ sprᲝ = new sprᲝ();
												sprᲝ.ᜀ(spr_u, sprὨ);
											}
											finally
											{
												num = 2;
												for (;;)
												{
													switch (num)
													{
													case 0:
														goto IL_029B;
													case 1:
														((IDisposable)spr_u20B).Dispose();
														num = 0;
														continue;
													}
													if (spr_u20B == null)
													{
														break;
													}
													num = 1;
												}
												IL_029B:;
											}
											goto IL_0170;
										}
										finally
										{
											num = 2;
											for (;;)
											{
												switch (num)
												{
												case 0:
													((IDisposable)memoryStream).Dispose();
													num = 1;
													continue;
												case 1:
													goto IL_02E0;
												}
												if (memoryStream == null)
												{
													break;
												}
												num = 0;
											}
											IL_02E0:;
										}
										goto IL_02E3;
										IL_0170:
										BinaryReader binaryReader = new BinaryReader(this.ᜀ.ᜎ().ᜅ()[0].ᜁ().ᜀ());
										num = 4;
										continue;
									}
									case 1:
										goto IL_014F;
									case 2:
										goto IL_030F;
									case 3:
										goto IL_02E3;
									case 4:
									{
										byte[] array2;
										try
										{
											BinaryReader binaryReader;
											array2 = binaryReader.ReadBytes((int)this.ᜀ.ᜎ().ᜅ()[0].ᜁ().ᜀ().Length);
											goto IL_02FB;
										}
										finally
										{
											num = 0;
											for (;;)
											{
												BinaryReader binaryReader;
												switch (num)
												{
												case 1:
													goto IL_014C;
												case 2:
													((IDisposable)binaryReader).Dispose();
													switch ((1 == 1) ? 1 : 0)
													{
													case 0:
													case 2:
														break;
													default:
														if (false)
														{
														}
														num = 1;
														continue;
													}
													break;
												}
												IL_0111:
												if (binaryReader != null)
												{
													num = 2;
													continue;
												}
												break;
												goto IL_0111;
											}
											IL_014C:;
										}
										goto IL_014F;
										IL_02FB:
										spr_u2.ᜀ(array2);
										num = 2;
										continue;
									}
									case 5:
										if (!spr_u1AAA2.ᜇ().ᜂ(spr\u17B4.ᜁ))
										{
											num = 1;
											continue;
										}
										goto IL_02E3;
									}
									break;
									IL_014F:
									spr_u1AAA2.ᜇ().ᜄ(spr\u17B4.ᜁ);
									num = 3;
									continue;
									IL_02E3:
									memoryStream = new MemoryStream();
									num = 0;
								}
							}
							IL_030F:
							return;
						}
						finally
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_034C;
								case 1:
									((IDisposable)spr_u2).Dispose();
									num = 0;
									continue;
								}
								if (spr_u2 == null)
								{
									break;
								}
								num = 1;
							}
							IL_034C:;
						}
						goto IL_034F;
					case 1:
						if (spr_u1AAA != null)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						goto IL_034F;
					}
					break;
					IL_034F:
					spr_u2 = new spr\u2232(this.ᜁ, false);
					num = 0;
				}
			}
			return;
		}
	}
}
