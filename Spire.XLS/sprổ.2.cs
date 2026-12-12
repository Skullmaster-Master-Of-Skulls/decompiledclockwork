using System;
using System.IO;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;

// Token: 0x02000446 RID: 1094
[spr\u2593(TBIFFRecord.PivotFormat)]
[CLSCompliant(false)]
internal class sprổ : BiffRecordRaw
{
	// Token: 0x060041E8 RID: 16872 RVA: 0x0025009C File Offset: 0x0024F09C
	public sprổ()
	{
	}

	// Token: 0x060041E9 RID: 16873 RVA: 0x002500B0 File Offset: 0x0024F0B0
	public sprổ(Stream A_0, out int A_1)
		: base(A_0, out A_1)
	{
	}

	// Token: 0x060041EA RID: 16874 RVA: 0x002500C8 File Offset: 0x0024F0C8
	public sprổ(int A_0)
		: base(A_0)
	{
	}

	// Token: 0x060041EB RID: 16875 RVA: 0x002500DC File Offset: 0x0024F0DC
	public ushort ᜁ()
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

	// Token: 0x060041EC RID: 16876 RVA: 0x00250120 File Offset: 0x0024F120
	public void ᜀ(ushort A_0)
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

	// Token: 0x060041ED RID: 16877 RVA: 0x00250164 File Offset: 0x0024F164
	public ushort ᜀ()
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
		return this.ᜂ;
	}

	// Token: 0x060041EE RID: 16878 RVA: 0x002501A8 File Offset: 0x0024F1A8
	public void ᜁ(ushort A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060041EF RID: 16879 RVA: 0x002501EC File Offset: 0x0024F1EC
	public virtual void ᜀ(DataProvider A_0, int A_1, int A_2, ExcelVersion A_3)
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
		this.ᜁ = A_0.ReadUInt16(A_1);
		this.ᜂ = A_0.ReadUInt16(A_1 + 2);
	}

	// Token: 0x060041F0 RID: 16880 RVA: 0x00250244 File Offset: 0x0024F244
	public virtual void ᜀ(DataProvider A_0, int A_1, ExcelVersion A_2)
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
		A_0.WriteUInt16(A_1, this.ᜁ);
		A_0.WriteUInt16(A_1 + 2, this.ᜂ);
		this.m_iLength = 4;
	}

	// Token: 0x060041F1 RID: 16881 RVA: 0x002502A4 File Offset: 0x0024F2A4
	public virtual int ᜀ(ExcelVersion A_0)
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
		return 4;
	}

	// Token: 0x04001D2E RID: 7470
	private new const int ᜀ = 4;

	// Token: 0x04001D2F RID: 7471
	[spr\u2429(0, 2)]
	private ushort ᜁ;

	// Token: 0x04001D30 RID: 7472
	[spr\u2429(2, 2)]
	private ushort ᜂ;
}
