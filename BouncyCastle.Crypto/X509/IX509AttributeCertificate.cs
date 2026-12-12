using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000661 RID: 1633
	public interface IX509AttributeCertificate : IX509Extension
	{
		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x060033A0 RID: 13216
		int Version { get; }

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x060033A1 RID: 13217
		BigInteger SerialNumber { get; }

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x060033A2 RID: 13218
		DateTime NotBefore { get; }

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x060033A3 RID: 13219
		DateTime NotAfter { get; }

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x060033A4 RID: 13220
		AttributeCertificateHolder Holder { get; }

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x060033A5 RID: 13221
		AttributeCertificateIssuer Issuer { get; }

		// Token: 0x060033A6 RID: 13222
		X509Attribute[] GetAttributes();

		// Token: 0x060033A7 RID: 13223
		X509Attribute[] GetAttributes(string oid);

		// Token: 0x060033A8 RID: 13224
		bool[] GetIssuerUniqueID();

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x060033A9 RID: 13225
		bool IsValidNow { get; }

		// Token: 0x060033AA RID: 13226
		bool IsValid(DateTime date);

		// Token: 0x060033AB RID: 13227
		void CheckValidity();

		// Token: 0x060033AC RID: 13228
		void CheckValidity(DateTime date);

		// Token: 0x060033AD RID: 13229
		byte[] GetSignature();

		// Token: 0x060033AE RID: 13230
		void Verify(AsymmetricKeyParameter publicKey);

		// Token: 0x060033AF RID: 13231
		byte[] GetEncoded();
	}
}
