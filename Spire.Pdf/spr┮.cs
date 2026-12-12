using System;
using System.Drawing;

// Token: 0x020006F3 RID: 1779
internal class spr\u252E
{
	// Token: 0x0600344D RID: 13389 RVA: 0x002AE528 File Offset: 0x002AD528
	public spr\u252E(RectangleF A_0, string A_1)
	{
		this.ᜀ = A_0;
		if (spr\u1A74.ᜇ(A_1))
		{
			this.ᜁ = true;
			this.ᜂ = sprὒ.ᜀ(A_1.Substring(1));
			return;
		}
		this.ᜁ = false;
		this.ᜂ = A_1;
	}

	// Token: 0x0600344E RID: 13390 RVA: 0x002AE580 File Offset: 0x002AD580
	public RectangleF ᜁ()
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

	// Token: 0x0600344F RID: 13391 RVA: 0x002AE5C4 File Offset: 0x002AD5C4
	public bool ᜀ()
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

	// Token: 0x06003450 RID: 13392 RVA: 0x002AE608 File Offset: 0x002AD608
	public string ᜂ()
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

	// Token: 0x0400289E RID: 10398
	private readonly RectangleF ᜀ = RectangleF.Empty;

	// Token: 0x0400289F RID: 10399
	private readonly bool ᜁ;

	// Token: 0x040028A0 RID: 10400
	private readonly string ᜂ;
}
