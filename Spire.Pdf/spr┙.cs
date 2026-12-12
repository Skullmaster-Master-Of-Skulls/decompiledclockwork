using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x020009C9 RID: 2505
internal class spr\u2519 : spr\u192B
{
	// Token: 0x06004D2E RID: 19758 RVA: 0x003EB374 File Offset: 0x003EA374
	public spr\u2519(spr\u1DAA A_0)
	{
		int num = 17;
		base..ctor(A_0, null);
		base.ᜀ(new sprᲚ[]
		{
			new sprṥ(A_0, this),
			new spr\u2332(A_0, this),
			new spr\u19FE(A_0, this),
			new spr᱔(A_0, this)
		});
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\udc8e\ue590\uf292\ue794\ue396\udf98\uf49a\uf39c\ueb9e\ueca0욢톤햦삨좪\udeac", num)) };
		this.ᜁ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("쪎ﾐ\uf792펔\uf896\uf798\uef9a킜爵햠톢첤쒦\udaa8", num)) };
	}

	// Token: 0x06004D2F RID: 19759 RVA: 0x003EB41C File Offset: 0x003EA41C
	public new byte[] ᜄ()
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

	// Token: 0x06004D30 RID: 19760 RVA: 0x003EB460 File Offset: 0x003EA460
	public void ᜀ(byte[] A_0)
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

	// Token: 0x06004D31 RID: 19761 RVA: 0x003EB4A4 File Offset: 0x003EA4A4
	public spr\u24C7 ᜀ()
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

	// Token: 0x06004D32 RID: 19762 RVA: 0x003EB4E8 File Offset: 0x003EA4E8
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

	// Token: 0x06004D33 RID: 19763 RVA: 0x003EB52C File Offset: 0x003EA52C
	public new void ᜃ()
	{
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_0061:
			int num;
			int num2;
			base.ᜁ(num, out num2);
			num3 = 0;
			break;
		}
		default:
			if (false)
			{
			}
			num3 = 2;
			break;
		}
		for (;;)
		{
			switch (num3)
			{
			case 0:
				return;
			case 1:
				goto IL_0057;
			}
			int num;
			byte[] array;
			if (!this.ᜀ(0, out array, out num))
			{
				return;
			}
			num3 = 1;
		}
		IL_0057:
		if (true)
		{
		}
		goto IL_0061;
	}

	// Token: 0x06004D34 RID: 19764 RVA: 0x003EB5B0 File Offset: 0x003EA5B0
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
		this.ᜀ(new spr\u24C7());
		this.ᜀ(null);
		base.ᜁ();
	}

	// Token: 0x06004D35 RID: 19765 RVA: 0x003EB604 File Offset: 0x003EA604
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

	// Token: 0x06004D36 RID: 19766 RVA: 0x003EB648 File Offset: 0x003EA648
	public override void ᜀ(object A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				spr᱔ spr᱔;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					this.ᜀ().ᜀ().ᜀ(spr᱔.ᜀ());
					num2 = 8;
					continue;
				case 1:
				{
					spr\u19FE spr_u19FE;
					if ((spr_u19FE = A_0 as spr\u19FE) != null)
					{
						num2 = 10;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0066;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				case 2:
					goto IL_01B5;
				case 3:
				{
					sprṥ sprṥ;
					if ((sprṥ = A_0 as sprṥ) != null)
					{
						num2 = 7;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 4:
				{
					spr\u2332 spr_u;
					if ((spr_u = A_0 as spr\u2332) != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0280;
				}
				case 5:
				{
					sprṎ sprṎ = new sprṎ();
					sprṎ.ᜀ(PdfNamedAction.b("\ud88a歷\uee8e\ue390\ue792\ude94\uf296\ueb98\uf59a출ﺞ좠톢횤", num));
					spr\u2332 spr_u;
					sprṎ.ᜀ(spr_u.ᜀ());
					sprṎ.ᜀ(ObjectTypeEnum.Dictionary);
					this.ᜀ().ᜀ().ᜀ(sprṎ);
					sprṎ = new sprṎ();
					sprṎ.ᜀ(PdfNamedAction.b("\ud88a歷\uee8e\ue390\ue792솔\ue596\uf898\uf89a\uf69c풞쒠톢쮤", num));
					sprṎ.ᜀ(spr_u.ᜃ());
					sprṎ.ᜀ(ObjectTypeEnum.Dictionary);
					this.ᜀ().ᜀ().ᜀ(sprṎ);
					num2 = 2;
					continue;
				}
				case 6:
					goto IL_00C3;
				case 7:
				{
					sprṎ sprṎ2 = new sprṎ();
					sprṎ2.ᜀ(PdfNamedAction.b("\ud88a歷\uee8e\ue390\ue792횔ﾖ\uf898\ue99a킜爵햠톢첤쒦\udaa8", num));
					sprṥ sprṥ;
					sprṎ2.ᜀ(sprṥ.ᜀ());
					sprṎ2.ᜀ(ObjectTypeEnum.Dictionary);
					this.ᜀ().ᜀ().ᜀ(sprṎ2);
					num2 = 11;
					continue;
				}
				case 8:
					goto IL_01E4;
				case 10:
				{
					sprṎ sprṎ3 = new sprṎ();
					sprṎ3.ᜀ(PdfNamedAction.b("\ud88a歷\uee8e\ue390\ue792횔\uf896\uf498\ueb9a\uf29c\uec9e좠힢삤풦", num));
					spr\u19FE spr_u19FE;
					sprṎ3.ᜀ(spr_u19FE.ᜀ());
					sprṎ3.ᜀ(ObjectTypeEnum.Dictionary);
					this.ᜀ().ᜀ().ᜀ(sprṎ3);
					num2 = 6;
					continue;
				}
				case 11:
					goto IL_027B;
				}
				goto IL_0059;
				IL_0066:
				num2 = 0;
				continue;
				IL_0059:
				if ((spr᱔ = A_0 as spr᱔) != null)
				{
					goto IL_0066;
				}
				num2 = 3;
			}
			IL_00C3:
			IL_01B5:
			IL_01E4:
			IL_027B:
			IL_0280:
			base.ᜀ(A_0);
			return;
		}
		}
	}

	// Token: 0x0400380F RID: 14351
	private new byte[] ᜀ;

	// Token: 0x04003810 RID: 14352
	private new spr\u24C7 ᜁ;
}
