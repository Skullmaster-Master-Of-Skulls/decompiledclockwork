using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000B50 RID: 2896
internal sealed class spr\u24B8
{
	// Token: 0x06005AC5 RID: 23237 RVA: 0x0048C148 File Offset: 0x0048B148
	public long ᜅ()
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
		return this.ᜋ;
	}

	// Token: 0x06005AC6 RID: 23238 RVA: 0x0048C18C File Offset: 0x0048B18C
	public spr\u24B8()
	{
		this.ᜌ = CompressionLevel.Default;
		this.ᜍ = 15;
		base..ctor();
	}

	// Token: 0x06005AC7 RID: 23239 RVA: 0x0048C1B0 File Offset: 0x0048B1B0
	public spr\u24B8(CompressionMode A_0)
	{
		int num = 6;
		this.ᜌ = CompressionLevel.Default;
		this.ᜍ = 15;
		base..ctor();
		if (A_0 == CompressionMode.Compress)
		{
			int num2 = this.ᜄ();
			if (num2 != 0)
			{
				throw new spr\u2448(PdfNamedAction.b("잃\ue785\ue687\ue489\ue38b揄낏ﮑ望ﾕ\uec97\uf399ﶛ\uf29d즟\ud8a1솣蚥캧얩\udeab躭풯ힱ튳\udab5\ud9b7캹\ud9bb邽", num));
			}
		}
		else
		{
			if (A_0 != CompressionMode.Decompress)
			{
				throw new spr\u2448(PdfNamedAction.b("춃\ue885ﺇ\ueb89\ue08b\ue78d\uf48f늑캓歹\uf197\uf899쾛\uea9d튟잡얣쮥\ueea7용춫\ud8ad\udfaf삱骳", num));
			}
			int num3 = this.ᜆ();
			if (num3 != 0)
			{
				throw new spr\u2448(PdfNamedAction.b("잃\ue785\ue687\ue489\ue38b揄낏ﮑ望ﾕ\uec97\uf399ﶛ\uf29d즟\ud8a1솣蚥캧얩\udeab躭\ud9af\udcb1튳\udab5\ud9b7캹\ud9bb邽", num));
			}
		}
	}

	// Token: 0x06005AC8 RID: 23240 RVA: 0x0048C23C File Offset: 0x0048B23C
	public int ᜆ()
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
		return this.ᜀ(this.ᜍ);
	}

	// Token: 0x06005AC9 RID: 23241 RVA: 0x0048C284 File Offset: 0x0048B284
	public int ᜁ(bool A_0)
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
		return this.ᜀ(this.ᜍ, A_0);
	}

	// Token: 0x06005ACA RID: 23242 RVA: 0x0048C2CC File Offset: 0x0048B2CC
	public int ᜀ(int A_0)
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
		this.ᜍ = A_0;
		return this.ᜀ(A_0, true);
	}

	// Token: 0x06005ACB RID: 23243 RVA: 0x0048C318 File Offset: 0x0048B318
	public int ᜀ(int A_0, bool A_1)
	{
		int num = 5;
		this.ᜍ = A_0;
		if (this.ᜉ != null)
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
				break;
			}
			throw new spr\u2448(PdfNamedAction.b("\uda82\uea84\uf286ꦈ\ue68a\uec8c\uf68e놐ﶒ杖\ue396릘\uf89aﲜ\uf39e춠莢\ueca4즦삨\udfaa쒬캮\uddb0\udab2쾴튶\uf0b8햺\udbbc펾ꃀ럂ꃄ\uefc6\ue0c8\uebca곌\ua9ceꗐ뛒\ua7d4\uf7d6뫘뫚뇜돞裠跢苤쟦ꃨ藪蓬鯮飰鋲駴黶菸黺맼髾最漂搄猆氈⌊␌ℎ", num));
		}
		this.ᜊ = new sprឨ(A_1);
		return this.ᜊ.ᜀ(this, A_0);
	}

	// Token: 0x06005ACC RID: 23244 RVA: 0x0048C39C File Offset: 0x0048B39C
	public int ᜁ(FlushType A_0)
	{
		int num = 5;
		if (this.ᜊ == null)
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
				break;
			}
			throw new spr\u2448(PdfNamedAction.b("춂\uea84Ꞇ삈\ue58a\ueb8c\ue38e\uf090\ue792\uf094랖쪘\uef9aﲜ\ueb9e쒠芢", num));
		}
		return this.ᜊ.ᜀ(A_0);
	}

	// Token: 0x06005ACD RID: 23245 RVA: 0x0048C40C File Offset: 0x0048B40C
	public int ᜀ()
	{
		int num = 11;
		if (this.ᜊ == null)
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
				break;
			}
			throw new spr\u2448(PdfNamedAction.b("있\ue48a권욎ﾐ\uf592璉\uf696\ued98ﺚ붜첞햠슢톤슦袨", num));
		}
		int num2 = this.ᜊ.ᜁ();
		this.ᜊ = null;
		return num2;
	}

	// Token: 0x06005ACE RID: 23246 RVA: 0x0048C484 File Offset: 0x0048B484
	public int ᜃ()
	{
		int num = 5;
		if (this.ᜊ == null)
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
				break;
			}
			throw new spr\u2448(PdfNamedAction.b("춂\uea84Ꞇ삈\ue58a\ueb8c\ue38e\uf090\ue792\uf094랖쪘\uef9aﲜ\ueb9e쒠芢", num));
		}
		return this.ᜊ.ᜃ();
	}

	// Token: 0x06005ACF RID: 23247 RVA: 0x0048C4F4 File Offset: 0x0048B4F4
	public int ᜄ()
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
		return this.ᜀ(true);
	}

	// Token: 0x06005AD0 RID: 23248 RVA: 0x0048C538 File Offset: 0x0048B538
	public int ᜀ(CompressionLevel A_0)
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
		this.ᜌ = A_0;
		return this.ᜀ(true);
	}

	// Token: 0x06005AD1 RID: 23249 RVA: 0x0048C584 File Offset: 0x0048B584
	public int ᜀ(CompressionLevel A_0, bool A_1)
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
		this.ᜌ = A_0;
		return this.ᜀ(A_1);
	}

	// Token: 0x06005AD2 RID: 23250 RVA: 0x0048C5D0 File Offset: 0x0048B5D0
	public int ᜀ(CompressionLevel A_0, int A_1)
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
		this.ᜍ = A_1;
		return this.ᜀ(true);
	}

	// Token: 0x06005AD3 RID: 23251 RVA: 0x0048C620 File Offset: 0x0048B620
	public int ᜀ(CompressionLevel A_0, int A_1, bool A_2)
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
		this.ᜍ = A_1;
		return this.ᜀ(A_2);
	}

	// Token: 0x06005AD4 RID: 23252 RVA: 0x0048C670 File Offset: 0x0048B670
	private int ᜀ(bool A_0)
	{
		int num = 6;
		if (this.ᜊ != null)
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
				break;
			}
			throw new spr\u2448(PdfNamedAction.b("\udd83\ue985ﶇꪉ\ue18b\uef8d\ue98f늑望秊\uec97몙ﾛﾝ첟캡蒣\uefa5욧쎩\ud8ab잭톯\udeb1\uddb3첵\uddb7ﺹ\ud9bb\ud8bd겿ꏁ냃ꏅ\ue0c7\ue3c9\ueccb꿍뛏ꛑ뇓ꓕ\uf8d7맙뷛닝賟诡諣臥죧ꏩ苫蟭蓯鯱闳髵釷胹駻럽滿搁栃朅簇漉␋✍㸏", num));
		}
		this.ᜉ = new spr\u1756();
		this.ᜉ.ᜀ(A_0);
		return this.ᜉ.ᜀ(this, this.ᜌ, this.ᜍ, this.ᜎ);
	}

	// Token: 0x06005AD5 RID: 23253 RVA: 0x0048C708 File Offset: 0x0048B708
	public int ᜀ(FlushType A_0)
	{
		int num = 7;
		if (this.ᜉ == null)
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
				break;
			}
			throw new spr\u2448(PdfNamedAction.b("쮄\ue886ꦈ쾊\ue88c\ue98e\ufd90\uf292\ue194\uf296릘좚\ue99cﺞ햠욢蒤", num));
		}
		return this.ᜉ.ᜁ(A_0);
	}

	// Token: 0x06005AD6 RID: 23254 RVA: 0x0048C778 File Offset: 0x0048B778
	public int ᜁ()
	{
		int num = 5;
		if (true)
		{
		}
		if (this.ᜉ == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0041;
			}
			if (false)
			{
			}
			IL_0041:
			throw new spr\u2448(PdfNamedAction.b("춂\uea84Ꞇ춈\uee8a\ueb8c\ue38e\uf090\ue792\uf094랖쪘\uef9aﲜ\ueb9e쒠芢", num));
		}
		int num2 = this.ᜉ.ᜄ();
		this.ᜉ = null;
		return num2;
	}

	// Token: 0x06005AD7 RID: 23255 RVA: 0x0048C7F0 File Offset: 0x0048B7F0
	public void ᜇ()
	{
		int num = 0;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (this.ᜉ == null)
			{
				if (true)
				{
				}
				throw new spr\u2448(PdfNamedAction.b("ぽ\uef7fꊁ삃\ue385\uee87\ue689\ued8b揄\uf58f늑잓\ue295聯\uee99鍊뾝", num));
			}
			break;
		}
		this.ᜉ.ᜇ();
	}

	// Token: 0x06005AD8 RID: 23256 RVA: 0x0048C860 File Offset: 0x0048B860
	public int ᜀ(CompressionLevel A_0, CompressionStrategy A_1)
	{
		int num = 9;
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
			if (this.ᜉ == null)
			{
				throw new spr\u2448(PdfNamedAction.b("즆\ue688ꮊ즌\uea8e\uf790ﾒ\uf494\ue396ﲘ뮚캜\ueb9e삠힢삤蚦", num));
			}
			break;
		}
		return this.ᜉ.ᜀ(A_0, A_1);
	}

	// Token: 0x06005AD9 RID: 23257 RVA: 0x0048C8D0 File Offset: 0x0048B8D0
	public int ᜀ(byte[] A_0)
	{
		int num = 16;
		for (;;)
		{
			IL_0009:
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜉ != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0095;
				case 1:
					goto IL_0086;
				case 3:
					goto IL_0055;
				}
				if (this.ᜊ != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 3;
						break;
					}
				}
				else
				{
					num2 = 0;
				}
			}
		}
		IL_0055:
		return this.ᜊ.ᜀ(A_0);
		IL_0086:
		return this.ᜉ.ᜀ(A_0);
		IL_0095:
		if (true)
		{
		}
		throw new spr\u2448(PdfNamedAction.b("삍ﾏ늑\udd93\uf895ﺗ\uf699ﶛ\uea9d얟芡쮣풥袧\ueea9즫좭\udcaf펱삳펵颷즹좻\udfbd뒿ꟁ\ue5c3", num));
	}

	// Token: 0x06005ADA RID: 23258 RVA: 0x0048C990 File Offset: 0x0048B990
	internal void ᜂ()
	{
		int num = 0;
		for (;;)
		{
			int ᝇ = this.ᜉ.ᝇ;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜉ.ᝆ.Length > this.ᜉ.ᝄ)
					{
						num2 = 4;
						continue;
					}
					goto IL_0086;
				case 1:
					return;
				case 2:
					return;
				case 3:
					if (this.ᜄ.Length < this.ᜅ + ᝇ)
					{
						num2 = 15;
						continue;
					}
					Array.Copy(this.ᜉ.ᝆ, this.ᜉ.ᝄ, this.ᜄ, this.ᜅ, ᝇ);
					this.ᜅ += ᝇ;
					this.ᜉ.ᝄ += ᝇ;
					this.ᜇ += (long)ᝇ;
					this.ᜆ -= ᝇ;
					this.ᜉ.ᝇ -= ᝇ;
					num2 = 12;
					continue;
				case 4:
					num2 = 10;
					continue;
				case 5:
					if (ᝇ > this.ᜆ)
					{
						if (true)
						{
						}
						num2 = 13;
						continue;
					}
					goto IL_0102;
				case 6:
					num2 = 3;
					continue;
				case 7:
					goto IL_0102;
				case 8:
					this.ᜉ.ᝄ = 0;
					num2 = 1;
					continue;
				case 9:
					if (this.ᜉ.ᝆ.Length >= this.ᜉ.ᝄ + ᝇ)
					{
						num2 = 6;
						continue;
					}
					goto IL_0086;
				case 10:
					if (this.ᜄ.Length > this.ᜅ)
					{
						num2 = 14;
						continue;
					}
					goto IL_0086;
				case 11:
					if (ᝇ == 0)
					{
						num2 = 2;
						continue;
					}
					num2 = 0;
					continue;
				case 12:
					if (this.ᜉ.ᝇ == 0)
					{
						num2 = 8;
						continue;
					}
					return;
				case 13:
					goto IL_01C4;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C4;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				case 15:
					goto IL_0206;
				}
				break;
				IL_0102:
				num2 = 11;
				continue;
				IL_01C4:
				ᝇ = this.ᜆ;
				num2 = 7;
			}
		}
		IL_0086:
		throw new spr\u2448(string.Format(PdfNamedAction.b("㝽\uee7f\uf481\ue583\uea85\ue187\uee89겋\udd8d\ue48f\uf391\ue093\uf395뚗몙뒛\uee9d얟첡삣쾥욧충芫\ue2ad햯\udcb1펳습킷螹잻躽붿\ueec1\ue4c3뛅귇\ua4c9\ua8cbꟍ뻏뗑韓맕귗듙\ua8db\ue3dd鯟폡駣쿥", num), this.ᜉ.ᝆ.Length, this.ᜉ.ᝇ));
		IL_0206:
		goto IL_0086;
	}

	// Token: 0x06005ADB RID: 23259 RVA: 0x0048CC44 File Offset: 0x0048BC44
	internal int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num;
		for (;;)
		{
			num = this.ᜂ;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num > A_2)
					{
						num2 = 7;
						continue;
					}
					goto IL_00E5;
				case 1:
					if (num == 0)
					{
						num2 = 2;
						continue;
					}
					this.ᜂ -= num;
					num2 = 3;
					continue;
				case 2:
					goto IL_0101;
				case 3:
					if (this.ᜉ.ᜉ())
					{
						num2 = 4;
						continue;
					}
					goto IL_0103;
				case 4:
					this.ᜋ = sprᴣ.ᜀ(this.ᜋ, this.ᜀ, this.ᜁ, num);
					num2 = 5;
					continue;
				case 5:
					goto IL_00E3;
				case 6:
					goto IL_00E5;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return 0;
					}
					if (false)
					{
					}
					if (true)
					{
					}
					num = A_2;
					num2 = 6;
					continue;
				}
				break;
				IL_00E5:
				num2 = 1;
			}
		}
		return 0;
		IL_00E3:
		goto IL_0103;
		IL_0101:
		return 0;
		IL_0103:
		Array.Copy(this.ᜀ, this.ᜁ, A_0, A_1, num);
		this.ᜁ += num;
		this.ᜃ += (long)num;
		return num;
	}

	// Token: 0x04003F69 RID: 16233
	public byte[] ᜀ;

	// Token: 0x04003F6A RID: 16234
	public int ᜁ;

	// Token: 0x04003F6B RID: 16235
	public int ᜂ;

	// Token: 0x04003F6C RID: 16236
	public long ᜃ;

	// Token: 0x04003F6D RID: 16237
	public byte[] ᜄ;

	// Token: 0x04003F6E RID: 16238
	public int ᜅ;

	// Token: 0x04003F6F RID: 16239
	public int ᜆ;

	// Token: 0x04003F70 RID: 16240
	public long ᜇ;

	// Token: 0x04003F71 RID: 16241
	public string ᜈ;

	// Token: 0x04003F72 RID: 16242
	internal spr\u1756 ᜉ;

	// Token: 0x04003F73 RID: 16243
	internal sprឨ ᜊ;

	// Token: 0x04003F74 RID: 16244
	internal long ᜋ;

	// Token: 0x04003F75 RID: 16245
	public CompressionLevel ᜌ;

	// Token: 0x04003F76 RID: 16246
	public int ᜍ;

	// Token: 0x04003F77 RID: 16247
	public CompressionStrategy ᜎ;
}
