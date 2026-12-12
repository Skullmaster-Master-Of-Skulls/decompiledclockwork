using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x02000AA8 RID: 2728
internal class spr\u23F5 : spr\u192B
{
	// Token: 0x06005598 RID: 21912 RVA: 0x0044F354 File Offset: 0x0044E354
	public spr\u23F5(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 19;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[0][];
		this.ᜁ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf790ﲒ\ue794", num)) };
	}

	// Token: 0x06005599 RID: 21913 RVA: 0x0044F3A8 File Offset: 0x0044E3A8
	public spr\u255B ᜀ()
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

	// Token: 0x0600559A RID: 21914 RVA: 0x0044F3EC File Offset: 0x0044E3EC
	public void ᜀ(spr\u255B A_0)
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

	// Token: 0x0600559B RID: 21915 RVA: 0x0044F430 File Offset: 0x0044E430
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
		this.ᜀ = new spr\u255B();
		this.ᜁ = new ArrayList();
		base.ᜁ();
	}

	// Token: 0x0600559C RID: 21916 RVA: 0x0044F488 File Offset: 0x0044E488
	protected override bool ᜀ(int A_0, out byte[] A_1, out int A_2)
	{
		A_2 = -1;
		A_1 = null;
		if (!sprᲄ.ᜀ(this.ᜄ, A_0))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0016;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return false;
		}
		IL_0016:
		A_2 = A_0;
		A_1 = new byte[0];
		return true;
	}

	// Token: 0x0600559D RID: 21917 RVA: 0x0044F4E8 File Offset: 0x0044E4E8
	protected override void ᜀ(int A_0)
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
		this.ᜁ.Add(this.ᜄ[A_0]);
		base.ᜀ(A_0);
	}

	// Token: 0x0600559E RID: 21918 RVA: 0x0044F544 File Offset: 0x0044E544
	protected override void ᜂ()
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
		this.ᜀ.ᜀ((byte[])this.ᜁ.ToArray(typeof(byte)));
		this.ᜀ.ᜀ(ArrayItemTypeEnum.AutoFillInstruction);
		base.ᜀ(false);
		base.ᜂ();
	}

	// Token: 0x04003D1B RID: 15643
	private new spr\u255B ᜀ;

	// Token: 0x04003D1C RID: 15644
	private new ArrayList ᜁ;
}
