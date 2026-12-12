using System;
using System.IO;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200057B RID: 1403
internal class sprᾲ
{
	// Token: 0x0600543F RID: 21567 RVA: 0x00346C28 File Offset: 0x00345C28
	public sprᾲ(Stream A_0)
		: this(A_0, false)
	{
	}

	// Token: 0x06005440 RID: 21568 RVA: 0x00346C40 File Offset: 0x00345C40
	public sprᾲ(Stream A_0, bool A_1)
	{
		int num = 8;
		this.\u1712 = 1L;
		this.\u1715 = new byte[4];
		this.\u1716 = new byte[65535];
		this.\u171D = true;
		this.\u171E = true;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("䴽㐿ぁ⅃❅╇", num));
		}
		if (A_0.Length == 0L)
		{
			throw new ArgumentException(RecordTableEnumerator.b("䴽㐿ぁ⅃❅╇橉態湍⍏♑♓㽕㙗㵙籛㵝şౡ䑣ࡥݧṩ䱫౭ᕯ剱ᅳ᭵ࡷ\u0e79ջ", num));
		}
		this.ᜑ = A_0;
		this.\u1717 = A_1;
		if (!this.\u1717)
		{
			this.ᜊ();
		}
		this.ᜉ();
	}

	// Token: 0x06005441 RID: 21569 RVA: 0x00346CF0 File Offset: 0x00345CF0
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

	// Token: 0x06005442 RID: 21570 RVA: 0x00346D34 File Offset: 0x00345D34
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

	// Token: 0x06005443 RID: 21571 RVA: 0x00346D90 File Offset: 0x00345D90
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

	// Token: 0x06005444 RID: 21572 RVA: 0x00346DD4 File Offset: 0x00345DD4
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
		sprṼ.ᜀ(ref this.\u1712, A_0, A_1, A_2);
	}

	// Token: 0x06005445 RID: 21573 RVA: 0x00346E20 File Offset: 0x00345E20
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

	// Token: 0x06005446 RID: 21574 RVA: 0x00346E84 File Offset: 0x00345E84
	protected internal int ᜂ(byte[] A_0, int A_1, int A_2)
	{
		int num = 17;
		int num2 = 19;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0182;
			case 1:
				goto IL_011C;
			case 2:
				if ((this.\u1714 & 7) != 0)
				{
					num2 = 10;
					continue;
				}
				num2 = 16;
				continue;
			case 3:
				goto IL_01C2;
			case 4:
				goto IL_02E4;
			case 5:
				num3 += this.ᜑ.Read(A_0, A_1, A_2);
				goto IL_01B7;
			case 6:
				goto IL_0182;
			case 7:
				goto IL_01E8;
			case 8:
				if (A_2 > A_0.Length - A_1)
				{
					num2 = 7;
					continue;
				}
				num2 = 2;
				continue;
			case 9:
				goto IL_023B;
			case 10:
				goto IL_015E;
			case 11:
				if (A_2 < 0)
				{
					num2 = 13;
					continue;
				}
				num2 = 8;
				continue;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01B7;
				default:
					if (false)
					{
					}
					num2 = 21;
					continue;
				}
				break;
			case 13:
				goto IL_017D;
			case 14:
				if (A_2 > 0)
				{
					num2 = 5;
					continue;
				}
				return num3;
			case 15:
				num2 = 22;
				continue;
			case 16:
				if (A_2 == 0)
				{
					num2 = 4;
					continue;
				}
				num3 = 0;
				num2 = 6;
				continue;
			case 17:
				if (this.\u1714 > 0)
				{
					num2 = 15;
					continue;
				}
				goto IL_011C;
			case 18:
				goto IL_0080;
			case 20:
				if (A_1 >= 0)
				{
					num2 = 12;
					continue;
				}
				goto IL_00A8;
			case 21:
				if (A_1 > A_0.Length - 1)
				{
					num2 = 9;
					continue;
				}
				num2 = 11;
				continue;
			case 22:
				if (A_2 <= 0)
				{
					num2 = 1;
					continue;
				}
				A_0[A_1++] = (byte)this.\u1713;
				this.\u1714 -= 8;
				this.\u1713 >>= 8;
				A_2--;
				num3++;
				num2 = 0;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 18;
				continue;
			}
			num2 = 20;
			continue;
			IL_011C:
			num2 = 14;
			continue;
			IL_0182:
			num2 = 17;
			continue;
			IL_01B7:
			num2 = 3;
		}
		IL_0080:
		throw new ArgumentNullException(RecordTableEnumerator.b("╆㱈ⵊ⭌⩎⍐", num));
		IL_00A8:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡆⽈ⵊ㹌⩎═", num), RecordTableEnumerator.b("ࡆ⽈ⵊ㹌⩎═獒㙔㙖㝘筚㍜ぞᕠ䍢ݤɦ䥨ݪ\u086cᱮɰ卲Ŵὶᡸᕺ嵼վ\ue480\uf182\uea84Ꞇ\ue688力권\ue88e\ue390\uf692\uf494\ue396ﲘ\ue99a붜\ueb9e즠슢쮤螦쮨\udeaa쮬즮풰솲閴\udbb6\udcb8햺\udabc쮾\ua9c0\ue3c2\ue8c4\ue7c6\uf8c8\ue5ca", num));
		IL_015E:
		throw new NotSupportedException(RecordTableEnumerator.b("ᕆⱈ⩊⥌♎㽐㑒畔㡖㽘筚⡜ㅞ`ར।\u0e66\u0e68ժ\u086c୮兰\u1772ᑴͶᡸ孺ᑼ౾ꆀ\ued82\uea84\uf386ꦈ\uf88a\uf88cﾎ\ue190ﲒ\ue794\ue396ﲘﾚ뎜", num));
		IL_017D:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭆ⱈ╊⩌㭎㥐", num), RecordTableEnumerator.b("\u0b46ⱈ╊⩌㭎㥐獒㙔㙖㝘筚㍜ぞᕠ䍢ݤɦ䥨ݪ\u086cᱮɰ卲Ŵὶᡸᕺ嵼վ\ue480\uf182\uea84ꦆ", num));
		IL_01C2:
		return num3;
		IL_01E8:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭆ⱈ╊⩌㭎㥐", num), RecordTableEnumerator.b("\u0b46ⱈ╊⩌㭎㥐獒㱔\u2456祘⽚㉜ぞ䅠རѤᕦ\u0e68\u0e6a䍬", num));
		IL_023B:
		goto IL_00A8;
		IL_02E4:
		if (true)
		{
		}
		return 0;
	}

	// Token: 0x06005447 RID: 21575 RVA: 0x0034717C File Offset: 0x0034617C
	protected void ᜂ()
	{
		int num = 1;
		for (;;)
		{
			int num2;
			int num4;
			switch (num)
			{
			case 0:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A6;
				default:
				{
					if (false)
					{
					}
					if (num2 == 0)
					{
						num = 3;
						continue;
					}
					int num3 = this.ᜑ.Read(this.\u1715, 0, num2);
					num4 = 0;
					num = 4;
					continue;
				}
				}
				break;
			case 3:
				num = 7;
				continue;
			case 4:
				if (true)
				{
				}
				goto IL_0084;
			case 5:
				goto IL_0084;
			case 6:
			{
				int num3;
				if (num4 >= num3)
				{
					num = 0;
					continue;
				}
				goto IL_00A6;
			}
			case 7:
				return;
			}
			num2 = 4 - (this.\u1714 >> 3) - (((this.\u1714 & 7) != 0) ? 1 : 0);
			num = 2;
			continue;
			IL_0084:
			num = 6;
			continue;
			IL_00A6:
			this.\u1713 |= (uint)((uint)this.\u1715[num4] << this.\u1714);
			this.\u1714 += 8;
			num4++;
			num = 5;
		}
	}

	// Token: 0x06005448 RID: 21576 RVA: 0x003472AC File Offset: 0x003462AC
	protected internal int ᜀ(int A_0)
	{
		int num = 2;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00E8;
			case 1:
				this.ᜂ();
				goto IL_0077;
			case 3:
				if (this.\u1714 < A_0)
				{
					num2 = 6;
					continue;
				}
				goto IL_012B;
			case 4:
				goto IL_00C2;
			case 5:
				goto IL_006F;
			case 6:
				return -1;
			case 7:
				if (this.\u1714 < A_0)
				{
					num2 = 1;
					continue;
				}
				goto IL_00E8;
			case 8:
				if (A_0 > 32)
				{
					num2 = 4;
					continue;
				}
				num2 = 7;
				continue;
			}
			if (A_0 >= 0)
			{
				if (true)
				{
				}
				num2 = 8;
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
				num2 = 5;
				continue;
			}
			IL_0077:
			num2 = 0;
			continue;
			IL_00E8:
			num2 = 3;
		}
		IL_006F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嬷唹䤻倽㐿", num), RecordTableEnumerator.b("稷匹䠻䴽怿⅁⭃㍅♇㹉汋ⵍㅏ㱑瑓㡕㝗⹙籛㱝՟䉡ࡣ\u0365᭧ᥩ䱫\u1a6dᡯ፱\u1a73噵ɷό\u0e7bᅽ깿", num));
		IL_00C2:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嬷唹䤻倽㐿", num), RecordTableEnumerator.b("笷唹䤻倽㐿扁⭃⁅桇⡉╋㩍⍏牑㵓╕硗⹙㍛ㅝ䁟\u0e61գᑥཧཀྵ䉫", num));
		IL_012B:
		uint num3 = ~(uint.MaxValue << A_0);
		return (int)(this.\u1713 & num3);
	}

	// Token: 0x06005449 RID: 21577 RVA: 0x003473F8 File Offset: 0x003463F8
	protected internal void ᜁ(int A_0)
	{
		int num = 2;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_0 > 0)
				{
					num2 = 10;
					continue;
				}
				return;
			case 1:
				if (A_0 == 0)
				{
					num2 = 2;
					continue;
				}
				num2 = 4;
				continue;
			case 2:
				return;
			case 3:
				A_0 -= this.\u1714;
				this.\u1714 = 0;
				this.\u1713 = 0U;
				goto IL_00B0;
			case 4:
				if (A_0 >= this.\u1714)
				{
					num2 = 3;
					continue;
				}
				this.\u1714 -= A_0;
				this.\u1713 >>= A_0;
				num2 = 9;
				continue;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B0;
				default:
					if (false)
					{
					}
					this.ᜑ.Position += (long)(A_0 >> 3);
					A_0 &= 7;
					num2 = 0;
					continue;
				}
				break;
			case 7:
				if (A_0 > 0)
				{
					num2 = 6;
					continue;
				}
				return;
			case 8:
				goto IL_0054;
			case 9:
				return;
			case 10:
				goto IL_0093;
			}
			if (A_0 < 0)
			{
				num2 = 8;
				continue;
			}
			num2 = 1;
			continue;
			IL_00B0:
			num2 = 7;
		}
		IL_0054:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嬷唹䤻倽㐿", num), RecordTableEnumerator.b("稷匹䠻䴽怿⅁⭃㍅♇㹉汋ⵍㅏ㱑瑓㡕㝗⹙籛㱝՟䉡ࡣ\u0365᭧ᥩ䱫\u1a6dᡯ፱\u1a73噵ɷό\u0e7bᅽ깿", num));
		IL_0093:
		this.ᜂ();
		this.\u1714 -= A_0;
		this.\u1713 >>= A_0;
	}

	// Token: 0x0600544A RID: 21578 RVA: 0x003475BC File Offset: 0x003465BC
	protected internal int ᜂ(int A_0)
	{
		int num;
		for (;;)
		{
			num = this.ᜀ(A_0);
			if (num != -1)
			{
				goto IL_003E;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0024;
			}
		}
		IL_0024:
		if (false)
		{
		}
		if (true)
		{
		}
		return -1;
		IL_003E:
		this.\u1714 -= A_0;
		this.\u1713 >>= A_0;
		return num;
	}

	// Token: 0x0600544B RID: 21579 RVA: 0x00347628 File Offset: 0x00346628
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

	// Token: 0x0600544C RID: 21580 RVA: 0x00347678 File Offset: 0x00346678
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

	// Token: 0x0600544D RID: 21581 RVA: 0x003476C8 File Offset: 0x003466C8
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

	// Token: 0x0600544E RID: 21582 RVA: 0x00347738 File Offset: 0x00346738
	protected void ᜊ()
	{
		int num = 19;
		for (;;)
		{
			int num2 = this.ᜇ();
			int num3 = 6;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_018D;
				case 1:
					goto IL_014D;
				case 2:
					if ((num2 & 3840) != 2048)
					{
						num3 = 0;
						continue;
					}
					this.\u1718 = (int)Math.Pow(2.0, (double)(((num2 & 61440) >> 12) + 8));
					num3 = 3;
					continue;
				case 3:
					if (this.\u1718 > 65535)
					{
						num3 = 1;
						continue;
					}
					num3 = 9;
					continue;
				case 4:
					goto IL_0054;
				case 5:
					goto IL_00E8;
				case 6:
					if (num2 == -1)
					{
						num3 = 4;
						continue;
					}
					num3 = 7;
					continue;
				case 7:
					if (true)
					{
					}
					if (num2 % 31 == 0)
					{
						num3 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D1;
					default:
						if (false)
						{
						}
						num3 = 8;
						continue;
					}
					break;
				case 8:
					goto IL_00C1;
				case 9:
					goto IL_00D1;
				}
				break;
				IL_00D1:
				if ((num2 & 32) >> 5 != 1)
				{
					return;
				}
				num3 = 5;
			}
		}
		IL_0054:
		throw new Exception(RecordTableEnumerator.b("ň⹊ⱌ⭎㑐⅒畔㡖㽘筚⥜㝞Ѡ䍢ᙤ፦᭨\u0e6a౬ɮ兰\u1072ᑴ\u1976奸ᕺቼ\u0b7eꆀ\ue182\ue084Ꞇﮈ\uee8a\uec8c\ueb8e뾐", num));
		IL_00C1:
		throw new FormatException(RecordTableEnumerator.b("ň⹊ⱌ⭎㑐⅒畔㑖ㅘ㹚㹜㑞በᙢࡤ䝦hݪŬ੮ᙰቲᥴ", num));
		IL_00E8:
		throw new NotImplementedException(RecordTableEnumerator.b("\u0a48㹊㹌㭎㹐㹒畔㍖じ㡚⥜㙞\u0e60\u0d62Ѥᕦ\u1068䭪Ѭᱮ兰ᵲ\u1a74Ͷ奸ࡺࡼ\u0f7e\uf180\uec82\uf784\uf386\uec88\uef8a권\uee8e\ue590뎒\ue194ﾖﲘ뮚\uf09c\uf09e철욢쮤펦螨", num));
		IL_014D:
		throw new FormatException(RecordTableEnumerator.b("᱈╊㹌㩎⅐⍒㩔╖ⵘ㹚㥜罞ᙠ\u0a62\u0b64\u0366٨ᱪ䵬ᱮᡰॲ\u1074坶ὸᑺ\u0f7c彾\ue580\ue682\ue384\ueb86\ue888ﾊ\ue88c꾎\uf290ﲒ\uf894\ue796\ueb98ﺚ\uee9c\uec9e좠첢쮤螦쒨캪\ud9ac잮\udeb0ힲ鮴", num));
		IL_018D:
		throw new FormatException(RecordTableEnumerator.b("᱈╊㹌㩎⅐⍒㩔╖ⵘ㹚㥜罞ɠ\u0c62ࡤᝦ᭨\u0e6aṬᱮᡰᱲ᭴坶ᑸṺॼ\u177e\uee80\ue782ꮄ", num));
	}

	// Token: 0x0600544F RID: 21583 RVA: 0x003478EC File Offset: 0x003468EC
	protected string ᜀ(int A_0, int A_1)
	{
		int num = 3;
		string text;
		for (;;)
		{
			IL_0049:
			text = "";
			int num2 = 0;
			int num3 = 6;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return text;
				default:
					if (false)
					{
					}
					switch (num3)
					{
					case 0:
						text = RecordTableEnumerator.b("\u1938", num) + text;
						num3 = 4;
						continue;
					case 1:
						if (num2 >= A_1)
						{
							num3 = 5;
							continue;
						}
						num3 = 3;
						continue;
					case 2:
						if (true)
						{
						}
						goto IL_00D1;
					case 3:
						if ((num2 & 7) == 0)
						{
							num3 = 0;
							continue;
						}
						goto IL_005B;
					case 4:
						goto IL_005B;
					case 5:
						return text;
					case 6:
						goto IL_00D1;
					}
					goto IL_0049;
					IL_005B:
					text = (A_0 & 1).ToString() + text;
					A_0 >>= 1;
					num2++;
					num3 = 2;
					break;
					IL_00D1:
					num3 = 1;
					break;
				}
			}
		}
		return text;
	}

	// Token: 0x06005450 RID: 21584 RVA: 0x003479E8 File Offset: 0x003469E8
	protected void ᜀ(out spr\u2072 A_0, out spr\u2072 A_1)
	{
		int num = 17;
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
				int num5 = 28;
				for (;;)
				{
					int num8;
					bool flag;
					int num10;
					int num11;
					switch (num5)
					{
					case 0:
						goto IL_027B;
					case 1:
					{
						if (num4 < 0)
						{
							num5 = 30;
							continue;
						}
						num2 += 257;
						num3++;
						int num6 = num2 + num3;
						array = new byte[num6];
						byte[] array2 = new byte[19];
						num4 += 4;
						int num7 = 0;
						num5 = 6;
						continue;
					}
					case 2:
					{
						if (num8-- <= 0)
						{
							num5 = 12;
							continue;
						}
						int num7;
						array[num7++] = b;
						num5 = 31;
						continue;
					}
					case 3:
						flag = true;
						num5 = 14;
						continue;
					case 4:
					{
						int num6;
						int num7;
						if (num7 + num8 > num6)
						{
							num5 = 13;
							continue;
						}
						goto IL_043F;
					}
					case 5:
						num5 = 11;
						continue;
					case 6:
						goto IL_0323;
					case 7:
						goto IL_042E;
					case 8:
					{
						byte[] array2;
						spr\u2072 spr_u = new spr\u2072(array2);
						int num7 = 0;
						num5 = 7;
						continue;
					}
					case 9:
						num5 = 1;
						continue;
					case 10:
						goto IL_0143;
					case 11:
						if (num3 >= 0)
						{
							num5 = 9;
							continue;
						}
						goto IL_041A;
					case 12:
						num5 = 23;
						continue;
					case 13:
						goto IL_018D;
					case 14:
						goto IL_01FF;
					case 15:
						goto IL_01FF;
					case 16:
					{
						int num6;
						int num7;
						if (num7 == num6)
						{
							num5 = 3;
							continue;
						}
						goto IL_03C4;
					}
					case 17:
					{
						int num7;
						if (num7 >= num4)
						{
							num5 = 8;
							continue;
						}
						int num9 = this.ᜂ(3);
						num5 = 33;
						continue;
					}
					case 18:
					{
						int num7;
						if (num7 == 0)
						{
							num5 = 29;
							continue;
						}
						goto IL_0373;
					}
					case 19:
						if (num10 < 0)
						{
							num5 = 10;
							continue;
						}
						num5 = 34;
						continue;
					case 20:
						b = 0;
						num5 = 32;
						continue;
					case 21:
						if (num8 < 0)
						{
							num5 = 22;
							continue;
						}
						num8 += sprᾲ.ᜋ[num11];
						num5 = 4;
						continue;
					case 22:
						goto IL_03AE;
					case 23:
					{
						int num6;
						int num7;
						if (num7 == num6)
						{
							num5 = 0;
							continue;
						}
						goto IL_042E;
					}
					case 24:
						goto IL_031E;
					case 25:
						goto IL_0323;
					case 26:
					{
						spr\u2072 spr_u;
						if (((num10 = spr_u.ᜀ(this)) & -16) != 0)
						{
							num5 = 15;
							continue;
						}
						int num7;
						b = (array[num7++] = (byte)num10);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0143;
						default:
							if (false)
							{
							}
							num5 = 16;
							continue;
						}
						break;
					}
					case 27:
						goto IL_03C4;
					case 28:
						if (num2 >= 0)
						{
							num5 = 5;
							continue;
						}
						goto IL_041A;
					case 29:
						goto IL_011E;
					case 30:
						goto IL_0493;
					case 31:
						goto IL_043F;
					case 32:
						goto IL_0373;
					case 33:
					{
						int num9;
						if (num9 < 0)
						{
							num5 = 24;
							continue;
						}
						byte[] array2;
						int num7;
						array2[sprៜ.ᜁ[num7++]] = (byte)num9;
						num5 = 25;
						continue;
					}
					case 34:
						if (num10 >= 17)
						{
							num5 = 20;
							continue;
						}
						num5 = 18;
						continue;
					case 35:
						num5 = 19;
						continue;
					case 36:
						if (!flag)
						{
							num5 = 35;
							continue;
						}
						goto IL_04BC;
					}
					break;
					IL_01FF:
					num5 = 36;
					continue;
					IL_0323:
					num5 = 17;
					continue;
					IL_0373:
					num11 = num10 - 16;
					int num12 = sprᾲ.ᜌ[num11];
					num8 = this.ᜂ(num12);
					num5 = 21;
					continue;
					IL_03C4:
					num5 = 26;
					continue;
					IL_042E:
					flag = false;
					num5 = 27;
					continue;
					IL_043F:
					num5 = 2;
				}
			}
			IL_011E:
			throw new FormatException(RecordTableEnumerator.b("၆㭈⑊⍌⡎煐㝒ⱔ㥖㡘㙚㑜㱞䅠\u0b62\u1064Ŧཨ٪౬Ů兰\u1072\u1a74፶ᱸࡺ卼", num));
			IL_0143:
			throw new FormatException(RecordTableEnumerator.b("၆㭈⑊⍌⡎煐㝒ⱔ㥖㡘㙚㑜㱞䅠\u0b62\u1064Ŧཨ٪౬Ů兰\u1072\u1a74፶ᱸࡺ卼", num));
			IL_018D:
			throw new FormatException(RecordTableEnumerator.b("၆㭈⑊⍌⡎煐㝒ⱔ㥖㡘㙚㑜㱞䅠\u0b62\u1064Ŧཨ٪౬Ů兰\u1072\u1a74፶ᱸࡺ卼", num));
			IL_027B:
			goto IL_04BC;
			IL_031E:
			throw new FormatException(RecordTableEnumerator.b("၆㭈⑊⍌⡎煐㝒ⱔ㥖㡘㙚㑜㱞䅠\u0b62\u1064Ŧཨ٪౬Ů兰\u1072\u1a74፶ᱸࡺ卼", num));
			IL_03AE:
			throw new FormatException(RecordTableEnumerator.b("၆㭈⑊⍌⡎煐㝒ⱔ㥖㡘㙚㑜㱞䅠\u0b62\u1064Ŧཨ٪౬Ů兰\u1072\u1a74፶ᱸࡺ卼", num));
			IL_041A:
			throw new FormatException(RecordTableEnumerator.b("၆㭈⑊⍌⡎煐㝒ⱔ㥖㡘㙚㑜㱞䅠\u0b62\u1064Ŧཨ٪౬Ů兰\u1072\u1a74፶ᱸࡺ卼", num));
			IL_0493:
			goto IL_041A;
			IL_04BC:
			byte[] array3 = new byte[num2];
			Array.Copy(array, 0, array3, 0, num2);
			A_0 = new spr\u2072(array3);
			array3 = new byte[num3];
			Array.Copy(array, num2, array3, 0, num3);
			A_1 = new spr\u2072(array3);
			return;
		}
		}
	}

	// Token: 0x06005451 RID: 21585 RVA: 0x00347EEC File Offset: 0x00346EEC
	protected bool ᜉ()
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return false;
				case 1:
				{
					int num3;
					if (num3 == -1)
					{
						num2 = 9;
						continue;
					}
					int num4;
					this.\u171D = num4 == 0;
					int num5 = num3;
					if (true)
					{
					}
					num2 = 15;
					continue;
				}
				case 2:
					goto IL_01EF;
				case 3:
				{
					int num4;
					if (num4 == -1)
					{
						num2 = 13;
						continue;
					}
					int num3 = this.ᜂ(2);
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_00D9;
				case 5:
					goto IL_027D;
				case 6:
				{
					int num6;
					if (num6 > 65535)
					{
						num2 = 11;
						continue;
					}
					this.\u171C = num6;
					this.ᜟ = null;
					this.ᜠ = null;
					num2 = 2;
					continue;
				}
				case 7:
				{
					int num6;
					int num7;
					if (num6 != (num7 ^ 65535))
					{
						num2 = 5;
						continue;
					}
					num2 = 6;
					continue;
				}
				case 8:
					num2 = 12;
					continue;
				case 9:
					return false;
				case 10:
					goto IL_01C9;
				case 11:
					goto IL_014D;
				case 12:
					goto IL_0172;
				case 13:
					return false;
				case 15:
				{
					int num5;
					switch (num5)
					{
					case 0:
					{
						this.\u171B = true;
						this.ᜄ();
						int num6 = this.ᜅ();
						int num7 = this.ᜅ();
						num2 = 7;
						continue;
					}
					case 1:
						this.\u171B = false;
						this.\u171C = -1;
						this.ᜟ = spr\u2072.ᜁ();
						this.ᜠ = spr\u2072.ᜀ();
						num2 = 4;
						continue;
					case 2:
						this.\u171B = false;
						this.\u171C = -1;
						this.ᜀ(out this.ᜟ, out this.ᜠ);
						num2 = 10;
						continue;
					default:
						num2 = 8;
						continue;
					}
					break;
				}
				}
				if (!this.\u171D)
				{
					num2 = 0;
				}
				else
				{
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
						int num4 = this.ᜂ(1);
						num2 = 3;
						break;
					}
					}
				}
			}
			return false;
			IL_00D9:
			return true;
			IL_014D:
			throw new FormatException(RecordTableEnumerator.b("戶圸堺刼刾ㅀㅂ⁄㑆㩈⹊⥌潎㍐㽒㩔㑖㉘筚ㅜ㩞འѢᅤས䥨ࡪ౬Ů兰ᵲ\u1a74Ͷ奸\u197a\u187c彾\uec80\uec82\uf784\ue286ꦈﾊ\ue58c\uee8eﾐ뎒ꎔꊖ겘ꢚꢜ놞", num));
			IL_0172:
			throw new FormatException(RecordTableEnumerator.b("怶䬸吺匼堾慀⅂⥄⡆⩈⁊浌㭎⡐⍒ご祖", num));
			IL_01C9:
			IL_01EF:
			return true;
			IL_027D:
			throw new FormatException(RecordTableEnumerator.b("怶䬸吺匼堾慀⅂⥄⡆⩈⁊浌⍎㑐㵒㉔⍖ㅘ畚", num));
		}
		}
	}

	// Token: 0x06005452 RID: 21586 RVA: 0x0034817C File Offset: 0x0034717C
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
					int num3 = 29;
					for (;;)
					{
						int num6;
						int num8;
						switch (num3)
						{
						case 0:
							goto IL_0404;
						case 1:
							goto IL_03A1;
						case 2:
							flag = true;
							num3 = 13;
							continue;
						case 3:
							num3 = 9;
							continue;
						case 4:
							num3 = 21;
							continue;
						case 5:
							return true;
						case 6:
							if (--num2 < 258)
							{
								num3 = 5;
								continue;
							}
							goto IL_0183;
						case 7:
						{
							int num4;
							if (num4 < 0)
							{
								num3 = 18;
								continue;
							}
							int num5;
							num5 += num4;
							num3 = 11;
							continue;
						}
						case 8:
							goto IL_03A1;
						case 9:
						{
							if (num6 > sprᾲ.ᜏ.Length)
							{
								num3 = 16;
								continue;
							}
							int num5 = sprᾲ.ᜏ[num6];
							int num7 = sprᾲ.ᜐ[num6];
							if (true)
							{
							}
							num3 = 30;
							continue;
						}
						case 10:
						{
							int num9;
							if (num8 >= num9)
							{
								num3 = 2;
								continue;
							}
							checked
							{
								int num5;
								this.\u1716[(int)((IntPtr)(this.\u171A % 65535L))] = this.\u1716[(int)((IntPtr)(unchecked(this.\u171A - (long)num5) % 65535L))];
							}
							this.\u171A += 1L;
							num2--;
							num8++;
							num3 = 1;
							continue;
						}
						case 11:
							goto IL_016F;
						case 12:
						{
							if (((num6 = this.ᜟ.ᜀ(this)) & -256) != 0)
							{
								num3 = 26;
								continue;
							}
							byte[] u = this.\u1716;
							long u171A;
							this.\u171A = (u171A = this.\u171A) + 1L;
							u[(int)(checked((IntPtr)(u171A % 65535L)))] = (byte)num6;
							flag = true;
							num3 = 6;
							continue;
						}
						case 13:
							goto IL_0294;
						case 14:
							if (num6 >= 0)
							{
								num3 = 3;
								continue;
							}
							goto IL_041A;
						case 15:
						{
							int num7;
							int num10 = this.ᜂ(num7);
							num3 = 31;
							continue;
						}
						case 16:
							goto IL_0495;
						case 17:
							goto IL_0116;
						case 18:
							goto IL_0111;
						case 19:
							if (num2 < 258)
							{
								num3 = 22;
								continue;
							}
							goto IL_0183;
						case 20:
						{
							if (num6 > 285)
							{
								num3 = 28;
								continue;
							}
							int num9 = sprᾲ.ᜍ[num6 - 257];
							int num7 = sprᾲ.ᜎ[num6 - 257];
							num3 = 25;
							continue;
						}
						case 21:
							if (num6 < 256)
							{
								num3 = 23;
								continue;
							}
							goto IL_0228;
						case 22:
							return flag;
						case 23:
							goto IL_016A;
						case 24:
							if (num6 < 257)
							{
								num3 = 4;
								continue;
							}
							num3 = 20;
							continue;
						case 25:
						{
							int num7;
							if (num7 > 0)
							{
								num3 = 15;
								continue;
							}
							goto IL_0116;
						}
						case 26:
							num3 = 24;
							continue;
						case 27:
						{
							int num7;
							int num4 = this.ᜂ(num7);
							num3 = 7;
							continue;
						}
						case 28:
							goto IL_0451;
						case 29:
							goto IL_0294;
						case 30:
						{
							int num7;
							if (num7 > 0)
							{
								num3 = 27;
								continue;
							}
							goto IL_016F;
						}
						case 31:
						{
							int num10;
							if (num10 < 0)
							{
								num3 = 0;
								continue;
							}
							int num9;
							num9 += num10;
							num3 = 17;
							continue;
						}
						}
						break;
						IL_0116:
						num6 = this.ᜠ.ᜀ(this);
						num3 = 14;
						continue;
						IL_016F:
						num8 = 0;
						num3 = 8;
						continue;
						IL_0183:
						num3 = 12;
						continue;
						IL_0294:
						num3 = 19;
						continue;
						IL_03A1:
						num3 = 10;
					}
					break;
				}
				}
			}
			IL_0111:
			throw new FormatException(RecordTableEnumerator.b("愵䨷唹刻夽怿♁╃㉅⥇摉", num));
			IL_016A:
			throw new FormatException(RecordTableEnumerator.b("缵吷嘹夻夽ℿ⹁摃╅❇⹉⥋恍", num));
			IL_0228:
			return flag | (this.\u171E = this.ᜉ());
			IL_0404:
			throw new FormatException(RecordTableEnumerator.b("愵䨷唹刻夽怿♁╃㉅⥇摉", num));
			IL_041A:
			throw new FormatException(RecordTableEnumerator.b("愵䨷唹刻夽怿♁ⵃ㕅㱇⭉≋ⵍ㕏牑㝓㥕㱗㽙牛", num));
			IL_0451:
			throw new FormatException(RecordTableEnumerator.b("缵吷嘹夻夽ℿ⹁摃㑅ⵇ㩉⥋⽍\u244f牑㝓㥕㱗㽙籛㉝՟ౡ\u0363ብg䑩", num));
			IL_0495:
			goto IL_041A;
		}
		}
	}

	// Token: 0x06005453 RID: 21587 RVA: 0x00348624 File Offset: 0x00347624
	public int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			int num11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					long u171A;
					int num3 = (int)(u171A % 65535L);
					int num4 = (int)(this.\u171A % 65535L);
					num2 = 46;
					continue;
				}
				case 1:
					goto IL_04DE;
				case 2:
				{
					long num5;
					if (num5 != this.\u1712)
					{
						num2 = 5;
						continue;
					}
					goto IL_02AF;
				}
				case 3:
					goto IL_04DE;
				case 4:
					if (A_1 > A_0.Length - 1)
					{
						num2 = 30;
						continue;
					}
					num2 = 6;
					continue;
				case 5:
					goto IL_0261;
				case 6:
					if (A_2 >= 0)
					{
						num2 = 39;
						continue;
					}
					goto IL_0184;
				case 7:
					num2 = 4;
					continue;
				case 8:
					if (A_1 >= 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_01CE;
				case 9:
				{
					if (this.\u171C == 0)
					{
						num2 = 10;
						continue;
					}
					int num6 = (int)(this.\u171A % 65535L);
					int num7 = Math.Min(this.\u171C, 65535 - num6);
					int num8 = this.ᜂ(this.\u1716, num6, num7);
					num2 = 25;
					continue;
				}
				case 10:
				{
					bool flag = (this.\u171E = this.ᜉ());
					num2 = 41;
					continue;
				}
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02AF;
					default:
						if (false)
						{
						}
						num2 = 21;
						continue;
					}
					break;
				case 13:
					goto IL_02C2;
				case 14:
					num2 = 42;
					continue;
				case 15:
				{
					int num4;
					if (num4 > 0)
					{
						num2 = 38;
						continue;
					}
					goto IL_04DE;
				}
				case 16:
					if (A_2 <= 0)
					{
						num2 = 44;
						continue;
					}
					num2 = 31;
					continue;
				case 17:
					if (!this.\u1717)
					{
						num2 = 40;
						continue;
					}
					goto IL_0641;
				case 18:
				{
					long u171A = this.\u171A;
					num2 = 43;
					continue;
				}
				case 19:
					num2 = 28;
					continue;
				case 20:
					goto IL_00FE;
				case 21:
					goto IL_01A6;
				case 22:
					if (!this.\u171E)
					{
						num2 = 19;
						continue;
					}
					goto IL_0641;
				case 23:
					goto IL_04DE;
				case 24:
				{
					int num3;
					int num4;
					this.ᜁ(this.\u1716, num3, num4 - num3);
					num2 = 3;
					continue;
				}
				case 25:
				{
					int num7;
					int num8;
					if (num7 != num8)
					{
						num2 = 47;
						continue;
					}
					this.\u171C -= num8;
					this.\u171A += (long)num8;
					num2 = 27;
					continue;
				}
				case 26:
					num2 = 17;
					continue;
				case 27:
					goto IL_0589;
				case 28:
					if (!this.ᜡ)
					{
						num2 = 26;
						continue;
					}
					goto IL_0641;
				case 29:
				{
					long u171A;
					if (u171A < this.\u171A)
					{
						num2 = 0;
						continue;
					}
					goto IL_04DE;
				}
				case 30:
					goto IL_0554;
				case 31:
					if (this.\u1719 < this.\u171A)
					{
						num2 = 32;
						continue;
					}
					num2 = 37;
					continue;
				case 32:
				{
					int num9 = (int)(this.\u1719 % 65535L);
					int num10 = Math.Min(65535 - num9, (int)(this.\u171A - this.\u1719));
					num10 = Math.Min(num10, A_2);
					Array.Copy(this.\u1716, num9, A_0, A_1, num10);
					this.\u1719 += (long)num10;
					A_1 += num10;
					A_2 -= num10;
					num2 = 36;
					continue;
				}
				case 33:
					goto IL_034C;
				case 34:
					goto IL_01A6;
				case 35:
					if (A_2 > A_0.Length - A_1)
					{
						num2 = 33;
						continue;
					}
					num11 = A_2;
					num2 = 1;
					continue;
				case 36:
					goto IL_04DE;
				case 37:
					if (this.\u171E)
					{
						num2 = 18;
						continue;
					}
					goto IL_01A6;
				case 38:
				{
					int num4;
					this.ᜁ(this.\u1716, 0, num4);
					num2 = 23;
					continue;
				}
				case 39:
					num2 = 35;
					continue;
				case 40:
				{
					this.ᜄ();
					long num5 = this.ᜆ();
					num2 = 2;
					continue;
				}
				case 41:
				{
					bool flag;
					if (!flag)
					{
						num2 = 45;
						continue;
					}
					goto IL_0589;
				}
				case 42:
					if (!this.ᜀ())
					{
						num2 = 12;
						continue;
					}
					goto IL_0589;
				case 43:
					if (!this.\u171B)
					{
						num2 = 14;
						continue;
					}
					num2 = 9;
					continue;
				case 44:
					goto IL_01A6;
				case 45:
					num2 = 34;
					continue;
				case 46:
				{
					int num3;
					int num4;
					if (num3 < num4)
					{
						num2 = 24;
						continue;
					}
					this.ᜁ(this.\u1716, num3, 65535 - num3);
					num2 = 15;
					continue;
				}
				case 47:
					goto IL_017F;
				}
				if (A_0 == null)
				{
					num2 = 20;
					continue;
				}
				num2 = 8;
				continue;
				IL_01A6:
				num2 = 22;
				continue;
				IL_02AF:
				this.ᜡ = true;
				num2 = 13;
				continue;
				IL_04DE:
				num2 = 16;
				continue;
				IL_0589:
				num2 = 29;
			}
			IL_00FE:
			throw new ArgumentNullException(RecordTableEnumerator.b("唶䰸崺嬼娾㍀", num));
			IL_017F:
			throw new FormatException(RecordTableEnumerator.b("礶嘸伺ᴼ娾⽀ⱂい⁆ⅈ歊⥌⹎═㉒畔㹖㝘筚⹜⭞፠٢Ѥ੦䝨", num));
			IL_0184:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嬶尸唺娼䬾⥀", num), RecordTableEnumerator.b("笶尸唺娼䬾⥀捂ⱄ㑆楈≊⅌⍎㑐㑒㑔㭖睘", num));
			IL_01CE:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("堶弸崺丼娾㕀", num), RecordTableEnumerator.b("砶弸崺丼娾㕀捂⅄⡆ⱈ㡊浌ⅎ㹐❒畔㕖㱘㝚㉜ㅞ٠䍢ᅤࡦ䥨ᡪᵬ੮ተ\u1a72፴Ṷᱸὺ嵼ᵾ\uf480\ue582\ue384\ue286ﮈꖊ", num));
			IL_0261:
			if (true)
			{
			}
			throw new Exception(RecordTableEnumerator.b("琶儸帺帼吾㉀㙂⡄杆⩈⍊⡌ⱎ㩐獒㍔㙖じ㝚㡜㭞你", num));
			IL_02C2:
			goto IL_0641;
			IL_034C:
			goto IL_0184;
			IL_0554:
			goto IL_01CE;
			IL_0641:
			return num11 - A_2;
		}
		}
	}

	// Token: 0x06005454 RID: 21588 RVA: 0x00348C78 File Offset: 0x00347C78
	// Note: this type is marked as 'beforefieldinit'.
	static sprᾲ()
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
		sprᾲ.ᜋ = new int[] { 3, 3, 11 };
		sprᾲ.ᜌ = new int[] { 2, 3, 7 };
		sprᾲ.ᜍ = new int[]
		{
			3, 4, 5, 6, 7, 8, 9, 10, 11, 13,
			15, 17, 19, 23, 27, 31, 35, 43, 51, 59,
			67, 83, 99, 115, 131, 163, 195, 227, 258
		};
		sprᾲ.ᜎ = new int[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 2, 2, 2, 2, 3, 3, 3, 3,
			4, 4, 4, 4, 5, 5, 5, 5, 0
		};
		sprᾲ.ᜏ = new int[]
		{
			1, 2, 3, 4, 5, 7, 9, 13, 17, 25,
			33, 49, 65, 97, 129, 193, 257, 385, 513, 769,
			1025, 1537, 2049, 3073, 4097, 6145, 8193, 12289, 16385, 24577
		};
		sprᾲ.ᜐ = new int[]
		{
			0, 0, 0, 0, 1, 1, 2, 2, 3, 3,
			4, 4, 5, 5, 6, 6, 7, 7, 8, 8,
			9, 9, 10, 10, 11, 11, 12, 12, 13, 13
		};
	}

	// Token: 0x04002794 RID: 10132
	private const int ᜀ = 3840;

	// Token: 0x04002795 RID: 10133
	private const int ᜁ = 61440;

	// Token: 0x04002796 RID: 10134
	private const int ᜂ = 31;

	// Token: 0x04002797 RID: 10135
	private const int ᜃ = 32;

	// Token: 0x04002798 RID: 10136
	private const int ᜄ = 192;

	// Token: 0x04002799 RID: 10137
	private const int ᜅ = 65535;

	// Token: 0x0400279A RID: 10138
	private const int ᜆ = 258;

	// Token: 0x0400279B RID: 10139
	private const int ᜇ = 256;

	// Token: 0x0400279C RID: 10140
	private const int ᜈ = 257;

	// Token: 0x0400279D RID: 10141
	private const int ᜉ = 285;

	// Token: 0x0400279E RID: 10142
	private const int ᜊ = 29;

	// Token: 0x0400279F RID: 10143
	private static readonly int[] ᜋ;

	// Token: 0x040027A0 RID: 10144
	private static readonly int[] ᜌ;

	// Token: 0x040027A1 RID: 10145
	private static readonly int[] ᜍ;

	// Token: 0x040027A2 RID: 10146
	private static readonly int[] ᜎ;

	// Token: 0x040027A3 RID: 10147
	private static readonly int[] ᜏ;

	// Token: 0x040027A4 RID: 10148
	private static readonly int[] ᜐ;

	// Token: 0x040027A5 RID: 10149
	private Stream ᜑ;

	// Token: 0x040027A6 RID: 10150
	private long \u1712;

	// Token: 0x040027A7 RID: 10151
	private uint \u1713;

	// Token: 0x040027A8 RID: 10152
	private int \u1714;

	// Token: 0x040027A9 RID: 10153
	private byte[] \u1715;

	// Token: 0x040027AA RID: 10154
	private byte[] \u1716;

	// Token: 0x040027AB RID: 10155
	private bool \u1717;

	// Token: 0x040027AC RID: 10156
	private int \u1718;

	// Token: 0x040027AD RID: 10157
	private long \u1719;

	// Token: 0x040027AE RID: 10158
	private long \u171A;

	// Token: 0x040027AF RID: 10159
	private bool \u171B;

	// Token: 0x040027B0 RID: 10160
	private int \u171C;

	// Token: 0x040027B1 RID: 10161
	private bool \u171D;

	// Token: 0x040027B2 RID: 10162
	private bool \u171E;

	// Token: 0x040027B3 RID: 10163
	private spr\u2072 ᜟ;

	// Token: 0x040027B4 RID: 10164
	private spr\u2072 ᜠ;

	// Token: 0x040027B5 RID: 10165
	private bool ᜡ;
}
