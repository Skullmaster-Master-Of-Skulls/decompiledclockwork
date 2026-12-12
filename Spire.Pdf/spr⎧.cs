using System;
using System.IO;

// Token: 0x02000A09 RID: 2569
internal class spr\u23A7 : Stream
{
	// Token: 0x06004F4D RID: 20301 RVA: 0x003FFEF4 File Offset: 0x003FEEF4
	public spr\u23A7(Stream A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06004F4E RID: 20302 RVA: 0x003FFF10 File Offset: 0x003FEF10
	public long ᜆ()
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

	// Token: 0x06004F4F RID: 20303 RVA: 0x003FFF54 File Offset: 0x003FEF54
	public virtual bool ᜀ()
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
		return this.ᜀ.CanRead;
	}

	// Token: 0x06004F50 RID: 20304 RVA: 0x003FFF9C File Offset: 0x003FEF9C
	public virtual bool ᜁ()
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
		return this.ᜀ.CanSeek;
	}

	// Token: 0x06004F51 RID: 20305 RVA: 0x003FFFE4 File Offset: 0x003FEFE4
	public virtual bool ᜂ()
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
		return this.ᜀ.CanWrite;
	}

	// Token: 0x06004F52 RID: 20306 RVA: 0x0040002C File Offset: 0x003FF02C
	public virtual long ᜅ()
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
		return this.ᜀ.Length;
	}

	// Token: 0x06004F53 RID: 20307 RVA: 0x00400074 File Offset: 0x003FF074
	public virtual long ᜃ()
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
		return this.ᜀ.Position;
	}

	// Token: 0x06004F54 RID: 20308 RVA: 0x004000BC File Offset: 0x003FF0BC
	public virtual void ᜂ(long A_0)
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
		this.ᜀ.Seek(A_0, SeekOrigin.Begin);
	}

	// Token: 0x06004F55 RID: 20309 RVA: 0x00400108 File Offset: 0x003FF108
	public void ᜁ(long A_0)
	{
		for (;;)
		{
			this.ᜂ -= A_0;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜂ < 0L)
					{
						num = 1;
						continue;
					}
					goto IL_006B;
				case 1:
					goto IL_004E;
				case 2:
					((spr\u23A7)this.ᜀ).ᜁ(A_0);
					num = 4;
					continue;
				case 3:
					if (true)
					{
					}
					if (!(this.ᜀ is spr\u23A7))
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006B;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 4:
					return;
				}
				break;
				IL_006B:
				num = 3;
			}
		}
		IL_004E:
		throw new InvalidOperationException();
	}

	// Token: 0x06004F56 RID: 20310 RVA: 0x004001CC File Offset: 0x003FF1CC
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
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
		int num = this.ᜀ.Read(A_0, A_1, A_2);
		this.ᜁ += (long)num;
		return num;
	}

	// Token: 0x06004F57 RID: 20311 RVA: 0x00400228 File Offset: 0x003FF228
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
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
		this.ᜀ.Write(A_0, A_1, A_2);
		this.ᜂ += (long)A_2;
	}

	// Token: 0x06004F58 RID: 20312 RVA: 0x00400280 File Offset: 0x003FF280
	public virtual void ᜄ()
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
		this.ᜀ.Flush();
	}

	// Token: 0x06004F59 RID: 20313 RVA: 0x004002C8 File Offset: 0x003FF2C8
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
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
		return this.ᜀ.Seek(A_0, A_1);
	}

	// Token: 0x06004F5A RID: 20314 RVA: 0x00400310 File Offset: 0x003FF310
	public virtual void ᜀ(long A_0)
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
		this.ᜀ.SetLength(A_0);
	}

	// Token: 0x0400396A RID: 14698
	private readonly Stream ᜀ;

	// Token: 0x0400396B RID: 14699
	private long ᜁ;

	// Token: 0x0400396C RID: 14700
	private long ᜂ;
}
