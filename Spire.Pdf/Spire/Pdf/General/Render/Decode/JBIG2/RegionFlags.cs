using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.JBIG2
{
	// Token: 0x02000D31 RID: 3377
	public class RegionFlags : JBIG2BaseFlags
	{
		// Token: 0x06006653 RID: 26195 RVA: 0x0052B1F8 File Offset: 0x0052A1F8
		public override void setFlags(int flagsAsInt)
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.flagsAsInt = flagsAsInt;
			this.flags.Add(PdfNamedAction.b("㭽\ud87f횁솃풅욇쮉삋톍펏\udd91\ud993풕톗풙\udd9b쪝\ue99f\ueda1\ueaa3殮\ue7a7睊\ue9abﲭ\uf1af\ue6b1\ufbb3\ue4b5", num), flagsAsInt & 7);
		}

		// Token: 0x04004CFD RID: 19709
		private byte \u25D9\u00AC\u00AE\u009F;

		// Token: 0x04004CFE RID: 19710
		public const string EXTERNAL_COMBINATION_OPERATOR = "EXTERNAL_COMBINATION_OPERATOR";
	}
}
