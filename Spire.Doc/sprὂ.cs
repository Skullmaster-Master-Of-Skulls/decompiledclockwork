using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Spire.CompoundFile.Doc;
using Spire.Doc.Convertors.Sgml;

// Token: 0x020002A1 RID: 673
[DefaultMember("Item")]
internal class sprὂ : XmlReader
{
	// Token: 0x060023CA RID: 9162 RVA: 0x002431A0 File Offset: 0x002421A0
	public sprὂ()
	{
		this.ᜌ();
	}

	// Token: 0x060023CB RID: 9163 RVA: 0x002431CC File Offset: 0x002421CC
	public sprὂ(XmlNameTable A_0)
	{
		this.ᜌ();
	}

	// Token: 0x060023CC RID: 9164 RVA: 0x002431F8 File Offset: 0x002421F8
	public spr\u2057 \u1738()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			case 1:
				this.ᜀ(this.ᜑ);
				num = 2;
				continue;
			case 2:
				goto IL_0070;
			}
			if (this.ᜈ != null)
			{
				break;
			}
			num = 1;
		}
		IL_0070:
		return this.ᜈ;
	}

	// Token: 0x060023CD RID: 9165 RVA: 0x00243280 File Offset: 0x00242280
	public void ᜀ(spr\u2057 A_0)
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

	// Token: 0x060023CE RID: 9166 RVA: 0x002432C4 File Offset: 0x002422C4
	private void ᜀ(Uri A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					CaseFolding caseFolding = this.ᜍ();
					num2 = 20;
					continue;
				}
				case 1:
					goto IL_0414;
				case 2:
					A_0 = new Uri(A_0, this.ᜡ);
					num2 = 29;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_042B;
					default:
						if (false)
						{
						}
						if (string.IsNullOrEmpty(this.ᜡ))
						{
							num2 = 6;
							continue;
						}
						num2 = 4;
						continue;
					}
					break;
				case 4:
					if (A_0 != null)
					{
						num2 = 2;
						continue;
					}
					num2 = 25;
					continue;
				case 5:
					return;
				case 6:
					num2 = 17;
					continue;
				case 7:
				{
					Stream manifestResourceStream;
					if (manifestResourceStream != null)
					{
						num2 = 31;
						continue;
					}
					goto IL_0414;
				}
				case 8:
					goto IL_0465;
				case 10:
					if (this.ᜈ.ᜌ() != null)
					{
						num2 = 0;
						continue;
					}
					return;
				case 11:
					num2 = 18;
					continue;
				case 12:
					goto IL_02D0;
				case 13:
					num2 = 3;
					continue;
				case 14:
					if (true)
					{
					}
					A_0 = new Uri(this.ᜑ, this.ᜡ);
					num2 = 8;
					continue;
				case 15:
					goto IL_0465;
				case 16:
				{
					Assembly assembly = typeof(sprὂ).Assembly;
					string text = assembly.FullName.Split(new char[] { ',' })[0] + ClipboardData.b("䅮㥰ݲᡴ᭶坸ὺॼ᭾", num);
					Stream manifestResourceStream = assembly.GetManifestResourceStream(text);
					num2 = 7;
					continue;
				}
				case 17:
					if (this.ᜤ != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_0414;
				case 18:
					if (!this.\u1716)
					{
						num2 = 13;
						continue;
					}
					goto IL_0414;
				case 19:
					num2 = 26;
					continue;
				case 20:
				{
					CaseFolding caseFolding;
					switch (caseFolding)
					{
					case CaseFolding.ToUpper:
						this.\u171B = this.ᜈ.ᜌ().ToUpperInvariant();
						num2 = 12;
						continue;
					case CaseFolding.ToLower:
						this.\u171B = this.ᜈ.ᜌ().ToLowerInvariant();
						num2 = 30;
						continue;
					default:
						num2 = 19;
						continue;
					}
					break;
				}
				case 21:
					goto IL_0414;
				case 22:
					num2 = 10;
					continue;
				case 23:
					num2 = 28;
					continue;
				case 24:
					if (this.ᜈ != null)
					{
						goto IL_042B;
					}
					return;
				case 25:
					if (this.ᜑ != null)
					{
						num2 = 14;
						continue;
					}
					A_0 = new Uri(new Uri(Directory.GetCurrentDirectory() + ClipboardData.b("䁮", num)), this.ᜡ);
					num2 = 15;
					continue;
				case 26:
					this.\u171B = this.ᜈ.ᜌ();
					num2 = 27;
					continue;
				case 27:
					goto IL_02D0;
				case 28:
					if (sprἿ.ᜀ(this.ᜤ, ClipboardData.b("ݮհṲᥴ", num)))
					{
						num2 = 16;
						continue;
					}
					goto IL_0414;
				case 29:
					goto IL_0465;
				case 30:
					goto IL_02D0;
				case 31:
				{
					Stream manifestResourceStream;
					StreamReader streamReader = new StreamReader(manifestResourceStream);
					this.ᜈ = spr\u2057.ᜀ(A_0, ClipboardData.b("❮╰㹲㥴", num), streamReader, null, this.ᜟ, null);
					num2 = 21;
					continue;
				}
				}
				if (this.ᜈ == null)
				{
					num2 = 11;
					continue;
				}
				goto IL_0414;
				IL_02D0:
				this.\u171A = sprἿ.ᜀ(this.ᜈ.ᜌ(), ClipboardData.b("ݮհṲᥴ", num));
				num2 = 5;
				continue;
				IL_0414:
				num2 = 24;
				continue;
				IL_042B:
				num2 = 22;
				continue;
				IL_0465:
				this.ᜈ = spr\u2057.ᜀ(A_0, this.ᜤ, this.ᜢ, A_0.AbsoluteUri, this.ᜣ, this.ᜟ, null);
				num2 = 1;
			}
			return;
		}
		}
	}

	// Token: 0x060023CF RID: 9167 RVA: 0x00243774 File Offset: 0x00242774
	public string \u1735()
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
		return this.ᜤ;
	}

	// Token: 0x060023D0 RID: 9168 RVA: 0x002437B8 File Offset: 0x002427B8
	public void ᜉ(string A_0)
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
		this.ᜤ = A_0;
	}

	// Token: 0x060023D1 RID: 9169 RVA: 0x002437FC File Offset: 0x002427FC
	public string ᜪ()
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
		return this.\u171B;
	}

	// Token: 0x060023D2 RID: 9170 RVA: 0x00243840 File Offset: 0x00242840
	public string \u171B()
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
		return this.ᜢ;
	}

	// Token: 0x060023D3 RID: 9171 RVA: 0x00243884 File Offset: 0x00242884
	public void ᜆ(string A_0)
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
		this.ᜢ = A_0;
	}

	// Token: 0x060023D4 RID: 9172 RVA: 0x002438C8 File Offset: 0x002428C8
	public string ᜐ()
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
		return this.ᜡ;
	}

	// Token: 0x060023D5 RID: 9173 RVA: 0x0024390C File Offset: 0x0024290C
	public void ᜅ(string A_0)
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
		this.ᜡ = A_0;
	}

	// Token: 0x060023D6 RID: 9174 RVA: 0x00243950 File Offset: 0x00242950
	public string \u1713()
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
		return this.ᜣ;
	}

	// Token: 0x060023D7 RID: 9175 RVA: 0x00243994 File Offset: 0x00242994
	public void ᜋ(string A_0)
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
		this.ᜣ = A_0;
	}

	// Token: 0x060023D8 RID: 9176 RVA: 0x002439D8 File Offset: 0x002429D8
	public TextReader ᜯ()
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
		return this.ᜠ;
	}

	// Token: 0x060023D9 RID: 9177 RVA: 0x00243A1C File Offset: 0x00242A1C
	public void ᜁ(TextReader A_0)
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
		this.ᜠ = A_0;
		this.ᜌ();
	}

	// Token: 0x060023DA RID: 9178 RVA: 0x00243A64 File Offset: 0x00242A64
	public string ᜬ()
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
		return this.ᜟ;
	}

	// Token: 0x060023DB RID: 9179 RVA: 0x00243AA8 File Offset: 0x00242AA8
	public void ᜏ(string A_0)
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
		this.ᜟ = A_0;
	}

	// Token: 0x060023DC RID: 9180 RVA: 0x00243AEC File Offset: 0x00242AEC
	public void ᜄ(string A_0)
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
		this.ᜑ = new Uri(A_0);
	}

	// Token: 0x060023DD RID: 9181 RVA: 0x00243B34 File Offset: 0x00242B34
	public string ᜮ()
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
		return this.\u171C;
	}

	// Token: 0x060023DE RID: 9182 RVA: 0x00243B78 File Offset: 0x00242B78
	public void ᜎ(string A_0)
	{
		int num = 11;
		for (;;)
		{
			this.\u171C = A_0;
			this.ᜌ();
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E3;
				case 1:
					num2 = 4;
					continue;
				case 2:
					if (this.ᜑ == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00E3;
				case 3:
					goto IL_00E1;
				case 4:
					if (this.\u171C.IndexOf(ClipboardData.b("䭰屲婴", num)) > 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_005F;
				}
				break;
				IL_005F:
				this.ᜑ = new Uri(ClipboardData.b("ᝰ\u1a72ᥴቶ䍸呺剼", num) + Directory.GetCurrentDirectory() + ClipboardData.b("幰屲", num));
				num2 = 0;
				continue;
				IL_00E3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005F;
				default:
					goto IL_00F9;
				}
			}
		}
		IL_00E1:
		this.ᜑ = new Uri(this.\u171C);
		return;
		IL_00F9:
		if (false)
		{
		}
		if (true)
		{
		}
	}

	// Token: 0x060023DF RID: 9183 RVA: 0x00243C8C File Offset: 0x00242C8C
	public bool \u1715()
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
		return this.ᜧ;
	}

	// Token: 0x060023E0 RID: 9184 RVA: 0x00243CD0 File Offset: 0x00242CD0
	public void ᜁ(bool A_0)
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
		this.ᜧ = A_0;
	}

	// Token: 0x060023E1 RID: 9185 RVA: 0x00243D14 File Offset: 0x00242D14
	public bool ᜰ()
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
		return this.\u1716;
	}

	// Token: 0x060023E2 RID: 9186 RVA: 0x00243D58 File Offset: 0x00242D58
	public void ᜀ(bool A_0)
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
		this.\u1716 = A_0;
	}

	// Token: 0x060023E3 RID: 9187 RVA: 0x00243D9C File Offset: 0x00242D9C
	public CaseFolding ᜍ()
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
		return this.ᜦ;
	}

	// Token: 0x060023E4 RID: 9188 RVA: 0x00243DE0 File Offset: 0x00242DE0
	public void ᜀ(CaseFolding A_0)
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
		this.ᜦ = A_0;
	}

	// Token: 0x060023E5 RID: 9189 RVA: 0x00243E24 File Offset: 0x00242E24
	public TextWriter \u171A()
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
		return this.\u1714;
	}

	// Token: 0x060023E6 RID: 9190 RVA: 0x00243E68 File Offset: 0x00242E68
	public void ᜀ(TextWriter A_0)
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
		this.\u1714 = A_0;
	}

	// Token: 0x060023E7 RID: 9191 RVA: 0x00243EAC File Offset: 0x00242EAC
	public string ᜭ()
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
		return this.\u171D;
	}

	// Token: 0x060023E8 RID: 9192 RVA: 0x00243EF0 File Offset: 0x00242EF0
	public void ᜍ(string A_0)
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
		this.\u171D = A_0;
		this.\u1714 = new StreamWriter(A_0);
	}

	// Token: 0x060023E9 RID: 9193 RVA: 0x00243F40 File Offset: 0x00242F40
	private void ᜀ(string A_0, params string[] A_1)
	{
		int num = 11;
		int num2 = 3;
		string text2;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				text = this.ᜉ.ᜁ().AbsolutePath;
				goto IL_008D;
			case 1:
				return;
			case 2:
				goto IL_00FE;
			case 4:
				if (this.ᜉ.ᜁ() != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00FE;
			case 5:
				text2 = string.Format(CultureInfo.CurrentUICulture, A_0, A_1);
				num2 = 6;
				continue;
			case 6:
				if (this.\u171E != this.ᜉ)
				{
					num2 = 7;
					continue;
				}
				text = "";
				num2 = 4;
				continue;
			case 7:
				goto IL_00FC;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008D:
				num2 = 2;
				continue;
			default:
				if (false)
				{
				}
				if (this.\u171A() != null)
				{
					num2 = 5;
					continue;
				}
				return;
			}
			IL_00FE:
			this.\u171A().WriteLine(ClipboardData.b("剰偲噴坶㱸ॺ\u0f7cၾ\uf380ꎂ\uec84\ue986ꦈ\uf08a붌\uf28e느\ue892꒔\uea96떘뮚\uf19c\uf69e쾠욢薤\udca6鮨횪膬辮솰\udcb2운\udeb6춸튺튼톾\ue1c0룂\uf6c4뫆\uf3c8\uebca뛌\ufbce곐", num), new object[]
			{
				text,
				this.ᜉ.\u1712(),
				this.ᜉ.\u1715(),
				this.ᜉ.ᜍ(),
				text2
			});
			num2 = 1;
		}
		IL_00FC:
		text2 = text2 + ClipboardData.b("兰卲啴坶", num) + this.ᜉ.ᜇ();
		this.\u171E = this.ᜉ;
		this.\u171A().WriteLine(ClipboardData.b("剰偲噴坶㱸ॺ\u0f7cၾ\uf380릂", num) + text2);
	}

	// Token: 0x060023EA RID: 9194 RVA: 0x00244104 File Offset: 0x00243104
	private void ᜀ(string A_0, char A_1)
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
		this.ᜀ(A_0, new string[] { A_1.ToString() });
	}

	// Token: 0x060023EB RID: 9195 RVA: 0x00244158 File Offset: 0x00243158
	private void ᜌ()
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
		this.ᜊ = State.Initial;
		this.ᜍ = new sprᢐ(10);
		this.ᜎ = this.ᜀ(null, XmlNodeType.Document, null);
		this.ᜎ.ᜄ = false;
		this.\u1712 = new StringBuilder();
		this.\u1713 = new StringBuilder();
		this.\u1718 = 0;
		this.ᜉ = null;
		this.ᜋ = '\0';
		this.ᜌ = null;
		this.ᜏ = null;
		this.ᜐ = 0;
		this.\u1717 = null;
		this.\u1719 = 0;
		this.\u1715 = false;
		this.ᜨ.Clear();
	}

	// Token: 0x060023EC RID: 9196 RVA: 0x00244224 File Offset: 0x00243224
	private spr\u20C0 ᜀ(string A_0, XmlNodeType A_1, string A_2)
	{
		spr\u20C0 spr_u20C;
		for (;;)
		{
			for (;;)
			{
				spr_u20C = (spr\u20C0)this.ᜍ.ᜃ();
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (spr_u20C != null)
						{
							goto IL_0094;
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
							num = 1;
							continue;
						}
						break;
					case 1:
						spr_u20C = new spr\u20C0();
						this.ᜍ.ᜀ(this.ᜍ.ᜀ() - 1, spr_u20C);
						num = 2;
						continue;
					case 2:
						goto IL_0092;
					}
					break;
				}
			}
		}
		IL_0092:
		IL_0094:
		spr_u20C.ᜀ(A_0, A_1, A_2);
		this.ᜎ = spr_u20C;
		return spr_u20C;
	}

	// Token: 0x060023ED RID: 9197 RVA: 0x002442D8 File Offset: 0x002432D8
	private void ᜋ()
	{
		for (;;)
		{
			for (;;)
			{
				int num = this.ᜍ.ᜀ() - 1;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u20C0 spr_u20C = (spr\u20C0)this.ᜍ.ᜂ(num - 1);
						this.ᜍ.ᜀ(num - 1, this.ᜍ.ᜂ(num));
						this.ᜍ.ᜀ(num, spr_u20C);
						num2 = 1;
						continue;
					}
					case 1:
						return;
					case 2:
						if (num <= 0)
						{
							return;
						}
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
							num2 = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}
	}

	// Token: 0x060023EE RID: 9198 RVA: 0x00244398 File Offset: 0x00243398
	private spr\u20C0 ᜂ(spr\u20C0 A_0)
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
		spr\u20C0 spr_u20C = this.ᜀ(A_0.ᜅ, A_0.ᜀ, A_0.ᜁ);
		spr_u20C.ᜆ = A_0.ᜆ;
		spr_u20C.ᜄ = A_0.ᜄ;
		spr_u20C.ᜂ = A_0.ᜂ;
		spr_u20C.ᜃ = A_0.ᜃ;
		spr_u20C.ᜇ = A_0.ᜇ;
		spr_u20C.ᜀ(A_0);
		this.ᜎ = spr_u20C;
		return spr_u20C;
	}

	// Token: 0x060023EF RID: 9199 RVA: 0x00244438 File Offset: 0x00243438
	private void ᜊ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_004E:
			num = 1;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			num = 0;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜎ = (spr\u20C0)this.ᜍ.ᜂ();
				num = 2;
				continue;
			case 2:
				return;
			}
			break;
		}
		if (this.ᜍ.ᜀ() > 1)
		{
			goto IL_004E;
		}
	}

	// Token: 0x060023F0 RID: 9200 RVA: 0x002444C8 File Offset: 0x002434C8
	private spr\u20C0 ᜉ()
	{
		int num;
		for (;;)
		{
			num = this.ᜍ.ᜀ() - 1;
			if (num <= 0)
			{
				goto IL_0054;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0034;
			}
		}
		IL_0034:
		if (true)
		{
		}
		if (false)
		{
		}
		return (spr\u20C0)this.ᜍ.ᜂ(num);
		IL_0054:
		return null;
	}

	// Token: 0x060023F1 RID: 9201 RVA: 0x0024452C File Offset: 0x0024352C
	public virtual XmlNodeType \u1712()
	{
		if (true)
		{
		}
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return XmlNodeType.Attribute;
			case 2:
				if (this.ᜊ == State.AttrValue)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C5;
					}
					if (false)
					{
					}
					num = 3;
					continue;
				}
				num = 6;
				continue;
			case 3:
				return XmlNodeType.Text;
			case 4:
				num = 7;
				continue;
			case 5:
				return XmlNodeType.EndElement;
			case 6:
				if (this.ᜊ != State.EndTag)
				{
					goto IL_00C5;
				}
				return XmlNodeType.EndElement;
			case 7:
				if (this.ᜊ == State.AutoClose)
				{
					num = 5;
					continue;
				}
				goto IL_00D5;
			}
			if (this.ᜊ == State.Attr)
			{
				num = 1;
				continue;
			}
			num = 2;
			continue;
			IL_00C5:
			num = 4;
		}
		return XmlNodeType.Attribute;
		IL_00D5:
		return this.ᜎ.ᜀ;
	}

	// Token: 0x060023F2 RID: 9202 RVA: 0x0024461C File Offset: 0x0024361C
	public virtual string ᜏ()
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
			break;
		}
		string text;
		for (;;)
		{
			text = null;
			if (true)
			{
			}
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return text;
				case 1:
					if (this.ᜊ != State.AttrValue)
					{
						num = 4;
						continue;
					}
					return text;
				case 2:
					return text;
				case 3:
					if (this.ᜊ == State.Attr)
					{
						num = 5;
						continue;
					}
					num = 1;
					continue;
				case 4:
					text = this.ᜎ.ᜅ;
					num = 0;
					continue;
				case 5:
					text = XmlConvert.EncodeName(this.ᜏ.ᜀ);
					num = 2;
					continue;
				}
				break;
			}
		}
		return text;
	}

	// Token: 0x060023F3 RID: 9203 RVA: 0x002446E4 File Offset: 0x002436E4
	public virtual string ᜣ()
	{
		string text;
		for (;;)
		{
			IL_0038:
			text = this.Name;
			int num = 2;
			for (;;)
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_0052;
					case 1:
						text = text.Substring(num2 + 1);
						num = 4;
						continue;
					case 2:
						if (text != null)
						{
							num = 0;
							continue;
						}
						return text;
					case 3:
						if (num2 != -1)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						return text;
					case 4:
						return text;
					}
					goto IL_0038;
				}
				IL_0052:
				num2 = text.IndexOf(':');
				num = 3;
			}
		}
		return text;
	}

	// Token: 0x060023F4 RID: 9204 RVA: 0x00244794 File Offset: 0x00243794
	public virtual string ᜤ()
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 33;
			string text2;
			for (;;)
			{
				string text3;
				int num5;
				string prefix2;
				int num6;
				switch (num2)
				{
				case 0:
					goto IL_036B;
				case 1:
					goto IL_023D;
				case 2:
				{
					spr\u20C0 spr_u20C;
					if (spr_u20C != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_05C8;
				}
				case 3:
					goto IL_02A0;
				case 4:
				{
					string prefix;
					if ((prefix = this.Prefix) != null)
					{
						num2 = 50;
						continue;
					}
					goto IL_0481;
				}
				case 5:
					goto IL_0324;
				case 6:
				{
					string text;
					return text;
				}
				case 7:
				{
					int num3;
					if (num3 >= 0)
					{
						num2 = 26;
						continue;
					}
					goto IL_05C8;
				}
				case 8:
				{
					spr\u20C0 spr_u20C2;
					int num4;
					text2 = spr_u20C2.ᜀ(num4).ᜁ();
					num2 = 38;
					continue;
				}
				case 9:
				{
					spr\u20C0 spr_u20C2;
					if (spr_u20C2 != null)
					{
						num2 = 25;
						continue;
					}
					goto IL_0171;
				}
				case 10:
					goto IL_0270;
				case 11:
					if (this.NodeType != XmlNodeType.Attribute)
					{
						num2 = 29;
						continue;
					}
					goto IL_0564;
				case 12:
					num2 = 39;
					continue;
				case 13:
				{
					spr\u20C0 spr_u20C;
					int num3 = spr_u20C.ᜀ(ClipboardData.b("ὦѨݪ\u036cᱮ", num));
					num2 = 7;
					continue;
				}
				case 14:
				{
					spr\u20C0 spr_u20C2;
					if (spr_u20C2.ᜀ == XmlNodeType.Element)
					{
						num2 = 19;
						continue;
					}
					goto IL_0171;
				}
				case 15:
					return text2;
				case 16:
				{
					string prefix;
					if (!(prefix == ""))
					{
						num2 = 44;
						continue;
					}
					goto IL_0481;
				}
				case 17:
					num2 = 49;
					continue;
				case 18:
					if (string.Equals(this.ᜏ.ᜀ, ClipboardData.b("ὦѨݪ\u036cᱮ", num), StringComparison.OrdinalIgnoreCase))
					{
						num2 = 5;
						continue;
					}
					goto IL_05FE;
				case 19:
				{
					spr\u20C0 spr_u20C2;
					int num4 = spr_u20C2.ᜀ(text3);
					num2 = 46;
					continue;
				}
				case 20:
					if (true)
					{
					}
					goto IL_036B;
				case 21:
					num2 = 31;
					continue;
				case 22:
					num2 = 16;
					continue;
				case 23:
				{
					string prefix;
					if (!(prefix == ClipboardData.b("ὦѨݪ\u036cᱮ", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_0162;
				}
				case 24:
					text2 = ClipboardData.b("䑦ᱨժ٬ŮṰѲ᭴", num) + this.ᜨ.Count.ToString();
					num2 = 3;
					continue;
				case 25:
					num2 = 14;
					continue;
				case 26:
				{
					spr\u20C0 spr_u20C;
					int num3;
					string text = spr_u20C.ᜀ(num3).ᜁ();
					num2 = 40;
					continue;
				}
				case 27:
					goto IL_025C;
				case 28:
					goto IL_023D;
				case 29:
					num2 = 34;
					continue;
				case 30:
					goto IL_04A2;
				case 31:
				{
					string prefix;
					if (!(prefix == ClipboardData.b("ὦѨݪ", num)))
					{
						num2 = 22;
						continue;
					}
					goto IL_0261;
				}
				case 32:
					num5 = this.ᜍ.ᜀ() - 1;
					num2 = 1;
					continue;
				case 33:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_04C9;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 34:
					if (this.NodeType == XmlNodeType.Element)
					{
						num2 = 35;
						continue;
					}
					goto IL_0270;
				case 35:
					goto IL_0564;
				case 36:
					if (!this.ᜨ.TryGetValue(prefix2, out text2))
					{
						num2 = 12;
						continue;
					}
					return text2;
				case 37:
					goto IL_02A0;
				case 38:
					if (text2 != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_0171;
				case 39:
					if (this.ᜨ.Count > 0)
					{
						num2 = 24;
						continue;
					}
					text2 = ClipboardData.b("䑦ᱨժ٬ŮṰѲ᭴", num);
					num2 = 37;
					continue;
				case 40:
				{
					string text;
					if (text != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_05C8;
				}
				case 41:
					num2 = 11;
					continue;
				case 42:
					goto IL_02BA;
				case 43:
					num2 = 18;
					continue;
				case 44:
					num2 = 41;
					continue;
				case 45:
				{
					if (num5 <= 0)
					{
						num2 = 27;
						continue;
					}
					spr\u20C0 spr_u20C = this.ᜍ.ᜂ(num5) as spr\u20C0;
					num2 = 2;
					continue;
				}
				case 46:
				{
					int num4;
					if (num4 >= 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_0171;
				}
				case 47:
				{
					if (num6 <= 0)
					{
						num2 = 10;
						continue;
					}
					spr\u20C0 spr_u20C2 = this.ᜍ.ᜂ(num6) as spr\u20C0;
					num2 = 9;
					continue;
				}
				case 48:
					if (this.NodeType == XmlNodeType.Element)
					{
						num2 = 32;
						continue;
					}
					goto IL_015C;
				case 49:
				{
					spr\u20C0 spr_u20C;
					if (spr_u20C.ᜀ == XmlNodeType.Element)
					{
						num2 = 13;
						continue;
					}
					goto IL_05C8;
				}
				case 50:
					goto IL_04C9;
				case 51:
					if (this.NodeType == XmlNodeType.Attribute)
					{
						num2 = 30;
						continue;
					}
					num2 = 48;
					continue;
				}
				if (this.ᜊ == State.Attr)
				{
					num2 = 43;
					continue;
				}
				goto IL_05FE;
				IL_0171:
				num6--;
				num2 = 20;
				continue;
				IL_023D:
				num2 = 45;
				continue;
				IL_0270:
				num2 = 36;
				continue;
				IL_02A0:
				this.ᜨ[prefix2] = text2;
				num2 = 42;
				continue;
				IL_036B:
				num2 = 47;
				continue;
				IL_0481:
				num2 = 51;
				continue;
				IL_04C9:
				num2 = 23;
				continue;
				IL_0564:
				text3 = ClipboardData.b("ὦѨݪ\u036cᱮ䭰", num) + prefix2;
				num6 = this.ᜍ.ᜀ() - 1;
				num2 = 0;
				continue;
				IL_05C8:
				num5--;
				num2 = 28;
				continue;
				IL_05FE:
				prefix2 = this.Prefix;
				num2 = 4;
			}
			IL_015C:
			return string.Empty;
			IL_0162:
			return ClipboardData.b("སᵨὪᵬ啮幰屲ɴv\u0e78啺\u0a7c䱾꾀\uec82\uf784\ue086Ꚉ릊붌뾎ꆐ벒\ued94殺\uf598\uf59a\uee9c낞", num);
			IL_025C:
			goto IL_015C;
			IL_0261:
			return ClipboardData.b("སᵨὪᵬ啮幰屲ɴv\u0e78啺\u0a7c䱾꾀\uec82\uf784\ue086Ꚉ펊삌쎎뺐ꊒ겔꺖ꆘ뒚\uf39cﺞ철욢횤\ud7a6좨좪좬", num);
			IL_02BA:
			return text2;
			IL_0324:
			return ClipboardData.b("སᵨὪᵬ啮幰屲ɴv\u0e78啺\u0a7c䱾꾀\uec82\uf784\ue086Ꚉ릊붌뾎ꆐ벒\ued94殺\uf598\uf59a\uee9c낞", num);
			IL_04A2:
			return string.Empty;
		}
		}
	}

	// Token: 0x060023F5 RID: 9205 RVA: 0x00244E04 File Offset: 0x00243E04
	public virtual string ᜨ()
	{
		string text2;
		for (;;)
		{
			string text = this.Name;
			int num = 7;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_00C8;
				case 1:
					goto IL_0044;
				case 2:
					num2 = text.IndexOf(':');
					if (true)
					{
					}
					num = 4;
					continue;
				case 3:
					if ((text2 = text) == null)
					{
						num = 6;
						continue;
					}
					return text2;
				case 4:
					if (num2 != -1)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C8;
						}
						if (false)
						{
						}
						num = 0;
						continue;
					}
					text = string.Empty;
					num = 5;
					continue;
				case 5:
					goto IL_0044;
				case 6:
					goto IL_00C1;
				case 7:
					if (text != null)
					{
						num = 2;
						continue;
					}
					goto IL_0044;
				}
				break;
				IL_0044:
				num = 3;
				continue;
				IL_00C8:
				text = text.Substring(0, num2);
				num = 1;
			}
		}
		IL_00C1:
		text2 = string.Empty;
		return text2;
	}

	// Token: 0x060023F6 RID: 9206 RVA: 0x00244EF4 File Offset: 0x00243EF4
	public virtual bool \u1733()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007C;
			case 2:
				if (true)
				{
				}
				num = 3;
				continue;
			case 3:
				if (this.ᜊ == State.AttrValue)
				{
					num = 0;
					continue;
				}
				goto IL_007E;
			}
			IL_002A:
			if (this.ᜊ == State.Attr)
			{
				break;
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
				num = 2;
				continue;
			}
			goto IL_002A;
		}
		return true;
		IL_007C:
		return true;
		IL_007E:
		return this.ᜎ.ᜁ != null;
	}

	// Token: 0x060023F7 RID: 9207 RVA: 0x00244F90 File Offset: 0x00243F90
	public virtual string \u1732()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				num = 2;
				continue;
			case 2:
				if (this.ᜊ == State.AttrValue)
				{
					num = 3;
					continue;
				}
				goto IL_0088;
			case 3:
				goto IL_0086;
			}
			IL_002A:
			if (this.ᜊ == State.Attr)
			{
				break;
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
				num = 1;
				continue;
			}
			goto IL_002A;
		}
		IL_0061:
		return this.ᜏ.ᜁ();
		IL_0086:
		goto IL_0061;
		IL_0088:
		return this.ᜎ.ᜁ;
	}

	// Token: 0x060023F8 RID: 9208 RVA: 0x00245030 File Offset: 0x00244030
	public virtual int \u1719()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_003B;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (this.ᜊ == State.AttrValue)
					{
						num = 2;
						continue;
					}
					goto IL_0096;
				}
				break;
			case 2:
				goto IL_0088;
			}
			IL_002A:
			if (this.ᜊ == State.Attr)
			{
				num = 0;
				continue;
			}
			if (true)
			{
			}
			num = 1;
			continue;
			goto IL_002A;
		}
		IL_003B:
		return this.ᜍ.ᜀ();
		IL_0088:
		return this.ᜍ.ᜀ() + 1;
		IL_0096:
		return this.ᜍ.ᜀ() - 1;
	}

	// Token: 0x060023F9 RID: 9209 RVA: 0x002450E0 File Offset: 0x002440E0
	public virtual string \u1739()
	{
		while (!(this.ᜑ == null))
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
				return this.ᜑ.AbsoluteUri;
			}
		}
		return "";
	}

	// Token: 0x060023FA RID: 9210 RVA: 0x0024513C File Offset: 0x0024413C
	public virtual bool \u1714()
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_008E;
			case 1:
				num = 3;
				continue;
			case 2:
				num = 4;
				continue;
			case 3:
				if (this.ᜊ == State.AttrValue)
				{
					num = 0;
					continue;
				}
				return false;
			case 4:
				if (this.ᜊ != State.Attr)
				{
					num = 1;
					continue;
				}
				goto IL_005F;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005F;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (true)
			{
			}
			if (this.ᜊ == State.Markup)
			{
				break;
			}
			num = 2;
		}
		IL_005F:
		return this.ᜎ.ᜄ;
		IL_008E:
		goto IL_005F;
	}

	// Token: 0x060023FB RID: 9211 RVA: 0x002451F8 File Offset: 0x002441F8
	public virtual bool ᜟ()
	{
		int num = 0;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 1:
				if (this.ᜊ == State.AttrValue)
				{
					num = 2;
					continue;
				}
				return false;
			case 2:
				goto IL_0086;
			case 3:
				num = 1;
				continue;
			}
			IL_0032:
			if (this.ᜊ == State.Attr)
			{
				break;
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
				num = 3;
				continue;
			}
			goto IL_0032;
		}
		IL_0061:
		return this.ᜏ.ᜀ();
		IL_0086:
		goto IL_0061;
	}

	// Token: 0x060023FC RID: 9212 RVA: 0x00245290 File Offset: 0x00244290
	public virtual char ᜩ()
	{
		while (this.ᜏ != null)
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
				return this.ᜏ.ᜂ;
			}
		}
		return '\0';
	}

	// Token: 0x060023FD RID: 9213 RVA: 0x002452E4 File Offset: 0x002442E4
	public virtual XmlSpace \u1718()
	{
		XmlSpace xmlSpace;
		for (;;)
		{
			for (;;)
			{
				int num = this.ᜍ.ᜀ() - 1;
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
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return XmlSpace.None;
						case 1:
							goto IL_00A2;
						case 2:
						{
							if (num <= 1)
							{
								num2 = 0;
								continue;
							}
							spr\u20C0 spr_u20C = (spr\u20C0)this.ᜍ.ᜂ(num);
							xmlSpace = spr_u20C.ᜂ;
							num2 = 3;
							continue;
						}
						case 3:
							if (xmlSpace != XmlSpace.None)
							{
								num2 = 4;
								continue;
							}
							num--;
							num2 = 5;
							continue;
						case 4:
							return xmlSpace;
						case 5:
							goto IL_00A2;
						}
						break;
						IL_00A2:
						if (true)
						{
						}
						num2 = 2;
					}
					break;
				}
				}
			}
		}
		return xmlSpace;
	}

	// Token: 0x060023FE RID: 9214 RVA: 0x002453B8 File Offset: 0x002443B8
	public virtual string \u1734()
	{
		string text;
		for (;;)
		{
			for (;;)
			{
				int num = this.ᜍ.ᜀ() - 1;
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
						{
							if (num <= 1)
							{
								if (true)
								{
								}
								num2 = 5;
								continue;
							}
							spr\u20C0 spr_u20C = (spr\u20C0)this.ᜍ.ᜂ(num);
							text = spr_u20C.ᜃ;
							num2 = 2;
							continue;
						}
						case 1:
							goto IL_00A2;
						case 2:
							if (text != null)
							{
								num2 = 4;
								continue;
							}
							num--;
							num2 = 1;
							continue;
						case 3:
							goto IL_00A2;
						case 4:
							return text;
						case 5:
							goto IL_00C4;
						}
						break;
						IL_00A2:
						num2 = 0;
					}
					break;
				}
				}
			}
		}
		return text;
		IL_00C4:
		return string.Empty;
	}

	// Token: 0x060023FF RID: 9215 RVA: 0x00245490 File Offset: 0x00244490
	public WhitespaceHandling ᜢ()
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

	// Token: 0x06002400 RID: 9216 RVA: 0x002454D4 File Offset: 0x002444D4
	public void ᜀ(WhitespaceHandling A_0)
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
		this.ᜥ = A_0;
	}

	// Token: 0x06002401 RID: 9217 RVA: 0x00245518 File Offset: 0x00244518
	public virtual int ᜥ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 6;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CF;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
				break;
			case 3:
				goto IL_0068;
			case 4:
				if (this.ᜎ.ᜀ == XmlNodeType.DocumentType)
				{
					num = 3;
					continue;
				}
				goto IL_00E9;
			case 5:
				if (this.ᜎ.ᜀ != XmlNodeType.Element)
				{
					num = 1;
					continue;
				}
				goto IL_00D1;
			case 6:
				if (this.ᜊ == State.AttrValue)
				{
					num = 7;
					continue;
				}
				num = 5;
				continue;
			case 7:
				goto IL_00CF;
			}
			if (this.ᜊ == State.Attr)
			{
				goto IL_00DD;
			}
			num = 0;
		}
		IL_0068:
		goto IL_00D1;
		IL_00CF:
		goto IL_00DD;
		IL_00D1:
		return this.ᜎ.ᜀ();
		IL_00DD:
		return this.ᜎ.ᜀ();
		IL_00E9:
		if (true)
		{
		}
		return 0;
	}

	// Token: 0x06002402 RID: 9218 RVA: 0x00245618 File Offset: 0x00244618
	public virtual string ᜌ(string A_0)
	{
		int num = 3;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0067;
			case 1:
				num2 = this.ᜎ.ᜀ(A_0);
				num = 2;
				continue;
			case 2:
				if (num2 >= 0)
				{
					goto IL_005F;
				}
				goto IL_00B5;
			case 4:
				if (true)
				{
				}
				num = 5;
				continue;
			case 5:
				if (this.ᜊ == State.AttrValue)
				{
					goto IL_00B5;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005F;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			if (this.ᜊ != State.Attr)
			{
				num = 4;
				continue;
			}
			goto IL_00B5;
			IL_005F:
			num = 0;
		}
		IL_0067:
		return this.GetAttribute(num2);
		IL_00B5:
		return null;
	}

	// Token: 0x06002403 RID: 9219 RVA: 0x002456DC File Offset: 0x002446DC
	public virtual string ᜂ(string A_0, string A_1)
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
		return this.GetAttribute(A_0);
	}

	// Token: 0x06002404 RID: 9220 RVA: 0x00245720 File Offset: 0x00244720
	public virtual string ᜂ(int A_0)
	{
		int num = 7;
		int num2 = 3;
		spr\u245C spr_u245C;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				goto IL_0076;
			case 2:
				if (this.ᜊ == State.AttrValue)
				{
					goto IL_00BC;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006E;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 4:
				if (spr_u245C != null)
				{
					goto IL_006E;
				}
				goto IL_00BC;
			case 5:
				spr_u245C = this.ᜎ.ᜀ(A_0);
				num2 = 4;
				continue;
			}
			if (this.ᜊ != State.Attr)
			{
				if (true)
				{
				}
				num2 = 0;
				continue;
			}
			goto IL_00BC;
			IL_006E:
			num2 = 1;
		}
		IL_0076:
		return spr_u245C.ᜁ();
		IL_00BC:
		throw new ArgumentOutOfRangeException(ClipboardData.b("Ѭ", num));
	}

	// Token: 0x06002405 RID: 9221 RVA: 0x002457FC File Offset: 0x002447FC
	public virtual string ᜁ(int A_0)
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
		return this.GetAttribute(A_0);
	}

	// Token: 0x06002406 RID: 9222 RVA: 0x00245840 File Offset: 0x00244840
	public virtual string ᜊ(string A_0)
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
		return this.GetAttribute(A_0);
	}

	// Token: 0x06002407 RID: 9223 RVA: 0x00245884 File Offset: 0x00244884
	public virtual string ᜁ(string A_0, string A_1)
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
		return this.GetAttribute(A_0, A_1);
	}

	// Token: 0x06002408 RID: 9224 RVA: 0x002458C8 File Offset: 0x002448C8
	public virtual bool ᜈ(string A_0)
	{
		int num;
		for (;;)
		{
			if (true)
			{
			}
			num = this.ᜎ.ᜀ(A_0);
			if (num >= 0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_003A;
			}
		}
		this.MoveToAttribute(num);
		return true;
		IL_003A:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06002409 RID: 9225 RVA: 0x00245920 File Offset: 0x00244920
	public virtual bool ᜀ(string A_0, string A_1)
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
		return this.MoveToAttribute(A_0);
	}

	// Token: 0x0600240A RID: 9226 RVA: 0x00245964 File Offset: 0x00244964
	public virtual void ᜀ(int A_0)
	{
		int num = 3;
		for (;;)
		{
			spr\u245C spr_u245C = this.ᜎ.ᜀ(A_0);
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
						goto IL_00D8;
					default:
						if (false)
						{
						}
						this.ᜎ.ᜇ = this.ᜊ;
						num2 = 5;
						continue;
					}
					break;
				case 1:
					num2 = 4;
					continue;
				case 2:
					if (this.ᜊ != State.Attr)
					{
						goto IL_00D8;
					}
					goto IL_00E5;
				case 3:
					if (spr_u245C != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_00ED;
				case 4:
					if (this.ᜊ != State.AttrValue)
					{
						num2 = 0;
						continue;
					}
					goto IL_00E5;
				case 5:
					goto IL_006B;
				case 6:
					this.ᜐ = A_0;
					this.ᜏ = spr_u245C;
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				break;
				IL_00D8:
				num2 = 1;
			}
		}
		IL_006B:
		IL_00E5:
		this.ᜊ = State.Attr;
		return;
		IL_00ED:
		throw new ArgumentOutOfRangeException(ClipboardData.b("h", num));
	}

	// Token: 0x0600240B RID: 9227 RVA: 0x00245A74 File Offset: 0x00244A74
	public virtual bool ᜠ()
	{
		for (;;)
		{
			if (true)
			{
			}
			if (this.ᜎ.ᜀ() > 0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0037;
			}
		}
		this.MoveToAttribute(0);
		return true;
		IL_0037:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x0600240C RID: 9228 RVA: 0x00245ACC File Offset: 0x00244ACC
	public virtual bool \u1717()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_008F;
			case 1:
				if (this.ᜊ != State.AttrValue)
				{
					num = 0;
					continue;
				}
				goto IL_003B;
			case 2:
				if (this.ᜐ < this.ᜎ.ᜀ() - 1)
				{
					num = 4;
					continue;
				}
				return false;
			case 4:
				goto IL_0060;
			case 5:
				num = 1;
				continue;
			}
			if (this.ᜊ != State.Attr)
			{
				num = 5;
				continue;
			}
			IL_003B:
			num = 2;
		}
		IL_0060:
		this.MoveToAttribute(this.ᜐ + 1);
		return true;
		IL_008F:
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
			break;
		}
		return this.MoveToFirstAttribute();
	}

	// Token: 0x0600240D RID: 9229 RVA: 0x00245BA0 File Offset: 0x00244BA0
	public virtual bool ᜱ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜊ == State.AttrValue)
				{
					num = 2;
					continue;
				}
				goto IL_0099;
			case 2:
				goto IL_0097;
			case 3:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0057;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (this.ᜊ == State.Attr)
			{
				break;
			}
			num = 3;
		}
		IL_0057:
		this.ᜊ = this.ᜎ.ᜇ;
		this.ᜏ = null;
		return true;
		IL_0097:
		goto IL_0057;
		IL_0099:
		return this.ᜎ.ᜀ == XmlNodeType.Element;
	}

	// Token: 0x0600240E RID: 9230 RVA: 0x00245C54 File Offset: 0x00244C54
	public bool ᜎ()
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
		return this.\u171A;
	}

	// Token: 0x0600240F RID: 9231 RVA: 0x00245C98 File Offset: 0x00244C98
	public Encoding \u1737()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006A;
			case 1:
				if (true)
				{
				}
				this.ᜈ();
				goto IL_0062;
			}
			if (this.ᜉ != null)
			{
				break;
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
				num = 1;
				continue;
			}
			IL_0062:
			num = 0;
		}
		IL_006A:
		return this.ᜉ.ᜏ();
	}

	// Token: 0x06002410 RID: 9232 RVA: 0x00245D1C File Offset: 0x00244D1C
	private void ᜈ()
	{
		int num = 8;
		for (;;)
		{
			this.ᜀ(this.ᜑ);
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜠ != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_01DC;
				case 1:
					goto IL_009A;
				case 2:
					goto IL_01DA;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008D;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_0075;
					}
					break;
				case 4:
					this.ᜑ = this.ᜉ.ᜁ();
					num2 = 3;
					continue;
				case 5:
					if (this.ᜮ() != null)
					{
						num2 = 10;
						continue;
					}
					num2 = 0;
					continue;
				case 6:
					if (this.ᜉ.ᜉ())
					{
						goto IL_008D;
					}
					return;
				case 7:
					goto IL_009A;
				case 8:
					this.ᜤ = ClipboardData.b("♭⑯㽱㡳", num);
					this.ᜀ(this.ᜑ);
					num2 = 2;
					continue;
				case 9:
					num2 = 13;
					continue;
				case 10:
					this.ᜉ = new spr\u251B(ClipboardData.b("䵭ᑯᵱ\u1773\u0375ᕷόቻ\u0a7d", num), null, this.\u171C, this.ᜟ);
					num2 = 1;
					continue;
				case 11:
					this.ᜉ = new spr\u251B(ClipboardData.b("䵭ᑯᵱ\u1773\u0375ᕷόቻ\u0a7d", num), null, this.ᜠ, this.ᜟ);
					num2 = 7;
					continue;
				case 12:
					if (this.ᜉ.ᜁ() != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0075;
				case 13:
					if (this.ᜈ == null)
					{
						num2 = 8;
						continue;
					}
					return;
				}
				break;
				IL_0075:
				num2 = 6;
				continue;
				IL_008D:
				num2 = 9;
				continue;
				IL_009A:
				this.ᜉ.ᜀ(this.ᜎ());
				this.ᜉ.ᜀ(null, this.ᜑ);
				num2 = 12;
			}
		}
		IL_01DA:
		return;
		IL_01DC:
		throw new InvalidOperationException(ClipboardData.b("㝭Ὧݱ味᭵൷ॹࡻ幽\uf37f\uf281\ue183\ue585\ue187\uec89\uf58b꺍憐ﲑ\ue493\ue395\uec97몙鍊\uf79d풟쪡솣풥袧\udca9얫쾭邯缾욳펵\udeb7骹펻첽\ue0bf证\uaac3뛅뷇뻉鿋뫍ꋏ럑뗓믕\uf8d7\uaad9껛뇝郟蟡難鋥臧迩鿫", num));
	}

	// Token: 0x06002411 RID: 9233 RVA: 0x00245F5C File Offset: 0x00244F5C
	public virtual bool ᜫ()
	{
		int num = 7;
		int num2 = 30;
		for (;;)
		{
			bool flag;
			switch (num2)
			{
			case 0:
				goto IL_03D4;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_03D4;
				default:
					if (false)
					{
					}
					this.ᜉ.ᜃ();
					this.ᜉ = this.ᜉ.ᜑ();
					num2 = 37;
					continue;
				}
				break;
			case 2:
				num2 = 25;
				continue;
			case 3:
				this.ᜎ.ᜀ = XmlNodeType.Whitespace;
				num2 = 31;
				continue;
			case 4:
				goto IL_0467;
			case 5:
				goto IL_0586;
			case 6:
				if (this.\u1717 != null)
				{
					num2 = 47;
					continue;
				}
				num2 = 20;
				continue;
			case 7:
			{
				if (flag)
				{
					num2 = 34;
					continue;
				}
				State state = this.ᜊ;
				num2 = 27;
				continue;
			}
			case 8:
				goto IL_0387;
			case 9:
				this.ᜊ = State.Eof;
				num2 = 40;
				continue;
			case 10:
				if (this.ᜎ.ᜄ)
				{
					num2 = 46;
					continue;
				}
				goto IL_0488;
			case 11:
				if (flag)
				{
					num2 = 57;
					continue;
				}
				goto IL_077D;
			case 12:
				if (this.ᜎ())
				{
					num2 = 2;
					continue;
				}
				return true;
			case 13:
				goto IL_0488;
			case 14:
				num2 = 60;
				continue;
			case 15:
				if (true)
				{
				}
				this.ᜈ();
				num2 = 67;
				continue;
			case 16:
				if (this.ᜎ.ᜈ)
				{
					num2 = 5;
					continue;
				}
				flag = false;
				num2 = 32;
				continue;
			case 17:
				if (this.ᜎ.ᜀ == XmlNodeType.Whitespace)
				{
					num2 = 41;
					continue;
				}
				goto IL_077D;
			case 18:
				if (string.Equals(this.ᜌ, this.ᜎ.ᜅ, StringComparison.OrdinalIgnoreCase))
				{
					num2 = 39;
					continue;
				}
				this.ᜊ();
				flag = true;
				num2 = 64;
				continue;
			case 19:
				goto IL_0387;
			case 20:
				if (this.ᜎ.ᜀ == XmlNodeType.Document)
				{
					num2 = 9;
					continue;
				}
				goto IL_0801;
			case 21:
				goto IL_0801;
			case 22:
				goto IL_0467;
			case 23:
				goto IL_0387;
			case 24:
				this.ᜊ = State.Markup;
				num2 = 6;
				continue;
			case 25:
				if (this.NodeType == XmlNodeType.Element)
				{
					num2 = 58;
					continue;
				}
				goto IL_0272;
			case 26:
				goto IL_0272;
			case 27:
			{
				State state;
				switch (state)
				{
				case State.Initial:
					this.ᜊ = State.Markup;
					this.ᜉ.ᜂ();
					num2 = 38;
					continue;
				case State.Markup:
					goto IL_0387;
				case State.EndTag:
					num2 = 18;
					continue;
				case State.Attr:
				case State.AttrValue:
					this.ᜊ = State.Markup;
					num2 = 19;
					continue;
				case State.Text:
					this.ᜊ();
					num2 = 8;
					continue;
				case State.PartialTag:
					this.ᜊ();
					this.ᜊ = State.Markup;
					flag = this.ᜁ(this.ᜋ);
					num2 = 22;
					continue;
				case State.AutoClose:
					this.ᜊ();
					num2 = 44;
					continue;
				case State.CData:
					flag = this.ᜀ();
					num2 = 54;
					continue;
				case State.PartialText:
					num2 = 48;
					continue;
				case State.PseudoStartTag:
					flag = this.ᜀ('<');
					num2 = 56;
					continue;
				case State.Eof:
					goto IL_035F;
				default:
					num2 = 35;
					continue;
				}
				break;
			}
			case 28:
				if (this.ᜥ == WhitespaceHandling.None)
				{
					num2 = 43;
					continue;
				}
				goto IL_077D;
			case 29:
				if (this.NodeType != XmlNodeType.Text)
				{
					num2 = 49;
					continue;
				}
				goto IL_01EE;
			case 31:
				goto IL_079B;
			case 32:
				goto IL_04D3;
			case 33:
				if (!this.\u1715)
				{
					num2 = 52;
					continue;
				}
				return true;
			case 34:
				num2 = 33;
				continue;
			case 35:
				num2 = 51;
				continue;
			case 36:
				num2 = 50;
				continue;
			case 37:
				goto IL_0467;
			case 38:
				goto IL_0387;
			case 39:
				this.ᜊ();
				this.ᜊ = State.Markup;
				num2 = 23;
				continue;
			case 40:
				goto IL_035F;
			case 41:
				num2 = 28;
				continue;
			case 42:
				goto IL_0467;
			case 43:
				flag = false;
				num2 = 63;
				continue;
			case 44:
				if (this.ᜍ.ᜀ() <= this.\u1718)
				{
					num2 = 24;
					continue;
				}
				goto IL_0801;
			case 45:
				goto IL_0467;
			case 46:
				this.ᜊ();
				num2 = 13;
				continue;
			case 47:
				this.ᜂ(this.\u1717);
				this.\u1717 = null;
				this.ᜊ = State.Markup;
				num2 = 21;
				continue;
			case 48:
				if (this.ᜀ(this.ᜉ.ᜎ(), false))
				{
					num2 = 3;
					continue;
				}
				goto IL_079B;
			case 49:
				num2 = 62;
				continue;
			case 50:
				if (this.ᜍ.ᜀ() > 1)
				{
					num2 = 61;
					continue;
				}
				goto IL_04D3;
			case 51:
				goto IL_0467;
			case 52:
				num2 = 59;
				continue;
			case 53:
				if (this.ᜉ.ᜑ() != null)
				{
					num2 = 1;
					continue;
				}
				return false;
			case 54:
				goto IL_0467;
			case 55:
				num2 = 29;
				continue;
			case 56:
				goto IL_0467;
			case 57:
				num2 = 17;
				continue;
			case 58:
				num2 = 65;
				continue;
			case 59:
				if (this.NodeType != XmlNodeType.Element)
				{
					num2 = 55;
					continue;
				}
				goto IL_01EE;
			case 60:
				if (this.ᜊ == State.Eof)
				{
					num2 = 36;
					continue;
				}
				goto IL_04D3;
			case 61:
				goto IL_0400;
			case 62:
				if (this.NodeType == XmlNodeType.CDATA)
				{
					num2 = 0;
					continue;
				}
				return true;
			case 63:
				goto IL_077D;
			case 64:
				goto IL_0467;
			case 65:
				if (!string.Equals(this.LocalName, ClipboardData.b("լ\u1b6eᱰὲ", num), StringComparison.OrdinalIgnoreCase))
				{
					num2 = 26;
					continue;
				}
				return true;
			case 66:
				goto IL_02C7;
			case 67:
				goto IL_0560;
			case 68:
				if (!flag)
				{
					num2 = 14;
					continue;
				}
				goto IL_04D3;
			}
			if (this.ᜉ == null)
			{
				num2 = 15;
				continue;
			}
			goto IL_0560;
			IL_01EE:
			this.\u1715 = true;
			num2 = 12;
			continue;
			IL_03D4:
			goto IL_01EE;
			IL_0272:
			this.ᜎ.ᜇ = this.ᜊ;
			spr\u20C0 spr_u20C = this.ᜀ(ClipboardData.b("լ\u1b6eᱰὲ", num), XmlNodeType.Element, null);
			this.ᜋ();
			this.ᜎ = spr_u20C;
			spr_u20C.ᜈ = true;
			spr_u20C.ᜄ = false;
			this.ᜊ = State.Markup;
			num2 = 66;
			continue;
			IL_035F:
			num2 = 53;
			continue;
			IL_0387:
			num2 = 10;
			continue;
			IL_0467:
			num2 = 11;
			continue;
			IL_0488:
			flag = this.ᜇ();
			num2 = 4;
			continue;
			IL_04D3:
			num2 = 7;
			continue;
			IL_0560:
			num2 = 16;
			continue;
			IL_077D:
			num2 = 68;
			continue;
			IL_079B:
			flag = true;
			num2 = 45;
			continue;
			IL_0801:
			flag = true;
			num2 = 42;
		}
		return false;
		IL_02C7:
		return true;
		IL_0400:
		this.\u1718 = 1;
		this.ᜊ = State.AutoClose;
		this.ᜎ = this.ᜉ();
		return true;
		IL_0586:
		this.ᜎ.ᜈ = false;
		this.ᜎ = this.ᜉ();
		this.ᜊ = this.ᜎ.ᜇ;
		return true;
	}

	// Token: 0x06002412 RID: 9234 RVA: 0x00246780 File Offset: 0x00245780
	private bool ᜇ()
	{
		char c;
		for (;;)
		{
			IL_0034:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0148:
				if (this.ᜎ.ᜆ == null)
				{
					goto IL_0073;
				}
				num = 8;
				break;
			default:
				if (false)
				{
				}
				c = this.ᜉ.ᜎ();
				num = 10;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					goto IL_0071;
				case 1:
					if (this.ᜀ(c, true))
					{
						num = 6;
						continue;
					}
					return true;
				case 2:
					goto IL_0105;
				case 3:
					goto IL_0138;
				case 4:
					if (this.ᜎ.ᜆ.ᜀ().ᜀ() == DeclaredContent.CDATA)
					{
						num = 3;
						continue;
					}
					goto IL_0073;
				case 5:
					if (true)
					{
					}
					num = 7;
					continue;
				case 6:
					this.ᜎ.ᜀ = XmlNodeType.Whitespace;
					num = 2;
					continue;
				case 7:
					goto IL_0148;
				case 8:
					num = 4;
					continue;
				case 9:
					if (c != '\uffff')
					{
						num = 5;
						continue;
					}
					goto IL_0165;
				case 10:
					if (c == '<')
					{
						num = 0;
						continue;
					}
					num = 9;
					continue;
				}
				goto IL_0034;
			}
			IL_0073:
			num = 1;
			goto IL_0002;
		}
		IL_0071:
		c = this.ᜉ.ᜂ();
		return this.ᜁ(c);
		IL_0105:
		return true;
		IL_0138:
		this.ᜋ = '\0';
		this.ᜊ = State.CData;
		return false;
		IL_0165:
		this.ᜊ = State.Eof;
		return false;
	}

	// Token: 0x06002413 RID: 9235 RVA: 0x002468FC File Offset: 0x002458FC
	private bool ᜁ(char A_0)
	{
		int num = 2;
		int num2 = 22;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 != '_')
				{
					num2 = 21;
					continue;
				}
				goto IL_02EC;
			case 1:
				goto IL_016F;
			case 2:
				this.ᜂ();
				num2 = 8;
				continue;
			case 3:
				if (!char.IsLetter(A_0))
				{
					num2 = 13;
					continue;
				}
				goto IL_02EC;
			case 4:
				if (A_0 == '-')
				{
					num2 = 18;
					continue;
				}
				num2 = 15;
				continue;
			case 5:
				goto IL_02C6;
			case 6:
				A_0 = this.ᜉ.ᜂ();
				num2 = 4;
				continue;
			case 7:
				if (A_0 == '/')
				{
					num2 = 1;
					continue;
				}
				goto IL_03C3;
			case 8:
				if (this.GetAttribute(ClipboardData.b("㭧㍩㽫㩭㕯㽱", num)) == null)
				{
					num2 = 16;
					continue;
				}
				goto IL_02C6;
			case 9:
				goto IL_0110;
			case 10:
				if (this.ᜧ)
				{
					num2 = 17;
					continue;
				}
				goto IL_0142;
			case 11:
				if (A_0 == '!')
				{
					num2 = 6;
					continue;
				}
				num2 = 14;
				continue;
			case 12:
				if (this.GetAttribute(ClipboardData.b("㡧㽩\u2e6b≭㥯ㅱ", num)) != null)
				{
					num2 = 19;
					continue;
				}
				goto IL_02C6;
			case 13:
				goto IL_01ED;
			case 14:
				if (A_0 == '?')
				{
					num2 = 9;
					continue;
				}
				num2 = 7;
				continue;
			case 15:
				if (A_0 == '[')
				{
					num2 = 24;
					continue;
				}
				num2 = 0;
				continue;
			case 16:
				num2 = 12;
				continue;
			case 17:
				return false;
			case 18:
				goto IL_013D;
			case 19:
				this.ᜎ.ᜀ(ClipboardData.b("㭧㍩㽫㩭㕯㽱", num), "", '"', this.ᜦ == CaseFolding.None);
				num2 = 5;
				continue;
			case 20:
				if (true)
				{
				}
				if (string.Equals(text, ClipboardData.b("Ⱨ╩⽫㩭⥯≱ㅳ", num), StringComparison.OrdinalIgnoreCase))
				{
					num2 = 2;
					continue;
				}
				goto IL_027B;
			case 21:
				goto IL_01CC;
			case 23:
				goto IL_008D;
			case 24:
				goto IL_00F0;
			}
			if (A_0 == '%')
			{
				num2 = 23;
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
				num2 = 11;
				continue;
			}
			IL_01CC:
			num2 = 3;
			continue;
			IL_02C6:
			num2 = 10;
			continue;
			IL_02EC:
			text = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("䡧捩慫摭乯乱", num), false);
			num2 = 20;
		}
		IL_008D:
		return this.ᜅ();
		IL_00F0:
		return this.ᜃ();
		IL_0110:
		this.ᜉ.ᜂ();
		return this.ᜁ();
		IL_013D:
		return this.ᜄ();
		IL_0142:
		this.ᜎ.ᜀ = XmlNodeType.DocumentType;
		return true;
		IL_016F:
		return this.ᜆ();
		IL_01ED:
		string text2 = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("㩧ཀྵཫŭٯ\u1771ٳήᙷᵹ", num), ClipboardData.b("噧", num));
		this.ᜀ(ClipboardData.b("Ⅷ൩ɫŭɯ\u1b71\u1a73ᅵ塷፹ቻࡽ\ue17f\uee81\ued83\ue285ꢇ\ue789\ued8bﲍﮏ\ue791\ue493뚕뾗ꚙ붛", num) + text2 + ClipboardData.b("噧", num), new string[0]);
		return false;
		IL_027B:
		this.ᜀ(ClipboardData.b("Ⅷѩ\u1a6b\u0f6dᱯ\u1b71\u1073噵ᱷόύች\ue17f\uf081\ue583\uf285\ue187\ue589\ue28b꺍랏꺑떓\ued95ꢗ\ue799늛낝躟薡誣蚥袧\uefa9풫\udead햯톱삳\udfb5횷\uddb9鲻馽ﲿ\ue3c1胃觅诇黉闋黍闏\uf5d1\uf4d3맕뛗뛙ꗛ\uf0dd", num), new string[] { text });
		this.ᜉ.ᜀ(null, ClipboardData.b("㩧ཀྵཫŭٯ\u1771ٳήᙷᵹ", num), ClipboardData.b("噧", num));
		return false;
		IL_03C3:
		return this.ᜀ(A_0);
	}

	// Token: 0x06002414 RID: 9236 RVA: 0x00246CD4 File Offset: 0x00245CD4
	private string ᜃ(string A_0)
	{
		if (true)
		{
		}
		string text;
		for (;;)
		{
			text = this.ᜉ.ᜀ(this.\u1712, A_0, false);
			CaseFolding caseFolding = this.ᜦ;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return text;
				case 1:
					return text;
				case 2:
					num = 1;
					continue;
				case 3:
					switch (caseFolding)
					{
					case CaseFolding.ToUpper:
						text = text.ToUpperInvariant();
						num = 0;
						continue;
					case CaseFolding.ToLower:
						text = text.ToLowerInvariant();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					default:
						num = 2;
						continue;
					}
					break;
				case 4:
					return text;
				}
				break;
			}
		}
		return text;
	}

	// Token: 0x06002415 RID: 9237 RVA: 0x00246DA0 File Offset: 0x00245DA0
	private static bool ᜂ(string A_0)
	{
		bool flag;
		try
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
			XmlConvert.VerifyName(A_0);
			flag = true;
		}
		catch (XmlException)
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06002416 RID: 9238 RVA: 0x00246DFC File Offset: 0x00245DFC
	private bool ᜀ(char A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			spr\u20C0 spr_u20C;
			for (;;)
			{
				string text = null;
				int num2 = 28;
				for (;;)
				{
					string text3;
					char c;
					switch (num2)
					{
					case 0:
						this.ᜉ.ᜂ();
						A_0 = this.ᜉ.ᜌ();
						if (true)
						{
						}
						num2 = 36;
						continue;
					case 1:
						goto IL_04B9;
					case 2:
						goto IL_02ED;
					case 3:
						num2 = 52;
						continue;
					case 4:
					{
						string text2 = ClipboardData.b("䭪摬扮筰䵲", num);
						text3 = this.ᜉ.ᜀ(this.\u1712, text2, false);
						num2 = 11;
						continue;
					}
					case 5:
						num2 = 38;
						continue;
					case 6:
					{
						string text4;
						if (sprὂ.ᜀ(text4))
						{
							num2 = 24;
							continue;
						}
						goto IL_02ED;
					}
					case 7:
					{
						if (A_0 == '<')
						{
							num2 = 26;
							continue;
						}
						string text4 = this.ᜃ(ClipboardData.b("䭪摬扮筰乲剴啶噸䕺", num));
						A_0 = this.ᜉ.ᜌ();
						num2 = 23;
						continue;
					}
					case 8:
						if (ClipboardData.b("䭪摬扮筰乲婴䥶䕸", num).IndexOf(A_0) >= 0)
						{
							num2 = 1;
							continue;
						}
						text = this.ᜃ(ClipboardData.b("䭪摬扮筰乲婴䥶䕸", num));
						num2 = 42;
						continue;
					case 9:
						if (A_0 != '=')
						{
							num2 = 30;
							continue;
						}
						goto IL_076F;
					case 10:
						if (A_0 != '"')
						{
							num2 = 13;
							continue;
						}
						goto IL_076F;
					case 11:
						goto IL_01F7;
					case 12:
						goto IL_026A;
					case 13:
						num2 = 34;
						continue;
					case 14:
						goto IL_01F7;
					case 15:
						goto IL_026A;
					case 16:
						goto IL_045E;
					case 17:
						goto IL_02ED;
					case 18:
					{
						string text4;
						if (!string.Equals(text4, ClipboardData.b("偪", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 25;
							continue;
						}
						goto IL_05D1;
					}
					case 19:
						goto IL_07F3;
					case 20:
						num2 = 39;
						continue;
					case 21:
						goto IL_05D1;
					case 22:
						goto IL_03ED;
					case 23:
					{
						string text4;
						if (!string.Equals(text4, ClipboardData.b("䝪", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 20;
							continue;
						}
						goto IL_05D1;
					}
					case 24:
						num2 = 56;
						continue;
					case 25:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0265;
						default:
							if (false)
							{
							}
							text3 = null;
							c = '\0';
							num2 = 9;
							continue;
						}
						break;
					case 26:
						this.ᜀ(ClipboardData.b("㡪ᥬ\u0e6eͰݲ啴Ͷᡸᱺ嵼塾婢뎂\uf884ꂆꦈ\ue28aﺌ꾎ﲐ朗\ue694\ue496\uf098\uf59a煮뾞蚠鶢芤", num), new string[] { text });
						num2 = 15;
						continue;
					case 27:
						goto IL_06EB;
					case 28:
						if (this.ᜊ != State.PseudoStartTag)
						{
							num2 = 33;
							continue;
						}
						this.ᜊ = State.Markup;
						num2 = 27;
						continue;
					case 29:
						num2 = 18;
						continue;
					case 30:
						num2 = 10;
						continue;
					case 31:
						num2 = 48;
						continue;
					case 32:
						goto IL_05D1;
					case 33:
						num2 = 8;
						continue;
					case 34:
						if (A_0 == '\'')
						{
							num2 = 53;
							continue;
						}
						goto IL_01F7;
					case 35:
						goto IL_076A;
					case 36:
						goto IL_04FE;
					case 37:
						this.ᜉ.ᜀ(ClipboardData.b("㹪\u036c੮॰Ͳ\u1074ᑶ൸Ṻ\u197c彾쒀첂쎄Ꞇ麗\uea8aﾌﲎ\uf890ﶒ\uf294랖\uea98\uef9aﲜ\ued9e햠莢톤욦캨讪説풮膰캲銴", num), text);
						num2 = 16;
						continue;
					case 38:
						if (A_0 == '"')
						{
							num2 = 22;
							continue;
						}
						num2 = 57;
						continue;
					case 39:
					{
						string text4;
						if (!string.Equals(text4, ClipboardData.b("噪", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 51;
							continue;
						}
						goto IL_05D1;
					}
					case 40:
						if (A_0 == '>')
						{
							num2 = 49;
							continue;
						}
						goto IL_045E;
					case 41:
						if (A_0 == '=')
						{
							num2 = 0;
							continue;
						}
						goto IL_04FE;
					case 42:
						goto IL_06EB;
					case 43:
						spr_u20C.ᜄ = true;
						A_0 = this.ᜉ.ᜂ();
						num2 = 58;
						continue;
					case 44:
						if (this.Depth == 1)
						{
							num2 = 31;
							continue;
						}
						goto IL_07F8;
					case 45:
						if (A_0 != '\uffff')
						{
							num2 = 3;
							continue;
						}
						goto IL_026A;
					case 46:
					{
						string text4;
						if (!string.Equals(text4, ClipboardData.b("兪", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 29;
							continue;
						}
						goto IL_05D1;
					}
					case 47:
						goto IL_0688;
					case 48:
						if (this.\u1719 == 1)
						{
							num2 = 35;
							continue;
						}
						this.\u1719++;
						num2 = 47;
						continue;
					case 49:
						this.ᜉ.ᜂ();
						num2 = 61;
						continue;
					case 50:
					{
						string text4;
						this.ᜀ(ClipboardData.b("⽪ᡬὮᵰ\u1a72ᙴᙶ൸Ṻ嵼Ṿ\uf580\uf782\uf784\uee86\ueb88ﺊ歷\uea8e놐뒒\uee94Ꞗ\ue498벚붜\uf69e욠춢쪤햦첨쾪", num), new string[] { text4 });
						num2 = 2;
						continue;
					}
					case 51:
						goto IL_0265;
					case 52:
						if (A_0 == '>')
						{
							num2 = 12;
							continue;
						}
						num2 = 60;
						continue;
					case 53:
						goto IL_076F;
					case 54:
						if (A_0 != '\'')
						{
							num2 = 5;
							continue;
						}
						goto IL_03ED;
					case 55:
						if (A_0 == '\uffff')
						{
							num2 = 37;
							continue;
						}
						num2 = 40;
						continue;
					case 56:
					{
						spr\u20C0 spr_u20C2 = spr_u20C;
						string text4;
						string text5 = text4;
						string text6;
						if ((text6 = text3) == null)
						{
							text6 = text4;
						}
						spr\u245C spr_u245C = spr_u20C2.ᜀ(text5, text6, c, this.ᜦ == CaseFolding.None);
						num2 = 59;
						continue;
					}
					case 57:
						if (A_0 != '>')
						{
							num2 = 4;
							continue;
						}
						goto IL_01F7;
					case 58:
						if (A_0 != '>')
						{
							num2 = 19;
							continue;
						}
						goto IL_026A;
					case 59:
					{
						spr\u245C spr_u245C;
						if (spr_u245C == null)
						{
							num2 = 50;
							continue;
						}
						sprὂ.ᜀ(spr_u20C, spr_u245C);
						num2 = 17;
						continue;
					}
					case 60:
						if (A_0 == '/')
						{
							num2 = 43;
							continue;
						}
						num2 = 7;
						continue;
					case 61:
						goto IL_045E;
					}
					break;
					IL_01F7:
					num2 = 6;
					continue;
					IL_0265:
					num2 = 46;
					continue;
					IL_026A:
					num2 = 55;
					continue;
					IL_02ED:
					A_0 = this.ᜉ.ᜌ();
					num2 = 21;
					continue;
					IL_03ED:
					c = A_0;
					text3 = this.ᜁ(this.\u1712, A_0);
					num2 = 14;
					continue;
					IL_045E:
					num2 = 44;
					continue;
					IL_04FE:
					num2 = 54;
					continue;
					IL_05D1:
					num2 = 45;
					continue;
					IL_06EB:
					spr_u20C = this.ᜀ(text, XmlNodeType.Element, null);
					spr_u20C.ᜄ = false;
					this.ᜁ(spr_u20C);
					A_0 = this.ᜉ.ᜌ();
					num2 = 32;
					continue;
					IL_076F:
					num2 = 41;
				}
			}
			IL_04B9:
			this.\u1712.Length = 0;
			this.\u1712.Append('<');
			this.ᜊ = State.PartialText;
			return false;
			IL_0688:
			goto IL_07F8;
			IL_076A:
			this.ᜊ = State.Eof;
			return false;
			IL_07F3:
			this.ᜀ(ClipboardData.b("\u2e6aᕬὮᑰ\u1072Ŵቶᵸ孺\u187cቾ\uf180\uf782ﲄꞆ愈ﾊ\uec8cﶎ\ue590뎒\ue194\uf696ﺘ뮚몜낞龠蒢薤풦첨\udaaa\ud8ac쪮\udfb0킲킴鞶킸햺캼쮾꓀ꋂꇄ\ue7c6ꛈ귊\uedcc\ue8ce\uaad0\ue3d2꣔\uf0d6", num), A_0);
			this.ᜉ.ᜀ(null, ClipboardData.b("㥪\u086c౮Ṱղ\u1074նၸᕺ\u1a7c", num), ClipboardData.b("啪", num));
			return false;
			IL_07F8:
			this.ᜀ(spr_u20C);
			return true;
		}
		}
	}

	// Token: 0x06002417 RID: 9239 RVA: 0x0024760C File Offset: 0x0024660C
	private bool ᜆ()
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			string text;
			spr\u20C0 spr_u20C;
			for (;;)
			{
				this.ᜊ = State.EndTag;
				this.ᜉ.ᜂ();
				text = this.ᜃ(ClipboardData.b("卲籴究獸䙺剼䅾부", num));
				char c = this.ᜉ.ᜌ();
				int num2 = 1;
				for (;;)
				{
					int num3;
					bool flag;
					switch (num2)
					{
					case 0:
						goto IL_01C3;
					case 1:
						if (c != '>')
						{
							num2 = 4;
							continue;
						}
						goto IL_00C7;
					case 2:
						goto IL_00C2;
					case 3:
						if (num3 <= 0)
						{
							num2 = 2;
							continue;
						}
						spr_u20C = (spr\u20C0)this.ᜍ.ᜂ(num3);
						num2 = 8;
						continue;
					case 4:
						if (true)
						{
						}
						this.ᜀ(ClipboardData.b("㙲൴ݶᱸ\u187aॼ\u1a7e\ue580ꎂ\ue084\uea86麗ﾊ\uf48c꾎\ue290\ue792\uf494\ue596\ued98뮚\ue99cﺞ욠莢芤袦鞨貪趬\udcae풰슲살튶ힸ\ud8ba\ud8bc龾\ua8c0귂뛄돆곈\uaaca꧌\uefce뻐뗒\uf5d4\uf0d6ꋘ\uebdaꃜ\uf8de", num), c);
						this.ᜉ.ᜀ(null, ClipboardData.b("ⅲ\u1074ᑶᙸൺ\u187cൾ\ue880\ued82\ue284", num), ClipboardData.b("䵲", num));
						num2 = 5;
						continue;
					case 5:
						goto IL_00C7;
					case 6:
						goto IL_00A6;
					case 7:
						goto IL_00A6;
					case 8:
						if (string.Equals(spr_u20C.ᜅ, text, flag ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
						{
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F9;
						default:
							if (false)
							{
							}
							num3--;
							num2 = 7;
							continue;
						}
						break;
					}
					break;
					IL_00A6:
					num2 = 3;
					continue;
					IL_00C7:
					this.ᜉ.ᜂ();
					this.ᜌ = text;
					flag = this.ᜦ == CaseFolding.None;
					this.ᜎ = (spr\u20C0)this.ᜍ.ᜂ(this.ᜍ.ᜀ() - 1);
					num3 = this.ᜍ.ᜀ() - 1;
					num2 = 6;
				}
			}
			IL_00C2:
			goto IL_01F9;
			IL_01C3:
			this.ᜌ = spr_u20C.ᜅ;
			return true;
			IL_01F9:
			this.ᜀ(ClipboardData.b("㵲\u1a74坶ᑸ\u1a7aॼ᱾\ue980\uea82\ueb84\ue086ꦈ\uf88a歷\uee8e\ue390\ue792떔\ue396\uf898ﲚ붜咽캠톢薤肦閨蒪횬龮첰趲銴", num), new string[] { text });
			this.ᜊ = State.Markup;
			return false;
		}
		}
	}

	// Token: 0x06002418 RID: 9240 RVA: 0x00247840 File Offset: 0x00246840
	private bool ᜅ()
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = ClipboardData.b("噩䥫", num) + this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("⭩Ὣṭ㹯\u1771s", num), ClipboardData.b("佩剫", num)) + ClipboardData.b("佩剫", num);
		this.ᜀ(null, XmlNodeType.CDATA, text);
		return true;
	}

	// Token: 0x06002419 RID: 9241 RVA: 0x002478E0 File Offset: 0x002468E0
	private bool ᜄ()
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			char c;
			string text;
			for (;;)
			{
				c = this.ᜉ.ᜂ();
				int num2 = 15;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_01E6;
					case 1:
						text += ClipboardData.b("卲", num);
						num2 = 19;
						continue;
					case 2:
						goto IL_00A2;
					case 3:
						goto IL_0277;
					case 4:
						num2 = 20;
						continue;
					case 5:
						num2 = 16;
						continue;
					case 6:
						goto IL_00A2;
					case 7:
						goto IL_009D;
					case 8:
						goto IL_0277;
					case 9:
						goto IL_0192;
					case 10:
						goto IL_00C8;
					case 11:
						if (num3 > 0)
						{
							num2 = 10;
							continue;
						}
						text = ClipboardData.b("干", num) + text.Substring(num4);
						num2 = 6;
						continue;
					case 12:
						if (text.Length > 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0324;
					case 13:
						if (num3 < 0)
						{
							num2 = 14;
							continue;
						}
						num4 = num3 + 2;
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 14:
						num2 = 12;
						continue;
					case 15:
						if (c != '-')
						{
							num2 = 7;
							continue;
						}
						text = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("ひ\u1a74\u1a76ᑸṺ፼\u0b7e", num), ClipboardData.b("干塴䥶", num));
						num3 = text.IndexOf(ClipboardData.b("干塴", num));
						num2 = 9;
						continue;
					case 16:
						if (text[text.Length - 1] == '-')
						{
							num2 = 1;
							continue;
						}
						goto IL_0324;
					case 17:
						if (num4 >= text.Length)
						{
							goto IL_01E6;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C8;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 18:
						goto IL_0192;
					case 19:
						goto IL_01E1;
					case 20:
						if (text[num4] != '-')
						{
							num2 = 0;
							continue;
						}
						num4++;
						num2 = 8;
						continue;
					}
					break;
					IL_00A2:
					num3 = text.IndexOf(ClipboardData.b("干塴", num));
					num2 = 18;
					continue;
					IL_00C8:
					text = text.Substring(0, num3 - 1) + ClipboardData.b("干", num) + text.Substring(num4);
					num2 = 2;
					continue;
					IL_0192:
					num2 = 13;
					continue;
					IL_01E6:
					num2 = 11;
					continue;
					IL_0277:
					num2 = 17;
				}
			}
			IL_009D:
			this.ᜀ(ClipboardData.b("㙲൴ݶᱸ\u187aॼᙾ\uef80\ue482ꖄ\ue486\ue688\ue68a\ue08c\uea8eﾐ\ue792떔낖ꖘ몚난늞蚠莢잤튦\udda8讪쮬삮쒰\uddb2톴鞶슸论삼", num), c);
			this.ᜉ.ᜀ(null, ClipboardData.b("ひ\u1a74\u1a76ᑸṺ፼\u0b7e", num), ClipboardData.b("䵲", num));
			return false;
			IL_01E1:
			IL_0324:
			this.ᜀ(null, XmlNodeType.Comment, text);
			return true;
		}
		}
	}

	// Token: 0x0600241A RID: 9242 RVA: 0x00247C1C File Offset: 0x00246C1C
	private bool ᜃ()
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			char c;
			string text;
			for (;;)
			{
				c = this.ᜉ.ᜂ();
				c = this.ᜉ.ᜌ();
				text = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("敫捭穯⥱⥳䩵䙷", num), false);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (c != '[')
						{
							goto IL_00CE;
						}
						goto IL_01F0;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CE;
						default:
							goto IL_0148;
						}
						break;
					case 2:
						if (text.StartsWith(ClipboardData.b("ի\u086d偯", num)))
						{
							num2 = 1;
							continue;
						}
						num2 = 5;
						continue;
					case 3:
						goto IL_00DA;
					case 4:
						goto IL_01EB;
					case 5:
						if (!string.Equals(text, ClipboardData.b("⽫⩭ㅯ♱㕳", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 4;
							continue;
						}
						c = this.ᜉ.ᜌ();
						num2 = 0;
						continue;
					}
					break;
					IL_00CE:
					num2 = 3;
				}
			}
			IL_00DA:
			if (true)
			{
			}
			this.ᜀ(ClipboardData.b("⥫᙭o\u1771\u1773ɵᅷᑹ᭻幽ꝿ\ud981ꎃꚅ\uea87ﾉ\uf88b꺍\uf68f\ufd91\ue193\uf895ﲗ몙뮛\ue59d邟\udfa1莣", num), c);
			this.ᜉ.ᜀ(null, ClipboardData.b("⽫⩭ㅯ♱㕳", num), ClipboardData.b("剫", num));
			return false;
			IL_0148:
			if (false)
			{
			}
			this.ᜉ.ᜀ(null, ClipboardData.b("⽫⩭ㅯ♱㕳", num), ClipboardData.b("剫", num));
			return false;
			IL_01EB:
			this.ᜀ(ClipboardData.b("⥫᙭o\u1771\u1773ɵᅷᑹ᭻幽썿욁얃튅즇ꪉ\uee8bﮍ\ue48f늑\uf293秊\ued97\uf499\uf89b뺝螟\ud9a1钣\udba5辧", num), new string[] { text });
			this.ᜉ.ᜀ(null, ClipboardData.b("⽫⩭ㅯ♱㕳", num), ClipboardData.b("剫", num));
			return false;
			IL_01F0:
			string text2 = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("⽫⩭ㅯ♱㕳", num), ClipboardData.b("ㅫ㍭乯", num));
			this.ᜀ(null, XmlNodeType.CDATA, text2);
			return true;
		}
		}
	}

	// Token: 0x0600241B RID: 9243 RVA: 0x00247E54 File Offset: 0x00246E54
	private void ᜂ()
	{
		int num = 14;
		switch (0)
		{
		default:
			for (;;)
			{
				char c = this.ᜉ.ᜌ();
				string text = this.ᜃ(ClipboardData.b("味罵畷灹䉻", num));
				this.ᜀ(text, XmlNodeType.DocumentType, null);
				c = this.ᜉ.ᜌ();
				int num2 = 8;
				for (;;)
				{
					string text2;
					string text3;
					string text4;
					string text5;
					switch (num2)
					{
					case 0:
						if (!string.Equals(text2, ClipboardData.b("❳⽵⭷\u2e79㥻㍽", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 27;
							continue;
						}
						goto IL_046A;
					case 1:
						num2 = 10;
						continue;
					case 2:
						text2 = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("味罵畷灹䉻", num), false);
						num2 = 25;
						continue;
					case 3:
						goto IL_046A;
					case 4:
						goto IL_0346;
					case 5:
						if (this.ᜈ != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_030C;
					case 6:
						c = this.ᜉ.ᜌ();
						num2 = 12;
						continue;
					case 7:
						goto IL_0307;
					case 8:
						if (c != '>')
						{
							num2 = 26;
							continue;
						}
						goto IL_0531;
					case 9:
						goto IL_04E7;
					case 10:
						if (c == '\'')
						{
							num2 = 14;
							continue;
						}
						goto IL_0150;
					case 11:
						goto IL_0296;
					case 12:
						if (c != '"')
						{
							num2 = 24;
							continue;
						}
						goto IL_0296;
					case 13:
						goto IL_046A;
					case 14:
						goto IL_0247;
					case 15:
						if (c != '[')
						{
							num2 = 2;
							continue;
						}
						goto IL_04E7;
					case 16:
						goto IL_0192;
					case 17:
						goto IL_0150;
					case 18:
						if (c == '\'')
						{
							num2 = 11;
							continue;
						}
						goto IL_046A;
					case 19:
						if (c != '>')
						{
							num2 = 21;
							continue;
						}
						goto IL_0192;
					case 20:
						if (c == '[')
						{
							num2 = 29;
							continue;
						}
						goto IL_0122;
					case 21:
						this.ᜀ(ClipboardData.b("ㅳ\u0e75ࡷόύ\u0a7d\ue97f\uec81\ue383ꚅ\ued87\ue489\ue88b꺍ﾏ\uf491뒓튕힗\ud999좛잝\uf09f\ue7a1蒣튥즧충肫躭튯잱삳隵\udeb7햹즻킽꒿\ue2c1\ue3c3뷅\uf8c7량\uebcb", num), c);
						this.ᜉ.ᜀ(null, ClipboardData.b("び㥵㭷\u2e79╻\u2e7d앿", num), ClipboardData.b("䩳", num));
						num2 = 16;
						continue;
					case 22:
						goto IL_0122;
					case 23:
						num2 = 30;
						continue;
					case 24:
						goto IL_016D;
					case 25:
						if (string.Equals(text2, ClipboardData.b("⑳⍵㩷㙹㕻㵽", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 6;
							continue;
						}
						num2 = 0;
						continue;
					case 26:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_016D;
						default:
							if (false)
							{
							}
							text3 = "";
							text4 = "";
							text5 = "";
							num2 = 15;
							continue;
						}
						break;
					case 27:
						this.ᜀ(ClipboardData.b("ⅳᡵᵷɹ౻᭽\ue37f\uf681\ue183\ue285ꢇﺉ\ue38b\ue58d\uf58fﲑ뒓ﾕ\uf697몙\ud89b톝\ue39f\uf6a1ﶣ\uf6a5\ueda7誩讫햭肯쾱鎳", num), new string[] { text2 });
						this.ᜉ.ᜀ(null, ClipboardData.b("び㥵㭷\u2e79╻\u2e7d앿", num), ClipboardData.b("䩳", num));
						num2 = 3;
						continue;
					case 28:
						if (c != '"')
						{
							num2 = 1;
							continue;
						}
						goto IL_0247;
					case 29:
						text3 = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("㵳ᡵ౷ό\u0e7bၽ\ue17f\uee81ꒃ햅ﶇ\ue889ﾋ\ueb8d\ue48f", num), ClipboardData.b("⥳", num));
						this.ᜎ.ᜁ = text3;
						num2 = 22;
						continue;
					case 30:
						if (!string.Equals(this.ᜈ.ᜌ(), text, StringComparison.OrdinalIgnoreCase))
						{
							num2 = 7;
							continue;
						}
						goto IL_030C;
					}
					break;
					IL_0122:
					c = this.ᜉ.ᜌ();
					num2 = 19;
					continue;
					IL_0150:
					c = this.ᜉ.ᜌ();
					num2 = 9;
					continue;
					IL_016D:
					num2 = 18;
					continue;
					IL_0192:
					num2 = 5;
					continue;
					IL_0247:
					text2 = ClipboardData.b("❳⽵⭷\u2e79㥻㍽", num);
					text5 = this.ᜉ.ᜀ(this.\u1712, c);
					this.ᜎ.ᜀ(text2, text5, c, this.ᜦ == CaseFolding.None);
					num2 = 17;
					continue;
					IL_0296:
					if (true)
					{
					}
					text4 = this.ᜉ.ᜀ(this.\u1712, c);
					this.ᜎ.ᜀ(text2, text4, c, this.ᜦ == CaseFolding.None);
					num2 = 13;
					continue;
					IL_030C:
					this.ᜤ = text;
					this.ᜢ = text4;
					this.ᜡ = text5;
					this.ᜣ = text3;
					this.ᜀ(this.ᜉ.ᜁ());
					num2 = 4;
					continue;
					IL_046A:
					c = this.ᜉ.ᜌ();
					num2 = 28;
					continue;
					IL_04E7:
					num2 = 20;
				}
			}
			IL_0307:
			throw new InvalidOperationException(ClipboardData.b("び≵㱷婹\u187bᅽ\ue57f\uf181ꒃ\ue885\ue787ﺉ겋\ue38d\uf18f\ue691\uf793ﺕ뢗ﺙ\uf39bﶝ햟쾡솣좥\udca7誩\ud8ab\ud7ad삯ힱ", num));
			IL_0346:
			IL_0531:
			this.ᜉ.ᜂ();
			return;
		}
	}

	// Token: 0x0600241C RID: 9244 RVA: 0x002483A0 File Offset: 0x002473A0
	private bool ᜁ()
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			string text;
			string text2;
			for (;;)
			{
				if (true)
				{
				}
				text = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("䝦恨晪杬偮", num), false);
				text2 = null;
				int num2 = 1;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_00D6;
					case 1:
						if (this.ᜉ.ᜎ() != '?')
						{
							num2 = 6;
							continue;
						}
						text2 = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("㝦᭨Ѫ\u0e6c੮ɰrᱴ\u1976Ṹ孺㑼ᅾ\uf280\uf782\uf784\uf286\uea88ﾊ\ue48c\ue08eﾐ", num), ClipboardData.b("奦", num));
						num2 = 4;
						continue;
					case 2:
						goto IL_00D4;
					case 3:
						if (num3 > 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_00A2;
					case 4:
						goto IL_00D6;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
							if (false)
							{
							}
							text = text.Substring(num3 + 1);
							num2 = 7;
							continue;
						}
						break;
					case 6:
						text2 = this.ᜉ.ᜀ(this.\u1712, ClipboardData.b("㝦᭨Ѫ\u0e6c੮ɰrᱴ\u1976Ṹ孺㑼ᅾ\uf280\uf782\uf784\uf286\uea88ﾊ\ue48c\ue08eﾐ", num), ClipboardData.b("奦", num));
						text2 = text2.TrimEnd(new char[] { '/' });
						num2 = 0;
						continue;
					case 7:
						goto IL_00A2;
					case 8:
						if (!string.Equals(text, ClipboardData.b("ὦѨݪ", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 2;
							continue;
						}
						return false;
					}
					break;
					IL_00A2:
					num2 = 8;
					continue;
					IL_00D6:
					num3 = text.IndexOf(':');
					num2 = 3;
				}
			}
			IL_00D4:
			this.ᜀ(text, XmlNodeType.ProcessingInstruction, text2);
			return true;
		}
		}
	}

	// Token: 0x0600241D RID: 9245 RVA: 0x00248580 File Offset: 0x00247580
	private bool ᜀ(char A_0, bool A_1)
	{
		int num = 19;
		bool flag2;
		for (;;)
		{
			bool flag;
			switch (num)
			{
			case 0:
				if (A_0 != '?')
				{
					num = 13;
					continue;
				}
				goto IL_030A;
			case 1:
				flag = true;
				goto IL_0278;
			case 2:
				flag = this.ᜉ.ᜀ();
				goto IL_0278;
			case 3:
				this.\u1712.Length = 0;
				num = 27;
				continue;
			case 4:
				goto IL_0323;
			case 5:
				num = 8;
				continue;
			case 6:
				goto IL_030A;
			case 7:
				if (A_0 == '&')
				{
					num = 20;
					continue;
				}
				num = 17;
				continue;
			case 8:
				if (A_0 != '!')
				{
					num = 21;
					continue;
				}
				goto IL_030A;
			case 9:
				goto IL_020E;
			case 10:
				if (A_0 != '/')
				{
					num = 5;
					continue;
				}
				goto IL_030A;
			case 11:
				if (A_0 == '<')
				{
					num = 28;
					continue;
				}
				num = 7;
				continue;
			case 12:
				goto IL_0203;
			case 13:
				num = 16;
				continue;
			case 14:
				num = 2;
				continue;
			case 15:
				if (A_1)
				{
					num = 3;
					continue;
				}
				goto IL_01C4;
			case 16:
				if (char.IsLetter(A_0))
				{
					num = 6;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_020E;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					this.\u1712.Append('<');
					this.\u1712.Append(A_0);
					flag2 = false;
					A_0 = this.ᜉ.ᜂ();
					num = 18;
					continue;
				}
				break;
			case 17:
				if (!this.ᜉ.ᜀ())
				{
					num = 23;
					continue;
				}
				goto IL_017A;
			case 18:
				goto IL_0203;
			case 20:
				this.ᜀ(this.\u1712, '<');
				flag2 = false;
				A_0 = this.ᜉ.ᜎ();
				num = 24;
				continue;
			case 21:
				num = 0;
				continue;
			case 22:
				goto IL_017A;
			case 23:
				flag2 = false;
				num = 22;
				continue;
			case 24:
				goto IL_0203;
			case 25:
				goto IL_0224;
			case 26:
				goto IL_0203;
			case 27:
				goto IL_01C4;
			case 28:
				A_0 = this.ᜉ.ᜂ();
				num = 10;
				continue;
			}
			if (A_1)
			{
				num = 14;
				continue;
			}
			num = 1;
			continue;
			IL_017A:
			this.\u1712.Append(A_0);
			A_0 = this.ᜉ.ᜂ();
			num = 12;
			continue;
			IL_01C4:
			this.ᜊ = State.Text;
			num = 26;
			continue;
			IL_0203:
			num = 9;
			continue;
			IL_020E:
			if (A_0 == '\uffff')
			{
				num = 25;
				continue;
			}
			num = 11;
			continue;
			IL_0278:
			flag2 = flag;
			num = 15;
			continue;
			IL_030A:
			this.ᜊ = State.PartialTag;
			this.ᜋ = A_0;
			num = 4;
		}
		IL_0224:
		IL_0323:
		string text = this.\u1712.ToString();
		this.ᜀ(null, XmlNodeType.Text, text);
		return flag2;
	}

	// Token: 0x0600241E RID: 9246 RVA: 0x002488CC File Offset: 0x002478CC
	private string ᜁ(StringBuilder A_0, char A_1)
	{
		for (;;)
		{
			A_0.Length = 0;
			char c = this.ᜉ.ᜂ();
			int num = 10;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0102;
				case 1:
					this.ᜉ.ᜂ();
					num = 3;
					continue;
				case 2:
					if (c != A_1)
					{
						num = 6;
						continue;
					}
					goto IL_0102;
				case 3:
					goto IL_00E0;
				case 4:
					if (c != A_1)
					{
						goto IL_017E;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E0;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 5:
					goto IL_013A;
				case 6:
					num = 13;
					continue;
				case 7:
					goto IL_013A;
				case 8:
					if (c == '&')
					{
						num = 9;
						continue;
					}
					A_0.Append(c);
					c = this.ᜉ.ᜂ();
					num = 5;
					continue;
				case 9:
					this.ᜀ(A_0, A_1);
					c = this.ᜉ.ᜎ();
					num = 7;
					continue;
				case 10:
					goto IL_013A;
				case 11:
					num = 2;
					continue;
				case 12:
					if (c != '\uffff')
					{
						num = 11;
						continue;
					}
					goto IL_0102;
				case 13:
					if (c == '>')
					{
						num = 0;
						continue;
					}
					num = 8;
					continue;
				}
				break;
				IL_0102:
				num = 4;
				continue;
				IL_013A:
				num = 12;
			}
		}
		IL_00E0:
		IL_017E:
		return A_0.ToString();
	}

	// Token: 0x0600241F RID: 9247 RVA: 0x00248A60 File Offset: 0x00247A60
	private bool ᜀ()
	{
		int num = 8;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = this.ᜉ.ᜀ();
				this.\u1712.Length = 0;
				char c = this.ᜉ.ᜎ();
				int num2 = 43;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						if (c == '-')
						{
							num2 = 20;
							continue;
						}
						this.\u1712.Append('<');
						this.\u1712.Append('!');
						this.\u1712.Append(c);
						flag = false;
						num2 = 26;
						continue;
					case 1:
						num2 = 34;
						continue;
					case 2:
						goto IL_03BB;
					case 3:
						goto IL_03B6;
					case 4:
						if (c == '\uffff')
						{
							num2 = 19;
							continue;
						}
						num2 = 25;
						continue;
					case 5:
						goto IL_05BA;
					case 6:
						goto IL_052A;
					case 7:
						goto IL_059A;
					case 8:
						flag = false;
						num2 = 9;
						continue;
					case 9:
						goto IL_0204;
					case 10:
						c = this.ᜉ.ᜂ();
						num2 = 39;
						continue;
					case 11:
					{
						char c2;
						if (c2 != '?')
						{
							num2 = 1;
							continue;
						}
						goto IL_0389;
					}
					case 12:
						if (this.ᜋ == '\0')
						{
							num2 = 28;
							continue;
						}
						return true;
					case 13:
						this.ᜉ.ᜂ();
						num2 = 30;
						continue;
					case 14:
						text = this.\u1712.ToString();
						num2 = 42;
						continue;
					case 15:
						goto IL_02D5;
					case 16:
						goto IL_0319;
					case 17:
						if (!this.ᜉ.ᜀ())
						{
							num2 = 41;
							continue;
						}
						goto IL_0204;
					case 18:
						goto IL_059A;
					case 19:
						goto IL_059A;
					case 20:
						num2 = 21;
						continue;
					case 21:
						if (flag)
						{
							num2 = 3;
							continue;
						}
						this.ᜋ = '!';
						num2 = 7;
						continue;
					case 22:
						if (c == '?')
						{
							num2 = 13;
							continue;
						}
						num2 = 31;
						continue;
					case 23:
						goto IL_01B2;
					case 24:
						if (!flag)
						{
							num2 = 29;
							continue;
						}
						return true;
					case 25:
						if (c == '<')
						{
							num2 = 10;
							continue;
						}
						num2 = 17;
						continue;
					case 26:
						goto IL_03BB;
					case 27:
						if (string.IsNullOrEmpty(text))
						{
							num2 = 6;
							continue;
						}
						this.ᜋ = '/';
						this.\u1712.Length = 0;
						this.\u1712.Append(text);
						this.ᜊ = State.CData;
						num2 = 36;
						continue;
					case 28:
						this.ᜋ = ' ';
						num2 = 16;
						continue;
					case 29:
						num2 = 27;
						continue;
					case 30:
						if (flag)
						{
							num2 = 32;
							continue;
						}
						this.ᜋ = '?';
						num2 = 18;
						continue;
					case 31:
						if (c == '/')
						{
							num2 = 14;
							continue;
						}
						this.\u1712.Append('<');
						this.\u1712.Append(c);
						flag = false;
						num2 = 2;
						continue;
					case 32:
						goto IL_043E;
					case 33:
						num2 = 23;
						continue;
					case 34:
						goto IL_02D5;
					case 35:
						c = this.ᜉ.ᜂ();
						num2 = 0;
						continue;
					case 36:
						goto IL_059A;
					case 37:
					{
						char c2;
						if (c2 != '/')
						{
							num2 = 44;
							continue;
						}
						goto IL_0380;
					}
					case 38:
						num2 = 24;
						continue;
					case 39:
						if (c == '!')
						{
							num2 = 35;
							continue;
						}
						num2 = 22;
						continue;
					case 40:
					{
						this.ᜊ();
						char c2 = this.ᜋ;
						num2 = 48;
						continue;
					}
					case 41:
						num2 = 47;
						continue;
					case 42:
						if (this.ᜆ())
						{
							num2 = 33;
							continue;
						}
						goto IL_013B;
					case 43:
						if (this.ᜋ != '\0')
						{
							num2 = 40;
							continue;
						}
						goto IL_02D5;
					case 44:
						num2 = 11;
						continue;
					case 45:
						goto IL_02D5;
					case 46:
						num2 = 37;
						continue;
					case 47:
						if (!flag)
						{
							goto IL_0204;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B2;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 48:
					{
						char c2;
						switch (c2)
						{
						case ' ':
							goto IL_02D5;
						case '!':
							goto IL_0222;
						default:
							num2 = 46;
							continue;
						}
						break;
					}
					case 49:
					{
						if (c == '\uffff')
						{
							num2 = 5;
							continue;
						}
						string text2 = this.\u1712.ToString();
						text2 = text2.Replace(ClipboardData.b("剭兯⥱㝳㉵㥷\u2e79㵻╽", num), string.Empty);
						text2 = text2.Replace(ClipboardData.b("㍭ⵯ䱱", num), string.Empty);
						text2 = text2.Replace(ClipboardData.b("䅭婯塱孳", num), string.Empty);
						this.ᜀ(null, XmlNodeType.CDATA, text2);
						num2 = 12;
						continue;
					}
					case 50:
						goto IL_03BB;
					}
					break;
					IL_013B:
					this.\u1712.Length = 0;
					this.\u1712.Append(text);
					this.\u1712.Append(ClipboardData.b("剭彯", num) + this.ᜌ + ClipboardData.b("偭", num));
					flag = false;
					c = this.ᜉ.ᜎ();
					num2 = 45;
					continue;
					IL_01B2:
					if (string.Equals(this.ᜌ, this.ᜎ.ᜅ, StringComparison.OrdinalIgnoreCase))
					{
						num2 = 38;
						continue;
					}
					goto IL_013B;
					IL_0204:
					this.\u1712.Append(c);
					num2 = 50;
					continue;
					IL_02D5:
					if (true)
					{
					}
					num2 = 4;
					continue;
					IL_03BB:
					c = this.ᜉ.ᜂ();
					num2 = 15;
					continue;
					IL_059A:
					num2 = 49;
				}
			}
			IL_0222:
			this.ᜋ = ' ';
			return this.ᜄ();
			IL_0319:
			return true;
			IL_0380:
			this.ᜊ = State.EndTag;
			return true;
			IL_0389:
			this.ᜋ = ' ';
			return this.ᜁ();
			IL_03B6:
			this.ᜋ = ' ';
			return this.ᜄ();
			IL_043E:
			this.ᜋ = ' ';
			return this.ᜁ();
			IL_052A:
			return true;
			IL_05BA:
			this.ᜊ = State.Eof;
			return false;
		}
	}

	// Token: 0x06002420 RID: 9248 RVA: 0x00249160 File Offset: 0x00248160
	private void ᜀ(StringBuilder A_0, char A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			char c;
			string text;
			spr\u251B spr_u251B;
			for (;;)
			{
				c = this.ᜉ.ᜂ();
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 76;
						continue;
					case 1:
						if (c != '&')
						{
							num2 = 13;
							continue;
						}
						return;
					case 2:
						if (c != '\uffff')
						{
							num2 = 79;
							continue;
						}
						return;
					case 3:
						num2 = 28;
						continue;
					case 4:
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 39;
							continue;
						}
						goto IL_075C;
					case 5:
						num2 = 23;
						continue;
					case 6:
						c = this.ᜉ.ᜂ();
						num2 = 82;
						continue;
					case 7:
						if (c != A_1)
						{
							num2 = 59;
							continue;
						}
						return;
					case 8:
						if (c == '#')
						{
							num2 = 54;
							continue;
						}
						if (true)
						{
						}
						this.\u1713.Length = 0;
						num2 = 61;
						continue;
					case 9:
						goto IL_075C;
					case 10:
						if (c != A_1)
						{
							num2 = 75;
							continue;
						}
						return;
					case 11:
						num2 = 65;
						continue;
					case 12:
						if (c != A_1)
						{
							num2 = 52;
							continue;
						}
						return;
					case 13:
						num2 = 58;
						continue;
					case 14:
						num2 = 42;
						continue;
					case 15:
						if (c != '&')
						{
							num2 = 44;
							continue;
						}
						return;
					case 16:
						num2 = 33;
						continue;
					case 17:
						return;
					case 18:
						goto IL_027E;
					case 19:
						if (c != A_1)
						{
							num2 = 20;
							continue;
						}
						return;
					case 20:
						num2 = 57;
						continue;
					case 21:
						if (spr_u251B != null)
						{
							num2 = 56;
							continue;
						}
						this.ᜀ(ClipboardData.b("㵧ѩ\u086b୭ᙯ\u1b71\u1a73፵ᱷ婹\u197bၽ\uf47f\ueb81\uf083ﾅꢇ궉\uf78b뺍\ued8f떑", num), new string[] { text });
						num2 = 9;
						continue;
					case 22:
						goto IL_09E2;
					case 23:
						if (!char.IsDigit(c))
						{
							num2 = 24;
							continue;
						}
						goto IL_0732;
					case 24:
						goto IL_0901;
					case 25:
						if (c != A_1)
						{
							num2 = 63;
							continue;
						}
						return;
					case 26:
						num2 = 51;
						continue;
					case 27:
						if (c != '\uffff')
						{
							num2 = 6;
							continue;
						}
						return;
					case 28:
						if (c != '\uffff')
						{
							num2 = 84;
							continue;
						}
						return;
					case 29:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ᥧὩ\u036b\u1a6d", num)))
						{
							num2 = 30;
							continue;
						}
						A_0.Append(ClipboardData.b("䩧", num));
						num2 = 43;
						continue;
					}
					case 30:
						num2 = 72;
						continue;
					case 31:
						if (this.\u1713.Length > 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0901;
					case 32:
						num2 = 4;
						continue;
					case 33:
						if (c != '-')
						{
							num2 = 18;
							continue;
						}
						goto IL_0732;
					case 34:
						c = this.ᜉ.ᜂ();
						num2 = 17;
						continue;
					case 35:
						num2 = 29;
						continue;
					case 36:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ѧṩ", num)))
						{
							num2 = 74;
							continue;
						}
						A_0.Append(ClipboardData.b("呧", num));
						num2 = 12;
						continue;
					}
					case 37:
						A_0.Append(spr_u251B.\u1713());
						num2 = 25;
						continue;
					case 38:
						num2 = 47;
						continue;
					case 39:
						spr_u251B = this.ᜈ.ᜄ(text);
						num2 = 21;
						continue;
					case 40:
						num2 = 68;
						continue;
					case 41:
						if (c != '&')
						{
							num2 = 71;
							continue;
						}
						return;
					case 42:
						if (c != '\uffff')
						{
							num2 = 83;
							continue;
						}
						return;
					case 43:
						if (c != A_1)
						{
							num2 = 81;
							continue;
						}
						return;
					case 44:
						num2 = 2;
						continue;
					case 45:
						return;
					case 46:
						num2 = 36;
						continue;
					case 47:
					{
						string text2;
						if (!(text2 == ClipboardData.b("१ݩᱫ", num)))
						{
							num2 = 46;
							continue;
						}
						A_0.Append(ClipboardData.b("乧", num));
						num2 = 7;
						continue;
					}
					case 48:
					{
						string text2;
						if ((text2 = text) != null)
						{
							num2 = 38;
							continue;
						}
						goto IL_08B3;
					}
					case 49:
						num2 = 64;
						continue;
					case 50:
						goto IL_099A;
					case 51:
						if (c != '\uffff')
						{
							num2 = 62;
							continue;
						}
						return;
					case 52:
						num2 = 1;
						continue;
					case 53:
					{
						string text2;
						if (!(text2 == ClipboardData.b("ཧṩ", num)))
						{
							num2 = 35;
							continue;
						}
						A_0.Append(ClipboardData.b("噧", num));
						num2 = 19;
						continue;
					}
					case 54:
						goto IL_01AB;
					case 55:
						if (this.ᜈ != null)
						{
							num2 = 32;
							continue;
						}
						goto IL_075C;
					case 56:
						num2 = 70;
						continue;
					case 57:
						if (c != '&')
						{
							num2 = 26;
							continue;
						}
						return;
					case 58:
						if (c != '\uffff')
						{
							num2 = 34;
							continue;
						}
						return;
					case 59:
						num2 = 41;
						continue;
					case 60:
						num2 = 67;
						continue;
					case 61:
						goto IL_099A;
					case 62:
						c = this.ᜉ.ᜂ();
						num2 = 86;
						continue;
					case 63:
						num2 = 69;
						continue;
					case 64:
						if (c != '\uffff')
						{
							num2 = 77;
							continue;
						}
						return;
					case 65:
						if (c != '&')
						{
							num2 = 49;
							continue;
						}
						return;
					case 66:
						goto IL_01C8;
					case 67:
						if (!char.IsLetter(c))
						{
							num2 = 0;
							continue;
						}
						goto IL_0732;
					case 68:
						goto IL_08B3;
					case 69:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0933;
						default:
							if (false)
							{
							}
							if (c != '&')
							{
								num2 = 3;
								continue;
							}
							return;
						}
						break;
					case 70:
						if (spr_u251B.ᜄ())
						{
							num2 = 37;
							continue;
						}
						goto IL_06C5;
					case 71:
						num2 = 27;
						continue;
					case 72:
					{
						string text2;
						if (!(text2 == ClipboardData.b("१\u1a69\u036bᵭ", num)))
						{
							num2 = 40;
							continue;
						}
						A_0.Append(ClipboardData.b("佧", num));
						num2 = 10;
						continue;
					}
					case 73:
						if (c != '\uffff')
						{
							num2 = 60;
							continue;
						}
						goto IL_027E;
					case 74:
						num2 = 53;
						continue;
					case 75:
						num2 = 15;
						continue;
					case 76:
						if (c != '_')
						{
							num2 = 16;
							continue;
						}
						goto IL_0732;
					case 77:
						A_0.Append(c);
						c = this.ᜉ.ᜂ();
						num2 = 22;
						continue;
					case 78:
						if (c != A_1)
						{
							num2 = 11;
							continue;
						}
						return;
					case 79:
						c = this.ᜉ.ᜂ();
						num2 = 66;
						continue;
					case 80:
						if (c != '&')
						{
							num2 = 14;
							continue;
						}
						return;
					case 81:
						num2 = 80;
						continue;
					case 82:
						return;
					case 83:
						goto IL_0933;
					case 84:
						c = this.ᜉ.ᜂ();
						num2 = 45;
						continue;
					case 85:
						goto IL_094B;
					case 86:
						goto IL_0633;
					}
					break;
					IL_027E:
					num2 = 31;
					continue;
					IL_0732:
					this.\u1713.Append(c);
					c = this.ᜉ.ᜂ();
					num2 = 50;
					continue;
					IL_075C:
					A_0.Append(ClipboardData.b("乧", num));
					A_0.Append(text);
					num2 = 78;
					continue;
					IL_08B3:
					num2 = 55;
					continue;
					IL_0901:
					text = this.\u1713.ToString();
					num2 = 48;
					continue;
					IL_0933:
					c = this.ᜉ.ᜂ();
					num2 = 85;
					continue;
					IL_099A:
					num2 = 73;
				}
			}
			IL_01AB:
			string text3 = this.ᜉ.ᜈ();
			A_0.Append(text3);
			c = this.ᜉ.ᜎ();
			return;
			IL_01C8:
			return;
			IL_0633:
			return;
			IL_06C5:
			spr\u251B spr_u251B2 = new spr\u251B(text, spr_u251B.ᜋ(), spr_u251B.ᜆ(), this.ᜉ.ᜊ());
			spr_u251B.ᜀ(this.ᜉ, new Uri(spr_u251B.ᜆ()));
			this.ᜉ = spr_u251B2;
			this.ᜉ.ᜂ();
			return;
			IL_094B:
			return;
			IL_09E2:
			return;
		}
		}
	}

	// Token: 0x06002421 RID: 9249 RVA: 0x00249B8C File Offset: 0x00248B8C
	public virtual bool \u1736()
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
		return this.ᜊ == State.Eof;
	}

	// Token: 0x06002422 RID: 9250 RVA: 0x00249BD4 File Offset: 0x00248BD4
	public virtual void ᜦ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0094:
			num = 4;
			break;
		default:
			if (false)
			{
			}
			num = 5;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_0084;
			case 1:
				goto IL_0082;
			case 2:
				this.ᜉ.ᜃ();
				this.ᜉ = null;
				num = 0;
				continue;
			case 3:
				goto IL_008C;
			case 4:
				this.\u1714.Close();
				this.\u1714 = null;
				num = 1;
				continue;
			}
			if (this.ᜉ != null)
			{
				num = 2;
				continue;
			}
			IL_0084:
			num = 3;
		}
		IL_0082:
		return;
		IL_008C:
		if (this.\u1714 != null)
		{
			goto IL_0094;
		}
	}

	// Token: 0x06002423 RID: 9251 RVA: 0x00249CA0 File Offset: 0x00248CA0
	public virtual ReadState \u171D()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0074;
			case 1:
				goto IL_003A;
			case 2:
				if (this.ᜊ != State.Eof)
				{
					return ReadState.Interactive;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return ReadState.Initial;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (this.ᜊ == State.Initial)
			{
				num = 1;
			}
			else
			{
				num = 2;
			}
		}
		IL_003A:
		return ReadState.Initial;
		IL_0074:
		if (true)
		{
		}
		return ReadState.EndOfFile;
	}

	// Token: 0x06002424 RID: 9252 RVA: 0x00249D30 File Offset: 0x00248D30
	public virtual string ᜑ()
	{
		int num = 9;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				goto IL_0120;
			case 2:
				goto IL_00E3;
			case 3:
				goto IL_0137;
			case 4:
			{
				XmlNodeType nodeType;
				switch (nodeType)
				{
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
					goto IL_006B;
				default:
					num = 5;
					continue;
				}
				break;
			}
			case 5:
				goto IL_013C;
			case 6:
			{
				XmlNodeType nodeType;
				switch (nodeType)
				{
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					goto IL_006B;
				default:
					num = 0;
					continue;
				}
				break;
			}
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013C;
				default:
				{
					if (false)
					{
					}
					if (!this.Read())
					{
						num = 1;
						continue;
					}
					XmlNodeType nodeType = this.NodeType;
					num = 4;
					continue;
				}
				}
				break;
			case 8:
				goto IL_00E3;
			case 10:
				this.\u1712.Length = 0;
				num = 2;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜎ.ᜀ == XmlNodeType.Element)
			{
				num = 10;
				continue;
			}
			goto IL_0165;
			IL_006B:
			this.\u1712.Append(this.ᜎ.ᜁ);
			num = 8;
			continue;
			IL_00E3:
			num = 7;
			continue;
			IL_013C:
			num = 6;
		}
		IL_0120:
		return this.\u1712.ToString();
		IL_0137:
		return this.\u1712.ToString();
		IL_0165:
		return this.ᜎ.ᜁ;
	}

	// Token: 0x06002425 RID: 9253 RVA: 0x00249EB0 File Offset: 0x00248EB0
	public virtual string ᜧ()
	{
		StringWriter stringWriter;
		XmlTextWriter xmlTextWriter;
		for (;;)
		{
			stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.Formatting = Formatting.Indented;
			XmlNodeType nodeType = this.NodeType;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (nodeType)
					{
					case XmlNodeType.Element:
						this.Read();
						num = 6;
						continue;
					case XmlNodeType.Attribute:
						stringWriter.Write(this.Value);
						num = 7;
						continue;
					default:
						num = 5;
						continue;
					}
					break;
				case 1:
					goto IL_0111;
				case 2:
					if (!this.EOF)
					{
						num = 3;
						continue;
					}
					goto IL_0111;
				case 3:
					num = 4;
					continue;
				case 4:
					if (this.NodeType == XmlNodeType.EndElement)
					{
						num = 1;
						continue;
					}
					xmlTextWriter.WriteNode(this, true);
					if (true)
					{
					}
					num = 8;
					continue;
				case 5:
					num = 9;
					continue;
				case 6:
					goto IL_009B;
				case 7:
					goto IL_00E6;
				case 8:
					goto IL_009B;
				case 9:
					goto IL_010F;
				case 10:
					goto IL_012D;
				}
				break;
				IL_009B:
				num = 2;
				continue;
				IL_0111:
				this.Read();
				num = 10;
			}
		}
		IL_00E6:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_012D:
			break;
		default:
			if (false)
			{
			}
			break;
		}
		IL_010F:
		xmlTextWriter.Close();
		return stringWriter.ToString();
	}

	// Token: 0x06002426 RID: 9254 RVA: 0x0024A018 File Offset: 0x00249018
	public virtual string \u1716()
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
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.Formatting = Formatting.Indented;
		xmlTextWriter.WriteNode(this, true);
		xmlTextWriter.Close();
		return stringWriter.ToString();
	}

	// Token: 0x06002427 RID: 9255 RVA: 0x0024A080 File Offset: 0x00249080
	public virtual XmlNameTable \u171E()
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
		return null;
	}

	// Token: 0x06002428 RID: 9256 RVA: 0x0024A0BC File Offset: 0x002490BC
	public virtual string ᜇ(string A_0)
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

	// Token: 0x06002429 RID: 9257 RVA: 0x0024A0F8 File Offset: 0x002490F8
	public virtual void ᜡ()
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		throw new InvalidOperationException(ClipboardData.b("ⅮṰݲ啴ᡶ\u1778孺ᱼᅾꆀ\ue682\ueb84\uf386\ue088ﾊ\uf48c꾎\ue390\uf692\uf394\uf296\ueb98ﺚ\uf39cﲞ쒠趢", num));
	}

	// Token: 0x0600242A RID: 9258 RVA: 0x0024A150 File Offset: 0x00249150
	public virtual bool \u171C()
	{
		int num = 13;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0044;
			case 1:
				return false;
			case 3:
				if (this.ᜊ != State.AttrValue)
				{
					goto IL_0090;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0087;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			}
			if (this.ᜊ == State.Attr)
			{
				num2 = 0;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0044:
		IL_0087:
		this.ᜊ = State.AttrValue;
		return true;
		IL_0090:
		throw new InvalidOperationException(ClipboardData.b("㵲\u1a74Ͷ奸ᑺ፼彾\ue080\ued82ꖄ\ue686ﶈﾊﾌ\ue68e\uf390\ue692\ue194\uf296래", num));
	}

	// Token: 0x0600242B RID: 9259 RVA: 0x0024A200 File Offset: 0x00249200
	public static XmlDocument ᜀ(TextReader A_0)
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		sprὂ sprὂ = new sprὂ();
		sprὂ.ᜉ(ClipboardData.b("╬㭮㱰㽲", num));
		sprὂ.ᜀ(CaseFolding.ToLower);
		sprὂ.ᜁ(A_0);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		xmlDocument.XmlResolver = null;
		xmlDocument.Load(sprὂ);
		sprὂ.ᜀ(xmlDocument);
		return xmlDocument;
	}

	// Token: 0x0600242C RID: 9260 RVA: 0x0024A290 File Offset: 0x00249290
	public static XmlDocument ᜁ(string A_0)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream = new MemoryStream();
			XmlDocument xmlDocument;
			try
			{
				StreamWriter streamWriter = new StreamWriter(memoryStream);
				try
				{
					streamWriter.Write(A_0);
					streamWriter.Flush();
					memoryStream.Position = 0L;
					TextReader textReader = new StreamReader(memoryStream);
					try
					{
						xmlDocument = sprὂ.ᜀ(textReader);
					}
					finally
					{
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								((IDisposable)textReader).Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_0084;
							}
							if (textReader == null)
							{
								break;
							}
							num = 0;
						}
						IL_0084:;
					}
				}
				finally
				{
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							((IDisposable)streamWriter).Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_00CA;
						}
						if (streamWriter == null)
						{
							break;
						}
						num = 1;
					}
					IL_00CA:;
				}
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0124;
					case 2:
						((IDisposable)memoryStream).Dispose();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 2;
				}
				IL_0124:;
			}
			return xmlDocument;
		}
		}
	}

	// Token: 0x0600242D RID: 9261 RVA: 0x0024A3F8 File Offset: 0x002493F8
	public static void ᜀ(ref string A_0)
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
		XmlDocument xmlDocument = sprὂ.ᜁ(A_0);
		A_0 = xmlDocument.InnerXml;
	}

	// Token: 0x0600242E RID: 9262 RVA: 0x0024A444 File Offset: 0x00249444
	private static void ᜀ(XmlNode A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				List<XmlNode> list = new List<XmlNode>();
				IEnumerator enumerator = A_0.ChildNodes.GetEnumerator();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_03DA;
					case 1:
						try
						{
							num2 = 13;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									XmlNode xmlNode;
									XmlNode xmlNode2;
									xmlNode.LastChild.AppendChild(xmlNode2.Clone());
									list.Add(xmlNode2);
									num2 = 14;
									continue;
								}
								case 1:
								{
									XmlNode xmlNode;
									if (xmlNode.Name == ClipboardData.b("Ὢ६", num))
									{
										num2 = 4;
										continue;
									}
									break;
								}
								case 2:
								{
									XmlNode xmlNode;
									if (!(xmlNode.Name != ClipboardData.b("Ὢ६", num)))
									{
										num2 = 6;
										continue;
									}
									xmlNode = xmlNode.PreviousSibling;
									num2 = 11;
									continue;
								}
								case 3:
								{
									XmlNode xmlNode;
									if (xmlNode != null)
									{
										num2 = 8;
										continue;
									}
									goto IL_0341;
								}
								case 4:
									num2 = 7;
									continue;
								case 6:
									goto IL_0341;
								case 7:
								{
									XmlNode xmlNode;
									if (xmlNode.LastChild.Name == ClipboardData.b("Ὢ౬൮ᵰᙲ", num))
									{
										num2 = 0;
										continue;
									}
									break;
								}
								case 8:
									num2 = 2;
									continue;
								case 9:
									goto IL_01DD;
								case 10:
								{
									XmlNode xmlNode2;
									if (xmlNode2.Name == ClipboardData.b("ὪὬ", num))
									{
										num2 = 23;
										continue;
									}
									goto IL_0189;
								}
								case 11:
									goto IL_01DD;
								case 12:
								{
									XmlNode xmlNode2;
									XmlNode parentNode = xmlNode2.ParentNode;
									XmlNode xmlNode = xmlNode2.PreviousSibling;
									num2 = 9;
									continue;
								}
								case 15:
								{
									XmlNode xmlNode2;
									sprὂ.ᜀ(xmlNode2);
									num2 = 5;
									continue;
								}
								case 16:
									goto IL_0370;
								case 17:
								{
									XmlNode xmlNode2;
									if (xmlNode2.ParentNode.Name == ClipboardData.b("ὪὬ", num))
									{
										num2 = 12;
										continue;
									}
									goto IL_0189;
								}
								case 18:
								{
									XmlNode xmlNode2;
									if (xmlNode2.ChildNodes.Count > 0)
									{
										num2 = 15;
										continue;
									}
									break;
								}
								case 19:
									num2 = 16;
									continue;
								case 20:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 19;
										continue;
									}
									XmlNode xmlNode2 = (XmlNode)enumerator.Current;
									num2 = 10;
									continue;
								}
								case 21:
								{
									XmlNode xmlNode;
									if (xmlNode != null)
									{
										num2 = 22;
										continue;
									}
									break;
								}
								case 22:
									num2 = 1;
									continue;
								case 23:
									num2 = 17;
									continue;
								}
								goto IL_011C;
								IL_0189:
								num2 = 18;
								continue;
								IL_01B4:
								num2 = 20;
								continue;
								IL_011C:
								goto IL_01B4;
								IL_01DD:
								if (true)
								{
								}
								num2 = 3;
								continue;
								IL_0341:
								num2 = 21;
							}
							IL_0370:
							goto IL_0084;
						}
						finally
						{
							for (;;)
							{
								IL_038A:
								IDisposable disposable = enumerator as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 1;
											continue;
										}
										goto IL_03D9;
									case 1:
										disposable.Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_03BB;
									}
									goto IL_038A;
								}
								IL_03BB:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_03D1;
								}
							}
							IL_03D1:
							if (false)
							{
							}
							IL_03D9:;
						}
						goto IL_03DA;
						IL_0084:
						num2 = 6;
						continue;
					case 2:
						goto IL_03DA;
					case 3:
					{
						int num3 = 0;
						int count = list.Count;
						num2 = 0;
						continue;
					}
					case 4:
						return;
					case 5:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num2 = 4;
							continue;
						}
						A_0.RemoveChild(list[num3]);
						num3++;
						num2 = 2;
						continue;
					}
					case 6:
						if (list.Count > 0)
						{
							num2 = 3;
							continue;
						}
						return;
					}
					break;
					IL_03DA:
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x0600242F RID: 9263 RVA: 0x0024A884 File Offset: 0x00249884
	private void ᜁ(spr\u20C0 A_0)
	{
		int num = 0;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 1:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
				{
					if (false)
					{
					}
					spr\u1D66 spr_u1D;
					A_0.ᜆ = spr_u1D;
					num = 5;
					continue;
				}
				}
				break;
			case 3:
			{
				spr\u1D66 spr_u1D;
				if (spr_u1D != null)
				{
					num = 2;
					continue;
				}
				return;
			}
			case 4:
				A_0.ᜄ = true;
				num = 1;
				continue;
			case 5:
			{
				spr\u1D66 spr_u1D;
				if (spr_u1D.ᜀ().ᜀ() == DeclaredContent.EMPTY)
				{
					num = 4;
					continue;
				}
				return;
			}
			case 6:
			{
				spr\u1D66 spr_u1D = this.ᜈ.ᜃ(A_0.ᜅ);
				num = 3;
				continue;
			}
			}
			if (this.ᜈ == null)
			{
				break;
			}
			num = 6;
		}
	}

	// Token: 0x06002430 RID: 9264 RVA: 0x0024A96C File Offset: 0x0024996C
	private static void ᜀ(spr\u20C0 A_0, spr\u245C A_1)
	{
		for (;;)
		{
			spr\u1D66 spr_u1D = A_0.ᜆ;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					sprᜏ sprᜏ = spr_u1D.ᜀ(A_1.ᜀ);
					num = 3;
					continue;
				}
				case 1:
					if (spr_u1D != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					return;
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
						sprᜏ sprᜏ;
						if (sprᜏ == null)
						{
							return;
						}
						break;
					}
					}
					num = 4;
					continue;
				case 4:
				{
					sprᜏ sprᜏ;
					A_1.ᜁ = sprᜏ;
					num = 2;
					continue;
				}
				}
				break;
			}
		}
	}

	// Token: 0x06002431 RID: 9265 RVA: 0x0024AA18 File Offset: 0x00249A18
	private static bool ᜀ(string A_0)
	{
		bool flag;
		try
		{
			for (;;)
			{
				XmlConvert.VerifyNMTOKEN(A_0);
				int num = A_0.IndexOf(':');
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0088;
					case 1:
						if (num >= 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_007B;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003E;
						default:
							if (false)
							{
							}
							goto IL_007B;
						}
						break;
					case 3:
						goto IL_003E;
					}
					break;
					IL_003E:
					if (true)
					{
					}
					XmlConvert.VerifyNCName(A_0.Substring(num + 1));
					num2 = 2;
					continue;
					IL_007B:
					flag = true;
					num2 = 0;
				}
			}
			IL_0088:;
		}
		catch (XmlException)
		{
			flag = false;
		}
		catch (ArgumentNullException)
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06002432 RID: 9266 RVA: 0x0024AAE0 File Offset: 0x00249AE0
	private void ᜀ(spr\u20C0 A_0)
	{
		int num = 4;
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
			default:
			{
				int num2 = 16;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
					{
						spr\u1D66 spr_u1D;
						if (!string.Equals(spr_u1D.ᜃ(), ClipboardData.b("⡩⍫⩭⥯", num), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 26;
							continue;
						}
						goto IL_00FF;
					}
					case 1:
						if (!sprὂ.ᜂ(A_0.ᜅ))
						{
							num2 = 27;
							continue;
						}
						goto IL_01B4;
					case 2:
					{
						int num4;
						num3 = num4;
						num2 = 24;
						continue;
					}
					case 3:
						if (A_0.ᜆ != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_00FF;
					case 4:
					{
						spr\u1D66 spr_u1D;
						if (!string.Equals(spr_u1D.ᜃ(), this.ᜈ.ᜌ(), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 5;
							continue;
						}
						goto IL_00FF;
					}
					case 5:
						num2 = 11;
						continue;
					case 6:
						goto IL_03CE;
					case 7:
						num2 = 12;
						continue;
					case 8:
					{
						string text = A_0.ᜅ.ToUpperInvariant();
						num3 = 0;
						int num4 = this.ᜍ.ᜀ() - 2;
						num2 = 3;
						continue;
					}
					case 9:
					{
						int num4;
						if (num3 == num4 - 1)
						{
							num2 = 14;
							continue;
						}
						goto IL_02A3;
					}
					case 10:
						goto IL_00FF;
					case 11:
					{
						spr\u1D66 spr_u1D;
						string text;
						if (!spr_u1D.ᜀ(text, this.ᜈ))
						{
							num2 = 19;
							continue;
						}
						goto IL_00FF;
					}
					case 12:
						if (num3 == 2)
						{
							num2 = 17;
							continue;
						}
						goto IL_0220;
					case 13:
					{
						spr\u20C0 spr_u20C;
						if (!spr_u20C.ᜄ)
						{
							num2 = 30;
							continue;
						}
						goto IL_03CE;
					}
					case 14:
					{
						string text;
						spr\u20C0 spr_u20C2;
						string.Equals(text, spr_u20C2.ᜅ, StringComparison.OrdinalIgnoreCase);
						num2 = 31;
						continue;
					}
					case 15:
					{
						spr\u1D66 spr_u1D;
						if (spr_u1D != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_00FF;
					}
					case 17:
						num2 = 0;
						continue;
					case 18:
						goto IL_01DC;
					case 19:
						num2 = 21;
						continue;
					case 20:
					{
						if (num3 <= 0)
						{
							num2 = 10;
							continue;
						}
						spr\u20C0 spr_u20C = (spr\u20C0)this.ᜍ.ᜂ(num3);
						num2 = 13;
						continue;
					}
					case 21:
					{
						spr\u1D66 spr_u1D;
						if (spr_u1D.ᜁ())
						{
							num2 = 6;
							continue;
						}
						goto IL_00FF;
					}
					case 22:
						num2 = 1;
						continue;
					case 23:
						if (this.ᜈ != null)
						{
							num2 = 8;
							continue;
						}
						return;
					case 24:
						goto IL_01DC;
					case 25:
					{
						int num4;
						spr\u20C0 spr_u20C2 = (spr\u20C0)this.ᜍ.ᜂ(num4);
						num2 = 9;
						continue;
					}
					case 26:
						goto IL_0220;
					case 27:
						goto IL_031D;
					case 28:
						goto IL_02CC;
					case 29:
					{
						int num4;
						if (num3 < num4)
						{
							num2 = 25;
							continue;
						}
						return;
					}
					case 30:
					{
						spr\u20C0 spr_u20C;
						spr\u1D66 spr_u1D = spr_u20C.ᜆ;
						num2 = 15;
						continue;
					}
					case 31:
						goto IL_02A3;
					case 32:
						if (num3 == 0)
						{
							num2 = 33;
							continue;
						}
						num2 = 29;
						continue;
					case 33:
						goto IL_011D;
					}
					if (true)
					{
					}
					if (A_0.ᜀ == XmlNodeType.Element)
					{
						num2 = 22;
						continue;
					}
					goto IL_01B4;
					IL_00FF:
					num2 = 32;
					continue;
					IL_01B4:
					num2 = 23;
					continue;
					IL_01DC:
					num2 = 20;
					continue;
					IL_0220:
					num2 = 4;
					continue;
					IL_02A3:
					this.ᜊ = State.AutoClose;
					this.\u1717 = A_0;
					this.ᜊ();
					this.\u1718 = num3 + 1;
					num2 = 28;
					continue;
					IL_03CE:
					num3--;
					num2 = 18;
				}
				IL_011D:
				break;
				IL_02CC:
				return;
				IL_031D:
				this.ᜊ();
				this.ᜀ(null, XmlNodeType.Text, ClipboardData.b("噩", num) + A_0.ᜅ + ClipboardData.b("呩", num));
				return;
			}
			}
			break;
		}
	}

	// Token: 0x04002175 RID: 8565
	public const string ᜀ = "#unknown";

	// Token: 0x04002176 RID: 8566
	private const string ᜁ = " \t\r\n><";

	// Token: 0x04002177 RID: 8567
	private const string ᜂ = " \t\r\n=/><";

	// Token: 0x04002178 RID: 8568
	private const string ᜃ = " \t\r\n='\"/>";

	// Token: 0x04002179 RID: 8569
	private const string ᜄ = " \t\r\n>";

	// Token: 0x0400217A RID: 8570
	private const string ᜅ = "\t\r\n[]<>";

	// Token: 0x0400217B RID: 8571
	private const string ᜆ = " \t\r\n>";

	// Token: 0x0400217C RID: 8572
	private const string ᜇ = " \t\r\n?";

	// Token: 0x0400217D RID: 8573
	private spr\u2057 ᜈ;

	// Token: 0x0400217E RID: 8574
	private spr\u251B ᜉ;

	// Token: 0x0400217F RID: 8575
	private State ᜊ;

	// Token: 0x04002180 RID: 8576
	private char ᜋ;

	// Token: 0x04002181 RID: 8577
	private string ᜌ;

	// Token: 0x04002182 RID: 8578
	private sprᢐ ᜍ;

	// Token: 0x04002183 RID: 8579
	private spr\u20C0 ᜎ;

	// Token: 0x04002184 RID: 8580
	private spr\u245C ᜏ;

	// Token: 0x04002185 RID: 8581
	private int ᜐ;

	// Token: 0x04002186 RID: 8582
	private Uri ᜑ;

	// Token: 0x04002187 RID: 8583
	private StringBuilder \u1712;

	// Token: 0x04002188 RID: 8584
	private StringBuilder \u1713;

	// Token: 0x04002189 RID: 8585
	private TextWriter \u1714;

	// Token: 0x0400218A RID: 8586
	private bool \u1715;

	// Token: 0x0400218B RID: 8587
	private bool \u1716;

	// Token: 0x0400218C RID: 8588
	private spr\u20C0 \u1717;

	// Token: 0x0400218D RID: 8589
	private int \u1718;

	// Token: 0x0400218E RID: 8590
	private int \u1719;

	// Token: 0x0400218F RID: 8591
	private bool \u171A;

	// Token: 0x04002190 RID: 8592
	private string \u171B;

	// Token: 0x04002191 RID: 8593
	private string \u171C;

	// Token: 0x04002192 RID: 8594
	private string \u171D;

	// Token: 0x04002193 RID: 8595
	private spr\u251B \u171E;

	// Token: 0x04002194 RID: 8596
	private string ᜟ;

	// Token: 0x04002195 RID: 8597
	private TextReader ᜠ;

	// Token: 0x04002196 RID: 8598
	private string ᜡ;

	// Token: 0x04002197 RID: 8599
	private string ᜢ;

	// Token: 0x04002198 RID: 8600
	private string ᜣ;

	// Token: 0x04002199 RID: 8601
	private string ᜤ;

	// Token: 0x0400219A RID: 8602
	private WhitespaceHandling ᜥ;

	// Token: 0x0400219B RID: 8603
	private CaseFolding ᜦ;

	// Token: 0x0400219C RID: 8604
	private bool ᜧ = true;

	// Token: 0x0400219D RID: 8605
	private Dictionary<string, string> ᜨ = new Dictionary<string, string>();
}
