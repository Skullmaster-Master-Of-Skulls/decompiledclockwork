using System;
using System.IO;

// Token: 0x02000A28 RID: 2600
internal class sprឆ : sprᲾ
{
	// Token: 0x06005053 RID: 20563 RVA: 0x0040D8AC File Offset: 0x0040C8AC
	internal ushort ᜅ()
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

	// Token: 0x06005054 RID: 20564 RVA: 0x0040D8F0 File Offset: 0x0040C8F0
	internal void ᜁ(ushort A_0)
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

	// Token: 0x06005055 RID: 20565 RVA: 0x0040D934 File Offset: 0x0040C934
	internal ushort ᜃ()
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

	// Token: 0x06005056 RID: 20566 RVA: 0x0040D978 File Offset: 0x0040C978
	internal ushort ᜀ()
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
		return this.ᜂ;
	}

	// Token: 0x06005057 RID: 20567 RVA: 0x0040D9BC File Offset: 0x0040C9BC
	internal void ᜀ(ushort A_0)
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

	// Token: 0x06005058 RID: 20568 RVA: 0x0040DA00 File Offset: 0x0040CA00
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

	// Token: 0x06005059 RID: 20569 RVA: 0x0040DA44 File Offset: 0x0040CA44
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
		this.ᜃ = A_0;
	}

	// Token: 0x0600505A RID: 20570 RVA: 0x0040DA88 File Offset: 0x0040CA88
	internal short ᜄ()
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

	// Token: 0x0600505B RID: 20571 RVA: 0x0040DACC File Offset: 0x0040CACC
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
		this.ᜄ = A_0;
	}

	// Token: 0x0600505C RID: 20572 RVA: 0x0040DB10 File Offset: 0x0040CB10
	internal short ᜁ()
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

	// Token: 0x0600505D RID: 20573 RVA: 0x0040DB54 File Offset: 0x0040CB54
	internal void ᜂ(short A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x0600505E RID: 20574 RVA: 0x0040DB98 File Offset: 0x0040CB98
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
		this.ᜁ(A_0.ReadUInt16());
		this.ᜁ = A_0.ReadUInt16();
		A_0.ReadUInt16();
		this.ᜀ(A_0.ReadUInt16());
		A_0.ReadUInt16();
		A_0.ReadUInt16();
		this.ᜁ(A_0.ReadInt16());
		this.ᜀ(A_0.ReadInt16());
		this.ᜂ(A_0.ReadInt16());
	}

	// Token: 0x0600505F RID: 20575 RVA: 0x0040DC30 File Offset: 0x0040CC30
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
		A_0.Write(this.ᜅ());
		A_0.Write(this.ᜃ());
		A_0.Write(1);
		A_0.Write(this.ᜀ());
		A_0.Write(15);
		A_0.Write(0);
		A_0.Write(this.ᜂ());
		A_0.Write(this.ᜄ());
		A_0.Write(this.ᜁ());
	}

	// Token: 0x040039ED RID: 14829
	private new ushort ᜀ;

	// Token: 0x040039EE RID: 14830
	private ushort ᜁ;

	// Token: 0x040039EF RID: 14831
	private ushort ᜂ;

	// Token: 0x040039F0 RID: 14832
	private short ᜃ;

	// Token: 0x040039F1 RID: 14833
	private short ᜄ;

	// Token: 0x040039F2 RID: 14834
	private short ᜅ;
}
