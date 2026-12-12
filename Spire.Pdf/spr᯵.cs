using System;
using System.IO;

// Token: 0x0200094F RID: 2383
internal class spr\u1BF5 : sprᲾ
{
	// Token: 0x060048F6 RID: 18678 RVA: 0x003A7A44 File Offset: 0x003A6A44
	public bool ᜀ()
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

	// Token: 0x060048F7 RID: 18679 RVA: 0x003A7A88 File Offset: 0x003A6A88
	public void ᜀ(bool A_0)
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

	// Token: 0x060048F8 RID: 18680 RVA: 0x003A7ACC File Offset: 0x003A6ACC
	protected override void ᜀ(BinaryReader A_0)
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
		ushort num = A_0.ReadUInt16();
		this.ᜀ = (num & 1) == 1;
		this.ᜁ = (num & 2) == 2;
		this.ᜂ = (num & 4) == 4;
		this.ᜃ = (num & 8) == 8;
		this.ᜄ = (ushort)(num >> 4);
		A_0.ReadBytes(2);
	}

	// Token: 0x060048F9 RID: 18681 RVA: 0x003A7B50 File Offset: 0x003A6B50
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
		ushort num = (ushort)(((int)this.ᜄ << 4) | (this.ᜀ ? 1 : 0) | (this.ᜁ ? 2 : 0) | (this.ᜂ ? 4 : 0) | (this.ᜃ ? 8 : 0));
		A_0.Write(num);
		A_0.Write(0);
	}

	// Token: 0x040034CF RID: 13519
	private new bool ᜀ;

	// Token: 0x040034D0 RID: 13520
	private bool ᜁ;

	// Token: 0x040034D1 RID: 13521
	private bool ᜂ;

	// Token: 0x040034D2 RID: 13522
	private bool ᜃ;

	// Token: 0x040034D3 RID: 13523
	private ushort ᜄ;
}
