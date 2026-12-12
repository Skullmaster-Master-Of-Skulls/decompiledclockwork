using System;
using System.Collections;
using System.Drawing;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x020005B1 RID: 1457
internal class spr\u1D31
{
	// Token: 0x06002A18 RID: 10776 RVA: 0x002113D0 File Offset: 0x002103D0
	internal spr\u1D31(sprᾖ A_0, bool A_1, SuperscriptStateEnum A_2)
	{
		this.ᜁ = A_0.ᜋ();
		this.ᜂ = A_0.ᜂ().X;
		this.ᜃ = A_2;
		if (A_1)
		{
			this.ᜆ = A_0.\u1714();
		}
		else
		{
			this.ᜅ = A_0.ᜏ();
			this.ᜇ = A_0.ᜈ();
			this.ᜄ = A_0.ᜍ();
		}
		this.ᜈ = A_0.ᜆ();
		this.ᜉ = A_0.ᜇ();
		if (A_1)
		{
			this.ᜀ = A_0.\u1714().ᜃ(A_0.ᜋ());
			if (this.ᜀ.Width > this.ᜈ.Size.Width)
			{
				this.ᜀ = this.ᜈ.Size;
				return;
			}
		}
		else
		{
			this.ᜀ = this.ᜈ.Size;
		}
	}

