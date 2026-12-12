using System;
using System.Collections;
using System.IO;

// Token: 0x02000962 RID: 2402
internal class sprἊ : sprᾄ
{
	// Token: 0x060049B4 RID: 18868 RVA: 0x003B3B4C File Offset: 0x003B2B4C
	public sprἊ()
		: base(3, 1)
	{
	}

	// Token: 0x060049B5 RID: 18869 RVA: 0x003B3B6C File Offset: 0x003B2B6C
	public sprἊ(ushort A_0, ushort A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060049B6 RID: 18870 RVA: 0x003B3B8C File Offset: 0x003B2B8C
	internal override void ᜀ(spr\u2545 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				ushort num = A_0.ᜄ();
				A_0.ᜄ();
				this.ᜀ = A_0.ᜄ() / 2;
				A_0.ᜄ();
				A_0.ᜄ();
				A_0.ᜄ();
				this.ᜁ = new ushort[(int)this.ᜀ];
				int num2 = 0;
				int num3 = 11;
				for (;;)
				{
					int num5;
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 >= this.ᜃ.Length)
						{
							num3 = 9;
							continue;
						}
						this.ᜃ[num4] = A_0.ᜄ();
						num4++;
						num3 = 8;
						continue;
					}
					case 1:
						goto IL_0211;
					case 2:
						if (num5 >= this.ᜂ.Length)
						{
							num3 = 15;
							continue;
						}
						this.ᜂ[num5] = A_0.ᜄ();
						num5++;
						num3 = 19;
						continue;
					case 3:
						goto IL_01C7;
					case 4:
					{
						if (true)
						{
						}
						int num6 = (int)((num - (8 * this.ᜀ + 16)) / 2);
						this.ᜄ = new ushort[num6];
						int num7 = 0;
						num3 = 18;
						continue;
					}
					case 5:
					{
						int num6;
						int num7;
						if (num7 >= num6)
						{
							num3 = 1;
							continue;
						}
						this.ᜄ[num7] = A_0.ᜄ();
						num7++;
						num3 = 17;
						continue;
					}
					case 6:
						goto IL_01C7;
					case 7:
					{
						int num8;
						if (num8 >= this.ᜅ.Length)
						{
							num3 = 4;
							continue;
						}
						this.ᜅ[num8] = A_0.ᜄ();
						num8++;
						num3 = 6;
						continue;
					}
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0118;
						default:
							if (false)
							{
							}
							goto IL_00ED;
						}
						break;
					case 9:
					{
						int num8 = 0;
						num3 = 3;
						continue;
					}
					case 10:
						if (num2 >= this.ᜁ.Length)
						{
							num3 = 13;
							continue;
						}
						this.ᜁ[num2] = A_0.ᜄ();
						num2++;
						num3 = 16;
						continue;
					case 11:
						goto IL_019C;
					case 12:
						goto IL_02AF;
					case 13:
						goto IL_0118;
					case 14:
						goto IL_00ED;
					case 15:
					{
						int num4 = 0;
						num3 = 14;
						continue;
					}
					case 16:
						goto IL_019C;
					case 17:
						goto IL_01F3;
					case 18:
						goto IL_01F3;
					case 19:
						goto IL_02AF;
					}
					break;
					IL_00ED:
					num3 = 0;
					continue;
					IL_0118:
					A_0.ᜄ();
					this.ᜂ = new ushort[(int)this.ᜀ];
					this.ᜃ = new ushort[(int)this.ᜀ];
					this.ᜅ = new ushort[(int)this.ᜀ];
					num5 = 0;
					num3 = 12;
					continue;
					IL_019C:
					num3 = 10;
					continue;
					IL_01C7:
					num3 = 7;
					continue;
					IL_01F3:
					num3 = 5;
					continue;
					IL_02AF:
					num3 = 2;
				}
			}
			IL_0211:
			base.ᜀ(A_0);
			return;
		}
	}

	// Token: 0x060049B7 RID: 18871 RVA: 0x003B3EAC File Offset: 0x003B2EAC
	internal override void ᜀ(ushort A_0, ushort A_1)
	{
		int num = 1;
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
					goto IL_0076;
				}
				break;
			case 2:
				this.ᜆ.Add(A_0, A_1);
				num = 0;
				continue;
			}
			IL_001C:
			if (true)
			{
			}
			if (!this.ᜆ.ContainsKey(A_0))
			{
				num = 2;
				continue;
			}
			return;
			goto IL_001C;
		}
		IL_0076:
		if (false)
		{
		}
	}

	// Token: 0x060049B8 RID: 18872 RVA: 0x003B3F44 File Offset: 0x003B2F44
	internal override void ᜀ(out byte[] A_0, out uint A_1)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				spr\u21CE spr_u21CE = new spr\u21CE(memoryStream, true);
				try
				{
					for (;;)
					{
						spr_u21CE.ᜁ(4);
						spr_u21CE.ᜁ(0);
						spr_u21CE.ᜁ(0);
						this.ᜀ(ushort.MaxValue, 0);
						int count = this.ᜆ.Count;
						spr_u21CE.ᜁ((ushort)(count * 2));
						ushort num = (ushort)(2.0 * Math.Pow(2.0, Math.Floor(Math.Log((double)count, 2.0))));
						spr_u21CE.ᜁ(num);
						spr_u21CE.ᜁ((ushort)Math.Log((double)((float)num / 2f), 2.0));
						spr_u21CE.ᜁ((ushort)(2 * count - (int)num));
						IEnumerator enumerator = this.ᜆ.Keys.GetEnumerator();
						int num2 = 2;
						for (;;)
						{
							IEnumerator enumerator4;
							switch (num2)
							{
							case 0:
								goto IL_01D1;
							case 1:
								goto IL_02C4;
							case 2:
							{
								try
								{
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 1:
										{
											if (!enumerator.MoveNext())
											{
												num2 = 4;
												continue;
											}
											ushort num3 = (ushort)enumerator.Current;
											spr_u21CE.ᜁ(num3);
											num2 = 2;
											continue;
										}
										case 3:
											goto IL_0435;
										case 4:
											num2 = 3;
											continue;
										}
										IL_040F:
										num2 = 1;
										continue;
										goto IL_040F;
									}
									IL_0435:;
								}
								finally
								{
									for (;;)
									{
										IDisposable disposable = enumerator as IDisposable;
										num2 = 2;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												disposable.Dispose();
												num2 = 1;
												continue;
											case 1:
												goto IL_047D;
											case 2:
												if (disposable != null)
												{
													num2 = 0;
													continue;
												}
												goto IL_047F;
											}
											break;
										}
									}
									IL_047D:
									IL_047F:;
								}
								spr_u21CE.ᜁ(0);
								IEnumerator enumerator2 = this.ᜆ.Keys.GetEnumerator();
								num2 = 1;
								continue;
							}
							case 3:
								goto IL_05B1;
							case 4:
								try
								{
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
										{
											IEnumerator enumerator3;
											if (!enumerator3.MoveNext())
											{
												num2 = 4;
												continue;
											}
											ushort num4 = (ushort)enumerator3.Current;
											int num6;
											int num5 = (count - num6 + num6) * 2;
											spr_u21CE.ᜁ((ushort)num5);
											num6++;
											num2 = 3;
											continue;
										}
										case 1:
											goto IL_0183;
										case 4:
											num2 = 1;
											continue;
										}
										IL_015D:
										num2 = 0;
										continue;
										goto IL_015D;
									}
									IL_0183:
									goto IL_037F;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator3;
										IDisposable disposable2 = enumerator3 as IDisposable;
										num2 = 1;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												disposable2.Dispose();
												num2 = 2;
												continue;
											case 1:
												if (disposable2 != null)
												{
													num2 = 0;
													continue;
												}
												goto IL_01D0;
											case 2:
												goto IL_01CE;
											}
											break;
										}
									}
									IL_01CE:
									IL_01D0:;
								}
								goto Block_4;
							case 5:
							{
								try
								{
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 2:
											num2 = 3;
											continue;
										case 3:
											goto IL_0519;
										case 4:
										{
											if (!enumerator4.MoveNext())
											{
												num2 = 2;
												continue;
											}
											ushort num7 = (ushort)enumerator4.Current;
											spr_u21CE.ᜁ(0);
											num2 = 1;
											continue;
										}
										}
										IL_04F3:
										num2 = 4;
										continue;
										goto IL_04F3;
									}
									IL_0519:;
								}
								finally
								{
									for (;;)
									{
										IDisposable disposable3 = enumerator4 as IDisposable;
										num2 = 0;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												if (disposable3 != null)
												{
													num2 = 2;
													continue;
												}
												goto IL_0563;
											case 1:
												goto IL_0561;
											case 2:
												disposable3.Dispose();
												num2 = 1;
												continue;
											}
											break;
										}
									}
									IL_0561:
									IL_0563:;
								}
								int num6 = 0;
								IEnumerator enumerator3 = this.ᜆ.Keys.GetEnumerator();
								num2 = 4;
								continue;
							}
							}
							break;
							IL_037F:
							IEnumerator enumerator5 = this.ᜆ.Keys.GetEnumerator();
							num2 = 0;
							continue;
							Block_4:
							try
							{
								IL_01D1:
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										goto IL_0276;
									case 2:
									{
										if (!enumerator5.MoveNext())
										{
											num2 = 3;
											continue;
										}
										ushort num8 = (ushort)enumerator5.Current;
										ushort num9 = (ushort)this.ᜆ[num8];
										spr_u21CE.ᜁ(num9);
										num2 = 0;
										continue;
									}
									case 3:
										num2 = 1;
										continue;
									case 4:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0276;
										default:
											if (false)
											{
											}
											break;
										}
										break;
									}
									IL_0215:
									num2 = 2;
									continue;
									goto IL_0215;
								}
								IL_0276:
								goto IL_058A;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable4 = enumerator5 as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											disposable4.Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_02C1;
										case 2:
											if (disposable4 != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_02C3;
										}
										break;
									}
								}
								IL_02C1:
								IL_02C3:;
							}
							goto Block_5;
							IL_058A:
							A_1 = (uint)((ushort)memoryStream.Position);
							spr_u21CE.ᜂ(2L);
							spr_u21CE.ᜁ((ushort)A_1);
							num2 = 3;
							continue;
							Block_5:
							try
							{
								IL_02C4:
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 2;
										continue;
									case 2:
										goto IL_0334;
									case 3:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num2 = 0;
											continue;
										}
										ushort num10 = (ushort)enumerator2.Current;
										spr_u21CE.ᜁ(num10);
										num2 = 4;
										continue;
									}
									}
									IL_030E:
									num2 = 3;
									continue;
									goto IL_030E;
								}
								IL_0334:
								goto IL_03A2;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator2;
									IDisposable disposable5 = enumerator2 as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable5 != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_037E;
										case 1:
											disposable5.Dispose();
											num2 = 2;
											continue;
										case 2:
											goto IL_037C;
										}
										break;
									}
								}
								IL_037C:
								IL_037E:;
							}
							goto IL_037F;
							IL_03A2:
							enumerator4 = this.ᜆ.Keys.GetEnumerator();
							num2 = 5;
						}
					}
					IL_05B1:;
				}
				finally
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_05EE;
						case 1:
							((IDisposable)spr_u21CE).Dispose();
							num2 = 0;
							continue;
						}
						if (spr_u21CE == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_05EE:;
				}
				memoryStream.Close();
				A_0 = memoryStream.ToArray();
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_063C;
					case 1:
						((IDisposable)memoryStream).Dispose();
						num2 = 0;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_063C:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060049B9 RID: 18873 RVA: 0x003B4650 File Offset: 0x003B3650
	public override int ᜀ(char A_0)
	{
		int num;
		int num3;
		for (;;)
		{
			num = 0;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 13;
					continue;
				case 1:
					num2 = 12;
					continue;
				case 2:
					if (num3 < this.ᜄ.Length)
					{
						if (true)
						{
						}
						num2 = 10;
						continue;
					}
					goto IL_009B;
				case 3:
					num3 = (int)(this.ᜅ[num] / 2 + (ushort)(A_0 - (char)this.ᜂ[num])) - ((int)this.ᜀ - num);
					num2 = 2;
					continue;
				case 4:
					goto IL_0125;
				case 5:
					goto IL_009B;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009F;
					default:
						if (false)
						{
						}
						if (num >= (int)this.ᜀ)
						{
							num2 = 4;
							continue;
						}
						num2 = 8;
						continue;
					}
					break;
				case 7:
					goto IL_00EA;
				case 8:
					if (A_0 <= (char)this.ᜁ[num])
					{
						num2 = 1;
						continue;
					}
					goto IL_004F;
				case 9:
					goto IL_00EA;
				case 10:
					goto IL_0172;
				case 11:
					if (A_0 > (char)this.ᜁ[num])
					{
						num2 = 5;
						continue;
					}
					return 0;
				case 12:
					if (this.ᜂ[num] <= (ushort)A_0)
					{
						num2 = 0;
						continue;
					}
					goto IL_004F;
				case 13:
					if (this.ᜅ[num] > 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_00D9;
				}
				break;
				IL_004F:
				num2 = 11;
				continue;
				IL_009F:
				num2 = 9;
				continue;
				IL_009B:
				num++;
				goto IL_009F;
				IL_00EA:
				num2 = 6;
			}
		}
		IL_00D9:
		return (int)(this.ᜃ[num] + (ushort)A_0) % 65536;
		IL_0125:
		return 0;
		IL_0172:
		return (int)this.ᜄ[num3];
	}

	// Token: 0x04003536 RID: 13622
	private new ushort ᜀ;

	// Token: 0x04003537 RID: 13623
	private ushort[] ᜁ;

	// Token: 0x04003538 RID: 13624
	private ushort[] ᜂ;

	// Token: 0x04003539 RID: 13625
	private ushort[] ᜃ;

	// Token: 0x0400353A RID: 13626
	private ushort[] ᜄ;

	// Token: 0x0400353B RID: 13627
	private ushort[] ᜅ;

	// Token: 0x0400353C RID: 13628
	private SortedList ᜆ = new SortedList();
}
