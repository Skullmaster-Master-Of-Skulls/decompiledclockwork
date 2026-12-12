using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x02000499 RID: 1177
internal abstract class sprᯊ
{
	// Token: 0x06001FEB RID: 8171 RVA: 0x001923E8 File Offset: 0x001913E8
	internal sprᯊ(sprᯊ A_0, sprḎ A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06001FEC RID: 8172 RVA: 0x0019240C File Offset: 0x0019140C
	internal static void ᜀ(sprἂ A_0, sprḎ A_1)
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
		A_1.ᜀ(A_0.ᜦ().ᜂ(new PointF(A_0.ᜆ().Right, A_0.ᜆ().Bottom)).Y);
	}

	// Token: 0x06001FED RID: 8173 RVA: 0x00192484 File Offset: 0x00191484
	internal virtual bool ᜀ(sprἂ A_0)
	{
		bool flag;
		for (;;)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				flag = false;
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜀ != null)
					{
						num = 2;
						continue;
					}
					return flag;
				case 1:
					return flag;
				case 2:
					flag = this.ᜀ.ᜀ(A_0);
					num = 1;
					continue;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x06001FEE RID: 8174 RVA: 0x00192508 File Offset: 0x00191508
	internal static sprត ᜀ()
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
		spr\u1AD0 spr_u1AD = new spr\u1AD0(new spr\u244F());
		spr\u244F spr_u244F = new spr\u244F();
		spr_u244F.ᜀ(FormatAttributeEnum.FontSize, 1f);
		spr_u1AD.ᜀ(new spr\u2406("", SuperscriptStateEnum.Regular, spr_u244F, 0));
		return spr_u1AD;
	}

	// Token: 0x04001B71 RID: 7025
	protected readonly sprᯊ ᜀ;

	// Token: 0x04001B72 RID: 7026
	protected readonly sprḎ ᜁ;
}
