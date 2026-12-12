using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x0200076D RID: 1901
internal class spr\u2600 : spr\u192B, spr\u2108
{
	// Token: 0x0600399A RID: 14746 RVA: 0x002ED648 File Offset: 0x002EC648
	public spr\u2600(spr\u1DAA A_0, spr\u192B A_1, bool A_2, bool A_3)
	{
		int num = 1;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("偾", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\u1a7e\uef80\ue782", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("᭾\ue480\ue582", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ൾ\ue480\ue282\ue184\ue886\ue788\ue78a\uf48c꾎\uf590\uf692\uf394", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\u1a7e呂\ue682\ue684\uf286ﶈ\uee8a\ue28c\ue18e\ufd90\uea92떔\uf396ﲘﶚ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ᅾ\uee80\ue282\ue684\ue486\uec88\uf88aﺌ꾎\uf590\uf692\uf394", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ㅾ얀躂", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ㅾ얀覂", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b(";검躂", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b(";검覂", num))
		};
		ArrayList arrayList = new ArrayList(new sprᲚ[]
		{
			new sprᬋ(this, A_0.ᜀ()),
			new spr\u254F(A_0, this),
			new sprᡵ(this, A_0.ᜀ()),
			new spr\u2601(this, A_0.ᜀ()),
			new spr\u24E9(this, A_0.ᜀ()),
			new sprᨒ(A_0, this),
			new sprḮ(this, A_0.ᜀ()),
			new sprὄ(this, A_0.ᜀ())
		});
		if (A_2)
		{
			arrayList.Add(new spr\u187B(A_0, this, A_3));
		}
		arrayList.Add(new sprឡ(this, A_0.ᜀ()));
		base.ᜀ((sprᲚ[])arrayList.ToArray(typeof(sprᲚ)));
	}

	// Token: 0x0600399B RID: 14747 RVA: 0x002ED854 File Offset: 0x002EC854
	public sprṎ ᜀ()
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

	// Token: 0x0600399C RID: 14748 RVA: 0x002ED898 File Offset: 0x002EC898
	public void ᜀ(sprṎ A_0)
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

	// Token: 0x0600399D RID: 14749 RVA: 0x002ED8DC File Offset: 0x002EC8DC
	public new Stack ᜃ()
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

	// Token: 0x0600399E RID: 14750 RVA: 0x002ED920 File Offset: 0x002EC920
	public void ᜀ(Stack A_0)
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

