using System;
using System.Reflection;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000AF0 RID: 2800
[DefaultMember("Item")]
internal class sprᯓ
{
	// Token: 0x06005789 RID: 22409 RVA: 0x0045F070 File Offset: 0x0045E070
	public sprᯓ()
	{
		this.ᜁ = new float[16];
	}

	// Token: 0x0600578A RID: 22410 RVA: 0x0045F090 File Offset: 0x0045E090
	public sprᯓ(int A_0)
	{
		int num = 4;
		base..ctor();
		if (A_0 < 0)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue181\ue583\uf685\ue987\ue989\ue58b揄\ue98f", num));
		}
		this.ᜁ = new float[A_0];
	}

	// Token: 0x0600578B RID: 22411 RVA: 0x0045F0D4 File Offset: 0x0045E0D4
	public virtual int ᜁ()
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

	// Token: 0x0600578C RID: 22412 RVA: 0x0045F118 File Offset: 0x0045E118
	public virtual void ᜄ(int A_0)
	{
		int num = 8;
		int num2 = 5;
		float[] array;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 < this.ᜂ)
				{
					num2 = 4;
					continue;
				}
				num2 = 8;
				continue;
			case 1:
				goto IL_00E3;
			case 2:
				goto IL_007D;
			case 3:
				num2 = 0;
				continue;
			case 4:
				goto IL_0104;
			case 6:
				if (this.ᜂ > 0)
				{
					num2 = 7;
					continue;
				}
				goto IL_0106;
			case 7:
				Array.Copy(this.ᜁ, 0, array, 0, this.ᜂ);
				num2 = 9;
				continue;
			case 8:
				if (A_0 > 0)
				{
					num2 = 2;
					continue;
				}
				this.ᜁ = new float[16];
				num2 = 1;
				continue;
			case 9:
				goto IL_0106;
			}
			if (A_0 != this.ᜁ.Length)
			{
				num2 = 3;
				continue;
			}
			break;
			IL_007D:
			if (true)
			{
			}
			array = new float[A_0];
			num2 = 6;
			continue;
			IL_0106:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007D;
			default:
				goto IL_011C;
			}
		}
		IL_00E3:
		return;
		IL_0104:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf085\ue987\ue689曆\ueb8d", num));
		IL_011C:
		if (false)
		{
		}
		this.ᜁ = array;
	}

	// Token: 0x0600578D RID: 22413 RVA: 0x0045F270 File Offset: 0x0045E270
	public virtual int ᜆ()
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

	// Token: 0x0600578E RID: 22414 RVA: 0x0045F2B4 File Offset: 0x0045E2B4
	public virtual bool ᜃ()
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

	// Token: 0x0600578F RID: 22415 RVA: 0x0045F2F0 File Offset: 0x0045E2F0
	public virtual bool ᜄ()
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

	// Token: 0x06005790 RID: 22416 RVA: 0x0045F32C File Offset: 0x0045E32C
	public virtual bool ᜂ()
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

	// Token: 0x06005791 RID: 22417 RVA: 0x0045F368 File Offset: 0x0045E368
	public virtual object ᜊ()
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

	// Token: 0x06005792 RID: 22418 RVA: 0x0045F3A4 File Offset: 0x0045E3A4
	public virtual float ᜃ(int A_0)
	{
		int num = 0;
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
					goto IL_008A;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 2:
				goto IL_0092;
			case 3:
				if (A_0 >= this.ᜂ)
				{
					goto IL_008A;
				}
				goto IL_0094;
			}
			if (A_0 >= 0)
			{
				num2 = 0;
				continue;
			}
			break;
			IL_008A:
			num2 = 2;
		}
		IL_0041:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\u177d\uee7f\ue681\ue183ﺅ", num));
		IL_0092:
		goto IL_0041;
		IL_0094:
		return this.ᜁ[A_0];
	}

	// Token: 0x06005793 RID: 22419 RVA: 0x0045F450 File Offset: 0x0045E450
	public virtual void ᜀ(int A_0, float A_1)
	{
		int num = 3;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 >= this.ᜂ)
				{
					goto IL_008A;
				}
				goto IL_0094;
			case 1:
				goto IL_0092;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008A;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				num2 = 3;
				continue;
			}
			break;
			IL_008A:
			num2 = 1;
		}
		IL_0049:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue880\ued82\ue184\ue286\uf188", num));
		IL_0092:
		goto IL_0049;
		IL_0094:
		this.ᜁ[A_0] = A_1;
	}

	// Token: 0x06005794 RID: 22420 RVA: 0x0045F4FC File Offset: 0x0045E4FC
	public virtual int ᜄ(float A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ(this.ᜂ + 1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_007A;
				}
				if (this.ᜂ != this.ᜁ.Length)
				{
					goto IL_007C;
				}
				num = 0;
			}
		}
		IL_007A:
		IL_007C:
		this.ᜁ[this.ᜂ] = A_0;
		return this.ᜂ++;
	}

	// Token: 0x06005795 RID: 22421 RVA: 0x0045F5A4 File Offset: 0x0045E5A4
	public virtual float ᜀ(int A_0, int A_1, float A_2)
	{
		int num = 4;
		int num2 = 4;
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
					if (A_0 >= 0)
					{
						num2 = 7;
						continue;
					}
					num2 = 2;
					continue;
				case 1:
					goto IL_0094;
				case 2:
					goto IL_00E6;
				case 3:
					if (A_1 < 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_00B8;
				case 4:
					if (true)
					{
					}
					break;
				case 5:
					goto IL_00D9;
				case 6:
					goto IL_0076;
				case 7:
					num2 = 1;
					continue;
				case 8:
					if (this.ᜂ - A_0 < A_1)
					{
						num2 = 5;
						continue;
					}
					goto IL_0125;
				case 9:
					num2 = 3;
					continue;
				}
				if (A_0 >= 0)
				{
					num2 = 9;
					continue;
				}
				IL_0076:
				num2 = 0;
				continue;
			}
			IL_00B8:
			num2 = 8;
		}
		IL_0094:
		string text = PdfNamedAction.b("\ue181\ueb83\uf385\ue687ﺉ", num);
		goto IL_011F;
		IL_00D9:
		throw new ArgumentException(PdfNamedAction.b("\ueb81\uea83\ue285\ued87\uf289겋\uef8dﺏ\uf691뒓\uf595\uf797\uef99\uf29b\uea9d", num));
		IL_00E6:
		text = PdfNamedAction.b("\ueb81\uea83\ue285\ued87\uf289", num);
		IL_011F:
		throw new ArgumentOutOfRangeException(text);
		IL_0125:
		return (float)sprὊ.ᜀ(this.ᜁ, A_0, A_1, A_2);
	}

	// Token: 0x06005796 RID: 22422 RVA: 0x0045F6E8 File Offset: 0x0045E6E8
	public virtual float ᜀ(float A_0)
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

	// Token: 0x06005797 RID: 22423 RVA: 0x0045F734 File Offset: 0x0045E734
	public virtual void ᜅ()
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

	// Token: 0x06005798 RID: 22424 RVA: 0x0045F788 File Offset: 0x0045E788
	public virtual sprᯓ ᜇ()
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
		sprᯓ sprᯓ = new sprᯓ(this.ᜂ);
		sprᯓ.ᜂ = this.ᜂ;
		Array.Copy(this.ᜁ, 0, sprᯓ.ᜁ, 0, this.ᜂ);
		return sprᯓ;
	}

	// Token: 0x06005799 RID: 22425 RVA: 0x0045F7F8 File Offset: 0x0045E7F8
	public virtual bool ᜁ(int A_0)
	{
		for (;;)
		{
			int num = 0;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return true;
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
						if (num >= this.ᜂ)
						{
							num2 = 5;
							continue;
						}
						num2 = 1;
						continue;
					case 1:
						if ((float)A_0 == this.ᜁ[num])
						{
							num2 = 4;
							continue;
						}
						num++;
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 2:
						goto IL_007E;
					case 3:
						goto IL_007E;
					case 4:
						goto IL_007C;
					case 5:
						return false;
					}
					break;
					IL_007E:
					num2 = 0;
				}
				break;
			}
			}
		}
		return true;
		IL_007C:
		return true;
	}

	// Token: 0x0600579A RID: 22426 RVA: 0x0045F8B0 File Offset: 0x0045E8B0
	private void ᜀ(int A_0)
	{
		int num = 8;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				if (num2 < A_0)
				{
					num = 6;
					continue;
				}
				goto IL_0099;
			case 1:
				num3 = this.ᜁ.Length * 2;
				goto IL_00E0;
			case 2:
				goto IL_0099;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FB;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 4:
				num = 7;
				continue;
			case 5:
				return;
			case 6:
				goto IL_00FB;
			case 7:
				if (this.ᜁ.Length != 0)
				{
					num = 3;
					continue;
				}
				num = 9;
				continue;
			case 8:
				if (true)
				{
				}
				break;
			case 9:
				num3 = 16;
				goto IL_00E0;
			}
			if (this.ᜁ.Length < A_0)
			{
				num = 4;
				continue;
			}
			break;
			IL_0099:
			this.ᜄ(num2);
			num = 5;
			continue;
			IL_00E0:
			num2 = num3;
			num = 0;
			continue;
			IL_00FB:
			num2 = A_0;
			num = 2;
		}
	}

	// Token: 0x0600579B RID: 22427 RVA: 0x0045F9C0 File Offset: 0x0045E9C0
	public virtual int ᜂ(float A_0)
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
		return Array.IndexOf<float>(this.ᜁ, A_0, 0, this.ᜂ);
	}

	// Token: 0x0600579C RID: 22428 RVA: 0x0045FA10 File Offset: 0x0045EA10
	public virtual int ᜀ(float A_0, int A_1)
	{
		int num = 7;
		while (A_1 > this.ᜂ)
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
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf684\uf386\ue888力歷욎ﾐ\uf792\uf094\uef96", num));
			}
		}
		return Array.IndexOf<float>(this.ᜁ, A_0, A_1, this.ᜂ - A_1);
	}

	// Token: 0x0600579D RID: 22429 RVA: 0x0045FA88 File Offset: 0x0045EA88
	public virtual int ᜀ(float A_0, int A_1, int A_2)
	{
		int num = 0;
		while (A_1 + A_2 > this.ᜂ)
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
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("ᵽ\uef7f\uf781\uea83\uf285", num));
			}
		}
		if (true)
		{
		}
		return Array.IndexOf<float>(this.ᜁ, A_0, A_1, A_2);
	}

	// Token: 0x0600579E RID: 22430 RVA: 0x0045FAFC File Offset: 0x0045EAFC
	public virtual void ᜁ(int A_0, float A_1)
	{
		int num = 11;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_010C;
			case 1:
				goto IL_00C6;
			case 2:
				if (A_0 > this.ᜂ)
				{
					num2 = 1;
					continue;
				}
				num2 = 8;
				continue;
			case 3:
				goto IL_005A;
			case 5:
				goto IL_006C;
			case 6:
				this.ᜀ(this.ᜂ + 1);
				num2 = 3;
				continue;
			case 7:
				Array.Copy(this.ᜁ, A_0, this.ᜁ, A_0 + 1, this.ᜂ - A_0);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006C;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 8:
				if (this.ᜂ == this.ᜁ.Length)
				{
					num2 = 6;
					continue;
				}
				goto IL_005A;
			case 9:
				num2 = 2;
				continue;
			}
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				num2 = 9;
				continue;
			}
			break;
			IL_005A:
			num2 = 5;
			continue;
			IL_006C:
			if (A_0 >= this.ᜂ)
			{
				goto IL_0140;
			}
			num2 = 7;
		}
		IL_00C6:
		goto IL_010E;
		IL_010C:
		goto IL_0140;
		IL_010E:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue088\ue58a\ue98c\uea8e\ue990", num));
		IL_0140:
		this.ᜁ[A_0] = A_1;
		this.ᜂ++;
	}

	// Token: 0x0600579F RID: 22431 RVA: 0x0045FC60 File Offset: 0x0045EC60
	public virtual int ᜃ(float A_0)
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

	// Token: 0x060057A0 RID: 22432 RVA: 0x0045FCB0 File Offset: 0x0045ECB0
	public virtual int ᜁ(float A_0, int A_1)
	{
		int num = 7;
		while (A_1 >= this.ᜂ)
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
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf684\uf386\ue888力歷욎ﾐ\uf792\uf094\uef96", num));
			}
		}
		return this.ᜁ(A_0, A_1, A_1 + 1);
	}

	// Token: 0x060057A1 RID: 22433 RVA: 0x0045FD20 File Offset: 0x0045ED20
	public virtual int ᜁ(float A_0, int A_1, int A_2)
	{
		int num = 8;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 < this.ᜂ)
				{
					num2 = 8;
					continue;
				}
				goto IL_01C6;
			case 1:
				num2 = 3;
				continue;
			case 2:
				num2 = 17;
				continue;
			case 3:
				if (A_2 < 0)
				{
					num2 = 15;
					continue;
				}
				goto IL_01A2;
			case 4:
				if (A_1 >= 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_015F;
			case 5:
				goto IL_00EC;
			case 7:
				num2 = 13;
				continue;
			case 8:
				num2 = 10;
				continue;
			case 9:
				goto IL_01C6;
			case 10:
				if (A_2 > A_1 + 1)
				{
					num2 = 9;
					continue;
				}
				goto IL_01ED;
			case 11:
				return -1;
			case 12:
				if (A_1 < this.ᜂ)
				{
					num2 = 2;
					continue;
				}
				num2 = 5;
				continue;
			case 13:
				goto IL_00C7;
			case 14:
				goto IL_012E;
			case 15:
				goto IL_015F;
			case 16:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01A2;
				default:
					if (false)
					{
					}
					if (A_1 >= 0)
					{
						num2 = 7;
						continue;
					}
					num2 = 14;
					continue;
				}
				break;
			case 17:
				goto IL_010A;
			}
			if (true)
			{
			}
			if (this.ᜂ == 0)
			{
				num2 = 11;
				continue;
			}
			num2 = 4;
			continue;
			IL_015F:
			num2 = 16;
			continue;
			IL_01A2:
			num2 = 0;
			continue;
			IL_01C6:
			num2 = 12;
		}
		return -1;
		IL_00C7:
		string text = PdfNamedAction.b("\ue585\ue787ﾉ\ue28b揄", num);
		goto IL_011D;
		IL_00EC:
		string text2 = PdfNamedAction.b("\uf585ﲇ\ueb89ﺋ揄\ud98fﲑ\uf093\uf395\ue097", num);
		goto IL_019C;
		IL_010A:
		text2 = PdfNamedAction.b("\ue585\ue787ﾉ\ue28b揄", num);
		goto IL_019C;
		IL_011D:
		throw new ArgumentOutOfRangeException(text);
		IL_012E:
		text = PdfNamedAction.b("\uf585ﲇ\ueb89ﺋ揄\ud98fﲑ\uf093\uf395\ue097", num);
		goto IL_011D;
		IL_019C:
		throw new ArgumentOutOfRangeException(text2);
		IL_01ED:
		return Array.LastIndexOf<float>(this.ᜁ, A_0, A_1, A_2);
	}

	// Token: 0x060057A2 RID: 22434 RVA: 0x0045FF28 File Offset: 0x0045EF28
	public virtual void ᜁ(float A_0)
	{
		for (;;)
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_004A:
				if (num < 0)
				{
					return;
				}
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				num = this.ᜂ(A_0);
				num2 = 2;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					this.ᜂ(num);
					num2 = 0;
					continue;
				case 2:
					goto IL_004A;
				}
				break;
			}
		}
	}

	// Token: 0x060057A3 RID: 22435 RVA: 0x0045FFA8 File Offset: 0x0045EFA8
	public virtual void ᜂ(int A_0)
	{
		int num = 0;
		for (;;)
		{
			IL_0009:
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					num2 = 3;
					continue;
				case 2:
					if (A_0 >= this.ᜂ)
					{
						goto IL_00F4;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 3:
					if (A_0 >= this.ᜂ)
					{
						num2 = 5;
						continue;
					}
					this.ᜂ--;
					num2 = 2;
					continue;
				case 4:
					goto IL_00F2;
				case 5:
					goto IL_00C8;
				case 6:
					Array.Copy(this.ᜁ, A_0 + 1, this.ᜁ, A_0, this.ᜂ - A_0);
					num2 = 4;
					continue;
				}
				if (A_0 < 0)
				{
					goto IL_0095;
				}
				num2 = 1;
			}
		}
		IL_0095:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\u177d\uee7f\ue681\ue183ﺅ", num));
		IL_00C8:
		goto IL_0095;
		IL_00F2:
		IL_00F4:
		if (true)
		{
		}
		this.ᜁ[this.ᜂ] = 0f;
	}

	// Token: 0x060057A4 RID: 22436 RVA: 0x004600C4 File Offset: 0x0045F0C4
	public virtual void ᜁ(int A_0, int A_1)
	{
		int num = 9;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 < 0)
				{
					num2 = 15;
					continue;
				}
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 1:
			{
				int num3 = this.ᜂ;
				this.ᜂ -= A_1;
				num2 = 17;
				continue;
			}
			case 2:
				Array.Copy(this.ᜁ, A_0 + A_1, this.ᜁ, A_0, this.ᜂ - A_0);
				num2 = 13;
				continue;
			case 3:
				goto IL_0168;
			case 4:
				goto IL_01EE;
			case 6:
				goto IL_0207;
			case 7:
				goto IL_00EC;
			case 8:
				num2 = 7;
				continue;
			case 9:
				goto IL_0217;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01EE;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 11:
			{
				int num3;
				if (num3 <= this.ᜂ)
				{
					num2 = 12;
					continue;
				}
				this.ᜁ[--num3] = 0f;
				num2 = 3;
				continue;
			}
			case 12:
				goto IL_0187;
			case 13:
				goto IL_0168;
			case 14:
				if (A_1 > 0)
				{
					num2 = 1;
					continue;
				}
				return;
			case 15:
				goto IL_011D;
			case 16:
				if (A_0 >= 0)
				{
					num2 = 8;
					continue;
				}
				num2 = 9;
				continue;
			case 17:
				if (A_0 < this.ᜂ)
				{
					num2 = 2;
					continue;
				}
				goto IL_0168;
			}
			if (A_0 >= 0)
			{
				num2 = 10;
				continue;
			}
			IL_011D:
			num2 = 16;
			continue;
			IL_01EE:
			if (this.ᜂ - A_0 < A_1)
			{
				num2 = 6;
				continue;
			}
			num2 = 14;
			continue;
			IL_0168:
			num2 = 11;
		}
		IL_00EC:
		string text = PdfNamedAction.b("\ue486\ue688ﺊ\ue38cﮎ", num);
		goto IL_018C;
		IL_0187:
		return;
		IL_018C:
		throw new ArgumentOutOfRangeException(text);
		IL_0207:
		throw new ArgumentException(PdfNamedAction.b("\uee86\ue788\uef8a\ue88c\uf78e놐\uf292ﮔ\uf396릘\uf89a\uf29c\uea9e쾠힢", num));
		IL_0217:
		text = PdfNamedAction.b("\uee86\ue788\uef8a\ue88c\uf78e", num);
		goto IL_018C;
	}

	// Token: 0x060057A5 RID: 22437 RVA: 0x004602FC File Offset: 0x0045F2FC
	public virtual void ᜀ()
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

	// Token: 0x060057A6 RID: 22438 RVA: 0x00460344 File Offset: 0x0045F344
	public virtual void ᜂ(int A_0, int A_1)
	{
		int num = 8;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0099;
			case 1:
				goto IL_00DE;
			case 2:
				num2 = 0;
				continue;
			case 3:
				goto IL_00F3;
			case 4:
				if (this.ᜂ - A_0 < A_1)
				{
					num2 = 1;
					continue;
				}
				goto IL_0128;
			case 5:
				num2 = 7;
				continue;
			case 7:
				if (A_1 < 0)
				{
					num2 = 9;
					continue;
				}
				num2 = 4;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0099;
				default:
					if (false)
					{
					}
					if (A_0 >= 0)
					{
						num2 = 2;
						continue;
					}
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 9:
				goto IL_0052;
			}
			if (A_0 >= 0)
			{
				num2 = 5;
				continue;
			}
			IL_0052:
			num2 = 8;
		}
		IL_0099:
		string text = PdfNamedAction.b("\ue585\ue787ﾉ\ue28b揄", num);
		goto IL_0122;
		IL_00DE:
		throw new ArgumentException(PdfNamedAction.b("\uef85\ue687\uee89\ue98b\uf68d낏\uf391望\uf295뢗蓮\uf39b\ueb9d캟횡", num));
		IL_00F3:
		text = PdfNamedAction.b("\uef85\ue687\uee89\ue98b\uf68d", num);
		IL_0122:
		throw new ArgumentOutOfRangeException(text);
		IL_0128:
		Array.Reverse(this.ᜁ, A_0, A_1);
	}

	// Token: 0x060057A7 RID: 22439 RVA: 0x00460488 File Offset: 0x0045F488
	public virtual void ᜉ()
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

	// Token: 0x060057A8 RID: 22440 RVA: 0x004604D0 File Offset: 0x0045F4D0
	public virtual void ᜀ(int A_0, int A_1)
	{
		int num = 7;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00F6;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A4;
				}
				if (false)
				{
				}
				if (A_0 >= 0)
				{
					num2 = 6;
					continue;
				}
				num2 = 0;
				continue;
			case 2:
				if (A_1 < 0)
				{
					num2 = 5;
					continue;
				}
				num2 = 9;
				continue;
			case 3:
				goto IL_00E9;
			case 4:
				num2 = 2;
				continue;
			case 5:
				goto IL_005A;
			case 6:
				num2 = 8;
				continue;
			case 8:
				goto IL_00A4;
			case 9:
				if (this.ᜂ - A_0 < A_1)
				{
					num2 = 3;
					continue;
				}
				goto IL_012B;
			}
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				num2 = 4;
				continue;
			}
			IL_005A:
			num2 = 1;
		}
		IL_00A4:
		string text = PdfNamedAction.b("\ue684\ue886ﲈ\ue58a歷", num);
		goto IL_0125;
		IL_00E9:
		throw new ArgumentException(PdfNamedAction.b("\uec84\ue986\ued88\uee8a\uf58c꾎\uf090ﶒ\uf194랖滛\uf49a\ue89c\uf19e햠", num));
		IL_00F6:
		text = PdfNamedAction.b("\uec84\ue986\ued88\uee8a\uf58c", num);
		IL_0125:
		throw new ArgumentOutOfRangeException(text);
		IL_012B:
		Array.Sort<float>(this.ᜁ, A_0, A_1);
	}

	// Token: 0x060057A9 RID: 22441 RVA: 0x00460618 File Offset: 0x0045F618
	public virtual float[] ᜌ()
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
		float[] array = new float[this.ᜂ];
		Array.Copy(this.ᜁ, 0, array, 0, this.ᜂ);
		return array;
	}

	// Token: 0x060057AA RID: 22442 RVA: 0x00460674 File Offset: 0x0045F674
	public virtual void ᜈ()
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
		this.ᜄ(this.ᜂ);
	}

	// Token: 0x060057AB RID: 22443 RVA: 0x004606BC File Offset: 0x0045F6BC
	public virtual string ᜋ()
	{
		int num = 9;
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num2 = 0;
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0042;
				case 1:
					goto IL_00C7;
				case 2:
					goto IL_00C7;
				case 3:
					goto IL_0074;
				case 4:
					goto IL_00F0;
				case 5:
					if (num2 < this.ᜆ() - 1)
					{
						num3 = 3;
						continue;
					}
					goto IL_0042;
				case 6:
					if (num2 >= this.ᜆ())
					{
						num3 = 4;
						continue;
					}
					stringBuilder.Append(this.ᜃ(num2));
					num3 = 5;
					continue;
				}
				break;
				IL_0042:
				if (true)
				{
				}
				num2++;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0074:
					stringBuilder.Append(PdfNamedAction.b("Ꞇ", num));
					num3 = 0;
					continue;
				default:
					if (false)
					{
					}
					num3 = 1;
					continue;
				}
				IL_00C7:
				num3 = 6;
			}
		}
		IL_00F0:
		return stringBuilder.ToString();
	}

	// Token: 0x04003DFC RID: 15868
	private const int ᜀ = 16;

	// Token: 0x04003DFD RID: 15869
	private float[] ᜁ;

	// Token: 0x04003DFE RID: 15870
	private int ᜂ;
}
