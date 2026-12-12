using System;

namespace System.IO.Compression
{
	// Token: 0x0200042B RID: 1067
	internal interface IFileFormatReader
	{
		// Token: 0x060027FD RID: 10237
		bool ReadHeader(InputBuffer input);

		// Token: 0x060027FE RID: 10238
		bool ReadFooter(InputBuffer input);

		// Token: 0x060027FF RID: 10239
		void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy);

		// Token: 0x06002800 RID: 10240
		void Validate();
	}
}
