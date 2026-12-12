using System;

namespace Spire.Pdf.General.Paper.Drawing.Fonts.EmbeddedOpenType.LzComp
{
	// Token: 0x02000010 RID: 16
	internal enum RleDecoderState
	{
		// Token: 0x0400008A RID: 138
		Initial,
		// Token: 0x0400008B RID: 139
		Normal,
		// Token: 0x0400008C RID: 140
		SeenEscape,
		// Token: 0x0400008D RID: 141
		NeedBytes
	}
}
