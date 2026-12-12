using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000264 RID: 612
	public class CmsEnvelopedDataGenerator : CmsEnvelopedGenerator
	{
		// Token: 0x06000EC3 RID: 3779 RVA: 0x0003A168 File Offset: 0x00039168
		public CmsEnvelopedDataGenerator()
		{
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0003A17C File Offset: 0x0003917C
		public CmsEnvelopedDataGenerator(SecureRandom rand)
			: base(rand)
		{
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0003A190 File Offset: 0x00039190
		private CmsEnvelopedData Generate(CmsProcessable content, string encryptionOid, CipherKeyGenerator keyGen)
		{
			AlgorithmIdentifier algorithmIdentifier = null;
			KeyParameter keyParameter;
			Asn1OctetString asn1OctetString;
			try
			{
				byte[] array = keyGen.GenerateKey();
				keyParameter = ParameterUtilities.CreateKeyParameter(encryptionOid, array);
				Asn1Encodable asn1Encodable = this.GenerateAsn1Parameters(encryptionOid, array);
				ICipherParameters cipherParameters;
				algorithmIdentifier = this.GetAlgorithmIdentifier(encryptionOid, keyParameter, asn1Encodable, out cipherParameters);
				IBufferedCipher cipher = CipherUtilities.GetCipher(encryptionOid);
				cipher.Init(true, new ParametersWithRandom(cipherParameters, this.rand));
				MemoryStream memoryStream = new MemoryStream();
				CipherStream cipherStream = new CipherStream(memoryStream, null, cipher);
				content.Write(cipherStream);
				Platform.Dispose(cipherStream);
				asn1OctetString = new BerOctetString(memoryStream.ToArray());
			}
			catch (SecurityUtilityException ex)
			{
				throw new CmsException("couldn't create cipher.", ex);
			}
			catch (InvalidKeyException ex2)
			{
				throw new CmsException("key invalid in message.", ex2);
			}
			catch (IOException ex3)
			{
				throw new CmsException("exception decoding algorithm parameters.", ex3);
			}
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in this.recipientInfoGenerators)
			{
				RecipientInfoGenerator recipientInfoGenerator = (RecipientInfoGenerator)obj;
				try
				{
					asn1EncodableVector.Add(new Asn1Encodable[] { recipientInfoGenerator.Generate(keyParameter, this.rand) });
				}
				catch (InvalidKeyException ex4)
				{
					throw new CmsException("key inappropriate for algorithm.", ex4);
				}
				catch (GeneralSecurityException ex5)
				{
					throw new CmsException("error making encrypted content.", ex5);
				}
			}
			EncryptedContentInfo encryptedContentInfo = new EncryptedContentInfo(CmsObjectIdentifiers.Data, algorithmIdentifier, asn1OctetString);
			Asn1Set asn1Set = null;
			if (this.unprotectedAttributeGenerator != null)
			{
				Org.BouncyCastle.Asn1.Cms.AttributeTable attributes = this.unprotectedAttributeGenerator.GetAttributes(Platform.CreateHashtable());
				asn1Set = new BerSet(attributes.ToAsn1EncodableVector());
			}
			ContentInfo contentInfo = new ContentInfo(CmsObjectIdentifiers.EnvelopedData, new EnvelopedData(null, new DerSet(asn1EncodableVector), encryptedContentInfo, asn1Set));
			return new CmsEnvelopedData(contentInfo);
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0003A3C0 File Offset: 0x000393C0
		public CmsEnvelopedData Generate(CmsProcessable content, string encryptionOid)
		{
			CmsEnvelopedData cmsEnvelopedData;
			try
			{
				CipherKeyGenerator keyGenerator = GeneratorUtilities.GetKeyGenerator(encryptionOid);
				keyGenerator.Init(new KeyGenerationParameters(this.rand, keyGenerator.DefaultStrength));
				cmsEnvelopedData = this.Generate(content, encryptionOid, keyGenerator);
			}
			catch (SecurityUtilityException ex)
			{
				throw new CmsException("can't find key generation algorithm.", ex);
			}
			return cmsEnvelopedData;
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0003A424 File Offset: 0x00039424
		public CmsEnvelopedData Generate(CmsProcessable content, string encryptionOid, int keySize)
		{
			CmsEnvelopedData cmsEnvelopedData;
			try
			{
				CipherKeyGenerator keyGenerator = GeneratorUtilities.GetKeyGenerator(encryptionOid);
				keyGenerator.Init(new KeyGenerationParameters(this.rand, keySize));
				cmsEnvelopedData = this.Generate(content, encryptionOid, keyGenerator);
			}
			catch (SecurityUtilityException ex)
			{
				throw new CmsException("can't find key generation algorithm.", ex);
			}
			return cmsEnvelopedData;
		}
	}
}
