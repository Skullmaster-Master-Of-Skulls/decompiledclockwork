using System;

namespace System.IO.Compression
{
	// Token: 0x0200041F RID: 1055
	internal interface IInflater : IDisposable
	{
		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06002767 RID: 10087
		int AvailableOutput { get; }

		// Token: 0x06002768 RID: 10088
		int Inflate(byte[] bytes, int offset, int length);

		// Token: 0x06002769 RID: 10089
		bool Finished();

		// Token: 0x0600276A RID: 10090
		bool NeedsInput();

		// Token: 0x0600276B RID: 10091
		void SetInput(byte[] inputBytes, int offset, int length);
	}
}
