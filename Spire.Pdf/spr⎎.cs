using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x020008D1 RID: 2257
internal class spr\u238E : spr\u192B
{
	// Token: 0x060045C0 RID: 17856 RVA: 0x0037CC14 File Offset: 0x0037BC14
	public spr\u238E(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 6;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("힃\uf285\ue987\uf889\uf88b\uda8d\ue28f\uf391\uf793ﶕ펗ﾙ\uee9b\uf09d", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("솃\ue885\uec87\ude89ﺋ\uef8d\uf38f撚\udf93\uf395\uea97\uf499醛钝", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("솃\ue885\uec87\ude89ﺋ\uef8d\uf38f撚\udf93\uf395\uea97\uf499醛", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("솃\ue885\uec87\ude89ﺋ\uef8d\uf38f撚\udf93\uf395\uea97\uf499際", num))
		};
		base.ᜀ(new sprᲚ[]
		{
			new spr\u2354(A_0, this)
		});
	}

	// Token: 0x060045C1 RID: 17857 RVA: 0x0037CCD4 File Offset: 0x0037BCD4
	public spr\u24C7 ᜀ()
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

	// Token: 0x060045C2 RID: 17858 RVA: 0x0037CD18 File Offset: 0x0037BD18
	public void ᜀ(spr\u24C7 A_0)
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

	// Token: 0x060045C3 RID: 17859 RVA: 0x0037CD5C File Offset: 0x0037BD5C
	public override void ᜁ()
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
		this.ᜀ = new spr\u24C7();
		base.ᜁ();
	}

	// Token: 0x060045C4 RID: 17860 RVA: 0x0037CDA8 File Offset: 0x0037BDA8
	protected override void ᜀ(int A_0)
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
		base.ᜀ(A_0);
	}

	// Token: 0x060045C5 RID: 17861 RVA: 0x0037CDEC File Offset: 0x0037BDEC
	public override void ᜀ(object A_0)
	{
		int num = 1;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				spr\u2354 spr_u;
				switch (num)
				{
				case 0:
					goto IL_0090;
				case 2:
				{
					if (true)
					{
					}
					sprṎ sprṎ = new sprṎ();
					sprṎ.ᜀ(spr_u.ᜀ());
					sprṎ.ᜀ(ObjectTypeEnum.String);
					this.ᜀ().ᜀ().ᜀ(sprṎ);
					goto IL_0088;
				}
				}
				if ((spr_u = A_0 as spr\u2354) != null)
				{
					num = 2;
					continue;
				}
				goto IL_0092;
			}
			}
			IL_0088:
			num = 0;
		}
		IL_0090:
		IL_0092:
		base.ᜀ(A_0);
	}

	// Token: 0x04003270 RID: 12912
	private new spr\u24C7 ᜀ;
}
