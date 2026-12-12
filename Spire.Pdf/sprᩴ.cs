using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020006A8 RID: 1704
internal class spr\u1A74
{
	// Token: 0x060031B1 RID: 12721 RVA: 0x0028EE5C File Offset: 0x0028DE5C
	private spr\u1A74()
	{
	}

	// Token: 0x060031B2 RID: 12722 RVA: 0x0028EE70 File Offset: 0x0028DE70
	public static string ᜄ(string A_0, string A_1)
	{
		while (!spr\u1A74.ᜂ(A_1))
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return spr\u1A74.ᜁ(A_0, A_1);
			}
		}
		return A_1;
	}

	// Token: 0x060031B3 RID: 12723 RVA: 0x0028EEC0 File Offset: 0x0028DEC0
	public static string ᜃ(string A_0, string A_1)
	{
		for (;;)
		{
			A_1 = spr\u1A74.ᜄ(A_1);
			if (spr\u1A74.ᜂ(A_1))
			{
				return A_1;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0030;
			}
		}
		IL_0030:
		if (false)
		{
		}
		return spr\u1A74.ᜁ(A_0, A_1);
	}

	// Token: 0x060031B4 RID: 12724 RVA: 0x0028EF18 File Offset: 0x0028DF18
	public static string ᜐ(string A_0)
	{
		int num;
		for (;;)
		{
			num = A_0.IndexOf('#');
			if (num >= 0)
			{
				goto IL_003F;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0025;
			}
		}
		IL_0025:
		if (false)
		{
		}
		if (true)
		{
		}
		return A_0;
		IL_003F:
		return A_0.Substring(0, num);
	}

	// Token: 0x060031B5 RID: 12725 RVA: 0x0028EF6C File Offset: 0x0028DF6C
	public static string ᜏ(string A_0)
	{
		int num;
		for (;;)
		{
			num = A_0.IndexOf('#');
			if (num >= 0)
			{
				goto IL_0043;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0025;
			}
		}
		IL_0025:
		if (false)
		{
		}
		if (true)
		{
		}
		return string.Empty;
		IL_0043:
		return A_0.Substring(num + 1);
	}

	// Token: 0x060031B6 RID: 12726 RVA: 0x0028EFC8 File Offset: 0x0028DFC8
	public static string ᜂ(string A_0, string A_1)
	{
		int num = 12;
		int num2 = 2;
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
					goto IL_005A;
				}
				break;
			case 1:
				goto IL_0076;
			case 3:
				A_0 = string.Empty;
				num2 = 1;
				continue;
			case 4:
				if (spr\u1CC6.ᜋ(A_1))
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				return A_0;
			}
			IL_0037:
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			goto IL_0076;
			goto IL_0037;
			IL_0076:
			num2 = 4;
		}
		IL_005A:
		if (false)
		{
		}
		return A_0 + PdfNamedAction.b("ꦉ", num) + A_1;
	}

	// Token: 0x060031B7 RID: 12727 RVA: 0x0028F088 File Offset: 0x0028E088
	public static bool ᜎ(string A_0)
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
		return A_0.IndexOf(':') > 1;
	}

	// Token: 0x060031B8 RID: 12728 RVA: 0x0028F0D0 File Offset: 0x0028E0D0
	public static bool ᜍ(string A_0)
	{
		while (!spr\u1A74.ᜌ(A_0))
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return spr\u1A74.ᜋ(A_0);
			}
		}
		return true;
	}

	// Token: 0x060031B9 RID: 12729 RVA: 0x0028F120 File Offset: 0x0028E120
	public static bool ᜌ(string A_0)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00C6;
			case 1:
				if (A_0[2] != '\\')
				{
					num = 4;
					continue;
				}
				return true;
			case 2:
				if (spr\u1A74.ᜁ(A_0[0]))
				{
					num = 7;
					continue;
				}
				return false;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C6;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 4:
				goto IL_006D;
			case 6:
				num = 1;
				continue;
			case 7:
				num = 0;
				continue;
			}
			if (A_0.Length > 2)
			{
				num = 3;
				continue;
			}
			return false;
			IL_00C6:
			if (A_0[1] != ':')
			{
				return false;
			}
			num = 6;
		}
		IL_006D:
		return A_0[2] == '/';
	}

	// Token: 0x060031BA RID: 12730 RVA: 0x0028F21C File Offset: 0x0028E21C
	public static bool ᜋ(string A_0)
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return A_0.StartsWith(PdfNamedAction.b("풇횉", num));
	}

	// Token: 0x060031BB RID: 12731 RVA: 0x0028F274 File Offset: 0x0028E274
	public static bool ᜊ(string A_0)
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return A_0.StartsWith(PdfNamedAction.b("\ue783\uef85\uec87낉", num));
	}

	// Token: 0x060031BC RID: 12732 RVA: 0x0028F2CC File Offset: 0x0028E2CC
	private static bool ᜁ(char A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 5;
				continue;
			case 1:
				goto IL_0064;
			case 2:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007B;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_0083;
			case 4:
				if (A_0 >= 'A')
				{
					goto IL_007B;
				}
				return false;
			case 5:
				if (A_0 > 'z')
				{
					num = 1;
					continue;
				}
				return true;
			}
			if (A_0 >= 'a')
			{
				num = 0;
				continue;
			}
			IL_0064:
			num = 4;
			continue;
			IL_007B:
			num = 3;
		}
		IL_0083:
		return A_0 <= 'Z';
	}

	// Token: 0x060031BD RID: 12733 RVA: 0x0028F378 File Offset: 0x0028E378
	public static string ᜁ(string A_0, string A_1)
	{
		int num = 5;
		int num2 = 4;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				text = PdfNamedAction.b("\udf82", num);
				num2 = 5;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C5;
				default:
					goto IL_00AC;
				}
				break;
			case 2:
				if (A_0.EndsWith(text))
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_0108;
			case 3:
				goto IL_00C5;
			case 5:
				goto IL_004B;
			case 6:
				return A_1;
			case 7:
				goto IL_004B;
			}
			if (!spr\u1CC6.ᜋ(A_0))
			{
				num2 = 6;
				continue;
			}
			num2 = 3;
			continue;
			IL_004B:
			num2 = 2;
			continue;
			IL_00C5:
			if (A_0.IndexOf(PdfNamedAction.b("\udf82", num)) != -1)
			{
				num2 = 0;
			}
			else
			{
				text = PdfNamedAction.b("겂", num);
				num2 = 7;
			}
		}
		return A_1;
		IL_00AC:
		if (false)
		{
		}
		return A_0 + A_1;
		IL_0108:
		return A_0 + text + A_1;
	}

	// Token: 0x060031BE RID: 12734 RVA: 0x0028F498 File Offset: 0x0028E498
	public static string ᜉ(string A_0)
	{
		int num = 10;
		int num2;
		for (;;)
		{
			num2 = A_0.LastIndexOfAny(spr\u1A74.ᜂ);
			if (num2 < 0)
			{
				goto IL_0058;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0039;
			}
		}
		IL_0039:
		if (false)
		{
		}
		return A_0.Substring(0, Math.Max(num2, 1));
		IL_0058:
		return PdfNamedAction.b("ꚇ", num);
	}

	// Token: 0x060031BF RID: 12735 RVA: 0x0028F50C File Offset: 0x0028E50C
	public static bool ᜈ(string A_0)
	{
		int num = 1;
		int num3;
		int i;
		for (;;)
		{
			int num2 = A_0.LastIndexOf('.');
			num3 = A_0.LastIndexOfAny(spr\u1A74.ᜂ);
			i = A_0.IndexOf(PdfNamedAction.b("䕾꺀겂", num));
			int num4 = 3;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					num4 = 2;
					continue;
				case 1:
					goto IL_00B5;
				case 2:
					while (i < 0)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_007F;
						}
					}
					num4 = 1;
					continue;
				case 3:
					if (true)
					{
					}
					if (num2 > num3)
					{
						num4 = 0;
						continue;
					}
					return false;
				}
				break;
			}
		}
		IL_007F:
		if (false)
		{
		}
		return true;
		IL_00B5:
		return i + 2 != num3;
	}

	// Token: 0x060031C0 RID: 12736 RVA: 0x0028F5D4 File Offset: 0x0028E5D4
	public static bool ᜇ(string A_0)
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return A_0.StartsWith(PdfNamedAction.b("ꞃ", num));
	}

	// Token: 0x060031C1 RID: 12737 RVA: 0x0028F62C File Offset: 0x0028E62C
	public static string ᜆ(string A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			if (spr\u1A74.ᜃ(A_0))
			{
				goto IL_003A;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0028;
			}
		}
		IL_0028:
		if (false)
		{
		}
		return A_0;
		IL_003A:
		return spr\u1A74.ᜅ(A_0);
	}

	// Token: 0x060031C2 RID: 12738 RVA: 0x0028F67C File Offset: 0x0028E67C
	public static string ᜅ(string A_0)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num = 0;
			int num2 = 7;
			for (;;)
			{
				char c;
				switch (num2)
				{
				case 0:
					goto IL_0044;
				case 1:
					if (num >= A_0.Length)
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					c = A_0[num];
					num2 = 5;
					continue;
				case 2:
					goto IL_00A8;
				case 3:
					goto IL_00D1;
				case 4:
					goto IL_00CF;
				case 5:
					if (spr\u1A74.ᜀ(c))
					{
						num2 = 3;
						continue;
					}
					stringBuilder.Append(c);
					num2 = 6;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D1;
					default:
						if (false)
						{
						}
						goto IL_0044;
					}
					break;
				case 7:
					goto IL_00A8;
				}
				break;
				IL_0044:
				num++;
				num2 = 2;
				continue;
				IL_00A8:
				num2 = 1;
				continue;
				IL_00D1:
				spr\u1A74.ᜀ(stringBuilder, c);
				num2 = 0;
			}
		}
		IL_00CF:
		return stringBuilder.ToString();
	}

	// Token: 0x060031C3 RID: 12739 RVA: 0x0028F778 File Offset: 0x0028E778
	public static string ᜄ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			StringBuilder stringBuilder;
			for (;;)
			{
				int num2;
				char c;
				switch (num)
				{
				case 0:
					return A_0;
				case 1:
					goto IL_00F5;
				case 2:
					if (num2 >= A_0.Length)
					{
						num = 8;
						continue;
					}
					c = A_0[num2];
					num = 12;
					continue;
				case 3:
					num = 10;
					continue;
				case 4:
					goto IL_00F5;
				case 5:
				{
					string text;
					stringBuilder.Append(spr\u1A74.ᜀ(text));
					num2 += 3;
					num = 4;
					continue;
				}
				case 7:
					goto IL_00F5;
				case 8:
					goto IL_0116;
				case 9:
				{
					string text;
					if (spr\u1A74.ᜁ(text))
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					goto IL_011A;
				}
				case 10:
					if (num2 + 2 < A_0.Length)
					{
						num = 11;
						continue;
					}
					goto IL_011A;
				case 11:
				{
					string text = A_0.Substring(num2, 3);
					num = 9;
					continue;
				}
				case 12:
					if (c == '%')
					{
						num = 3;
						continue;
					}
					goto IL_011A;
				}
				if (!spr\u1CC6.ᜋ(A_0))
				{
					num = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return A_0;
				default:
					if (false)
					{
					}
					stringBuilder = new StringBuilder();
					num2 = 0;
					num = 7;
					continue;
				}
				IL_00F5:
				num = 2;
				continue;
				IL_011A:
				stringBuilder.Append(c);
				num2++;
				num = 1;
			}
			return A_0;
			IL_0116:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x060031C4 RID: 12740 RVA: 0x0028F910 File Offset: 0x0028E910
	private static bool ᜀ(char A_0)
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return PdfNamedAction.b("ꮊ놌놎\uea90\uee92\ue994즖슘욚ﶜ붞蒠", num).IndexOf(A_0) >= 0;
	}

	// Token: 0x060031C5 RID: 12741 RVA: 0x0028F970 File Offset: 0x0028E970
	private static bool ᜃ(string A_0)
	{
		int num = 16;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return false;
			case 1:
				if (!spr\u1A74.ᜁ(A_0.Substring(num2, 3)))
				{
					num = 17;
					continue;
				}
				goto IL_00D1;
			case 2:
				goto IL_00CF;
			case 3:
				num = 4;
				continue;
			case 4:
				if (num2 + 2 < A_0.Length)
				{
					goto IL_0118;
				}
				goto IL_00D1;
			case 5:
				if (A_0.IndexOfAny(spr\u1A74.ᜁ) < 0)
				{
					num2 = 0;
					num = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0118;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				break;
			case 6:
				num = 10;
				continue;
			case 7:
				return true;
			case 8:
				goto IL_0128;
			case 9:
				if (!spr\u1A74.ᜌ(A_0))
				{
					num = 6;
					continue;
				}
				return false;
			case 10:
				if (spr\u1A74.ᜋ(A_0))
				{
					num = 2;
					continue;
				}
				num = 5;
				continue;
			case 11:
				return false;
			case 12:
				if (A_0[num2] == '%')
				{
					num = 3;
					continue;
				}
				goto IL_00D1;
			case 13:
				if (true)
				{
				}
				num = 1;
				continue;
			case 14:
				if (num2 >= A_0.Length)
				{
					num = 11;
					continue;
				}
				num = 12;
				continue;
			case 15:
				goto IL_0128;
			case 17:
				return true;
			}
			if (!spr\u1CC6.ᜋ(A_0))
			{
				num = 0;
				continue;
			}
			num = 9;
			continue;
			IL_00D1:
			num2++;
			num = 15;
			continue;
			IL_0118:
			num = 13;
			continue;
			IL_0128:
			num = 14;
		}
		return false;
		IL_00CF:
		return false;
	}

	// Token: 0x060031C6 RID: 12742 RVA: 0x0028FB44 File Offset: 0x0028EB44
	private static bool ᜂ(string A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007F;
				case 2:
					num = 3;
					continue;
				case 3:
					if (!spr\u1A74.ᜌ(A_0))
					{
						num = 0;
						continue;
					}
					return true;
				}
				if (spr\u1A74.ᜎ(A_0))
				{
					return true;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
			}
		}
		IL_007F:
		if (true)
		{
		}
		return spr\u1A74.ᜋ(A_0);
	}

	// Token: 0x060031C7 RID: 12743 RVA: 0x0028FBD4 File Offset: 0x0028EBD4
	private static bool ᜁ(string A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (spr\u1CC6.ᜀ(A_0[1]))
					{
						num = 1;
						continue;
					}
					return false;
				case 1:
					goto IL_0069;
				case 2:
					num = 5;
					continue;
				case 3:
					num = 0;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						if (A_0[0] == '%')
						{
							num = 3;
							continue;
						}
						return false;
					}
					break;
				}
				if (A_0.Length != 3)
				{
					return false;
				}
				num = 2;
			}
		}
		IL_0069:
		return spr\u1CC6.ᜀ(A_0[2]);
	}

	// Token: 0x060031C8 RID: 12744 RVA: 0x0028FC9C File Offset: 0x0028EC9C
	private static char ᜀ(string A_0)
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
		return (char)(spr\u1CC6.ᜂ(A_0[1]) * 16 + spr\u1CC6.ᜂ(A_0[2]));
	}

	// Token: 0x060031C9 RID: 12745 RVA: 0x0028FCF4 File Offset: 0x0028ECF4
	private static void ᜀ(StringBuilder A_0, char A_1)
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
		A_0.Append('%');
		A_0.Append(spr\u1CC6.ᜁ((byte)A_1));
	}

	// Token: 0x060031CA RID: 12746 RVA: 0x0028FD48 File Offset: 0x0028ED48
	public static string ᜀ(string A_0, string A_1)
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
			if (!(Path.GetFileName(A_1) == A_1))
			{
				if (true)
				{
				}
				return A_1;
			}
			break;
		}
		return Path.Combine(Path.GetDirectoryName(A_0), Path.GetFileName(A_1));
	}

	// Token: 0x060031CB RID: 12747 RVA: 0x0028FDA8 File Offset: 0x0028EDA8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1A74()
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
		spr\u1A74.ᜁ = new char[]
		{
			' ', '<', '>', '{', '}', '|', '^', '[', ']', '`',
			'"'
		};
		spr\u1A74.ᜂ = new char[] { '/', '\\' };
	}

	// Token: 0x04002775 RID: 10101
	private const string ᜀ = " <>{}|^[]`\"%";

	// Token: 0x04002776 RID: 10102
	private static readonly char[] ᜁ;

	// Token: 0x04002777 RID: 10103
	private static readonly char[] ᜂ;
}
