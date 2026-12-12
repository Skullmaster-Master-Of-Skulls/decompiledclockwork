using System;
using Spire.Pdf.Actions;

// Token: 0x0200057B RID: 1403
internal class spr\u22DC
{
	// Token: 0x06002654 RID: 9812 RVA: 0x001D5470 File Offset: 0x001D4470
	public spr\u22DC(spr\u2262 A_0, int A_1)
	{
		int num = 6;
		base..ctor();
		if (!spr\u2262.ᜁ(A_0, null))
		{
			if (!A_0.ᜇ())
			{
				this.ᜁ = new spr\u2262(Math.Max(A_0.ᜃ() - A_1, 0), Math.Max(A_0.ᜆ() - A_1, 0), Math.Max(A_0.ᜄ() - A_1, 0));
				this.ᜀ = new spr\u2262(Math.Min(A_0.ᜃ() + A_1, 255), Math.Min(A_0.ᜆ() + A_1, 255), Math.Min(A_0.ᜄ() + A_1, 255));
				return;
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue783\ue385\ue687ﺉ\ue98bﲍ", num));
	}

	// Token: 0x06002655 RID: 9813 RVA: 0x001D552C File Offset: 0x001D452C
	public spr\u22DC(spr\u2262 A_0, spr\u2262 A_1)
	{
		int num = 17;
		base..ctor();
		if (!spr\u2262.ᜁ(A_0, null))
		{
			if (!A_0.ᜇ())
			{
				if (!spr\u2262.ᜁ(A_1, null))
				{
					if (!A_1.ᜇ())
					{
						this.ᜁ = A_0;
						this.ᜀ = A_1;
						return;
					}
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue78e\uf890\uf492ﶔ풖\uf698\uf79a\uf29c\ued9e", num));
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue38eﺐ\ue492횔\uf896\uf598\uf49a\uef9c", num));
	}

	// Token: 0x06002656 RID: 9814 RVA: 0x001D55A8 File Offset: 0x001D45A8
	public spr\u2262 ᜂ()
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

	// Token: 0x06002657 RID: 9815 RVA: 0x001D55EC File Offset: 0x001D45EC
	public spr\u2262 ᜁ()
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

	// Token: 0x06002658 RID: 9816 RVA: 0x001D5630 File Offset: 0x001D4630
	public bool ᜀ(spr\u2262 A_0)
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
		return this.ᜀ(A_0.ᜃ(), A_0.ᜆ(), A_0.ᜄ());
	}

	// Token: 0x06002659 RID: 9817 RVA: 0x001D5684 File Offset: 0x001D4684
	public bool ᜀ(int A_0, int A_1, int A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				num = 7;
				continue;
			case 2:
				num = 8;
				continue;
			case 3:
				num = 9;
				continue;
			case 4:
				if (A_1 >= this.ᜂ().ᜆ())
				{
					num = 2;
					continue;
				}
				return false;
			case 5:
				if (true)
				{
				}
				num = 4;
				continue;
			case 6:
				goto IL_009D;
			case 7:
				if (A_2 >= this.ᜂ().ᜄ())
				{
					num = 6;
					continue;
				}
				return false;
			case 8:
				if (A_1 <= this.ᜁ().ᜆ())
				{
					num = 1;
					continue;
				}
				return false;
			case 9:
				goto IL_00D0;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00D0:
				if (A_0 > this.ᜁ().ᜃ())
				{
					return false;
				}
				num = 5;
				break;
			default:
				if (false)
				{
				}
				if (A_0 < this.ᜂ().ᜃ())
				{
					return false;
				}
				num = 3;
				break;
			}
		}
		IL_009D:
		return A_2 <= this.ᜁ().ᜄ();
	}

	// Token: 0x0600265A RID: 9818 RVA: 0x001D57C0 File Offset: 0x001D47C0
	public virtual int ᜀ()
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
		return (this.ᜁ.GetHashCode() * 397) ^ this.ᜀ.GetHashCode();
	}

	// Token: 0x04001F3B RID: 7995
	private readonly spr\u2262 ᜀ;

	// Token: 0x04001F3C RID: 7996
	private readonly spr\u2262 ᜁ;
}
