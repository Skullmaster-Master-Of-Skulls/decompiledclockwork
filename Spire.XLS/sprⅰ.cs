using System;
using System.Text;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;

// Token: 0x020003CE RID: 974
[spr\u2593(TBIFFRecord.Label)]
[CLSCompliant(false)]
internal class spr\u2170 : spr\u22C6, spr\u22BB, spr\u1929
{
	// Token: 0x06003B16 RID: 15126 RVA: 0x00212124 File Offset: 0x00211124
	public new string ᜁ()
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

	// Token: 0x06003B17 RID: 15127 RVA: 0x00212168 File Offset: 0x00211168
	public new void ᜀ(string A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06003B18 RID: 15128 RVA: 0x002121AC File Offset: 0x002111AC
	public virtual int ᜀ()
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
		return 8;
	}

	// Token: 0x06003B1A RID: 15130 RVA: 0x00212208 File Offset: 0x00211208
	protected override void ᜀ(DataProvider A_0, int A_1, ExcelVersion A_2)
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
		int num;
		this.ᜁ = A_0.ReadString16Bit(A_1, out num);
	}

	// Token: 0x06003B1B RID: 15131 RVA: 0x00212254 File Offset: 0x00211254
	protected override void ᜁ(DataProvider A_0, int A_1, ExcelVersion A_2)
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
		this.m_iLength = A_1;
		A_0.WriteString16BitUpdateOffset(ref this.m_iLength, this.ᜁ);
		this.m_iLength -= A_1;
	}

	// Token: 0x06003B1C RID: 15132 RVA: 0x002122B8 File Offset: 0x002112B8
	public override int ᜀ(ExcelVersion A_0)
	{
		int num = 1;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 != ExcelVersion.Version97to2003)
				{
					num = 4;
					continue;
				}
				return num2;
			case 2:
				goto IL_005A;
			case 3:
				this.ᜁ = string.Empty;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005A;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 4:
				if (true)
				{
				}
				num2 += 4;
				num = 5;
				continue;
			case 5:
				return num2;
			}
			if (this.ᜁ == null)
			{
				num = 3;
				continue;
			}
			IL_005A:
			num2 = 9 + Encoding.Unicode.GetByteCount(this.ᜁ);
			num = 0;
		}
		return num2;
	}

	// Token: 0x06003B1D RID: 15133 RVA: 0x00212380 File Offset: 0x00211380
	string spr\u22BB.ᜂ()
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
		return this.ᜁ();
	}

	// Token: 0x06003B1E RID: 15134 RVA: 0x002123C4 File Offset: 0x002113C4
	public new object ᜃ()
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
		return this.ᜁ();
	}

	// Token: 0x06003B1F RID: 15135 RVA: 0x00212408 File Offset: 0x00211408
	public new void ᜀ(object A_0)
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
		this.ᜀ((string)A_0);
	}

	// Token: 0x040019B3 RID: 6579
	private new const int ᜀ = 9;

	// Token: 0x040019B4 RID: 6580
	private new string ᜁ = string.Empty;
}
