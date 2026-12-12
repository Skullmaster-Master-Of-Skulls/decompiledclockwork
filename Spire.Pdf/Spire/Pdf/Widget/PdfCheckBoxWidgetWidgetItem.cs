using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents loaded check box item.
	/// </summary>
	// Token: 0x0200007E RID: 126
	public class PdfCheckBoxWidgetWidgetItem : PdfStateWidgetItem
	{
		// Token: 0x060003DA RID: 986 RVA: 0x000820E0 File Offset: 0x000810E0
		internal PdfCheckBoxWidgetWidgetItem(PdfStyledFieldWidget A_0, int A_1, spr\u1C3E A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x060003DB RID: 987 RVA: 0x000820F8 File Offset: 0x000810F8
		private void ᜀ(bool A_0)
		{
			int num = 16;
			for (;;)
			{
				for (;;)
				{
					string text = PdfStateFieldWidget.ᜀ(base.Dictionary, base.CrossTable);
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (A_0)
							{
								num2 = 3;
								continue;
							}
							spr\u2017 spr_u = spr\u202B.ᜂ(base.Parent.Dictionary.ᜈ(PdfNamedAction.b("\ud88d", num))) as spr\u2017;
							num2 = 2;
							continue;
						}
						case 1:
							goto IL_0135;
						case 2:
						{
							spr\u2017 spr_u;
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num2 = 5;
								continue;
							}
							goto IL_013A;
						}
						case 3:
							(base.Parent as PdfCheckBoxWidgetFieldWidget).ᜀ(this, text, A_0);
							base.Parent.Dictionary.ᜀ(PdfNamedAction.b("\ud88d", num), text);
							base.Dictionary.ᜁ(PdfNamedAction.b("쾍쎏", num), new spr\u2017(text));
							num2 = 1;
							continue;
						case 4:
							if (true)
							{
							}
							base.Parent.Dictionary.ᜇ(PdfNamedAction.b("\ud88d", num));
							num2 = 6;
							continue;
						case 5:
							num2 = 7;
							continue;
						case 6:
							goto IL_013A;
						case 7:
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
								spr\u2017 spr_u;
								if (text == spr_u.ᜅ())
								{
									num2 = 4;
									continue;
								}
								goto IL_013A;
							}
							}
							break;
						case 8:
							goto IL_0171;
						}
						break;
						IL_013A:
						base.Dictionary.ᜁ(PdfNamedAction.b("쾍쎏", num), new spr\u2017(PdfNamedAction.b("속\uf68f\uf491", num)));
						num2 = 8;
					}
				}
			}
			IL_0135:
			IL_0171:
			base.Parent.Changed = true;
		}
	}
}
