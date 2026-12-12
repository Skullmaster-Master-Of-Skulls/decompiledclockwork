using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000A39 RID: 2617
internal class sprᨒ : spr\u192B
{
	// Token: 0x060050D6 RID: 20694 RVA: 0x00411D8C File Offset: 0x00410D8C
	public sprᨒ(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 4;
		base..ctor(A_0, A_1);
		base.ᜂ(true);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue381\uf683\uf485\ue987\uf389", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue681\ue183\ue085", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf081\ue183\ue785\uec87\ue589\ue28b\ue28d\ue98f늑\uf093\uf395ﺗ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("첁삃讅", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("첁삃貅", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ﺁ\ua983讅", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ﺁ\ua983貅", num))
		};
		base.ᜀ(new sprᲚ[]
		{
			new spr\u23F5(A_0, this),
			new sprᢤ(A_0, this)
		});
	}

	// Token: 0x060050D7 RID: 20695 RVA: 0x00411EAC File Offset: 0x00410EAC
	public sprᡗ ᜀ()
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

	// Token: 0x060050D8 RID: 20696 RVA: 0x00411EF0 File Offset: 0x00410EF0
	public void ᜀ(sprᡗ A_0)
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

	// Token: 0x060050D9 RID: 20697 RVA: 0x00411F34 File Offset: 0x00410F34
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
		this.ᜀ = new sprᡗ();
		base.ᜁ();
	}

	// Token: 0x060050DA RID: 20698 RVA: 0x00411F80 File Offset: 0x00410F80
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

	// Token: 0x060050DB RID: 20699 RVA: 0x00411FC4 File Offset: 0x00410FC4
	public override void ᜀ(object A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
			{
				spr\u23F5 spr_u23F;
				this.ᜀ.ᜀ().ᜀ(spr_u23F.ᜀ());
				num = 5;
				continue;
			}
			case 2:
			{
				((spr\u23F5)base.ᜈ()[0]).ᜀ(false);
				sprᢤ sprᢤ;
				this.ᜀ.ᜀ().ᜀ(sprᢤ.ᜀ());
				num = 4;
				continue;
			}
			case 3:
			{
				if (true)
				{
				}
				spr\u23F5 spr_u23F;
				if ((spr_u23F = A_0 as spr\u23F5) != null)
				{
					num = 1;
					continue;
				}
				goto IL_00DF;
			}
			case 4:
				goto IL_00DD;
			case 5:
				goto IL_0080;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00DF;
			default:
			{
				if (false)
				{
				}
				sprᢤ sprᢤ;
				if ((sprᢤ = A_0 as sprᢤ) != null)
				{
					num = 2;
				}
				else
				{
					num = 3;
				}
				break;
			}
			}
		}
		IL_0080:
		IL_00DD:
		IL_00DF:
		base.ᜀ(A_0);
	}

	// Token: 0x04003AA5 RID: 15013
	private new sprᡗ ᜀ;
}
