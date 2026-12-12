using System;
using Spire.Pdf.Actions;

// Token: 0x02000B62 RID: 2914
internal class spr\u216B
{
	// Token: 0x06005B8C RID: 23436 RVA: 0x00492118 File Offset: 0x00491118
	public spr\u216B()
	{
		this.ᜀ = 75;
		base..ctor();
	}

	// Token: 0x06005B8D RID: 23437 RVA: 0x00492134 File Offset: 0x00491134
	internal spr\u216B(spr\u216B A_0)
	{
		int num = 13;
		this.ᜀ = 75;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("ﮊ\uec8cﶎ\uf090ﺒ\uf094\ue396ﲘ\ue99a\uee9c", num));
		}
		this.ᜀ = A_0.ᜀ;
		this.ᜁ = A_0.ᜁ;
		this.ᜂ = A_0.ᜂ;
	}

	// Token: 0x06005B8E RID: 23438 RVA: 0x00492198 File Offset: 0x00491198
	public virtual bool ᜀ(object A_0)
	{
		spr\u216B spr_u216B;
		for (;;)
		{
			spr_u216B = A_0 as spr\u216B;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006C;
				case 1:
					num = 3;
					continue;
				case 2:
					if (spr_u216B == null)
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					num = 5;
					continue;
				case 3:
					if (this.ᜁ == spr_u216B.ᜁ)
					{
						goto IL_0064;
					}
					return false;
				case 4:
					return false;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
						if (false)
						{
						}
						if (this.ᜀ == spr_u216B.ᜀ)
						{
							num = 1;
							continue;
						}
						return false;
					}
					break;
				}
				break;
				IL_0064:
				num = 0;
			}
		}
		return false;
		IL_006C:
		return this.ᜂ == spr_u216B.ᜂ;
	}

	// Token: 0x06005B8F RID: 23439 RVA: 0x00492264 File Offset: 0x00491264
	public virtual int ᜀ()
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
		return base.GetHashCode();
	}

	// Token: 0x06005B90 RID: 23440 RVA: 0x004922A8 File Offset: 0x004912A8
	public int ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x06005B91 RID: 23441 RVA: 0x004922EC File Offset: 0x004912EC
	public void ᜁ(int A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06005B92 RID: 23442 RVA: 0x00492330 File Offset: 0x00491330
	public int ᜂ()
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

	// Token: 0x06005B93 RID: 23443 RVA: 0x00492374 File Offset: 0x00491374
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
		this.ᜁ = A_0;
	}

	// Token: 0x06005B94 RID: 23444 RVA: 0x004923B8 File Offset: 0x004913B8
	public bool ᜃ()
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

	// Token: 0x06005B95 RID: 23445 RVA: 0x004923FC File Offset: 0x004913FC
	public void ᜀ(bool A_0)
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

	// Token: 0x04003FA8 RID: 16296
	private int ᜀ;

	// Token: 0x04003FA9 RID: 16297
	private int ᜁ;

	// Token: 0x04003FAA RID: 16298
	private bool ᜂ;
}
