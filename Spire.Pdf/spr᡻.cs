using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x0200052F RID: 1327
internal class spr\u187B : spr\u192B
{
	// Token: 0x0600240B RID: 9227 RVA: 0x001C0264 File Offset: 0x001BF264
	public spr\u187B(spr\u1DAA A_0, spr\u192B A_1)
		: this(A_0, A_1, false)
	{
	}

	// Token: 0x0600240C RID: 9228 RVA: 0x001C027C File Offset: 0x001BF27C
	public spr\u187B(spr\u1DAA A_0, spr\u192B A_1, bool A_2)
	{
		int num = 14;
		base..ctor(A_0, A_1);
		base.ᜂ(true);
		this.ᜂ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue88b\ue78d\uf38f\ue691뒓\uf495ﶗﶙ\uf59b\uf09d", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue88b\ue78d\uf38f\ue691뒓\uf295\ued97\uea99벛ﲝ얟얡춣좥", num))
		};
		this.ᜁ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue98b\ue08d\uf48f", num)) };
		base.ᜀ(new sprᲚ[]
		{
			new spr\u2600(A_0, this, A_2, false)
		});
	}

	// Token: 0x0600240D RID: 9229 RVA: 0x001C0328 File Offset: 0x001BF328
	public spr\u24C7 ᜀ()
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

	// Token: 0x0600240E RID: 9230 RVA: 0x001C036C File Offset: 0x001BF36C
	public void ᜀ(spr\u24C7 A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x0600240F RID: 9231 RVA: 0x001C03B0 File Offset: 0x001BF3B0
	public override void ᜁ()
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
		this.ᜀ = new spr\u24C7();
		base.ᜁ();
	}

	// Token: 0x06002410 RID: 9232 RVA: 0x001C03FC File Offset: 0x001BF3FC
	protected override void ᜀ(int A_0)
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
		base.ᜀ(A_0);
	}

	// Token: 0x06002411 RID: 9233 RVA: 0x001C0440 File Offset: 0x001BF440
	public override void ᜀ(object A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007C;
			case 2:
			{
				if (true)
				{
				}
				spr\u2600 spr_u;
				this.ᜀ.ᜀ().ᜀ(spr_u.ᜀ());
				num = 0;
				continue;
			}
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007C;
			default:
			{
				if (false)
				{
				}
				spr\u2600 spr_u;
				if ((spr_u = A_0 as spr\u2600) == null)
				{
					goto IL_007E;
				}
				num = 2;
				break;
			}
			}
		}
		IL_007C:
		IL_007E:
		base.ᜀ(A_0);
	}

	// Token: 0x04001E34 RID: 7732
	private new spr\u24C7 ᜀ;
}
