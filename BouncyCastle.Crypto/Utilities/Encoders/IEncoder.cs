using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x02000627 RID: 1575
	public interface IEncoder
	{
		// Token: 0x060031B8 RID: 12728
		int Encode(byte[] data, int off, int length, Stream outStream);

		// Token: 0x060031B9 RID: 12729
		int Decode(byte[] data, int off, int length, Stream outStream);

		// Token: 0x060031BA RID: 12730
		int DecodeString(string data, Stream outStream);
	}
}
