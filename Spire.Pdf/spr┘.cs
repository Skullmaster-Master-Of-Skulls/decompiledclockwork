using System;
using System.IO;

// Token: 0x02000850 RID: 2128
internal class spr\u2518 : sprᲾ
{
	// Token: 0x0600416B RID: 16747 RVA: 0x0034AFFC File Offset: 0x00349FFC
	public ushort ᜄ()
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

	// Token: 0x0600416C RID: 16748 RVA: 0x0034B040 File Offset: 0x0034A040
	public void ᜄ(ushort A_0)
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

	// Token: 0x0600416D RID: 16749 RVA: 0x0034B084 File Offset: 0x0034A084
	public ushort ᜁ()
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

	// Token: 0x0600416E RID: 16750 RVA: 0x0034B0C8 File Offset: 0x0034A0C8
	public void ᜁ(ushort A_0)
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

	// Token: 0x0600416F RID: 16751 RVA: 0x0034B10C File Offset: 0x0034A10C
	public ushort ᜆ()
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

	// Token: 0x06004170 RID: 16752 RVA: 0x0034B150 File Offset: 0x0034A150
	public void ᜂ(ushort A_0)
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

	// Token: 0x06004171 RID: 16753 RVA: 0x0034B194 File Offset: 0x0034A194
	public ushort ᜃ()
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

	// Token: 0x06004172 RID: 16754 RVA: 0x0034B1D8 File Offset: 0x0034A1D8
	public void ᜅ(ushort A_0)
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

	// Token: 0x06004173 RID: 16755 RVA: 0x0034B21C File Offset: 0x0034A21C
	public ushort ᜂ()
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

	// Token: 0x06004174 RID: 16756 RVA: 0x0034B260 File Offset: 0x0034A260
	public void ᜃ(ushort A_0)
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

	// Token: 0x06004175 RID: 16757 RVA: 0x0034B2A4 File Offset: 0x0034A2A4
	public ushort ᜅ()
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
		return this.ᜅ;
	}

	// Token: 0x06004176 RID: 16758 RVA: 0x0034B2E8 File Offset: 0x0034A2E8
	public void ᜀ(ushort A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x06004177 RID: 16759 RVA: 0x0034B32C File Offset: 0x0034A32C
	public spr\u22B0 ᜀ()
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
		return this.ᜆ;
	}

	// Token: 0x06004178 RID: 16760 RVA: 0x0034B370 File Offset: 0x0034A370
	public void ᜀ(spr\u22B0 A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06004179 RID: 16761 RVA: 0x0034B3B4 File Offset: 0x0034A3B4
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
		this.ᜄ(num & 4095);
		num = A_0.ReadUInt16();
		this.ᜁ(num & 15);
		this.ᜂ((ushort)(num >> 4));
		num = A_0.ReadUInt16();
		this.ᜅ(num & 15);
		this.ᜃ((ushort)(num >> 4));
		this.ᜀ(A_0.ReadUInt16());
		this.ᜀ().ᜉ(A_0);
	}

	// Token: 0x0600417A RID: 16762 RVA: 0x0034B454 File Offset: 0x0034A454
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
		A_0.Write(this.ᜄ());
		ushort num = (ushort)((int)this.ᜁ() | ((int)this.ᜆ() << 4));
		A_0.Write(num);
		num = (ushort)((int)this.ᜃ() | ((int)this.ᜂ() << 4));
		A_0.Write(num);
		A_0.Write(this.ᜅ());
		this.ᜀ().ᜉ(A_0);
	}

	// Token: 0x04002E71 RID: 11889
	private new ushort ᜀ;

	// Token: 0x04002E72 RID: 11890
	private ushort ᜁ;

	// Token: 0x04002E73 RID: 11891
	private ushort ᜂ;

	// Token: 0x04002E74 RID: 11892
	private ushort ᜃ;

	// Token: 0x04002E75 RID: 11893
	private ushort ᜄ;

	// Token: 0x04002E76 RID: 11894
	private ushort ᜅ;

	// Token: 0x04002E77 RID: 11895
	private spr\u22B0 ᜆ = new spr\u22B0();
}
