using System;
using System.IO;

// Token: 0x02000AF1 RID: 2801
internal class spr\u1AC2
{
	// Token: 0x060057AC RID: 22444 RVA: 0x004607C4 File Offset: 0x0045F7C4
	internal spr\u1AC2(int A_0, int A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x060057AD RID: 22445 RVA: 0x004607E8 File Offset: 0x0045F7E8
	internal spr\u1AC2(BinaryReader A_0)
	{
		this.ᜀ = A_0.ReadInt32();
		this.ᜁ = A_0.ReadInt32();
	}

	// Token: 0x060057AE RID: 22446 RVA: 0x00460814 File Offset: 0x0045F814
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
		A_0.Write(this.ᜀ);
		A_0.Write(this.ᜁ);
	}

	// Token: 0x04003DFF RID: 15871
	internal int ᜀ;

	// Token: 0x04003E00 RID: 15872
	internal int ᜁ;
}
