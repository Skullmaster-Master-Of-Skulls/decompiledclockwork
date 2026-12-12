using System;
using System.Collections;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Common;

// Token: 0x02000769 RID: 1897
internal class spr\u24B9 : spr\u1DDC, spr\u2392
{
	// Token: 0x06003956 RID: 14678 RVA: 0x002EA680 File Offset: 0x002E9680
	internal spr\u24B9(sprᢻ A_0)
	{
		this.ᜀ = new sprἐ();
		this.ᜄ = new spr\u19DF();
		this.ᜅ = new spr\u1B74(this);
		this.ᜃ = A_0;
		this.ᜆ = new ArrayList();
		this.ᜇ = (FontStyle)0;
	}

	// Token: 0x06003957 RID: 14679 RVA: 0x002EA6FC File Offset: 0x002E96FC
	internal virtual sprἐ ᜉ()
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

	// Token: 0x06003958 RID: 14680 RVA: 0x002EA740 File Offset: 0x002E9740
	internal virtual void ᜀ(sprἐ A_0)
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

	// Token: 0x06003959 RID: 14681 RVA: 0x002EA784 File Offset: 0x002E9784
	internal ArrayList \u1712()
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
		return this.ᜆ;
	}

	// Token: 0x0600395A RID: 14682 RVA: 0x002EA7C8 File Offset: 0x002E97C8
	public spr\u1752 ᜏ()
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
		return spr\u25A2.ᜂ();
	}

	// Token: 0x0600395B RID: 14683 RVA: 0x002EA808 File Offset: 0x002E9808
	public virtual string ᜃ()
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
		return this.ᜉ().ᜊ().ᜅ();
	}

	// Token: 0x0600395C RID: 14684 RVA: 0x002EA854 File Offset: 0x002E9854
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
		return this.ᜉ().ᜆ();
	}

	// Token: 0x0600395D RID: 14685 RVA: 0x002EA89C File Offset: 0x002E989C
	public virtual spr\u17DD ᜇ()
	{
		int num = 2;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 0:
				IL_003D:
				goto IL_00A3;
			case 1:
				try
				{
					num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0092;
						case 1:
							this.ᜈ = new spr\u17DD(this.ᜁ());
							num = 0;
							continue;
						case 3:
							goto IL_009A;
						}
						if (spr\u17DD.ᜁ(this.ᜈ, null))
						{
							num = 1;
							continue;
						}
						IL_0092:
						num = 3;
					}
					IL_009A:
					goto IL_00BD;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_00A3;
			}
			if (true)
			{
			}
			if (spr\u17DD.ᜁ(this.ᜈ, null))
			{
				num = 0;
				continue;
			}
			goto IL_00BD;
			IL_00A3:
			Monitor.Enter(obj = this.ᜊ);
			num = 1;
			continue;
			IL_00BD:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003D;
			default:
				goto IL_00D3;
			}
		}
		IL_00D3:
		if (false)
		{
		}
		return this.ᜈ;
	}

	// Token: 0x0600395E RID: 14686 RVA: 0x002EA9A4 File Offset: 0x002E99A4
	public virtual void ᜀ(spr\u17DD A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x0600395F RID: 14687 RVA: 0x002EA9E8 File Offset: 0x002E99E8
	public virtual spr\u17DD ᜍ()
	{
		int num = 2;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 0:
				try
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_0092;
						case 2:
							this.ᜉ = new spr\u17DD(this.ᜁ());
							num = 1;
							continue;
						case 3:
							goto IL_009A;
						}
						if (spr\u17DD.ᜁ(this.ᜉ, null))
						{
							num = 2;
							continue;
						}
						IL_0092:
						num = 3;
					}
					IL_009A:
					goto IL_00BD;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_00A3;
			case 1:
				IL_003D:
				goto IL_00A3;
			}
			if (true)
			{
			}
			if (spr\u17DD.ᜁ(this.ᜉ, null))
			{
				num = 1;
				continue;
			}
			goto IL_00BD;
			IL_00A3:
			Monitor.Enter(obj = this.ᜋ);
			num = 0;
			continue;
			IL_00BD:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003D;
			default:
				goto IL_00D3;
			}
		}
		IL_00D3:
		if (false)
		{
		}
		return this.ᜉ;
	}

	// Token: 0x06003960 RID: 14688 RVA: 0x002EAAF0 File Offset: 0x002E9AF0
	public virtual void ᜁ(spr\u17DD A_0)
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
		this.ᜉ = A_0;
	}

	// Token: 0x06003961 RID: 14689 RVA: 0x002EAB34 File Offset: 0x002E9B34
	public virtual string ᜂ()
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
		return this.ᜉ().ᜊ().ᜇ();
	}

	// Token: 0x06003962 RID: 14690 RVA: 0x002EAB80 File Offset: 0x002E9B80
	public virtual FontStyle ᜄ()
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
		return this.ᜀ();
	}

	// Token: 0x06003963 RID: 14691 RVA: 0x002EABC4 File Offset: 0x002E9BC4
	public virtual spr\u1A5B ᜆ()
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

	// Token: 0x06003964 RID: 14692 RVA: 0x002EAC08 File Offset: 0x002E9C08
	public virtual spr\u1AE3 ᜐ()
	{
		int num = 2;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 0:
				try
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							this.ᜂ = new sprề(this);
							num = 3;
							continue;
						case 2:
							goto IL_0089;
						case 3:
							goto IL_0081;
						}
						if (this.ᜂ == null)
						{
							num = 1;
							continue;
						}
						IL_0081:
						num = 2;
					}
					IL_0089:
					goto IL_00AC;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_0092;
			case 1:
				IL_0037:
				goto IL_0092;
			}
			if (this.ᜂ == null)
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			goto IL_00AC;
			IL_0092:
			Monitor.Enter(obj = this.ᜍ);
			num = 0;
			continue;
			IL_00AC:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0037;
			default:
				goto IL_00C2;
			}
		}
		IL_00C2:
		if (false)
		{
		}
		return this.ᜂ;
	}

	// Token: 0x06003965 RID: 14693 RVA: 0x002EAD00 File Offset: 0x002E9D00
	public virtual sprᾒ ᜅ()
	{
		int num = 0;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 1:
				try
				{
					if (true)
					{
					}
					num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0093;
						case 1:
							goto IL_008B;
						case 2:
							this.ᜁ = new sprῸ(this);
							num = 1;
							continue;
						}
						if (this.ᜁ == null)
						{
							num = 2;
							continue;
						}
						IL_008B:
						num = 0;
					}
					IL_0093:
					goto IL_00B6;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_009C;
			case 2:
				IL_0039:
				goto IL_009C;
			}
			if (this.ᜁ == null)
			{
				num = 2;
				continue;
			}
			goto IL_00B6;
			IL_009C:
			Monitor.Enter(obj = this.ᜌ);
			num = 1;
			continue;
			IL_00B6:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0039;
			default:
				goto IL_00CC;
			}
		}
		IL_00CC:
		if (false)
		{
		}
		return this.ᜁ;
	}

	// Token: 0x06003966 RID: 14694 RVA: 0x002EADF8 File Offset: 0x002E9DF8
	public virtual sprᠩ ᜀ(string A_0)
	{
		sprᠩ sprᠩ;
		for (;;)
		{
			IL_0014:
			sprᠩ = null;
			for (;;)
			{
				IL_0016:
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜉ().ᜍ().ᜁ.ContainsKey(A_0))
						{
							num = 2;
							continue;
						}
						return sprᠩ;
					case 1:
						return sprᠩ;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0016;
						default:
							if (false)
							{
							}
							sprᠩ = this.ᜀ((int)this.ᜉ().ᜍ().ᜁ[A_0]);
							if (true)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					goto IL_0014;
				}
			}
		}
		return sprᠩ;
	}

	// Token: 0x06003967 RID: 14695 RVA: 0x002EAEA4 File Offset: 0x002E9EA4
	private sprᠩ ᜀ(int A_0)
	{
		sprᠩ sprᠩ;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return sprᠩ;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᡎ sprᡎ = this.ᜉ().ᜍ().ᜀ[A_0];
		sprᠩ = new sprᠩ();
		sprὁ sprὁ = new sprὁ(this.ᜉ().ᜀ().ᜃ());
		spr\u235A spr_u235A = new spr\u235A(sprὁ, this, sprᠩ);
		sprὁ.ᜀ(spr_u235A);
		try
		{
			this.ᜄ.ᜀ(sprᡎ.ᜀ());
			sprὁ.ᜁ(this.ᜄ);
		}
		finally
		{
			this.ᜄ.ᜁ();
		}
		return sprᠩ;
	}

	// Token: 0x06003968 RID: 14696 RVA: 0x002EAF5C File Offset: 0x002E9F5C
	public virtual sprᠩ ᜀ(sprᥲ A_0)
	{
		int num = 11;
		spr\u17B4 spr_u17B;
		spr\u20B8 spr_u20B;
		for (;;)
		{
			spr_u17B = A_0 as spr\u17B4;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0085:
				if (!spr\u20B8.ᜀ(spr_u20B, null))
				{
					goto IL_00A8;
				}
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0085;
				case 1:
					goto IL_0099;
				case 2:
					goto IL_0067;
				case 3:
					if (sprᥲ.ᜀ(spr_u17B, null))
					{
						num2 = 2;
						continue;
					}
					spr_u20B = A_0 as spr\u20B8;
					num2 = 0;
					continue;
				}
				break;
			}
		}
		IL_0067:
		return this.ᜀ(spr_u17B.ᜂ());
		IL_0099:
		return this.ᜀ(spr_u20B.ᜂ());
		IL_00A8:
		if (true)
		{
		}
		throw new sprᰆ(PdfNamedAction.b("캈\ue78a\uf48cﾎ戀뎒\udc94펖릘\uf29a\uee9c뾞쾠첢톤螦\udaa8\udeaa\uddac\udfae\udeb0솲솴튶\uddb8鮺\udbbc킾돀\ue3c2뇄꿆ꃈ룊\uedcc\ua9ce뻐뷒ꇔ\uf7d6귘ꋚ규뫞쿠", num));
	}

	// Token: 0x06003969 RID: 14697 RVA: 0x002EB02C File Offset: 0x002EA02C
	public virtual sprᥲ[] ᜈ()
	{
		switch (0)
		{
		default:
		{
			sprᥲ[] array;
			for (;;)
			{
				IL_0037:
				if (true)
				{
				}
				array = null;
				for (;;)
				{
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							array = new sprᥲ[this.ᜉ().ᜍ().ᜀ.Length];
							int num2 = 0;
							sprᡎ[] array2 = this.ᜉ().ᜍ().ᜀ;
							int num3 = 0;
							num = 2;
							continue;
						}
						case 1:
						{
							sprᡎ[] array2;
							int num3;
							if (num3 >= array2.Length)
							{
								num = 4;
								continue;
							}
							sprᡎ sprᡎ = array2[num3];
							int num2;
							array[num2] = new spr\u17B4(sprᡎ.ᜁ());
							num2++;
							num3++;
							num = 5;
							continue;
						}
						case 2:
							goto IL_0102;
						case 3:
							num = 7;
							continue;
						case 4:
							goto IL_0124;
						case 5:
							goto IL_0102;
						case 6:
							if (this.ᜉ().ᜍ() != null)
							{
								num = 3;
								continue;
							}
							goto IL_0126;
						case 7:
							if (this.ᜉ().ᜍ().ᜀ != null)
							{
								num = 0;
								continue;
							}
							goto IL_0126;
						}
						goto IL_0037;
						IL_0102:
						num = 1;
					}
					IL_0126:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_013C;
					}
					IL_0124:
					goto IL_0126;
				}
			}
			IL_013C:
			if (false)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x0600396A RID: 14698 RVA: 0x002EB17C File Offset: 0x002EA17C
	public virtual GlyphIDTypeEnum ᜑ()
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
		return GlyphIDTypeEnum.ASCIIStringName;
	}

	// Token: 0x0600396B RID: 14699 RVA: 0x002EB1B8 File Offset: 0x002EA1B8
	public virtual sprᢻ ᜎ()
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

	// Token: 0x0600396C RID: 14700 RVA: 0x002EB1FC File Offset: 0x002EA1FC
	public double ᜀ(string A_0, double A_1)
	{
		switch (0)
		{
		default:
		{
			double num;
			for (;;)
			{
				if (true)
				{
				}
				num = 0.0;
				Hashtable hashtable = ((sprῸ)this.ᜅ()).ᜁ();
				int num2 = 0;
				int num3 = 5;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0250;
						default:
						{
							if (false)
							{
							}
							if (num2 >= A_0.Length)
							{
								num3 = 16;
								continue;
							}
							string[] array = sprᦻ.ᜀ().ᜀ((int)A_0[num2]);
							string[] array2 = array;
							num4 = 0;
							num3 = 1;
							continue;
						}
						}
						break;
					case 1:
						goto IL_014F;
					case 2:
					{
						string text;
						if (hashtable.ContainsKey(text))
						{
							num3 = 9;
							continue;
						}
						goto IL_0092;
					}
					case 3:
						goto IL_0174;
					case 4:
						goto IL_0117;
					case 5:
						goto IL_0174;
					case 6:
						goto IL_014F;
					case 7:
						goto IL_0117;
					case 8:
					{
						double num5;
						num += num5;
						goto IL_0250;
					}
					case 9:
					{
						string text;
						int num6 = (int)hashtable[text];
						sprᠩ sprᠩ = this.ᜀ(new spr\u20B8(num6));
						num3 = 17;
						continue;
					}
					case 10:
					{
						string[] array2;
						if (num4 >= array2.Length)
						{
							num3 = 4;
							continue;
						}
						string text = array2[num4];
						num3 = 14;
						continue;
					}
					case 11:
					{
						sprᠩ sprᠩ;
						num += sprᠩ.ᜃ();
						num3 = 7;
						continue;
					}
					case 12:
					{
						string text;
						double num5 = ((sprề)this.ᜐ()).ᜀ(new spr\u17B4(text));
						num3 = 13;
						continue;
					}
					case 13:
					{
						double num5;
						if (num5 != 0.0)
						{
							num3 = 8;
							continue;
						}
						goto IL_0092;
					}
					case 14:
						if (this is spr\u2390)
						{
							num3 = 12;
							continue;
						}
						num3 = 2;
						continue;
					case 15:
						goto IL_0117;
					case 16:
						goto IL_01B4;
					case 17:
					{
						sprᠩ sprᠩ;
						if (sprᠩ != null)
						{
							num3 = 11;
							continue;
						}
						goto IL_0092;
					}
					}
					break;
					IL_0092:
					num4++;
					num3 = 6;
					continue;
					IL_0117:
					num2++;
					num3 = 3;
					continue;
					IL_014F:
					num3 = 10;
					continue;
					IL_0174:
					num3 = 0;
					continue;
					IL_0250:
					num3 = 15;
				}
			}
			IL_01B4:
			return num * A_1 / 1000.0;
		}
		}
	}

	// Token: 0x0600396D RID: 14701 RVA: 0x002EB478 File Offset: 0x002EA478
	private FontStyle ᜀ()
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			FontStyle fontStyle;
			for (;;)
			{
				fontStyle = (FontStyle)0;
				string text = this.ᜉ().ᜊ().ᜇ();
				double num2 = this.ᜉ().ᜊ().ᜆ();
				int num3 = 11;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						string text2;
						if (text2.IndexOf(PdfNamedAction.b("ᅽ\ue27f\uee81\ued83\uf785ﶇ\uef89", num)) != -1)
						{
							num3 = 10;
							continue;
						}
						goto IL_0140;
					}
					case 1:
					{
						string text2;
						if (text2.IndexOf(PdfNamedAction.b("\u177d\uf47f\ue381\ue883\uef85\ueb87", num)) == -1)
						{
							if (true)
							{
							}
							num3 = 5;
							continue;
						}
						goto IL_009A;
					}
					case 2:
						fontStyle = FontStyle.Regular;
						num3 = 14;
						continue;
					case 3:
					{
						string text2;
						if (text2.IndexOf(PdfNamedAction.b("ᱽ\uef7f\uee81\ue083", num)) != -1)
						{
							num3 = 6;
							continue;
						}
						goto IL_019F;
					}
					case 4:
						if (fontStyle == (FontStyle)0)
						{
							num3 = 2;
							continue;
						}
						return fontStyle;
					case 5:
						num3 = 0;
						continue;
					case 6:
						fontStyle |= FontStyle.Bold;
						num3 = 12;
						continue;
					case 7:
						goto IL_0140;
					case 8:
					{
						string text2 = text.ToLower();
						num3 = 3;
						continue;
					}
					case 9:
						if (num2 != 0.0)
						{
							goto IL_009A;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return fontStyle;
						default:
							if (false)
							{
							}
							num3 = 13;
							continue;
						}
						break;
					case 10:
						goto IL_009A;
					case 11:
						if (text != null)
						{
							num3 = 8;
							continue;
						}
						goto IL_0140;
					case 12:
						goto IL_019F;
					case 13:
						num3 = 1;
						continue;
					case 14:
						return fontStyle;
					}
					break;
					IL_009A:
					fontStyle |= FontStyle.Italic;
					num3 = 7;
					continue;
					IL_0140:
					num3 = 4;
					continue;
					IL_019F:
					num3 = 9;
				}
			}
			return fontStyle;
		}
		}
	}

	// Token: 0x04002AAA RID: 10922
	private sprἐ ᜀ;

	// Token: 0x04002AAB RID: 10923
	private sprῸ ᜁ;

	// Token: 0x04002AAC RID: 10924
	private sprề ᜂ;

	// Token: 0x04002AAD RID: 10925
	private sprᢻ ᜃ;

	// Token: 0x04002AAE RID: 10926
	private spr\u19DF ᜄ;

	// Token: 0x04002AAF RID: 10927
	private spr\u1B74 ᜅ;

	// Token: 0x04002AB0 RID: 10928
	private ArrayList ᜆ;

	// Token: 0x04002AB1 RID: 10929
	private FontStyle ᜇ;

	// Token: 0x04002AB2 RID: 10930
	private spr\u17DD ᜈ;

	// Token: 0x04002AB3 RID: 10931
	private spr\u17DD ᜉ;

	// Token: 0x04002AB4 RID: 10932
	private object ᜊ = new object();

	// Token: 0x04002AB5 RID: 10933
	private object ᜋ = new object();

	// Token: 0x04002AB6 RID: 10934
	private object ᜌ = new object();

	// Token: 0x04002AB7 RID: 10935
	private object ᜍ = new object();
}
