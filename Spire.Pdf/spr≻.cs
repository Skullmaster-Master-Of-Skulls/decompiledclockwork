using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020006DE RID: 1758
internal class spr\u227B : spr៤
{
	// Token: 0x060033E3 RID: 13283 RVA: 0x002A9394 File Offset: 0x002A8394
	public spr\u227B(spr\u20DA A_0)
	{
		int num = 7;
		this.ᜂ = PdfNamedAction.b("ﺄ랆\uf488풊\uf68c뺎\uec90", num);
		this.ᜃ = new Hashtable();
		base..ctor(A_0);
		this.ᜀ(0, 3, 4);
		this.ᜀ(1, 0, 4);
		this.ᜀ(3, 1, 4);
	}

	// Token: 0x060033E4 RID: 13284 RVA: 0x002A93EC File Offset: 0x002A83EC
	private void ᜀ(int A_0, int A_1, int A_2)
	{
		spr\u227B.ᜀ ᜀ;
		string text;
		for (;;)
		{
			for (;;)
			{
				ᜀ = new spr\u227B.ᜀ((ushort)A_0, (ushort)A_1, A_2);
				text = this.ᜀ((ushort)A_0, (ushort)A_1);
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (!this.ᜃ.ContainsKey(text))
						{
							num = 2;
							continue;
						}
						goto IL_0096;
					case 1:
						goto IL_0094;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							this.ᜃ[text] = new ArrayList();
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
		}
		IL_0094:
		IL_0096:
		((ArrayList)this.ᜃ[text]).Add(ᜀ);
	}

	// Token: 0x060033E5 RID: 13285 RVA: 0x002A94A8 File Offset: 0x002A84A8
	public spr\u227B(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
	{
		int num = 7;
		this.ᜂ = PdfNamedAction.b("ﺄ랆\uf488풊\uf68c뺎\uec90", num);
		this.ᜃ = new Hashtable();
		base..ctor(A_0, A_1, A_2, A_3);
	}

	// Token: 0x060033E6 RID: 13286 RVA: 0x002A94E8 File Offset: 0x002A84E8
	public sprᾄ[] ᜁ(ushort A_0, ushort A_1)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				base.ᜧ();
				string text = this.ᜀ(A_0, A_1);
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00F2;
					case 1:
					{
						int num2;
						spr\u227B.ᜀ[] array;
						if (num2 >= array.Length)
						{
							num = 4;
							continue;
						}
						spr\u227B.ᜀ ᜀ = array[num2];
						arrayList.Add(ᜀ.ᜅ);
						num2++;
						num = 0;
						continue;
					}
					case 2:
						goto IL_0066;
					case 3:
						goto IL_00F2;
					case 4:
						goto IL_0115;
					case 5:
					{
						if (!this.ᜃ.ContainsKey(text))
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						spr\u227B.ᜀ[] array2 = (spr\u227B.ᜀ[])((ArrayList)this.ᜃ[text]).ToArray(typeof(spr\u227B.ᜀ));
						arrayList = new ArrayList();
						spr\u227B.ᜀ[] array = array2;
						int num2 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					}
					}
					break;
					IL_00F2:
					num = 1;
				}
			}
			IL_0066:
			return new sprᾄ[0];
			IL_0115:
			return (sprᾄ[])arrayList.ToArray(typeof(sprᾄ));
		}
		}
	}

	// Token: 0x060033E7 RID: 13287 RVA: 0x002A962C File Offset: 0x002A862C
	public sprᾄ ᜀ()
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				base.ᜧ();
				arrayList = new ArrayList();
				bool flag = false;
				IEnumerator enumerator = this.ᜃ.Keys.GetEnumerator();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (arrayList.Count > 0)
						{
							num = 1;
							continue;
						}
						goto IL_0453;
					case 1:
						goto IL_006C;
					case 2:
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
										num = 6;
										continue;
									}
									string text = (string)enumerator.Current;
									IEnumerator enumerator2 = ((ArrayList)this.ᜃ[text]).GetEnumerator();
									num = 5;
									continue;
								}
								case 3:
									if (!flag)
									{
										num = 2;
										continue;
									}
									goto IL_03E4;
								case 4:
									goto IL_03F0;
								case 5:
									try
									{
										num = 17;
										for (;;)
										{
											switch (num)
											{
											case 0:
												goto IL_0396;
											case 1:
											{
												sprᾄ ᜅ;
												arrayList.Add(ᜅ);
												num = 20;
												continue;
											}
											case 2:
											{
												ushort num2;
												if (num2 == 4)
												{
													num = 9;
													continue;
												}
												sprᾄ ᜅ;
												arrayList.Add(ᜅ);
												num = 18;
												continue;
											}
											case 3:
												num = 10;
												continue;
											case 4:
											{
												ushort num3;
												switch (num3)
												{
												case 0:
												{
													sprᾄ ᜅ;
													ushort num2 = ᜅ.ᜀ();
													num = 2;
													continue;
												}
												case 1:
													goto IL_0191;
												case 2:
												{
													sprᾄ ᜅ;
													arrayList.Add(ᜅ);
													num = 21;
													continue;
												}
												case 3:
													num = 7;
													continue;
												default:
													num = 3;
													continue;
												}
												break;
											}
											case 6:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num = 12;
													continue;
												}
												spr\u227B.ᜀ ᜀ = (spr\u227B.ᜀ)enumerator2.Current;
												sprᾄ ᜅ = ᜀ.ᜅ;
												ushort num3 = ᜅ.ᜁ();
												num = 4;
												continue;
											}
											case 7:
											{
												sprᾄ ᜅ;
												if (ᜅ.ᜀ() == 0)
												{
													num = 11;
													continue;
												}
												num = 14;
												continue;
											}
											case 8:
												goto IL_0191;
											case 9:
											{
												sprᾄ ᜅ;
												arrayList.Insert(0, ᜅ);
												num = 22;
												continue;
											}
											case 10:
												goto IL_0191;
											case 11:
											{
												sprᾄ ᜅ;
												arrayList.Insert(0, ᜅ);
												flag = true;
												num = 13;
												continue;
											}
											case 12:
												goto IL_038A;
											case 13:
												goto IL_0191;
											case 14:
											{
												sprᾄ ᜅ;
												if (ᜅ.ᜀ() == 1)
												{
													num = 1;
													continue;
												}
												num = 16;
												continue;
											}
											case 15:
											{
												sprᾄ ᜅ;
												arrayList.Insert(0, ᜅ);
												flag = true;
												num = 8;
												continue;
											}
											case 16:
												switch ((1 == 1) ? 1 : 0)
												{
												case 0:
												case 2:
													break;
												default:
												{
													if (false)
													{
													}
													sprᾄ ᜅ;
													if (ᜅ.ᜀ() == 10)
													{
														num = 15;
														continue;
													}
													goto IL_0191;
												}
												}
												break;
											case 18:
												goto IL_0191;
											case 19:
												if (!flag)
												{
													num = 5;
													continue;
												}
												goto IL_038A;
											case 20:
												goto IL_0191;
											case 21:
												goto IL_0191;
											case 22:
												goto IL_0191;
											}
											goto IL_018C;
											IL_0191:
											num = 19;
											continue;
											IL_01AB:
											num = 6;
											continue;
											IL_018C:
											goto IL_01AB;
											IL_038A:
											num = 0;
										}
										IL_0396:
										goto IL_00DE;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator2;
											IDisposable disposable = enumerator2 as IDisposable;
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
													goto IL_03E1;
												case 2:
													if (disposable != null)
													{
														num = 0;
														continue;
													}
													goto IL_03E3;
												}
												break;
											}
										}
										IL_03E1:
										IL_03E3:;
									}
									goto IL_03E4;
									IL_00DE:
									num = 3;
									continue;
								case 6:
									goto IL_03E4;
								}
								IL_00F8:
								num = 0;
								continue;
								goto IL_00F8;
								IL_03E4:
								num = 4;
							}
							IL_03F0:
							goto IL_004E;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable2 = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable2.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_043B;
									case 2:
										if (disposable2 != null)
										{
											num = 0;
											continue;
										}
										goto IL_0445;
									}
									break;
								}
							}
							IL_043B:
							if (true)
							{
							}
							IL_0445:;
						}
						goto IL_0446;
						IL_004E:
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_006C:
			IL_0446:
			return (sprᾄ)arrayList[0];
			IL_0453:
			return null;
		}
		}
	}

	// Token: 0x060033E8 RID: 13288 RVA: 0x002A9AC4 File Offset: 0x002A8AC4
	internal override void ᜀ(spr\u2545 A_0)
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
		base.ᜀ(A_0);
	}

	// Token: 0x060033E9 RID: 13289 RVA: 0x002A9B08 File Offset: 0x002A8B08
	protected override void ᜁ(spr\u2545 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				base.ᜁ(A_0);
				int num = 12;
				for (;;)
				{
					sprᾄ sprᾄ;
					ushort num4;
					spr\u227B.ᜀ ᜀ;
					string text;
					int num6;
					long num8;
					ushort num9;
					switch (num)
					{
					case 0:
						goto IL_0141;
					case 1:
						return;
					case 2:
					{
						sprᾄ.ᜀ(A_0);
						ushort num2;
						ushort num3;
						ᜀ = new spr\u227B.ᜀ(num2, num3, (int)num4);
						ᜀ.ᜅ = sprᾄ;
						text = this.ᜀ(num2, num3);
						num = 10;
						continue;
					}
					case 3:
						goto IL_025B;
					case 4:
						goto IL_00A7;
					case 5:
						A_0.ᜄ();
						num = 23;
						continue;
					case 6:
						goto IL_00A7;
					case 7:
						goto IL_00A7;
					case 8:
						goto IL_00A7;
					case 9:
						goto IL_00A7;
					case 10:
						if (!this.ᜃ.ContainsKey(text))
						{
							num = 13;
							continue;
						}
						goto IL_0141;
					case 11:
					{
						A_0.ᜀ((long)((ulong)base.ᜨ()));
						A_0.ᜄ();
						ushort num5 = A_0.ᜄ();
						num6 = 0;
						num = 3;
						continue;
					}
					case 12:
						if (!base.ᜤ())
						{
							num = 11;
							continue;
						}
						return;
					case 13:
						this.ᜃ[text] = new ArrayList();
						num = 0;
						continue;
					case 14:
						num = 4;
						continue;
					case 15:
						goto IL_00A7;
					case 16:
						goto IL_01F3;
					case 17:
					{
						ushort num5;
						if (num6 >= (int)num5)
						{
							num = 1;
							continue;
						}
						if (true)
						{
						}
						ushort num2 = A_0.ᜄ();
						ushort num3 = A_0.ᜄ();
						uint num7 = A_0.ᜑ();
						num8 = A_0.ᜊ();
						A_0.ᜀ((long)((ulong)(base.ᜨ() + num7)));
						num4 = A_0.ᜄ();
						num = 19;
						continue;
					}
					case 18:
						switch (num9)
						{
						case 0:
						{
							ushort num2;
							ushort num3;
							sprᾄ = new spr\u21E6(num2, num3);
							num = 8;
							continue;
						}
						case 1:
						case 3:
						case 5:
						case 7:
						case 9:
						case 11:
							goto IL_00A7;
						case 2:
						{
							ushort num2;
							ushort num3;
							sprᾄ = new spr\u23AD(num2, num3);
							num = 9;
							continue;
						}
						case 4:
						{
							ushort num2;
							ushort num3;
							sprᾄ = new sprἊ(num2, num3);
							num = 22;
							continue;
						}
						case 6:
						{
							ushort num2;
							ushort num3;
							sprᾄ = new sprᱷ(num2, num3);
							num = 7;
							continue;
						}
						case 8:
						{
							ushort num2;
							ushort num3;
							sprᾄ = new sprℤ(num2, num3);
							break;
						}
						case 10:
						{
							ushort num2;
							ushort num3;
							sprᾄ = new sprᝰ(num2, num3);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num = 15;
								continue;
							}
							break;
						}
						case 12:
						{
							ushort num2;
							ushort num3;
							sprᾄ = new sprᬲ(num2, num3);
							num = 20;
							continue;
						}
						default:
							num = 14;
							continue;
						}
						num = 6;
						continue;
					case 19:
						if (num4 > 6)
						{
							num = 5;
							continue;
						}
						goto IL_00E2;
					case 20:
						goto IL_00A7;
					case 21:
						goto IL_025B;
					case 22:
						goto IL_00A7;
					case 23:
						goto IL_00E2;
					case 24:
						if (sprᾄ != null)
						{
							num = 2;
							continue;
						}
						goto IL_01F3;
					}
					break;
					IL_00A7:
					num = 24;
					continue;
					IL_00E2:
					sprᾄ = null;
					num9 = num4;
					num = 18;
					continue;
					IL_0141:
					((ArrayList)this.ᜃ[text]).Add(ᜀ);
					num = 16;
					continue;
					IL_01F3:
					A_0.ᜀ(num8);
					num6++;
					num = 21;
					continue;
					IL_025B:
					num = 17;
				}
			}
			return;
		}
	}

	// Token: 0x060033EA RID: 13290 RVA: 0x002A9EB4 File Offset: 0x002A8EB4
	internal void ᜂ(ushort A_0, ushort A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = this.ᜃ.Keys.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										num = 3;
										continue;
									}
									break;
								case 3:
									goto IL_0138;
								case 4:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 1;
										continue;
									}
									spr\u227B.ᜀ ᜀ = (spr\u227B.ᜀ)enumerator2.Current;
									ᜀ.ᜅ.ᜀ(A_0, A_1);
									num = 0;
									continue;
								}
								}
								IL_00D0:
								num = 4;
								continue;
								goto IL_00D0;
							}
							IL_0138:
							break;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_0184;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0182;
									}
									break;
								}
							}
							IL_0182:
							IL_0184:;
						}
						goto IL_0185;
					case 1:
						goto IL_0185;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						string text = (string)enumerator.Current;
						IEnumerator enumerator2 = ((ArrayList)this.ᜃ[text]).GetEnumerator();
						num = 0;
						continue;
					}
					case 4:
						goto IL_0191;
					}
					IL_0089:
					num = 2;
					continue;
					goto IL_0089;
					IL_0185:
					num = 4;
				}
				IL_0191:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_01D8;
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
							goto IL_01DA;
						}
						break;
					}
				}
				IL_01D8:
				IL_01DA:;
			}
			return;
		}
		}
	}

	// Token: 0x060033EB RID: 13291 RVA: 0x002AA0D0 File Offset: 0x002A90D0
	internal override void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 1:
					goto IL_0049;
					try
					{
						for (;;)
						{
							IL_0049:
							spr\u21CE spr_u21CE = new spr\u21CE(memoryStream, true);
							try
							{
								for (;;)
								{
									ArrayList arrayList = new ArrayList();
									IEnumerator enumerator = this.ᜃ.Keys.GetEnumerator();
									num = 2;
									for (;;)
									{
										spr\u227B.ᜀ[] array;
										int num3;
										int num4;
										switch (num)
										{
										case 0:
											goto IL_00C8;
										case 1:
										{
											int num2 = 0;
											num = 9;
											continue;
										}
										case 2:
											try
											{
												num = 3;
												for (;;)
												{
													switch (num)
													{
													case 0:
														try
														{
															num = 2;
															for (;;)
															{
																switch (num)
																{
																case 0:
																{
																	IEnumerator enumerator2;
																	if (!enumerator2.MoveNext())
																	{
																		num = 4;
																		continue;
																	}
																	spr\u227B.ᜀ ᜀ = (spr\u227B.ᜀ)enumerator2.Current;
																	arrayList.Add(ᜀ);
																	num = 1;
																	continue;
																}
																case 3:
																	goto IL_022A;
																case 4:
																	num = 3;
																	continue;
																}
																IL_0204:
																num = 0;
																continue;
																goto IL_0204;
															}
															IL_022A:;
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
																		disposable.Dispose();
																		num = 2;
																		continue;
																	case 1:
																		if (disposable != null)
																		{
																			num = 0;
																			continue;
																		}
																		goto IL_0274;
																	case 2:
																		goto IL_0272;
																	}
																	break;
																}
															}
															IL_0272:
															IL_0274:;
														}
														break;
													case 1:
													{
														if (!enumerator.MoveNext())
														{
															num = 4;
															continue;
														}
														string text = (string)enumerator.Current;
														IEnumerator enumerator2 = ((ArrayList)this.ᜃ[text]).GetEnumerator();
														num = 0;
														continue;
													}
													case 2:
														goto IL_02A7;
													case 4:
														num = 2;
														continue;
													}
													IL_0275:
													num = 1;
													continue;
													goto IL_0275;
												}
												IL_02A7:
												goto IL_011D;
											}
											finally
											{
												for (;;)
												{
													IDisposable disposable2 = enumerator as IDisposable;
													num = 2;
													for (;;)
													{
														switch (num)
														{
														case 0:
															disposable2.Dispose();
															num = 1;
															continue;
														case 1:
															goto IL_02F2;
														case 2:
															if (disposable2 != null)
															{
																num = 0;
																continue;
															}
															goto IL_02F4;
														}
														break;
													}
												}
												IL_02F2:
												IL_02F4:;
											}
											goto IL_02F5;
											IL_011D:
											array = (spr\u227B.ᜀ[])arrayList.ToArray(typeof(spr\u227B.ᜀ));
											spr_u21CE.ᜁ(0);
											spr_u21CE.ᜁ((ushort)array.Length);
											num3 = 0;
											num4 = 0;
											num = 0;
											continue;
										case 3:
											goto IL_00C8;
										case 4:
											base.ᜀ(spr_u21CE, memoryStream, out A_0, out A_1, out A_2);
											num = 7;
											continue;
										case 5:
										{
											int num2;
											if (num2 >= array.Length)
											{
												num = 4;
												continue;
											}
											spr_u21CE.ᜀ(array[num2].ᜃ);
											num2++;
											num = 8;
											continue;
										}
										case 6:
											if (num4 >= array.Length)
											{
												num = 1;
												continue;
											}
											goto IL_02F5;
										case 7:
											goto IL_036F;
										case 8:
											goto IL_00AA;
										case 9:
											goto IL_00AA;
										}
										break;
										IL_00AA:
										num = 5;
										continue;
										IL_00C8:
										num = 6;
										continue;
										IL_02F5:
										array[num4].ᜀ();
										spr_u21CE.ᜁ(array[num4].ᜀ);
										spr_u21CE.ᜁ(array[num4].ᜁ);
										uint num5 = (uint)(4 + array.Length * 8 + num3);
										spr_u21CE.ᜀ(num5);
										num3 += (int)array[num4].ᜄ;
										num4++;
										num = 3;
									}
								}
								IL_036F:;
							}
							finally
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_03AC;
									case 1:
										((IDisposable)spr_u21CE).Dispose();
										num = 0;
										continue;
									}
									if (spr_u21CE == null)
									{
										break;
									}
									num = 1;
								}
								IL_03AC:;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_03C5;
							}
						}
						IL_03C5:
						if (false)
						{
						}
						return;
					}
					finally
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_040B;
							case 2:
								((IDisposable)memoryStream).Dispose();
								num = 1;
								continue;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 2;
						}
						IL_040B:;
					}
					goto IL_040E;
				case 2:
					return;
				case 3:
					goto IL_040E;
				}
				if (base.ᜤ())
				{
					num = 3;
					continue;
				}
				base.ᜀ(out A_0, out A_1, out A_2);
				num = 2;
				continue;
				IL_040E:
				if (true)
				{
				}
				memoryStream = new MemoryStream();
				num = 1;
			}
			return;
		}
		}
	}

	// Token: 0x060033EC RID: 13292 RVA: 0x002AA590 File Offset: 0x002A9590
	private string ᜀ(ushort A_0, ushort A_1)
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
		return string.Format(this.ᜂ, A_0, A_1);
	}

	// Token: 0x04002872 RID: 10354
	public new const string ᜀ = "cmap";

	// Token: 0x04002873 RID: 10355
	public new const string ᜁ = "cmap";

	// Token: 0x04002874 RID: 10356
	private string ᜂ;

	// Token: 0x04002875 RID: 10357
	private Hashtable ᜃ;

	// Token: 0x020006DF RID: 1759
	private new class ᜀ
	{
		// Token: 0x060033ED RID: 13293 RVA: 0x002AA5E4 File Offset: 0x002A95E4
		public ᜀ(ushort A_0, ushort A_1, int A_2)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜂ = A_2;
			this.ᜅ = new sprἊ(A_0, A_1);
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x002AA61C File Offset: 0x002A961C
		public void ᜀ()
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
			this.ᜅ.ᜀ(out this.ᜃ, out this.ᜄ);
		}

		// Token: 0x04002876 RID: 10358
		public ushort ᜀ;

		// Token: 0x04002877 RID: 10359
		public ushort ᜁ;

		// Token: 0x04002878 RID: 10360
		public int ᜂ;

		// Token: 0x04002879 RID: 10361
		public byte[] ᜃ;

		// Token: 0x0400287A RID: 10362
		public uint ᜄ;

		// Token: 0x0400287B RID: 10363
		public sprᾄ ᜅ;
	}
}
