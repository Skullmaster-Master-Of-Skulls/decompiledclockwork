using System;
using System.IO;

// Token: 0x020005BF RID: 1471
internal class sprṓ : sprᲾ
{
	// Token: 0x06002A8A RID: 10890 RVA: 0x002143B8 File Offset: 0x002133B8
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
		return this.ᜀ;
	}

	// Token: 0x06002A8B RID: 10891 RVA: 0x002143FC File Offset: 0x002133FC
	public void ᜀ(int A_0)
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

	// Token: 0x06002A8C RID: 10892 RVA: 0x00214440 File Offset: 0x00213440
	public byte ᜀ()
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

	// Token: 0x06002A8D RID: 10893 RVA: 0x00214484 File Offset: 0x00213484
	public void ᜀ(byte A_0)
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

	// Token: 0x06002A8E RID: 10894 RVA: 0x002144C8 File Offset: 0x002134C8
	public spr᱗[] ᜂ()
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

	// Token: 0x06002A8F RID: 10895 RVA: 0x0021450C File Offset: 0x0021350C
	public void ᜀ(spr᱗[] A_0)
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

	// Token: 0x06002A90 RID: 10896 RVA: 0x00214550 File Offset: 0x00213550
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
		this.ᜀ = A_0.ReadInt32();
		A_0.ReadBytes(8);
		this.ᜁ = A_0.ReadByte();
		this.ᜂ = A_0.ReadByte();
		this.ᜃ = A_0.ReadByte();
		this.ᜄ = new spr᱗[(int)this.ᜁ];
	}

	// Token: 0x06002A91 RID: 10897 RVA: 0x002145D4 File Offset: 0x002135D4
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
		A_0.Write(this.ᜀ);
		A_0.Write(0);
		A_0.Write(0);
		A_0.Write(this.ᜁ);
		A_0.Write(this.ᜂ);
		A_0.Write(this.ᜃ);
		A_0.Write(0);
	}

	// Token: 0x040021AB RID: 8619
	private new int ᜀ;

	// Token: 0x040021AC RID: 8620
	private byte ᜁ;

	// Token: 0x040021AD RID: 8621
	private byte ᜂ;

	// Token: 0x040021AE RID: 8622
	private byte ᜃ;

	// Token: 0x040021AF RID: 8623
	public spr᱗[] ᜄ;
}
