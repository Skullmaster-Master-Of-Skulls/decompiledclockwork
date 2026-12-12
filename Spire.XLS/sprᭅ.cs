using System;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003A9 RID: 937
internal abstract class sprᭅ : sprἏ
{
	// Token: 0x060038DD RID: 14557 RVA: 0x001FB1CC File Offset: 0x001FA1CC
	public sprᭅ()
	{
	}

	// Token: 0x060038DE RID: 14558 RVA: 0x001FB1E0 File Offset: 0x001FA1E0
	public override int ᜀ(string A_0, int A_1)
	{
		int num = 3;
		int num2 = 1;
		int num3;
		int num4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0[A_1] != '[')
				{
					num2 = 11;
					continue;
				}
				A_1++;
				num3 = A_0.IndexOf(']', A_1);
				num2 = 5;
				continue;
			case 2:
				if (A_1 >= 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_005B;
			case 3:
				goto IL_0054;
			case 4:
				goto IL_00B2;
			case 5:
				if (num3 < A_1)
				{
					num2 = 10;
					continue;
				}
				goto IL_01A1;
			case 6:
				num2 = 8;
				continue;
			case 7:
			{
				if (true)
				{
				}
				int length;
				if (length == 0)
				{
					num2 = 4;
					continue;
				}
				num2 = 2;
				continue;
			}
			case 8:
			{
				int length;
				if (A_1 > length - 1)
				{
					num2 = 9;
					continue;
				}
				num4 = A_1;
				num2 = 0;
				continue;
			}
			case 9:
				goto IL_019C;
			case 10:
				return num4;
			case 11:
				return A_1;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				int length = A_0.Length;
				num2 = 7;
			}
		}
		for (;;)
		{
			IL_0054:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00FB;
			}
		}
		IL_00FB:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("弸吺似刾\u2040㝂", num));
		IL_005B:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("倸唺夼娾㥀", num), RecordTableEnumerator.b("瀸唺夼娾㥀捂⥄≆㩈㡊浌㭎㥐㉒㭔睖楘筚㉜ⵞ䅠ѢᝤɦࡨὪ\u086cᵮ兰ݲᵴᙶ\u1778孺ᅼ\u1a7e\uef80\ue482\uf184\uef86ꞈ", num));
		IL_00B2:
		throw new ArgumentException(RecordTableEnumerator.b("樸伺似嘾⽀⑂敄⑆⡈╊⍌⁎═獒㝔㉖祘㹚ぜ⽞ᕠ\u1a62䭤", num), RecordTableEnumerator.b("弸吺似刾\u2040㝂", num));
		IL_019C:
		goto IL_005B;
		IL_01A1:
		return this.ᜀ(A_0, num4, A_1, num3);
	}

	// Token: 0x060038DF RID: 14559
	public new abstract int ᜀ(string A_0, int A_1, int A_2, int A_3);

	// Token: 0x04001901 RID: 6401
	private new const char ᜀ = '[';

	// Token: 0x04001902 RID: 6402
	private new const char ᜁ = ']';
}
