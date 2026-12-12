using System;
using System.IO;

// Token: 0x020006C8 RID: 1736
internal class spr\u23FF : sprᲾ
{
	// Token: 0x06003347 RID: 13127 RVA: 0x002A52EC File Offset: 0x002A42EC
	internal spr\u23FF()
	{
	}

	// Token: 0x06003348 RID: 13128 RVA: 0x002A5300 File Offset: 0x002A4300
	internal spr\u23FF(int A_0, int A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06003349 RID: 13129 RVA: 0x002A5324 File Offset: 0x002A4324
	internal int ᜀ()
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

	// Token: 0x0600334A RID: 13130 RVA: 0x002A5368 File Offset: 0x002A4368
	internal void ᜁ(int A_0)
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

	// Token: 0x0600334B RID: 13131 RVA: 0x002A53AC File Offset: 0x002A43AC
	internal int ᜁ()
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

	// Token: 0x0600334C RID: 13132 RVA: 0x002A53F0 File Offset: 0x002A43F0
	internal void ᜀ(int A_0)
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

	// Token: 0x0600334D RID: 13133 RVA: 0x002A5434 File Offset: 0x002A4434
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
		this.ᜁ(A_0.ReadInt32());
		this.ᜀ(A_0.ReadInt32());
	}

	// Token: 0x0600334E RID: 13134 RVA: 0x002A5488 File Offset: 0x002A4488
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
		A_0.Write(this.ᜀ());
		A_0.Write(this.ᜁ());
	}

	// Token: 0x04002841 RID: 10305
	private new int ᜀ;

	// Token: 0x04002842 RID: 10306
	private int ᜁ;
}
