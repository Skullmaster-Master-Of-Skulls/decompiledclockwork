using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000B99 RID: 2969
internal class spr\u2050
{
	// Token: 0x06005CC8 RID: 23752 RVA: 0x004A12D0 File Offset: 0x004A02D0
	public spr\u2050(int A_0, int A_1, int A_2, int A_3)
	{
		this.ᜂ = A_0;
		this.ᜃ = A_1;
		this.ᜀ = A_2;
		this.ᜁ = A_3;
	}

	// Token: 0x06005CC9 RID: 23753 RVA: 0x004A1300 File Offset: 0x004A0300
	public int ᜂ()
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

	// Token: 0x06005CCA RID: 23754 RVA: 0x004A1344 File Offset: 0x004A0344
	public int ᜁ()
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
		return this.ᜃ;
	}

	// Token: 0x06005CCB RID: 23755 RVA: 0x004A1388 File Offset: 0x004A0388
	public int ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x06005CCC RID: 23756 RVA: 0x004A13CC File Offset: 0x004A03CC
	public int ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06005CCD RID: 23757 RVA: 0x004A1410 File Offset: 0x004A0410
	public SizeF ᜀ(SizeF A_0)
	{
		int num = 17;
		int num2 = 2;
		for (;;)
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
				switch (num2)
				{
				case 0:
					if (this.ᜀ() == 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_008D;
				case 1:
					goto IL_008B;
				case 3:
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			}
			IL_0045:
			if (this.ᜂ() != 0)
			{
				num2 = 3;
				continue;
			}
			break;
			goto IL_0045;
		}
		IL_0057:
		throw new InvalidOperationException(PdfNamedAction.b("욎ﾐ\ue592\uf494ﮖ\uf098ﾚ붜\uec9e슠슢즤슦覨\uddaa첬쎮쒰횲운馶", num));
		IL_008B:
		goto IL_0057;
		IL_008D:
		return new SizeF(A_0.Width * (float)this.ᜃ() / (float)this.ᜀ(), A_0.Height * (float)this.ᜁ() / (float)this.ᜂ());
	}

	// Token: 0x04004000 RID: 16384
	private readonly int ᜀ;

	// Token: 0x04004001 RID: 16385
	private readonly int ᜁ;

	// Token: 0x04004002 RID: 16386
	private readonly int ᜂ;

	// Token: 0x04004003 RID: 16387
	private readonly int ᜃ;
}
