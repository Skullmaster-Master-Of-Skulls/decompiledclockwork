using System;
using System.Drawing;
using System.Globalization;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000336 RID: 822
[spr\u2400(FormulaToken.tRefErr3d3)]
[spr\u2400(FormulaToken.tRefErr3d2)]
[CLSCompliant(false)]
[spr\u2400(FormulaToken.tRefErr3d1)]
internal class spr\u1B37 : sprᣋ, spr\u2086, sprỜ
{
	// Token: 0x06003265 RID: 12901 RVA: 0x001D0E84 File Offset: 0x001CFE84
	public spr\u1B37()
	{
	}

	// Token: 0x06003266 RID: 12902 RVA: 0x001D0E98 File Offset: 0x001CFE98
	public spr\u1B37(DataProvider A_0, int A_1, ExcelVersion A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x06003267 RID: 12903 RVA: 0x001D0EB0 File Offset: 0x001CFEB0
	public spr\u1B37(string A_0, IWorkbook A_1)
		: base(A_0, A_1)
	{
		this.TokenCode = FormulaToken.tRefErr3d1;
	}

	// Token: 0x06003268 RID: 12904 RVA: 0x001D0ED0 File Offset: 0x001CFED0
	public spr\u1B37(sprᣋ A_0)
		: base(A_0)
	{
	}

	// Token: 0x06003269 RID: 12905 RVA: 0x001D0EE4 File Offset: 0x001CFEE4
	public override string ᜀ()
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return RecordTableEnumerator.b("ᩇ⽉⩋\u0b4d≏⁑杓㉕硗牙", num) + base.ᜁ().ToString() + base.ᜀ() + RecordTableEnumerator.b("慇", num);
	}

	// Token: 0x0600326A RID: 12906 RVA: 0x001D0F60 File Offset: 0x001CFF60
	public override string ᜀ(FormulaUtil A_0, int A_1, int A_2, bool A_3, NumberFormatInfo A_4, bool A_5)
	{
		int num = 9;
		string text;
		for (;;)
		{
			IL_0021:
			text = sprᣋ.ᜀ(A_0.ParentWorkbook, (int)base.ᜁ());
			for (;;)
			{
				IL_0033:
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_009B;
					case 1:
						num2 = 2;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0033;
						default:
							if (false)
							{
							}
							if (text == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_009D;
						}
						break;
					case 3:
						if (true)
						{
						}
						if (A_0 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_005A;
					}
					goto IL_0021;
				}
			}
		}
		IL_005A:
		return RecordTableEnumerator.b("᰾ፀق\u0344晆", num);
		IL_009B:
		goto IL_005A;
		IL_009D:
		return string.Format(RecordTableEnumerator.b("ᠾ㩀獂㡄恆案お籌㉎", num), text, RecordTableEnumerator.b("᰾ፀق\u0344晆", num));
	}

	// Token: 0x0600326B RID: 12907 RVA: 0x001D102C File Offset: 0x001D002C
	public override Ptg ᜀ(int A_0, int A_1, int A_2, int A_3, Rectangle A_4, int A_5, Rectangle A_6, out bool A_7, XlsWorkbook A_8)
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
		A_7 = false;
		return this;
	}

	// Token: 0x0600326C RID: 12908 RVA: 0x001D106C File Offset: 0x001D006C
	public new static FormulaToken ᜀ(int A_0)
	{
		int num = 18;
		for (;;)
		{
			for (;;)
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch (A_0)
						{
						case 1:
							return FormulaToken.tRefErr3d1;
						case 2:
							return FormulaToken.tRefErr3d2;
						case 3:
							return FormulaToken.tRefErr3d3;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 1:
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
							continue;
						}
						break;
					case 2:
						goto IL_0079;
					}
					break;
				}
			}
		}
		return FormulaToken.tRefErr3d2;
		IL_0079:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⅇ⑉⡋⭍⡏", num));
	}

	// Token: 0x0600326D RID: 12909 RVA: 0x001D1114 File Offset: 0x001D0114
	public new IXLSRange ᜀ(IWorkbook A_0, IWorksheet A_1)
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
		return null;
	}
}
