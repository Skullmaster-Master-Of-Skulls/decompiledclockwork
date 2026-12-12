using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x02000C53 RID: 3155
internal class sprṥ : spr\u192B
{
	// Token: 0x060061D3 RID: 25043 RVA: 0x004DE6DC File Offset: 0x004DD6DC
	public sprṥ(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 19;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("슐\ue792\uf494\ue596\ued98\ud89a\uf59cﺞ펠\ueea2삤펦\udba8슪캬\udcae", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("풐ﶒ\uf194풖\uf198漢\uef9c튞쒠힢\ud7a4캦쪨\ud8aaꂬꖮ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("풐ﶒ\uf194풖\uf198漢\uef9c튞쒠힢\ud7a4캦쪨\ud8aaꂬ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("풐ﶒ\uf194풖\uf198漢\uef9c튞쒠힢\ud7a4캦쪨\ud8aaꞬ", num))
		};
		base.ᜀ(new sprᲚ[]
		{
			new spr\u2296(A_0, this)
		});
	}

	// Token: 0x060061D4 RID: 25044 RVA: 0x004DE79C File Offset: 0x004DD79C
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

	// Token: 0x060061D5 RID: 25045 RVA: 0x004DE7E0 File Offset: 0x004DD7E0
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

	// Token: 0x060061D6 RID: 25046 RVA: 0x004DE824 File Offset: 0x004DD824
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

	// Token: 0x060061D7 RID: 25047 RVA: 0x004DE870 File Offset: 0x004DD870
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

	// Token: 0x060061D8 RID: 25048 RVA: 0x004DE8B4 File Offset: 0x004DD8B4
	public override void ᜀ(object A_0)
	{
		for (;;)
		{
			IL_003A:
			spr\u2296 spr_u = A_0 as spr\u2296;
			int num = 2;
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
					case 0:
						goto IL_0054;
					case 1:
						goto IL_0093;
					case 2:
						if (spr_u != null)
						{
							num = 0;
							continue;
						}
						goto IL_0095;
					}
					goto IL_003A;
				}
				IL_0054:
				if (true)
				{
				}
				sprṎ sprṎ = new sprṎ();
				sprṎ.ᜀ(spr_u.ᜀ());
				sprṎ.ᜀ(ObjectTypeEnum.String);
				this.ᜀ().ᜀ().ᜀ(sprṎ);
				num = 1;
			}
		}
		IL_0093:
		IL_0095:
		base.ᜀ(A_0);
	}

	// Token: 0x04004411 RID: 17425
	private new spr\u24C7 ᜀ;
}
