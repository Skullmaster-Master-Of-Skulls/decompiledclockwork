using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto.Agreement.Kdf;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Agreement
{
	// Token: 0x020002B8 RID: 696
	public class ECDHWithKdfBasicAgreement : ECDHBasicAgreement
	{
		// Token: 0x06001109 RID: 4361 RVA: 0x00044F9C File Offset: 0x00043F9C
		public ECDHWithKdfBasicAgreement(string algorithm, IDerivationFunction kdf)
		{
			if (algorithm == null)
			{
				throw new ArgumentNullException("algorithm");
			}
			if (kdf == null)
			{
				throw new ArgumentNullException("kdf");
			}
			this.algorithm = algorithm;
			this.kdf = kdf;
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x00044FDC File Offset: 0x00043FDC
		public override BigInteger CalculateAgreement(ICipherParameters pubKey)
		{
			BigInteger bigInteger = base.CalculateAgreement(pubKey);
			int defaultKeySize = GeneratorUtilities.GetDefaultKeySize(this.algorithm);
			DHKdfParameters dhkdfParameters = new DHKdfParameters(new DerObjectIdentifier(this.algorithm), defaultKeySize, this.BigIntToBytes(bigInteger));
			this.kdf.Init(dhkdfParameters);
			byte[] array = new byte[defaultKeySize / 8];
			this.kdf.GenerateBytes(array, 0, array.Length);
			return new BigInteger(1, array);
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x00045044 File Offset: 0x00044044
		private byte[] BigIntToBytes(BigInteger r)
		{
			int byteLength = X9IntegerConverter.GetByteLength(this.privKey.Parameters.Curve);
			return X9IntegerConverter.IntegerToBytes(r, byteLength);
		}

		// Token: 0x04000AAD RID: 2733
		private readonly string algorithm;

		// Token: 0x04000AAE RID: 2734
		private readonly IDerivationFunction kdf;
	}
}
