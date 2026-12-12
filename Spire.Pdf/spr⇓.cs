using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020008A2 RID: 2210
internal class spr\u21D3
{
	// Token: 0x06004432 RID: 17458 RVA: 0x0036A784 File Offset: 0x00369784
	public spr\u21D3(Stream A_0)
		: this(A_0, false)
	{
	}

	// Token: 0x06004433 RID: 17459 RVA: 0x0036A79C File Offset: 0x0036979C
	public spr\u21D3(Stream A_0, bool A_1)
	{
		int num = 15;
		this.\u1712 = 1L;
		this.\u1715 = new byte[4];
		this.\u1716 = new byte[65535];
		this.\u171D = true;
		this.\u171E = true;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("ﺌﮎ\ue390\uf692\uf494殺", num));
		}
		if (A_0.Length == 0L)
		{
			throw new ArgumentException(PdfNamedAction.b("ﺌﮎ\ue390\uf692\uf494殺릘뚚붜\uec9e햠톢첤즦캨讪캬캮\udfb0鎲\udbb4\ud8b6춸鮺\udfbc\udabe\ue1c0ꛂ\ua8c4럆뷈닊", num));
		}
		this.ᜑ = A_0;
		this.\u1717 = A_1;
		if (!this.\u1717)
		{
			this.ᜊ();
		}
		this.ᜉ();
	}

	// Token: 0x06004434 RID: 17460 RVA: 0x0036A84C File Offset: 0x0036984C
	protected internal int ᜁ()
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
		return this.\u1714;
	}

	// Token: 0x06004435 RID: 17461 RVA: 0x0036A890 File Offset: 0x00369890
	protected internal long ᜃ()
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
		return this.ᜑ.Length - this.ᜑ.Position + (long)this.\u1714 >> 3;
	}

	// Token: 0x06004436 RID: 17462 RVA: 0x0036A8EC File Offset: 0x003698EC
	protected void ᜈ()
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
		this.\u1712 = 1L;
	}

	// Token: 0x06004437 RID: 17463 RVA: 0x0036A930 File Offset: 0x00369930
	protected void ᜁ(byte[] A_0, int A_1, int A_2)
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
		spr\u20B3.ᜀ(ref this.\u1712, A_0, A_1, A_2);
	}

	// Token: 0x06004438 RID: 17464 RVA: 0x0036A97C File Offset: 0x0036997C
	protected internal void ᜄ()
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
		this.\u1713 >>= this.\u1714 & 7;
		this.\u1714 &= -8;
	}

	// Token: 0x06004439 RID: 17465 RVA: 0x0036A9E0 File Offset: 0x003699E0
	protected internal int ᜂ(byte[] A_0, int A_1, int A_2)
	{
		int num = 16;
		int num2 = 18;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 14;
				continue;
			case 1:
				if (A_2 > 0)
				{
					num2 = 19;
					continue;
				}
				return num3;
			case 2:
				num2 = 17;
				continue;
			case 3:
				goto IL_019F;
			case 4:
				goto IL_01E4;
			case 5:
				if ((this.\u1714 & 7) != 0)
				{
					num2 = 20;
					continue;
				}
				num2 = 6;
				continue;
			case 6:
				if (A_2 == 0)
				{
					num2 = 16;
					continue;
				}
				num3 = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_015D;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			case 7:
				goto IL_013E;
			case 8:
				if (A_2 < 0)
				{
					num2 = 3;
					continue;
				}
				num2 = 21;
				continue;
			case 9:
				goto IL_01A4;
			case 10:
				goto IL_020A;
			case 11:
				goto IL_01A4;
			case 12:
				if (this.\u1714 > 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_013E;
			case 13:
				goto IL_008D;
			case 14:
				if (A_2 <= 0)
				{
					num2 = 7;
					continue;
				}
				A_0[A_1++] = (byte)this.\u1713;
				this.\u1714 -= 8;
				this.\u1713 >>= 8;
				A_2--;
				num3++;
				num2 = 9;
				continue;
			case 15:
				goto IL_0241;
			case 16:
				return 0;
			case 17:
				if (A_1 > A_0.Length - 1)
				{
					num2 = 15;
					continue;
				}
				num2 = 8;
				continue;
			case 19:
				num3 += this.ᜑ.Read(A_0, A_1, A_2);
				num2 = 4;
				continue;
			case 20:
				goto IL_0180;
			case 21:
				if (A_2 > A_0.Length - A_1)
				{
					num2 = 10;
					continue;
				}
				goto IL_015D;
			case 22:
				if (true)
				{
				}
				if (A_1 >= 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_00D4;
			}
			if (A_0 == null)
			{
				num2 = 13;
				continue;
			}
			num2 = 22;
			continue;
			IL_013E:
			num2 = 1;
			continue;
			IL_015D:
			num2 = 5;
			continue;
			IL_01A4:
			num2 = 12;
		}
		IL_008D:
		throw new ArgumentNullException(PdfNamedAction.b("\uec8d\ue58f\uf491\uf293\uf395\uea97", num));
		IL_00D4:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue18d\uf68f\uf491\ue793\uf395\uec97", num), PdfNamedAction.b("속\uf68f\uf491\ue793\uf395\uec97몙ﾛﾝ캟芡쪣즥\udca7誩캫쮭邯\udeb1톳억쮷骹좻횽ꆿ곁\ue4c3볅귇룉ꏋ\ueecd뿏ꃑ\uf4d3뇕\uaad7뿙뷛ꫝ藟郡쓣鋥胧诩苫컭鋯蟱鋳郵鷷裹\udcfb鋽旿氁挃爅怇⨉ℋ⸍ℏ㰑", num));
		IL_0180:
		throw new NotSupportedException(PdfNamedAction.b("\udc8d\uf58f\uf391\uf093ﾕ\uf697ﶙ벛\uf19d욟芡톣좥즧용삫잭\ud7af\udcb1톳튵颷\udeb9\uddbb쪽ꆿ\ue2c1귃뗅\ue8c7\ua4c9ꏋ뫍\uf0cfꇑꇓꛕ꣗뗙껛ꫝ藟蛡쫣", num));
		IL_019F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue28d\uf58fﲑ\uf393\ue295\uf097", num), PdfNamedAction.b("슍\uf58fﲑ\uf393\ue295\uf097몙ﾛﾝ캟芡쪣즥\udca7誩캫쮭邯\udeb1톳억쮷骹좻횽ꆿ곁\ue4c3볅귇룉ꏋ\ue0cd", num));
		IL_01E4:
		return num3;
		IL_020A:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue28d\uf58fﲑ\uf393\ue295\uf097", num), PdfNamedAction.b("슍\uf58fﲑ\uf393\ue295\uf097몙\uf59b\ued9d肟횡쮣즥袧용춫\udcad\ud7afힱ骳", num));
		IL_0241:
		goto IL_00D4;
	}

	// Token: 0x0600443A RID: 17466 RVA: 0x0036ACE0 File Offset: 0x00369CE0
	protected void ᜂ()
	{
		int num = 7;
		for (;;)
		{
			int num2;
			int num3;
			int num4;
			switch (num)
			{
			case 0:
				return;
			case 1:
				return;
			case 2:
				goto IL_00A8;
			case 3:
				goto IL_00A0;
			case 4:
				if (num2 == 0)
				{
					num = 6;
					continue;
				}
				if (true)
				{
				}
				num3 = this.ᜑ.Read(this.\u1715, 0, num2);
				num4 = 0;
				num = 5;
				continue;
			case 5:
				goto IL_00A0;
			case 6:
				num = 0;
				continue;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A8;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			num2 = 4 - (this.\u1714 >> 3) - (((this.\u1714 & 7) != 0) ? 1 : 0);
			num = 4;
			continue;
			IL_00A0:
			num = 2;
			continue;
			IL_00A8:
			if (num4 >= num3)
			{
				num = 1;
			}
			else
			{
				this.\u1713 |= (uint)((uint)this.\u1715[num4] << this.\u1714);
				this.\u1714 += 8;
				num4++;
				num = 3;
			}
		}
	}

	// Token: 0x0600443B RID: 17467 RVA: 0x0036AE0C File Offset: 0x00369E0C
	protected internal int ᜀ(int A_0)
	{
		int num = 11;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00A2:
			if (A_0 > 32)
			{
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
			break;
		default:
			if (false)
			{
			}
			num2 = 6;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.\u1714 < A_0)
				{
					num2 = 5;
					continue;
				}
				goto IL_00DF;
			case 1:
				goto IL_00AF;
			case 2:
				goto IL_00DF;
			case 3:
				return -1;
			case 4:
				goto IL_00A2;
			case 5:
				this.ᜂ();
				num2 = 2;
				continue;
			case 7:
				goto IL_0065;
			case 8:
				if (this.\u1714 < A_0)
				{
					num2 = 3;
					continue;
				}
				goto IL_0122;
			}
			if (A_0 < 0)
			{
				num2 = 7;
				continue;
			}
			if (true)
			{
			}
			num2 = 4;
			continue;
			IL_00DF:
			num2 = 8;
		}
		IL_0065:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uea88\ue48a\uf88c\ue18e\ue590", num), PdfNamedAction.b("쮈\ue28a歷ﲎ놐\uf092杖\ue296\uf798\uef9a붜ﲞ삠춢薤즦욨\udfaa趬춮풰鎲\ud9b4튶쪸좺鶼쮾\ua9c0ꋂꯄ\ue7c6돈껊뿌ꃎ\uffd0", num));
		IL_00AF:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uea88\ue48a\uf88c\ue18e\ue590", num), PdfNamedAction.b("쪈\ue48a\uf88c\ue18e\ue590뎒杖\uf196릘連\uf49c\ueb9e튠莢첤풦覨\udfaa슬삮醰\udfb2풴얶\udeb8\udeba鎼", num));
		IL_0122:
		uint num3 = ~(uint.MaxValue << A_0);
		return (int)(this.\u1713 & num3);
	}

	// Token: 0x0600443C RID: 17468 RVA: 0x0036AF50 File Offset: 0x00369F50
	protected internal void ᜁ(int A_0)
	{
		int num = 11;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0146;
			case 1:
				if (A_0 > 0)
				{
					num2 = 4;
					continue;
				}
				return;
			case 3:
				if (A_0 == 0)
				{
					num2 = 9;
					continue;
				}
				num2 = 6;
				continue;
			case 4:
				this.ᜑ.Position += (long)(A_0 >> 3);
				A_0 &= 7;
				num2 = 10;
				continue;
			case 5:
				goto IL_00BC;
			case 6:
				if (A_0 >= this.\u1714)
				{
					num2 = 7;
					continue;
				}
				this.\u1714 -= A_0;
				this.\u1713 >>= A_0;
				num2 = 0;
				continue;
			case 7:
				A_0 -= this.\u1714;
				this.\u1714 = 0;
				this.\u1713 = 0U;
				num2 = 1;
				continue;
			case 8:
				goto IL_0054;
			case 9:
				return;
			case 10:
				if (true)
				{
				}
				if (A_0 > 0)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0148;
					}
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				return;
			}
			if (A_0 < 0)
			{
				num2 = 8;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0054:
		goto IL_0148;
		IL_00BC:
		this.ᜂ();
		this.\u1714 -= A_0;
		this.\u1713 >>= A_0;
		return;
		IL_0146:
		return;
		IL_0148:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uea88\ue48a\uf88c\ue18e\ue590", num), PdfNamedAction.b("쮈\ue28a歷ﲎ놐\uf092杖\ue296\uf798\uef9a붜ﲞ삠춢薤즦욨\udfaa趬춮풰鎲\ud9b4튶쪸좺鶼쮾\ua9c0ꋂꯄ\ue7c6돈껊뿌ꃎ\uffd0", num));
	}

	// Token: 0x0600443D RID: 17469 RVA: 0x0036B118 File Offset: 0x0036A118
	protected internal int ᜂ(int A_0)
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
			int num = this.ᜀ(A_0);
			if (num != -1)
			{
				this.\u1714 -= A_0;
				this.\u1713 >>= A_0;
				return num;
			}
			break;
		}
		}
		if (true)
		{
		}
		return -1;
	}

	// Token: 0x0600443E RID: 17470 RVA: 0x0036B184 File Offset: 0x0036A184
	protected internal int ᜇ()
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
		int num = this.ᜂ(8) << 8;
		return num | this.ᜂ(8);
	}

	// Token: 0x0600443F RID: 17471 RVA: 0x0036B1D4 File Offset: 0x0036A1D4
	protected internal int ᜅ()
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
		int num = this.ᜂ(8);
		return num | (this.ᜂ(8) << 8);
	}

	// Token: 0x06004440 RID: 17472 RVA: 0x0036B224 File Offset: 0x0036A224
	protected internal long ᜆ()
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
		long num = (long)((ulong)((ulong)this.ᜂ(8) << 24));
		num |= (long)((ulong)((ulong)this.ᜂ(8) << 16));
		num |= (long)((ulong)((ulong)this.ᜂ(8) << 8));
		return num | (long)((ulong)this.ᜂ(8));
	}

	// Token: 0x06004441 RID: 17473 RVA: 0x0036B294 File Offset: 0x0036A294
	protected void ᜊ()
	{
		int num = 5;
		for (;;)
		{
			int num2 = this.ᜇ();
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0054;
				case 1:
					goto IL_00D6;
				case 2:
					if (num2 == -1)
					{
						num3 = 0;
						continue;
					}
					goto IL_0081;
				case 3:
					goto IL_00AF;
				case 4:
					goto IL_0190;
				case 5:
					if ((num2 & 3840) != 2048)
					{
						num3 = 4;
						continue;
					}
					this.\u1718 = (int)Math.Pow(2.0, (double)(((num2 & 61440) >> 12) + 8));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
						if (false)
						{
						}
						num3 = 9;
						continue;
					}
					break;
				case 6:
					goto IL_0150;
				case 7:
					if ((num2 & 32) >> 5 == 1)
					{
						num3 = 1;
						continue;
					}
					return;
				case 8:
					if (true)
					{
					}
					if (num2 % 31 != 0)
					{
						num3 = 3;
						continue;
					}
					num3 = 5;
					continue;
				case 9:
					if (this.\u1718 > 65535)
					{
						num3 = 6;
						continue;
					}
					num3 = 7;
					continue;
				}
				break;
				IL_0081:
				num3 = 8;
			}
		}
		IL_0054:
		throw new Exception(PdfNamedAction.b("쮂\ue084\ue686\ued88\uee8aﾌ꾎ﺐ\uf592떔\ue396\uf198ﺚ붜\uec9e햠톢삤욦쒨讪캬캮\udfb0鎲\udbb4\ud8b6춸鮺\udfbc\udabe\ue1c0뇂ꃄꛆ귈\ue5ca", num));
		IL_00AF:
		throw new FormatException(PdfNamedAction.b("쮂\ue084\ue686\ued88\uee8aﾌ꾎\uf290ﮒ\uf094\uf496\uf298\ue89a\ue89c\uf29e膠쪢즤쮦첨첪첬쎮", num));
		IL_00D6:
		throw new NotImplementedException(PdfNamedAction.b("삂\uf084\uf486ﶈ\ue48a\ue08c꾎\uf590朗\uf694\ue396\uf098\uf49a\uf39cﺞ펠\udaa2薤캦\udaa8讪쎬삮얰鎲운슶즸쮺튼춾뗀ꛂꇄ\ue7c6\ua8c8뿊\uedcc믎말뛒\uf5d4뫖뛘뛚룜뇞闠췢", num));
		IL_0150:
		throw new FormatException(PdfNamedAction.b("횂\ueb84\uf486ﲈﮊﶌ\ue08e\ue390\ue792\uf094\uf396릘\uec9a\uf49c\uf19e얠첢튤螦\udaa8슪\ud7ac쪮醰햲\udab4얶馸\udfba\ud8bc\ud9be귀ꋂ뇄ꋆ\ue9c8\ua8caꋌꋎꇐꇒ냔ꓖ\uaad8닚닜뇞쇠転胤鏦臨蓪觬쇮", num));
		IL_0190:
		throw new FormatException(PdfNamedAction.b("횂\ueb84\uf486ﲈﮊﶌ\ue08e\ue390\ue792\uf094\uf396릘\uf89a\uf29c\uf29e토톢삤풦\udaa8슪슬솮醰\udeb2킴쎶톸풺\ud9bc醾", num));
	}

	// Token: 0x06004442 RID: 17474 RVA: 0x0036B44C File Offset: 0x0036A44C
	protected string ᜀ(int A_0, int A_1)
	{
		int num = 5;
		string text;
		for (;;)
		{
			IL_0053:
			text = "";
			int num2 = 0;
			int num3 = 3;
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
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						goto IL_00D1;
					case 1:
						if (num2 >= A_1)
						{
							num3 = 4;
							continue;
						}
						num3 = 5;
						continue;
					case 2:
						goto IL_0065;
					case 3:
						goto IL_00D1;
					case 4:
						return text;
					case 5:
						if ((num2 & 7) == 0)
						{
							num3 = 6;
							continue;
						}
						goto IL_0065;
					case 6:
						text = PdfNamedAction.b("ꎂ", num) + text;
						num3 = 2;
						continue;
					}
					goto IL_0053;
					IL_00D1:
					num3 = 1;
					continue;
					IL_0065:
					text = (A_0 & 1).ToString() + text;
					A_0 >>= 1;
					num2++;
					break;
				}
				num3 = 0;
			}
		}
		return text;
	}

	// Token: 0x06004443 RID: 17475 RVA: 0x0036B548 File Offset: 0x0036A548
	protected void ᜀ(out sprḳ A_0, out sprḳ A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			byte[] array;
			for (;;)
			{
				byte b = 0;
				num2 = this.ᜂ(5);
				num3 = this.ᜂ(5);
				int num4 = this.ᜂ(4);
				if (true)
				{
				}
				int num5 = 20;
				for (;;)
				{
					int num8;
					bool flag;
					int num9;
					int num11;
					switch (num5)
					{
					case 0:
					{
						if (num4 < 0)
						{
							num5 = 12;
							continue;
						}
						num2 += 257;
						num3++;
						int num6 = num2 + num3;
						array = new byte[num6];
						byte[] array2 = new byte[19];
						num4 += 4;
						int num7 = 0;
						num5 = 4;
						continue;
					}
					case 1:
						goto IL_041C;
					case 2:
					{
						int num6;
						int num7;
						if (num7 + num8 > num6)
						{
							num5 = 9;
							continue;
						}
						goto IL_042D;
					}
					case 3:
						goto IL_0143;
					case 4:
						goto IL_0311;
					case 5:
						num5 = 0;
						continue;
					case 6:
						if (num3 >= 0)
						{
							num5 = 5;
							continue;
						}
						goto IL_0408;
					case 7:
						flag = true;
						num5 = 17;
						continue;
					case 8:
						goto IL_0285;
					case 9:
						goto IL_018D;
					case 10:
						if (num9 < 0)
						{
							num5 = 3;
							continue;
						}
						num5 = 22;
						continue;
					case 11:
						goto IL_039C;
					case 12:
						goto IL_0493;
					case 13:
						goto IL_01FF;
					case 14:
						goto IL_042D;
					case 15:
					{
						int num7;
						if (num7 == 0)
						{
							num5 = 28;
							continue;
						}
						goto IL_0361;
					}
					case 16:
						num5 = 10;
						continue;
					case 17:
						goto IL_01FF;
					case 18:
						num5 = 33;
						continue;
					case 19:
						num5 = 6;
						continue;
					case 20:
						if (num2 >= 0)
						{
							num5 = 19;
							continue;
						}
						goto IL_0408;
					case 21:
					{
						int num6;
						int num7;
						if (num7 == num6)
						{
							num5 = 7;
							continue;
						}
						goto IL_03B2;
					}
					case 22:
						if (num9 >= 17)
						{
							num5 = 36;
							continue;
						}
						num5 = 15;
						continue;
					case 23:
						goto IL_0311;
					case 24:
						if (!flag)
						{
							num5 = 16;
							continue;
						}
						goto IL_04BF;
					case 25:
						goto IL_03B2;
					case 26:
						goto IL_0361;
					case 27:
					{
						int num10;
						if (num10 < 0)
						{
							num5 = 34;
							continue;
						}
						byte[] array2;
						int num7;
						array2[sprᥓ.ᜁ[num7++]] = (byte)num10;
						num5 = 23;
						continue;
					}
					case 28:
						goto IL_011E;
					case 29:
					{
						byte[] array2;
						sprḳ sprḳ = new sprḳ(array2);
						int num7 = 0;
						num5 = 1;
						continue;
					}
					case 30:
					{
						sprḳ sprḳ;
						if (((num9 = sprḳ.ᜀ(this)) & -16) != 0)
						{
							num5 = 13;
							continue;
						}
						int num7;
						b = (array[num7++] = (byte)num9);
						num5 = 21;
						continue;
					}
					case 31:
						if (num8-- > 0)
						{
							int num7;
							array[num7++] = b;
							num5 = 14;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_034D;
						default:
							if (false)
							{
							}
							num5 = 18;
							continue;
						}
						break;
					case 32:
						if (num8 < 0)
						{
							num5 = 11;
							continue;
						}
						num8 += spr\u21D3.ᜋ[num11];
						num5 = 2;
						continue;
					case 33:
					{
						int num6;
						int num7;
						if (num7 == num6)
						{
							num5 = 8;
							continue;
						}
						goto IL_041C;
					}
					case 34:
						goto IL_030C;
					case 35:
					{
						int num7;
						if (num7 >= num4)
						{
							num5 = 29;
							continue;
						}
						int num10 = this.ᜂ(3);
						num5 = 27;
						continue;
					}
					case 36:
						b = 0;
						num5 = 26;
						continue;
					}
					break;
					IL_01FF:
					num5 = 24;
					continue;
					IL_0311:
					num5 = 35;
					continue;
					IL_0361:
					num11 = num9 - 16;
					int num12 = spr\u21D3.ᜌ[num11];
					num8 = this.ᜂ(num12);
					num5 = 32;
					continue;
					IL_03B2:
					num5 = 30;
					continue;
					IL_041C:
					flag = false;
					num5 = 25;
					continue;
					IL_042D:
					num5 = 31;
				}
			}
			IL_011E:
			throw new FormatException(PdfNamedAction.b("톅慎\ue589\ue28b\ue98d낏\uf691\ued93\uf895聯\uf799\uf59bﶝ肟쪡톣삥캧잩춫삭邯톱\udbb3튵\uddb7즹銻", num));
			IL_0143:
			throw new FormatException(PdfNamedAction.b("톅慎\ue589\ue28b\ue98d낏\uf691\ued93\uf895聯\uf799\uf59bﶝ肟쪡톣삥캧잩춫삭邯톱\udbb3튵\uddb7즹銻", num));
			IL_018D:
			throw new FormatException(PdfNamedAction.b("톅慎\ue589\ue28b\ue98d낏\uf691\ued93\uf895聯\uf799\uf59bﶝ肟쪡톣삥캧잩춫삭邯톱\udbb3튵\uddb7즹銻", num));
			IL_0285:
			goto IL_04BF;
			IL_030C:
			throw new FormatException(PdfNamedAction.b("톅慎\ue589\ue28b\ue98d낏\uf691\ued93\uf895聯\uf799\uf59bﶝ肟쪡톣삥캧잩춫삭邯톱\udbb3튵\uddb7즹銻", num));
			IL_034D:
			throw new FormatException(PdfNamedAction.b("톅慎\ue589\ue28b\ue98d낏\uf691\ued93\uf895聯\uf799\uf59bﶝ肟쪡톣삥캧잩춫삭邯톱\udbb3튵\uddb7즹銻", num));
			IL_039C:
			goto IL_034D;
			IL_0408:
			throw new FormatException(PdfNamedAction.b("톅慎\ue589\ue28b\ue98d낏\uf691\ued93\uf895聯\uf799\uf59bﶝ肟쪡톣삥캧잩춫삭邯톱\udbb3튵\uddb7즹銻", num));
			IL_0493:
			goto IL_0408;
			IL_04BF:
			byte[] array3 = new byte[num2];
			Array.Copy(array, 0, array3, 0, num2);
			A_0 = new sprḳ(array3);
			array3 = new byte[num3];
			Array.Copy(array, num2, array3, 0, num3);
			A_1 = new sprḳ(array3);
			return;
		}
		}
	}

	// Token: 0x06004444 RID: 17476 RVA: 0x0036BA50 File Offset: 0x0036AA50
	protected bool ᜉ()
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01C9;
				case 1:
				{
					int num3;
					if (num3 > 65535)
					{
						num2 = 6;
						continue;
					}
					this.\u171C = num3;
					this.ᜟ = null;
					this.ᜠ = null;
					num2 = 0;
					continue;
				}
				case 2:
					goto IL_0261;
				case 3:
				{
					int num4;
					if (num4 == -1)
					{
						num2 = 10;
						continue;
					}
					int num5 = this.ᜂ(2);
					num2 = 8;
					continue;
				}
				case 4:
					goto IL_01A3;
				case 5:
					return false;
				case 6:
					goto IL_0127;
				case 7:
				{
					int num3;
					int num6;
					if (num3 != (num6 ^ 65535))
					{
						num2 = 2;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 8:
				{
					int num5;
					if (num5 == -1)
					{
						num2 = 5;
						continue;
					}
					int num4;
					this.\u171D = num4 == 0;
					int num7 = num5;
					num2 = 12;
					continue;
				}
				case 9:
					if (true)
					{
					}
					num2 = 11;
					continue;
				case 10:
					return false;
				case 11:
					goto IL_014C;
				case 12:
				{
					int num7;
					switch (num7)
					{
					case 0:
					{
						this.\u171B = true;
						this.ᜄ();
						int num3 = this.ᜅ();
						int num6 = this.ᜅ();
						num2 = 7;
						continue;
					}
					case 1:
						this.\u171B = false;
						this.\u171C = -1;
						this.ᜟ = sprḳ.ᜁ();
						this.ᜠ = sprḳ.ᜀ();
						num2 = 14;
						continue;
					case 2:
						this.\u171B = false;
						this.\u171C = -1;
						this.ᜀ(out this.ᜟ, out this.ᜠ);
						num2 = 4;
						continue;
					default:
						num2 = 9;
						continue;
					}
					break;
				}
				case 14:
					goto IL_00D9;
				case 15:
					return false;
				}
				if (!this.\u171D)
				{
					num2 = 15;
				}
				else
				{
					int num4 = this.ᜂ(1);
					num2 = 3;
				}
			}
			return false;
			IL_007F:
			throw new FormatException(PdfNamedAction.b("\udc88\ue58a\uee8c\ue08eﲐ\ue392\ue794\uf296\uea98\ue89a\uf89cﮞ膠솢즤좦쪨삪趬쎮풰\uddb2튴쎶톸鮺\udebc\udebe꿀\ue3c2ꯄ\ua8c6뷈\uebca꿌\uaace\uf1d0뻒뫔ꗖ볘ﯚ\ua9dc럞胠跢엤퇦\udce8\udeea\udeec\udaee\udff0", num));
			IL_00D9:
			return true;
			IL_0127:
			goto IL_007F;
			IL_014C:
			throw new FormatException(PdfNamedAction.b("\ude88力\ue28c\ue18e\uf690뎒\uf794ﮖ\uf698\uf89a\uf69c뾞햠\udaa2햤슦螨", num));
			IL_01A3:
			IL_01C9:
			return true;
			IL_0261:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007F;
			default:
				if (false)
				{
				}
				throw new FormatException(PdfNamedAction.b("\ude88力\ue28c\ue18e\uf690뎒\uf794ﮖ\uf698\uf89a\uf69c뾞춠욢쮤삦\udda8쎪莬", num));
			}
			return true;
		}
		}
	}

	// Token: 0x06004445 RID: 17477 RVA: 0x0036BCE0 File Offset: 0x0036ACE0
	private bool ᜀ()
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num2 = 65535 - (int)(this.\u171A - this.\u1719);
				flag = false;
				int num3 = 27;
				for (;;)
				{
					int num4;
					int num9;
					switch (num3)
					{
					case 0:
						goto IL_03E8;
					case 1:
					{
						if (((num4 = this.ᜟ.ᜀ(this)) & -256) != 0)
						{
							num3 = 17;
							continue;
						}
						byte[] u = this.\u1716;
						long u171A;
						this.\u171A = (u171A = this.\u171A) + 1L;
						u[(int)(checked((IntPtr)(u171A % 65535L)))] = (byte)num4;
						flag = true;
						num3 = 31;
						continue;
					}
					case 2:
						flag = true;
						num3 = 11;
						continue;
					case 3:
						goto IL_0495;
					case 4:
						if (num4 < 257)
						{
							num3 = 9;
							continue;
						}
						num3 = 26;
						continue;
					case 5:
					{
						int num5;
						if (num5 < 0)
						{
							num3 = 0;
							continue;
						}
						int num6;
						num6 += num5;
						num3 = 20;
						continue;
					}
					case 6:
						if (num2 < 258)
						{
							num3 = 14;
							continue;
						}
						goto IL_0167;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num3 = 23;
							continue;
						}
						break;
					case 8:
					{
						int num7;
						if (num7 > 0)
						{
							num3 = 12;
							continue;
						}
						goto IL_0153;
					}
					case 9:
						num3 = 24;
						continue;
					case 10:
						if (num4 >= 0)
						{
							num3 = 7;
							continue;
						}
						goto IL_03FE;
					case 11:
						goto IL_026E;
					case 12:
					{
						if (true)
						{
						}
						int num7;
						int num8 = this.ᜂ(num7);
						num3 = 29;
						continue;
					}
					case 13:
					{
						int num7;
						int num5 = this.ᜂ(num7);
						num3 = 5;
						continue;
					}
					case 14:
						return flag;
					case 15:
					{
						int num7;
						if (num7 > 0)
						{
							num3 = 13;
							continue;
						}
						goto IL_00FA;
					}
					case 16:
						goto IL_00F5;
					case 17:
						num3 = 4;
						continue;
					case 18:
						goto IL_0385;
					case 19:
					{
						int num6;
						if (num9 >= num6)
						{
							num3 = 2;
							continue;
						}
						checked
						{
							int num10;
							this.\u1716[(int)((IntPtr)(this.\u171A % 65535L))] = this.\u1716[(int)((IntPtr)(unchecked(this.\u171A - (long)num10) % 65535L))];
						}
						this.\u171A += 1L;
						num2--;
						num9++;
						num3 = 18;
						continue;
					}
					case 20:
						goto IL_00FA;
					case 21:
						goto IL_0385;
					case 22:
						goto IL_0435;
					case 23:
					{
						if (num4 > spr\u21D3.ᜏ.Length)
						{
							num3 = 3;
							continue;
						}
						int num10 = spr\u21D3.ᜏ[num4];
						int num7 = spr\u21D3.ᜐ[num4];
						num3 = 8;
						continue;
					}
					case 24:
						if (num4 < 256)
						{
							num3 = 25;
							continue;
						}
						goto IL_0202;
					case 25:
						goto IL_014E;
					case 26:
					{
						if (num4 > 285)
						{
							num3 = 22;
							continue;
						}
						int num6 = spr\u21D3.ᜍ[num4 - 257];
						int num7 = spr\u21D3.ᜎ[num4 - 257];
						num3 = 15;
						continue;
					}
					case 27:
						goto IL_026E;
					case 28:
						return true;
					case 29:
					{
						int num8;
						if (num8 < 0)
						{
							num3 = 16;
							continue;
						}
						int num10;
						num10 += num8;
						num3 = 30;
						continue;
					}
					case 30:
						goto IL_0153;
					case 31:
						if (--num2 < 258)
						{
							num3 = 28;
							continue;
						}
						goto IL_0167;
					}
					break;
					IL_00FA:
					num4 = this.ᜠ.ᜀ(this);
					num3 = 10;
					continue;
					IL_0153:
					num9 = 0;
					num3 = 21;
					continue;
					IL_0167:
					num3 = 1;
					continue;
					IL_026E:
					num3 = 6;
					continue;
					IL_0385:
					num3 = 19;
				}
			}
			IL_00F5:
			throw new FormatException(PdfNamedAction.b("⥽\uf27f\ued81\uea83\ue185ꢇ\uee89\ued8b揄\uf18f벑", num));
			IL_014E:
			throw new FormatException(PdfNamedAction.b("㝽\uec7f\uee81\ue183\ue185\ue987\ue689겋\ued8dﾏ\uf691\uf193뢕", num));
			IL_0202:
			return flag | (this.\u171E = this.ᜉ());
			IL_03E8:
			throw new FormatException(PdfNamedAction.b("⥽\uf27f\ued81\uea83\ue185ꢇ\uee89\ued8b揄\uf18f벑", num));
			IL_03FE:
			throw new FormatException(PdfNamedAction.b("⥽\uf27f\ued81\uea83\ue185ꢇ\uee89\ue58bﶍ\ue48f\uf391望\uf595ﶗ몙ﾛ\uf19d쒟잡誣", num));
			IL_0435:
			throw new FormatException(PdfNamedAction.b("㝽\uec7f\uee81\ue183\ue185\ue987\ue689겋ﲍ\uf58f\ue291\uf193\uf795\uec97몙ﾛ\uf19d쒟잡蒣쪥춧쒩쮫\udaad\ud8af鲱", num));
			IL_0495:
			goto IL_03FE;
		}
		}
	}

	// Token: 0x06004446 RID: 17478 RVA: 0x0036C188 File Offset: 0x0036B188
	public int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00FE;
				case 1:
					if (A_2 > A_0.Length - A_1)
					{
						num2 = 12;
						continue;
					}
					num3 = A_2;
					num2 = 28;
					continue;
				case 2:
				{
					int num4;
					int num5;
					if (num4 != num5)
					{
						num2 = 47;
						continue;
					}
					this.\u171C -= num5;
					this.\u171A += (long)num5;
					num2 = 32;
					continue;
				}
				case 3:
				{
					long u171A = this.\u171A;
					num2 = 27;
					continue;
				}
				case 4:
				{
					long num6;
					if (num6 != this.\u1712)
					{
						num2 = 9;
						continue;
					}
					this.ᜡ = true;
					num2 = 36;
					continue;
				}
				case 6:
					if (A_2 <= 0)
					{
						num2 = 33;
						continue;
					}
					num2 = 37;
					continue;
				case 7:
				{
					if (this.\u171C == 0)
					{
						num2 = 18;
						continue;
					}
					int num7 = (int)(this.\u171A % 65535L);
					int num4 = Math.Min(this.\u171C, 65535 - num7);
					int num5 = this.ᜂ(this.\u1716, num7, num4);
					num2 = 2;
					continue;
				}
				case 8:
					goto IL_0554;
				case 9:
					goto IL_0287;
				case 10:
					goto IL_04DE;
				case 11:
					num2 = 35;
					continue;
				case 12:
					goto IL_034C;
				case 13:
					if (!this.ᜡ)
					{
						num2 = 39;
						continue;
					}
					goto IL_0641;
				case 14:
				{
					this.ᜄ();
					long num6 = this.ᜆ();
					num2 = 4;
					continue;
				}
				case 15:
				{
					long u171A;
					if (u171A < this.\u171A)
					{
						num2 = 17;
						continue;
					}
					goto IL_04DE;
				}
				case 16:
					if (A_2 >= 0)
					{
						num2 = 45;
						continue;
					}
					goto IL_0184;
				case 17:
				{
					long u171A;
					int num8 = (int)(u171A % 65535L);
					int num9 = (int)(this.\u171A % 65535L);
					num2 = 20;
					continue;
				}
				case 18:
				{
					bool flag = (this.\u171E = this.ᜉ());
					num2 = 40;
					continue;
				}
				case 19:
				{
					int num9;
					this.ᜁ(this.\u1716, 0, num9);
					num2 = 34;
					continue;
				}
				case 20:
				{
					int num8;
					int num9;
					if (num8 < num9)
					{
						num2 = 42;
						continue;
					}
					this.ᜁ(this.\u1716, num8, 65535 - num8);
					num2 = 38;
					continue;
				}
				case 21:
					num2 = 22;
					continue;
				case 22:
					if (A_1 > A_0.Length - 1)
					{
						num2 = 8;
						continue;
					}
					num2 = 16;
					continue;
				case 23:
					goto IL_01A6;
				case 24:
					goto IL_04DE;
				case 25:
				{
					int num10 = (int)(this.\u1719 % 65535L);
					int num11 = Math.Min(65535 - num10, (int)(this.\u171A - this.\u1719));
					num11 = Math.Min(num11, A_2);
					Array.Copy(this.\u1716, num10, A_0, A_1, num11);
					this.\u1719 += (long)num11;
					A_1 += num11;
					A_2 -= num11;
					num2 = 24;
					continue;
				}
				case 26:
					num2 = 23;
					continue;
				case 27:
					if (!this.\u171B)
					{
						num2 = 11;
						continue;
					}
					num2 = 7;
					continue;
				case 28:
					goto IL_04DE;
				case 29:
					if (!this.\u171E)
					{
						num2 = 43;
						continue;
					}
					goto IL_0641;
				case 30:
					goto IL_01A6;
				case 31:
					if (!this.\u1717)
					{
						num2 = 14;
						continue;
					}
					goto IL_0641;
				case 32:
					goto IL_0589;
				case 33:
					goto IL_01A6;
				case 34:
					goto IL_04DE;
				case 35:
					if (!this.ᜀ())
					{
						num2 = 26;
						continue;
					}
					goto IL_0589;
				case 36:
					goto IL_02E8;
				case 37:
					if (this.\u1719 < this.\u171A)
					{
						num2 = 25;
						continue;
					}
					num2 = 46;
					continue;
				case 38:
				{
					int num9;
					if (num9 > 0)
					{
						num2 = 19;
						continue;
					}
					goto IL_04DE;
				}
				case 39:
					num2 = 31;
					continue;
				case 40:
				{
					bool flag;
					if (!flag)
					{
						num2 = 44;
						continue;
					}
					goto IL_0589;
				}
				case 41:
					if (A_1 >= 0)
					{
						num2 = 21;
						continue;
					}
					goto IL_01F4;
				case 42:
				{
					int num8;
					int num9;
					this.ᜁ(this.\u1716, num8, num9 - num8);
					num2 = 10;
					continue;
				}
				case 43:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_028C;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				case 44:
					goto IL_028C;
				case 45:
					num2 = 1;
					continue;
				case 46:
					if (this.\u171E)
					{
						num2 = 3;
						continue;
					}
					goto IL_01A6;
				case 47:
					goto IL_017F;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 41;
				continue;
				IL_01A6:
				num2 = 29;
				continue;
				IL_028C:
				num2 = 30;
				continue;
				IL_04DE:
				num2 = 6;
				continue;
				IL_0589:
				num2 = 15;
			}
			IL_00FE:
			throw new ArgumentNullException(PdfNamedAction.b("ᱽ\uf57f\ue481\ue283\ue385慎", num));
			IL_017F:
			throw new FormatException(PdfNamedAction.b("ぽ\uef7f\uf681ꒃ\ue385\ue687\ue589曆\ue98d\uf88f늑\uf093\uf795\uec97ﮙ벛\uf79d캟芡힣튥\udaa7쾩춫쎭麯", num));
			IL_0184:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("ች\ue57f\uec81\ue383\uf285\ue087", num), PdfNamedAction.b("㉽\ue57f\uec81\ue383\uf285\ue087ꪉ\ue58bﶍ낏ﮑ\uf893歹ﶗﶙﶛ\uf29d躟", num));
			IL_01F4:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("ᅽ\ue67f\ue481\uf783\ue385ﲇ", num), PdfNamedAction.b("ㅽ\ue67f\ue481\uf783\ue385ﲇꪉ\ue88b\ue18d\uf58f\ue191뒓\uf895\uf797\uee99벛ﲝ얟캡쮣좥쾧誩\ud8ab솭邯솱쒳펵\udbb7펹\udabbힽꖿꛁ\ue4c3꓅뷇곉\uaacbꯍꋏﳑ", num));
			IL_0287:
			if (true)
			{
			}
			throw new Exception(PdfNamedAction.b("㵽\ue87f\ue781\ue783\ued85ﮇﾉ\ue18b꺍\uf38f晴\uf193\uf595\uf397몙瀞ﾝ즟캡솣슥蚧", num));
			IL_02E8:
			goto IL_0641;
			IL_034C:
			goto IL_0184;
			IL_0554:
			goto IL_01F4;
			IL_0641:
			return num3 - A_2;
		}
		}
	}

	// Token: 0x06004447 RID: 17479 RVA: 0x0036C7DC File Offset: 0x0036B7DC
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u21D3()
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
		spr\u21D3.ᜋ = new int[] { 3, 3, 11 };
		spr\u21D3.ᜌ = new int[] { 2, 3, 7 };
		spr\u21D3.ᜍ = new int[]
		{
			3, 4, 5, 6, 7, 8, 9, 10, 11, 13,
			15, 17, 19, 23, 27, 31, 35, 43, 51, 59,
			67, 83, 99, 115, 131, 163, 195, 227, 258
		};
		spr\u21D3.ᜎ = new int[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 2, 2, 2, 2, 3, 3, 3, 3,
			4, 4, 4, 4, 5, 5, 5, 5, 0
		};
		spr\u21D3.ᜏ = new int[]
		{
			1, 2, 3, 4, 5, 7, 9, 13, 17, 25,
			33, 49, 65, 97, 129, 193, 257, 385, 513, 769,
			1025, 1537, 2049, 3073, 4097, 6145, 8193, 12289, 16385, 24577
		};
		spr\u21D3.ᜐ = new int[]
		{
			0, 0, 0, 0, 1, 1, 2, 2, 3, 3,
			4, 4, 5, 5, 6, 6, 7, 7, 8, 8,
			9, 9, 10, 10, 11, 11, 12, 12, 13, 13
		};
	}

	// Token: 0x04003132 RID: 12594
	private const int ᜀ = 3840;

	// Token: 0x04003133 RID: 12595
	private const int ᜁ = 61440;

	// Token: 0x04003134 RID: 12596
	private const int ᜂ = 31;

	// Token: 0x04003135 RID: 12597
	private const int ᜃ = 32;

	// Token: 0x04003136 RID: 12598
	private const int ᜄ = 192;

	// Token: 0x04003137 RID: 12599
	private const int ᜅ = 65535;

	// Token: 0x04003138 RID: 12600
	private const int ᜆ = 258;

	// Token: 0x04003139 RID: 12601
	private const int ᜇ = 256;

	// Token: 0x0400313A RID: 12602
	private const int ᜈ = 257;

	// Token: 0x0400313B RID: 12603
	private const int ᜉ = 285;

	// Token: 0x0400313C RID: 12604
	private const int ᜊ = 29;

	// Token: 0x0400313D RID: 12605
	private static readonly int[] ᜋ;

	// Token: 0x0400313E RID: 12606
	private static readonly int[] ᜌ;

	// Token: 0x0400313F RID: 12607
	private static readonly int[] ᜍ;

	// Token: 0x04003140 RID: 12608
	private static readonly int[] ᜎ;

	// Token: 0x04003141 RID: 12609
	private static readonly int[] ᜏ;

	// Token: 0x04003142 RID: 12610
	private static readonly int[] ᜐ;

	// Token: 0x04003143 RID: 12611
	private Stream ᜑ;

	// Token: 0x04003144 RID: 12612
	private long \u1712;

	// Token: 0x04003145 RID: 12613
	private uint \u1713;

	// Token: 0x04003146 RID: 12614
	private int \u1714;

	// Token: 0x04003147 RID: 12615
	private byte[] \u1715;

	// Token: 0x04003148 RID: 12616
	private byte[] \u1716;

	// Token: 0x04003149 RID: 12617
	private bool \u1717;

	// Token: 0x0400314A RID: 12618
	private int \u1718;

	// Token: 0x0400314B RID: 12619
	private long \u1719;

	// Token: 0x0400314C RID: 12620
	private long \u171A;

	// Token: 0x0400314D RID: 12621
	private bool \u171B;

	// Token: 0x0400314E RID: 12622
	private int \u171C;

	// Token: 0x0400314F RID: 12623
	private bool \u171D;

	// Token: 0x04003150 RID: 12624
	private bool \u171E;

	// Token: 0x04003151 RID: 12625
	private sprḳ ᜟ;

	// Token: 0x04003152 RID: 12626
	private sprḳ ᜠ;

	// Token: 0x04003153 RID: 12627
	private bool ᜡ;
}
