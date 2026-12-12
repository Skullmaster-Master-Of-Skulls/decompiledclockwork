using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Graphics;
using Spire.Pdf.Native;

// Token: 0x0200050D RID: 1293
internal class spr\u23A3 : spr\u2004
{
	// Token: 0x060022DA RID: 8922 RVA: 0x001ADD58 File Offset: 0x001ACD58
	float spr\u2004.ᜌ()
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

	// Token: 0x060022DB RID: 8923 RVA: 0x001ADD9C File Offset: 0x001ACD9C
	Font spr\u2004.ᜏ()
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

	// Token: 0x060022DC RID: 8924 RVA: 0x001ADDE0 File Offset: 0x001ACDE0
	sprᦂ spr\u2004.ᜊ()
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

	// Token: 0x060022DD RID: 8925 RVA: 0x001ADE24 File Offset: 0x001ACE24
	public spr\u23A3(Font A_0, float A_1)
	{
		int num = 14;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uea8b\ue18dﺏ\ue691", num));
		}
		this.ᜄ = A_0;
		this.ᜅ = A_1;
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x001ADE68 File Offset: 0x001ACE68
	spr\u23E2 spr\u2004.ᜎ()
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

	// Token: 0x060022DF RID: 8927 RVA: 0x001ADEAC File Offset: 0x001ACEAC
	bool spr\u2004.ᜀ(PdfFontBase A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				PdfTrueTypeFont pdfTrueTypeFont = A_0 as PdfTrueTypeFont;
				int num = 11;
				for (;;)
				{
					bool flag4;
					switch (num)
					{
					case 0:
						if (!pdfTrueTypeFont.Unicode)
						{
							num = 5;
							continue;
						}
						return flag;
					case 1:
					{
						bool flag2;
						if (flag2)
						{
							num = 6;
							continue;
						}
						num = 9;
						continue;
					}
					case 2:
					{
						bool flag2 = this.ᜄ.Name.Equals(pdfTrueTypeFont.InternalFont.ᜂ().ᜂ);
						bool flag3 = (this.ᜄ.Style & ~(FontStyle.Underline | FontStyle.Strikeout)) == (pdfTrueTypeFont.InternalFont.ᜀ().Style & ~(FontStyle.Underline | FontStyle.Strikeout));
						num = 1;
						continue;
					}
					case 3:
						if (this.ᜄ != null)
						{
							num = 2;
							continue;
						}
						return flag;
					case 4:
						goto IL_017D;
					case 5:
						num = 7;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017D;
						default:
							if (false)
							{
							}
							num = 12;
							continue;
						}
						break;
					case 7:
						if (pdfTrueTypeFont.InternalFont.ᜀ() != null)
						{
							num = 4;
							continue;
						}
						return flag;
					case 8:
						num = 0;
						continue;
					case 9:
						flag4 = false;
						goto IL_0135;
					case 10:
						goto IL_0142;
					case 11:
						if (pdfTrueTypeFont != null)
						{
							num = 8;
							continue;
						}
						return flag;
					case 12:
					{
						bool flag3;
						flag4 = flag3;
						goto IL_0135;
					}
					}
					break;
					IL_0135:
					flag = flag4;
					num = 10;
					continue;
					IL_017D:
					num = 3;
				}
			}
			IL_0142:
			if (true)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x001AE05C File Offset: 0x001AD05C
	void spr\u2004.ᜍ()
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
		this.ᜆ = new spr\u1C3E();
		this.ᜈ = new sprᦂ();
		this.ᜈ();
		spr\u1C3E spr_u1C3E = this.ᜉ();
		this.ᜀ(spr_u1C3E);
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x001AE0C4 File Offset: 0x001AD0C4
	int spr\u2004.ᜂ(char A_0)
	{
		int num = 8;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 7;
				for (;;)
				{
					int num3;
					int num4;
					spr\u254D spr_u254D;
					switch (num2)
					{
					case 0:
						goto IL_0069;
					case 1:
						goto IL_00AC;
					case 2:
						if (num3 >= 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_00C2;
					case 3:
						return num4;
					case 4:
						return num4;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AC;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 6:
						if (num3 < (spr_u254D as sprᠬ).ᜂ())
						{
							num2 = 1;
							continue;
						}
						goto IL_00C2;
					case 7:
						if (A_0 > 'ÿ')
						{
							num2 = 0;
							continue;
						}
						num3 = (int)(A_0 - (char)this.ᜇ.ᜁ.ᜋ);
						num4 = 0;
						spr_u254D = this.ᜈ.ᜁ();
						num2 = 2;
						continue;
					}
					break;
					IL_00AC:
					num4 = spr_u254D.ᜀ(num3);
					num2 = 4;
					continue;
					IL_00C2:
					num4 = this.ᜇ.ᜁ.ᜅ;
					num2 = 3;
				}
			}
			IL_0069:
			if (true)
			{
			}
			throw new PdfException(PdfNamedAction.b("얅\ue787ﾉ\ue08b\uea8dﺏ떑\ue093뚕ﺗ\uf399\uf29b瞧肟쮡쪣삥잧\ud8a9솫쾭쒯\udbb1\udbb3\ud8b5颷\udbb9\udebb톽떿뛁\ue4c3닅ꃇ꿉\ueccb귍룏돑ꛓ럕믗껙맛곝컟싡뇣裥臧觩菫諭闯틱鷳藵\ud8f7铹鏻諽\u20ff焁焃瘅砇攉縋稍甏瘑㐓琕愗㨙栛瘝䤟儡У䀥䜧䐩堫-", num));
		}
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x001AE214 File Offset: 0x001AD214
	int spr\u2004.ᜂ(string A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				int num3;
				int num4;
				int length;
				switch (num2)
				{
				case 0:
					goto IL_00B0;
				case 2:
					goto IL_004D;
				case 3:
					goto IL_00B0;
				case 4:
					return num3;
				case 5:
					if (num4 < length)
					{
						char c = A_0[num4];
						int num5 = ((spr\u2004)this).ᜀ(c);
						num3 += num5;
						num4++;
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num3;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num3 = 0;
				num4 = 0;
				length = A_0.Length;
				num2 = 0;
				continue;
				IL_00B0:
				num2 = 5;
			}
			IL_004D:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uec7f\ueb81\uea83\ue385", num));
		}
		}
	}

	// Token: 0x060022E3 RID: 8931 RVA: 0x001AE30C File Offset: 0x001AD30C
	void spr\u2004.ᜋ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜆ.ᜋ();
				this.ᜆ = null;
				num = 1;
				continue;
			case 1:
				goto IL_0076;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0076;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜆ == null)
			{
				break;
			}
			num = 0;
		}
		IL_0076:
		this.ᜄ = null;
		this.ᜈ = null;
	}

	// Token: 0x060022E4 RID: 8932 RVA: 0x001AE3A0 File Offset: 0x001AD3A0
	private void ᜀ(spr\u1C3E A_0)
	{
		int num = 5;
		int num2 = 2;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				num3 = this.ᜈ.ᜈ;
				goto IL_00D0;
			case 1:
				num3 = this.ᜈ.ᜇ;
				goto IL_00D0;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0257;
				default:
				{
					if (false)
					{
					}
					string text = FontEncoding.WinAnsiEncoding.ToString();
					this.ᜆ.ᜀ(PdfNamedAction.b("욂\ueb84\ue486\ue688\uef8a\ue48c\ue18e\uf690", num), new spr\u2017(text));
					num2 = 4;
					continue;
				}
				}
				break;
			case 4:
				return;
			case 5:
				goto IL_0257;
			case 6:
				goto IL_004B;
			case 7:
				if (this.ᜄ.GdiCharSet != 2)
				{
					num2 = 3;
					continue;
				}
				return;
			case 8:
				if (!this.ᜂ())
				{
					num2 = 5;
					continue;
				}
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			if (true)
			{
			}
			this.ᜆ.ᜀ(PdfNamedAction.b("힂ﲄ\uf786\uec88", num), new spr\u2017(PdfNamedAction.b("얂\uea84\ue986ﶈ", num)));
			this.ᜆ.ᜀ(PdfNamedAction.b("킂\uf084\ue586ﶈ\uf28aﶌ\uea8e", num), new spr\u2017(PdfNamedAction.b("힂\uf784\uf286\uec88\udf8a\uf48cﾎ\uf490", num)));
			this.ᜆ.ᜀ(PdfNamedAction.b("솂\ue484\uf486\uec88춊\ue28c\ue18e\ue590", num), new spr\u2017(this.ᜄ()));
			this.ᜆ.ᜀ(PdfNamedAction.b("얂\uea84\ue986ﶈ쾊\ue88cﲎ\uf290\ue192ﲔ\ue796\ued98\uf49a\uef9c", num), new spr\u1736(A_0));
			this.ᜆ.ᜀ(PdfNamedAction.b("얂\uec84\uf586愈ﾊ캌\ue78e\uf090\ue192", num), new spr\u22BC(this.ᜈ.ᜇ));
			num2 = 8;
			continue;
			IL_00D0:
			int num4 = num3;
			this.ᜆ.ᜀ(PdfNamedAction.b("쾂\ue484\uf486ﶈ좊\ue58c\uee8e\ue390", num), new spr\u22BC(num4));
			this.ᜆ.ᜀ(PdfNamedAction.b("풂\uec84\ue386ﶈ\ue38aﺌ", num), this.ᜈ.ᜁ().ᜀ());
			num2 = 7;
			continue;
			IL_0257:
			num2 = 0;
		}
		IL_004B:
		throw new ArgumentNullException(PdfNamedAction.b("\ue582\uea84\ue986ﶈ쾊\ue88cﲎ\uf290\ue192ﲔ\ue796\ued98\uf49a\uef9c", num));
	}

	// Token: 0x060022E5 RID: 8933 RVA: 0x001AE60C File Offset: 0x001AD60C
	private spr\u1C3E ᜉ()
	{
		int num = 5;
		spr\u1C3E spr_u1C3E;
		sprᬊ sprᬊ;
		for (;;)
		{
			spr_u1C3E = new spr\u1C3E();
			sprᬊ = this.ᜇ.ᜁ;
			spr_u1C3E.ᜀ(PdfNamedAction.b("힂ﲄ\uf786\uec88", num), new spr\u2017(PdfNamedAction.b("얂\uea84\ue986ﶈ쾊\ue88cﲎ\uf290\ue192ﲔ\ue796\ued98\uf49a\uef9c", num)));
			spr_u1C3E.ᜀ(PdfNamedAction.b("얂\uea84\ue986ﶈ얊\uec8c\ue28e\uf490", num), new spr\u2017(this.ᜄ()));
			spr_u1C3E.ᜀ(PdfNamedAction.b("얂\ue984\ue686\uee88\uf88a", num), new spr\u22BC(this.ᜆ()));
			spr_u1C3E.ᜀ(PdfNamedAction.b("얂\uea84\ue986ﶈ즊쾌\ue08e\ue990", num), spr\u2077.ᜀ(this.ᜇ()));
			spr_u1C3E.ᜀ(PdfNamedAction.b("캂\uec84\uf486愈\ue28a\ue38c\ue88e욐朗\uf194\ue396\uf198", num), new spr\u22BC(sprᬊ.ᜅ));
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
				num2 = 0;
				break;
			}
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					spr_u1C3E.ᜀ(PdfNamedAction.b("킂\uf184\ue286\ue488\udd8a", num), new spr\u22BC(this.ᜄ.Bold ? 144 : 72));
					num2 = 1;
					continue;
				case 1:
					spr_u1C3E.ᜀ(PdfNamedAction.b("킂\uf184\ue286\ue488쎊", num), new spr\u22BC(this.ᜄ.Bold ? 144 : 72));
					num2 = 2;
					continue;
				case 2:
					goto IL_0188;
				}
				break;
			}
		}
		IL_0188:
		spr_u1C3E.ᜀ(PdfNamedAction.b("쪂\uf184\ue686\ue588\ue28a\uee8c캎ﾐ\uf492璉\uf296", num), new spr\u22BC(this.ᜄ.Italic ? (this.ᜇ.ᜈ / 10) : 0));
		spr_u1C3E.ᜀ(PdfNamedAction.b("삂\ue484\uf786솈\uee8a\ue48c\ue88e戀\ue792", num), new spr\u22BC((long)((ulong)this.ᜇ.ᜍ)));
		spr_u1C3E.ᜀ(PdfNamedAction.b("\udb82춄\ue286\ue088\uec8a\ue58cﮎ", num), new spr\u22BC((int)this.ᜇ.ᜎ));
		spr_u1C3E.ᜀ(PdfNamedAction.b("슂\uf684\ue486\uec88\ue58a歷", num), new spr\u22BC(this.ᜇ.ᜊ));
		spr_u1C3E.ᜀ(PdfNamedAction.b("잂\ue084\uf486\uea88\uee8a\ue38cﮎ", num), new spr\u22BC(this.ᜇ.ᜋ));
		spr_u1C3E.ᜀ(PdfNamedAction.b("쾂\ue084\ue686\ued88\ue28a\ue38c\ue88e", num), new spr\u22BC(this.ᜇ.ᜐ - this.ᜇ.ᜑ + (int)this.ᜇ.\u1712));
		spr_u1C3E.ᜀ(PdfNamedAction.b("캂\ue484ﾆ\ude88\ue28a\ue98cﮎ戀", num), new spr\u22BC(sprᬊ.ᜆ));
		spr_u1C3E.ᜀ(PdfNamedAction.b("슂\uf384\ue086\ude88\ue28a\ue98cﮎ戀", num), new spr\u22BC(sprᬊ.ᜅ));
		return spr_u1C3E;
	}

	// Token: 0x060022E6 RID: 8934 RVA: 0x001AE8EC File Offset: 0x001AD8EC
	private void ᜈ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			this.ᜇ = default(spr\u17F7);
			this.ᜇ.ᜀ = (uint)Marshal.SizeOf(typeof(spr\u17F7));
			Bitmap bitmap = new Bitmap(1, 1);
			goto IL_0046;
			try
			{
				for (;;)
				{
					IL_0046:
					Graphics graphics = Graphics.FromImage(bitmap);
					try
					{
						for (;;)
						{
							float num = 72000f / graphics.DpiX;
							Font font = new Font(this.ᜄ.Name, num, this.ᜄ.Style, GraphicsUnit.Point);
							IntPtr hdc = graphics.GetHdc();
							IntPtr intPtr = font.ToHfont();
							IntPtr intPtr2 = sprᱚ.SelectObject(hdc, intPtr);
							int outlineTextMetrics = sprᱚ.GetOutlineTextMetrics(hdc, (int)this.ᜇ.ᜀ, ref this.ᜇ);
							int num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0115;
								case 1:
									goto IL_0115;
								case 2:
									if (outlineTextMetrics != 0)
									{
										num2 = 3;
										continue;
									}
									this.ᜅ();
									num2 = 0;
									continue;
								case 3:
									this.ᜁ(hdc);
									num2 = 1;
									continue;
								case 4:
									goto IL_0159;
								}
								break;
								IL_0115:
								sprᱚ.SelectObject(hdc, intPtr2);
								sprᱚ.DeleteObject(intPtr);
								graphics.ReleaseHdc(hdc);
								font.Dispose();
								this.ᜇ.ᜁ.ᜅ = ((spr\u2004)this).ᜀ(' ');
								num2 = 4;
							}
						}
						IL_0159:;
					}
					finally
					{
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0196;
							case 1:
								((IDisposable)graphics).Dispose();
								num2 = 0;
								continue;
							}
							if (graphics == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_0196:;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_01AF;
					}
				}
				IL_01AF:
				if (false)
				{
				}
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)bitmap).Dispose();
						num2 = 1;
						continue;
					case 1:
						goto IL_01F2;
					}
					if (bitmap == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_01F2:;
			}
			return;
		}
		}
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x001AEB2C File Offset: 0x001ADB2C
	private RectangleF ᜇ()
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
		int num = this.ᜇ.ᜏ.ᜀ;
		int num2 = this.ᜇ.ᜏ.ᜂ;
		int ᜑ = this.ᜇ.ᜑ;
		int num3 = this.ᜇ.ᜐ + (int)this.ᜇ.\u1712;
		RectangleF rectangleF = new RectangleF((float)num, (float)ᜑ, (float)(num2 - num), (float)(num3 - ᜑ));
		return rectangleF;
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x001AEBC4 File Offset: 0x001ADBC4
	private int ᜆ()
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 14;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.ᜃ())
					{
						num2 = 16;
						continue;
					}
					goto IL_00E0;
				case 1:
					if (!this.ᜀ())
					{
						num2 = 8;
						continue;
					}
					goto IL_019C;
				case 2:
					num |= 1;
					num2 = 4;
					continue;
				case 3:
					return num;
				case 4:
					goto IL_00B2;
				case 5:
					num |= 64;
					goto IL_013A;
				case 6:
					goto IL_00E0;
				case 7:
					if (this.ᜃ())
					{
						num2 = 12;
						continue;
					}
					goto IL_008F;
				case 8:
					num |= 2;
					num2 = 17;
					continue;
				case 9:
					goto IL_008F;
				case 10:
					num |= 8;
					num2 = 11;
					continue;
				case 11:
					goto IL_006F;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013A;
					default:
						if (false)
						{
						}
						num |= 4;
						num2 = 9;
						continue;
					}
					break;
				case 13:
					if (this.ᜄ.Italic)
					{
						num2 = 5;
						continue;
					}
					return num;
				case 14:
					if (this.ᜂ())
					{
						num2 = 2;
						continue;
					}
					goto IL_00B2;
				case 15:
					if (this.ᜁ())
					{
						num2 = 10;
						continue;
					}
					goto IL_006F;
				case 16:
					num |= 32;
					num2 = 6;
					continue;
				case 17:
					goto IL_019C;
				}
				break;
				IL_006F:
				num2 = 0;
				continue;
				IL_008F:
				num2 = 15;
				continue;
				IL_00B2:
				if (true)
				{
				}
				num2 = 1;
				continue;
				IL_00E0:
				num2 = 13;
				continue;
				IL_013A:
				num2 = 3;
				continue;
				IL_019C:
				num2 = 7;
			}
		}
		return num;
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x001AED94 File Offset: 0x001ADD94
	private void ᜁ(IntPtr A_0)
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
		sprᬊ sprᬊ = this.ᜇ.ᜁ;
		this.ᜈ.ᜀ = (float)this.ᜇ.ᜐ;
		this.ᜈ.ᜁ = (float)this.ᜇ.ᜑ;
		this.ᜈ.ᜇ = (int)sprᬊ.ᜋ;
		this.ᜈ.ᜈ = (int)sprᬊ.ᜌ;
		this.ᜈ.ᜆ = (float)(this.ᜇ.ᜐ - this.ᜇ.ᜑ + (int)this.ᜇ.\u1712);
		this.ᜈ.ᜉ = (int)this.ᜇ.\u1712;
		this.ᜈ.ᜅ = this.ᜅ;
		this.ᜈ.ᜀ(new sprᠬ(this.ᜀ(A_0)));
		this.ᜈ.ᜂ = this.ᜄ.Name;
		this.ᜈ.ᜄ = this.ᜄ();
		this.ᜈ.ᜊ = this.ᜇ.ᜉ / (float)(this.ᜇ.\u1714.ᜀ + this.ᜇ.\u1714.ᜁ);
		this.ᜈ.ᜋ = this.ᜇ.ᜉ / (float)(this.ᜇ.\u1716.ᜀ + this.ᜇ.\u1716.ᜁ);
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x001AEF38 File Offset: 0x001ADF38
	private int[] ᜀ(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			int[] array;
			for (;;)
			{
				int num = this.ᜈ.ᜇ;
				int num2 = 8;
				for (;;)
				{
					if (true)
					{
					}
					int num3;
					int num6;
					switch (num2)
					{
					case 0:
						num2 = 7;
						continue;
					case 1:
						goto IL_00C7;
					case 2:
						sprᱚ.ᜀ(A_0, num, num3, array);
						num2 = 10;
						continue;
					case 3:
					{
						if (Environment.OSVersion.Platform >= PlatformID.Win32NT)
						{
							goto IL_0196;
						}
						Size empty = Size.Empty;
						int num4 = 0;
						int num5 = array.Length;
						num2 = 4;
						continue;
					}
					case 4:
						goto IL_00C7;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0196;
						default:
							goto IL_0105;
						}
						break;
					case 6:
					{
						int num4;
						int num5;
						if (num4 >= num5)
						{
							num2 = 5;
							continue;
						}
						string text = (num + num4).ToString();
						Size empty;
						sprᱚ.ᜀ(A_0, text, text.Length, ref empty);
						array[num4] = empty.Width;
						num4++;
						num2 = 1;
						continue;
					}
					case 7:
						num6 = this.ᜈ.ᜈ;
						goto IL_016C;
					case 8:
						if (!this.ᜂ())
						{
							num2 = 0;
							continue;
						}
						num2 = 9;
						continue;
					case 9:
						num6 = this.ᜈ.ᜇ;
						goto IL_016C;
					case 10:
						goto IL_00A6;
					}
					break;
					IL_00C7:
					num2 = 6;
					continue;
					IL_016C:
					num3 = num6;
					int num7 = num3 - num + 1;
					array = new int[num7];
					num2 = 3;
					continue;
					IL_0196:
					num2 = 2;
				}
			}
			IL_00A6:
			return array;
			IL_0105:
			if (false)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x060022EB RID: 8939 RVA: 0x001AF0F0 File Offset: 0x001AE0F0
	private string ᜅ()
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
		IntPtr intPtr = Marshal.AllocHGlobal(4);
		uint lastError = spr\u222E.GetLastError();
		uint num = spr\u222E.FormatMessage(FormatMessageFlags.AllocateBuffer | FormatMessageFlags.FromSystem, (IntPtr)0, lastError, 0U, intPtr, 4U, (IntPtr)0);
		byte[] array = new byte[4];
		Marshal.Copy(intPtr, array, 0, 4);
		int num2 = BitConverter.ToInt32(array, 0);
		Marshal.FreeHGlobal(intPtr);
		intPtr = new IntPtr(num2);
		array = new byte[num];
		Marshal.Copy(intPtr, array, 0, (int)num);
		Marshal.FreeHGlobal(intPtr);
		return Encoding.UTF8.GetString(array);
	}

	// Token: 0x060022EC RID: 8940 RVA: 0x001AF1A4 File Offset: 0x001AE1A4
	private string ᜄ()
	{
		int num = 3;
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num2 = 14;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0229;
				case 1:
					if (true)
					{
					}
					goto IL_01BE;
				case 2:
					goto IL_0194;
				case 3:
				{
					spr\u203D spr_u203D = new spr\u203D(this.ᜄ, this.ᜄ.Size);
					num2 = 4;
					continue;
				}
				case 4:
				{
					spr\u203D spr_u203D;
					if (spr_u203D.ᜏ() != null)
					{
						num2 = 15;
						continue;
					}
					stringBuilder.Append(this.ᜁ(spr_u203D.\u1714()));
					num2 = 12;
					continue;
				}
				case 5:
					stringBuilder.Append(PdfNamedAction.b("궀솂\uea84\ueb86\ued88", num));
					num2 = 2;
					continue;
				case 6:
					if (this.ᜄ.Bold)
					{
						num2 = 5;
						continue;
					}
					num2 = 13;
					continue;
				case 7:
					stringBuilder.Append(PdfNamedAction.b("궀쪂\uf184\ue686\ue588\ue28a\uee8c", num));
					num2 = 8;
					continue;
				case 8:
					goto IL_01B9;
				case 9:
					if (this.ᜄ.Bold)
					{
						num2 = 11;
						continue;
					}
					goto IL_008A;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007D;
					default:
						if (false)
						{
						}
						goto IL_01BE;
					}
					break;
				case 11:
					num2 = 16;
					continue;
				case 12:
					goto IL_01BE;
				case 13:
					if (this.ᜄ.Italic)
					{
						num2 = 7;
						continue;
					}
					goto IL_026F;
				case 14:
					if (this.ᜀ(this.ᜄ.Name))
					{
						goto IL_007D;
					}
					stringBuilder.Append(this.ᜁ(this.ᜄ.Name));
					num2 = 10;
					continue;
				case 15:
				{
					spr\u203D spr_u203D;
					stringBuilder.Append(this.ᜁ(spr_u203D.ᜏ()));
					num2 = 1;
					continue;
				}
				case 16:
					if (this.ᜄ.Italic)
					{
						num2 = 17;
						continue;
					}
					goto IL_008A;
				case 17:
					stringBuilder.Append(PdfNamedAction.b("궀솂\uea84\ueb86\ued88슊歷\uee8e\ufd90朗\uf694", num));
					num2 = 0;
					continue;
				}
				break;
				IL_007D:
				num2 = 3;
				continue;
				IL_008A:
				num2 = 6;
				continue;
				IL_01BE:
				num2 = 9;
			}
		}
		IL_0194:
		IL_01B9:
		IL_0229:
		IL_026F:
		return stringBuilder.ToString();
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x001AF428 File Offset: 0x001AE428
	private string ᜁ(string A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			StringBuilder stringBuilder;
			for (;;)
			{
				int num3;
				int num5;
				switch (num2)
				{
				case 0:
				{
					byte b;
					if (this.ᜀ(b))
					{
						num2 = 8;
						continue;
					}
					stringBuilder.AppendFormat(PdfNamedAction.b("ꂂﺄ랆뎈펊뾌\uf28e", num), b);
					num2 = 6;
					continue;
				}
				case 1:
					goto IL_02C4;
				case 2:
					goto IL_019E;
				case 3:
					goto IL_02E5;
				case 4:
				{
					char[] array = A_0.ToCharArray();
					num3 = 0;
					int num4 = array.Length;
					num2 = 22;
					continue;
				}
				case 5:
					goto IL_02C4;
				case 6:
					goto IL_019E;
				case 7:
				{
					char[] array;
					if (this.ᜀ(array[num3]))
					{
						num2 = 10;
						continue;
					}
					stringBuilder.AppendFormat(PdfNamedAction.b("ꂂﺄ랆뎈펊뾌\uf28e", num), (byte)array[num3]);
					num2 = 5;
					continue;
				}
				case 8:
				{
					byte b;
					stringBuilder.Append((char)b);
					num2 = 2;
					continue;
				}
				case 9:
					goto IL_02D9;
				case 10:
				{
					char[] array;
					stringBuilder.Append(array[num3]);
					num2 = 16;
					continue;
				}
				case 11:
				{
					if (this.ᜀ(A_0))
					{
						num2 = 4;
						continue;
					}
					byte[] bytes = PdfTrueTypeFont.ᜁ.GetBytes(A_0);
					num5 = 0;
					int num6 = bytes.Length;
					num2 = 15;
					continue;
				}
				case 13:
				{
					char[] array;
					if (!this.ᜁ(array[num3]))
					{
						num2 = 19;
						continue;
					}
					stringBuilder.Append(array[num3]);
					num2 = 1;
					continue;
				}
				case 14:
					goto IL_022D;
				case 15:
					goto IL_020C;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02D9;
					default:
						if (false)
						{
						}
						goto IL_02C4;
					}
					break;
				case 17:
				{
					int num6;
					if (num5 >= num6)
					{
						num2 = 14;
						continue;
					}
					byte[] bytes;
					byte b = bytes[num5];
					num2 = 0;
					continue;
				}
				case 18:
					goto IL_0098;
				case 19:
					num2 = 7;
					continue;
				case 20:
					goto IL_020C;
				case 21:
				{
					int num4;
					if (num3 >= num4)
					{
						num2 = 9;
						continue;
					}
					num2 = 13;
					continue;
				}
				case 22:
					goto IL_00C4;
				case 23:
					goto IL_00C4;
				}
				if (A_0 == null)
				{
					num2 = 18;
					continue;
				}
				stringBuilder = new StringBuilder();
				num2 = 11;
				continue;
				IL_00C4:
				num2 = 21;
				continue;
				IL_019E:
				num5++;
				num2 = 20;
				continue;
				IL_020C:
				num2 = 17;
				continue;
				IL_02C4:
				num3++;
				num2 = 23;
				continue;
				IL_02D9:
				num2 = 3;
			}
			IL_0098:
			throw new ArgumentNullException(PdfNamedAction.b("\ue582\uea84\ue986ﶈ얊\uec8c\ue28e\uf490", num));
			IL_022D:
			goto IL_02EF;
			IL_02E5:
			if (true)
			{
			}
			IL_02EF:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x060022EE RID: 8942 RVA: 0x001AF72C File Offset: 0x001AE72C
	private bool ᜀ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				char[] array = A_0.ToCharArray();
				char[] array2 = array;
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
						{
							if (false)
							{
							}
							if (num >= array2.Length)
							{
								num2 = 2;
								continue;
							}
							char c = array2[num];
							num2 = 6;
							continue;
						}
						}
						break;
					case 1:
					{
						bool flag;
						return flag;
					}
					case 2:
						return false;
					case 3:
					{
						bool flag = true;
						num2 = 1;
						continue;
					}
					case 4:
						goto IL_005C;
					case 5:
						goto IL_005C;
					case 6:
					{
						char c;
						if (c > 'ÿ')
						{
							num2 = 3;
							continue;
						}
						num++;
						num2 = 5;
						continue;
					}
					}
					break;
					IL_005C:
					num2 = 0;
				}
			}
			return false;
		}
	}

	// Token: 0x060022EF RID: 8943 RVA: 0x001AF81C File Offset: 0x001AE81C
	private bool ᜁ(char A_0)
	{
		while (A_0 > 'ÿ')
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
				return true;
			}
		}
		return false;
	}

	// Token: 0x060022F0 RID: 8944 RVA: 0x001AF864 File Offset: 0x001AE864
	private bool ᜀ(char A_0)
	{
		while (!char.IsLetter(A_0))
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
				return char.IsNumber(A_0);
			}
		}
		return true;
	}

	// Token: 0x060022F1 RID: 8945 RVA: 0x001AF8B4 File Offset: 0x001AE8B4
	private bool ᜀ(byte A_0)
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
		return this.ᜀ((char)A_0);
	}

	// Token: 0x060022F2 RID: 8946 RVA: 0x001AF8F8 File Offset: 0x001AE8F8
	private bool ᜃ()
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
		return this.ᜇ.ᜁ.\u1713 == 2;
	}

	// Token: 0x060022F3 RID: 8947 RVA: 0x001AF948 File Offset: 0x001AE948
	private bool ᜂ()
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
		return (this.ᜇ.ᜁ.\u1712 & 1) != 1;
	}

	// Token: 0x060022F4 RID: 8948 RVA: 0x001AF99C File Offset: 0x001AE99C
	private bool ᜁ()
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
		return (this.ᜇ.ᜁ.\u1712 & 64) == 64;
	}

	// Token: 0x060022F5 RID: 8949 RVA: 0x001AF9F0 File Offset: 0x001AE9F0
	private bool ᜀ()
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
		return (this.ᜇ.ᜁ.\u1712 & 32) == 32;
	}

	// Token: 0x04001D9C RID: 7580
	private const string ᜀ = ",Bold";

	// Token: 0x04001D9D RID: 7581
	private const string ᜁ = ",BoldItalic";

	// Token: 0x04001D9E RID: 7582
	private const string ᜂ = ",Italic";

	// Token: 0x04001D9F RID: 7583
	private const float ᜃ = 72000f;

	// Token: 0x04001DA0 RID: 7584
	private Font ᜄ;

	// Token: 0x04001DA1 RID: 7585
	private float ᜅ;

	// Token: 0x04001DA2 RID: 7586
	private spr\u1C3E ᜆ;

	// Token: 0x04001DA3 RID: 7587
	private spr\u17F7 ᜇ;

	// Token: 0x04001DA4 RID: 7588
	private sprᦂ ᜈ;
}
