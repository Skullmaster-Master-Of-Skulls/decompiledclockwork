using System;
using System.Collections.Generic;
using System.Reflection;
using Spire.Pdf.Actions;
using Spire.Pdf.IO;

// Token: 0x02000471 RID: 1137
[DefaultMember("Item")]
internal class sprᦄ
{
	// Token: 0x06001D7C RID: 7548 RVA: 0x001694F4 File Offset: 0x001684F4
	internal sprᦄ.ᜀ ᜀ(int A_0)
	{
		int num = 13;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0065;
		}
		if (false)
		{
		}
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0097;
			case 1:
				num2 = 2;
				continue;
			case 2:
				if (A_0 > this.ᜀ.Count)
				{
					num2 = 0;
					continue;
				}
				goto IL_0099;
			case 3:
				if (true)
				{
				}
				break;
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 1;
		}
		IL_0097:
		goto IL_0065;
		IL_0099:
		return this.ᜀ[A_0];
		IL_0065:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue28a\ue38c\ueb8e\uf490\ueb92", num));
	}

	// Token: 0x06001D7D RID: 7549 RVA: 0x001695A8 File Offset: 0x001685A8
	internal int ᜀ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x06001D7E RID: 7550 RVA: 0x001695F0 File Offset: 0x001685F0
	internal sprᦄ()
	{
	}

	// Token: 0x06001D7F RID: 7551 RVA: 0x00169610 File Offset: 0x00168610
	internal void ᜃ(spr\u23E2 A_0)
	{
		int num = 10;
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
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0075;
				case 1:
					A_0 = (A_0 as sprℓ).ᜀ();
					num2 = 0;
					continue;
				case 2:
					goto IL_0054;
				case 4:
					if (A_0 is sprℓ)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					goto IL_00AD;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 4;
				}
			}
			IL_0075:
			IL_00AD:
			this.ᜀ.Add(new sprᦄ.ᜀ(A_0));
			this.ᜁ = this.ᜀ.Count - 1;
			A_0.ᜀ(PrimitiveStatus.Referenced);
			return;
		}
		}
		IL_0054:
		throw new ArgumentNullException(PdfNamedAction.b("\ued87\ue689\ue98b\ue38d\uf58fﲑ\ue093", num));
	}

	// Token: 0x06001D80 RID: 7552 RVA: 0x001696F8 File Offset: 0x001686F8
	internal void ᜀ(spr\u23E2 A_0, spr\u1A7C A_1)
	{
		int num = 19;
		for (;;)
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00C8;
				case 1:
					goto IL_00F4;
				case 3:
					if (A_0 is sprℓ)
					{
						num2 = 5;
						continue;
					}
					goto IL_00F9;
				case 4:
					goto IL_004D;
				case 5:
					A_0 = (A_0 as sprℓ).ᜀ();
					num2 = 0;
					continue;
				case 6:
					if (true)
					{
					}
					if (spr\u1A7C.ᜁ(A_1, null))
					{
						num2 = 1;
						continue;
					}
					num2 = 3;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 6;
				}
			}
			IL_00F4:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0082;
			}
		}
		IL_004D:
		throw new ArgumentNullException(PdfNamedAction.b("\uf490ﾒ\uf094殺ﲘ\uf59a\ue99c", num));
		IL_0082:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue390\uf692\uf394\uf296\ueb98ﺚ\uf39cﲞ쒠", num));
		IL_00C8:
		IL_00F9:
		sprᦄ.ᜀ ᜀ = new sprᦄ.ᜀ(A_0, A_1);
		this.ᜀ.Add(ᜀ);
	}

	// Token: 0x06001D81 RID: 7553 RVA: 0x00169814 File Offset: 0x00168814
	internal bool ᜁ(spr\u23E2 A_0)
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
		return this.ᜀ(A_0) >= 0;
	}

	// Token: 0x06001D82 RID: 7554 RVA: 0x00169860 File Offset: 0x00168860
	internal bool ᜁ(spr\u1A7C A_0)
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
		int num = this.ᜀ(A_0);
		return num >= 0;
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x001698AC File Offset: 0x001688AC
	internal spr\u1A7C ᜁ(int A_0)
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
		sprᦄ.ᜀ ᜀ = this.ᜀ[A_0];
		return ᜀ.ᜄ();
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x001698FC File Offset: 0x001688FC
	internal spr\u1A7C ᜀ(spr\u23E2 A_0, out bool A_1)
	{
		int num;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			spr\u1A7C spr_u1A7C;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					return spr_u1A7C;
				case 1:
					A_1 = true;
					spr_u1A7C = null;
					num = 2;
					continue;
				case 2:
					return spr_u1A7C;
				case 3:
				{
					if (num2 < 0)
					{
						num = 1;
						continue;
					}
					if (true)
					{
					}
					A_1 = false;
					sprᦄ.ᜀ ᜀ = this.ᜀ[num2];
					spr_u1A7C = ᜀ.ᜄ();
					num = 0;
					continue;
				}
				}
				goto IL_0034;
			}
			return spr_u1A7C;
		}
		default:
			if (false)
			{
			}
			break;
		}
		IL_0034:
		num2 = this.ᜀ(A_0);
		num = 3;
		goto IL_001E;
	}

	// Token: 0x06001D85 RID: 7557 RVA: 0x001699A0 File Offset: 0x001689A0
	internal spr\u23E2 ᜂ(int A_0)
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
		return this.ᜀ[A_0].ᜂ();
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x001699EC File Offset: 0x001689EC
	internal int ᜂ(spr\u1A7C A_0)
	{
		for (;;)
		{
			for (;;)
			{
				this.ᜁ = -1;
				int num = this.ᜀ.Count - 1;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00DD;
					case 1:
					{
						if (num < 0)
						{
							num2 = 0;
							continue;
						}
						sprᦄ.ᜀ ᜀ = this.ᜀ[num];
						num2 = 5;
						continue;
					}
					case 2:
						goto IL_00BB;
					case 3:
						this.ᜁ = num;
						num2 = 6;
						continue;
					case 4:
						goto IL_00BB;
					case 5:
					{
						sprᦄ.ᜀ ᜀ;
						if (spr\u1A7C.ᜁ(ᜀ.ᜄ(), A_0))
						{
							num2 = 3;
							continue;
						}
						num--;
						num2 = 2;
						continue;
					}
					case 6:
						goto IL_006A;
					}
					break;
					IL_00BB:
					if (true)
					{
					}
					num2 = 1;
				}
			}
			IL_006A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0080;
			}
		}
		IL_0080:
		if (false)
		{
		}
		IL_00DD:
		return this.ᜁ;
	}

	// Token: 0x06001D87 RID: 7559 RVA: 0x00169AE0 File Offset: 0x00168AE0
	internal bool ᜀ(spr\u23E2 A_0, spr\u1A7C A_1, out bool A_2)
	{
		int num = 16;
		int num2 = 8;
		for (;;)
		{
			if (true)
			{
			}
			bool flag;
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 1:
				if (spr\u1A7C.ᜁ(A_1, null))
				{
					num2 = 11;
					continue;
				}
				flag = true;
				A_2 = true;
				this.ᜁ = this.ᜀ(A_0);
				num2 = 10;
				continue;
			case 2:
			{
				sprᦄ.ᜀ ᜀ;
				if (spr\u1A7C.ᜀ(ᜀ.ᜄ(), null))
				{
					num2 = 3;
					continue;
				}
				ᜀ.ᜀ(A_1);
				num2 = 4;
				continue;
			}
			case 3:
				flag = false;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				break;
			case 4:
				return flag;
			case 5:
			{
				if (this.ᜁ >= this.ᜀ.Count)
				{
					num2 = 6;
					continue;
				}
				sprᦄ.ᜀ ᜀ = this.ᜀ[this.ᜁ];
				num2 = 2;
				continue;
			}
			case 6:
				goto IL_0138;
			case 7:
				return flag;
			case 9:
				goto IL_006A;
			case 10:
				if (this.ᜁ >= 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_0138;
			case 11:
				goto IL_00F1;
			case 12:
				return flag;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 1;
			continue;
			IL_0138:
			flag = false;
			A_2 = false;
			num2 = 7;
		}
		IL_006A:
		throw new ArgumentNullException(PdfNamedAction.b("\ue18d\uf28f\uf891", num));
		IL_00F1:
		throw new ArgumentNullException(PdfNamedAction.b("ﲍ\uf58f\uf491\uf193\ue495ﶗ\uf499ﾛﮝ", num));
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x00169C98 File Offset: 0x00168C98
	internal int ᜂ(spr\u23E2 A_0)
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
		return this.ᜀ(A_0);
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x00169CDC File Offset: 0x00168CDC
	internal void ᜀ(int A_0, spr\u23E2 A_1)
	{
		int num = 15;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006A;
			case 1:
				num2 = 5;
				continue;
			case 3:
				if (A_0 >= 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_00B1;
			case 4:
				goto IL_0085;
			case 5:
				if (A_0 > this.ᜀ())
				{
					num2 = 4;
					continue;
				}
				goto IL_00C5;
			}
			if (A_1 == null)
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
					num2 = 0;
					continue;
				}
			}
			num2 = 3;
		}
		IL_006A:
		throw new ArgumentNullException(PdfNamedAction.b("\ue38c\uea8e\ue690\udc92\uf794ﶖ", num));
		IL_0085:
		IL_00B1:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue28c\ue38e\uf590\udc92\uf794ﶖﲘ\uf89a\ue99c횞쾠잢삤\udfa6", num));
		IL_00C5:
		sprᦄ.ᜀ ᜀ = this.ᜀ[A_0];
		ᜀ.ᜀ(A_1);
	}

	// Token: 0x06001D8A RID: 7562 RVA: 0x00169DC4 File Offset: 0x00168DC4
	internal void ᜀ(spr\u23E2 A_0, spr\u23E2 A_1)
	{
		int num = 11;
		int num2 = 5;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003F;
			case 1:
				goto IL_0081;
			case 2:
				if (num3 < 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_00F5;
			case 3:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				num3 = this.ᜂ(A_0);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003F;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 4:
				goto IL_00F3;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_003F:
		throw new ArgumentNullException(PdfNamedAction.b("\ue688\ue78a\ue98c삎\uf390漣", num));
		IL_0081:
		throw new ArgumentException(PdfNamedAction.b("\uea88\uea8a\ue38c꾎ﾐﲒ\ue194랖\ueb98ﺚ\uef9c爵욠쪢횤펦첨\ud9aa趬캮\udfb0鎲\udab4햶편\udeba\udebc쮾\uefc0", num), PdfNamedAction.b("\ue688\ue78a\ue98c삎\uf390漣", num));
		IL_00F3:
		throw new ArgumentNullException(PdfNamedAction.b("\ue788\uee8a戴삎\uf390漣", num));
		IL_00F5:
		this.ᜀ(num3, A_1);
	}

	// Token: 0x06001D8B RID: 7563 RVA: 0x00169ED0 File Offset: 0x00168ED0
	private int ᜀ(spr\u23E2 A_0)
	{
		int num;
		for (;;)
		{
			IL_0040:
			num = -1;
			int num2 = this.ᜀ() - 1;
			int num3 = 6;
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
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						goto IL_00AF;
					case 1:
						return num;
					case 2:
					{
						if (num2 < 0)
						{
							num3 = 1;
							continue;
						}
						sprᦄ.ᜀ ᜀ = this.ᜀ[num2];
						num3 = 4;
						continue;
					}
					case 3:
						num = num2;
						goto IL_0077;
					case 4:
					{
						sprᦄ.ᜀ ᜀ;
						if (ᜀ.ᜂ() == A_0)
						{
							num3 = 3;
							continue;
						}
						num2--;
						num3 = 0;
						continue;
					}
					case 5:
						return num;
					case 6:
						goto IL_00AF;
					}
					goto IL_0040;
					IL_00AF:
					num3 = 2;
					continue;
				}
				IL_0077:
				num3 = 5;
			}
		}
		return num;
	}

	// Token: 0x06001D8C RID: 7564 RVA: 0x00169FAC File Offset: 0x00168FAC
	private int ᜀ(spr\u1A7C A_0)
	{
		int num;
		for (;;)
		{
			IL_0048:
			num = -1;
			int num2 = this.ᜀ() - 1;
			int num3 = 1;
			for (;;)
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
					switch (num3)
					{
					case 0:
					{
						if (num2 < 0)
						{
							num3 = 4;
							continue;
						}
						sprᦄ.ᜀ ᜀ = this.ᜀ[num2];
						num3 = 6;
						continue;
					}
					case 1:
						goto IL_00B4;
					case 2:
						num = num2;
						goto IL_0077;
					case 3:
						return num;
					case 4:
						return num;
					case 5:
						goto IL_00B4;
					case 6:
					{
						sprᦄ.ᜀ ᜀ;
						if (spr\u1A7C.ᜁ(ᜀ.ᜄ(), A_0))
						{
							num3 = 2;
							continue;
						}
						num2--;
						num3 = 5;
						continue;
					}
					}
					goto IL_0048;
					IL_00B4:
					num3 = 0;
					continue;
				}
				IL_0077:
				num3 = 3;
			}
		}
		return num;
	}

	// Token: 0x040019A3 RID: 6563
	private List<sprᦄ.ᜀ> ᜀ = new List<sprᦄ.ᜀ>();

	// Token: 0x040019A4 RID: 6564
	private int ᜁ;

	// Token: 0x02000472 RID: 1138
	internal class ᜀ
	{
		// Token: 0x06001D8D RID: 7565 RVA: 0x0016A08C File Offset: 0x0016908C
		internal bool ᜀ()
		{
			bool flag;
			for (;;)
			{
				for (;;)
				{
					flag = this.ᜀ;
					sprᠶ sprᠶ = this.ᜂ() as sprᠶ;
					if (true)
					{
					}
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							flag |= sprᠶ.ᜀ();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						case 1:
							return flag;
						case 2:
							if (sprᠶ != null)
							{
								num = 0;
								continue;
							}
							return flag;
						}
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x0016A118 File Offset: 0x00169118
		internal spr\u1A7C ᜄ()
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

		// Token: 0x06001D8F RID: 7567 RVA: 0x0016A15C File Offset: 0x0016915C
		internal spr\u23E2 ᜂ()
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

		// Token: 0x06001D90 RID: 7568 RVA: 0x0016A1A0 File Offset: 0x001691A0
		internal void ᜀ(spr\u23E2 A_0)
		{
			int num = 6;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (A_0 != null)
				{
					this.ᜁ = A_0;
					return;
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("쮃\ue485\ue287\uef89\uef8b揄", num));
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0016A204 File Offset: 0x00169204
		internal ᜀ(spr\u23E2 A_0)
		{
			int num = 1;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ၾ\ue380\ue982", num));
			}
			this.ᜁ = A_0;
			this.ᜀ = true;
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x0016A248 File Offset: 0x00169248
		internal ᜀ(spr\u23E2 A_0, spr\u1A7C A_1)
		{
			int num = 13;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue48a\uef8c\ue58e", num));
			}
			if (spr\u1A7C.ᜁ(A_1, null))
			{
				throw new ArgumentNullException(PdfNamedAction.b("力\ue88c\ue98e\uf490\ue192\uf094練滛ﺚ", num));
			}
			this.ᜁ = A_0;
			this.ᜂ = A_1;
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0016A2AC File Offset: 0x001692AC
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
			this.ᜀ = true;
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x0016A2F0 File Offset: 0x001692F0
		internal void ᜀ(spr\u1A7C A_0)
		{
			int num = 17;
			int num2 = 1;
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
						goto IL_009A;
					}
					break;
				case 2:
					goto IL_0042;
				case 3:
					if (spr\u1A7C.ᜀ(this.ᜂ, null))
					{
						num2 = 0;
						continue;
					}
					goto IL_00C0;
				}
				IL_0029:
				if (spr\u1A7C.ᜁ(A_0, null))
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				num2 = 3;
				continue;
				goto IL_0029;
			}
			IL_0042:
			throw new ArgumentNullException(PdfNamedAction.b("ﶎ\uf490\uf592\uf094\ue596ﲘ\uf59aﺜ爵", num));
			IL_009A:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("\udb8e戀\uf692떔\uf896ﮘ\uf19a\uf89cﲞ햠莢춤욦\udaa8讪\ud9ac잮풰鎲잴튶\udfb8\udeba쾼\udabe꿀ꃂꃄ\ue7c6ꯈ\ua4ca료ꇎ뗐\uf3d2ꇔ룖律닚\ua9dc\uf1de", num), PdfNamedAction.b("ﶎ\uf490\uf592\uf094\ue596ﲘ\uf59aﺜ爵", num));
			IL_00C0:
			this.ᜂ = A_0;
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x0016A3C4 File Offset: 0x001693C4
		public virtual string ᜁ()
		{
			int num = 5;
			string text;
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
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0077;
					case 1:
						goto IL_008C;
					case 2:
						if (true)
						{
						}
						break;
					case 3:
						num2 = 1;
						continue;
					}
					if (!spr\u1A7C.ᜀ(this.ᜂ, null))
					{
						num2 = 3;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_008C:
				text = string.Empty;
				goto IL_0093;
			}
			}
			IL_0077:
			text = this.ᜂ.ToString();
			IL_0093:
			return text + PdfNamedAction.b("ꎂ뾄Ꞇ", num) + this.ᜂ().GetType().Name;
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x0016A48C File Offset: 0x0016948C
		public static bool ᜁ(sprᦄ.ᜀ A_0, object A_1)
		{
			bool flag;
			for (;;)
			{
				for (;;)
				{
					flag = false;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return flag;
						case 1:
							if (sprᦄ.ᜀ.ᜀ(A_0, null))
							{
								num = 2;
								continue;
							}
							return flag;
						case 2:
							flag = A_0.Equals(A_1);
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
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x0016A50C File Offset: 0x0016950C
		public static bool ᜀ(sprᦄ.ᜀ A_0, object A_1)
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
			return !sprᦄ.ᜀ.ᜁ(A_0, A_1);
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x0016A554 File Offset: 0x00169554
		public virtual bool ᜀ(object A_0)
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return flag;
					case 1:
						if (A_0 != null)
						{
							num = 3;
							continue;
						}
						return flag;
					case 2:
					{
						sprᦄ.ᜀ ᜀ;
						if (sprᦄ.ᜀ.ᜀ(ᜀ, null))
						{
							num = 7;
							continue;
						}
						return flag;
					}
					case 3:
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
							spr\u23E2 spr_u23E = A_0 as spr\u23E2;
							sprᦄ.ᜀ ᜀ = A_0 as sprᦄ.ᜀ;
							num = 5;
							continue;
						}
						}
						break;
					case 4:
					{
						spr\u23E2 spr_u23E;
						flag = this.ᜂ() == spr_u23E;
						num = 0;
						continue;
					}
					case 5:
					{
						spr\u23E2 spr_u23E;
						if (spr_u23E != null)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						num = 2;
						continue;
					}
					case 6:
						return flag;
					case 7:
					{
						sprᦄ.ᜀ ᜀ;
						flag = ᜀ.ᜂ() == this.ᜂ();
						num = 6;
						continue;
					}
					}
					break;
				}
			}
			return flag;
		}

		// Token: 0x040019A5 RID: 6565
		private bool ᜀ;

		// Token: 0x040019A6 RID: 6566
		private spr\u23E2 ᜁ;

		// Token: 0x040019A7 RID: 6567
		private spr\u1A7C ᜂ;
	}
}
