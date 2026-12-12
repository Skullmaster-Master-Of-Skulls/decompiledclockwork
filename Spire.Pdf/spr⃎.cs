using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x02000654 RID: 1620
internal class spr\u20CE : spr\u192B
{
	// Token: 0x06002EBD RID: 11965 RVA: 0x0024D044 File Offset: 0x0024C044
	public spr\u20CE(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 18;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("쎏\ue691\uf593\ue495\uec97톙鍊\uec9d캟\uf2a1얣쾥\udaa7\ud9a9", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("햏ﲑ\uf093\udd95ﶗ\ue899\uf29b캝솟쮡횣향ꖧꂩ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("햏ﲑ\uf093\udd95ﶗ\ue899\uf29b캝솟쮡횣향ꖧ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("햏ﲑ\uf093\udd95ﶗ\ue899\uf29b캝솟쮡횣향ꊧ", num))
		};
		base.ᜀ(new sprᲚ[]
		{
			new spr\u176D(A_0, this)
		});
	}

	// Token: 0x06002EBE RID: 11966 RVA: 0x0024D104 File Offset: 0x0024C104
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

	// Token: 0x06002EBF RID: 11967 RVA: 0x0024D148 File Offset: 0x0024C148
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

	// Token: 0x06002EC0 RID: 11968 RVA: 0x0024D18C File Offset: 0x0024C18C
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

	// Token: 0x06002EC1 RID: 11969 RVA: 0x0024D1D8 File Offset: 0x0024C1D8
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

	// Token: 0x06002EC2 RID: 11970 RVA: 0x0024D21C File Offset: 0x0024C21C
	public override void ᜀ(object A_0)
	{
		int num = 2;
		for (;;)
		{
			spr\u176D spr_u176D;
			switch (num)
			{
			case 0:
			{
				sprṎ sprṎ = new sprṎ();
				sprṎ.ᜀ(spr_u176D.ᜀ());
				sprṎ.ᜀ(ObjectTypeEnum.String);
				this.ᜀ().ᜀ().ᜀ(sprṎ);
				num = 1;
				continue;
			}
			case 1:
				goto IL_0062;
			}
			if ((spr_u176D = A_0 as spr\u176D) == null)
			{
				goto IL_0076;
			}
			num = 0;
		}
		IL_0062:
		if (true)
		{
		}
		IL_0076:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0062;
		default:
			if (false)
			{
			}
			base.ᜀ(A_0);
			return;
		}
	}

	// Token: 0x040026B2 RID: 9906
	private new spr\u24C7 ᜀ;
}
