using System;
using System.Collections;
using System.Reflection;
using System.Text;
using Spire.CompoundFile.Doc;

// Token: 0x02000321 RID: 801
[DefaultMember("Item")]
internal class spr᮸
{
	// Token: 0x06002B61 RID: 11105 RVA: 0x002A7324 File Offset: 0x002A6324
	internal spr᮸()
	{
	}

	// Token: 0x06002B62 RID: 11106 RVA: 0x002A7344 File Offset: 0x002A6344
	internal spr᮸(string A_0)
	{
		this.ᜃ(A_0);
	}

	// Token: 0x06002B63 RID: 11107 RVA: 0x002A736C File Offset: 0x002A636C
	internal void ᜃ(string A_0)
	{
		int num;
		int num2;
		string[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			for (;;)
			{
				IL_002C:
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_006F;
				case 1:
				{
					if (num2 >= array.Length)
					{
						num = 2;
						continue;
					}
					string text = array[num2];
					this.ᜁ(text);
					num2++;
					num = 3;
					continue;
				}
				case 2:
					return;
				case 3:
					goto IL_006F;
				}
				goto IL_004B;
				IL_006F:
				num = 1;
			}
			return;
		default:
			if (false)
			{
			}
			num = 0;
			switch (num)
			{
			}
			break;
		}
		IL_004B:
		string[] array2 = A_0.Split(new char[] { ';' });
		array = array2;
		num2 = 0;
		num = 0;
		goto IL_002C;
	}

	// Token: 0x06002B64 RID: 11108 RVA: 0x002A7430 File Offset: 0x002A6430
	internal void ᜀ(spr᮸ A_0)
	{
		for (;;)
		{
			IL_0018:
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_004B:
				goto IL_004D;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num = A_0.ᜀ();
				num2 = 2;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (--num < 0)
					{
						num2 = 0;
						continue;
					}
					this.ᜀ(A_0.ᜀ(num), A_0.ᜁ(num));
					num2 = 3;
					continue;
				case 2:
					goto IL_004B;
				case 3:
					goto IL_0090;
				}
				goto IL_0018;
			}
			IL_0090:
			IL_004D:
			num2 = 1;
			goto IL_0002;
		}
	}

	// Token: 0x06002B65 RID: 11109 RVA: 0x002A74D0 File Offset: 0x002A64D0
	internal void ᜀ(string A_0, string A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				this.ᜀ(A_0, spr\u21DA.ᜈ(A_1));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			IL_0026:
			if (spr\u1CC6.ᜋ(A_1))
			{
				num = 1;
				continue;
			}
			break;
			goto IL_0026;
		}
	}

	// Token: 0x06002B66 RID: 11110 RVA: 0x002A7550 File Offset: 0x002A6550
	internal void ᜁ(string A_0, string A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				this.ᜀ(A_0, spr\u21DA.ᜇ(A_1));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			IL_0026:
			if (spr\u1CC6.ᜋ(A_1))
			{
				num = 1;
				continue;
			}
			break;
			goto IL_0026;
		}
	}

	// Token: 0x06002B67 RID: 11111 RVA: 0x002A75D0 File Offset: 0x002A65D0
	internal void ᜁ(string A_0, double A_1)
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
		this.ᜀ(A_0, spr\u21DA.ᜁ(A_1));
	}

	// Token: 0x06002B68 RID: 11112 RVA: 0x002A7618 File Offset: 0x002A6618
	internal void ᜀ(string A_0, double A_1)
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
		this.ᜀ(A_0, spr\u21DA.ᜀ(A_1));
	}

	// Token: 0x06002B69 RID: 11113 RVA: 0x002A7660 File Offset: 0x002A6660
	internal string ᜂ(string A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u21DA spr_u21DA = this.ᜅ(A_0);
			if (spr_u21DA != null)
			{
				return spr_u21DA.ᜂ();
			}
			break;
		}
		}
		return string.Empty;
	}

	// Token: 0x06002B6A RID: 11114 RVA: 0x002A76B4 File Offset: 0x002A66B4
	internal string ᜁ(bool A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (this.ᜄ.Count != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				this.ᜀ(stringBuilder, A_0);
				return stringBuilder.ToString();
			}
			if (true)
			{
			}
			break;
		}
		return "";
	}

	// Token: 0x06002B6B RID: 11115 RVA: 0x002A7718 File Offset: 0x002A6718
	private void ᜀ(StringBuilder A_0, bool A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				bool flag;
				IDictionaryEnumerator enumerator;
				switch (num2)
				{
				case 1:
					return;
				case 2:
					try
					{
						num2 = 1;
						for (;;)
						{
							DictionaryEntry dictionaryEntry;
							switch (num2)
							{
							case 0:
								if (!flag)
								{
									num2 = 5;
									continue;
								}
								flag = false;
								num2 = 6;
								continue;
							case 2:
								goto IL_014A;
							case 3:
								if (!enumerator.MoveNext())
								{
									num2 = 4;
									continue;
								}
								dictionaryEntry = (DictionaryEntry)enumerator.Current;
								num2 = 0;
								continue;
							case 4:
								num2 = 2;
								continue;
							case 5:
								A_0.Append(ClipboardData.b("嵥䡧", num));
								num2 = 8;
								continue;
							case 6:
								goto IL_00C0;
							case 8:
								goto IL_00C0;
							}
							goto IL_009B;
							IL_00C0:
							spr᮸.ᜀ((string)dictionaryEntry.Key, (spr\u21DA)dictionaryEntry.Value, A_0);
							num2 = 7;
							continue;
							IL_00E9:
							num2 = 3;
							continue;
							IL_009B:
							goto IL_00E9;
						}
						IL_014A:
						return;
					}
					finally
					{
						for (;;)
						{
							IL_0164:
							IDisposable disposable;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_01A7:
								num2 = 0;
								break;
							default:
								if (false)
								{
								}
								disposable = enumerator as IDisposable;
								num2 = 2;
								break;
							}
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_01B0;
								case 1:
									goto IL_019E;
								case 2:
									if (disposable != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_01B2;
								}
								goto IL_0164;
							}
							IL_019E:
							disposable.Dispose();
							goto IL_01A7;
						}
						IL_01B0:
						IL_01B2:;
					}
					goto IL_01B3;
				}
				if (this.ᜄ.Count == 0)
				{
					num2 = 1;
					continue;
				}
				IL_01B3:
				SortedList sortedList = this.ᜀ(A_1);
				flag = true;
				enumerator = sortedList.GetEnumerator();
				num2 = 2;
			}
			return;
		}
		}
	}

	// Token: 0x06002B6C RID: 11116 RVA: 0x002A790C File Offset: 0x002A690C
	internal string ᜀ(int A_0)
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
		return (string)this.ᜄ.GetKey(A_0);
	}

	// Token: 0x06002B6D RID: 11117 RVA: 0x002A7958 File Offset: 0x002A6958
	internal void ᜄ(string A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜄ.Remove(A_0.ToLower());
	}

	// Token: 0x06002B6E RID: 11118 RVA: 0x002A79A4 File Offset: 0x002A69A4
	private void ᜁ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					int num = A_0.IndexOf(':');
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
						if (true)
						{
						}
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								return;
							case 1:
							{
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								int num3 = num;
								string text = spr᮸.ᜀ(A_0.Substring(0, num3));
								int num4 = num + 1;
								int num5 = A_0.Length - num4;
								string text2 = spr᮸.ᜀ(A_0.Substring(num4, num5));
								num2 = 5;
								continue;
							}
							case 2:
							{
								string text;
								string text2;
								this.ᜀ(text, spr\u21DA.ᜀ(text, text2));
								num2 = 6;
								continue;
							}
							case 3:
								num2 = 4;
								continue;
							case 4:
							{
								string text2;
								if (spr\u1CC6.ᜋ(text2))
								{
									num2 = 2;
									continue;
								}
								return;
							}
							case 5:
							{
								string text;
								if (spr\u1CC6.ᜋ(text))
								{
									num2 = 3;
									continue;
								}
								return;
							}
							case 6:
								return;
							}
							break;
						}
						break;
					}
					}
				}
			}
			return;
		}
	}

	// Token: 0x06002B6F RID: 11119 RVA: 0x002A7AC4 File Offset: 0x002A6AC4
	private static string ᜀ(string A_0)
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
		return A_0.Trim(spr᮸.ᜅ);
	}

	// Token: 0x06002B70 RID: 11120 RVA: 0x002A7B0C File Offset: 0x002A6B0C
	private static void ᜀ(string A_0, spr\u21DA A_1, StringBuilder A_2)
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_2.Append(A_0);
		A_2.Append(ClipboardData.b("䥲", num));
		A_1.ᜀ(A_2);
	}

	// Token: 0x06002B71 RID: 11121 RVA: 0x002A7B74 File Offset: 0x002A6B74
	private SortedList ᜀ(bool A_0)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			spr\u177C spr_u177C;
			for (;;)
			{
				string[] array = new string[]
				{
					ClipboardData.b("\u1a76ᡸॺ\u1a7cᙾ\uef80꺂\uf184\ue886麗", num),
					ClipboardData.b("\u1a76ᡸॺ\u1a7cᙾ\uef80꺂\uf784\uee86\uee88\ue38a歷", num),
					ClipboardData.b("\u1a76ᡸॺ\u1a7cᙾ\uef80꺂\ue784\ue886ﶈﾊ\ue28c\ue28e", num),
					ClipboardData.b("\u1a76ᡸॺ\u1a7cᙾ\uef80꺂\ue984\ue286\uef88ﾊ", num)
				};
				spr_u177C = new spr\u177C(true);
				IDictionaryEnumerator enumerator = this.ᜄ.GetEnumerator();
				int num2 = 15;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 == array.Length)
						{
							num2 = 8;
							continue;
						}
						goto IL_01D0;
					}
					case 1:
						goto IL_017D;
					case 2:
						goto IL_03AF;
					case 3:
						return spr_u177C;
					case 4:
						goto IL_01D0;
					case 5:
					{
						sprᨢ sprᨢ;
						spr\u21DA spr_u21DA;
						sprᨢ.ᜀ(num4, spr᮸.ᜀ(spr_u21DA, num4));
						num2 = 19;
						continue;
					}
					case 6:
						goto IL_0117;
					case 7:
						goto IL_01D0;
					case 8:
					{
						sprᨢ sprᨢ;
						spr\u21DA spr_u21DA2 = spr\u21DA.ᜀ(sprᨢ);
						spr_u177C.Add(ClipboardData.b("\u1a76ᡸॺ\u1a7cᙾ\uef80", num), spr_u21DA2);
						int num5 = 0;
						num2 = 1;
						continue;
					}
					case 9:
					{
						spr\u21DA spr_u21DA;
						if (spr_u21DA != null)
						{
							num2 = 20;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 10:
					{
						int num5;
						if (num5 >= array.Length)
						{
							num2 = 4;
							continue;
						}
						spr_u177C.Remove(array[num5]);
						num5++;
						num2 = 13;
						continue;
					}
					case 11:
					{
						sprᨢ sprᨢ;
						if (sprᨢ.ᜀ(num4) == null)
						{
							num2 = 5;
							continue;
						}
						spr_u177C.Remove(array[num4]);
						num2 = 2;
						continue;
					}
					case 12:
					{
						sprᨢ sprᨢ;
						if (num4 >= sprᨢ.Count)
						{
							num2 = 16;
							continue;
						}
						num2 = 11;
						continue;
					}
					case 13:
						goto IL_017D;
					case 14:
					{
						spr\u21DA spr_u21DA = spr_u177C[ClipboardData.b("\u1a76ᡸॺ\u1a7cᙾ\uef80", num)] as spr\u21DA;
						num2 = 9;
						continue;
					}
					case 15:
					{
						try
						{
							num2 = 4;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_02EB;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
									spr_u177C.Add(dictionaryEntry.Key, dictionaryEntry.Value);
									num2 = 0;
									continue;
								}
								case 3:
									num2 = 1;
									continue;
								}
								IL_0299:
								num2 = 2;
								continue;
								goto IL_0299;
							}
							IL_02EB:;
						}
						finally
						{
							for (;;)
							{
								IL_0302:
								IDisposable disposable;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_0346:
									num2 = 2;
									break;
								default:
									if (false)
									{
									}
									disposable = enumerator as IDisposable;
									num2 = 0;
									break;
								}
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 1;
											continue;
										}
										goto IL_0351;
									case 1:
										goto IL_033D;
									case 2:
										goto IL_034F;
									}
									goto IL_0302;
								}
								IL_033D:
								disposable.Dispose();
								goto IL_0346;
							}
							IL_034F:
							IL_0351:;
						}
						sprᨢ sprᨢ = new sprᨢ();
						int num3 = spr᮸.ᜀ(array, spr_u177C, sprᨢ);
						num2 = 18;
						continue;
					}
					case 16:
					{
						sprᨢ sprᨢ;
						spr_u177C[ClipboardData.b("\u1a76ᡸॺ\u1a7cᙾ\uef80", num)] = spr\u21DA.ᜀ(sprᨢ);
						num2 = 7;
						continue;
					}
					case 17:
						if (!A_0)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						goto IL_03F1;
					case 18:
					{
						int num3;
						if (num3 != 0)
						{
							num2 = 14;
							continue;
						}
						goto IL_01D0;
					}
					case 19:
						goto IL_03AF;
					case 20:
						num4 = 0;
						num2 = 6;
						continue;
					case 21:
						goto IL_0117;
					}
					break;
					IL_0117:
					num2 = 12;
					continue;
					IL_017D:
					num2 = 10;
					continue;
					IL_01D0:
					num2 = 17;
					continue;
					IL_03AF:
					num4++;
					num2 = 21;
				}
			}
			return spr_u177C;
			IL_03F1:
			return new SortedList(spr_u177C, new spr\u245B());
		}
		}
	}

	// Token: 0x06002B72 RID: 11122 RVA: 0x002A7F90 File Offset: 0x002A6F90
	private static int ᜀ(string[] A_0, spr\u177C A_1, sprᨢ A_2)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				IL_000E:
				if (true)
				{
				}
				for (;;)
				{
					num = 0;
					int num2 = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000E;
					default:
					{
						if (false)
						{
						}
						int num3 = 3;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_0073;
							case 1:
							{
								if (num2 >= A_0.Length)
								{
									num3 = 4;
									continue;
								}
								string text = A_0[num2];
								spr\u21DA spr_u21DA = A_1[text] as spr\u21DA;
								A_2.Add(spr_u21DA);
								num3 = 5;
								continue;
							}
							case 2:
								num++;
								num3 = 0;
								continue;
							case 3:
								goto IL_00CA;
							case 4:
								return num;
							case 5:
							{
								spr\u21DA spr_u21DA;
								if (spr_u21DA != null)
								{
									num3 = 2;
									continue;
								}
								goto IL_0073;
							}
							case 6:
								goto IL_00CA;
							}
							break;
							IL_0073:
							num2++;
							num3 = 6;
							continue;
							IL_00CA:
							num3 = 1;
						}
						break;
					}
					}
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06002B73 RID: 11123 RVA: 0x002A808C File Offset: 0x002A708C
	private static spr\u21DA ᜀ(spr\u21DA A_0, int A_1)
	{
		sprᨢ sprᨢ;
		for (;;)
		{
			sprᨢ = A_0.ᜀ();
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (sprᨢ.Count == 2)
					{
						num = 1;
						continue;
					}
					goto IL_0053;
				case 1:
					goto IL_0150;
				case 2:
					switch (A_1)
					{
					case 0:
						goto IL_00AE;
					case 1:
						goto IL_005B;
					case 2:
						if (true)
						{
						}
						num = 0;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0046;
						default:
							if (false)
							{
							}
							num = 8;
							continue;
						}
						break;
					default:
						num = 5;
						continue;
					}
					break;
				case 3:
					return A_0;
				case 4:
					goto IL_009C;
				case 5:
					num = 7;
					continue;
				case 6:
					if (sprᨢ.Count == 1)
					{
						num = 4;
						continue;
					}
					num = 2;
					continue;
				case 7:
					goto IL_0162;
				case 8:
					if (sprᨢ.Count == 3)
					{
						num = 10;
						continue;
					}
					goto IL_00A6;
				case 9:
					if (sprᨢ == null)
					{
						goto IL_0046;
					}
					num = 6;
					continue;
				case 10:
					goto IL_0121;
				}
				break;
				IL_0046:
				num = 3;
			}
		}
		return A_0;
		IL_0053:
		return sprᨢ.ᜀ(2);
		IL_005B:
		return sprᨢ.ᜀ(1);
		IL_009C:
		return sprᨢ.ᜀ(0);
		IL_00A6:
		return sprᨢ.ᜀ(3);
		IL_00AE:
		return sprᨢ.ᜀ(0);
		IL_0121:
		return sprᨢ.ᜀ(1);
		IL_0150:
		return sprᨢ.ᜀ(0);
		IL_0162:
		return null;
	}

	// Token: 0x06002B74 RID: 11124 RVA: 0x002A8200 File Offset: 0x002A7200
	internal spr\u21DA ᜅ(string A_0)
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
		return (spr\u21DA)this.ᜄ[A_0.ToLower()];
	}

	// Token: 0x06002B75 RID: 11125 RVA: 0x002A8254 File Offset: 0x002A7254
	internal void ᜀ(string A_0, spr\u21DA A_1)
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
		this.ᜄ[A_0.ToLower()] = A_1;
	}

	// Token: 0x06002B76 RID: 11126 RVA: 0x002A82A4 File Offset: 0x002A72A4
	internal spr\u21DA ᜁ(int A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return (spr\u21DA)this.ᜄ.GetByIndex(A_0);
	}

	// Token: 0x06002B77 RID: 11127 RVA: 0x002A82F0 File Offset: 0x002A72F0
	internal int ᜀ()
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
		return this.ᜄ.Count;
	}

	// Token: 0x06002B78 RID: 11128 RVA: 0x002A8338 File Offset: 0x002A7338
	// Note: this type is marked as 'beforefieldinit'.
	static spr᮸()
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
		spr᮸.ᜅ = new char[] { ' ', '\r', '\n', '\t', '\f' };
	}

	// Token: 0x04002592 RID: 9618
	private const int ᜀ = 0;

	// Token: 0x04002593 RID: 9619
	private const int ᜁ = 1;

	// Token: 0x04002594 RID: 9620
	private const int ᜂ = 2;

	// Token: 0x04002595 RID: 9621
	private const int ᜃ = 3;

	// Token: 0x04002596 RID: 9622
	private readonly spr\u177C ᜄ = new spr\u177C();

	// Token: 0x04002597 RID: 9623
	private static readonly char[] ᜅ;
}
