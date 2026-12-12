using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x02000B17 RID: 2839
internal class spr\u1BA4 : sprត
{
	// Token: 0x060058EF RID: 22767 RVA: 0x00478D74 File Offset: 0x00477D74
	internal spr\u1BA4(spr\u1758 A_0, bool A_1, bool A_2, bool A_3, spr\u244F A_4)
	{
		this.ᜁ = A_0;
		this.ᜂ = A_1;
		this.ᜄ = A_2;
		this.ᜃ = A_4;
		this.ᜃ.ᜀ(FormatAttributeEnum.ZId, this.ᜁ.ᜄ());
		this.ᜀ = A_3;
	}

	// Token: 0x060058F0 RID: 22768 RVA: 0x00478DCC File Offset: 0x00477DCC
	internal override void ᜀ(sprᢢ A_0)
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
		A_0.ᜀ(new PointF(this.ᜁ.ᜆ().Left, this.ᜁ.ᜆ().Top), this.ᜁ.ᜆ().Size, this.ᜁ.ᜇ(), this.ᜂ, this.ᜄ, this.ᜀ, this.ᜃ);
	}

	// Token: 0x04003E92 RID: 16018
	private new readonly bool ᜀ;

	// Token: 0x04003E93 RID: 16019
	private readonly spr\u1758 ᜁ;

	// Token: 0x04003E94 RID: 16020
	private readonly bool ᜂ;

	// Token: 0x04003E95 RID: 16021
	private new readonly spr\u244F ᜃ;

	// Token: 0x04003E96 RID: 16022
	private readonly bool ᜄ;
}
