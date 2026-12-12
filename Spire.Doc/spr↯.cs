using System;
using System.Collections;
using System.IO;
using System.Text;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x020002CA RID: 714
internal class spr\u21AF
{
	// Token: 0x060026A9 RID: 9897 RVA: 0x00262A34 File Offset: 0x00261A34
	internal spr\u21AF(spr\u1B02 A_0)
	{
		this.ᜀ(A_0);
		this.ᜀ.FinalUpdate();
	}

	// Token: 0x060026AA RID: 9898 RVA: 0x00262A64 File Offset: 0x00261A64
	private void ᜀ(spr\u1B02 A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_002C:
				this.ᜀ(A_0.ᜀ().ToByteArray());
				SortedList sortedList = new SortedList(new spr\u21AF.ᜀ());
				SortedList sortedList2 = new SortedList(new spr\u21AF.ᜀ());
				IDictionaryEnumerator enumerator = A_0.GetEnumerator();
				for (;;)
				{
					IL_005F:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_03F3;
						case 1:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_005F;
							default:
								if (false)
								{
								}
								try
								{
									num2 = 3;
									for (;;)
									{
										switch (num2)
										{
										case 1:
										{
											string text;
											if (text != ClipboardData.b("\u2e70rᱴၶ\u1778\u1a7aॼ\u0a7e\uf380\ue682\uf684", num))
											{
												num2 = 5;
												continue;
											}
											break;
										}
										case 2:
										{
											string text;
											if (text != ClipboardData.b("硰㝲❴㩶㩸ᑺ፼\u0b7e\ue480\ued82\uf184", num))
											{
												num2 = 16;
												continue;
											}
											break;
										}
										case 4:
										{
											DictionaryEntry dictionaryEntry;
											if (dictionaryEntry.Value is Stream)
											{
												num2 = 12;
												continue;
											}
											num2 = 15;
											continue;
										}
										case 5:
											num2 = 2;
											continue;
										case 6:
										{
											string text;
											object value;
											sortedList2.Add(text, value);
											num2 = 0;
											continue;
										}
										case 7:
										{
											string text;
											if (text != ClipboardData.b("瑰ㅲᑴၶᡸ\u1a7a౼پ뎀낂\uee84\uf286\ued88\ue98a\ue58c\uec8e戀튒\uf494\ue696겘\uee9a꾜ﲞ즠\ueda2솤", num))
											{
												num2 = 6;
												continue;
											}
											break;
										}
										case 8:
											num2 = 14;
											continue;
										case 9:
											goto IL_02CC;
										case 10:
											num2 = 7;
											continue;
										case 12:
											num2 = 1;
											continue;
										case 13:
										{
											if (!enumerator.MoveNext())
											{
												num2 = 17;
												continue;
											}
											DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
											string text = dictionaryEntry.Key.ToString();
											object value = dictionaryEntry.Value;
											num2 = 4;
											continue;
										}
										case 14:
										{
											string text;
											if (text != ClipboardData.b("睰㝲ᑴͶᡸ⡺ർṾ\ue280\ue682\uf684", num))
											{
												num2 = 10;
												continue;
											}
											break;
										}
										case 15:
										{
											DictionaryEntry dictionaryEntry;
											if (dictionaryEntry.Value is spr\u1B02)
											{
												num2 = 8;
												continue;
											}
											goto IL_013D;
										}
										case 16:
										{
											string text;
											object value;
											sortedList.Add(text, value);
											num2 = 11;
											continue;
										}
										case 17:
											num2 = 9;
											continue;
										}
										IL_0151:
										num2 = 13;
										continue;
										goto IL_0151;
									}
									IL_013D:
									throw new InvalidOperationException(ClipboardData.b("⑰ᵲṴ\u1976ᙸ౺፼彾\uee80\ue182\uef84\ue286\uea88ﾊ권\ue68eﾐ뎒\uf894\uf296\uf498\uf49a\uef9c\ue69e膠킢톤좦\udba8쪪쪬쪮龰", num));
									IL_02CC:
									goto IL_04E3;
								}
								finally
								{
									for (;;)
									{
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
												goto IL_0319;
											case 1:
												goto IL_0317;
											case 2:
												disposable.Dispose();
												num2 = 1;
												continue;
											}
											break;
										}
									}
									IL_0317:
									IL_0319:;
								}
								goto Block_2;
							}
							break;
						case 2:
							goto IL_031A;
						}
						goto IL_002C;
						Block_3:
						IDictionaryEnumerator enumerator2;
						try
						{
							IL_03F3:
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									if (!enumerator2.MoveNext())
									{
										num2 = 3;
										continue;
									}
									DictionaryEntry dictionaryEntry2 = (DictionaryEntry)enumerator2.Current;
									this.ᜁ((string)dictionaryEntry2.Key);
									MemoryStream memoryStream = (MemoryStream)dictionaryEntry2.Value;
									this.ᜀ(memoryStream.GetBuffer(), (int)memoryStream.Length);
									num2 = 1;
									continue;
								}
								case 3:
									num2 = 4;
									continue;
								case 4:
									goto IL_0495;
								}
								IL_041B:
								num2 = 0;
								continue;
								goto IL_041B;
							}
							IL_0495:
							goto IL_0098;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable2 = enumerator2 as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable2.Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_04E0;
									case 2:
										if (disposable2 != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_04E2;
									}
									break;
								}
							}
							IL_04E0:
							IL_04E2:;
						}
						goto IL_04E3;
						IL_0098:
						IDictionaryEnumerator enumerator3 = sortedList2.GetEnumerator();
						num2 = 2;
						continue;
						Block_2:
						try
						{
							IL_031A:
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_03A5;
								case 3:
								{
									if (!enumerator3.MoveNext())
									{
										num2 = 4;
										continue;
									}
									DictionaryEntry dictionaryEntry3 = (DictionaryEntry)enumerator3.Current;
									this.ᜁ((string)dictionaryEntry3.Key);
									this.ᜀ((spr\u1B02)dictionaryEntry3.Value);
									num2 = 2;
									continue;
								}
								case 4:
									num2 = 1;
									continue;
								}
								IL_037F:
								num2 = 3;
								continue;
								goto IL_037F;
							}
							IL_03A5:
							return;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable3 = enumerator3 as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_03F0;
									case 1:
										disposable3.Dispose();
										num2 = 0;
										continue;
									case 2:
										if (disposable3 != null)
										{
											num2 = 1;
											continue;
										}
										goto IL_03F2;
									}
									break;
								}
							}
							IL_03F0:
							IL_03F2:;
						}
						goto Block_3;
						IL_04E3:
						enumerator2 = sortedList.GetEnumerator();
						num2 = 0;
					}
				}
			}
			return;
		}
	}

	// Token: 0x060026AB RID: 9899 RVA: 0x00262FBC File Offset: 0x00261FBC
	private void ᜀ(byte[] A_0)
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
		this.ᜀ(A_0, A_0.Length);
	}

	// Token: 0x060026AC RID: 9900 RVA: 0x00263004 File Offset: 0x00262004
	private void ᜀ(byte[] A_0, int A_1)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜀ.Update(A_0, A_1);
	}

	// Token: 0x060026AD RID: 9901 RVA: 0x0026304C File Offset: 0x0026204C
	private void ᜁ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜀ(Encoding.Unicode.GetBytes(A_0));
	}

	// Token: 0x060026AE RID: 9902 RVA: 0x00263098 File Offset: 0x00262098
	private static string ᜀ(string A_0)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				char c;
				switch (num2)
				{
				case 0:
					if (num >= A_0.Length)
					{
						num2 = 5;
						continue;
					}
					c = A_0[num];
					num2 = 8;
					continue;
				case 1:
					goto IL_00A6;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 3:
					goto IL_003E;
				case 4:
					goto IL_00A6;
				case 5:
					goto IL_00CD;
				case 6:
					if (c == '_')
					{
						num2 = 7;
						continue;
					}
					goto IL_003E;
				case 7:
					goto IL_004C;
				case 8:
					if (!char.IsLetterOrDigit(c))
					{
						num2 = 2;
						continue;
					}
					goto IL_004C;
				}
				break;
				IL_003E:
				num++;
				num2 = 1;
				continue;
				IL_004C:
				stringBuilder.Append(c);
				num2 = 3;
				continue;
				IL_00A6:
				if (true)
				{
				}
				num2 = 0;
			}
		}
		IL_00CD:
		return stringBuilder.ToString();
	}

	// Token: 0x060026AF RID: 9903 RVA: 0x002631A0 File Offset: 0x002621A0
	internal byte[] ᜀ()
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
		return this.ᜀ.Digest;
	}

	// Token: 0x04002280 RID: 8832
	private readonly MD5 ᜀ = new MD5();

	// Token: 0x020002CB RID: 715
	private class ᜀ : IComparer
	{
		// Token: 0x060026B0 RID: 9904 RVA: 0x002631E8 File Offset: 0x002621E8
		int IComparer.ᜀ(object A_0, object A_1)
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
			string text = spr\u21AF.ᜀ((string)A_0);
			string text2 = spr\u21AF.ᜀ((string)A_1);
			return string.CompareOrdinal(text, text2);
		}
	}
}
