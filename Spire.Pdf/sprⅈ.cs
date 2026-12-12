using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

// Token: 0x02000A92 RID: 2706
internal class sprⅈ
{
	// Token: 0x060054C6 RID: 21702 RVA: 0x00447248 File Offset: 0x00446248
	public string ᜃ()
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

	// Token: 0x060054C7 RID: 21703 RVA: 0x0044728C File Offset: 0x0044628C
	public void ᜀ(string A_0)
	{
		int num = 0;
		for (;;)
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
				switch (num)
				{
				case 1:
					this.ᜁ = A_0;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
			IL_0040:
			if (this.ᜁ != A_0)
			{
				num = 1;
				continue;
			}
			break;
			goto IL_0040;
		}
	}

	// Token: 0x060054C8 RID: 21704 RVA: 0x0044730C File Offset: 0x0044630C
	public float ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x060054C9 RID: 21705 RVA: 0x00447350 File Offset: 0x00446350
	public void ᜀ(float A_0)
	{
		int num = 0;
		for (;;)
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
				switch (num)
				{
				case 1:
					return;
				case 2:
					this.ᜂ = A_0;
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			IL_0038:
			if (this.ᜂ != A_0)
			{
				num = 2;
				continue;
			}
			break;
			goto IL_0038;
		}
	}

	// Token: 0x060054CA RID: 21706 RVA: 0x004473CC File Offset: 0x004463CC
	public PdfRGBColor ᜂ()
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

	// Token: 0x060054CB RID: 21707 RVA: 0x00447410 File Offset: 0x00446410
	public void ᜀ(PdfRGBColor A_0)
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
				if (true)
				{
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					return;
				case 2:
					this.ᜀ = A_0;
					num = 0;
					continue;
				}
				break;
			}
			IL_0040:
			if (this.ᜀ != A_0)
			{
				num = 2;
				continue;
			}
			break;
			goto IL_0040;
		}
	}

	// Token: 0x060054CC RID: 21708 RVA: 0x00447490 File Offset: 0x00446490
	public virtual string ᜀ()
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(PdfNamedAction.b("ꖉ", num));
		stringBuilder.Append(this.ᜃ());
		stringBuilder.Append(PdfNamedAction.b("ꪉ", num));
		stringBuilder.Append(this.ᜂ.ToString());
		stringBuilder.Append(PdfNamedAction.b("ꪉ", num));
		stringBuilder.Append(PdfNamedAction.b("\ude89\uea8b", num));
		stringBuilder.Append(PdfNamedAction.b("ꪉ", num));
		stringBuilder.Append(this.ᜀ.ᜁ(PdfColorSpace.RGB, false));
		return stringBuilder.ToString();
	}

	// Token: 0x04003CCF RID: 15567
	private PdfRGBColor ᜀ = new PdfRGBColor(0, 0, 0);

	// Token: 0x04003CD0 RID: 15568
	private string ᜁ = string.Empty;

	// Token: 0x04003CD1 RID: 15569
	private float ᜂ;
}
