using System;
using System.Collections;
using System.Data;
using Spire.Pdf.Actions;

// Token: 0x02000BCB RID: 3019
internal class spr\u2314
{
	// Token: 0x06005EBD RID: 24253 RVA: 0x004B472C File Offset: 0x004B372C
	internal bool ᜅ()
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

	// Token: 0x06005EBE RID: 24254 RVA: 0x004B4770 File Offset: 0x004B3770
	internal void ᜀ(bool A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x06005EBF RID: 24255 RVA: 0x004B47B4 File Offset: 0x004B37B4
	public int ᜄ()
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

	// Token: 0x06005EC0 RID: 24256 RVA: 0x004B47F8 File Offset: 0x004B37F8
	public int ᜈ()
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
		return this.ᜀ();
	}

	// Token: 0x06005EC1 RID: 24257 RVA: 0x004B483C File Offset: 0x004B383C
	public string[] ᜆ()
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

	// Token: 0x06005EC2 RID: 24258 RVA: 0x004B4880 File Offset: 0x004B3880
	public string[] ᜇ()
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
		return this.ᜂ();
	}

	// Token: 0x06005EC3 RID: 24259 RVA: 0x004B48C4 File Offset: 0x004B38C4
	private spr\u2314()
	{
		this.ᜅ = true;
		base..ctor();
	}

	// Token: 0x06005EC4 RID: 24260 RVA: 0x004B48E0 File Offset: 0x004B38E0
	public spr\u2314(DataTable A_0)
	{
		int num = 5;
		this.ᜅ = true;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("잂\ue484\uf386\ue888ꮊ歷\uee8e\uf390ﾒ\uf094랖滛漢\uf39c뾞쾠첢톤螦쮨캪趬솮쒰\udfb2\ud9b4", num), PdfNamedAction.b("\uf782\ue484\ue586\ue588\uee8a", num));
		}
		this.ᜀ(A_0);
	}

	// Token: 0x06005EC5 RID: 24261 RVA: 0x004B4934 File Offset: 0x004B3934
	public spr\u2314(DataSet A_0, string A_1)
		: this(spr\u2314.ᜀ(A_0, A_1))
	{
	}

	// Token: 0x06005EC6 RID: 24262 RVA: 0x004B4950 File Offset: 0x004B3950
	public spr\u2314(DataView A_0)
		: this(spr\u2314.ᜀ(A_0))
	{
	}

	// Token: 0x06005EC7 RID: 24263 RVA: 0x004B496C File Offset: 0x004B396C
	public spr\u2314(DataColumn A_0)
	{
		int num = 1;
		this.ᜅ = true;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("㱾\uee80\uef82\uf084\uea86\ue788ꮊ\uee8c\uee8eﾐ뎒ﮔ\uf896\ued98뮚ﾜ爵膠춢키쮦얨", num), PdfNamedAction.b("᱾\uee80\uef82\uf084\uea86\ue788", num));
		}
		if (A_0.Table == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("㭾\ue080\uf782\ue484Ꞇ\uea88\ue48a\ue18c搜ﲐﶒ떔殺\uec98\ue89a\ue99c뾞쎠욢즤좦잨첪趬\udbae\udeb0鎲운\ud8b6풸\udeba鶼쮾ꃀꇂ꧄ꋆ", num), PdfNamedAction.b("᱾\uee80\uef82\uf084\uea86\ue788", num));
		}
		this.ᜃ = A_0;
		this.ᜂ = 1;
		this.ᜁ = this.ᜃ.Table.Rows.Count;
	}

	// Token: 0x06005EC8 RID: 24264 RVA: 0x004B4A0C File Offset: 0x004B3A0C
	public spr\u2314(Array A_0)
	{
		int num = 15;
		this.ᜅ = true;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentException(PdfNamedAction.b("첌ﶎ\ue390\uf292\uec94랖滛漢\uf39c뢞쾠莢잤슦覨얪\ud8ac쎮\uddb0", num), PdfNamedAction.b("\uec8cﶎ\ue390\uf292\uec94", num));
		}
		if (!this.ᜁ(A_0, ref this.ᜂ))
		{
			throw new ArgumentException(PdfNamedAction.b("삌\ue08e\ue390\uf692떔\ue396\uf198漢\uf39c뾞캠춢삤螦욨\ud9aa趬\udbae우\udcb2閴펶킸횺\ud8bc톾닀ꫂ\uaac4꧆뫈\uebca껌껎뿐\uf3d2믔룖귘ﯚ뿜뫞쇠郢郤韦駨蓪鿬鯮铰韲헴飶诸\udbfa볼跾猀戂簄✆愈樊縌⼎甐稒猔焖簘椚砜焞唠\u0322䤤䈦䜨䰪夬䜮", num), PdfNamedAction.b("\uec8cﶎ\ue390\uf292\uec94", num));
		}
		this.ᜄ = A_0;
		this.ᜁ = this.ᜄ.GetLength(0);
	}

	// Token: 0x06005EC9 RID: 24265 RVA: 0x004B4AA4 File Offset: 0x004B3AA4
	public string[] ᜀ(ref int A_0)
	{
		int num = 17;
		int num2 = 8;
		for (;;)
		{
			string[] array;
			switch (num2)
			{
			case 0:
				if (this.ᜄ != null)
				{
					num2 = 2;
					continue;
				}
				return array;
			case 1:
				return array;
			case 2:
				array = this.ᜀ(this.ᜄ, ref A_0);
				num2 = 1;
				continue;
			case 3:
				if (true)
				{
				}
				if (this.ᜃ != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_00FB;
			case 4:
				goto IL_007A;
			case 5:
				if (A_0 < this.ᜁ)
				{
					num2 = 12;
					continue;
				}
				return array;
			case 6:
				if (this.ᜀ != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_007A;
			case 7:
				array = this.ᜀ(this.ᜃ, ref A_0);
				num2 = 11;
				continue;
			case 9:
				goto IL_005A;
			case 10:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0131;
					}
				}
				IL_0131:
				if (false)
				{
				}
				array = this.ᜀ(this.ᜀ, ref A_0);
				num2 = 4;
				continue;
			case 11:
				goto IL_00FB;
			case 12:
				num2 = 6;
				continue;
			}
			if (A_0 < 0)
			{
				num2 = 9;
				continue;
			}
			array = null;
			num2 = 5;
			continue;
			IL_007A:
			num2 = 3;
			continue;
			IL_00FB:
			num2 = 0;
		}
		IL_005A:
		throw new IndexOutOfRangeException(PdfNamedAction.b("\udb8e戀\uf692떔ﺖ\uf798ﾚ\uf89c\ue79e膠캢키풦\udda8讪쾬쪮醰\udfb2킴쒶쪸鮺즼ힾꃀ귂\ue5c4뗆ꛈ볊뻌\uefce닐볒ꃔ맖귘ﯚ닜귞賠賢韤苦짨蓪鿬쿮铰苲胴鋶闸裺\uddfc课椀戂欄✆猈渊缌怎", num));
	}

	// Token: 0x06005ECA RID: 24266 RVA: 0x004B4C34 File Offset: 0x004B3C34
	public bool ᜁ(int A_0)
	{
		int num = 1;
		bool flag;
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
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3 = this.ᜀ(A_0);
					flag = this.ᜀ.Columns[num3].ReadOnly;
					num2 = 11;
					continue;
				}
				case 1:
					flag = this.ᜄ.IsReadOnly;
					num2 = 4;
					continue;
				case 2:
					num2 = 5;
					continue;
				case 3:
					if (this.ᜄ != null)
					{
						num2 = 1;
						continue;
					}
					return flag;
				case 4:
					return flag;
				case 5:
					if (A_0 >= this.ᜀ())
					{
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					flag = false;
					num2 = 9;
					continue;
				case 6:
					goto IL_010A;
				case 8:
					goto IL_0108;
				case 9:
					if (this.ᜀ != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_008D;
				case 10:
					flag = this.ᜃ.ReadOnly;
					num2 = 6;
					continue;
				case 11:
					goto IL_008D;
				case 12:
					if (this.ᜃ != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_010A;
				}
				if (A_0 >= 0)
				{
					num2 = 2;
					continue;
				}
				break;
				IL_008D:
				num2 = 12;
				continue;
				IL_010A:
				num2 = 3;
			}
			IL_00A7:
			throw new IndexOutOfRangeException(PdfNamedAction.b("⭾\ue980\ue682ꖄ\uee86\ue788\uef8a\ue88c\uf78e놐ﺒ\ue094\ue496\ued98뮚ﾜ爵膠쾢삤풦\udaa8讪\ud9ac잮킰\uddb2閴풶횸ힺ좼튾꿀냂\ue5c4꓆ꛈ뻊ꏌ믎\uf1d0볒\ua7d4뫖뛘\ua9da룜\uffde闠询蓤触짨蓪鿬쿮铰苲胴零闸\udbfa觼郾℀礂怄甆昈┊", num));
			IL_0108:
			goto IL_00A7;
		}
		}
		return flag;
	}

	// Token: 0x06005ECB RID: 24267 RVA: 0x004B4DC0 File Offset: 0x004B3DC0
	public MappingType ᜃ(int A_0)
	{
		int num = 6;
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
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (A_0 >= this.ᜀ())
					{
						num2 = 1;
						continue;
					}
					MappingType mappingType = MappingType.Hidden;
					num2 = 8;
					continue;
				}
				case 1:
					goto IL_00FC;
				case 2:
					goto IL_00FE;
				case 3:
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 4:
					goto IL_0091;
				case 5:
				{
					if (this.ᜄ != null)
					{
						num2 = 7;
						continue;
					}
					MappingType mappingType;
					return mappingType;
				}
				case 6:
				{
					int num3 = this.ᜀ(A_0);
					MappingType mappingType = this.ᜀ.Columns[num3].ColumnMapping;
					num2 = 4;
					continue;
				}
				case 7:
					goto IL_011C;
				case 8:
					if (this.ᜀ != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0091;
				case 9:
					if (this.ᜃ != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_00FE;
				case 11:
				{
					MappingType mappingType = this.ᜃ.ColumnMapping;
					num2 = 2;
					continue;
				}
				}
				if (A_0 >= 0)
				{
					num2 = 3;
					continue;
				}
				break;
				IL_0091:
				num2 = 9;
				continue;
				IL_00FE:
				num2 = 5;
			}
			IL_00FC:
			break;
			IL_011C:
			throw new ArgumentException(PdfNamedAction.b("얃\uf485慎\ueb89\uf58b꺍\uf48f\ufd91\uf193\ue595뢗\uf499\uf39b\uea9d肟쪡얣킥춧誩솫쾭삯슱\uddb3\ud8b5\udfb7骹좻잽낿ꟁ\ue4c3뛅뫇ꗉ볋ꯍ\ua4cfꯑ", num));
		}
		}
		throw new IndexOutOfRangeException(PdfNamedAction.b("킃\uee85\ued87ꪉ\ue58b\ue08d\uf48f\uf791\uec93뚕\uf597\uef99\uef9b\uea9d肟삡솣蚥쒧쾩\udfab\uddad邯욱\udcb3ힵ횷骹\udfbb톽겿럁꧃\ua8c5믇\ueac9꿋ꇍꗏ병ꃓ\uf6d5럗꣙뇛뇝鋟蟡쓣觥髧쫩觫鿭藯韱飳藵\ud8f7軹铻鿽滿∁縃挅稇攉", num));
	}

	// Token: 0x06005ECC RID: 24268 RVA: 0x004B4F40 File Offset: 0x004B3F40
	public Type ᜅ(int A_0)
	{
		int num = 4;
		Type type;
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
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 9;
					continue;
				case 1:
					return type;
				case 2:
					type = this.ᜀ(this.ᜄ);
					num2 = 1;
					continue;
				case 3:
					goto IL_0101;
				case 4:
					if (this.ᜄ != null)
					{
						num2 = 2;
						continue;
					}
					return type;
				case 6:
					goto IL_0103;
				case 7:
				{
					int num3 = this.ᜀ(A_0);
					type = this.ᜀ.Columns[num3].DataType;
					if (true)
					{
					}
					num2 = 8;
					continue;
				}
				case 8:
					goto IL_008D;
				case 9:
					if (A_0 >= this.ᜀ())
					{
						num2 = 3;
						continue;
					}
					type = null;
					num2 = 12;
					continue;
				case 10:
					type = this.ᜃ.DataType;
					num2 = 6;
					continue;
				case 11:
					if (this.ᜃ != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0103;
				case 12:
					if (this.ᜀ != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_008D;
				}
				if (A_0 >= 0)
				{
					num2 = 0;
					continue;
				}
				break;
				IL_008D:
				num2 = 11;
				continue;
				IL_0103:
				num2 = 4;
			}
			IL_00A7:
			throw new IndexOutOfRangeException(PdfNamedAction.b("횁\uec83\ue385ꢇ\ue389\ue28b\uea8d\uf58f\uea91뒓ﮕ\ued97\ue999\ue89b뺝슟잡蒣쪥춧\ud9a9\udfab躭쒯\udab1햳\ud8b5颷\ud9b9펻튽떿꿁\uaac3뗅\ue8c7꧉ꏋ믍뻏ꛑ\uf4d3맕\uaad7럙돛곝藟싡诣铥죧迩鷫鯭闯黱蟳훵賷鋹鷻都\u20ff码愃琅朇", num));
			IL_0101:
			goto IL_00A7;
		}
		}
		return type;
	}

	// Token: 0x06005ECD RID: 24269 RVA: 0x004B50D0 File Offset: 0x004B40D0
	public object ᜄ(int A_0)
	{
		int num = 14;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 7;
					continue;
				case 2:
					goto IL_011C;
				case 3:
				{
					int num3 = this.ᜀ(A_0);
					object obj = this.ᜀ.Columns[num3].DefaultValue;
					num2 = 9;
					continue;
				}
				case 4:
				{
					object obj = this.ᜃ.DefaultValue;
					num2 = 5;
					continue;
				}
				case 5:
					goto IL_00FE;
				case 6:
					if (this.ᜃ != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_00FE;
				case 7:
				{
					if (A_0 >= this.ᜀ())
					{
						num2 = 11;
						continue;
					}
					object obj = null;
					num2 = 8;
					continue;
				}
				case 8:
					if (this.ᜀ != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0091;
				case 9:
					goto IL_0091;
				case 10:
				{
					if (this.ᜄ != null)
					{
						num2 = 2;
						continue;
					}
					object obj;
					return obj;
				}
				case 11:
					goto IL_00FC;
				}
				if (A_0 >= 0)
				{
					num2 = 0;
					continue;
				}
				break;
				IL_0091:
				num2 = 6;
				continue;
				IL_00FE:
				num2 = 10;
			}
			IL_00FC:
			break;
			IL_011C:
			throw new ArgumentException(PdfNamedAction.b("춋ﲍ\ue28f\uf391\ued93뚕ﲗ\uf599鍊\ued9d肟첡쮣튥袧슩춫\ud8ad햯銱킳펵\udeb7\udbb9즻튽뒿\ue2c1닃Ʂ\ua4c7뿉꧋\ueecdꃏꃑ믓ꛕ뷗껙ꗛ", num));
		}
		}
		throw new IndexOutOfRangeException(PdfNamedAction.b("\ud88b\ue68d\uf58f늑ﶓ\uf895ﲗﾙ\ue49b뺝춟힡힣튥袧좩즫躭\udcafힱ잳억颷캹풻\udfbd꺿\ue2c1ꟃ꧅\ua4c7뿉ꇋꃍꏏ\uf2d1럓맕귗듙\ua8dbﻝ迟郡解觥髧迩쳫臭苯틱釳蟵跷鿹郻跽\u20ff瘁氃朅昇⨉瘋欍戏紑", num));
	}

	// Token: 0x06005ECE RID: 24270 RVA: 0x004B5250 File Offset: 0x004B4250
	public bool ᜂ(int A_0)
	{
		int num = 11;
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
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_011C;
				case 1:
					if (true)
					{
					}
					goto IL_00FE;
				case 2:
				{
					if (this.ᜄ != null)
					{
						num2 = 0;
						continue;
					}
					bool flag;
					return flag;
				}
				case 3:
				{
					bool flag = this.ᜃ.AllowDBNull;
					num2 = 1;
					continue;
				}
				case 5:
					if (this.ᜀ != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0091;
				case 6:
				{
					int num3 = this.ᜀ(A_0);
					bool flag = this.ᜀ.Columns[num3].AllowDBNull;
					num2 = 7;
					continue;
				}
				case 7:
					goto IL_0091;
				case 8:
					goto IL_00FC;
				case 9:
					if (this.ᜃ != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00FE;
				case 10:
					num2 = 11;
					continue;
				case 11:
				{
					if (A_0 >= this.ᜀ())
					{
						num2 = 8;
						continue;
					}
					bool flag = false;
					num2 = 5;
					continue;
				}
				}
				if (A_0 >= 0)
				{
					num2 = 10;
					continue;
				}
				break;
				IL_0091:
				num2 = 9;
				continue;
				IL_00FE:
				num2 = 2;
			}
			IL_00FC:
			break;
			IL_011C:
			throw new ArgumentException(PdfNamedAction.b("좈力ﾌ\uee8e\ue890뎒\uf194\uf896ﲘ\ue89a붜\uf19e캠힢薤쾦좨\uddaa좬辮킰\udfb2\ud9b4\ud8b6캸ﾺﾼ\uf1be듀꿂꧄\ue7c6마맊ꋌ뿎듐\ua7d2곔", num));
		}
		}
		throw new IndexOutOfRangeException(PdfNamedAction.b("\udd88\ue38a\ue88c꾎\uf890ﶒ\uf194\uf296\ue198뮚\uf09c\uea9e튠힢薤얦첨讪솬쪮슰삲閴쎶톸\udaba펼龾ꋀ곂꧄닆\ua4c8ꗊ뻌\uefce닐볒ꃔ맖귘ﯚ닜귞賠賢韤苦짨蓪鿬쿮铰苲胴鋶闸裺\uddfc课椀戂欄✆猈渊缌怎", num));
	}

	// Token: 0x06005ECF RID: 24271 RVA: 0x004B53D0 File Offset: 0x004B43D0
	private Type ᜀ(Array A_0)
	{
		Type type;
		for (;;)
		{
			type = null;
			int rank = A_0.Rank;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return type;
				case 1:
					switch (rank)
					{
					case 1:
					{
						Array array = A_0.GetValue(0) as Array;
						num = 2;
						continue;
					}
					case 2:
						type = A_0.GetValue(0, 0).GetType();
						num = 6;
						continue;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F8;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					}
					break;
				case 2:
				{
					Array array;
					if (array != null)
					{
						goto IL_00F8;
					}
					type = A_0.GetValue(0).GetType();
					num = 3;
					continue;
				}
				case 3:
					return type;
				case 4:
				{
					Array array;
					type = array.GetValue(0).GetType();
					num = 0;
					continue;
				}
				case 5:
					num = 7;
					continue;
				case 6:
					return type;
				case 7:
					return type;
				}
				break;
				IL_00F8:
				num = 4;
			}
		}
		return type;
	}

	// Token: 0x06005ED0 RID: 24272 RVA: 0x004B54E4 File Offset: 0x004B44E4
	private string[] ᜃ()
	{
		string[] array;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					array = null;
					int num = 4;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							if (this.ᜃ.ColumnMapping != MappingType.Hidden)
							{
								num = 6;
								continue;
							}
							return array;
						case 1:
						{
							DataColumn dataColumn;
							if (dataColumn.ColumnMapping != MappingType.Hidden)
							{
								num = 3;
								continue;
							}
							goto IL_0192;
						}
						case 2:
							return array;
						case 3:
						{
							DataColumn dataColumn;
							ArrayList arrayList;
							arrayList.Add(dataColumn.ColumnName);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								num = 10;
								continue;
							}
							break;
						}
						case 4:
							if (this.ᜀ != null)
							{
								num = 5;
								continue;
							}
							goto IL_0074;
						case 5:
						{
							ArrayList arrayList = new ArrayList();
							num2 = 0;
							num = 9;
							continue;
						}
						case 6:
							array = new string[] { this.ᜃ.ColumnName };
							num = 2;
							continue;
						case 7:
							if (this.ᜃ != null)
							{
								num = 14;
								continue;
							}
							return array;
						case 8:
							goto IL_0096;
						case 9:
							goto IL_0096;
						case 10:
							goto IL_0192;
						case 11:
						{
							ArrayList arrayList;
							array = arrayList.ToArray(typeof(string)) as string[];
							num = 13;
							continue;
						}
						case 12:
						{
							if (true)
							{
							}
							if (num2 >= this.ᜂ)
							{
								num = 11;
								continue;
							}
							DataColumn dataColumn = this.ᜀ.Columns[num2];
							num = 1;
							continue;
						}
						case 13:
							goto IL_0074;
						case 14:
							num = 0;
							continue;
						}
						break;
						IL_0074:
						num = 7;
						continue;
						IL_0096:
						num = 12;
						continue;
						IL_0192:
						num2++;
						num = 8;
					}
				}
				break;
			}
		}
		return array;
	}

	// Token: 0x06005ED1 RID: 24273 RVA: 0x004B56DC File Offset: 0x004B46DC
	private string[] ᜂ()
	{
		switch (0)
		{
		default:
		{
			string[] array;
			for (;;)
			{
				array = null;
				int num = 12;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_01DD;
					case 1:
					{
						DataColumn dataColumn;
						if (dataColumn.ColumnMapping != MappingType.Hidden)
						{
							if (true)
							{
							}
							num = 10;
							continue;
						}
						goto IL_01DD;
					}
					case 2:
						goto IL_00BD;
					case 3:
						num = 13;
						continue;
					case 4:
						array = new string[] { this.ᜃ.Caption };
						num = 14;
						continue;
					case 5:
						return array;
					case 6:
					{
						DataColumn dataColumn;
						if (dataColumn.Caption != string.Empty)
						{
							num = 7;
							continue;
						}
						ArrayList arrayList;
						arrayList.Add(dataColumn.ColumnName);
						num = 17;
						continue;
					}
					case 7:
					{
						DataColumn dataColumn;
						ArrayList arrayList;
						arrayList.Add(dataColumn.Caption);
						num = 0;
						continue;
					}
					case 8:
						if (this.ᜃ != null)
						{
							num = 3;
							continue;
						}
						return array;
					case 9:
					{
						ArrayList arrayList = new ArrayList();
						num2 = 0;
						num = 15;
						continue;
					}
					case 10:
						num = 6;
						continue;
					case 11:
						num = 20;
						continue;
					case 12:
						if (this.ᜀ != null)
						{
							num = 9;
							continue;
						}
						goto IL_0180;
					case 13:
						if (this.ᜃ.ColumnMapping != MappingType.Hidden)
						{
							num = 11;
							continue;
						}
						return array;
					case 14:
						return array;
					case 15:
						goto IL_00BD;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E1;
						default:
							if (false)
							{
							}
							goto IL_0180;
						}
						break;
					case 17:
						goto IL_01DD;
					case 18:
					{
						ArrayList arrayList;
						array = arrayList.ToArray(typeof(string)) as string[];
						num = 16;
						continue;
					}
					case 19:
					{
						if (num2 >= this.ᜂ)
						{
							num = 18;
							continue;
						}
						DataColumn dataColumn = this.ᜀ.Columns[num2];
						num = 1;
						continue;
					}
					case 20:
						if (this.ᜃ.Caption != string.Empty)
						{
							num = 4;
							continue;
						}
						array = new string[] { this.ᜃ.ColumnName };
						num = 5;
						continue;
					}
					break;
					IL_00BD:
					num = 19;
					continue;
					IL_0180:
					num = 8;
					continue;
					IL_01E1:
					num = 2;
					continue;
					IL_01DD:
					num2++;
					goto IL_01E1;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06005ED2 RID: 24274 RVA: 0x004B59A8 File Offset: 0x004B49A8
	private bool ᜁ(Array A_0, ref int A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				if (true)
				{
				}
				flag = false;
				int rank = A_0.Rank;
				int num = 17;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return flag;
					case 1:
					{
						int num2;
						int length;
						if (num2 >= length)
						{
							num = 16;
							continue;
						}
						int num3 = 0;
						Array array = A_0.GetValue(num2) as Array;
						num = 19;
						continue;
					}
					case 2:
						flag = false;
						num = 6;
						continue;
					case 3:
						num = 12;
						continue;
					case 4:
						return flag;
					case 5:
						num = 24;
						continue;
					case 6:
						return flag;
					case 7:
						return flag;
					case 8:
					{
						int num3;
						int num4;
						if (num4 != num3)
						{
							num = 2;
							continue;
						}
						flag = true;
						A_1 = num4;
						int num2;
						num2++;
						num = 21;
						continue;
					}
					case 9:
						flag = false;
						num = 4;
						continue;
					case 10:
						goto IL_0153;
					case 11:
						return flag;
					case 12:
					{
						Array array;
						if (array.Rank > 1)
						{
							num = 9;
							continue;
						}
						int num4 = array.GetLength(0);
						int num2 = 1;
						int length = A_0.Length;
						num = 10;
						continue;
					}
					case 13:
						return flag;
					case 14:
						num = 22;
						continue;
					case 15:
						goto IL_00D5;
					case 16:
						num = 0;
						continue;
					case 17:
						switch (rank)
						{
						case 1:
						{
							int num4 = 0;
							Array array = A_0.GetValue(0) as Array;
							num = 23;
							continue;
						}
						case 2:
							A_1 = A_0.GetLength(1);
							flag = true;
							num = 7;
							continue;
						default:
							num = 5;
							continue;
						}
						break;
					case 18:
						flag = false;
						num = 11;
						continue;
					case 19:
					{
						Array array;
						if (array != null)
						{
							num = 14;
							continue;
						}
						goto IL_00D5;
					}
					case 20:
						return flag;
					case 21:
						goto IL_0153;
					case 22:
					{
						Array array;
						if (array.Rank > 1)
						{
							num = 18;
							continue;
						}
						int num3 = array.GetLength(0);
						num = 15;
						continue;
					}
					case 23:
					{
						Array array;
						if (array != null)
						{
							num = 3;
							continue;
						}
						int num4 = (A_1 = num4 + 1);
						flag = true;
						num = 20;
						continue;
					}
					case 24:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return flag;
						default:
							if (false)
							{
							}
							flag = false;
							num = 13;
							continue;
						}
						break;
					}
					break;
					IL_00D5:
					num = 8;
					continue;
					IL_0153:
					num = 1;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06005ED3 RID: 24275 RVA: 0x004B5C80 File Offset: 0x004B4C80
	private void ᜀ(DataTable A_0)
	{
		int num = 3;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_008C;
			case 1:
				A_0.Columns.Add(PdfNamedAction.b("슀\uec82\ue984랆", num));
				if (true)
				{
				}
				num2 = 0;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008E;
			default:
				if (false)
				{
				}
				if (A_0.Columns.Count != 0)
				{
					goto IL_008E;
				}
				num2 = 1;
				break;
			}
		}
		IL_008C:
		IL_008E:
		this.ᜀ = A_0;
		this.ᜂ = this.ᜀ.Columns.Count;
		this.ᜁ = this.ᜀ.Rows.Count;
		this.ᜀ.ColumnChanged += this.ᜀ;
		this.ᜀ.RowChanged += this.ᜀ;
		this.ᜀ.RowDeleted += this.ᜁ;
	}

	// Token: 0x06005ED4 RID: 24276 RVA: 0x004B5D94 File Offset: 0x004B4D94
	private void ᜁ(object A_0, DataRowChangeEventArgs A_1)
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
		this.ᜁ();
	}

	// Token: 0x06005ED5 RID: 24277 RVA: 0x004B5DD8 File Offset: 0x004B4DD8
	private void ᜀ(object A_0, DataRowChangeEventArgs A_1)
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
		this.ᜁ();
	}

	// Token: 0x06005ED6 RID: 24278 RVA: 0x004B5E1C File Offset: 0x004B4E1C
	private void ᜀ(object A_0, DataColumnChangeEventArgs A_1)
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
		this.ᜁ();
	}

	// Token: 0x06005ED7 RID: 24279 RVA: 0x004B5E60 File Offset: 0x004B4E60
	private void ᜁ()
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
		this.ᜆ = null;
	}

	// Token: 0x06005ED8 RID: 24280 RVA: 0x004B5EA4 File Offset: 0x004B4EA4
	private int ᜀ()
	{
		int num;
		for (;;)
		{
			IL_006C:
			num = 0;
			int num2 = 8;
			for (;;)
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
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_0151;
					case 1:
						return num;
					case 2:
					{
						if (num3 >= this.ᜂ)
						{
							num2 = 15;
							continue;
						}
						DataColumn dataColumn = this.ᜀ.Columns[num3];
						num2 = 6;
						continue;
					}
					case 3:
						goto IL_00F9;
					case 4:
						if (this.ᜃ.ColumnMapping == MappingType.Hidden)
						{
							num2 = 16;
							continue;
						}
						num = 1;
						num2 = 12;
						continue;
					case 5:
						if (true)
						{
						}
						goto IL_01C7;
					case 6:
					{
						DataColumn dataColumn;
						if (dataColumn.ColumnMapping != MappingType.Hidden)
						{
							num2 = 13;
							continue;
						}
						goto IL_01C7;
					}
					case 7:
						num3 = 0;
						num2 = 0;
						continue;
					case 8:
						if (this.ᜀ != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_009D;
					case 9:
						num2 = 4;
						continue;
					case 10:
						goto IL_0104;
					case 11:
						if (this.ᜃ != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_00F9;
					case 12:
						goto IL_00F9;
					case 13:
						num++;
						num2 = 5;
						continue;
					case 14:
						num = this.ᜂ;
						num2 = 1;
						continue;
					case 15:
						goto IL_009D;
					case 16:
						num = 0;
						num2 = 3;
						continue;
					case 17:
						goto IL_0151;
					}
					goto IL_006C;
					IL_009D:
					num2 = 11;
					continue;
					IL_00F9:
					num2 = 10;
					continue;
					IL_0151:
					num2 = 2;
					continue;
					IL_01C7:
					num3++;
					num2 = 17;
					continue;
				}
				}
				IL_0104:
				if (this.ᜄ == null)
				{
					return num;
				}
				num2 = 14;
			}
		}
		return num;
	}

	// Token: 0x06005ED9 RID: 24281 RVA: 0x004B6090 File Offset: 0x004B5090
	private int ᜀ(int A_0)
	{
		int num = 18;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00AF;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				if (true)
				{
				}
				num2 = 10;
				break;
			}
			break;
		}
		int num3;
		for (;;)
		{
			IL_0050:
			switch (num2)
			{
			case 0:
				num2 = 11;
				continue;
			case 1:
				if (this.ᜃ != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_01A9;
			case 2:
				if (this.ᜄ != null)
				{
					num2 = 19;
					continue;
				}
				return num3;
			case 3:
				goto IL_00E4;
			case 4:
			{
				DataColumn dataColumn;
				if (dataColumn.ColumnMapping == MappingType.Hidden)
				{
					num2 = 13;
					continue;
				}
				int num4;
				num4--;
				int num5;
				num5++;
				num2 = 5;
				continue;
			}
			case 5:
				goto IL_0255;
			case 6:
				goto IL_023E;
			case 7:
			{
				int num4 = A_0;
				int num5 = 0;
				num2 = 17;
				continue;
			}
			case 8:
				if (this.ᜀ != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0143;
			case 9:
				goto IL_0255;
			case 11:
				if (this.ᜃ.ColumnMapping == MappingType.Hidden)
				{
					num2 = 3;
					continue;
				}
				num3 = 0;
				num2 = 15;
				continue;
			case 12:
				if (A_0 >= this.ᜀ())
				{
					num2 = 6;
					continue;
				}
				num3 = 0;
				num2 = 8;
				continue;
			case 13:
			{
				int num5;
				num5++;
				num2 = 9;
				continue;
			}
			case 14:
				num2 = 12;
				continue;
			case 15:
				goto IL_01A9;
			case 16:
				goto IL_0176;
			case 17:
				goto IL_0255;
			case 18:
			{
				int num5;
				num3 = num5 - 1;
				num2 = 20;
				continue;
			}
			case 19:
				num3 = A_0;
				num2 = 16;
				continue;
			case 20:
				goto IL_0143;
			case 21:
			{
				int num4;
				if (num4 <= -1)
				{
					num2 = 18;
					continue;
				}
				int num5;
				DataColumn dataColumn = this.ᜀ.Columns[num5];
				num2 = 4;
				continue;
			}
			}
			goto IL_00AF;
			IL_0143:
			num2 = 1;
			continue;
			IL_01A9:
			num2 = 2;
			continue;
			IL_0255:
			num2 = 21;
		}
		IL_00E4:
		throw new ArgumentException(PdfNamedAction.b("쒏晴\uf193뚕\ueb97\uf599\ue99b\uec9d쎟잡蒣쾥\udba7誩\ue8ab쾭쒯펱\uf7b3\ud9b5풷쾹톻킽\uecbf\ue2c1ꛃ독볇\ueac9룋ꛍ맏ꇑ\uf4d3뗕럗뛙\ua9db돝軟싡跣闥죧苩藫諭铯韱髳", num));
		IL_0176:
		return num3;
		IL_023E:
		goto IL_012F;
		IL_00AF:
		if (A_0 >= 0)
		{
			num2 = 14;
			goto IL_0050;
		}
		IL_012F:
		throw new IndexOutOfRangeException(PdfNamedAction.b("쒏晴\uf193뚕\uf197\uf499\uf89bﮝ\ud89f芡즣펥\udba7\udea9貫청햯銱\ud8b3펵쮷즹鲻쪽\ua8bfꏁ\uaac3\ue6c5ꯇꗉꃋ믍뷏병ꟓ\uf6d5믗뗙\ua9db냝铟싡诣铥藧藩黫语탯蛱鳳韵雷\udaf9鏻賽\u20ff朁甃猅洇昉Ⰻ稍缏㈑渓猕樗甙", num));
	}

	// Token: 0x06005EDA RID: 24282 RVA: 0x004B6318 File Offset: 0x004B5318
	private string[] ᜀ(Array A_0, ref int A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			string[] array;
			for (;;)
			{
				array = null;
				int rank = A_0.Rank;
				int num2 = 16;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= this.ᜂ)
						{
							if (true)
							{
							}
							num2 = 19;
							continue;
						}
						object value = A_0.GetValue(A_1);
						array[num3] = Convert.ToString(value);
						num3++;
						num2 = 14;
						continue;
					}
					case 1:
						goto IL_0257;
					case 2:
						goto IL_0220;
					case 3:
						goto IL_0108;
					case 4:
						num2 = 5;
						continue;
					case 5:
						goto IL_0168;
					case 6:
						goto IL_00C2;
					case 7:
					{
						int num4;
						if (num4 >= this.ᜂ)
						{
							num2 = 4;
							continue;
						}
						Array array2;
						object value2 = array2.GetValue(num4);
						array[num4] = Convert.ToString(value2);
						num4++;
						num2 = 9;
						continue;
					}
					case 8:
						goto IL_0108;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01ED;
						default:
							if (false)
							{
							}
							goto IL_00C2;
						}
						break;
					case 10:
					{
						array = new string[this.ᜂ];
						int num3 = 0;
						num2 = 2;
						continue;
					}
					case 11:
						num2 = 15;
						continue;
					case 12:
					{
						int num5;
						if (num5 >= this.ᜂ)
						{
							num2 = 11;
							continue;
						}
						object value3 = A_0.GetValue(A_1, num5);
						array[num5] = Convert.ToString(value3);
						num5++;
						num2 = 3;
						continue;
					}
					case 13:
						num2 = 1;
						continue;
					case 14:
						goto IL_0220;
					case 15:
						goto IL_01ED;
					case 16:
						switch (rank)
						{
						case 1:
						{
							Array array2 = A_0.GetValue(0) as Array;
							num2 = 18;
							continue;
						}
						case 2:
						{
							array = new string[this.ᜂ];
							int num5 = 0;
							num2 = 8;
							continue;
						}
						default:
							num2 = 13;
							continue;
						}
						break;
					case 17:
						goto IL_0268;
					case 18:
					{
						Array array2;
						if (array2 == null)
						{
							num2 = 10;
							continue;
						}
						array = new string[this.ᜂ];
						array2 = A_0.GetValue(A_1) as Array;
						int num4 = 0;
						num2 = 6;
						continue;
					}
					case 19:
						num2 = 17;
						continue;
					}
					break;
					IL_00C2:
					num2 = 7;
					continue;
					IL_0108:
					num2 = 12;
					continue;
					IL_0220:
					num2 = 0;
				}
			}
			IL_0168:
			IL_01ED:
			goto IL_02BF;
			IL_0257:
			throw new ArgumentException(PdfNamedAction.b("\udf87\uef89겋\uea8dﾏﲑ뎓\ue295뢗\ue999\ue99b\ueb9d킟춡횣튥袧잩쎫\udcad햯銱삳\udeb5\ud9b7풹鲻톽꺿ꟁ\ue4c3꧅뫇\ueac9룋맍뿏\uf2d1냓뿕뗗뿙닛귝觟跡諣闥죧诩黫鳭釯诱蟳훵釷铹\udcfb諽棿欁眃★欇攉戋稍甏樑怓㘕眗栙㰛朝伟圡У䜥娧堩䴫圭\u102f娱唳䔵ᠷ帹唻圽☿❁㙃⍅♇㹉汋≍㕏㱑㍓≕し", num), PdfNamedAction.b("\ue987\uf889ﺋ\uef8d\ue98f", num));
			IL_0268:
			IL_02BF:
			A_1++;
			return array;
		}
		}
	}

	// Token: 0x06005EDB RID: 24283 RVA: 0x004B65EC File Offset: 0x004B55EC
	private string[] ᜀ(DataColumn A_0, ref int A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			string[] array;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (this.ᜆ == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0064;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						goto IL_00D1;
					}
					break;
				case 3:
					if (true)
					{
					}
					goto IL_0064;
				case 4:
				{
					if (this.ᜅ)
					{
						num2 = 0;
						continue;
					}
					object obj = A_0.Table.Rows[A_1][A_0.ColumnName];
					array = new string[] { Convert.ToString(obj) };
					num2 = 8;
					continue;
				}
				case 5:
					this.ᜆ = A_0.Table.Select();
					num2 = 3;
					continue;
				case 6:
					goto IL_0094;
				case 8:
					goto IL_012A;
				}
				goto IL_004D;
				IL_0059:
				num2 = 2;
				continue;
				IL_004D:
				if (A_0.ColumnMapping == MappingType.Hidden)
				{
					goto IL_0059;
				}
				array = null;
				num2 = 4;
				continue;
				IL_0064:
				object obj2 = this.ᜆ[A_1][A_0.ColumnName];
				array = new string[] { Convert.ToString(obj2) };
				num2 = 6;
			}
			IL_0094:
			goto IL_0187;
			IL_00D1:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("⩽\ue87f\ue781ꒃ\uf585\ue787ﾉﺋ\ued8d\uf58f늑ﶓ\ue595뢗\ude99ﶛ\uea9d솟\ue1a1쮣쪥\udda7잩슫芭邯킱솳습颷캹풻ힽ뎿\ue2c1ꟃ꧅\ua4c7뿉ꇋꃍ\uf0cf믑ꟓ\uf6d5냗동룛뫝藟賡", num));
			IL_012A:
			IL_0187:
			A_1++;
			return array;
		}
		}
	}

	// Token: 0x06005EDC RID: 24284 RVA: 0x004B6788 File Offset: 0x004B5788
	private string[] ᜀ(DataTable A_0, ref int A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			ArrayList arrayList;
			for (;;)
			{
				object[] array;
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_0098;
				case 1:
					goto IL_00FC;
				case 3:
					if (true)
					{
					}
					num2 = 17;
					continue;
				case 4:
					goto IL_00B5;
				case 5:
					goto IL_01C0;
				case 6:
					arrayList.Add(Convert.ToString(array[num3]));
					num2 = 5;
					continue;
				case 7:
					if (A_1 >= 0)
					{
						num2 = 16;
						continue;
					}
					goto IL_01AC;
				case 8:
					goto IL_016E;
				case 9:
					if (A_1 >= A_0.Rows.Count)
					{
						num2 = 1;
						continue;
					}
					array = null;
					num2 = 11;
					continue;
				case 10:
					goto IL_016E;
				case 11:
					if (this.ᜅ)
					{
						num2 = 3;
						continue;
					}
					array = A_0.Rows[A_1].ItemArray;
					num2 = 0;
					continue;
				case 12:
					goto IL_0093;
				case 13:
					goto IL_018A;
				case 14:
					if (A_0.Columns[num3].ColumnMapping != MappingType.Hidden)
					{
						num2 = 6;
						continue;
					}
					goto IL_01C0;
				case 15:
					if (num3 >= num4)
					{
						num2 = 13;
						continue;
					}
					num2 = 14;
					continue;
				case 16:
					num2 = 9;
					continue;
				case 17:
					if (this.ᜆ == null)
					{
						num2 = 18;
						continue;
					}
					goto IL_00B5;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C4;
					default:
						if (false)
						{
						}
						this.ᜆ = A_0.Select();
						num2 = 4;
						continue;
					}
					break;
				case 19:
					goto IL_0098;
				}
				if (A_0.Rows.Count <= 0)
				{
					num2 = 12;
					continue;
				}
				num2 = 7;
				continue;
				IL_0098:
				arrayList = new ArrayList();
				num3 = 0;
				num4 = array.Length;
				num2 = 8;
				continue;
				IL_00B5:
				array = this.ᜆ[A_1].ItemArray;
				num2 = 19;
				continue;
				IL_016E:
				num2 = 15;
				continue;
				IL_01C4:
				num2 = 10;
				continue;
				IL_01C0:
				num3++;
				goto IL_01C4;
			}
			IL_0093:
			throw new ArgumentException(PdfNamedAction.b("\ud88b\ue68d\uf58f\ue091\uf193뚕\uf197\ue999벛\uf09d쾟芡횣즥\udfa7\ud9a9貫잭\udeaf銱킳ힵ첷\udbb9鲻춽꾿럁뛃ꗅ귇", num));
			IL_00FC:
			goto IL_01AC;
			IL_018A:
			A_1++;
			return arrayList.ToArray(typeof(string)) as string[];
			IL_01AC:
			throw new IndexOutOfRangeException(PdfNamedAction.b("\ud88b\ue68d\uf58f늑ﶓ\uf895ﲗﾙ\ue49b뺝춟힡힣튥袧좩즫躭\udcafힱ잳억颷캹풻\udfbd꺿\ue2c1뛃꧅뿇막\ueccb귍뿏ꟑ뫓ꋕ\uf8d7뗙껛돝迟郡臣웥蟧飩쳫语臯蟱釳髵请\udaf9裻雽懿氁␃簅洇砉挋", num));
		}
		}
	}

	// Token: 0x06005EDD RID: 24285 RVA: 0x004B6A38 File Offset: 0x004B5A38
	private static DataTable ᜀ(DataSet A_0, string A_1)
	{
		int num = 16;
		int num2 = 6;
		DataTable dataTable;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_005E;
			case 1:
				goto IL_0153;
			case 2:
				if (A_1 != string.Empty)
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				goto IL_0158;
			case 3:
				if (!A_0.Tables.Contains(A_1))
				{
					num2 = 1;
					continue;
				}
				dataTable = A_0.Tables[A_1];
				num2 = 8;
				continue;
			case 4:
				return dataTable;
			case 5:
				num2 = 3;
				continue;
			case 7:
				goto IL_00EB;
			case 8:
				goto IL_0108;
			case 9:
				if (A_0.Tables.Count <= 0)
				{
					num2 = 7;
					continue;
				}
				dataTable = null;
				num2 = 11;
				continue;
			case 10:
				num2 = 2;
				continue;
			case 11:
				if (A_1 != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_0158;
			}
			if (A_0 != null)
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
					num2 = 9;
					continue;
				}
			}
			num2 = 0;
			continue;
			IL_0158:
			dataTable = A_0.Tables[0];
			num2 = 4;
		}
		IL_005E:
		throw new ArgumentNullException(PdfNamedAction.b("쪍\uf18f\ue691\uf593뚕쮗ﾙ\ue89b뺝쎟쎡쪣蚥욧얩\ud8ab躭튯ힱ钳\ud8b5춷횹킻", num), PdfNamedAction.b("\uea8d\uf18f\ue691\uf593얕ﶗ\uee99", num));
		IL_00EB:
		throw new ArgumentException(PdfNamedAction.b("\uda8d\uf88f\uf791뒓\uf295聯\uee99ﶛ뺝펟잡킣蚥\udba7슩쎫\udbad\udcaf횱钳햵ힷ풹좻\udfbd\ua9bf곁\ue4c3Ʂ볇\ueac9ꃋꯍ뇏ꇑꃓ\uf6d5럗듙맛ﻝ蓟菡郣蟥죧黩跫賭鳯韱", num), PdfNamedAction.b("\uea8d\uf18f\ue691\uf593얕ﶗ\uee99", num));
		IL_0108:
		return dataTable;
		IL_0153:
		throw new ArgumentNullException(PdfNamedAction.b("\uda8d\uf88f\uf791뒓\uf295聯\uee99ﶛ뺝펟잡킣蚥\udba7슩쎫\udbad\udcaf횱钳햵ힷ풹좻\udfbd\ua9bf곁\ue4c3Ʂ\ue8c7뻉귋곍볏럑\uf4d3ꇕ뇗껙듛ﻝ鏟鋡臣藥臧賩藫语铯틱胳韵髷雹駻\udefd滿持椃挅", num), A_1);
	}

	// Token: 0x06005EDE RID: 24286 RVA: 0x004B6BFC File Offset: 0x004B5BFC
	private static DataTable ᜀ(DataView A_0)
	{
		int num = 3;
		if (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005E;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("얀\ue282\uf184\ue686ꦈﶊ\ue48c\uea8e\ue690", num), PdfNamedAction.b("\uf780\uea82\ue084\uf086", num));
		}
		IL_005E:
		return A_0.Table;
	}

	// Token: 0x040040E5 RID: 16613
	private DataTable ᜀ;

	// Token: 0x040040E6 RID: 16614
	private int ᜁ;

	// Token: 0x040040E7 RID: 16615
	private int ᜂ;

	// Token: 0x040040E8 RID: 16616
	private DataColumn ᜃ;

	// Token: 0x040040E9 RID: 16617
	private Array ᜄ;

	// Token: 0x040040EA RID: 16618
	private bool ᜅ;

	// Token: 0x040040EB RID: 16619
	private DataRow[] ᜆ;
}
