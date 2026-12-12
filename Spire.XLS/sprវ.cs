using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records.MsoDrawing;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.PivotTables;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200049A RID: 1178
[DefaultMember("Item")]
internal class sprវ : IWorkbookSerializator, IDisposable
{
	// Token: 0x06004882 RID: 18562 RVA: 0x002BE220 File Offset: 0x002BD220
	private sprវ()
	{
		int num = 7;
		this.\u1719 = new Dictionary<string, MemoryStream>();
		this.\u171A = new spr\u249E();
		this.\u171D = new Dictionary<string, string>();
		this.\u171E = new Dictionary<string, string>(global::System.StringComparer.InvariantCultureIgnoreCase);
		this.ᜠ = RecordTableEnumerator.b("䔼匾湀㑂⩄㕆≈⥊≌⁎㩐絒ⵔ㩖㕘", num);
		this.ᜡ = RecordTableEnumerator.b("ሼ䜾ⵀ求㙄⽆⡈㥊⡌⭎ɐ❒❔㹖㝘㱚⹜煞ᥠ\u0e62।", num);
		this.ᜢ = RecordTableEnumerator.b("䔼匾湀あㅄ㹆╈⹊㹌慎⥐㹒㥔", num);
		this.ᜣ = RecordTableEnumerator.b("䔼匾湀㝂ⵄ≆⑈⹊扌㭎㥐㙒㡔㉖桘畚╜㉞ൠ", num);
		this.ᜪ = RecordTableEnumerator.b("尼伾ㅀ⽂ⱄ⑆⡈㽊\u244c⁎㽐籒⍔㥖㵘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ呸ᑺ᭼\u197e\ue880\ue082\ue084\ue386\ue688\ue88a\uf88c\ue28e\uf490ﶒ\ue194릖\uea98\ueb9a\uef9c爵삠잢횤쾦첨캪\ud9ac슮\uddb0鶲운\udfb6\udcb8\udeba즼醾곀ꋂ계꧆\ue2c8돊ꃌꏎ", num);
		this.ᜫ = new MemoryStream();
		this.ᜬ = new MemoryStream();
		this.\u1738 = new Dictionary<string, object>();
		this.\u173A = new FileVersion();
		this.\u173B = RecordTableEnumerator.b("\u0c3c\u0d3e瑀瑂睄牆", num);
		this.\u173C = new Dictionary<string, string>();
		base..ctor();
	}

