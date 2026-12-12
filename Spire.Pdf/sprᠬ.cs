using System;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x0200073E RID: 1854
[DefaultMember("Item")]
internal class sprᠬ : spr\u254D
{
	// Token: 0x0600379F RID: 14239 RVA: 0x002CF2F8 File Offset: 0x002CE2F8
	public override int ᜀ(int A_0)
	{
		int num = 15;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0035;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 1:
				if (A_0 >= this.ᜀ.Length)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A7;
			case 2:
				goto IL_00A5;
			}
			goto IL_0029;
			IL_0035:
			num2 = 0;
			continue;
			IL_0029:
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				goto IL_0035;
			}
			break;
		}
		IL_003F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue48c\ue18e\uf590\uf692\ued94", num), PdfNamedAction.b("\ud98c\ue78e\uf490뎒\uf694ﾖ\uf898\ue99aﲜﲞ햠욢\ud7a4螦삨\ud8aa趬솮\udeb0잲閴쒶첸쮺춼킾돀럂ꃄꏆ\ue9c8꧊듌\uefceꗐ믒냔\uf7d6뿘듚돜ꯞ쿠", num));
		IL_00A5:
		goto IL_003F;
		IL_00A7:
		return this.ᜀ[A_0];
	}

	// Token: 0x060037A0 RID: 14240 RVA: 0x002CF3B8 File Offset: 0x002CE3B8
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
		return this.ᜀ.Length;
	}

	// Token: 0x060037A1 RID: 14241 RVA: 0x002CF3FC File Offset: 0x002CE3FC
	internal sprᠬ(int[] A_0)
	{
		int num = 12;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("ﶉ\ue58b\uea8d\ue48f晴\ue793", num));
		}
		this.ᜀ = A_0;
	}

	// Token: 0x060037A2 RID: 14242 RVA: 0x002CF438 File Offset: 0x002CE438
	public override spr\u254D ᜁ()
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
		sprᠬ sprᠬ = base.MemberwiseClone() as sprᠬ;
		sprᠬ.ᜀ = (int[])this.ᜀ.Clone();
		return sprᠬ;
	}

	// Token: 0x060037A3 RID: 14243 RVA: 0x002CF498 File Offset: 0x002CE498
	internal override spr\u2077 ᜀ()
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
		return new spr\u2077(this.ᜀ);
	}

	// Token: 0x040029DA RID: 10714
	private new int[] ᜀ;
}
