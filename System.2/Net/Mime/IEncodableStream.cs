using System;
using System.IO;

namespace System.Net.Mime
{
	// Token: 0x02000246 RID: 582
	internal interface IEncodableStream
	{
		// Token: 0x06001605 RID: 5637
		int DecodeBytes(byte[] buffer, int offset, int count);

		// Token: 0x06001606 RID: 5638
		int EncodeBytes(byte[] buffer, int offset, int count);

		// Token: 0x06001607 RID: 5639
		string GetEncodedString();

		// Token: 0x06001608 RID: 5640
		Stream GetStream();
	}
}
