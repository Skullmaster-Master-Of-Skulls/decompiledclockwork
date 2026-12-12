using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000404 RID: 1028
internal class spr\u23C2 : sprᲾ
{
	// Token: 0x06001A18 RID: 6680 RVA: 0x0014DE88 File Offset: 0x0014CE88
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

	// Token: 0x06001A19 RID: 6681 RVA: 0x0014DECC File Offset: 0x0014CECC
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

	// Token: 0x06001A1A RID: 6682 RVA: 0x0014DF10 File Offset: 0x0014CF10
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

	// Token: 0x06001A1B RID: 6683 RVA: 0x0014DF54 File Offset: 0x0014CF54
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

	// Token: 0x06001A1C RID: 6684 RVA: 0x0014DF98 File Offset: 0x0014CF98
	public spr\u23C2()
	{
		this.ᜁ = new spr\u221C();
	}

	// Token: 0x06001A1D RID: 6685 RVA: 0x0014DFB8 File Offset: 0x0014CFB8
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
		spr_u1A8A.ᜁ(61730);
		return spr_u1A8A;
	}

	// Token: 0x06001A1E RID: 6686 RVA: 0x0014E00C File Offset: 0x0014D00C
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 14;
		if (!spr\u1A8A.ᜀ(spr\u23C2.ᜀ(), A_0))
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				throw new Exception(PdfNamedAction.b("ꮋ속\uf68f\uf491ﶓ\uf595ﶗ\udb99\uee9b\uea9d\ue69f\ueda1\uf4a3\uf2a5辧誩\udfab\udaad슯잱ힳ습춷좹\ud9bb麽\ua9bf뇁\ue4c3\ua8c5Ꟈ뻉\ueccb룍뇏뻑뷓닕", num));
			}
		}
		this.ᜁ().ᜉ(A_0);
		this.ᜀ(new spr\u23B9((int)this.ᜁ().ᜁ(), (int)this.ᜁ().ᜃ()));
		this.ᜂ().ᜉ(A_0);
	}

	// Token: 0x06001A1F RID: 6687 RVA: 0x0014E0B0 File Offset: 0x0014D0B0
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
		this.ᜀ(spr\u23C2.ᜀ().ᜁ());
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

	// Token: 0x0400189C RID: 6300
	private new spr\u23B9 ᜀ;

	// Token: 0x0400189D RID: 6301
	private spr\u221C ᜁ;
}
