using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.forwcomptransf
{
	// Token: 0x02000ED4 RID: 3796
	public class ForwCompTransfSpec : CompTransfSpec, FilterTypes
	{
		// Token: 0x06006ED0 RID: 28368 RVA: 0x0059D544 File Offset: 0x0059C544
		public ForwCompTransfSpec(int nt, int nc, byte type, AnWTFilterSpec wfs, ParameterList pl)
		{
			int num = 3;
			base..ctor(nt, nc, type);
			string parameter = pl.getParameter(PdfNamedAction.b("첀\ue082\uf184", num));
			if (parameter != null)
			{
				spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(parameter);
				byte b = 0;
				bool[] array = null;
				while (ᜁ.ᜃ())
				{
					string text = ᜁ.ᜄ();
					char c = text[0];
					if (c == 'c')
					{
						throw new ArgumentException(PdfNamedAction.b("슀\uec82\ue884\uf786\ue688\ue58a\ue88c\ue18e\ue590뎒\ue694\ue796ﲘ\uf89a\uf49c咽좠삢薤螦\ud9a8쪪\udfac캮\udcb0횲솴튶쮸좺鶼톾껀럂\ue5c4ꛆꗈꟊꋌ룎듐럒\uf5d4ꃖ냘꿚뗜\uffde웠컢\ua8e4蓦鷨쳪췬胮臰蟲鳴飶韸", num));
					}
					if (c == 't')
					{
						array = ModuleSpec.parseIdx(text, this.nTiles);
						if (b == 1)
						{
							b = 3;
						}
						else
						{
							b = 2;
						}
					}
					else
					{
						if (text.Equals(PdfNamedAction.b("\uee80\ue582\ue384", num)))
						{
							if (b == 0)
							{
								this.setDefault(PdfNamedAction.b("\uef80\uec82\ueb84\ue286", num));
							}
							else if (b == 2)
							{
								for (int i = array.Length - 1; i >= 0; i--)
								{
									if (array[i])
									{
										this.setTileDef(i, PdfNamedAction.b("\uef80\uec82\ueb84\ue286", num));
									}
								}
							}
						}
						else
						{
							if (!text.Equals(PdfNamedAction.b("\uee80\ued82", num)))
							{
								throw new ArgumentException(PdfNamedAction.b("얀\ue682\ue384\ue686ﲈ\ue78a歷꾎\ue190\uf292\ue794\uf696\uf498ﺚ\ue99c爵펠莢쪤솦覨쒪\uddac\udbae\ud8b0\udcb2\udbb4鞶\uf4b8\ud8ba즼龾꿀곂뇄\ue7c6믈껊껌ꃎ뛐뷒볔귖볘뿚\ue7dc\uffde", num) + parameter);
							}
							if (nc < 3)
							{
								throw new ArgumentException(PdfNamedAction.b("슀\ue282\ueb84\ue986\ue688ﾊ권搜\ue290\uf692떔\uf496\uf698\uf69a\ued9c\uf09e쾠욢쮤펦覨\udfaa\udfac캮\udfb0삲펴\ud8b6쮸횺\udcbc쮾\ua8c0곂ꯄ\ue7c6ꛈꗊ\uedcc껎\uf1d0뫒룔뛖뻘뻚\ufddc\ua8de裠韢跤쟦藨軪黬鳮퇰蟲鷴零韸\udbfa觼韾猀昂怄✆樈搊怌缎縐紒瀔礖洘栚", num));
							}
							if (b == 0)
							{
								this.setDefault(PdfNamedAction.b("\uf380\ue082\uf184", num));
							}
							else if (b == 2)
							{
								for (int j = array.Length - 1; j >= 0; j--)
								{
									if (array[j])
									{
										if (this.ᜀ(j, wfs) == 1)
										{
											this.setTileDef(j, PdfNamedAction.b("\uf380\ue082\uf184", num));
										}
										else
										{
											this.setTileDef(j, PdfNamedAction.b("\ue880\ue082\uf184", num));
										}
									}
								}
							}
						}
						b = 0;
						array = null;
					}
				}
				if (this.getDefault() == null)
				{
					this.setDefault(PdfNamedAction.b("\uef80\uec82\ueb84\ue286", num));
					for (int k = 0; k < nt; k++)
					{
						if (!this.isTileSpecified(k))
						{
							int[] array2 = new int[this.nComp];
							for (int l = 0; l < 3; l++)
							{
								AnWTFilter[][] array3 = (AnWTFilter[][])wfs.getTileCompVal(k, l);
								array2[l] = array3[0][0].FilterType;
							}
							bool flag = false;
							for (int m = 1; m < this.nComp; m++)
							{
								if (array2[m] != array2[0])
								{
									flag = true;
								}
							}
							if (flag)
							{
								this.setTileDef(k, PdfNamedAction.b("\uef80\uec82\ueb84\ue286", num));
							}
							else
							{
								AnWTFilter[][] array3 = (AnWTFilter[][])wfs.getTileCompVal(k, 0);
								if (array3[0][0].FilterType == 0)
								{
									this.setTileDef(k, PdfNamedAction.b("\ue880\ue082\uf184", num));
								}
								else
								{
									this.setTileDef(k, PdfNamedAction.b("\uf380\ue082\uf184", num));
								}
							}
						}
					}
				}
				for (int n = nt - 1; n >= 0; n--)
				{
					if (!((string)this.getTileDef(n)).Equals(PdfNamedAction.b("\uef80\uec82\ueb84\ue286", num)))
					{
						if (((string)this.getTileDef(n)).Equals(PdfNamedAction.b("\uf380\ue082\uf184", num)))
						{
							switch (this.ᜀ(n, wfs))
							{
							case 0:
								if (this.isTileSpecified(n))
								{
									throw new ArgumentException(PdfNamedAction.b("슀\ue282\ueb84\ue986\ue688ﾊ권搜\ue290\uf692떔얖\uda98쾚붜\ue89e좠힢춤螦邨펪骬辮ힰ\udab2\ud9b4쎶\udcb8즺鶼횾꿀\ue3c2뇄껆ꗈ껊\uedcc", num) + n);
								}
								this.setTileDef(n, PdfNamedAction.b("\ue880\ue082\uf184", num));
								break;
							case 1:
								break;
							default:
								throw new ArgumentException(PdfNamedAction.b("얀\ue682\ue384\ue686ﲈ\ue78a歷꾎\uf790朗璉\ue396ﲘ\ue99a붜\uf69e튠莢쮤좦\udda8讪\ue7acﾮ\uf4b0\uf4b2閴薶覸论趼龾뇀ꋂ럄돆\ue9c8苊\uedcc곎뻐뻒ꗔ믖냘뫚돜ꯞ", num));
							}
						}
						else
						{
							switch (this.ᜀ(n, wfs))
							{
							case 0:
								break;
							case 1:
								if (this.isTileSpecified(n))
								{
									throw new ArgumentException(PdfNamedAction.b("슀\ue282\ueb84\ue986\ue688ﾊ권搜\ue290\uf692떔\ude96\uda98쾚붜\ue89e좠힢춤螦쾨슪솬\udbae풰솲閴芶솸袺鶼횾꿀\ue3c2뇄껆ꗈ껊\uedcc", num) + n);
								}
								this.setTileDef(n, PdfNamedAction.b("\uf380\ue082\uf184", num));
								break;
							default:
								throw new ArgumentException(PdfNamedAction.b("얀\ue682\ue384\ue686ﲈ\ue78a歷꾎\uf790朗璉\ue396ﲘ\ue99a붜\uf69e튠莢쮤좦\udda8讪\ue7acﾮ\uf4b0\uf4b2閴薶覸论趼龾뇀ꋂ럄돆\ue9c8苊\uedcc곎뻐뻒ꗔ믖냘뫚돜ꯞ", num));
							}
						}
					}
				}
				return;
			}
			if (nc < 3)
			{
				this.setDefault(PdfNamedAction.b("\uef80\uec82\ueb84\ue286", num));
				return;
			}
			if (pl.getBooleanParameter(PdfNamedAction.b("\ued80\uec82\uf684\uf486\ue588\uee8aﺌﲎ", num)))
			{
				this.setDefault(PdfNamedAction.b("\uf380\ue082\uf184", num));
				return;
			}
			int[] array4 = new int[this.nComp];
			for (int num2 = 0; num2 < 3; num2++)
			{
				AnWTFilter[][] array5 = (AnWTFilter[][])wfs.getCompDef(num2);
				array4[num2] = array5[0][0].FilterType;
			}
			bool flag2 = false;
			for (int num3 = 1; num3 < 3; num3++)
			{
				if (array4[num3] != array4[0])
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				this.setDefault(PdfNamedAction.b("\uef80\uec82\ueb84\ue286", num));
			}
			else
			{
				AnWTFilter[][] array5 = (AnWTFilter[][])wfs.getCompDef(0);
				if (array5[0][0].FilterType == 0)
				{
					this.setDefault(PdfNamedAction.b("\ue880\ue082\uf184", num));
				}
				else
				{
					this.setDefault(PdfNamedAction.b("\uf380\ue082\uf184", num));
				}
			}
			for (int num4 = 0; num4 < nt; num4++)
			{
				int[] array6 = new int[this.nComp];
				for (int num5 = 0; num5 < 3; num5++)
				{
					AnWTFilter[][] array7 = (AnWTFilter[][])wfs.getTileCompVal(num4, num5);
					array6[num5] = array7[0][0].FilterType;
				}
				bool flag3 = false;
				for (int num6 = 1; num6 < this.nComp; num6++)
				{
					if (array6[num6] != array6[0])
					{
						flag3 = true;
					}
				}
				if (flag3)
				{
					this.setTileDef(num4, PdfNamedAction.b("\uef80\uec82\ueb84\ue286", num));
				}
				else
				{
					AnWTFilter[][] array7 = (AnWTFilter[][])wfs.getTileCompVal(num4, 0);
					if (array7[0][0].FilterType == 0)
					{
						this.setTileDef(num4, PdfNamedAction.b("\ue880\ue082\uf184", num));
					}
					else
					{
						this.setTileDef(num4, PdfNamedAction.b("\uf380\ue082\uf184", num));
					}
				}
			}
		}

		// Token: 0x06006ED1 RID: 28369 RVA: 0x0059DD20 File Offset: 0x0059CD20
		private int ᜀ(int A_0, AnWTFilterSpec A_1)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int[] array;
				for (;;)
				{
					array = new int[this.nComp];
					int num2 = 0;
					int num3 = 8;
					for (;;)
					{
						AnWTFilter[][] array2;
						int num4;
						switch (num3)
						{
						case 0:
							goto IL_0080;
						case 1:
							num3 = 6;
							continue;
						case 2:
						{
							bool flag = true;
							num3 = 0;
							continue;
						}
						case 3:
							array2 = (AnWTFilter[][])A_1.getCompDef(num2);
							num3 = 16;
							continue;
						case 4:
						{
							bool flag = false;
							num4 = 1;
							num3 = 7;
							continue;
						}
						case 5:
							goto IL_014D;
						case 6:
						{
							bool flag;
							if (flag)
							{
								num3 = 11;
								continue;
							}
							goto IL_020F;
						}
						case 7:
							goto IL_0194;
						case 8:
							goto IL_014D;
						case 9:
							if (array[num4] != array[0])
							{
								num3 = 2;
								continue;
							}
							goto IL_0080;
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0117;
							default:
								if (false)
								{
								}
								if (num4 >= this.nComp)
								{
									num3 = 1;
									continue;
								}
								num3 = 9;
								continue;
							}
							break;
						case 11:
							goto IL_00FC;
						case 12:
							goto IL_01ED;
						case 13:
							goto IL_0194;
						case 14:
							if (A_0 == -1)
							{
								num3 = 3;
								continue;
							}
							if (true)
							{
							}
							array2 = (AnWTFilter[][])A_1.getTileCompVal(A_0, num2);
							num3 = 12;
							continue;
						case 15:
							if (num2 >= this.nComp)
							{
								num3 = 4;
								continue;
							}
							num3 = 14;
							continue;
						case 16:
							goto IL_0117;
						}
						break;
						IL_0080:
						num4++;
						num3 = 13;
						continue;
						IL_014D:
						num3 = 15;
						continue;
						IL_0194:
						num3 = 10;
						continue;
						IL_01ED:
						array[num2] = array2[0][0].FilterType;
						num2++;
						num3 = 5;
						continue;
						IL_0117:
						goto IL_01ED;
					}
				}
				IL_00FC:
				throw new ArgumentException(PdfNamedAction.b("욄\ue686\ue788ꮊ\ue38c\ue08e\ue590뎒\ue094\ue496ﲘ뮚ﺜ\uf09e철펢쪤즦첨얪\ud9ac辮얰솲풴\ud9b6쪸\uddba튼춾곀ꋂ뇄껆ꛈꗊ\uedcc룎말뛒믔\uf7d6뫘듚냜꿞軠跢胤触鷨飪췬诮黰폲鯴飶跸\udbfa裼賾搀⌂焄漆氈⬊縌渎簐瘒㔔焖瀘眚検稞匠倢", num));
				IL_020F:
				return array[0];
			}
			}
		}
	}
}
