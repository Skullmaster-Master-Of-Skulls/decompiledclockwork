using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Spire.CompoundFile.Doc;
using Spire.Doc.Convertors.Sgml;

// Token: 0x020001FD RID: 509
internal class spr\u2057
{
	// Token: 0x0600163E RID: 5694 RVA: 0x0016705C File Offset: 0x0016605C
	public spr\u2057(string A_0, XmlNameTable A_1)
	{
		this.ᜁ = A_0;
		this.ᜂ = new Dictionary<string, spr\u1D66>();
		this.ᜃ = new Dictionary<string, spr\u251B>();
		this.ᜄ = new Dictionary<string, spr\u251B>();
		this.ᜅ = new StringBuilder();
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x001670A4 File Offset: 0x001660A4
	public string ᜌ()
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

	// Token: 0x06001640 RID: 5696 RVA: 0x001670E8 File Offset: 0x001660E8
	public XmlNameTable ᜋ()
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
		return null;
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x00167124 File Offset: 0x00166124
	public static spr\u2057 ᜀ(Uri A_0, string A_1, string A_2, string A_3, string A_4, string A_5, XmlNameTable A_6)
	{
		spr\u2057 spr_u;
		for (;;)
		{
			spr_u = new spr\u2057(A_1, A_6);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00D3;
				case 1:
					if (!string.IsNullOrEmpty(A_3))
					{
						num = 5;
						continue;
					}
					goto IL_00D3;
				case 2:
					goto IL_006E;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D3;
					default:
						if (false)
						{
						}
						goto IL_0046;
					}
					break;
				case 4:
					if (!string.IsNullOrEmpty(A_4))
					{
						num = 2;
						continue;
					}
					goto IL_0046;
				case 5:
					spr_u.ᜀ(A_0, new spr\u251B(spr_u.ᜌ(), A_2, A_3, A_5));
					num = 0;
					continue;
				}
				break;
				IL_006E:
				spr_u.ᜀ(A_0, new spr\u251B(A_1, A_4));
				num = 3;
				continue;
				try
				{
					IL_0046:
					spr_u.ᜈ();
					return spr_u;
				}
				catch (ApplicationException ex)
				{
					throw new spr\u1FA8(ex.Message + spr_u.ᜆ.ᜇ());
				}
				goto IL_006E;
				IL_00D3:
				if (true)
				{
				}
				num = 4;
			}
		}
		return spr_u;
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x00167244 File Offset: 0x00166244
	public static spr\u2057 ᜀ(Uri A_0, string A_1, TextReader A_2, string A_3, string A_4, XmlNameTable A_5)
	{
		spr\u2057 spr_u;
		for (;;)
		{
			spr_u = new spr\u2057(A_1, A_5);
			spr_u.ᜀ(A_0, new spr\u251B(spr_u.ᜌ(), A_0, A_2, A_4));
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0098;
				case 1:
					if (string.IsNullOrEmpty(A_3))
					{
						goto IL_0073;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B9;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					goto IL_00B9;
				}
				break;
				IL_0098:
				spr_u.ᜀ(A_0, new spr\u251B(A_1, A_3));
				if (true)
				{
				}
				num = 2;
				continue;
				try
				{
					IL_0073:
					spr_u.ᜈ();
					return spr_u;
				}
				catch (ApplicationException ex)
				{
					throw new spr\u1FA8(ex.Message + spr_u.ᜆ.ᜇ());
				}
				goto IL_0098;
				IL_00B9:
				goto IL_0073;
			}
		}
		return spr_u;
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x00167320 File Offset: 0x00166320
	public spr\u251B ᜄ(string A_0)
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
		spr\u251B spr_u251B;
		this.ᜄ.TryGetValue(A_0, out spr_u251B);
		return spr_u251B;
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x0016736C File Offset: 0x0016636C
	public spr\u1D66 ᜃ(string A_0)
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
		spr\u1D66 spr_u1D;
		this.ᜂ.TryGetValue(A_0.ToUpperInvariant(), out spr_u1D);
		return spr_u1D;
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x001673BC File Offset: 0x001663BC
	private void ᜀ(Uri A_0, spr\u251B A_1)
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
		A_1.ᜀ(this.ᜆ, A_0);
		this.ᜆ = A_1;
		this.ᜆ.ᜂ();
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x00167418 File Offset: 0x00166418
	private void ᜉ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜆ.ᜃ();
				num = 4;
				continue;
			case 2:
				goto IL_0096;
			case 3:
				IL_007E:
				if (this.ᜆ.ᜑ() != null)
				{
					num = 2;
					continue;
				}
				goto IL_00B0;
			case 4:
				goto IL_0048;
			}
			if (this.ᜆ != null)
			{
				num = 1;
				continue;
			}
			IL_0048:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007E;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num = 3;
				break;
			}
		}
		IL_0096:
		this.ᜆ = this.ᜆ.ᜑ();
		return;
		IL_00B0:
		this.ᜆ = null;
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x001674DC File Offset: 0x001664DC
	private void ᜈ()
	{
		int num = 17;
		switch (0)
		{
		default:
			for (;;)
			{
				char c = this.ᜆ.ᜎ();
				int num2 = 7;
				for (;;)
				{
					char c2;
					switch (num2)
					{
					case 0:
						num2 = 14;
						continue;
					case 1:
						this.ᜉ();
						num2 = 17;
						continue;
					case 2:
					{
						if (c2 != '%')
						{
							num2 = 12;
							continue;
						}
						spr\u251B spr_u251B = this.ᜁ(ClipboardData.b("坶瑸煺瑼", num));
						num2 = 11;
						continue;
					}
					case 3:
						num2 = 13;
						continue;
					case 4:
						goto IL_0263;
					case 5:
						num2 = 6;
						continue;
					case 6:
						switch (c2)
						{
						case '\t':
						case '\n':
						case '\r':
							goto IL_02D5;
						case '\v':
						case '\f':
							goto IL_0216;
						default:
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 7:
						goto IL_0263;
					case 8:
						return;
					case 9:
						if (c2 == '\uffff')
						{
							goto IL_02C3;
						}
						goto IL_0216;
					case 10:
						goto IL_0263;
					case 11:
						try
						{
							spr\u251B spr_u251B;
							this.ᜀ(this.ᜆ.ᜁ(), spr_u251B);
							goto IL_014B;
						}
						catch (Exception ex)
						{
							Console.WriteLine(ex.Message + this.ᜆ.ᜇ());
							goto IL_014B;
						}
						goto IL_0216;
						IL_014B:
						c = this.ᜆ.ᜎ();
						num2 = 10;
						continue;
					case 12:
						num2 = 15;
						continue;
					case 13:
						if (c2 != ' ')
						{
							num2 = 0;
							continue;
						}
						goto IL_02D5;
					case 14:
						goto IL_0216;
					case 15:
						if (c2 != '<')
						{
							num2 = 19;
							continue;
						}
						this.ᜇ();
						c = this.ᜆ.ᜂ();
						num2 = 16;
						continue;
					case 16:
						goto IL_0263;
					case 17:
						if (this.ᜆ == null)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02C3;
							}
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						c = this.ᜆ.ᜎ();
						num2 = 18;
						continue;
					case 18:
						goto IL_0263;
					case 19:
						num2 = 9;
						continue;
					case 20:
						goto IL_0263;
					case 21:
						if (c2 <= ' ')
						{
							num2 = 5;
							continue;
						}
						num2 = 2;
						continue;
					}
					break;
					IL_0216:
					this.ᜆ.ᜀ(ClipboardData.b("≶\u1778Ṻռ\u0f7e\ue480\ue082\uf184\ue286\ued88ꮊ\uee8c\ue78e\uf090\ue192\uf494\uf496\ued98ﺚ\uef9c뾞蚠\ud8a2閤\udaa6躨", num), c);
					num2 = 20;
					continue;
					IL_0263:
					c2 = c;
					num2 = 21;
					continue;
					IL_02C3:
					num2 = 1;
					continue;
					IL_02D5:
					c = this.ᜆ.ᜂ();
					num2 = 4;
				}
			}
			return;
		}
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x001677EC File Offset: 0x001667EC
	private void ᜇ()
	{
		int num = 15;
		string text2;
		for (;;)
		{
			char c = this.ᜆ.ᜂ();
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text;
					if ((text = text2) != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0298;
				}
				case 1:
				{
					string text;
					if (!(text == ClipboardData.b("ぴ㭶㱸㙺㡼ㅾ햀", num)))
					{
						num2 = 15;
						continue;
					}
					goto IL_01C5;
				}
				case 2:
					num2 = 10;
					continue;
				case 3:
					goto IL_0252;
				case 4:
					goto IL_01E1;
				case 5:
					if (c != '-')
					{
						num2 = 14;
						continue;
					}
					goto IL_01E6;
				case 6:
					c = this.ᜆ.ᜂ();
					num2 = 5;
					continue;
				case 7:
					if (c != '!')
					{
						num2 = 12;
						continue;
					}
					c = this.ᜆ.ᜂ();
					num2 = 9;
					continue;
				case 8:
					if (c == '[')
					{
						num2 = 3;
						continue;
					}
					text2 = this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("啴究獸牺", num), true);
					num2 = 0;
					continue;
				case 9:
					if (c == '-')
					{
						num2 = 6;
						continue;
					}
					num2 = 8;
					continue;
				case 10:
				{
					string text;
					if (!(text == ClipboardData.b("ぴ㥶\u2d78㉺⥼♾", num)))
					{
						num2 = 17;
						continue;
					}
					goto IL_012C;
				}
				case 11:
					goto IL_01C3;
				case 12:
					goto IL_007D;
				case 13:
				{
					string text;
					if (!(text == ClipboardData.b("㑴⍶\u2d78㝺㑼Ȿ햀", num)))
					{
						num2 = 16;
						continue;
					}
					goto IL_0190;
				}
				case 14:
					this.ᜆ.ᜀ(ClipboardData.b("ぴ\u0f76ॸṺṼ\u0b7e\ue880\ued82\ue284Ꞇ\uea88\ue48a\ue08c\ue28e\uf490ﶒ\ue194랖뺘Ꞛ벜늞負蒢薤얦\udca8\udfaa趬즮\udeb0욲\udbb4펶馸삺趼슾", num), c);
					goto IL_01B8;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01B8;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				case 16:
					num2 = 4;
					continue;
				case 17:
					num2 = 1;
					continue;
				}
				break;
				IL_01B8:
				num2 = 11;
			}
		}
		IL_007D:
		if (true)
		{
		}
		this.ᜆ.ᜁ(ClipboardData.b("㍴ᡶ౸ᕺ\u197c彾Ꚁ\uf882떄惘꺈\ua78a권\ued8e\ue490\ue792떔\uf296\ue198\ueb9a\uf89cﲞ좠춢스螦춨캪캬쎮킰솲풴쎶킸풺펼龾닀럂꓄뗆뷈ꋊꏌ꣎\uf1d0ꓒ볔ꏖ뇘ﯚ\ufadc\ue3de샠쓢", num));
		return;
		IL_012C:
		this.ᜂ();
		return;
		IL_0190:
		this.ᜀ();
		return;
		IL_01C3:
		goto IL_01E6;
		IL_01C5:
		this.ᜁ();
		return;
		IL_01E1:
		goto IL_0298;
		IL_01E6:
		this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("㙴ᡶᑸᙺ\u187cᅾ\uf580", num), ClipboardData.b("塴婶䝸", num));
		return;
		IL_0252:
		this.ᜅ();
		return;
		IL_0298:
		this.ᜆ.ᜀ(ClipboardData.b("㱴\u1976\u0f78\u1a7aᅼᙾ\ue580ꎂ\ue184\ue286\uea88\ue78a\uec8cﶎ\uf090\ue792ﲔ\uf896\uf798뮚몜ꎞ肠\ud8a2閤\udaa6躨薪趬辮\uf4b0쮲어튶\udab8쾺풼톾ꛀ\ue3c2\ue2c4苆蟈鿊蓌鯎裐\uf4d2倫\uf7d6ﻘ黚釜髞고ꛢ\uabe4돦컨쯪苬鷮퇰퓲듴ꏶ그럺듼곾唀␂⬄", num), text2);
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x00167AAC File Offset: 0x00166AAC
	private char ᜆ()
	{
		char c;
		for (;;)
		{
			c = this.ᜆ.ᜎ();
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0079;
				case 1:
					goto IL_0036;
				case 2:
					if (c != '-')
					{
						num = 3;
						continue;
					}
					c = this.ᜀ(true);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0079;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 3:
					return c;
				}
				break;
				IL_0036:
				num = 2;
				continue;
				IL_0079:
				goto IL_0036;
			}
		}
		return c;
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x00167B40 File Offset: 0x00166B40
	private char ᜀ(bool A_0)
	{
		int num = 1;
		for (;;)
		{
			char c = this.ᜆ.ᜂ();
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (c != '-')
					{
						num2 = 1;
						continue;
					}
					goto IL_00AE;
				case 1:
					this.ᜆ.ᜀ(ClipboardData.b("≦ᅨ᭪\u086c౮հ\u1a72᭴ၶ奸\u187aቼቾ\uec80\ue682\ueb84\uf386ꦈ\uef8a\ue88c\ue38e\uf890ﺒﲔ\ue396ﲘ\ue99a붜뢞負躢芤螦쮨\udeaa\ud9ac辮ힰ\udcb2살\ud9b6\uddb8鮺욼达변", num), c);
					num2 = 2;
					continue;
				case 2:
					goto IL_008F;
				case 3:
					goto IL_0091;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0091;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (A_0)
						{
							num2 = 3;
							continue;
						}
						goto IL_00AE;
					}
					break;
				}
				break;
				IL_0091:
				num2 = 0;
			}
		}
		IL_008F:
		IL_00AE:
		this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("⩦ࡨᥪ٬\u1a6eŰ卲㙴ᡶᑸᙺ\u187cᅾ\uf580", num), ClipboardData.b("䩦䑨", num));
		return this.ᜆ.ᜌ();
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x00167C40 File Offset: 0x00166C40
	private void ᜅ()
	{
		int num = 10;
		string text;
		for (;;)
		{
			this.ᜆ.ᜂ();
			text = this.ᜂ(ClipboardData.b("⭯", num));
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007B;
				case 1:
					if (true)
					{
					}
					if (string.Equals(text, ClipboardData.b("㥯㱱㝳㩵\u2d77㹹㥻", num), StringComparison.OrdinalIgnoreCase))
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CF;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 2:
					goto IL_00CD;
				case 3:
					if (string.Equals(text, ClipboardData.b("㥯㕱㩳㥵⩷㽹", num), StringComparison.OrdinalIgnoreCase))
					{
						num2 = 2;
						continue;
					}
					goto IL_00D6;
				}
				break;
			}
		}
		IL_007B:
		goto IL_00CF;
		IL_00CD:
		this.ᜃ();
		return;
		IL_00CF:
		this.ᜄ();
		return;
		IL_00D6:
		this.ᜆ.ᜀ(ClipboardData.b("╯ᱱݳ\u0375ࡷ\u0a79፻౽\uf47f\ue781\ue083ꚅ\ue587\ueb89ﺋ\ue58d\uf58f\uf691뒓\ue595ﶗ蓮\ue89b\uf79d쾟첡蒣튥톧\udaa9즫躭鞯즱蒳쮵龷", num), text);
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x00167D40 File Offset: 0x00166D40
	private void ᜄ()
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new NotImplementedException(ClipboardData.b("\u2e66ݨࡪŬ\u1a6eᕰᙲ啴⑶ᱸ\u187aॼᙾ\uee80\ued82", num));
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x00167D98 File Offset: 0x00166D98
	private void ᜃ()
	{
		int num = 7;
		for (;;)
		{
			char c = this.ᜆ.ᜌ();
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0031;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0031;
					default:
						if (false)
						{
						}
						this.ᜆ.ᜀ(ClipboardData.b("⡬ᝮŰᙲᙴͶၸᕺ\u1a7c彾Ꚁ\ud882ꊄꞆ\ueb88ﺊ歷꾎\uf790ﲒ\ue094練ﶘ뮚\ue69c꾞\udca0", num), c);
						num2 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_0093;
				}
				break;
				IL_0031:
				if (c == '[')
				{
					goto IL_0095;
				}
				num2 = 1;
			}
		}
		IL_0093:
		IL_0095:
		this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("\u2e6cnὰ\u1772ᱴͶၸᑺ፼Ṿ\ued80ꎂ횄\ue286\uea88ﾊ\ue48c\ue08eﾐ", num), ClipboardData.b("ぬ㉮佰", num));
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x00167E68 File Offset: 0x00166E68
	private string ᜂ(string A_0)
	{
		int num = 5;
		spr\u251B spr_u251B;
		for (;;)
		{
			char c = this.ᜆ.ᜌ();
			int num2 = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					spr_u251B = this.ᜁ(A_0);
					c = this.ᜆ.ᜎ();
					goto IL_009C;
				case 1:
					goto IL_00BA;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009C;
					default:
						if (false)
						{
						}
						if (c == '%')
						{
							num2 = 0;
							continue;
						}
						goto IL_00BC;
					}
					break;
				case 3:
					if (!spr_u251B.ᜄ())
					{
						num2 = 1;
						continue;
					}
					goto IL_0068;
				}
				break;
				IL_009C:
				num2 = 3;
			}
		}
		IL_0068:
		return spr_u251B.\u1713().Trim();
		IL_00BA:
		throw new NotSupportedException(ClipboardData.b("\u2e6aᕬ\u1b6eᑰŲ᭴ᙶᕸ孺ർṾ\uf380\ue282\ue884\ue286ﶈ\uee8aﾌ꾎\uf490ﶒ\ue194ﺖ\ued98\ue29a붜\ued9e쒠킢쪤쮦\udca8\udfaa쒬삮\udfb0", num));
		IL_00BC:
		return this.ᜆ.ᜀ(this.ᜅ, A_0, true);
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x00167F50 File Offset: 0x00166F50
	private spr\u251B ᜁ(string A_0)
	{
		int num = 3;
		string text;
		for (;;)
		{
			this.ᜆ.ᜂ();
			text = this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("剨", num) + A_0, false);
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B6;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0058;
					default:
						if (false)
						{
						}
						this.ᜆ.ᜂ();
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_0058;
				}
				break;
				IL_0058:
				if (this.ᜆ.ᜎ() != ';')
				{
					goto IL_00B8;
				}
				num2 = 1;
			}
		}
		IL_00B6:
		IL_00B8:
		return this.ᜀ(text);
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x00168020 File Offset: 0x00167020
	private spr\u251B ᜀ(string A_0)
	{
		int num = 7;
		spr\u251B spr_u251B;
		for (;;)
		{
			spr_u251B = null;
			this.ᜃ.TryGetValue(A_0, out spr_u251B);
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return spr_u251B;
				case 1:
					goto IL_0036;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					default:
						if (false)
						{
						}
						this.ᜆ.ᜀ(ClipboardData.b("㽬੮ᝰᙲݴቶ\u1778\u187a\u187c彾\uf580\uec82ꖄ\uf286\ue788\uef8a\ue88c\ue98e\uf890ﶒ\uf094\uf396릘\ueb9aﲜ\ued9e삠캢삤펦첨\ud9aa趬쪮\udfb0잲\udcb4쎶삸鮺骼쒾\uf1c0뻂\ue2c4", num), A_0);
						num2 = 0;
						continue;
					}
					break;
				}
				break;
				IL_0036:
				if (true)
				{
				}
				if (spr_u251B != null)
				{
					return spr_u251B;
				}
				num2 = 2;
			}
		}
		return spr_u251B;
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x001680C8 File Offset: 0x001670C8
	public Dictionary<string, spr\u251B> ᜊ()
	{
		Dictionary<string, spr\u251B> dictionary = new Dictionary<string, spr\u251B>();
		using (Dictionary<string, spr\u251B>.ValueCollection.Enumerator enumerator = this.ᜄ.Values.GetEnumerator())
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 1:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					spr\u251B spr_u251B = enumerator.Current;
					dictionary[spr_u251B.\u1713()] = spr_u251B;
					num = 0;
					continue;
				}
				case 3:
					goto IL_009D;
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
						break;
					}
					num = 3;
					continue;
				}
				IL_005E:
				num = 1;
				continue;
				goto IL_005E;
			}
			IL_009D:;
		}
		if (true)
		{
		}
		return dictionary;
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x001681A8 File Offset: 0x001671A8
	private void ᜂ()
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			spr\u251B spr_u251B;
			for (;;)
			{
				char c = this.ᜆ.ᜌ();
				bool flag = c == '%';
				int num2 = 12;
				for (;;)
				{
					string text3;
					string text5;
					switch (num2)
					{
					case 0:
						c = this.ᜆ();
						num2 = 34;
						continue;
					case 1:
						this.ᜆ.ᜀ(ClipboardData.b("㝱\u0c73ٵᵷ\u1979ࡻ\u177d\uee7f\ue581ꒃ\uf585\uf187黎\uf88b\ueb8dﶏ늑ﶓ\uf295ﶗ\uf499\ue89b\uf79d욟쮡솣풥袧용얫\udaad햯삱햳\udab5颷\ud8b9즻쪽\ue0bf꓁ꯃ독ꛇ껉\ueccb\ue9cdꯏ\ue2d1꧓\uf1d5", num), c);
						num2 = 29;
						continue;
					case 2:
						this.ᜆ.ᜂ();
						c = this.ᜆ.ᜌ();
						num2 = 31;
						continue;
					case 3:
						c = this.ᜆ.ᜌ();
						num2 = 30;
						continue;
					case 4:
					{
						string text;
						this.ᜆ.ᜀ(ClipboardData.b("㭱\u1a73u\u1977ᙹᕻ\u1a7dꁿ\ue781ﲃ\uf285\ued87\uf889\ue28b\uef8dﲏ늑ﶓ\uf295ﶗ\uf499\ue89b\uf79d욟쮡솣풥袧趩\ud7ab麭춯閱骳隵颷ﾹ쒻캽ꖿꇁ귃\ua8c5꿇\ueac9\uebcb黍藏郑飓鿕鯗\ufdd9ﳛ뇝鋟싡쏣뗥뇧맩룫\uabed뷯헱\udaf3", num), text);
						num2 = 37;
						continue;
					}
					case 5:
					{
						c = this.ᜆ.ᜌ();
						string text2 = this.ᜆ.ᜀ(this.ᜅ, c);
						spr_u251B = new spr\u251B(text3, text2);
						string text4;
						spr_u251B.ᜂ(text4);
						num2 = 9;
						continue;
					}
					case 6:
						goto IL_011F;
					case 7:
					{
						string text;
						if (!string.Equals(text, ClipboardData.b("ⅱ\u2d73╵ⱷ㽹ㅻ", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 4;
							continue;
						}
						goto IL_011F;
					}
					case 8:
						if (c != '"')
						{
							num2 = 20;
							continue;
						}
						goto IL_036B;
					case 9:
						goto IL_0536;
					case 10:
						if (flag)
						{
							num2 = 17;
							continue;
						}
						goto IL_058C;
					case 11:
					{
						if (c == '\'')
						{
							num2 = 33;
							continue;
						}
						text5 = null;
						string text = null;
						string text4 = this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("剱祳籵煷", num), true);
						num2 = 23;
						continue;
					}
					case 12:
						if (flag)
						{
							goto IL_00E3;
						}
						goto IL_04E2;
					case 13:
						goto IL_0218;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E3;
						default:
							if (false)
							{
							}
							goto IL_011F;
						}
						break;
					case 15:
						goto IL_03E6;
					case 16:
						if (c == '-')
						{
							num2 = 0;
							continue;
						}
						goto IL_02A3;
					case 17:
						goto IL_0236;
					case 18:
						if (c == '\'')
						{
							num2 = 35;
							continue;
						}
						num2 = 24;
						continue;
					case 19:
						if (c != '"')
						{
							if (true)
							{
							}
							num2 = 21;
							continue;
						}
						goto IL_048C;
					case 20:
						num2 = 11;
						continue;
					case 21:
						num2 = 18;
						continue;
					case 22:
						goto IL_0536;
					case 23:
					{
						string text4;
						if (spr\u251B.ᜀ(text4))
						{
							num2 = 5;
							continue;
						}
						string text = text4;
						num2 = 25;
						continue;
					}
					case 24:
						if (c != '>')
						{
							num2 = 1;
							continue;
						}
						goto IL_03E6;
					case 25:
					{
						string text;
						if (string.Equals(text, ClipboardData.b("≱ⅳ㑵㑷㍹㽻", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 3;
							continue;
						}
						num2 = 7;
						continue;
					}
					case 26:
						num2 = 36;
						continue;
					case 27:
						goto IL_02DB;
					case 28:
						goto IL_0536;
					case 29:
						goto IL_03E6;
					case 30:
						if (c != '"')
						{
							num2 = 26;
							continue;
						}
						goto IL_02DB;
					case 31:
						goto IL_04E2;
					case 32:
						if (c != '>')
						{
							num2 = 38;
							continue;
						}
						goto IL_0218;
					case 33:
						goto IL_036B;
					case 34:
						goto IL_02A3;
					case 35:
						goto IL_048C;
					case 36:
						if (c == '\'')
						{
							num2 = 27;
							continue;
						}
						this.ᜆ.ᜀ(ClipboardData.b("㝱\u0c73ٵᵷ\u1979ࡻ\u177d\uee7f\ue581ꒃ\uf685ﶇ\ue889\ue08b\ue78d\uf38f늑ﶓ\uf295ﶗ\uf499\ue89b\uf79d욟쮡솣풥袧용얫\udaad햯삱햳\udab5颷\ud8b9즻쪽\ue0bf꓁ꯃ독ꛇ껉\ueccb\ue9cdꯏ\ue2d1꧓\uf1d5", num), c);
						num2 = 14;
						continue;
					case 37:
						goto IL_011F;
					case 38:
						this.ᜆ.ᜀ(ClipboardData.b("㝱\u0c73ٵᵷ\u1979ࡻ\u177d\uee7f\ue581ꒃ\ue385\ue687\uee89겋\ue18d\uf68f늑\uf193\uf895\uec97\uf399\ue89b\ue79d肟욡솣얥쒧쮩\udeab쾭쒯\udbb1\udbb3\ud8b5颷鶹芻馽\ue0bfꃁ뇃닅\ue8c7곉ꏋ믍뻏뛑\uf4d3\uf1d5ꏗ\uead9ꇛ利", num), c);
						num2 = 13;
						continue;
					}
					break;
					IL_00E3:
					num2 = 2;
					continue;
					IL_011F:
					string text6 = null;
					c = this.ᜆ.ᜌ();
					num2 = 19;
					continue;
					IL_0218:
					num2 = 10;
					continue;
					IL_02A3:
					num2 = 32;
					continue;
					IL_02DB:
					text5 = this.ᜆ.ᜀ(this.ᜅ, c);
					num2 = 6;
					continue;
					IL_036B:
					string text7 = this.ᜆ.ᜀ(this.ᜅ, c);
					spr_u251B = new spr\u251B(text3, text7);
					num2 = 28;
					continue;
					IL_03E6:
					spr_u251B = new spr\u251B(text3, text5, text6, this.ᜆ.ᜊ());
					num2 = 22;
					continue;
					IL_048C:
					text6 = this.ᜆ.ᜀ(this.ᜅ, c);
					num2 = 15;
					continue;
					IL_04E2:
					text3 = this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("剱祳籵煷", num), true);
					c = this.ᜆ.ᜌ();
					spr_u251B = null;
					num2 = 8;
					continue;
					IL_0536:
					c = this.ᜆ.ᜌ();
					num2 = 16;
				}
			}
			IL_0236:
			this.ᜃ.Add(spr_u251B.\u1712(), spr_u251B);
			return;
			IL_058C:
			this.ᜄ.Add(spr_u251B.\u1712(), spr_u251B);
			return;
		}
		}
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x00168754 File Offset: 0x00167754
	private void ᜁ()
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				char c = this.ᜆ.ᜌ();
				string[] array = this.ᜀ(c, true);
				c = char.ToUpperInvariant(this.ᜆ.ᜌ());
				bool flag = false;
				bool flag2 = false;
				int num2 = 10;
				for (;;)
				{
					string[] array2;
					int num3;
					string[] array3;
					sprᠭ sprᠭ;
					string[] array4;
					switch (num2)
					{
					case 0:
						goto IL_012B;
					case 1:
						num2 = 33;
						continue;
					case 2:
						if (c == '-')
						{
							num2 = 18;
							continue;
						}
						this.ᜆ.ᜀ(ClipboardData.b("㩲᭴Ŷᡸ\u177aᑼ᭾ꆀ\uf082ﲄ\ue986ﶈ\uea8a\uf58c꾎\uf090\ue792떔낖\ue298ꮚ\ue09c뢞", num), c);
						num2 = 22;
						continue;
					case 3:
						goto IL_02AD;
					case 4:
						if (c == '-')
						{
							num2 = 8;
							continue;
						}
						goto IL_012B;
					case 5:
						if (c != '(')
						{
							num2 = 35;
							continue;
						}
						goto IL_01E9;
					case 6:
						return;
					case 7:
						if (c == '-')
						{
							num2 = 11;
							continue;
						}
						goto IL_0387;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03DC;
						default:
							if (false)
							{
							}
							c = this.ᜆ();
							num2 = 0;
							continue;
						}
						break;
					case 9:
						if (c != 'O')
						{
							num2 = 30;
							continue;
						}
						goto IL_0313;
					case 10:
						if (c != 'O')
						{
							num2 = 1;
							continue;
						}
						goto IL_047B;
					case 11:
						c = this.ᜆ();
						num2 = 26;
						continue;
					case 12:
						goto IL_03DC;
					case 13:
						goto IL_047B;
					case 14:
						goto IL_0299;
					case 15:
						goto IL_0409;
					case 16:
						if (c != '>')
						{
							num2 = 23;
							continue;
						}
						goto IL_0299;
					case 17:
						if (c == '(')
						{
							num2 = 19;
							continue;
						}
						num2 = 2;
						continue;
					case 18:
						c = this.ᜀ(false);
						num2 = 15;
						continue;
					case 19:
						array2 = this.ᜀ(c, true);
						c = this.ᜆ.ᜌ();
						num2 = 24;
						continue;
					case 20:
						if (c == '+')
						{
							num2 = 27;
							continue;
						}
						goto IL_0106;
					case 21:
						goto IL_02AD;
					case 22:
						goto IL_0409;
					case 23:
						this.ᜆ.ᜀ(ClipboardData.b("㙲൴ݶᱸ\u187aॼᙾ\uef80\ue482ꖄ\ue286\ue788\uef8a권\ue08e\uf790뎒킔\udb96\udc98횚\ud89c톞\uf5a0莢솤슦쪨잪첬\uddae킰잲\udcb4\ud8b6ힸ鮺骼膾\ue6c0\ue3c2Ꞔ닆뷈\uebcaꯌꃎꓐ뷒뇔\uf7d6ﻘꃚ\ueddcꋞ웠", num), c);
						num2 = 14;
						continue;
					case 24:
						if (true)
						{
						}
						goto IL_0409;
					case 25:
						if (c == '-')
						{
							num2 = 31;
							continue;
						}
						goto IL_014D;
					case 26:
						goto IL_0387;
					case 27:
						c = this.ᜆ.ᜂ();
						num2 = 5;
						continue;
					case 28:
						goto IL_014D;
					case 29:
					{
						if (num3 >= array3.Length)
						{
							num2 = 6;
							continue;
						}
						string text = array3[num3];
						string text2 = text.ToUpperInvariant();
						this.ᜂ.Add(text2, new spr\u1D66(text2, flag, flag2, sprᠭ, array4, array2));
						num3++;
						num2 = 3;
						continue;
					}
					case 30:
						num2 = 25;
						continue;
					case 31:
						goto IL_0313;
					case 32:
						c = this.ᜆ.ᜂ();
						num2 = 17;
						continue;
					case 33:
						if (c == '-')
						{
							num2 = 13;
							continue;
						}
						goto IL_014D;
					case 34:
						if (c == '-')
						{
							num2 = 32;
							continue;
						}
						goto IL_0409;
					case 35:
						this.ᜆ.ᜀ(ClipboardData.b("㙲൴ݶᱸ\u187aॼᙾ\uef80\ue482ꖄ\uee86\ue788\ue88a\ue18c搜\ue290朗杖練\uea98뮚\uf39cﺞ철욢薤삦\udba8쒪\ud8ac\udfae", num), c);
						num2 = 12;
						continue;
					case 36:
						goto IL_0106;
					}
					break;
					IL_0106:
					num2 = 7;
					continue;
					IL_012B:
					num2 = 20;
					continue;
					IL_014D:
					c = this.ᜆ.ᜌ();
					sprᠭ = this.ᜁ(c);
					c = this.ᜆ.ᜌ();
					array2 = null;
					array4 = null;
					num2 = 34;
					continue;
					IL_01E9:
					array4 = this.ᜀ(c, true);
					c = this.ᜆ.ᜌ();
					num2 = 36;
					continue;
					IL_03DC:
					goto IL_01E9;
					IL_0299:
					array3 = array;
					num3 = 0;
					num2 = 21;
					continue;
					IL_02AD:
					num2 = 29;
					continue;
					IL_0313:
					flag2 = c == 'O';
					c = this.ᜆ.ᜂ();
					num2 = 28;
					continue;
					IL_0387:
					num2 = 16;
					continue;
					IL_0409:
					num2 = 4;
					continue;
					IL_047B:
					flag = c == 'O';
					this.ᜆ.ᜂ();
					c = char.ToUpperInvariant(this.ᜆ.ᜌ());
					num2 = 9;
				}
			}
			return;
		}
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x00168C3C File Offset: 0x00167C3C
	private string[] ᜀ(char A_0, bool A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u251B spr_u251B = this.ᜁ(spr\u2057.ᜇ);
						this.ᜀ(this.ᜆ.ᜁ(), spr_u251B);
						this.ᜀ(arrayList, A_1);
						this.ᜉ();
						A_0 = this.ᜆ.ᜎ();
						num2 = 7;
						continue;
					}
					case 1:
					{
						if (A_0 == '(')
						{
							num2 = 3;
							continue;
						}
						string text = this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("啴究獸牺", num), A_1);
						text = text.ToUpperInvariant();
						arrayList.Add(text);
						num2 = 14;
						continue;
					}
					case 2:
						goto IL_011A;
					case 3:
						A_0 = this.ᜆ.ᜂ();
						A_0 = this.ᜆ.ᜌ();
						num2 = 9;
						continue;
					case 4:
					{
						if (A_0 == '%')
						{
							num2 = 0;
							continue;
						}
						string text2 = this.ᜆ.ᜀ(this.ᜅ, spr\u2057.ᜇ, A_1);
						text2 = text2.ToUpperInvariant();
						arrayList.Add(text2);
						num2 = 5;
						continue;
					}
					case 5:
						goto IL_0225;
					case 6:
						if (A_0 != '|')
						{
							num2 = 10;
							continue;
						}
						goto IL_014A;
					case 7:
						goto IL_0225;
					case 8:
						goto IL_0085;
					case 9:
						goto IL_0085;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_023A;
						default:
							if (false)
							{
							}
							num2 = 15;
							continue;
						}
						break;
					case 11:
						this.ᜆ.ᜂ();
						num2 = 2;
						continue;
					case 12:
						if (A_0 == ')')
						{
							num2 = 11;
							continue;
						}
						A_0 = this.ᜆ.ᜌ();
						num2 = 4;
						continue;
					case 13:
						goto IL_014A;
					case 14:
						goto IL_01A4;
					case 15:
						if (A_0 == ',')
						{
							num2 = 13;
							continue;
						}
						goto IL_0085;
					}
					break;
					IL_0085:
					num2 = 12;
					continue;
					IL_014A:
					A_0 = this.ᜆ.ᜂ();
					num2 = 8;
					continue;
					IL_023A:
					num2 = 6;
					continue;
					IL_0225:
					if (true)
					{
					}
					A_0 = this.ᜆ.ᜌ();
					goto IL_023A;
				}
			}
			IL_011A:
			IL_01A4:
			return (string[])arrayList.ToArray(typeof(string));
		}
		}
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x00168EDC File Offset: 0x00167EDC
	private void ᜀ(ArrayList A_0, bool A_1)
	{
		for (;;)
		{
			if (true)
			{
			}
			char c = this.ᜆ.ᜎ();
			c = this.ᜆ.ᜌ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0162;
				case 1:
					if (c == '|')
					{
						num = 4;
						continue;
					}
					goto IL_00FC;
				case 2:
					goto IL_00FC;
				case 3:
					if (c == '\uffff')
					{
						num = 5;
						continue;
					}
					num = 8;
					continue;
				case 4:
					c = this.ᜆ.ᜂ();
					c = this.ᜆ.ᜌ();
					num = 9;
					continue;
				case 5:
					return;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0162;
					default:
						if (false)
						{
						}
						goto IL_0164;
					}
					break;
				case 7:
				{
					spr\u251B spr_u251B = this.ᜁ(spr\u2057.ᜇ);
					this.ᜀ(this.ᜆ.ᜁ(), spr_u251B);
					this.ᜀ(A_0, A_1);
					this.ᜉ();
					c = this.ᜆ.ᜎ();
					num = 0;
					continue;
				}
				case 8:
				{
					if (c == '%')
					{
						num = 7;
						continue;
					}
					string text = this.ᜆ.ᜀ(this.ᜅ, spr\u2057.ᜇ, true);
					text = text.ToUpperInvariant();
					A_0.Add(text);
					num = 6;
					continue;
				}
				case 9:
					goto IL_00FC;
				}
				break;
				IL_00FC:
				num = 3;
				continue;
				IL_0164:
				c = this.ᜆ.ᜌ();
				num = 1;
				continue;
				IL_0162:
				goto IL_0164;
			}
		}
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x0016907C File Offset: 0x0016807C
	private sprᠭ ᜁ(char A_0)
	{
		sprᠭ sprᠭ;
		for (;;)
		{
			sprᠭ = new sprᠭ();
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 != '+')
					{
						num = 7;
						continue;
					}
					goto IL_0080;
				case 1:
					goto IL_0080;
				case 2:
					num = 0;
					continue;
				case 3:
					return sprᠭ;
				case 4:
					if (A_0 == '*')
					{
						num = 1;
						continue;
					}
					return sprᠭ;
				case 5:
					if (A_0 != '?')
					{
						num = 2;
						continue;
					}
					goto IL_0080;
				case 6:
				{
					if (A_0 == '%')
					{
						num = 12;
						continue;
					}
					string text = this.ᜂ(spr\u2057.ᜈ);
					sprᠭ.ᜁ(text);
					num = 10;
					continue;
				}
				case 7:
					num = 4;
					continue;
				case 8:
					this.ᜆ.ᜂ();
					this.ᜀ(')', sprᠭ);
					A_0 = this.ᜆ.ᜂ();
					num = 5;
					continue;
				case 9:
					if (A_0 == '(')
					{
						num = 8;
						continue;
					}
					goto IL_005C;
				case 10:
					return sprᠭ;
				case 11:
					return sprᠭ;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005C;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						spr\u251B spr_u251B = this.ᜁ(spr\u2057.ᜈ);
						this.ᜀ(this.ᜆ.ᜁ(), spr_u251B);
						sprᠭ = this.ᜁ(this.ᜆ.ᜎ());
						this.ᜉ();
						num = 11;
						continue;
					}
					}
					break;
				}
				break;
				IL_005C:
				num = 6;
				continue;
				IL_0080:
				sprᠭ.ᜀ(A_0);
				this.ᜆ.ᜂ();
				num = 3;
			}
		}
		return sprᠭ;
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x0016923C File Offset: 0x0016823C
	private void ᜀ(char A_0, sprᠭ A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = A_1.ᜁ();
				char c = this.ᜆ.ᜎ();
				c = this.ᜆ.ᜌ();
				int num3 = 17;
				for (;;)
				{
					string text;
					switch (num3)
					{
					case 0:
						num3 = 11;
						continue;
					case 1:
						goto IL_0518;
					case 2:
						if (c != '+')
						{
							num3 = 24;
							continue;
						}
						goto IL_02B3;
					case 3:
						if (true)
						{
						}
						if (c != '?')
						{
							num3 = 32;
							continue;
						}
						goto IL_02B3;
					case 4:
						this.ᜆ.ᜁ(ClipboardData.b("╥ݧѩᡫ୭ṯٱ味㭵\u1777ṹ\u197bችꁿ\uf581\ue583\uf585ꢇ\ue489\ue38b揄낏\uf191\uf893秊\ueb97ﾙ\uf89b", num));
						num3 = 10;
						continue;
					case 5:
						A_1.ᜂ();
						this.ᜆ.ᜂ();
						c = this.ᜆ.ᜌ();
						num3 = 1;
						continue;
					case 6:
						goto IL_0518;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_039D;
						default:
						{
							if (false)
							{
							}
							spr\u251B spr_u251B = this.ᜁ(spr\u2057.ᜉ);
							this.ᜀ(this.ᜆ.ᜁ(), spr_u251B);
							this.ᜀ(char.MaxValue, A_1);
							this.ᜉ();
							c = this.ᜆ.ᜌ();
							num3 = 29;
							continue;
						}
						}
						break;
					case 8:
						if (c == ')')
						{
							num3 = 42;
							continue;
						}
						num3 = 15;
						continue;
					case 9:
						goto IL_053C;
					case 10:
						goto IL_04D7;
					case 11:
						if (c != '|')
						{
							num3 = 31;
							continue;
						}
						goto IL_0482;
					case 12:
						if (c != '+')
						{
							num3 = 27;
							continue;
						}
						goto IL_0320;
					case 13:
						if (c == '*')
						{
							num3 = 19;
							continue;
						}
						A_1.ᜀ(text);
						c = this.ᜆ.ᜌ();
						num3 = 6;
						continue;
					case 14:
						if (c == '?')
						{
							num3 = 38;
							continue;
						}
						goto IL_0432;
					case 15:
						if (c != ',')
						{
							num3 = 0;
							continue;
						}
						goto IL_0482;
					case 16:
						if (c == A_0)
						{
							num3 = 33;
							continue;
						}
						goto IL_0344;
					case 17:
						goto IL_0518;
					case 18:
						if (c == '\uffff')
						{
							num3 = 4;
							continue;
						}
						goto IL_04D7;
					case 19:
						goto IL_02B3;
					case 20:
						if (A_1.ᜃ() < num2)
						{
							num3 = 44;
							continue;
						}
						goto IL_053C;
					case 21:
						goto IL_0482;
					case 22:
						c = this.ᜆ.ᜂ();
						text = ClipboardData.b("䕥", num) + this.ᜆ.ᜀ(this.ᜅ, spr\u2057.ᜉ, true);
						num3 = 45;
						continue;
					case 23:
						goto IL_05A8;
					case 24:
						num3 = 13;
						continue;
					case 25:
						goto IL_0518;
					case 26:
						if (c == '#')
						{
							num3 = 22;
							continue;
						}
						text = this.ᜆ.ᜀ(this.ᜅ, spr\u2057.ᜉ, true);
						num3 = 23;
						continue;
					case 27:
						num3 = 14;
						continue;
					case 28:
						goto IL_0432;
					case 29:
						goto IL_0518;
					case 30:
						return;
					case 31:
						num3 = 36;
						continue;
					case 32:
						num3 = 2;
						continue;
					case 33:
						num3 = 40;
						continue;
					case 34:
						if (c != '*')
						{
							num3 = 35;
							continue;
						}
						goto IL_0320;
					case 35:
						num3 = 12;
						continue;
					case 36:
						if (c == '&')
						{
							num3 = 21;
							continue;
						}
						num3 = 26;
						continue;
					case 37:
						if (c == '(')
						{
							num3 = 5;
							continue;
						}
						num3 = 8;
						continue;
					case 38:
						goto IL_0320;
					case 39:
						goto IL_0518;
					case 40:
						if (A_1.ᜁ() <= num2)
						{
							num3 = 30;
							continue;
						}
						goto IL_0344;
					case 41:
						goto IL_0518;
					case 42:
						c = this.ᜆ.ᜂ();
						goto IL_039D;
					case 43:
						if (c == '%')
						{
							num3 = 7;
							continue;
						}
						num3 = 37;
						continue;
					case 44:
						this.ᜆ.ᜁ(ClipboardData.b("㙥१ᡩ൫\u036dᕯٱᅳѵ塷όቻ\u0a7d\ue97f\uf681ﶃꚅ\ueb87\ueb89\ue28b\ue08dﾏ\ue691뒓\uf595\uf497\uf599\uef9bﮝ肟쎡蒣횥즧\ud8a9즫삭邯\uddb1솳습쮷펹\ud8bb\udbbd\ue0bfꯁ냃\ue1c5믇\ueac9ꏋ맍뻏\uf2d1ꟓ뗕럗\uaad9맛", num));
						num3 = 9;
						continue;
					case 45:
						goto IL_05A8;
					}
					break;
					IL_02B3:
					A_1.ᜂ();
					A_1.ᜀ(text);
					A_1.ᜀ(c);
					A_1.ᜃ();
					this.ᜆ.ᜂ();
					c = this.ᜆ.ᜌ();
					num3 = 39;
					continue;
					IL_0320:
					A_1.ᜀ(c);
					c = this.ᜆ.ᜂ();
					num3 = 28;
					continue;
					IL_0344:
					num3 = 18;
					continue;
					IL_039D:
					num3 = 34;
					continue;
					IL_0432:
					num3 = 20;
					continue;
					IL_0482:
					A_1.ᜁ(c);
					this.ᜆ.ᜂ();
					c = this.ᜆ.ᜌ();
					num3 = 41;
					continue;
					IL_04D7:
					num3 = 43;
					continue;
					IL_0518:
					num3 = 16;
					continue;
					IL_053C:
					c = this.ᜆ.ᜌ();
					num3 = 25;
					continue;
					IL_05A8:
					text = text.ToUpperInvariant();
					c = this.ᜆ.ᜎ();
					num3 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x00169834 File Offset: 0x00168834
	private void ᜀ()
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				char c = this.ᜆ.ᜌ();
				string[] array = this.ᜀ(c, true);
				Dictionary<string, sprᜏ> dictionary = new Dictionary<string, sprᜏ>();
				this.ᜀ(dictionary, '>');
				string[] array2 = array;
				int num2 = 0;
				int num3 = 4;
				for (;;)
				{
					string text;
					spr\u1D66 spr_u1D;
					switch (num3)
					{
					case 0:
						goto IL_00EA;
					case 1:
						goto IL_00EC;
					case 2:
						if (!this.ᜂ.TryGetValue(text, out spr_u1D))
						{
							num3 = 0;
							continue;
						}
						goto IL_0071;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EA;
						default:
							goto IL_0122;
						}
						break;
					case 4:
						goto IL_00EC;
					case 5:
						if (num2 >= array2.Length)
						{
							num3 = 3;
							continue;
						}
						text = array2[num2];
						num3 = 2;
						continue;
					case 6:
						goto IL_0071;
					}
					break;
					IL_0071:
					spr_u1D.ᜀ(dictionary);
					num2++;
					num3 = 1;
					continue;
					IL_00EA:
					this.ᜆ.ᜀ(ClipboardData.b("⩪㥬㭮㵰㩲♴⍶奸ॺ\u187c\u197e\ue480\uf182\ue084\ue986\uea88\uee8aﺌ꾎\ue490ﶒ\uf194\uf296ﾘ\uf29a\uf39c爵얠莢\ue0a4\ueba6\ueca8\ue6aa\ue8ac\ue1ae\ue5b0鎲캴螶쒸", num), text);
					num3 = 6;
					continue;
					IL_00EC:
					num3 = 5;
				}
			}
			IL_0122:
			if (true)
			{
			}
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x00169974 File Offset: 0x00168974
	private void ᜀ(Dictionary<string, sprᜏ> A_0, char A_1)
	{
		for (;;)
		{
			char c = this.ᜆ.ᜌ();
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00F6;
				case 1:
					if (c == A_1)
					{
						num = 6;
						continue;
					}
					num = 8;
					continue;
				case 2:
					goto IL_0132;
				case 3:
				{
					spr\u251B spr_u251B = this.ᜁ(spr\u2057.ᜊ);
					this.ᜀ(this.ᜆ.ᜁ(), spr_u251B);
					this.ᜀ(A_0, char.MaxValue);
					this.ᜉ();
					c = this.ᜆ.ᜌ();
					num = 10;
					continue;
				}
				case 4:
					c = this.ᜆ();
					num = 2;
					continue;
				case 5:
					goto IL_0132;
				case 6:
					return;
				case 7:
				{
					if (c == '-')
					{
						num = 4;
						continue;
					}
					sprᜏ sprᜏ = this.ᜀ(c);
					A_0.Add(sprᜏ.ᜂ(), sprᜏ);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0148;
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
				case 8:
					if (c == '%')
					{
						num = 3;
						continue;
					}
					num = 7;
					continue;
				case 9:
					goto IL_00F6;
				case 10:
					goto IL_0132;
				}
				break;
				IL_00F6:
				num = 1;
				continue;
				IL_0148:
				num = 0;
				continue;
				IL_0132:
				c = this.ᜆ.ᜌ();
				goto IL_0148;
			}
		}
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x00169AFC File Offset: 0x00168AFC
	private sprᜏ ᜀ(char A_0)
	{
		int num = 3;
		sprᜏ sprᜏ;
		for (;;)
		{
			A_0 = this.ᜆ.ᜌ();
			string text = this.ᜂ(ClipboardData.b("䥨晪杬普", num));
			text = text.ToUpperInvariant();
			sprᜏ = new sprᜏ(text);
			A_0 = this.ᜆ.ᜌ();
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0156;
					default:
						if (false)
						{
						}
						A_0 = this.ᜆ();
						num2 = 8;
						continue;
					}
					break;
				case 1:
					if (true)
					{
					}
					A_0 = this.ᜆ();
					num2 = 6;
					continue;
				case 2:
					A_0 = this.ᜆ();
					num2 = 5;
					continue;
				case 3:
					if (A_0 == '-')
					{
						num2 = 2;
						continue;
					}
					goto IL_012E;
				case 4:
					if (A_0 == '-')
					{
						goto IL_0156;
					}
					goto IL_008C;
				case 5:
					goto IL_012E;
				case 6:
					return sprᜏ;
				case 7:
					if (A_0 == '-')
					{
						num2 = 1;
						continue;
					}
					return sprᜏ;
				case 8:
					goto IL_008C;
				}
				break;
				IL_008C:
				this.ᜀ(A_0, sprᜏ);
				A_0 = this.ᜆ.ᜌ();
				num2 = 7;
				continue;
				IL_012E:
				this.ᜁ(A_0, sprᜏ);
				A_0 = this.ᜆ.ᜌ();
				num2 = 4;
				continue;
				IL_0156:
				num2 = 0;
			}
		}
		return sprᜏ;
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x00169C70 File Offset: 0x00168C70
	private void ᜁ(char A_0, sprᜏ A_1)
	{
		int num = 9;
		int num2 = 8;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 != '(')
				{
					num2 = 7;
					continue;
				}
				goto IL_010C;
			case 1:
				A_0 = this.ᜆ.ᜌ();
				num2 = 0;
				continue;
			case 2:
				goto IL_004D;
			case 3:
				if (string.Equals(text, ClipboardData.b("Ⅾ㹰❲㑴⍶へ㑺㍼", num), StringComparison.OrdinalIgnoreCase))
				{
					num2 = 1;
					continue;
				}
				goto IL_01AD;
			case 4:
				if (A_0 == '(')
				{
					num2 = 6;
					continue;
				}
				text = this.ᜂ(ClipboardData.b("佮籰祲籴", num));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0197;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 5:
				goto IL_0197;
			case 6:
				goto IL_0107;
			case 7:
				this.ᜆ.ᜀ(ClipboardData.b("⩮॰Ͳ\u1074ᑶ൸ቺ፼\u187eꆀ\ued82\ue484\uea86\uec88ꮊ\uea8cﶎﺐ\ue692\ue594랖뺘뎚몜뎞膠솢키펦覨춪슬\udaae\udfb0ힲ閴邶슸论삼颾", num), A_0);
				num2 = 5;
				continue;
			}
			if (A_0 == '%')
			{
				num2 = 2;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_004D:
		if (true)
		{
		}
		spr\u251B spr_u251B = this.ᜁ(ClipboardData.b("佮籰祲籴", num));
		this.ᜀ(this.ᜆ.ᜁ(), spr_u251B);
		this.ᜁ(this.ᜆ.ᜎ(), A_1);
		this.ᜉ();
		A_0 = this.ᜆ.ᜎ();
		return;
		IL_0107:
		A_1.ᜀ(this.ᜀ(A_0, false), AttributeType.ENUMERATION);
		return;
		IL_010C:
		A_1.ᜀ(this.ᜀ(A_0, true), AttributeType.NOTATION);
		return;
		IL_0197:
		goto IL_010C;
		IL_01AD:
		A_1.ᜀ(text);
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x00169E34 File Offset: 0x00168E34
	private void ᜀ(char A_0, sprᜏ A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				bool flag;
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
					switch (num2)
					{
					case 0:
						if (A_0 == '#')
						{
							num2 = 4;
							continue;
						}
						goto IL_01C8;
					case 1:
						goto IL_01C8;
					case 3:
						if (A_0 != '\'')
						{
							num2 = 7;
							continue;
						}
						goto IL_01A0;
					case 4:
					{
						this.ᜆ.ᜂ();
						string text = this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("啴究獸牺", num), true);
						flag = A_1.ᜁ(text);
						A_0 = this.ᜆ.ᜌ();
						num2 = 1;
						continue;
					}
					case 5:
					{
						if (A_0 == '"')
						{
							num2 = 8;
							continue;
						}
						string text2 = this.ᜆ.ᜀ(this.ᜅ, ClipboardData.b("啴究獸牺", num), false);
						text2 = text2.ToUpperInvariant();
						A_1.ᜂ(text2);
						A_0 = this.ᜆ.ᜌ();
						num2 = 10;
						continue;
					}
					case 6:
						num2 = 3;
						continue;
					case 7:
						num2 = 5;
						continue;
					case 8:
						goto IL_00AA;
					case 9:
						if (flag)
						{
							num2 = 6;
							continue;
						}
						return;
					case 10:
						goto IL_014E;
					case 11:
						goto IL_008B;
					}
					if (A_0 == '%')
					{
						num2 = 11;
						continue;
					}
					break;
					IL_01C8:
					num2 = 9;
					continue;
				}
				flag = true;
				num2 = 0;
			}
			IL_008B:
			spr\u251B spr_u251B = this.ᜁ(ClipboardData.b("啴究獸牺", num));
			this.ᜀ(this.ᜆ.ᜁ(), spr_u251B);
			this.ᜀ(this.ᜆ.ᜎ(), A_1);
			this.ᜉ();
			A_0 = this.ᜆ.ᜎ();
			return;
			IL_00AA:
			goto IL_01A0;
			IL_014E:
			return;
			IL_01A0:
			string text3 = this.ᜆ.ᜀ(this.ᜅ, A_0);
			A_1.ᜂ(text3);
			A_0 = this.ᜆ.ᜌ();
			return;
		}
		}
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x0016A07C File Offset: 0x0016907C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2057()
	{
		int num = 15;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u2057.ᜇ = ClipboardData.b("啴究獸牺ż卾\ua880", num);
		spr\u2057.ᜈ = ClipboardData.b("啴究獸牺䍼", num);
		spr\u2057.ᜉ = ClipboardData.b("啴究獸牺兼奾ﶀꮂ겄뢆ꊈꆊ", num);
		spr\u2057.ᜊ = ClipboardData.b("啴繶瑸煺䍼", num);
	}

	// Token: 0x04001A1B RID: 6683
	private const string ᜀ = " \r\n\t";

	// Token: 0x04001A1C RID: 6684
	private string ᜁ;

	// Token: 0x04001A1D RID: 6685
	private Dictionary<string, spr\u1D66> ᜂ;

	// Token: 0x04001A1E RID: 6686
	private Dictionary<string, spr\u251B> ᜃ;

	// Token: 0x04001A1F RID: 6687
	private Dictionary<string, spr\u251B> ᜄ;

	// Token: 0x04001A20 RID: 6688
	private StringBuilder ᜅ;

	// Token: 0x04001A21 RID: 6689
	private spr\u251B ᜆ;

	// Token: 0x04001A22 RID: 6690
	private static string ᜇ;

	// Token: 0x04001A23 RID: 6691
	private static string ᜈ;

	// Token: 0x04001A24 RID: 6692
	private static string ᜉ;

	// Token: 0x04001A25 RID: 6693
	private static string ᜊ;
}
