using System;
using System.Collections.Generic;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;

// Token: 0x02000A77 RID: 2679
internal class spr\u1D47
{
	// Token: 0x060053CB RID: 21451 RVA: 0x00436B24 File Offset: 0x00435B24
	public static string ᜀ(int A_0, PdfNumberStyle A_1)
	{
		for (;;)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch (A_1)
					{
					case PdfNumberStyle.None:
						goto IL_0082;
					case PdfNumberStyle.Numeric:
						goto IL_00AD;
					case PdfNumberStyle.LowerLatin:
						goto IL_0076;
					case PdfNumberStyle.LowerRoman:
						goto IL_006A;
					case PdfNumberStyle.UpperLatin:
						goto IL_00A6;
					case PdfNumberStyle.UpperRoman:
						goto IL_0088;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A6;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					}
					break;
				case 1:
					goto IL_009A;
				case 2:
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_006A:
		return spr\u1D47.ᜁ(A_0).ToLower();
		IL_0076:
		return spr\u1D47.ᜀ(A_0).ToLower();
		IL_0082:
		return string.Empty;
		IL_0088:
		return spr\u1D47.ᜁ(A_0);
		IL_009A:
		return string.Empty;
		IL_00A6:
		return spr\u1D47.ᜀ(A_0);
		IL_00AD:
		return A_0.ToString();
	}

	// Token: 0x060053CC RID: 21452 RVA: 0x00436BEC File Offset: 0x00435BEC
	private static string ᜁ(int A_0)
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 1000, PdfNamedAction.b("삌", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 900, PdfNamedAction.b("캌슎", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 500, PdfNamedAction.b("즌", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 400, PdfNamedAction.b("캌쮎", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 100, PdfNamedAction.b("캌", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 90, PdfNamedAction.b("햌첎", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 50, PdfNamedAction.b("소", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 40, PdfNamedAction.b("햌쎎", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 10, PdfNamedAction.b("햌", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 9, PdfNamedAction.b("쒌힎", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 5, PdfNamedAction.b("\udb8c", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 4, PdfNamedAction.b("쒌\ud98e", num)));
		stringBuilder.Append(spr\u1D47.ᜀ(ref A_0, 1, PdfNamedAction.b("쒌", num)));
		return stringBuilder.ToString();
	}

	// Token: 0x060053CD RID: 21453 RVA: 0x00436DCC File Offset: 0x00435DCC
	private static string ᜀ(int A_0)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			Stack<int> stack;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				stack = spr\u1D47.ᜀ((float)A_0);
				stringBuilder = new StringBuilder();
				break;
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006F;
				case 1:
					goto IL_0056;
				case 2:
				{
					if (stack.Count <= 0)
					{
						num = 0;
						continue;
					}
					if (true)
					{
					}
					int num2 = stack.Pop();
					spr\u1D47.ᜀ(stringBuilder, num2);
					num = 3;
					continue;
				}
				case 3:
					goto IL_0056;
				}
				break;
				IL_0056:
				num = 2;
			}
		}
		IL_006F:
		return stringBuilder.ToString();
	}

	// Token: 0x060053CE RID: 21454 RVA: 0x00436E74 File Offset: 0x00435E74
	private static string ᜀ(ref int A_0, int A_1, string A_2)
	{
		StringBuilder stringBuilder;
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
				stringBuilder = new StringBuilder();
				break;
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0063;
				case 1:
					goto IL_004E;
				case 2:
					goto IL_004E;
				case 3:
					if (A_0 < A_1)
					{
						num = 0;
						continue;
					}
					A_0 -= A_1;
					stringBuilder.Append(A_2);
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
				IL_004E:
				num = 3;
			}
		}
		IL_0063:
		return stringBuilder.ToString();
	}

	// Token: 0x060053CF RID: 21455 RVA: 0x00436F10 File Offset: 0x00435F10
	private static Stack<int> ᜀ(float A_0)
	{
		int num = 6;
		int num2 = 0;
		for (;;)
		{
			float num3;
			Stack<int> stack;
			switch (num2)
			{
			case 1:
				goto IL_010B;
			case 2:
				if (num3 == 0f)
				{
					num2 = 9;
					continue;
				}
				A_0 /= 26f;
				num2 = 5;
				continue;
			case 3:
				num2 = 7;
				continue;
			case 4:
				return stack;
			case 5:
				goto IL_010B;
			case 6:
				if (true)
				{
				}
				goto IL_007B;
			case 7:
				if (A_0 > 0f)
				{
					num2 = 8;
					continue;
				}
				return stack;
			case 8:
				stack.Push((int)A_0);
				num2 = 4;
				continue;
			case 9:
				A_0 = A_0 / 26f - 1f;
				num3 = 26f;
				num2 = 1;
				continue;
			case 10:
				goto IL_0079;
			case 11:
				goto IL_007B;
			case 12:
				if ((float)((int)A_0) <= 26f)
				{
					num2 = 3;
					continue;
				}
				num3 = A_0 % 26f;
				num2 = 2;
				continue;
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
				if (A_0 > 0f)
				{
					stack = new Stack<int>();
					num2 = 11;
					continue;
				}
				break;
			}
			num2 = 10;
			continue;
			IL_007B:
			num2 = 12;
			continue;
			IL_010B:
			stack.Push((int)num3);
			num2 = 6;
		}
		IL_0079:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue583\uf485\ue987\ue889\ue58b\ued8d", num), PdfNamedAction.b("튃\ue785\ue487ﾉ\ue98b꺍\uf38f\uf391望뚕\uf697\uf599\ue89b뺝슟잡蒣쪥춧\ud9a9\udfab躭肯", num));
	}

	// Token: 0x060053D0 RID: 21456 RVA: 0x004370B8 File Offset: 0x004360B8
	private static void ᜀ(StringBuilder A_0, int A_1)
	{
		int num = 6;
		int num2 = 0;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 1:
				goto IL_003C;
			case 2:
				if (A_1 > 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_00B0;
			case 3:
				goto IL_0065;
			case 4:
				num2 = 5;
				continue;
			case 5:
				if (A_1 > 26)
				{
					num2 = 3;
					continue;
				}
				goto IL_00D2;
			}
			while (A_0 != null)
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
					num2 = 2;
					goto IL_0013;
				}
			}
			num2 = 1;
		}
		IL_003C:
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue683\uf385\ue187\ue689\ue88b\ueb8d\ue28f", num));
		IL_0065:
		IL_00B0:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uea83\uf385\ue587\ue889\ue98bﲍ", num), PdfNamedAction.b("튃\ue785\ue487ﾉ\ue98b꺍\uf38f\uf391望뚕\uf697\uf599\ue89b뺝슟잡蒣쪥춧\ud9a9\udfab躭肯銱햳\ud8b5\udcb7骹\udbbb첽ꖿꏁ냃ꏅ뫇\ueac9ﻋ\uf8cd", num));
		IL_00D2:
		char c = (char)(64 + A_1);
		A_0.Append(c);
	}

	// Token: 0x04003C11 RID: 15377
	private const float ᜀ = 26f;

	// Token: 0x04003C12 RID: 15378
	private const int ᜁ = 64;
}
