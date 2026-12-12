using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x02000C52 RID: 3154
internal class spr\u19FE : spr\u192B
{
	// Token: 0x060061CD RID: 25037 RVA: 0x004DE458 File Offset: 0x004DD458
	public spr\u19FE(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 16;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\udd8d\ue48f\uf391\ue693\ue295\udb97\uf599\uf19b\uee9d쾟톡춣튥춧\ud9a9", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("쮍ﺏ\uf691힓秊\uf597\uea99\uf39b\ued9d즟횡솣향ꖧꂩ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("쮍ﺏ\uf691힓秊\uf597\uea99\uf39b\ued9d즟횡솣향ꖧ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("쮍ﺏ\uf691힓秊\uf597\uea99\uf39b\ued9d즟횡솣향ꊧ", num))
		};
		base.ᜀ(new sprᲚ[]
		{
			new spr\u20C9(A_0, this)
		});
	}

	// Token: 0x060061CE RID: 25038 RVA: 0x004DE518 File Offset: 0x004DD518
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

	// Token: 0x060061CF RID: 25039 RVA: 0x004DE55C File Offset: 0x004DD55C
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

	// Token: 0x060061D0 RID: 25040 RVA: 0x004DE5A0 File Offset: 0x004DD5A0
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

	// Token: 0x060061D1 RID: 25041 RVA: 0x004DE5EC File Offset: 0x004DD5EC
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

	// Token: 0x060061D2 RID: 25042 RVA: 0x004DE630 File Offset: 0x004DD630
	public override void ᜀ(object A_0)
	{
		for (;;)
		{
			spr\u20C9 spr_u20C;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				spr_u20C = A_0 as spr\u20C9;
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (spr_u20C != null)
					{
						num = 1;
						continue;
					}
					goto IL_0095;
				case 1:
				{
					if (true)
					{
					}
					sprṎ sprṎ = new sprṎ();
					sprṎ.ᜀ(spr_u20C.ᜀ());
					sprṎ.ᜀ(ObjectTypeEnum.String);
					this.ᜀ().ᜀ().ᜀ(sprṎ);
					num = 2;
					continue;
				}
				case 2:
					goto IL_0093;
				}
				break;
			}
		}
		IL_0093:
		IL_0095:
		base.ᜀ(A_0);
	}

	// Token: 0x04004410 RID: 17424
	private new spr\u24C7 ᜀ;
}
