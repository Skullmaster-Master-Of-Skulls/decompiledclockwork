using System;

namespace Spire.Pdf.General.Paper.Base
{
	// Token: 0x02000D41 RID: 3393
	[Flags]
	internal enum XmlDoccumentTextHandling
	{
		// Token: 0x04004D75 RID: 19829
		None = 0,
		// Token: 0x04004D76 RID: 19830
		Text = 1,
		// Token: 0x04004D77 RID: 19831
		SignificantWhitespace = 2,
		// Token: 0x04004D78 RID: 19832
		Whitespace = 4,
		// Token: 0x04004D79 RID: 19833
		TextAndSignificant = 3,
		// Token: 0x04004D7A RID: 19834
		TextAndSignificantAndIgnorable = 7
	}
}
