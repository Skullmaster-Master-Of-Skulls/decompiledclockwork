using System;
using System.IO;

// Token: 0x02000407 RID: 1031
internal class spr\u22B0 : sprᲾ
{
	// Token: 0x06001A2A RID: 6698 RVA: 0x0014E420 File Offset: 0x0014D420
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
		return this.ᜁ;
	}

	// Token: 0x06001A2B RID: 6699 RVA: 0x0014E464 File Offset: 0x0014D464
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
		this.ᜁ = A_0;
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x0014E4A8 File Offset: 0x0014D4A8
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
		return this.ᜈ;
	}

	// Token: 0x06001A2D RID: 6701 RVA: 0x0014E4EC File Offset: 0x0014D4EC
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
		this.ᜈ = A_0;
	}

	// Token: 0x06001A2E RID: 6702 RVA: 0x0014E530 File Offset: 0x0014D530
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
		return this.ᜉ;
	}

	// Token: 0x06001A2F RID: 6703 RVA: 0x0014E574 File Offset: 0x0014D574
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
		this.ᜉ = A_0;
	}

	// Token: 0x06001A30 RID: 6704 RVA: 0x0014E5B8 File Offset: 0x0014D5B8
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
		this.ᜀ = (num & 1) == 1;
		this.ᜁ = ((num >> 1) & 1) == 1;
		this.ᜂ = ((num >> 2) & 1) == 1;
		this.ᜃ = ((num >> 3) & 1) == 1;
		this.ᜄ = ((num >> 4) & 1) == 1;
		this.ᜅ = ((num >> 5) & 1) == 1;
		this.ᜆ = ((num >> 6) & 1) == 1;
		this.ᜇ = ((num >> 7) & 1) == 1;
		this.ᜈ = ((num >> 8) & 1) == 1;
		this.ᜉ = ((num >> 9) & 1) == 1;
		this.ᜊ = ((num >> 10) & 1) == 1;
		this.ᜋ = ((num >> 11) & 1) == 1;
		this.ᜌ = ((num >> 12) & 1) == 1;
		this.ᜍ = (short)(num >> 13);
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x0014E6C0 File Offset: 0x0014D6C0
	protected override void ᜀ(BinaryWriter A_0)
	{
		if (true)
		{
		}
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 1;
				continue;
			case 1:
				goto IL_0068;
			case 2:
				goto IL_0073;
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
				if (this.ᜀ)
				{
					num = 2;
					continue;
				}
				break;
			}
			num = 0;
		}
		IL_0068:
		int num2 = 0;
		goto IL_0076;
		IL_0073:
		num2 = 1;
		IL_0076:
		ushort num3 = (ushort)(num2 | ((this.ᜁ ? 1 : 0) << 1) | ((this.ᜂ ? 1 : 0) << 2) | ((this.ᜃ ? 1 : 0) << 3) | ((this.ᜄ ? 1 : 0) << 4) | ((this.ᜅ ? 1 : 0) << 5) | ((this.ᜆ ? 1 : 0) << 6) | ((this.ᜇ ? 1 : 0) << 7) | ((this.ᜈ ? 1 : 0) << 8) | ((this.ᜉ ? 1 : 0) << 9) | ((this.ᜊ ? 1 : 0) << 10) | ((this.ᜋ ? 1 : 0) << 11) | ((this.ᜌ ? 1 : 0) << 12) | ((int)this.ᜍ << 13));
		A_0.Write(num3);
	}

	// Token: 0x040018A1 RID: 6305
	private new bool ᜀ;

	// Token: 0x040018A2 RID: 6306
	private bool ᜁ;

	// Token: 0x040018A3 RID: 6307
	private bool ᜂ;

	// Token: 0x040018A4 RID: 6308
	private bool ᜃ;

	// Token: 0x040018A5 RID: 6309
	private bool ᜄ;

	// Token: 0x040018A6 RID: 6310
	private bool ᜅ;

	// Token: 0x040018A7 RID: 6311
	private bool ᜆ;

	// Token: 0x040018A8 RID: 6312
	private bool ᜇ;

	// Token: 0x040018A9 RID: 6313
	private bool ᜈ;

	// Token: 0x040018AA RID: 6314
	private new bool ᜉ;

	// Token: 0x040018AB RID: 6315
	private bool ᜊ;

	// Token: 0x040018AC RID: 6316
	private bool ᜋ;

	// Token: 0x040018AD RID: 6317
	private bool ᜌ;

	// Token: 0x040018AE RID: 6318
	private short ᜍ;
}
