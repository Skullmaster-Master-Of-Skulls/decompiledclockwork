using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000655 RID: 1621
internal class spr\u2332 : spr\u192B
{
	// Token: 0x06002EC3 RID: 11971 RVA: 0x0024D2C4 File Offset: 0x0024C2C4
	public spr\u2332(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 14;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\udf8b揄\uf18f\ue091\ue093\udd95ﶗ\ue899\uf29b\uda9d솟횡얣", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("즋\ue08d\uf48f\ud991\uf193\ue495\uf697\ude99ﶛ\uea9d솟꾡꺣", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("즋\ue08d\uf48f\ud991\uf193\ue495\uf697\ude99ﶛ\uea9d솟꾡", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("즋\ue08d\uf48f\ud991\uf193\ue495\uf697\ude99ﶛ\uea9d솟ꢡ", num))
		};
		base.ᜀ(new sprᲚ[]
		{
			new spr\u20CE(A_0, this),
			new spr\u238E(A_0, this)
		});
	}

	// Token: 0x06002EC4 RID: 11972 RVA: 0x0024D38C File Offset: 0x0024C38C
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

	// Token: 0x06002EC5 RID: 11973 RVA: 0x0024D3D0 File Offset: 0x0024C3D0
	public new void ᜁ(spr\u24C7 A_0)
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

	// Token: 0x06002EC6 RID: 11974 RVA: 0x0024D414 File Offset: 0x0024C414
	public new spr\u24C7 ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06002EC7 RID: 11975 RVA: 0x0024D458 File Offset: 0x0024C458
	public void ᜀ(spr\u24C7 A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002EC8 RID: 11976 RVA: 0x0024D49C File Offset: 0x0024C49C
	public override void ᜁ()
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
		this.ᜀ = new spr\u24C7();
		this.ᜁ = new spr\u24C7();
		base.ᜁ();
	}

	// Token: 0x06002EC9 RID: 11977 RVA: 0x0024D4F4 File Offset: 0x0024C4F4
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
		base.ᜀ(A_0);
	}

	// Token: 0x06002ECA RID: 11978 RVA: 0x0024D538 File Offset: 0x0024C538
	public override void ᜀ(object A_0)
	{
		int num = 3;
		for (;;)
		{
			IL_0014:
			spr\u20CE spr_u20CE;
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				this.ᜀ = spr_u20CE.ᜀ();
				num = 2;
				continue;
			case 1:
				goto IL_0062;
			case 2:
				goto IL_00B6;
			case 4:
			{
				spr\u238E spr_u238E;
				while ((spr_u238E = A_0 as spr\u238E) != null)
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
						num = 5;
						goto IL_0014;
					}
				}
				goto IL_00B8;
			}
			case 5:
			{
				spr\u238E spr_u238E;
				this.ᜁ = spr_u238E.ᜀ();
				num = 1;
				continue;
			}
			}
			if ((spr_u20CE = A_0 as spr\u20CE) != null)
			{
				num = 0;
			}
			else
			{
				num = 4;
			}
		}
		IL_0062:
		IL_00B6:
		IL_00B8:
		base.ᜀ(A_0);
	}

	// Token: 0x040026B3 RID: 9907
	private new spr\u24C7 ᜀ;

	// Token: 0x040026B4 RID: 9908
	private new spr\u24C7 ᜁ;
}
