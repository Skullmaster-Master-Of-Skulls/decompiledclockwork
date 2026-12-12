using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000783 RID: 1923
internal class sprᣵ
{
	// Token: 0x06003A28 RID: 14888 RVA: 0x002F158C File Offset: 0x002F058C
	public sprᣵ(sprὯ A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06003A29 RID: 14889 RVA: 0x002F15B4 File Offset: 0x002F05B4
	public spr\u2315 ᜈ()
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

	// Token: 0x06003A2A RID: 14890 RVA: 0x002F15F8 File Offset: 0x002F05F8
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
		return this.ᜂ;
	}

	// Token: 0x06003A2B RID: 14891 RVA: 0x002F163C File Offset: 0x002F063C
	public GdiEmfPlusRecordType ᜇ()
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
		return this.ᜅ;
	}

	// Token: 0x06003A2C RID: 14892 RVA: 0x002F1680 File Offset: 0x002F0680
	public long ᜀ()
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
		return this.ᜃ;
	}

	// Token: 0x06003A2D RID: 14893 RVA: 0x002F16C4 File Offset: 0x002F06C4
	public int ᜄ()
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

	// Token: 0x06003A2E RID: 14894 RVA: 0x002F1708 File Offset: 0x002F0708
	public sprὯ ᜃ()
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

	// Token: 0x06003A2F RID: 14895 RVA: 0x002F174C File Offset: 0x002F074C
	public int ᜅ()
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
		return (int)(this.ᜃ - this.ᜁ.BaseStream.Position);
	}

	// Token: 0x06003A30 RID: 14896 RVA: 0x002F17A0 File Offset: 0x002F07A0
	public void ᜆ()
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
		long position = this.ᜃ().BaseStream.Position;
		this.ᜅ = (GdiEmfPlusRecordType)this.ᜁ.ReadInt16();
		this.ᜀ.ᜀ(this.ᜁ);
		this.ᜄ = this.ᜁ.ReadInt32();
		this.ᜂ = this.ᜁ.ReadInt32();
		this.ᜃ = position + (long)this.ᜄ;
	}

	// Token: 0x06003A31 RID: 14897 RVA: 0x002F1840 File Offset: 0x002F0840
	public void ᜂ()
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
		this.ᜁ.BaseStream.Position = this.ᜃ;
	}

	// Token: 0x04002AF9 RID: 11001
	private readonly spr\u2315 ᜀ = new spr\u2315();

	// Token: 0x04002AFA RID: 11002
	private readonly sprὯ ᜁ;

	// Token: 0x04002AFB RID: 11003
	private int ᜂ;

	// Token: 0x04002AFC RID: 11004
	private long ᜃ;

	// Token: 0x04002AFD RID: 11005
	private int ᜄ;

	// Token: 0x04002AFE RID: 11006
	private GdiEmfPlusRecordType ᜅ;
}
