using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x020005CA RID: 1482
internal class sprᢤ : spr\u192B, spr\u2108
{
	// Token: 0x06002AC8 RID: 10952 RVA: 0x002159F8 File Offset: 0x002149F8
	public sprᢤ(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 7;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue184\uf286麗", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("濾誆", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("濾趆", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("쮄힆蒈", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("쮄힆莈", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf584\uf286ﶈ蚊", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf584\uf286ﶈ膊", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf584\uf286ﶈ", num))
		};
		base.ᜀ(new sprᲚ[]
		{
			new sprὄ(this, A_0.ᜀ()),
			new sprḮ(this, A_0.ᜀ()),
			new sprℜ(A_0, this)
		});
	}

	// Token: 0x06002AC9 RID: 10953 RVA: 0x00215B40 File Offset: 0x00214B40
	public new Stack ᜃ()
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
		return this.ᜂ;
	}

	// Token: 0x06002ACA RID: 10954 RVA: 0x00215B84 File Offset: 0x00214B84
	public void ᜀ(Stack A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06002ACB RID: 10955 RVA: 0x00215BC8 File Offset: 0x00214BC8
	public spr\u255B ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x06002ACC RID: 10956 RVA: 0x00215C0C File Offset: 0x00214C0C
	public void ᜀ(spr\u255B A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06002ACD RID: 10957 RVA: 0x00215C50 File Offset: 0x00214C50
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
		this.ᜂ = new Stack();
		this.ᜀ = new spr\u255B();
		this.ᜁ = new ArrayList();
		base.ᜁ();
	}

	// Token: 0x06002ACE RID: 10958 RVA: 0x00215CB4 File Offset: 0x00214CB4
	protected override byte[] ᜀ(int A_0, out int A_1)
	{
		int num = 14;
		byte[] array;
		for (;;)
		{
			for (;;)
			{
				array = base.ᜀ(A_0, out A_1);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (array != null)
						{
							num2 = 3;
							continue;
						}
						return array;
					case 1:
						num2 = 9;
						continue;
					case 2:
						num2 = 6;
						continue;
					case 3:
						num2 = 10;
						continue;
					case 4:
						if (true)
						{
						}
						num2 = 8;
						continue;
					case 5:
						goto IL_0062;
					case 6:
						if (!sprᡛ.ᜁ(array, Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf08b蒍", num))))
						{
							num2 = 4;
							continue;
						}
						goto IL_0062;
					case 7:
						return array;
					case 8:
						if (!sprᡛ.ᜁ(array, Encoding.ASCII.GetBytes(PdfNamedAction.b("슋\ude8d鶏", num))))
						{
							num2 = 1;
							continue;
						}
						goto IL_0062;
					case 9:
						if (sprᡛ.ᜁ(array, Encoding.ASCII.GetBytes(PdfNamedAction.b("슋\ude8d骏", num))))
						{
							num2 = 5;
							continue;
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
							this.ᜀ.ᜀ(ArrayItemTypeEnum.EncodingItem);
							num2 = 7;
							continue;
						}
						break;
					case 10:
						if (!sprᡛ.ᜁ(array, Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf08b莍", num))))
						{
							num2 = 2;
							continue;
						}
						goto IL_0062;
					case 11:
						return array;
					}
					break;
					IL_0062:
					this.ᜀ.ᜀ(ArrayItemTypeEnum.PSProcedureItem);
					num2 = 11;
				}
			}
		}
		return array;
	}

	// Token: 0x06002ACF RID: 10959 RVA: 0x00215E74 File Offset: 0x00214E74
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

	// Token: 0x06002AD0 RID: 10960 RVA: 0x00215ED0 File Offset: 0x00214ED0
	public override void ᜀ(object A_0)
	{
		int num = 4;
		for (;;)
		{
			sprὄ sprὄ;
			switch (num)
			{
			case 0:
				goto IL_00E9;
			case 1:
			{
				sprℜ sprℜ;
				if ((sprℜ = A_0 as sprℜ) != null)
				{
					num = 8;
					continue;
				}
				num = 7;
				continue;
			}
			case 2:
				goto IL_008D;
			case 3:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00A8;
					}
				}
				IL_00A8:
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜀ.ᜀ((int)sprὄ.ᜀ());
				this.ᜃ().Push(sprὄ.ᜀ());
				num = 0;
				continue;
			case 5:
			{
				sprḮ sprḮ;
				this.ᜀ.ᜀ(Encoding.ASCII.GetBytes(sprḮ.ᜀ()));
				num = 6;
				continue;
			}
			case 6:
				goto IL_0111;
			case 7:
			{
				sprḮ sprḮ;
				if ((sprḮ = A_0 as sprḮ) != null)
				{
					num = 5;
					continue;
				}
				goto IL_013B;
			}
			case 8:
			{
				sprℜ sprℜ;
				this.ᜀ.ᜀ(sprℜ.ᜄ());
				num = 2;
				continue;
			}
			}
			if ((sprὄ = A_0 as sprὄ) != null)
			{
				num = 3;
			}
			else
			{
				num = 1;
			}
		}
		IL_008D:
		IL_00E9:
		IL_0111:
		IL_013B:
		base.ᜀ(A_0);
	}

	// Token: 0x04002282 RID: 8834
	private new spr\u255B ᜀ;

	// Token: 0x04002283 RID: 8835
	private new ArrayList ᜁ;

	// Token: 0x04002284 RID: 8836
	private new Stack ᜂ;
}
