using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization
{
	// Token: 0x02000CFE RID: 3326
	public class QuantStepSizeSpec : ModuleSpec
	{
		// Token: 0x060064D1 RID: 25809 RVA: 0x005052DC File Offset: 0x005042DC
		public QuantStepSizeSpec(int nt, int nc, byte type)
			: base(nt, nc, type)
		{
		}

		// Token: 0x060064D2 RID: 25810 RVA: 0x005052F4 File Offset: 0x005042F4
		public QuantStepSizeSpec(int nt, int nc, byte type, ParameterList pl)
		{
			int num = 19;
			base..ctor(nt, nc, type);
			string parameter = pl.getParameter(PdfNamedAction.b("삐\ue092\ue194\uf296\ue998", num));
			if (parameter == null)
			{
				throw new ArgumentException(PdfNamedAction.b("삐\ue092\ue194\uf296\ue998뮚\uf29c\uef9e햠쪢쪤즦覨얪슬\udbae醰삲어튶\udab8튺\udbbc횾꓀Ꟃ", num));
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
						float num2;
						try
						{
							num2 = float.Parse(text);
							goto IL_00E2;
						}
						catch (FormatException)
						{
							throw new ArgumentException(PdfNamedAction.b("펐\uf292\uf194랖\ue998漢\uef9cﺞ철욢톤슦\udba8讪쮬삮쎰鎲颴\ue6b6쪸쾺\ud8bc쾾\ue1c0곂뗄돆ꃈ\ua4caꏌ\uefce\uebd0\uf3d2", num) + text);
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
						if (num2 <= 0f)
						{
							throw new ArgumentException(PdfNamedAction.b("\udf90ﲒ\ue794殺\uf898\uf79a\uf49c\ue59e쒠잢薤얦좨\ud8aa좬辮슰잲킴잶馸횺좼첾뗀\ue3c2Ꞔꋆ\ue9c8믊ꋌ볎룐\ua7d2볔ꇖ볘ﯚ\ue7dc\uffde", num) + num2);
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
					this.setDefault(float.Parse(pl.DefaultParameterList.getParameter(PdfNamedAction.b("삐\ue092\ue194\uf296\ue998", num))));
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
					this.tileCompVal[PdfNamedAction.b("\ue590ꎒ\uf694Ꞗ", num)] = null;
					break;
				default:
					return;
				}
			}
		}
	}
}