	// Token: 0x0600399F RID: 14751 RVA: 0x002ED964 File Offset: 0x002EC964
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
		this.ᜀ = new sprṎ();
		this.ᜁ = new Stack();
		((sprᬋ)base.ᜈ()[0]).ᜀ(true);
		base.ᜁ();
	}

	// Token: 0x060039A0 RID: 14752 RVA: 0x002ED9D0 File Offset: 0x002EC9D0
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

	// Token: 0x060039A1 RID: 14753 RVA: 0x002EDA14 File Offset: 0x002ECA14
	public override void ᜀ(object A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				sprᬋ sprᬋ;
				switch (num2)
				{
				case 0:
				{
					sprᡵ sprᡵ;
					if ((sprᡵ = A_0 as sprᡵ) != null)
					{
						num2 = 2;
						continue;
					}
					num2 = 15;
					continue;
				}
				case 1:
				{
					sprᨒ sprᨒ;
					this.ᜀ.ᜀ(sprᨒ.ᜀ());
					this.ᜀ.ᜀ(ObjectTypeEnum.Array);
					num2 = 27;
					continue;
				}
				case 2:
				{
					sprᡵ sprᡵ;
					this.ᜀ.ᜀ(sprᡵ.ᜀ());
					this.ᜀ.ᜀ(ObjectTypeEnum.InlineArray);
					num2 = 11;
					continue;
				}
				case 3:
					this.ᜀ.ᜀ(sprᬋ.ᜀ());
					num2 = 18;
					continue;
				case 5:
				{
					spr\u24E9 spr_u24E;
					if ((spr_u24E = A_0 as spr\u24E9) != null)
					{
						num2 = 9;
						continue;
					}
					num2 = 20;
					continue;
				}
				case 6:
				{
					sprὄ sprὄ;
					this.ᜀ.ᜀ(sprὄ.ᜀ());
					this.ᜀ.ᜀ(ObjectTypeEnum.Number);
					this.ᜃ().Push(sprὄ.ᜀ());
					num2 = 7;
					continue;
				}
				case 7:
					if (this.ᜀ.ᜂ() == PdfNamedAction.b("\ue883\ue385\ue687쎉\uda8b", num))
					{
						num2 = 26;
						continue;
					}
					goto IL_04A4;
				case 8:
				{
					spr\u2601 spr_u;
					this.ᜀ.ᜀ(spr_u.ᜀ());
					this.ᜀ.ᜀ(ObjectTypeEnum.InlineArray);
					num2 = 30;
					continue;
				}
				case 9:
				{
					spr\u24E9 spr_u24E;
					this.ᜀ.ᜀ(spr_u24E.ᜀ());
					this.ᜀ.ᜀ(ObjectTypeEnum.String);
					num2 = 12;
					continue;
				}
				case 10:
					goto IL_02A4;
				case 11:
					goto IL_039D;
				case 12:
					goto IL_0275;
				case 13:
					goto IL_02D3;
				case 14:
				{
					spr\u254F spr_u254F;
					if ((spr_u254F = A_0 as spr\u254F) != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_04A4;
				}
				case 15:
				{
					spr\u2601 spr_u;
					if ((spr_u = A_0 as spr\u2601) != null)
					{
						num2 = 8;
						continue;
					}
					num2 = 28;
					continue;
				}
				case 16:
				{
					spr\u254F spr_u254F;
					this.ᜀ.ᜀ(spr_u254F.ᜄ());
					this.ᜀ.ᜀ(ObjectTypeEnum.PSProgramBytes);
					num2 = 13;
					continue;
				}
				case 17:
				{
					spr\u187B spr_u187B;
					if ((spr_u187B = A_0 as spr\u187B) == null)
					{
						num2 = 14;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E5;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 24;
						continue;
					}
					break;
				}
				case 18:
					goto IL_031D;
				case 19:
					goto IL_0474;
				case 20:
				{
					sprឡ sprឡ;
					if ((sprឡ = A_0 as sprឡ) != null)
					{
						num2 = 31;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 21:
				{
					sprḮ sprḮ;
					this.ᜀ.ᜀ(sprḮ.ᜀ());
					this.ᜀ.ᜀ(ObjectTypeEnum.String);
					num2 = 25;
					continue;
				}
				case 22:
					goto IL_01F1;
				case 23:
				{
					sprᨒ sprᨒ;
					if ((sprᨒ = A_0 as sprᨒ) != null)
					{
						num2 = 1;
						continue;
					}
					num2 = 17;
					continue;
				}
				case 24:
				{
					spr\u187B spr_u187B;
					this.ᜀ.ᜀ(spr_u187B.ᜀ());
					this.ᜀ.ᜀ(ObjectTypeEnum.Dictionary);
					num2 = 10;
					continue;
				}
				case 25:
					goto IL_01CD;
				case 26:
				{
					sprὄ sprὄ;
					base.ᜆ().ᜀ((int)sprὄ.ᜀ());
					goto IL_01E5;
				}
				case 27:
					goto IL_03CC;
				case 28:
				{
					sprὄ sprὄ;
					if ((sprὄ = A_0 as sprὄ) != null)
					{
						num2 = 6;
						continue;
					}
					num2 = 23;
					continue;
				}
				case 29:
				{
					sprḮ sprḮ;
					if ((sprḮ = A_0 as sprḮ) != null)
					{
						num2 = 21;
						continue;
					}
					num2 = 5;
					continue;
				}
				case 30:
					goto IL_011C;
				case 31:
				{
					sprឡ sprឡ;
					this.ᜀ.ᜀ(sprឡ.ᜀ());
					this.ᜀ.ᜀ(ObjectTypeEnum.String);
					num2 = 19;
					continue;
				}
				}
				if ((sprᬋ = A_0 as sprᬋ) != null)
				{
					num2 = 3;
					continue;
				}
				num2 = 29;
				continue;
				IL_01E5:
				num2 = 22;
			}
			IL_011C:
			IL_01CD:
			IL_01F1:
			IL_0275:
			IL_02A4:
			IL_02D3:
			IL_031D:
			IL_039D:
			IL_03CC:
			IL_0474:
			IL_04A4:
			base.ᜀ(A_0);
			return;
		}
		}
	}

	// Token: 0x04002AC2 RID: 10946
	private new sprṎ ᜀ;

	// Token: 0x04002AC3 RID: 10947
	private new Stack ᜁ;
}
