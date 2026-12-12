using System;
using System.IO;

// Token: 0x0200081E RID: 2078
internal class spr\u1C8E
{
	// Token: 0x06003F46 RID: 16198 RVA: 0x0032E4A4 File Offset: 0x0032D4A4
	internal spr\u1C8E()
	{
	}

	// Token: 0x06003F47 RID: 16199 RVA: 0x0032E4C4 File Offset: 0x0032D4C4
	internal void ᜀ(BinaryReader A_0)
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
		this.ᜅ = A_0.ReadUInt16();
		this.ᜄ = A_0.ReadUInt32();
		this.ᜂ = A_0.ReadUInt16();
		this.ᜃ = A_0.ReadUInt16();
		this.ᜁ = A_0.ReadUInt32();
	}

	// Token: 0x06003F48 RID: 16200 RVA: 0x0032E53C File Offset: 0x0032D53C
	internal void ᜀ(BinaryWriter A_0)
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
		A_0.Write((short)this.ᜅ);
		A_0.Write((int)this.ᜄ);
		A_0.Write((short)this.ᜂ);
		A_0.Write((short)this.ᜃ);
		A_0.Write((int)this.ᜁ);
	}

	// Token: 0x04002D73 RID: 11635
	public const int ᜀ = 14;

	// Token: 0x04002D74 RID: 11636
	internal uint ᜁ;

	// Token: 0x04002D75 RID: 11637
	internal ushort ᜂ;

	// Token: 0x04002D76 RID: 11638
	internal ushort ᜃ;

	// Token: 0x04002D77 RID: 11639
	internal uint ᜄ;

	// Token: 0x04002D78 RID: 11640
	internal ushort ᜅ = 19778;
}
