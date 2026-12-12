using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Pkcs
{
	// Token: 0x020005D0 RID: 1488
	public sealed class PrivateKeyInfoFactory
	{
		// Token: 0x06002EBF RID: 11967 RVA: 0x000F79BC File Offset: 0x000F69BC
		private PrivateKeyInfoFactory()
		{
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x000F79D0 File Offset: 0x000F69D0
		public static PrivateKeyInfo CreatePrivateKeyInfo(AsymmetricKeyParameter key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!key.IsPrivate)
			{
				throw new ArgumentException("Public key passed - private key expected", "key");
			}
			if (key is ElGamalPrivateKeyParameters)
			{
				ElGamalPrivateKeyParameters elGamalPrivateKeyParameters = (ElGamalPrivateKeyParameters)key;
				return new PrivateKeyInfo(new AlgorithmIdentifier(OiwObjectIdentifiers.ElGamalAlgorithm, new ElGamalParameter(elGamalPrivateKeyParameters.Parameters.P, elGamalPrivateKeyParameters.Parameters.G).ToAsn1Object()), new DerInteger(elGamalPrivateKeyParameters.X));
			}
			if (key is DsaPrivateKeyParameters)
			{
				DsaPrivateKeyParameters dsaPrivateKeyParameters = (DsaPrivateKeyParameters)key;
				return new PrivateKeyInfo(new AlgorithmIdentifier(X9ObjectIdentifiers.IdDsa, new DsaParameter(dsaPrivateKeyParameters.Parameters.P, dsaPrivateKeyParameters.Parameters.Q, dsaPrivateKeyParameters.Parameters.G).ToAsn1Object()), new DerInteger(dsaPrivateKeyParameters.X));
			}
			if (key is DHPrivateKeyParameters)
			{
				DHPrivateKeyParameters dhprivateKeyParameters = (DHPrivateKeyParameters)key;
				DHParameter dhparameter = new DHParameter(dhprivateKeyParameters.Parameters.P, dhprivateKeyParameters.Parameters.G, dhprivateKeyParameters.Parameters.L);
				return new PrivateKeyInfo(new AlgorithmIdentifier(dhprivateKeyParameters.AlgorithmOid, dhparameter.ToAsn1Object()), new DerInteger(dhprivateKeyParameters.X));
			}
			if (key is RsaKeyParameters)
			{
				AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(PkcsObjectIdentifiers.RsaEncryption, DerNull.Instance);
				RsaPrivateKeyStructure rsaPrivateKeyStructure;
				if (key is RsaPrivateCrtKeyParameters)
				{
					RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = (RsaPrivateCrtKeyParameters)key;
					rsaPrivateKeyStructure = new RsaPrivateKeyStructure(rsaPrivateCrtKeyParameters.Modulus, rsaPrivateCrtKeyParameters.PublicExponent, rsaPrivateCrtKeyParameters.Exponent, rsaPrivateCrtKeyParameters.P, rsaPrivateCrtKeyParameters.Q, rsaPrivateCrtKeyParameters.DP, rsaPrivateCrtKeyParameters.DQ, rsaPrivateCrtKeyParameters.QInv);
				}
				else
				{
					RsaKeyParameters rsaKeyParameters = (RsaKeyParameters)key;
					rsaPrivateKeyStructure = new RsaPrivateKeyStructure(rsaKeyParameters.Modulus, BigInteger.Zero, rsaKeyParameters.Exponent, BigInteger.Zero, BigInteger.Zero, BigInteger.Zero, BigInteger.Zero, BigInteger.Zero);
				}
				return new PrivateKeyInfo(algorithmIdentifier, rsaPrivateKeyStructure.ToAsn1Object());
			}
			if (key is ECPrivateKeyParameters)
			{
				ECPrivateKeyParameters ecprivateKeyParameters = (ECPrivateKeyParameters)key;
				ECDomainParameters parameters = ecprivateKeyParameters.Parameters;
				int bitLength = parameters.N.BitLength;
				AlgorithmIdentifier algorithmIdentifier2;
				ECPrivateKeyStructure ecprivateKeyStructure;
				if (ecprivateKeyParameters.AlgorithmName == "ECGOST3410")
				{
					if (ecprivateKeyParameters.PublicKeyParamSet == null)
					{
						throw Platform.CreateNotImplementedException("Not a CryptoPro parameter set");
					}
					Gost3410PublicKeyAlgParameters gost3410PublicKeyAlgParameters = new Gost3410PublicKeyAlgParameters(ecprivateKeyParameters.PublicKeyParamSet, CryptoProObjectIdentifiers.GostR3411x94CryptoProParamSet);
					algorithmIdentifier2 = new AlgorithmIdentifier(CryptoProObjectIdentifiers.GostR3410x2001, gost3410PublicKeyAlgParameters);
					ecprivateKeyStructure = new ECPrivateKeyStructure(bitLength, ecprivateKeyParameters.D);
				}
				else
				{
					X962Parameters x962Parameters;
					if (ecprivateKeyParameters.PublicKeyParamSet == null)
					{
						X9ECParameters x9ECParameters = new X9ECParameters(parameters.Curve, parameters.G, parameters.N, parameters.H, parameters.GetSeed());
						x962Parameters = new X962Parameters(x9ECParameters);
					}
					else
					{
						x962Parameters = new X962Parameters(ecprivateKeyParameters.PublicKeyParamSet);
					}
					ecprivateKeyStructure = new ECPrivateKeyStructure(bitLength, ecprivateKeyParameters.D, x962Parameters);
					algorithmIdentifier2 = new AlgorithmIdentifier(X9ObjectIdentifiers.IdECPublicKey, x962Parameters);
				}
				return new PrivateKeyInfo(algorithmIdentifier2, ecprivateKeyStructure);
			}
			if (!(key is Gost3410PrivateKeyParameters))
			{
				throw new ArgumentException("Class provided is not convertible: " + Platform.GetTypeName(key));
			}
			Gost3410PrivateKeyParameters gost3410PrivateKeyParameters = (Gost3410PrivateKeyParameters)key;
			if (gost3410PrivateKeyParameters.PublicKeyParamSet == null)
			{
				throw Platform.CreateNotImplementedException("Not a CryptoPro parameter set");
			}
			byte[] array = gost3410PrivateKeyParameters.X.ToByteArrayUnsigned();
			byte[] array2 = new byte[array.Length];
			for (int num = 0; num != array2.Length; num++)
			{
				array2[num] = array[array.Length - 1 - num];
			}
			Gost3410PublicKeyAlgParameters gost3410PublicKeyAlgParameters2 = new Gost3410PublicKeyAlgParameters(gost3410PrivateKeyParameters.PublicKeyParamSet, CryptoProObjectIdentifiers.GostR3411x94CryptoProParamSet, null);
			AlgorithmIdentifier algorithmIdentifier3 = new AlgorithmIdentifier(CryptoProObjectIdentifiers.GostR3410x94, gost3410PublicKeyAlgParameters2.ToAsn1Object());
			return new PrivateKeyInfo(algorithmIdentifier3, new DerOctetString(array2));
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x000F7D5C File Offset: 0x000F6D5C
		public static PrivateKeyInfo CreatePrivateKeyInfo(char[] passPhrase, EncryptedPrivateKeyInfo encInfo)
		{
			return PrivateKeyInfoFactory.CreatePrivateKeyInfo(passPhrase, false, encInfo);
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x000F7D74 File Offset: 0x000F6D74
		public static PrivateKeyInfo CreatePrivateKeyInfo(char[] passPhrase, bool wrongPkcs12Zero, EncryptedPrivateKeyInfo encInfo)
		{
			AlgorithmIdentifier encryptionAlgorithm = encInfo.EncryptionAlgorithm;
			IBufferedCipher bufferedCipher = PbeUtilities.CreateEngine(encryptionAlgorithm) as IBufferedCipher;
			if (bufferedCipher == null)
			{
				throw new Exception("Unknown encryption algorithm: " + encryptionAlgorithm.Algorithm);
			}
			ICipherParameters cipherParameters = PbeUtilities.GenerateCipherParameters(encryptionAlgorithm, passPhrase, wrongPkcs12Zero);
			bufferedCipher.Init(false, cipherParameters);
			byte[] array = bufferedCipher.DoFinal(encInfo.GetEncryptedData());
			return PrivateKeyInfo.GetInstance(array);
		}
	}
}
