using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k
{
	// Token: 0x0200018E RID: 398
	public class StringSpec : ModuleSpec
	{
		// Token: 0x06000B6C RID: 2924 RVA: 0x000C25AC File Offset: 0x000C15AC
		public StringSpec(int nt, int nc, byte type)
			: base(nt, nc, type)
		{
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000C25C4 File Offset: 0x000C15C4
		public StringSpec(int nt, int nc, byte type, string optName, string[] list, ParameterList pl)
		{
			int num = 17;
			base..ctor(nt, nc, type);
			string text = pl.getParameter(optName);
			bool flag = false;
			if (text != null)
			{
				spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(text);
				byte b = 0;
				bool[] array = null;
				bool[] array2 = null;
				while (ᜁ.ᜃ())
				{
					string text2 = ᜁ.ᜄ();
					char c = text2[0];
					if (c != 'c')
					{
						if (c == 't')
						{
							array = ModuleSpec.parseIdx(text2, this.nTiles);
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
							flag = false;
							for (int i = list.Length - 1; i >= 0; i--)
							{
								if (text2.ToUpper().Equals(list[i].ToUpper()))
								{
									flag = true;
								}
							}
							if (!flag)
							{
								throw new ArgumentException(PdfNamedAction.b("쮎\uf490\uf592\uf494\ue296\uf598\uef9a붜\uef9e삠톢쒤쪦첨\udfaa좬\uddae醰\udcb2펴鞶횸쮺즼횾껀귂\ue5c4\ueac6", num) + optName + PdfNamedAction.b("꾎ﾐﲒ\ue194랖\ueb98ﺚﺜ\uf09e욠춢첤\udda6첨쾪鞬辮", num) + text2);
							}
							if (b == 0)
							{
								this.setDefault(text2);
							}
							else if (b == 2)
							{
								for (int j = array.Length - 1; j >= 0; j--)
								{
									if (array[j])
									{
										this.setTileDef(j, text2);
									}
								}
							}
							else if (b == 1)
							{
								for (int k = array2.Length - 1; k >= 0; k--)
								{
									if (array2[k])
									{
										this.setCompDef(k, text2);
									}
								}
							}
							else
							{
								for (int l = array.Length - 1; l >= 0; l--)
								{
									for (int m = array2.Length - 1; m >= 0; m--)
									{
										if (array[l] && array2[m])
										{
											this.setTileCompVal(l, m, text2);
										}
									}
								}
							}
							b = 0;
							array = null;
							array2 = null;
						}
					}
					else
					{
						array2 = ModuleSpec.parseIdx(text2, this.nComp);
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
					int num2 = 0;
					for (int n = nt - 1; n >= 0; n--)
					{
						for (int num3 = nc - 1; num3 >= 0; num3--)
						{
							if (this.specValType[n][num3] == 0)
							{
								num2++;
							}
						}
					}
					if (num2 != 0)
					{
						text = pl.DefaultParameterList.getParameter(optName);
						for (int num4 = list.Length - 1; num4 >= 0; num4--)
						{
							if (text.ToUpper().Equals(list[num4].ToUpper()))
							{
								flag = true;
							}
						}
						if (!flag)
						{
							throw new ArgumentException(PdfNamedAction.b("쮎\uf490\uf592\uf494\ue296\uf598\uef9a붜\uef9e삠톢쒤쪦첨\udfaa좬\uddae醰\udcb2펴鞶횸쮺즼횾껀귂\ue5c4\ueac6", num) + optName + PdfNamedAction.b("꾎ﾐﲒ\ue194랖\ueb98ﺚﺜ\uf09e욠춢첤\udda6첨쾪鞬辮", num) + text);
						}
						this.setDefault(text);
						return;
					}
					else
					{
						this.setDefault(this.getSpec(0, 0));
						switch (this.specValType[0][0])
						{
						case 1:
						{
							for (int num5 = nt - 1; num5 >= 0; num5--)
							{
								if (this.specValType[num5][0] == 1)
								{
									this.specValType[num5][0] = 0;
								}
							}
							this.compDef[0] = null;
							return;
						}
						case 2:
						{
							for (int num6 = nc - 1; num6 >= 0; num6--)
							{
								if (this.specValType[0][num6] == 2)
								{
									this.specValType[0][num6] = 0;
								}
							}
							this.tileDef[0] = null;
							return;
						}
						case 3:
							this.specValType[0][0] = 0;
							this.tileCompVal[PdfNamedAction.b("ﮎꆐ\uf092ꖔ", num)] = null;
							break;
						default:
							return;
						}
					}
				}
				return;
			}
			text = pl.DefaultParameterList.getParameter(optName);
			for (int num7 = list.Length - 1; num7 >= 0; num7--)
			{
				if (text.ToUpper().Equals(list[num7].ToUpper()))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw new ArgumentException(PdfNamedAction.b("쮎\uf490\uf592\uf494\ue296\uf598\uef9a붜\uef9e삠톢쒤쪦첨\udfaa좬\uddae醰\udcb2펴鞶횸쮺즼횾껀귂\ue5c4\ueac6", num) + optName + PdfNamedAction.b("꾎ﾐﲒ\ue194랖\ueb98ﺚﺜ\uf09e욠춢첤\udda6첨쾪鞬辮", num) + text);
			}
			this.setDefault(text);
		}
	}
}
