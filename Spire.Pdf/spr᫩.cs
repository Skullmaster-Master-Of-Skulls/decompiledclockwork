using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000BBF RID: 3007
internal class spr\u1AE9
{
	// Token: 0x06005E3C RID: 24124 RVA: 0x004B11F4 File Offset: 0x004B01F4
	private spr\u1AE9()
	{
	}

	// Token: 0x06005E3D RID: 24125 RVA: 0x004B122C File Offset: 0x004B022C
	private byte ᜀ()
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
		ushort num = (ushort)(this.ᜀ[2] & 65535U) | 2;
		return (byte)(num * (num ^ 1) >> 8);
	}

	// Token: 0x06005E3E RID: 24126 RVA: 0x004B1284 File Offset: 0x004B0284
	public static spr\u1AE9 ᜀ(string A_0)
	{
		int num = 6;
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
			spr\u1AE9 spr_u1AE = new spr\u1AE9();
			if (A_0 != null)
			{
				spr_u1AE.ᜁ(A_0);
				return spr_u1AE;
			}
			break;
		}
		}
		throw new spr\u2565(PdfNamedAction.b("킃\uee85\ue187黎겋\ueb8dﺏ\ue691\ue693\uef95뢗\ue899鍊\uef9d햟쮡횣쎥\udba7誩춫躭삯펱잳억쾷햹캻\udabd\ueebf", num));
	}

	// Token: 0x06005E3F RID: 24127 RVA: 0x004B12F0 File Offset: 0x004B02F0
	public static spr\u1AE9 ᜀ(string A_0, spr\u19E3 A_1)
	{
		int num = 19;
		int num2;
		spr\u1AE9 spr_u1AE;
		Stream ᜭ;
		byte[] ᜬ;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			for (;;)
			{
				IL_003F:
				switch (num2)
				{
				case 0:
					if ((A_1.ᜍ & 8) != 8)
					{
						num2 = 6;
						continue;
					}
					num2 = 2;
					continue;
				case 1:
				{
					byte[] array;
					if (array[11] != (byte)((A_1.\u1717 >> 24) & 255))
					{
						num2 = 3;
						continue;
					}
					return spr_u1AE;
				}
				case 2:
				{
					byte[] array;
					if (array[11] != (byte)((A_1.\u1715 >> 8) & 255))
					{
						num2 = 7;
						continue;
					}
					return spr_u1AE;
				}
				case 3:
					num2 = 0;
					continue;
				case 4:
				{
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					spr_u1AE.ᜁ(A_0);
					spr\u19E3.ᜀ(ᜭ, ᜬ);
					byte[] array = spr_u1AE.ᜁ(ᜬ, ᜬ.Length);
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				case 5:
					goto IL_009F;
				case 6:
					goto IL_00F3;
				case 7:
					goto IL_00CE;
				}
				goto IL_0066;
			}
			IL_009F:
			throw new spr\u2565(PdfNamedAction.b("얐ﮒﲔ\ue496릘ﺚ\uf39c\ueb9e펠\udaa2薤햦첨\udaaa\ud8ac욮쎰횲운鞶\ud8b8鮺춼\udebe닀냂닄\ua8c6믈꿊\ue3cc", num));
			IL_00CE:
			throw new spr\u2565(PdfNamedAction.b("얐ﮒ\uf094랖\ue998漢\uee9c\uec9e횠첢\ud7a4쎦覨쾪쒬쮮醰\uddb2\udab4쎶馸횺\udcbc쮾ꋀꯂ\uebc4", num));
			IL_00F3:
			throw new spr\u2565(PdfNamedAction.b("얐ﮒ\uf094랖\ue998漢\uee9c\uec9e횠첢\ud7a4쎦覨쾪쒬쮮醰\uddb2\udab4쎶馸횺\udcbc쮾ꋀꯂ\uebc4", num));
		}
		if (false)
		{
		}
		num2 = 0;
		switch (num2)
		{
		}
		IL_0066:
		ᜭ = A_1.ᜭ;
		A_1.ᜬ = new byte[12];
		ᜬ = A_1.ᜬ;
		spr_u1AE = new spr\u1AE9();
		num2 = 4;
		goto IL_003F;
	}

	// Token: 0x06005E40 RID: 24128 RVA: 0x004B1484 File Offset: 0x004B0484
	public byte[] ᜁ(byte[] A_0, int A_1)
	{
		int num = 9;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				byte[] array;
				return array;
			}
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012F;
				default:
				{
					if (false)
					{
					}
					int num3;
					if (num3 >= A_1)
					{
						num2 = 0;
						continue;
					}
					byte b = A_0[num3] ^ this.ᜀ();
					this.ᜀ(b);
					byte[] array;
					array[num3] = b;
					num3++;
					num2 = 6;
					continue;
				}
				}
				break;
			case 3:
				goto IL_00D8;
			case 4:
			{
				if (A_1 > A_0.Length)
				{
					num2 = 7;
					continue;
				}
				byte[] array = new byte[A_1];
				int num3 = 0;
				num2 = 3;
				continue;
			}
			case 5:
				goto IL_0047;
			case 6:
				goto IL_00D8;
			case 7:
				goto IL_012F;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 4;
			continue;
			IL_00D8:
			num2 = 1;
		}
		IL_0047:
		throw new spr\u2263(PdfNamedAction.b("쒆\ue888\ue58a\ue38c\ue08e\ue590뎒\uf194\uf296滛\ue99a\ue49c\uef9e햠趢", num), new ArgumentException(PdfNamedAction.b("얆\ue888\uef8a권\ue38e\uf490ﶒ\uf294\ue396\uf198뮚列\uea9e펠쪢쮤삦覨\uefaa좬첮쎰쪲어쎶킸풺펼薾\ue1c0ꃂ계럆ꇈ껊뿌鯎듐ꯒꇔ\uf7d6듘껚껜ꯞ쇠臢胤쟦蟨蓪菬싮鿰蛲駴鯶ퟸ", num), PdfNamedAction.b("\ue486\ue088ﮊ\ue58c\uea8e\ue390잒\uf094\uef96\ued98", num)));
		IL_012F:
		if (true)
		{
		}
		throw new spr\u2263(PdfNamedAction.b("쒆\ue888\ue58a\ue38c\ue08e\ue590뎒\uf194\uf296滛\ue99a\ue49c\uef9e햠趢", num), new ArgumentException(PdfNamedAction.b("얆\ue888\uef8a권\ue38e\uf490ﶒ\uf294\ue396\uf198뮚列\uea9e펠쪢쮤삦覨\uefaa좬첮쎰쪲어쎶킸풺펼薾\ue1c0럂귄ꋆ\ue9c8ꟊ\ua8ccꇎ뛐\ua7d2뷔\uf7d6꧘뫚꿜뻞賠蛢釤苦鯨쯪胬髮苰蟲헴闶鳸\udbfa軼鋾怀漂椄戆笈⬊礌朎瀐紒㔔砖欘㬚砜渞吠䈢䤤ܦ崨䐪ബ嬮夰嘲ᔴ䐶倸䄺堼Ἶ⹀╂敄㍆ⅈ⹊浌⭎㑐⁒⅔㹖㝘㩚⥜㙞\u0e60\u0d62䕤٦᭨ᥪ౬᙮彰", num), PdfNamedAction.b("\ueb86\uec88\ue58a\uea8cﮎ戀", num)));
	}

	// Token: 0x06005E41 RID: 24129 RVA: 0x004B15F4 File Offset: 0x004B05F4
	public byte[] ᜀ(byte[] A_0, int A_1)
	{
		int num = 16;
		int num2 = 4;
		byte[] array;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00DA;
			case 1:
				goto IL_0047;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0139;
				default:
				{
					if (false)
					{
					}
					int num3;
					if (num3 >= A_1)
					{
						num2 = 3;
						continue;
					}
					byte b = A_0[num3];
					array[num3] = A_0[num3] ^ this.ᜀ();
					this.ᜀ(b);
					num3++;
					num2 = 5;
					continue;
				}
				}
				break;
			case 3:
				goto IL_0113;
			case 5:
				goto IL_00DA;
			case 6:
			{
				if (A_1 > A_0.Length)
				{
					num2 = 7;
					continue;
				}
				array = new byte[A_1];
				int num3 = 0;
				num2 = 0;
				continue;
			}
			case 7:
				goto IL_0139;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 6;
			continue;
			IL_00DA:
			num2 = 2;
		}
		IL_0047:
		throw new spr\u2263(PdfNamedAction.b("춍\uf18fﲑ望秊\uec97몙鍊\uf09d쎟킡\udda3횥\udca7蒩", num), new ArgumentException(PdfNamedAction.b("첍\uf18f\uf691뒓歹ﶗ\uf499ﮛ\uea9d좟芡삣펥\udaa7쎩슫즭邯\uf7b1\udab3햵쪷쎹첻쪽\ua9bf귁\uaac3ﳅ\ue8c7뻉\ua4cbꯍ\uf0cfꋑ룓럕뇗듙裛믝食雡쓣该鷧駩飫컭鋯韱퓳飵韷铹퇻都痿渁栃⠅", num), PdfNamedAction.b("ﺍﲏ\uf391ﶓ\uf895\uec97ﾙ\ue49b\uea9d", num)));
		IL_0113:
		if (true)
		{
		}
		return array;
		IL_0139:
		throw new spr\u2263(PdfNamedAction.b("춍\uf18fﲑ望秊\uec97몙鍊\uf09d쎟킡\udda3횥\udca7蒩", num), new ArgumentException(PdfNamedAction.b("첍\uf18f\uf691뒓歹ﶗ\uf499ﮛ\uea9d좟芡삣펥\udaa7쎩슫즭邯\uf7b1\udab3햵쪷쎹첻쪽\ua9bf귁\uaac3ﳅ\ue8c7黉\ua4cbꯍ\uf0cf뻑뇓룕뿗껙듛ﻝ郟菡難蟥藧迩飫语苯틱駳菵请軹\udcfb鳽旿∁眃欅椇昉怋欍戏㈑怓縕礗琙㰛焝刟ȡ䄣圥崧䬩䀫อ䐯崱ᐳ䈵倷弹᰻䴽⤿㡁⅃晅❇ⱉ汋㩍㡏㝑瑓㉕㵗⥙⡛㝝\u0e5f\u0361\u1063ཥݧѩ䱫\u0f6dɯqᕳ\u0f75噷", num), PdfNamedAction.b("\ue28d\uf58fﲑ\uf393\ue295\uf097", num)));
	}

	// Token: 0x06005E42 RID: 24130 RVA: 0x004B1764 File Offset: 0x004B0764
	public void ᜁ(string A_0)
	{
		for (;;)
		{
			byte[] array = spr\u1FAC.ᜀ(A_0);
			int num = 0;
			int num2 = 1;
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
					goto IL_0033;
				case 2:
					goto IL_0033;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (num >= A_0.Length)
						{
							num2 = 0;
							continue;
						}
						break;
					}
					this.ᜀ(array[num]);
					num++;
					num2 = 2;
					continue;
				}
				break;
				IL_0033:
				num2 = 3;
			}
		}
	}

	// Token: 0x06005E43 RID: 24131 RVA: 0x004B1800 File Offset: 0x004B0800
	private void ᜀ(byte A_0)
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
		this.ᜀ[0] = (uint)this.ᜁ.ᜀ((int)this.ᜀ[0], A_0);
		this.ᜀ[1] = this.ᜀ[1] + (uint)((byte)this.ᜀ[0]);
		this.ᜀ[1] = this.ᜀ[1] * 134775813U + 1U;
		this.ᜀ[2] = (uint)this.ᜁ.ᜀ((int)this.ᜀ[2], (byte)(this.ᜀ[1] >> 24));
	}

	// Token: 0x04004085 RID: 16517
	private readonly uint[] ᜀ = new uint[] { 305419896U, 591751049U, 878082192U };

	// Token: 0x04004086 RID: 16518
	private readonly sprὟ ᜁ = new sprὟ();
}
