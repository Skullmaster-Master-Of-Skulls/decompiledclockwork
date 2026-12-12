using System;

// Token: 0x02000AA5 RID: 2725
internal class spr\u1CFB
{
	// Token: 0x0600558B RID: 21899 RVA: 0x0044ED78 File Offset: 0x0044DD78
	public spr\u1CFB(spr\u1CFB.Mode A_0)
	{
		switch (A_0)
		{
		case spr\u1CFB.Mode.Eexec:
			this.ᜂ = 55665;
			return;
		case spr\u1CFB.Mode.Charstring:
			this.ᜂ = 4330;
			return;
		default:
			return;
		}
	}

	// Token: 0x0600558C RID: 21900 RVA: 0x0044EDB8 File Offset: 0x0044DDB8
	public byte ᜁ(byte A_0)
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
		byte b = (byte)(this.ᜂ >> 8);
		byte b2 = A_0 ^ b;
		this.ᜂ = (((int)A_0 + this.ᜂ) * 52845 + 22719) & 65535;
		return b2;
	}

	// Token: 0x0600558D RID: 21901 RVA: 0x0044EE24 File Offset: 0x0044DE24
	public byte ᜀ(byte A_0)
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
		byte b = (byte)(this.ᜂ >> 8);
		byte b2 = A_0 ^ b;
		this.ᜂ = (((int)b2 + this.ᜂ) * 52845 + 22719) & 65535;
		return b2;
	}

	// Token: 0x04003D10 RID: 15632
	private const int ᜀ = 52845;

	// Token: 0x04003D11 RID: 15633
	private const int ᜁ = 22719;

	// Token: 0x04003D12 RID: 15634
	private int ᜂ;

	// Token: 0x02000AA6 RID: 2726
	internal enum Mode
	{
		// Token: 0x04003D14 RID: 15636
		Eexec,
		// Token: 0x04003D15 RID: 15637
		Charstring
	}
}
