using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	/// Block cipher padders are expected to conform to this interface
	// Token: 0x02000086 RID: 134
	public interface IBlockCipherPadding
	{
		/// Initialise the padder.
		///
		/// @param param parameters, if any required.
		// Token: 0x0600042A RID: 1066
		void Init(SecureRandom random);

		/// Return the name of the algorithm the cipher implements.
		///
		/// @return the name of the algorithm the cipher implements.
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600042B RID: 1067
		string PaddingName { get; }

		/// add the pad bytes to the passed in block, returning the
		/// number of bytes added.
		// Token: 0x0600042C RID: 1068
		int AddPadding(byte[] input, int inOff);

		/// return the number of pad bytes present in the block.
		/// @exception InvalidCipherTextException if the padding is badly formed
		/// or invalid.
		// Token: 0x0600042D RID: 1069
		int PadCount(byte[] input);
	}
}
