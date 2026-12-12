using System;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x0200062D RID: 1581
	public interface ITranslator
	{
		// Token: 0x060031DB RID: 12763
		int GetEncodedBlockSize();

		// Token: 0x060031DC RID: 12764
		int Encode(byte[] input, int inOff, int length, byte[] outBytes, int outOff);

		// Token: 0x060031DD RID: 12765
		int GetDecodedBlockSize();

		// Token: 0x060031DE RID: 12766
		int Decode(byte[] input, int inOff, int length, byte[] outBytes, int outOff);
	}
}
