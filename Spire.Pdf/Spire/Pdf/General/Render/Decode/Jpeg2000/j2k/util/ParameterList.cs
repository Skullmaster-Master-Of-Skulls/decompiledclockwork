using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CF1 RID: 3313
	[Serializable]
	public class ParameterList : NameValueCollection
	{
		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06006473 RID: 25715 RVA: 0x0050080C File Offset: 0x004FF80C
		public virtual ParameterList DefaultParameterList
		{
			get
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
				return this.ᜀ;
			}
		}

		// Token: 0x06006474 RID: 25716 RVA: 0x00500850 File Offset: 0x004FF850
		public ParameterList()
		{
		}

		// Token: 0x06006475 RID: 25717 RVA: 0x00500864 File Offset: 0x004FF864
		public ParameterList(ParameterList def)
		{
			this.ᜀ = def;
		}

		// Token: 0x06006476 RID: 25718 RVA: 0x00500880 File Offset: 0x004FF880
		public virtual void parseArgs(string[] argv)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2;
				string text;
				for (;;)
				{
					num2 = -1;
					int num3 = 40;
					for (;;)
					{
						StringBuilder stringBuilder;
						switch (num3)
						{
						case 0:
							goto IL_027D;
						case 1:
							return;
						case 2:
						{
							char c;
							if (c != '+')
							{
								num3 = 3;
								continue;
							}
							goto IL_01D4;
						}
						case 3:
							goto IL_05BB;
						case 4:
							num3 = 2;
							continue;
						case 5:
							num3 = 15;
							continue;
						case 6:
						{
							char c;
							if (c == '+')
							{
								num3 = 42;
								continue;
							}
							goto IL_05D9;
						}
						case 7:
							if (!char.IsDigit(argv[num2][1]))
							{
								num3 = 17;
								continue;
							}
							goto IL_0603;
						case 8:
							if (stringBuilder.Length == 0)
							{
								num3 = 5;
								continue;
							}
							goto IL_015B;
						case 9:
							goto IL_0471;
						case 10:
							goto IL_0327;
						case 11:
						{
							char c = argv[num2][0];
							num3 = 32;
							continue;
						}
						case 12:
							goto IL_027D;
						case 13:
							goto IL_0392;
						case 14:
							goto IL_05D9;
						case 15:
						{
							char c;
							if (c != '+')
							{
								stringBuilder.Append(argv[num2++]);
								num3 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_018A;
							default:
								if (false)
								{
								}
								num3 = 10;
								continue;
							}
							break;
						}
						case 16:
						{
							char c;
							if (c != '-')
							{
								num3 = 38;
								continue;
							}
							goto IL_03C1;
						}
						case 17:
							num3 = 29;
							continue;
						case 18:
						{
							char c2;
							if (c2 != '-')
							{
								num3 = 35;
								continue;
							}
							goto IL_036F;
						}
						case 19:
							if (char.IsDigit(argv[num2][1]))
							{
								num3 = 37;
								continue;
							}
							goto IL_02A3;
						case 20:
							goto IL_03E7;
						case 21:
							goto IL_015B;
						case 22:
							num3 = 51;
							continue;
						case 23:
						{
							char c2;
							if (c2 == '+')
							{
								num3 = 45;
								continue;
							}
							goto IL_0603;
						}
						case 24:
						{
							if (num2 >= argv.Length)
							{
								num3 = 22;
								continue;
							}
							char c2 = argv[num2][0];
							num3 = 18;
							continue;
						}
						case 25:
							return;
						case 26:
							goto IL_015B;
						case 27:
							if (argv[num2].Length > 0)
							{
								num3 = 11;
								continue;
							}
							goto IL_066C;
						case 28:
							if (argv[num2].Length <= 1)
							{
								num3 = 13;
								continue;
							}
							num3 = 7;
							continue;
						case 29:
						{
							char c;
							stringBuilder.Append((c == '-') ? PdfNamedAction.b("ၾ\uef80", num) : PdfNamedAction.b("ၾ\ue780\ue582", num));
							num3 = 48;
							continue;
						}
						case 30:
							if (argv[num2].Length >= 2)
							{
								num3 = 33;
								continue;
							}
							goto IL_02A3;
						case 31:
							goto IL_027D;
						case 32:
						{
							char c;
							if (c != '-')
							{
								num3 = 4;
								continue;
							}
							goto IL_01D4;
						}
						case 33:
							num3 = 19;
							continue;
						case 34:
							if (num2 >= argv.Length)
							{
								num3 = 25;
								continue;
							}
							num3 = 27;
							continue;
						case 35:
							num3 = 23;
							continue;
						case 36:
							goto IL_04C3;
						case 37:
							goto IL_06C1;
						case 38:
							num3 = 6;
							continue;
						case 39:
							if (argv[num2].Length <= 1)
							{
								num3 = 20;
								continue;
							}
							num3 = 44;
							continue;
						case 40:
							goto IL_066C;
						case 41:
							if (num2 >= argv.Length)
							{
								num3 = 26;
								continue;
							}
							num3 = 46;
							continue;
						case 42:
							goto IL_03C1;
						case 43:
							goto IL_018A;
						case 44:
							if (char.IsDigit(argv[num2][1]))
							{
								num3 = 14;
								continue;
							}
							goto IL_015B;
						case 45:
							goto IL_036F;
						case 46:
						{
							if (argv[num2].Length == 0)
							{
								num3 = 50;
								continue;
							}
							char c = argv[num2][0];
							num3 = 16;
							continue;
						}
						case 47:
						{
							if (argv[num2].Length <= 1)
							{
								num3 = 9;
								continue;
							}
							char c = argv[num2][0];
							text = argv[num2++];
							stringBuilder.Length = 0;
							num3 = 24;
							continue;
						}
						case 48:
							goto IL_0603;
						case 49:
							if (num2 >= argv.Length)
							{
								num3 = 1;
								continue;
							}
							num3 = 47;
							continue;
						case 50:
							num2++;
							num3 = 12;
							continue;
						case 51:
						{
							char c;
							stringBuilder.Append((c == '-') ? PdfNamedAction.b("ၾ\uef80", num) : PdfNamedAction.b("ၾ\ue780\ue582", num));
							num3 = 21;
							continue;
						}
						}
						break;
						IL_015B:
						object obj = base[text.Substring(1)];
						base[text.Substring(1)] = stringBuilder.ToString();
						num3 = 43;
						continue;
						IL_01D4:
						num3 = 30;
						continue;
						IL_027D:
						num3 = 41;
						continue;
						IL_02A3:
						if (true)
						{
						}
						stringBuilder = new StringBuilder();
						num3 = 36;
						continue;
						IL_036F:
						num3 = 28;
						continue;
						IL_03C1:
						num3 = 39;
						continue;
						IL_04C3:
						num3 = 49;
						continue;
						IL_018A:
						goto IL_04C3;
						IL_05D9:
						stringBuilder.Append(' ');
						stringBuilder.Append(argv[num2++]);
						num3 = 31;
						continue;
						IL_0603:
						num3 = 8;
						continue;
						IL_066C:
						num2++;
						num3 = 34;
					}
				}
				IL_0327:
				throw new StringFormatException(PdfNamedAction.b("㵾\uee80\uec82\ue984\ue286\ue888\ue58a권\ue08e\ue190\ue792ﲔ\uf896\uf798뮚뾜", num) + text + PdfNamedAction.b("嵾ꆀ\ueb82\ue484\uf486ꦈ\uea8a권年\uf090ﾒ\ue094\uf296", num));
				IL_0392:
				throw new StringFormatException(PdfNamedAction.b("ま\uf180\uf782\uec84\ue886\ue788ꮊ\ue28cﶎ놐\uf292\ue794\uf096\uec98\uf69a\uf89c\uf19e햠莢螤", num) + argv[num2] + PdfNamedAction.b("嵾ꆀ\uf782\uea84\ue886ꦈ\uf88a\ue58c\ue08e\ue390\ue792", num));
				IL_03E7:
				throw new StringFormatException(PdfNamedAction.b("ま\uf180\uf782\uec84\ue886\ue788ꮊ\ue28cﶎ놐\uf292\ue794\uf096\uec98\uf69a\uf89c\uf19e햠莢螤", num) + argv[num2] + PdfNamedAction.b("嵾ꆀ\uf782\uea84\ue886ꦈ\uf88a\ue58c\ue08e\ue390\ue792", num));
				IL_0471:
				throw new StringFormatException(PdfNamedAction.b("ま\uf180\uf782\uec84\ue886\ue788ꮊ꾌", num) + argv[num2] + PdfNamedAction.b("嵾ꆀ\uea82\uf684Ꞇﶈ\ue48a\ue28c꾎\ue290ﮒ杖\ue596\ued98떚", num));
				IL_05BB:
				throw new StringFormatException(PdfNamedAction.b("㹾\uf380\ue482\uf084\uea86\uec88\ue58a歷꾎\ufd90朗\ue694\ue396릘ﾚ\uf29c爵튠莢쮤좦\udda8讪\udeac\udbae킰솲솴鞶캸튺즼ힾ\ue1c0ꋂꯄ\ue7c6ꛈ믊만ꛎ뻐뷒\uefd4\uf7d6", num) + argv[num2]);
				IL_06C1:
				throw new StringFormatException(PdfNamedAction.b("ㅾ\uf480\uee82\ue084\uf586\ue088\ue88a권\ue08e\ue190\ue792ﲔ\uf896\uf798뮚\uf39cﺞ철욢龤螦", num) + argv[num2]);
			}
			}
		}

		// Token: 0x06006477 RID: 25719 RVA: 0x00500F80 File Offset: 0x004FFF80
		public virtual string getParameter(string pname)
		{
			string text;
			for (;;)
			{
				text = base[pname];
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return text;
				default:
				{
					if (false)
					{
					}
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							if (this.ᜀ != null)
							{
								num = 2;
								continue;
							}
							return text;
						case 1:
							num = 0;
							continue;
						case 2:
							text = this.ᜀ.Get(pname);
							num = 4;
							continue;
						case 3:
							if (text == null)
							{
								num = 1;
								continue;
							}
							return text;
						case 4:
							return text;
						}
						break;
					}
					break;
				}
				}
			}
			return text;
		}

		// Token: 0x06006478 RID: 25720 RVA: 0x0050102C File Offset: 0x0050002C
		public virtual bool getBooleanParameter(string pname)
		{
			int num = 1;
			string parameter;
			for (;;)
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
					parameter = this.getParameter(pname);
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return false;
						case 1:
							if (parameter.Equals(PdfNamedAction.b("ၾ\ue780\ue582", num)))
							{
								num2 = 0;
								continue;
							}
							goto IL_00E8;
						case 2:
							return true;
						case 3:
							goto IL_0060;
						case 4:
							if (true)
							{
							}
							if (parameter.Equals(PdfNamedAction.b("ၾ\uef80", num)))
							{
								num2 = 2;
								continue;
							}
							num2 = 1;
							continue;
						case 5:
							if (parameter == null)
							{
								num2 = 3;
								continue;
							}
							num2 = 4;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
			IL_0060:
			throw new ArgumentException(PdfNamedAction.b("ㅾ\uee80ꎂ\uf584\ue686ﮈ\uea8a\ue08c\uea8e\ue590\uf692\ue794랖\uee98\uf29a\ue99c\uf79e膠춢쒤쪦첨讪", num) + pname);
			IL_00E8:
			throw new StringFormatException(PdfNamedAction.b("⽾\ue080\uf182\ue484\uea86\uec88ﾊ\ue88cﶎ놐높", num) + pname + PdfNamedAction.b("嵾ꆀ\uea82\uf684Ꞇ\ue788\ue48a歷꾎\uf390ﲒ杖ﮖﲘ漢\uf39cꖞ膠", num) + parameter);
		}

		// Token: 0x06006479 RID: 25721 RVA: 0x0050114C File Offset: 0x0050014C
		public virtual int getIntParameter(string pname)
		{
			int num = 19;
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
				string parameter = this.getParameter(pname);
				if (parameter != null)
				{
					try
					{
						return int.Parse(parameter);
					}
					catch (FormatException ex)
					{
						throw new FormatException(PdfNamedAction.b("손\uf292\ue794\uf696\uf498ﺚ\ue99c爵펠莢螤", num) + pname + PdfNamedAction.b("뎐뎒ﲔ\ue496릘\uf59a\uf29c\ueb9e膠쪢쮤펦첨첪좬\uddae记鎲", num) + ex.Message);
					}
					break;
				}
				break;
			}
			}
			if (true)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("\udf90ﲒ떔\ue796\uf898\ue99aﲜ\uf29e쒠힢삤햦覨\udcaa쒬\udbae\ud9b0鎲\udbb4횶풸\udeba鶼", num) + pname);
		}

		// Token: 0x0600647A RID: 25722 RVA: 0x00501200 File Offset: 0x00500200
		public virtual float getFloatParameter(string pname)
		{
			int num = 1;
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
				string parameter = this.getParameter(pname);
				if (parameter != null)
				{
					try
					{
						return float.Parse(parameter);
					}
					catch (FormatException ex)
					{
						throw new FormatException(PdfNamedAction.b("⽾\ue080\uf182\ue484\uea86\uec88ﾊ\ue88cﶎ놐높", num) + pname + PdfNamedAction.b("嵾ꆀ\uea82\uf684Ꞇ\ue788\ue48a歷꾎\uf790ﾒ杖\uf696\ued98\uf29a\uf39c\uf89e負펢쪤캦잨\udfaa鞬辮", num) + ex.Message);
					}
					break;
				}
				break;
			}
			}
			throw new ArgumentException(PdfNamedAction.b("ㅾ\uee80ꎂ\uf584\ue686ﮈ\uea8a\ue08c\uea8e\ue590\uf692\ue794랖\uee98\uf29a\ue99c\uf79e膠춢쒤쪦첨讪", num) + pname);
		}

		// Token: 0x0600647B RID: 25723 RVA: 0x005012B8 File Offset: 0x005002B8
		public virtual void checkList(char prfx, string[] plist)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IEnumerator enumerator = this.Keys.GetEnumerator();
					int num2 = 2;
					for (;;)
					{
						bool flag;
						switch (num2)
						{
						case 0:
							goto IL_0156;
						case 1:
							if (text.Length > 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_0173;
						case 2:
							goto IL_0173;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00BF;
							default:
							{
								if (false)
								{
								}
								int num3;
								if (num3 < 0)
								{
									num2 = 4;
									continue;
								}
								num2 = 5;
								continue;
							}
							}
							break;
						case 4:
							goto IL_0156;
						case 5:
						{
							int num3;
							if (text.Equals(plist[num3]))
							{
								num2 = 16;
								continue;
							}
							num3--;
							num2 = 9;
							continue;
						}
						case 6:
						{
							int num3 = plist.Length - 1;
							num2 = 7;
							continue;
						}
						case 7:
							goto IL_0082;
						case 8:
							return;
						case 9:
							goto IL_0082;
						case 10:
							goto IL_0171;
						case 11:
							num2 = 13;
							continue;
						case 12:
							if (!flag)
							{
								num2 = 10;
								continue;
							}
							goto IL_0173;
						case 13:
							if (text[0] == prfx)
							{
								num2 = 17;
								continue;
							}
							goto IL_0173;
						case 14:
							if (plist != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0156;
						case 15:
							if (!enumerator.MoveNext())
							{
								num2 = 8;
								continue;
							}
							text = (string)enumerator.Current;
							num2 = 1;
							continue;
						case 16:
							goto IL_00BF;
						case 17:
							flag = false;
							num2 = 14;
							continue;
						}
						break;
						IL_0082:
						num2 = 3;
						continue;
						IL_00BF:
						flag = true;
						num2 = 0;
						continue;
						IL_0156:
						num2 = 12;
						continue;
						IL_0173:
						if (true)
						{
						}
						num2 = 15;
					}
				}
				IL_0171:
				throw new ArgumentException(PdfNamedAction.b("삎\ue190\ue792ﲔ\uf896\uf798뮚몜", num) + text + PdfNamedAction.b("ꢎ놐朗\ue694랖\uf798\uf49a\ue99c뾞삠莢펤욦얨슪즬辮\udeb0\uddb2킴馶", num));
			}
			}
		}

		// Token: 0x0600647C RID: 25724 RVA: 0x005014E0 File Offset: 0x005004E0
		public virtual void checkList(char[] prfxs, string[] plist)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				string text2;
				for (;;)
				{
					IEnumerator enumerator = this.Keys.GetEnumerator();
					string text = new string(prfxs);
					int num2 = 9;
					for (;;)
					{
						bool flag;
						switch (num2)
						{
						case 0:
							goto IL_0188;
						case 1:
							if (!enumerator.MoveNext())
							{
								num2 = 3;
								continue;
							}
							text2 = (string)enumerator.Current;
							num2 = 2;
							continue;
						case 2:
							if (text2.Length > 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_018A;
						case 3:
							return;
						case 4:
						{
							int num3;
							if (text2.Equals(plist[num3]))
							{
								num2 = 7;
								continue;
							}
							num3--;
							num2 = 8;
							continue;
						}
						case 5:
							num2 = 17;
							continue;
						case 6:
							flag = false;
							num2 = 14;
							continue;
						case 7:
							goto IL_00CE;
						case 8:
							goto IL_0089;
						case 9:
							goto IL_018A;
						case 10:
						{
							int num3 = plist.Length - 1;
							num2 = 12;
							continue;
						}
						case 11:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CE;
							default:
							{
								if (false)
								{
								}
								int num3;
								if (num3 < 0)
								{
									num2 = 15;
									continue;
								}
								num2 = 4;
								continue;
							}
							}
							break;
						case 12:
							goto IL_0089;
						case 13:
							goto IL_016C;
						case 14:
							if (plist != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_016C;
						case 15:
							if (true)
							{
							}
							goto IL_016C;
						case 16:
							if (!flag)
							{
								num2 = 0;
								continue;
							}
							goto IL_018A;
						case 17:
							if (text.IndexOf(text2[0]) == -1)
							{
								num2 = 6;
								continue;
							}
							goto IL_018A;
						}
						break;
						IL_0089:
						num2 = 11;
						continue;
						IL_00CE:
						flag = true;
						num2 = 13;
						continue;
						IL_016C:
						num2 = 16;
						continue;
						IL_018A:
						num2 = 1;
					}
				}
				IL_0188:
				throw new ArgumentException(PdfNamedAction.b("잇憎\uf88b\ue78dﾏﲑ뒓놕", num) + text2 + PdfNamedAction.b("꾇ꪉ\ue58bﶍ낏ﲑﮓ\ue295뢗ﮙ벛\ue89d솟캡춣슥袧얩슫쮭麯", num));
			}
			}
		}

		// Token: 0x0600647D RID: 25725 RVA: 0x0050171C File Offset: 0x0050071C
		public static string[] toNameArray(string[][] pinfo)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0033;
				case 2:
					goto IL_0082;
				case 3:
					goto IL_0049;
				case 4:
				{
					int num2;
					if (num2 < 0)
					{
						num = 5;
						continue;
					}
					string[] array;
					array[num2] = pinfo[num2][0];
					num2--;
					num = 3;
					continue;
				}
				case 5:
				{
					string[] array;
					return array;
				}
				}
				if (pinfo == null)
				{
					num = 1;
					continue;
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
					string[] array = new string[pinfo.Length];
					int num2 = pinfo.Length - 1;
					num = 2;
					continue;
				}
				}
				IL_0082:
				if (true)
				{
				}
				num = 4;
				continue;
				IL_0049:
				goto IL_0082;
			}
			IL_0033:
			return null;
		}

		// Token: 0x04004AC0 RID: 19136
		private bool \u2460\u008A\u008C\u0093;

		// Token: 0x04004AC1 RID: 19137
		private ParameterList ᜀ;
	}
}
