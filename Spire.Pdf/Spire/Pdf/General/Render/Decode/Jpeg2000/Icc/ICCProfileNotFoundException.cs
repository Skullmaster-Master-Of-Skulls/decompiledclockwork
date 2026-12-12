using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc
{
	// Token: 0x02000D8E RID: 3470
	[Serializable]
	public class ICCProfileNotFoundException : ICCProfileException
	{
		// Token: 0x060067F1 RID: 26609 RVA: 0x00544F68 File Offset: 0x00543F68
		internal ICCProfileNotFoundException(string A_0)
			: base(A_0)
		{
		}

		// Token: 0x060067F2 RID: 26610 RVA: 0x00544F7C File Offset: 0x00543F7C
		internal ICCProfileNotFoundException()
		{
			int num = 12;
			base..ctor(PdfNamedAction.b("\ue489\ue38b꺍憐\uf191\uf793뚕\ue897\ue899\uf39b\uf89d즟캡솣蚥솧쒩貫잭\uddaf펱펳펵", num));
		}
	}
}
