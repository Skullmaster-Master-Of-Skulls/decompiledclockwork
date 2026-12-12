using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000584 RID: 1412
internal class sprᦆ
{
	// Token: 0x06002772 RID: 10098 RVA: 0x001E3178 File Offset: 0x001E2178
	internal sprᦆ()
	{
		this.ᜌ = 33;
		this.ᜉ = 3;
		this.ᜐ = 9;
		this.ᜋ = 6;
		this.ᜊ = 4096U;
	}

	// Token: 0x06002773 RID: 10099 RVA: 0x001E31B4 File Offset: 0x001E21B4
	internal sprᦆ(BinaryReader A_0)
	{
		int num = 8;
		base..ctor();
		long num2 = A_0.ReadInt64();
		if (num2 != -2226271756974174256L)
		{
			throw new InvalidOperationException(PdfNamedAction.b("튅\ue087\ue389ﾋ꺍憐\ue191뒓\uf895\uf797\uee99벛ﾝ肟톡킣풥\udda7즩\ud8ab\udbad슯ힱ킳隵쮷캹펻첽ꆿꗁꇃ\ue6c5껇ꏉꃋꯍﻏ", num));
		}
		A_0.ReadBytes(16);
		this.ᜌ = A_0.ReadUInt16();
		this.ᜉ = A_0.ReadUInt16();
		if (this.ᜉ > 3)
		{
			throw new NotSupportedException(PdfNamedAction.b("튅\ue087\ue389ﾋ꺍\ue38f\ue691\ue693\ue395ﮗ\uee99\ue99b\uec9d얟욡蒣향\udca7얩\udeab쾭\ud7afힱ钳삵\uddb7좹쾻ힽ꾿곁\ue4c3꿅믇\ueac9ꋋꇍ\ua4cf\uf2d1ꟓꏕ꣗\uaad9돛곝铟蟡胣죥", num));
		}
		A_0.ReadUInt16();
		this.ᜐ = A_0.ReadUInt16();
		this.ᜋ = A_0.ReadUInt16();
		A_0.ReadUInt16();
		A_0.ReadUInt32();
		this.ᜆ = A_0.ReadInt32();
		this.ᜇ = A_0.ReadInt32();
		this.ᜎ = A_0.ReadUInt32();
		A_0.ReadUInt32();
		this.ᜊ = A_0.ReadUInt32();
		this.ᜏ = A_0.ReadUInt32();
		this.ᜈ = A_0.ReadInt32();
		this.ᜍ = A_0.ReadUInt32();
		this.ᜅ = A_0.ReadInt32();
	}

	// Token: 0x06002774 RID: 10100 RVA: 0x001E32D0 File Offset: 0x001E22D0
	internal int ᜀ()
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
		return this.ᜈ * 512;
	}

	// Token: 0x06002775 RID: 10101 RVA: 0x001E3318 File Offset: 0x001E2318
	internal void ᜀ(BinaryWriter A_0)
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
		A_0.Write(-2226271756974174256L);
		A_0.Write(new byte[16]);
		A_0.Write(this.ᜌ);
		A_0.Write(this.ᜉ);
		A_0.Write(65534);
		A_0.Write(this.ᜐ);
		A_0.Write(this.ᜋ);
		A_0.Write(0);
		A_0.Write(0);
		A_0.Write(this.ᜆ);
		A_0.Write(this.ᜇ);
		A_0.Write(this.ᜎ);
		A_0.Write(0);
		A_0.Write(this.ᜊ);
		A_0.Write(this.ᜏ);
		A_0.Write(this.ᜈ);
		A_0.Write(this.ᜍ);
		A_0.Write(this.ᜅ);
	}

	// Token: 0x06002776 RID: 10102 RVA: 0x001E3420 File Offset: 0x001E2420
	internal bool ᜀ(long A_0)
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
		return A_0 >= (long)((ulong)this.ᜊ);
	}

	// Token: 0x04001FA0 RID: 8096
	internal const int ᜀ = 109;

	// Token: 0x04001FA1 RID: 8097
	internal const int ᜁ = 76;

	// Token: 0x04001FA2 RID: 8098
	private const int ᜂ = 3;

	// Token: 0x04001FA3 RID: 8099
	private const long ᜃ = -2226271756974174256L;

	// Token: 0x04001FA4 RID: 8100
	private const int ᜄ = 16;

	// Token: 0x04001FA5 RID: 8101
	internal int ᜅ;

	// Token: 0x04001FA6 RID: 8102
	internal int ᜆ;

	// Token: 0x04001FA7 RID: 8103
	internal int ᜇ;

	// Token: 0x04001FA8 RID: 8104
	internal int ᜈ;

	// Token: 0x04001FA9 RID: 8105
	internal ushort ᜉ;

	// Token: 0x04001FAA RID: 8106
	internal uint ᜊ;

	// Token: 0x04001FAB RID: 8107
	internal ushort ᜋ;

	// Token: 0x04001FAC RID: 8108
	internal ushort ᜌ;

	// Token: 0x04001FAD RID: 8109
	internal uint ᜍ;

	// Token: 0x04001FAE RID: 8110
	internal uint ᜎ;

	// Token: 0x04001FAF RID: 8111
	internal uint ᜏ;

	// Token: 0x04001FB0 RID: 8112
	internal ushort ᜐ;
}
