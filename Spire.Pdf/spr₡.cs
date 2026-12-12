using System;
using System.IO;

// Token: 0x02000A2E RID: 2606
internal class spr\u20A1 : sprᲾ
{
	// Token: 0x0600509E RID: 20638 RVA: 0x0040F5C4 File Offset: 0x0040E5C4
	internal static bool ᜀ(uint A_0, int A_1)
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
		return ((ulong)A_0 & (ulong)(1L << (A_1 & 31))) != 0UL;
	}

	// Token: 0x0600509F RID: 20639 RVA: 0x0040F610 File Offset: 0x0040E610
	internal static long ᜀ(uint A_0, int A_1, int A_2)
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
		return (long)((ulong)(A_0 >> A_1) & (ulong)((long)((1 << A_2) - 1)));
	}

	// Token: 0x060050A0 RID: 20640 RVA: 0x0040F65C File Offset: 0x0040E65C
	protected override void ᜀ(BinaryReader A_0)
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
		uint num = (uint)A_0.ReadUInt16();
		this.ᜀ = spr\u20A1.ᜀ(num, 0);
		this.ᜁ = spr\u20A1.ᜀ(num, 1);
		this.ᜂ = spr\u20A1.ᜀ(num, 2);
		this.ᜃ = (short)spr\u20A1.ᜀ(num, 3, 2);
		this.ᜄ = (short)spr\u20A1.ᜀ(num, 5, 2);
		num = (uint)A_0.ReadUInt16();
		this.ᜅ = (short)spr\u20A1.ᜀ(num, 0, 2);
		this.ᜆ = (int)spr\u20A1.ᜀ(num, 2, 14);
		num = (uint)A_0.ReadUInt16();
		this.ᜇ = spr\u20A1.ᜀ(num, 0);
		this.ᜈ = spr\u20A1.ᜀ(num, 8);
		this.ᜉ = spr\u20A1.ᜀ(num, 9);
		this.ᜊ = spr\u20A1.ᜀ(num, 10);
		this.ᜋ = spr\u20A1.ᜀ(num, 11);
		this.ᜌ = spr\u20A1.ᜀ(num, 12);
		this.ᜍ = spr\u20A1.ᜀ(num, 13);
		this.ᜎ = spr\u20A1.ᜀ(num, 14);
		this.ᜏ = spr\u20A1.ᜀ(num, 15);
		num = (uint)A_0.ReadUInt16();
		this.ᜐ = spr\u20A1.ᜀ(num, 0);
		this.ᜑ = spr\u20A1.ᜀ(num, 1);
		this.\u1712 = spr\u20A1.ᜀ(num, 2);
		this.\u1713 = spr\u20A1.ᜀ(num, 3);
		this.\u1714 = spr\u20A1.ᜀ(num, 4);
		this.\u1715 = spr\u20A1.ᜀ(num, 5);
		this.\u1716 = spr\u20A1.ᜀ(num, 7);
		this.\u1717 = spr\u20A1.ᜀ(num, 8);
		this.\u1718 = spr\u20A1.ᜀ(num, 9);
		this.\u1719 = spr\u20A1.ᜀ(num, 10);
		this.\u171A = spr\u20A1.ᜀ(num, 11);
		this.\u171B = spr\u20A1.ᜀ(num, 14);
		this.\u171C = spr\u20A1.ᜀ(num, 15);
		num = (uint)A_0.ReadUInt16();
		this.\u171D = spr\u20A1.ᜀ(num, 0);
		this.\u171E = spr\u20A1.ᜀ(num, 1);
		this.ᜟ = spr\u20A1.ᜀ(num, 2);
		this.ᜠ = spr\u20A1.ᜀ(num, 3);
		this.ᜡ = spr\u20A1.ᜀ(num, 4);
		this.ᜢ = spr\u20A1.ᜀ(num, 5);
		this.ᜣ = spr\u20A1.ᜀ(num, 6);
		this.ᜤ = spr\u20A1.ᜀ(num, 7);
		this.ᜥ = spr\u20A1.ᜀ(num, 8);
		this.ᜦ = spr\u20A1.ᜀ(num, 9);
		this.ᜧ = spr\u20A1.ᜀ(num, 10);
		this.ᜨ = spr\u20A1.ᜀ(num, 11);
		this.ᜩ = A_0.ReadUInt16();
		A_0.ReadUInt16();
		this.ᜪ = A_0.ReadUInt16();
		this.ᜫ = A_0.ReadUInt16();
		A_0.ReadUInt16();
		this.ᜬ = A_0.ReadBytes(4);
		this.ᜭ = A_0.ReadBytes(4);
		this.ᜮ = A_0.ReadBytes(4);
		this.ᜯ = A_0.ReadInt16();
		this.ᜰ = A_0.ReadInt32();
		this.ᜱ = A_0.ReadInt32();
		this.\u1732 = A_0.ReadInt32();
		this.\u1733 = A_0.ReadInt16();
		this.\u1734 = A_0.ReadInt32();
		num = (uint)A_0.ReadUInt16();
		this.\u1735 = (short)spr\u20A1.ᜀ(num, 0, 2);
		this.\u1736 = (int)spr\u20A1.ᜀ(num, 2, 14);
		num = (uint)A_0.ReadUInt16();
		this.\u1737 = (short)spr\u20A1.ᜀ(num, 0, 2);
		this.\u1738 = (short)spr\u20A1.ᜀ(num, 2, 4);
		this.\u1739 = (short)spr\u20A1.ᜀ(num, 6, 4);
		this.\u173A = spr\u20A1.ᜀ(num, 10);
		this.\u173B = spr\u20A1.ᜀ(num, 11);
		this.\u173C = spr\u20A1.ᜀ(num, 12);
		this.\u173D = spr\u20A1.ᜀ(num, 15);
		this.\u173E = A_0.ReadInt32();
		this.\u173F = A_0.ReadInt32();
		this.ᝀ = A_0.ReadInt32();
		this.ᝁ = A_0.ReadInt16();
		this.ᝂ = A_0.ReadInt32();
		this.ᝃ = A_0.ReadInt32();
		this.ᝄ = A_0.ReadInt32();
		num = (uint)A_0.ReadUInt16();
		this.ᝅ = (int)((short)spr\u20A1.ᜀ(num, 0, 3));
		this.ᝆ = (int)((short)spr\u20A1.ᜀ(num, 3, 9));
		this.ᝇ = (int)((short)spr\u20A1.ᜀ(num, 12, 2));
		this.ᝈ = spr\u20A1.ᜀ(num, 14);
		this.ᝉ = spr\u20A1.ᜀ(num, 15);
	}

	// Token: 0x060050A1 RID: 20641 RVA: 0x0040FAC0 File Offset: 0x0040EAC0
	protected override void ᜀ(BinaryWriter A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x04003A0D RID: 14861
	private new bool ᜀ;

	// Token: 0x04003A0E RID: 14862
	private bool ᜁ;

	// Token: 0x04003A0F RID: 14863
	private bool ᜂ;

	// Token: 0x04003A10 RID: 14864
	private short ᜃ;

	// Token: 0x04003A11 RID: 14865
	private short ᜄ;

	// Token: 0x04003A12 RID: 14866
	private short ᜅ;

	// Token: 0x04003A13 RID: 14867
	private int ᜆ;

	// Token: 0x04003A14 RID: 14868
	private bool ᜇ;

	// Token: 0x04003A15 RID: 14869
	private bool ᜈ;

	// Token: 0x04003A16 RID: 14870
	private new bool ᜉ;

	// Token: 0x04003A17 RID: 14871
	private bool ᜊ;

	// Token: 0x04003A18 RID: 14872
	private bool ᜋ;

	// Token: 0x04003A19 RID: 14873
	private bool ᜌ;

	// Token: 0x04003A1A RID: 14874
	private bool ᜍ;

	// Token: 0x04003A1B RID: 14875
	private bool ᜎ;

	// Token: 0x04003A1C RID: 14876
	private bool ᜏ;

	// Token: 0x04003A1D RID: 14877
	private bool ᜐ;

	// Token: 0x04003A1E RID: 14878
	private bool ᜑ;

	// Token: 0x04003A1F RID: 14879
	private bool \u1712;

	// Token: 0x04003A20 RID: 14880
	private bool \u1713;

	// Token: 0x04003A21 RID: 14881
	private bool \u1714;

	// Token: 0x04003A22 RID: 14882
	private bool \u1715;

	// Token: 0x04003A23 RID: 14883
	private bool \u1716;

	// Token: 0x04003A24 RID: 14884
	private bool \u1717;

	// Token: 0x04003A25 RID: 14885
	private bool \u1718;

	// Token: 0x04003A26 RID: 14886
	private bool \u1719;

	// Token: 0x04003A27 RID: 14887
	private bool \u171A;

	// Token: 0x04003A28 RID: 14888
	private bool \u171B;

	// Token: 0x04003A29 RID: 14889
	private bool \u171C;

	// Token: 0x04003A2A RID: 14890
	private bool \u171D;

	// Token: 0x04003A2B RID: 14891
	private bool \u171E;

	// Token: 0x04003A2C RID: 14892
	private bool ᜟ;

	// Token: 0x04003A2D RID: 14893
	private bool ᜠ;

	// Token: 0x04003A2E RID: 14894
	private bool ᜡ;

	// Token: 0x04003A2F RID: 14895
	private bool ᜢ;

	// Token: 0x04003A30 RID: 14896
	private bool ᜣ;

	// Token: 0x04003A31 RID: 14897
	private bool ᜤ;

	// Token: 0x04003A32 RID: 14898
	private bool ᜥ;

	// Token: 0x04003A33 RID: 14899
	private bool ᜦ;

	// Token: 0x04003A34 RID: 14900
	private bool ᜧ;

	// Token: 0x04003A35 RID: 14901
	private bool ᜨ;

	// Token: 0x04003A36 RID: 14902
	private ushort ᜩ;

	// Token: 0x04003A37 RID: 14903
	private ushort ᜪ;

	// Token: 0x04003A38 RID: 14904
	private ushort ᜫ;

	// Token: 0x04003A39 RID: 14905
	private byte[] ᜬ;

	// Token: 0x04003A3A RID: 14906
	private byte[] ᜭ;

	// Token: 0x04003A3B RID: 14907
	private byte[] ᜮ;

	// Token: 0x04003A3C RID: 14908
	private short ᜯ;

	// Token: 0x04003A3D RID: 14909
	private int ᜰ;

	// Token: 0x04003A3E RID: 14910
	private int ᜱ;

	// Token: 0x04003A3F RID: 14911
	private int \u1732;

	// Token: 0x04003A40 RID: 14912
	private short \u1733;

	// Token: 0x04003A41 RID: 14913
	private int \u1734;

	// Token: 0x04003A42 RID: 14914
	private short \u1735;

	// Token: 0x04003A43 RID: 14915
	private int \u1736;

	// Token: 0x04003A44 RID: 14916
	private short \u1737;

	// Token: 0x04003A45 RID: 14917
	private short \u1738;

	// Token: 0x04003A46 RID: 14918
	private short \u1739;

	// Token: 0x04003A47 RID: 14919
	private bool \u173A;

	// Token: 0x04003A48 RID: 14920
	private bool \u173B;

	// Token: 0x04003A49 RID: 14921
	private bool \u173C;

	// Token: 0x04003A4A RID: 14922
	private bool \u173D;

	// Token: 0x04003A4B RID: 14923
	private int \u173E;

	// Token: 0x04003A4C RID: 14924
	private int \u173F;

	// Token: 0x04003A4D RID: 14925
	private int ᝀ;

	// Token: 0x04003A4E RID: 14926
	private short ᝁ;

	// Token: 0x04003A4F RID: 14927
	private int ᝂ;

	// Token: 0x04003A50 RID: 14928
	private int ᝃ;

	// Token: 0x04003A51 RID: 14929
	private int ᝄ;

	// Token: 0x04003A52 RID: 14930
	private int ᝅ;

	// Token: 0x04003A53 RID: 14931
	private int ᝆ;

	// Token: 0x04003A54 RID: 14932
	private int ᝇ;

	// Token: 0x04003A55 RID: 14933
	private bool ᝈ;

	// Token: 0x04003A56 RID: 14934
	private bool ᝉ;
}
