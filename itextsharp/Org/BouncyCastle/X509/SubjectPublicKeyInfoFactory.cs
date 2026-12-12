using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.X509
{
	/// <summary>
	/// A factory to produce Public Key Info Objects.
	/// </summary>
	// Token: 0x020003C4 RID: 964
	public sealed class SubjectPublicKeyInfoFactory
	{
		// Token: 0x0600218A RID: 8586 RVA: 0x000CA28D File Offset: 0x000C928D
		private SubjectPublicKeyInfoFactory()
		{
		}

		/// <summary>
		/// Create a Subject Public Key Info object for a given public key.
		/// </summary>
		/// <param name="key">One of ElGammalPublicKeyParameters, DSAPublicKeyParameter, DHPublicKeyParameters, RsaKeyParameters or ECPublicKeyParameters</param>
		/// <returns>A subject public key info object.</returns>
		/// <exception cref="T:System.Exception">Throw exception if object provided is not one of the above.</exception>
		// Token: 0x0600218B RID: 8587 RVA: 0x000CA298 File Offset: 0x000C9298
		public static SubjectPublicKeyInfo CreateSubjectPublicKeyInfo(AsymmetricKeyParameter key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (key.IsPrivate)
			{
				throw new ArgumentException("Private key passed - public key expected.", "key");
			}
			if (key is ElGamalPublicKeyParameters)
			{
				ElGamalPublicKeyParameters elGamalPublicKeyParameters = (ElGamalPublicKeyParameters)key;
				ElGamalParameters parameters = elGamalPublicKeyParameters.Parameters;
				return new SubjectPublicKeyInfo(new AlgorithmIdentifier(OiwObjectIdentifiers.ElGamalAlgorithm, new ElGamalParameter(parameters.P, parameters.G).ToAsn1Object()), new DerInteger(elGamalPublicKeyParameters.Y));
			}
			if (key is DsaPublicKeyParameters)
			{
				DsaPublicKeyParameters dsaPublicKeyParameters = (DsaPublicKeyParameters)key;
				DsaParameters parameters2 = dsaPublicKeyParameters.Parameters;
				Asn1Encodable asn1Encodable = ((parameters2 == null) ? null : new DsaParameter(parameters2.P, parameters2.Q, parameters2.G).ToAsn1Object());
				return new SubjectPublicKeyInfo(new AlgorithmIdentifier(X9ObjectIdentifiers.IdDsa, asn1Encodable), new DerInteger(dsaPublicKeyParameters.Y));
			}
			if (key is DHPublicKeyParameters)
			{
				DHPublicKeyParameters dhpublicKeyParameters = (DHPublicKeyParameters)key;
				DHParameters parameters3 = dhpublicKeyParameters.Parameters;
				return new SubjectPublicKeyInfo(new AlgorithmIdentifier(X9ObjectIdentifiers.DHPublicNumber, new DHParameter(parameters3.P, parameters3.G, parameters3.L).ToAsn1Object()), new DerInteger(dhpublicKeyParameters.Y));
			}
			if (key is RsaKeyParameters)
			{
				RsaKeyParameters rsaKeyParameters = (RsaKeyParameters)key;
				return new SubjectPublicKeyInfo(new AlgorithmIdentifier(PkcsObjectIdentifiers.RsaEncryption, DerNull.Instance), new RsaPublicKeyStructure(rsaKeyParameters.Modulus, rsaKeyParameters.Exponent).ToAsn1Object());
			}
			if (key is ECPublicKeyParameters)
			{
				ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)key;
				if (!(ecpublicKeyParameters.AlgorithmName == "ECGOST3410"))
				{
					X962Parameters x962Parameters;
					if (ecpublicKeyParameters.PublicKeyParamSet == null)
					{
						ECDomainParameters parameters4 = ecpublicKeyParameters.Parameters;
						X9ECParameters x9ECParameters = new X9ECParameters(parameters4.Curve, parameters4.G, parameters4.N, parameters4.H, parameters4.GetSeed());
						x962Parameters = new X962Parameters(x9ECParameters);
					}
					else
					{
						x962Parameters = new X962Parameters(ecpublicKeyParameters.PublicKeyParamSet);
					}
					Asn1OctetString asn1OctetString = (Asn1OctetString)new X9ECPoint(ecpublicKeyParameters.Q).ToAsn1Object();
					AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(X9ObjectIdentifiers.IdECPublicKey, x962Parameters.ToAsn1Object());
					return new SubjectPublicKeyInfo(algorithmIdentifier, asn1OctetString.GetOctets());
				}
				if (ecpublicKeyParameters.PublicKeyParamSet == null)
				{
					throw Platform.CreateNotImplementedException("Not a CryptoPro parameter set");
				}
				ECPoint q = ecpublicKeyParameters.Q;
				BigInteger bigInteger = q.X.ToBigInteger();
				BigInteger bigInteger2 = q.Y.ToBigInteger();
				byte[] array = new byte[64];
				SubjectPublicKeyInfoFactory.ExtractBytes(array, 0, bigInteger);
				SubjectPublicKeyInfoFactory.ExtractBytes(array, 32, bigInteger2);
				Gost3410PublicKeyAlgParameters gost3410PublicKeyAlgParameters = new Gost3410PublicKeyAlgParameters(ecpublicKeyParameters.PublicKeyParamSet, CryptoProObjectIdentifiers.GostR3411x94CryptoProParamSet);
				AlgorithmIdentifier algorithmIdentifier2 = new AlgorithmIdentifier(CryptoProObjectIdentifiers.GostR3410x2001, gost3410PublicKeyAlgParameters.ToAsn1Object());
				return new SubjectPublicKeyInfo(algorithmIdentifier2, new DerOctetString(array));
			}
			else
			{
				if (!(key is Gost3410PublicKeyParameters))
				{
					throw new ArgumentException("Class provided no convertible: " + key.GetType().FullName);
				}
				Gost3410PublicKeyParameters gost3410PublicKeyParameters = (Gost3410PublicKeyParameters)key;
				if (gost3410PublicKeyParameters.PublicKeyParamSet == null)
				{
					throw Platform.CreateNotImplementedException("Not a CryptoPro parameter set");
				}
				byte[] array2 = gost3410PublicKeyParameters.Y.ToByteArrayUnsigned();
				byte[] array3 = new byte[array2.Length];
				for (int num = 0; num != array3.Length; num++)
				{
					array3[num] = array2[array2.Length - 1 - num];
				}
				Gost3410PublicKeyAlgParameters gost3410PublicKeyAlgParameters2 = new Gost3410PublicKeyAlgParameters(gost3410PublicKeyParameters.PublicKeyParamSet, CryptoProObjectIdentifiers.GostR3411x94CryptoProParamSet);
				AlgorithmIdentifier algorithmIdentifier3 = new AlgorithmIdentifier(CryptoProObjectIdentifiers.GostR3410x94, gost3410PublicKeyAlgParameters2.ToAsn1Object());
				return new SubjectPublicKeyInfo(algorithmIdentifier3, new DerOctetString(array3));
			}
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x000CA600 File Offset: 0x000C9600
		private static void ExtractBytes(byte[] encKey, int offset, BigInteger bI)
		{
			byte[] array = bI.ToByteArray();
			int num = (bI.BitLength + 7) / 8;
			for (int i = 0; i < num; i++)
			{
				encKey[offset + i] = array[array.Length - 1 - i];
			}
		}
	}
}
