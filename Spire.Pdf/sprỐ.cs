using System;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Core;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020006FB RID: 1787
internal class sprỐ : sprᡐ
{
	// Token: 0x0600348D RID: 13453 RVA: 0x002AFF30 File Offset: 0x002AEF30
	public sprỐ(byte[] A_0, EmfPlusMetafileDataType A_1, sprᰅ A_2)
		: base(A_0)
	{
		this.ᜁ = A_2;
		this.ᜀ = A_1;
	}

	// Token: 0x0600348E RID: 13454 RVA: 0x002AFF54 File Offset: 0x002AEF54
	protected override spr᪑ ᜀ()
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			spr\u18A9 spr_u18A;
			spr\u24A6 spr_u24A;
			for (;;)
			{
				sprᝈ sprᝈ = new sprᝈ();
				sprᝈ.ᜀ(MetafileRenderingModeCore.Vector);
				sprᝈ.ᜀ(EmfPlusDualRenderingModeCore.EmfPlus);
				sprᤔ sprᤔ = new sprᤔ();
				spr_u18A = spr\u18A9.ᜀ(base.ᜃ(), sprᤔ);
				spr_u24A = spr_u18A.ᜁ(spr_u18A.ᜁ().ᜌ(), sprᝈ);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AF;
					case 1:
						goto IL_00AD;
					case 2:
						if (true)
						{
						}
						if (sprᤔ.ᜃ())
						{
							num2 = 4;
							continue;
						}
						goto IL_00AF;
					case 3:
						if (spr\u25FD.ᜁ(spr_u24A.ᜀ(), null))
						{
							num2 = 5;
							continue;
						}
						goto IL_0124;
					case 4:
						this.ᜁ.ᜀ(PdfNamedAction.b("캊\ue08c\ued8e\uf490\uf792\uf194\uf296ﶘ뮚\uf09c爵햠슢쎤캦얨캪趬첮\udeb0\uddb2솴횶킸햺캼龾꿀곂뇄\ue7c6뫈뻊뷌뿎뻐ꇒꇔ닖뷘ﯚ꿜뫞苠賢韤菦髨엪", num));
						num2 = 0;
						continue;
					case 5:
						spr_u24A.ᜀ(new spr\u25FD());
						goto IL_00A1;
					}
					break;
					IL_00A1:
					num2 = 1;
					continue;
					IL_00AF:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A1;
					default:
						if (false)
						{
						}
						num2 = 3;
						break;
					}
				}
			}
			IL_00AD:
			IL_0124:
			spr_u24A.ᜀ().ᜀ(spr_u18A.ᜁ().ᜍ().X, spr_u18A.ᜁ().ᜍ().Y, MatrixOrder.Append);
			return spr_u24A;
		}
		}
	}

	// Token: 0x040028B6 RID: 10422
	private new readonly EmfPlusMetafileDataType ᜀ;

	// Token: 0x040028B7 RID: 10423
	private readonly sprᰅ ᜁ;
}
