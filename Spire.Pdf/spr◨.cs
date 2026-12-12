using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020009C3 RID: 2499
internal class spr\u25E8 : sprᲾ
{
	// Token: 0x06004D01 RID: 19713 RVA: 0x003E9708 File Offset: 0x003E8708
	internal spr\u23B9 ᜂ()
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

	// Token: 0x06004D02 RID: 19714 RVA: 0x003E974C File Offset: 0x003E874C
	internal void ᜀ(spr\u23B9 A_0)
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

	// Token: 0x06004D03 RID: 19715 RVA: 0x003E9790 File Offset: 0x003E8790
	internal spr\u221C ᜁ()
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

	// Token: 0x06004D04 RID: 19716 RVA: 0x003E97D4 File Offset: 0x003E87D4
	internal void ᜀ(spr\u221C A_0)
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

	// Token: 0x06004D05 RID: 19717 RVA: 0x003E9818 File Offset: 0x003E8818
	public static spr\u1A8A ᜀ()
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
		spr\u1A8A spr_u1A8A = new spr\u1A8A();
		spr_u1A8A.ᜃ(3);
		spr_u1A8A.ᜁ(61451);
		return spr_u1A8A;
	}

	// Token: 0x06004D06 RID: 19718 RVA: 0x003E986C File Offset: 0x003E886C
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 1;
		if (spr\u1A8A.ᜀ(spr\u25E8.ᜀ(), A_0))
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
				this.ᜁ().ᜉ(A_0);
				this.ᜀ(new spr\u23B9((int)this.ᜁ().ᜁ(), (int)this.ᜁ().ᜃ()));
				this.ᜂ().ᜉ(A_0);
				return;
			}
		}
		if (true)
		{
		}
		throw new Exception(PdfNamedAction.b("塾캀\ue582\ue384\uee86\uea88\uee8a첌ﶎ\ue590햒\uda94잖춘벚붜\uec9e햠톢키쒦\udda8\udeaa\udfac쪮醰\udab2운鞶ힸ풺즼龾럀ꋂ꧄껆귈", num));
	}

	// Token: 0x06004D07 RID: 19719 RVA: 0x003E9910 File Offset: 0x003E8910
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
		this.ᜀ(spr\u25E8.ᜀ().ᜁ());
		this.ᜁ().ᜀ((short)this.ᜂ().ᜀ().Count);
		long position = A_0.BaseStream.Position;
		this.ᜁ().ᜉ(A_0);
		this.ᜂ().ᜉ(A_0);
		long position2 = A_0.BaseStream.Position;
		A_0.BaseStream.Position = position;
		this.ᜁ().ᜀ(position2 - position - 8L);
		this.ᜁ().ᜉ(A_0);
		A_0.BaseStream.Position = position2;
	}

	// Token: 0x040037F9 RID: 14329
	private new spr\u23B9 ᜀ;

	// Token: 0x040037FA RID: 14330
	private spr\u221C ᜁ = new spr\u221C();
}
