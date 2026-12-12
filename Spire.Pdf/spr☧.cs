using System;
using System.IO;

// Token: 0x020006C5 RID: 1733
internal class spr\u2627 : sprᲾ
{
	// Token: 0x0600332D RID: 13101 RVA: 0x002A4790 File Offset: 0x002A3790
	public short ᜀ()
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

	// Token: 0x0600332E RID: 13102 RVA: 0x002A47D4 File Offset: 0x002A37D4
	public void ᜁ(short A_0)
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

	// Token: 0x0600332F RID: 13103 RVA: 0x002A4818 File Offset: 0x002A3818
	public bool ᜂ()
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

	// Token: 0x06003330 RID: 13104 RVA: 0x002A485C File Offset: 0x002A385C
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
		this.ᜁ = A_0;
	}

	// Token: 0x06003331 RID: 13105 RVA: 0x002A48A0 File Offset: 0x002A38A0
	public uint ᜁ()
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

	// Token: 0x06003332 RID: 13106 RVA: 0x002A48E4 File Offset: 0x002A38E4
	public void ᜀ(uint A_0)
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

	// Token: 0x06003333 RID: 13107 RVA: 0x002A4928 File Offset: 0x002A3928
	public short ᜃ()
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

	// Token: 0x06003334 RID: 13108 RVA: 0x002A496C File Offset: 0x002A396C
	public void ᜀ(short A_0)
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

	// Token: 0x06003335 RID: 13109 RVA: 0x002A49B0 File Offset: 0x002A39B0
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
		this.ᜀ = (short)(num & 4095);
		this.ᜁ = ((num >> 12) & 1) == 1;
		this.ᜂ = A_0.ReadUInt32();
		num = A_0.ReadUInt16();
		this.ᜃ = (short)(num >> 4);
	}

	// Token: 0x06003336 RID: 13110 RVA: 0x002A4A2C File Offset: 0x002A3A2C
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
		ushort num = (ushort)(this.ᜀ | (this.ᜁ ? 4096 : 0));
		A_0.Write(num);
		A_0.Write(this.ᜂ);
		A_0.Write((ushort)(this.ᜃ << 4));
	}

	// Token: 0x0400283C RID: 10300
	private new short ᜀ;

	// Token: 0x0400283D RID: 10301
	private bool ᜁ;

	// Token: 0x0400283E RID: 10302
	private uint ᜂ;

	// Token: 0x0400283F RID: 10303
	private short ᜃ;
}
