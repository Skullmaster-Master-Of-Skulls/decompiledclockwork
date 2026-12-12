using System;
using System.IO;

// Token: 0x020008C7 RID: 2247
internal class sprᡝ : sprᲾ
{
	// Token: 0x06004584 RID: 17796 RVA: 0x0037B3BC File Offset: 0x0037A3BC
	protected override void ᜀ(BinaryReader A_0)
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
		ushort num = A_0.ReadUInt16();
		this.ᜀ = (sprᡝ.Sgf)(num & 8191);
		this.ᜄ = ((num >> 13) & 1) == 1;
		this.ᜅ = ((num >> 14) & 1) == 1;
		this.ᜆ = ((num >> 15) & 1) == 1;
		this.ᜁ = A_0.ReadUInt16();
		this.ᜂ = A_0.ReadUInt16();
		this.ᜃ = A_0.ReadUInt16();
	}

	// Token: 0x06004585 RID: 17797 RVA: 0x0037B45C File Offset: 0x0037A45C
	protected override void ᜀ(BinaryWriter A_0)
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
		ushort num = (ushort)(((int)this.ᜀ << 3) | (this.ᜄ ? sprᡝ.Sgf.sgfProduct : sprᡝ.Sgf.sgfSum) | (this.ᜅ ? sprᡝ.Sgf.sgfMid : sprᡝ.Sgf.sgfSum) | (this.ᜆ ? sprᡝ.Sgf.sgfMin : sprᡝ.Sgf.sgfSum));
		A_0.Write(num);
		A_0.Write(this.ᜁ);
		A_0.Write(this.ᜂ);
		A_0.Write(this.ᜃ);
	}

	// Token: 0x04003243 RID: 12867
	private new sprᡝ.Sgf ᜀ;

	// Token: 0x04003244 RID: 12868
	private ushort ᜁ;

	// Token: 0x04003245 RID: 12869
	private ushort ᜂ;

	// Token: 0x04003246 RID: 12870
	private ushort ᜃ;

	// Token: 0x04003247 RID: 12871
	private bool ᜄ;

	// Token: 0x04003248 RID: 12872
	private bool ᜅ;

	// Token: 0x04003249 RID: 12873
	private bool ᜆ;

	// Token: 0x020008C8 RID: 2248
	internal enum Sgf
	{
		// Token: 0x0400324B RID: 12875
		sgfSum,
		// Token: 0x0400324C RID: 12876
		sgfProduct,
		// Token: 0x0400324D RID: 12877
		sgfMid,
		// Token: 0x0400324E RID: 12878
		sgfAbsolute,
		// Token: 0x0400324F RID: 12879
		sgfMin,
		// Token: 0x04003250 RID: 12880
		sgfMax,
		// Token: 0x04003251 RID: 12881
		sgfIf,
		// Token: 0x04003252 RID: 12882
		sgfMod,
		// Token: 0x04003253 RID: 12883
		sgfATan2,
		// Token: 0x04003254 RID: 12884
		sgfSin,
		// Token: 0x04003255 RID: 12885
		sgfCos,
		// Token: 0x04003256 RID: 12886
		sgfCosATan2,
		// Token: 0x04003257 RID: 12887
		sgfSinATan2,
		// Token: 0x04003258 RID: 12888
		sgfSqrt,
		// Token: 0x04003259 RID: 12889
		sgfSumAngle,
		// Token: 0x0400325A RID: 12890
		sgfEllipse,
		// Token: 0x0400325B RID: 12891
		sgfTan
	}
}
