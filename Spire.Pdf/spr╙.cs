using System;
using System.Drawing;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000556 RID: 1366
internal class spr\u2559
{
	// Token: 0x0600254F RID: 9551 RVA: 0x001CDA1C File Offset: 0x001CCA1C
	internal bool ᜂ()
	{
		if (this.ᜇ - this.ᜅ > 0)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return this.ᜀ - this.ᜈ > 0;
			}
		}
		return false;
	}

	// Token: 0x06002550 RID: 9552 RVA: 0x001CDA7C File Offset: 0x001CCA7C
	internal RectangleF ᜃ()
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
		return new RectangleF((float)this.ᜅ, (float)this.ᜈ, (float)(this.ᜇ - this.ᜅ), (float)(this.ᜀ - this.ᜈ));
	}

	// Token: 0x06002551 RID: 9553 RVA: 0x001CDAE8 File Offset: 0x001CCAE8
	internal int ᜁ()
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
		return (int)this.ᜃ;
	}

	// Token: 0x06002552 RID: 9554 RVA: 0x001CDB2C File Offset: 0x001CCB2C
	internal void ᜀ(BinaryReader A_0)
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
		this.ᜄ = A_0.ReadUInt32();
		this.ᜂ = A_0.ReadInt16();
		this.ᜅ = A_0.ReadInt16();
		this.ᜈ = A_0.ReadInt16();
		this.ᜇ = A_0.ReadInt16();
		this.ᜀ = A_0.ReadInt16();
		this.ᜃ = A_0.ReadInt16();
		this.ᜆ = A_0.ReadUInt32();
		this.ᜁ = A_0.ReadInt16();
		this.ᜀ();
	}

	// Token: 0x06002553 RID: 9555 RVA: 0x001CDBDC File Offset: 0x001CCBDC
	private void ᜀ()
	{
		int num = 14;
		short num2 = 0;
		num2 ^= (short)(this.ᜄ & 65535U);
		num2 ^= (short)((this.ᜄ & 4294901760U) >> 16);
		num2 ^= this.ᜂ;
		num2 ^= this.ᜅ;
		num2 ^= this.ᜈ;
		num2 ^= this.ᜇ;
		num2 ^= this.ᜀ;
		num2 ^= this.ᜃ;
		num2 ^= (short)(this.ᜆ & 65535U);
		num2 ^= (short)((this.ᜆ & 4294901760U) >> 16);
		if (num2 != this.ᜁ)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new InvalidOperationException(PdfNamedAction.b("솋\ueb8d\ue48f\uf391\uf293ﾕ\uf497ﾙ벛ﶝ좟잡잣춥\udba7\udfa9솫躭\ud9af솱钳\udfb5횷첹\uddbb튽\ua9bfꛁ\ueac3", num));
			}
		}
	}

	// Token: 0x04001EE0 RID: 7904
	private short ᜀ;

	// Token: 0x04001EE1 RID: 7905
	private short ᜁ;

	// Token: 0x04001EE2 RID: 7906
	private short ᜂ;

	// Token: 0x04001EE3 RID: 7907
	private short ᜃ;

	// Token: 0x04001EE4 RID: 7908
	private uint ᜄ;

	// Token: 0x04001EE5 RID: 7909
	private short ᜅ;

	// Token: 0x04001EE6 RID: 7910
	private uint ᜆ;

	// Token: 0x04001EE7 RID: 7911
	private short ᜇ;

	// Token: 0x04001EE8 RID: 7912
	private short ᜈ;
}
