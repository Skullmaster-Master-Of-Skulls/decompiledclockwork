using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200024A RID: 586
internal class spr\u236F
{
	// Token: 0x06002357 RID: 9047 RVA: 0x00147544 File Offset: 0x00146544
	public spr\u236F(XlsWorkbook A_0)
	{
		int num = 4;
		this.ᜆ = new List<Ptg>();
		this.ᜇ = new Stack<sprᯡ>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("堹医儽⬿", num));
		}
		this.ᜈ = A_0;
		this.ᜅ = new spr\u2291(A_0);
	}

	// Token: 0x06002358 RID: 9048 RVA: 0x001475A4 File Offset: 0x001465A4
	public void ᜀ(char A_0, char A_1)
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
		this.ᜅ.ᜁ(A_0);
	}

	// Token: 0x06002359 RID: 9049 RVA: 0x001475EC File Offset: 0x001465EC
	internal void ᜁ(string A_0, Dictionary<Type, sprᨳ> A_1, int A_2, ParseFormulaOptions A_3, ParseParameters A_4)
	{
		int num = 14;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_004C;
			case 2:
			{
				if (A_0.Length == 0)
				{
					num2 = 4;
					continue;
				}
				CultureInfo cultureInfo = null;
				num2 = 8;
				continue;
			}
			case 3:
				goto IL_010B;
			case 4:
				goto IL_00DE;
			case 5:
				goto IL_0186;
			case 6:
				goto IL_010B;
			case 7:
				if (this.ᜇ.Count <= 0)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 8:
			{
				CultureInfo cultureInfo;
				if ((cultureInfo = this.ᜈ.AppImplementation.ᜟ()) != null)
				{
					num2 = 9;
					continue;
				}
				this.ᜅ.ᜀ(Thread.CurrentThread.CurrentCulture.NumberFormat);
				num2 = 6;
				continue;
			}
			case 9:
			{
				CultureInfo cultureInfo;
				this.ᜅ.ᜀ(cultureInfo.NumberFormat);
				if (true)
				{
				}
				num2 = 3;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			A_0 = A_0.TrimEnd(new char[] { ' ' });
			num2 = 2;
			continue;
			IL_010B:
			this.ᜆ.Clear();
			this.ᜇ.Clear();
			this.ᜅ.ᜁ(A_0);
			this.ᜅ.ᜋ();
			this.ᜀ(Priority.None, A_1, A_2, A_3, A_4);
			num2 = 7;
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅㩇❉㥋≍ㅏ", num));
		IL_00DE:
		throw new ArgumentException(RecordTableEnumerator.b("≃⥅㩇❉㥋≍ㅏ牑祓癕⭗⹙⹛㝝\u0e5fա䑣ե१ѩɫŭѯ剱ᙳ፵塷όᅻ\u0e7d\uf47fﮁꪃ", num));
		IL_0186:
		throw new NotSupportedException(RecordTableEnumerator.b("ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗⥙ⱛ㽝\u035fݡᝣ䡥", num));
	}

	// Token: 0x0600235A RID: 9050 RVA: 0x001477CC File Offset: 0x001467CC
	private Ptg ᜀ(Priority A_0, Dictionary<Type, sprᨳ> A_1, int A_2, ParseFormulaOptions A_3, ParseParameters A_4)
	{
		int num = 15;
		Ptg ptg;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
				for (;;)
				{
					ptg = this.ᜀ(A_0, A_1, A_2, ref A_3, A_4);
					this.ᜆ.Add(ptg);
					sprᯡ sprᯡ = null;
					int num2 = 18;
					for (;;)
					{
						FormulaToken formulaToken;
						FormulaToken formulaToken2;
						switch (num2)
						{
						case 0:
							goto IL_06A3;
						case 1:
							if (true)
							{
							}
							if (formulaToken != FormulaToken.Space)
							{
								num2 = 3;
								continue;
							}
							sprᯡ = this.ᜂ(A_1, A_2, A_3, A_4);
							num2 = 11;
							continue;
						case 2:
							num2 = 32;
							continue;
						case 3:
							num2 = 8;
							continue;
						case 4:
							goto IL_06A3;
						case 5:
							this.ᜇ.Push(sprᯡ);
							sprᯡ = null;
							num2 = 7;
							continue;
						case 6:
							if ((A_3 & (ParseFormulaOptions.ParseOperand | ParseFormulaOptions.ParseComplexOperand)) == ParseFormulaOptions.None)
							{
								num2 = 34;
								continue;
							}
							return ptg;
						case 7:
							return ptg;
						case 8:
							goto IL_0214;
						case 9:
							if (A_0 >= Priority.CellRange)
							{
								num2 = 39;
								continue;
							}
							this.ᜀ(ref A_3);
							this.ᜅ.ᜋ();
							this.ᜀ(Priority.CellRange, A_1, A_2, A_3, A_4);
							ptg = this.ᜀ(FormulaToken.tCellRange, ref sprᯡ);
							num2 = 44;
							continue;
						case 10:
							return ptg;
						case 11:
							goto IL_04AD;
						case 12:
							if (sprᯡ != null)
							{
								num2 = 5;
								continue;
							}
							return ptg;
						case 13:
							return ptg;
						case 14:
							this.ᜅ.ᜀ(RecordTableEnumerator.b("\u0b44⡆楈\u0e4a㕌㽎⍐㙒♔\u2456じ㑚㍜罞ݠ\u0c62\u1064०൨", num));
							num2 = 16;
							continue;
						case 15:
							return ptg;
						case 16:
							goto IL_04AD;
						case 17:
							this.ᜇ.Push(sprᯡ);
							sprᯡ = null;
							num2 = 10;
							continue;
						case 18:
							if (ptg == null)
							{
								num2 = 14;
								continue;
							}
							goto IL_04AD;
						case 19:
							goto IL_06A3;
						case 20:
							switch (formulaToken)
							{
							case FormulaToken.tAdd:
								num2 = 21;
								continue;
							case FormulaToken.tSub:
								num2 = 23;
								continue;
							case FormulaToken.tMul:
							case FormulaToken.tDiv:
								num2 = 26;
								continue;
							case FormulaToken.tPower:
								num2 = 27;
								continue;
							case FormulaToken.tConcat:
								num2 = 35;
								continue;
							case FormulaToken.tLessThan:
							case FormulaToken.tLessEqual:
							case FormulaToken.tEqual:
							case FormulaToken.tGreaterEqual:
							case FormulaToken.tGreater:
							case FormulaToken.tNotEqual:
								num2 = 29;
								continue;
							case FormulaToken.tCellRangeIntersection:
							case FormulaToken.tCellRangeList:
							case FormulaToken.tUnaryPlus:
							case FormulaToken.tUnaryMinus:
								goto IL_0214;
							case FormulaToken.tCellRange:
								num2 = 9;
								continue;
							case FormulaToken.tPercent:
								this.ᜅ.ᜋ();
								ptg = new spr\u23FA(RecordTableEnumerator.b("恄", num));
								this.ᜆ.Add(ptg);
								num2 = 37;
								continue;
							default:
								num2 = 2;
								continue;
							}
							break;
						case 21:
							if (A_0 >= Priority.PlusMinus)
							{
								num2 = 31;
								continue;
							}
							this.ᜅ.ᜋ();
							this.ᜀ(Priority.PlusMinus, A_1, A_2, A_3, A_4);
							ptg = this.ᜀ(formulaToken2, ref sprᯡ);
							num2 = 4;
							continue;
						case 22:
							goto IL_04AD;
						case 23:
							if (A_0 >= Priority.PlusMinus)
							{
								num2 = 42;
								continue;
							}
							this.ᜅ.ᜋ();
							this.ᜀ(Priority.PlusMinus, A_1, A_2, A_3, A_4);
							ptg = this.ᜀ(formulaToken2, ref sprᯡ);
							num2 = 0;
							continue;
						case 24:
							if (sprᯡ != null)
							{
								num2 = 45;
								continue;
							}
							return ptg;
						case 25:
							goto IL_06A3;
						case 26:
							if (A_0 >= Priority.MulDiv)
							{
								num2 = 40;
								continue;
							}
							this.ᜀ(ref A_3);
							this.ᜅ.ᜋ();
							this.ᜀ(Priority.MulDiv, A_1, A_2, A_3, A_4);
							ptg = this.ᜀ(formulaToken2, ref sprᯡ);
							num2 = 30;
							continue;
						case 27:
							if (A_0 >= Priority.Power)
							{
								num2 = 46;
								continue;
							}
							this.ᜅ.ᜋ();
							this.ᜀ(Priority.Power, A_1, A_2, A_3, A_4);
							ptg = this.ᜀ(FormulaToken.tPower, ref sprᯡ);
							num2 = 36;
							continue;
						case 28:
							goto IL_06A3;
						case 29:
							if (A_0 >= Priority.Equality)
							{
								num2 = 15;
								continue;
							}
							formulaToken2 = this.ᜅ.ᜆ;
							this.ᜅ.ᜋ();
							this.ᜀ(Priority.Equality, A_1, A_2, A_3, A_4);
							ptg = this.ᜀ(formulaToken2, ref sprᯡ);
							num2 = 19;
							continue;
						case 30:
							goto IL_06A3;
						case 31:
							num2 = 41;
							continue;
						case 32:
							switch (formulaToken)
							{
							case FormulaToken.EndOfFormula:
								return ptg;
							case FormulaToken.CloseParenthesis:
								num2 = 24;
								continue;
							case FormulaToken.Comma:
								num2 = 6;
								continue;
							default:
								num2 = 38;
								continue;
							}
							break;
						case 33:
							goto IL_0363;
						case 34:
							this.ᜅ.ᜋ();
							this.ᜀ(Priority.None, A_1, A_2, A_3, A_4);
							ptg = new spr\u1A9E(this.ᜅ.ᜏ().ToString());
							this.ᜆ.Add(ptg);
							num2 = 25;
							continue;
						case 35:
							if (A_0 >= Priority.Concat)
							{
								num2 = 13;
								continue;
							}
							this.ᜅ.ᜋ();
							this.ᜀ(Priority.Concat, A_1, A_2, A_3, A_4);
							ptg = this.ᜀ(FormulaToken.tConcat, ref sprᯡ);
							num2 = 43;
							continue;
						case 36:
							goto IL_06A3;
						case 37:
							goto IL_06A3;
						case 38:
							num2 = 1;
							continue;
						case 39:
							return ptg;
						case 40:
							return ptg;
						case 41:
							if (sprᯡ != null)
							{
								num2 = 17;
								continue;
							}
							return ptg;
						case 42:
							num2 = 12;
							continue;
						case 43:
							goto IL_06A3;
						case 44:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								goto IL_06A3;
							}
							break;
						case 45:
							this.ᜇ.Push(sprᯡ);
							sprᯡ = null;
							num2 = 33;
							continue;
						case 46:
							return ptg;
						}
						break;
						IL_0214:
						this.ᜅ.ᜀ(RecordTableEnumerator.b("၄⥆ⱈ㍊㵌⩎㉐❒ご㍖祘⽚㉜㑞Ѡ\u0d62䭤", num));
						num2 = 28;
						continue;
						IL_04AD:
						formulaToken2 = this.ᜅ.ᜆ;
						formulaToken = formulaToken2;
						num2 = 20;
						continue;
						IL_06A3:
						sprᯡ = null;
						num2 = 22;
					}
				}
				break;
			}
		}
		return ptg;
		IL_0363:
		return ptg;
	}

	// Token: 0x0600235B RID: 9051 RVA: 0x00147E90 File Offset: 0x00146E90
	private Ptg ᜀ(FormulaToken A_0, ref sprᯡ A_1)
	{
		for (;;)
		{
			IL_0000:
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜆ.Add(this.ᜇ.Pop());
					num = 4;
					continue;
				case 1:
					if (true)
					{
					}
					this.ᜆ.Add(A_1);
					A_1 = null;
					num = 2;
					continue;
				case 2:
					goto IL_00C2;
				case 4:
					goto IL_0070;
				case 5:
					if (this.ᜇ.Count > 0)
					{
						num = 0;
						continue;
					}
					goto IL_00C4;
				}
				if (A_1 != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
				}
				else
				{
					num = 5;
				}
			}
		}
		IL_0070:
		IL_00C2:
		IL_00C4:
		Ptg ptg = FormulaUtil.ᜀ(A_0);
		this.ᜆ.Add(ptg);
		return ptg;
	}

	// Token: 0x0600235C RID: 9052 RVA: 0x00147F78 File Offset: 0x00146F78
	private sprᯡ ᜂ(Dictionary<Type, sprᨳ> A_0, int A_1, ParseFormulaOptions A_2, ParseParameters A_3)
	{
		switch (0)
		{
		default:
		{
			sprᯡ sprᯡ;
			for (;;)
			{
				for (;;)
				{
					string text = this.ᜅ.ᜎ();
					int length = text.Length;
					int num = 0;
					Ptg ptg = null;
					bool flag = true;
					FormulaToken formulaToken = this.ᜅ.ᜇ;
					int num2 = 1;
					for (;;)
					{
						FormulaToken formulaToken2;
						switch (num2)
						{
						case 0:
							goto IL_00A5;
						case 1:
							if (formulaToken != FormulaToken.CloseParenthesis)
							{
								num2 = 8;
								continue;
							}
							goto IL_00EC;
						case 2:
							goto IL_00A5;
						case 3:
							if (ptg != null)
							{
								num2 = 13;
								continue;
							}
							return sprᯡ;
						case 4:
							if (flag)
							{
								num2 = 5;
								continue;
							}
							goto IL_00A5;
						case 5:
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
								this.ᜅ.ᜋ();
								num2 = 0;
								continue;
							}
							break;
						case 6:
							num2 = 11;
							continue;
						case 7:
							if (formulaToken == FormulaToken.Identifier)
							{
								num2 = 12;
								continue;
							}
							goto IL_00C9;
						case 8:
							num2 = 7;
							continue;
						case 9:
							return sprᯡ;
						case 10:
							if (num > 0)
							{
								num2 = 14;
								continue;
							}
							return sprᯡ;
						case 11:
							if (formulaToken2 == FormulaToken.tParentheses)
							{
								num2 = 15;
								continue;
							}
							goto IL_00C9;
						case 12:
							goto IL_00EC;
						case 13:
							this.ᜆ.Insert(this.ᜆ.Count - 1, sprᯡ);
							sprᯡ = null;
							num2 = 9;
							continue;
						case 14:
							sprᯡ = this.ᜀ(num);
							num2 = 3;
							continue;
						case 15:
							goto IL_01ED;
						case 16:
							if (formulaToken2 != FormulaToken.Identifier)
							{
								num2 = 6;
								continue;
							}
							goto IL_01ED;
						}
						break;
						IL_00A5:
						sprᯡ = null;
						num2 = 10;
						continue;
						IL_00C9:
						num = length;
						num2 = 4;
						continue;
						IL_00EC:
						this.ᜅ.ᜋ();
						flag = false;
						formulaToken2 = this.ᜅ.ᜆ;
						num2 = 16;
						continue;
						IL_01ED:
						num = length - 1;
						this.ᜀ(Priority.None, A_0, A_1, A_2, A_3);
						ptg = FormulaUtil.ᜀ(FormulaToken.tCellRangeIntersection);
						this.ᜆ.Add(ptg);
						num2 = 2;
					}
				}
			}
			return sprᯡ;
		}
		}
	}

	// Token: 0x0600235D RID: 9053 RVA: 0x001481D8 File Offset: 0x001471D8
	private sprᯡ ᜀ(int A_0)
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
		sprᯡ sprᯡ = (sprᯡ)FormulaUtil.ᜀ(FormulaToken.tAttr, 64, 256);
		sprᯡ.ᜀ(A_0);
		return sprᯡ;
	}

	// Token: 0x0600235E RID: 9054 RVA: 0x00148230 File Offset: 0x00147230
	private Ptg ᜀ(Priority A_0, Dictionary<Type, sprᨳ> A_1, int A_2, ref ParseFormulaOptions A_3, ParseParameters A_4)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			Ptg ptg;
			for (;;)
			{
				ptg = null;
				sprᯡ sprᯡ = null;
				CultureInfo cultureInfo = this.ᜈ.AppImplementation.ᜟ();
				int num2 = 6;
				for (;;)
				{
					bool flag;
					FormulaToken formulaToken;
					switch (num2)
					{
					case 0:
						num2 = 80;
						continue;
					case 1:
						goto IL_0BA1;
					case 2:
						this.ᜅ.ᜆ = FormulaToken.tError;
						num2 = 3;
						continue;
					case 3:
						goto IL_034A;
					case 4:
						goto IL_0B5B;
					case 5:
						if (!flag)
						{
							num2 = 62;
							continue;
						}
						goto IL_0545;
					case 6:
						goto IL_0545;
					case 7:
						num2 = 24;
						continue;
					case 8:
						num2 = 9;
						continue;
					case 9:
						if (this.ᜇ.Count > 0)
						{
							num2 = 22;
							continue;
						}
						goto IL_066D;
					case 10:
						goto IL_0B5B;
					case 11:
						if (this.ᜇ.Count > 0)
						{
							num2 = 19;
							continue;
						}
						goto IL_0805;
					case 12:
						goto IL_0BA1;
					case 13:
						if (sprᯡ == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0CC1;
					case 14:
						if (this.ᜇ.Count > 0)
						{
							num2 = 59;
							continue;
						}
						goto IL_0932;
					case 15:
						this.ᜆ.Add(this.ᜇ.Pop());
						num2 = 67;
						continue;
					case 16:
						switch (formulaToken)
						{
						case FormulaToken.tAdd:
							this.ᜅ.ᜋ();
							num2 = 61;
							continue;
						case FormulaToken.tSub:
							this.ᜅ.ᜋ();
							num2 = 28;
							continue;
						default:
							num2 = 79;
							continue;
						}
						break;
					case 17:
						goto IL_0B5B;
					case 18:
						num2 = 26;
						continue;
					case 19:
						this.ᜆ.Add(this.ᜇ.Pop());
						num2 = 40;
						continue;
					case 20:
						goto IL_08DF;
					case 21:
						this.ᜆ.RemoveAt(this.ᜆ.Count - 1);
						num2 = 20;
						continue;
					case 22:
						this.ᜆ.Add(this.ᜇ.Pop());
						num2 = 49;
						continue;
					case 23:
						goto IL_0B5B;
					case 24:
						if (this.ᜇ.Count > 0)
						{
							num2 = 15;
							continue;
						}
						goto IL_08C6;
					case 25:
						this.ᜆ.Add(this.ᜇ.Pop());
						num2 = 29;
						continue;
					case 26:
						goto IL_0B5B;
					case 27:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0811;
						default:
							if (false)
							{
							}
							if (this.ᜅ.ᜎ() == RecordTableEnumerator.b("瀾㝀♂㝄ㅆ⁈⹊㩌湎牐Œၔᅖ硘", num))
							{
								num2 = 2;
								continue;
							}
							goto IL_034A;
						}
						break;
					case 28:
						if (sprᯡ == null)
						{
							num2 = 47;
							continue;
						}
						goto IL_0BC3;
					case 29:
						goto IL_03E0;
					case 30:
						goto IL_049E;
					case 31:
						if (sprᯡ != null)
						{
							num2 = 21;
							continue;
						}
						goto IL_08DF;
					case 32:
						this.ᜆ.Add(this.ᜇ.Pop());
						num2 = 39;
						continue;
					case 33:
						if (sprᯡ != null)
						{
							num2 = 74;
							continue;
						}
						num2 = 91;
						continue;
					case 34:
						this.ᜆ.Add(this.ᜇ.Pop());
						num2 = 50;
						continue;
					case 35:
					{
						ushort num3;
						if (ushort.TryParse(this.ᜅ.ᜎ(), NumberStyles.Float, (cultureInfo == null) ? this.ᜅ.ᜍ() : cultureInfo.NumberFormat, out num3))
						{
							num2 = 75;
							continue;
						}
						goto IL_0A82;
					}
					case 36:
						goto IL_0B5B;
					case 37:
						A_3 -= 8;
						A_3 |= ParseFormulaOptions.ParseComplexOperand;
						num2 = 89;
						continue;
					case 38:
						goto IL_0B5B;
					case 39:
						goto IL_0BC3;
					case 40:
						goto IL_0805;
					case 41:
						goto IL_0B5B;
					case 42:
						if (this.ᜇ.Count > 0)
						{
							num2 = 25;
							continue;
						}
						goto IL_03E0;
					case 43:
						sprᯡ = this.ᜇ.Pop();
						sprᯡ.ᜁ(true);
						this.ᜆ.Add(sprᯡ);
						num2 = 1;
						continue;
					case 44:
						this.ᜅ.ᜀ(RecordTableEnumerator.b("稾⽀❂敄㝆⡈㥊⡌ⅎ═㭒ご\u2456じ⡚絜ㅞ\u0e60ᝢ䕤Ŧ٨Ṫ\u036c୮", num));
						num2 = 48;
						continue;
					case 45:
						goto IL_0B5B;
					case 46:
						if (sprᯡ == null)
						{
							num2 = 78;
							continue;
						}
						goto IL_049E;
					case 47:
						num2 = 83;
						continue;
					case 48:
						goto IL_02F9;
					case 49:
						goto IL_066D;
					case 50:
						goto IL_0A07;
					case 51:
						num2 = 42;
						continue;
					case 52:
						num2 = 63;
						continue;
					case 53:
						num2 = 11;
						continue;
					case 54:
						goto IL_0B5B;
					case 55:
						goto IL_0B5B;
					case 56:
						goto IL_0B5B;
					case 57:
						if (this.ᜅ.ᜆ != FormulaToken.CloseParenthesis)
						{
							num2 = 44;
							continue;
						}
						goto IL_02F9;
					case 58:
						if (true)
						{
						}
						goto IL_0B5B;
					case 59:
						this.ᜆ.Add(this.ᜇ.Pop());
						num2 = 87;
						continue;
					case 60:
						num2 = 14;
						continue;
					case 61:
						if (sprᯡ == null)
						{
							num2 = 53;
							continue;
						}
						goto IL_0805;
					case 62:
						return ptg;
					case 63:
						switch (formulaToken)
						{
						case FormulaToken.Comma:
							num2 = 65;
							continue;
						case FormulaToken.OpenBracket:
						case FormulaToken.CloseBracket:
							goto IL_0B5B;
						case FormulaToken.ValueTrue:
							ptg = new sprᥒ(true);
							this.ᜅ.ᜋ();
							num2 = 17;
							continue;
						case FormulaToken.ValueFalse:
							num2 = 46;
							continue;
						case FormulaToken.Space:
							sprᯡ = (sprᯡ)FormulaUtil.ᜀ(FormulaToken.tAttr, 64, 256);
							sprᯡ.ᜀ(this.ᜅ.ᜎ().Length);
							this.ᜆ.Add(sprᯡ);
							this.ᜅ.ᜋ();
							flag = true;
							num2 = 10;
							continue;
						case FormulaToken.Identifier:
						case FormulaToken.Identifier3D:
							goto IL_0AF2;
						case FormulaToken.DDELink:
							ptg = this.ᜁ(A_1, A_2, A_3, A_4);
							num2 = 45;
							continue;
						default:
							num2 = 18;
							continue;
						}
						break;
					case 64:
						if ((A_3 & ParseFormulaOptions.ParseOperand) != ParseFormulaOptions.None)
						{
							num2 = 37;
							continue;
						}
						goto IL_037E;
					case 65:
						if (sprᯡ == null)
						{
							num2 = 7;
							continue;
						}
						goto IL_08C6;
					case 66:
						switch (formulaToken)
						{
						case FormulaToken.tParentheses:
							num2 = 31;
							continue;
						case FormulaToken.tMissingArgument:
						case FormulaToken.tExtended:
						case FormulaToken.tAttr:
						case FormulaToken.tSheet:
						case FormulaToken.tEndSheet:
						case FormulaToken.tBoolean:
							goto IL_0B5B;
						case FormulaToken.tStringConstant:
							num2 = 92;
							continue;
						case FormulaToken.tError:
							num2 = 90;
							continue;
						case FormulaToken.tInteger:
							num2 = 35;
							continue;
						case FormulaToken.tNumber:
							goto IL_0A82;
						case FormulaToken.tArray1:
							num2 = 85;
							continue;
						case FormulaToken.tFunction1:
							ptg = this.ᜀ(A_1, A_2, A_3, A_4);
							num2 = 23;
							continue;
						default:
							num2 = 52;
							continue;
						}
						break;
					case 67:
						goto IL_08C6;
					case 68:
						goto IL_0B5B;
					case 69:
						goto IL_0CC1;
					case 70:
						A_3 -= 8;
						A_3 |= ParseFormulaOptions.ParseComplexOperand;
						num2 = 77;
						continue;
					case 71:
						this.ᜆ.Add(this.ᜇ.Pop());
						num2 = 30;
						continue;
					case 72:
						goto IL_0B5B;
					case 73:
						if (this.ᜇ.Count > 0)
						{
							num2 = 71;
							continue;
						}
						goto IL_049E;
					case 74:
						this.ᜆ.Add(sprᯡ);
						num2 = 12;
						continue;
					case 75:
					{
						ushort num3;
						ptg = new sprℿ(num3);
						num2 = 86;
						continue;
					}
					case 76:
						num2 = 82;
						continue;
					case 77:
						goto IL_06B4;
					case 78:
						num2 = 73;
						continue;
					case 79:
						num2 = 66;
						continue;
					case 80:
						if (this.ᜇ.Count > 0)
						{
							num2 = 88;
							continue;
						}
						goto IL_0CC1;
					case 81:
						goto IL_0B5B;
					case 82:
						if (this.ᜇ.Count > 0)
						{
							num2 = 34;
							continue;
						}
						goto IL_0A07;
					case 83:
						if (this.ᜇ.Count > 0)
						{
							num2 = 32;
							continue;
						}
						goto IL_0BC3;
					case 84:
						goto IL_0811;
					case 85:
						if (sprᯡ == null)
						{
							num2 = 8;
							continue;
						}
						goto IL_066D;
					case 86:
						if (sprᯡ == null)
						{
							num2 = 51;
							continue;
						}
						goto IL_03E0;
					case 87:
						goto IL_0932;
					case 88:
						this.ᜆ.Add(this.ᜇ.Pop());
						num2 = 69;
						continue;
					case 89:
						goto IL_037E;
					case 90:
						if (sprᯡ == null)
						{
							num2 = 60;
							continue;
						}
						goto IL_0932;
					case 91:
						if (this.ᜇ.Count > 0)
						{
							num2 = 43;
							continue;
						}
						goto IL_0BA1;
					case 92:
						if (sprᯡ == null)
						{
							num2 = 76;
							continue;
						}
						goto IL_0A07;
					}
					break;
					IL_02F9:
					num2 = 33;
					continue;
					IL_034A:
					this.ᜅ.ᜋ();
					this.ᜀ(ref A_3);
					string text;
					ptg = this.ᜀ(text, A_1, A_2, A_3, A_4);
					num2 = 54;
					continue;
					IL_037E:
					ptg = this.ᜀ(Priority.UnaryMinus, A_1, A_2, A_3, A_4);
					ptg = new spr\u23FA(RecordTableEnumerator.b("ሾ", num));
					num2 = 68;
					continue;
					IL_03E0:
					this.ᜅ.ᜋ();
					this.ᜀ(ref A_3);
					num2 = 56;
					continue;
					IL_049E:
					ptg = new sprᥒ(false);
					this.ᜅ.ᜋ();
					num2 = 58;
					continue;
					IL_0545:
					flag = false;
					formulaToken = this.ᜅ.ᜆ;
					num2 = 16;
					continue;
					IL_066D:
					int num4 = FormulaUtil.ᜀ(typeof(spr\u2372), 1, A_1, A_2, A_3);
					FormulaToken formulaToken2 = spr\u2372.ᜀ(num4);
					ptg = this.ᜀ(formulaToken2, A_4);
					this.ᜅ.ᜋ();
					num2 = 55;
					continue;
					IL_06B4:
					ptg = this.ᜀ(Priority.UnaryMinus, A_1, A_2, A_3, A_4);
					ptg = new spr\u23FA(RecordTableEnumerator.b("ᐾ", num));
					num2 = 4;
					continue;
					IL_0811:
					if ((A_3 & ParseFormulaOptions.ParseOperand) != ParseFormulaOptions.None)
					{
						num2 = 70;
						continue;
					}
					goto IL_06B4;
					IL_0805:
					num2 = 84;
					continue;
					IL_08C6:
					ptg = FormulaUtil.ᜁ(FormulaToken.tMissingArgument);
					num2 = 38;
					continue;
					IL_08DF:
					this.ᜅ.ᜋ();
					ParseFormulaOptions parseFormulaOptions = A_3 & ~ParseFormulaOptions.ParseOperand;
					ptg = this.ᜀ(Priority.None, A_1, A_2, parseFormulaOptions, A_4);
					num2 = 57;
					continue;
					IL_0932:
					ptg = this.ᜀ(A_1, A_2, A_3, A_4.Worksheet);
					this.ᜅ.ᜋ();
					num2 = 36;
					continue;
					IL_0A07:
					ptg = new spr\u24A7(this.ᜅ.ᜎ());
					this.ᜅ.ᜋ();
					num2 = 81;
					continue;
					IL_0AF2:
					text = this.ᜅ.ᜎ();
					num2 = 27;
					continue;
					try
					{
						IL_0A82:
						double num5 = double.Parse(this.ᜅ.ᜎ(), NumberStyles.Float, (cultureInfo == null) ? this.ᜅ.ᜍ() : cultureInfo.NumberFormat);
						ptg = new spr\u180B(num5);
						goto IL_0B7E;
					}
					catch (Exception ex)
					{
						this.ᜅ.ᜀ(string.Format(RecordTableEnumerator.b("瘾⽀㕂⑄⭆⁈⽊浌ⅎ\u2450㹒㝔㉖⭘筚♜潞ᱠ", num), this.ᜅ.ᜎ()), ex);
						goto IL_0B7E;
					}
					goto IL_0AF2;
					IL_0B7E:
					num2 = 13;
					continue;
					IL_0B5B:
					num2 = 5;
					continue;
					IL_0BA1:
					ptg = new sprὪ();
					this.ᜅ.ᜋ();
					num2 = 72;
					continue;
					IL_0BC3:
					num2 = 64;
					continue;
					IL_0CC1:
					this.ᜅ.ᜋ();
					this.ᜀ(ref A_3);
					num2 = 41;
				}
			}
			return ptg;
		}
		}
	}

	// Token: 0x0600235F RID: 9055 RVA: 0x00148F5C File Offset: 0x00147F5C
	private void ᜀ(ref ParseFormulaOptions A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00A0:
			num = 6;
			break;
		default:
			if (false)
			{
			}
			num = 7;
			break;
		}
		FormulaToken formulaToken;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (formulaToken != FormulaToken.tCellRange)
				{
					num = 12;
					continue;
				}
				return;
			case 1:
				num = 0;
				continue;
			case 2:
				num = 4;
				continue;
			case 3:
				formulaToken = this.ᜅ.ᜆ;
				num = 8;
				continue;
			case 4:
				goto IL_0095;
			case 5:
				if (formulaToken != FormulaToken.Space)
				{
					num = 1;
					continue;
				}
				return;
			case 6:
				num = 5;
				continue;
			case 8:
				if (formulaToken != FormulaToken.Comma)
				{
					if (true)
					{
					}
					num = 9;
					continue;
				}
				return;
			case 9:
				num = 10;
				continue;
			case 10:
				if (formulaToken != FormulaToken.EndOfFormula)
				{
					num = 2;
					continue;
				}
				return;
			case 11:
				return;
			case 12:
				A_0 -= 8;
				A_0 |= ParseFormulaOptions.ParseComplexOperand;
				num = 11;
				continue;
			}
			if ((A_0 & ParseFormulaOptions.ParseOperand) == ParseFormulaOptions.None)
			{
				return;
			}
			num = 3;
		}
		IL_0095:
		if (formulaToken != FormulaToken.CloseParenthesis)
		{
			goto IL_00A0;
		}
	}

	// Token: 0x06002360 RID: 9056 RVA: 0x001490B4 File Offset: 0x001480B4
	private Ptg ᜁ(Dictionary<Type, sprᨳ> A_0, int A_1, ParseFormulaOptions A_2, ParseParameters A_3)
	{
		int num = 10;
		if (A_3 == null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0051;
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ℿぁ⍃㍅╇⽉≋㩍⍏", num));
		}
		IL_0051:
		string text = this.ᜅ.ᜎ();
		this.ᜅ.ᜋ();
		string text2 = this.ᜅ.ᜎ();
		this.ᜅ.ᜋ();
		string text3 = this.ᜅ.ᜎ();
		this.ᜅ.ᜆ = FormulaToken.None;
		this.ᜅ.ᜋ();
		return this.ᜀ(text, text2, text3, A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002361 RID: 9057 RVA: 0x00149174 File Offset: 0x00148174
	private Ptg ᜀ(string A_0, string A_1, string A_2, Dictionary<Type, sprᨳ> A_3, int A_4, ParseFormulaOptions A_5, ParseParameters A_6)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2;
			int num4;
			sprᭆ sprᭆ;
			for (;;)
			{
				string text = A_0 + RecordTableEnumerator.b("㭆", num) + A_1;
				XlsWorkbook xlsWorkbook = (XlsWorkbook)A_6.Workbook;
				XlsExternBookCollection externWorkbooks = xlsWorkbook.ExternWorkbooks;
				XlsExternWorkbook xlsExternWorkbook = externWorkbooks[text];
				num2 = -1;
				int num3 = 6;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0136;
					case 1:
						goto IL_0092;
					case 2:
						num2 = externWorkbooks.AddDDEFile(text);
						xlsExternWorkbook = externWorkbooks[num2];
						goto IL_0107;
					case 3:
						if (num4 < 0)
						{
							num3 = 5;
							continue;
						}
						goto IL_0138;
					case 4:
						goto IL_0092;
					case 5:
						num4 = sprᭆ.ᜃ(A_2);
						num3 = 0;
						continue;
					case 6:
						if (xlsExternWorkbook == null)
						{
							num3 = 2;
							continue;
						}
						num2 = xlsExternWorkbook.Index;
						num3 = 4;
						continue;
					}
					break;
					IL_0092:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0107:
						if (true)
						{
						}
						num3 = 1;
						break;
					default:
						if (false)
						{
						}
						sprᭆ = xlsExternWorkbook.ExternNames;
						num4 = sprᭆ.ᜂ(A_2);
						num3 = 3;
						break;
					}
				}
			}
			IL_0136:
			IL_0138:
			sprἉ sprἉ = sprᭆ.ᜀ(num4);
			sprἉ.ᜄ().ᜁ(32738);
			int num5 = FormulaUtil.ᜀ(typeof(spr\u2372), 1, A_3, A_4, A_5);
			FormulaToken formulaToken = spr\u1B76.ᜀ(num5);
			spr\u1B76 spr_u1B = (spr\u1B76)FormulaUtil.ᜁ(formulaToken);
			spr_u1B.ᜀ((ushort)(num4 + 1));
			spr_u1B.ᜁ((ushort)num2);
			return spr_u1B;
		}
		}
	}

	// Token: 0x06002362 RID: 9058 RVA: 0x0014931C File Offset: 0x0014831C
	private Ptg ᜀ(string A_0, Dictionary<Type, sprᨳ> A_1, int A_2, ParseFormulaOptions A_3, ParseParameters A_4)
	{
		int num = 12;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0077;
					case 1:
					{
						Ptg ptg;
						int num3;
						if (!this.ᜀ(A_0, A_1, A_2, A_3, A_4, out ptg, num3))
						{
							num2 = 6;
							continue;
						}
						return ptg;
					}
					case 2:
						if (true)
						{
						}
						break;
					case 3:
					{
						Ptg ptg;
						return ptg;
					}
					case 4:
						goto IL_010E;
					case 5:
						goto IL_00CA;
					case 6:
					{
						int num3;
						Ptg ptg = this.ᜀ(A_0, A_4, A_1, A_2, A_3, num3);
						num2 = 3;
						continue;
					}
					case 7:
						goto IL_0113;
					case 8:
					{
						int num4 = A_0.LastIndexOf('!');
						num2 = 11;
						continue;
					}
					case 9:
						if (this.ᜅ.ᜇ == FormulaToken.Identifier3D)
						{
							num2 = 8;
							continue;
						}
						goto IL_0113;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
						{
							if (false)
							{
							}
							if (A_0.Length == 0)
							{
								num2 = 4;
								continue;
							}
							Ptg ptg = null;
							int num3 = -1;
							num2 = 9;
							continue;
						}
						}
						break;
					case 11:
					{
						int num4;
						if (num4 <= 0)
						{
							num2 = 5;
							continue;
						}
						string text = A_0.Substring(0, num4);
						A_0 = A_0.Substring(num4 + 1);
						int num3 = this.ᜀ(text, A_4);
						num2 = 7;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 10;
					continue;
					IL_0113:
					num2 = 1;
				}
				break;
			}
			}
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("⭁⁃⍅♇㹉╋⡍㥏㝑♓", num));
		IL_00CA:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭁⁃⍅♇㹉╋⡍㥏㝑♓", num));
		IL_010E:
		throw new ArgumentException(RecordTableEnumerator.b("⭁⁃⍅♇㹉╋⡍㥏㝑♓癕畗穙⽛⩝\u125fୡ\u0a63ť䡧३൫mṯᵱs噵\u1a77ό屻᭽\ued7f\uf281\uf083ﾅꚇ", num));
	}

	// Token: 0x06002363 RID: 9059 RVA: 0x001494FC File Offset: 0x001484FC
	private int ᜀ(string A_0, ParseParameters A_1)
	{
		switch (0)
		{
		default:
		{
			int num6;
			for (;;)
			{
				int length = A_0.Length;
				int num = 17;
				for (;;)
				{
					int num3;
					int num2;
					XlsExternWorkbook xlsExternWorkbook;
					string text;
					int num4;
					XlsWorkbook xlsWorkbook;
					int num5;
					string text2;
					int num7;
					string text3;
					switch (num)
					{
					case 0:
						goto IL_0179;
					case 1:
						goto IL_010B;
					case 2:
						num2 = num3 + 1;
						goto IL_022A;
					case 3:
						num4 = xlsExternWorkbook.ᜂ(text);
						goto IL_0264;
					case 4:
						goto IL_0372;
					case 5:
						num = 13;
						continue;
					case 6:
						if (true)
						{
						}
						num5 = xlsWorkbook.ExternWorkbooks.InsertSelfSupbook() + 1;
						num = 9;
						continue;
					case 7:
						num = 23;
						continue;
					case 8:
						if (text2 == null)
						{
							num = 20;
							continue;
						}
						num = 25;
						continue;
					case 9:
						goto IL_00DC;
					case 10:
						num = 28;
						continue;
					case 11:
						if (num3 <= 0)
						{
							num = 5;
							continue;
						}
						num = 2;
						continue;
					case 12:
						goto IL_032B;
					case 13:
						num2 = 0;
						goto IL_022A;
					case 14:
						num4 = 65534;
						goto IL_0264;
					case 15:
						if (num3 > 0)
						{
							num = 35;
							continue;
						}
						goto IL_0372;
					case 16:
						return num6;
					case 17:
						if (A_0[0] == '\'')
						{
							num = 7;
							continue;
						}
						goto IL_0179;
					case 18:
						if (text != null)
						{
							num = 27;
							continue;
						}
						goto IL_0251;
					case 19:
						text3 = A_0.Substring(0, num7);
						num = 32;
						continue;
					case 20:
						num6 = xlsWorkbook.AddSheetReference(text);
						num = 24;
						continue;
					case 21:
						if (num7 > 0)
						{
							num = 19;
							continue;
						}
						goto IL_0309;
					case 22:
						goto IL_032B;
					case 23:
						if (A_0[length - 1] == '\'')
						{
							num = 31;
							continue;
						}
						goto IL_0179;
					case 24:
						return num6;
					case 25:
						if (xlsWorkbook.Loading)
						{
							num = 29;
							continue;
						}
						goto IL_040D;
					case 26:
						if (text.Length <= 0)
						{
							num = 30;
							continue;
						}
						num = 3;
						continue;
					case 27:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010B;
						default:
							if (false)
							{
							}
							num = 26;
							continue;
						}
						break;
					case 28:
						if (num5 == 0)
						{
							num = 6;
							continue;
						}
						goto IL_00DC;
					case 29:
						num = 1;
						continue;
					case 30:
						goto IL_0251;
					case 31:
						A_0 = A_0.Substring(1, length - 2);
						num = 0;
						continue;
					case 32:
						goto IL_0309;
					case 33:
						if (int.TryParse(text2, out num5))
						{
							num = 10;
							continue;
						}
						goto IL_040D;
					case 34:
						num = 33;
						continue;
					case 35:
						text2 = A_0.Substring(num7 + 1, num3 - num7 - 1);
						num = 4;
						continue;
					}
					break;
					IL_00DC:
					xlsExternWorkbook = xlsWorkbook.ExternWorkbooks[num5 - 1];
					num = 22;
					continue;
					IL_010B:
					if (text3 == null)
					{
						num = 34;
						continue;
					}
					goto IL_040D;
					IL_0179:
					text = null;
					text2 = null;
					text3 = null;
					num7 = A_0.IndexOf('[');
					num3 = A_0.IndexOf(']');
					num = 11;
					continue;
					IL_022A:
					int num8 = num2;
					num = 21;
					continue;
					IL_0251:
					num = 14;
					continue;
					IL_0264:
					int num9 = num4;
					num6 = this.ᜈ.AddSheetReference(xlsExternWorkbook.Index, num9, num9);
					num = 16;
					continue;
					IL_0309:
					num = 15;
					continue;
					IL_032B:
					num = 18;
					continue;
					IL_0372:
					num6 = -1;
					text = A_0.Substring(num8);
					xlsWorkbook = (XlsWorkbook)A_1.Workbook;
					num5 = -1;
					num = 8;
					continue;
					IL_040D:
					xlsExternWorkbook = xlsWorkbook.ExternWorkbooks.ᜀ(text2, text3);
					num = 12;
				}
			}
			return num6;
		}
		}
	}

	// Token: 0x06002364 RID: 9060 RVA: 0x0014993C File Offset: 0x0014893C
	private Ptg ᜀ(Dictionary<Type, sprᨳ> A_0, int A_1, ParseFormulaOptions A_2, ParseParameters A_3)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 23;
			sprᯡ sprᯡ2;
			Ptg ptg;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					if (text == RecordTableEnumerator.b("画砽", num))
					{
						num2 = 15;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B9;
					default:
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					break;
				case 1:
					if (text.StartsWith(RecordTableEnumerator.b("挻䘽ⰿ⑁⩃桅", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_010A;
				case 2:
				{
					int num3 = this.ᜆ.Count - 1;
					sprᯡ sprᯡ = (sprᯡ)this.ᜆ[num3];
					num2 = 7;
					continue;
				}
				case 3:
					goto IL_0140;
				case 4:
					num2 = 17;
					continue;
				case 5:
					A_2 -= 16;
					A_2 |= ParseFormulaOptions.ParseOperand;
					num2 = 22;
					continue;
				case 6:
					text.Replace(RecordTableEnumerator.b("挻䘽ⰿ⑁⩃桅", num), string.Empty);
					num2 = 9;
					continue;
				case 7:
				{
					sprᯡ sprᯡ;
					if (!sprᯡ.ᜇ())
					{
						num2 = 26;
						continue;
					}
					goto IL_02CA;
				}
				case 8:
					goto IL_0140;
				case 9:
					goto IL_010A;
				case 10:
					goto IL_02CA;
				case 11:
					goto IL_0140;
				case 12:
					if (sprᯡ2 != null)
					{
						num2 = 25;
						continue;
					}
					num2 = 30;
					continue;
				case 13:
					goto IL_0140;
				case 14:
					goto IL_0295;
				case 15:
					ptg = this.ᜀ(A_0, A_1, A_2, A_3, sprᯡ2);
					sprᯡ2 = null;
					num2 = 11;
					continue;
				case 16:
				{
					ExcelFunction excelFunction;
					if (FormulaUtil.FunctionAliasToId.TryGetValue(text, out excelFunction))
					{
						num2 = 19;
						continue;
					}
					num2 = 20;
					continue;
				}
				case 17:
					if (!this.ᜀ(ref ptg, A_0, A_1, A_2, A_3))
					{
						num2 = 28;
						continue;
					}
					goto IL_0140;
				case 18:
					goto IL_02C5;
				case 19:
					num2 = 21;
					continue;
				case 20:
				{
					int num4;
					int num5;
					if (!FormulaUtil.ᜀ(this.ᜅ.ᜎ(), A_3.Workbook, out num4, out num5))
					{
						num2 = 4;
						continue;
					}
					goto IL_039A;
				}
				case 21:
				{
					ExcelFunction excelFunction;
					if (this.ᜀ(excelFunction, this.ᜈ.Version))
					{
						num2 = 29;
						continue;
					}
					ptg = this.ᜀ(A_0, A_1, A_2, A_3, true);
					num2 = 3;
					continue;
				}
				case 22:
					goto IL_0333;
				case 24:
					if (this.ᜅ.ᜇ == FormulaToken.Space)
					{
						num2 = 2;
						continue;
					}
					goto IL_02CA;
				case 25:
					if (true)
					{
					}
					this.ᜆ.Add(sprᯡ2);
					num2 = 14;
					continue;
				case 26:
				{
					sprᯡ sprᯡ;
					sprᯡ2 = sprᯡ;
					int num3;
					this.ᜆ.RemoveAt(num3);
					num2 = 10;
					continue;
				}
				case 27:
					sprᯡ2 = this.ᜇ.Pop();
					sprᯡ2.ᜁ(4);
					this.ᜆ.Add(sprᯡ2);
					goto IL_02B9;
				case 28:
					goto IL_039A;
				case 29:
				{
					ExcelFunction excelFunction;
					ptg = this.ᜀ(excelFunction, A_0, A_1, A_2, A_3);
					num2 = 8;
					continue;
				}
				case 30:
					if (this.ᜇ.Count > 0)
					{
						num2 = 27;
						continue;
					}
					goto IL_042B;
				}
				if ((A_2 & ParseFormulaOptions.ParseComplexOperand) != ParseFormulaOptions.None)
				{
					num2 = 5;
					continue;
				}
				goto IL_0333;
				IL_010A:
				ptg = null;
				sprᯡ2 = null;
				num2 = 24;
				continue;
				IL_0140:
				num2 = 12;
				continue;
				IL_02B9:
				num2 = 18;
				continue;
				IL_02CA:
				num2 = 0;
				continue;
				IL_0333:
				text = this.ᜅ.ᜎ().ToUpper();
				num2 = 1;
				continue;
				IL_039A:
				ptg = this.ᜀ(A_0, A_1, A_2, A_3, false);
				num2 = 13;
			}
			IL_0295:
			IL_02C5:
			IL_042B:
			sprᯡ2 = null;
			return ptg;
		}
		}
	}

	// Token: 0x06002365 RID: 9061 RVA: 0x00149D78 File Offset: 0x00148D78
	private bool ᜀ(ExcelFunction A_0, ExcelVersion A_1)
	{
		bool flag;
		for (;;)
		{
			flag = true;
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					goto IL_006F;
				case 2:
					flag = false;
					num = 6;
					continue;
				case 3:
					num = 5;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006F;
					default:
						if (false)
						{
						}
						if (A_1 < ExcelVersion.Version2010)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						return flag;
					}
					break;
				case 5:
					if (FormulaUtil.ᜁ(A_0))
					{
						num = 2;
						continue;
					}
					num = 9;
					continue;
				case 6:
					return flag;
				case 7:
					if (FormulaUtil.ᜀ(A_0))
					{
						num = 8;
						continue;
					}
					return flag;
				case 8:
					flag = false;
					num = 0;
					continue;
				case 9:
					if (A_1 < ExcelVersion.Version2007)
					{
						num = 1;
						continue;
					}
					return flag;
				}
				break;
				IL_006F:
				num = 7;
			}
		}
		return flag;
	}

	// Token: 0x06002366 RID: 9062 RVA: 0x00149E78 File Offset: 0x00148E78
	private bool ᜀ(ref Ptg A_0, Dictionary<Type, sprᨳ> A_1, int A_2, ParseFormulaOptions A_3, ParseParameters A_4)
	{
		string text;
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
					text = this.ᜅ.ᜎ();
					text = text.ToUpper();
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (!Enum.IsDefined(typeof(XLSXFunction), text))
							{
								num = 2;
								continue;
							}
							goto IL_00A2;
						case 1:
							if (A_4.Workbook.Version != ExcelVersion.Version97to2003)
							{
								num = 3;
								continue;
							}
							return false;
						case 2:
							goto IL_0096;
						case 3:
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
		}
		return false;
		IL_0096:
		return false;
		IL_00A2:
		XLSXFunction xlsxfunction = (XLSXFunction)Enum.Parse(typeof(XLSXFunction), text, false);
		A_0 = this.ᜀ((ExcelFunction)xlsxfunction, A_1, A_2, A_3, A_4);
		return true;
	}

	// Token: 0x06002367 RID: 9063 RVA: 0x00149F50 File Offset: 0x00148F50
	private bool ᜀ(string A_0, Dictionary<Type, sprᨳ> A_1, int A_2, ParseFormulaOptions A_3, ParseParameters A_4, out Ptg A_5, int A_6)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 26;
			bool flag3;
			for (;;)
			{
				bool isR1C;
				string text;
				string text2;
				string text3;
				string text4;
				FormulaToken formulaToken;
				int cellRow;
				int cellColumn;
				XlsWorkbook xlsWorkbook;
				int num3;
				switch (num2)
				{
				case 0:
					if (this.ᜈ.FormulaUtil.ᜀ(A_0, isR1C, out text, out text2, out text3, out text4))
					{
						num2 = 6;
						continue;
					}
					num2 = 20;
					continue;
				case 1:
					if (A_1.ContainsKey(typeof(sprᦈ)))
					{
						num2 = 24;
						continue;
					}
					goto IL_04D7;
				case 2:
					if (text2 != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0446;
				case 3:
					goto IL_022A;
				case 4:
				{
					bool flag = text2.Contains('$'.ToString());
					num2 = 12;
					continue;
				}
				case 5:
					if (A_1.ContainsKey(typeof(spr\u2596)))
					{
						num2 = 16;
						continue;
					}
					goto IL_03C2;
				case 6:
				{
					bool flag2 = false;
					num2 = 11;
					continue;
				}
				case 7:
					num2 = 1;
					continue;
				case 8:
					goto IL_02B6;
				case 9:
					num2 = 35;
					continue;
				case 10:
				{
					bool flag;
					if (!flag)
					{
						num2 = 9;
						continue;
					}
					goto IL_04D7;
				}
				case 11:
					if (text2 != null)
					{
						num2 = 34;
						continue;
					}
					goto IL_02B6;
				case 12:
					goto IL_0446;
				case 13:
					goto IL_037C;
				case 14:
				{
					bool flag = false;
					num2 = 2;
					continue;
				}
				case 15:
					goto IL_04A4;
				case 16:
					formulaToken = spr\u2596.ᜀ(FormulaUtil.ᜀ(typeof(spr\u2596), 0, A_1, A_2, A_3));
					A_5 = FormulaUtil.ᜀ(formulaToken, cellRow, cellColumn, text, text2, text3, text4, isR1C, xlsWorkbook);
					num2 = 3;
					continue;
				case 17:
					num2 = 5;
					continue;
				case 18:
					num2 = 19;
					continue;
				case 19:
					if (A_6 != -1)
					{
						num2 = 30;
						continue;
					}
					return flag3;
				case 20:
					if (FormulaUtil.IsCell(A_0, isR1C, out text, out text2))
					{
						num2 = 14;
						continue;
					}
					flag3 = false;
					num2 = 23;
					continue;
				case 21:
					if (flag3)
					{
						num2 = 18;
						continue;
					}
					return flag3;
				case 22:
					goto IL_022A;
				case 23:
					goto IL_022A;
				case 24:
					num3 = FormulaUtil.ᜀ(typeof(sprᦈ), 0, A_1, A_2, A_3) + 1;
					formulaToken = sprᦈ.ᜀ(num3);
					num2 = 27;
					continue;
				case 25:
					goto IL_022A;
				case 27:
					goto IL_037C;
				case 28:
				{
					bool flag2;
					if (!flag2)
					{
						num2 = 29;
						continue;
					}
					goto IL_03C2;
				}
				case 29:
					num2 = 32;
					continue;
				case 30:
					A_5 = (A_5 as spr\u1CD5).ᜀ(A_6);
					num2 = 33;
					continue;
				case 31:
					goto IL_00DB;
				case 32:
					if (A_1 != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_03C2;
				case 33:
					goto IL_026B;
				case 34:
				{
					bool flag2 = text2.Contains('$'.ToString());
					num2 = 8;
					continue;
				}
				case 35:
					if (A_1 != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_04D7;
				case 36:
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
						if (A_0 == null)
						{
							num2 = 15;
							continue;
						}
						flag3 = true;
						A_5 = null;
						IWorksheet worksheet = A_4.Worksheet;
						xlsWorkbook = (XlsWorkbook)A_4.Workbook;
						isR1C = A_4.IsR1C1;
						cellRow = A_4.CellRow;
						cellColumn = A_4.CellColumn;
						Dictionary<string, string> worksheetNames = A_4.WorksheetNames;
						ParseFormulaOptions parseFormulaOptions = A_3 & ParseFormulaOptions.DataValidation;
						num2 = 0;
						continue;
					}
					}
					break;
				}
				if (true)
				{
				}
				if (A_4 == null)
				{
					num2 = 31;
					continue;
				}
				num2 = 36;
				continue;
				IL_022A:
				num2 = 21;
				continue;
				IL_02B6:
				num2 = 28;
				continue;
				IL_037C:
				A_5 = FormulaUtil.ᜀ(formulaToken, cellRow, cellColumn, text, text2, isR1C);
				num2 = 25;
				continue;
				IL_03C2:
				formulaToken = sprᲔ.ᜀ(FormulaUtil.ᜀ(typeof(sprᲔ), 0, A_1, A_2, A_3));
				A_5 = FormulaUtil.ᜀ(formulaToken, cellRow, cellColumn, text, text2, text3, text4, isR1C, xlsWorkbook);
				num2 = 22;
				continue;
				IL_0446:
				num2 = 10;
				continue;
				IL_04D7:
				num3 = FormulaUtil.ᜀ(typeof(sprᦊ), 0, A_1, A_2, A_3);
				formulaToken = sprᦊ.ᜀ(num3);
				num2 = 13;
			}
			IL_00DB:
			throw new ArgumentNullException(RecordTableEnumerator.b("❅㩇ⵉ㥋⍍㕏㱑⁓╕", num));
			IL_026B:
			return flag3;
			IL_04A4:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕅㱇㡉\u0a4b⅍≏㽑⅓㩕㥗", num));
		}
		}
	}

	// Token: 0x06002368 RID: 9064 RVA: 0x0014A464 File Offset: 0x00149464
	private Ptg ᜀ(string A_0, ParseParameters A_1, Dictionary<Type, sprᨳ> A_2, int A_3, ParseFormulaOptions A_4, int A_5)
	{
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
					XlsWorkbook xlsWorkbook = (XlsWorkbook)A_1.Workbook;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_008C;
						case 1:
							num = 3;
							continue;
						case 2:
							if (A_5 >= 0)
							{
								num = 1;
								continue;
							}
							goto IL_0098;
						case 3:
							if (true)
							{
							}
							if (!xlsWorkbook.IsLocalReference(A_5))
							{
								num = 0;
								continue;
							}
							goto IL_0098;
						}
						break;
					}
					break;
				}
				}
			}
		}
		IL_008C:
		return this.ᜁ(A_5, A_0, A_1, A_2, A_3, A_4);
		IL_0098:
		return this.ᜀ(A_5, A_0, A_1, A_2, A_3, A_4);
	}

	// Token: 0x06002369 RID: 9065 RVA: 0x0014A518 File Offset: 0x00149518
	private Ptg ᜁ(int A_0, string A_1, ParseParameters A_2, Dictionary<Type, sprᨳ> A_3, int A_4, ParseFormulaOptions A_5)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					sprᭆ sprᭆ;
					num3 = sprᭆ.ᜃ(A_1);
					num2 = 4;
					continue;
				}
				case 1:
					goto IL_0097;
				case 2:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				case 3:
					goto IL_00B1;
				case 4:
					goto IL_00CB;
				case 5:
					if (num3 < 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0167;
				case 6:
				{
					if (A_0 < 0)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					XlsWorkbook xlsWorkbook = (XlsWorkbook)A_2.Workbook;
					int bookIndex = xlsWorkbook.GetBookIndex(A_0);
					XlsExternWorkbook xlsExternWorkbook = xlsWorkbook.ExternWorkbooks[bookIndex];
					sprᭆ sprᭆ = xlsExternWorkbook.ExternNames;
					num3 = sprᭆ.ᜂ(A_1);
					num2 = 5;
					continue;
				}
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0050;
					default:
						goto IL_00E6;
					}
					break;
				}
				goto IL_004D;
				IL_0050:
				num2 = 8;
				continue;
				IL_004D:
				if (A_2 == null)
				{
					goto IL_0050;
				}
				num2 = 2;
			}
			IL_0097:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("吼派⑀╂\u0c44⥆ⵈ⹊㕌", num));
			IL_00B1:
			throw new ArgumentNullException(RecordTableEnumerator.b("丼䬾㍀ᝂ⩄ⱆⱈ╊", num));
			IL_00CB:
			goto IL_0167;
			IL_00E6:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("尼䴾♀㙂⡄≆❈㽊㹌", num));
			IL_0167:
			return this.ᜀ(A_0, num3, A_2, A_3, A_4, A_5);
		}
		}
	}

	// Token: 0x0600236A RID: 9066 RVA: 0x0014A69C File Offset: 0x0014969C
	private Ptg ᜀ(int A_0, string A_1, ParseParameters A_2, Dictionary<Type, sprᨳ> A_3, int A_4, ParseFormulaOptions A_5)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			INamedRange namedRange;
			for (;;)
			{
				XlsWorkbook xlsWorkbook;
				INameRanges nameRanges;
				INameRanges nameRanges2;
				INamedRange namedRange2;
				switch (num2)
				{
				case 1:
					if (xlsWorkbook.ThrowOnUnknownNames)
					{
						num2 = 6;
						continue;
					}
					namedRange = nameRanges.Add(A_1);
					num2 = 11;
					continue;
				case 2:
					nameRanges2 = xlsWorkbook.Names;
					goto IL_02FE;
				case 3:
				{
					IWorksheet sheetByReference;
					if (sheetByReference == null)
					{
						num2 = 12;
						continue;
					}
					num2 = 19;
					continue;
				}
				case 4:
					if (namedRange == null)
					{
						num2 = 26;
						continue;
					}
					goto IL_02E6;
				case 5:
					goto IL_012E;
				case 6:
					goto IL_024B;
				case 7:
					goto IL_00AB;
				case 8:
				{
					XlsWorksheet xlsWorksheet;
					if (xlsWorksheet == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 24;
					continue;
				}
				case 9:
					goto IL_010B;
				case 10:
					goto IL_02E6;
				case 11:
					goto IL_02E4;
				case 12:
					num2 = 2;
					continue;
				case 13:
					if (namedRange == null)
					{
						num2 = 14;
						continue;
					}
					goto IL_010B;
				case 14:
					namedRange = nameRanges.GetByName(A_1);
					num2 = 21;
					continue;
				case 15:
					num2 = 16;
					continue;
				case 16:
				{
					if (A_1.Length == 0)
					{
						num2 = 23;
						continue;
					}
					xlsWorkbook = (XlsWorkbook)A_2.Workbook;
					XlsWorksheet xlsWorksheet = A_2.Worksheet as XlsWorksheet;
					nameRanges = null;
					num2 = 20;
					continue;
				}
				case 17:
					num2 = 8;
					continue;
				case 18:
					if (A_1 != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_00F7;
				case 19:
				{
					IWorksheet sheetByReference;
					nameRanges2 = (sheetByReference as XlsWorksheet).Names;
					goto IL_02FE;
				}
				case 20:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_012E;
					default:
					{
						if (false)
						{
						}
						if (A_0 == -1)
						{
							num2 = 17;
							continue;
						}
						IWorksheet sheetByReference = xlsWorkbook.GetSheetByReference(A_0, false);
						num2 = 3;
						continue;
					}
					}
					break;
				case 21:
					if (true)
					{
					}
					goto IL_010B;
				case 22:
					namedRange2 = null;
					goto IL_024D;
				case 23:
					goto IL_02AB;
				case 24:
				{
					XlsWorksheet xlsWorksheet;
					namedRange2 = xlsWorksheet.Names[A_1];
					goto IL_024D;
				}
				case 25:
					num2 = 1;
					continue;
				case 26:
					namedRange = xlsWorkbook.Names[A_1];
					num2 = 10;
					continue;
				case 27:
					if (namedRange == null)
					{
						num2 = 25;
						continue;
					}
					goto IL_0348;
				}
				if (A_2 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 18;
				continue;
				IL_010B:
				num2 = 27;
				continue;
				IL_012E:
				num2 = 22;
				continue;
				IL_024D:
				namedRange = namedRange2;
				num2 = 4;
				continue;
				IL_02E6:
				nameRanges = xlsWorkbook.Names;
				num2 = 9;
				continue;
				IL_02FE:
				nameRanges = nameRanges2;
				namedRange = nameRanges[A_1];
				num2 = 13;
			}
			IL_00AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("弽㈿╁ㅃ⭅ⵇ⑉㡋㵍", num));
			IL_00F7:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䴽㐿ぁ၃⥅⍇⽉≋", num));
			IL_024B:
			throw new spr\u2313(A_1 + RecordTableEnumerator.b("ḽ⤿ㅁ摃⡅❇㹉汋㡍ㅏ㹑㵓㉕硗㑙㵛㍝՟١䑣ᑥ१ѩ୫୭", num));
			IL_02AB:
			goto IL_00F7;
			IL_02E4:
			IL_0348:
			int index = namedRange.Index;
			return this.ᜀ(A_0, index, A_2, A_3, A_4, A_5);
		}
		}
	}

	// Token: 0x0600236B RID: 9067 RVA: 0x0014AA0C File Offset: 0x00149A0C
	private Ptg ᜀ(int A_0, int A_1, ParseParameters A_2, Dictionary<Type, sprᨳ> A_3, int A_4, ParseFormulaOptions A_5)
	{
		Ptg ptg;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_0061:
			FormulaToken formulaToken = spr\u1B76.ᜀ(FormulaUtil.ᜀ(typeof(spr\u1B76), 0, A_3, A_4, A_5));
			ptg = FormulaUtil.ᜀ(formulaToken, new object[] { A_0, A_1 });
			num = 2;
			break;
		}
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
				num = 3;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0061;
			case 1:
				return ptg;
			case 2:
				return ptg;
			}
			if (A_0 >= 0)
			{
				num = 0;
			}
			else
			{
				FormulaToken formulaToken2 = spr\u25A0.ᜀ(FormulaUtil.ᜀ(typeof(spr\u25A0), 0, A_3, A_4, A_5));
				ptg = FormulaUtil.ᜀ(formulaToken2, new object[] { A_1 });
				num = 1;
			}
		}
		return ptg;
	}

	// Token: 0x0600236C RID: 9068 RVA: 0x0014AB14 File Offset: 0x00149B14
	private Ptg ᜀ(string A_0, string A_1, ParseParameters A_2, Dictionary<Type, sprᨳ> A_3, int A_4, ParseFormulaOptions A_5)
	{
		switch (0)
		{
		default:
		{
			Ptg ptg;
			for (;;)
			{
				IWorkbook workbook = A_2.Workbook;
				IWorksheet worksheet = A_2.Worksheet;
				int num = 7;
				for (;;)
				{
					INamedRange namedRange;
					INamedRange namedRange2;
					switch (num)
					{
					case 0:
						if (worksheet == null)
						{
							num = 11;
							continue;
						}
						num = 12;
						continue;
					case 1:
					{
						int index = namedRange.Index;
						FormulaToken formulaToken = spr\u25A0.ᜀ(FormulaUtil.ᜀ(typeof(spr\u25A0), 0, A_3, A_4, A_5));
						ptg = FormulaUtil.ᜀ(formulaToken, new object[] { index });
						num = 4;
						continue;
					}
					case 2:
						num = 14;
						continue;
					case 3:
						namedRange = workbook.Names[A_1];
						num = 5;
						continue;
					case 4:
						return ptg;
					case 5:
						goto IL_00E0;
					case 6:
						goto IL_01CF;
					case 7:
						if (A_0 != null)
						{
							num = 2;
							continue;
						}
						goto IL_01CF;
					case 8:
						if (true)
						{
						}
						if (namedRange != null)
						{
							goto IL_00E0;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return ptg;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 9:
						if (namedRange != null)
						{
							num = 1;
							continue;
						}
						return ptg;
					case 10:
						worksheet = workbook.Worksheets[A_0];
						num = 6;
						continue;
					case 11:
						num = 13;
						continue;
					case 12:
						namedRange2 = ((XlsWorksheet)worksheet).Names[A_1];
						goto IL_0128;
					case 13:
						namedRange2 = null;
						goto IL_0128;
					case 14:
						if (A_0.Length > 0)
						{
							num = 10;
							continue;
						}
						goto IL_01CF;
					}
					break;
					IL_00E0:
					ptg = null;
					num = 9;
					continue;
					IL_0128:
					namedRange = namedRange2;
					num = 8;
					continue;
					IL_01CF:
					num = 0;
				}
			}
			return ptg;
		}
		}
	}

	// Token: 0x0600236D RID: 9069 RVA: 0x0014AD14 File Offset: 0x00149D14
	private bool ᜀ(IWorkbook A_0, string A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					if (A_0.Worksheets[A_1] != null)
					{
						num = 5;
						continue;
					}
					return true;
				}
				break;
			case 1:
				if (A_1.Length == 0)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				num = 0;
				continue;
			case 2:
				goto IL_00A0;
			case 4:
				num = 1;
				continue;
			case 5:
				goto IL_006F;
			}
			if (A_1 == null)
			{
				return false;
			}
			num = 4;
		}
		IL_006F:
		return false;
		IL_00A0:
		return false;
	}

	// Token: 0x0600236E RID: 9070 RVA: 0x0014ADC8 File Offset: 0x00149DC8
	private Ptg ᜀ(ExcelFunction A_0, Dictionary<Type, sprᨳ> A_1, int A_2, ParseFormulaOptions A_3, ParseParameters A_4)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u1B43 spr_u1B;
			for (;;)
			{
				spr_u1B = null;
				List<int> list = this.ᜀ(A_3, A_1, A_4, A_0);
				int num2 = 6;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						goto IL_011A;
					case 2:
						goto IL_0095;
					case 3:
						return spr_u1B;
					case 4:
						return spr_u1B;
					case 5:
						this.ᜅ.ᜀ(RecordTableEnumerator.b("欻䰽⼿ⱁ⍃晅⥇㡉⭋㭍㵏㝑㩓≕⭗穙㉛⭝ൟaţᑥ䡧౩\u036bᱭ偯ᑱųᡵ᭷\u0e79ᕻᅽ\uee7f뢁ꒃ", num) + A_0, null);
						num2 = 2;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011A;
						default:
						{
							if (false)
							{
							}
							if (FormulaUtil.FunctionIdToParamCount.TryGetValue(A_0, out num3))
							{
								num2 = 0;
								continue;
							}
							int num4 = FormulaUtil.ᜀ(typeof(spr\u231A), 0, A_1, A_2, A_3);
							FormulaToken formulaToken = spr\u231A.ᜀ(num4);
							spr_u1B = (spr\u1B43)FormulaUtil.ᜀ(formulaToken, A_0);
							spr_u1B.ᜀ((byte)(list.Count - 1));
							num2 = 3;
							continue;
						}
						}
						break;
					}
					break;
					IL_0095:
					int num5 = FormulaUtil.ᜀ(typeof(spr\u1B43), 0, A_1, A_2, A_3);
					FormulaToken formulaToken2 = spr\u1B43.ᜀ(num5);
					spr_u1B = (spr\u1B43)FormulaUtil.ᜀ(formulaToken2, A_0);
					num2 = 4;
					continue;
					IL_011A:
					if (num3 == list.Count - 1)
					{
						goto IL_0095;
					}
					num2 = 5;
				}
			}
			return spr_u1B;
		}
		}
	}

	// Token: 0x0600236F RID: 9071 RVA: 0x0014AF58 File Offset: 0x00149F58
	private Ptg ᜀ(Dictionary<Type, sprᨳ> A_0, int A_1, ParseFormulaOptions A_2, ParseParameters A_3, sprᯡ A_4)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			List<int> list;
			for (;;)
			{
				list = this.ᜀ(A_2, A_0, A_3, ExcelFunction.IF);
				int num2 = list.Count - 1;
				int num3 = 24;
				for (;;)
				{
					int num4;
					int num5;
					sprᯡ sprᯡ;
					int num6;
					int num7;
					int num8;
					Ptg ptg;
					bool flag;
					switch (num3)
					{
					case 0:
						num4 += A_4.GetSize(A_3.Version);
						num3 = 25;
						continue;
					case 1:
						num3 = 16;
						continue;
					case 2:
						num5 = 0;
						goto IL_019E;
					case 3:
						sprᯡ = this.ᜇ.Pop();
						sprᯡ.ᜁ(4);
						num4 += sprᯡ.GetSize(A_3.Version);
						num3 = 14;
						continue;
					case 4:
						goto IL_0173;
					case 5:
						num3 = 2;
						continue;
					case 6:
						if (A_4 != null)
						{
							num3 = 15;
							continue;
						}
						goto IL_0290;
					case 7:
						if (A_4 != null)
						{
							num3 = 0;
							continue;
						}
						goto IL_030C;
					case 8:
						goto IL_0290;
					case 9:
						if (num2 != 3)
						{
							num3 = 5;
							continue;
						}
						num3 = 20;
						continue;
					case 10:
						if (sprᯡ != null)
						{
							num3 = 17;
							continue;
						}
						goto IL_00C9;
					case 11:
						goto IL_00C9;
					case 12:
						if (num2 < 2)
						{
							num3 = 4;
							continue;
						}
						goto IL_0110;
					case 13:
						if (num2 == 3)
						{
							num3 = 21;
							continue;
						}
						goto IL_0418;
					case 14:
						goto IL_0372;
					case 15:
						this.ᜆ.Add(A_4);
						num3 = 8;
						continue;
					case 16:
						num6 = 0;
						goto IL_0234;
					case 17:
						this.ᜆ.Add(sprᯡ);
						num3 = 11;
						continue;
					case 18:
						num6 = 8;
						goto IL_0234;
					case 19:
						goto IL_02F5;
					case 20:
						num5 = this.ᜀ(num7, list[3], A_3) + 4;
						goto IL_019E;
					case 21:
						ptg = FormulaUtil.ᜀ(FormulaToken.tAttr, new object[] { num8, 3 });
						this.ᜆ.Add(ptg);
						num3 = 19;
						continue;
					case 22:
						if (!flag)
						{
							num3 = 1;
							continue;
						}
						num3 = 18;
						continue;
					case 23:
						if (this.ᜇ.Count > 0)
						{
							num3 = 3;
							continue;
						}
						goto IL_0372;
					case 24:
						if (num2 <= 3)
						{
							num3 = 26;
							continue;
						}
						goto IL_0173;
					case 25:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A3;
						default:
							if (false)
							{
							}
							goto IL_030C;
						}
						break;
					case 26:
						num3 = 12;
						continue;
					case 27:
						goto IL_0110;
					}
					break;
					IL_00C9:
					num3 = 13;
					continue;
					IL_0110:
					int num9 = list[1];
					num7 = list[2];
					int num10 = this.ᜀ(num9, list[2], A_3) + 4;
					num3 = 9;
					continue;
					IL_0173:
					this.ᜅ.ᜀ(RecordTableEnumerator.b("@ㅂ≄㉆⑈⹊⍌㭎煐げ㩔≖㝘⽚絜㥞\u0e60ᅢ䕤\u2e66⽨䭪୬\u1a6eὰ\u1072ŴṶᙸᕺ嵼ቾ\uf480\uf082\uf184Ꞇ\ueb88\uee8a권붎놐ﲒ\ue794랖ꪘ떚", num), null);
					num3 = 27;
					continue;
					IL_01A3:
					num3 = 23;
					continue;
					IL_019E:
					num4 = num5;
					sprᯡ = null;
					goto IL_01A3;
					IL_0234:
					num8 = num6;
					ptg = FormulaUtil.ᜀ(FormulaToken.tAttr, new object[]
					{
						num8,
						num4 + 3
					});
					this.ᜆ.Insert(num7, ptg);
					num3 = 6;
					continue;
					IL_0290:
					num3 = 10;
					continue;
					IL_030C:
					ptg = FormulaUtil.ᜀ(FormulaToken.tAttr, new object[] { 2, num10 });
					this.ᜆ.Insert(num9, ptg);
					num7++;
					flag = (A_2 & ParseFormulaOptions.InArray) == ParseFormulaOptions.None;
					num3 = 22;
					continue;
					IL_0372:
					if (true)
					{
					}
					num3 = 7;
				}
			}
			IL_02F5:
			IL_0418:
			int num11 = FormulaUtil.ᜀ(typeof(spr\u231A), 1, A_0, A_1, A_2);
			FormulaToken formulaToken = spr\u231A.ᜀ(num11);
			spr\u1B43 spr_u1B = (spr\u1B43)FormulaUtil.ᜀ(formulaToken, ExcelFunction.IF);
			spr_u1B.ᜀ((byte)(list.Count - 1));
			return spr_u1B;
		}
		}
	}

	// Token: 0x06002370 RID: 9072 RVA: 0x0014B3BC File Offset: 0x0014A3BC
	private Ptg ᜀ(Dictionary<Type, sprᨳ> A_0, int A_1, ParseFormulaOptions A_2, ParseParameters A_3, bool A_4)
	{
		int num = 15;
		int num3;
		int index;
		for (;;)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IWorksheet worksheet = A_3.Worksheet;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num3 == -1)
							{
								num2 = 2;
								continue;
							}
							num2 = 1;
							continue;
						case 1:
							goto IL_011C;
						case 2:
							if (true)
							{
							}
							num2 = 8;
							continue;
						case 3:
							goto IL_019E;
						case 4:
							if (A_4)
							{
								num2 = 9;
								continue;
							}
							this.ᜅ.ᜀ(this.ᜅ.ᜎ() + RecordTableEnumerator.b("敄⹆㩈╊橌㭎煐げ\u2054\u2456ⵘ㑚ぜ罞ݠᙢ\u0b64ѦᵨɪɬŮ彰", num), null);
							num2 = 3;
							continue;
						case 5:
							num2 = 4;
							continue;
						case 6:
							if (!FormulaUtil.ᜀ(this.ᜅ.ᜎ(), A_3.Workbook, out num3, out index))
							{
								num2 = 5;
								continue;
							}
							goto IL_019E;
						case 7:
							goto IL_019E;
						case 8:
							goto IL_0097;
						case 9:
						{
							INamedRange namedRange = this.ᜈ.Names.Add(this.ᜅ.ᜎ());
							(namedRange as XlsName).IsFunction = true;
							index = namedRange.Index;
							num3 = -1;
							num2 = 7;
							continue;
						}
						}
						break;
						IL_019E:
						num2 = 0;
					}
				}
				IL_011C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0132;
				}
				break;
			}
		}
		IL_0097:
		Ptg ptg = FormulaUtil.ᜀ(FormulaToken.tName1, new object[] { index });
		goto IL_01CA;
		IL_0132:
		if (false)
		{
		}
		ptg = FormulaUtil.ᜀ(FormulaToken.tNameX1, new object[] { num3, index });
		IL_01CA:
		Ptg ptg2 = ptg;
		this.ᜆ.Add(ptg2);
		List<int> list = this.ᜀ(A_2, A_0, A_3, ExcelFunction.CustomFunction);
		int num4 = FormulaUtil.ᜀ(typeof(spr\u231A), 1, A_0, A_1, A_2);
		FormulaToken formulaToken = spr\u231A.ᜀ(num4);
		spr\u231A spr_u231A = (spr\u231A)FormulaUtil.ᜀ(formulaToken, ExcelFunction.CustomFunction);
		spr_u231A.ᜀ((byte)list.Count);
		return spr_u231A;
	}

	// Token: 0x06002371 RID: 9073 RVA: 0x0014B5F4 File Offset: 0x0014A5F4
	private int ᜀ(int A_0, int A_1, ParseParameters A_2)
	{
		int num = 6;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_0 >= A_1)
				{
					num2 = 3;
					continue;
				}
				int num3 = 0;
				int num4 = A_0;
				num2 = 6;
				continue;
			}
			case 1:
			{
				int num3;
				return num3;
			}
			case 3:
				goto IL_00BB;
			case 4:
				goto IL_00C7;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BB;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 6:
				goto IL_00C7;
			case 7:
			{
				int num4;
				if (num4 >= A_1)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				Ptg ptg = this.ᜆ[num4];
				int num3;
				num3 += ptg.GetSize(A_2.Version);
				num4++;
				num2 = 4;
				continue;
			}
			}
			if (A_0 >= 0)
			{
				num2 = 5;
				continue;
			}
			break;
			IL_00C7:
			num2 = 7;
		}
		IL_00BB:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唻洽㐿⍁㙃㉅᱇╉❋⭍㹏", num));
	}

	// Token: 0x06002372 RID: 9074 RVA: 0x0014B704 File Offset: 0x0014A704
	private List<int> ᜀ(ParseFormulaOptions A_0, Dictionary<Type, sprᨳ> A_1, ParseParameters A_2, ExcelFunction A_3)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			List<int> list;
			for (;;)
			{
				Dictionary<Type, sprᨳ> dictionary = FormulaUtil.\u1715[A_3];
				ParseFormulaOptions parseFormulaOptions = A_0;
				int num2 = 6;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_02FE;
					case 1:
						goto IL_0147;
					case 2:
						goto IL_01C8;
					case 3:
						if (true)
						{
						}
						goto IL_0215;
					case 4:
						goto IL_02C9;
					case 5:
						goto IL_01C8;
					case 6:
						if ((A_0 & ParseFormulaOptions.DataValidation) != ParseFormulaOptions.None)
						{
							num2 = 8;
							continue;
						}
						goto IL_0147;
					case 7:
						if (this.ᜇ.Count > 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_0169;
					case 8:
						dictionary = A_1;
						num2 = 1;
						continue;
					case 9:
						if ((A_0 & ParseFormulaOptions.RootLevel) != ParseFormulaOptions.None)
						{
							num2 = 20;
							continue;
						}
						goto IL_0215;
					case 10:
						if (this.ᜅ.ᜆ == FormulaToken.CloseParenthesis)
						{
							num2 = 13;
							continue;
						}
						this.ᜀ(Priority.None, dictionary, num3, parseFormulaOptions, A_2);
						num2 = 7;
						continue;
					case 11:
						if (this.ᜅ.ᜆ != FormulaToken.tParentheses)
						{
							num2 = 0;
							continue;
						}
						this.ᜅ.ᜋ();
						num3 = 0;
						list = new List<int>();
						list.Add(this.ᜆ.Count);
						num2 = 2;
						continue;
					case 12:
						goto IL_0245;
					case 13:
						goto IL_01F2;
					case 14:
						this.ᜅ.ᜋ();
						num2 = 12;
						continue;
					case 15:
						goto IL_0169;
					case 16:
					{
						sprᯡ sprᯡ = this.ᜇ.Pop();
						sprᯡ.ᜁ(true);
						this.ᜆ.Add(sprᯡ);
						num2 = 15;
						continue;
					}
					case 17:
						if (this.ᜅ.ᜆ != FormulaToken.Comma)
						{
							goto IL_0245;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017A;
						default:
							if (false)
							{
							}
							num2 = 14;
							continue;
						}
						break;
					case 18:
						this.ᜆ.Add(FormulaUtil.ᜀ(FormulaToken.tAttr, 1, 0));
						num2 = 4;
						continue;
					case 19:
						if (FormulaUtil.IndexOf(FormulaUtil.\u171B, A_3) != -1)
						{
							num2 = 18;
							continue;
						}
						goto IL_02C9;
					case 20:
						parseFormulaOptions--;
						num2 = 3;
						continue;
					}
					break;
					IL_0147:
					num2 = 9;
					continue;
					IL_017A:
					num2 = 17;
					continue;
					IL_0169:
					list.Add(this.ᜆ.Count);
					goto IL_017A;
					IL_01C8:
					num2 = 10;
					continue;
					IL_0215:
					parseFormulaOptions |= ParseFormulaOptions.ParseOperand;
					num2 = 19;
					continue;
					IL_0245:
					num3++;
					num2 = 5;
					continue;
					IL_02C9:
					this.ᜅ.ᜋ();
					num2 = 11;
				}
			}
			IL_01F2:
			this.ᜅ.ᜋ();
			return list;
			IL_02FE:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("电夷吹\u1b3b䨽怿❁㱃㉅㩇⭉⽋㩍灏㑑⅓㡕㭗⹙㕛ㅝ\u0e5f䉡գᑥཧὩū୭ṯٱݳ塵", num));
		}
		}
	}

	// Token: 0x06002373 RID: 9075 RVA: 0x0014BA20 File Offset: 0x0014AA20
	private Ptg ᜀ(FormulaToken A_0, ParseParameters A_1)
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
		string text = this.ᜅ.ᜎ();
		return FormulaUtil.ᜀ(A_0, new object[] { text, A_1.FormulaUtility });
	}

	// Token: 0x06002374 RID: 9076 RVA: 0x0014BA84 File Offset: 0x0014AA84
	private Ptg ᜀ(Dictionary<Type, sprᨳ> A_0, int A_1, ParseFormulaOptions A_2, IWorksheet A_3)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			Ptg ptg;
			for (;;)
			{
				IL_0058:
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_023C:
					num2 = FormulaUtil.ᜀ(typeof(spr\u23C7), 1, A_0, A_1, A_2);
					num3 = 6;
					break;
				case 1:
					goto IL_0078;
				default:
					goto IL_0078;
				}
				int num4;
				string text;
				for (;;)
				{
					IL_0019:
					sprẄ sprẄ;
					FormulaToken formulaToken;
					FormulaToken formulaToken2;
					switch (num3)
					{
					case 0:
						sprẄ.ᜂ(ushort.MaxValue);
						num3 = 11;
						continue;
					case 1:
						goto IL_014A;
					case 2:
						if (num4 != -1)
						{
							num3 = 12;
							continue;
						}
						num3 = 3;
						continue;
					case 3:
					{
						if (text.EndsWith(RecordTableEnumerator.b("所ᅂDņ案", num)))
						{
							num3 = 1;
							continue;
						}
						string text2 = this.ᜅ.ᜎ();
						ConstructorInfo constructorInfo = FormulaUtil.ErrorNameToConstructor[text2];
						ptg = (Ptg)constructorInfo.Invoke(new object[] { text2 });
						num3 = 4;
						continue;
					}
					case 4:
						goto IL_014F;
					case 5:
						formulaToken = spr\u23C7.ᜀ(num2);
						goto IL_01EC;
					case 6:
						if (A_3 == null)
						{
							num3 = 7;
							continue;
						}
						num3 = 5;
						continue;
					case 7:
						if (true)
						{
						}
						num3 = 8;
						continue;
					case 8:
						formulaToken = spr\u1B37.ᜀ(num2);
						goto IL_01EC;
					case 9:
						if (sprẄ != null)
						{
							num3 = 0;
							continue;
						}
						return ptg;
					case 10:
						return ptg;
					case 11:
						return ptg;
					case 12:
					{
						text = text.Substring(0, num4);
						text = text.Trim(new char[] { '\'' });
						int num5 = this.ᜈ.AddSheetReference(text);
						num2 = FormulaUtil.ᜀ(typeof(spr\u1B37), 1, A_0, A_1, A_2);
						formulaToken2 = spr\u1B37.ᜀ(num2);
						ptg = FormulaUtil.ᜁ(formulaToken2);
						((spr\u1B37)ptg).ᜂ((ushort)num5);
						num3 = 10;
						continue;
					}
					case 13:
						goto IL_014F;
					}
					goto IL_0058;
					IL_014F:
					sprẄ = ptg as sprẄ;
					num3 = 9;
					continue;
					IL_01EC:
					formulaToken2 = formulaToken;
					ptg = FormulaUtil.ᜁ(formulaToken2);
					num3 = 13;
				}
				IL_014A:
				goto IL_023C;
				IL_0078:
				if (false)
				{
				}
				ptg = null;
				text = this.ᜅ.ᜎ();
				num4 = text.LastIndexOf('!', text.Length - 2);
				num3 = 2;
				goto IL_0019;
			}
			return ptg;
		}
		}
	}

	// Token: 0x06002375 RID: 9077 RVA: 0x0014BD04 File Offset: 0x0014AD04
	public List<Ptg> ᜀ()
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
		return this.ᜆ;
	}

	// Token: 0x06002376 RID: 9078 RVA: 0x0014BD48 File Offset: 0x0014AD48
	public NumberFormatInfo ᜁ()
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
		return this.ᜅ.ᜍ();
	}

	// Token: 0x06002377 RID: 9079 RVA: 0x0014BD90 File Offset: 0x0014AD90
	public void ᜀ(NumberFormatInfo A_0)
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
		this.ᜅ.ᜀ(A_0);
	}

	// Token: 0x04001223 RID: 4643
	private const string ᜀ = "IF";

	// Token: 0x04001224 RID: 4644
	private const int ᜁ = 64;

	// Token: 0x04001225 RID: 4645
	private const int ᜂ = 256;

	// Token: 0x04001226 RID: 4646
	private const int ᜃ = 32738;

	// Token: 0x04001227 RID: 4647
	private const char ᜄ = '$';

	// Token: 0x04001228 RID: 4648
	private spr\u2291 ᜅ;

	// Token: 0x04001229 RID: 4649
	private List<Ptg> ᜆ;

	// Token: 0x0400122A RID: 4650
	private Stack<sprᯡ> ᜇ;

	// Token: 0x0400122B RID: 4651
	private XlsWorkbook ᜈ;
}
