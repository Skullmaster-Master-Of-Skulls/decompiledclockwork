using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Kisa;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Ntt;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000253 RID: 595
	public class CmsEnvelopedGenerator
	{
		// Token: 0x06000E6F RID: 3695 RVA: 0x000389D0 File Offset: 0x000379D0
		public CmsEnvelopedGenerator()
			: this(new SecureRandom())
		{
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x000389E8 File Offset: 0x000379E8
		public CmsEnvelopedGenerator(SecureRandom rand)
		{
			this.rand = rand;
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00038A14 File Offset: 0x00037A14
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x00038A28 File Offset: 0x00037A28
		public CmsAttributeTableGenerator UnprotectedAttributeGenerator
		{
			get
			{
				return this.unprotectedAttributeGenerator;
			}
			set
			{
				this.unprotectedAttributeGenerator = value;
			}
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x00038A3C File Offset: 0x00037A3C
		public void AddKeyTransRecipient(X509Certificate cert)
		{
			KeyTransRecipientInfoGenerator keyTransRecipientInfoGenerator = new KeyTransRecipientInfoGenerator();
			keyTransRecipientInfoGenerator.RecipientCert = cert;
			this.recipientInfoGenerators.Add(keyTransRecipientInfoGenerator);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00038A64 File Offset: 0x00037A64
		public void AddKeyTransRecipient(AsymmetricKeyParameter pubKey, byte[] subKeyId)
		{
			KeyTransRecipientInfoGenerator keyTransRecipientInfoGenerator = new KeyTransRecipientInfoGenerator();
			keyTransRecipientInfoGenerator.RecipientPublicKey = pubKey;
			keyTransRecipientInfoGenerator.SubjectKeyIdentifier = new DerOctetString(subKeyId);
			this.recipientInfoGenerators.Add(keyTransRecipientInfoGenerator);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x00038A98 File Offset: 0x00037A98
		public void AddKekRecipient(string keyAlgorithm, KeyParameter key, byte[] keyIdentifier)
		{
			this.AddKekRecipient(keyAlgorithm, key, new KekIdentifier(keyIdentifier, null, null));
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00038AB8 File Offset: 0x00037AB8
		public void AddKekRecipient(string keyAlgorithm, KeyParameter key, KekIdentifier kekIdentifier)
		{
			KekRecipientInfoGenerator kekRecipientInfoGenerator = new KekRecipientInfoGenerator();
			kekRecipientInfoGenerator.KekIdentifier = kekIdentifier;
			kekRecipientInfoGenerator.KeyEncryptionKeyOID = keyAlgorithm;
			kekRecipientInfoGenerator.KeyEncryptionKey = key;
			this.recipientInfoGenerators.Add(kekRecipientInfoGenerator);
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x00038AF0 File Offset: 0x00037AF0
		public void AddPasswordRecipient(CmsPbeKey pbeKey, string kekAlgorithmOid)
		{
			Pbkdf2Params pbkdf2Params = new Pbkdf2Params(pbeKey.Salt, pbeKey.IterationCount);
			PasswordRecipientInfoGenerator passwordRecipientInfoGenerator = new PasswordRecipientInfoGenerator();
			passwordRecipientInfoGenerator.KeyDerivationAlgorithm = new AlgorithmIdentifier(PkcsObjectIdentifiers.IdPbkdf2, pbkdf2Params);
			passwordRecipientInfoGenerator.KeyEncryptionKeyOID = kekAlgorithmOid;
			passwordRecipientInfoGenerator.KeyEncryptionKey = pbeKey.GetEncoded(kekAlgorithmOid);
			this.recipientInfoGenerators.Add(passwordRecipientInfoGenerator);
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x00038B48 File Offset: 0x00037B48
		public void AddKeyAgreementRecipient(string agreementAlgorithm, AsymmetricKeyParameter senderPrivateKey, AsymmetricKeyParameter senderPublicKey, X509Certificate recipientCert, string cekWrapAlgorithm)
		{
			IList list = Platform.CreateArrayList(1);
			list.Add(recipientCert);
			this.AddKeyAgreementRecipients(agreementAlgorithm, senderPrivateKey, senderPublicKey, list, cekWrapAlgorithm);
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00038B74 File Offset: 0x00037B74
		public void AddKeyAgreementRecipients(string agreementAlgorithm, AsymmetricKeyParameter senderPrivateKey, AsymmetricKeyParameter senderPublicKey, ICollection recipientCerts, string cekWrapAlgorithm)
		{
			if (!senderPrivateKey.IsPrivate)
			{
				throw new ArgumentException("Expected private key", "senderPrivateKey");
			}
			if (senderPublicKey.IsPrivate)
			{
				throw new ArgumentException("Expected public key", "senderPublicKey");
			}
			KeyAgreeRecipientInfoGenerator keyAgreeRecipientInfoGenerator = new KeyAgreeRecipientInfoGenerator();
			keyAgreeRecipientInfoGenerator.KeyAgreementOID = new DerObjectIdentifier(agreementAlgorithm);
			keyAgreeRecipientInfoGenerator.KeyEncryptionOID = new DerObjectIdentifier(cekWrapAlgorithm);
			keyAgreeRecipientInfoGenerator.RecipientCerts = recipientCerts;
			keyAgreeRecipientInfoGenerator.SenderKeyPair = new AsymmetricCipherKeyPair(senderPublicKey, senderPrivateKey);
			this.recipientInfoGenerators.Add(keyAgreeRecipientInfoGenerator);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00038BF4 File Offset: 0x00037BF4
		protected internal virtual AlgorithmIdentifier GetAlgorithmIdentifier(string encryptionOid, KeyParameter encKey, Asn1Encodable asn1Params, out ICipherParameters cipherParameters)
		{
			Asn1Object asn1Object;
			if (asn1Params != null)
			{
				asn1Object = asn1Params.ToAsn1Object();
				cipherParameters = ParameterUtilities.GetCipherParameters(encryptionOid, encKey, asn1Object);
			}
			else
			{
				asn1Object = DerNull.Instance;
				cipherParameters = encKey;
			}
			return new AlgorithmIdentifier(new DerObjectIdentifier(encryptionOid), asn1Object);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00038C30 File Offset: 0x00037C30
		protected internal virtual Asn1Encodable GenerateAsn1Parameters(string encryptionOid, byte[] encKeyBytes)
		{
			Asn1Encodable asn1Encodable = null;
			try
			{
				if (encryptionOid.Equals(CmsEnvelopedGenerator.RC2Cbc))
				{
					byte[] array = new byte[8];
					this.rand.NextBytes(array);
					int num = encKeyBytes.Length * 8;
					int num2;
					if (num < 256)
					{
						num2 = (int)CmsEnvelopedGenerator.rc2Table[num];
					}
					else
					{
						num2 = num;
					}
					asn1Encodable = new RC2CbcParameter(num2, array);
				}
				else
				{
					asn1Encodable = ParameterUtilities.GenerateParameters(encryptionOid, this.rand);
				}
			}
			catch (SecurityUtilityException)
			{
			}
			return asn1Encodable;
		}

		// Token: 0x04000901 RID: 2305
		public const string IdeaCbc = "1.3.6.1.4.1.188.7.1.1.2";

		// Token: 0x04000902 RID: 2306
		public const string Cast5Cbc = "1.2.840.113533.7.66.10";

		// Token: 0x04000903 RID: 2307
		internal static readonly short[] rc2Table = new short[]
		{
			189, 86, 234, 242, 162, 241, 172, 42, 176, 147,
			209, 156, 27, 51, 253, 208, 48, 4, 182, 220,
			125, 223, 50, 75, 247, 203, 69, 155, 49, 187,
			33, 90, 65, 159, 225, 217, 74, 77, 158, 218,
			160, 104, 44, 195, 39, 95, 128, 54, 62, 238,
			251, 149, 26, 254, 206, 168, 52, 169, 19, 240,
			166, 63, 216, 12, 120, 36, 175, 35, 82, 193,
			103, 23, 245, 102, 144, 231, 232, 7, 184, 96,
			72, 230, 30, 83, 243, 146, 164, 114, 140, 8,
			21, 110, 134, 0, 132, 250, 244, 127, 138, 66,
			25, 246, 219, 205, 20, 141, 80, 18, 186, 60,
			6, 78, 236, 179, 53, 17, 161, 136, 142, 43,
			148, 153, 183, 113, 116, 211, 228, 191, 58, 222,
			150, 14, 188, 10, 237, 119, 252, 55, 107, 3,
			121, 137, 98, 198, 215, 192, 210, 124, 106, 139,
			34, 163, 91, 5, 93, 2, 117, 213, 97, 227,
			24, 143, 85, 81, 173, 31, 11, 94, 133, 229,
			194, 87, 99, 202, 61, 108, 180, 197, 204, 112,
			178, 145, 89, 13, 71, 32, 200, 79, 88, 224,
			1, 226, 22, 56, 196, 111, 59, 15, 101, 70,
			190, 126, 45, 123, 130, 249, 64, 181, 29, 115,
			248, 235, 38, 199, 135, 151, 37, 84, 177, 40,
			170, 152, 157, 165, 100, 109, 122, 212, 16, 129,
			68, 239, 73, 214, 174, 46, 221, 118, 92, 47,
			167, 28, 201, 9, 105, 154, 131, 207, 41, 57,
			185, 233, 76, 255, 67, 171
		};

		// Token: 0x04000904 RID: 2308
		public static readonly string DesEde3Cbc = PkcsObjectIdentifiers.DesEde3Cbc.Id;

		// Token: 0x04000905 RID: 2309
		public static readonly string RC2Cbc = PkcsObjectIdentifiers.RC2Cbc.Id;

		// Token: 0x04000906 RID: 2310
		public static readonly string Aes128Cbc = NistObjectIdentifiers.IdAes128Cbc.Id;

		// Token: 0x04000907 RID: 2311
		public static readonly string Aes192Cbc = NistObjectIdentifiers.IdAes192Cbc.Id;

		// Token: 0x04000908 RID: 2312
		public static readonly string Aes256Cbc = NistObjectIdentifiers.IdAes256Cbc.Id;

		// Token: 0x04000909 RID: 2313
		public static readonly string Camellia128Cbc = NttObjectIdentifiers.IdCamellia128Cbc.Id;

		// Token: 0x0400090A RID: 2314
		public static readonly string Camellia192Cbc = NttObjectIdentifiers.IdCamellia192Cbc.Id;

		// Token: 0x0400090B RID: 2315
		public static readonly string Camellia256Cbc = NttObjectIdentifiers.IdCamellia256Cbc.Id;

		// Token: 0x0400090C RID: 2316
		public static readonly string SeedCbc = KisaObjectIdentifiers.IdSeedCbc.Id;

		// Token: 0x0400090D RID: 2317
		public static readonly string DesEde3Wrap = PkcsObjectIdentifiers.IdAlgCms3DesWrap.Id;

		// Token: 0x0400090E RID: 2318
		public static readonly string Aes128Wrap = NistObjectIdentifiers.IdAes128Wrap.Id;

		// Token: 0x0400090F RID: 2319
		public static readonly string Aes192Wrap = NistObjectIdentifiers.IdAes192Wrap.Id;

		// Token: 0x04000910 RID: 2320
		public static readonly string Aes256Wrap = NistObjectIdentifiers.IdAes256Wrap.Id;

		// Token: 0x04000911 RID: 2321
		public static readonly string Camellia128Wrap = NttObjectIdentifiers.IdCamellia128Wrap.Id;

		// Token: 0x04000912 RID: 2322
		public static readonly string Camellia192Wrap = NttObjectIdentifiers.IdCamellia192Wrap.Id;

		// Token: 0x04000913 RID: 2323
		public static readonly string Camellia256Wrap = NttObjectIdentifiers.IdCamellia256Wrap.Id;

		// Token: 0x04000914 RID: 2324
		public static readonly string SeedWrap = KisaObjectIdentifiers.IdNpkiAppCmsSeedWrap.Id;

		// Token: 0x04000915 RID: 2325
		public static readonly string ECDHSha1Kdf = X9ObjectIdentifiers.DHSinglePassStdDHSha1KdfScheme.Id;

		// Token: 0x04000916 RID: 2326
		public static readonly string ECMqvSha1Kdf = X9ObjectIdentifiers.MqvSinglePassSha1KdfScheme.Id;

		// Token: 0x04000917 RID: 2327
		internal readonly IList recipientInfoGenerators = Platform.CreateArrayList();

		// Token: 0x04000918 RID: 2328
		internal readonly SecureRandom rand;

		// Token: 0x04000919 RID: 2329
		internal CmsAttributeTableGenerator unprotectedAttributeGenerator = null;
	}
}
