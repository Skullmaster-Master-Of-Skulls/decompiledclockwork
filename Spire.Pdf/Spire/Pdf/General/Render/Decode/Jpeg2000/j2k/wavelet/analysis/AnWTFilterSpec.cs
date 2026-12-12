using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D17 RID: 3351
	public class AnWTFilterSpec : ModuleSpec
	{
		// Token: 0x0600656F RID: 25967 RVA: 0x0050AFA8 File Offset: 0x00509FA8
		public AnWTFilterSpec(int nt, int nc, byte type, QuantTypeSpec qts, ParameterList pl)
		{
			int num = 15;
			base..ctor(nt, nc, type);
			pl.checkList('F', ParameterList.toNameArray(AnWTFilter.ParameterInfo));
			string parameter = pl.getParameter(PdfNamedAction.b("쮌\ue98e\uf890ﾒ\ue194\uf296\ueb98\ue89a", num));
			bool flag = true;
			if (parameter != null)
			{
				spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(parameter);
				byte b = 0;
				bool[] array = null;
				bool[] array2 = null;
				while (ᜁ.ᜃ())
				{
					string text = ᜁ.ᜄ();
					char c = text[0];
					if (c <= 'W')
					{
						if (c != 'C')
						{
							if (c == 'T')
							{
								goto IL_05D0;
							}
							if (c != 'W')
							{
								goto IL_01C8;
							}
							goto IL_073F;
						}
					}
					else if (c != 'c')
					{
						if (c == 't')
						{
							goto IL_05D0;
						}
						if (c != 'w')
						{
							goto IL_01C8;
						}
						goto IL_073F;
					}
					array2 = ModuleSpec.parseIdx(text, this.nComp);
					if (b == 2)
					{
						b = 3;
						continue;
					}
					b = 1;
					continue;
					IL_01C8:
					throw new ArgumentException(PdfNamedAction.b("쾌\uee8e\uf590뎒\uf694\uf896\uf798\ue89a\ue99c\ued9e풠삢톤캦욨얪趬즮\udeb0솲閴잶\ud8b8즺\udcbc튾꓀럂ꃄ뗆\uf3c8\uebca", num) + text);
					IL_05D0:
					array = ModuleSpec.parseIdx(text, this.nTiles);
					if (b == 1)
					{
						b = 3;
						continue;
					}
					b = 2;
					continue;
					IL_073F:
					if (pl.getBooleanParameter(PdfNamedAction.b("\ue18c\ue08e\ue290\ue092璉\uf296\uea98\ue89a", num)) && text.ToUpper().Equals(PdfNamedAction.b("戴뚎\ue990꒒", num).ToUpper()))
					{
						throw new ArgumentException(PdfNamedAction.b("캌\uee8eﾐﶒ杖\ue396릘\uee9a\uee9c爵膠춢쪤즦覨\ud9aa좬\ud9ae풰솲운\udeb6\udbb8ힺ\ud8bc龾뛀ꋂ도ꋆꗈ껊만\uefceꗐꇒ듔맖\uaad8뷚닜귞賠쏢鋤軦鷨菪췬죮\udcf0鿲髴蓶諸韺飼賾爀␂┄栆礈缊搌怎缐", num));
					}
					AnWTFilter[][] array3 = this.ᜀ(text);
					if (b == 0)
					{
						this.setDefault(array3);
					}
					else if (b == 2)
					{
						for (int i = array.Length - 1; i >= 0; i--)
						{
							if (array[i])
							{
								this.setTileDef(i, array3);
							}
						}
					}
					else if (b == 1)
					{
						for (int j = array2.Length - 1; j >= 0; j--)
						{
							if (array2[j])
							{
								this.setCompDef(j, array3);
							}
						}
					}
					else
					{
						for (int k = array.Length - 1; k >= 0; k--)
						{
							for (int l = array2.Length - 1; l >= 0; l--)
							{
								if (array[k] && array2[l])
								{
									this.setTileCompVal(k, l, array3);
								}
							}
						}
					}
					b = 0;
					array = null;
					array2 = null;
				}
				if (this.getDefault() == null)
				{
					int num2 = 0;
					for (int m = nt - 1; m >= 0; m--)
					{
						for (int n = nc - 1; n >= 0; n--)
						{
							if (this.specValType[m][n] == 0)
							{
								num2++;
							}
						}
					}
					if (num2 != 0)
					{
						if (((string)qts.getDefault()).Equals(PdfNamedAction.b("ﾌ\uea8e\ue790\uf692\ue794\ue496\uf098連\uf19c爵", num)))
						{
							this.setDefault(this.ᜀ(PdfNamedAction.b("戴몎\ue990ꂒ", num)));
						}
						else
						{
							this.setDefault(this.ᜀ(PdfNamedAction.b("戴뚎\ue990꒒", num)));
						}
					}
					else
					{
						this.setDefault(this.getTileCompVal(0, 0));
						switch (this.specValType[0][0])
						{
						case 1:
						{
							for (int num3 = nt - 1; num3 >= 0; num3--)
							{
								if (this.specValType[num3][0] == 1)
								{
									this.specValType[num3][0] = 0;
								}
							}
							this.compDef[0] = null;
							break;
						}
						case 2:
						{
							for (int num4 = nc - 1; num4 >= 0; num4--)
							{
								if (this.specValType[0][num4] == 2)
								{
									this.specValType[0][num4] = 0;
								}
							}
							this.tileDef[0] = null;
							break;
						}
						case 3:
							this.specValType[0][0] = 0;
							this.tileCompVal[PdfNamedAction.b("歷뾎\uf290ꎒ", num)] = null;
							break;
						}
					}
				}
				for (int num5 = nt - 1; num5 >= 0; num5--)
				{
					for (int num6 = nc - 1; num6 >= 0; num6--)
					{
						if (((string)qts.getTileCompVal(num5, num6)).Equals(PdfNamedAction.b("ﾌ\uea8e\ue790\uf692\ue794\ue496\uf098連\uf19c爵", num)))
						{
							if (!this.isReversible(num5, num6))
							{
								if (flag)
								{
									throw new ArgumentException(string.Concat(new object[]
									{
										PdfNamedAction.b("쮌\ue68e\ufd90\ue792\uf094\ue596릘\uf49aﮜ뾞햠쪢즤슦蒨좪슬슮솰\udcb2\udbb4튶ힸ쾺鶼鞾", num),
										num5,
										PdfNamedAction.b("ꆌ", num),
										num6,
										PdfNamedAction.b("ꒌ꾎\uf590ﲒ\uf094\ue496릘\uf59a\uf29c\ueb9e膠슢즤쮦욨\udcaa趬\uddae풰얲킴얶쪸튺\udfbc펾꓀\ue3c2듄닆\ua8c8ꗊ만ꛎꯐ닒ꇔ뻖뛘뗚\uf3dc\uffde닠鏢胤蓦胨跪铬쿮훰\udef2ꓴ菶胸诺飼\udffe搀笂甄栆簈攊椌樎甐㐒㔔砖欘㬚㨜㈞瀠圢尤圦䰨ପ䤬䨮䌰娲䌴制崸\u1c3a吼儾慀㝂ⵄ≆楈⡊≌≎㱐㉒㭔㍖祘㝚㑜ㅞѠ䵢", num)
									}));
								}
								this.setTileCompVal(num5, num6, this.ᜀ(PdfNamedAction.b("戴몎\ue990ꂒ", num)));
							}
						}
						else if (this.isReversible(num5, num6))
						{
							if (flag)
							{
								throw new ArgumentException(string.Concat(new object[]
								{
									PdfNamedAction.b("쮌\ue68e\ufd90\ue792\uf094\ue596릘\uf49aﮜ뾞햠쪢즤슦蒨좪슬슮솰\udcb2\udbb4튶ힸ쾺鶼鞾", num),
									num5,
									PdfNamedAction.b("ꆌ", num),
									num6,
									PdfNamedAction.b("ꒌ꾎\uf590ﲒ\uf094\ue496릘\uf59a\uf29c\ueb9e膠슢즤쮦욨\udcaa趬솮\udeb0\uddb2颴얶\udcb8춺\ud8bc춾닀ꫂꟄꯆ곈\uebca볌뫎냐뷒ꇔ뻖ꏘ뫚\ua9dc뛞軠跢쯤쟦뫨鯪裬賮飰闲賴ퟶ\udef8훺과课砀猂怄✆笈渊笌樎挐怒簔甖甘縚㨜㼞䠠䴢Ԥ匦䄨个ബ䰮帰帲場嘶圸强ᴼ匾⡀ⵂ⁄", num)
								}));
							}
							this.setTileCompVal(num5, num6, this.ᜀ(PdfNamedAction.b("戴뚎\ue990꒒", num)));
						}
					}
				}
				return;
			}
			if (pl.getBooleanParameter(PdfNamedAction.b("\ue18c\ue08e\ue290\ue092璉\uf296\uea98\ue89a", num)))
			{
				this.setDefault(this.ᜀ(PdfNamedAction.b("戴몎\ue990ꂒ", num)));
				return;
			}
			for (int num7 = nt - 1; num7 >= 0; num7--)
			{
				for (int num8 = nc - 1; num8 >= 0; num8--)
				{
					switch (qts.getSpecValType(num7, num8))
					{
					case 0:
						if (this.getDefault() == null)
						{
							if (pl.getBooleanParameter(PdfNamedAction.b("\ue18c\ue08e\ue290\ue092璉\uf296\uea98\ue89a", num)))
							{
								this.setDefault(this.ᜀ(PdfNamedAction.b("戴몎\ue990ꂒ", num)));
							}
							if (((string)qts.getDefault()).Equals(PdfNamedAction.b("ﾌ\uea8e\ue790\uf692\ue794\ue496\uf098連\uf19c爵", num)))
							{
								this.setDefault(this.ᜀ(PdfNamedAction.b("戴몎\ue990ꂒ", num)));
							}
							else
							{
								this.setDefault(this.ᜀ(PdfNamedAction.b("戴뚎\ue990꒒", num)));
							}
						}
						this.specValType[num7][num8] = 0;
						break;
					case 1:
						if (!this.isCompSpecified(num8))
						{
							if (((string)qts.getCompDef(num8)).Equals(PdfNamedAction.b("ﾌ\uea8e\ue790\uf692\ue794\ue496\uf098連\uf19c爵", num)))
							{
								this.setCompDef(num8, this.ᜀ(PdfNamedAction.b("戴몎\ue990ꂒ", num)));
							}
							else
							{
								this.setCompDef(num8, this.ᜀ(PdfNamedAction.b("戴뚎\ue990꒒", num)));
							}
						}
						this.specValType[num7][num8] = 1;
						break;
					case 2:
						if (!this.isTileSpecified(num7))
						{
							if (((string)qts.getTileDef(num7)).Equals(PdfNamedAction.b("ﾌ\uea8e\ue790\uf692\ue794\ue496\uf098連\uf19c爵", num)))
							{
								this.setTileDef(num7, this.ᜀ(PdfNamedAction.b("戴몎\ue990ꂒ", num)));
							}
							else
							{
								this.setTileDef(num7, this.ᜀ(PdfNamedAction.b("戴뚎\ue990꒒", num)));
							}
						}
						this.specValType[num7][num8] = 2;
						break;
					case 3:
						if (!this.isTileCompSpecified(num7, num8))
						{
							if (((string)qts.getTileCompVal(num7, num8)).Equals(PdfNamedAction.b("ﾌ\uea8e\ue790\uf692\ue794\ue496\uf098連\uf19c爵", num)))
							{
								this.setTileCompVal(num7, num8, this.ᜀ(PdfNamedAction.b("戴몎\ue990ꂒ", num)));
							}
							else
							{
								this.setTileCompVal(num7, num8, this.ᜀ(PdfNamedAction.b("戴뚎\ue990꒒", num)));
							}
						}
						this.specValType[num7][num8] = 3;
						break;
					default:
						throw new ArgumentException(PdfNamedAction.b("\ud88c\ue18e\ue290\ue692\ue594\ue796\uf698\ue99a\ue99c爵얠莢횤\ud7a6첨좪쒬즮\ud8b0킲풴쎶킸풺펼龾뗀뫂뗄ꋆ", num));
					}
				}
			}
		}

		// Token: 0x06006570 RID: 25968 RVA: 0x0050B96C File Offset: 0x0050A96C
		private AnWTFilter[][] ᜀ(string A_0)
		{
			int num = 15;
			AnWTFilter[][] array;
			for (;;)
			{
				array = new AnWTFilter[2][];
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 2;
						continue;
					case 1:
						goto IL_00EC;
					case 2:
						if (A_0.ToUpper().Equals(PdfNamedAction.b("戴몎\ue990ꂒ", num).ToUpper()))
						{
							num3 = 7;
							continue;
						}
						num3 = 6;
						continue;
					case 3:
						if (num2 >= 2)
						{
							goto IL_00FB;
						}
						array[num2] = new AnWTFilter[1];
						num2++;
						num3 = 4;
						continue;
					case 4:
						goto IL_00EC;
					case 5:
						goto IL_0082;
					case 6:
						if (true)
						{
						}
						if (A_0.ToUpper().Equals(PdfNamedAction.b("戴뚎\ue990꒒", num).ToUpper()))
						{
							num3 = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FB;
						default:
							goto IL_0141;
						}
						break;
					case 7:
						goto IL_00BA;
					}
					break;
					IL_00EC:
					num3 = 3;
					continue;
					IL_00FB:
					num3 = 0;
				}
			}
			IL_0082:
			array[0][0] = new AnWTFilterFloatLift9x7();
			array[1][0] = new AnWTFilterFloatLift9x7();
			return array;
			IL_00BA:
			array[0][0] = new AnWTFilterIntLift5x3();
			array[1][0] = new AnWTFilterIntLift5x3();
			return array;
			IL_0141:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("쎌\ue08eﾐ뎒\udf94잖\udc98\udc9a붜궞醠鎢閤螦\ud9a8쪪\udfac\udbae醰者閴톶킸ힺ즼\udabe돀蓼\ue5c4", num) + A_0);
		}

		// Token: 0x06006571 RID: 25969 RVA: 0x0050BADC File Offset: 0x0050AADC
		public virtual int getWTDataType(int t, int c)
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
			AnWTFilter[][] array = (AnWTFilter[][])this.getSpec(t, c);
			return array[0][0].DataType;
		}

		// Token: 0x06006572 RID: 25970 RVA: 0x0050BB30 File Offset: 0x0050AB30
		public virtual AnWTFilter[] getHFilters(int t, int c)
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
			AnWTFilter[][] array = (AnWTFilter[][])this.getSpec(t, c);
			return array[0];
		}

		// Token: 0x06006573 RID: 25971 RVA: 0x0050BB7C File Offset: 0x0050AB7C
		public virtual AnWTFilter[] getVFilters(int t, int c)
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
			AnWTFilter[][] array = (AnWTFilter[][])this.getSpec(t, c);
			return array[1];
		}

		// Token: 0x06006574 RID: 25972 RVA: 0x0050BBC8 File Offset: 0x0050ABC8
		public override string ToString()
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = "";
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						PdfNamedAction.b("\uea83튅\ue187\ue689\ue98bﶍ궏", num),
						this.nTiles,
						PdfNamedAction.b("躃\ue885쮇\ue589\ue18bﺍ궏", num),
						this.nComp,
						PdfNamedAction.b("躃貅", num)
					});
					int num2 = 0;
					int num3 = 9;
					for (;;)
					{
						int num4;
						AnWTFilter[][] array;
						int num6;
						switch (num3)
						{
						case 0:
							if (num4 >= array[0].Length)
							{
								num3 = 4;
								continue;
							}
							text = text + PdfNamedAction.b("ꒃ", num) + array[0][num4];
							num4++;
							num3 = 13;
							continue;
						case 1:
							goto IL_020D;
						case 2:
							goto IL_0227;
						case 3:
						{
							int num5;
							if (num5 >= array[1].Length)
							{
								num3 = 14;
								continue;
							}
							text = text + PdfNamedAction.b("ꒃ", num) + array[1][num5];
							num5++;
							num3 = 11;
							continue;
						}
						case 4:
						{
							if (true)
							{
							}
							text += PdfNamedAction.b("躃辅\ude87낉", num);
							int num5 = 0;
							num3 = 7;
							continue;
						}
						case 5:
							if (num2 < this.nTiles)
							{
								num6 = 0;
								num3 = 6;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_020D;
							default:
								if (false)
								{
								}
								num3 = 15;
								continue;
							}
							break;
						case 6:
							goto IL_0201;
						case 7:
							goto IL_02C9;
						case 8:
							goto IL_0201;
						case 9:
							goto IL_0227;
						case 10:
							goto IL_02F2;
						case 11:
							goto IL_02C9;
						case 12:
							num2++;
							num3 = 2;
							continue;
						case 13:
							goto IL_02F2;
						case 14:
							text += PdfNamedAction.b("躃", num);
							num6++;
							num3 = 8;
							continue;
						case 15:
							return text;
						}
						break;
						IL_020D:
						if (num6 >= this.nComp)
						{
							num3 = 12;
							continue;
						}
						array = (AnWTFilter[][])this.getSpec(num2, num6);
						object obj2 = text;
						text = string.Concat(new object[]
						{
							obj2,
							PdfNamedAction.b("것\uf285늇", num),
							num2,
							PdfNamedAction.b("ꢃ\ue585늇", num),
							num6,
							PdfNamedAction.b("궃貅", num)
						});
						text += PdfNamedAction.b("趃캅늇", num);
						num4 = 0;
						num3 = 10;
						continue;
						IL_0201:
						num3 = 1;
						continue;
						IL_0227:
						num3 = 5;
						continue;
						IL_02C9:
						num3 = 3;
						continue;
						IL_02F2:
						num3 = 0;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06006575 RID: 25973 RVA: 0x0050BEF8 File Offset: 0x0050AEF8
		public virtual bool isReversible(int t, int c)
		{
			for (;;)
			{
				AnWTFilter[] hfilters = this.getHFilters(t, c);
				AnWTFilter[] vfilters = this.getVFilters(t, c);
				int num = hfilters.Length - 1;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E9;
					case 1:
						num2 = 7;
						continue;
					case 2:
						if (hfilters[num].Reversible)
						{
							num2 = 1;
							continue;
						}
						return false;
					case 3:
						return true;
					case 4:
						goto IL_00AA;
					case 5:
						if (true)
						{
						}
						goto IL_00AA;
					case 6:
						if (num >= 0)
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
								num2 = 2;
								continue;
							}
						}
						num2 = 3;
						continue;
					case 7:
						if (!vfilters[num].Reversible)
						{
							num2 = 0;
							continue;
						}
						num--;
						num2 = 5;
						continue;
					}
					break;
					IL_00AA:
					num2 = 6;
				}
			}
			return false;
			IL_00E9:
			return false;
		}

		// Token: 0x04004B77 RID: 19319
		private byte \u2460\u009F\u009E\u009F;

		// Token: 0x04004B78 RID: 19320
		private bool \u2609\u0095\u0083\u00A6;

		// Token: 0x04004B79 RID: 19321
		private const string ᜀ = "w5x3";

		// Token: 0x04004B7A RID: 19322
		private const string ᜁ = "w9x7";
	}
}
