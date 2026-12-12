using System;
using System.Reflection;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000C8C RID: 3212
[DefaultMember("Item")]
internal class spr\u2450
{
	// Token: 0x060063C9 RID: 25545 RVA: 0x004F2CC4 File Offset: 0x004F1CC4
	public spr\u2450()
	{
		this.ᜁ = new int[16];
	}

	// Token: 0x060063CA RID: 25546 RVA: 0x004F2CE4 File Offset: 0x004F1CE4
	public spr\u2450(int A_0)
	{
		int num = 4;
		base..ctor();
		if (A_0 < 0)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue181\ue583\uf685\ue987\ue989\ue58b揄\ue98f", num));
		}
		this.ᜁ = new int[A_0];
	}

	// Token: 0x060063CB RID: 25547 RVA: 0x004F2D28 File Offset: 0x004F1D28
	public int ᜁ()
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
		return this.ᜁ.Length;
	}

	// Token: 0x060063CC RID: 25548 RVA: 0x004F2D6C File Offset: 0x004F1D6C
	public void ᜇ(int A_0)
	{
		int num = 4;
		int num2 = 2;
		int[] array;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 < this.ᜂ)
				{
					num2 = 8;
					continue;
				}
				num2 = 5;
				continue;
			case 1:
				goto IL_00FF;
			case 3:
				goto IL_0078;
			case 4:
				if (true)
				{
				}
				array = new int[A_0];
				num2 = 9;
				continue;
			case 5:
				if (A_0 > 0)
				{
					num2 = 4;
					continue;
				}
				this.ᜁ = new int[16];
				num2 = 1;
				continue;
			case 6:
				num2 = 0;
				continue;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004F;
				default:
					if (false)
					{
					}
					Array.Copy(this.ᜁ, 0, array, 0, this.ᜂ);
					num2 = 3;
					continue;
				}
				break;
			case 8:
				goto IL_0120;
			case 9:
				if (this.ᜂ > 0)
				{
					num2 = 7;
					continue;
				}
				goto IL_0122;
			}
			goto IL_0041;
			IL_004F:
			num2 = 6;
			continue;
			IL_0041:
			if (A_0 != this.ᜁ.Length)
			{
				goto IL_004F;
			}
			return;
		}
		IL_0078:
		goto IL_0122;
		IL_00FF:
		return;
		IL_0120:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf481\ue583\uea85ﶇ\uef89", num));
		IL_0122:
		this.ᜁ = array;
	}

	// Token: 0x060063CD RID: 25549 RVA: 0x004F2EC4 File Offset: 0x004F1EC4
	public int ᜆ()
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
		return this.ᜂ;
	}

	// Token: 0x060063CE RID: 25550 RVA: 0x004F2F08 File Offset: 0x004F1F08
	public bool ᜃ()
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
		return false;
	}

	// Token: 0x060063CF RID: 25551 RVA: 0x004F2F44 File Offset: 0x004F1F44
	public bool ᜄ()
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
		return false;
	}

	// Token: 0x060063D0 RID: 25552 RVA: 0x004F2F80 File Offset: 0x004F1F80
	public bool ᜂ()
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
		return false;
	}

	// Token: 0x060063D1 RID: 25553 RVA: 0x004F2FBC File Offset: 0x004F1FBC
	public object ᜊ()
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
		return this;
	}

	// Token: 0x060063D2 RID: 25554 RVA: 0x004F2FF8 File Offset: 0x004F1FF8
	public int ᜅ(int A_0)
	{
		int num = 18;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_0 >= this.ᜂ)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0011;
				}
				goto Block_3;
			case 1:
				goto IL_006C;
			case 3:
				num2 = 0;
				continue;
			}
			IL_0029:
			if (A_0 >= 0)
			{
				num2 = 3;
				continue;
			}
			break;
			IL_0011:
			goto IL_0029;
		}
		IL_0037:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097", num));
		IL_006C:
		goto IL_0037;
		Block_3:
		if (false)
		{
		}
		return this.ᜁ[A_0];
	}

	// Token: 0x060063D3 RID: 25555 RVA: 0x004F30A4 File Offset: 0x004F20A4
	public void ᜁ(int A_0, int A_1)
	{
		int num = 17;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006C;
			case 1:
				num2 = 2;
				continue;
			case 2:
				if (A_0 >= this.ᜂ)
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0011;
				}
				goto Block_3;
			}
			IL_0029:
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				num2 = 1;
				continue;
			}
			break;
			IL_0011:
			goto IL_0029;
		}
		IL_003F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue68eﾐ\uf792\uf094\uef96", num));
		IL_006C:
		goto IL_003F;
		Block_3:
		if (false)
		{
		}
		this.ᜁ[A_0] = A_1;
	}

	// Token: 0x060063D4 RID: 25556 RVA: 0x004F3150 File Offset: 0x004F2150
	public int ᜂ(int A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜀ(this.ᜂ + 1);
					break;
				}
				if (true)
				{
				}
				num = 2;
				continue;
			case 2:
				goto IL_007A;
			}
			if (this.ᜂ != this.ᜁ.Length)
			{
				break;
			}
			num = 1;
		}
		IL_007A:
		this.ᜁ[this.ᜂ] = A_0;
		return this.ᜂ++;
	}

	// Token: 0x060063D5 RID: 25557 RVA: 0x004F31F8 File Offset: 0x004F21F8
	public int ᜀ(int A_0, int A_1, int A_2)
	{
		int num = 13;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 6;
				continue;
			case 1:
				goto IL_00F6;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				goto IL_007B;
			case 4:
				goto IL_005A;
			case 5:
				if (A_0 >= 0)
				{
					num2 = 7;
					continue;
				}
				goto IL_00EB;
			case 6:
				if (A_1 < 0)
				{
					num2 = 4;
					continue;
				}
				num2 = 9;
				continue;
			case 7:
				num2 = 3;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EB;
				default:
					goto IL_00AE;
				}
				break;
			case 9:
				if (this.ᜂ - A_0 < A_1)
				{
					num2 = 8;
					continue;
				}
				goto IL_012B;
			}
			if (A_0 >= 0)
			{
				num2 = 0;
				continue;
			}
			IL_005A:
			num2 = 5;
			continue;
			IL_00EB:
			num2 = 1;
		}
		IL_007B:
		string text = PdfNamedAction.b("\ue88a\ue28c搜ﾐ\ue792", num);
		goto IL_0125;
		IL_00AE:
		if (false)
		{
		}
		throw new ArgumentException(PdfNamedAction.b("\ue28a\ue38c\ueb8e\uf490\ueb92떔\uf696\uf798ﾚ붜ﲞ캠횢쮤펦", num));
		IL_00F6:
		text = PdfNamedAction.b("\ue28a\ue38c\ueb8e\uf490\ueb92", num);
		IL_0125:
		throw new ArgumentOutOfRangeException(text);
		IL_012B:
		return sprὊ.ᜀ(this.ᜁ, A_0, A_1, A_2);
	}

	// Token: 0x060063D6 RID: 25558 RVA: 0x004F3340 File Offset: 0x004F2340
	public int ᜈ(int A_0)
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
		return this.ᜀ(0, this.ᜆ(), A_0);
	}

	// Token: 0x060063D7 RID: 25559 RVA: 0x004F338C File Offset: 0x004F238C
	public void ᜅ()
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
		Array.Clear(this.ᜁ, 0, this.ᜂ);
		this.ᜂ = 0;
	}

	// Token: 0x060063D8 RID: 25560 RVA: 0x004F33E0 File Offset: 0x004F23E0
	public spr\u2450 ᜇ()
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
		spr\u2450 spr_u = new spr\u2450(this.ᜂ);
		spr_u.ᜂ = this.ᜂ;
		Array.Copy(this.ᜁ, 0, spr_u.ᜁ, 0, this.ᜂ);
		return spr_u;
	}

	// Token: 0x060063D9 RID: 25561 RVA: 0x004F3450 File Offset: 0x004F2450
	public bool ᜄ(int A_0)
	{
		for (;;)
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0073:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				num2 = 0;
				num = 5;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					return true;
				case 1:
					if (num2 >= this.ᜂ)
					{
						num = 2;
						continue;
					}
					num = 4;
					continue;
				case 2:
					return false;
				case 3:
					goto IL_007D;
				case 4:
					if (A_0 == this.ᜁ[num2])
					{
						goto IL_0073;
					}
					num2++;
					if (true)
					{
					}
					num = 3;
					continue;
				case 5:
					goto IL_007D;
				}
				break;
				IL_007D:
				num = 1;
			}
		}
		return true;
	}

	// Token: 0x060063DA RID: 25562 RVA: 0x004F3508 File Offset: 0x004F2508
	private void ᜀ(int A_0)
	{
		int num = 4;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				if (this.ᜁ.Length == 0)
				{
					num = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C9;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 1:
				num2 = this.ᜁ.Length * 2;
				goto IL_00E0;
			case 2:
				return;
			case 3:
				goto IL_00C9;
			case 4:
				if (true)
				{
				}
				break;
			case 5:
				num2 = 16;
				goto IL_00E0;
			case 6:
				if (num3 < A_0)
				{
					num = 8;
					continue;
				}
				goto IL_00B5;
			case 7:
				goto IL_00B5;
			case 8:
				num3 = A_0;
				num = 7;
				continue;
			case 9:
				num = 0;
				continue;
			}
			if (this.ᜁ.Length < A_0)
			{
				num = 9;
				continue;
			}
			break;
			IL_00B5:
			this.ᜇ(num3);
			num = 2;
			continue;
			IL_00C9:
			num = 1;
			continue;
			IL_00E0:
			num3 = num2;
			num = 6;
		}
	}

	// Token: 0x060063DB RID: 25563 RVA: 0x004F3618 File Offset: 0x004F2618
	public int ᜉ(int A_0)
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
		return Array.IndexOf<int>(this.ᜁ, A_0, 0, this.ᜂ);
	}

	// Token: 0x060063DC RID: 25564 RVA: 0x004F3668 File Offset: 0x004F2668
	public int ᜆ(int A_0, int A_1)
	{
		int num = 19;
		if (A_1 > this.ᜂ)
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
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue290\ue792\uf494\ue596\ued98튚\uf39cﮞ쒠\udba2", num));
			}
		}
		return Array.IndexOf<int>(this.ᜁ, A_0, A_1, this.ᜂ - A_1);
	}

	// Token: 0x060063DD RID: 25565 RVA: 0x004F36E0 File Offset: 0x004F26E0
	public int ᜂ(int A_0, int A_1, int A_2)
	{
		int num = 10;
		if (A_1 + A_2 > this.ᜂ)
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
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ueb87\ue589曆\ue08d\ue48f", num));
			}
		}
		if (true)
		{
		}
		return Array.IndexOf<int>(this.ᜁ, A_0, A_1, A_2);
	}

	// Token: 0x060063DE RID: 25566 RVA: 0x004F3754 File Offset: 0x004F2754
	public void ᜀ(int A_0, int A_1)
	{
		int num = 7;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00C6;
			case 1:
				num2 = 9;
				continue;
			case 2:
				this.ᜀ(this.ᜂ + 1);
				num2 = 8;
				continue;
			case 3:
				if (this.ᜂ == this.ᜁ.Length)
				{
					num2 = 2;
					continue;
				}
				goto IL_0064;
			case 4:
				if (A_0 < this.ᜂ)
				{
					num2 = 7;
					continue;
				}
				goto IL_0140;
			case 6:
				goto IL_010C;
			case 7:
				Array.Copy(this.ᜁ, A_0, this.ᜁ, A_0 + 1, this.ᜂ - A_0);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C6;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 8:
				goto IL_0064;
			case 9:
				if (A_0 > this.ᜂ)
				{
					num2 = 0;
					continue;
				}
				num2 = 3;
				continue;
			}
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				num2 = 1;
				continue;
			}
			break;
			IL_0064:
			num2 = 4;
		}
		IL_00C6:
		goto IL_010E;
		IL_010C:
		goto IL_0140;
		IL_010E:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uec84\ue986\ued88\uee8a\uf58c", num));
		IL_0140:
		this.ᜁ[A_0] = A_1;
		this.ᜂ++;
	}

	// Token: 0x060063DF RID: 25567 RVA: 0x004F38B8 File Offset: 0x004F28B8
	public int ᜃ(int A_0)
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
		return this.ᜁ(A_0, this.ᜂ - 1, this.ᜂ);
	}

	// Token: 0x060063E0 RID: 25568 RVA: 0x004F3908 File Offset: 0x004F2908
	public int ᜃ(int A_0, int A_1)
	{
		int num = 13;
		if (A_1 >= this.ᜂ)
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
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf88a歷\uee8e\ue390\ue792\udc94練ﶘﺚ\ue59c", num));
			}
		}
		return this.ᜁ(A_0, A_1, A_1 + 1);
	}

	// Token: 0x060063E1 RID: 25569 RVA: 0x004F3978 File Offset: 0x004F2978
	public int ᜁ(int A_0, int A_1, int A_2)
	{
		int num = 5;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0175;
			case 1:
				if (A_1 < this.ᜂ)
				{
					goto IL_01B0;
				}
				goto IL_01BD;
			case 2:
				if (A_2 > A_1 + 1)
				{
					num2 = 6;
					continue;
				}
				goto IL_01E4;
			case 3:
				num2 = 13;
				continue;
			case 4:
				if (A_1 >= 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_0175;
			case 5:
				num2 = 11;
				continue;
			case 6:
				goto IL_01BD;
			case 7:
				if (A_1 >= 0)
				{
					num2 = 8;
					continue;
				}
				num2 = 16;
				continue;
			case 8:
				num2 = 15;
				continue;
			case 9:
				return -1;
			case 10:
				if (A_1 < this.ᜂ)
				{
					num2 = 5;
					continue;
				}
				num2 = 14;
				continue;
			case 11:
				goto IL_0126;
			case 13:
				if (A_2 >= 0)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01B0;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 14:
				goto IL_00FE;
			case 15:
				goto IL_00E3;
			case 16:
				goto IL_0147;
			case 17:
				num2 = 2;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜂ == 0)
			{
				num2 = 9;
				continue;
			}
			num2 = 4;
			continue;
			IL_0175:
			num2 = 7;
			continue;
			IL_01B0:
			num2 = 17;
			continue;
			IL_01BD:
			num2 = 10;
		}
		return -1;
		IL_00E3:
		string text = PdfNamedAction.b("\ue082\uea84\uf286\ue788ﾊ", num);
		goto IL_0136;
		IL_00FE:
		string text2 = PdfNamedAction.b("\uf082\uf184\ue686ﮈﾊ쒌\ue18e\uf590\uf692\ued94", num);
		goto IL_0196;
		IL_0126:
		text2 = PdfNamedAction.b("\ue082\uea84\uf286\ue788ﾊ", num);
		goto IL_0196;
		IL_0136:
		throw new ArgumentOutOfRangeException(text);
		IL_0147:
		text = PdfNamedAction.b("\uf082\uf184\ue686ﮈﾊ쒌\ue18e\uf590\uf692\ued94", num);
		goto IL_0136;
		IL_0196:
		throw new ArgumentOutOfRangeException(text2);
		IL_01E4:
		return Array.LastIndexOf<int>(this.ᜁ, A_0, A_1, A_2);
	}

	// Token: 0x060063E2 RID: 25570 RVA: 0x004F3B78 File Offset: 0x004F2B78
	public void ᜆ(int A_0)
	{
		for (;;)
		{
			IL_0014:
			int num = this.ᜉ(A_0);
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0058:
				if (true)
				{
				}
				this.ᜁ(num);
				num2 = 2;
				break;
			default:
				if (false)
				{
				}
				num2 = 0;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= 0)
					{
						num2 = 1;
						continue;
					}
					return;
				case 1:
					goto IL_0056;
				case 2:
					return;
				}
				goto IL_0014;
			}
			IL_0056:
			goto IL_0058;
		}
	}

	// Token: 0x060063E3 RID: 25571 RVA: 0x004F3BF8 File Offset: 0x004F2BF8
	public void ᜁ(int A_0)
	{
		int num = 11;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00C7;
			case 1:
				goto IL_00C5;
			case 2:
				if (A_0 >= this.ᜂ)
				{
					num2 = 1;
					continue;
				}
				this.ᜂ--;
				num2 = 6;
				continue;
			case 3:
				goto IL_00EF;
			case 4:
				num2 = 2;
				continue;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C7;
				}
				if (false)
				{
				}
				if (A_0 < this.ᜂ)
				{
					num2 = 0;
					continue;
				}
				goto IL_00F1;
			}
			if (A_0 >= 0)
			{
				num2 = 4;
				continue;
			}
			break;
			IL_00C7:
			Array.Copy(this.ᜁ, A_0 + 1, this.ᜁ, A_0, this.ᜂ - A_0);
			num2 = 3;
		}
		IL_0092:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue088\ue58a\ue98c\uea8e\ue990", num));
		IL_00C5:
		goto IL_0092;
		IL_00EF:
		IL_00F1:
		if (true)
		{
		}
		this.ᜁ[this.ᜂ] = 0;
	}

	// Token: 0x060063E4 RID: 25572 RVA: 0x004F3D0C File Offset: 0x004F2D0C
	public void ᜅ(int A_0, int A_1)
	{
		int num = 10;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 14;
				continue;
			case 1:
				goto IL_0179;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0119;
				default:
				{
					if (false)
					{
					}
					int num3;
					if (num3 <= this.ᜂ)
					{
						num2 = 1;
						continue;
					}
					this.ᜁ[--num3] = 0;
					num2 = 5;
					continue;
				}
				}
				break;
			case 3:
				goto IL_0216;
			case 4:
				Array.Copy(this.ᜁ, A_0 + A_1, this.ᜁ, A_0, this.ᜂ - A_0);
				num2 = 15;
				continue;
			case 5:
				goto IL_013B;
			case 6:
				if (this.ᜂ - A_0 < A_1)
				{
					num2 = 13;
					continue;
				}
				goto IL_0119;
			case 7:
				if (A_1 < 0)
				{
					num2 = 12;
					continue;
				}
				if (true)
				{
				}
				num2 = 6;
				continue;
			case 8:
				if (A_0 >= 0)
				{
					num2 = 0;
					continue;
				}
				num2 = 3;
				continue;
			case 10:
				num2 = 7;
				continue;
			case 11:
				if (A_0 < this.ᜂ)
				{
					num2 = 4;
					continue;
				}
				goto IL_013B;
			case 12:
				goto IL_00FA;
			case 13:
				goto IL_0206;
			case 14:
				goto IL_00CD;
			case 15:
				goto IL_013B;
			case 16:
				if (A_1 > 0)
				{
					num2 = 17;
					continue;
				}
				return;
			case 17:
			{
				int num3 = this.ᜂ;
				this.ᜂ -= A_1;
				num2 = 11;
				continue;
			}
			}
			if (A_0 >= 0)
			{
				num2 = 10;
				continue;
			}
			IL_00FA:
			num2 = 8;
			continue;
			IL_0119:
			num2 = 16;
			continue;
			IL_013B:
			num2 = 2;
		}
		IL_00CD:
		string text = PdfNamedAction.b("\ueb87\ue589曆\ue08d\ue48f", num);
		goto IL_017E;
		IL_0179:
		return;
		IL_017E:
		throw new ArgumentOutOfRangeException(text);
		IL_0206:
		throw new ArgumentException(PdfNamedAction.b("\ue187\ue489\ue88b\ueb8d\ue88f늑\uf593\uf895ﲗ몙ﾛ\uf19d햟첡킣", num));
		IL_0216:
		text = PdfNamedAction.b("\ue187\ue489\ue88b\ueb8d\ue88f", num);
		goto IL_017E;
	}

	// Token: 0x060063E5 RID: 25573 RVA: 0x004F3F44 File Offset: 0x004F2F44
	public void ᜀ()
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
		this.ᜄ(0, this.ᜆ());
	}

	// Token: 0x060063E6 RID: 25574 RVA: 0x004F3F8C File Offset: 0x004F2F8C
	public void ᜄ(int A_0, int A_1)
	{
		int num = 14;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_009C;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AC;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 2:
				goto IL_00E1;
			case 3:
				num2 = 5;
				continue;
			case 4:
				if (this.ᜂ - A_0 < A_1)
				{
					num2 = 2;
					continue;
				}
				goto IL_012B;
			case 5:
				if (A_1 < 0)
				{
					num2 = 6;
					continue;
				}
				num2 = 4;
				continue;
			case 6:
				goto IL_0052;
			case 7:
				goto IL_00F6;
			case 9:
				if (A_0 >= 0)
				{
					num2 = 1;
					continue;
				}
				if (true)
				{
				}
				num2 = 7;
				continue;
			}
			if (A_0 >= 0)
			{
				num2 = 3;
				continue;
			}
			IL_0052:
			num2 = 9;
		}
		IL_009C:
		string text = PdfNamedAction.b("\uef8b\ue18d\ue58fﲑ\ue093", num);
		goto IL_0125;
		IL_00AC:
		throw new ArgumentException(PdfNamedAction.b("\ue58b\ue08d\uf48f\uf791\uec93뚕聯\uf499\uf89b뺝쎟춡톣좥\udca7", num));
		IL_00E1:
		goto IL_00AC;
		IL_00F6:
		text = PdfNamedAction.b("\ue58b\ue08d\uf48f\uf791\uec93", num);
		IL_0125:
		throw new ArgumentOutOfRangeException(text);
		IL_012B:
		Array.Reverse(this.ᜁ, A_0, A_1);
	}

	// Token: 0x060063E7 RID: 25575 RVA: 0x004F40D4 File Offset: 0x004F30D4
	public void ᜉ()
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
		this.ᜂ(0, this.ᜆ());
	}

	// Token: 0x060063E8 RID: 25576 RVA: 0x004F411C File Offset: 0x004F311C
	public void ᜂ(int A_0, int A_1)
	{
		int num = 3;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜂ - A_0 < A_1)
				{
					num2 = 6;
					continue;
				}
				goto IL_012B;
			case 1:
				if (A_0 >= 0)
				{
					num2 = 2;
					continue;
				}
				num2 = 9;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B4;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 3:
				num2 = 7;
				continue;
			case 4:
				goto IL_00A4;
			case 5:
				goto IL_005A;
			case 6:
				goto IL_00E9;
			case 7:
				if (A_1 < 0)
				{
					num2 = 5;
					continue;
				}
				num2 = 0;
				continue;
			case 9:
				goto IL_00F6;
			}
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				num2 = 3;
				continue;
			}
			IL_005A:
			num2 = 1;
		}
		IL_00A4:
		string text = PdfNamedAction.b("\ue280\uec82\uf084\ue986ﶈ", num);
		goto IL_0125;
		IL_00B4:
		throw new ArgumentException(PdfNamedAction.b("\ue880\ued82\ue184\ue286\uf188ꮊ\uec8c\ue18e\uf590뎒\uf694\uf896\uec98\uf59a\ue99c", num));
		IL_00E9:
		goto IL_00B4;
		IL_00F6:
		text = PdfNamedAction.b("\ue880\ued82\ue184\ue286\uf188", num);
		IL_0125:
		throw new ArgumentOutOfRangeException(text);
		IL_012B:
		Array.Sort<int>(this.ᜁ, A_0, A_1);
	}

	// Token: 0x060063E9 RID: 25577 RVA: 0x004F4264 File Offset: 0x004F3264
	public int[] ᜌ()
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
		int[] array = new int[this.ᜂ];
		Array.Copy(this.ᜁ, 0, array, 0, this.ᜂ);
		return array;
	}

	// Token: 0x060063EA RID: 25578 RVA: 0x004F42C0 File Offset: 0x004F32C0
	public void ᜈ()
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
		this.ᜇ(this.ᜂ);
	}

	// Token: 0x060063EB RID: 25579 RVA: 0x004F4308 File Offset: 0x004F3308
	public virtual string ᜋ()
	{
		int num = 14;
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num2 = 0;
			int num3 = 6;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					stringBuilder.Append(PdfNamedAction.b("겋", num));
					num3 = 5;
					continue;
				case 1:
					goto IL_00AC;
				case 2:
					goto IL_00E7;
				case 3:
					if (num2 < this.ᜆ() - 1)
					{
						num3 = 0;
						continue;
					}
					goto IL_003F;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (num2 >= this.ᜆ())
						{
							num3 = 2;
							continue;
						}
						stringBuilder.Append(this.ᜅ(num2));
						num3 = 3;
						continue;
					}
					break;
				case 5:
					goto IL_003F;
				case 6:
					goto IL_00AC;
				}
				break;
				IL_003F:
				if (true)
				{
				}
				num2++;
				num3 = 1;
				continue;
				IL_00AC:
				num3 = 4;
			}
		}
		IL_00E7:
		return stringBuilder.ToString();
	}

	// Token: 0x040044CC RID: 17612
	private const int ᜀ = 16;

	// Token: 0x040044CD RID: 17613
	private int[] ᜁ;

	// Token: 0x040044CE RID: 17614
	private int ᜂ;
}
