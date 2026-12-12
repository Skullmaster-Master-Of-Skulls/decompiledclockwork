using System;
using Spire.Pdf.General.Paper.Base;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Effects;

// Token: 0x020004EC RID: 1260
internal class spr\u1933 : spr\u237C, spr\u1945
{
	// Token: 0x060021A3 RID: 8611 RVA: 0x0019EF3C File Offset: 0x0019DF3C
	public spr\u1933(spr\u1735 A_0)
		: base(A_0)
	{
	}

	// Token: 0x060021A4 RID: 8612 RVA: 0x0019EF5C File Offset: 0x0019DF5C
	public new spr᪉ ᜀ()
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

	// Token: 0x060021A5 RID: 8613 RVA: 0x0019EFA0 File Offset: 0x0019DFA0
	public new void ᜀ(spr᪉ A_0)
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

	// Token: 0x060021A6 RID: 8614 RVA: 0x0019EFE4 File Offset: 0x0019DFE4
	public override void ᜀ(spr\u2025 A_0, FileFormat A_1, sprᲥ A_2)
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
		spr\u1945 spr_u = new spr\u22B1(this.ᜀ);
		spr_u.ᜀ(A_0, A_1, A_2);
		A_0.ᜁ().ᜀ((float)this.ᜀ().ᜀ() - 0.01f);
	}

	// Token: 0x060021A7 RID: 8615 RVA: 0x0019F054 File Offset: 0x0019E054
	public override void ᜀ(spr\u1B70 A_0, sprᲥ A_1)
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
		spr\u1945 spr_u = new spr\u22B1(this.ᜀ);
		spr_u.ᜀ(A_0, A_1);
		base.ᜀ(A_0, A_1);
	}

	// Token: 0x060021A8 RID: 8616 RVA: 0x0019F0AC File Offset: 0x0019E0AC
	DmlEffectOrder spr\u1945.ᜂ()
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
		return DmlEffectOrder.BiLevelEffect;
	}

	// Token: 0x060021A9 RID: 8617 RVA: 0x0019F0E8 File Offset: 0x0019E0E8
	protected override spr\u253E ᜀ(spr\u253E A_0, sprᲥ A_1)
	{
		spr\u2262 spr_u;
		for (;;)
		{
			int num = spr\u2109.ᜁ(255.0 * this.ᜀ().ᜀ());
			spr_u = A_0.ᜀ();
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if (spr_u.ᜃ() >= num)
					{
						num2 = 2;
						continue;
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
						num2 = 3;
						continue;
					}
					break;
				case 1:
					goto IL_00A9;
				case 2:
					num2 = 1;
					continue;
				case 3:
					goto IL_008E;
				}
				break;
			}
		}
		IL_008E:
		spr\u2262 spr_u2 = new spr\u2262(spr_u.ᜁ(), 0, 0, 0);
		goto IL_00C5;
		IL_00A9:
		spr_u2 = new spr\u2262(spr_u.ᜁ(), 255, 255, 255);
		IL_00C5:
		spr\u2262 spr_u3 = spr_u2;
		return new spr\u253E(spr_u3);
	}

	// Token: 0x04001CED RID: 7405
	private new spr᪉ ᜀ = new spr᪉();
}