	// Token: 0x06004883 RID: 18563 RVA: 0x002BE31C File Offset: 0x002BD31C
	public sprវ(XlsWorkbook A_0)
	{
		int num = 10;
		this.\u1719 = new Dictionary<string, MemoryStream>();
		this.\u171A = new spr\u249E();
		this.\u171D = new Dictionary<string, string>();
		this.\u171E = new Dictionary<string, string>(global::System.StringComparer.InvariantCultureIgnoreCase);
		this.ᜠ = RecordTableEnumerator.b("㠿⹁歃ㅅ❇㡉❋ⱍ㽏㵑㽓硕⁗㝙せ", num);
		this.ᜡ = RecordTableEnumerator.b("漿㩁⡃楅㭇≉ⵋ㱍㕏㙑ݓ≕⩗㍙㉛㥝\u135f䱡ᱣ\u0b65ѧ", num);
		this.ᜢ = RecordTableEnumerator.b("㠿⹁歃㕅㱇㍉⁋⭍⍏籑ⱓ㭕㑗", num);
		this.ᜣ = RecordTableEnumerator.b("㠿⹁歃㉅⁇⽉⅋⭍罏♑㱓㍕㕗㽙浛灝ᡟཡࡣ", num);
		this.ᜪ = RecordTableEnumerator.b("ℿ㉁㑃⩅ⅇ⥉ⵋ㩍㥏㵑㩓祕⹗㑙㡛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ养ᅽ\ue67f\ue481\ued83\ue585\ued87\uee89\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97뒙\uef9b\uee9d튟잡얣슥\udba7슩즫쮭쒯\udfb1\ud8b3颵쮷특\ud9bb\udbbd뒿\uecc1꧃Ʂꇇ\ua4c9\ue7cb뛍뷏뻑", num);
		this.ᜫ = new MemoryStream();
		this.ᜬ = new MemoryStream();
		this.\u1738 = new Dictionary<string, object>();
		this.\u173A = new FileVersion();
		this.\u173B = RecordTableEnumerator.b("焿灁煃煅穇罉", num);
		this.\u173C = new Dictionary<string, string>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("∿ⵁ⭃ⵅ", num));
		}
		this.\u171B = A_0;
		this.\u173D = A_0.Version;
		this.\u171A.ᜆ = new spr\u249E.ᜀ(A_0.AppImplementation.ᜂ);
	}

	// Token: 0x06004884 RID: 18564 RVA: 0x002BE464 File Offset: 0x002BD464
	public sprវ(XlsWorkbook A_0, ExcelVersion A_1)
	{
		int num = 14;
		this.\u1719 = new Dictionary<string, MemoryStream>();
		this.\u171A = new spr\u249E();
		this.\u171D = new Dictionary<string, string>();
		this.\u171E = new Dictionary<string, string>(global::System.StringComparer.InvariantCultureIgnoreCase);
		this.ᜠ = RecordTableEnumerator.b("㱃⩅杇㵉⍋㱍㭏け㭓㥕㍗瑙\u245b㍝\u0c5f", num);
		this.ᜡ = RecordTableEnumerator.b("歃㹅⑇敉㽋♍ㅏ⁑ㅓ㉕\u0b57⹙⹛㝝\u0e5fաᝣ䡥\u1067ݩk", num);
		this.ᜢ = RecordTableEnumerator.b("㱃⩅杇㥉㡋㝍㱏㝑❓硕⁗㝙せ", num);
		this.ᜣ = RecordTableEnumerator.b("㱃⩅杇㹉\u244b⭍㵏㝑筓≕し㽙ㅛ㭝兟䱡ᱣ\u0b65ѧ", num);
		this.ᜪ = RecordTableEnumerator.b("╃㙅㡇♉╋ⵍㅏ♑㵓㥕㙗留⩛そџ䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ굿\ued81\ue283\ue085\ue187\ue989\ue98b\uea8dﾏ\uf191\ue193ﮕﶗ\uf499\ue89b낝펟튡횣쎥즧캩\udfab욭햯ힱ삳\udbb5풷钹쾻횽ꖿꟁ냃\ue8c5ꗇꯉꗋꃍ\ufbcf\uaad1맓뫕", num);
		this.ᜫ = new MemoryStream();
		this.ᜬ = new MemoryStream();
		this.\u1738 = new Dictionary<string, object>();
		this.\u173A = new FileVersion();
		this.\u173B = RecordTableEnumerator.b("畃瑅絇絉繋筍", num);
		this.\u173C = new Dictionary<string, string>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("♃⥅❇ⅉ", num));
		}
		this.\u171B = A_0;
		this.\u173D = A_1;
	}

	// Token: 0x06004885 RID: 18565 RVA: 0x002BE588 File Offset: 0x002BD588
	public sprវ(XlsWorkbook A_0, string A_1, string A_2)
	{
		int num = 13;
		this..ctor(A_0);
		if (A_1 != null)
		{
			if (A_1.Length != 0)
			{
				this.\u171A.ᜄ(A_1);
				return;
			}
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("╂ⱄ⭆ⱈ╊ⱌ≎㑐", num));
	}

	// Token: 0x06004886 RID: 18566 RVA: 0x002BE5D4 File Offset: 0x002BD5D4
	public sprវ(XlsWorkbook A_0, Stream A_1, string A_2)
	{
		int num = 8;
		this..ctor(A_0);
		if (A_1 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("䴽㐿ぁ⅃❅╇", num));
		}
		long position = A_1.Position;
		bool flag = false;
		if (spr\u2604.ᜁ(A_1))
		{
			for (;;)
			{
				flag = true;
				using (spr\u2496 spr_u = A_0.AppImplementation.ᜁ(A_1))
				{
					spr\u20C3 spr_u20C = spr_u.ᜀ();
					if (flag = spr\u2389.ᜃ(spr_u20C))
					{
						spr\u2389 spr_u2 = ((this.ᜀ(spr_u20C) == ExcelVersion.Version2007) ? new spr\u2389() : new spr᮳());
						spr_u2.ᜄ(spr_u.ᜀ());
						spr\u17FF spr_u17FF = A_0.AppImplementation;
						bool flag2 = false;
						if (A_2 == null)
						{
							flag2 = spr_u2.ᜀ(RecordTableEnumerator.b("栽┿⹁㉃⍅㱇᥉㭋⭍ㅏ♑❓㹕㝗⩙", num));
						}
						if (!flag2)
						{
							this.ᜀ(ref A_2, spr_u17FF);
							while (!spr_u2.ᜀ(A_2))
							{
								this.ᜁ(ref A_2, spr_u17FF);
							}
						}
						A_1 = spr_u2.ᜀ();
						this.\u171B.\u1773 = EncryptionType.Standard;
					}
					break;
				}
			}
			if (!flag)
			{
				throw new ApplicationException(RecordTableEnumerator.b("椽㈿ⵁ⩃ⅅ桇⽉㑋ⵍ㕏㹑瑓⁕㵗⡙⽛㝝ཟౡ", num));
			}
		}
		if (flag)
		{
			this.\u171B.PasswordToOpen = A_2;
		}
		this.\u171A.ᜁ(A_1, false);
	}

	// Token: 0x06004887 RID: 18567 RVA: 0x002BE740 File Offset: 0x002BD740
	private ExcelVersion ᜀ(spr\u20C3 A_0)
	{
		int num = 15;
		for (;;)
		{
			Stream stream = A_0.ᜁ(RecordTableEnumerator.b("D⥆⩈㥊㑌㽎═㩒㩔㥖\u1058㕚㭜ぞ", num));
			byte[] array = new byte[4];
			int num2 = sprṯ.ᜀ(stream, array);
			stream.Close();
			if (num2 != 262148)
			{
				return ExcelVersion.Version2007;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0051;
			}
		}
		IL_0051:
		if (true)
		{
		}
		if (false)
		{
		}
		return ExcelVersion.Version2010;
	}

	// Token: 0x06004888 RID: 18568 RVA: 0x002BE7BC File Offset: 0x002BD7BC
	private void ᜁ(ref string A_0, spr\u17FF A_1)
	{
		int num = 6;
		for (;;)
		{
			PasswordRequiredEventArgs e = new PasswordRequiredEventArgs();
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1.ᜀ(this, e))
					{
						num2 = 5;
						continue;
					}
					e = null;
					num2 = 9;
					continue;
				case 1:
					goto IL_0088;
				case 2:
					num2 = 8;
					continue;
				case 3:
					if (true)
					{
					}
					if (e.StopParsing)
					{
						num2 = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0088;
					default:
						goto IL_010F;
					}
					break;
				case 4:
					goto IL_0080;
				case 5:
					A_0 = e.NewPassword;
					num2 = 4;
					continue;
				case 6:
					goto IL_007E;
				case 7:
					num2 = 3;
					continue;
				case 8:
					if (e != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_00AE;
				case 9:
					goto IL_0080;
				}
				break;
				IL_0080:
				num2 = 1;
				continue;
				IL_0088:
				if (A_0 == null)
				{
					goto IL_00AE;
				}
				num2 = 2;
			}
		}
		IL_007E:
		IL_00AE:
		throw new ArgumentException(RecordTableEnumerator.b("欻儽㈿⥁♃⥅❇ⅉ汋❍⍏牑\u2453\u2455㝗⹙㥛㵝ᑟݡc䙥१ѩ\u086b乭o፱ݳյ\u0f77ᕹ\u0e7b\u1a7dꁿ\uf581\ue583\uf585\ue687궉\uf88b꺍\ue38f\ue291\uf193\uf595\uf197ﲙ\uf59bﮝ쒟財", num));
		IL_010F:
		if (false)
		{
		}
	}

	// Token: 0x06004889 RID: 18569 RVA: 0x002BE8E0 File Offset: 0x002BD8E0
	private void ᜀ(ref string A_0, spr\u17FF A_1)
	{
		int num = 12;
		for (;;)
		{
			PasswordRequiredEventArgs e = new PasswordRequiredEventArgs();
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if (e.StopParsing)
					{
						num2 = 4;
						continue;
					}
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007C;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_007C;
				case 3:
					if (e != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00AA;
				case 4:
					goto IL_0122;
				case 5:
					goto IL_007C;
				case 6:
					if (A_0 == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_007C;
				case 7:
					A_0 = e.NewPassword;
					num2 = 2;
					continue;
				case 8:
					if (A_1.ᜁ(this, e))
					{
						num2 = 7;
						continue;
					}
					e = null;
					num2 = 5;
					continue;
				case 9:
					num2 = 8;
					continue;
				case 10:
					num2 = 3;
					continue;
				case 11:
					if (A_0 != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_00AA;
				}
				break;
				IL_007C:
				num2 = 11;
			}
		}
		IL_00AA:
		throw new ArgumentException(RecordTableEnumerator.b("ᕁ⭃㑅⍇⡉⍋⅍㭏牑㵓╕硗⩙⹛ㅝᑟݡݣብ൧\u0e69䱫\u0f6dṯᙱ味ٵ\u1977ॹ\u0f7bॽ\uef7f\uf081\ue083ꚅﾇ\ueb89ﾋ\ue08d랏\ue691뒓\ue595\ue897ﾙﾛ\uf79d욟쮡솣슥蚧", num));
		IL_0122:
		goto IL_00AA;
	}

	// Token: 0x0600488A RID: 18570 RVA: 0x002BEA24 File Offset: 0x002BDA24
	public XlsWorkbook \u171C()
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
		return this.\u171B;
	}

	// Token: 0x0600488B RID: 18571 RVA: 0x002BEA68 File Offset: 0x002BDA68
	public spr\u2306 \u1718()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0075;
			case 1:
				if (true)
				{
				}
				this.\u171C = new spr\u2306(this.\u171B);
				num = 0;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004A;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			goto IL_0042;
			IL_004A:
			num = 1;
			continue;
			IL_0042:
			if (this.\u171C == null)
			{
				goto IL_004A;
			}
			break;
		}
		IL_0075:
		return this.\u171C;
	}

	// Token: 0x0600488C RID: 18572 RVA: 0x002BEAF4 File Offset: 0x002BDAF4
	public spr\u2570 ᜀ(sprᦨ A_0, string A_1)
	{
		if (A_0 == null)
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
				return null;
			}
		}
		return this.\u171A.ᜃ(sprវ.ᜀ(A_1, A_0.ᜂ()));
	}

	// Token: 0x0600488D RID: 18573 RVA: 0x002BEB50 File Offset: 0x002BDB50
	public spr\u1B7A ᜍ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				ExcelVersion u173D = this.\u173D;
				num = 2;
				continue;
			}
			case 1:
				goto IL_0080;
			case 2:
			{
				ExcelVersion u173D;
				switch (u173D)
				{
				case ExcelVersion.Version2007:
					this.ᜤ = new spr\u1B7A(this.\u171B);
					num = 1;
					continue;
				case ExcelVersion.Version2010:
					if (true)
					{
					}
					this.ᜤ = new spr\u1CC3(this.\u171B);
					num = 3;
					continue;
				default:
					num = 6;
					continue;
				}
				break;
			}
			case 3:
				goto IL_0062;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				}
				goto Block_3;
			case 6:
				num = 5;
				continue;
			}
			IL_002C:
			if (this.ᜤ != null)
			{
				break;
			}
			num = 0;
		}
		IL_0062:
		IL_0080:
		goto IL_00EA;
		Block_3:
		if (false)
		{
		}
		throw new NotImplementedException();
		IL_00EA:
		return this.ᜤ;
	}

	// Token: 0x0600488E RID: 18574 RVA: 0x002BEC50 File Offset: 0x002BDC50
	public List<int> \u1717()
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
		return this.ᜥ;
	}

	// Token: 0x0600488F RID: 18575 RVA: 0x002BEC94 File Offset: 0x002BDC94
	public spr\u249E \u1714()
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
		return this.\u171A;
	}

	// Token: 0x06004890 RID: 18576 RVA: 0x002BECD8 File Offset: 0x002BDCD8
	public int ᜐ()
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
		return this.ᜮ;
	}

	// Token: 0x06004891 RID: 18577 RVA: 0x002BED1C File Offset: 0x002BDD1C
	public void ᜁ(int A_0)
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
		this.ᜮ = A_0;
	}

	// Token: 0x06004892 RID: 18578 RVA: 0x002BED60 File Offset: 0x002BDD60
	public int \u1715()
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
		return this.ᜯ;
	}

	// Token: 0x06004893 RID: 18579 RVA: 0x002BEDA4 File Offset: 0x002BDDA4
	public void ᜄ(int A_0)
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
		this.ᜯ = A_0;
	}

	// Token: 0x06004894 RID: 18580 RVA: 0x002BEDE8 File Offset: 0x002BDDE8
	public int ᜤ()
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
		return this.ᜰ;
	}

	// Token: 0x06004895 RID: 18581 RVA: 0x002BEE2C File Offset: 0x002BDE2C
	public void ᜂ(int A_0)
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
		this.ᜰ = A_0;
	}

	// Token: 0x06004896 RID: 18582 RVA: 0x002BEE70 File Offset: 0x002BDE70
	public int ᜠ()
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
		return this.ᜱ;
	}

	// Token: 0x06004897 RID: 18583 RVA: 0x002BEEB4 File Offset: 0x002BDEB4
	public void ᜆ(int A_0)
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
		this.ᜱ = A_0;
	}

	// Token: 0x06004898 RID: 18584 RVA: 0x002BEEF8 File Offset: 0x002BDEF8
	public int \u171E()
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
		return this.\u1732;
	}

	// Token: 0x06004899 RID: 18585 RVA: 0x002BEF3C File Offset: 0x002BDF3C
	public void ᜅ(int A_0)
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
		this.\u1732 = A_0;
	}

	// Token: 0x0600489A RID: 18586 RVA: 0x002BEF80 File Offset: 0x002BDF80
	public int ᜎ()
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
		return this.\u1733;
	}

	// Token: 0x0600489B RID: 18587 RVA: 0x002BEFC4 File Offset: 0x002BDFC4
	public void ᜇ(int A_0)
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
		this.\u1733 = A_0;
	}

	// Token: 0x0600489C RID: 18588 RVA: 0x002BF008 File Offset: 0x002BE008
	public IDictionary<string, string> \u171A()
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
		return this.\u171D;
	}

	// Token: 0x0600489D RID: 18589 RVA: 0x002BF04C File Offset: 0x002BE04C
	public IDictionary<string, string> ᜡ()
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
		return this.\u171E;
	}

	// Token: 0x0600489E RID: 18590 RVA: 0x002BF090 File Offset: 0x002BE090
	public int ᜏ()
	{
		if (this.\u1736 == null)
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
				return int.MinValue;
			}
		}
		return this.\u1736.Count;
	}

	// Token: 0x0600489F RID: 18591 RVA: 0x002BF0E8 File Offset: 0x002BE0E8
	public Dictionary<string, object> ᜣ()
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
		return this.\u1738;
	}

	// Token: 0x060048A0 RID: 18592 RVA: 0x002BF12C File Offset: 0x002BE12C
	public string \u1719()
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
		return this.\u173B;
	}

	// Token: 0x060048A1 RID: 18593 RVA: 0x002BF170 File Offset: 0x002BE170
	public void ᜊ(string A_0)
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
		this.\u173B = A_0;
	}

	// Token: 0x060048A2 RID: 18594 RVA: 0x002BF1B4 File Offset: 0x002BE1B4
	public FileVersion \u171B()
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
		return this.\u173A;
	}

	// Token: 0x060048A3 RID: 18595 RVA: 0x002BF1F8 File Offset: 0x002BE1F8
	internal Dictionary<string, string> ᜢ()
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
		return this.\u173C;
	}

	// Token: 0x060048A4 RID: 18596 RVA: 0x002BF23C File Offset: 0x002BE23C
	public Stream \u1712()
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
		return this.\u173E;
	}

	// Token: 0x060048A5 RID: 18597 RVA: 0x002BF280 File Offset: 0x002BE280
	public void ᜀ(Stream A_0)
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
		this.\u173E = A_0;
	}

	// Token: 0x060048A6 RID: 18598 RVA: 0x002BF2C4 File Offset: 0x002BE2C4
	public void ᜃ(string A_0, string A_1)
	{
		int num = 2;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D5;
			case 1:
				if (A_0.Length == 0)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				num2 = 4;
				continue;
			case 2:
				num2 = 1;
				continue;
			case 3:
				goto IL_009D;
			case 4:
				if (A_0[0] != '/')
				{
					num2 = 5;
					continue;
				}
				goto IL_00D7;
			case 5:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00B5;
					}
				}
				IL_00B5:
				if (false)
				{
				}
				A_0 = '/' + A_0;
				num2 = 0;
				continue;
			}
			if (A_0 == null)
			{
				break;
			}
			num2 = 2;
		}
		IL_0069:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("帷匹倻嬽฿⍁⥃⍅", num));
		IL_009D:
		goto IL_0069;
		IL_00D5:
		IL_00D7:
		this.ᜡ()[A_0] = A_1;
	}

	// Token: 0x060048A7 RID: 18599 RVA: 0x002BF3B8 File Offset: 0x002BE3B8
	public List<spr\u21A7> \u1713()
	{
		int num = 0;
		List<spr\u21A7> list;
		for (;;)
		{
			XmlReader xmlReader;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00F1:
				xmlReader.Read();
				num2 = 6;
				break;
			default:
				if (false)
				{
				}
				list = null;
				num2 = 1;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.\u1736 == null)
					{
						num2 = 7;
						continue;
					}
					list = this.\u1736;
					num2 = 8;
					continue;
				case 1:
					if (true)
					{
					}
					if (this.ᜭ == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 0;
					continue;
				case 2:
					return list;
				case 3:
					return list;
				case 4:
					if (xmlReader.LocalName != RecordTableEnumerator.b("刵䀷尹伻", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_0078;
				case 5:
					goto IL_00F1;
				case 6:
					goto IL_0078;
				case 7:
					this.ᜭ.Position = 0L;
					xmlReader = UtilityMethods.ᜀ(this.ᜭ);
					num2 = 4;
					continue;
				case 8:
					return list;
				}
				break;
				IL_0078:
				list = this.\u1718().ᜣ(xmlReader);
				this.ᜭ.Flush();
				this.\u1736 = list;
				num2 = 2;
			}
		}
		return list;
	}

	// Token: 0x060048A8 RID: 18600 RVA: 0x002BF514 File Offset: 0x002BE514
	public sprᡟ ᜌ(string A_0)
	{
		int num = 18;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.Length == 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0092;
			case 2:
				goto IL_0036;
			case 3:
				num2 = 0;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 3;
				continue;
			}
			IL_0036:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0056;
			}
		}
		IL_0056:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㭇≉⥋⭍\u244fɑ㕓≕し", num));
		IL_0092:
		throw new NotImplementedException();
	}

	// Token: 0x060048A9 RID: 18601 RVA: 0x002BF5B8 File Offset: 0x002BE5B8
	public XlsWorksheetBase ᜎ(string A_0)
	{
		int num = 10;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0036;
			case 2:
				num2 = 3;
				continue;
			case 3:
				if (A_0.Length == 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_0092;
			}
			if (A_0 != null)
			{
				num2 = 2;
				continue;
			}
			IL_0036:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0056;
			}
		}
		IL_0056:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㌿⩁⅃⍅㱇щⵋ⍍㕏", num));
		IL_0092:
		return this.\u171B.Objects[A_0] as XlsWorksheetBase;
	}

	// Token: 0x060048AA RID: 18602 RVA: 0x002BF670 File Offset: 0x002BE670
	public void ᜁ(ref List<Color> A_0)
	{
		int num = 10;
		bool throwOnUnknownNames;
		for (;;)
		{
			this.\u171B.Loading = true;
			throwOnUnknownNames = this.\u171B.ThrowOnUnknownNames;
			this.\u171B.ThrowOnUnknownNames = false;
			this.\u171D();
			this.ᜟ = this.ᜇ(RecordTableEnumerator.b("Ἷぁ⅃⩅㭇敉手㱍㕏㹑❓", num));
			this.ᜠ = this.ᜄ(RecordTableEnumerator.b("ℿ㉁㑃⩅ⅇ⥉ⵋ㩍㥏㵑㩓祕⹗㑙㡛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ养ᅽ\ue67f\ue481\ued83\ue585\ued87\uee89\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97뒙\uef9b\uee9d튟잡얣슥\udba7슩즫쮭쒯\udfb1\ud8b3颵쮷특\ud9bb\udbbd뒿\uecc1꧃Ʂꇇ\ua4c9\ue7cb뛍뷏뻑", num));
			this.\u1738.Add(RecordTableEnumerator.b("Ἷぁ⅃⩅㭇敉手㱍㕏㹑❓", num), null);
			int num2 = 3;
			for (;;)
			{
				Dictionary<string, object>.KeyCollection.Enumerator enumerator;
				switch (num2)
				{
				case 0:
					goto IL_023D;
				case 1:
					if (this.ᜠ[0] == '/')
					{
						num2 = 2;
						continue;
					}
					goto IL_029D;
				case 2:
					if (true)
					{
					}
					this.ᜠ = UtilityMethods.ᜀ(this.ᜠ);
					num2 = 11;
					continue;
				case 3:
					if (this.ᜠ == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_02F1;
				case 4:
					num2 = 13;
					continue;
				case 5:
					if (this.ᜆ(RecordTableEnumerator.b("ℿ㉁㑃⩅ⅇ⥉ⵋ㩍㥏㵑㩓祕⹗㑙㡛灝ൟᅡ䥣\u0365\u1067३५ɭ幯ٱᅳ᭵ࡷᙹᵻ\u0a7d\ue57f겁\ue983\ue785\ueb87\uf889\ue38b쮍ﺏ\uf391\uf693歹ﶗﺙ늛\uf39d솟쮡쪣趥킧잩삫", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_02F1;
				case 6:
					goto IL_02EC;
				case 7:
					goto IL_01DE;
				case 8:
					try
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_01CB;
							case 3:
								num2 = 0;
								continue;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 3;
									continue;
								}
								string text = enumerator.Current;
								this.\u171A.ᜀ(text);
								num2 = 2;
								continue;
							}
							}
							IL_01A8:
							num2 = 4;
							continue;
							goto IL_01A8;
						}
						IL_01CB:
						goto IL_0314;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_01DE;
				case 9:
					if (this.ᜠ == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 1;
					continue;
				case 10:
					goto IL_02F1;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_023D;
					default:
						if (false)
						{
						}
						goto IL_029D;
					}
					break;
				case 12:
					if (this.ᜠ == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_02CB;
				case 13:
					if (!this.ᜆ(RecordTableEnumerator.b("ℿ㉁㑃⩅ⅇ⥉ⵋ㩍㥏㵑㩓祕⹗㑙㡛灝ൟᅡ䥣\u0365\u1067३५ɭ幯űᱳ፵ᵷ\u0e79剻\u137d\ue17f\ue181\uf683\ue985춇\ue489\ued8b\uec8dﲏ\uf791\uf093뢕\uf597ﮙ\uf59b\uf09d讟\udaa1즣쪥", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_0148;
				case 14:
					goto IL_0148;
				case 15:
					goto IL_02CB;
				}
				break;
				IL_0148:
				this.\u171B.HasMacros = true;
				num2 = 10;
				continue;
				IL_01DE:
				num2 = 5;
				continue;
				IL_023D:
				this.ᜆ(RecordTableEnumerator.b("ℿ㉁㑃⩅ⅇ⥉ⵋ㩍㥏㵑㩓祕⹗㑙㡛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ养ᅽ\ue67f\ue481\ued83\ue585\ued87\uee89\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97뒙\uef9b\uee9d튟잡얣슥\udba7슩즫쮭쒯\udfb1\ud8b3颵첷\udfb9톻캽겿ꏁ냃ꏅ\ue6c7Ꟊ귋ꟍ뻏六곓믕듗", num));
				num2 = 15;
				continue;
				IL_029D:
				this.ᜑ();
				this.ᜀ(ref A_0);
				enumerator = this.\u1738.Keys.GetEnumerator();
				num2 = 8;
				continue;
				IL_02CB:
				num2 = 9;
				continue;
				IL_02F1:
				num2 = 12;
			}
		}
		IL_02EC:
		throw new NotSupportedException(RecordTableEnumerator.b("ؿ⭁⡃⍅桇ⱉ⍋㱍㵏㍑⁓癕ㅗ⥙籛そཟᙡ䑣ѥ൧䩩Ὣ\u1b6doɱ\u1b73ѵ౷ό\u187b", num));
		IL_0314:
		this.\u1738.Clear();
		this.\u171B.ThrowOnUnknownNames = throwOnUnknownNames;
		this.\u171B.Loading = false;
	}

	// Token: 0x060048AB RID: 18603 RVA: 0x002BF9C4 File Offset: 0x002BE9C4
	private bool ᜆ(string A_0)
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
		this.ᜪ = A_0;
		this.ᜠ = this.ᜄ(A_0);
		return this.ᜠ != null;
	}

	// Token: 0x060048AC RID: 18604 RVA: 0x002BFA20 File Offset: 0x002BEA20
	public void \u171D()
	{
		int num = 16;
		if (true)
		{
		}
		this.\u171D.Clear();
		this.\u171E.Clear();
		spr\u2570 spr_u = this.\u171A.ᜃ(RecordTableEnumerator.b("ᵅ\u0b47╉≋㩍㕏㱑⁓\u0955\u0c57⍙ⱛ㭝\u135f㽡䩣ṥէ٩", num));
		if (spr_u == null)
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
				throw new NotSupportedException(RecordTableEnumerator.b("Eⅇ♉⥋湍㍏㍑㩓㡕㝗⹙籛㱝՟䉡\u0b63ᙥ൧ѩ५੭偯影味ၵ\u1777ࡹᅻώ\uf47fꊁ\ued83\uf585ꢇ\ue489\ue38b揄낏\ue191\ue193\ue695\ue897\uf599\uee9b\uea9d얟욡", num));
			}
		}
		XmlReader xmlReader = UtilityMethods.ᜀ(spr_u.ᜐ());
		this.\u1718().ᜀ(xmlReader, this.\u171D, this.\u171E);
		this.\u1738.Add(RecordTableEnumerator.b("ᵅ\u0b47╉≋㩍㕏㱑⁓\u0955\u0c57⍙ⱛ㭝\u135f㽡䩣ṥէ٩", num), null);
	}

	// Token: 0x060048AD RID: 18605 RVA: 0x002BFAEC File Offset: 0x002BEAEC
	public void ᜑ()
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜍ(RecordTableEnumerator.b("\u2040㍂㕄⭆⁈⡊ⱌ㭎㡐㱒㭔硖⽘㕚㥜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ偼\u0f7e\ue080\ue082\uee84\ue686\uee88\uee8aꎌ\uec8eﺐ\ue192\uf094몖\ue998\ue99a\uf29c\uef9e쒠톢톤캦첨\ud8aa蚬\ud7ae\udcb0\udfb2", num));
		this.ᜍ(RecordTableEnumerator.b("\u2040㍂㕄⭆⁈⡊ⱌ㭎㡐㱒㭔硖⽘㕚㥜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ偼ၾ\ue780\ue582\uec84\ue486\uec88\uef8a\ue28c\uec8e\ue490ﺒ\uf094練\ued98떚\uf89c\ue79e햠욢쮤쎦첨쾪肬\udfae쎰\udcb2어튶쮸쾺풼\udabe닀\ue8c2뷄\uaac6ꗈ", num));
		this.ᜍ(RecordTableEnumerator.b("\u2040㍂㕄⭆⁈⡊ⱌ㭎㡐㱒㭔硖⽘㕚㥜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ偼ၾ\ue780\ue582\uec84\ue486\uec88\uef8a\ue28c\uec8e\ue490ﺒ\uf094練\ued98떚ﺜ\uea9e튠힢쪤쪦蒨\udbaa\udfac삮솰횲잴쎶킸\udeba캼钾맀껂꧄", num));
	}

	// Token: 0x060048AE RID: 18606 RVA: 0x002BFB6C File Offset: 0x002BEB6C
	public void ᜍ(string A_0)
	{
		int num = 4;
		string text;
		for (;;)
		{
			XmlReader xmlReader = this.ᜁ(A_0, out text);
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!(A_0 == RecordTableEnumerator.b("嬹䰻丽ⰿ⭁❃❅㱇⍉⍋⁍罏\u2451㩓㉕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ孵\u1777ᱹ\u1a7b\u177d\ue37f\ue781\ue083\ue985\ueb87ﾉ\ue18b\ueb8dﺏ\ue691몓\uf395\ue097\uee99鍊\uf09d쒟잡삣讥\ud8a7\ud8a9쎫\udead햯삱삳\udfb5\uddb7즹鞻욽궿껁", num)))
					{
						num2 = 12;
						continue;
					}
					this.\u1718().ᜦ(xmlReader);
					this.ᜟ.RemoveByContentType(RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻ᅽ\ue67f\ue481\ued83\ue585\ued87캉\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97떙꺛꺝邟钡讣풥춧용춫\udaad\ud9af\uddb1\udab3억킷펹첻춽\uefbfꟁ볃닅귇\ua4c9\ua8cbꯍ듏\uffd1ꓓꓕ럗\uaad9맛곝铟诡臣闥", num));
					num2 = 7;
					continue;
				case 1:
					goto IL_015F;
				case 2:
					if (A_0 != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0164;
				case 3:
					return;
				case 4:
					goto IL_00B5;
				case 5:
					goto IL_0211;
				case 6:
					if (!(A_0 == RecordTableEnumerator.b("嬹䰻丽ⰿ⭁❃❅㱇⍉⍋⁍罏\u2451㩓㉕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ孵\u1777ᱹ\u1a7b\u177d\ue37f\ue781\ue083\ue985\ueb87ﾉ\ue18b\ueb8dﺏ\ue691몓\uf595\ued97\ue999\ue89b\uf19d춟辡풣풥잧\udaa9즫\udcad쒯\udbb1톳억鎷승톻튽", num)))
					{
						num2 = 5;
						continue;
					}
					this.\u1718().ᜨ(xmlReader);
					this.ᜟ.RemoveByContentType(RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻ᅽ\ue67f\ue481\ued83\ue585\ued87캉\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97떙꺛꺝邟钡讣풥춧용춫\udaad\ud9af\uddb1\udab3억킷펹첻춽\uefbfꇁ뇃뗅볇ꗉꇋ\ue3cdꃏꃑ믓ꛕ뷗꣙\ua8db럝藟釡", num));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0211;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				case 7:
					goto IL_009B;
				case 8:
					if (!(A_0 == RecordTableEnumerator.b("嬹䰻丽ⰿ⭁❃❅㱇⍉⍋⁍罏\u2451㩓㉕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ孵ࡷ᭹ύᕽ\ue17f\ue581\ue183ꢅ\ueb87\ue589ﺋ\ueb8d붏\ue291\ue693秊\ue897ﾙ\uee9b\uea9d즟잡힣趥킧잩삫", num)))
					{
						num2 = 11;
						continue;
					}
					this.\u1718().ᜮ(xmlReader);
					this.ᜟ.RemoveByContentType(RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u0e7d\ue17f\ue181\uef83\ue785\uef87\uef89ꎋ벍ꂏꊑꊓ릕\uea97ﾙ\uf09bﾝ풟쮡쮣좥\udba7슩얫\udead쎯鶱\ud9b3펵첷\udbb9\ud8bb\udfbd뒿ꏁ\uebc3ꗅꟇ룉꧋\ue3cdꃏꃑ믓ꛕ뷗꣙\ua8db럝藟釡", num));
					num2 = 1;
					continue;
				case 9:
					if (xmlReader == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 2;
					continue;
				case 10:
					num2 = 8;
					continue;
				case 11:
					num2 = 0;
					continue;
				case 12:
					if (true)
					{
					}
					num2 = 6;
					continue;
				case 13:
					goto IL_0129;
				}
				break;
				IL_0211:
				num2 = 4;
			}
		}
		return;
		IL_009B:
		goto IL_0216;
		IL_00B5:
		goto IL_0164;
		IL_0129:
		IL_015F:
		goto IL_0216;
		IL_0164:
		throw new ArgumentException(RecordTableEnumerator.b("䤹䠻䰽\u033fⵁ⩃㉅ⵇ⑉㡋ᩍ⥏≑ㅓ", num));
		IL_0216:
		this.\u171A.ᜀ(text);
	}

	// Token: 0x060048AF RID: 18607 RVA: 0x002BFD9C File Offset: 0x002BED9C
	public XmlReader ᜁ(string A_0, out string A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				if (true)
				{
				}
				text = this.ᜄ(A_0);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (text == null)
						{
							num2 = 3;
							continue;
						}
						this.\u171E.Remove(text);
						num2 = 1;
						continue;
					case 1:
						if (text.StartsWith(RecordTableEnumerator.b("ጻ", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_00D6;
					case 2:
						goto IL_006B;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						goto Block_3;
					case 4:
						text = UtilityMethods.ᜀ(text);
						num2 = 2;
						continue;
					}
					break;
				}
			}
			IL_006B:
			goto IL_00D6;
			Block_3:
			if (false)
			{
			}
			A_1 = string.Empty;
			return null;
			IL_00D6:
			spr\u2570 spr_u = this.\u171A.ᜃ(text);
			A_1 = spr_u.ᜇ();
			Stream stream = spr_u.ᜐ();
			stream.Position = 0L;
			return UtilityMethods.ᜀ(stream);
		}
		}
	}

	// Token: 0x060048B0 RID: 18608 RVA: 0x002BFEAC File Offset: 0x002BEEAC
	public void ᜀ(string A_0, ExcelSaveType A_1)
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
			if (true)
			{
			}
			FileStream fileStream = new FileStream(A_0, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
			try
			{
				this.ᜀ(fileStream, A_1);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)fileStream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_007B;
					}
					if (fileStream == null)
					{
						break;
					}
					num = 0;
				}
				IL_007B:;
			}
			break;
		}
		}
	}

	// Token: 0x060048B1 RID: 18609 RVA: 0x002BFF48 File Offset: 0x002BEF48
	public void ᜀ(Stream A_0, ExcelSaveType A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜂ(A_1);
				int num2 = 4;
				for (;;)
				{
					MemoryStream memoryStream;
					spr\u2496 spr_u;
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_01F1;
					case 1:
						if (this.\u171B.\u1773 != EncryptionType.None)
						{
							num2 = 0;
							continue;
						}
						this.\u171A.ᜀ(A_0, false);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 2:
						goto IL_0181;
					case 3:
						return;
					case 4:
						if (this.\u171B.PasswordToOpen == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_01F1;
					case 5:
						try
						{
							num2 = 7;
							for (;;)
							{
								string text;
								spr\u237F spr_u237F;
								switch (num2)
								{
								case 0:
									if (text == null)
									{
										num2 = 6;
										continue;
									}
									goto IL_011D;
								case 1:
									goto IL_011D;
								case 2:
									spr_u237F = new spr\u237F();
									goto IL_00D1;
								case 3:
									spr_u237F = new sprᮆ();
									goto IL_00D1;
								case 4:
									num2 = 3;
									continue;
								case 5:
									goto IL_013E;
								case 6:
									text = RecordTableEnumerator.b("怵崷嘹䨻嬽㐿ᅁ㍃⍅⥇㹉㽋♍㽏≑", num);
									num2 = 1;
									continue;
								}
								if (this.\u171B.Version != ExcelVersion.Version2007)
								{
									num2 = 4;
									continue;
								}
								num2 = 2;
								continue;
								IL_00D1:
								spr\u237F spr_u237F2 = spr_u237F;
								memoryStream.Position = 0L;
								text = this.\u171B.PasswordToOpen;
								num2 = 0;
								continue;
								IL_011D:
								spr_u237F2.ᜀ(memoryStream, text, spr_u.ᜀ());
								spr_u.ᜀ(A_0);
								num2 = 5;
							}
							IL_013E:
							return;
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_017E;
								case 2:
									spr_u.Dispose();
									num2 = 0;
									continue;
								}
								if (spr_u == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_017E:;
						}
						goto IL_0181;
					}
					break;
					IL_0181:
					num2 = 1;
					continue;
					IL_01F1:
					memoryStream = new MemoryStream();
					this.\u171A.ᜀ(memoryStream, false);
					spr_u = this.\u171B.AppImplementation.ᜄ();
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x060048B2 RID: 18610 RVA: 0x002C018C File Offset: 0x002BF18C
	public void ᜂ(ExcelSaveType A_0)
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
		this.ᜯ = 0;
		this.ᜮ = 0;
		this.ᜰ = 0;
		this.ᜱ = 0;
		this.\u1732 = 0;
		this.\u1734 = 0;
		this.\u1733 = 0;
		this.ᜁ(A_0);
		this.ᜋ();
		this.ᜌ();
		this.ᜉ();
	}

	// Token: 0x060048B3 RID: 18611 RVA: 0x002C0214 File Offset: 0x002BF214
	public string ᜁ(ImageFormat A_0)
	{
		int num = 12;
		while (A_0 != null)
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
			{
				if (false)
				{
				}
				string text2;
				string text = sprវ.ᜀ(A_0, out text2);
				this.\u171D[text2] = text;
				return text2;
			}
			}
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⭁⥃❅⽇⽉\u0a4b⅍≏㽑㕓≕", num));
	}

	// Token: 0x060048B4 RID: 18612 RVA: 0x002C0288 File Offset: 0x002BF288
	public static string ᜀ(ImageFormat A_0, out string A_1)
	{
		int num = 7;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string text = RecordTableEnumerator.b("吼刾\u2040⑂⁄框㥈╊⩌", num);
				A_1 = RecordTableEnumerator.b("䴼儾♀", num);
				num2 = 13;
				continue;
			}
			case 1:
			{
				string text;
				return text;
			}
			case 2:
			{
				string text;
				return text;
			}
			case 3:
				if (A_0.Equals(ImageFormat.Png))
				{
					num2 = 0;
					continue;
				}
				num2 = 8;
				continue;
			case 4:
			{
				string text;
				return text;
			}
			case 5:
			{
				if (A_0.Equals(ImageFormat.Gif))
				{
					goto IL_0241;
				}
				string text = RecordTableEnumerator.b("吼刾\u2040⑂⁄框㥈╊⩌", num);
				A_1 = RecordTableEnumerator.b("䴼儾♀", num);
				num2 = 7;
				continue;
			}
			case 6:
				if (A_0.Equals(ImageFormat.Bmp))
				{
					num2 = 10;
					continue;
				}
				num2 = 15;
				continue;
			case 7:
			{
				string text;
				return text;
			}
			case 8:
				if (A_0.Equals(ImageFormat.Emf))
				{
					num2 = 16;
					continue;
				}
				num2 = 5;
				continue;
			case 10:
			{
				string text = RecordTableEnumerator.b("吼刾\u2040⑂⁄框⭈♊㵌", num);
				A_1 = RecordTableEnumerator.b("弼刾ㅀ", num);
				num2 = 1;
				continue;
			}
			case 11:
			{
				string text;
				return text;
			}
			case 12:
				goto IL_008B;
			case 13:
			{
				string text;
				return text;
			}
			case 14:
			{
				string text = RecordTableEnumerator.b("吼刾\u2040⑂⁄框⍈㭊⡌⡎", num);
				A_1 = RecordTableEnumerator.b("圼伾⑀⑂", num);
				num2 = 4;
				continue;
			}
			case 15:
				if (A_0.Equals(ImageFormat.Jpeg))
				{
					num2 = 14;
					continue;
				}
				num2 = 3;
				continue;
			case 16:
			{
				string text = RecordTableEnumerator.b("吼刾\u2040⑂⁄框ㅈ晊⡌≎㝐", num);
				A_1 = RecordTableEnumerator.b("堼刾❀", num);
				num2 = 2;
				continue;
			}
			case 17:
			{
				string text = RecordTableEnumerator.b("吼刾\u2040⑂⁄框⹈≊⭌", num);
				A_1 = RecordTableEnumerator.b("娼嘾❀", num);
				if (true)
				{
				}
				num2 = 11;
				continue;
			}
			}
			if (A_0 != null)
			{
				num2 = 6;
				continue;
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
				num2 = 12;
				continue;
			}
			IL_0241:
			num2 = 17;
		}
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬼倾㍀⹂⑄㍆", num));
	}

	// Token: 0x060048B5 RID: 18613 RVA: 0x002C053C File Offset: 0x002BF53C
	public string ᜀ(Image A_0, string A_1)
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
		return this.ᜀ(A_0, A_0.RawFormat, A_1);
	}

	// Token: 0x060048B6 RID: 18614 RVA: 0x002C0588 File Offset: 0x002BF588
	public string ᜀ(Image A_0, ImageFormat A_1, string A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			MemoryStream memoryStream;
			string text;
			for (;;)
			{
				MemoryStream memoryStream2;
				string text2;
				Regex regex;
				ImageFormat rawFormat;
				switch (num2)
				{
				case 0:
					goto IL_02A5;
				case 1:
					goto IL_01EE;
				case 2:
					goto IL_0091;
				case 3:
					if (memoryStream.Length != memoryStream2.Length)
					{
						num2 = 16;
						continue;
					}
					goto IL_0343;
				case 4:
					if (this.\u171A.ᜁ(new Regex(A_2.Split(new char[] { '.' })[0])) != -1)
					{
						num2 = 12;
						continue;
					}
					this.ᜱ++;
					text = A_2;
					num2 = 0;
					continue;
				case 5:
					goto IL_02A5;
				case 7:
					text += text2;
					num2 = 5;
					continue;
				case 8:
					if (this.\u171A.ᜁ(regex) == -1)
					{
						num2 = 7;
						continue;
					}
					goto IL_0100;
				case 9:
					memoryStream2 = this.\u1719[text];
					num2 = 3;
					continue;
				case 10:
					goto IL_008C;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02F8;
					default:
						if (false)
						{
						}
						goto IL_02A5;
					}
					break;
				case 12:
					this.ᜱ++;
					text = string.Format(RecordTableEnumerator.b("㹅⑇敉⅋⭍㑏㭑㕓祕ㅗ㝙㵛㥝՟ᥡ呣᭥䙧", num), this.ᜱ);
					text += text2;
					num2 = 11;
					continue;
				case 13:
					if (this.\u1719.ContainsKey(text))
					{
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					goto IL_0343;
				case 14:
					goto IL_0100;
				case 15:
					if (rawFormat.Equals(ImageFormat.Wmf))
					{
						num2 = 2;
						continue;
					}
					memoryStream = new MemoryStream();
					A_0.Save(memoryStream, A_1);
					num2 = 1;
					continue;
				case 16:
					memoryStream = memoryStream2;
					num2 = 17;
					continue;
				case 17:
					goto IL_016F;
				case 18:
					if (!rawFormat.Equals(ImageFormat.Emf))
					{
						num2 = 20;
						continue;
					}
					goto IL_0091;
				case 19:
					if (A_2 == null)
					{
						num2 = 14;
						continue;
					}
					goto IL_02F8;
				case 20:
					num2 = 15;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				text2 = this.ᜀ(A_1);
				this.ᜁ(A_1);
				text = null;
				num2 = 19;
				continue;
				IL_0091:
				memoryStream2 = new MemoryStream();
				memoryStream = spr\u17B7.ᜀ(A_0);
				num2 = 13;
				continue;
				IL_0100:
				this.ᜱ++;
				text = string.Format(RecordTableEnumerator.b("㹅⑇敉⅋⭍㑏㭑㕓祕ㅗ㝙㵛㥝՟ᥡ呣᭥䙧", num), this.ᜱ);
				regex = new Regex(text);
				num2 = 8;
				continue;
				IL_02A5:
				A_1 = this.ᜅ(text2);
				rawFormat = A_0.RawFormat;
				num2 = 18;
				continue;
				IL_02F8:
				num2 = 4;
			}
			IL_008C:
			throw new ArgumentNullException(RecordTableEnumerator.b("⽅╇⭉⭋⭍", num));
			IL_016F:
			IL_01EE:
			IL_0343:
			this.\u171A.ᜀ(text, memoryStream, true, FileAttributes.Archive);
			return text;
		}
		}
	}

	// Token: 0x060048B7 RID: 18615 RVA: 0x002C08EC File Offset: 0x002BF8EC
	private ImageFormat ᜅ(string A_0)
	{
		int num = 0;
		int num2 = 20;
		for (;;)
		{
			ImageFormat imageFormat;
			switch (num2)
			{
			case 0:
				goto IL_0270;
			case 1:
				return imageFormat;
			case 2:
				goto IL_0231;
			case 3:
				if (true)
				{
				}
				num2 = 11;
				continue;
			case 4:
				num2 = 0;
				continue;
			case 5:
				return imageFormat;
			case 6:
				if (A_0 == null)
				{
					goto IL_0270;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0084;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 7:
				return imageFormat;
			case 8:
			{
				int num3;
				switch (num3)
				{
				case 0:
					imageFormat = ImageFormat.Bmp;
					num2 = 5;
					continue;
				case 1:
					imageFormat = ImageFormat.Jpeg;
					num2 = 7;
					continue;
				case 2:
					imageFormat = ImageFormat.Tiff;
					num2 = 21;
					continue;
				case 3:
					imageFormat = ImageFormat.Exif;
					num2 = 1;
					continue;
				case 4:
					goto IL_0084;
				case 5:
					imageFormat = ImageFormat.Emf;
					num2 = 14;
					continue;
				case 6:
					imageFormat = ImageFormat.Jpeg;
					num2 = 13;
					continue;
				case 7:
					imageFormat = ImageFormat.Wmf;
					num2 = 16;
					continue;
				case 8:
					imageFormat = ImageFormat.Gif;
					num2 = 9;
					continue;
				default:
					num2 = 4;
					continue;
				}
				break;
			}
			case 9:
				return imageFormat;
			case 10:
				goto IL_007F;
			case 11:
				if (spr\u22D2.\u1771 == null)
				{
					num2 = 15;
					continue;
				}
				goto IL_0231;
			case 12:
				num2 = 8;
				continue;
			case 13:
				return imageFormat;
			case 14:
				return imageFormat;
			case 15:
				spr\u22D2.\u1771 = new Dictionary<string, int>(9)
				{
					{
						RecordTableEnumerator.b("吵唷䨹", num),
						0
					},
					{
						RecordTableEnumerator.b("尵䠷弹嬻", num),
						1
					},
					{
						RecordTableEnumerator.b("䈵儷尹娻", num),
						2
					},
					{
						RecordTableEnumerator.b("匵䀷匹娻", num),
						3
					},
					{
						RecordTableEnumerator.b("䘵嘷崹", num),
						4
					},
					{
						RecordTableEnumerator.b("匵唷尹", num),
						5
					},
					{
						RecordTableEnumerator.b("張嬷唹刻", num),
						6
					},
					{
						RecordTableEnumerator.b("䄵唷尹", num),
						7
					},
					{
						RecordTableEnumerator.b("儵儷尹", num),
						8
					}
				};
				num2 = 2;
				continue;
			case 16:
				return imageFormat;
			case 17:
				return imageFormat;
			case 18:
				return imageFormat;
			case 19:
			{
				int num3;
				if (spr\u22D2.\u1771.TryGetValue(A_0, out num3))
				{
					num2 = 12;
					continue;
				}
				goto IL_0270;
			}
			case 21:
				return imageFormat;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 6;
			continue;
			IL_0084:
			imageFormat = ImageFormat.Png;
			num2 = 18;
			continue;
			IL_0231:
			num2 = 19;
			continue;
			IL_0270:
			imageFormat = ImageFormat.Png;
			num2 = 17;
		}
		IL_007F:
		throw new ArgumentNullException(RecordTableEnumerator.b("倵圷䠹儻弽㐿", num));
	}

	// Token: 0x060048B8 RID: 18616 RVA: 0x002C0C34 File Offset: 0x002BFC34
	internal string ᜃ(int A_0)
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
		return this.\u1735[A_0];
	}

	// Token: 0x060048B9 RID: 18617 RVA: 0x002C0C78 File Offset: 0x002BFC78
	public string ᜀ(string A_0, string A_1, string A_2, RelationsCollection A_3, string A_4, ref int A_5, out spr\u2570 A_6)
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
		this.\u171D[A_1] = A_2;
		string text = this.ᜀ(ref A_5, A_0, A_1);
		A_6 = this.\u171A.ᜁ(text, new MemoryStream(), true, FileAttributes.Archive);
		string text2 = A_3.GenerateRelationId();
		sprᦨ sprᦨ = new sprᦨ('/' + text, A_4);
		A_3[text2] = sprᦨ;
		return text2;
	}

	// Token: 0x060048BA RID: 18618 RVA: 0x002C0D0C File Offset: 0x002BFD0C
	private string ᜀ(ImageFormat A_0)
	{
		int num = 17;
		int num2 = 13;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string text = RecordTableEnumerator.b("≆⑈ⵊ", num);
				num2 = 4;
				continue;
			}
			case 1:
				if (A_0.Equals(ImageFormat.Bmp))
				{
					num2 = 16;
					continue;
				}
				num2 = 21;
				continue;
			case 2:
				if (A_0.Equals(ImageFormat.Wmf))
				{
					num2 = 6;
					continue;
				}
				num2 = 26;
				continue;
			case 3:
			{
				string text;
				return text;
			}
			case 4:
			{
				string text;
				return text;
			}
			case 5:
			{
				string text;
				return text;
			}
			case 6:
			{
				string text = RecordTableEnumerator.b("う⑈ⵊ", num);
				goto IL_02EE;
			}
			case 7:
				if (A_0.Equals(ImageFormat.Png))
				{
					num2 = 9;
					continue;
				}
				num2 = 14;
				continue;
			case 8:
				goto IL_00A5;
			case 9:
			{
				string text = RecordTableEnumerator.b("㝆❈ⱊ", num);
				num2 = 23;
				continue;
			}
			case 10:
			{
				string text;
				return text;
			}
			case 11:
			{
				string text;
				return text;
			}
			case 12:
				if (A_0.Equals(ImageFormat.Exif))
				{
					num2 = 19;
					continue;
				}
				num2 = 2;
				continue;
			case 14:
				if (A_0.Equals(ImageFormat.Emf))
				{
					num2 = 0;
					continue;
				}
				num2 = 18;
				continue;
			case 15:
			{
				string text = RecordTableEnumerator.b("⁆⁈ⵊ", num);
				num2 = 3;
				continue;
			}
			case 16:
			{
				string text = RecordTableEnumerator.b("╆⑈㭊", num);
				num2 = 27;
				continue;
			}
			case 17:
			{
				string text;
				return text;
			}
			case 18:
				if (!A_0.Equals(ImageFormat.Gif))
				{
					string text = RecordTableEnumerator.b("㝆❈ⱊ", num);
					num2 = 29;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02EE;
				default:
					if (false)
					{
					}
					num2 = 15;
					continue;
				}
				break;
			case 19:
			{
				string text = RecordTableEnumerator.b("≆ㅈ≊⭌", num);
				num2 = 11;
				continue;
			}
			case 20:
				if (A_0.Equals(ImageFormat.Jpeg))
				{
					num2 = 25;
					continue;
				}
				num2 = 7;
				continue;
			case 21:
				if (A_0.Equals(ImageFormat.Tiff))
				{
					num2 = 24;
					continue;
				}
				num2 = 12;
				continue;
			case 22:
			{
				string text = RecordTableEnumerator.b("⹆⩈⑊⍌", num);
				num2 = 28;
				continue;
			}
			case 23:
			{
				string text;
				return text;
			}
			case 24:
			{
				string text = RecordTableEnumerator.b("㍆⁈ⵊ⭌", num);
				num2 = 17;
				continue;
			}
			case 25:
			{
				string text = RecordTableEnumerator.b("ⵆ㥈⹊⩌", num);
				num2 = 10;
				continue;
			}
			case 26:
				if (A_0.Equals(ImageFormat.Icon))
				{
					num2 = 22;
					continue;
				}
				num2 = 20;
				continue;
			case 27:
			{
				string text;
				return text;
			}
			case 28:
			{
				string text;
				return text;
			}
			case 29:
			{
				string text;
				return text;
			}
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 1;
			continue;
			IL_02EE:
			num2 = 5;
		}
		IL_00A5:
		throw new ArgumentNullException(RecordTableEnumerator.b("ⅆ♈㥊⁌⹎═", num));
	}

	// Token: 0x060048BB RID: 18619 RVA: 0x002C10B0 File Offset: 0x002C00B0
	private void ᜀ(ref List<Color> A_0)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			string text;
			string text2;
			Dictionary<int, int> dictionary;
			for (;;)
			{
				text = this.ᜠ;
				int num2 = 20;
				for (;;)
				{
					sprᦨ sprᦨ;
					sprᦨ sprᦨ2;
					sprᦨ sprᦨ3;
					XmlReader xmlReader;
					MemoryStream memoryStream;
					spr\u2570 spr_u;
					switch (num2)
					{
					case 0:
						if (text.Length == 0)
						{
							num2 = 21;
							continue;
						}
						num2 = 14;
						continue;
					case 1:
						this.\u171C().ᜭ();
						this.\u171C().\u171E();
						num2 = 11;
						continue;
					case 2:
						if (sprᦨ == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_027D;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E9;
						default:
							if (false)
							{
							}
							if (sprᦨ2 != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0195;
						}
						break;
					case 4:
						this.ᜡ = ((sprᦨ3.ᜂ()[0] != '/') ? (text2 + sprᦨ3.ᜂ()) : sprᦨ3.ᜂ());
						xmlReader = this.ᜁ(sprᦨ3, text2);
						dictionary = this.\u1718().ᜤ(xmlReader);
						this.\u1738.Add(this.ᜡ, null);
						num2 = 10;
						continue;
					case 5:
						goto IL_025E;
					case 6:
						text = UtilityMethods.ᜀ(text);
						num2 = 23;
						continue;
					case 7:
						goto IL_0195;
					case 8:
						goto IL_0447;
					case 9:
						num2 = 0;
						continue;
					case 10:
						goto IL_04B9;
					case 11:
						goto IL_027D;
					case 12:
						goto IL_00C2;
					case 13:
						this.ᜢ = text2 + sprᦨ.ᜂ();
						xmlReader = this.ᜁ(sprᦨ, text2);
						this.ᜥ = this.\u1718().ᜀ(xmlReader, ref this.ᜭ);
						this.\u1738.Add(this.ᜢ, null);
						num2 = 8;
						continue;
					case 14:
						if (text[0] == '/')
						{
							num2 = 6;
							continue;
						}
						goto IL_03C2;
					case 15:
						if (true)
						{
						}
						this.ᜣ = text2 + sprᦨ2.ᜂ();
						xmlReader = this.ᜁ(sprᦨ2, text2);
						A_0 = this.\u1718().ᜪ(xmlReader);
						num2 = 7;
						continue;
					case 16:
						if (sprᦨ != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_0447;
					case 17:
						if (sprᦨ3 != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_04B9;
					case 18:
						if (memoryStream.Length != 0L)
						{
							num2 = 19;
							continue;
						}
						memoryStream.Close();
						num2 = 12;
						continue;
					case 19:
						this.\u1739 = memoryStream;
						num2 = 5;
						continue;
					case 20:
						if (text != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_047E;
					case 21:
						goto IL_017D;
					case 22:
						goto IL_03ED;
					case 23:
						goto IL_03C2;
					case 24:
						num2 = 4;
						continue;
					case 25:
						if (spr_u == null)
						{
							num2 = 22;
							continue;
						}
						goto IL_01E9;
					}
					break;
					IL_0195:
					int num3 = 1;
					ITabSheets objects = this.\u171B.Objects;
					spr\u17FF spr_u17FF = this.\u171B.AppImplementation;
					spr_u17FF.ᜀ((long)num3, (long)(objects.Count + 4));
					num2 = 16;
					continue;
					IL_01E9:
					string text3 = sprវ.ᜁ(text);
					this.ᜦ = this.ᜇ(text3);
					this.\u1738.Add(text3, null);
					sprᦨ = this.ᜦ.ᜀ(RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue28c\ue98e\uf790朗\uf694\uf296\udd98\uf49aﺜ\uea9e철욢쮤펦蚨馪鶬龮螰鲲잴튶햸\udaba즼횾껀귂뛄꿆ꃈ믊뻌\ue0ceꋐ\ua7d2곔믖볘\ua8da", num), out this.ᜧ);
					num2 = 2;
					continue;
					IL_027D:
					sprᦨ3 = this.ᜦ.ᜀ(RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue28c\ue98e\uf790朗\uf694\uf296\udd98\uf49aﺜ\uea9e철욢쮤펦蚨馪鶬龮螰鲲잴튶햸\udaba즼횾껀귂뛄꿆ꃈ믊뻌\ue0ceꋐ믒듔ꗖ볘뿚軜ꯞ鏠諢诤胦髨", num), out this.ᜨ);
					sprᦨ2 = this.ᜦ.ᜀ(RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue28c\ue98e\uf790朗\uf694\uf296\udd98\uf49aﺜ\uea9e철욢쮤펦蚨馪鶬龮螰鲲잴튶햸\udaba즼횾껀귂뛄꿆ꃈ믊뻌\ue0ceꗐ믒냔뫖볘", num), out this.ᜩ);
					sprវ.ᜀ(text, out text2);
					memoryStream = new MemoryStream();
					xmlReader = sprវ.ᜀ(spr_u);
					this.\u1718().ᜀ(xmlReader, this.ᜦ, this, text2, this.ᜬ, this.ᜫ, ref this.\u1737, memoryStream);
					int num4 = this.\u171B.TabSheets.Count + 4;
					num2 = 3;
					continue;
					IL_03C2:
					spr_u = this.\u171A.ᜃ(text);
					num2 = 25;
					continue;
					IL_0447:
					num3++;
					spr_u17FF.ᜀ((long)num3, (long)num4);
					dictionary = null;
					num2 = 17;
					continue;
					IL_04B9:
					num3++;
					spr_u17FF.ᜀ((long)num3, (long)num4);
					num2 = 18;
				}
			}
			IL_00C2:
			goto IL_04F7;
			IL_017D:
			goto IL_047E;
			IL_025E:
			goto IL_04F7;
			IL_03ED:
			throw new XmlException(RecordTableEnumerator.b("\u0a48⩊⍌ⅎ㹐❒畔㭖㙘㡚㱜⭞Ѡ䍢ቤࡦ᭨jཬnṰᡲ啴Ṷ൸Ṻၼ䕾ꆀ", num) + text);
			IL_047E:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㹈⑊㽌\u244e㍐㱒㩔㱖\u1058⽚㡜㉞⽠ɢࡤɦ", num));
			IL_04F7:
			this.\u1718().ᜀ(dictionary);
			this.ᜏ(text2);
			this.\u1718().ᜂ();
			this.ᜄ();
			return;
		}
		}
	}

	// Token: 0x060048BC RID: 18620 RVA: 0x002C15DC File Offset: 0x002C05DC
	internal void ᜏ(string A_0)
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
		new PivotCacheCollection(this.\u171B.AppImplementation, this.\u171B);
		string text = "";
		using (Dictionary<string, string>.Enumerator enumerator = this.\u173C.GetEnumerator())
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
				{
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					KeyValuePair<string, string> keyValuePair = enumerator.Current;
					string value = keyValuePair.Value;
					XlsPivotCache xlsPivotCache = this.ᜀ(A_0, value, out text);
					int num2 = Convert.ToInt32(keyValuePair.Key);
					this.\u171B.PivotCaches.ᜀ(num2, xlsPivotCache);
					this.ᜣ().Add(text, null);
					this.ᜦ.Remove(value);
					num = 3;
					continue;
				}
				case 2:
					goto IL_0117;
				}
				IL_00E8:
				num = 1;
				continue;
				goto IL_00E8;
			}
			IL_0117:;
		}
		if (true)
		{
		}
		this.\u173C.Clear();
	}

	// Token: 0x060048BD RID: 18621 RVA: 0x002C1734 File Offset: 0x002C0734
	internal XlsPivotCache ᜀ(string A_0, string A_1, out string A_2)
	{
		XmlReader xmlReader;
		string text;
		RelationsCollection relationsCollection;
		XlsPivotCache xlsPivotCache;
		for (;;)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					sprᦨ sprᦨ = this.ᜦ[A_1];
					xmlReader = this.ᜂ(sprᦨ, A_0, out A_2);
					text = null;
					sprវ.ᜀ(A_2, out text);
					string text2 = sprវ.ᜁ(A_2);
					relationsCollection = this.ᜇ(text2);
					xlsPivotCache = new XlsPivotCache(this.\u171B.AppImplementation, this.\u171B);
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (relationsCollection == null)
							{
								num = 3;
								continue;
							}
							xlsPivotCache.HasCacheRecords = true;
							num = 1;
							continue;
						case 1:
							goto IL_00B0;
						case 2:
							goto IL_00CE;
						case 3:
							if (true)
							{
							}
							xlsPivotCache.HasCacheRecords = false;
							num = 2;
							continue;
						}
						break;
					}
				}
				IL_00D0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_00E6;
				}
				IL_00B0:
				IL_00CE:
				goto IL_00D0;
			}
		}
		IL_00E6:
		if (false)
		{
		}
		sprℳ.ᜀ(xmlReader, xlsPivotCache, this.\u171B, text, relationsCollection);
		return xlsPivotCache;
	}

	// Token: 0x060048BE RID: 18622 RVA: 0x002C1840 File Offset: 0x002C0840
	internal RelationsCollection ᜇ(string A_0)
	{
		RelationsCollection relationsCollection;
		for (;;)
		{
			relationsCollection = null;
			spr\u2570 spr_u = this.\u171A.ᜃ(A_0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002B;
					default:
					{
						if (false)
						{
						}
						XmlReader xmlReader = sprវ.ᜀ(spr_u);
						relationsCollection = this.\u1718().ᜧ(xmlReader);
						relationsCollection.ItemPath = A_0;
						num = 1;
						continue;
					}
					}
					break;
				case 1:
					return relationsCollection;
				case 2:
					goto IL_002B;
				}
				break;
				IL_002B:
				if (spr_u == null)
				{
					return relationsCollection;
				}
				if (true)
				{
				}
				num = 0;
			}
		}
		return relationsCollection;
	}

	// Token: 0x060048BF RID: 18623 RVA: 0x002C18DC File Offset: 0x002C08DC
	private string ᜄ(string A_0)
	{
		string text;
		for (;;)
		{
			if (true)
			{
			}
			text = this.ᜂ(A_0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						if (false)
						{
						}
						text = this.ᜃ(A_0);
						num = 1;
						continue;
					}
					break;
				case 1:
					return text;
				case 2:
					goto IL_002C;
				}
				break;
				IL_002C:
				if (text != null)
				{
					return text;
				}
				num = 0;
			}
		}
		return text;
	}

	// Token: 0x060048C0 RID: 18624 RVA: 0x002C195C File Offset: 0x002C095C
	private string ᜃ(string A_0)
	{
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		}
		if (false)
		{
		}
		switch (0)
		{
		default:
		{
			IL_003C:
			string text = null;
			IEnumerator<KeyValuePair<string, string>> enumerator = this.\u171D.GetEnumerator();
			try
			{
				int num = 16;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 8;
							continue;
						}
						KeyValuePair<string, string> keyValuePair = enumerator.Current;
						string value = keyValuePair.Value;
						num = 12;
						continue;
					}
					case 1:
						goto IL_0255;
					case 2:
						goto IL_01AF;
					case 3:
						goto IL_0249;
					case 4:
					{
						string text2;
						if (text2[0] != '/')
						{
							num = 17;
							continue;
						}
						goto IL_021F;
					}
					case 5:
					{
						int num3;
						if (num2 >= num3)
						{
							num = 11;
							continue;
						}
						spr\u2570 spr_u = this.\u171A.ᜀ(num2);
						string text2 = spr_u.ᜇ();
						num = 4;
						continue;
					}
					case 6:
					{
						string text2;
						if (!this.\u171E.ContainsKey(text2))
						{
							num = 13;
							continue;
						}
						goto IL_012B;
					}
					case 7:
					{
						string text2;
						string key;
						if (text2.EndsWith(key))
						{
							num = 10;
							continue;
						}
						goto IL_012B;
					}
					case 8:
						goto IL_0249;
					case 9:
						goto IL_021F;
					case 10:
						num = 6;
						continue;
					case 11:
						num = 3;
						continue;
					case 12:
					{
						string value;
						if (value == A_0)
						{
							num = 18;
							continue;
						}
						break;
					}
					case 13:
					{
						string text2;
						text = text2;
						num = 14;
						continue;
					}
					case 14:
						goto IL_0249;
					case 15:
						goto IL_01AF;
					case 17:
					{
						string text2 = '/' + text2;
						num = 9;
						continue;
					}
					case 18:
					{
						KeyValuePair<string, string> keyValuePair;
						string key = keyValuePair.Key;
						num2 = 0;
						int num3 = this.\u171A.ᜇ();
						num = 15;
						continue;
					}
					}
					goto IL_00AB;
					IL_012B:
					num2++;
					num = 2;
					continue;
					IL_013F:
					num = 0;
					continue;
					IL_00AB:
					goto IL_013F;
					IL_01AF:
					num = 5;
					continue;
					IL_021F:
					num = 7;
					continue;
					IL_0249:
					num = 1;
				}
				IL_0255:;
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0294;
					case 2:
						enumerator.Dispose();
						num = 1;
						continue;
					}
					if (enumerator == null)
					{
						break;
					}
					num = 2;
				}
				IL_0294:;
			}
			return text;
		}
		}
	}

	// Token: 0x060048C1 RID: 18625 RVA: 0x002C1C20 File Offset: 0x002C0C20
	private string ᜂ(string A_0)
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
		string text = null;
		IEnumerator<KeyValuePair<string, string>> enumerator = this.\u171E.GetEnumerator();
		try
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00DB;
				case 1:
				{
					KeyValuePair<string, string> keyValuePair;
					text = keyValuePair.Key;
					num = 5;
					continue;
				}
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 6;
						continue;
					}
					KeyValuePair<string, string> keyValuePair = enumerator.Current;
					string value = keyValuePair.Value;
					num = 3;
					continue;
				}
				case 3:
				{
					string value;
					if (value == A_0)
					{
						num = 1;
						continue;
					}
					break;
				}
				case 5:
					goto IL_00CF;
				case 6:
					goto IL_00CF;
				}
				IL_00A0:
				num = 2;
				continue;
				goto IL_00A0;
				IL_00CF:
				num = 0;
			}
			IL_00DB:;
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					enumerator.Dispose();
					num = 1;
					continue;
				case 1:
					goto IL_0118;
				}
				if (enumerator == null)
				{
					break;
				}
				num = 0;
			}
			IL_0118:;
		}
		if (true)
		{
		}
		return text;
	}

	// Token: 0x060048C2 RID: 18626 RVA: 0x002C1D64 File Offset: 0x002C0D64
	internal static string ᜁ(string A_0)
	{
		int num = 15;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0062:
			num2 = 3;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 1;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_0.Length == 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A5;
			case 2:
				goto IL_00A3;
			case 3:
				num2 = 0;
				continue;
			}
			break;
		}
		if (A_0 != null)
		{
			goto IL_0062;
		}
		IL_006D:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⱄ㍆ⱈ♊\u034c⹎㱐㙒", num));
		IL_00A3:
		goto IL_006D;
		IL_00A5:
		string text2;
		string text = sprវ.ᜀ(A_0, out text2);
		return string.Concat(new object[]
		{
			text2,
			RecordTableEnumerator.b("ᩄ㕆ⱈ❊㹌", num),
			'/',
			text,
			RecordTableEnumerator.b("歄㕆ⱈ❊㹌", num)
		});
	}

	// Token: 0x060048C3 RID: 18627 RVA: 0x002C1E64 File Offset: 0x002C0E64
	internal static string ᜀ(string A_0, out string A_1)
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
		int num = A_0.LastIndexOf('/');
		A_1 = ((num >= 0) ? A_0.Substring(0, num + 1) : string.Empty);
		return A_0.Substring(num + 1);
	}

	// Token: 0x060048C4 RID: 18628 RVA: 0x002C1ECC File Offset: 0x002C0ECC
	internal Image ᜋ(string A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			Image image;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (image.RawFormat.Equals(ImageFormat.Wmf))
					{
						num2 = 11;
						continue;
					}
					return image;
				case 1:
					goto IL_0135;
				case 2:
				{
					MemoryStream memoryStream;
					this.\u1719.Add(A_0, memoryStream);
					num2 = 1;
					continue;
				}
				case 3:
				{
					spr\u2570 spr_u;
					MemoryStream memoryStream2 = (MemoryStream)spr_u.ᜐ();
					MemoryStream memoryStream = new MemoryStream((int)memoryStream2.Length);
					memoryStream2.WriteTo(memoryStream);
					memoryStream.Position = 0L;
					image = spr\u17FF.ᜀ(memoryStream);
					this.\u1738[A_0] = null;
					num2 = 12;
					continue;
				}
				case 5:
					goto IL_0162;
				case 6:
					if (this.\u1719.ContainsKey(A_0))
					{
						return image;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0135;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 7:
				{
					if (A_0.Length == 0)
					{
						num2 = 5;
						continue;
					}
					image = null;
					spr\u2570 spr_u = this.\u171A.ᜃ(A_0);
					num2 = 10;
					continue;
				}
				case 8:
					if (true)
					{
					}
					num2 = 7;
					continue;
				case 9:
					num2 = 0;
					continue;
				case 10:
				{
					spr\u2570 spr_u;
					if (spr_u != null)
					{
						num2 = 3;
						continue;
					}
					return image;
				}
				case 11:
					goto IL_0164;
				case 12:
					if (!image.RawFormat.Equals(ImageFormat.Emf))
					{
						num2 = 9;
						continue;
					}
					goto IL_0164;
				}
				if (A_0 != null)
				{
					num2 = 8;
					continue;
				}
				break;
				IL_0164:
				num2 = 6;
			}
			IL_0108:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䠺䤼䴾\u0740㙂⥄⭆᥈⩊㥌❎", num));
			IL_0135:
			return image;
			IL_0162:
			goto IL_0108;
		}
		}
	}

	// Token: 0x060048C5 RID: 18629 RVA: 0x002C20C0 File Offset: 0x002C10C0
	private static XmlReader ᜀ(spr\u2570 A_0)
	{
		int num = 6;
		int num2 = 1;
		Stream stream;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				stream.Position = 0L;
				goto IL_0042;
			case 2:
				goto IL_004A;
			case 3:
				goto IL_0038;
			case 4:
				if (stream.CanSeek)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0042;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				goto IL_00B2;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			stream = A_0.ᜐ();
			num2 = 4;
			continue;
			IL_0042:
			num2 = 2;
		}
		IL_0038:
		throw new ArgumentNullException(RecordTableEnumerator.b("唻䨽┿⽁", num));
		IL_004A:
		IL_00B2:
		return UtilityMethods.ᜀ(stream);
	}

	// Token: 0x060048C6 RID: 18630 RVA: 0x002C2188 File Offset: 0x002C1188
	internal XmlReader ᜁ(sprᦨ A_0, string A_1)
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
		string text;
		return this.ᜂ(A_0, A_1, out text);
	}

	// Token: 0x060048C7 RID: 18631 RVA: 0x002C21D0 File Offset: 0x002C11D0
	internal XmlReader ᜁ(sprᦨ A_0, string A_1, out string A_2)
	{
		int num = 5;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u2570 spr_u = this.ᜀ(A_0, A_1, out A_2);
		StreamReader streamReader = new StreamReader(spr_u.ᜐ());
		string text = streamReader.ReadToEnd();
		text = text.Replace(RecordTableEnumerator.b("\u073a弼䴾罀罂橄╆㭈畊", num), RecordTableEnumerator.b("\u073a弼䴾湀終", num));
		text = text.Replace(RecordTableEnumerator.b("\u073a弼䴾罀", num), RecordTableEnumerator.b("\u073a弼䴾湀終", num));
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		MemoryStream memoryStream = new MemoryStream(bytes);
		return UtilityMethods.ᜀ(memoryStream);
	}

	// Token: 0x060048C8 RID: 18632 RVA: 0x002C2294 File Offset: 0x002C1294
	internal XmlReader ᜂ(sprᦨ A_0, string A_1, out string A_2)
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
		spr\u2570 spr_u = this.ᜀ(A_0, A_1, out A_2);
		return sprវ.ᜀ(spr_u);
	}

	// Token: 0x060048C9 RID: 18633 RVA: 0x002C22E0 File Offset: 0x002C12E0
	private spr\u2570 ᜀ(sprᦨ A_0, string A_1, out string A_2)
	{
		int num = 17;
		int num2 = 4;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					goto IL_00B8;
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
			case 1:
				goto IL_005D;
			case 2:
				goto IL_0040;
			case 3:
				text = sprវ.ᜀ(A_1, text);
				text.Replace('\\', '/');
				goto IL_0055;
			case 4:
				if (true)
				{
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			text = A_0.ᜂ();
			num2 = 0;
			continue;
			IL_0055:
			num2 = 1;
		}
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ❊ⱌ㭎㡐㱒㭔", num));
		IL_005D:
		IL_00B8:
		spr\u2570 spr_u = this.\u171A.ᜃ(text);
		A_2 = text;
		return spr_u;
	}

	// Token: 0x060048CA RID: 18634 RVA: 0x002C23B8 File Offset: 0x002C13B8
	internal byte[] ᜀ(sprᦨ A_0, string A_1, bool A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				IL_0017:
				int num2 = 2;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						this.\u171A.ᜀ(text);
						num2 = 3;
						continue;
					case 1:
						if (A_2)
						{
							num2 = 0;
							continue;
						}
						return array;
					case 3:
						goto IL_0126;
					case 4:
						text = sprវ.ᜀ(A_1, text);
						text.Replace('\\', '/');
						num2 = 7;
						continue;
					case 5:
						if (A_1 != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0076;
					case 6:
						goto IL_0074;
					case 7:
						goto IL_0076;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0017;
					default:
						if (false)
						{
						}
						if (A_0 == null)
						{
							num2 = 6;
							continue;
						}
						text = A_0.ᜂ();
						num2 = 5;
						continue;
					}
					IL_0076:
					spr\u2570 spr_u = this.\u171A.ᜃ(text);
					Stream stream = spr_u.ᜐ();
					array = new byte[stream.Length];
					stream.Position = 0L;
					stream.Read(array, 0, (int)stream.Length);
					num2 = 1;
				}
			}
			IL_0074:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹倻弽㐿⭁⭃⡅", num));
			IL_0126:
			if (true)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x060048CB RID: 18635 RVA: 0x002C2520 File Offset: 0x002C1520
	internal void ᜈ(string A_0)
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
		sprᦨ sprᦨ = this.ᜦ[A_0];
		string text;
		sprវ.ᜀ(this.ᜠ, out text);
		string text2;
		XmlReader xmlReader = this.ᜂ(sprᦨ, text, out text2);
		string text3 = sprវ.ᜁ(text2);
		RelationsCollection relationsCollection = this.ᜇ(text3);
		this.\u1718().ᜃ(xmlReader, relationsCollection);
		this.\u1738.Add(text2, null);
		this.ᜦ.Remove(A_0);
	}

	// Token: 0x060048CC RID: 18636 RVA: 0x002C25BC File Offset: 0x002C15BC
	internal static string ᜀ(string A_0, string A_1)
	{
		int num = 14;
		int num2 = 15;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 != null)
				{
					num2 = 16;
					continue;
				}
				goto IL_016F;
			case 1:
				goto IL_01C5;
			case 2:
			{
				int num3;
				if (num3 >= 0)
				{
					num2 = 13;
					continue;
				}
				goto IL_00F3;
			}
			case 3:
				goto IL_01C5;
			case 4:
				if (!A_1.StartsWith(RecordTableEnumerator.b("歃", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_0249;
			case 5:
				goto IL_0122;
			case 6:
				goto IL_01C0;
			case 7:
				goto IL_00F3;
			case 8:
				num2 = 10;
				continue;
			case 9:
				if (A_0[A_0.Length - 1] == '/')
				{
					num2 = 17;
					continue;
				}
				goto IL_01C5;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0226;
				default:
					if (false)
					{
					}
					if (A_0.Length == 0)
					{
						num2 = 6;
						continue;
					}
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 11:
				goto IL_0244;
			case 12:
				if (A_1.Length == 0)
				{
					num2 = 11;
					continue;
				}
				num2 = 9;
				continue;
			case 13:
			{
				A_1 = A_1.Substring(3, A_1.Length - 3);
				int num3;
				A_0 = A_0.Substring(0, num3);
				num2 = 1;
				continue;
			}
			case 14:
			{
				if (!A_1.StartsWith(RecordTableEnumerator.b("橃桅杇", num)))
				{
					num2 = 7;
					continue;
				}
				int num3 = A_0.LastIndexOf('/');
				num2 = 2;
				continue;
			}
			case 16:
				goto IL_0226;
			case 17:
				A_0 = A_0.Substring(0, A_0.Length - 1);
				num2 = 3;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 8;
				continue;
			}
			goto IL_0124;
			IL_00F3:
			num2 = 4;
			continue;
			IL_01C5:
			num2 = 14;
			continue;
			IL_0226:
			num2 = 12;
		}
		IL_0122:
		return A_0 + '/' + A_1;
		IL_0124:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㝃㉅⥇㡉㡋ṍㅏ♑㱓", num));
		IL_016F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⅃⡅ⱇᩉⵋ㩍㡏", num));
		IL_01C0:
		goto IL_0124;
		IL_0244:
		goto IL_016F;
		IL_0249:
		return UtilityMethods.ᜀ(A_1);
	}

	// Token: 0x060048CD RID: 18637 RVA: 0x002C2818 File Offset: 0x002C1818
	private void ᜌ()
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜊ();
		this.ᜀ(RecordTableEnumerator.b("洵笷唹刻䨽┿ⱁぃ᥅᱇㍉㱋⭍⍏ད穓⹕㕗㙙", num));
	}

	// Token: 0x060048CE RID: 18638 RVA: 0x002C2878 File Offset: 0x002C1878
	private void ᜋ()
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜀ(RecordTableEnumerator.b("尷唹弻渽㈿ⵁ㑃㕅杇⭉㱋㹍繏⩑㥓㩕", num), RecordTableEnumerator.b("夷䨹䰻刽⤿⅁╃㉅ⅇ╉≋慍♏㱑こ硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű女\u1975ṷᱹᕻᵽ\ue57f\ue681\ueb83\ue585ﶇ\ue789\ue98b\ue08d\ue48f벑\uf193\uee95\uec97ﾙ\uf29b瞧얟욡覣횥\udaa7얩\udcab쮭슯욱\uddb3펵쮷醹쒻펽겿", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹፻\u187d\ue67f\ueb81\ue783\ue385첇\ue589\uef8bﮍﶏ\uf791望\ue295랗ꢙ겛꺝隟趡횣쎥쒧쮩\ud8ab잭\udfaf\udcb1잳\udeb5톷쪹쾻醽ꖿ뫁냃ꏅꛇ껉꧋\uaacd﷏ꋑꛓ맕꣗뿙껛ꫝ觟蟡韣", num));
		this.ᜀ(RecordTableEnumerator.b("尷唹弻渽㈿ⵁ㑃㕅杇⥉⍋㱍㕏籑ⱓ㭕㑗", num), RecordTableEnumerator.b("夷䨹䰻刽⤿⅁╃㉅ⅇ╉≋慍♏㱑こ硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű女ٵ\u1977\u1979\u177bώ\ue77f\ue781ꪃ\ue585\ue787\uf889\ue98bꎍ\ue08f\ue091ﮓ\ue695ﶗ\ue899\ue89b\uf79d얟톡辣\udea5얧용", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹౻ώ\ue37f\ue981\ue583\ue185\ued87ꖉ뺋뺍ꂏ꒑뮓\ue495ﶗ\uf699ﶛ\uea9d즟춡쪣향삧쎩\udcab\uddad龯\udfb1톳습\ud9b7\udeb9\uddbb쪽ꆿ\uedc1ꟃ꧅뫇꿉\ue1cb뻍ꋏ뷑ꓓ돕\uaad7껙뗛믝鏟", num));
		this.ᜀ(RecordTableEnumerator.b("尷唹弻渽㈿ⵁ㑃㕅杇⥉㥋㵍\u244f㵑㥓硕⁗㝙せ", num), RecordTableEnumerator.b("夷䨹䰻刽⤿⅁╃㉅ⅇ╉≋慍♏㱑こ硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű女\u1975ṷᱹᕻᵽ\ue57f\ue681\ueb83\ue585ﶇ\ue789\ue98b\ue08d\ue48f벑\uf793\ue395\ueb97\uee99\uf39b\uf39d趟튡횣즥\ud8a7쾩\udeab\udaad\ud9afힱ잳鶵삷ힹ킻", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹፻\u187d\ue67f\ueb81\ue783\ue385첇\ue589\uef8bﮍﶏ\uf791望\ue295랗ꢙ겛꺝隟趡횣쎥쒧쮩\ud8ab잭\udfaf\udcb1잳\udeb5톷쪹쾻醽ꎿ럁럃닅ꟇꟉ\ue1cb뻍ꋏ뷑ꓓ돕\uaad7껙뗛믝鏟", num));
	}

	// Token: 0x060048CF RID: 18639 RVA: 0x002C294C File Offset: 0x002C194C
	private void ᜀ(string A_0, string A_1, string A_2)
	{
		int num = 1;
		if (true)
		{
		}
		string text;
		for (;;)
		{
			this.\u171E[RecordTableEnumerator.b("ᠶ", num) + A_0] = A_1;
			this.ᜟ.ᜀ(A_2, out text);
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
						goto IL_00A8;
					default:
						if (false)
						{
						}
						text = this.ᜟ.GenerateRelationId();
						num2 = 2;
						continue;
					}
					break;
				case 1:
					if (text == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A8;
				case 2:
					goto IL_00A6;
				}
				break;
			}
		}
		IL_00A6:
		IL_00A8:
		this.ᜟ[text] = new sprᦨ(A_0, A_2);
		this.ᜀ(A_0);
	}

	// Token: 0x060048D0 RID: 18640 RVA: 0x002C2A1C File Offset: 0x002C1A1C
	private void ᜀ(string A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			spr\u2570 spr_u;
			for (;;)
			{
				if (true)
				{
				}
				int num2;
				XmlWriter xmlWriter;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_012F:
					num2 = 14;
					break;
				default:
				{
					if (false)
					{
					}
					memoryStream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(memoryStream);
					xmlWriter = UtilityMethods.ᜀ(streamWriter);
					num2 = 16;
					break;
				}
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0165;
					case 1:
						num2 = 10;
						continue;
					case 2:
						num2 = 13;
						continue;
					case 3:
						if (!(A_0 == RecordTableEnumerator.b("\u1b3fŁ⭃⡅㱇⽉≋㩍ཏ\u0651ⵓ♕㵗⥙ś灝ᡟཡࡣ", num)))
						{
							num2 = 12;
							continue;
						}
						this.ᜍ().ᜀ(xmlWriter, this.\u171D, this.\u171E);
						num2 = 9;
						continue;
					case 4:
						goto IL_0134;
					case 5:
						if (!(A_0 == RecordTableEnumerator.b("\u243fⵁ❃ᙅ㩇╉㱋㵍罏㍑\u2453♕癗≙ㅛ㉝", num)))
						{
							num2 = 1;
							continue;
						}
						this.ᜍ().\u1712(xmlWriter);
						num2 = 7;
						continue;
					case 6:
						if (spr_u != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_027A;
					case 7:
						goto IL_0134;
					case 8:
						goto IL_0134;
					case 9:
						goto IL_0134;
					case 10:
						if (!(A_0 == RecordTableEnumerator.b("\u243fⵁ❃ᙅ㩇╉㱋㵍罏ㅑ㭓\u2455㵗瑙\u245b㍝\u0c5f", num)))
						{
							num2 = 11;
							continue;
						}
						this.ᜍ().ᜐ(xmlWriter);
						num2 = 8;
						continue;
					case 11:
						num2 = 3;
						continue;
					case 12:
						goto IL_012F;
					case 13:
						goto IL_01DC;
					case 14:
						if (!(A_0 == RecordTableEnumerator.b("\u243fⵁ❃ᙅ㩇╉㱋㵍罏ㅑ⅓╕ⱗ㕙ㅛ灝ᡟཡࡣ", num)))
						{
							num2 = 2;
							continue;
						}
						this.ᜍ().ᜎ(xmlWriter);
						num2 = 4;
						continue;
					case 15:
						num2 = 5;
						continue;
					case 16:
						if (A_0 != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_0212;
					}
					break;
					IL_0134:
					xmlWriter.Flush();
					spr_u = this.\u171A.ᜃ(A_0);
					num2 = 6;
				}
			}
			IL_0165:
			spr_u.ᜁ(memoryStream, true);
			return;
			IL_01DC:
			IL_0212:
			throw new ArgumentException(RecordTableEnumerator.b("㌿㙁㙃ཅ㱇⽉⅋ṍㅏ⁑⁓ᡕ㥗㝙㥛", num));
			IL_027A:
			this.\u171A.ᜁ(A_0, memoryStream, true, FileAttributes.Archive);
			return;
		}
		}
	}

	// Token: 0x060048D1 RID: 18641 RVA: 0x002C2CB4 File Offset: 0x002C1CB4
	private void ᜊ()
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.\u171D[RecordTableEnumerator.b("䈹儻刽", num)] = RecordTableEnumerator.b("嬹䰻丽ⰿ⭁❃❅㱇⍉⍋⁍罏⩑㥓㩕", num);
		this.\u171D[RecordTableEnumerator.b("䠹夻刽㌿", num)] = RecordTableEnumerator.b("嬹䰻丽ⰿ⭁❃❅㱇⍉⍋⁍罏\u2451㩓㉕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ孵ࡷ᭹ύᕽ\ue17f\ue581\ue183ꢅ慎\uef89\ue08b\uef8d\ue48fﮑﮓ\uf895\ueb97\uf299\uf59b\uee9d펟覡\udca3쮥쒧", num);
	}

	// Token: 0x060048D2 RID: 18642 RVA: 0x002C2D48 File Offset: 0x002C1D48
	private void ᜉ()
	{
		int num = 2;
		if (true)
		{
		}
		MemoryStream memoryStream;
		spr\u2570 spr_u;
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
			memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
			this.ᜍ().ᜁ(xmlWriter, this.ᜟ);
			xmlWriter.Flush();
			spr_u = this.\u171A.ᜃ(RecordTableEnumerator.b("朷䠹夻刽㌿流橃㑅ⵇ♉㽋", num));
			if (spr_u == null)
			{
				this.\u171A.ᜁ(RecordTableEnumerator.b("朷䠹夻刽㌿流橃㑅ⵇ♉㽋", num), memoryStream, true, FileAttributes.Archive);
				return;
			}
			break;
		}
		}
		spr_u.ᜁ(memoryStream, true);
	}

	// Token: 0x060048D3 RID: 18643 RVA: 0x002C2E00 File Offset: 0x002C1E00
	private static string ᜀ(int A_0)
	{
		int num = 7;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return string.Format(RecordTableEnumerator.b("似瘾╀㡂畄㩆", num), A_0);
	}

	// Token: 0x060048D4 RID: 18644 RVA: 0x002C2E60 File Offset: 0x002C1E60
	private void ᜁ(ExcelSaveType A_0)
	{
		int num = 17;
		for (;;)
		{
			this.ᜪ = this.ᜀ(A_0);
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B4;
					default:
						if (false)
						{
						}
						this.ᜟ = new RelationsCollection();
						this.ᜟ[sprវ.ᜀ(1)] = new sprᦨ(this.ᜠ, RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\ue48a\ueb8c\ue98e\uf890\uf092\uf094펖\uf698\uf89a\ue89c\uf29e쒠춢톤袦鮨鮪鶬馮麰솲킴\udbb6\ud8b8쾺풼킾꿀냂귄껆마룊\ue2ccꃎ럐뗒볔듖볘鿚닜볞铠転胤触鷨", num));
						num2 = 1;
						continue;
					}
					break;
				case 1:
					goto IL_00B2;
				case 2:
					if (this.ᜟ == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B4;
				}
				break;
			}
		}
		IL_00B2:
		IL_00B4:
		Dictionary<int, int> dictionary = this.ᜆ();
		Dictionary<XlsPivotCache, string> dictionary2 = this.ᜈ();
		this.ᜅ();
		this.\u1735 = this.ᜇ();
		this.ᜀ(dictionary, dictionary2);
		this.\u1735 = null;
	}

	// Token: 0x060048D5 RID: 18645 RVA: 0x002C2F50 File Offset: 0x002C1F50
	private string ᜀ(ExcelSaveType A_0)
	{
		int num = 4;
		int num2 = 10;
		string text;
		for (;;)
		{
			string text2;
			string text3;
			switch (num2)
			{
			case 0:
				return text;
			case 1:
				num2 = 9;
				continue;
			case 2:
				return text;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012D;
				default:
					if (false)
					{
					}
					text2 = RecordTableEnumerator.b("嬹䰻丽ⰿ⭁❃❅㱇⍉⍋⁍罏\u2451㩓㉕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ孵\u1777ᱹ\u1a7b\u177d\ue37f\ue781\ue083\ue985\ueb87ﾉ\ue18b\ueb8dﺏ\ue691몓\ue595\ue897\ue899鍊ﾝ쒟톡첣쎥춧\udea9솫슭麯욱톳\udbb5좷횹\uddbb쪽ꖿ\uecc1꧃Ʂꇇ\ua4c9\ue7cb뛍뷏뻑", num);
					goto IL_00B4;
				}
				break;
			case 4:
				num2 = 5;
				continue;
			case 5:
				text2 = RecordTableEnumerator.b("嬹䰻丽ⰿ⭁❃❅㱇⍉⍋⁍罏\u2451㩓㉕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ孵\u1777ᱹ\u1a7b\u177d\ue37f\ue781\ue083\ue985\ueb87ﾉ\ue18b\ueb8dﺏ\ue691몓\ue595\ue897\ue899鍊ﾝ쒟톡첣쎥춧\udea9솫슭麯솱\udcb3펵\uddb7캹銻펽ꆿꯁ\uaac3\uedc5냇Ꟊꃋ", num);
				goto IL_00B4;
			case 6:
				text3 = RecordTableEnumerator.b("嬹䰻丽ⰿ⭁❃❅㱇⍉⍋⁍罏\u2451㩓㉕癗㝙⽛獝՟\u1a61ݣ\u0365ѧ䑩ᡫ୭ᵯɱᡳ\u1775౷ό剻\u137d\ue17f\ue181\uf683\ue985춇\ue489\ued8b\uec8dﲏ\uf791\uf093뢕\uf597ﮙ\uf59b\uf09d讟\udaa1즣쪥", num);
				goto IL_011F;
			case 7:
				num2 = 11;
				continue;
			case 8:
				if (A_0 != ExcelSaveType.SaveAsTemplate)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 9:
				text3 = RecordTableEnumerator.b("嬹䰻丽ⰿ⭁❃❅㱇⍉⍋⁍罏\u2451㩓㉕癗㝙⽛獝՟\u1a61ݣ\u0365ѧ䑩Ὣ٭ᕯ\u1771s塵ᕷ᭹ύ౽\uef7f잁\uea83\ue785\uea87\ue689\ue98b\uea8d뺏ﾑ\uf593ﾕ\uf697놙\ue49b\uf39d첟", num);
				goto IL_011F;
			case 11:
				if (A_0 != ExcelSaveType.SaveAsTemplate)
				{
					num2 = 1;
					continue;
				}
				goto IL_012D;
			}
			if (this.\u171B.HasMacros)
			{
				num2 = 7;
				continue;
			}
			if (true)
			{
			}
			num2 = 8;
			continue;
			IL_00B4:
			text = text2;
			num2 = 0;
			continue;
			IL_011F:
			text = text3;
			num2 = 2;
			continue;
			IL_012D:
			num2 = 6;
		}
		return text;
	}

	// Token: 0x060048D6 RID: 18646 RVA: 0x002C30A8 File Offset: 0x002C20A8
	private Dictionary<XlsPivotCache, string> ᜈ()
	{
		switch (0)
		{
		default:
		{
			Dictionary<XlsPivotCache, string> dictionary;
			IEnumerator<XlsPivotCache> enumerator;
			for (;;)
			{
				dictionary = new Dictionary<XlsPivotCache, string>();
				XlsPivotCachesCollection xlsPivotCachesCollection = this.\u171B.PivotCaches;
				int num = 2;
				for (;;)
				{
					int num2;
					int num3;
					switch (num)
					{
					case 0:
						goto IL_00BE;
					case 1:
						num2 = xlsPivotCachesCollection.Count;
						goto IL_0079;
					case 2:
						if (xlsPivotCachesCollection == null)
						{
							num = 5;
							continue;
						}
						num = 1;
						continue;
					case 3:
						if (num3 > 0)
						{
							num = 4;
							continue;
						}
						return dictionary;
					case 4:
						enumerator = xlsPivotCachesCollection.GetEnumerator();
						num = 0;
						continue;
					case 5:
						num = 6;
						continue;
					case 6:
						num2 = 0;
						goto IL_0079;
					}
					break;
					IL_0079:
					num3 = num2;
					if (true)
					{
					}
					num = 3;
				}
			}
			IL_00BE:
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						XlsPivotCache xlsPivotCache = enumerator.Current;
						string text = this.ᜃ(xlsPivotCache);
						dictionary[xlsPivotCache] = text;
						num = 3;
						continue;
					}
					case 2:
						IL_0144:
						num = 4;
						continue;
					case 4:
						goto IL_0152;
					}
					IL_010D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0144;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					goto IL_010D;
				}
				IL_0152:;
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						enumerator.Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0191;
					}
					if (enumerator == null)
					{
						break;
					}
					num = 0;
				}
				IL_0191:;
			}
			return dictionary;
		}
		}
	}

	// Token: 0x060048D7 RID: 18647 RVA: 0x002C325C File Offset: 0x002C225C
	private string ᜃ(XlsPivotCache A_0)
	{
		string text;
		for (;;)
		{
			text = null;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006E;
				case 1:
					if (A_0.HasCacheRecords)
					{
						num = 2;
						continue;
					}
					goto IL_0070;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
						if (false)
						{
						}
						text = this.ᜂ(A_0);
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_006E:
		IL_0070:
		return this.ᜀ(A_0, text);
	}

	// Token: 0x060048D8 RID: 18648 RVA: 0x002C32E4 File Offset: 0x002C22E4
	private string ᜀ(XlsPivotCache A_0, string A_1)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			string text;
			RelationsCollection relationsCollection;
			string text2;
			for (;;)
			{
				text = this.ᜀ(A_0);
				relationsCollection = new RelationsCollection();
				text2 = null;
				int num2 = 0;
				for (;;)
				{
					IL_0019:
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (A_1 != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_008E;
					case 1:
						goto IL_0082;
					case 2:
						text2 = relationsCollection.GenerateRelationId();
						relationsCollection[text2] = new sprᦨ('/' + A_1, RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue28c\ue98e\uf790朗\uf694\uf296\udd98\uf49aﺜ\uea9e철욢쮤펦蚨馪鶬龮螰鲲잴튶햸\udaba즼횾껀귂뛄꿆ꃈ믊뻌\ue0ceꇐ뫒ꏔ룖귘飚볜볞觠蛢럤苦諨蓪鿬诮苰", num));
						num2 = 3;
						continue;
					case 3:
						goto IL_008E;
					case 4:
						while (A_0.PreservedExtenalRelation != null)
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
								num2 = 5;
								goto IL_0019;
							}
						}
						goto IL_0105;
					case 5:
						relationsCollection[A_0.RelationId] = A_0.PreservedExtenalRelation;
						num2 = 1;
						continue;
					}
					break;
					IL_008E:
					num2 = 4;
				}
			}
			IL_0082:
			IL_0105:
			MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
			spr\u2171.ᜀ(xmlWriter, A_0, this.\u171B, text2, relationsCollection);
			xmlWriter.Flush();
			this.ᜃ(text, RecordTableEnumerator.b("⡈㭊㵌⍎㡐げ㑔⍖じ㑚㍜灞ᝠ\u0d62Ť䥦٨᭪\u086cŮ॰ṲᥴᅶᙸॺၼṾ\uf580\uf082ꢄ\ue886\uef88\ued8a\ue48c\uec8e\uf490\uf792杖\uf496\uec98\uf69a\uf89c\uf19e햠趢횤\ud7a6\udba8캪첬쮮슰\udbb2킴튶춸횺톼醾뇀ꫂ도\ua8c6뷈裊곌곎말뛒釔닖뿘닚돜뛞闠諢諤触싨鏪胬菮", num));
			this.\u171A.ᜀ(text, memoryStream, true, FileAttributes.Archive);
			this.ᜀ(text, relationsCollection);
			return text;
		}
		}
	}

	// Token: 0x060048D9 RID: 18649 RVA: 0x002C3450 File Offset: 0x002C2450
	private string ᜂ(XlsPivotCache A_0)
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = this.ᜁ(A_0);
		MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
		spr\u2171.ᜀ(xmlWriter, A_0, memoryStream);
		xmlWriter.Flush();
		this.\u171A.ᜀ(text, memoryStream, true, FileAttributes.Archive);
		this.ᜃ(text, RecordTableEnumerator.b("弽〿㉁⡃⽅⭇⭉㡋❍㽏㱑筓⁕㙗㹙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷坹፻\u187d\ue67f\ueb81\ue783\ue385\uec87\ue589\uef8bﮍﶏ\uf791望\ue295뚗\ue999\uec9b\uec9d얟쎡삣향삧쾩즫\udaad\uddaf\udeb1骳욵톷첹펻쪽莿ꏁꟃ껅귇飉꧋귍뿏ꃑ냓ꗕ\uf3d7ꋙ뇛닝", num));
		return text;
	}

	// Token: 0x060048DA RID: 18650 RVA: 0x002C34E4 File Offset: 0x002C24E4
	private string ᜁ(XlsPivotCache A_0)
	{
		int num = 12;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		int num2 = 0;
		return this.ᜀ(ref num2, RecordTableEnumerator.b("㩁⡃楅㡇⍉㩋⅍\u244fᅑ㕓㕕し㽙獛⹝य़ᑡ\u0b63ብ⭧୩ཫ٭ᕯⁱᅳᕵ\u1777ࡹ\u187bൽﭿ늁旅ꢅ\uf087\ue789\ue08b", num));
	}

	// Token: 0x060048DB RID: 18651 RVA: 0x002C3540 File Offset: 0x002C2540
	private string ᜀ(XlsPivotCache A_0)
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int num2 = 0;
		return this.ᜀ(ref num2, RecordTableEnumerator.b("㩁⡃楅㡇⍉㩋⅍\u244fᅑ㕓㕕し㽙獛⹝य़ᑡ\u0b63ብ⭧୩ཫ٭ᕯ㙱ᅳၵᅷᑹᕻ\u0a7d\ue97f\ued81\uea83ﶅ뢇\uf789ꊋ\uf68dﶏﺑ", num));
	}

	// Token: 0x060048DC RID: 18652 RVA: 0x002C359C File Offset: 0x002C259C
	private string[] ᜇ()
	{
		switch (0)
		{
		default:
		{
			string[] array;
			for (;;)
			{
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
						XlsWorkbookShapeData shapesData = this.\u171B.ShapesData;
						List<sprᜪ> list = shapesData.Pictures;
						int num = 15;
						for (;;)
						{
							int num2;
							List<int> list2;
							int num5;
							int num6;
							switch (num)
							{
							case 0:
								num2 = 0;
								goto IL_01A7;
							case 1:
								return array;
							case 2:
							{
								int num3;
								int count;
								if (num3 >= count)
								{
									num = 1;
									continue;
								}
								int num4 = list2[num3];
								sprᜪ sprᜪ = list[num4];
								array[num4] = this.ᜀ(sprᜪ);
								num3++;
								num = 3;
								continue;
							}
							case 3:
								goto IL_016A;
							case 4:
								goto IL_00B0;
							case 5:
								goto IL_01CD;
							case 6:
								num2 = list.Count;
								goto IL_01A7;
							case 7:
								goto IL_01CD;
							case 8:
							{
								sprᜪ sprᜪ2;
								array[num5] = this.ᜀ(sprᜪ2);
								num = 7;
								continue;
							}
							case 9:
								num = 0;
								continue;
							case 10:
								goto IL_016A;
							case 11:
							{
								sprᜪ sprᜪ2;
								if (sprᜪ2.ᜈ() != null)
								{
									num = 8;
									continue;
								}
								list2.Add(num5);
								num = 5;
								continue;
							}
							case 12:
							{
								if (num5 >= num6)
								{
									num = 14;
									continue;
								}
								sprᜪ sprᜪ2 = list[num5];
								num = 11;
								continue;
							}
							case 13:
								goto IL_00B0;
							case 14:
							{
								if (true)
								{
								}
								int num3 = 0;
								int count = list2.Count;
								num = 10;
								continue;
							}
							case 15:
								if (list == null)
								{
									num = 9;
									continue;
								}
								num = 6;
								continue;
							}
							break;
							IL_00B0:
							num = 12;
							continue;
							IL_016A:
							num = 2;
							continue;
							IL_01A7:
							int num7 = num2;
							array = new string[num7];
							list2 = new List<int>();
							num5 = 0;
							num6 = num7;
							num = 13;
							continue;
							IL_01CD:
							num5++;
							num = 4;
						}
						break;
					}
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x060048DD RID: 18653 RVA: 0x002C37C4 File Offset: 0x002C27C4
	private string ᜀ(sprᜪ A_0)
	{
		int num = 2;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0034;
			case 2:
				goto IL_007E;
			case 3:
				if (A_0.ᜉ() == MsoBlipType.msoblipERROR)
				{
					num2 = 2;
					continue;
				}
				goto IL_0094;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007E;
				}
				if (false)
				{
				}
				num2 = 3;
			}
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("娷䤹夻", num));
		IL_007E:
		if (true)
		{
		}
		return null;
		IL_0094:
		return this.ᜀ(A_0.ᜄ().ᜀ(), A_0.ᜈ());
	}

	// Token: 0x060048DE RID: 18654 RVA: 0x002C387C File Offset: 0x002C287C
	private Dictionary<int, int> ᜆ()
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			Dictionary<int, int> dictionary;
			for (;;)
			{
				spr\u23DF spr_u23DF = new spr\u23DF();
				this.\u171E[spr_u23DF.ᜀ(this.ᜢ)] = RecordTableEnumerator.b("♆㥈㭊⅌♎㉐㉒⅔㹖㙘㕚牜⥞འݢ䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280꺂\uea84\ue186\uef88\ue28a\uee8c\uea8e\uf590ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e辠킢햤햦첨쪪즬\udcae\ud9b0횲킴쎶풸ힺ鎼첾뗀뫂꧄ꋆ뫈\ue0ca뗌ꋎ뷐", num);
				MemoryStream memoryStream = new MemoryStream();
				StreamWriter streamWriter = new StreamWriter(memoryStream);
				XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
				dictionary = this.ᜍ().ᜀ(xmlWriter, ref this.ᜭ);
				xmlWriter.Flush();
				string text = this.ᜢ;
				int num2 = 2;
				for (;;)
				{
					IL_0019:
					switch (num2)
					{
					case 0:
						return dictionary;
					case 1:
						goto IL_00F4;
					case 2:
						if (true)
						{
						}
						if (this.ᜢ[0] == '/')
						{
							num2 = 3;
							continue;
						}
						goto IL_00F4;
					case 3:
						text = UtilityMethods.ᜀ(this.ᜢ);
						num2 = 1;
						continue;
					case 4:
						this.\u171A.ᜀ(text, memoryStream, true, FileAttributes.Archive);
						num2 = 0;
						continue;
					case 5:
						while (dictionary.Count > 0)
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
								num2 = 4;
								goto IL_0019;
							}
						}
						return dictionary;
					}
					break;
					IL_00F4:
					num2 = 5;
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x060048DF RID: 18655 RVA: 0x002C39DC File Offset: 0x002C29DC
	private void ᜅ()
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			spr\u2570 spr_u;
			spr\u1F5E spr_u1F5E;
			for (;;)
			{
				SSTDictionary sstdictionary = this.\u171B.InnerSST;
				int activeCount = sstdictionary.ActiveCount;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00F5;
					case 1:
						goto IL_006E;
					case 2:
						IL_00A5:
						if (spr_u == null)
						{
							num2 = 6;
							continue;
						}
						goto IL_01B1;
					case 3:
						if (true)
						{
						}
						if (this.ᜡ[0] == '/')
						{
							num2 = 5;
							continue;
						}
						goto IL_006E;
					case 4:
					{
						if (activeCount <= 0)
						{
							num2 = 7;
							continue;
						}
						spr\u23DF spr_u23DF = new spr\u23DF();
						this.\u171E[spr_u23DF.ᜀ(this.ᜡ)] = RecordTableEnumerator.b("\u2040㍂㕄⭆⁈⡊ⱌ㭎㡐㱒㭔硖⽘㕚㥜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ偼ၾ\ue780\ue582\uec84\ue486\uec88\uef8a\ue28c\uec8e\ue490ﺒ\uf094練\ued98떚\uee9c\uef9e펠욢쒤쎦\udaa8쎪좬쪮얰\udeb2\ud9b4馶쪸펺\udcbc춾꓀Ꟃ雄돆믈ꋊꏌ꣎ꋐ\uf8d2귔뫖뗘", num);
						spr_u1F5E = new spr\u1F5E(new spr\u249E.ᜀ(this.\u171B.AppImplementation.ᜂ));
						StreamWriter streamWriter = new StreamWriter(spr_u1F5E);
						XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
						this.ᜍ().ᜏ(xmlWriter);
						xmlWriter.Flush();
						string text = this.ᜡ;
						num2 = 3;
						continue;
					}
					case 5:
					{
						string text = UtilityMethods.ᜀ(this.ᜡ);
						num2 = 1;
						continue;
					}
					case 6:
					{
						string text;
						spr_u = this.\u171A.ᜁ(text, null, false, FileAttributes.Archive);
						num2 = 0;
						continue;
					}
					case 7:
						return;
					}
					break;
					IL_006E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A5;
					default:
					{
						if (false)
						{
						}
						string text;
						spr_u = this.\u171A.ᜃ(text);
						num2 = 2;
						break;
					}
					}
				}
			}
			return;
			IL_00F5:
			IL_01B1:
			spr_u.ᜀ(spr_u1F5E);
			return;
		}
		}
	}

	// Token: 0x060048E0 RID: 18656 RVA: 0x002C3BA4 File Offset: 0x002C2BA4
	private void ᜀ(Dictionary<int, int> A_0, Dictionary<XlsPivotCache, string> A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u23DF spr_u23DF = new spr\u23DF();
				this.\u171E[spr_u23DF.ᜀ(this.ᜠ)] = this.ᜪ;
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (this.\u171B.InnerSST.ActiveCount > 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_01DD;
					case 1:
						if (this.ᜦ != null)
						{
							goto IL_00DD;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						this.ᜦ = new RelationsCollection();
						num2 = 4;
						continue;
					case 3:
						goto IL_009E;
					case 4:
						goto IL_00DD;
					case 5:
						goto IL_00D8;
					}
					break;
					IL_009E:
					string text;
					this.ᜨ = this.ᜀ(this.ᜦ, this.ᜡ, text, RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ቼ\u197e\ue780\uea82\ue684\ue286춈\ue48a\uee8c搜ﲐ\uf692ﮔ\ue396뚘ꦚ궜꾞鞠貢\ud7a4슦얨쪪\ud9ac욮\udeb0\uddb2운\udfb6킸쮺캼邾닀ꯂ꓄뗆곈꿊黌믎ꏐ뫒믔냖\uaad8", num), this.ᜨ);
					num2 = 5;
					continue;
					IL_00DD:
					this.ᜀ(this.ᜦ, this.ᜠ, A_0, A_1);
					Stream stream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(stream);
					XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
					this.ᜍ().ᜀ(xmlWriter, this.ᜬ, this.ᜫ, this.\u1737, this.ᜦ, A_1, this.\u1739);
					xmlWriter.Flush();
					this.\u171A.ᜀ(this.ᜠ, stream, true, FileAttributes.Archive);
					sprវ.ᜀ(this.ᜠ, out text);
					this.ᜧ = this.ᜀ(this.ᜦ, this.ᜢ, text, RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ቼ\u197e\ue780\uea82\ue684\ue286춈\ue48a\uee8c搜ﲐ\uf692ﮔ\ue396뚘ꦚ궜꾞鞠貢\ud7a4슦얨쪪\ud9ac욮\udeb0\uddb2운\udfb6킸쮺캼邾닀럂별ꯆ곈룊", num), this.ᜧ);
					num2 = 0;
				}
			}
			IL_00D8:
			IL_01DD:
			this.ᜀ(this.ᜠ, this.ᜦ);
			return;
		}
	}

	// Token: 0x060048E1 RID: 18657 RVA: 0x002C3DA0 File Offset: 0x002C2DA0
	private string ᜀ(RelationsCollection A_0, string A_1, string A_2, string A_3, string A_4)
	{
		int num = 4;
		for (;;)
		{
			sprᦨ sprᦨ;
			switch (num)
			{
			case 0:
				A_1 = A_1.Substring(A_2.Length);
				goto IL_0071;
			case 1:
				if (A_1.StartsWith(A_2))
				{
					num = 0;
					continue;
				}
				goto IL_00D1;
			case 2:
				goto IL_00B0;
			case 3:
				goto IL_00D1;
			case 5:
				A_1 = UtilityMethods.ᜀ(A_1);
				num = 2;
				continue;
			case 6:
				return A_4;
			case 7:
				if (A_4 == null)
				{
					A_4 = A_0.ᜀ(sprᦨ);
					num = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0071;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 9;
					continue;
				}
				break;
			case 8:
				return A_4;
			case 9:
				A_0[A_4] = sprᦨ;
				num = 6;
				continue;
			}
			if (A_1[0] == '/')
			{
				num = 5;
				continue;
			}
			goto IL_00B0;
			IL_0071:
			num = 3;
			continue;
			IL_00B0:
			num = 1;
			continue;
			IL_00D1:
			sprᦨ = new sprᦨ(A_1, A_3);
			num = 7;
		}
		return A_4;
	}

	// Token: 0x060048E2 RID: 18658 RVA: 0x002C3ECC File Offset: 0x002C2ECC
	internal void ᜀ(string A_0, RelationsCollection A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.Length == 0)
					{
						goto IL_0099;
					}
					goto IL_00F8;
				case 1:
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 2:
					goto IL_00A2;
				case 4:
					goto IL_00E1;
				case 5:
					if (A_1.Count == 0)
					{
						num2 = 4;
						continue;
					}
					num2 = 6;
					continue;
				case 6:
					if (A_0 != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00E3;
				case 7:
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0099:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						return;
					}
					num2 = 7;
					break;
				}
			}
			IL_00A2:
			goto IL_00E3;
			IL_00E1:
			return;
			IL_00E3:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䬺尼䴾⑀ⵂㅄᝆ⡈㥊㥌Ŏぐ㹒ご", num));
			IL_00F8:
			string text = sprវ.ᜁ(A_0);
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
			this.ᜍ().ᜁ(xmlWriter, A_1);
			xmlWriter.Flush();
			this.\u171A.ᜀ(text, memoryStream, true, FileAttributes.Archive);
			return;
		}
		}
	}

	// Token: 0x060048E3 RID: 18659 RVA: 0x002C4010 File Offset: 0x002C3010
	private void ᜀ(RelationsCollection A_0, string A_1, Dictionary<int, int> A_2, Dictionary<XlsPivotCache, string> A_3)
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				string text;
				sprវ.ᜀ(A_1, out text);
				XlsWorkbookObjectsCollection objects = this.\u171B.Objects;
				this.ᜀ(objects, A_0);
				int num2 = 0;
				int count = objects.Count;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
				{
					if (false)
					{
					}
					int num3 = 6;
					for (;;)
					{
						string text2;
						XlsWorksheetBase xlsWorksheetBase;
						switch (num3)
						{
						case 0:
							text2 = RecordTableEnumerator.b("䌺儼\u103e㙀ⱂ㝄ⱆ㩈⍊⡌⩎═⁒穔\u2456ㅘ㹚㡜⭞\u1a60卢ᡤ䥦ᅨ٪Ŭ", num);
							goto IL_012C;
						case 1:
							num3 = 5;
							continue;
						case 2:
							if (num2 >= count)
							{
								num3 = 3;
								continue;
							}
							xlsWorksheetBase = (XlsWorksheetBase)objects[num2];
							num3 = 7;
							continue;
						case 3:
							return;
						case 4:
							goto IL_00A2;
						case 5:
							text2 = RecordTableEnumerator.b("䌺儼\u103e≀⭂⑄㕆㵈㡊╌⩎㑐❒♔硖⩘㍚㡜㩞ᕠᡢ啤\u1a66䝨፪l\u036e", num);
							goto IL_012C;
						case 6:
							goto IL_00A2;
						case 7:
							if (!(xlsWorksheetBase is XlsWorksheet))
							{
								num3 = 1;
								continue;
							}
							num3 = 0;
							continue;
						}
						break;
						IL_00A2:
						num3 = 2;
						continue;
						IL_012C:
						string text3 = text2;
						string text4 = string.Format(text3, xlsWorksheetBase.Index + 1);
						this.ᜀ(xlsWorksheetBase, text4, A_0, text, A_2, A_3);
						num2++;
						num3 = 4;
					}
					break;
				}
				}
			}
			return;
		}
	}

	// Token: 0x060048E4 RID: 18660 RVA: 0x002C4188 File Offset: 0x002C3188
	private void ᜀ(XlsWorkbookObjectsCollection A_0, RelationsCollection A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int count = A_0.Count;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string text;
						if (text != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0052;
					}
					case 1:
					{
						if (num >= count)
						{
							num2 = 7;
							continue;
						}
						if (true)
						{
						}
						XlsWorksheetBase xlsWorksheetBase = (XlsWorksheetBase)A_0[num];
						sprᡟ sprᡟ = xlsWorksheetBase.DataHolder;
						num2 = 5;
						continue;
					}
					case 2:
						goto IL_00D4;
					case 3:
						goto IL_00D4;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							if (false)
							{
							}
							string text;
							A_1[text] = null;
							num2 = 8;
							continue;
						}
						}
						break;
					case 5:
					{
						sprᡟ sprᡟ;
						if (sprᡟ != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0052;
					}
					case 6:
					{
						sprᡟ sprᡟ;
						string text = sprᡟ.ᜌ();
						num2 = 0;
						continue;
					}
					case 7:
						return;
					case 8:
						goto IL_0052;
					}
					break;
					IL_0052:
					num++;
					num2 = 3;
					continue;
					IL_00D4:
					num2 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x060048E5 RID: 18661 RVA: 0x002C42B4 File Offset: 0x002C32B4
	private void ᜀ(XlsWorksheetBase A_0, string A_1, RelationsCollection A_2, string A_3, Dictionary<int, int> A_4, Dictionary<XlsPivotCache, string> A_5)
	{
		int num = 16;
		int num2 = 5;
		string text;
		string text2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				text = RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\ue589\uea8b\ue88d憐\uf191\uf193튕\uf797蓮\ue99b\uf39d얟첡킣覥骧骩鲫颭龯삱톳\udab5\ud9b7캹햻톽꺿뇁곃꿅룇막\ue3cb귍룏돑ꛓꋕꯗ닙맛믝铟", num);
				this.ᜀ((XlsChart)A_0, A_1);
				num2 = 15;
				continue;
			case 1:
				if (text2 == null)
				{
					num2 = 8;
					continue;
				}
				goto IL_027A;
			case 2:
				goto IL_0081;
			case 3:
				if (A_2 == null)
				{
					num2 = 7;
					continue;
				}
				text = null;
				num2 = 19;
				continue;
			case 4:
				if (A_0 is XlsChart)
				{
					num2 = 0;
					continue;
				}
				goto IL_013F;
			case 6:
				goto IL_017F;
			case 7:
				goto IL_0250;
			case 8:
				text2 = A_2.GenerateRelationId();
				A_0.ᜠ.ᜂ(text2);
				num2 = 6;
				continue;
			case 9:
				if (A_1 != null)
				{
					num2 = 16;
					continue;
				}
				goto IL_01A9;
			case 10:
				goto IL_0100;
			case 11:
				A_1 = A_1.Substring(A_3.Length);
				num2 = 18;
				continue;
			case 12:
				if (A_1.Length == 0)
				{
					num2 = 10;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0199;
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
			case 13:
				text = RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\ue589\uea8b\ue88d憐\uf191\uf193튕\uf797蓮\ue99b\uf39d얟첡킣覥骧骩鲫颭龯삱톳\udab5\ud9b7캹햻톽꺿뇁곃꿅룇막\ue3cb맍뿏ꃑ뿓ꗕ냗뿙맛ꫝ", num);
				this.ᜀ((XlsWorksheet)A_0, A_1, A_4, A_5);
				num2 = 17;
				continue;
			case 14:
				if (A_1.StartsWith(A_3))
				{
					num2 = 11;
					continue;
				}
				goto IL_01BD;
			case 15:
				goto IL_013F;
			case 16:
				num2 = 12;
				continue;
			case 17:
				goto IL_013F;
			case 18:
				goto IL_01BD;
			case 19:
				if (A_0 is XlsWorksheet)
				{
					goto IL_0199;
				}
				num2 = 4;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 9;
			continue;
			IL_013F:
			num2 = 14;
			continue;
			IL_0199:
			num2 = 13;
			continue;
			IL_01BD:
			text2 = A_0.ᜠ.ᜌ();
			num2 = 1;
		}
		IL_0081:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⽉⥋㩍", num));
		IL_0100:
		goto IL_01A9;
		IL_017F:
		goto IL_027A;
		IL_01A9:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⽅㱇⽉⅋Mㅏ㽑ㅓ", num));
		IL_0250:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ♉ⵋ㩍㥏㵑㩓╕", num));
		IL_027A:
		sprᦨ sprᦨ = new sprᦨ(A_1, text);
		A_2[text2] = sprᦨ;
	}

	// Token: 0x060048E6 RID: 18662 RVA: 0x002C454C File Offset: 0x002C354C
	private void ᜀ(XlsWorksheet A_0, string A_1, Dictionary<int, int> A_2, Dictionary<XlsPivotCache, string> A_3)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				bool flag;
				string text;
				switch (num2)
				{
				case 1:
					num2 = 11;
					continue;
				case 2:
					goto IL_009C;
				case 3:
					goto IL_034F;
				case 4:
					if (A_1[0] != '/')
					{
						num2 = 22;
						continue;
					}
					goto IL_02CE;
				case 5:
					goto IL_01DE;
				case 6:
				{
					this.\u171A.ᜀ(A_1);
					spr\u2570 spr_u = this.\u171A.ᜁ(A_1, null, false, FileAttributes.Archive);
					A_0.ᜠ = new sprᡟ(this, spr_u);
					num2 = 3;
					continue;
				}
				case 7:
					num2 = 20;
					continue;
				case 8:
				{
					if (flag)
					{
						num2 = 6;
						continue;
					}
					spr\u2570 spr_u2 = A_0.ᜠ.ᜉ();
					num2 = 21;
					continue;
				}
				case 9:
					this.\u171A.ᜀ(A_1, null, false, FileAttributes.Archive);
					num2 = 13;
					continue;
				case 10:
					goto IL_02C9;
				case 11:
					if (A_1.Length == 0)
					{
						num2 = 10;
						continue;
					}
					text = A_1;
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 12:
					if (A_0.IsSaved)
					{
						num2 = 7;
						continue;
					}
					goto IL_00D0;
				case 13:
					goto IL_0244;
				case 14:
				{
					spr\u2570 spr_u2;
					if (spr_u2.ᜇ() != A_1)
					{
						num2 = 16;
						continue;
					}
					goto IL_0351;
				}
				case 15:
					goto IL_0244;
				case 16:
					goto IL_0215;
				case 17:
					if (this.\u171A.ᜆ(A_1) >= 0)
					{
						num2 = 9;
						continue;
					}
					for (;;)
					{
						this.\u171A.ᜁ(A_1, null, false, FileAttributes.Archive);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_01A4;
						}
					}
					IL_01A4:
					if (false)
					{
					}
					num2 = 15;
					continue;
				case 18:
					num2 = 14;
					continue;
				case 19:
					if (A_1 != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00FA;
				case 20:
					if (A_0.ᜠ != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_00D0;
				case 21:
				{
					spr\u2570 spr_u2;
					if (spr_u2 != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_0215;
				}
				case 22:
					text = '/' + A_1;
					num2 = 24;
					continue;
				case 23:
					goto IL_0267;
				case 24:
					goto IL_02CE;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 19;
				continue;
				IL_00D0:
				flag = A_0.ᜠ == null;
				num2 = 8;
				continue;
				IL_0215:
				num2 = 17;
				continue;
				IL_0244:
				A_0.ᜠ.ᜀ(this.\u171A.ᜃ(A_1));
				num2 = 23;
				continue;
				IL_02CE:
				this.\u171E[text] = RecordTableEnumerator.b("圵䠷䨹倻圽⌿⍁ぃ⽅❇⑉捋㡍㹏㙑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f影\u1b73ၵṷ፹ύ᭽\ue47f\ued81\ue783\uf385\ue587\uef89\ue28b揄뺏\ue191\ue493\ue495ﶗﮙ\uf89b\ued9d좟잡솣튥얧용芫\ud9ad\udfaf삱\udfb3억킷\udfb9\ud9bb쪽\uebbf뫁꧃\uaac5", num);
				num2 = 12;
			}
			IL_009C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷弹夻䨽", num));
			IL_00FA:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("張䰷弹儻瀽ℿ⽁⅃", num));
			IL_01DE:
			this.ᜀ(A_0, A_1);
			return;
			IL_0267:
			goto IL_0351;
			IL_02C9:
			goto IL_00FA;
			IL_034F:
			IL_0351:
			A_0.ᜠ.ᜀ(A_0, A_2, A_3);
			return;
		}
		}
	}

	// Token: 0x060048E7 RID: 18663 RVA: 0x002C48BC File Offset: 0x002C38BC
	private void ᜀ(XlsChart A_0, string A_1)
	{
		int num = 11;
		int num2 = 13;
		for (;;)
		{
			string text;
			bool flag;
			switch (num2)
			{
			case 0:
				goto IL_01B7;
			case 1:
				if (A_0.ᜠ != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_00DE;
			case 2:
				if (A_1[0] != '/')
				{
					num2 = 11;
					continue;
				}
				goto IL_01B7;
			case 3:
				if (A_0.IsSaved)
				{
					num2 = 7;
					continue;
				}
				goto IL_00DE;
			case 4:
				goto IL_00D9;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D9;
				default:
					goto IL_0097;
				}
				break;
			case 6:
			{
				this.\u171A.ᜀ(A_1);
				spr\u2570 spr_u = this.\u171A.ᜁ(A_1, null, false, FileAttributes.Archive);
				A_0.ᜠ = new sprᡟ(this, spr_u);
				num2 = 9;
				continue;
			}
			case 7:
				num2 = 1;
				continue;
			case 8:
				if (A_1.Length == 0)
				{
					num2 = 15;
					continue;
				}
				text = A_1;
				num2 = 2;
				continue;
			case 9:
				goto IL_0158;
			case 10:
				if (A_1 != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_01F7;
			case 11:
				if (true)
				{
				}
				text = '/' + A_1;
				num2 = 0;
				continue;
			case 12:
				if (flag)
				{
					num2 = 6;
					continue;
				}
				goto IL_020B;
			case 14:
				goto IL_0064;
			case 15:
				goto IL_01B5;
			}
			if (A_0 == null)
			{
				num2 = 14;
				continue;
			}
			num2 = 10;
			continue;
			IL_00D9:
			num2 = 8;
			continue;
			IL_00DE:
			flag = A_0.ᜠ == null;
			num2 = 12;
			continue;
			IL_01B7:
			this.\u171E[text] = RecordTableEnumerator.b("\u2040㍂㕄⭆⁈⡊ⱌ㭎㡐㱒㭔硖⽘㕚㥜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ偼ၾ\ue780\ue582\uec84\ue486\uec88\uef8a\ue28c\uec8e\ue490ﺒ\uf094練\ued98떚\uee9c\uef9e펠욢쒤쎦\udaa8쎪좬쪮얰\udeb2\ud9b4馶\udab8펺\udcbc춾뗀냂귄ꋆ곈뿊\ue6cc럎볐뿒", num);
			num2 = 3;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("≀⭂⑄㕆㵈", num));
		IL_0097:
		if (false)
		{
		}
		this.ᜀ(A_0, A_1);
		return;
		IL_0158:
		goto IL_020B;
		IL_01B5:
		IL_01F7:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡀㝂⁄⩆\u0748⩊⁌⩎", num));
		IL_020B:
		A_0.ᜠ.ᜂ(A_0);
	}

	// Token: 0x060048E8 RID: 18664 RVA: 0x002C4AE0 File Offset: 0x002C3AE0
	private void ᜀ(XlsWorksheetBase A_0, string A_1)
	{
		int num = 9;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				spr\u2570 spr_u;
				if (spr_u.ᜇ() != A_1)
				{
					num2 = 2;
					continue;
				}
				return;
			}
			case 1:
			{
				if (A_1.Length == 0)
				{
					num2 = 5;
					continue;
				}
				sprᡟ sprᡟ = A_0.ᜠ;
				num2 = 7;
				continue;
			}
			case 2:
			{
				if (true)
				{
				}
				spr\u2570 spr_u;
				this.\u171A.ᜀ(spr_u.ᜇ());
				spr_u.ᜀ(A_1);
				this.\u171A.ᜀ(spr_u);
				num2 = 10;
				continue;
			}
			case 3:
				num2 = 1;
				continue;
			case 4:
				goto IL_0091;
			case 5:
				goto IL_018D;
			case 7:
			{
				sprᡟ sprᡟ;
				if (sprᡟ == null)
				{
					num2 = 4;
					continue;
				}
				spr\u2570 spr_u = sprᡟ.ᜉ();
				num2 = 0;
				continue;
			}
			case 8:
				if (A_1 != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0158;
			case 9:
				goto IL_0050;
			case 10:
				goto IL_00EC;
			}
			if (A_0 == null)
			{
				num2 = 9;
			}
			else
			{
				num2 = 8;
			}
		}
		IL_0050:
		goto IL_0114;
		IL_0091:
		throw new ApplicationException(RecordTableEnumerator.b("簾\u2040ⵂ⭄⡆㵈歊㹌⩎⍐㩒㑔㭖じ⅚㡜罞በ\u0b62dɦᵨ䭪", num) + A_0.Name);
		IL_00EC:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0114:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾⥀♂⁄㍆", num));
		default:
			if (false)
			{
			}
			return;
		}
		IL_0158:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嘾㕀♂⡄\u0946⡈♊⡌", num));
		IL_018D:
		goto IL_0158;
	}

	// Token: 0x060048E9 RID: 18665 RVA: 0x002C4C7C File Offset: 0x002C3C7C
	private void ᜄ()
	{
		int num = 19;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_002C:
				string text;
				sprᦨ sprᦨ = this.ᜦ.ᜀ(RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue28c\ue98e\uf790朗\uf694\uf296\udd98\uf49aﺜ\uea9e철욢쮤펦蚨馪鶬龮螰鲲잴튶햸\udaba즼횾껀귂뛄꿆ꃈ믊뻌\ue0ce닐닒맔듖高돚볜뛞迠", num), out text);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B5;
					case 1:
					{
						string text2;
						sprវ.ᜀ(this.ᜠ, out text2);
						string text3 = text2 + sprᦨ.ᜂ();
						this.\u171A.ᜀ(text3);
						this.ᜟ.Remove(text);
						this.\u171E.Remove(text3);
						num2 = 0;
						continue;
					}
					case 2:
						if (sprᦨ != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00B7;
					}
					goto IL_002C;
				}
				IL_00B7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_00CD;
				}
				IL_00B5:
				goto IL_00B7;
			}
			IL_00CD:
			if (true)
			{
			}
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x060048EA RID: 18666 RVA: 0x002C4D64 File Offset: 0x002C3D64
	internal void ᜂ(string A_0, string A_1)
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
		this.ᜣ().Add(A_0, null);
		this.ᜦ.Remove(A_1);
	}

	// Token: 0x060048EB RID: 18667 RVA: 0x002C4DB8 File Offset: 0x002C3DB8
	internal string ᜀ(XlsExternWorkbook A_0)
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream();
		StreamWriter streamWriter = new StreamWriter(memoryStream);
		XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
		RelationsCollection relationsCollection = this.ᜍ().ᜅ(xmlWriter, A_0);
		xmlWriter.Flush();
		streamWriter.Flush();
		string text = this.ᜃ();
		this.\u171A.ᜀ(text, memoryStream, true, FileAttributes.Archive);
		this.ᜀ(text, relationsCollection);
		this.\u171E['/' + text] = RecordTableEnumerator.b("帾ㅀ㍂⥄⹆⩈⩊㥌♎㹐㵒穔⅖㝘㽚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78噺ቼ\u197e\ue780\uea82\ue684\ue286\ued88\ue48a\uee8c搜ﲐ\uf692ﮔ\ue396래\ue89a\ued9c\ued9e쒠슢솤풦솨캪좬\udbae\udcb0\udfb2鮴튶솸쾺\ud8bc춾꿀ꋂ꧄识ꃈꗊꛌ\ue4ce꧐뻒맔", num);
		return text;
	}

	// Token: 0x060048EC RID: 18668 RVA: 0x002C4E78 File Offset: 0x002C3E78
	private string ᜃ()
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ(ref this.\u1734, RecordTableEnumerator.b("㵄⭆晈⹊㕌㭎㑐⅒㭔㙖㕘\u175a㑜ㅞ\u0a60\u1062䩤ɦᅨὪ\u086cᵮὰቲᥴ㭶ၸᕺᙼ", num), RecordTableEnumerator.b("㵄⩆╈", num));
	}

	// Token: 0x060048ED RID: 18669 RVA: 0x002C4EE4 File Offset: 0x002C3EE4
	private string ᜀ(ref int A_0, string A_1, string A_2)
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = A_1 + RecordTableEnumerator.b("㩀獂㡄楆", num) + A_2;
		return this.ᜀ(ref A_0, text);
	}

	// Token: 0x060048EE RID: 18670 RVA: 0x002C4F48 File Offset: 0x002C3F48
	private string ᜀ(ref int A_0, string A_1)
	{
		string text;
		for (;;)
		{
			text = null;
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (this.\u171A.ᜆ(text) < 0)
					{
						num = 1;
						continue;
					}
					goto IL_0028;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0028;
					default:
						goto IL_007D;
					}
					break;
				case 2:
					goto IL_0028;
				}
				break;
				IL_0028:
				A_0++;
				text = string.Format(A_1, A_0);
				num = 0;
			}
		}
		IL_007D:
		if (false)
		{
		}
		return text;
	}

	// Token: 0x060048EF RID: 18671 RVA: 0x002C4FDC File Offset: 0x002C3FDC
	internal string \u1716()
	{
		int num = 13;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		int num2 = 0;
		return this.ᜀ(ref num2, RecordTableEnumerator.b("㭂⥄框㥈≊㭌⁎═ݒ㑔㕖㕘㹚⹜灞ᅠ\u0a62፤ࡦᵨ㽪౬൮ᵰᙲ\u0e74䝶Ѹ啺ռቾ\ued80", num));
	}

	// Token: 0x060048F0 RID: 18672 RVA: 0x002C5038 File Offset: 0x002C4038
	internal void ᜁ(XlsWorksheetBase A_0, string A_1)
	{
		int num = 6;
		int num2 = 7;
		int num3;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				if (num3 < 0)
				{
					goto IL_0081;
				}
				num2 = 8;
				continue;
			case 1:
				goto IL_0189;
			case 2:
				num2 = 5;
				continue;
			case 3:
				num2 = 10;
				continue;
			case 4:
				A_1 = UtilityMethods.ᜀ(A_1);
				num2 = 12;
				continue;
			case 5:
				if (A_1.Length == 0)
				{
					num2 = 1;
					continue;
				}
				num2 = 9;
				continue;
			case 6:
				if (A_1 != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0154;
			case 8:
				goto IL_0146;
			case 9:
				if (A_1[0] == '/')
				{
					num2 = 4;
					continue;
				}
				goto IL_0065;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0081;
				default:
					goto IL_00ED;
				}
				break;
			case 11:
				goto IL_0060;
			case 12:
				goto IL_0065;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 6;
			continue;
			IL_0065:
			num3 = this.\u171A.ᜆ(A_1);
			num2 = 0;
			continue;
			IL_0081:
			num2 = 3;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠻弽∿ᅁⱃ⍅ⵇ㹉", num));
		IL_00ED:
		if (false)
		{
		}
		spr\u2570 spr_u = this.\u171A.ᜁ(A_1, null, false, FileAttributes.Archive);
		goto IL_018B;
		IL_0146:
		spr_u = this.\u171A.ᜀ(num3);
		goto IL_018B;
		IL_0154:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("娻圽ⰿ❁\u0a43❅╇⽉", num));
		IL_0189:
		goto IL_0154;
		IL_018B:
		spr\u2570 spr_u2 = spr_u;
		A_0.DataHolder = new sprᡟ(this, spr_u2);
	}

	// Token: 0x060048F1 RID: 18673 RVA: 0x002C51E0 File Offset: 0x002C41E0
	internal string ᜀ(IListObject A_0)
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
		spr\u2458 spr_u = new spr\u2458();
		spr_u.ᜂ(xmlWriter, A_0);
		xmlWriter.Flush();
		memoryStream.Flush();
		string text = this.ᜂ();
		this.ᜡ()['/' + text] = RecordTableEnumerator.b("❅㡇㩉⁋❍㍏㍑⁓㽕㝗㑙獛⡝\u0e5f١䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f꾁\ueb83\ue085\uee87\ue389\uef8b\ueb8d\uf48f\ufd91\uf793\ue395\uf597ﾙ\uf29b\uea9d躟톡풣풥춧쮩좫\uddad\ud8afힱ톳습햷횹銻쪽ꆿꃁ\ua8c3ꏅ\ue3c7닉ꇋꋍ", num);
		this.\u171A.ᜀ(text, memoryStream, true, FileAttributes.Archive);
		return text;
	}

	// Token: 0x060048F2 RID: 18674 RVA: 0x002C5290 File Offset: 0x002C4290
	private string ᜂ()
	{
		int num = 8;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		int num2 = 0;
		return this.ᜀ(ref num2, RecordTableEnumerator.b("䘽ⰿ流ぃ❅⩇♉⥋㵍罏♑㕓㑕㑗㽙❛湝ᵟ䱡ᱣ\u0b65ѧ", num));
	}

	// Token: 0x060048F3 RID: 18675 RVA: 0x002C52EC File Offset: 0x002C42EC
	public string ᜉ(string A_0)
	{
		int num = 2;
		string text;
		for (;;)
		{
			switch (num)
			{
			case 0:
				A_0 = UtilityMethods.ᜀ(Path.GetExtension(A_0));
				text = this.\u171D[A_0];
				num = 1;
				continue;
			case 1:
				goto IL_005A;
			}
			goto IL_001C;
			IL_002C:
			num = 0;
			continue;
			IL_001C:
			if (!this.\u171E.TryGetValue(A_0, out text))
			{
				goto IL_002C;
			}
			IL_005A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002C;
			default:
				goto IL_0070;
			}
		}
		IL_0070:
		if (false)
		{
		}
		if (true)
		{
		}
		return text;
	}

	// Token: 0x060048F4 RID: 18676 RVA: 0x002C5384 File Offset: 0x002C4384
	public void ᜟ()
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
		this.\u171A = null;
		this.\u1739 = null;
		this.\u173E = null;
		this.ᜭ = null;
		this.ᜬ = null;
		this.ᜫ = null;
		GC.SuppressFinalize(this);
	}

	// Token: 0x060048F5 RID: 18677 RVA: 0x002C53F0 File Offset: 0x002C43F0
	public void ᜀ(string A_0, XlsWorkbook A_1, ExcelSaveType A_2)
	{
		int num = 19;
		if (A_1 != this.\u171B)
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
					goto IL_003C;
				}
			}
			IL_003C:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭈⑊≌\u244e", num));
		}
		this.ᜀ(A_0, A_2);
	}

	// Token: 0x060048F6 RID: 18678 RVA: 0x002C545C File Offset: 0x002C445C
	public void ᜀ(Stream A_0, XlsWorkbook A_1, ExcelSaveType A_2)
	{
		int num = 5;
		if (A_1 != this.\u171B)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("夺刼倾⩀", num));
		}
		this.ᜀ(A_0, A_2);
	}

	// Token: 0x060048F7 RID: 18679 RVA: 0x002C54C8 File Offset: 0x002C44C8
	internal sprវ ᜀ(XlsWorkbook A_0)
	{
		sprវ sprវ;
		for (;;)
		{
			sprវ = (sprវ)base.MemberwiseClone();
			sprវ.\u171B = A_0;
			sprវ.\u171C = null;
			sprវ.ᜤ = null;
			sprវ.ᜦ = this.ᜦ.ᜀ();
			sprវ.ᜟ = this.ᜟ.ᜀ();
			sprវ.\u1735 = sprἽ.ᜀ(this.\u1735);
			sprវ.ᜫ = sprἽ.ᜀ(this.ᜫ);
			sprវ.ᜬ = sprἽ.ᜀ(this.ᜬ);
			sprវ.ᜭ = sprἽ.ᜀ(this.ᜭ);
			sprវ.\u1739 = sprἽ.ᜀ(this.\u1739);
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.\u171D != null)
					{
						num = 2;
						continue;
					}
					goto IL_0114;
				case 1:
					goto IL_010F;
				case 2:
					sprវ.\u171D = new Dictionary<string, string>(this.\u171D);
					num = 5;
					continue;
				case 3:
					sprវ.\u171E = new Dictionary<string, string>(this.\u171E);
					num = 1;
					continue;
				case 4:
					if (this.\u171E != null)
					{
						num = 3;
						continue;
					}
					goto IL_01C7;
				case 5:
					goto IL_0114;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010F;
					default:
						goto IL_018C;
					}
					break;
				case 7:
					sprវ.ᜥ = new List<int>(this.ᜥ);
					num = 6;
					continue;
				case 8:
					sprវ.\u1738 = new Dictionary<string, object>(this.\u1738);
					num = 11;
					continue;
				case 9:
					if (this.\u1738 != null)
					{
						num = 8;
						continue;
					}
					goto IL_0137;
				case 10:
					if (this.ᜥ != null)
					{
						num = 7;
						continue;
					}
					goto IL_020B;
				case 11:
					if (true)
					{
					}
					goto IL_0137;
				}
				break;
				IL_0114:
				num = 4;
				continue;
				IL_0137:
				num = 0;
				continue;
				IL_01C7:
				num = 10;
				continue;
				IL_010F:
				goto IL_01C7;
			}
		}
		IL_018C:
		if (false)
		{
		}
		IL_020B:
		sprវ.\u1736 = this.ᜀ();
		sprវ.\u1737 = this.ᜁ();
		sprវ.\u171A = this.\u171A.ᜀ();
		return sprវ;
	}

	// Token: 0x060048F8 RID: 18680 RVA: 0x002C570C File Offset: 0x002C470C
	private List<Dictionary<string, string>> ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			List<Dictionary<string, string>> list;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_00E9;
				case 2:
					goto IL_00E9;
				case 3:
				{
					int num2;
					int count;
					if (num2 >= count)
					{
						num = 6;
						continue;
					}
					Dictionary<string, string> dictionary = this.\u1737[num2];
					list.Add(new Dictionary<string, string>(dictionary));
					num2++;
					num = 4;
					continue;
				}
				case 4:
					goto IL_0069;
				case 5:
				{
					int count = this.\u1737.Count;
					list = new List<Dictionary<string, string>>(count);
					int num2 = 0;
					num = 7;
					continue;
				}
				case 6:
					if (true)
					{
					}
					num = 2;
					continue;
				case 7:
					goto IL_0069;
				}
				if (this.\u1737 != null)
				{
					num = 5;
					continue;
				}
				list = null;
				goto IL_00B0;
				IL_0069:
				num = 3;
				continue;
				IL_00B0:
				num = 1;
				continue;
				IL_00E9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B0;
				default:
					goto IL_00FF;
				}
			}
			IL_00FF:
			if (false)
			{
			}
			return list;
		}
		}
	}

	// Token: 0x060048F9 RID: 18681 RVA: 0x002C5820 File Offset: 0x002C4820
	private List<spr\u21A7> ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			List<spr\u21A7> list;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					int count;
					if (num2 >= count)
					{
						num = 2;
						continue;
					}
					spr\u21A7 spr_u21A = this.\u1736[num2];
					list.Add(spr_u21A.ᜀ(this.\u171B));
					num2++;
					num = 7;
					continue;
				}
				case 1:
					goto IL_0069;
				case 2:
					num = 5;
					continue;
				case 4:
				{
					int count = this.\u1736.Count;
					list = new List<spr\u21A7>(count);
					int num2 = 0;
					num = 1;
					continue;
				}
				case 5:
					if (true)
					{
					}
					goto IL_00F2;
				case 6:
					goto IL_00F2;
				case 7:
					goto IL_0069;
				}
				if (this.\u1736 != null)
				{
					num = 4;
					continue;
				}
				list = null;
				goto IL_00B0;
				IL_0069:
				num = 0;
				continue;
				IL_00B0:
				num = 6;
				continue;
				IL_00F2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B0;
				default:
					goto IL_0108;
				}
			}
			IL_0108:
			if (false)
			{
			}
			return list;
		}
		}
	}

	// Token: 0x060048FA RID: 18682 RVA: 0x002C593C File Offset: 0x002C493C
	internal void ᜁ(string A_0, string A_1)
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
		this.\u173C.Add(A_0, A_1);
	}

	// Token: 0x040020E5 RID: 8421
	private const string ᜀ = "[Content_Types].xml";

	// Token: 0x040020E6 RID: 8422
	internal const string ᜁ = "_rels";

	// Token: 0x040020E7 RID: 8423
	internal const string ᜂ = ".rels";

	// Token: 0x040020E8 RID: 8424
	private const string ᜃ = "_rels/.rels";

	// Token: 0x040020E9 RID: 8425
	private const string ᜄ = "xml";

	// Token: 0x040020EA RID: 8426
	private const string ᜅ = "rels";

	// Token: 0x040020EB RID: 8427
	public const string ᜆ = "bin";

	// Token: 0x040020EC RID: 8428
	private const string ᜇ = "xl/workbook.xml";

	// Token: 0x040020ED RID: 8429
	private const string ᜈ = "/xl/sharedStrings.xml";

	// Token: 0x040020EE RID: 8430
	private const string ᜉ = "xl/styles.xml";

	// Token: 0x040020EF RID: 8431
	private const string ᜊ = "xl/theme/theme1.xml";

	// Token: 0x040020F0 RID: 8432
	private const string ᜋ = "xl/worksheets/sheet{0}.xml";

	// Token: 0x040020F1 RID: 8433
	private const string ᜌ = "xl/chartsheets/sheet{0}.xml";

	// Token: 0x040020F2 RID: 8434
	public const string ᜍ = "xl/media/image{0}.";

	// Token: 0x040020F3 RID: 8435
	public const string ᜎ = "docProps/app.xml";

	// Token: 0x040020F4 RID: 8436
	public const string ᜏ = "docProps/core.xml";

	// Token: 0x040020F5 RID: 8437
	public const string ᜐ = "docProps/custom.xml";

	// Token: 0x040020F6 RID: 8438
	private const string ᜑ = "rId{0}";

	// Token: 0x040020F7 RID: 8439
	public const string \u1712 = "xl/externalLinks/externalLink{0}.xml";

	// Token: 0x040020F8 RID: 8440
	private const string \u1713 = "xl/externalLinks/externalLink";

	// Token: 0x040020F9 RID: 8441
	public const string \u1714 = "xl/customProperty";

	// Token: 0x040020FA RID: 8442
	public const string \u1715 = "xl/pivotCache/pivotCacheDefinition{0}.xml";

	// Token: 0x040020FB RID: 8443
	public const string \u1716 = "xl/pivotCache/pivotCacheRecords{0}.xml";

	// Token: 0x040020FC RID: 8444
	public const string \u1717 = "xl/pivotTables/pivotTable{0}.xml";

	// Token: 0x040020FD RID: 8445
	private const string \u1718 = "xl/tables/table{0}.xml";

	// Token: 0x040020FE RID: 8446
	private Dictionary<string, MemoryStream> \u1719;

	// Token: 0x040020FF RID: 8447
	private spr\u249E \u171A;

	// Token: 0x04002100 RID: 8448
	private XlsWorkbook \u171B;

	// Token: 0x04002101 RID: 8449
	private spr\u2306 \u171C;

	// Token: 0x04002102 RID: 8450
	private IDictionary<string, string> \u171D;

	// Token: 0x04002103 RID: 8451
	private IDictionary<string, string> \u171E;

	// Token: 0x04002104 RID: 8452
	private RelationsCollection ᜟ;

	// Token: 0x04002105 RID: 8453
	private string ᜠ;

	// Token: 0x04002106 RID: 8454
	private string ᜡ;

	// Token: 0x04002107 RID: 8455
	private string ᜢ;

	// Token: 0x04002108 RID: 8456
	private string ᜣ;

	// Token: 0x04002109 RID: 8457
	private spr\u1B7A ᜤ;

	// Token: 0x0400210A RID: 8458
	private List<int> ᜥ;

	// Token: 0x0400210B RID: 8459
	private RelationsCollection ᜦ;

	// Token: 0x0400210C RID: 8460
	private string ᜧ;

	// Token: 0x0400210D RID: 8461
	private string ᜨ;

	// Token: 0x0400210E RID: 8462
	private string ᜩ;

	// Token: 0x0400210F RID: 8463
	private string ᜪ;

	// Token: 0x04002110 RID: 8464
	private Stream ᜫ;

	// Token: 0x04002111 RID: 8465
	private Stream ᜬ;

	// Token: 0x04002112 RID: 8466
	private Stream ᜭ;

	// Token: 0x04002113 RID: 8467
	private int ᜮ;

	// Token: 0x04002114 RID: 8468
	private int ᜯ;

	// Token: 0x04002115 RID: 8469
	private int ᜰ;

	// Token: 0x04002116 RID: 8470
	private int ᜱ;

	// Token: 0x04002117 RID: 8471
	private int \u1732;

	// Token: 0x04002118 RID: 8472
	private int \u1733;

	// Token: 0x04002119 RID: 8473
	private int \u1734;

	// Token: 0x0400211A RID: 8474
	private string[] \u1735;

	// Token: 0x0400211B RID: 8475
	private List<spr\u21A7> \u1736;

	// Token: 0x0400211C RID: 8476
	private List<Dictionary<string, string>> \u1737;

	// Token: 0x0400211D RID: 8477
	private Dictionary<string, object> \u1738;

	// Token: 0x0400211E RID: 8478
	private Stream \u1739;

	// Token: 0x0400211F RID: 8479
	private FileVersion \u173A;

	// Token: 0x04002120 RID: 8480
	private string \u173B;

	// Token: 0x04002121 RID: 8481
	private Dictionary<string, string> \u173C;

	// Token: 0x04002122 RID: 8482
	private ExcelVersion \u173D;

	// Token: 0x04002123 RID: 8483
	private Stream \u173E;
}
