using System;

namespace System.IO.Compression
{
	// Token: 0x0200042A RID: 1066
	internal interface IFileFormatWriter
	{
		// Token: 0x060027FA RID: 10234
		byte[] GetHeader();

		// Token: 0x060027FB RID: 10235
		void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy);

		// Token: 0x060027FC RID: 10236
		byte[] GetFooter();
	}
}
