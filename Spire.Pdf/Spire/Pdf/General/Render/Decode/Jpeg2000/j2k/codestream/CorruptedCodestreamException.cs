using System;
using System.IO;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream
{
	// Token: 0x02000ED3 RID: 3795
	[Serializable]
	public class CorruptedCodestreamException : IOException
	{
		// Token: 0x06006ECE RID: 28366 RVA: 0x0059D51C File Offset: 0x0059C51C
		public CorruptedCodestreamException()
		{
		}

		// Token: 0x06006ECF RID: 28367 RVA: 0x0059D530 File Offset: 0x0059C530
		public CorruptedCodestreamException(string s)
			: base(s)
		{
		}
	}
}
