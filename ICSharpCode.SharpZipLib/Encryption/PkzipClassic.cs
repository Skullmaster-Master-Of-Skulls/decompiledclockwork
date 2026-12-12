using System;
using System.Security.Cryptography;
using ICSharpCode.SharpZipLib.Checksums;

namespace ICSharpCode.SharpZipLib.Encryption
{
	/// <summary>
	/// PkzipClassic embodies the classic or original encryption facilities used in Pkzip archives.
	/// While it has been superceded by more recent and more powerful algorithms, its still in use and 
	/// is viable for preventing casual snooping
	/// </summary>
	// Token: 0x0200006B RID: 107
	public abstract class PkzipClassic : SymmetricAlgorithm
	{
		/// <summary>
		/// Generates new encryption keys based on given seed
		/// </summary>
		/// <param name="seed">The seed value to initialise keys with.</param>
		/// <returns>A new key value.</returns>
		// Token: 0x06000439 RID: 1081 RVA: 0x00016BB4 File Offset: 0x00015BB4
		public static byte[] GenerateKeys(byte[] seed)
		{
			if (seed == null)
			{
				throw new ArgumentNullException("seed");
			}
			if (seed.Length == 0)
			{
				throw new ArgumentException("Length is zero", "seed");
			}
			uint[] array = new uint[] { 305419896U, 591751049U, 878082192U };
			for (int i = 0; i < seed.Length; i++)
			{
				array[0] = Crc32.ComputeCrc32(array[0], seed[i]);
				array[1] = array[1] + (uint)((byte)array[0]);
				array[1] = array[1] * 134775813U + 1U;
				array[2] = Crc32.ComputeCrc32(array[2], (byte)(array[1] >> 24));
			}
			return new byte[]
			{
				(byte)(array[0] & 255U),
				(byte)((array[0] >> 8) & 255U),
				(byte)((array[0] >> 16) & 255U),
				(byte)((array[0] >> 24) & 255U),
				(byte)(array[1] & 255U),
				(byte)((array[1] >> 8) & 255U),
				(byte)((array[1] >> 16) & 255U),
				(byte)((array[1] >> 24) & 255U),
				(byte)(array[2] & 255U),
				(byte)((array[2] >> 8) & 255U),
				(byte)((array[2] >> 16) & 255U),
				(byte)((array[2] >> 24) & 255U)
			};
		}
	}
}
