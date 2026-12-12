using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000A6F RID: 2671
internal sealed class sprឨ
{
	// Token: 0x0600532C RID: 21292 RVA: 0x00431464 File Offset: 0x00430464
	public sprឨ()
	{
	}

	// Token: 0x0600532D RID: 21293 RVA: 0x0043148C File Offset: 0x0043048C
	public sprឨ(bool A_0)
	{
		this.\u1712 = A_0;
	}

	// Token: 0x0600532E RID: 21294 RVA: 0x004314BC File Offset: 0x004304BC
	internal bool ᜀ()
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
		return this.\u1712;
	}

	// Token: 0x0600532F RID: 21295 RVA: 0x00431500 File Offset: 0x00430500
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
		this.\u1712 = A_0;
	}

	// Token: 0x06005330 RID: 21296 RVA: 0x00431544 File Offset: 0x00430544
	internal int ᜂ()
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
		this.ᜑ.ᜃ = (this.ᜑ.ᜇ = 0L);
		this.ᜑ.ᜈ = null;
		this.\u1716 = (this.ᜀ() ? 0 : 7);
		this.\u1713.ᜀ(null);
		return 0;
	}

	// Token: 0x06005331 RID: 21297 RVA: 0x004315CC File Offset: 0x004305CC
	internal int ᜁ()
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.\u1713.ᜀ();
					num = 1;
					continue;
				case 1:
					goto IL_0041;
				}
				if (this.\u1713 == null)
				{
					break;
				}
				num = 0;
			}
			IL_0043:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_0059;
			}
			IL_0041:
			goto IL_0043;
		}
		IL_0059:
		if (true)
		{
		}
		if (false)
		{
		}
		this.\u1713 = null;
		return 0;
	}

	// Token: 0x06005332 RID: 21298 RVA: 0x00431654 File Offset: 0x00430654
	internal int ᜀ(spr\u24B8 A_0, int A_1)
	{
		int num = 12;
		for (;;)
		{
			this.ᜑ = A_0;
			this.ᜑ.ᜈ = null;
			this.\u1713 = null;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 > 15)
					{
						num2 = 4;
						continue;
					}
					for (;;)
					{
						this.\u1719 = A_1;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00AE;
						}
					}
					IL_00AE:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 3;
					continue;
				case 1:
					num2 = 0;
					continue;
				case 2:
					if (A_1 >= 8)
					{
						num2 = 1;
						continue;
					}
					goto IL_006C;
				case 3:
					goto IL_00C7;
				case 4:
					goto IL_006A;
				}
				break;
			}
		}
		IL_006A:
		IL_006C:
		this.ᜁ();
		throw new spr\u2448(PdfNamedAction.b("좉\ued8b\uea8d낏\ue591ﶓ\uf895ﲗ\uf599\ueb9b뺝펟쮡\udea3쎥蚧", num));
		IL_00C7:
		this.\u1713 = new sprⅆ(A_0, this.ᜀ() ? this : null, 1 << A_1);
		this.ᜂ();
		return 0;
	}

	// Token: 0x06005333 RID: 21299 RVA: 0x00431754 File Offset: 0x00430754
	internal int ᜀ(FlushType A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2;
			int num4;
			for (;;)
			{
				num2 = (int)A_0;
				int num3 = 5;
				for (;;)
				{
					int num7;
					int u;
					switch (num3)
					{
					case 0:
						num3 = 47;
						continue;
					case 1:
						if (this.ᜑ.ᜂ == 0)
						{
							num3 = 27;
							continue;
						}
						num4 = num2;
						this.ᜑ.ᜂ--;
						this.ᜑ.ᜃ += 1L;
						this.\u1717 += (long)((long)(this.ᜑ.ᜀ[this.ᜑ.ᜁ++] & byte.MaxValue) << 8) & 65280L;
						this.\u1716 = 5;
						num3 = 58;
						continue;
					case 2:
						return num4;
					case 3:
					{
						if (this.ᜑ.ᜂ == 0)
						{
							num3 = 2;
							continue;
						}
						num4 = num2;
						this.ᜑ.ᜂ--;
						this.ᜑ.ᜃ += 1L;
						int num5 = (this.\u1715 = (int)this.ᜑ.ᜀ[this.ᜑ.ᜁ++]);
						num3 = 60;
						continue;
					}
					case 4:
						if (this.ᜑ.ᜂ == 0)
						{
							num3 = 20;
							continue;
						}
						num4 = num2;
						this.ᜑ.ᜂ--;
						this.ᜑ.ᜃ += 1L;
						this.\u1717 = (long)(((int)(this.ᜑ.ᜀ[this.ᜑ.ᜁ++] & byte.MaxValue) << 24) & -16777216);
						this.\u1716 = 9;
						num3 = 63;
						continue;
					case 5:
						if (this.ᜑ.ᜀ == null)
						{
							num3 = 10;
							continue;
						}
						num3 = 6;
						continue;
					case 6:
						if (num2 != 4)
						{
							num3 = 40;
							continue;
						}
						num3 = 26;
						continue;
					case 7:
					{
						int num6;
						if (((this.\u1715 << 8) + num6) % 31 != 0)
						{
							num3 = 28;
							continue;
						}
						num3 = 21;
						continue;
					}
					case 8:
						if ((this.\u1715 >> 4) + 8 > this.\u1719)
						{
							num3 = 17;
							continue;
						}
						this.\u1716 = 1;
						num3 = 11;
						continue;
					case 9:
						if (this.ᜑ.ᜂ == 0)
						{
							num3 = 23;
							continue;
						}
						num4 = num2;
						this.ᜑ.ᜂ--;
						this.ᜑ.ᜃ += 1L;
						this.\u1717 += (long)((long)(this.ᜑ.ᜀ[this.ᜑ.ᜁ++] & byte.MaxValue) << 16) & 16711680L;
						this.\u1716 = 4;
						num3 = 62;
						continue;
					case 10:
						goto IL_0155;
					case 11:
						goto IL_030B;
					case 12:
						goto IL_0A8D;
					case 13:
						this.\u1716 = 13;
						this.\u1714 = 0;
						num3 = 31;
						continue;
					case 14:
						if (this.ᜑ.ᜂ == 0)
						{
							num3 = 39;
							continue;
						}
						num4 = num2;
						this.ᜑ.ᜂ--;
						this.ᜑ.ᜃ += 1L;
						this.\u1717 += (long)((ulong)this.ᜑ.ᜀ[this.ᜑ.ᜁ++] & 255UL);
						num3 = 65;
						continue;
					case 15:
						goto IL_04CC;
					case 16:
						return num4;
					case 17:
						this.\u1716 = 13;
						this.ᜑ.ᜈ = string.Format(PdfNamedAction.b("\ue28a\ue38c年\uf090ﾒﲔ\uf396릘\uec9a\uf49c\uf19e얠첢튤螦\udaa8슪\ud7ac쪮醰鮲캴螶쒸銺", num), (this.\u1715 >> 4) + 8);
						this.\u1714 = 5;
						num3 = 37;
						continue;
					case 18:
						return num4;
					case 19:
						goto IL_0A88;
					case 20:
						return num4;
					case 21:
					{
						int num6;
						if ((num6 & 32) == 0)
						{
							num3 = 61;
							continue;
						}
						this.\u1716 = 2;
						num3 = 22;
						continue;
					}
					case 22:
						goto IL_0B34;
					case 23:
						return num4;
					case 24:
						return num4;
					case 25:
						return num4;
					case 26:
						num7 = -5;
						goto IL_0984;
					case 27:
						return num4;
					case 28:
						this.\u1716 = 13;
						this.ᜑ.ᜈ = PdfNamedAction.b("\ue28a\ue38c\uec8eﺐ\ue192\ue794\uf296滛\uef9a붜\uf79e쒠슢솤슦\udba8讪캬잮풰킲\udeb4", num);
						this.\u1714 = 5;
						num3 = 57;
						continue;
					case 29:
						if (num4 == -3)
						{
							num3 = 13;
							continue;
						}
						num3 = 42;
						continue;
					case 30:
						if (this.ᜑ.ᜂ == 0)
						{
							num3 = 18;
							continue;
						}
						num4 = num2;
						this.ᜑ.ᜂ--;
						this.ᜑ.ᜃ += 1L;
						this.\u1717 += (long)((long)(this.ᜑ.ᜀ[this.ᜑ.ᜁ++] & byte.MaxValue) << 16) & 16711680L;
						this.\u1716 = 10;
						num3 = 53;
						continue;
					case 31:
						goto IL_0A8D;
					case 32:
						switch (u)
						{
						case 0:
							num3 = 3;
							continue;
						case 1:
							goto IL_030B;
						case 2:
							goto IL_0B34;
						case 3:
							goto IL_03D9;
						case 4:
							goto IL_09E4;
						case 5:
							goto IL_0BF5;
						case 6:
							goto IL_0173;
						case 7:
							num4 = this.\u1713.ᜀ(num4);
							num3 = 29;
							continue;
						case 8:
							goto IL_0A13;
						case 9:
							goto IL_0957;
						case 10:
							goto IL_0A40;
						case 11:
							goto IL_04CC;
						case 12:
							return 1;
						case 13:
							goto IL_0C59;
						default:
							num3 = 0;
							continue;
						}
						break;
					case 33:
						return num4;
					case 34:
						goto IL_0A8D;
					case 35:
						goto IL_03D9;
					case 36:
						this.\u1716 = 13;
						this.ᜑ.ᜈ = PdfNamedAction.b("\ue28a\ue38c\uec8eﺐ\ue192\ue794\uf296滛\uef9a붜ﮞ삠힢쒤螦쪨쎪좬첮\udab0", num);
						this.\u1714 = 5;
						num3 = 12;
						continue;
					case 37:
						goto IL_0A8D;
					case 38:
						goto IL_0C22;
					case 39:
						return num4;
					case 40:
						num3 = 45;
						continue;
					case 41:
						goto IL_0A13;
					case 42:
						if (num4 == 0)
						{
							num3 = 64;
							continue;
						}
						goto IL_0C22;
					case 43:
						this.\u1716 = 12;
						num3 = 46;
						continue;
					case 44:
						this.\u1716 = 13;
						this.ᜑ.ᜈ = string.Format(PdfNamedAction.b("ﺊ\ue38c\ue48eﾐﲒ\ue294練릘\uf89a\uf29c\uf29e토톢삤풦\udaa8슪슬솮醰\udeb2킴쎶톸풺\ud9bc龾\ue9c0\uf3c2뷄볆杻\uf1ca闌\ufdce곐㮝", num), this.\u1715);
						this.\u1714 = 5;
						num3 = 48;
						continue;
					case 45:
						num7 = 0;
						goto IL_0984;
					case 46:
						goto IL_0A8D;
					case 47:
						goto IL_08ED;
					case 48:
						goto IL_0A8D;
					case 49:
						if (num4 != 1)
						{
							num3 = 16;
							continue;
						}
						num4 = num2;
						this.\u1713.ᜀ(this.\u1718);
						num3 = 55;
						continue;
					case 50:
						return num4;
					case 51:
						if (this.ᜑ.ᜂ != 0)
						{
							num4 = num2;
							this.ᜑ.ᜂ--;
							this.ᜑ.ᜃ += 1L;
							int num6 = (int)(this.ᜑ.ᜀ[this.ᜑ.ᜁ++] & byte.MaxValue);
							num3 = 7;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num4;
						default:
							if (false)
							{
							}
							num3 = 33;
							continue;
						}
						break;
					case 52:
						if (this.ᜑ.ᜂ == 0)
						{
							num3 = 24;
							continue;
						}
						goto IL_0B79;
					case 53:
						goto IL_0A40;
					case 54:
						if (this.ᜑ.ᜂ == 0)
						{
							num3 = 50;
							continue;
						}
						num4 = num2;
						this.ᜑ.ᜂ--;
						this.ᜑ.ᜃ += 1L;
						this.\u1717 = (long)(((int)(this.ᜑ.ᜀ[this.ᜑ.ᜁ++] & byte.MaxValue) << 24) & -16777216);
						this.\u1716 = 3;
						num3 = 35;
						continue;
					case 55:
						if (!this.ᜀ())
						{
							num3 = 43;
							continue;
						}
						this.\u1716 = 8;
						num3 = 41;
						continue;
					case 56:
						if (this.ᜑ.ᜂ == 0)
						{
							num3 = 25;
							continue;
						}
						num4 = num2;
						this.ᜑ.ᜂ--;
						this.ᜑ.ᜃ += 1L;
						this.\u1717 += (long)((long)(this.ᜑ.ᜀ[this.ᜑ.ᜁ++] & byte.MaxValue) << 8) & 65280L;
						this.\u1716 = 11;
						num3 = 15;
						continue;
					case 57:
						goto IL_0A8D;
					case 58:
						goto IL_0BF5;
					case 59:
						goto IL_0A8D;
					case 60:
					{
						int num5;
						if ((num5 & 15) != 8)
						{
							num3 = 44;
							continue;
						}
						num3 = 8;
						continue;
					}
					case 61:
						this.\u1716 = 7;
						num3 = 59;
						continue;
					case 62:
						goto IL_09E4;
					case 63:
						goto IL_0957;
					case 64:
						num4 = num2;
						num3 = 38;
						continue;
					case 65:
						if ((int)this.\u1718[0] != (int)this.\u1717)
						{
							num3 = 36;
							continue;
						}
						this.\u1716 = 12;
						num3 = 19;
						continue;
					}
					break;
					IL_030B:
					num3 = 51;
					continue;
					IL_03D9:
					num3 = 9;
					continue;
					IL_04CC:
					if (true)
					{
					}
					num3 = 14;
					continue;
					IL_0957:
					num3 = 30;
					continue;
					IL_0984:
					num2 = num7;
					num4 = -5;
					num3 = 34;
					continue;
					IL_09E4:
					num3 = 1;
					continue;
					IL_0A13:
					num3 = 4;
					continue;
					IL_0A40:
					num3 = 56;
					continue;
					IL_0A8D:
					u = this.\u1716;
					num3 = 32;
					continue;
					IL_0B34:
					num3 = 54;
					continue;
					IL_0BF5:
					num3 = 52;
					continue;
					IL_0C22:
					num3 = 49;
				}
			}
			IL_0155:
			throw new spr\u2448(PdfNamedAction.b("슊\ue38cﾎ\ue490\ue792힔\ue296ﾘﶚ\uf89c\ued9e膠쪢횤螦잨\udeaa솬쎮龰鎲", num));
			IL_0173:
			this.\u1716 = 13;
			this.ᜑ.ᜈ = PdfNamedAction.b("\ue58a\ue88c\uea8e\uf590뎒\uf194ﺖ滛\uef9a\uf49c\uf09e쾠슢\ud7a4\udea6", num);
			this.\u1714 = 0;
			return -2;
			IL_08ED:
			throw new spr\u2448(PdfNamedAction.b("\ud88a歷ﶎ\uf490\uf292\uf894랖ﲘ\ue99a\uef9c\uf09e펠趢", num));
			IL_0A88:
			return 1;
			IL_0B79:
			num4 = num2;
			this.ᜑ.ᜂ--;
			this.ᜑ.ᜃ += 1L;
			this.\u1717 += (long)((ulong)this.ᜑ.ᜀ[this.ᜑ.ᜁ++] & 255UL);
			this.ᜑ.ᜋ = this.\u1717;
			this.\u1716 = 6;
			return 2;
			IL_0C59:
			throw new spr\u2448(string.Format(PdfNamedAction.b("즊\uec8c\ueb8e놐\ue092\ue194\uf696\ued98ﺚ붜랞\udaa0鎢\ud8a4躦", num), this.ᜑ.ᜈ));
		}
		}
	}

	// Token: 0x06005334 RID: 21300 RVA: 0x004323F4 File Offset: 0x004313F4
	internal int ᜀ(byte[] A_0)
	{
		int num = 17;
		int num2;
		int num3;
		for (;;)
		{
			num2 = 0;
			num3 = A_0.Length;
			int num4 = 3;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_0073;
				case 1:
					return -3;
				case 2:
					num3 = (1 << this.\u1719) - 1;
					num2 = A_0.Length - num3;
					num4 = 6;
					continue;
				case 3:
					if (this.\u1716 == 6)
					{
						num4 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num4 = 0;
						continue;
					}
					break;
				case 4:
					if (sprᴣ.ᜀ(1L, A_0, 0, A_0.Length) != this.ᜑ.ᜋ)
					{
						num4 = 1;
						continue;
					}
					this.ᜑ.ᜋ = sprᴣ.ᜀ(0L, null, 0, 0);
					num4 = 5;
					continue;
				case 5:
					if (num3 >= 1 << this.\u1719)
					{
						num4 = 2;
						continue;
					}
					goto IL_011C;
				case 6:
					goto IL_00E6;
				}
				break;
			}
		}
		IL_0073:
		throw new spr\u2448(PdfNamedAction.b("\udc8e\ue590\ue192\uf094\uf696\uf498뮚\uf89c\ued9e펠첢\ud7a4覦", num));
		IL_00E6:
		IL_011C:
		this.\u1713.ᜀ(A_0, num2, num3);
		this.\u1716 = 7;
		return 0;
	}

	// Token: 0x06005335 RID: 21301 RVA: 0x00432540 File Offset: 0x00431540
	internal int ᜃ()
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			for (;;)
			{
				int num2;
				int num3;
				int num4;
				switch (num)
				{
				case 0:
					goto IL_0088;
				case 1:
					goto IL_00D2;
				case 2:
					return -5;
				case 3:
					this.\u1716 = 13;
					this.\u1714 = 0;
					num = 1;
					continue;
				case 4:
					if (num2 != 0)
					{
						num = 9;
						continue;
					}
					goto IL_016B;
				case 5:
					if ((num2 = this.ᜑ.ᜂ) == 0)
					{
						num = 2;
						continue;
					}
					num3 = this.ᜑ.ᜁ;
					num4 = this.\u1714;
					num = 17;
					continue;
				case 6:
					return -3;
				case 7:
					goto IL_0088;
				case 9:
					num = 16;
					continue;
				case 10:
					if (this.ᜑ.ᜀ[num3] != 0)
					{
						num = 13;
						continue;
					}
					num4 = 4 - num4;
					num = 0;
					continue;
				case 11:
					if (num4 == 4)
					{
						goto IL_0279;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0099;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 12:
					goto IL_0088;
				case 13:
					num4 = 0;
					num = 12;
					continue;
				case 14:
					goto IL_0099;
				case 15:
					num4++;
					num = 7;
					continue;
				case 16:
					if (num4 >= 4)
					{
						num = 19;
						continue;
					}
					num = 18;
					continue;
				case 17:
					goto IL_00FB;
				case 18:
					if (this.ᜑ.ᜀ[num3] == sprឨ.ᜐ[num4])
					{
						num = 15;
						continue;
					}
					num = 10;
					continue;
				case 19:
					goto IL_016B;
				}
				if (this.\u1716 != 13)
				{
					num = 3;
					continue;
				}
				goto IL_00D2;
				IL_0088:
				num3++;
				num2--;
				num = 14;
				continue;
				IL_00D2:
				num = 5;
				continue;
				IL_00FB:
				num = 4;
				continue;
				IL_0099:
				goto IL_00FB;
				IL_016B:
				if (true)
				{
				}
				this.ᜑ.ᜃ += (long)(num3 - this.ᜑ.ᜁ);
				this.ᜑ.ᜁ = num3;
				this.ᜑ.ᜂ = num2;
				this.\u1714 = num4;
				num = 11;
			}
			return -5;
			IL_0279:
			long num5 = this.ᜑ.ᜃ;
			long num6 = this.ᜑ.ᜇ;
			this.ᜂ();
			this.ᜑ.ᜃ = num5;
			this.ᜑ.ᜇ = num6;
			this.\u1716 = 7;
			return 0;
		}
		}
	}

	// Token: 0x06005336 RID: 21302 RVA: 0x00432808 File Offset: 0x00431808
	internal int ᜀ(spr\u24B8 A_0)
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
		return this.\u1713.ᜁ();
	}

	// Token: 0x06005337 RID: 21303 RVA: 0x00432850 File Offset: 0x00431850
	// Note: this type is marked as 'beforefieldinit'.
	static sprឨ()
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
		sprឨ.ᜐ = new byte[] { 0, 0, byte.MaxValue, byte.MaxValue };
	}

	// Token: 0x04003BB8 RID: 15288
	private const int ᜀ = 32;

	// Token: 0x04003BB9 RID: 15289
	private const int ᜁ = 8;

	// Token: 0x04003BBA RID: 15290
	private const int ᜂ = 0;

	// Token: 0x04003BBB RID: 15291
	private const int ᜃ = 1;

	// Token: 0x04003BBC RID: 15292
	private const int ᜄ = 2;

	// Token: 0x04003BBD RID: 15293
	private const int ᜅ = 3;

	// Token: 0x04003BBE RID: 15294
	private const int ᜆ = 4;

	// Token: 0x04003BBF RID: 15295
	private const int ᜇ = 5;

	// Token: 0x04003BC0 RID: 15296
	private const int ᜈ = 6;

	// Token: 0x04003BC1 RID: 15297
	private const int ᜉ = 7;

	// Token: 0x04003BC2 RID: 15298
	private const int ᜊ = 8;

	// Token: 0x04003BC3 RID: 15299
	private const int ᜋ = 9;

	// Token: 0x04003BC4 RID: 15300
	private const int ᜌ = 10;

	// Token: 0x04003BC5 RID: 15301
	private const int ᜍ = 11;

	// Token: 0x04003BC6 RID: 15302
	private const int ᜎ = 12;

	// Token: 0x04003BC7 RID: 15303
	private const int ᜏ = 13;

	// Token: 0x04003BC8 RID: 15304
	private static readonly byte[] ᜐ;

	// Token: 0x04003BC9 RID: 15305
	internal spr\u24B8 ᜑ;

	// Token: 0x04003BCA RID: 15306
	private bool \u1712 = true;

	// Token: 0x04003BCB RID: 15307
	internal sprⅆ \u1713;

	// Token: 0x04003BCC RID: 15308
	internal int \u1714;

	// Token: 0x04003BCD RID: 15309
	internal int \u1715;

	// Token: 0x04003BCE RID: 15310
	internal int \u1716;

	// Token: 0x04003BCF RID: 15311
	internal long \u1717;

	// Token: 0x04003BD0 RID: 15312
	internal long[] \u1718 = new long[1];

	// Token: 0x04003BD1 RID: 15313
	internal int \u1719;
}
