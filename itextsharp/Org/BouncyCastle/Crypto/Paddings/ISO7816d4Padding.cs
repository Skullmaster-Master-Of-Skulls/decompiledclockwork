using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Paddings
{
	/// A padder that adds the padding according to the scheme referenced in
	/// ISO 7814-4 - scheme 2 from ISO 9797-1. The first byte is 0x80, rest is 0x00
	// Token: 0x02000124 RID: 292
	public class ISO7816d4Padding : IBlockCipherPadding
	{
		/// Initialise the padder.
		///
		/// @param random - a SecureRandom if available.
		// Token: 0x06000ABE RID: 2750 RVA: 0x00038345 File Offset: 0x00037345
		public void Init(SecureRandom random)
		{
		}

		/// Return the name of the algorithm the padder implements.
		///
		/// @return the name of the algorithm the padder implements.
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00038347 File Offset: 0x00037347
		public string PaddingName
		{
			get
			{
				return "ISO7816-4";
			}
		}

		/// add the pad bytes to the passed in block, returning the
		/// number of bytes added.
		// Token: 0x06000AC0 RID: 2752 RVA: 0x00038350 File Offset: 0x00037350
		public int AddPadding(byte[] input, int inOff)
		{
			int num = input.Length - inOff;
			input[inOff] = 128;
			for (inOff++; inOff < input.Length; inOff++)
			{
				input[inOff] = 0;
			}
			return num;
		}

		/// return the number of pad bytes present in the block.
		// Token: 0x06000AC1 RID: 2753 RVA: 0x00038384 File Offset: 0x00037384
		public int PadCount(byte[] input)
		{
			int num = input.Length - 1;
			while (num > 0 && input[num] == 0)
			{
				num--;
			}
			if (input[num] != 128)
			{
				throw new InvalidCipherTextException("pad block corrupted");
			}
			return input.Length - num;
		}
	}
}
