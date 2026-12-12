using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.ComplexTypes;

// Token: 0x0200071A RID: 1818
internal abstract class sprᡯ : IComparable
{
	// Token: 0x0600353D RID: 13629 RVA: 0x002B5470 File Offset: 0x002B4470
	internal sprᡯ(int A_0, DmlChartValueType A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x0600353E RID: 13630 RVA: 0x002B5494 File Offset: 0x002B4494
	internal int ᜉ()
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

	// Token: 0x0600353F RID: 13631 RVA: 0x002B54D8 File Offset: 0x002B44D8
	internal DmlChartValueType ᜈ()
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

	// Token: 0x06003540 RID: 13632
	internal abstract string ᜁ();

	// Token: 0x06003541 RID: 13633
	internal abstract float ᜀ();

	// Token: 0x06003542 RID: 13634
	internal abstract bool ᜂ();

	// Token: 0x06003543 RID: 13635 RVA: 0x002B551C File Offset: 0x002B451C
	public int ᜀ(object A_0)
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
		return this.ᜀ().CompareTo(((sprᡯ)A_0).ᜀ());
	}

	// Token: 0x06003544 RID: 13636 RVA: 0x002B5570 File Offset: 0x002B4570
	internal sprᨏ ᜀ(float A_0, sprᣙ A_1, spr\u2494 A_2, sprᝨ A_3)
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
		sprỢ sprỢ = spr\u1806.ᜀ(this.ᜃ());
		return sprᨏ.ᜀ(sprỢ, A_1, A_2, A_3.ᜃ().ᜑ().ᜀ(), A_0, A_3, A_3.ᜃ().ᜊ(), false);
	}

	// Token: 0x06003545 RID: 13637 RVA: 0x002B55E0 File Offset: 0x002B45E0
	protected virtual string[] ᜃ()
	{
		for (;;)
		{
			int num = this.ᜁ().IndexOf(' ');
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 5;
					continue;
				case 1:
					goto IL_00AF;
				case 2:
					if (num < 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0048;
				case 3:
					goto IL_0048;
				case 4:
					if (num < 22)
					{
						num2 = 1;
						continue;
					}
					goto IL_00CB;
				case 5:
					if (this.ᜁ().Length <= 22)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					goto IL_00CB;
				}
				break;
				IL_00AF:
				num2 = 2;
				continue;
				IL_0048:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AF;
				default:
					goto IL_005E;
				}
			}
		}
		IL_005E:
		if (false)
		{
		}
		return new string[] { this.ᜁ() };
		IL_00CB:
		return new string[] { spr\u1806.ᜀ(this) };
	}

	// Token: 0x06003546 RID: 13638 RVA: 0x002B56CC File Offset: 0x002B46CC
	internal sprᡯ ᜇ()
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
		return (sprᡯ)base.MemberwiseClone();
	}

	// Token: 0x040028EF RID: 10479
	private readonly int ᜀ;

	// Token: 0x040028F0 RID: 10480
	private readonly DmlChartValueType ᜁ;
}
