using System;
using System.Text;
using Spire.Pdf.General.Paper.Drawing.Rendering.BasicLayout;

// Token: 0x02000AE5 RID: 2789
internal class spr\u23B2 : sprᵺ
{
	// Token: 0x06005761 RID: 22369 RVA: 0x0045DF24 File Offset: 0x0045CF24
	public bool ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			StringBuilder stringBuilder;
			for (;;)
			{
				TextTokenType textTokenType;
				int num2;
				bool flag;
				switch (num)
				{
				case 0:
					goto IL_008C;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DB;
					default:
						goto IL_0102;
					}
					break;
				case 2:
					if (!this.ᜀ.ᜀ())
					{
						goto IL_00DB;
					}
					goto IL_0132;
				case 4:
					if (textTokenType == this.ᜃ)
					{
						num = 7;
						continue;
					}
					goto IL_010A;
				case 5:
					if (true)
					{
					}
					num = 2;
					continue;
				case 6:
					goto IL_0132;
				case 7:
					stringBuilder.Append(sprᝅ.ᜂ(num2));
					num = 5;
					continue;
				case 8:
					goto IL_00E7;
				case 9:
					this.ᜃ = textTokenType;
					flag = false;
					num = 0;
					continue;
				case 10:
					if (flag)
					{
						num = 9;
						continue;
					}
					goto IL_008C;
				}
				if (!this.ᜁ)
				{
					num = 1;
					continue;
				}
				flag = true;
				stringBuilder = new StringBuilder();
				num = 6;
				continue;
				IL_008C:
				num = 4;
				continue;
				IL_00DB:
				num = 8;
				continue;
				IL_0132:
				num2 = (int)this.ᜀ.ᜂ();
				textTokenType = spr\u23B2.ᜀ(num2);
				num = 10;
			}
			IL_00E7:
			this.ᜂ = stringBuilder.ToString();
			this.ᜁ = false;
			return true;
			IL_0102:
			if (false)
			{
			}
			return false;
			IL_010A:
			this.ᜂ = stringBuilder.ToString();
			return true;
		}
		}
	}

	// Token: 0x06005762 RID: 22370 RVA: 0x0045E0B0 File Offset: 0x0045D0B0
	public string ᜃ()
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

	// Token: 0x06005763 RID: 22371 RVA: 0x0045E0F4 File Offset: 0x0045D0F4
	public TextTokenType ᜂ()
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
		return this.ᜃ;
	}

	// Token: 0x06005764 RID: 22372 RVA: 0x0045E138 File Offset: 0x0045D138
	public void ᜀ(string A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0066;
			case 2:
				A_0 = string.Empty;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			if (A_0 != null)
			{
				break;
			}
			num = 2;
		}
		IL_0066:
		this.ᜀ = new spr\u21A5(new spr\u2333(A_0));
		this.ᜁ = this.ᜀ.ᜀ();
	}

	// Token: 0x06005765 RID: 22373 RVA: 0x0045E1D0 File Offset: 0x0045D1D0
	public virtual string ᜁ()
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
		return this.ᜃ();
	}

	// Token: 0x06005766 RID: 22374 RVA: 0x0045E214 File Offset: 0x0045D214
	private static bool ᜂ(int A_0)
	{
		if (A_0 != 10)
		{
			if (true)
			{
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
				return A_0 == 13;
			}
		}
		return true;
	}

	// Token: 0x06005767 RID: 22375 RVA: 0x0045E260 File Offset: 0x0045D260
	private static bool ᜁ(int A_0)
	{
		if (A_0 != 32)
		{
			if (true)
			{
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
				return A_0 == 9;
			}
		}
		return true;
	}

	// Token: 0x06005768 RID: 22376 RVA: 0x0045E2AC File Offset: 0x0045D2AC
	private static TextTokenType ᜀ(int A_0)
	{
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
					goto IL_0028;
				default:
					goto IL_0052;
				}
				break;
			case 2:
				return TextTokenType.Space;
			case 3:
				if (spr\u23B2.ᜂ(A_0))
				{
					num = 0;
					continue;
				}
				return TextTokenType.Word;
			}
			goto IL_0020;
			IL_0028:
			num = 2;
			continue;
			IL_0020:
			if (spr\u23B2.ᜁ(A_0))
			{
				goto IL_0028;
			}
			num = 3;
		}
		return TextTokenType.Space;
		IL_0052:
		if (false)
		{
		}
		if (true)
		{
		}
		return TextTokenType.SpecialSymbols;
	}

	// Token: 0x04003DE2 RID: 15842
	private spr\u21A5 ᜀ;

	// Token: 0x04003DE3 RID: 15843
	private bool ᜁ;

	// Token: 0x04003DE4 RID: 15844
	private string ᜂ;

	// Token: 0x04003DE5 RID: 15845
	private TextTokenType ᜃ;
}