	// Token: 0x06002A19 RID: 10777 RVA: 0x002114CC File Offset: 0x002104CC
	internal bool ᜀ(object A_0)
	{
		bool flag;
		for (;;)
		{
			IL_0014:
			flag = false;
			spr\u1D31 spr_u1D = A_0 as spr\u1D31;
			for (;;)
			{
				IL_001D:
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return flag;
					case 1:
						if (spr_u1D != null)
						{
							num = 2;
							continue;
						}
						return flag;
					case 2:
						flag = this.ᜁ(spr_u1D);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001D;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					goto IL_0014;
				}
			}
		}
		return flag;
	}

	// Token: 0x06002A1A RID: 10778 RVA: 0x0021154C File Offset: 0x0021054C
	internal bool ᜁ(spr\u1D31 A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 8;
				continue;
			case 1:
				num = 6;
				continue;
			case 2:
				if (this.ᜁ() == A_0.ᜁ())
				{
					num = 0;
					continue;
				}
				return false;
			case 3:
				num = 2;
				continue;
			case 5:
				if (this.ᜅ() != A_0.ᜅ())
				{
					return false;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C6;
				default:
					if (false)
					{
					}
					num = 9;
					continue;
				}
				break;
			case 6:
				if (sprᱦ.ᜀ(this.ᜂ(), A_0.ᜂ()))
				{
					num = 3;
					continue;
				}
				return false;
			case 7:
				goto IL_00C6;
			case 8:
				if (this.ᜇ() == A_0.ᜇ())
				{
					num = 7;
					continue;
				}
				return false;
			case 9:
				goto IL_009B;
			}
			if (this.ᜊ() == A_0.ᜊ())
			{
				num = 1;
				continue;
			}
			return false;
			IL_00C6:
			num = 5;
		}
		IL_009B:
		return spr\u2262.ᜁ(this.ᜉ, A_0.ᜉ);
	}

	// Token: 0x06002A1B RID: 10779 RVA: 0x00211694 File Offset: 0x00210694
	internal static IComparer ᜀ()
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
		return new spr\u1D31.ᜀ();
	}

	// Token: 0x06002A1C RID: 10780 RVA: 0x002116D4 File Offset: 0x002106D4
	internal int ᜈ()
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
		return this.ᜊ;
	}

	// Token: 0x06002A1D RID: 10781 RVA: 0x00211718 File Offset: 0x00210718
	internal void ᜀ(int A_0)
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
		this.ᜊ = A_0;
	}

	// Token: 0x06002A1E RID: 10782 RVA: 0x0021175C File Offset: 0x0021075C
	internal string ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06002A1F RID: 10783 RVA: 0x002117A0 File Offset: 0x002107A0
	internal void ᜀ(string A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002A20 RID: 10784 RVA: 0x002117E4 File Offset: 0x002107E4
	internal float ᜌ()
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

	// Token: 0x06002A21 RID: 10785 RVA: 0x00211828 File Offset: 0x00210828
	internal SuperscriptStateEnum ᜊ()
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
		return this.ᜃ;
	}

	// Token: 0x06002A22 RID: 10786 RVA: 0x0021186C File Offset: 0x0021086C
	internal float ᜁ()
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
		return this.ᜄ;
	}

	// Token: 0x06002A23 RID: 10787 RVA: 0x002118B0 File Offset: 0x002108B0
	internal void ᜀ(float A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06002A24 RID: 10788 RVA: 0x002118F4 File Offset: 0x002108F4
	internal string ᜇ()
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
		return this.ᜅ;
	}

	// Token: 0x06002A25 RID: 10789 RVA: 0x00211938 File Offset: 0x00210938
	internal sprᝊ ᜂ()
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
		return this.ᜆ;
	}

	// Token: 0x06002A26 RID: 10790 RVA: 0x0021197C File Offset: 0x0021097C
	internal Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜅ()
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
		return this.ᜇ;
	}

	// Token: 0x06002A27 RID: 10791 RVA: 0x002119C0 File Offset: 0x002109C0
	internal RectangleF ᜉ()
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
		return this.ᜈ;
	}

	// Token: 0x06002A28 RID: 10792 RVA: 0x00211A04 File Offset: 0x00210A04
	internal spr\u2262 ᜋ()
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
		return this.ᜉ;
	}

	// Token: 0x06002A29 RID: 10793 RVA: 0x00211A48 File Offset: 0x00210A48
	public SizeF ᜄ()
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

	// Token: 0x06002A2A RID: 10794 RVA: 0x00211A8C File Offset: 0x00210A8C
	public void ᜀ(SizeF A_0)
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

	// Token: 0x06002A2B RID: 10795 RVA: 0x00211AD0 File Offset: 0x00210AD0
	internal bool ᜀ(spr\u1D31 A_0)
	{
		while (!sprᱦ.ᜀ(A_0.ᜂ(), this.ᜂ()))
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
				if (true)
				{
				}
				return false;
			}
		}
		return sprᱦ.ᜀ(A_0.ᜉ(), this.ᜉ(), this.ᜂ());
	}

	// Token: 0x06002A2C RID: 10796 RVA: 0x00211B3C File Offset: 0x00210B3C
	internal string ᜀ(float A_0, float A_1, ref float A_2)
	{
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				float num = this.ᜌ() - A_0;
				float num2 = this.ᜆ();
				int num3 = 26;
				for (;;)
				{
					int num4;
					int num5;
					int num7;
					double num8;
					int num9;
					switch (num3)
					{
					case 0:
						goto IL_022F;
					case 1:
						if (num4 >= num5)
						{
							num3 = 11;
							continue;
						}
						stringBuilder.Append(' ');
						num4++;
						num3 = 6;
						continue;
					case 2:
						goto IL_0164;
					case 3:
					{
						int num6;
						if (num2 * (float)(num6 + 1) + this.ᜌ() + this.ᜄ().Width >= A_1)
						{
							num3 = 12;
							continue;
						}
						num3 = 25;
						continue;
					}
					case 4:
						if ((A_2 + num) / num2 > 0.6f)
						{
							num3 = 13;
							continue;
						}
						goto IL_0121;
					case 5:
						goto IL_0155;
					case 6:
						goto IL_01BA;
					case 7:
						num3 = 24;
						continue;
					case 8:
						if (A_1 == -1f)
						{
							num3 = 7;
							continue;
						}
						num3 = 19;
						continue;
					case 9:
						if (true)
						{
						}
						if (num > 0f)
						{
							num3 = 10;
							continue;
						}
						goto IL_0339;
					case 10:
						A_2 -= (float)num5 * num2 - num;
						num3 = 0;
						continue;
					case 11:
						goto IL_00C4;
					case 12:
						goto IL_030A;
					case 13:
						num += A_2;
						A_2 = 0f;
						num3 = 27;
						continue;
					case 14:
					{
						int num6;
						num7 = num6;
						goto IL_02A0;
					}
					case 15:
					{
						int num6 = (int)Math.Floor(num8);
						num3 = 8;
						continue;
					}
					case 16:
						num3 = 4;
						continue;
					case 17:
						if (num8 > 0.6000000238418579)
						{
							num3 = 15;
							continue;
						}
						goto IL_00C4;
					case 18:
						num3 = 3;
						continue;
					case 19:
					{
						int num6;
						if (num8 - (double)num6 > 0.6000000238418579)
						{
							num3 = 18;
							continue;
						}
						goto IL_030A;
					}
					case 20:
					{
						int num6;
						num7 = num6 + 1;
						goto IL_02A0;
					}
					case 21:
						goto IL_0155;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0164;
						default:
						{
							if (false)
							{
							}
							int num6;
							num9 = num6;
							goto IL_01E7;
						}
						}
						break;
					case 23:
						num3 = 14;
						continue;
					case 24:
					{
						int num6;
						if (num8 - (double)num6 <= 0.6000000238418579)
						{
							num3 = 23;
							continue;
						}
						num3 = 20;
						continue;
					}
					case 25:
					{
						int num6;
						num9 = num6 + 1;
						goto IL_01E7;
					}
					case 26:
						if (num / num2 > 0.6f)
						{
							num3 = 16;
							continue;
						}
						goto IL_0121;
					case 27:
						goto IL_0121;
					}
					break;
					IL_00C4:
					num3 = 9;
					continue;
					IL_0121:
					num8 = (double)(num / num2);
					num5 = 0;
					num3 = 17;
					continue;
					IL_0155:
					num4 = 0;
					num3 = 2;
					continue;
					IL_01BA:
					num3 = 1;
					continue;
					IL_0164:
					goto IL_01BA;
					IL_01E7:
					num5 = num9;
					num3 = 5;
					continue;
					IL_02A0:
					num5 = num7;
					num3 = 21;
					continue;
					IL_030A:
					num3 = 22;
				}
			}
			IL_022F:
			IL_0339:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06002A2D RID: 10797 RVA: 0x00211E88 File Offset: 0x00210E88
	internal float ᜆ()
	{
		int num = 18;
		sprᝊ sprᝊ;
		for (;;)
		{
			global::System.Drawing.FontStyle fontStyle = global::System.Drawing.FontStyle.Regular;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007D;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007D;
					default:
						if (false)
						{
						}
						if ((this.ᜅ() & Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Italic) == Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Italic)
						{
							num2 = 0;
							continue;
						}
						goto IL_0104;
					}
					break;
				case 2:
					goto IL_00B8;
				case 3:
					goto IL_0104;
				case 4:
					if (this.ᜆ == null)
					{
						num2 = 6;
						continue;
					}
					sprᝊ = this.ᜆ;
					num2 = 2;
					continue;
				case 5:
					if ((this.ᜅ() & Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Bold) == Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Bold)
					{
						num2 = 8;
						continue;
					}
					goto IL_00BA;
				case 6:
					sprᝊ = spr\u1ABE.ᜁ().ᜀ(this.ᜇ(), this.ᜁ(), fontStyle);
					num2 = 9;
					continue;
				case 7:
					goto IL_00BA;
				case 8:
					fontStyle |= global::System.Drawing.FontStyle.Bold;
					num2 = 7;
					continue;
				case 9:
					goto IL_0078;
				}
				break;
				IL_007D:
				fontStyle |= global::System.Drawing.FontStyle.Italic;
				num2 = 3;
				continue;
				IL_00BA:
				if (true)
				{
				}
				num2 = 1;
				continue;
				IL_0104:
				num2 = 4;
			}
		}
		IL_0078:
		IL_00B8:
		return sprᝊ.ᜃ(PdfNamedAction.b("낏", num)).Width;
	}

	// Token: 0x0400217D RID: 8573
	private SizeF ᜀ = SizeF.Empty;

	// Token: 0x0400217E RID: 8574
	private string ᜁ;

	// Token: 0x0400217F RID: 8575
	private float ᜂ;

	// Token: 0x04002180 RID: 8576
	private SuperscriptStateEnum ᜃ;

	// Token: 0x04002181 RID: 8577
	private float ᜄ;

	// Token: 0x04002182 RID: 8578
	private string ᜅ;

	// Token: 0x04002183 RID: 8579
	private sprᝊ ᜆ;

	// Token: 0x04002184 RID: 8580
	private Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜇ;

	// Token: 0x04002185 RID: 8581
	private RectangleF ᜈ;

	// Token: 0x04002186 RID: 8582
	private spr\u2262 ᜉ;

	// Token: 0x04002187 RID: 8583
	private int ᜊ;

	// Token: 0x020005B2 RID: 1458
	private class ᜀ : IComparer
	{
		// Token: 0x06002A2E RID: 10798 RVA: 0x00211FD8 File Offset: 0x00210FD8
		public int ᜀ(object A_0, object A_1)
		{
			int num = 9;
			spr\u1D31 spr_u1D;
			float num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_02C6:
				num2 = spr_u1D.ᜌ();
				num3 = 1;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_009C;
				}
				break;
			}
			spr\u1D31 spr_u1D2;
			float num4;
			int num5;
			for (;;)
			{
				IL_0035:
				switch (num3)
				{
				case 0:
				{
					spr\u1758 spr_u = A_0 as spr\u1758;
					num3 = 13;
					continue;
				}
				case 1:
					goto IL_0177;
				case 2:
					goto IL_0292;
				case 3:
					if (spr_u1D2 == null)
					{
						num3 = 0;
						continue;
					}
					num4 = spr_u1D2.ᜌ();
					num3 = 8;
					continue;
				case 4:
					goto IL_028D;
				case 5:
				{
					spr\u1758 spr_u2;
					if (spr_u2 == null)
					{
						num3 = 12;
						continue;
					}
					num2 = spr_u2.ᜆ().X;
					num3 = 20;
					continue;
				}
				case 6:
					if (spr_u1D2 != null)
					{
						num3 = 9;
						continue;
					}
					goto IL_0154;
				case 7:
					num5 = -1;
					num3 = 23;
					continue;
				case 8:
					goto IL_0292;
				case 9:
					num3 = 17;
					continue;
				case 10:
					if (true)
					{
					}
					if (num4 < num2)
					{
						num3 = 7;
						continue;
					}
					num5 = 1;
					num3 = 11;
					continue;
				case 11:
					goto IL_021F;
				case 12:
					goto IL_01D5;
				case 13:
				{
					spr\u1758 spr_u;
					if (spr_u == null)
					{
						num3 = 4;
						continue;
					}
					num4 = spr_u.ᜆ().X;
					num3 = 2;
					continue;
				}
				case 14:
				{
					spr\u1758 spr_u2 = A_1 as spr\u1758;
					num3 = 5;
					continue;
				}
				case 15:
					if (spr\u2499.ᜀ(num4, num2))
					{
						num3 = 21;
						continue;
					}
					num3 = 10;
					continue;
				case 16:
					goto IL_0154;
				case 17:
					if (spr_u1D == null)
					{
						num3 = 16;
						continue;
					}
					num4 = spr_u1D2.ᜌ();
					num2 = spr_u1D.ᜌ();
					num3 = 18;
					continue;
				case 18:
					goto IL_0177;
				case 19:
					if (spr_u1D == null)
					{
						num3 = 14;
						continue;
					}
					goto IL_02C6;
				case 20:
					goto IL_0177;
				case 21:
					num5 = 0;
					num3 = 22;
					continue;
				case 22:
					goto IL_020B;
				case 23:
					goto IL_01A9;
				}
				goto IL_009C;
				IL_0154:
				num3 = 3;
				continue;
				IL_0177:
				num3 = 15;
				continue;
				IL_0292:
				num3 = 19;
			}
			IL_01A9:
			return num5;
			IL_01D5:
			throw new ArgumentException(PdfNamedAction.b("Ꞇ\udd88\uee8a\uf58cﮎ\udd90朗ﮔ\uf296릘ﶚ\uf19c\uf09e횠莢쪤튦\udda8\udbaa\ud8ac\udbae醰햲풴\udeb6햸\udeba\ud9bc醾", num));
			IL_020B:
			IL_021F:
			return num5;
			IL_028D:
			throw new ArgumentException(PdfNamedAction.b("Ꞇ\udd88\uee8a\uf58cﮎ\udd90朗ﮔ\uf296릘ﶚ\uf19c\uf09e횠莢쪤튦\udda8\udbaa\ud8ac\udbae醰햲풴\udeb6햸\udeba\ud9bc醾", num));
			IL_009C:
			spr_u1D2 = A_0 as spr\u1D31;
			spr_u1D = A_1 as spr\u1D31;
			num4 = 0f;
			num2 = 0f;
			num3 = 6;
			goto IL_0035;
		}
	}
}
