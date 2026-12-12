using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CED RID: 3309
	[Serializable]
	public class StringFormatException : ArgumentException
	{
		// Token: 0x06006463 RID: 25699 RVA: 0x004FE69C File Offset: 0x004FD69C
		public StringFormatException()
		{
		}

		// Token: 0x06006464 RID: 25700 RVA: 0x004FE6B0 File Offset: 0x004FD6B0
		public StringFormatException(string s)
			: base(s)
		{
		}
	}
}
