using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	/// Generator for Pbe derived keys and ivs as defined by Pkcs 12 V1.0.
	/// <p>
	/// The document this implementation is based on can be found at
	/// <a href="http://www.rsasecurity.com/rsalabs/pkcs/pkcs-12/index.html">
	/// RSA's Pkcs12 Page</a>
	/// </p>
	// Token: 0x020002F7 RID: 759
	public class Pkcs12ParametersGenerator : PbeParametersGenerator
	{
		/// Construct a Pkcs 12 Parameters generator.
		///
		/// @param digest the digest to be used as the source of derived keys.
		/// @exception ArgumentException if an unknown digest is passed in.
		// Token: 0x06001BDB RID: 7131 RVA: 0x000A6A25 File Offset: 0x000A5A25
		public Pkcs12ParametersGenerator(IDigest digest)
		{
			this.digest = digest;
			this.u = digest.GetDigestSize();
			this.v = digest.GetByteLength();
		}

		/// add a + b + 1, returning the result in a. The a value is treated
		/// as a BigInteger of length (b.Length * 8) bits. The result is
		/// modulo 2^b.Length in case of overflow.
		// Token: 0x06001BDC RID: 7132 RVA: 0x000A6A4C File Offset: 0x000A5A4C
		private void Adjust(byte[] a, int aOff, byte[] b)
		{
			int num = (int)((b[b.Length - 1] & byte.MaxValue) + (a[aOff + b.Length - 1] & byte.MaxValue) + 1);
			a[aOff + b.Length - 1] = (byte)num;
			num = (int)((uint)num >> 8);
			for (int i = b.Length - 2; i >= 0; i--)
			{
				num += (int)((b[i] & byte.MaxValue) + (a[aOff + i] & byte.MaxValue));
				a[aOff + i] = (byte)num;
				num = (int)((uint)num >> 8);
			}
		}

		/// generation of a derived key ala Pkcs12 V1.0.
		// Token: 0x06001BDD RID: 7133 RVA: 0x000A6ABC File Offset: 0x000A5ABC
		private byte[] GenerateDerivedKey(int idByte, int n)
		{
			byte[] array = new byte[this.v];
			byte[] array2 = new byte[n];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = (byte)idByte;
			}
			byte[] array3;
			if (this.mSalt != null && this.mSalt.Length != 0)
			{
				array3 = new byte[this.v * ((this.mSalt.Length + this.v - 1) / this.v)];
				for (int num2 = 0; num2 != array3.Length; num2++)
				{
					array3[num2] = this.mSalt[num2 % this.mSalt.Length];
				}
			}
			else
			{
				array3 = new byte[0];
			}
			byte[] array4;
			if (this.mPassword != null && this.mPassword.Length != 0)
			{
				array4 = new byte[this.v * ((this.mPassword.Length + this.v - 1) / this.v)];
				for (int num3 = 0; num3 != array4.Length; num3++)
				{
					array4[num3] = this.mPassword[num3 % this.mPassword.Length];
				}
			}
			else
			{
				array4 = new byte[0];
			}
			byte[] array5 = new byte[array3.Length + array4.Length];
			Array.Copy(array3, 0, array5, 0, array3.Length);
			Array.Copy(array4, 0, array5, array3.Length, array4.Length);
			byte[] array6 = new byte[this.v];
			int num4 = (n + this.u - 1) / this.u;
			for (int i = 1; i <= num4; i++)
			{
				byte[] array7 = new byte[this.u];
				this.digest.BlockUpdate(array, 0, array.Length);
				this.digest.BlockUpdate(array5, 0, array5.Length);
				this.digest.DoFinal(array7, 0);
				for (int num5 = 1; num5 != this.mIterationCount; num5++)
				{
					this.digest.BlockUpdate(array7, 0, array7.Length);
					this.digest.DoFinal(array7, 0);
				}
				for (int num6 = 0; num6 != array6.Length; num6++)
				{
					array6[num6] = array7[num6 % array7.Length];
				}
				for (int num7 = 0; num7 != array5.Length / this.v; num7++)
				{
					this.Adjust(array5, num7 * this.v, array6);
				}
				if (i == num4)
				{
					Array.Copy(array7, 0, array2, (i - 1) * this.u, array2.Length - (i - 1) * this.u);
				}
				else
				{
					Array.Copy(array7, 0, array2, (i - 1) * this.u, array7.Length);
				}
			}
			return array2;
		}

		/// Generate a key parameter derived from the password, salt, and iteration
		/// count we are currently initialised with.
		///
		/// @param keySize the size of the key we want (in bits)
		/// @return a KeyParameter object.
		// Token: 0x06001BDE RID: 7134 RVA: 0x000A6D30 File Offset: 0x000A5D30
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(1, keySize);
			return new KeyParameter(array, 0, keySize);
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x000A6D54 File Offset: 0x000A5D54
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(1, keySize);
			return ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
		}

		/// Generate a key with initialisation vector parameter derived from
		/// the password, salt, and iteration count we are currently initialised
		/// with.
		///
		/// @param keySize the size of the key we want (in bits)
		/// @param ivSize the size of the iv we want (in bits)
		/// @return a ParametersWithIV object.
		// Token: 0x06001BE0 RID: 7136 RVA: 0x000A6D78 File Offset: 0x000A5D78
		[Obsolete("Use version with 'algorithm' parameter")]
		public override ICipherParameters GenerateDerivedParameters(int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			byte[] array = this.GenerateDerivedKey(1, keySize);
			byte[] array2 = this.GenerateDerivedKey(2, ivSize);
			return new ParametersWithIV(new KeyParameter(array, 0, keySize), array2, 0, ivSize);
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x000A6DB4 File Offset: 0x000A5DB4
		public override ICipherParameters GenerateDerivedParameters(string algorithm, int keySize, int ivSize)
		{
			keySize /= 8;
			ivSize /= 8;
			byte[] array = this.GenerateDerivedKey(1, keySize);
			KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(algorithm, array, 0, keySize);
			byte[] array2 = this.GenerateDerivedKey(2, ivSize);
			return new ParametersWithIV(keyParameter, array2, 0, ivSize);
		}

		/// Generate a key parameter for use with a MAC derived from the password,
		/// salt, and iteration count we are currently initialised with.
		///
		/// @param keySize the size of the key we want (in bits)
		/// @return a KeyParameter object.
		// Token: 0x06001BE2 RID: 7138 RVA: 0x000A6DF0 File Offset: 0x000A5DF0
		public override ICipherParameters GenerateDerivedMacParameters(int keySize)
		{
			keySize /= 8;
			byte[] array = this.GenerateDerivedKey(3, keySize);
			return new KeyParameter(array, 0, keySize);
		}

		// Token: 0x0400130A RID: 4874
		public const int KeyMaterial = 1;

		// Token: 0x0400130B RID: 4875
		public const int IVMaterial = 2;

		// Token: 0x0400130C RID: 4876
		public const int MacMaterial = 3;

		// Token: 0x0400130D RID: 4877
		private readonly IDigest digest;

		// Token: 0x0400130E RID: 4878
		private readonly int u;

		// Token: 0x0400130F RID: 4879
		private readonly int v;
	}
}
