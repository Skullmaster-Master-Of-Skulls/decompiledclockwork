using System;
using System.Globalization;
using System.Threading;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020002F9 RID: 761
internal class sprᢶ : sprἏ
{
	// Token: 0x06002EFE RID: 12030 RVA: 0x001A3DA4 File Offset: 0x001A2DA4
	public override int ᜀ(string A_0, int A_1)
	{
		int num = 12;
		int num2 = 10;
		for (;;)
		{
			int length;
			switch (num2)
			{
			case 0:
				goto IL_00D2;
			case 1:
				if (string.Compare(A_0, A_1, RecordTableEnumerator.b("\u0341\u0943楅ᡇ\u0749", num), 0, sprᢶ.ᜅ, StringComparison.CurrentCultureIgnoreCase) == 0)
				{
					num2 = 5;
					continue;
				}
				return A_1;
			case 2:
				goto IL_00BE;
			case 3:
				num2 = 8;
				continue;
			case 4:
				goto IL_00E3;
			case 5:
				this.ᜁ = RecordTableEnumerator.b("\u0341\u0943楅ᡇ\u0749", num);
				A_1 += sprᢶ.ᜅ;
				num2 = 9;
				continue;
			case 6:
				goto IL_0076;
			case 7:
				if (A_1 >= 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_007B;
			case 8:
				if (A_1 > length - 1)
				{
					num2 = 2;
					continue;
				}
				num2 = 1;
				continue;
			case 9:
				return A_1;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D2;
				}
				if (false)
				{
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			length = A_0.Length;
			num2 = 0;
			continue;
			IL_00D2:
			if (length == 0)
			{
				num2 = 4;
			}
			else
			{
				num2 = 7;
			}
		}
		IL_0076:
		throw new ArgumentNullException(RecordTableEnumerator.b("⑁⭃㑅╇⭉㡋", num));
		IL_007B:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭁\u0d43⡅ⱇ⽉㑋", num), RecordTableEnumerator.b("ᑁ╃⩅㵇⽉汋ⵍㅏ㱑㩓㥕ⱗ穙㹛㭝䁟\u0e61ţᕥ᭧䩩ᡫ٭ᅯᱱ味䙵塷᭹ቻ\u1a7dꁿ\ue581\uf683\ue385\ue987ﺉ\ue98bﲍ낏\ue691ﲓ\uf795\uf697몙\ue89b\uf69d솟첡蒣삥잧\ud8a9솫쾭쒯銱\ud8b3펵횷\uddb9좻횽\ue0bf\uefc1\ue4c3\uf7c5\ue6c7", num));
		IL_00BE:
		goto IL_007B;
		IL_00E3:
		throw new ArgumentException(RecordTableEnumerator.b("ᅁぃ㑅ⅇ⑉⭋湍㍏㍑㩓㡕㝗⹙籛㱝՟䉡ţ\u0b65ᡧṩᕫ䁭", num), RecordTableEnumerator.b("⑁⭃㑅╇⭉㡋", num));
	}

	// Token: 0x06002EFF RID: 12031 RVA: 0x001A3F58 File Offset: 0x001A2F58
	public override string ᜀ(ref double A_0, bool A_1, CultureInfo A_2, sprᨠ A_3)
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
			int hour = DateTime.FromOADate(A_0).Hour;
			if (hour <= 12)
			{
				return A_2.DateTimeFormat.AMDesignator;
			}
			break;
		}
		}
		return A_2.DateTimeFormat.PMDesignator;
	}

	// Token: 0x06002F00 RID: 12032 RVA: 0x001A3FC4 File Offset: 0x001A2FC4
	public override string ᜀ(string A_0, bool A_1)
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
		throw new NotSupportedException();
	}

	// Token: 0x06002F01 RID: 12033 RVA: 0x001A4004 File Offset: 0x001A3004
	internal new static string ᜀ(string A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				int num3;
				int num4;
				bool flag;
				int num5;
				bool flag2;
				CultureInfo currentCulture;
				switch (num2)
				{
				case 0:
					num2 = 11;
					continue;
				case 1:
					if (num3 == 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_009F;
				case 2:
					if (true)
					{
					}
					if (num4 == 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_009F;
				case 3:
					goto IL_006D;
				case 4:
					num2 = 2;
					continue;
				case 5:
					goto IL_013E;
				case 6:
					if (flag)
					{
						num2 = 12;
						continue;
					}
					return A_0;
				case 8:
					if (A_0.Contains(RecordTableEnumerator.b("䠻䨽", num)))
					{
						num2 = 0;
						continue;
					}
					return A_0;
				case 9:
					flag2 = num5 != 0;
					goto IL_0147;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return A_0;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				case 11:
					if (currentCulture.DateTimeFormat.ShortTimePattern.Contains(RecordTableEnumerator.b("䠻䨽", num)))
					{
						num2 = 5;
						continue;
					}
					return A_0;
				case 12:
					num2 = 8;
					continue;
				case 13:
					flag2 = true;
					goto IL_0147;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				currentCulture = Thread.CurrentThread.CurrentCulture;
				num3 = new sprᩆ().ᜀ(A_0, 0);
				num4 = new sprᡥ().ᜀ(A_0, num3);
				num5 = new spr\u173F().ᜀ(A_0, num4);
				num2 = 1;
				continue;
				IL_009F:
				num2 = 13;
				continue;
				IL_0147:
				flag = flag2;
				num2 = 6;
			}
			IL_006D:
			throw new ArgumentNullException(A_0);
			IL_013E:
			return A_0.Replace(RecordTableEnumerator.b("䠻䨽", num), RecordTableEnumerator.b("紻猽漿ቁ\u0943", num));
		}
		}
	}

	// Token: 0x06002F02 RID: 12034 RVA: 0x001A4208 File Offset: 0x001A3208
	internal override TokenType ᜀ()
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
		return TokenType.AmPm;
	}

	// Token: 0x06002F03 RID: 12035 RVA: 0x001A4248 File Offset: 0x001A3248
	// Note: this type is marked as 'beforefieldinit'.
	static sprᢶ()
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᢶ.ᜅ = RecordTableEnumerator.b("簼爾湀ፂࡄ", num).Length;
	}

	// Token: 0x04001519 RID: 5401
	private new const string ᜀ = "tt";

	// Token: 0x0400151A RID: 5402
	private new const string ᜁ = "AM/PM";

	// Token: 0x0400151B RID: 5403
	private new const int ᜂ = 12;

	// Token: 0x0400151C RID: 5404
	private new const string ᜃ = "AM";

	// Token: 0x0400151D RID: 5405
	private const string ᜄ = "PM";

	// Token: 0x0400151E RID: 5406
	private static readonly int ᜅ;
}
