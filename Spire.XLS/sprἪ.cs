using System;
using System.Collections.Generic;
using System.Globalization;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004E4 RID: 1252
[spr\u1CD7("#NAME?", 29)]
[spr\u2400(FormulaToken.tError)]
[spr\u1CD7("#NULL!", 0)]
[spr\u1CD7("#NUM!", 36)]
[spr\u1CD7("#N/A", 42)]
[spr\u1CD7("#DIV/0!", 7)]
[spr\u1CD7("#VALUE!", 15)]
internal class sprἪ : Ptg
{
	// Token: 0x06004CC9 RID: 19657 RVA: 0x002EE5CC File Offset: 0x002ED5CC
	static sprἪ()
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				sprἪ.ᜁ = new Dictionary<string, int>(6);
				sprἪ.ᜂ = new Dictionary<int, string>(6);
				spr\u1CD7[] array = new spr\u1CD7[]
				{
					new spr\u1CD7(RecordTableEnumerator.b("ᠺ猼樾\u0d40ག摄", num), 0),
					new spr\u1CD7(RecordTableEnumerator.b("ᠺ礼瘾ᝀ求畄晆", num), 7),
					new spr\u1CD7(RecordTableEnumerator.b("ᠺ欼績\u0d40ᙂD晆", num), 15),
					new spr\u1CD7(RecordTableEnumerator.b("ᠺ猼績\u0c40ق穄", num), 29),
					new spr\u1CD7(RecordTableEnumerator.b("ᠺ猼樾\u0c40扂", num), 36),
					new spr\u1CD7(RecordTableEnumerator.b("ᠺ猼\u103e@", num), 42)
				};
				int num2 = 0;
				int num3 = array.Length;
				if (true)
				{
				}
				int num4 = 3;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						if (num2 >= num3)
						{
							num4 = 1;
							continue;
						}
						spr\u1CD7 spr_u1CD = array[num2];
						sprἪ.ᜁ.Add(spr_u1CD.ᜁ(), spr_u1CD.ᜀ());
						sprἪ.ᜂ.Add(spr_u1CD.ᜀ(), spr_u1CD.ᜁ());
						num2++;
						num4 = 2;
						continue;
					}
					case 1:
						return;
					case 2:
						goto IL_011D;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							goto IL_011D;
						}
						break;
					}
					break;
					IL_011D:
					num4 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06004CCA RID: 19658 RVA: 0x002EE760 File Offset: 0x002ED760
	public sprἪ()
	{
	}

	// Token: 0x06004CCB RID: 19659 RVA: 0x002EE774 File Offset: 0x002ED774
	public sprἪ(DataProvider A_0, int A_1, ExcelVersion A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x06004CCC RID: 19660 RVA: 0x002EE78C File Offset: 0x002ED78C
	public sprἪ(int A_0)
	{
		this.TokenCode = FormulaToken.tError;
		this.ᜃ = (byte)A_0;
	}

	// Token: 0x06004CCD RID: 19661 RVA: 0x002EE7B0 File Offset: 0x002ED7B0
	public sprἪ(string A_0)
		: this(sprἪ.ᜁ[A_0])
	{
	}

	// Token: 0x06004CCE RID: 19662 RVA: 0x002EE7D0 File Offset: 0x002ED7D0
	public byte ᜀ()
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
		return this.ᜃ;
	}

	// Token: 0x06004CCF RID: 19663 RVA: 0x002EE814 File Offset: 0x002ED814
	public void ᜀ(byte A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06004CD0 RID: 19664 RVA: 0x002EE858 File Offset: 0x002ED858
	public virtual int ᜁ(ExcelVersion A_0)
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
		return 2;
	}

	// Token: 0x06004CD1 RID: 19665 RVA: 0x002EE894 File Offset: 0x002ED894
	public virtual string ᜀ(FormulaUtil A_0, int A_1, int A_2, bool A_3, NumberFormatInfo A_4, bool A_5)
	{
		int num = 8;
		string text;
		if (!sprἪ.ᜂ.TryGetValue((int)this.ᜃ, out text))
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
				break;
			}
			return RecordTableEnumerator.b("ᴽ฿流Ճ", num);
		}
		return text;
	}

	// Token: 0x06004CD2 RID: 19666 RVA: 0x002EE900 File Offset: 0x002ED900
	public virtual byte[] ᜀ(ExcelVersion A_0)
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
		byte[] array = base.ToByteArray(A_0);
		array[1] = this.ᜃ;
		return array;
	}

	// Token: 0x06004CD3 RID: 19667 RVA: 0x002EE950 File Offset: 0x002ED950
	public virtual void ᜀ(DataProvider A_0, ref int A_1, ExcelVersion A_2)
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
		this.ᜃ = A_0.ReadByte(A_1++);
	}

	// Token: 0x040022F8 RID: 8952
	public const string ᜀ = "#N/A";

	// Token: 0x040022F9 RID: 8953
	public static readonly Dictionary<string, int> ᜁ;

	// Token: 0x040022FA RID: 8954
	public static readonly Dictionary<int, string> ᜂ;

	// Token: 0x040022FB RID: 8955
	private byte ᜃ;
}
