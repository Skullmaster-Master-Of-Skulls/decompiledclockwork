using System;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000742 RID: 1858
[DefaultMember("Item")]
internal class sprᮠ : spr\u24F4
{
	// Token: 0x060037B7 RID: 14263 RVA: 0x002CFB48 File Offset: 0x002CEB48
	internal override int ᜀ()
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

	// Token: 0x060037B8 RID: 14264 RVA: 0x002CFB8C File Offset: 0x002CEB8C
	internal override int ᜁ()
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
		return this.ᜀ() + this.ᜁ.Length - 1;
	}

	// Token: 0x060037B9 RID: 14265 RVA: 0x002CFBDC File Offset: 0x002CEBDC
	internal override int ᜀ(int A_0)
	{
		int num = 5;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 > this.ᜁ())
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_00A7;
			case 1:
				goto IL_00A5;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A5;
				}
				if (false)
				{
				}
				break;
			case 3:
				num2 = 0;
				continue;
			}
			if (A_0 < this.ᜀ())
			{
				break;
			}
			num2 = 3;
		}
		IL_0062:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uea82\ueb84\ue386\uec88\uf38a", num), PdfNamedAction.b("쪂\ueb84\ue386\uec88\uf38a권\ue68e\ue290뎒杖\ue296\ued98뮚\uf29c咽膠톢쒤즦캨캪莬", num));
		IL_00A5:
		goto IL_0062;
		IL_00A7:
		return this.ᜁ[A_0 - this.ᜀ()];
	}

	// Token: 0x060037BA RID: 14266 RVA: 0x002CFCA4 File Offset: 0x002CECA4
	public sprᮠ(int A_0, int[] A_1)
	{
		int num = 13;
		base..ctor();
		if (A_1 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("ﲊ\ue48c\ueb8e\ue590ﮒ\ue694", num));
		}
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x060037BB RID: 14267 RVA: 0x002CFCE8 File Offset: 0x002CECE8
	internal override void ᜀ(spr\u2077 A_0)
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
		A_0.ᜃ(new spr\u22BC(this.ᜀ()));
		spr\u2077 spr_u = new spr\u2077(this.ᜁ);
		A_0.ᜃ(spr_u);
	}

	// Token: 0x060037BC RID: 14268 RVA: 0x002CFD48 File Offset: 0x002CED48
	internal override spr\u24F4 ᜂ()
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
		sprᮠ sprᮠ = base.MemberwiseClone() as sprᮠ;
		sprᮠ.ᜁ = (int[])this.ᜁ.Clone();
		return sprᮠ;
	}

	// Token: 0x040029E0 RID: 10720
	private new int ᜀ;

	// Token: 0x040029E1 RID: 10721
	private int[] ᜁ;
}
