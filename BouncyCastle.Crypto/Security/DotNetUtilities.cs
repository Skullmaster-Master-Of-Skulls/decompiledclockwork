using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005F7 RID: 1527
	public sealed class DotNetUtilities
	{
		// Token: 0x06003017 RID: 12311 RVA: 0x00103264 File Offset: 0x00102264
		private DotNetUtilities()
		{
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x00103278 File Offset: 0x00102278
		public static global::System.Security.Cryptography.X509Certificates.X509Certificate ToX509Certificate(X509CertificateStructure x509Struct)
		{
			return new global::System.Security.Cryptography.X509Certificates.X509Certificate(x509Struct.GetDerEncoded());
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x00103290 File Offset: 0x00102290
		public static global::System.Security.Cryptography.X509Certificates.X509Certificate ToX509Certificate(Org.BouncyCastle.X509.X509Certificate x509Cert)
		{
			return new global::System.Security.Cryptography.X509Certificates.X509Certificate(x509Cert.GetEncoded());
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x001032A8 File Offset: 0x001022A8
		public static Org.BouncyCastle.X509.X509Certificate FromX509Certificate(global::System.Security.Cryptography.X509Certificates.X509Certificate x509Cert)
		{
			return new X509CertificateParser().ReadCertificate(x509Cert.GetRawCertData());
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x001032C8 File Offset: 0x001022C8
		public static AsymmetricCipherKeyPair GetDsaKeyPair(DSA dsa)
		{
			return DotNetUtilities.GetDsaKeyPair(dsa.ExportParameters(true));
		}

		// Token: 0x0600301C RID: 12316 RVA: 0x001032E4 File Offset: 0x001022E4
		public static AsymmetricCipherKeyPair GetDsaKeyPair(DSAParameters dp)
		{
			DsaValidationParameters dsaValidationParameters = ((dp.Seed != null) ? new DsaValidationParameters(dp.Seed, dp.Counter) : null);
			DsaParameters dsaParameters = new DsaParameters(new BigInteger(1, dp.P), new BigInteger(1, dp.Q), new BigInteger(1, dp.G), dsaValidationParameters);
			DsaPublicKeyParameters dsaPublicKeyParameters = new DsaPublicKeyParameters(new BigInteger(1, dp.Y), dsaParameters);
			DsaPrivateKeyParameters dsaPrivateKeyParameters = new DsaPrivateKeyParameters(new BigInteger(1, dp.X), dsaParameters);
			return new AsymmetricCipherKeyPair(dsaPublicKeyParameters, dsaPrivateKeyParameters);
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x00103370 File Offset: 0x00102370
		public static DsaPublicKeyParameters GetDsaPublicKey(DSA dsa)
		{
			return DotNetUtilities.GetDsaPublicKey(dsa.ExportParameters(false));
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x0010338C File Offset: 0x0010238C
		public static DsaPublicKeyParameters GetDsaPublicKey(DSAParameters dp)
		{
			DsaValidationParameters dsaValidationParameters = ((dp.Seed != null) ? new DsaValidationParameters(dp.Seed, dp.Counter) : null);
			DsaParameters dsaParameters = new DsaParameters(new BigInteger(1, dp.P), new BigInteger(1, dp.Q), new BigInteger(1, dp.G), dsaValidationParameters);
			return new DsaPublicKeyParameters(new BigInteger(1, dp.Y), dsaParameters);
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x001033FC File Offset: 0x001023FC
		public static AsymmetricCipherKeyPair GetRsaKeyPair(RSA rsa)
		{
			return DotNetUtilities.GetRsaKeyPair(rsa.ExportParameters(true));
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x00103418 File Offset: 0x00102418
		public static AsymmetricCipherKeyPair GetRsaKeyPair(RSAParameters rp)
		{
			BigInteger bigInteger = new BigInteger(1, rp.Modulus);
			BigInteger bigInteger2 = new BigInteger(1, rp.Exponent);
			RsaKeyParameters rsaKeyParameters = new RsaKeyParameters(false, bigInteger, bigInteger2);
			RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = new RsaPrivateCrtKeyParameters(bigInteger, bigInteger2, new BigInteger(1, rp.D), new BigInteger(1, rp.P), new BigInteger(1, rp.Q), new BigInteger(1, rp.DP), new BigInteger(1, rp.DQ), new BigInteger(1, rp.InverseQ));
			return new AsymmetricCipherKeyPair(rsaKeyParameters, rsaPrivateCrtKeyParameters);
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x001034A8 File Offset: 0x001024A8
		public static RsaKeyParameters GetRsaPublicKey(RSA rsa)
		{
			return DotNetUtilities.GetRsaPublicKey(rsa.ExportParameters(false));
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x001034C4 File Offset: 0x001024C4
		public static RsaKeyParameters GetRsaPublicKey(RSAParameters rp)
		{
			return new RsaKeyParameters(false, new BigInteger(1, rp.Modulus), new BigInteger(1, rp.Exponent));
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x001034F4 File Offset: 0x001024F4
		public static AsymmetricCipherKeyPair GetKeyPair(AsymmetricAlgorithm privateKey)
		{
			if (privateKey is DSA)
			{
				return DotNetUtilities.GetDsaKeyPair((DSA)privateKey);
			}
			if (privateKey is RSA)
			{
				return DotNetUtilities.GetRsaKeyPair((RSA)privateKey);
			}
			throw new ArgumentException("Unsupported algorithm specified", "privateKey");
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x00103538 File Offset: 0x00102538
		public static RSA ToRSA(RsaKeyParameters rsaKey)
		{
			return DotNetUtilities.CreateRSAProvider(DotNetUtilities.ToRSAParameters(rsaKey));
		}

		// Token: 0x06003025 RID: 12325 RVA: 0x00103550 File Offset: 0x00102550
		public static RSA ToRSA(RsaPrivateCrtKeyParameters privKey)
		{
			return DotNetUtilities.CreateRSAProvider(DotNetUtilities.ToRSAParameters(privKey));
		}

		// Token: 0x06003026 RID: 12326 RVA: 0x00103568 File Offset: 0x00102568
		public static RSA ToRSA(RsaPrivateKeyStructure privKey)
		{
			return DotNetUtilities.CreateRSAProvider(DotNetUtilities.ToRSAParameters(privKey));
		}

		// Token: 0x06003027 RID: 12327 RVA: 0x00103580 File Offset: 0x00102580
		public static RSAParameters ToRSAParameters(RsaKeyParameters rsaKey)
		{
			RSAParameters rsaparameters = default(RSAParameters);
			rsaparameters.Modulus = rsaKey.Modulus.ToByteArrayUnsigned();
			if (rsaKey.IsPrivate)
			{
				rsaparameters.D = DotNetUtilities.ConvertRSAParametersField(rsaKey.Exponent, rsaparameters.Modulus.Length);
			}
			else
			{
				rsaparameters.Exponent = rsaKey.Exponent.ToByteArrayUnsigned();
			}
			return rsaparameters;
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x001035E0 File Offset: 0x001025E0
		public static RSAParameters ToRSAParameters(RsaPrivateCrtKeyParameters privKey)
		{
			RSAParameters rsaparameters = default(RSAParameters);
			rsaparameters.Modulus = privKey.Modulus.ToByteArrayUnsigned();
			rsaparameters.Exponent = privKey.PublicExponent.ToByteArrayUnsigned();
			rsaparameters.P = privKey.P.ToByteArrayUnsigned();
			rsaparameters.Q = privKey.Q.ToByteArrayUnsigned();
			rsaparameters.D = DotNetUtilities.ConvertRSAParametersField(privKey.Exponent, rsaparameters.Modulus.Length);
			rsaparameters.DP = DotNetUtilities.ConvertRSAParametersField(privKey.DP, rsaparameters.P.Length);
			rsaparameters.DQ = DotNetUtilities.ConvertRSAParametersField(privKey.DQ, rsaparameters.Q.Length);
			rsaparameters.InverseQ = DotNetUtilities.ConvertRSAParametersField(privKey.QInv, rsaparameters.Q.Length);
			return rsaparameters;
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x001036AC File Offset: 0x001026AC
		public static RSAParameters ToRSAParameters(RsaPrivateKeyStructure privKey)
		{
			RSAParameters rsaparameters = default(RSAParameters);
			rsaparameters.Modulus = privKey.Modulus.ToByteArrayUnsigned();
			rsaparameters.Exponent = privKey.PublicExponent.ToByteArrayUnsigned();
			rsaparameters.P = privKey.Prime1.ToByteArrayUnsigned();
			rsaparameters.Q = privKey.Prime2.ToByteArrayUnsigned();
			rsaparameters.D = DotNetUtilities.ConvertRSAParametersField(privKey.PrivateExponent, rsaparameters.Modulus.Length);
			rsaparameters.DP = DotNetUtilities.ConvertRSAParametersField(privKey.Exponent1, rsaparameters.P.Length);
			rsaparameters.DQ = DotNetUtilities.ConvertRSAParametersField(privKey.Exponent2, rsaparameters.Q.Length);
			rsaparameters.InverseQ = DotNetUtilities.ConvertRSAParametersField(privKey.Coefficient, rsaparameters.Q.Length);
			return rsaparameters;
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x00103778 File Offset: 0x00102778
		private static byte[] ConvertRSAParametersField(BigInteger n, int size)
		{
			byte[] array = n.ToByteArrayUnsigned();
			if (array.Length == size)
			{
				return array;
			}
			if (array.Length > size)
			{
				throw new ArgumentException("Specified size too small", "size");
			}
			byte[] array2 = new byte[size];
			Array.Copy(array, 0, array2, size - array.Length, array.Length);
			return array2;
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x001037C4 File Offset: 0x001027C4
		private static RSA CreateRSAProvider(RSAParameters rp)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider(new CspParameters
			{
				KeyContainerName = string.Format("BouncyCastle-{0}", Guid.NewGuid())
			});
			rsacryptoServiceProvider.ImportParameters(rp);
			return rsacryptoServiceProvider;
		}
	}
}
