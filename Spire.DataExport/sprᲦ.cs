using System;
using Spire.DataExport.XLS.Formula;

// Token: 0x0200012E RID: 302
internal class sprᲦ : sprạ
{
	// Token: 0x0600075C RID: 1884 RVA: 0x0004AD00 File Offset: 0x00049D00
	public byte ᜃ()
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
		return this.ᜀ;
	}

	// Token: 0x0600075D RID: 1885 RVA: 0x0004AD44 File Offset: 0x00049D44
	public ushort ᜂ()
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
		return this.ᜁ;
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x0004AD88 File Offset: 0x00049D88
	public sprᲦ(FormulaTokenCode A_0)
		: base(A_0, 8, FormulaTokenType.Operand)
	{
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x0004ADA0 File Offset: 0x00049DA0
	public override void ᜀ(byte[] A_0, int A_1)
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
		this.ᜀ = A_0[A_1];
		this.ᜁ = BitConverter.ToUInt16(A_0, A_1 + 1);
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x0004ADF4 File Offset: 0x00049DF4
	public override byte[] ᜁ()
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
		byte[] array = base.ᜁ();
		array[1] = 0;
		return array;
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x0004AE3C File Offset: 0x00049E3C
	public override string ᜀ()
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

	// Token: 0x040005E9 RID: 1513
	private new byte ᜀ;

	// Token: 0x040005EA RID: 1514
	private new ushort ᜁ;
}
