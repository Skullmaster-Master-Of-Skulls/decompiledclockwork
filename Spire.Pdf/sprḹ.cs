using System;
using System.Collections;
using System.IO;

// Token: 0x020008FF RID: 2303
internal class sprḹ
{
	// Token: 0x060046FB RID: 18171 RVA: 0x00387068 File Offset: 0x00386068
	public sprḹ(Stream A_0)
	{
		this.ᜁ = sprᮏ.ᜂ(A_0);
		this.ᜀ = ((IEnumerable)this.ᜁ).GetEnumerator();
	}

	// Token: 0x060046FC RID: 18172 RVA: 0x00387098 File Offset: 0x00386098
	public string ᜁ()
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
		return this.ᜀ().\u171E();
	}

	// Token: 0x060046FD RID: 18173 RVA: 0x003870E0 File Offset: 0x003860E0
	private spr\u19E3 ᜀ()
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
		return (spr\u19E3)this.ᜀ.Current;
	}

	// Token: 0x060046FE RID: 18174 RVA: 0x0038712C File Offset: 0x0038612C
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
		return this.ᜀ.MoveNext();
	}

	// Token: 0x060046FF RID: 18175 RVA: 0x00387174 File Offset: 0x00386174
	public MemoryStream ᜃ()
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
		MemoryStream memoryStream = new MemoryStream();
		this.ᜀ(memoryStream);
		memoryStream.Position = 0L;
		return memoryStream;
	}

	// Token: 0x06004700 RID: 18176 RVA: 0x003871C8 File Offset: 0x003861C8
	public void ᜀ(Stream A_0)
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
		this.ᜀ().ᜊ(A_0);
	}

	// Token: 0x040032CB RID: 13003
	private readonly IEnumerator ᜀ;

	// Token: 0x040032CC RID: 13004
	private readonly sprᮏ ᜁ;
}
