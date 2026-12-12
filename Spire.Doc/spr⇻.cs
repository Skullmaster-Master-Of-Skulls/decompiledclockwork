using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Spire.CompoundFile.Doc;

// Token: 0x02000003 RID: 3
[DefaultMember("Item")]
internal class spr\u21FB : Dictionary<string, Dictionary<string, string>>
{
	// Token: 0x06000005 RID: 5 RVA: 0x00004BEC File Offset: 0x00003BEC
	public spr\u21FB()
	{
		int num = 12;
		this.ᜅ = new Regex(ClipboardData.b("婱䭳䩵୷όၻ᭽\ue37f\uf681\ueb83\uf485뚇ꊉ뎋뒍뢏궑꺓축욗뚙\ue79b쎝讟计袣馥膧肩鎫螭\uecaf즱鲳覵芷銹莻芽꺿ꏁ꧃ꏅ\uf6c7釉鋋돍\ueacf近ￓￕ\ue2d7\ue5d9\uf4db\ue1dd\udcdf铡藣諥鷧迩틫뗭껯迱쿳꯵폷폹쟻쇽⧿⠁㬃娅甇", num), RegexOptions.IgnoreCase | RegexOptions.Compiled);
		base..ctor();
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00004C24 File Offset: 0x00003C24
	public void ᜃ(string A_0)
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
		this.ᜂ(File.ReadAllText(A_0));
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00004C6C File Offset: 0x00003C6C
	public void ᜂ(string A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					try
					{
						num2 = 8;
						for (;;)
						{
							Dictionary<string, string> dictionary;
							string text3;
							Dictionary<string, string> dictionary2;
							int num3;
							int num4;
							switch (num2)
							{
							case 0:
								goto IL_0642;
							case 1:
								goto IL_05DE;
							case 3:
								num2 = 22;
								continue;
							case 4:
							{
								string text;
								if (!string.IsNullOrEmpty(text))
								{
									num2 = 40;
									continue;
								}
								goto IL_0163;
							}
							case 5:
							{
								Match match;
								if (!string.IsNullOrEmpty(match.Groups[ClipboardData.b("ݳ፵ᑷόύ\u0a7d\uef7f\uf081", num)].Value))
								{
									num2 = 25;
									continue;
								}
								break;
							}
							case 6:
							{
								string text2;
								string[] array = text2.Split(new char[] { ',' });
								num2 = 41;
								continue;
							}
							case 7:
								num2 = 5;
								continue;
							case 9:
							{
								Match match;
								if (match.Groups[ClipboardData.b("ݳ፵ᑷόύ\u0a7d\uef7f\uf081", num)].Captures != null)
								{
									num2 = 3;
									continue;
								}
								break;
							}
							case 10:
							{
								string text2;
								if (!base.TryGetValue(text2, out dictionary))
								{
									num2 = 43;
									continue;
								}
								goto IL_0419;
							}
							case 11:
								num2 = 35;
								continue;
							case 12:
								goto IL_02F9;
							case 13:
								base[text3] = dictionary2;
								num2 = 19;
								continue;
							case 14:
							{
								dictionary2 = new Dictionary<string, string>();
								bool flag = true;
								num2 = 12;
								continue;
							}
							case 15:
								goto IL_0676;
							case 16:
								num2 = 15;
								continue;
							case 17:
								num2 = 38;
								continue;
							case 18:
								goto IL_05FB;
							case 19:
								goto IL_014C;
							case 20:
							{
								text3 = spr\u21FB.ᜀ(text3);
								dictionary2 = null;
								bool flag = false;
								num2 = 42;
								continue;
							}
							case 21:
								num2 = 9;
								continue;
							case 22:
							{
								Match match;
								if (match.Groups[ClipboardData.b("ݳ፵ᑷόύ\u0a7d\uef7f\uf081", num)].Captures[0] != null)
								{
									num2 = 7;
									continue;
								}
								break;
							}
							case 23:
								goto IL_0419;
							case 24:
							{
								bool flag;
								if (flag)
								{
									num2 = 13;
									continue;
								}
								goto IL_014C;
							}
							case 25:
							{
								Match match;
								string text2 = match.Groups[ClipboardData.b("ݳ፵ᑷόύ\u0a7d\uef7f\uf081", num)].Captures[0].Value.Trim();
								dictionary = null;
								num2 = 10;
								continue;
							}
							case 26:
							{
								Match match;
								if (match.Groups != null)
								{
									num2 = 17;
									continue;
								}
								break;
							}
							case 27:
							{
								string text4;
								if (!string.IsNullOrEmpty(text4))
								{
									num2 = 11;
									continue;
								}
								goto IL_0163;
							}
							case 28:
							{
								string text4;
								if (!string.IsNullOrEmpty(text4))
								{
									num2 = 36;
									continue;
								}
								goto IL_0163;
							}
							case 29:
								goto IL_05FB;
							case 30:
							{
								Match match;
								if (match != null)
								{
									num2 = 33;
									continue;
								}
								break;
							}
							case 31:
							{
								Match match;
								if (num3 >= match.Groups[ClipboardData.b("\u1a73\u1775ᕷό", num)].Captures.Count)
								{
									num2 = 6;
									continue;
								}
								string text4 = match.Groups[ClipboardData.b("\u1a73\u1775ᕷό", num)].Captures[num3].Value;
								string text = match.Groups[ClipboardData.b("ɳ\u1775ᑷ\u0f79\u197b", num)].Captures[num3].Value;
								num2 = 28;
								continue;
							}
							case 32:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 16;
									continue;
								}
								Match match = (Match)enumerator.Current;
								num2 = 30;
								continue;
							}
							case 33:
								num2 = 26;
								continue;
							case 34:
							{
								string text;
								string text4;
								dictionary[text4] = text;
								num2 = 45;
								continue;
							}
							case 35:
							{
								string text;
								if (!string.IsNullOrEmpty(text))
								{
									num2 = 34;
									continue;
								}
								goto IL_0163;
							}
							case 36:
								num2 = 4;
								continue;
							case 37:
							{
								string text2;
								string text5 = spr\u21FB.ᜀ(text2);
								base[text5] = dictionary;
								num2 = 44;
								continue;
							}
							case 38:
							{
								Match match;
								if (match.Groups[ClipboardData.b("ݳ፵ᑷόύ\u0a7d\uef7f\uf081", num)] != null)
								{
									num2 = 21;
									continue;
								}
								break;
							}
							case 39:
								goto IL_0642;
							case 40:
							{
								string text4 = spr\u21FB.ᜁ(text4);
								string text = spr\u21FB.ᜁ(text);
								num2 = 27;
								continue;
							}
							case 41:
							{
								string[] array;
								if (array.Length == 1)
								{
									num2 = 37;
									continue;
								}
								string[] array2 = array;
								num4 = 0;
								num2 = 0;
								continue;
							}
							case 42:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_05DE;
								default:
									if (false)
									{
									}
									if (!base.TryGetValue(text3, out dictionary2))
									{
										num2 = 14;
										continue;
									}
									goto IL_02F9;
								}
								break;
							case 43:
								dictionary = new Dictionary<string, string>();
								num2 = 23;
								continue;
							case 45:
								goto IL_0163;
							case 46:
							{
								string[] array2;
								if (num4 >= array2.Length)
								{
									num2 = 2;
									continue;
								}
								string text6 = array2[num4];
								text3 = text6.Trim();
								num2 = 1;
								continue;
							}
							}
							goto IL_012F;
							IL_014C:
							num4++;
							num2 = 39;
							continue;
							IL_0163:
							num3++;
							num2 = 29;
							continue;
							IL_01DA:
							num2 = 32;
							continue;
							IL_012F:
							goto IL_01DA;
							IL_02F9:
							spr\u21FB.ᜀ(dictionary, dictionary2);
							num2 = 24;
							continue;
							IL_0419:
							num3 = 0;
							num2 = 18;
							continue;
							IL_05FB:
							num2 = 31;
							continue;
							IL_0642:
							num2 = 46;
							continue;
							IL_05DE:
							if (text3.Length == 0)
							{
								goto IL_014C;
							}
							num2 = 20;
						}
						IL_0676:
						return;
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
										num2 = 1;
										continue;
									}
									goto IL_06C3;
								case 1:
									disposable.Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_06C1;
								}
								break;
							}
						}
						IL_06C1:
						IL_06C3:;
					}
					goto IL_06C4;
				case 2:
					return;
				case 3:
					if ((A_0 = A_0.Trim()).Length == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_06C4;
				}
				if (!string.IsNullOrEmpty(A_0))
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				break;
				IL_06C4:
				A_0 = A_0.Replace(ClipboardData.b("䡳坵啷坹", num), "").Replace(ClipboardData.b("女孵䙷", num), "").Trim();
				MatchCollection matchCollection = this.ᜅ.Matches(Regex.Replace(A_0, ClipboardData.b("屳䥵䑷孹幻坽\udc7f궁\ud883겅ꚇꆉ뎋튍몏캑뮓뺕ꞗ뮙뺛랝", num), string.Empty));
				enumerator = matchCollection.GetEnumerator();
				num2 = 1;
			}
			return;
		}
		}
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00005408 File Offset: 0x00004408
	public static string ᜁ(string A_0)
	{
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_001B;
				}
			}
			IL_001B:
			if (false)
			{
			}
			if (true)
			{
			}
			return null;
		}
		char[] array = new char[] { '\r', '\n', '\f', '\t', '\v' };
		return A_0.Trim(array).Trim();
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00005468 File Offset: 0x00004468
	private static string ᜀ(string A_0)
	{
		string[] array;
		for (;;)
		{
			array = A_0.Split(new char[] { '.', '#' });
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_008C;
						}
					}
					IL_008C:
					if (false)
					{
					}
					int num2 = A_0.Length - array[0].Length;
					num = 2;
					continue;
				}
				case 1:
					goto IL_00C4;
				case 2:
				{
					int num2;
					if (num2 > 0)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					goto IL_0051;
				}
				case 3:
					if (array[0].Length > 0)
					{
						num = 0;
						continue;
					}
					return A_0;
				}
				break;
			}
		}
		IL_0051:
		return array[0].ToLower();
		IL_00C4:
		return array[0].ToLower() + A_0.Substring(array[0].Length);
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00005548 File Offset: 0x00004548
	private static void ᜀ(Dictionary<string, string> A_0, Dictionary<string, string> A_1)
	{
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
			using (Dictionary<string, string>.Enumerator enumerator = A_0.GetEnumerator())
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
						goto IL_0083;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						KeyValuePair<string, string> keyValuePair = enumerator.Current;
						A_1[keyValuePair.Key] = keyValuePair.Value;
						num = 1;
						continue;
					}
					case 4:
						goto IL_00A6;
					}
					goto IL_0053;
					IL_0083:
					num = 3;
					continue;
					IL_0053:
					if (true)
					{
					}
					goto IL_0083;
				}
				IL_00A6:;
			}
			break;
		}
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0000561C File Offset: 0x0000461C
	public string ᜀ(XmlNode A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 30;
			StringBuilder stringBuilder;
			for (;;)
			{
				Dictionary<string, string> dictionary;
				string text;
				string text2;
				string text3;
				string text4;
				int num3;
				string text6;
				IEnumerator enumerator2;
				switch (num2)
				{
				case 0:
				{
					stringBuilder = new StringBuilder();
					Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator();
					num2 = 22;
					continue;
				}
				case 1:
					spr\u21FB.ᜀ(base[text], dictionary);
					num2 = 23;
					continue;
				case 2:
					if (base.ContainsKey(text))
					{
						num2 = 5;
						continue;
					}
					goto IL_03E9;
				case 3:
					if (base.ContainsKey(text2))
					{
						num2 = 4;
						continue;
					}
					goto IL_019B;
				case 4:
					goto IL_05C3;
				case 5:
					spr\u21FB.ᜀ(base[text], dictionary);
					num2 = 16;
					continue;
				case 6:
					goto IL_046A;
				case 7:
					text = ClipboardData.b("卯", num) + text3;
					num2 = 2;
					continue;
				case 8:
					if (!string.IsNullOrEmpty(text3))
					{
						num2 = 9;
						continue;
					}
					goto IL_0113;
				case 9:
					num2 = 32;
					continue;
				case 10:
					goto IL_00C7;
				case 11:
					goto IL_041A;
				case 12:
					if (text2.Length > 0)
					{
						num2 = 26;
						continue;
					}
					goto IL_019B;
				case 13:
					goto IL_0370;
				case 14:
					if (base.ContainsKey(text4))
					{
						num2 = 25;
						continue;
					}
					goto IL_0370;
				case 15:
					if (base.ContainsKey(text2))
					{
						num2 = 18;
						continue;
					}
					goto IL_041A;
				case 16:
					goto IL_03E9;
				case 17:
				{
					string[] array;
					if (num3 >= array.Length)
					{
						num2 = 6;
						continue;
					}
					string text5 = array[num3];
					text2 = text5.Trim();
					num2 = 12;
					continue;
				}
				case 18:
					spr\u21FB.ᜀ(base[text2], dictionary);
					num2 = 11;
					continue;
				case 19:
					if (dictionary.Count > 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0614;
				case 20:
					try
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 6;
								continue;
							case 1:
							{
								XmlAttribute xmlAttribute;
								text6 = xmlAttribute.Value;
								num2 = 3;
								continue;
							}
							case 4:
							{
								XmlAttribute xmlAttribute;
								if (xmlAttribute.Name.ToLower() == ClipboardData.b("፯ṱᕳյ୷", num))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							case 5:
							{
								if (!enumerator2.MoveNext())
								{
									num2 = 0;
									continue;
								}
								XmlAttribute xmlAttribute = (XmlAttribute)enumerator2.Current;
								num2 = 4;
								continue;
							}
							case 6:
								goto IL_0306;
							}
							IL_02C4:
							num2 = 5;
							continue;
							goto IL_02C4;
						}
						IL_0306:
						goto IL_01BA;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator2 as IDisposable;
							num2 = 0;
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
									goto IL_036F;
								case 1:
									goto IL_033F;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_033F;
									default:
										goto IL_0367;
									}
									break;
								}
								break;
								IL_033F:
								disposable.Dispose();
								num2 = 2;
							}
						}
						IL_0367:
						if (false)
						{
						}
						IL_036F:;
					}
					goto IL_0370;
					IL_01BA:
					num2 = 28;
					continue;
				case 21:
					goto IL_00EB;
				case 22:
					try
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 4;
								continue;
							case 3:
							{
								Dictionary<string, string>.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								KeyValuePair<string, string> keyValuePair = enumerator.Current;
								stringBuilder.AppendFormat(ClipboardData.b("୯䉱ॳ䱵塷Ź䵻ͽ뭿", num), keyValuePair.Key, keyValuePair.Value);
								num2 = 2;
								continue;
							}
							case 4:
								goto IL_05B0;
							}
							IL_058A:
							num2 = 3;
							continue;
							goto IL_058A;
						}
						IL_05B0:
						goto IL_0202;
					}
					finally
					{
						Dictionary<string, string>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_05C3;
				case 23:
					goto IL_0113;
				case 24:
					goto IL_019B;
				case 25:
					spr\u21FB.ᜀ(base[text4], dictionary);
					num2 = 13;
					continue;
				case 26:
					text2 = ClipboardData.b("幯", num) + text2;
					num2 = 15;
					continue;
				case 27:
					goto IL_00EB;
				case 28:
					if (!string.IsNullOrEmpty(text6))
					{
						num2 = 29;
						continue;
					}
					goto IL_046A;
				case 29:
				{
					string[] array2 = text6.Trim().Split(new char[] { ' ' });
					string[] array = array2;
					num3 = 0;
					num2 = 21;
					continue;
				}
				case 31:
					if (base.ContainsKey(text))
					{
						num2 = 1;
						continue;
					}
					goto IL_0113;
				case 32:
					if ((text3 = text3.Trim()).Length > 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0113;
				}
				if (!(A_0 is XmlElement))
				{
					num2 = 10;
					continue;
				}
				dictionary = new Dictionary<string, string>();
				XmlElement xmlElement = A_0 as XmlElement;
				text4 = xmlElement.LocalName.ToLower();
				num2 = 14;
				continue;
				IL_00EB:
				num2 = 17;
				continue;
				IL_0113:
				num2 = 19;
				continue;
				IL_019B:
				if (true)
				{
				}
				num3++;
				num2 = 27;
				continue;
				IL_0370:
				text6 = null;
				enumerator2 = xmlElement.Attributes.GetEnumerator();
				num2 = 20;
				continue;
				IL_03E9:
				text = text4 + text;
				num2 = 31;
				continue;
				IL_041A:
				text2 = text4 + text2;
				num2 = 3;
				continue;
				IL_046A:
				text3 = xmlElement.GetAttribute(ClipboardData.b("\u196fᙱ", num));
				num2 = 8;
				continue;
				IL_05C3:
				spr\u21FB.ᜀ(base[text2], dictionary);
				num2 = 24;
			}
			IL_00C7:
			return string.Empty;
			IL_0202:
			return stringBuilder.ToString();
			IL_0614:
			return string.Empty;
		}
		}
	}

	// Token: 0x04000004 RID: 4
	public const string ᜀ = "(?<selector>(?:(?:[^,{]+),?)*?)\\{(?:(?<name>[^}:]+):?(?<value>[^};]+);?)*?\\}";

	// Token: 0x04000005 RID: 5
	public const string ᜁ = "(?<!\")\\/\\*.+?\\*\\/(?!\")";

	// Token: 0x04000006 RID: 6
	private const string ᜂ = "selector";

	// Token: 0x04000007 RID: 7
	private const string ᜃ = "name";

	// Token: 0x04000008 RID: 8
	private const string ᜄ = "value";

	// Token: 0x04000009 RID: 9
	private Regex ᜅ;
}
