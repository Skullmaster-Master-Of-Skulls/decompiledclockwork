using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Cms
{
	/// <remarks>
	/// General class for generating a CMS enveloped-data message.
	///
	/// A simple example of usage.
	///
	/// <pre>
	///      CmsEnvelopedDataGenerator  fact = new CmsEnvelopedDataGenerator();
	///
	///      fact.AddKeyTransRecipient(cert);
	///
	///      CmsEnvelopedData         data = fact.Generate(content, algorithm);
	/// </pre>
	/// </remarks>
	// Token: 0x02000137 RID: 311
	public class CmsEnvelopedDataGenerator : CmsEnvelopedGenerator
	{
		// Token: 0x06000B61 RID: 2913 RVA: 0x00040094 File Offset: 0x0003F094
		public CmsEnvelopedDataGenerator()
		{
		}

		/// <summary>Constructor allowing specific source of randomness</summary>
		/// <param name="rand">Instance of <c>SecureRandom</c> to use.</param>
		// Token: 0x06000B62 RID: 2914 RVA: 0x0004009C File Offset: 0x0003F09C
		public CmsEnvelopedDataGenerator(SecureRandom rand)
			: base(rand)
		{
		}

		/// <summary>
		/// Generate an enveloped object that contains a CMS Enveloped Data
		/// object using the passed in key generator.
		/// </summary>
		// Token: 0x06000B63 RID: 2915 RVA: 0x000400A8 File Offset: 0x0003F0A8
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
				cipherStream.Close();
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
			ContentInfo contentInfo = new ContentInfo(CmsObjectIdentifiers.EnvelopedData, new EnvelopedData(null, new DerSet(asn1EncodableVector), encryptedContentInfo, null));
			return new CmsEnvelopedData(contentInfo);
		}

		/// <summary>Generate an enveloped object that contains an CMS Enveloped Data object.</summary>
		// Token: 0x06000B64 RID: 2916 RVA: 0x00040264 File Offset: 0x0003F264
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

		/// <summary>Generate an enveloped object that contains an CMS Enveloped Data object.</summary>
		// Token: 0x06000B65 RID: 2917 RVA: 0x000402BC File Offset: 0x0003F2BC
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
