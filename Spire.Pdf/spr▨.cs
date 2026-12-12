using System;
using System.IO;

// Token: 0x02000858 RID: 2136
internal class spr\u25A8 : sprᲾ
{
	// Token: 0x060041CE RID: 16846 RVA: 0x003500E4 File Offset: 0x0034F0E4
	internal spr\u25A8.Prq ᜂ()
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

	// Token: 0x060041CF RID: 16847 RVA: 0x00350128 File Offset: 0x0034F128
	internal void ᜀ(spr\u25A8.Prq A_0)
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

	// Token: 0x060041D0 RID: 16848 RVA: 0x0035016C File Offset: 0x0034F16C
	internal bool ᜁ()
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

	// Token: 0x060041D1 RID: 16849 RVA: 0x003501B0 File Offset: 0x0034F1B0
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

	// Token: 0x060041D2 RID: 16850 RVA: 0x003501F4 File Offset: 0x0034F1F4
	internal spr\u25A8.FontFamily ᜀ()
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

	// Token: 0x060041D3 RID: 16851 RVA: 0x00350238 File Offset: 0x0034F238
	internal void ᜀ(spr\u25A8.FontFamily A_0)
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

	// Token: 0x060041D4 RID: 16852 RVA: 0x0035027C File Offset: 0x0034F27C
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
		short num = sprῖ.ᜀ(A_0);
		this.ᜀ((spr\u25A8.Prq)(num & 3));
		this.ᜀ(((num >> 2) & 1) == 1);
		this.ᜀ((spr\u25A8.FontFamily)((num >> 4) & 7));
	}

	// Token: 0x060041D5 RID: 16853 RVA: 0x003502E0 File Offset: 0x0034F2E0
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
		short num = (short)(this.ᜂ() | (this.ᜁ() ? ((spr\u25A8.Prq)4) : spr\u25A8.Prq.Default) | (spr\u25A8.Prq)((int)this.ᜀ() << 4) | (spr\u25A8.Prq)8);
		sprῖ.ᜀ(A_0, num);
	}

	// Token: 0x04002FF7 RID: 12279
	private new spr\u25A8.Prq ᜀ;

	// Token: 0x04002FF8 RID: 12280
	private bool ᜁ;

	// Token: 0x04002FF9 RID: 12281
	private spr\u25A8.FontFamily ᜂ;

	// Token: 0x02000859 RID: 2137
	internal enum Prq
	{
		// Token: 0x04002FFB RID: 12283
		Default,
		// Token: 0x04002FFC RID: 12284
		Fixed,
		// Token: 0x04002FFD RID: 12285
		Variable
	}

	// Token: 0x0200085A RID: 2138
	internal enum FontFamily
	{
		// Token: 0x04002FFF RID: 12287
		Unspecified,
		// Token: 0x04003000 RID: 12288
		Roman,
		// Token: 0x04003001 RID: 12289
		Swiss,
		// Token: 0x04003002 RID: 12290
		Modern,
		// Token: 0x04003003 RID: 12291
		Script,
		// Token: 0x04003004 RID: 12292
		Decorative
	}
}
