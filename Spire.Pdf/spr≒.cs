using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x0200075A RID: 1882
internal abstract class spr\u2252 : sprᯊ
{
	// Token: 0x060038EF RID: 14575 RVA: 0x002E5688 File Offset: 0x002E4688
	internal spr\u2252(sprḎ A_0)
		: base(null, A_0)
	{
	}

	// Token: 0x060038F0 RID: 14576 RVA: 0x002E56A0 File Offset: 0x002E46A0
	internal new void ᜁ(SizeF A_0, RectangleF A_1)
	{
		for (;;)
		{
			bool flag = this.ᜀ(A_0, A_1);
			this.ᜁ.ᜀ(0f);
			this.ᜁ.ᜁ(0f);
			flag = true;
			this.ᜀ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						goto IL_0111;
					}
					break;
				case 1:
					if (!flag)
					{
						num = 5;
						continue;
					}
					goto IL_0111;
				case 2:
					if (!this.ᜀ(A_0))
					{
						num = 4;
						continue;
					}
					goto IL_0111;
				case 3:
					return;
				case 4:
					num = 8;
					continue;
				case 5:
					if (true)
					{
					}
					num = 7;
					continue;
				case 6:
					num = 2;
					continue;
				case 7:
					if (this.ᜁ.ᜅ().ᜆ() != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0111;
				case 8:
					if (this.ᜄ)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
				IL_0111:
				this.ᜀ(A_0, A_1, flag);
				num = 3;
			}
		}
	}

	// Token: 0x060038F1 RID: 14577 RVA: 0x002E57D4 File Offset: 0x002E47D4
	private new void ᜀ()
	{
		int num = 3;
		int num2 = 7;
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
				switch (num2)
				{
				case 0:
					num2 = 11;
					continue;
				case 1:
				{
					spr\u1AD0 spr_u1AD;
					spr\u2406 spr_u = (spr\u2406)spr_u1AD.ᜀ(spr_u1AD.ᜆ() - 1);
					num2 = 5;
					continue;
				}
				case 2:
					num2 = 4;
					continue;
				case 3:
				{
					spr\u2406 spr_u;
					if (spr_u.ᜀ()[spr_u.ᜀ().Length - 1] != '\r')
					{
						num2 = 13;
						continue;
					}
					return;
				}
				case 4:
					if (this.ᜁ.ᜃ().ᜆ() != 0)
					{
						num2 = 6;
						continue;
					}
					return;
				case 5:
				{
					if (true)
					{
					}
					spr\u2406 spr_u;
					if (spr_u.ᜀ().Length > 1)
					{
						num2 = 14;
						continue;
					}
					return;
				}
				case 6:
				{
					spr\u1AD0 spr_u1AD = this.ᜁ.ᜁ() as spr\u1AD0;
					num2 = 9;
					continue;
				}
				case 8:
				{
					spr\u1AD0 spr_u1AD;
					if (spr_u1AD.ᜆ() != 0)
					{
						num2 = 0;
						continue;
					}
					return;
				}
				case 9:
				{
					spr\u1AD0 spr_u1AD;
					if (spr_u1AD != null)
					{
						num2 = 12;
						continue;
					}
					return;
				}
				case 10:
					return;
				case 11:
				{
					spr\u1AD0 spr_u1AD;
					if (spr_u1AD.ᜀ(spr_u1AD.ᜆ() - 1) is spr\u2406)
					{
						goto IL_00FE;
					}
					return;
				}
				case 12:
					num2 = 8;
					continue;
				case 13:
				{
					spr\u1AD0 spr_u1AD2 = new spr\u1AD0(new spr\u244F());
					spr_u1AD2.ᜀ(new spr\u2406(PdfNamedAction.b("貀", num), SuperscriptStateEnum.Regular, new spr\u244F(), 0));
					this.ᜁ.ᜃ().ᜀ(spr_u1AD2);
					num2 = 10;
					continue;
				}
				case 14:
					num2 = 3;
					continue;
				}
				if (this.ᜁ.ᜅ().ᜆ() != 0)
				{
					num2 = 2;
					continue;
				}
				return;
			}
			IL_00FE:
			num2 = 1;
		}
	}

	// Token: 0x060038F2 RID: 14578 RVA: 0x002E5A04 File Offset: 0x002E4A04
	internal override bool ᜀ(sprἂ A_0)
	{
		int num = 8;
		spr\u23D0 spr_u23D = A_0 as spr\u23D0;
		if (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				bool flag = true;
				spr\u1DBB spr_u1DBB = new spr\u1DBB();
				return flag & this.ᜀ(spr_u23D, spr_u1DBB);
			}
			}
		}
		throw new ArgumentException(PdfNamedAction.b("쾅\ue687ﲉ\ued8b\ue28d憐\uf691뒓\ue495\uf797\uf599\ue89b뺝얟캡솣쮥춧쒩\ud8ab躭\ud9af\udcb1", num) + this.ToString());
	}

	// Token: 0x060038F3 RID: 14579 RVA: 0x002E5A88 File Offset: 0x002E4A88
	private new bool ᜀ(SizeF A_0)
	{
		float num = (float)this.ᜁ.ᜃ().ᜇ().ᜂ(FormatAttributeEnum.Width);
		float num2 = (float)this.ᜁ.ᜃ().ᜇ().ᜂ(FormatAttributeEnum.Height);
		if (!spr\u2499.ᜀ(num, A_0.Width))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return true;
			}
		}
		return !spr\u2499.ᜀ(num2, A_0.Height);
	}

	// Token: 0x060038F4 RID: 14580 RVA: 0x002E5B20 File Offset: 0x002E4B20
	private new bool ᜀ(SizeF A_0, RectangleF A_1)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_00EF;
					}
					break;
				case 2:
					if (!this.ᜁ.ᜃ().ᜇ().ᜀ(FormatAttributeEnum.TopMargin))
					{
						num = 7;
						continue;
					}
					return flag;
				case 3:
					if (this.ᜁ.ᜃ().ᜇ().ᜀ(FormatAttributeEnum.TopMargin))
					{
						num = 6;
						continue;
					}
					num = 2;
					continue;
				case 4:
					return flag;
				case 5:
					if (this.ᜁ.ᜅ().ᜆ() != 0)
					{
						num = 0;
						continue;
					}
					flag = true;
					if (true)
					{
					}
					num = 1;
					continue;
				case 6:
				{
					float num2 = (float)this.ᜁ.ᜃ().ᜇ().ᜂ(FormatAttributeEnum.TopMargin);
					flag = !spr\u2499.ᜀ(num2, A_1.Top, 30.0);
					float num3 = (float)this.ᜁ.ᜃ().ᜇ().ᜂ(FormatAttributeEnum.LeftMargin);
					flag |= !spr\u2499.ᜀ(num3, A_1.Left, 30.0);
					num = 4;
					continue;
				}
				case 7:
					flag = true;
					num = 8;
					continue;
				case 8:
					goto IL_005F;
				}
				break;
			}
		}
		IL_005F:
		return flag;
		IL_00EF:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x060038F5 RID: 14581 RVA: 0x002E5CAC File Offset: 0x002E4CAC
	private new void ᜀ(SizeF A_0, RectangleF A_1, bool A_2)
	{
		spr\u244F spr_u244F;
		for (;;)
		{
			spr_u244F = new spr\u244F();
			spr_u244F.ᜀ(FormatAttributeEnum.Width, A_0.Width);
			spr_u244F.ᜀ(FormatAttributeEnum.Height, A_0.Height);
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr_u244F.ᜀ(FormatAttributeEnum.TopMargin, sprᯒ.ᜀ(A_1.Top, 0f));
					spr_u244F.ᜀ(FormatAttributeEnum.BottomMargin, sprᯒ.ᜀ(A_0.Height - A_1.Bottom, 0f));
					spr_u244F.ᜀ(FormatAttributeEnum.LeftMargin, sprᯒ.ᜀ(A_1.Left, 0f));
					spr_u244F.ᜀ(FormatAttributeEnum.RightMargin, sprᯒ.ᜀ(A_0.Width - A_1.Right, 0f));
					goto IL_0100;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0100;
					default:
						if (false)
						{
						}
						if (A_2)
						{
							num = 0;
							continue;
						}
						goto IL_010D;
					}
					break;
				case 2:
					goto IL_010B;
				}
				break;
				IL_0100:
				num = 2;
			}
		}
		IL_010B:
		IL_010D:
		sprᡀ sprᡀ = new sprᡀ(spr_u244F);
		this.ᜁ.ᜅ().ᜀ(sprᡀ);
		this.ᜁ.ᜀ(sprᡀ);
	}

	// Token: 0x060038F6 RID: 14582
	protected new abstract bool ᜀ(spr\u23D0 A_0, spr\u1DBB A_1);

	// Token: 0x060038F7 RID: 14583 RVA: 0x002E5DF4 File Offset: 0x002E4DF4
	internal new static void ᜀ(spr\u1924 A_0, spr\u1DBB A_1)
	{
		for (;;)
		{
			bool flag = false;
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						break;
					}
					A_0.ᜢ();
					num++;
					num2 = 4;
					continue;
				case 1:
					if (flag)
					{
						num2 = 0;
						continue;
					}
					return;
				case 2:
					goto IL_002E;
				case 3:
					if (num >= spr\u1BFB.ᜀ())
					{
						num2 = 5;
						continue;
					}
					flag |= spr\u1BFB.ᜁ(A_0, A_1);
					flag |= sprṣ.ᜀ(A_0, A_1);
					flag |= spr\u1BFB.ᜀ(A_0, A_1);
					num2 = 1;
					continue;
				case 4:
					goto IL_002E;
				case 5:
					return;
				}
				break;
				IL_002E:
				if (true)
				{
				}
				num2 = 3;
			}
		}
	}

	// Token: 0x060038F8 RID: 14584 RVA: 0x002E5EC8 File Offset: 0x002E4EC8
	internal new void ᜀ(bool A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x060038F9 RID: 14585 RVA: 0x002E5F0C File Offset: 0x002E4F0C
	protected new spr\u244F ᜁ(sprἂ A_0)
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
		spr\u244F spr_u244F = new spr\u244F();
		spr_u244F.ᜀ(FormatAttributeEnum.Y, A_0.ᜆ().Y);
		spr_u244F.ᜀ(FormatAttributeEnum.Height, A_0.ᜆ().Height + A_0.ᜍ() * spr\u2252.ᜃ);
		spr_u244F.ᜀ(FormatAttributeEnum.X, A_0.ᜆ().X);
		spr_u244F.ᜀ(FormatAttributeEnum.Width, Math.Max(A_0.ᜉ(), A_0.ᜆ().Width) + A_0.ᜍ() * spr\u2252.ᜂ);
		return spr_u244F;
	}

	// Token: 0x060038FA RID: 14586 RVA: 0x002E5FDC File Offset: 0x002E4FDC
	protected new void ᜀ(spr\u1758 A_0)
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
		spr\u244F spr_u244F = this.ᜁ(A_0);
		this.ᜁ.ᜄ().ᜀ(new spr\u1BA4(A_0, false, true, A_0.\u1712(), spr_u244F));
		this.ᜁ.ᜀ(A_0.ᜆ().Bottom);
	}

	// Token: 0x060038FB RID: 14587 RVA: 0x002E6058 File Offset: 0x002E5058
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2252()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u2252.ᜂ = 1f;
		spr\u2252.ᜃ = 1.5f;
	}

	// Token: 0x04002A84 RID: 10884
	private new const float ᜀ = 0.25f;

	// Token: 0x04002A85 RID: 10885
	private new const float ᜁ = 30f;

	// Token: 0x04002A86 RID: 10886
	private static readonly float ᜂ;

	// Token: 0x04002A87 RID: 10887
	private static readonly float ᜃ;

	// Token: 0x04002A88 RID: 10888
	private bool ᜄ;
}
