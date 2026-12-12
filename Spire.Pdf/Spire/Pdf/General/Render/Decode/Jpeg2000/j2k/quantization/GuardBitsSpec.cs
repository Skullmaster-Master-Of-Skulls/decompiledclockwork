using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization
{
	// Token: 0x02000D01 RID: 3329
	public class GuardBitsSpec : ModuleSpec
	{
		// Token: 0x060064D4 RID: 25812 RVA: 0x00505754 File Offset: 0x00504754
		public GuardBitsSpec(int nt, int nc, byte type)
			: base(nt, nc, type)
		{
		}

		// Token: 0x060064D5 RID: 25813 RVA: 0x0050576C File Offset: 0x0050476C
		public GuardBitsSpec(int nt, int nc, byte type, ParameterList pl)
		{
			int num = 14;
			base..ctor(nt, nc, type);
			string parameter = pl.getParameter(PdfNamedAction.b("\udd8b\ue98d\ue58f\uf391\ue693\uf295잗\uf899\uf59b\uea9d펟", num));
			if (parameter == null)
			{
				throw new ArgumentException(PdfNamedAction.b("\udd8b\ue98d\ue58f\uf391\ue693\uf295잗\uf899\uf59b\uea9d펟芡쮣횥\udca7쎩쎫삭邯\udcb1\udbb3습颷즹첻\udbbdꎿꯁꋃ꿅귇껉", num));
			}
			spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(parameter);
			byte b = 0;
			bool[] array = null;
			bool[] array2 = null;
			while (ᜁ.ᜃ())
			{
				string text = ᜁ.ᜄ().ToLower();
				char c = text[0];
				if (c != 'c')
				{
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
						int num2;
						try
						{
							num2 = int.Parse(text);
							goto IL_00E2;
						}
						catch (FormatException)
						{
							throw new ArgumentException(PdfNamedAction.b("캋\uef8d\uf48f늑\ue493\uf795\uea97ﮙ\uf19bﮝ풟잡횣蚥캧얩\udeab躭鶯\ue3b1펳쎵\ud9b7좹\ud8bb\ue1bdꊿꯁ냃뗅\ue8c7ꗉ볋뫍맏뷑뫓\uf6d5\ue2d7龎", num) + text);
						}
						goto IL_0119;
						IL_0320:
						b = 0;
						array = null;
						array2 = null;
						continue;
						IL_0119:
						for (int i = array.Length - 1; i >= 0; i--)
						{
							if (array[i])
							{
								this.setTileDef(i, num2);
							}
						}
						goto IL_0320;
						IL_00E2:
						if ((float)num2 <= 0f)
						{
							throw new ArgumentException(PdfNamedAction.b("쮋ﮍ\uf18f\ue091\uf093뚕流\uf399\ue89b\ued9d肟풡얣쪥\udda7쾩貫쎭얯솱삳隵\udab7\udfb9鲻캽꾿뇁귃닅ꇇ볉꧋\ueecd\ueacf\uf2d1", num) + num2);
						}
						if (b == 0)
						{
							this.setDefault(num2);
							goto IL_0320;
						}
						if (b == 2)
						{
							goto IL_0119;
						}
						if (b == 1)
						{
							for (int j = array2.Length - 1; j >= 0; j--)
							{
								if (array2[j])
								{
									this.setCompDef(j, num2);
								}
							}
							goto IL_0320;
						}
						for (int k = array.Length - 1; k >= 0; k--)
						{
							for (int l = array2.Length - 1; l >= 0; l--)
							{
								if (array[k] && array2[l])
								{
									this.setTileCompVal(k, l, num2);
								}
							}
						}
						goto IL_0320;
					}
				}
				else
				{
					array2 = ModuleSpec.parseIdx(text, this.nComp);
					if (b == 2)
					{
						b = 3;
					}
					else
					{
						b = 1;
					}
				}
			}
			if (this.getDefault() == null)
			{
				int num3 = 0;
				for (int m = nt - 1; m >= 0; m--)
				{
					for (int n = nc - 1; n >= 0; n--)
					{
						if (this.specValType[m][n] == 0)
						{
							num3++;
						}
					}
				}
				if (num3 != 0)
				{
					this.setDefault(int.Parse(pl.DefaultParameterList.getParameter(PdfNamedAction.b("\udd8b\ue98d\ue58f\uf391\ue693\uf295잗\uf899\uf59b\uea9d펟", num))));
					return;
				}
				this.setDefault(this.getTileCompVal(0, 0));
				switch (this.specValType[0][0])
				{
				case 1:
				{
					for (int num4 = nt - 1; num4 >= 0; num4--)
					{
						if (this.specValType[num4][0] == 1)
						{
							this.specValType[num4][0] = 0;
						}
					}
					this.compDef[0] = null;
					return;
				}
				case 2:
				{
					for (int num5 = nc - 1; num5 >= 0; num5--)
					{
						if (this.specValType[0][num5] == 2)
						{
							this.specValType[0][num5] = 0;
						}
					}
					this.tileDef[0] = null;
					return;
				}
				case 3:
					this.specValType[0][0] = 0;
					this.tileCompVal[PdfNamedAction.b("\uf88b뺍\uf38fꊑ", num)] = null;
					break;
				default:
					return;
				}
			}
		}
	}
}
