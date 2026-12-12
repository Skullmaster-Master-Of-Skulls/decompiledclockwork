using System;
using System.Collections.Generic;
using System.Reflection;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020002E0 RID: 736
[DefaultMember("Item")]
internal class sprᢖ : CollectionExtended<spr\u192F>
{
	// Token: 0x06002D0D RID: 11533 RVA: 0x001955E8 File Offset: 0x001945E8
	internal sprᢖ(spr\u1DF5 A_0, object A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06002D0E RID: 11534 RVA: 0x00195608 File Offset: 0x00194608
	public new spr\u192F ᜁ(int A_0)
	{
		int num = 18;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 < base.Count)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_008E;
					}
				}
				num2 = 2;
				continue;
			case 2:
				goto IL_006C;
			case 3:
				num2 = 0;
				continue;
			}
			if (true)
			{
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 3;
		}
		IL_003F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⅇ⑉⡋⭍⡏", num));
		IL_006C:
		goto IL_003F;
		IL_008E:
		if (false)
		{
		}
		return base.InnerList[A_0];
	}

	// Token: 0x06002D0F RID: 11535 RVA: 0x001956B8 File Offset: 0x001946B8
	internal new XlsWorkbook ᜀ()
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
		return this.ᜁ(0).ᜎ();
	}

	// Token: 0x06002D10 RID: 11536 RVA: 0x00195700 File Offset: 0x00194700
	public new spr\u192F ᜁ(spr\u192F A_0)
	{
		int num = 8;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0175:
			num2 = 6;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 20;
				break;
			}
			break;
		}
		for (;;)
		{
			XlsWorkbook xlsWorkbook;
			XlsWorkbook xlsWorkbook2;
			bool flag;
			switch (num2)
			{
			case 0:
				if (base.Count >= xlsWorkbook.MaxXFCount)
				{
					num2 = 15;
					continue;
				}
				this.ᜁ.Add(A_0, A_0);
				num2 = 1;
				continue;
			case 1:
				goto IL_00D3;
			case 2:
			{
				spr\u192F spr_u192F = A_0;
				A_0 = this.ᜁ[A_0];
				num2 = 14;
				continue;
			}
			case 3:
				goto IL_00AC;
			case 4:
				num2 = 16;
				continue;
			case 5:
				goto IL_00D3;
			case 6:
				num2 = 9;
				continue;
			case 7:
			{
				if (this.ᜁ.ContainsKey(A_0))
				{
					num2 = 2;
					continue;
				}
				int count = base.Count;
				num2 = 17;
				continue;
			}
			case 8:
				goto IL_00D3;
			case 9:
				if (A_0.ᜠ() != 0)
				{
					num2 = 10;
					continue;
				}
				goto IL_0125;
			case 10:
				num2 = 11;
				continue;
			case 11:
				if (A_0.ᜠ() < 15)
				{
					num2 = 21;
					continue;
				}
				goto IL_0125;
			case 12:
				xlsWorkbook2 = this.ᜀ();
				goto IL_023C;
			case 13:
				A_0.ᜃ((int)((ushort)base.List.Count));
				base.Add(A_0);
				num2 = 18;
				continue;
			case 14:
				if (this.ᜀ().Version == ExcelVersion.Version97to2003)
				{
					goto IL_0175;
				}
				goto IL_0125;
			case 15:
				goto IL_0266;
			case 16:
				xlsWorkbook2 = A_0.ᜎ();
				goto IL_023C;
			case 17:
			{
				int count;
				if (count <= 0)
				{
					num2 = 4;
					continue;
				}
				num2 = 12;
				continue;
			}
			case 18:
				return A_0;
			case 19:
				if (flag)
				{
					num2 = 13;
					continue;
				}
				return A_0;
			case 21:
			{
				spr\u192F spr_u192F;
				A_0 = spr_u192F;
				num2 = 8;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			flag = true;
			num2 = 7;
			continue;
			IL_00D3:
			num2 = 19;
			continue;
			IL_0125:
			flag = false;
			num2 = 5;
			continue;
			IL_023C:
			xlsWorkbook = xlsWorkbook2;
			num2 = 0;
		}
		IL_00AC:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("堽⼿ぁ⥃❅㱇", num));
		IL_0266:
		throw new ApplicationException(RecordTableEnumerator.b("猽ℿ㩁ⵃ⭅㵇❉汋⁍╏㽑㙓㍕⩗穙㍛㡝䁟ݡᱣብ൧ѩ\u086b୭ᑯ剱ታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37fꊁ\ue183ﺅ\ueb87\uef89\ue98b\uea8d\uf58f\uf691몓", num));
	}

	// Token: 0x06002D11 RID: 11537 RVA: 0x001959B4 File Offset: 0x001949B4
	public new spr\u192F ᜀ(spr\u192F A_0)
	{
		int num = 3;
		int num2 = 4;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00B6;
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					this.ᜁ.Add(A_0, A_0);
					num2 = 3;
					continue;
				case 1:
					if (!this.ᜁ.ContainsKey(A_0))
					{
						num2 = 0;
						continue;
					}
					goto IL_00B6;
				case 2:
					goto IL_0054;
				case 3:
					goto IL_0075;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 1;
				}
				break;
			}
		}
		IL_0054:
		throw new ArgumentNullException(RecordTableEnumerator.b("弸吺似刾\u2040㝂", num));
		IL_0075:
		IL_00B6:
		A_0.ᜃ((int)((ushort)base.List.Count));
		base.Add(A_0);
		return A_0;
	}

	// Token: 0x06002D12 RID: 11538 RVA: 0x00195A94 File Offset: 0x00194A94
	public new int ᜀ(spr\u192F A_0, Dictionary<int, int> A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			int num3;
			int num4;
			spr\u192F spr_u192F;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00BE;
				case 1:
				{
					int count;
					if (count > num3)
					{
						num2 = 3;
						continue;
					}
					goto IL_00D7;
				}
				case 2:
					if (this.ᜁ(num3) == A_0)
					{
						num2 = 8;
						continue;
					}
					goto IL_00D7;
				case 3:
					num2 = 2;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num3;
					default:
						if (false)
						{
						}
						num4 = A_1[num4];
						num2 = 0;
						continue;
					}
					break;
				case 6:
					goto IL_009B;
				case 7:
				{
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num3 = A_0.ᜠ();
					int count = base.Count;
					num2 = 1;
					continue;
				}
				case 8:
					goto IL_0081;
				case 9:
					goto IL_0061;
				case 10:
					if (A_1.ContainsKey(num4))
					{
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					goto IL_0173;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 7;
				continue;
				IL_00D7:
				spr_u192F = A_0.ᜀ(this);
				num4 = spr_u192F.ᜯ();
				num2 = 10;
			}
			IL_0061:
			throw new ArgumentNullException(RecordTableEnumerator.b("帷唹主匽ℿ㙁", num));
			IL_0081:
			return num3;
			IL_009B:
			throw new ArgumentNullException(RecordTableEnumerator.b("倷嬹伻嘽Կ㩁ぃE❇㡉⅋⽍\u244f᭑㩓㉕㵗≙㥛ⵝ", num));
			IL_00BE:
			IL_0173:
			spr_u192F.ᜄ(num4);
			spr_u192F = this.ᜁ(spr_u192F);
			return spr_u192F.ᜠ();
		}
		}
	}

	// Token: 0x06002D13 RID: 11539 RVA: 0x00195C2C File Offset: 0x00194C2C
	public new Dictionary<int, int> ᜀ(IList<spr\u192F> A_0, out Dictionary<int, int> A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			XlsWorkbook xlsWorkbook;
			XlsWorkbook xlsWorkbook2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int count;
					if (count == 0)
					{
						num2 = 3;
						continue;
					}
					spr\u192F spr_u192F = A_0[0];
					xlsWorkbook = spr_u192F.ᜎ();
					xlsWorkbook2 = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				}
				case 1:
				{
					if (A_0 == this)
					{
						num2 = 4;
						continue;
					}
					int count = A_0.Count;
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				case 2:
					goto IL_0121;
				case 3:
					goto IL_007D;
				case 4:
					goto IL_0098;
				case 5:
					goto IL_0055;
				case 7:
					if (xlsWorkbook2 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0128;
				}
				if (A_0 == null)
				{
					num2 = 5;
				}
				else
				{
					A_1 = null;
					num2 = 1;
				}
			}
			IL_0055:
			throw new ArgumentNullException(RecordTableEnumerator.b("\u2040ㅂ㝄\u1f46\u0f48⑊㽌≎ぐ❒♔", num));
			IL_0057:
			return null;
			IL_007D:
			goto IL_0057;
			IL_0098:
			return null;
			IL_0121:
			throw new ArgumentNullException(RecordTableEnumerator.b("Հ♂㙄㍆⁈╊ⱌ㭎㡐㱒㭔睖⹘㑚⽜㑞\u0360\u0c62\u0a64౦䥨ࡪ౬ŮὰᱲŴ坶᭸Ṻ嵼\u197e\uee80\uf682\ueb84\ue386ꞈ", num));
			IL_0128:
			A_1 = xlsWorkbook2.InnerFonts.AddRange(xlsWorkbook.InnerFonts);
			Dictionary<int, int> dictionary = xlsWorkbook2.InnerFormats.ᜀ(xlsWorkbook.InnerFormats);
			return this.ᜀ(A_0, A_1, dictionary);
		}
		}
	}

	// Token: 0x06002D14 RID: 11540 RVA: 0x00195D9C File Offset: 0x00194D9C
	public new Dictionary<int, int> ᜂ(IList<spr\u192F> A_0)
	{
		int num = 5;
		if (A_0 != null)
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
				Dictionary<int, int> dictionary = this.ᜁ(A_0);
				Dictionary<int, int> dictionary2 = this.ᜀ(A_0);
				return this.ᜀ(A_0, dictionary, dictionary2);
			}
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("娺似䴾᥀Ղ⩄㕆⑈⩊㥌㱎", num));
	}

	// Token: 0x06002D15 RID: 11541 RVA: 0x00195E14 File Offset: 0x00194E14
	public new void ᜀ(Dictionary<int, object> A_0, IList<spr\u192F> A_1, int A_2)
	{
		int num = 9;
		int num2 = 1;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
			{
				A_0.Add(A_2, null);
				spr\u192F spr_u192F = this.ᜁ(A_2);
				A_1.Add(spr_u192F);
				num2 = 2;
				continue;
			}
			case 2:
			{
				spr\u192F spr_u192F;
				if (spr_u192F.ᝇ())
				{
					num2 = 6;
					continue;
				}
				return;
			}
			case 3:
				goto IL_00C2;
			case 4:
				goto IL_00EF;
			case 5:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 7;
				continue;
			case 6:
			{
				spr\u192F spr_u192F;
				this.ᜀ(A_0, A_1, spr_u192F.ᜯ());
				num2 = 3;
				continue;
			}
			case 7:
				while (!A_0.ContainsKey(A_2))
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
						num2 = 0;
						goto IL_0013;
					}
				}
				return;
			case 8:
				goto IL_004B;
			}
			if (A_0 == null)
			{
				num2 = 8;
			}
			else
			{
				if (true)
				{
				}
				num2 = 5;
			}
		}
		IL_004B:
		throw new ArgumentNullException(RecordTableEnumerator.b("圾\u2040あⵄፆ♈\u0a4a⥌⭎", num));
		IL_00C2:
		return;
		IL_00EF:
		throw new ArgumentNullException(RecordTableEnumerator.b("帾㍀ㅂᵄņ♈㥊⁌⹎═⁒", num));
	}

	// Token: 0x06002D16 RID: 11542 RVA: 0x00195F54 File Offset: 0x00194F54
	public new spr\u192F ᜀ(int A_0, int A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			spr\u192F spr_u192F3;
			IBorder border;
			IBorder border2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01D4;
				case 1:
				{
					if (A_0 == A_1)
					{
						num2 = 7;
						continue;
					}
					spr\u192F spr_u192F = this.ᜁ(A_0);
					spr\u192F spr_u192F2 = this.ᜁ(A_1);
					spr_u192F3 = (spr\u192F)spr_u192F.\u1758();
					num2 = 8;
					continue;
				}
				case 2:
					goto IL_015C;
				case 3:
					goto IL_01B3;
				case 4:
					num2 = 9;
					continue;
				case 6:
					if (A_0 < 0)
					{
						num2 = 2;
						continue;
					}
					num2 = 13;
					continue;
				case 7:
					goto IL_00DA;
				case 8:
				{
					spr\u192F spr_u192F2;
					if (spr_u192F2.\u1719())
					{
						if (true)
						{
						}
						num2 = 12;
						continue;
					}
					spr\u192F spr_u192F4 = this.ᜁ(spr_u192F2.ᜯ());
					border = spr_u192F4.ᜪ()[BordersLineType.EdgeRight];
					border2 = spr_u192F4.ᜪ()[BordersLineType.EdgeBottom];
					num2 = 3;
					continue;
				}
				case 9:
					if (A_1 < 0)
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				case 10:
					goto IL_011C;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DA;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 12:
				{
					spr\u192F spr_u192F2;
					border = spr_u192F2.ᜪ()[BordersLineType.EdgeRight];
					border2 = spr_u192F2.ᜪ()[BordersLineType.EdgeBottom];
					num2 = 10;
					continue;
				}
				case 13:
					if (A_1 < base.Count)
					{
						num2 = 4;
						continue;
					}
					goto IL_01F9;
				}
				if (A_0 >= base.Count)
				{
					goto IL_00DF;
				}
				num2 = 11;
			}
			IL_00DA:
			return (spr\u192F)this.ᜁ(A_0).\u1758();
			IL_00DF:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("張縷匹主䴽㐿ᩁɃ", num));
			IL_011C:
			goto IL_020D;
			IL_015C:
			goto IL_00DF;
			IL_01B3:
			goto IL_020D;
			IL_01D4:
			IL_01F9:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("張紷吹堻昽ؿ", num));
			IL_020D:
			IBorder border3 = spr_u192F3.ᜪ()[BordersLineType.EdgeRight];
			border3.OColor.ᜀ(border.OColor, true);
			border3.LineStyle = border.LineStyle;
			border3 = spr_u192F3.ᜪ()[BordersLineType.EdgeBottom];
			border3.OColor.ᜀ(border2.OColor, true);
			border3.LineStyle = border2.LineStyle;
			return spr_u192F3;
		}
		}
	}

	// Token: 0x06002D17 RID: 11543 RVA: 0x001961D0 File Offset: 0x001951D0
	public new Dictionary<int, int> ᜀ(int A_0)
	{
		switch (0)
		{
		default:
		{
			Dictionary<int, int> dictionary;
			for (;;)
			{
				int num = base.Count;
				int num2 = 47;
				for (;;)
				{
					int num4;
					int num5;
					int num6;
					int num7;
					int num10;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 == A_0)
						{
							num2 = 43;
							continue;
						}
						goto IL_02C4;
					}
					case 1:
						base.InnerList.RemoveAt(num4);
						num--;
						num4--;
						num2 = 18;
						continue;
					case 2:
						goto IL_051B;
					case 3:
					{
						if (num5 >= num)
						{
							num2 = 39;
							continue;
						}
						spr\u192F spr_u192F = this.ᜁ(num5);
						num2 = 49;
						continue;
					}
					case 4:
						goto IL_03B7;
					case 5:
					{
						if (num6 >= num)
						{
							num2 = 11;
							continue;
						}
						spr\u192F spr_u192F = this.ᜁ(num6);
						num2 = 44;
						continue;
					}
					case 6:
					{
						int count;
						if (num7 >= count)
						{
							num2 = 37;
							continue;
						}
						IList<int> list;
						int num8 = list[num7];
						spr\u192F spr_u192F = this.ᜁ(num8);
						num2 = 8;
						continue;
					}
					case 7:
						goto IL_0255;
					case 8:
					{
						spr\u192F spr_u192F;
						if (spr_u192F != null)
						{
							num2 = 34;
							continue;
						}
						goto IL_03B7;
					}
					case 9:
					{
						spr\u192F spr_u192F;
						if (spr_u192F == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_05D0;
					}
					case 10:
						goto IL_0255;
					case 11:
						num4 = 0;
						num2 = 10;
						continue;
					case 12:
					{
						spr\u192F spr_u192F;
						int num9;
						spr_u192F.ᜄ((int)((ushort)dictionary[num9]));
						num2 = 24;
						continue;
					}
					case 13:
					{
						if (A_0 > num)
						{
							num2 = 23;
							continue;
						}
						SortedList<int, spr\u192F> sortedList = new SortedList<int, spr\u192F>();
						spr\u192F spr_u192F = this.ᜁ(A_0);
						this.ᜁ.Remove(spr_u192F);
						dictionary = new Dictionary<int, int>();
						base.InnerList[A_0] = null;
						dictionary[A_0] = 0;
						num10 = 0;
						num2 = 36;
						continue;
					}
					case 14:
						goto IL_02C4;
					case 15:
					{
						int num12;
						int num11 = num5 - num12;
						dictionary.Add(num5, num11);
						spr\u192F spr_u192F;
						spr_u192F.ᜃ((int)((ushort)num11));
						num2 = 25;
						continue;
					}
					case 16:
						goto IL_027A;
					case 17:
					{
						SortedList<int, spr\u192F> sortedList;
						int count = sortedList.Count;
						IList<int> list = sortedList.Keys;
						num7 = 0;
						num2 = 26;
						continue;
					}
					case 18:
						goto IL_05D0;
					case 19:
						num2 = 52;
						continue;
					case 20:
					{
						if (num4 >= num)
						{
							num2 = 30;
							continue;
						}
						spr\u192F spr_u192F = this.ᜁ(num4);
						num2 = 9;
						continue;
					}
					case 21:
					{
						spr\u192F spr_u192F;
						int num3 = spr_u192F.ᜯ();
						num2 = 0;
						continue;
					}
					case 22:
						goto IL_0167;
					case 23:
						goto IL_02BF;
					case 24:
						goto IL_018C;
					case 25:
						goto IL_020C;
					case 26:
						goto IL_027A;
					case 27:
					{
						spr\u192F spr_u192F;
						spr\u192F spr_u192F2;
						if (this.ᜁ.TryGetValue(spr_u192F, out spr_u192F2))
						{
							num2 = 46;
							continue;
						}
						this.ᜁ.Add(spr_u192F, spr_u192F);
						int num8;
						SortedList<int, spr\u192F> sortedList;
						sortedList[num8] = spr_u192F;
						num2 = 50;
						continue;
					}
					case 28:
						goto IL_0142;
					case 29:
					{
						spr\u192F spr_u192F;
						int num9 = spr_u192F.ᜯ();
						num2 = 40;
						continue;
					}
					case 30:
						return dictionary;
					case 31:
						goto IL_051B;
					case 32:
						num2 = 13;
						continue;
					case 33:
					{
						int count;
						int num13;
						if (num13 >= count)
						{
							num2 = 48;
							continue;
						}
						IList<int> list;
						int num14 = list[num13];
						SortedList<int, spr\u192F> sortedList;
						spr\u192F spr_u192F = sortedList[num14];
						dictionary[num14] = spr_u192F.ᜠ();
						num13++;
						num2 = 2;
						continue;
					}
					case 34:
					{
						spr\u192F spr_u192F;
						spr\u192F spr_u192F2 = this.ᜁ[spr_u192F];
						num2 = 27;
						continue;
					}
					case 35:
					{
						if (num10 >= num)
						{
							num2 = 17;
							continue;
						}
						spr\u192F spr_u192F = this.ᜁ(num10);
						num2 = 42;
						continue;
					}
					case 36:
						goto IL_0167;
					case 37:
					{
						num = base.Count;
						int num12 = 0;
						num5 = 0;
						num2 = 51;
						continue;
					}
					case 38:
						goto IL_020C;
					case 39:
					{
						SortedList<int, spr\u192F> sortedList;
						IList<int> list = sortedList.Keys;
						int num13 = 0;
						num2 = 31;
						continue;
					}
					case 40:
					{
						int num9;
						if (num9 != 4095)
						{
							num2 = 19;
							continue;
						}
						goto IL_018C;
					}
					case 41:
						goto IL_034A;
					case 42:
					{
						spr\u192F spr_u192F;
						if (spr_u192F != null)
						{
							num2 = 21;
							continue;
						}
						goto IL_02C4;
					}
					case 43:
					{
						spr\u192F spr_u192F;
						this.ᜁ.Remove(spr_u192F);
						spr_u192F.ᜄ(0);
						spr_u192F.ᝂ();
						SortedList<int, spr\u192F> sortedList;
						sortedList.Add(num10, null);
						num2 = 14;
						continue;
					}
					case 44:
					{
						spr\u192F spr_u192F;
						if (spr_u192F != null)
						{
							num2 = 29;
							continue;
						}
						goto IL_018C;
					}
					case 45:
						goto IL_034A;
					case 46:
					{
						int num8;
						SortedList<int, spr\u192F> sortedList;
						spr\u192F spr_u192F2;
						sortedList[num8] = spr_u192F2;
						base.InnerList[num8] = null;
						num2 = 4;
						continue;
					}
					case 47:
						if (A_0 >= 0)
						{
							num2 = 32;
							continue;
						}
						goto IL_0519;
					case 48:
						num6 = 0;
						num2 = 41;
						continue;
					case 49:
					{
						spr\u192F spr_u192F;
						if (spr_u192F != null)
						{
							num2 = 15;
							continue;
						}
						int num12;
						num12++;
						goto IL_05BF;
					}
					case 50:
						goto IL_03B7;
					case 51:
						goto IL_0142;
					case 52:
						if (dictionary.ContainsKey(num6))
						{
							num2 = 12;
							continue;
						}
						goto IL_018C;
					}
					break;
					IL_0142:
					num2 = 3;
					continue;
					IL_0167:
					num2 = 35;
					continue;
					IL_018C:
					num6++;
					num2 = 45;
					continue;
					IL_020C:
					num5++;
					num2 = 28;
					continue;
					IL_0255:
					num2 = 20;
					continue;
					IL_027A:
					num2 = 6;
					continue;
					IL_02C4:
					num10++;
					num2 = 22;
					continue;
					IL_034A:
					num2 = 5;
					continue;
					IL_03B7:
					num7++;
					num2 = 16;
					continue;
					IL_051B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_05BF:
						num2 = 38;
						continue;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 33;
						continue;
					}
					IL_05D0:
					num4++;
					num2 = 7;
				}
			}
			return dictionary;
			IL_02BF:
			IL_0519:
			return null;
		}
		}
	}

	// Token: 0x06002D18 RID: 11544 RVA: 0x0019684C File Offset: 0x0019584C
	public virtual object ᜀ(object A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				sprᢖ sprᢖ;
				spr\u192F spr_u192F;
				int num3;
				int count;
				List<spr\u192F> innerList;
				switch (num2)
				{
				case 0:
					return sprᢖ;
				case 1:
					this.ᜁ.Add(spr_u192F, spr_u192F);
					num2 = 2;
					continue;
				case 2:
					goto IL_0066;
				case 3:
					goto IL_00E9;
				case 4:
					goto IL_00E9;
				case 5:
					if (num3 >= count)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return sprᢖ;
					default:
						if (false)
						{
						}
						spr_u192F = innerList[num3];
						num2 = 6;
						continue;
					}
					break;
				case 6:
					if (!this.ᜁ.ContainsKey(spr_u192F))
					{
						num2 = 1;
						continue;
					}
					goto IL_0066;
				case 7:
					if (true)
					{
					}
					break;
				case 8:
					goto IL_0064;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				sprᢖ = (sprᢖ)base.Clone(A_0);
				innerList = sprᢖ.InnerList;
				num3 = 0;
				count = innerList.Count;
				num2 = 4;
				continue;
				IL_0066:
				spr_u192F.ᜃ(num3);
				num3++;
				num2 = 3;
				continue;
				IL_00E9:
				num2 = 5;
			}
			IL_0064:
			throw new ArgumentNullException(RecordTableEnumerator.b("伾\u2040ㅂ⁄⥆㵈", num));
		}
		}
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x001969AC File Offset: 0x001959AC
	public new void ᜂ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			for (;;)
			{
				int num2;
				int count;
				switch (num)
				{
				case 0:
				{
					if (num2 >= count)
					{
						num = 9;
						continue;
					}
					List<spr\u192F> innerList;
					spr\u192F spr_u192F = innerList[num2];
					num = 1;
					continue;
				}
				case 1:
				{
					IL_0171:
					spr\u192F spr_u192F;
					int maxXFCount;
					if (spr_u192F.ᜯ() == maxXFCount)
					{
						num = 7;
						continue;
					}
					goto IL_006B;
				}
				case 2:
					return;
				case 3:
				{
					XlsWorkbook xlsWorkbook = this.ᜁ(0).ᜎ();
					int maxXFCount = xlsWorkbook.MaxXFCount;
					List<spr\u192F> innerList = base.InnerList;
					int count2 = innerList.Count;
					num = 10;
					continue;
				}
				case 4:
				{
					List<spr\u192F> innerList;
					int count2;
					innerList.RemoveRange(A_0 - 1, count2 - A_0);
					num = 11;
					continue;
				}
				case 6:
					if (true)
					{
					}
					goto IL_006B;
				case 7:
				{
					spr\u192F spr_u192F;
					spr_u192F.ᜄ(A_0);
					num = 6;
					continue;
				}
				case 8:
					goto IL_0112;
				case 9:
				{
					XlsWorkbook xlsWorkbook;
					xlsWorkbook.UpdateXFIndexes(A_0);
					num = 2;
					continue;
				}
				case 10:
				{
					int count2;
					if (count2 >= A_0)
					{
						num = 4;
						continue;
					}
					goto IL_018F;
				}
				case 11:
					goto IL_018F;
				case 12:
					goto IL_0112;
				}
				if (base.Count > 0)
				{
					num = 3;
					continue;
				}
				break;
				IL_006B:
				num2++;
				num = 12;
				continue;
				IL_0112:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0171;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				IL_018F:
				num2 = 0;
				count = base.Count;
				num = 8;
			}
			return;
		}
		}
	}

	// Token: 0x06002D1A RID: 11546 RVA: 0x00196B64 File Offset: 0x00195B64
	internal new void ᜀ(int A_0, spr\u192F A_1)
	{
		int num = 18;
		for (;;)
		{
			IL_0009:
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0068;
				case 2:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00A7;
				case 3:
					goto IL_0091;
				}
				if (true)
				{
				}
				if (A_0 >= base.Count)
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
						num2 = 1;
						break;
					}
				}
				else
				{
					num2 = 2;
				}
			}
		}
		IL_0068:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⅇ\u1249\u0a4bݍ㹏㙑ㅓ⹕", num));
		IL_0091:
		throw new ArgumentNullException(RecordTableEnumerator.b("⹇╉㹋⍍ㅏ♑", num));
		IL_00A7:
		spr\u192F spr_u192F = this.ᜁ(A_0);
		this.ᜁ.Remove(spr_u192F);
		base.InnerList[A_0] = A_1;
		this.ᜁ.Add(A_1, A_1);
	}

	// Token: 0x06002D1B RID: 11547 RVA: 0x00196C48 File Offset: 0x00195C48
	private new Dictionary<int, int> ᜀ(IList<spr\u192F> A_0, Dictionary<int, int> A_1, Dictionary<int, int> A_2)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 1:
				{
					if (A_2 == null)
					{
						num2 = 4;
						continue;
					}
					int count = A_0.Count;
					Dictionary<int, int> dictionary = new Dictionary<int, int>(count);
					num3 = 0;
					num2 = 3;
					continue;
				}
				case 2:
					if (A_1 == null)
					{
						num2 = 12;
						continue;
					}
					goto IL_016A;
				case 3:
					if (true)
					{
					}
					goto IL_014C;
				case 4:
					goto IL_0188;
				case 5:
					goto IL_014C;
				case 6:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 9;
						continue;
					}
					spr\u192F spr_u192F = A_0[num3];
					int num4 = spr_u192F.ᜠ();
					num2 = 10;
					continue;
				}
				case 7:
				{
					Dictionary<int, int> dictionary;
					spr\u192F spr_u192F;
					this.ᜀ(spr_u192F, dictionary, A_1, A_2);
					num2 = 11;
					continue;
				}
				case 8:
					goto IL_0069;
				case 9:
				{
					Dictionary<int, int> dictionary;
					return dictionary;
				}
				case 10:
				{
					Dictionary<int, int> dictionary;
					int num4;
					if (dictionary.ContainsKey(num4))
					{
						goto IL_00C9;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_016A;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				}
				case 11:
					goto IL_00C9;
				case 12:
					goto IL_00C4;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 2;
				continue;
				IL_00C9:
				num3++;
				num2 = 5;
				continue;
				IL_014C:
				num2 = 6;
				continue;
				IL_016A:
				num2 = 1;
			}
			IL_0069:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬹主䰽ᠿс⭃㑅╇⭉㡋㵍", num));
			IL_00C4:
			throw new ArgumentNullException(RecordTableEnumerator.b("帹唻崽ؿⵁ⩃㉅Ň⑉⡋⭍⡏㝑❓", num));
			IL_0188:
			throw new ArgumentNullException(RecordTableEnumerator.b("帹唻崽ؿⵁ㙃⭅⥇㹉Ջ⁍㑏㝑ⱓ㍕⭗", num));
		}
		}
	}

	// Token: 0x06002D1C RID: 11548 RVA: 0x00196E08 File Offset: 0x00195E08
	private new void ᜀ(spr\u192F A_0, Dictionary<int, int> A_1, Dictionary<int, int> A_2, Dictionary<int, int> A_3)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			spr\u192F spr_u192F;
			int num5;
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
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0131;
					case 1:
					{
						sprᢖ sprᢖ;
						this.ᜀ(sprᢖ.ᜁ(num3), A_1, A_2, A_3);
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_00B6;
					case 3:
						if (A_0.ᝇ())
						{
							num2 = 5;
							continue;
						}
						goto IL_01EF;
					case 5:
						spr_u192F.ᜄ(num3);
						num2 = 16;
						continue;
					case 6:
						goto IL_01B0;
					case 7:
						if (A_3 != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_027C;
					case 8:
						num4 = A_3[num4];
						spr_u192F.ᜑ().ᜈ((ushort)num4);
						num2 = 6;
						continue;
					case 9:
						num2 = 12;
						continue;
					case 10:
						goto IL_0133;
					case 11:
						if (A_3.ContainsKey(num4))
						{
							num2 = 8;
							continue;
						}
						goto IL_027C;
					case 12:
						if (!A_1.ContainsKey(num3))
						{
							goto IL_01CD;
						}
						goto IL_00B6;
					case 13:
						num2 = 11;
						continue;
					case 14:
					{
						if (A_1 == null)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						sprᢖ sprᢖ = A_0.\u1714();
						num3 = A_0.ᜯ();
						num2 = 15;
						continue;
					}
					case 15:
						if (A_0.ᝇ())
						{
							num2 = 9;
							continue;
						}
						goto IL_0133;
					case 16:
						goto IL_01EF;
					case 17:
						goto IL_0099;
					}
					if (A_0 == null)
					{
						num2 = 17;
						continue;
					}
					num2 = 14;
					continue;
					IL_00B6:
					num3 = A_1[num3];
					num2 = 10;
					continue;
					IL_0133:
					num5 = A_0.ᜠ();
					spr_u192F = A_0.ᜀ(this);
					num4 = (int)A_0.ᜑ().ᜂ();
					int num6 = (int)A_0.ᜑ().\u171D();
					num2 = 3;
					continue;
					IL_01EF:
					spr_u192F.ᜑ().ᜉ((ushort)A_2[num6]);
					num2 = 7;
					continue;
				}
				}
				IL_01CD:
				num2 = 1;
			}
			IL_0099:
			throw new ArgumentNullException(RecordTableEnumerator.b("尹医䰽ⴿ⍁ぃ", num));
			IL_0131:
			throw new ArgumentNullException(RecordTableEnumerator.b("刹崻䴽⠿၁⅃㕅㵇♉㡋", num));
			IL_01B0:
			IL_027C:
			spr_u192F = this.ᜁ(spr_u192F);
			A_1.Add(num5, spr_u192F.ᜠ());
			return;
		}
		}
	}

	// Token: 0x06002D1D RID: 11549 RVA: 0x001970A8 File Offset: 0x001960A8
	private new Dictionary<int, int> ᜁ(IList<spr\u192F> A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 4;
			Dictionary<int, object> dictionary;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					goto IL_007E;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007E;
					default:
						goto IL_00EC;
					}
					break;
				case 2:
				{
					if (num3 >= count)
					{
						num2 = 1;
						continue;
					}
					spr\u192F spr_u192F = A_0[num3];
					dictionary[spr_u192F.\u173B()] = -1;
					num3++;
					num2 = 0;
					continue;
				}
				case 3:
					goto IL_0055;
				case 5:
					goto IL_00AE;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				dictionary = new Dictionary<int, object>();
				num3 = 0;
				count = A_0.Count;
				num2 = 5;
				continue;
				IL_00AE:
				num2 = 2;
				continue;
				IL_007E:
				goto IL_00AE;
			}
			IL_0055:
			throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似朾\u0740ⱂ㝄⩆⡈㽊㹌", num));
			IL_00EC:
			if (false)
			{
			}
			spr\u192F spr_u192F2 = A_0[0];
			XlsWorkbook xlsWorkbook = spr_u192F2.ᜎ();
			XlsWorkbook xlsWorkbook2 = (XlsWorkbook)base.FindParent(typeof(XlsWorkbook));
			XlsFontsCollection innerFonts = xlsWorkbook2.InnerFonts;
			return innerFonts.AddRange(dictionary.Keys, xlsWorkbook.InnerFonts);
		}
		}
	}

	// Token: 0x06002D1E RID: 11550 RVA: 0x001971F0 File Offset: 0x001961F0
	protected virtual void ᜁ()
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
		this.ᜁ.Clear();
	}

	// Token: 0x06002D1F RID: 11551 RVA: 0x00197238 File Offset: 0x00196238
	private new Dictionary<int, int> ᜀ(IList<spr\u192F> A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			Dictionary<int, int> dictionary;
			for (;;)
			{
				int count2;
				switch (num2)
				{
				case 1:
					if (true)
					{
					}
					goto IL_00A5;
				case 2:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 3;
						continue;
					}
					spr\u192F spr_u192F = A_0[num3];
					dictionary[spr_u192F.ᝊ()] = -1;
					num3++;
					num2 = 1;
					continue;
				}
				case 3:
					goto IL_00C1;
				case 4:
					goto IL_00A5;
				case 5:
					goto IL_005F;
				case 6:
					goto IL_00EB;
				case 7:
				{
					if (count2 == 0)
					{
						num2 = 6;
						continue;
					}
					int num3 = 0;
					int count = A_0.Count;
					num2 = 4;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				count2 = A_0.Count;
				dictionary = new Dictionary<int, int>();
				num2 = 7;
				continue;
				IL_00A5:
				num2 = 2;
			}
			IL_005F:
			throw new ArgumentNullException(RecordTableEnumerator.b("ℿぁ㙃ṅ\u0e47╉㹋⍍ㅏ♑❓", num));
			IL_00C1:
			spr\u192F spr_u192F2 = A_0[0];
			XlsWorkbook xlsWorkbook = spr_u192F2.ᜎ();
			XlsWorkbook xlsWorkbook2 = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
			spr\u21FF spr_u21FF = xlsWorkbook2.InnerFormats;
			return spr_u21FF.ᜀ(dictionary, xlsWorkbook.InnerFormats);
			IL_00EB:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00C1;
			default:
				if (false)
				{
				}
				return dictionary;
			}
			break;
		}
		}
	}

	// Token: 0x040014C9 RID: 5321
	private new const int ᜀ = 21;

	// Token: 0x040014CA RID: 5322
	private new Dictionary<spr\u192F, spr\u192F> ᜁ = new Dictionary<spr\u192F, spr\u192F>();
}
