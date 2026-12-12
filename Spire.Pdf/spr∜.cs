using System;
using System.IO;

// Token: 0x02000761 RID: 1889
internal class spr\u221C : sprᲾ
{
	// Token: 0x0600391C RID: 14620 RVA: 0x002E7024 File Offset: 0x002E6024
	internal short ᜃ()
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

	// Token: 0x0600391D RID: 14621 RVA: 0x002E7068 File Offset: 0x002E6068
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
		this.ᜀ = A_0;
	}

	// Token: 0x0600391E RID: 14622 RVA: 0x002E70AC File Offset: 0x002E60AC
	internal long ᜁ()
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

	// Token: 0x0600391F RID: 14623 RVA: 0x002E70F0 File Offset: 0x002E60F0
	internal void ᜀ(long A_0)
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

	// Token: 0x06003920 RID: 14624 RVA: 0x002E7134 File Offset: 0x002E6134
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
		return this.ᜂ;
	}

	// Token: 0x06003921 RID: 14625 RVA: 0x002E7178 File Offset: 0x002E6178
	internal void ᜀ(int A_0)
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

	// Token: 0x06003922 RID: 14626 RVA: 0x002E71BC File Offset: 0x002E61BC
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

	// Token: 0x06003923 RID: 14627 RVA: 0x002E7200 File Offset: 0x002E6200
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

	// Token: 0x06003924 RID: 14628 RVA: 0x002E7244 File Offset: 0x002E6244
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
		long num = sprῖ.ᜂ(A_0);
		this.ᜁ((short)(num & 15L));
		this.ᜀ((short)((num >> 4) & 4095L));
		this.ᜀ((int)(num >> 16));
		this.ᜀ(sprῖ.ᜂ(A_0));
	}

	// Token: 0x06003925 RID: 14629 RVA: 0x002E72BC File Offset: 0x002E62BC
	protected override void ᜀ(BinaryWriter A_0)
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
		long num = (long)((this.ᜀ() << 16) | ((int)this.ᜃ() << 4) | (int)this.ᜂ());
		sprῖ.ᜀ(A_0, num);
		sprῖ.ᜀ(A_0, this.ᜁ());
	}

	// Token: 0x04002A95 RID: 10901
	private new short ᜀ;

	// Token: 0x04002A96 RID: 10902
	private long ᜁ;

	// Token: 0x04002A97 RID: 10903
	private int ᜂ;

	// Token: 0x04002A98 RID: 10904
	private short ᜃ;
}
