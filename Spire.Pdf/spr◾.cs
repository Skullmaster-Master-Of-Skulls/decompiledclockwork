using System;
using System.Collections;
using Spire.Pdf.General.Paper.Drawing.Rendering.BasicLayout;

// Token: 0x02000604 RID: 1540
internal class spr\u25FE
{
	// Token: 0x06002C3A RID: 11322 RVA: 0x00221388 File Offset: 0x00220388
	private spr\u25FE()
	{
	}

	// Token: 0x06002C3B RID: 11323 RVA: 0x002213B4 File Offset: 0x002203B4
	private ArrayList ᜀ()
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

	// Token: 0x06002C3C RID: 11324 RVA: 0x002213F8 File Offset: 0x002203F8
	public static ArrayList ᜂ(spr\u2444 A_0)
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
		spr\u25FE spr_u25FE = new spr\u25FE();
		spr_u25FE.ᜁ(A_0);
		return spr_u25FE.ᜀ();
	}

	// Token: 0x06002C3D RID: 11325 RVA: 0x00221448 File Offset: 0x00220448
	private void ᜁ(spr\u2444 A_0)
	{
		for (;;)
		{
			this.ᜁ.ᜀ(A_0.ᜁ());
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_003D;
				case 1:
				{
					if (!this.ᜁ.ᜀ())
					{
						num = 3;
						continue;
					}
					if (true)
					{
					}
					spr\u207C spr_u207C = this.ᜀ(A_0);
					this.ᜀ.Add(spr_u207C);
					num = 2;
					continue;
				}
				case 2:
					goto IL_003D;
				case 3:
					goto IL_005A;
				}
				break;
				IL_003D:
				num = 1;
			}
		}
		IL_005A:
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
	}

	// Token: 0x06002C3E RID: 11326 RVA: 0x002214F8 File Offset: 0x002204F8
	private spr\u207C ᜀ(spr\u2444 A_0)
	{
		spr\u207C spr_u207C;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0072:
			spr_u207C = new spr៨(A_0, this.ᜁ.ᜃ(), this.ᜁ.ᜂ());
			num = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_0042;
		}
		TextTokenType textTokenType;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				switch (textTokenType)
				{
				case TextTokenType.Word:
				case TextTokenType.Space:
					spr_u207C = new spr\u202A(A_0, this.ᜁ.ᜃ(), this.ᜁ.ᜂ());
					num = 1;
					continue;
				case TextTokenType.SpecialSymbols:
					goto IL_0072;
				default:
					num = 4;
					continue;
				}
				break;
			case 1:
				goto IL_00C1;
			case 2:
				goto IL_0097;
			case 3:
				goto IL_00D6;
			case 4:
				if (true)
				{
				}
				num = 3;
				continue;
			}
			goto IL_0042;
		}
		IL_0097:
		IL_00C1:
		return spr_u207C;
		IL_00D6:
		throw new ArgumentOutOfRangeException();
		IL_0042:
		textTokenType = this.ᜁ.ᜂ();
		num = 0;
		goto IL_0028;
	}

	// Token: 0x040022F9 RID: 8953
	private readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x040022FA RID: 8954
	private readonly spr\u23B2 ᜁ = new spr\u23B2();
}
