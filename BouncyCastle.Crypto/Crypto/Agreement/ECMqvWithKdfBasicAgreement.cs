using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto.Agreement.Kdf;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Agreement
{
	// Token: 0x020002BA RID: 698
	public class ECMqvWithKdfBasicAgreement : ECMqvBasicAgreement
	{
		// Token: 0x06001111 RID: 4369 RVA: 0x00045288 File Offset: 0x00044288
		public ECMqvWithKdfBasicAgreement(string algorithm, IDerivationFunction kdf)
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

		// Token: 0x06001112 RID: 4370 RVA: 0x000452C8 File Offset: 0x000442C8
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

		// Token: 0x06001113 RID: 4371 RVA: 0x00045330 File Offset: 0x00044330
		private byte[] BigIntToBytes(BigInteger r)
		{
			int byteLength = X9IntegerConverter.GetByteLength(this.privParams.StaticPrivateKey.Parameters.Curve);
			return X9IntegerConverter.IntegerToBytes(r, byteLength);
		}

		// Token: 0x04000AB0 RID: 2736
		private readonly string algorithm;

		// Token: 0x04000AB1 RID: 2737
		private readonly IDerivationFunction kdf;
	}
}
