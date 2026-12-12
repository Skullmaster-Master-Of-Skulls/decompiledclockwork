using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Core;

// Token: 0x020004D4 RID: 1236
internal abstract class spr\u18A9
{
	// Token: 0x06002143 RID: 8515 RVA: 0x0019D338 File Offset: 0x0019C338
	protected spr\u18A9(spr\u2002 A_0, sprᤔ A_1)
	{
		this.ᜀ = A_1;
		this.ᜁ = A_0;
	}

	// Token: 0x06002144 RID: 8516 RVA: 0x0019D35C File Offset: 0x0019C35C
	public spr\u2002 ᜁ()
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

	// Token: 0x06002145 RID: 8517 RVA: 0x0019D3A0 File Offset: 0x0019C3A0
	public static spr\u18A9 ᜀ(byte[] A_0, sprᤔ A_1)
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
		return spr\u18A9.ᜀ(new spr\u2002(A_0), A_1);
	}

	// Token: 0x06002146 RID: 8518 RVA: 0x0019D3E8 File Offset: 0x0019C3E8
	public static spr\u18A9 ᜀ(spr\u2002 A_0, sprᤔ A_1)
	{
		int num = 9;
		for (;;)
		{
			MfMetafileType mfMetafileType = A_0.ᜄ();
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					goto IL_0086;
				case 2:
					switch (mfMetafileType)
					{
					case MfMetafileType.Wmf:
					case MfMetafileType.WmfPlaceable:
						goto IL_00A2;
					case MfMetafileType.EmfOnly:
						goto IL_009A;
					case MfMetafileType.EmfPlusOnly:
						goto IL_005A;
					case MfMetafileType.EmfPlusDual:
						goto IL_0052;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0052:
		return new spr\u214A(A_0, A_1);
		IL_005A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0086:
			if (true)
			{
			}
			throw new InvalidOperationException(PdfNamedAction.b("튆\ue788\ue08a\ue38c\ue08e\ue690ﶒ떔殺ﲘ\uef9aﲜ咽좠쾢삤螦\udda8튪\uddac쪮龰", num));
		default:
			if (false)
			{
			}
			return new sprΈ(A_0, A_1);
		}
		IL_009A:
		return new spr\u17FC(A_0, A_1);
		IL_00A2:
		return new spr\u2167(A_0, A_1);
	}

	// Token: 0x06002147 RID: 8519 RVA: 0x0019D4B4 File Offset: 0x0019C4B4
	public virtual spr\u24A6 ᜁ(SizeF A_0, sprᝈ A_1)
	{
		int num = 2;
		spr\u24A6 spr_u24A;
		for (;;)
		{
			switch (num)
			{
			case 0:
				spr_u24A = this.ᜀ(A_0, A_1);
				num = 5;
				continue;
			case 1:
				if (!A_1.ᜅ())
				{
					num = 3;
					continue;
				}
				if (true)
				{
				}
				this.ᜀ();
				num = 4;
				continue;
			case 3:
				goto IL_0081;
			case 4:
				goto IL_00CA;
			case 5:
				if (this.ᜀ.ᜃ())
				{
					num = 6;
					continue;
				}
				return spr_u24A;
			case 6:
				goto IL_005F;
			}
			if (!A_1.ᜀ())
			{
				goto IL_00CC;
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
				num = 0;
				continue;
			}
			IL_005F:
			num = 1;
		}
		return spr_u24A;
		IL_0081:
		return spr_u24A;
		IL_00CA:
		IL_00CC:
		return this.ᜀ(A_0);
	}

	// Token: 0x06002148 RID: 8520
	protected abstract spr\u24A6 ᜀ(SizeF A_0, sprᝈ A_1);

	// Token: 0x06002149 RID: 8521 RVA: 0x0019D594 File Offset: 0x0019C594
	private spr\u24A6 ᜀ(SizeF A_0)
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
		sprᣜ sprᣜ = new sprᣜ(this.ᜁ, this.ᜀ);
		return sprᣜ.ᜀ(A_0, false);
	}

	// Token: 0x0600214A RID: 8522 RVA: 0x0019D5EC File Offset: 0x0019C5EC
	private void ᜀ()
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
	}

	// Token: 0x04001CD4 RID: 7380
	protected readonly sprᤔ ᜀ;

	// Token: 0x04001CD5 RID: 7381
	private readonly spr\u2002 ᜁ;
}
