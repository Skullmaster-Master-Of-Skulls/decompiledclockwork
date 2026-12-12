using System;
using System.IO;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000394 RID: 916
[spr\u2593(TBIFFRecord.RuleFilter)]
[CLSCompliant(false)]
internal class spr\u2056 : BiffRecordRaw
{
	// Token: 0x060037C2 RID: 14274 RVA: 0x001F4854 File Offset: 0x001F3854
	public spr\u2056()
	{
	}

	// Token: 0x060037C3 RID: 14275 RVA: 0x001F4868 File Offset: 0x001F3868
	public spr\u2056(Stream A_0, out int A_1)
		: base(A_0, out A_1)
	{
	}

	// Token: 0x060037C4 RID: 14276 RVA: 0x001F4880 File Offset: 0x001F3880
	public spr\u2056(int A_0)
		: base(A_0)
	{
	}

	// Token: 0x060037C5 RID: 14277 RVA: 0x001F4894 File Offset: 0x001F3894
	public ushort ᜀ()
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

	// Token: 0x060037C6 RID: 14278 RVA: 0x001F48D8 File Offset: 0x001F38D8
	public new bool ᜃ()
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
		return this.ᜅ;
	}

	// Token: 0x060037C7 RID: 14279 RVA: 0x001F491C File Offset: 0x001F391C
	public new void ᜃ(bool A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x060037C8 RID: 14280 RVA: 0x001F4960 File Offset: 0x001F3960
	public bool ᜁ()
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
		return this.ᜆ;
	}

	// Token: 0x060037C9 RID: 14281 RVA: 0x001F49A4 File Offset: 0x001F39A4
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
		this.ᜆ = A_0;
	}

	// Token: 0x060037CA RID: 14282 RVA: 0x001F49E8 File Offset: 0x001F39E8
	public bool ᜉ()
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
		return this.ᜇ;
	}

	// Token: 0x060037CB RID: 14283 RVA: 0x001F4A2C File Offset: 0x001F3A2C
	public void ᜂ(bool A_0)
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
		this.ᜇ = A_0;
	}

	// Token: 0x060037CC RID: 14284 RVA: 0x001F4A70 File Offset: 0x001F3A70
	public bool ᜂ()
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
		return this.ᜈ;
	}

	// Token: 0x060037CD RID: 14285 RVA: 0x001F4AB4 File Offset: 0x001F3AB4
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
		this.ᜈ = A_0;
	}

	// Token: 0x060037CE RID: 14286 RVA: 0x001F4AF8 File Offset: 0x001F3AF8
	public ushort ᜄ()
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
		return (ushort)(BiffRecordRaw.ᜀ(this.ᜄ, 65472) >> 6);
	}

	// Token: 0x060037CF RID: 14287 RVA: 0x001F4B48 File Offset: 0x001F3B48
	public void ᜂ(ushort A_0)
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
		ushort num = (ushort)(A_0 << 6);
		BiffRecordRaw.ᜀ(ref this.ᜄ, 65472, num);
	}

	// Token: 0x060037D0 RID: 14288 RVA: 0x001F4B9C File Offset: 0x001F3B9C
	public ushort ᜆ()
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
		return this.ᜉ;
	}

	// Token: 0x060037D1 RID: 14289 RVA: 0x001F4BE0 File Offset: 0x001F3BE0
	public ushort ᜈ()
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
		return BiffRecordRaw.ᜀ(this.ᜉ, 1023);
	}

	// Token: 0x060037D2 RID: 14290 RVA: 0x001F4C2C File Offset: 0x001F3C2C
	public void ᜀ(ushort A_0)
	{
		int num = 7;
		if (A_0 <= 1023)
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
				BiffRecordRaw.ᜀ(ref this.ᜉ, 1023, A_0);
				return;
			}
		}
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䬼帾ⵀ㙂⁄", num), RecordTableEnumerator.b("欼帾ⵀ㙂⁄杆⩈⩊⍌ⅎ㹐❒畔㕖㱘筚㩜ⵞѠɢᅤɦ᭨䭪ᥬݮၰᵲ啴", num) + 1023.ToString());
	}

	// Token: 0x060037D3 RID: 14291 RVA: 0x001F4CC0 File Offset: 0x001F3CC0
	public spr\u2056.FunctionType ᜇ()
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
		return (spr\u2056.FunctionType)this.ᜊ;
	}

	// Token: 0x060037D4 RID: 14292 RVA: 0x001F4D04 File Offset: 0x001F3D04
	public void ᜀ(spr\u2056.FunctionType A_0)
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
		this.ᜊ = (ushort)A_0;
	}

	// Token: 0x060037D5 RID: 14293 RVA: 0x001F4D48 File Offset: 0x001F3D48
	public ushort ᜅ()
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
		return this.ᜋ;
	}

	// Token: 0x060037D6 RID: 14294 RVA: 0x001F4D8C File Offset: 0x001F3D8C
	public void ᜁ(ushort A_0)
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
		this.ᜋ = A_0;
	}

	// Token: 0x060037D7 RID: 14295 RVA: 0x001F4DD0 File Offset: 0x001F3DD0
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
		this.ᜄ = A_0.ReadUInt16(A_1);
		this.ᜅ = A_0.ReadBit(A_1, 0);
		this.ᜆ = A_0.ReadBit(A_1, 1);
		this.ᜇ = A_0.ReadBit(A_1, 2);
		this.ᜈ = A_0.ReadBit(A_1, 3);
		this.ᜉ = A_0.ReadUInt16(A_1 + 2);
		this.ᜊ = A_0.ReadUInt16(A_1 + 4);
		this.ᜋ = A_0.ReadUInt16(A_1 + 6);
	}

	// Token: 0x060037D8 RID: 14296 RVA: 0x001F4E80 File Offset: 0x001F3E80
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
		A_0.WriteUInt16(A_1, this.ᜄ);
		A_0.WriteBit(A_1, this.ᜅ, 0);
		A_0.WriteBit(A_1, this.ᜆ, 1);
		A_0.WriteBit(A_1, this.ᜇ, 2);
		A_0.WriteBit(A_1, this.ᜈ, 3);
		A_0.WriteUInt16(A_1 + 2, this.ᜉ);
		A_0.WriteUInt16(A_1 + 4, this.ᜊ);
		A_0.WriteUInt16(A_1 + 6, this.ᜋ);
		this.m_iLength = 8;
	}

	// Token: 0x060037D9 RID: 14297 RVA: 0x001F4F34 File Offset: 0x001F3F34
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
		return 8;
	}

	// Token: 0x0400188C RID: 6284
	private new const int ᜀ = 8;

	// Token: 0x0400188D RID: 6285
	private const ushort ᜁ = 65472;

	// Token: 0x0400188E RID: 6286
	private const ushort ᜂ = 6;

	// Token: 0x0400188F RID: 6287
	private new const ushort ᜃ = 1023;

	// Token: 0x04001890 RID: 6288
	[spr\u2429(0, 2)]
	private ushort ᜄ;

	// Token: 0x04001891 RID: 6289
	[spr\u2429(0, 0, TFieldType.Bit)]
	private bool ᜅ;

	// Token: 0x04001892 RID: 6290
	[spr\u2429(0, 1, TFieldType.Bit)]
	private bool ᜆ;

	// Token: 0x04001893 RID: 6291
	[spr\u2429(0, 2, TFieldType.Bit)]
	private bool ᜇ;

	// Token: 0x04001894 RID: 6292
	[spr\u2429(0, 3, TFieldType.Bit)]
	private bool ᜈ;

	// Token: 0x04001895 RID: 6293
	[spr\u2429(2, 2)]
	private ushort ᜉ;

	// Token: 0x04001896 RID: 6294
	[spr\u2429(4, 2)]
	private ushort ᜊ;

	// Token: 0x04001897 RID: 6295
	[spr\u2429(6, 2)]
	private ushort ᜋ;

	// Token: 0x02000395 RID: 917
	public enum FunctionType
	{
		// Token: 0x04001899 RID: 6297
		Data = 1,
		// Token: 0x0400189A RID: 6298
		Default,
		// Token: 0x0400189B RID: 6299
		Sum = 4,
		// Token: 0x0400189C RID: 6300
		CountA = 8,
		// Token: 0x0400189D RID: 6301
		Count = 16,
		// Token: 0x0400189E RID: 6302
		Average = 32,
		// Token: 0x0400189F RID: 6303
		Max = 64,
		// Token: 0x040018A0 RID: 6304
		Min = 128,
		// Token: 0x040018A1 RID: 6305
		Product = 256,
		// Token: 0x040018A2 RID: 6306
		Stdev = 512,
		// Token: 0x040018A3 RID: 6307
		Stdevp = 1024,
		// Token: 0x040018A4 RID: 6308
		Var = 2048,
		// Token: 0x040018A5 RID: 6309
		Varp = 4096
	}
}
