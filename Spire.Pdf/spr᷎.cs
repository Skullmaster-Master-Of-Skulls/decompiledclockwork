using System;
using System.IO;

// Token: 0x020008CD RID: 2253
internal class spr\u1DCE : sprᲾ
{
	// Token: 0x060045A0 RID: 17824 RVA: 0x0037BCC8 File Offset: 0x0037ACC8
	internal spr\u1DCE()
	{
	}

	// Token: 0x060045A1 RID: 17825 RVA: 0x0037BCDC File Offset: 0x0037ACDC
	internal spr\u1DCE(short A_0, short A_1, short A_2, bool A_3)
	{
		this.ᜃ = A_0;
		this.ᜀ = A_2;
		this.ᜂ = A_1;
		this.ᜁ = A_3;
	}

	// Token: 0x060045A2 RID: 17826 RVA: 0x0037BD0C File Offset: 0x0037AD0C
	internal short ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x060045A3 RID: 17827 RVA: 0x0037BD50 File Offset: 0x0037AD50
	internal void ᜀ(short A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x060045A4 RID: 17828 RVA: 0x0037BD94 File Offset: 0x0037AD94
	internal bool ᜄ()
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

	// Token: 0x060045A5 RID: 17829 RVA: 0x0037BDD8 File Offset: 0x0037ADD8
	internal void ᜀ(bool A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x060045A6 RID: 17830 RVA: 0x0037BE1C File Offset: 0x0037AE1C
	internal short ᜀ()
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

	// Token: 0x060045A7 RID: 17831 RVA: 0x0037BE60 File Offset: 0x0037AE60
	internal void ᜁ(short A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060045A8 RID: 17832 RVA: 0x0037BEA4 File Offset: 0x0037AEA4
	internal short ᜂ()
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

	// Token: 0x060045A9 RID: 17833 RVA: 0x0037BEE8 File Offset: 0x0037AEE8
	internal void ᜂ(short A_0)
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

	// Token: 0x060045AA RID: 17834 RVA: 0x0037BF2C File Offset: 0x0037AF2C
	public byte ᜃ()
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

	// Token: 0x060045AB RID: 17835 RVA: 0x0037BF70 File Offset: 0x0037AF70
	public void ᜀ(byte A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x060045AC RID: 17836 RVA: 0x0037BFB4 File Offset: 0x0037AFB4
	protected override void ᜀ(BinaryReader A_0)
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
		this.ᜂ(sprῖ.ᜀ(A_0));
		this.ᜁ(sprῖ.ᜀ(A_0));
		this.ᜀ(sprῖ.ᜀ(A_0));
		short num = sprῖ.ᜀ(A_0);
		this.ᜀ((byte)(num & 240));
		this.ᜀ((((int)num << 3) & 1) == 8);
	}

	// Token: 0x060045AD RID: 17837 RVA: 0x0037C038 File Offset: 0x0037B038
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
		sprῖ.ᜀ(A_0, this.ᜂ());
		sprῖ.ᜀ(A_0, this.ᜀ());
		sprῖ.ᜀ(A_0, this.ᜁ());
		sprῖ.ᜀ(A_0, (short)(this.ᜃ() | (this.ᜄ() ? 0 : 0)));
	}

	// Token: 0x04003262 RID: 12898
	private new short ᜀ;

	// Token: 0x04003263 RID: 12899
	private bool ᜁ;

	// Token: 0x04003264 RID: 12900
	private short ᜂ;

	// Token: 0x04003265 RID: 12901
	private short ᜃ;

	// Token: 0x04003266 RID: 12902
	private byte ᜄ;
}
