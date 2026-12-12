using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x0200096D RID: 2413
internal class spr\u25CF
{
	// Token: 0x06004A12 RID: 18962 RVA: 0x003B7284 File Offset: 0x003B6284
	public spr\u25CF(sprὯ A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06004A13 RID: 18963 RVA: 0x003B72A0 File Offset: 0x003B62A0
	public GdiEmfRecordType ᜃ()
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

	// Token: 0x06004A14 RID: 18964 RVA: 0x003B72E4 File Offset: 0x003B62E4
	public long ᜂ()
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

	// Token: 0x06004A15 RID: 18965 RVA: 0x003B7328 File Offset: 0x003B6328
	public void ᜁ()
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
		long position = this.ᜀ.BaseStream.Position;
		this.ᜃ = (GdiEmfRecordType)this.ᜀ.ReadInt32();
		this.ᜂ = (long)((ulong)this.ᜀ.ReadUInt32());
		this.ᜁ = position + this.ᜂ;
	}

	// Token: 0x06004A16 RID: 18966 RVA: 0x003B73A8 File Offset: 0x003B63A8
	public void ᜀ()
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
		this.ᜀ.BaseStream.Position = this.ᜁ;
	}

	// Token: 0x0400355B RID: 13659
	private readonly sprὯ ᜀ;

	// Token: 0x0400355C RID: 13660
	private long ᜁ;

	// Token: 0x0400355D RID: 13661
	private long ᜂ;

	// Token: 0x0400355E RID: 13662
	private GdiEmfRecordType ᜃ;
}
