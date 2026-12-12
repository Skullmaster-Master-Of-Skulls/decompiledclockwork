using System;
using System.Reflection;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020009A3 RID: 2467
[DefaultMember("Item")]
internal class sprᦴ
{
	// Token: 0x06004BE6 RID: 19430 RVA: 0x003C669C File Offset: 0x003C569C
	public sprᦴ()
	{
		this.ᜁ = new byte[16];
	}

	// Token: 0x06004BE7 RID: 19431 RVA: 0x003C66BC File Offset: 0x003C56BC
	public sprᦴ(int A_0)
	{
		int num = 1;
		base..ctor();
		if (A_0 < 0)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("᱾\ue080\uf382\ue484\ue486\ue088ﾊ\uf48c", num));
		}
		this.ᜁ = new byte[A_0];
	}

	// Token: 0x06004BE8 RID: 19432 RVA: 0x003C6700 File Offset: 0x003C5700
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

	// Token: 0x06004BE9 RID: 19433 RVA: 0x003C6744 File Offset: 0x003C5744
	public void ᜃ(int A_0)
	{
		int num = 17;
		int num2 = 8;
		byte[] array;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				array = new byte[A_0];
				num2 = 4;
				continue;
			case 1:
				goto IL_00FF;
			case 2:
				Array.Copy(this.ᜁ, 0, array, 0, this.ᜂ);
				num2 = 6;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0061;
				default:
					goto IL_00CD;
				}
				break;
			case 4:
				if (this.ᜂ > 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0122;
			case 5:
				goto IL_0061;
			case 6:
				goto IL_0082;
			case 7:
				if (A_0 > 0)
				{
					num2 = 0;
					continue;
				}
				this.ᜁ = new byte[16];
				num2 = 1;
				continue;
			case 9:
				if (A_0 < this.ᜂ)
				{
					num2 = 3;
					continue;
				}
				num2 = 7;
				continue;
			}
			if (A_0 != this.ᜁ.Length)
			{
				num2 = 5;
				continue;
			}
			return;
			IL_0061:
			num2 = 9;
		}
		IL_0082:
		goto IL_0122;
		IL_00CD:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("年\uf090ﾒ\ue094\uf296", num));
		IL_00FF:
		return;
		IL_0122:
		this.ᜁ = array;
	}

	// Token: 0x06004BEA RID: 19434 RVA: 0x003C689C File Offset: 0x003C589C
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

	// Token: 0x06004BEB RID: 19435 RVA: 0x003C68E0 File Offset: 0x003C58E0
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

	// Token: 0x06004BEC RID: 19436 RVA: 0x003C691C File Offset: 0x003C591C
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

	// Token: 0x06004BED RID: 19437 RVA: 0x003C6958 File Offset: 0x003C5958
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

	// Token: 0x06004BEE RID: 19438 RVA: 0x003C6994 File Offset: 0x003C5994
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

	// Token: 0x06004BEF RID: 19439 RVA: 0x003C69D0 File Offset: 0x003C59D0
	public byte ᜂ(int A_0)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (true)
				{
				}
				if (A_0 < this.ᜂ)
				{
					goto IL_0094;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0055;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 2:
				goto IL_0055;
			case 3:
				goto IL_0092;
			}
			if (A_0 >= 0)
			{
				num2 = 2;
				continue;
			}
			break;
			IL_0055:
			num2 = 1;
		}
		IL_0037:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097", num));
		IL_0092:
		goto IL_0037;
		IL_0094:
		return this.ᜁ[A_0];
	}

	// Token: 0x06004BF0 RID: 19440 RVA: 0x003C6A7C File Offset: 0x003C5A7C
	public void ᜀ(int A_0, byte A_1)
	{
		int num = 11;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_0 < this.ᜂ)
				{
					goto IL_0094;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005D;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 2:
				goto IL_005D;
			case 3:
				goto IL_0092;
			}
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				num2 = 2;
				continue;
			}
			break;
			IL_005D:
			num2 = 1;
		}
		IL_0049:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue088\ue58a\ue98c\uea8e\ue990", num));
		IL_0092:
		goto IL_0049;
		IL_0094:
		this.ᜁ[A_0] = A_1;
	}

	// Token: 0x06004BF1 RID: 19441 RVA: 0x003C6B28 File Offset: 0x003C5B28
	public int ᜀ(byte A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007A;
			case 1:
				goto IL_005A;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005A:
				this.ᜀ(this.ᜂ + 1);
				if (true)
				{
				}
				num = 0;
				break;
			default:
				if (false)
				{
				}
				if (this.ᜂ != this.ᜁ.Length)
				{
					goto IL_007C;
				}
				num = 1;
				break;
			}
		}
		IL_007A:
		IL_007C:
		this.ᜁ[this.ᜂ] = A_0;
		return this.ᜂ++;
	}

	// Token: 0x06004BF2 RID: 19442 RVA: 0x003C6BD0 File Offset: 0x003C5BD0
	public int ᜀ(int A_0, int A_1, byte A_2)
	{
		int num = 18;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 < 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_00C2;
			case 1:
				goto IL_00F0;
			case 2:
				num2 = 4;
				continue;
			case 3:
				goto IL_0076;
			case 4:
				goto IL_009E;
			case 5:
				if (A_0 >= 0)
				{
					num2 = 2;
					continue;
				}
				num2 = 1;
				continue;
			case 6:
				num2 = 0;
				continue;
			case 7:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C2;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 8:
				if (this.ᜂ - A_0 < A_1)
				{
					num2 = 9;
					continue;
				}
				goto IL_0125;
			case 9:
				goto IL_00E3;
			}
			if (A_0 >= 0)
			{
				num2 = 6;
				continue;
			}
			IL_0076:
			num2 = 5;
			continue;
			IL_00C2:
			num2 = 8;
		}
		IL_009E:
		string text = PdfNamedAction.b("\uf38f\ufd91\ue193\uf895\uec97", num);
		goto IL_011F;
		IL_00E3:
		throw new ArgumentException(PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097몙ﶛ\uf09d쒟芡잣즥\udda7쒩\ud8ab", num));
		IL_00F0:
		text = PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097", num);
		IL_011F:
		throw new ArgumentOutOfRangeException(text);
		IL_0125:
		return sprὊ.ᜀ(this.ᜁ, A_0, A_1, A_2);
	}

	// Token: 0x06004BF3 RID: 19443 RVA: 0x003C6D10 File Offset: 0x003C5D10
	public int ᜄ(byte A_0)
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

	// Token: 0x06004BF4 RID: 19444 RVA: 0x003C6D5C File Offset: 0x003C5D5C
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

	// Token: 0x06004BF5 RID: 19445 RVA: 0x003C6DB0 File Offset: 0x003C5DB0
	public sprᦴ ᜇ()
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
		sprᦴ sprᦴ = new sprᦴ(this.ᜂ);
		sprᦴ.ᜂ = this.ᜂ;
		Array.Copy(this.ᜁ, 0, sprᦴ.ᜁ, 0, this.ᜂ);
		return sprᦴ;
	}

	// Token: 0x06004BF6 RID: 19446 RVA: 0x003C6E20 File Offset: 0x003C5E20
	public bool ᜂ(byte A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return true;
				case 1:
					goto IL_0061;
				case 2:
					return false;
				case 3:
					goto IL_0061;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						if (false)
						{
						}
						if (num >= this.ᜂ)
						{
							num2 = 2;
							continue;
						}
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 5:
					if (A_0 == this.ᜁ[num])
					{
						goto IL_0057;
					}
					num++;
					num2 = 1;
					continue;
				}
				break;
				IL_0057:
				num2 = 0;
				continue;
				IL_0061:
				num2 = 4;
			}
		}
		return true;
	}

	// Token: 0x06004BF7 RID: 19447 RVA: 0x003C6ED4 File Offset: 0x003C5ED4
	private void ᜀ(int A_0)
	{
		int num = 3;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				num2 = this.ᜁ.Length * 2;
				goto IL_00C1;
			case 1:
				goto IL_008C;
			case 2:
				if (num3 < A_0)
				{
					num = 4;
					continue;
				}
				goto IL_008C;
			case 3:
				if (true)
				{
				}
				break;
			case 4:
				num3 = A_0;
				num = 1;
				continue;
			case 5:
				if (this.ᜁ.Length != 0)
				{
					num = 9;
					continue;
				}
				num = 8;
				continue;
			case 6:
				return;
			case 7:
				num = 5;
				continue;
			case 8:
				num2 = 16;
				goto IL_00C1;
			case 9:
				num = 0;
				continue;
			}
			if (this.ᜁ.Length < A_0)
			{
				num = 7;
				continue;
			}
			break;
			IL_008C:
			this.ᜃ(num3);
			num = 6;
			continue;
			IL_00C1:
			num3 = num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008C;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
		}
	}

	// Token: 0x06004BF8 RID: 19448 RVA: 0x003C6FE0 File Offset: 0x003C5FE0
	public int ᜅ(byte A_0)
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
		return Array.IndexOf<byte>(this.ᜁ, A_0, 0, this.ᜂ);
	}

	// Token: 0x06004BF9 RID: 19449 RVA: 0x003C7030 File Offset: 0x003C6030
	public int ᜀ(byte A_0, int A_1)
	{
		int num = 7;
		if (A_1 > this.ᜂ)
		{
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
					goto IL_0032;
				}
			}
			IL_0032:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf684\uf386\ue888力歷욎ﾐ\uf792\uf094\uef96", num));
		}
		return Array.IndexOf<byte>(this.ᜁ, A_0, A_1, this.ᜂ - A_1);
	}

	// Token: 0x06004BFA RID: 19450 RVA: 0x003C70A8 File Offset: 0x003C60A8
	public int ᜀ(byte A_0, int A_1, int A_2)
	{
		int num = 0;
		if (A_1 + A_2 > this.ᜂ)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("ᵽ\uef7f\uf781\uea83\uf285", num));
		}
		if (true)
		{
		}
		return Array.IndexOf<byte>(this.ᜁ, A_0, A_1, A_2);
	}

	// Token: 0x06004BFB RID: 19451 RVA: 0x003C711C File Offset: 0x003C611C
	public void ᜁ(int A_0, byte A_1)
	{
		int num = 1;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 < this.ᜂ)
				{
					num2 = 6;
					continue;
				}
				goto IL_0140;
			case 1:
				if (A_0 > this.ᜂ)
				{
					num2 = 8;
					continue;
				}
				num2 = 2;
				continue;
			case 2:
				if (this.ᜂ == this.ᜁ.Length)
				{
					num2 = 9;
					continue;
				}
				goto IL_005A;
			case 3:
				num2 = 1;
				continue;
			case 4:
				goto IL_00E6;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					goto IL_005A;
				}
				break;
			case 6:
				Array.Copy(this.ᜁ, A_0, this.ᜁ, A_0 + 1, this.ᜂ - A_0);
				num2 = 4;
				continue;
			case 8:
				goto IL_00BC;
			case 9:
				this.ᜀ(this.ᜂ + 1);
				num2 = 5;
				continue;
			}
			IL_0041:
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				num2 = 3;
				continue;
			}
			break;
			goto IL_0041;
			IL_005A:
			num2 = 0;
		}
		IL_00BC:
		goto IL_00E8;
		IL_00E6:
		goto IL_0140;
		IL_00E8:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("ᙾ\uef80\ue782\ue084ﾆ", num));
		IL_0140:
		this.ᜁ[A_0] = A_1;
		this.ᜂ++;
	}

	// Token: 0x06004BFC RID: 19452 RVA: 0x003C7280 File Offset: 0x003C6280
	public int ᜁ(byte A_0)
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

	// Token: 0x06004BFD RID: 19453 RVA: 0x003C72D0 File Offset: 0x003C62D0
	public int ᜁ(byte A_0, int A_1)
	{
		int num = 3;
		if (A_1 >= this.ᜂ)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002A;
				}
			}
			IL_002A:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf280\uf782\ue484\uf586ﶈ슊\ue38c\ueb8e\uf490\ueb92", num));
		}
		return this.ᜁ(A_0, A_1, A_1 + 1);
	}

	// Token: 0x06004BFE RID: 19454 RVA: 0x003C7340 File Offset: 0x003C6340
	public int ᜁ(byte A_0, int A_1, int A_2)
	{
		int num = 9;
		int num2 = 14;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 < this.ᜂ)
				{
					num2 = 9;
					continue;
				}
				goto IL_01A4;
			case 1:
				goto IL_012B;
			case 2:
				goto IL_00D1;
			case 3:
				if (A_1 >= this.ᜂ)
				{
					num2 = 6;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 4:
				goto IL_015C;
			case 5:
				if (A_1 >= 0)
				{
					num2 = 16;
					continue;
				}
				goto IL_015C;
			case 6:
				goto IL_00EC;
			case 7:
				return -1;
			case 8:
				if (A_1 >= 0)
				{
					num2 = 17;
					continue;
				}
				num2 = 1;
				continue;
			case 9:
				num2 = 15;
				continue;
			case 10:
				num2 = 11;
				continue;
			case 11:
				goto IL_010A;
			case 12:
				if (A_2 < 0)
				{
					num2 = 4;
					continue;
				}
				num2 = 0;
				continue;
			case 13:
				goto IL_01A4;
			case 15:
				if (A_2 > A_1 + 1)
				{
					num2 = 13;
					continue;
				}
				goto IL_01E7;
			case 16:
				num2 = 12;
				continue;
			case 17:
				num2 = 2;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜂ == 0)
			{
				num2 = 7;
				continue;
			}
			num2 = 5;
			continue;
			IL_015C:
			num2 = 8;
			continue;
			IL_01A4:
			num2 = 3;
		}
		return -1;
		IL_00D1:
		string text = PdfNamedAction.b("\ue486\ue688ﺊ\ue38cﮎ", num);
		goto IL_011A;
		IL_00EC:
		string text2 = PdfNamedAction.b("\uf486ﶈ\uea8aﾌﮎ\ud890ﶒ\uf194\uf296\ue198", num);
		goto IL_017D;
		IL_010A:
		text2 = PdfNamedAction.b("\ue486\ue688ﺊ\ue38cﮎ", num);
		goto IL_017D;
		IL_011A:
		throw new ArgumentOutOfRangeException(text);
		IL_012B:
		text = PdfNamedAction.b("\uf486ﶈ\uea8aﾌﮎ\ud890ﶒ\uf194\uf296\ue198", num);
		goto IL_011A;
		IL_017D:
		throw new ArgumentOutOfRangeException(text2);
		IL_01E7:
		return Array.LastIndexOf<byte>(this.ᜁ, A_0, A_1, A_2);
	}

	// Token: 0x06004BFF RID: 19455 RVA: 0x003C7544 File Offset: 0x003C6544
	public void ᜃ(byte A_0)
	{
		for (;;)
		{
			IL_0014:
			int num = this.ᜅ(A_0);
			for (;;)
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0041;
					case 1:
						this.ᜁ(num);
						num2 = 0;
						continue;
					case 2:
						if (num >= 0)
						{
							num2 = 1;
							continue;
						}
						return;
					}
					goto IL_0014;
				}
				IL_0041:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0061;
				}
			}
		}
		IL_0061:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x06004C00 RID: 19456 RVA: 0x003C75C4 File Offset: 0x003C65C4
	public void ᜁ(int A_0)
	{
		int num = 16;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_00C8;
			case 2:
				num2 = 5;
				continue;
			case 3:
				if (A_0 < this.ᜂ)
				{
					num2 = 4;
					continue;
				}
				goto IL_00F4;
			case 4:
				Array.Copy(this.ᜁ, A_0 + 1, this.ᜁ, A_0, this.ᜂ - A_0);
				num2 = 6;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_0 >= this.ᜂ)
					{
						num2 = 1;
						continue;
					}
					this.ᜂ--;
					num2 = 3;
					continue;
				}
				break;
			case 6:
				goto IL_00F2;
			}
			IL_003F:
			if (A_0 >= 0)
			{
				num2 = 2;
				continue;
			}
			break;
			goto IL_003F;
		}
		IL_0079:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue78dﺏ\uf691\uf193\uee95", num));
		IL_00C8:
		goto IL_0079;
		IL_00F2:
		IL_00F4:
		if (true)
		{
		}
		this.ᜁ[this.ᜂ] = 0;
	}

	// Token: 0x06004C01 RID: 19457 RVA: 0x003C76DC File Offset: 0x003C66DC
	public void ᜁ(int A_0, int A_1)
	{
		int num = 18;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 7;
				continue;
			case 1:
				goto IL_0216;
			case 2:
				goto IL_0107;
			case 4:
				goto IL_0148;
			case 5:
			{
				int num3 = this.ᜂ;
				this.ᜂ -= A_1;
				num2 = 14;
				continue;
			}
			case 6:
				if (this.ᜂ - A_0 < A_1)
				{
					num2 = 16;
					continue;
				}
				num2 = 11;
				continue;
			case 7:
				goto IL_00DA;
			case 8:
				goto IL_0183;
			case 9:
			{
				int num3;
				if (num3 > this.ᜂ)
				{
					this.ᜁ[--num3] = 0;
					num2 = 12;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AB;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			}
			case 10:
				num2 = 15;
				continue;
			case 11:
				if (A_1 > 0)
				{
					num2 = 5;
					continue;
				}
				return;
			case 12:
				goto IL_0148;
			case 13:
				if (A_0 >= 0)
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
			case 14:
				if (A_0 < this.ᜂ)
				{
					goto IL_00AB;
				}
				goto IL_0148;
			case 15:
				if (A_1 < 0)
				{
					num2 = 2;
					continue;
				}
				if (true)
				{
				}
				num2 = 6;
				continue;
			case 16:
				goto IL_0206;
			case 17:
				Array.Copy(this.ᜁ, A_0 + A_1, this.ᜁ, A_0, this.ᜂ - A_0);
				num2 = 4;
				continue;
			}
			if (A_0 >= 0)
			{
				num2 = 10;
				continue;
			}
			goto IL_0107;
			IL_00AB:
			num2 = 17;
			continue;
			IL_0107:
			num2 = 13;
			continue;
			IL_0148:
			num2 = 9;
		}
		IL_00DA:
		string text = PdfNamedAction.b("\uf38f\ufd91\ue193\uf895\uec97", num);
		goto IL_0188;
		IL_0183:
		return;
		IL_0188:
		throw new ArgumentOutOfRangeException(text);
		IL_0206:
		throw new ArgumentException(PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097몙ﶛ\uf09d쒟芡잣즥\udda7쒩\ud8ab", num));
		IL_0216:
		text = PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097", num);
		goto IL_0188;
	}

	// Token: 0x06004C02 RID: 19458 RVA: 0x003C7914 File Offset: 0x003C6914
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
		this.ᜂ(0, this.ᜆ());
	}

	// Token: 0x06004C03 RID: 19459 RVA: 0x003C795C File Offset: 0x003C695C
	public void ᜂ(int A_0, int A_1)
	{
		int num = 5;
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
					goto IL_00F3;
				case 1:
					goto IL_006E;
				case 2:
					goto IL_008E;
				case 3:
					if (this.ᜂ - A_0 < A_1)
					{
						num2 = 8;
						continue;
					}
					goto IL_0128;
				case 4:
					num2 = 9;
					continue;
				case 5:
					goto IL_0099;
				case 6:
					if (A_0 >= 0)
					{
						num2 = 2;
						continue;
					}
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 8:
					goto IL_00DE;
				case 9:
					if (A_1 < 0)
					{
						num2 = 1;
						continue;
					}
					num2 = 3;
					continue;
				}
				if (A_0 >= 0)
				{
					num2 = 4;
					continue;
				}
				IL_006E:
				num2 = 6;
				continue;
			}
			IL_008E:
			num2 = 5;
		}
		IL_0099:
		string text = PdfNamedAction.b("\ue082\uea84\uf286\ue788ﾊ", num);
		goto IL_0122;
		IL_00DE:
		throw new ArgumentException(PdfNamedAction.b("\uea82\ueb84\ue386\uec88\uf38a권\uee8eﾐ\uf792떔\uf496\uf698\uee9a\uf39c\ueb9e", num));
		IL_00F3:
		text = PdfNamedAction.b("\uea82\ueb84\ue386\uec88\uf38a", num);
		IL_0122:
		throw new ArgumentOutOfRangeException(text);
		IL_0128:
		Array.Reverse(this.ᜁ, A_0, A_1);
	}

	// Token: 0x06004C04 RID: 19460 RVA: 0x003C7AA0 File Offset: 0x003C6AA0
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
		this.ᜀ(0, this.ᜆ());
	}

	// Token: 0x06004C05 RID: 19461 RVA: 0x003C7AE8 File Offset: 0x003C6AE8
	public void ᜀ(int A_0, int A_1)
	{
		int num = 11;
		int num2 = 9;
		for (;;)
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
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
					goto IL_00A4;
				case 2:
					goto IL_00F6;
				case 3:
					goto IL_0099;
				case 4:
					if (A_0 >= 0)
					{
						num2 = 3;
						continue;
					}
					num2 = 2;
					continue;
				case 5:
					goto IL_00E9;
				case 6:
					if (A_1 < 0)
					{
						num2 = 8;
						continue;
					}
					num2 = 7;
					continue;
				case 7:
					if (this.ᜂ - A_0 < A_1)
					{
						num2 = 5;
						continue;
					}
					goto IL_012B;
				case 8:
					goto IL_0076;
				}
				if (A_0 >= 0)
				{
					num2 = 0;
					continue;
				}
				IL_0076:
				num2 = 4;
				continue;
			}
			IL_0099:
			num2 = 1;
		}
		IL_00A4:
		string text = PdfNamedAction.b("\uea88\ue48a\uf88c\ue18e\ue590", num);
		goto IL_0125;
		IL_00E9:
		throw new ArgumentException(PdfNamedAction.b("\ue088\ue58a\ue98c\uea8e\ue990뎒\uf494練ﶘ뮚ﺜ\uf09e풠춢톤", num));
		IL_00F6:
		text = PdfNamedAction.b("\ue088\ue58a\ue98c\uea8e\ue990", num);
		IL_0125:
		throw new ArgumentOutOfRangeException(text);
		IL_012B:
		Array.Sort<byte>(this.ᜁ, A_0, A_1);
	}

	// Token: 0x06004C06 RID: 19462 RVA: 0x003C7C30 File Offset: 0x003C6C30
	public byte[] ᜌ()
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
		byte[] array = new byte[this.ᜂ];
		Array.Copy(this.ᜁ, 0, array, 0, this.ᜂ);
		return array;
	}

	// Token: 0x06004C07 RID: 19463 RVA: 0x003C7C8C File Offset: 0x003C6C8C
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
		this.ᜃ(this.ᜂ);
	}

	// Token: 0x06004C08 RID: 19464 RVA: 0x003C7CD4 File Offset: 0x003C6CD4
	public virtual string ᜋ()
	{
		int num = 11;
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num2 = 0;
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_00F0;
				case 1:
					goto IL_00D1;
				case 2:
					if (num2 < this.ᜆ() - 1)
					{
						num3 = 6;
						continue;
					}
					goto IL_004C;
				case 3:
					goto IL_004C;
				case 4:
					if (num2 >= this.ᜆ())
					{
						num3 = 0;
						continue;
					}
					stringBuilder.Append(this.ᜂ(num2));
					num3 = 2;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						goto IL_00D1;
					}
					break;
				case 6:
					stringBuilder.Append(PdfNamedAction.b("ꦈ", num));
					num3 = 3;
					continue;
				}
				break;
				IL_004C:
				if (true)
				{
				}
				num2++;
				num3 = 5;
				continue;
				IL_00D1:
				num3 = 4;
			}
		}
		IL_00F0:
		return stringBuilder.ToString();
	}

	// Token: 0x0400361E RID: 13854
	private const int ᜀ = 16;

	// Token: 0x0400361F RID: 13855
	private byte[] ᜁ;

	// Token: 0x04003620 RID: 13856
	private int ᜂ;
}
