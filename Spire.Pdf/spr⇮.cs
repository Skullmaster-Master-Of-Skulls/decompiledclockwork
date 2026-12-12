using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;

// Token: 0x02000786 RID: 1926
internal class spr\u21EE : sprᨑ
{
	// Token: 0x06003A4E RID: 14926 RVA: 0x002F279C File Offset: 0x002F179C
	public spr\u21EE(RectangleF A_0)
		: base(A_0)
	{
	}

	// Token: 0x06003A4F RID: 14927 RVA: 0x002F27B0 File Offset: 0x002F17B0
	public void ᜃ()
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
		this.ᜀ = null;
		base.ᜄ();
	}

	// Token: 0x06003A50 RID: 14928 RVA: 0x002F27F8 File Offset: 0x002F17F8
	public new void ᜀ(Region A_0, CombineMode A_1)
	{
		int num = 3;
		for (;;)
		{
			this.ᜁ();
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E5;
				case 1:
					goto IL_0138;
				case 2:
					switch (A_1)
					{
					case CombineMode.Replace:
						goto IL_00D3;
					case CombineMode.Intersect:
						this.ᜀ.Intersect(A_0);
						num2 = 7;
						continue;
					case CombineMode.Union:
						this.ᜀ.Union(A_0);
						num2 = 1;
						continue;
					case CombineMode.Xor:
						this.ᜀ.Xor(A_0);
						num2 = 5;
						continue;
					case CombineMode.Exclude:
						this.ᜀ.Exclude(A_0);
						num2 = 4;
						continue;
					case CombineMode.Complement:
						this.ᜀ.Complement(A_0);
						num2 = 3;
						continue;
					default:
						num2 = 6;
						continue;
					}
					break;
				case 3:
					goto IL_011F;
				case 4:
					goto IL_0084;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D3;
					default:
						goto IL_00BE;
					}
					break;
				case 6:
					num2 = 8;
					continue;
				case 7:
					goto IL_0151;
				case 8:
					goto IL_0106;
				}
				break;
				IL_00D3:
				this.ᜀ = A_0;
				num2 = 0;
			}
		}
		IL_0084:
		if (true)
		{
		}
		goto IL_0153;
		IL_00BE:
		if (false)
		{
		}
		IL_00E5:
		goto IL_0153;
		IL_0106:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uec80\uec82\ue184\ue286", num));
		IL_011F:
		IL_0138:
		IL_0151:
		IL_0153:
		base.ᜄ();
	}

	// Token: 0x06003A51 RID: 14929 RVA: 0x002F2960 File Offset: 0x002F1960
	public new void ᜀ(SizeF A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006A;
				}
				if (false)
				{
				}
				break;
			case 1:
				return;
			case 2:
				if (this.ᜀ == null)
				{
					goto IL_006A;
				}
				goto IL_007D;
			case 3:
				return;
			}
			if (A_0.IsEmpty)
			{
				num = 3;
				continue;
			}
			num = 2;
			continue;
			IL_006A:
			if (true)
			{
			}
			num = 1;
		}
		return;
		IL_007D:
		this.ᜀ.Translate(A_0.Width, A_0.Height);
		base.ᜄ();
	}

	// Token: 0x06003A52 RID: 14930 RVA: 0x002F2A0C File Offset: 0x002F1A0C
	public spr\u21EE ᜂ()
	{
		spr\u21EE spr_u21EE;
		for (;;)
		{
			for (;;)
			{
				spr_u21EE = new spr\u21EE(this.ᜀ);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						spr_u21EE.ᜀ = this.ᜀ.Clone();
						num = 1;
						continue;
					case 1:
						goto IL_005D;
					case 2:
						if (this.ᜀ != null)
						{
							num = 0;
							continue;
						}
						goto IL_005F;
					}
					break;
				}
			}
			IL_005F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_0075;
			}
			IL_005D:
			goto IL_005F;
		}
		IL_0075:
		if (true)
		{
		}
		if (false)
		{
		}
		return spr_u21EE;
	}

	// Token: 0x06003A53 RID: 14931 RVA: 0x002F2AA0 File Offset: 0x002F1AA0
	private void ᜁ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					if (true)
					{
					}
					this.ᜀ = new Region();
					num = 0;
					continue;
				}
				if (this.ᜀ != null)
				{
					break;
				}
				num = 2;
			}
			break;
		}
		}
	}

	// Token: 0x06003A54 RID: 14932 RVA: 0x002F2B20 File Offset: 0x002F1B20
	protected override Region ᜀ()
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

	// Token: 0x04002B08 RID: 11016
	private new Region ᜀ;
}
