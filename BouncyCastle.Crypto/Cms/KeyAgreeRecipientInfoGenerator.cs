using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Cms.Ecc;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200028A RID: 650
	internal class KeyAgreeRecipientInfoGenerator : RecipientInfoGenerator
	{
		// Token: 0x06000FD4 RID: 4052 RVA: 0x0003FB68 File Offset: 0x0003EB68
		internal KeyAgreeRecipientInfoGenerator()
		{
		}

		// Token: 0x17000358 RID: 856
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x0003FB7C File Offset: 0x0003EB7C
		internal DerObjectIdentifier KeyAgreementOID
		{
			set
			{
				this.keyAgreementOID = value;
			}
		}

		// Token: 0x17000359 RID: 857
		// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x0003FB90 File Offset: 0x0003EB90
		internal DerObjectIdentifier KeyEncryptionOID
		{
			set
			{
				this.keyEncryptionOID = value;
			}
		}

		// Token: 0x1700035A RID: 858
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x0003FBA4 File Offset: 0x0003EBA4
		internal ICollection RecipientCerts
		{
			set
			{
				this.recipientCerts = Platform.CreateArrayList(value);
			}
		}

		// Token: 0x1700035B RID: 859
		// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0003FBC0 File Offset: 0x0003EBC0
		internal AsymmetricCipherKeyPair SenderKeyPair
		{
			set
			{
				this.senderKeyPair = value;
			}
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0003FBD4 File Offset: 0x0003EBD4
		public RecipientInfo Generate(KeyParameter contentEncryptionKey, SecureRandom random)
		{
			byte[] key = contentEncryptionKey.GetKey();
			AsymmetricKeyParameter @public = this.senderKeyPair.Public;
			ICipherParameters cipherParameters = this.senderKeyPair.Private;
			OriginatorIdentifierOrKey originatorIdentifierOrKey;
			try
			{
				originatorIdentifierOrKey = new OriginatorIdentifierOrKey(KeyAgreeRecipientInfoGenerator.CreateOriginatorPublicKey(@public));
			}
			catch (IOException ex)
			{
				throw new InvalidKeyException("cannot extract originator public key: " + ex);
			}
			Asn1OctetString asn1OctetString = null;
			if (this.keyAgreementOID.Id.Equals(CmsEnvelopedGenerator.ECMqvSha1Kdf))
			{
				try
				{
					IAsymmetricCipherKeyPairGenerator keyPairGenerator = GeneratorUtilities.GetKeyPairGenerator(this.keyAgreementOID);
					keyPairGenerator.Init(((ECPublicKeyParameters)@public).CreateKeyGenerationParameters(random));
					AsymmetricCipherKeyPair asymmetricCipherKeyPair = keyPairGenerator.GenerateKeyPair();
					asn1OctetString = new DerOctetString(new MQVuserKeyingMaterial(KeyAgreeRecipientInfoGenerator.CreateOriginatorPublicKey(asymmetricCipherKeyPair.Public), null));
					cipherParameters = new MqvPrivateParameters((ECPrivateKeyParameters)cipherParameters, (ECPrivateKeyParameters)asymmetricCipherKeyPair.Private, (ECPublicKeyParameters)asymmetricCipherKeyPair.Public);
				}
				catch (IOException ex2)
				{
					throw new InvalidKeyException("cannot extract MQV ephemeral public key: " + ex2);
				}
				catch (SecurityUtilityException ex3)
				{
					throw new InvalidKeyException("cannot determine MQV ephemeral key pair parameters from public key: " + ex3);
				}
			}
			DerSequence derSequence = new DerSequence(new Asn1Encodable[]
			{
				this.keyEncryptionOID,
				DerNull.Instance
			});
			AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(this.keyAgreementOID, derSequence);
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in this.recipientCerts)
			{
				X509Certificate x509Certificate = (X509Certificate)obj;
				TbsCertificateStructure instance;
				try
				{
					instance = TbsCertificateStructure.GetInstance(Asn1Object.FromByteArray(x509Certificate.GetTbsCertificate()));
				}
				catch (Exception)
				{
					throw new ArgumentException("can't extract TBS structure from certificate");
				}
				IssuerAndSerialNumber issuerAndSerialNumber = new IssuerAndSerialNumber(instance.Issuer, instance.SerialNumber.Value);
				KeyAgreeRecipientIdentifier keyAgreeRecipientIdentifier = new KeyAgreeRecipientIdentifier(issuerAndSerialNumber);
				ICipherParameters cipherParameters2 = x509Certificate.GetPublicKey();
				if (this.keyAgreementOID.Id.Equals(CmsEnvelopedGenerator.ECMqvSha1Kdf))
				{
					cipherParameters2 = new MqvPublicParameters((ECPublicKeyParameters)cipherParameters2, (ECPublicKeyParameters)cipherParameters2);
				}
				IBasicAgreement basicAgreementWithKdf = AgreementUtilities.GetBasicAgreementWithKdf(this.keyAgreementOID, this.keyEncryptionOID.Id);
				basicAgreementWithKdf.Init(new ParametersWithRandom(cipherParameters, random));
				BigInteger bigInteger = basicAgreementWithKdf.CalculateAgreement(cipherParameters2);
				int num = GeneratorUtilities.GetDefaultKeySize(this.keyEncryptionOID) / 8;
				byte[] array = X9IntegerConverter.IntegerToBytes(bigInteger, num);
				KeyParameter keyParameter = ParameterUtilities.CreateKeyParameter(this.keyEncryptionOID, array);
				IWrapper wrapper = KeyAgreeRecipientInfoGenerator.Helper.CreateWrapper(this.keyEncryptionOID.Id);
				wrapper.Init(true, new ParametersWithRandom(keyParameter, random));
				byte[] array2 = wrapper.Wrap(key, 0, key.Length);
				Asn1OctetString asn1OctetString2 = new DerOctetString(array2);
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new RecipientEncryptedKey(keyAgreeRecipientIdentifier, asn1OctetString2)
				});
			}
			return new RecipientInfo(new KeyAgreeRecipientInfo(originatorIdentifierOrKey, asn1OctetString, algorithmIdentifier, new DerSequence(asn1EncodableVector)));
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0003FF14 File Offset: 0x0003EF14
		private static OriginatorPublicKey CreateOriginatorPublicKey(AsymmetricKeyParameter publicKey)
		{
			SubjectPublicKeyInfo subjectPublicKeyInfo = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(publicKey);
			return new OriginatorPublicKey(new AlgorithmIdentifier(subjectPublicKeyInfo.AlgorithmID.Algorithm, DerNull.Instance), subjectPublicKeyInfo.PublicKeyData.GetBytes());
		}

		// Token: 0x040009D1 RID: 2513
		private static readonly CmsEnvelopedHelper Helper = CmsEnvelopedHelper.Instance;

		// Token: 0x040009D2 RID: 2514
		private DerObjectIdentifier keyAgreementOID;

		// Token: 0x040009D3 RID: 2515
		private DerObjectIdentifier keyEncryptionOID;

		// Token: 0x040009D4 RID: 2516
		private IList recipientCerts;

		// Token: 0x040009D5 RID: 2517
		private AsymmetricCipherKeyPair senderKeyPair;
	}
}
