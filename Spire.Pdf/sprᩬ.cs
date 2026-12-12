using System;
using System.IO;

// Token: 0x02000999 RID: 2457
internal class spr\u1A6C : sprᣒ
{
	// Token: 0x06004B8E RID: 19342 RVA: 0x003C3D40 File Offset: 0x003C2D40
	public spr\u1A6C(string A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06004B8F RID: 19343 RVA: 0x003C3D5C File Offset: 0x003C2D5C
	public string ᜃ()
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

	// Token: 0x06004B90 RID: 19344 RVA: 0x003C3DA0 File Offset: 0x003C2DA0
	public override Stream ᜁ()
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
		return File.OpenRead(this.ᜃ());
	}

	// Token: 0x06004B91 RID: 19345 RVA: 0x003C3DE8 File Offset: 0x003C2DE8
	public override int ᜂ()
	{
		if (!this.ᜀ())
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				return 0;
			}
		}
		FileInfo fileInfo = new FileInfo(this.ᜃ());
		return (int)fileInfo.Length;
	}

	// Token: 0x06004B92 RID: 19346 RVA: 0x003C3E44 File Offset: 0x003C2E44
	public override bool ᜀ()
	{
		if (this.ᜃ() == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				return false;
			}
		}
		return File.Exists(this.ᜃ());
	}

	// Token: 0x040035E5 RID: 13797
	private new readonly string ᜀ;
}
