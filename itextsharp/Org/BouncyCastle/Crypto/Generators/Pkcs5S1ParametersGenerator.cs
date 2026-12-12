using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	/// Generator for Pbe derived keys and ivs as defined by Pkcs 5 V2.0 Scheme 1.
	/// Note this generator is limited to the size of the hash produced by the
	/// digest used to drive it.
	/// <p>
	/// The document this implementation is based on can be found at
	/// <a href="http://www.rsasecurity.com/rsalabs/pkcs/pkcs-5/index.html">
	/// RSA's Pkcs5 Page</a>
	/// </p>
	// Token: 0x020004C3 RID: 1219
	public class Pkcs5S1ParametersGenerator : PbeParametersGenerator
	{
		/// Construct a Pkcs 5 Scheme 1 Parameters generator.
		///
		/// @param digest the digest to be used as the source of derived keys.
		// Token: 0x06002990 RID: 10640 RVA: 0x000FCDED File Offset: 0x000FBDED
		public Pkcs5S1ParametersGenerator(IDigest digest)
		{
			this.digest = digest;
		}

		/// the derived key function, the ith hash of the mPassword and the mSalt.
		// Token: 0x06002991 RID: 10641 RVA: 0x000FCDFC File Offset: 0x000FBDFC
		private byte[] GenerateDerivedKey()
		{
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.BlockUpdate(this.mPassword, 0, this.mPassword.Length);
			this.digest.BlockUpdate(this.mSalt, 0, this.mSalt.Length);
			this.digest.DoFinal(array, 0);
			for (int i = 1; i < this.mIterationCount; i++)
			{
				this.digest.BlockUpdate(array, 0, array.Length);
				this.digest.DoFinal(array, 0);
			}
			return array;
		}

		/// Generate a key parameter derived from the mPassword, mSalt, and iteration
		/// count we are currently initialised with.
		///
		/// @param keySize the size of the key we want (in bits)
		/// @return a KeyParameter object.
		/// @exception ArgumentException if the key length larger than the base hash size.
		// Token: 0x06002992 RID: 10642 RVA: 0x000FCE8C File Offset: 0x000FBE8C
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize)
		{
			return this.GenerateDerivedMacParameters(keySize);
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000FCE98 File Offset: 0x000FBE98
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize)
		{
			keySize /= 8;
			if (keySize > this.digest.GetDigestSize())
			{
				throw new ArgumentException("Can't Generate a derived key " + keySize + " bytes long.");
			}
			byte[] array = this.GenerateDerivedKey();
			return ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
		}

		/// Generate a key with initialisation vector parameter derived from
		/// the mPassword, mSalt, and iteration count we are currently initialised
		/// with.
		///
		/// @param keySize the size of the key we want (in bits)
		/// @param ivSize the size of the iv we want (in bits)
		/// @return a ParametersWithIV object.
		/// @exception ArgumentException if keySize + ivSize is larger than the base hash size.
		// Token: 0x06002994 RID: 10644 RVA: 0x000FCEE4 File Offset: 0x000FBEE4
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			if (keySize + ivSize > this.digest.GetDigestSize())
			{
				throw new ArgumentException("Can't Generate a derived key " + (keySize + ivSize) + " bytes long.");
			}
			byte[] array = this.GenerateDerivedKey();
			return new ParametersWithIV(new KeyParameter(array, 0, keySize), array, keySize, ivSize);
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000FCF40 File Offset: 0x000FBF40
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			if (keySize + ivSize > this.digest.GetDigestSize())
			{
				throw new ArgumentException("Can't Generate a derived key " + (keySize + ivSize) + " bytes long.");
			}
			byte[] array = this.GenerateDerivedKey();
			KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
			return new ParametersWithIV(keyParameter, array, keySize, ivSize);
		}

		/// Generate a key parameter for use with a MAC derived from the mPassword,
		/// mSalt, and iteration count we are currently initialised with.
		///
		/// @param keySize the size of the key we want (in bits)
		/// @return a KeyParameter object.
		/// @exception ArgumentException if the key length larger than the base hash size.
		// Token: 0x06002996 RID: 10646 RVA: 0x000FCFA0 File Offset: 0x000FBFA0
		public override ICipherParameters GenerateDerivedMacParameters(int keySize)
		{
			keySize /= 8;
			if (keySize > this.digest.GetDigestSize())
			{
				throw new ArgumentException("Can't Generate a derived key " + keySize + " bytes long.");
			}
			byte[] array = this.GenerateDerivedKey();
			return new KeyParameter(array, 0, keySize);
		}

		// Token: 0x04001D02 RID: 7426
		private readonly IDigest digest;
	}
}
