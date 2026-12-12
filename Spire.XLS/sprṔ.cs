using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000003 RID: 3
internal class sprṔ
{
	// Token: 0x06000005 RID: 5 RVA: 0x00003534 File Offset: 0x00002534
	public static string ᜂ(long A_0)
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
		int num = sprṔ.ᜁ(A_0);
		int num2 = sprṔ.ᜀ(A_0);
		return sprṔ.ᜀ(num, num2, num, num2, true);
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00003588 File Offset: 0x00002588
	public static long ᜁ(string A_0)
	{
		int num = 9;
		int num2 = 0;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007F;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				goto IL_0087;
			case 2:
				goto IL_0058;
			case 3:
				if (A_0.Length < 2)
				{
					goto IL_007F;
				}
				goto IL_009D;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 3;
			continue;
			IL_007F:
			num2 = 1;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("儾\u2040⹂⁄", num));
		IL_0087:
		throw new ArgumentException(RecordTableEnumerator.b("儾\u2040⹂⁄杆㩈⍊≌㩎㵐㝒畔㩖㙘⥚㡜罞ᕠ\u0b62Ѥ०䥨奪䵬ᱮࡰṲ\u1774ᡶᕸࡺ", num));
		IL_009D:
		int num3 = 0;
		int num4 = 0;
		sprṔ.ᜀ(A_0, out num3, out num4);
		return sprṔ.ᜀ(num4, num3);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00003654 File Offset: 0x00002654
	public static void ᜀ(string A_0, out int A_1, out int A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			int num3;
			char c;
			int num5;
			int num6;
			int num7;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					num2 = 7;
					continue;
				case 1:
					goto IL_01AB;
				case 2:
					goto IL_0174;
				case 3:
					goto IL_018A;
				case 4:
					num3 = num4;
					num2 = 12;
					continue;
				case 5:
					goto IL_0208;
				case 6:
					if (char.IsLetter(c))
					{
						num2 = 0;
						continue;
					}
					num2 = 17;
					continue;
				case 7:
					if (num5 < 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_0095;
				case 8:
					num5 = num4;
					num2 = 10;
					continue;
				case 10:
					goto IL_0095;
				case 11:
					num2 = 19;
					continue;
				case 12:
					goto IL_01B0;
				case 13:
					goto IL_0090;
				case 14:
				{
					int length;
					if (num4 >= length)
					{
						num2 = 1;
						continue;
					}
					c = A_0[num4];
					if (true)
					{
					}
					num2 = 15;
					continue;
				}
				case 15:
					if (char.IsDigit(c))
					{
						num2 = 11;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01B0;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 16:
					goto IL_01D6;
				case 17:
					if (c != '$')
					{
						num2 = 5;
						continue;
					}
					goto IL_01D6;
				case 18:
					goto IL_018A;
				case 19:
					if (num3 < 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_01B0;
				case 20:
				{
					if (A_0.Length < 2)
					{
						num2 = 2;
						continue;
					}
					num5 = -1;
					num6 = 0;
					num3 = -1;
					num7 = 0;
					num4 = 0;
					int length = A_0.Length;
					num2 = 18;
					continue;
				}
				case 21:
					goto IL_01D6;
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 20;
				continue;
				IL_0095:
				num6++;
				num2 = 16;
				continue;
				IL_018A:
				num2 = 14;
				continue;
				IL_01B0:
				num7++;
				num2 = 21;
				continue;
				IL_01D6:
				num4++;
				num2 = 3;
			}
			IL_0090:
			throw new ArgumentNullException(RecordTableEnumerator.b("倽ℿ⽁⅃", num));
			IL_0174:
			throw new ArgumentException(RecordTableEnumerator.b("倽ℿ⽁⅃晅⭇⭉≋⁍㽏♑瑓㑕㵗穙せ㭝\u135fᅡ䑣ብgཀྵɫ乭䉯剱ݳ\u0f75ᕷ\u1879፻ች\uf37f", num));
			IL_01AB:
			string text = A_0.Substring(num3, num7);
			string text2 = A_0.Substring(num5, num6);
			A_1 = int.Parse(text, NumberStyles.None, NumberFormatInfo.InvariantInfo);
			A_2 = sprṔ.ᜀ(text2);
			return;
			IL_0208:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("倽ℿ⽁⅃", num), RecordTableEnumerator.b("紽⠿⍁㙃❅⭇㹉⥋㱍灏", num) + c + RecordTableEnumerator.b("ḽ㜿⍁㝃晅♇╉㡋湍㕏⩑\u2453㍕㭗⹙㥛㩝也", num));
		}
		}
	}

	// Token: 0x06000008 RID: 8 RVA: 0x0000393C File Offset: 0x0000293C
	public static int ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 0;
				int length = A_0.Length;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (true)
						{
						}
						if (num2 >= length)
						{
							num3 = 3;
							continue;
						}
						char c = A_0[num2];
						num *= 26;
						num3 = 4;
						continue;
					}
					case 1:
						goto IL_007E;
					case 2:
						goto IL_007E;
					case 3:
						return num;
					case 4:
					{
						char c;
						num += (int)('\u0001' + ((c >= 'a') ? (c - 'a') : (c - 'A')));
						num2++;
						num3 = 1;
						continue;
					}
					}
					break;
					IL_007E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num;
					default:
						if (false)
						{
						}
						num3 = 0;
						break;
					}
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00003A14 File Offset: 0x00002A14
	public static string ᜀ(int A_0)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 1:
				goto IL_003E;
			case 2:
				if (A_0 < 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_003E;
			case 3:
				goto IL_0039;
			case 4:
				return text;
			}
			if (A_0 < 1)
			{
				num2 = 3;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return text;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				A_0--;
				text = string.Empty;
				num2 = 1;
				continue;
			}
			IL_003E:
			int num3 = A_0 % 26;
			A_0 = A_0 / 26 - 1;
			text = Convert.ToChar(65 + num3) + text;
			num2 = 2;
		}
		IL_0039:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭇╉⁋㭍㵏㱑ᵓ㡕㱗㽙\u245b", num), RecordTableEnumerator.b("ṇ⭉⁋㭍㕏牑❓㹕㝗⽙せ㩝䁟aţ䙥੧ཀྵᡫᥭᕯ\u1771\u1a73噵䥷呹", num));
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00003B00 File Offset: 0x00002B00
	public static string ᜂ(int A_0, int A_1)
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
		return sprṔ.ᜀ(A_0, A_1, false);
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00003B44 File Offset: 0x00002B44
	public static string ᜀ(int A_0, int A_1, bool A_2)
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
		return sprṔ.ᜀ(A_0, A_1, A_2, false);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00003B88 File Offset: 0x00002B88
	public static string ᜀ(int A_0, int A_1, bool A_2, bool A_3)
	{
		int num = 10;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003D;
			case 1:
				if (!A_3)
				{
					num2 = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003F;
				default:
					goto IL_00D3;
				}
				break;
			case 3:
				goto IL_00BB;
			case 4:
				goto IL_0052;
			case 5:
				if (A_2)
				{
					num2 = 3;
					continue;
				}
				goto IL_003F;
			}
			if (A_1 < 1)
			{
				num2 = 0;
				continue;
			}
			num2 = 5;
			continue;
			IL_003F:
			num2 = 1;
		}
		IL_003D:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ሿⵁ㍃晅ⅇ⑉⡋⭍⡏牑㵓╕硗ⵙ⹛ㅝ\u0e5fա䩣䙥Ⅷṩ䱫൭ᅯᱱ\u1a73\u1975౷婹ṻ᭽ꁿ\uee81\ue183\uf585ﮇꪉ\uf88b\ue68d\uf58fﲑ뒓ꞕ", num));
		IL_0052:
		if (true)
		{
		}
		return sprṔ.ᜀ(A_0) + A_1;
		IL_00BB:
		return string.Format(RecordTableEnumerator.b("ሿ㥁瑃㭅\u0b47ㅉ絋㍍", num), A_1, A_0);
		IL_00D3:
		if (false)
		{
		}
		return string.Concat(new object[]
		{
			'$',
			sprṔ.ᜀ(A_0),
			'$',
			A_1
		});
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00003CAC File Offset: 0x00002CAC
	public static string ᜀ(int A_0, int A_1, int A_2, int A_3)
	{
		int num = 19;
		string text;
		for (;;)
		{
			IL_0045:
			text = sprṔ.ᜂ(A_1, A_0);
			int num2 = 0;
			for (;;)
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
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (A_0 == A_2)
						{
							num2 = 1;
							continue;
						}
						goto IL_007B;
					case 1:
						num2 = 2;
						continue;
					case 2:
						goto IL_006D;
					case 3:
						return text;
					}
					goto IL_0045;
				}
				IL_006D:
				if (A_1 != A_3)
				{
					goto IL_007B;
				}
				num2 = 3;
			}
		}
		return text;
		IL_007B:
		string text2 = sprṔ.ᜂ(A_3, A_2);
		return text + RecordTableEnumerator.b("獈", num) + text2;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00003D5C File Offset: 0x00002D5C
	public static string ᜀ(int A_0, int A_1, int A_2, int A_3, bool A_4)
	{
		int num = 15;
		string text;
		for (;;)
		{
			IL_003D:
			text = sprṔ.ᜀ(A_1, A_0, A_4);
			int num2 = 3;
			for (;;)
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
					switch (num2)
					{
					case 0:
						return text;
					case 1:
						goto IL_0067;
					case 2:
						num2 = 1;
						continue;
					case 3:
						if (A_0 == A_2)
						{
							num2 = 2;
							continue;
						}
						goto IL_007D;
					}
					goto IL_003D;
				}
				IL_0067:
				if (true)
				{
				}
				if (A_1 != A_3)
				{
					goto IL_007D;
				}
				num2 = 0;
			}
		}
		return text;
		IL_007D:
		string text2 = sprṔ.ᜀ(A_3, A_2, A_4);
		return text + RecordTableEnumerator.b("罄", num) + text2;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00003E10 File Offset: 0x00002E10
	public static string ᜁ(int A_0, int A_1)
	{
		int num = 14;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_008D;
			case 2:
				num2 = 3;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (A_1 < 1)
					{
						num2 = 1;
						continue;
					}
					goto IL_008F;
				}
				break;
			}
			if (A_0 < 1)
			{
				break;
			}
			num2 = 2;
		}
		IL_003F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("❃⥅⑇㽉⅋⁍灏㵑♓癕⩗㕙⭛繝य़ౡc\u0365\u1067䩩իᵭ偯ᵱųɵ塷ᕹ\u1a7b幽\uf27f\ue381\uea83\ue185\ued87ꒉ", num));
		IL_008D:
		goto IL_003F;
		IL_008F:
		string text = sprṔ.ᜀ(A_0);
		return string.Concat(new object[]
		{
			RecordTableEnumerator.b("恃", num),
			text,
			RecordTableEnumerator.b("恃", num),
			A_1
		});
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00003EF0 File Offset: 0x00002EF0
	public static long ᜀ(int A_0, int A_1)
	{
		int num = 0;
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
					continue;
				default:
					if (false)
					{
					}
					if (A_0 < 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_008F;
				}
				break;
			case 2:
				goto IL_008D;
			case 3:
				num2 = 0;
				continue;
			}
			if (A_1 < 0)
			{
				break;
			}
			if (true)
			{
			}
			num2 = 3;
		}
		IL_003F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䄵䨷唹刻夽怿ぁ⭃ㅅ桇╉㹋湍㍏㵑㡓⍕㕗㑙籛㝝\u0e5f١ţṥ", num));
		IL_008D:
		goto IL_003F;
		IL_008F:
		return ((long)A_1 << 32) + (long)A_0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00003F94 File Offset: 0x00002F94
	[DebuggerStepThrough]
	public static int ᜁ(long A_0)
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
		return (int)((ulong)A_0 >> 32);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00003FD8 File Offset: 0x00002FD8
	[DebuggerStepThrough]
	public static int ᜀ(long A_0)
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
		return (int)(A_0 & (long)((ulong)(-1)));
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00004018 File Offset: 0x00003018
	public static string ᜀ(ref string A_0)
	{
		int num = 0;
		int num2 = 9;
		string text;
		for (;;)
		{
			int length;
			switch (num2)
			{
			case 0:
				text = text.Substring(text.IndexOf('(') + 1);
				num2 = 13;
				continue;
			case 1:
				goto IL_0061;
			case 2:
				goto IL_00CD;
			case 3:
				if (text[0] == '\'')
				{
					num2 = 12;
					continue;
				}
				return text;
			case 4:
				if (text[length - 1] == '\'')
				{
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				return text;
			case 5:
			{
				if (A_0.Length == 0)
				{
					num2 = 2;
					continue;
				}
				text = null;
				int num3 = A_0.IndexOf('!');
				num2 = 6;
				continue;
			}
			case 6:
			{
				int num3;
				if (num3 != -1)
				{
					num2 = 10;
					continue;
				}
				return text;
			}
			case 7:
				text = text.Substring(1, length - 2);
				num2 = 11;
				continue;
			case 8:
			{
				if (text.Contains(RecordTableEnumerator.b("ḵ", num)))
				{
					num2 = 0;
					continue;
				}
				int num3;
				A_0 = A_0.Substring(num3 + 1, A_0.Length - num3 - 1);
				num2 = 14;
				continue;
			}
			case 10:
			{
				int num3;
				text = A_0.Substring(0, num3).Replace(RecordTableEnumerator.b("ᄵἷ", num), RecordTableEnumerator.b("ᄵ", num));
				num2 = 8;
				continue;
			}
			case 11:
				return text;
			case 12:
				num2 = 4;
				continue;
			case 13:
				goto IL_0066;
			case 14:
				goto IL_0066;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 5;
			continue;
			IL_0066:
			length = text.Length;
			num2 = 3;
		}
		IL_0061:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00CD:
			throw new ArgumentException(RecordTableEnumerator.b("䐵夷吹嬻嬽฿⍁⥃⍅桇⥉ⵋ⁍灏㱑㭓≕硗㡙㥛繝՟ཡᑣብᅧ", num));
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵夷吹嬻嬽฿⍁⥃⍅", num));
		}
		return text;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00004244 File Offset: 0x00003244
	public static bool ᜁ(IList A_0)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				int num3;
				int count;
				bool flag;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					goto IL_00D2;
				case 2:
				{
					if (num3 >= count)
					{
						num2 = 9;
						continue;
					}
					IXLSRange ixlsrange = A_0[num3] as IXLSRange;
					num2 = 10;
					continue;
				}
				case 3:
					return flag;
				case 4:
					goto IL_0104;
				case 5:
					goto IL_0069;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D2;
					default:
						if (false)
						{
						}
						flag = false;
						num2 = 3;
						continue;
					}
					break;
				case 7:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					return flag;
				case 8:
					goto IL_0104;
				case 9:
					return flag;
				case 10:
				{
					IXLSRange ixlsrange;
					if (!ixlsrange.IsWrapText)
					{
						num2 = 6;
						continue;
					}
					num3++;
					num2 = 8;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				flag = true;
				count = A_0.Count;
				num3 = 0;
				num2 = 4;
				continue;
				IL_00D2:
				num2 = 2;
				continue;
				IL_0104:
				num2 = 7;
			}
			IL_0069:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽ℿⱁ⍃⍅\u0b47╉⁋⭍㍏♑㵓㥕㙗", num));
		}
		}
	}

	// Token: 0x06000015 RID: 21 RVA: 0x000043A8 File Offset: 0x000033A8
	public static void ᜀ(IList A_0, bool A_1)
	{
		for (;;)
		{
			IL_0034:
			int num = 0;
			int count = A_0.Count;
			int num2 = 3;
			for (;;)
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
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_0047;
					case 2:
						if (num >= count)
						{
							num2 = 0;
							continue;
						}
						goto IL_005D;
					case 3:
						goto IL_0047;
					}
					goto IL_0034;
					IL_0047:
					num2 = 2;
					continue;
				}
				IL_005D:
				if (true)
				{
				}
				((IXLSRange)A_0[num]).IsWrapText = A_1;
				num++;
				num2 = 1;
			}
		}
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00004448 File Offset: 0x00003448
	public static string ᜀ(IList A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int count = A_0.Count;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0056;
					case 1:
					{
						int num2;
						if (num2 >= count)
						{
							num = 7;
							continue;
						}
						IXLSRange ixlsrange = (IXLSRange)A_0[num2];
						num = 2;
						continue;
					}
					case 2:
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
							IXLSRange ixlsrange;
							string numberFormat;
							if (numberFormat != ixlsrange.NumberFormat)
							{
								num = 4;
								continue;
							}
							int num2;
							num2++;
							break;
						}
						}
						if (true)
						{
						}
						num = 3;
						continue;
					case 3:
						goto IL_00C9;
					case 4:
						goto IL_00C5;
					case 5:
					{
						if (count == 0)
						{
							num = 0;
							continue;
						}
						IXLSRange ixlsrange = (IXLSRange)A_0[0];
						string numberFormat = ixlsrange.NumberFormat;
						int num2 = 1;
						num = 6;
						continue;
					}
					case 6:
						goto IL_00C9;
					case 7:
					{
						string numberFormat;
						return numberFormat;
					}
					}
					break;
					IL_00C9:
					num = 1;
				}
			}
			IL_0056:
			return null;
			IL_00C5:
			return null;
		}
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00004564 File Offset: 0x00003564
	public static string ᜀ(IList<CellRange> A_0)
	{
		switch (0)
		{
		default:
		{
			string cellStyleName;
			for (;;)
			{
				int count = A_0.Count;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00BC;
					case 1:
						goto IL_00B8;
					case 2:
					{
						int num2;
						if (num2 >= count)
						{
							num = 3;
							continue;
						}
						IXLSRange ixlsrange = A_0[num2];
						num = 4;
						continue;
					}
					case 3:
						goto IL_00D8;
					case 4:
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
							IXLSRange ixlsrange;
							if (cellStyleName != ixlsrange.CellStyleName)
							{
								num = 1;
								continue;
							}
							int num2;
							num2++;
							break;
						}
						}
						num = 0;
						continue;
					case 5:
					{
						if (count == 0)
						{
							num = 7;
							continue;
						}
						IXLSRange ixlsrange = A_0[0];
						cellStyleName = ixlsrange.CellStyleName;
						int num2 = 1;
						num = 6;
						continue;
					}
					case 6:
						goto IL_00BC;
					case 7:
						goto IL_0056;
					}
					break;
					IL_00BC:
					num = 2;
				}
			}
			IL_0056:
			return null;
			IL_00B8:
			return null;
			IL_00D8:
			if (true)
			{
			}
			return cellStyleName;
		}
		}
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00004678 File Offset: 0x00003678
	public static string ᜀ(IList<IXLSRange> A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				int count = A_0.Count;
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_005E;
					case 1:
					{
						string cellStyleName;
						return cellStyleName;
					}
					case 2:
						goto IL_00C0;
					case 3:
					{
						int num2;
						if (num2 >= count)
						{
							num = 1;
							continue;
						}
						IXLSRange ixlsrange = A_0[num2];
						num = 6;
						continue;
					}
					case 4:
						goto IL_00C4;
					case 5:
						goto IL_00C4;
					case 6:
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
							string cellStyleName;
							IXLSRange ixlsrange;
							if (cellStyleName != ixlsrange.CellStyleName)
							{
								num = 2;
								continue;
							}
							int num2;
							num2++;
							break;
						}
						}
						num = 5;
						continue;
					case 7:
					{
						if (count == 0)
						{
							num = 0;
							continue;
						}
						IXLSRange ixlsrange = A_0[0];
						string cellStyleName = ixlsrange.CellStyleName;
						int num2 = 1;
						num = 4;
						continue;
					}
					}
					break;
					IL_00C4:
					num = 3;
				}
			}
			IL_005E:
			return null;
			IL_00C0:
			return null;
		}
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0000478C File Offset: 0x0000378C
	public static int ᜀ(string A_0, IWorkbook A_1, out int A_2, out int A_3, out int A_4, out int A_5)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2;
			Match match;
			for (;;)
			{
				A_5 = (A_4 = (A_3 = (A_2 = -1)));
				string[] array = A_0.Split(new char[] { ':' });
				num2 = array.Length;
				Regex regex = FormulaUtil.FullRowRangeRegex;
				match = regex.Match(A_0);
				int num3 = 13;
				for (;;)
				{
					long num5;
					switch (num3)
					{
					case 0:
						if (match.Index == 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_0107;
					case 1:
						num3 = 15;
						continue;
					case 2:
						if (num2 >= 1)
						{
							num3 = 4;
							continue;
						}
						goto IL_00E3;
					case 3:
					{
						long num4;
						A_4 = sprṔ.ᜁ(num4);
						A_5 = sprṔ.ᜀ(num4);
						num3 = 7;
						continue;
					}
					case 4:
						num5 = sprṔ.ᜁ(array[0]);
						A_4 = (A_2 = sprṔ.ᜁ(num5));
						A_5 = (A_3 = sprṔ.ᜀ(num5));
						num3 = 8;
						continue;
					case 5:
					{
						long num4 = sprṔ.ᜁ(array[1]);
						num3 = 9;
						continue;
					}
					case 6:
						num3 = 12;
						continue;
					case 7:
						goto IL_01B7;
					case 8:
						goto IL_00E3;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D2;
						default:
						{
							if (false)
							{
							}
							long num4;
							if (num5 != num4)
							{
								num3 = 3;
								continue;
							}
							return num2;
						}
						}
						break;
					case 10:
						goto IL_03B9;
					case 11:
						num3 = 16;
						continue;
					case 12:
						if (match.Length == A_0.Length)
						{
							num3 = 21;
							continue;
						}
						goto IL_02A7;
					case 13:
						if (match.Success)
						{
							goto IL_00D2;
						}
						goto IL_02A7;
					case 14:
						num3 = 0;
						continue;
					case 15:
						if (match.Length == A_0.Length)
						{
							num3 = 10;
							continue;
						}
						goto IL_0107;
					case 16:
						if (match.Index == 0)
						{
							num3 = 6;
							continue;
						}
						goto IL_02A7;
					case 17:
						if (num2 == 2)
						{
							num3 = 5;
							continue;
						}
						num3 = 20;
						continue;
					case 18:
						if (match.Success)
						{
							if (true)
							{
							}
							num3 = 14;
							continue;
						}
						goto IL_0107;
					case 19:
						goto IL_0301;
					case 20:
						if (num2 > 2)
						{
							num3 = 19;
							continue;
						}
						return num2;
					case 21:
						goto IL_01E5;
					}
					break;
					IL_00D2:
					num3 = 11;
					continue;
					IL_00E3:
					num3 = 17;
					continue;
					IL_0107:
					num5 = -1L;
					num3 = 2;
					continue;
					IL_02A7:
					regex = FormulaUtil.FullColumnRangeRegex;
					match = regex.Match(A_0);
					num3 = 18;
				}
			}
			IL_01B7:
			return num2;
			IL_01E5:
			A_3 = 1;
			A_5 = A_1.MaxColumnCount;
			string text = UtilityMethods.ᜀ(match.Groups[RecordTableEnumerator.b("派⹀㑂瑄", num)].Value);
			string text2 = UtilityMethods.ᜀ(match.Groups[RecordTableEnumerator.b("派⹀㑂睄", num)].Value);
			A_2 = Convert.ToInt32(text);
			A_4 = Convert.ToInt32(text2);
			return num2;
			IL_0301:
			throw new ArgumentException();
			IL_03B9:
			string text3 = UtilityMethods.ᜀ(match.Groups[RecordTableEnumerator.b("簾⹀⽂い⩆❈穊", num)].Value);
			string text4 = UtilityMethods.ᜀ(match.Groups[RecordTableEnumerator.b("簾⹀⽂い⩆❈祊", num)].Value);
			A_3 = sprṔ.ᜀ(text3);
			A_5 = sprṔ.ᜀ(text4);
			A_2 = 1;
			A_4 = A_1.MaxRowCount;
			return num2;
		}
		}
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00004B64 File Offset: 0x00003B64
	public static Rectangle ᜀ(IXLSRange A_0, bool A_1)
	{
		int num = 2;
		Rectangle rectangle;
		for (;;)
		{
			for (;;)
			{
				rectangle = new Rectangle(-1, -1, -1, -1);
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
							if (true)
							{
							}
							if (A_1)
							{
								num2 = 3;
								continue;
							}
							return rectangle;
						}
						break;
					case 1:
						if (A_0 == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_009D;
					case 2:
						num2 = 0;
						continue;
					case 3:
						goto IL_009B;
					}
					break;
				}
			}
		}
		return rectangle;
		IL_009B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷嬹刻夽┿", num));
		IL_009D:
		rectangle.Y = A_0.Row;
		rectangle.Height = A_0.LastRow - rectangle.Y;
		rectangle.X = A_0.Column;
		rectangle.Width = A_0.LastColumn - rectangle.X;
		return rectangle;
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00004C68 File Offset: 0x00003C68
	// Note: this type is marked as 'beforefieldinit'.
	static sprṔ()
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
		sprṔ.\u1713 = new sprṔ.TCellType[]
		{
			sprṔ.TCellType.RK,
			sprṔ.TCellType.Number,
			sprṔ.TCellType.Formula
		};
	}

	// Token: 0x04000004 RID: 4
	private const char ᜀ = '$';

	// Token: 0x04000005 RID: 5
	public const string ᜁ = "mm/dd/yyyy";

	// Token: 0x04000006 RID: 6
	public const string ᜂ = "h:mm:ss";

	// Token: 0x04000007 RID: 7
	public const string ᜃ = "0.00";

	// Token: 0x04000008 RID: 8
	public const string ᜄ = "@";

	// Token: 0x04000009 RID: 9
	public const string ᜅ = "General";

	// Token: 0x0400000A RID: 10
	private const string ᜆ = "{{={0}}}";

	// Token: 0x0400000B RID: 11
	private const string ᜇ = "This method should be called for single cells only.";

	// Token: 0x0400000C RID: 12
	public const string ᜈ = "Normal";

	// Token: 0x0400000D RID: 13
	internal const int ᜉ = 15;

	// Token: 0x0400000E RID: 14
	private const bool ᜊ = false;

	// Token: 0x0400000F RID: 15
	private const char ᜋ = 'C';

	// Token: 0x04000010 RID: 16
	private const char ᜌ = 'R';

	// Token: 0x04000011 RID: 17
	private const char ᜍ = '[';

	// Token: 0x04000012 RID: 18
	private const char ᜎ = ']';

	// Token: 0x04000013 RID: 19
	private const string ᜏ = "R{0}C{1}";

	// Token: 0x04000014 RID: 20
	private const long ᜐ = 31241376000000000L;

	// Token: 0x04000015 RID: 21
	private const int ᜑ = 61;

	// Token: 0x04000016 RID: 22
	private const int \u1712 = 32;

	// Token: 0x04000017 RID: 23
	private static readonly sprṔ.TCellType[] \u1713;

	// Token: 0x02000237 RID: 567
	public enum TCellType
	{
		// Token: 0x040011FB RID: 4603
		Number = 515,
		// Token: 0x040011FC RID: 4604
		RK = 638,
		// Token: 0x040011FD RID: 4605
		LabelSST = 253,
		// Token: 0x040011FE RID: 4606
		Blank = 513,
		// Token: 0x040011FF RID: 4607
		Formula = 6,
		// Token: 0x04001200 RID: 4608
		BoolErr = 517,
		// Token: 0x04001201 RID: 4609
		RString = 214,
		// Token: 0x04001202 RID: 4610
		Label = 516
	}
}
