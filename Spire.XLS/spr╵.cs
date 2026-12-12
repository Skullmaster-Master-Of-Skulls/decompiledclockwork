using System;
using System.Collections.Generic;
using Spire.Xls;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020005AE RID: 1454
internal class spr\u2575 : CollectionExtended<sprᨠ>
{
	// Token: 0x060057F5 RID: 22517 RVA: 0x0037CE24 File Offset: 0x0037BE24
	private spr\u2575(spr\u2158 A_0, object A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060057F6 RID: 22518 RVA: 0x0037CE3C File Offset: 0x0037BE3C
	public spr\u2575(spr\u2158 A_0, object A_1, IList<sprἏ> A_2)
	{
		int num = 9;
		base..ctor(A_0, A_1);
		if (A_2 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("䬾⹀⡂⁄⥆㩈", num));
		}
		this.ᜀ(A_2);
	}

	// Token: 0x060057F7 RID: 22519 RVA: 0x0037CE7C File Offset: 0x0037BE7C
	public new CellFormatType ᜂ(double A_0)
	{
		int num = 6;
		sprᨠ sprᨠ = this.ᜀ(A_0);
		if (sprᨠ == null)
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
				throw new FormatException(RecordTableEnumerator.b("稻儽㈿⽁╃㉅桇㥉⥋ⵍ\u244f㭑㭓㡕硗㥙㵛そ\u0e5fൡ\u1063䙥੧ཀྵ䱫\u086dὯݱ\u1a73ት噷", num));
			}
		}
		return sprᨠ.ᜑ();
	}

	// Token: 0x060057F8 RID: 22520 RVA: 0x0037CEE8 File Offset: 0x0037BEE8
	public new CellFormatType ᜀ(string A_0)
	{
		if (!this.ᜀ())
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
				return this.ᜀ(3).ᜑ();
			}
		}
		return CellFormatType.DateTime;
	}

	// Token: 0x060057F9 RID: 22521 RVA: 0x0037CF3C File Offset: 0x0037BF3C
	private new void ᜀ(IList<sprἏ> A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 8;
						continue;
					}
					sprἏ sprἏ = A_0[num3];
					num2 = 13;
					continue;
				}
				case 1:
					goto IL_00B7;
				case 2:
					goto IL_0170;
				case 3:
					goto IL_012D;
				case 5:
					goto IL_00B7;
				case 6:
					if (base[0].ᜌ())
					{
						num2 = 14;
						continue;
					}
					num2 = 10;
					continue;
				case 7:
					if (base.Count > 3)
					{
						num2 = 2;
						continue;
					}
					goto IL_01CF;
				case 8:
				{
					List<sprἏ> list;
					base.InnerList.Add(new sprᨠ((spr\u2158)base.ReservedHandle, this, list));
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				case 9:
					goto IL_009E;
				case 10:
					if (base.Count > 4)
					{
						num2 = 3;
						continue;
					}
					return;
				case 11:
				{
					List<sprἏ> list;
					base.InnerList.Add(new sprᨠ(base.AppImplementation as spr\u2158, this, list));
					list = new List<sprἏ>();
					num2 = 15;
					continue;
				}
				case 12:
					goto IL_0189;
				case 13:
				{
					sprἏ sprἏ;
					if (sprἏ.ᜀ() == TokenType.Section)
					{
						num2 = 11;
						continue;
					}
					List<sprἏ> list;
					list.Add(sprἏ);
					num2 = 12;
					continue;
				}
				case 14:
					num2 = 7;
					continue;
				case 15:
					goto IL_0189;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009E;
				default:
				{
					if (false)
					{
					}
					if (A_0 == null)
					{
						num2 = 9;
						continue;
					}
					List<sprἏ> list = new List<sprἏ>();
					num3 = 0;
					int count = A_0.Count;
					num2 = 1;
					continue;
				}
				}
				IL_00B7:
				num2 = 0;
				continue;
				IL_0189:
				num3++;
				num2 = 5;
			}
			IL_009E:
			throw new ArgumentNullException(RecordTableEnumerator.b("伺刼吾⑀ⵂ㙄", num));
			IL_012D:
			throw new FormatException(RecordTableEnumerator.b("漺䨼倾慀⹂⑄⥆え歊㹌⩎㉐❒㱔㡖㝘⡚絜㙞འ䍢\u0364ࡦ᭨٪౬\u1b6e彰", num));
			IL_0170:
			throw new FormatException(RecordTableEnumerator.b("漺䨼倾慀⹂⑄⥆え歊㹌⩎㉐❒㱔㡖㝘⡚絜㙞འ䍢\u0364ࡦ᭨٪౬\u1b6e彰", num));
			IL_01CF:
			this.ᜇ = true;
			return;
		}
		}
	}

	// Token: 0x060057FA RID: 22522 RVA: 0x0037D1A0 File Offset: 0x0037C1A0
	public new string ᜀ(double A_0, bool A_1)
	{
		int num = 13;
		sprᨠ sprᨠ;
		for (;;)
		{
			sprᨠ = this.ᜀ(A_0);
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
						goto IL_005D;
					default:
						if (false)
						{
						}
						A_0 = -A_0;
						num2 = 7;
						continue;
					}
					break;
				case 1:
					num2 = 8;
					continue;
				case 2:
					if (!this.ᜇ)
					{
						num2 = 6;
						continue;
					}
					goto IL_00C4;
				case 3:
					if (sprᨠ != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_00FC;
				case 4:
					if (A_0 < 0.0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00C4;
				case 5:
					goto IL_005D;
				case 6:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 7:
					goto IL_006B;
				case 8:
					if (base.Count > 1)
					{
						num2 = 0;
						continue;
					}
					goto IL_00C4;
				}
				break;
				IL_005D:
				num2 = 2;
			}
		}
		IL_006B:
		IL_00C4:
		return sprᨠ.ᜀ(A_0, A_1);
		IL_00FC:
		throw new FormatException(RecordTableEnumerator.b("Ղ⩄㕆⑈⩊㥌潎≐㙒㙔⍖じ㑚㍜罞ɠɢ\u0b64०٨Ὢ䵬൮ᑰ卲፴ᡶ౸ᕺ\u197c兾", num));
	}

	// Token: 0x060057FB RID: 22523 RVA: 0x0037D2BC File Offset: 0x0037C2BC
	public new string ᜀ(string A_0, bool A_1)
	{
		sprᨠ sprᨠ = this.ᜁ();
		if (sprᨠ == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003C;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return A_0;
		}
		IL_003C:
		return sprᨠ.ᜀ(A_0, A_1);
	}

	// Token: 0x060057FC RID: 22524 RVA: 0x0037D310 File Offset: 0x0037C310
	private new sprᨠ ᜀ(int A_0)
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
		return base[A_0 % base.Count];
	}

	// Token: 0x060057FD RID: 22525 RVA: 0x0037D35C File Offset: 0x0037C35C
	private new sprᨠ ᜀ(double A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_021E:
				num = 11;
				break;
			default:
				if (false)
				{
				}
				goto IL_0091;
			}
			int num2;
			int count;
			sprᨠ sprᨠ2;
			for (;;)
			{
				IL_0036:
				sprᨠ sprᨠ;
				switch (num)
				{
				case 0:
				{
					if (num2 >= count)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					sprᨠ = base[num2];
					bool flag = sprᨠ.ᜌ();
					num = 12;
					continue;
				}
				case 1:
					num = 20;
					continue;
				case 2:
				{
					bool flag;
					if (flag)
					{
						num = 4;
						continue;
					}
					goto IL_01A6;
				}
				case 3:
					goto IL_00CE;
				case 4:
					num = 16;
					continue;
				case 5:
					if (A_0 > 0.0)
					{
						num = 13;
						continue;
					}
					num = 9;
					continue;
				case 6:
					goto IL_022F;
				case 7:
					sprᨠ2 = this.ᜀ(1);
					num = 18;
					continue;
				case 8:
					if (this.ᜇ)
					{
						num = 19;
						continue;
					}
					num = 5;
					continue;
				case 9:
					if (A_0 < 0.0)
					{
						num = 7;
						continue;
					}
					sprᨠ2 = this.ᜂ();
					num = 14;
					continue;
				case 10:
					num = 2;
					continue;
				case 11:
					goto IL_00CE;
				case 12:
				{
					bool flag;
					if (flag)
					{
						num = 10;
						continue;
					}
					goto IL_022F;
				}
				case 13:
					sprᨠ2 = this.ᜀ(0);
					num = 15;
					continue;
				case 14:
					return sprᨠ2;
				case 15:
					return sprᨠ2;
				case 16:
					if (sprᨠ.ᜁ(A_0))
					{
						num = 6;
						continue;
					}
					goto IL_01A6;
				case 17:
					return sprᨠ2;
				case 18:
					return sprᨠ2;
				case 19:
					goto IL_00B0;
				case 20:
					return sprᨠ2;
				}
				goto IL_0091;
				IL_00CE:
				num = 0;
				continue;
				IL_01A6:
				num2++;
				num = 3;
				continue;
				IL_022F:
				sprᨠ2 = sprᨠ;
				num = 17;
			}
			IL_00B0:
			count = base.Count;
			num2 = 0;
			goto IL_021E;
			IL_0091:
			sprᨠ2 = null;
			num = 8;
			goto IL_0036;
		}
		}
	}

	// Token: 0x060057FE RID: 22526 RVA: 0x0037D5AC File Offset: 0x0037C5AC
	private new sprᨠ ᜂ()
	{
		int num = 5;
		int num2 = 8;
		sprᨠ sprᨠ;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				sprᨠ = base[2];
				num2 = 9;
				continue;
			case 1:
			{
				int num3;
				if (num3 <= 2)
				{
					sprᨠ = base[2];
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
						continue;
					}
				}
				num2 = 0;
				continue;
			}
			case 2:
				goto IL_00C6;
			case 3:
				sprᨠ = base[0];
				num2 = 5;
				continue;
			case 4:
				if (sprᨠ.ᜑ() == CellFormatType.Text)
				{
					num2 = 10;
					continue;
				}
				return sprᨠ;
			case 5:
				return sprᨠ;
			case 6:
			{
				int num3;
				if (num3 < 2)
				{
					num2 = 3;
					continue;
				}
				num2 = 1;
				continue;
			}
			case 7:
				goto IL_0055;
			case 9:
				goto IL_0067;
			case 10:
				sprᨠ = base[0];
				num2 = 2;
				continue;
			}
			if (this.ᜇ)
			{
				num2 = 7;
			}
			else
			{
				int count = base.InnerList.Count;
				int num3 = count - 1;
				sprᨠ = null;
				num2 = 6;
			}
		}
		IL_0055:
		throw new NotSupportedException(RecordTableEnumerator.b("漺唼嘾㉀捂⡄≆㵈⍊≌⭎煐㩒♔睖㝘㑚⥜罞በᙢᕤᝦ٨ᥪᥬ੮ᕰ卲፴ᡶ\u0b78孺፼\u0a7e\uec80\ue182\ue084\uf586ꦈ\ued8a\ue28cﶎﲐ\uf292\ue194\ue496릘\uec9a\uf49c\ueb9e즠莢욤좦잨쾪쒬\udbae\ud8b0\udcb2\udbb4쒶鞸", num));
		IL_0067:
		return sprᨠ;
		IL_00C6:
		if (true)
		{
		}
		return sprᨠ;
	}

	// Token: 0x060057FF RID: 22527 RVA: 0x0037D704 File Offset: 0x0037C704
	private new sprᨠ ᜁ()
	{
		sprᨠ sprᨠ;
		for (;;)
		{
			sprᨠ = null;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2 >= 3)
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
							num = 4;
							continue;
						}
					}
					else
					{
						sprᨠ = base[num2];
					}
					num = 7;
					continue;
				}
				case 1:
					if (!this.ᜇ)
					{
						num = 5;
						continue;
					}
					return sprᨠ;
				case 2:
					sprᨠ = base[0];
					num = 3;
					continue;
				case 3:
					return sprᨠ;
				case 4:
					sprᨠ = base[3];
					num = 6;
					continue;
				case 5:
				{
					if (true)
					{
					}
					int count = base.InnerList.Count;
					int num2 = count - 1;
					num = 0;
					continue;
				}
				case 6:
					return sprᨠ;
				case 7:
					if (sprᨠ.ᜑ() != CellFormatType.Text)
					{
						num = 2;
						continue;
					}
					return sprᨠ;
				}
				break;
			}
		}
		return sprᨠ;
	}

	// Token: 0x06005800 RID: 22528 RVA: 0x0037D804 File Offset: 0x0037C804
	internal new bool ᜁ(double A_0)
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
			if (A_0 >= 0.0)
			{
				return this.ᜀ(A_0).ᜋ();
			}
			break;
		}
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06005801 RID: 22529 RVA: 0x0037D85C File Offset: 0x0037C85C
	private new bool ᜀ()
	{
		if (true)
		{
		}
		bool flag;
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
			IEnumerator<sprᨠ> enumerator = base.GetEnumerator();
			try
			{
				int num = 4;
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
						sprᨠ sprᨠ = enumerator.Current;
						num = 1;
						continue;
					}
					case 1:
					{
						sprᨠ sprᨠ;
						if (sprᨠ.ᜑ() == CellFormatType.DateTime)
						{
							num = 5;
							continue;
						}
						break;
					}
					case 2:
						num = 3;
						continue;
					case 3:
						goto IL_00B7;
					case 5:
						flag = true;
						num = 6;
						continue;
					case 6:
						goto IL_00AD;
					}
					IL_0067:
					num = 0;
					continue;
					goto IL_0067;
				}
				IL_00AD:
				break;
				IL_00B7:
				return false;
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_00F3;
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
				IL_00F3:;
			}
			break;
		}
		}
		return flag;
	}

	// Token: 0x06005802 RID: 22530 RVA: 0x0037D970 File Offset: 0x0037C970
	public virtual object ᜀ(object A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_0042;
				default:
					goto IL_0042;
				}
				IL_0067:
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				spr\u2575 spr_u = new spr\u2575((spr\u2158)base.ReservedHandle, A_0);
				List<sprᨠ> innerList = base.InnerList;
				List<sprᨠ> innerList2 = spr_u.InnerList;
				int num3 = 0;
				int count = base.Count;
				num2 = 4;
				continue;
				goto IL_0067;
				IL_0042:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					return spr_u;
				case 2:
					goto IL_00FB;
				case 3:
				{
					if (num3 >= count)
					{
						num2 = 0;
						continue;
					}
					sprᨠ sprᨠ = innerList[num3];
					sprᨠ = (sprᨠ)sprᨠ.ᜀ(spr_u);
					innerList2.Add(sprᨠ);
					num3++;
					num2 = 2;
					continue;
				}
				case 4:
					goto IL_00FB;
				case 5:
					goto IL_007B;
				}
				goto IL_0067;
				IL_00FB:
				num2 = 3;
			}
			IL_007B:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉁╃㑅ⵇ⑉㡋", num));
		}
		}
	}

	// Token: 0x040029D4 RID: 10708
	private new const string ᜀ = "Two many sections in format.";

	// Token: 0x040029D5 RID: 10709
	private new const int ᜁ = 3;

	// Token: 0x040029D6 RID: 10710
	private new const int ᜂ = 4;

	// Token: 0x040029D7 RID: 10711
	private const int ᜃ = 0;

	// Token: 0x040029D8 RID: 10712
	private const int ᜄ = 1;

	// Token: 0x040029D9 RID: 10713
	private const int ᜅ = 2;

	// Token: 0x040029DA RID: 10714
	private const int ᜆ = 3;

	// Token: 0x040029DB RID: 10715
	private bool ᜇ;
}
