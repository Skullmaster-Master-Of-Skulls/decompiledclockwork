using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc
{
	// Token: 0x02000D96 RID: 3478
	[Serializable]
	public class ICCProfileInvalidException : ICCProfileException
	{
		// Token: 0x06006846 RID: 26694 RVA: 0x00547FB0 File Offset: 0x00546FB0
		internal ICCProfileInvalidException(string A_0)
			: base(A_0)
		{
		}

		// Token: 0x06006847 RID: 26695 RVA: 0x00547FC4 File Offset: 0x00546FC4
		internal ICCProfileInvalidException()
		{
			int num = 2;
			base..ctor(PdfNamedAction.b("\ue97f\ue181\ue783ꚅ\uf887\uf889\ue38b\ue88d憐ﺑ\uf193뚕\uf197\ue999벛\uf79d캟풡얣쪥솧캩", num));
		}
	}
}
