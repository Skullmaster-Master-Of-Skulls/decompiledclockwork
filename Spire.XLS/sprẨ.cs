using System;
using System.IO;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;

// Token: 0x020002EF RID: 751
[CLSCompliant(false)]
[spr\u2593(TBIFFRecord.ChartRadar)]
internal class sprẨ : BiffRecordRaw
{
	// Token: 0x06002E8B RID: 11915 RVA: 0x001A14B4 File Offset: 0x001A04B4
	public new ushort ᜃ()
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

	// Token: 0x06002E8C RID: 11916 RVA: 0x001A14F8 File Offset: 0x001A04F8
	public bool ᜅ()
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
		return this.ᜂ;
	}

	// Token: 0x06002E8D RID: 11917 RVA: 0x001A153C File Offset: 0x001A053C
	public void ᜀ(bool A_0)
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

	// Token: 0x06002E8E RID: 11918 RVA: 0x001A1580 File Offset: 0x001A0580
	public bool ᜀ()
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
		return this.ᜃ;
	}

	// Token: 0x06002E8F RID: 11919 RVA: 0x001A15C4 File Offset: 0x001A05C4
	public void ᜁ(bool A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06002E90 RID: 11920 RVA: 0x001A1608 File Offset: 0x001A0608
	public ushort ᜄ()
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
		return this.ᜄ;
	}

	// Token: 0x06002E91 RID: 11921 RVA: 0x001A164C File Offset: 0x001A064C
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
		this.ᜄ = A_0;
	}

	// Token: 0x06002E92 RID: 11922 RVA: 0x001A1690 File Offset: 0x001A0690
	public virtual int ᜁ()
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

	// Token: 0x06002E93 RID: 11923 RVA: 0x001A16CC File Offset: 0x001A06CC
	public virtual int ᜂ()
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

	// Token: 0x06002E94 RID: 11924 RVA: 0x001A1708 File Offset: 0x001A0708
	public sprẨ()
	{
	}

	// Token: 0x06002E95 RID: 11925 RVA: 0x001A171C File Offset: 0x001A071C
	public sprẨ(Stream A_0, out int A_1)
		: base(A_0, out A_1)
	{
	}

	// Token: 0x06002E96 RID: 11926 RVA: 0x001A1734 File Offset: 0x001A0734
	public sprẨ(int A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002E97 RID: 11927 RVA: 0x001A1748 File Offset: 0x001A0748
	public virtual void ᜀ(DataProvider A_0, int A_1, int A_2, ExcelVersion A_3)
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
		this.ᜁ = A_0.ReadUInt16(A_1);
		this.ᜂ = A_0.ReadBit(A_1, 0);
		this.ᜃ = A_0.ReadBit(A_1, 1);
		this.ᜄ = A_0.ReadUInt16(A_1 + 2);
	}

	// Token: 0x06002E98 RID: 11928 RVA: 0x001A17BC File Offset: 0x001A07BC
	public virtual void ᜀ(DataProvider A_0, int A_1, ExcelVersion A_2)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0.WriteUInt16(A_1, this.ᜁ);
		A_0.WriteBit(A_1, this.ᜂ, 0);
		A_0.WriteBit(A_1, this.ᜃ, 1);
		A_0.WriteUInt16(A_1 + 2, this.ᜄ);
		this.m_iLength = 4;
	}

	// Token: 0x040014F4 RID: 5364
	public new const int ᜀ = 4;

	// Token: 0x040014F5 RID: 5365
	[spr\u2429(0, 2)]
	private ushort ᜁ;

	// Token: 0x040014F6 RID: 5366
	[spr\u2429(0, 0, TFieldType.Bit)]
	private bool ᜂ;

	// Token: 0x040014F7 RID: 5367
	[spr\u2429(0, 1, TFieldType.Bit)]
	private new bool ᜃ;

	// Token: 0x040014F8 RID: 5368
	[spr\u2429(2, 2)]
	private ushort ᜄ;
}
