using System;
using System.Globalization;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000346 RID: 838
internal class spr\u1BA6 : sprἏ
{
	// Token: 0x06003319 RID: 13081 RVA: 0x001D4578 File Offset: 0x001D3578
	public override int ᜀ(string A_0, int A_1)
	{
		int num = 4;
		int num2 = 0;
		for (;;)
		{
			int length;
			switch (num2)
			{
			case 1:
				num2 = 7;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0043;
				default:
				{
					if (false)
					{
					}
					if (length == 0)
					{
						num2 = 5;
						continue;
					}
					bool flag = A_1 + 1 >= length;
					num2 = 8;
					continue;
				}
				}
				break;
			case 3:
				this.ᜁ = A_0[A_1 + 1].ToString();
				A_1 += 2;
				num2 = 6;
				continue;
			case 4:
				goto IL_004B;
			case 5:
				goto IL_0112;
			case 6:
				goto IL_00CA;
			case 7:
			{
				if (true)
				{
				}
				bool flag;
				if (!flag)
				{
					num2 = 3;
					continue;
				}
				return A_1;
			}
			case 8:
				if (A_0[A_1] == '_')
				{
					num2 = 1;
					continue;
				}
				return A_1;
			}
			goto IL_003D;
			IL_0043:
			num2 = 4;
			continue;
			IL_003D:
			if (A_0 == null)
			{
				goto IL_0043;
			}
			length = A_0.Length;
			num2 = 2;
		}
		IL_004B:
		throw new ArgumentNullException(RecordTableEnumerator.b("尹医䰽ⴿ⍁ぃ", num));
		IL_00CA:
		return A_1;
		IL_0112:
		throw new ArgumentException(RecordTableEnumerator.b("椹䠻䰽⤿ⱁ⍃晅⭇⭉≋⁍㽏♑瑓㑕㵗穙㥛㍝\u105fᙡᵣ䡥", num), RecordTableEnumerator.b("尹医䰽ⴿ⍁ぃ", num));
	}

	// Token: 0x0600331A RID: 13082 RVA: 0x001D46D0 File Offset: 0x001D36D0
	public override string ᜀ(ref double A_0, bool A_1, CultureInfo A_2, sprᨠ A_3)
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
		return this.ᜀ(string.Empty, A_1);
	}

	// Token: 0x0600331B RID: 13083 RVA: 0x001D4718 File Offset: 0x001D3718
	public override string ᜀ(string A_0, bool A_1)
	{
		int num = 11;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (!A_1)
			{
				return RecordTableEnumerator.b("慀", num);
			}
			break;
		}
		if (true)
		{
		}
		return this.ᜁ;
	}

	// Token: 0x0600331C RID: 13084 RVA: 0x001D4778 File Offset: 0x001D3778
	internal override TokenType ᜀ()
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
		return TokenType.ReservedPlace;
	}

	// Token: 0x0400164B RID: 5707
	private new const char ᜀ = '_';

	// Token: 0x0400164C RID: 5708
	private new const string ᜁ = " ";
}
