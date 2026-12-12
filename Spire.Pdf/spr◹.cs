using System;
using System.Collections;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Common;

// Token: 0x02000ACB RID: 2763
internal class spr\u25F9 : spr\u1DDC, spr\u2392
{
	// Token: 0x06005648 RID: 22088 RVA: 0x00453B20 File Offset: 0x00452B20
	internal spr\u25F9(sprᢻ A_0)
	{
		this.ᜆ = new sprᶒ(this);
		this.ᜇ = new spr\u22B4();
		this.ᜈ = new sprᰡ(this);
		this.ᜉ = new spr\u254A(this);
		this.ᜊ = A_0;
		this.ᜅ = (FontStyle)0;
		this.ᜍ = new ArrayList();
	}

	// Token: 0x06005649 RID: 22089 RVA: 0x00453B94 File Offset: 0x00452B94
	internal spr\u22B4 ᜍ()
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

	// Token: 0x0600564A RID: 22090 RVA: 0x00453BD8 File Offset: 0x00452BD8
	internal spr\u1A18[] ᜊ()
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
		return this.ᜄ;
	}

	// Token: 0x0600564B RID: 22091 RVA: 0x00453C1C File Offset: 0x00452C1C
	internal void ᜀ(spr\u1A18[] A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x0600564C RID: 22092 RVA: 0x00453C60 File Offset: 0x00452C60
	public spr\u1A18 ᜑ()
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

	// Token: 0x0600564D RID: 22093 RVA: 0x00453CA4 File Offset: 0x00452CA4
	public void ᜀ(spr\u1A18 A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x0600564E RID: 22094 RVA: 0x00453CE8 File Offset: 0x00452CE8
	internal ArrayList ᜋ()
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
		return this.ᜍ;
	}

	// Token: 0x0600564F RID: 22095 RVA: 0x00453D2C File Offset: 0x00452D2C
	public spr\u1752 ᜌ()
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
		return spr\u25A2.ᜀ();
	}

	// Token: 0x06005650 RID: 22096 RVA: 0x00453D6C File Offset: 0x00452D6C
	public virtual string ᜂ()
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

	// Token: 0x06005651 RID: 22097 RVA: 0x00453DB0 File Offset: 0x00452DB0
	public virtual void ᜃ(string A_0)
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

	// Token: 0x06005652 RID: 22098 RVA: 0x00453DF4 File Offset: 0x00452DF4
	public virtual string ᜀ()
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

	// Token: 0x06005653 RID: 22099 RVA: 0x00453E38 File Offset: 0x00452E38
	public virtual void ᜄ(string A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06005654 RID: 22100 RVA: 0x00453E7C File Offset: 0x00452E7C
	public virtual spr\u17DD ᜅ()
	{
		int num = 2;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 0:
				goto IL_00CF;
			case 1:
				try
				{
					num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00BE;
						case 2:
							goto IL_00C6;
						case 3:
							num = 4;
							continue;
						case 4:
							this.ᜋ = new spr\u17DD((this.ᜀ() != null) ? this.ᜀ() : string.Empty);
							num = 0;
							continue;
						}
						if (spr\u17DD.ᜁ(this.ᜋ, null))
						{
							num = 3;
							continue;
						}
						IL_00BE:
						num = 2;
					}
					IL_00C6:
					goto IL_0108;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_00CF;
			case 2:
				IL_0008:
				break;
			}
			if (spr\u17DD.ᜁ(this.ᜋ, null))
			{
				if (true)
				{
				}
				num = 0;
				continue;
			}
			break;
			IL_00CF:
			Monitor.Enter(obj = this.ᜎ);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0008;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
		}
		IL_0108:
		return this.ᜋ;
	}

	// Token: 0x06005655 RID: 22101 RVA: 0x00453FA8 File Offset: 0x00452FA8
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
		this.ᜋ = A_0;
	}

	// Token: 0x06005656 RID: 22102 RVA: 0x00453FEC File Offset: 0x00452FEC
	public virtual spr\u17DD ᜐ()
	{
		int num = 0;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 0:
				IL_0008:
				break;
			case 1:
				try
				{
					num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00BE;
						case 1:
							num = 3;
							continue;
						case 3:
							this.ᜌ = new spr\u17DD((this.ᜀ() != null) ? this.ᜀ() : string.Empty);
							num = 0;
							continue;
						case 4:
							goto IL_00C6;
						}
						if (spr\u17DD.ᜁ(this.ᜌ, null))
						{
							num = 1;
							continue;
						}
						IL_00BE:
						num = 4;
					}
					IL_00C6:
					goto IL_0108;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_00CF;
			case 2:
				goto IL_00CF;
			}
			if (spr\u17DD.ᜁ(this.ᜌ, null))
			{
				if (true)
				{
				}
				num = 2;
				continue;
			}
			break;
			IL_00CF:
			Monitor.Enter(obj = this.ᜏ);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0008;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
		}
		IL_0108:
		return this.ᜌ;
	}

	// Token: 0x06005657 RID: 22103 RVA: 0x00454118 File Offset: 0x00453118
	public virtual void ᜁ(spr\u17DD A_0)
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
		this.ᜌ = A_0;
	}

	// Token: 0x06005658 RID: 22104 RVA: 0x0045415C File Offset: 0x0045315C
	public virtual string ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x06005659 RID: 22105 RVA: 0x004541A0 File Offset: 0x004531A0
	public virtual void ᜁ(string A_0)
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
		this.ᜂ = A_0;
		this.ᜅ = this.ᜀ(this.ᜂ);
	}

	// Token: 0x0600565A RID: 22106 RVA: 0x004541F4 File Offset: 0x004531F4
	public virtual FontStyle ᜃ()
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

	// Token: 0x0600565B RID: 22107 RVA: 0x00454238 File Offset: 0x00453238
	public virtual spr\u1A5B \u1712()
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
		return this.ᜈ;
	}

	// Token: 0x0600565C RID: 22108 RVA: 0x0045427C File Offset: 0x0045327C
	public virtual spr\u1AE3 ᜎ()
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
		return this.ᜆ;
	}

	// Token: 0x0600565D RID: 22109 RVA: 0x004542C0 File Offset: 0x004532C0
	public virtual sprᾒ ᜄ()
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
		return this.ᜉ;
	}

	// Token: 0x0600565E RID: 22110 RVA: 0x00454304 File Offset: 0x00453304
	public virtual sprᠩ ᜀ(sprᥲ A_0)
	{
		int num = 10;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008E:
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			num2 = 1;
			break;
		}
		spr\u20B8 spr_u20B;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0067;
			case 2:
				goto IL_0096;
			case 3:
				goto IL_007E;
			}
			if (spr\u20B8.ᜀ(spr_u20B = A_0 as spr\u20B8, null))
			{
				num2 = 0;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0067:
		return this.ᜀ(spr_u20B.ᜂ());
		IL_007E:
		spr\u17B4 spr_u17B;
		if (sprᥲ.ᜀ(spr_u17B = A_0 as spr\u17B4, null))
		{
			goto IL_008E;
		}
		throw new sprᰆ(PdfNamedAction.b("쾇\ue689\uf58bﺍ\uf88f늑\udd93튕뢗\uf399\uef9b뺝캟춡킣蚥\udba7\udfa9\udcab\udead\udfaf삱삳펵\udcb7骹\udabb톽늿\ue2c1냃껅ꇇ막\ueccb\ua8cd뿏병ꃓ\uf6d5곗ꏙ곛믝컟", num));
		IL_0096:
		if (true)
		{
		}
		return this.ᜂ(spr_u17B.ᜂ());
	}

	// Token: 0x0600565F RID: 22111 RVA: 0x004543D4 File Offset: 0x004533D4
	public sprᠩ ᜂ(string A_0)
	{
		if (true)
		{
		}
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			num = this.ᜅ(A_0);
			if (num == -1)
			{
				return null;
			}
			break;
		}
		return this.ᜀ(num);
	}

	// Token: 0x06005660 RID: 22112 RVA: 0x00454428 File Offset: 0x00453428
	internal int ᜅ(string A_0)
	{
		Hashtable hashtable;
		for (;;)
		{
			for (;;)
			{
				spr\u254A spr_u254A = this.ᜄ() as spr\u254A;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00B2;
					case 1:
						if (spr_u254A != null)
						{
							num = 2;
							continue;
						}
						return -1;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							hashtable = spr_u254A.ᜁ();
							num = 3;
							continue;
						}
						break;
					case 3:
						if (true)
						{
						}
						if (hashtable.ContainsKey(A_0))
						{
							num = 0;
							continue;
						}
						return -1;
					}
					break;
				}
			}
		}
		IL_00B2:
		spr\u20B8 spr_u20B = (spr\u20B8)this.ᜄ().ᜁ((char)((int)hashtable[A_0]));
		return spr_u20B.ᜂ();
	}

	// Token: 0x06005661 RID: 22113 RVA: 0x004544EC File Offset: 0x004534EC
	public sprᠩ ᜀ(int A_0)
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
			switch (0)
			{
			}
			break;
		}
		spr\u1A18 spr_u1A;
		for (;;)
		{
			spr_u1A = this.ᜑ();
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0092;
				case 1:
				{
					byte b;
					spr_u1A = this.ᜄ[(int)b];
					num = 0;
					continue;
				}
				case 2:
				{
					byte b;
					if ((int)b < this.ᜄ.Length)
					{
						num = 1;
						continue;
					}
					goto IL_00FB;
				}
				case 3:
					if (this.ᜄ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00FB;
				case 4:
					num = 6;
					continue;
				case 5:
				{
					byte b = this.ᜍ().ᜀ().ᜀ(A_0);
					num = 2;
					continue;
				}
				case 6:
					if (this.ᜄ.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00FB;
				}
				break;
			}
		}
		IL_0092:
		IL_00FB:
		if (true)
		{
		}
		double num2 = spr_u1A.ᜁ().ᜀ;
		int num3;
		int num4;
		this.ᜇ.ᜇ().ᜀ(A_0, out num3, out num4);
		spr\u245F spr_u245F = new spr\u245F(this.ᜑ().ᜂ().ᜌ);
		sprᠩ sprᠩ = new sprᠩ();
		sprᩑ sprᩑ = new sprᩑ(spr_u245F, this, spr_u1A, sprᠩ);
		spr_u245F.ᜀ(sprᩑ);
		sprᩑ.\u171B().ᜀ(num2);
		spr_u245F.ᜁ(new spr\u19DF(this.ᜇ.ᜇ().ᜀ(), num3, num4));
		return sprᠩ;
	}

	// Token: 0x06005662 RID: 22114 RVA: 0x00454680 File Offset: 0x00453680
	public sprᥲ[] \u1714()
	{
		sprᥲ[] array;
		int num;
		int num2;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0087:
			array[num] = new spr\u20B8(num2);
			num++;
			num2++;
			if (true)
			{
			}
			num3 = 3;
			break;
		default:
			if (false)
			{
			}
			goto IL_003E;
		}
		for (;;)
		{
			IL_0028:
			switch (num3)
			{
			case 0:
				return array;
			case 1:
				if (num2 >= this.ᜇ.ᜇ().ᜅ())
				{
					num3 = 0;
					continue;
				}
				goto IL_0087;
			case 2:
				goto IL_0062;
			case 3:
				goto IL_0062;
			}
			goto IL_003E;
			IL_0062:
			num3 = 1;
		}
		return array;
		IL_003E:
		array = new sprᥲ[this.ᜇ.ᜇ().ᜅ()];
		num = 0;
		num2 = 0;
		num3 = 2;
		goto IL_0028;
	}

	// Token: 0x06005663 RID: 22115 RVA: 0x00454738 File Offset: 0x00453738
	public GlyphIDTypeEnum ᜏ()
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
		return GlyphIDTypeEnum.Int32Index;
	}

	// Token: 0x06005664 RID: 22116 RVA: 0x00454774 File Offset: 0x00453774
	public sprᢻ \u1713()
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
		return this.ᜊ;
	}

	// Token: 0x06005665 RID: 22117 RVA: 0x004547B8 File Offset: 0x004537B8
	public double ᜀ(string A_0, double A_1)
	{
		switch (0)
		{
		default:
		{
			double num;
			for (;;)
			{
				num = 0.0;
				Hashtable hashtable = ((spr\u254A)this.ᜄ()).ᜂ();
				int num2 = 0;
				int num3 = 9;
				for (;;)
				{
					int num4;
					sprᠩ sprᠩ;
					switch (num3)
					{
					case 0:
					{
						string[] array;
						if (num4 >= array.Length)
						{
							num3 = 12;
							continue;
						}
						string text = array[num4];
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015E;
						default:
							if (false)
							{
							}
							num3 = 2;
							continue;
						}
						break;
					}
					case 1:
						if (sprᠩ != null)
						{
							num3 = 5;
							continue;
						}
						goto IL_0095;
					case 2:
					{
						string text;
						if (hashtable.ContainsKey(text))
						{
							num3 = 3;
							continue;
						}
						goto IL_0095;
					}
					case 3:
					{
						string text;
						int num5 = (int)hashtable[text];
						sprᠩ = this.ᜀ(new spr\u20B8(num5));
						num3 = 1;
						continue;
					}
					case 4:
						goto IL_00FD;
					case 5:
						goto IL_015E;
					case 6:
						goto IL_0076;
					case 7:
					{
						if (num2 >= A_0.Length)
						{
							num3 = 11;
							continue;
						}
						string[] array2 = sprᦻ.ᜀ().ᜀ((int)A_0[num2]);
						string[] array = array2;
						num4 = 0;
						num3 = 10;
						continue;
					}
					case 8:
						goto IL_014C;
					case 9:
						goto IL_00FD;
					case 10:
						goto IL_0076;
					case 11:
						goto IL_011E;
					case 12:
						goto IL_014C;
					}
					break;
					IL_0076:
					num3 = 0;
					continue;
					IL_0095:
					num4++;
					num3 = 6;
					continue;
					IL_00FD:
					num3 = 7;
					continue;
					IL_014C:
					num2++;
					num3 = 4;
					continue;
					IL_015E:
					num += sprᠩ.ᜃ();
					if (true)
					{
					}
					num3 = 8;
				}
			}
			IL_011E:
			return num * A_1 / 1000.0;
		}
		}
	}

	// Token: 0x06005666 RID: 22118 RVA: 0x00454990 File Offset: 0x00453990
	private FontStyle ᜀ(string A_0)
	{
		int num = 15;
		FontStyle fontStyle;
		for (;;)
		{
			fontStyle = (FontStyle)0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009D;
				case 1:
					fontStyle = FontStyle.Regular;
					num2 = 3;
					continue;
				case 2:
				{
					string text = A_0.ToLower();
					num2 = 8;
					continue;
				}
				case 3:
					return fontStyle;
				case 4:
					if (true)
					{
					}
					if (A_0 != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0066;
				case 5:
				{
					string text;
					if (text.IndexOf(PdfNamedAction.b("\uef8c\ue08e\ufd90\uf792", num)) != -1)
					{
						num2 = 10;
						continue;
					}
					goto IL_0066;
				}
				case 6:
					fontStyle |= FontStyle.Italic;
					num2 = 0;
					continue;
				case 7:
					goto IL_0066;
				case 8:
				{
					string text;
					if (text.IndexOf(PdfNamedAction.b("\ue48cﮎ\uf090ﾒﲔ\uf496", num)) != -1)
					{
						num2 = 6;
						continue;
					}
					goto IL_009D;
				}
				case 9:
					if (fontStyle != (FontStyle)0)
					{
						return fontStyle;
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
						num2 = 1;
						continue;
					}
					break;
				case 10:
					fontStyle |= FontStyle.Bold;
					num2 = 7;
					continue;
				}
				break;
				IL_0066:
				num2 = 9;
				continue;
				IL_009D:
				num2 = 5;
			}
		}
		return fontStyle;
	}

	// Token: 0x04003D81 RID: 15745
	private string ᜀ;

	// Token: 0x04003D82 RID: 15746
	private string ᜁ;

	// Token: 0x04003D83 RID: 15747
	private string ᜂ;

	// Token: 0x04003D84 RID: 15748
	private spr\u1A18 ᜃ;

	// Token: 0x04003D85 RID: 15749
	private spr\u1A18[] ᜄ;

	// Token: 0x04003D86 RID: 15750
	private FontStyle ᜅ;

	// Token: 0x04003D87 RID: 15751
	private sprᶒ ᜆ;

	// Token: 0x04003D88 RID: 15752
	private spr\u22B4 ᜇ;

	// Token: 0x04003D89 RID: 15753
	private sprᰡ ᜈ;

	// Token: 0x04003D8A RID: 15754
	private spr\u254A ᜉ;

	// Token: 0x04003D8B RID: 15755
	private sprᢻ ᜊ;

	// Token: 0x04003D8C RID: 15756
	private spr\u17DD ᜋ;

	// Token: 0x04003D8D RID: 15757
	private spr\u17DD ᜌ;

	// Token: 0x04003D8E RID: 15758
	private ArrayList ᜍ;

	// Token: 0x04003D8F RID: 15759
	private object ᜎ = new object();

	// Token: 0x04003D90 RID: 15760
	private object ᜏ = new object();
}
