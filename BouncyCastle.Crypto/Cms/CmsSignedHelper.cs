using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Eac;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200027D RID: 637
	internal class CmsSignedHelper
	{
		// Token: 0x06000F89 RID: 3977 RVA: 0x0003E1B8 File Offset: 0x0003D1B8
		private static void AddEntries(DerObjectIdentifier oid, string digest, string encryption)
		{
			string id = oid.Id;
			CmsSignedHelper.digestAlgs.Add(id, digest);
			CmsSignedHelper.encryptionAlgs.Add(id, encryption);
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x0003E1E4 File Offset: 0x0003D1E4
		static CmsSignedHelper()
		{
			CmsSignedHelper.AddEntries(NistObjectIdentifiers.DsaWithSha224, "SHA224", "DSA");
			CmsSignedHelper.AddEntries(NistObjectIdentifiers.DsaWithSha256, "SHA256", "DSA");
			CmsSignedHelper.AddEntries(NistObjectIdentifiers.DsaWithSha384, "SHA384", "DSA");
			CmsSignedHelper.AddEntries(NistObjectIdentifiers.DsaWithSha512, "SHA512", "DSA");
			CmsSignedHelper.AddEntries(OiwObjectIdentifiers.DsaWithSha1, "SHA1", "DSA");
			CmsSignedHelper.AddEntries(OiwObjectIdentifiers.MD4WithRsa, "MD4", "RSA");
			CmsSignedHelper.AddEntries(OiwObjectIdentifiers.MD4WithRsaEncryption, "MD4", "RSA");
			CmsSignedHelper.AddEntries(OiwObjectIdentifiers.MD5WithRsa, "MD5", "RSA");
			CmsSignedHelper.AddEntries(OiwObjectIdentifiers.Sha1WithRsa, "SHA1", "RSA");
			CmsSignedHelper.AddEntries(PkcsObjectIdentifiers.MD2WithRsaEncryption, "MD2", "RSA");
			CmsSignedHelper.AddEntries(PkcsObjectIdentifiers.MD4WithRsaEncryption, "MD4", "RSA");
			CmsSignedHelper.AddEntries(PkcsObjectIdentifiers.MD5WithRsaEncryption, "MD5", "RSA");
			CmsSignedHelper.AddEntries(PkcsObjectIdentifiers.Sha1WithRsaEncryption, "SHA1", "RSA");
			CmsSignedHelper.AddEntries(PkcsObjectIdentifiers.Sha224WithRsaEncryption, "SHA224", "RSA");
			CmsSignedHelper.AddEntries(PkcsObjectIdentifiers.Sha256WithRsaEncryption, "SHA256", "RSA");
			CmsSignedHelper.AddEntries(PkcsObjectIdentifiers.Sha384WithRsaEncryption, "SHA384", "RSA");
			CmsSignedHelper.AddEntries(PkcsObjectIdentifiers.Sha512WithRsaEncryption, "SHA512", "RSA");
			CmsSignedHelper.AddEntries(X9ObjectIdentifiers.ECDsaWithSha1, "SHA1", "ECDSA");
			CmsSignedHelper.AddEntries(X9ObjectIdentifiers.ECDsaWithSha224, "SHA224", "ECDSA");
			CmsSignedHelper.AddEntries(X9ObjectIdentifiers.ECDsaWithSha256, "SHA256", "ECDSA");
			CmsSignedHelper.AddEntries(X9ObjectIdentifiers.ECDsaWithSha384, "SHA384", "ECDSA");
			CmsSignedHelper.AddEntries(X9ObjectIdentifiers.ECDsaWithSha512, "SHA512", "ECDSA");
			CmsSignedHelper.AddEntries(X9ObjectIdentifiers.IdDsaWithSha1, "SHA1", "DSA");
			CmsSignedHelper.AddEntries(EacObjectIdentifiers.id_TA_ECDSA_SHA_1, "SHA1", "ECDSA");
			CmsSignedHelper.AddEntries(EacObjectIdentifiers.id_TA_ECDSA_SHA_224, "SHA224", "ECDSA");
			CmsSignedHelper.AddEntries(EacObjectIdentifiers.id_TA_ECDSA_SHA_256, "SHA256", "ECDSA");
			CmsSignedHelper.AddEntries(EacObjectIdentifiers.id_TA_ECDSA_SHA_384, "SHA384", "ECDSA");
			CmsSignedHelper.AddEntries(EacObjectIdentifiers.id_TA_ECDSA_SHA_512, "SHA512", "ECDSA");
			CmsSignedHelper.AddEntries(EacObjectIdentifiers.id_TA_RSA_v1_5_SHA_1, "SHA1", "RSA");
			CmsSignedHelper.AddEntries(EacObjectIdentifiers.id_TA_RSA_v1_5_SHA_256, "SHA256", "RSA");
			CmsSignedHelper.AddEntries(EacObjectIdentifiers.id_TA_RSA_PSS_SHA_1, "SHA1", "RSAandMGF1");
			CmsSignedHelper.AddEntries(EacObjectIdentifiers.id_TA_RSA_PSS_SHA_256, "SHA256", "RSAandMGF1");
			CmsSignedHelper.encryptionAlgs.Add(X9ObjectIdentifiers.IdDsa.Id, "DSA");
			CmsSignedHelper.encryptionAlgs.Add(PkcsObjectIdentifiers.RsaEncryption.Id, "RSA");
			CmsSignedHelper.encryptionAlgs.Add(TeleTrusTObjectIdentifiers.TeleTrusTRsaSignatureAlgorithm, "RSA");
			CmsSignedHelper.encryptionAlgs.Add(X509ObjectIdentifiers.IdEARsa.Id, "RSA");
			CmsSignedHelper.encryptionAlgs.Add(CmsSignedGenerator.EncryptionRsaPss, "RSAandMGF1");
			CmsSignedHelper.encryptionAlgs.Add(CryptoProObjectIdentifiers.GostR3410x94.Id, "GOST3410");
			CmsSignedHelper.encryptionAlgs.Add(CryptoProObjectIdentifiers.GostR3410x2001.Id, "ECGOST3410");
			CmsSignedHelper.encryptionAlgs.Add("1.3.6.1.4.1.5849.1.6.2", "ECGOST3410");
			CmsSignedHelper.encryptionAlgs.Add("1.3.6.1.4.1.5849.1.1.5", "GOST3410");
			CmsSignedHelper.digestAlgs.Add(PkcsObjectIdentifiers.MD2.Id, "MD2");
			CmsSignedHelper.digestAlgs.Add(PkcsObjectIdentifiers.MD4.Id, "MD4");
			CmsSignedHelper.digestAlgs.Add(PkcsObjectIdentifiers.MD5.Id, "MD5");
			CmsSignedHelper.digestAlgs.Add(OiwObjectIdentifiers.IdSha1.Id, "SHA1");
			CmsSignedHelper.digestAlgs.Add(NistObjectIdentifiers.IdSha224.Id, "SHA224");
			CmsSignedHelper.digestAlgs.Add(NistObjectIdentifiers.IdSha256.Id, "SHA256");
			CmsSignedHelper.digestAlgs.Add(NistObjectIdentifiers.IdSha384.Id, "SHA384");
			CmsSignedHelper.digestAlgs.Add(NistObjectIdentifiers.IdSha512.Id, "SHA512");
			CmsSignedHelper.digestAlgs.Add(TeleTrusTObjectIdentifiers.RipeMD128.Id, "RIPEMD128");
			CmsSignedHelper.digestAlgs.Add(TeleTrusTObjectIdentifiers.RipeMD160.Id, "RIPEMD160");
			CmsSignedHelper.digestAlgs.Add(TeleTrusTObjectIdentifiers.RipeMD256.Id, "RIPEMD256");
			CmsSignedHelper.digestAlgs.Add(CryptoProObjectIdentifiers.GostR3411.Id, "GOST3411");
			CmsSignedHelper.digestAlgs.Add("1.3.6.1.4.1.5849.1.2.1", "GOST3411");
			CmsSignedHelper.digestAliases.Add("SHA1", new string[] { "SHA-1" });
			CmsSignedHelper.digestAliases.Add("SHA224", new string[] { "SHA-224" });
			CmsSignedHelper.digestAliases.Add("SHA256", new string[] { "SHA-256" });
			CmsSignedHelper.digestAliases.Add("SHA384", new string[] { "SHA-384" });
			CmsSignedHelper.digestAliases.Add("SHA512", new string[] { "SHA-512" });
			CmsSignedHelper.noParams.Add(CmsSignedGenerator.EncryptionDsa);
			CmsSignedHelper.noParams.Add(CmsSignedHelper.EncryptionECDsaWithSha1);
			CmsSignedHelper.noParams.Add(CmsSignedHelper.EncryptionECDsaWithSha224);
			CmsSignedHelper.noParams.Add(CmsSignedHelper.EncryptionECDsaWithSha256);
			CmsSignedHelper.noParams.Add(CmsSignedHelper.EncryptionECDsaWithSha384);
			CmsSignedHelper.noParams.Add(CmsSignedHelper.EncryptionECDsaWithSha512);
			CmsSignedHelper.ecAlgorithms.Add(CmsSignedGenerator.DigestSha1, CmsSignedHelper.EncryptionECDsaWithSha1);
			CmsSignedHelper.ecAlgorithms.Add(CmsSignedGenerator.DigestSha224, CmsSignedHelper.EncryptionECDsaWithSha224);
			CmsSignedHelper.ecAlgorithms.Add(CmsSignedGenerator.DigestSha256, CmsSignedHelper.EncryptionECDsaWithSha256);
			CmsSignedHelper.ecAlgorithms.Add(CmsSignedGenerator.DigestSha384, CmsSignedHelper.EncryptionECDsaWithSha384);
			CmsSignedHelper.ecAlgorithms.Add(CmsSignedGenerator.DigestSha512, CmsSignedHelper.EncryptionECDsaWithSha512);
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0003E860 File Offset: 0x0003D860
		internal string GetDigestAlgName(string digestAlgOid)
		{
			string text = (string)CmsSignedHelper.digestAlgs[digestAlgOid];
			if (text != null)
			{
				return text;
			}
			return digestAlgOid;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0003E884 File Offset: 0x0003D884
		internal AlgorithmIdentifier GetEncAlgorithmIdentifier(DerObjectIdentifier encOid, Asn1Encodable sigX509Parameters)
		{
			if (CmsSignedHelper.noParams.Contains(encOid.Id))
			{
				return new AlgorithmIdentifier(encOid);
			}
			return new AlgorithmIdentifier(encOid, sigX509Parameters);
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x0003E8B4 File Offset: 0x0003D8B4
		internal string[] GetDigestAliases(string algName)
		{
			string[] array = (string[])CmsSignedHelper.digestAliases[algName];
			if (array != null)
			{
				return (string[])array.Clone();
			}
			return new string[0];
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x0003E8E8 File Offset: 0x0003D8E8
		internal string GetEncryptionAlgName(string encryptionAlgOid)
		{
			string text = (string)CmsSignedHelper.encryptionAlgs[encryptionAlgOid];
			if (text != null)
			{
				return text;
			}
			return encryptionAlgOid;
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0003E90C File Offset: 0x0003D90C
		internal IDigest GetDigestInstance(string algorithm)
		{
			IDigest digest;
			try
			{
				digest = DigestUtilities.GetDigest(algorithm);
			}
			catch (SecurityUtilityException ex)
			{
				foreach (string text in this.GetDigestAliases(algorithm))
				{
					try
					{
						return DigestUtilities.GetDigest(text);
					}
					catch (SecurityUtilityException)
					{
					}
				}
				throw ex;
			}
			return digest;
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x0003E988 File Offset: 0x0003D988
		internal ISigner GetSignatureInstance(string algorithm)
		{
			return SignerUtilities.GetSigner(algorithm);
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x0003E99C File Offset: 0x0003D99C
		internal IX509Store CreateAttributeStore(string type, Asn1Set certSet)
		{
			IList list = Platform.CreateArrayList();
			if (certSet != null)
			{
				foreach (object obj in certSet)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
					try
					{
						Asn1Object asn1Object = asn1Encodable.ToAsn1Object();
						if (asn1Object is Asn1TaggedObject)
						{
							Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)asn1Object;
							if (asn1TaggedObject.TagNo == 2)
							{
								list.Add(new X509V2AttributeCertificate(Asn1Sequence.GetInstance(asn1TaggedObject, false).GetEncoded()));
							}
						}
					}
					catch (Exception ex)
					{
						throw new CmsException("can't re-encode attribute certificate!", ex);
					}
				}
			}
			IX509Store ix509Store;
			try
			{
				ix509Store = X509StoreFactory.Create("AttributeCertificate/" + type, new X509CollectionStoreParameters(list));
			}
			catch (ArgumentException ex2)
			{
				throw new CmsException("can't setup the X509Store", ex2);
			}
			return ix509Store;
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0003EAA8 File Offset: 0x0003DAA8
		internal IX509Store CreateCertificateStore(string type, Asn1Set certSet)
		{
			IList list = Platform.CreateArrayList();
			if (certSet != null)
			{
				this.AddCertsFromSet(list, certSet);
			}
			IX509Store ix509Store;
			try
			{
				ix509Store = X509StoreFactory.Create("Certificate/" + type, new X509CollectionStoreParameters(list));
			}
			catch (ArgumentException ex)
			{
				throw new CmsException("can't setup the X509Store", ex);
			}
			return ix509Store;
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0003EB0C File Offset: 0x0003DB0C
		internal IX509Store CreateCrlStore(string type, Asn1Set crlSet)
		{
			IList list = Platform.CreateArrayList();
			if (crlSet != null)
			{
				this.AddCrlsFromSet(list, crlSet);
			}
			IX509Store ix509Store;
			try
			{
				ix509Store = X509StoreFactory.Create("CRL/" + type, new X509CollectionStoreParameters(list));
			}
			catch (ArgumentException ex)
			{
				throw new CmsException("can't setup the X509Store", ex);
			}
			return ix509Store;
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0003EB70 File Offset: 0x0003DB70
		private void AddCertsFromSet(IList certs, Asn1Set certSet)
		{
			X509CertificateParser x509CertificateParser = new X509CertificateParser();
			foreach (object obj in certSet)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				try
				{
					Asn1Object asn1Object = asn1Encodable.ToAsn1Object();
					if (asn1Object is Asn1Sequence)
					{
						certs.Add(x509CertificateParser.ReadCertificate(asn1Object.GetEncoded()));
					}
				}
				catch (Exception ex)
				{
					throw new CmsException("can't re-encode certificate!", ex);
				}
			}
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0003EC20 File Offset: 0x0003DC20
		private void AddCrlsFromSet(IList crls, Asn1Set crlSet)
		{
			X509CrlParser x509CrlParser = new X509CrlParser();
			foreach (object obj in crlSet)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				try
				{
					crls.Add(x509CrlParser.ReadCrl(asn1Encodable.GetEncoded()));
				}
				catch (Exception ex)
				{
					throw new CmsException("can't re-encode CRL!", ex);
				}
			}
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0003ECBC File Offset: 0x0003DCBC
		internal AlgorithmIdentifier FixAlgID(AlgorithmIdentifier algId)
		{
			if (algId.Parameters == null)
			{
				return new AlgorithmIdentifier(algId.Algorithm, DerNull.Instance);
			}
			return algId;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x0003ECE4 File Offset: 0x0003DCE4
		internal string GetEncOid(AsymmetricKeyParameter key, string digestOID)
		{
			string text;
			if (key is RsaKeyParameters)
			{
				if (!((RsaKeyParameters)key).IsPrivate)
				{
					throw new ArgumentException("Expected RSA private key");
				}
				text = CmsSignedGenerator.EncryptionRsa;
			}
			else if (key is DsaPrivateKeyParameters)
			{
				if (digestOID.Equals(CmsSignedGenerator.DigestSha1))
				{
					text = CmsSignedGenerator.EncryptionDsa;
				}
				else if (digestOID.Equals(CmsSignedGenerator.DigestSha224))
				{
					text = NistObjectIdentifiers.DsaWithSha224.Id;
				}
				else if (digestOID.Equals(CmsSignedGenerator.DigestSha256))
				{
					text = NistObjectIdentifiers.DsaWithSha256.Id;
				}
				else if (digestOID.Equals(CmsSignedGenerator.DigestSha384))
				{
					text = NistObjectIdentifiers.DsaWithSha384.Id;
				}
				else
				{
					if (!digestOID.Equals(CmsSignedGenerator.DigestSha512))
					{
						throw new ArgumentException("can't mix DSA with anything but SHA1/SHA2");
					}
					text = NistObjectIdentifiers.DsaWithSha512.Id;
				}
			}
			else if (key is ECPrivateKeyParameters)
			{
				ECPrivateKeyParameters ecprivateKeyParameters = (ECPrivateKeyParameters)key;
				string algorithmName = ecprivateKeyParameters.AlgorithmName;
				if (algorithmName == "ECGOST3410")
				{
					text = CmsSignedGenerator.EncryptionECGost3410;
				}
				else
				{
					text = (string)CmsSignedHelper.ecAlgorithms[digestOID];
					if (text == null)
					{
						throw new ArgumentException("can't mix ECDSA with anything but SHA family digests");
					}
				}
			}
			else
			{
				if (!(key is Gost3410PrivateKeyParameters))
				{
					throw new ArgumentException("Unknown algorithm in CmsSignedGenerator.GetEncOid");
				}
				text = CmsSignedGenerator.EncryptionGost3410;
			}
			return text;
		}

		// Token: 0x040009B4 RID: 2484
		internal static readonly CmsSignedHelper Instance = new CmsSignedHelper();

		// Token: 0x040009B5 RID: 2485
		private static readonly string EncryptionECDsaWithSha1 = X9ObjectIdentifiers.ECDsaWithSha1.Id;

		// Token: 0x040009B6 RID: 2486
		private static readonly string EncryptionECDsaWithSha224 = X9ObjectIdentifiers.ECDsaWithSha224.Id;

		// Token: 0x040009B7 RID: 2487
		private static readonly string EncryptionECDsaWithSha256 = X9ObjectIdentifiers.ECDsaWithSha256.Id;

		// Token: 0x040009B8 RID: 2488
		private static readonly string EncryptionECDsaWithSha384 = X9ObjectIdentifiers.ECDsaWithSha384.Id;

		// Token: 0x040009B9 RID: 2489
		private static readonly string EncryptionECDsaWithSha512 = X9ObjectIdentifiers.ECDsaWithSha512.Id;

		// Token: 0x040009BA RID: 2490
		private static readonly IDictionary encryptionAlgs = Platform.CreateHashtable();

		// Token: 0x040009BB RID: 2491
		private static readonly IDictionary digestAlgs = Platform.CreateHashtable();

		// Token: 0x040009BC RID: 2492
		private static readonly IDictionary digestAliases = Platform.CreateHashtable();

		// Token: 0x040009BD RID: 2493
		private static readonly ISet noParams = new HashSet();

		// Token: 0x040009BE RID: 2494
		private static readonly IDictionary ecAlgorithms = Platform.CreateHashtable();
	}
}
