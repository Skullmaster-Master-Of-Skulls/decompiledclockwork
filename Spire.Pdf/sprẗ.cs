using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General;

// Token: 0x020003F1 RID: 1009
internal class sprẗ : PdfFileSpecificationBase
{
	// Token: 0x0600195E RID: 6494 RVA: 0x00146094 File Offset: 0x00145094
	public sprẗ(string A_0, PdfFilePathType A_1)
		: base(A_0)
	{
		this.ᜁ = A_1;
		this.FileName = A_0;
	}

	// Token: 0x0600195F RID: 6495 RVA: 0x001460C4 File Offset: 0x001450C4
	public virtual string ᜁ()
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

	// Token: 0x06001960 RID: 6496 RVA: 0x00146108 File Offset: 0x00145108
	public virtual void ᜀ(string A_0)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00C4;
			case 1:
				goto IL_00A4;
			case 2:
				goto IL_0052;
			case 4:
				if (this.ᜁ == PdfFilePathType.Relative)
				{
					num2 = 7;
					continue;
				}
				return;
			case 5:
				return;
			case 6:
				if (true)
				{
				}
				if (this.ᜁ == PdfFilePathType.Absolute)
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
						num2 = 1;
						continue;
					}
				}
				num2 = 4;
				continue;
			case 7:
				this.ᜀ = A_0;
				num2 = 5;
				continue;
			case 8:
				if (A_0.Length == 0)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 8;
			}
		}
		IL_0052:
		throw new ArgumentNullException(PdfNamedAction.b("쒁\ued83\uea85\ued87쒉\ued8b\ue38d\uf58f", num));
		IL_00A4:
		this.ᜀ = Path.GetFullPath(A_0);
		return;
		IL_00C4:
		throw new ArgumentException(PdfNamedAction.b("쒁\ued83\uea85\ued87쒉\ued8b\ue38d\uf58f늑\uf793\uf795\uf697몙\uf29b\uf19d풟芡욣쎥袧쾩솫\udead쒯쮱", num));
	}

	// Token: 0x06001961 RID: 6497 RVA: 0x00146238 File Offset: 0x00145238
	protected virtual void ᜀ()
	{
		int num = 17;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 2;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0064;
				}
				break;
			case 3:
				goto IL_0043;
			}
			if (this.ᜁ != PdfFilePathType.Relative)
			{
				num2 = 1;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0043:
		bool flag = true;
		goto IL_007F;
		IL_0064:
		if (true)
		{
		}
		if (false)
		{
		}
		flag = false;
		IL_007F:
		bool flag2 = flag;
		string text = base.FormatFileName(this.FileName, flag2);
		base.Dictionary.ᜁ(PdfNamedAction.b("\uda8e힐", num), new sprᡧ(text));
	}

	// Token: 0x0400187A RID: 6266
	private string ᜀ = string.Empty;

	// Token: 0x0400187B RID: 6267
	private PdfFilePathType ᜁ;
}
