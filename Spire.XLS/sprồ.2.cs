using System;
using System.IO;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;

// Token: 0x020003C1 RID: 961
[CLSCompliant(false)]
[spr\u2593(TBIFFRecord.UseSelFS)]
internal class sprồ : BiffRecordRaw
{
	// Token: 0x06003A80 RID: 14976 RVA: 0x0020E8C8 File Offset: 0x0020D8C8
	public bool ᜁ()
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
		return (this.ᜁ & 1) == 1;
	}

	// Token: 0x06003A81 RID: 14977 RVA: 0x0020E910 File Offset: 0x0020D910
	public void ᜀ(bool A_0)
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
		this.ᜁ = (A_0 ? 1 : 0);
	}

	// Token: 0x06003A82 RID: 14978 RVA: 0x0020E95C File Offset: 0x0020D95C
	public virtual int ᜂ()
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

	// Token: 0x06003A83 RID: 14979 RVA: 0x0020E998 File Offset: 0x0020D998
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
		return 2;
	}

	// Token: 0x06003A84 RID: 14980 RVA: 0x0020E9D4 File Offset: 0x0020D9D4
	public sprồ()
	{
	}

	// Token: 0x06003A85 RID: 14981 RVA: 0x0020E9E8 File Offset: 0x0020D9E8
	public sprồ(Stream A_0, out int A_1)
		: base(A_0, out A_1)
	{
	}

	// Token: 0x06003A86 RID: 14982 RVA: 0x0020EA00 File Offset: 0x0020DA00
	public sprồ(int A_0)
		: base(A_0)
	{
	}

	// Token: 0x06003A87 RID: 14983 RVA: 0x0020EA14 File Offset: 0x0020DA14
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
	}

	// Token: 0x06003A88 RID: 14984 RVA: 0x0020EA5C File Offset: 0x0020DA5C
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
		this.m_iLength = 2;
		A_0.WriteUInt16(A_1, this.ᜁ);
	}

	// Token: 0x04001987 RID: 6535
	private new const int ᜀ = 2;

	// Token: 0x04001988 RID: 6536
	[spr\u2429(0, 2)]
	private ushort ᜁ;
}
