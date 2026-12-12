using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General;

// Token: 0x020003D8 RID: 984
internal class spr\u238C : PdfFileSpecificationBase
{
	// Token: 0x06001759 RID: 5977 RVA: 0x00119370 File Offset: 0x00118370
	public spr\u238C(string A_0)
		: base(A_0)
	{
	}

	// Token: 0x0600175A RID: 5978 RVA: 0x00119390 File Offset: 0x00118390
	public virtual string ᜂ()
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

	// Token: 0x0600175B RID: 5979 RVA: 0x001193D4 File Offset: 0x001183D4
	public virtual void ᜀ(string A_0)
	{
		int num = 12;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.Length == 0)
				{
					num2 = 6;
					continue;
				}
				if (true)
				{
				}
				num2 = 5;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C6;
				default:
					if (false)
					{
					}
					this.ᜀ = A_0;
					num2 = 3;
					continue;
				}
				break;
			case 3:
				goto IL_00C6;
			case 4:
				goto IL_0043;
			case 5:
				if (this.ᜀ != A_0)
				{
					num2 = 2;
					continue;
				}
				return;
			case 6:
				goto IL_00F3;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0043:
		throw new ArgumentNullException(PdfNamedAction.b("첉\ue58b\ue28d\uf58f\udc91\uf593ﮕﶗ", num));
		IL_00C6:
		return;
		IL_00F3:
		throw new ArgumentException(PdfNamedAction.b("첉\ue58b\ue28d\uf58f\udc91\uf593ﮕﶗ몙ﾛﾝ캟芡쪣즥\udca7誩캫쮭邯ힱ\ud9b3욵첷쎹", num));
	}

	// Token: 0x0600175C RID: 5980 RVA: 0x001194D8 File Offset: 0x001184D8
	protected virtual void ᜁ()
	{
		int num = 5;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		base.Initialize();
		base.Dictionary.ᜁ(PdfNamedAction.b("얂횄", num), new spr\u2017(PdfNamedAction.b("횂힄쮆", num)));
	}

	// Token: 0x0600175D RID: 5981 RVA: 0x00119550 File Offset: 0x00118550
	protected virtual void ᜀ()
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		base.Dictionary.ᜁ(PdfNamedAction.b("㡽", num), new sprᡧ(this.FileName));
	}

	// Token: 0x04001776 RID: 6006
	private string ᜀ = string.Empty;
}
