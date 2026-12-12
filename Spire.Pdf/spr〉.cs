using System;
using System.Drawing;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.HtmlToPdf;

// Token: 0x02000469 RID: 1129
internal abstract class spr\u232A
{
	// Token: 0x06001D00 RID: 7424 RVA: 0x0016229C File Offset: 0x0016129C
	public spr\u232A(PdfLayoutWidget A_0)
	{
		int num = 5;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf482\uec84\ue386\uee88\uee8a歷", num));
		}
		this.ᜀ = A_0;
	}

	// Token: 0x06001D01 RID: 7425 RVA: 0x001622D8 File Offset: 0x001612D8
	public PdfLayoutWidget ᜂ()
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

	// Token: 0x06001D02 RID: 7426 RVA: 0x0016231C File Offset: 0x0016131C
	public PdfLayoutResult ᜃ(PdfLayoutParams A_0)
	{
		int num = 11;
		if (A_0 == null)
		{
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
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("麗\uea8aﾌ\uee8eﲐ", num));
		}
		return this.ᜀ(A_0);
	}

	// Token: 0x06001D03 RID: 7427 RVA: 0x00162380 File Offset: 0x00161380
	public PdfLayoutResult ᜁ(HtmlToPdfLayoutParams A_0)
	{
		int num = 7;
		if (A_0 == null)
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
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue686ﮈ\uea8a\ue08c", num));
		}
		return this.ᜀ(A_0);
	}

	// Token: 0x06001D04 RID: 7428 RVA: 0x001623E4 File Offset: 0x001613E4
	public PdfNewPage ᜀ(PdfPageBase A_0)
	{
		int num = 4;
		int num2 = 1;
		for (;;)
		{
			PdfSection section;
			PdfNewPage pdfNewPage;
			switch (num2)
			{
			case 0:
				goto IL_0058;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0084;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				pdfNewPage = section.ᜃ();
				num2 = 4;
				continue;
			case 3:
				return pdfNewPage;
			case 4:
				return pdfNewPage;
			case 5:
				goto IL_0084;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			section = A_0.Section;
			pdfNewPage = null;
			int num3 = section.ᜀ(A_0);
			num2 = 5;
			continue;
			IL_0084:
			if (num3 == section.Count - 1)
			{
				num2 = 2;
			}
			else
			{
				if (true)
				{
				}
				pdfNewPage = section[num3 + 1];
				num2 = 3;
			}
		}
		IL_0058:
		throw new ArgumentNullException(PdfNamedAction.b("\ue181\uf183\uf485慎\uef89\ue28b揄삏\uf391\uf393\uf395", num));
	}

	// Token: 0x06001D05 RID: 7429
	protected abstract PdfLayoutResult ᜀ(PdfLayoutParams A_0);

	// Token: 0x06001D06 RID: 7430 RVA: 0x001624C8 File Offset: 0x001614C8
	protected virtual PdfLayoutResult ᜀ(HtmlToPdfLayoutParams A_0)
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
		return null;
	}

	// Token: 0x06001D07 RID: 7431 RVA: 0x00162504 File Offset: 0x00161504
	protected RectangleF ᜂ(PdfLayoutParams A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			RectangleF bounds;
			for (;;)
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (!A_0.Format.UsePaginateBounds)
						{
							num2 = 2;
							continue;
						}
						num2 = 5;
						continue;
					case 2:
						bounds = A_0.Bounds;
						num2 = 4;
						continue;
					case 3:
						goto IL_004D;
					case 4:
						goto IL_006A;
					case 5:
						goto IL_0109;
					}
					if (A_0 == null)
					{
						num2 = 3;
					}
					else
					{
						num2 = 1;
					}
				}
				IL_006A:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0080;
				}
			}
			IL_004D:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf483\ue785慎\ueb89\ue18b", num));
			IL_0080:
			if (false)
			{
			}
			return new RectangleF(bounds.X, 0f, A_0.Bounds.Width, A_0.Bounds.Height);
			IL_0109:
			return A_0.Format.PaginateBounds;
		}
		}
	}

	// Token: 0x04001982 RID: 6530
	private PdfLayoutWidget ᜀ;
}
