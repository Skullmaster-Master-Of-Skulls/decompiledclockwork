using System;
using System.IO;

// Token: 0x02000A32 RID: 2610
internal class spr\u245A : sprᲾ
{
	// Token: 0x060050AC RID: 20652 RVA: 0x0040FEC4 File Offset: 0x0040EEC4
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
		this.ᜀ.ᜉ(A_0);
		this.ᜁ = A_0.ReadUInt16();
		this.ᜂ = A_0.ReadBytes(310);
		this.ᜃ = A_0.ReadBytes(10);
		uint num = (uint)A_0.ReadUInt16();
		this.ᜄ = (short)spr\u20A1.ᜀ(num, 1, 4);
		this.ᜅ = spr\u20A1.ᜀ(num, 5);
		this.ᜆ = spr\u20A1.ᜀ(num, 6);
		this.ᜇ = spr\u20A1.ᜀ(num, 7);
		this.ᜈ = spr\u20A1.ᜀ(num, 8);
		this.ᜉ = spr\u20A1.ᜀ(num, 9);
		this.ᜊ = spr\u20A1.ᜀ(num, 11);
		this.ᜋ = spr\u20A1.ᜀ(num, 12);
		this.ᜌ = spr\u20A1.ᜀ(num, 13);
		this.ᜍ = spr\u20A1.ᜀ(num, 14);
		this.ᜎ = spr\u20A1.ᜀ(num, 15);
		num = (uint)A_0.ReadUInt16();
		this.ᜏ = spr\u20A1.ᜀ(num, 0);
		this.ᜐ = spr\u20A1.ᜀ(num, 1);
		this.ᜑ = A_0.ReadBytes(12);
		this.\u1712 = A_0.ReadInt32();
		this.\u1713 = A_0.ReadInt32();
		this.\u1714 = A_0.ReadInt32();
		num = A_0.ReadUInt32();
		this.\u1715 = spr\u20A1.ᜀ(num, 0);
		this.\u1716 = spr\u20A1.ᜀ(num, 1);
		this.\u1717 = (int)spr\u20A1.ᜀ(num, 2, 30);
		A_0.ReadBytes(38);
		this.\u1718 = A_0.ReadInt32();
		this.\u1719 = A_0.ReadInt32();
		A_0.ReadUInt32();
		this.\u171B = A_0.ReadInt16();
		this.\u171A = A_0.ReadInt16();
		this.\u171C = A_0.ReadInt16();
		this.\u171D = A_0.ReadInt16();
	}

	// Token: 0x060050AD RID: 20653 RVA: 0x004100B0 File Offset: 0x0040F0B0
	protected override void ᜀ(BinaryWriter A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x04003A7A RID: 14970
	private new spr\u2249 ᜀ = new spr\u2249();

	// Token: 0x04003A7B RID: 14971
	private ushort ᜁ;

	// Token: 0x04003A7C RID: 14972
	private byte[] ᜂ;

	// Token: 0x04003A7D RID: 14973
	private byte[] ᜃ;

	// Token: 0x04003A7E RID: 14974
	private short ᜄ;

	// Token: 0x04003A7F RID: 14975
	private bool ᜅ;

	// Token: 0x04003A80 RID: 14976
	private bool ᜆ;

	// Token: 0x04003A81 RID: 14977
	private bool ᜇ;

	// Token: 0x04003A82 RID: 14978
	private bool ᜈ;

	// Token: 0x04003A83 RID: 14979
	private new bool ᜉ;

	// Token: 0x04003A84 RID: 14980
	private bool ᜊ;

	// Token: 0x04003A85 RID: 14981
	private bool ᜋ;

	// Token: 0x04003A86 RID: 14982
	private bool ᜌ;

	// Token: 0x04003A87 RID: 14983
	private bool ᜍ;

	// Token: 0x04003A88 RID: 14984
	private bool ᜎ;

	// Token: 0x04003A89 RID: 14985
	private bool ᜏ;

	// Token: 0x04003A8A RID: 14986
	private bool ᜐ;

	// Token: 0x04003A8B RID: 14987
	private byte[] ᜑ;

	// Token: 0x04003A8C RID: 14988
	private int \u1712;

	// Token: 0x04003A8D RID: 14989
	private int \u1713;

	// Token: 0x04003A8E RID: 14990
	private int \u1714;

	// Token: 0x04003A8F RID: 14991
	private bool \u1715;

	// Token: 0x04003A90 RID: 14992
	private bool \u1716;

	// Token: 0x04003A91 RID: 14993
	private int \u1717;

	// Token: 0x04003A92 RID: 14994
	private int \u1718;

	// Token: 0x04003A93 RID: 14995
	private int \u1719;

	// Token: 0x04003A94 RID: 14996
	private short \u171A;

	// Token: 0x04003A95 RID: 14997
	private short \u171B;

	// Token: 0x04003A96 RID: 14998
	private short \u171C;

	// Token: 0x04003A97 RID: 14999
	private short \u171D;
}
