using System;
using System.Globalization;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003DC RID: 988
internal class spr\u262F : sprᭅ
{
	// Token: 0x06003BD8 RID: 15320 RVA: 0x00216AB8 File Offset: 0x00215AB8
	public override int ᜀ(string A_0, int A_1, int A_2, int A_3)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			double num4;
			for (;;)
			{
				string text2;
				switch (num2)
				{
				case 0:
				{
					int length;
					if (A_2 > length - 1)
					{
						num2 = 6;
						continue;
					}
					int num3 = base.ᜀ(spr\u262F.ᜀ, A_0, A_2, false);
					num2 = 4;
					continue;
				}
				case 1:
					goto IL_0119;
				case 2:
					goto IL_017C;
				case 3:
					goto IL_0138;
				case 4:
				{
					int num3;
					if (num3 < 0)
					{
						num2 = 2;
						continue;
					}
					string text = spr\u262F.ᜀ[num3];
					A_2 += text.Length;
					this.ᜂ = num3 + spr\u262F.CompareOperation.Equal;
					text2 = A_0.Substring(A_2, A_3 - A_2);
					num2 = 1;
					continue;
				}
				case 5:
					goto IL_00E1;
				case 6:
					goto IL_01F2;
				case 8:
				{
					int length;
					if (length == 0)
					{
						num2 = 5;
						continue;
					}
					num2 = 10;
					continue;
				}
				case 9:
					goto IL_0081;
				case 10:
					if (A_2 >= 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_0090;
				case 11:
					num2 = 0;
					continue;
				}
				if (A_0 != null)
				{
					int length = A_0.Length;
					num2 = 8;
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
					num2 = 9;
					continue;
				}
				IL_0119:
				if (!double.TryParse(text2, NumberStyles.Any, null, out num4))
				{
					return A_1;
				}
				num2 = 3;
			}
			IL_0081:
			throw new ArgumentNullException(RecordTableEnumerator.b("☿ⵁ㙃⭅⥇㹉", num));
			IL_0090:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⤿ⱁ⁃⍅ぇ", num), RecordTableEnumerator.b("\u093fⱁ⁃⍅ぇ橉⁋⭍⍏⅑瑓≕し㭙㉛繝偟䉡\u0b63ᑥ䡧൩ṫ୭ᅯٱᅳѵ塷\u0e79ᑻώ\uee7fꊁ\ue883\ue385\ue687\ued89\uf88b\ue68d뺏", num));
			IL_00E1:
			throw new ArgumentException(RecordTableEnumerator.b("ጿ㙁㙃⽅♇ⵉ汋ⵍㅏ㱑㩓㥕ⱗ穙㹛㭝䁟ݡ\u0963ᙥᱧ፩䉫", num), RecordTableEnumerator.b("☿ⵁ㙃⭅⥇㹉", num));
			IL_0138:
			this.ᜁ = num4;
			return A_3 + 1;
			IL_017C:
			if (true)
			{
			}
			return A_1;
			IL_01F2:
			goto IL_0090;
		}
		}
	}

	// Token: 0x06003BD9 RID: 15321 RVA: 0x00216CC0 File Offset: 0x00215CC0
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
		return string.Empty;
	}

	// Token: 0x06003BDA RID: 15322 RVA: 0x00216D00 File Offset: 0x00215D00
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
		return string.Empty;
	}

	// Token: 0x06003BDB RID: 15323 RVA: 0x00216D40 File Offset: 0x00215D40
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
		return TokenType.Condition;
	}

	// Token: 0x06003BDC RID: 15324 RVA: 0x00216D80 File Offset: 0x00215D80
	public new bool ᜀ(double A_0)
	{
		int num = 6;
		for (;;)
		{
			spr\u262F.CompareOperation compareOperation = this.ᜂ;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					goto IL_00B3;
				case 2:
					switch (compareOperation)
					{
					case spr\u262F.CompareOperation.Equal:
						goto IL_006D;
					case spr\u262F.CompareOperation.NotEqual:
						goto IL_009B;
					case spr\u262F.CompareOperation.GreaterEqual:
						goto IL_0060;
					case spr\u262F.CompareOperation.LessEqual:
						goto IL_00B5;
					case spr\u262F.CompareOperation.Less:
						goto IL_0056;
					case spr\u262F.CompareOperation.Greater:
						goto IL_00C2;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0056:
		return A_0 < this.ᜁ;
		IL_0060:
		return A_0 >= this.ᜁ;
		IL_006D:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_009B:
			return A_0 != this.ᜁ;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			return A_0 == this.ᜁ;
		}
		IL_00B3:
		throw new ArgumentException(RecordTableEnumerator.b("椻倽⬿ⵁ㍃⡅桇⥉⍋⍍⁏㍑♓㍕硗㕙ⱛ㭝\u125f\u0361\u1063ཥݧѩ䉫", num));
		IL_00B5:
		return A_0 <= this.ᜁ;
		IL_00C2:
		return A_0 > this.ᜁ;
	}

	// Token: 0x06003BDD RID: 15325 RVA: 0x00216E78 File Offset: 0x00215E78
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u262F()
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u262F.ᜀ = new string[]
		{
			RecordTableEnumerator.b("筅", num),
			RecordTableEnumerator.b("穅癇", num),
			RecordTableEnumerator.b("硅畇", num),
			RecordTableEnumerator.b("穅畇", num),
			RecordTableEnumerator.b("穅", num),
			RecordTableEnumerator.b("硅", num)
		};
	}

	// Token: 0x040019FC RID: 6652
	private new static readonly string[] ᜀ;

	// Token: 0x040019FD RID: 6653
	private new double ᜁ;

	// Token: 0x040019FE RID: 6654
	private new spr\u262F.CompareOperation ᜂ;

	// Token: 0x020003DD RID: 989
	private enum CompareOperation
	{
		// Token: 0x04001A00 RID: 6656
		None,
		// Token: 0x04001A01 RID: 6657
		Equal,
		// Token: 0x04001A02 RID: 6658
		NotEqual,
		// Token: 0x04001A03 RID: 6659
		GreaterEqual,
		// Token: 0x04001A04 RID: 6660
		LessEqual,
		// Token: 0x04001A05 RID: 6661
		Less,
		// Token: 0x04001A06 RID: 6662
		Greater
	}
}
