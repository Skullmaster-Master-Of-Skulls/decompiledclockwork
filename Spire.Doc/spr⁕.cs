using System;
using System.Drawing;
using Spire.CompoundFile.Doc;

// Token: 0x02000218 RID: 536
internal class spr\u2055
{
	// Token: 0x06001932 RID: 6450 RVA: 0x00189B94 File Offset: 0x00188B94
	internal spr\u2055()
		: this(Point.Empty)
	{
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x00189BAC File Offset: 0x00188BAC
	internal spr\u2055(int A_0, int A_1)
		: this(new Point(A_0, A_1))
	{
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x00189BC8 File Offset: 0x00188BC8
	internal spr\u2055(Point A_0)
		: this(new sprṚ(A_0.X, false), new sprṚ(A_0.Y, false))
	{
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x00189BF8 File Offset: 0x00188BF8
	internal spr\u2055(sprṚ A_0, sprṚ A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x00189C1C File Offset: 0x00188C1C
	internal sprṚ ᜂ()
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

	// Token: 0x06001937 RID: 6455 RVA: 0x00189C60 File Offset: 0x00188C60
	internal sprṚ ᜁ()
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

	// Token: 0x06001938 RID: 6456 RVA: 0x00189CA4 File Offset: 0x00188CA4
	public virtual string ᜀ()
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return string.Format(ClipboardData.b("㕬啮\u0a70䍲ࡴ孶奸≺䝼Ѿ낀ﺂ", num), this.ᜂ().ToString(), this.ᜁ().ToString());
	}

	// Token: 0x04001CEA RID: 7402
	private readonly sprṚ ᜀ;

	// Token: 0x04001CEB RID: 7403
	private readonly sprṚ ᜁ;
}
