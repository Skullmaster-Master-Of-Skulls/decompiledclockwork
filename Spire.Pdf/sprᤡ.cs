using System;
using System.IO;

// Token: 0x020005BC RID: 1468
internal class spr\u1921 : sprᲾ
{
	// Token: 0x06002A72 RID: 10866 RVA: 0x00213C18 File Offset: 0x00212C18
	internal int ᜁ()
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

	// Token: 0x06002A73 RID: 10867 RVA: 0x00213C5C File Offset: 0x00212C5C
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
		this.ᜀ = A_0;
	}

	// Token: 0x06002A74 RID: 10868 RVA: 0x00213CA0 File Offset: 0x00212CA0
	internal short ᜃ()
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

	// Token: 0x06002A75 RID: 10869 RVA: 0x00213CE4 File Offset: 0x00212CE4
	internal void ᜀ(short A_0)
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

	// Token: 0x06002A76 RID: 10870 RVA: 0x00213D28 File Offset: 0x00212D28
	internal spr\u25F7 ᜀ()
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

	// Token: 0x06002A77 RID: 10871 RVA: 0x00213D6C File Offset: 0x00212D6C
	internal void ᜀ(spr\u25F7 A_0)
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

	// Token: 0x06002A78 RID: 10872 RVA: 0x00213DB0 File Offset: 0x00212DB0
	internal sprḡ ᜂ()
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

	// Token: 0x06002A79 RID: 10873 RVA: 0x00213DF4 File Offset: 0x00212DF4
	internal void ᜀ(sprḡ A_0)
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

	// Token: 0x06002A7A RID: 10874 RVA: 0x00213E38 File Offset: 0x00212E38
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
		this.ᜀ(A_0.ReadInt32());
		this.ᜀ(A_0.ReadInt16());
		this.ᜀ().ᜉ(A_0);
		A_0.ReadBytes(14);
		this.ᜂ().ᜉ(A_0);
		A_0.ReadInt16();
	}

	// Token: 0x06002A7B RID: 10875 RVA: 0x00213EB4 File Offset: 0x00212EB4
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
		A_0.Write(this.ᜁ());
		A_0.Write(this.ᜃ());
		this.ᜀ().ᜉ(A_0);
		byte[] array = new byte[14];
		A_0.Write(array);
		this.ᜂ().ᜉ(A_0);
		A_0.Write(0);
	}

	// Token: 0x040021A3 RID: 8611
	private new int ᜀ;

	// Token: 0x040021A4 RID: 8612
	private short ᜁ;

	// Token: 0x040021A5 RID: 8613
	private spr\u25F7 ᜂ = new spr\u25F7();

	// Token: 0x040021A6 RID: 8614
	private sprḡ ᜃ = new sprḡ();
}
