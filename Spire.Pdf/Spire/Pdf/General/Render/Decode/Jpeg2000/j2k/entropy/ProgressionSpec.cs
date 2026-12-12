using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy
{
	// Token: 0x02000E70 RID: 3696
	public class ProgressionSpec : ModuleSpec
	{
		// Token: 0x06006D33 RID: 27955 RVA: 0x0058BD18 File Offset: 0x0058AD18
		public ProgressionSpec(int nt, int nc, byte type)
		{
			int num = 11;
			base..ctor(nt, nc, type);
			if (type != 1)
			{
				throw new ApplicationException(PdfNamedAction.b("삈\ue78a\ue18c\uea8e\uf690\uf292璉랖\uec98\ue89a\uf89c뾞캠얢薤쒦얨쪪\udeac\udcae醰\ue3b2잴\ud8b6\udeb8즺\ud8bc첾닀ꫂ\uaac4꧆髈믊\ua8cc곎\uf1d0\uf2d2", num));
			}
		}

		// Token: 0x06006D34 RID: 27956 RVA: 0x0058BD54 File Offset: 0x0058AD54
		public ProgressionSpec(int nt, int nc, int nl, IntegerSpec dls, byte type, ParameterList pl)
		{
			int num = 19;
			base..ctor(nt, nc, type);
			string parameter = pl.getParameter(PdfNamedAction.b("킐\ue392\ue194\uee96\ue998ﺚ", num));
			if (parameter == null)
			{
				int num2;
				if (pl.getParameter(PdfNamedAction.b("쎐\ue192杖ﺖ", num)) == null)
				{
					num2 = this.ᜀ(PdfNamedAction.b("\ue390\uf692\ue694", num));
				}
				else
				{
					num2 = this.ᜀ(PdfNamedAction.b("\ufd90\uf292\uec94\uf296\ueb98", num));
				}
				if (num2 == -1)
				{
					string text = PdfNamedAction.b("쒐ﶒﺔ練\uf698\uec9a\uf39c뾞토톢쪤삦\udba8캪\udeac\udcae\ud8b0\udcb2\udbb4鞶춸슺춼\udabe\ue1c0蓼\ue5c4\ue0c6", num) + parameter + PdfNamedAction.b("뚐", num);
					throw new ArgumentException(text);
				}
				this.setDefault(new Progression[]
				{
					new Progression(num2, 0, nc, 0, dls.Max + 1, nl)
				});
				return;
			}
			else
			{
				spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(parameter);
				byte b = 0;
				bool[] array = null;
				bool flag = false;
				int num3 = 0;
				ArrayList arrayList = ArrayList.Synchronized(new ArrayList(10));
				int num4 = 0;
				Progression progression = null;
				int num2;
				while (ᜁ.ᜃ())
				{
					string text2 = ᜁ.ᜄ();
					char c = text2[0];
					if (c == 't')
					{
						if (arrayList.Count > 0)
						{
							progression.ce = nc;
							progression.lye = nl;
							progression.re = dls.Max + 1;
							Progression[] array2 = new Progression[arrayList.Count];
							arrayList.CopyTo(array2);
							if (b == 0)
							{
								this.setDefault(array2);
							}
							else if (b == 2)
							{
								for (int i = array.Length - 1; i >= 0; i--)
								{
									if (array[i])
									{
										this.setTileDef(i, array2);
									}
								}
							}
						}
						arrayList.Clear();
						num3 = -1;
						flag = false;
						array = ModuleSpec.parseIdx(text2, this.nTiles);
						b = 2;
					}
					else if (flag)
					{
						try
						{
							num4 = int.Parse(text2);
							goto IL_04C8;
						}
						catch (FormatException)
						{
							throw new ArgumentException(PdfNamedAction.b("손\ue192杖\uf096\ueb98ﺚ\uee9c\uec9e좠첢쮤螦욨\ud9aa즬쪮쎰鎲운잶\udcb8\ud8ba풼\ud9be\ua8c0ꃂ꓄돆ꃈ\ua4caꏌ\uefce말닒ꛔ\uf7d6듘닚껜곞裠跢苤쟦駨諪鿬軮鳰雲致鋶诸裺쟼\udffe", num) + parameter);
						}
						goto IL_03B9;
						IL_04C8:
						switch (num3)
						{
						case 0:
							if (num4 >= 0)
							{
								if (num4 <= dls.Max + 1)
								{
									progression.rs = num4;
									break;
								}
							}
							throw new ArgumentException(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞펠욢횤\uf8a6\udaa8\udfaa첬\uddae얰鎲\udcb4\ud9b6馸鲺邼ﺾ뇀럂별럆곈\uecca\uedccꃎꇐ\ua7d2볔룖럘\ue1da\ufddc", num) + num4);
						case 1:
							if (num4 >= 0)
							{
								if (num4 <= nc)
								{
									progression.cs = num4;
									break;
								}
							}
							throw new ArgumentException(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞슠첢좤\ud7a6\uf6a8\ud8aa\ud9ac캮쎰잲閴\udeb6ힸ鮺骼銾胀돂뇄뻆마껊\ueacc\uefce뻐ꏒꇔ뻖뛘뗚\ue7dc\uffde", num) + num4);
						case 2:
							if (num4 < 0)
							{
								throw new ArgumentException(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞춠슢\udca4슦\udba8\uf4aa좬솮햰鎲\udcb4\ud9b6馸鲺邼ﺾ뇀럂별럆곈\uecca\uedccꃎꇐ\ua7d2볔룖럘\ue1da\ufddc", num) + num4);
							}
							if (num4 > nl)
							{
								num4 = nl;
							}
							progression.lye = num4;
							break;
						case 3:
							if (num4 < 0)
							{
								throw new ArgumentException(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞펠욢횤\uf8a6첨얪즬辮\ud8b0\uddb2閴邶钸諸춼쮾룀돂ꃄ\ue0c6\ue9c8\ua4ca뷌믎룐볒믔\uedd6律", num) + num4);
							}
							if (num4 > dls.Max + 1)
							{
								num4 = dls.Max + 1;
							}
							progression.re = num4;
							break;
						case 4:
							if (num4 < 0)
							{
								throw new ArgumentException(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞슠첢좤\ud7a6\uf6a8캪쎬쮮醰\udab2\udbb4鞶麸隺ﲼ쾾뗀뫂뗄ꋆ\ueec8\uebcaꋌ뿎ꗐ뫒뫔맖\ue3d8ﯚ", num) + num4);
							}
							if (num4 > nc)
							{
								num4 = nc;
							}
							progression.ce = num4;
							break;
						}
						if (num3 < 4)
						{
							num3++;
							flag = true;
							continue;
						}
						if (num3 == 4)
						{
							num3 = 0;
							flag = false;
							continue;
						}
						throw new ApplicationException(PdfNamedAction.b("풐\ue192\ue794\uf896\ueb98뮚\uf49c\uf19e膠횢횤욦캨캪趬삮ힰ鎲銴\uf6b6즸쾺쒼쾾꓀\ue4c2\ue5c4\ua8c6마뿊\ua4ccꃎ뿐\ue9d2\uf5d4", num) + parameter);
						IL_03B9:
						if (num2 == -1)
						{
							string text3 = PdfNamedAction.b("쒐ﶒﺔ練\uf698\uec9a\uf39c뾞토톢쪤삦\udba8캪\udeac\udcae\ud8b0\udcb2\udbb4鞶춸슺춼\udabe\ue1c0蓼\ue5c4\ue0c6", num) + parameter + PdfNamedAction.b("뚐", num);
							throw new ArgumentException(text3);
						}
						this.setDefault(new Progression[]
						{
							new Progression(num2, 0, nc, 0, dls.Max + 1, nl)
						});
						return;
					}
					else if (!flag)
					{
						num2 = this.ᜀ(text2);
						if (num2 == -1)
						{
							string text3 = PdfNamedAction.b("쒐ﶒﺔ練\uf698\uec9a\uf39c뾞토톢쪤삦\udba8캪\udeac\udcae\ud8b0\udcb2\udbb4鞶춸슺춼\udabe\ue1c0蓼\ue5c4\ue0c6", num) + text2 + PdfNamedAction.b("뚐", num);
							throw new ArgumentException(text3);
						}
						flag = true;
						num3 = 0;
						if (arrayList.Count == 0)
						{
							progression = new Progression(num2, 0, nc, 0, dls.Max + 1, nl);
						}
						else
						{
							progression = new Progression(num2, 0, nc, 0, dls.Max + 1, nl);
						}
						arrayList.Add(progression);
					}
				}
				if (arrayList.Count != 0)
				{
					progression.ce = nc;
					progression.lye = nl;
					progression.re = dls.Max + 1;
					Progression[] array2 = new Progression[arrayList.Count];
					arrayList.CopyTo(array2);
					if (b == 0)
					{
						this.setDefault(array2);
					}
					else if (b == 2)
					{
						for (int j = array.Length - 1; j >= 0; j--)
						{
							if (array[j])
							{
								this.setTileDef(j, array2);
							}
						}
					}
					if (this.getDefault() == null)
					{
						int num5 = 0;
						for (int k = nt - 1; k >= 0; k--)
						{
							for (int l = nc - 1; l >= 0; l--)
							{
								if (this.specValType[k][l] == 0)
								{
									num5++;
								}
							}
						}
						if (num5 != 0)
						{
							if (pl.getParameter(PdfNamedAction.b("쎐\ue192杖ﺖ", num)) == null)
							{
								num2 = this.ᜀ(PdfNamedAction.b("\ue390\uf692\ue694", num));
							}
							else
							{
								num2 = this.ᜀ(PdfNamedAction.b("\ufd90\uf292\uec94\uf296\ueb98", num));
							}
							if (num2 == -1)
							{
								string text3 = PdfNamedAction.b("쒐ﶒﺔ練\uf698\uec9a\uf39c뾞토톢쪤삦\udba8캪\udeac\udcae\ud8b0\udcb2\udbb4鞶춸슺춼\udabe\ue1c0蓼\ue5c4\ue0c6", num) + parameter + PdfNamedAction.b("뚐", num);
								throw new ArgumentException(text3);
							}
							this.setDefault(new Progression[]
							{
								new Progression(num2, 0, nc, 0, dls.Max + 1, nl)
							});
							return;
						}
						else
						{
							this.setDefault(this.getTileCompVal(0, 0));
							switch (this.specValType[0][0])
							{
							case 1:
							{
								for (int m = nt - 1; m >= 0; m--)
								{
									if (this.specValType[m][0] == 1)
									{
										this.specValType[m][0] = 0;
									}
								}
								this.compDef[0] = null;
								return;
							}
							case 2:
							{
								for (int n = nc - 1; n >= 0; n--)
								{
									if (this.specValType[0][n] == 2)
									{
										this.specValType[0][n] = 0;
									}
								}
								this.tileDef[0] = null;
								return;
							}
							case 3:
								this.specValType[0][0] = 0;
								this.tileCompVal[PdfNamedAction.b("\ue590ꎒ\uf694Ꞗ", num)] = null;
								break;
							default:
								return;
							}
						}
					}
					return;
				}
				if (pl.getParameter(PdfNamedAction.b("쎐\ue192杖ﺖ", num)) == null)
				{
					num2 = this.ᜀ(PdfNamedAction.b("\ue390\uf692\ue694", num));
					goto IL_03B9;
				}
				num2 = this.ᜀ(PdfNamedAction.b("\ufd90\uf292\uec94\uf296\ueb98", num));
				goto IL_03B9;
			}
		}

		// Token: 0x06006D35 RID: 27957 RVA: 0x0058C5D4 File Offset: 0x0058B5D4
		private int ᜀ(string A_0)
		{
			int num = 0;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return 2;
				case 1:
					if (A_0.Equals(PdfNamedAction.b("\u0e7d\uef7f\uf181\ua983\ue585\ue787\ue789ﲋ", num)))
					{
						num2 = 8;
						continue;
					}
					num2 = 4;
					continue;
				case 2:
					if (A_0.Equals(PdfNamedAction.b("౽\ue57f\uf181\ua983\uf685\ue787黎", num)))
					{
						num2 = 0;
						continue;
					}
					return -1;
				case 3:
					return 4;
				case 4:
					if (A_0.Equals(PdfNamedAction.b("ᵽ\uef7f\uef81\uf483ꮅ\uf887\ue589ﾋ", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_009E;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					default:
						goto IL_00E5;
					}
					break;
				case 6:
					if (A_0.Equals(PdfNamedAction.b("ች\ue17fﮁ\ue183\uf485", num)))
					{
						num2 = 9;
						continue;
					}
					num2 = 1;
					continue;
				case 8:
					return 3;
				case 9:
					return 0;
				}
				if (A_0.Equals(PdfNamedAction.b("౽\ue57f\uf181", num)))
				{
					num2 = 5;
					continue;
				}
				if (true)
				{
				}
				num2 = 6;
				continue;
				IL_009E:
				num2 = 2;
			}
			return 0;
			IL_00E5:
			if (false)
			{
			}
			return 1;
		}
	}
}
