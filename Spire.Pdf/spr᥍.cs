using System;
using System.IO;

// Token: 0x020008D5 RID: 2261
internal class spr᥍
{
	// Token: 0x060045D3 RID: 17875 RVA: 0x0037D31C File Offset: 0x0037C31C
	public spr᥍(spr\u2512 A_0)
		: this(null, null, A_0, 0L)
	{
	}

	// Token: 0x060045D4 RID: 17876 RVA: 0x0037D334 File Offset: 0x0037C334
	public spr᥍(string A_0, spr\u2512 A_1)
		: this(null, A_0, A_1, 0L)
	{
	}

	// Token: 0x060045D5 RID: 17877 RVA: 0x0037D34C File Offset: 0x0037C34C
	public spr᥍(string A_0, spr\u2512 A_1, long A_2)
		: this(null, A_0, A_1, A_2)
	{
	}

	// Token: 0x060045D6 RID: 17878 RVA: 0x0037D364 File Offset: 0x0037C364
	public spr᥍(FileInfo A_0)
		: this(A_0.Name, A_0.Extension.TrimStart(new char[] { '.' }), new spr\u1D2D(A_0.FullName), 0L)
	{
	}

	// Token: 0x060045D7 RID: 17879 RVA: 0x0037D3A4 File Offset: 0x0037C3A4
	public spr᥍(string A_0, string A_1, spr\u2512 A_2)
		: this(A_0, A_1, A_2, 0L)
	{
	}

	// Token: 0x060045D8 RID: 17880 RVA: 0x0037D3BC File Offset: 0x0037C3BC
	public spr᥍(string A_0, string A_1, spr\u2512 A_2, long A_3)
	{
		this.ᜃ = A_3;
		this.ᜀ = ((A_0 != null) ? A_0.ToLower() : A_0);
		this.ᜁ = ((A_1 != null) ? A_1.ToLower() : null);
		this.ᜂ = A_2;
	}

	// Token: 0x060045D9 RID: 17881 RVA: 0x0037D40C File Offset: 0x0037C40C
	public string ᜄ()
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

	// Token: 0x060045DA RID: 17882 RVA: 0x0037D450 File Offset: 0x0037C450
	public string ᜂ()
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
		return this.ᜁ;
	}

	// Token: 0x060045DB RID: 17883 RVA: 0x0037D494 File Offset: 0x0037C494
	public spr\u2512 ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x060045DC RID: 17884 RVA: 0x0037D4D8 File Offset: 0x0037C4D8
	public long ᜃ()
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
		return this.ᜃ;
	}

	// Token: 0x04003275 RID: 12917
	private string ᜀ;

	// Token: 0x04003276 RID: 12918
	private string ᜁ;

	// Token: 0x04003277 RID: 12919
	private spr\u2512 ᜂ;

	// Token: 0x04003278 RID: 12920
	private long ᜃ;
}
