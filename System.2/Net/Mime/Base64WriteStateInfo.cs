using System;

namespace System.Net.Mime
{
	// Token: 0x0200023D RID: 573
	internal class Base64WriteStateInfo : WriteStateInfoBase
	{
		// Token: 0x060015A6 RID: 5542 RVA: 0x000705D6 File Offset: 0x0006E7D6
		internal Base64WriteStateInfo()
		{
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x000705DE File Offset: 0x0006E7DE
		internal Base64WriteStateInfo(int bufferSize, byte[] header, byte[] footer, int maxLineLength, int mimeHeaderLength)
			: base(bufferSize, header, footer, maxLineLength, mimeHeaderLength)
		{
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x000705ED File Offset: 0x0006E7ED
		// (set) Token: 0x060015A9 RID: 5545 RVA: 0x000705F5 File Offset: 0x0006E7F5
		internal int Padding { get; set; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x000705FE File Offset: 0x0006E7FE
		// (set) Token: 0x060015AB RID: 5547 RVA: 0x00070606 File Offset: 0x0006E806
		internal byte LastBits { get; set; }
	}
}
