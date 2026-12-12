using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020009DA RID: 2522
internal class sprᨀ
{
	// Token: 0x06004D81 RID: 19841 RVA: 0x003ED710 File Offset: 0x003EC710
	public sprᨀ(spr\u1B34 A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06004D82 RID: 19842 RVA: 0x003ED72C File Offset: 0x003EC72C
	public GdiWmfRecordType ᜅ()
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

	// Token: 0x06004D83 RID: 19843 RVA: 0x003ED770 File Offset: 0x003EC770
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

	// Token: 0x06004D84 RID: 19844 RVA: 0x003ED7B4 File Offset: 0x003EC7B4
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
		return this.ᜃ - 6;
	}

	// Token: 0x06004D85 RID: 19845 RVA: 0x003ED7F8 File Offset: 0x003EC7F8
	public int ᜂ()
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
		return (int)(this.ᜂ - this.ᜁ.BaseStream.Position);
	}

	// Token: 0x06004D86 RID: 19846 RVA: 0x003ED84C File Offset: 0x003EC84C
	public void ᜃ()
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
		long position = this.ᜁ.BaseStream.Position;
		int num = this.ᜁ.ReadInt32();
		this.ᜃ = num * 2;
		this.ᜄ = (GdiWmfRecordType)this.ᜁ.ReadUInt16();
		this.ᜂ = position + (long)this.ᜃ;
	}

	// Token: 0x06004D87 RID: 19847 RVA: 0x003ED8D0 File Offset: 0x003EC8D0
	public void ᜄ()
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
		this.ᜁ.BaseStream.Position = this.ᜂ;
	}

	// Token: 0x0400382F RID: 14383
	public const int ᜀ = 6;

	// Token: 0x04003830 RID: 14384
	private readonly spr\u1B34 ᜁ;

	// Token: 0x04003831 RID: 14385
	private long ᜂ;

	// Token: 0x04003832 RID: 14386
	private int ᜃ;

	// Token: 0x04003833 RID: 14387
	private GdiWmfRecordType ᜄ;
}
