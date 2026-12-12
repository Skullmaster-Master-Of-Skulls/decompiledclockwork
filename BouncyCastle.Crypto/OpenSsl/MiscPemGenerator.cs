using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;
using Org.BouncyCastle.Utilities.IO.Pem;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.OpenSsl
{
	// Token: 0x020005BB RID: 1467
	public class MiscPemGenerator : PemObjectGenerator
	{
		// Token: 0x06002E35 RID: 11829 RVA: 0x000F34F0 File Offset: 0x000F24F0
		public MiscPemGenerator(object obj)
		{
			this.obj = obj;
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x000F350C File Offset: 0x000F250C
		public MiscPemGenerator(object obj, string algorithm, char[] password, SecureRandom random)
		{
			this.obj = obj;
			this.algorithm = algorithm;
			this.password = password;
			this.random = random;
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x000F353C File Offset: 0x000F253C
		private static PemObject CreatePemObject(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (obj is AsymmetricCipherKeyPair)
			{
				return MiscPemGenerator.CreatePemObject(((AsymmetricCipherKeyPair)obj).Private);
			}
			if (obj is PemObject)
			{
				return (PemObject)obj;
			}
			if (obj is PemObjectGenerator)
			{
				return ((PemObjectGenerator)obj).Generate();
			}
			string text;
			byte[] array;
			if (obj is X509Certificate)
			{
				text = "CERTIFICATE";
				try
				{
					array = ((X509Certificate)obj).GetEncoded();
					goto IL_0167;
				}
				catch (CertificateEncodingException ex)
				{
					throw new IOException("Cannot Encode object: " + ex.ToString());
				}
			}
			if (obj is X509Crl)
			{
				text = "X509 CRL";
				try
				{
					array = ((X509Crl)obj).GetEncoded();
					goto IL_0167;
				}
				catch (CrlException ex2)
				{
					throw new IOException("Cannot Encode object: " + ex2.ToString());
				}
			}
			if (obj is AsymmetricKeyParameter)
			{
				AsymmetricKeyParameter asymmetricKeyParameter = (AsymmetricKeyParameter)obj;
				if (asymmetricKeyParameter.IsPrivate)
				{
					string text2;
					array = MiscPemGenerator.EncodePrivateKey(asymmetricKeyParameter, out text2);
					text = text2 + " PRIVATE KEY";
				}
				else
				{
					text = "PUBLIC KEY";
					array = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(asymmetricKeyParameter).GetDerEncoded();
				}
			}
			else if (obj is IX509AttributeCertificate)
			{
				text = "ATTRIBUTE CERTIFICATE";
				array = ((X509V2AttributeCertificate)obj).GetEncoded();
			}
			else if (obj is Pkcs10CertificationRequest)
			{
				text = "CERTIFICATE REQUEST";
				array = ((Pkcs10CertificationRequest)obj).GetEncoded();
			}
			else
			{
				if (!(obj is Org.BouncyCastle.Asn1.Cms.ContentInfo))
				{
					throw new PemGenerationException("Object type not supported: " + Platform.GetTypeName(obj));
				}
				text = "PKCS7";
				array = ((Org.BouncyCastle.Asn1.Cms.ContentInfo)obj).GetEncoded();
			}
			IL_0167:
			return new PemObject(text, array);
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x000F36EC File Offset: 0x000F26EC
		private static PemObject CreatePemObject(object obj, string algorithm, char[] password, SecureRandom random)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (algorithm == null)
			{
				throw new ArgumentNullException("algorithm");
			}
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
			if (random == null)
			{
				throw new ArgumentNullException("random");
			}
			if (obj is AsymmetricCipherKeyPair)
			{
				return MiscPemGenerator.CreatePemObject(((AsymmetricCipherKeyPair)obj).Private, algorithm, password, random);
			}
			string text = null;
			byte[] array = null;
			if (obj is AsymmetricKeyParameter)
			{
				AsymmetricKeyParameter asymmetricKeyParameter = (AsymmetricKeyParameter)obj;
				if (asymmetricKeyParameter.IsPrivate)
				{
					string text2;
					array = MiscPemGenerator.EncodePrivateKey(asymmetricKeyParameter, out text2);
					text = text2 + " PRIVATE KEY";
				}
			}
			if (text == null || array == null)
			{
				throw new PemGenerationException("Object type not supported: " + Platform.GetTypeName(obj));
			}
			string text3 = Platform.ToUpperInvariant(algorithm);
			if (text3 == "DESEDE")
			{
				text3 = "DES-EDE3-CBC";
			}
			int num = (Platform.StartsWith(text3, "AES-") ? 16 : 8);
			byte[] array2 = new byte[num];
			random.NextBytes(array2);
			byte[] array3 = PemUtilities.Crypt(true, array, password, text3, array2);
			IList list = Platform.CreateArrayList(2);
			list.Add(new PemHeader("Proc-Type", "4,ENCRYPTED"));
			list.Add(new PemHeader("DEK-Info", text3 + "," + Hex.ToHexString(array2)));
			return new PemObject(text, list, array3);
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x000F3838 File Offset: 0x000F2838
		private static byte[] EncodePrivateKey(AsymmetricKeyParameter akp, out string keyType)
		{
			PrivateKeyInfo privateKeyInfo = PrivateKeyInfoFactory.CreatePrivateKeyInfo(akp);
			AlgorithmIdentifier privateKeyAlgorithm = privateKeyInfo.PrivateKeyAlgorithm;
			DerObjectIdentifier derObjectIdentifier = privateKeyAlgorithm.Algorithm;
			if (derObjectIdentifier.Equals(X9ObjectIdentifiers.IdDsa))
			{
				keyType = "DSA";
				DsaParameter instance = DsaParameter.GetInstance(privateKeyAlgorithm.Parameters);
				BigInteger x = ((DsaPrivateKeyParameters)akp).X;
				BigInteger bigInteger = instance.G.ModPow(x, instance.P);
				return new DerSequence(new Asn1Encodable[]
				{
					new DerInteger(0),
					new DerInteger(instance.P),
					new DerInteger(instance.Q),
					new DerInteger(instance.G),
					new DerInteger(bigInteger),
					new DerInteger(x)
				}).GetEncoded();
			}
			if (derObjectIdentifier.Equals(PkcsObjectIdentifiers.RsaEncryption))
			{
				keyType = "RSA";
			}
			else
			{
				if (!derObjectIdentifier.Equals(CryptoProObjectIdentifiers.GostR3410x2001) && !derObjectIdentifier.Equals(X9ObjectIdentifiers.IdECPublicKey))
				{
					throw new ArgumentException("Cannot handle private key of type: " + Platform.GetTypeName(akp), "akp");
				}
				keyType = "EC";
			}
			return privateKeyInfo.ParsePrivateKey().GetEncoded();
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x000F3960 File Offset: 0x000F2960
		public PemObject Generate()
		{
			PemObject pemObject;
			try
			{
				if (this.algorithm != null)
				{
					pemObject = MiscPemGenerator.CreatePemObject(this.obj, this.algorithm, this.password, this.random);
				}
				else
				{
					pemObject = MiscPemGenerator.CreatePemObject(this.obj);
				}
			}
			catch (IOException ex)
			{
				throw new PemGenerationException("encoding exception", ex);
			}
			return pemObject;
		}

		// Token: 0x040016DB RID: 5851
		private object obj;

		// Token: 0x040016DC RID: 5852
		private string algorithm;

		// Token: 0x040016DD RID: 5853
		private char[] password;

		// Token: 0x040016DE RID: 5854
		private SecureRandom random;
	}
}
