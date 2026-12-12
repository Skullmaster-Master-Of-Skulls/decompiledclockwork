using System;
using System.Drawing;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

// Token: 0x02000780 RID: 1920
internal class sprὒ : spr᪑
{
	// Token: 0x06003A18 RID: 14872 RVA: 0x002F1108 File Offset: 0x002F0108
	public sprὒ(PointF A_0, string A_1)
	{
		this.ᜁ = A_0;
		this.ᜀ = sprὒ.ᜀ(A_1);
	}

	// Token: 0x06003A19 RID: 14873 RVA: 0x002F113C File Offset: 0x002F013C
	public PointF ᜂ()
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

	// Token: 0x06003A1A RID: 14874 RVA: 0x002F1180 File Offset: 0x002F0180
	public void ᜀ(PointF A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06003A1B RID: 14875 RVA: 0x002F11C4 File Offset: 0x002F01C4
	public string ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x06003A1C RID: 14876 RVA: 0x002F1208 File Offset: 0x002F0208
	public bool ᜀ()
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return this.ᜀ.StartsWith(PdfNamedAction.b("횈", num));
	}

	// Token: 0x06003A1D RID: 14877 RVA: 0x002F1268 File Offset: 0x002F0268
	public override void ᜀ(sprᢿ A_0)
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
		A_0.ᜀ(this);
	}

	// Token: 0x06003A1E RID: 14878 RVA: 0x002F12AC File Offset: 0x002F02AC
	internal static string ᜀ(string A_0)
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Regex regex = new Regex(PdfNamedAction.b("\ud984\uf486", num));
		return regex.Replace(A_0, PdfNamedAction.b("\uda84", num));
	}

	// Token: 0x04002AF5 RID: 10997
	private new readonly string ᜀ;

	// Token: 0x04002AF6 RID: 10998
	private PointF ᜁ = PointF.Empty;
}
