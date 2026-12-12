using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000255 RID: 597
	public class CmsAuthenticatedDataGenerator : CmsAuthenticatedGenerator
	{
		// Token: 0x06000E7F RID: 3711 RVA: 0x00039024 File Offset: 0x00038024
		public CmsAuthenticatedDataGenerator()
		{
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00039038 File Offset: 0x00038038
		public CmsAuthenticatedDataGenerator(SecureRandom rand)
			: base(rand)
		{
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0003904C File Offset: 0x0003804C
		private CmsAuthenticatedData Generate(CmsProcessable content, string macOid, CipherKeyGenerator keyGen)
		{
			KeyParameter keyParameter;
			AlgorithmIdentifier algorithmIdentifier;
			Asn1OctetString asn1OctetString;
			Asn1OctetString asn1OctetString2;
			try
			{
				byte[] array = keyGen.GenerateKey();
				keyParameter = ParameterUtilities.CreateKeyParameter(macOid, array);
				Asn1Encodable asn1Encodable = this.GenerateAsn1Parameters(macOid, array);
				ICipherParameters cipherParameters;
				algorithmIdentifier = this.GetAlgorithmIdentifier(macOid, keyParameter, asn1Encodable, out cipherParameters);
				IMac mac = MacUtilities.GetMac(macOid);
				mac.Init(keyParameter);
				MemoryStream memoryStream = new MemoryStream();
				Stream stream = new TeeOutputStream(memoryStream, new MacOutputStream(mac));
				content.Write(stream);
				Platform.Dispose(stream);
				asn1OctetString = new BerOctetString(memoryStream.ToArray());
				byte[] array2 = MacUtilities.DoFinal(mac);
				asn1OctetString2 = new DerOctetString(array2);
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
			ContentInfo contentInfo = new ContentInfo(CmsObjectIdentifiers.Data, asn1OctetString);
			ContentInfo contentInfo2 = new ContentInfo(CmsObjectIdentifiers.AuthenticatedData, new AuthenticatedData(null, new DerSet(asn1EncodableVector), algorithmIdentifier, null, contentInfo, null, asn1OctetString2, null));
			return new CmsAuthenticatedData(contentInfo2);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x0003925C File Offset: 0x0003825C
		public CmsAuthenticatedData Generate(CmsProcessable content, string encryptionOid)
		{
			CmsAuthenticatedData cmsAuthenticatedData;
			try
			{
				CipherKeyGenerator keyGenerator = GeneratorUtilities.GetKeyGenerator(encryptionOid);
				keyGenerator.Init(new KeyGenerationParameters(this.rand, keyGenerator.DefaultStrength));
				cmsAuthenticatedData = this.Generate(content, encryptionOid, keyGenerator);
			}
			catch (SecurityUtilityException ex)
			{
				throw new CmsException("can't find key generation algorithm.", ex);
			}
			return cmsAuthenticatedData;
		}
	}
}
