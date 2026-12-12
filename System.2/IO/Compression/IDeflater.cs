using System;

namespace System.IO.Compression
{
	// Token: 0x0200041E RID: 1054
	internal interface IDeflater : IDisposable
	{
		// Token: 0x06002763 RID: 10083
		bool NeedsInput();

		// Token: 0x06002764 RID: 10084
		void SetInput(byte[] inputBuffer, int startIndex, int count);

		// Token: 0x06002765 RID: 10085
		int GetDeflateOutput(byte[] outputBuffer);

		// Token: 0x06002766 RID: 10086
		bool Finish(byte[] outputBuffer, out int bytesRead);
	}
}
