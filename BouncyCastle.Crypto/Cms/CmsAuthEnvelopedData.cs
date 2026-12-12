using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200025A RID: 602
	internal class CmsAuthEnvelopedData
	{
		// Token: 0x06000E9A RID: 3738 RVA: 0x00039A14 File Offset: 0x00038A14
		public CmsAuthEnvelopedData(byte[] authEnvData)
			: this(CmsUtilities.ReadContentInfo(authEnvData))
		{
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00039A30 File Offset: 0x00038A30
		public CmsAuthEnvelopedData(Stream authEnvData)
			: this(CmsUtilities.ReadContentInfo(authEnvData))
		{
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x00039A4C File Offset: 0x00038A4C
		public CmsAuthEnvelopedData(ContentInfo contentInfo)
		{
			this.contentInfo = contentInfo;
			AuthEnvelopedData instance = AuthEnvelopedData.GetInstance(contentInfo.Content);
			this.originator = instance.OriginatorInfo;
			Asn1Set recipientInfos = instance.RecipientInfos;
			EncryptedContentInfo authEncryptedContentInfo = instance.AuthEncryptedContentInfo;
			this.authEncAlg = authEncryptedContentInfo.ContentEncryptionAlgorithm;
			CmsSecureReadable cmsSecureReadable = new CmsAuthEnvelopedData.AuthEnvelopedSecureReadable(this);
			this.recipientInfoStore = CmsEnvelopedHelper.BuildRecipientInformationStore(recipientInfos, cmsSecureReadable);
			this.authAttrs = instance.AuthAttrs;
			this.mac = instance.Mac.GetOctets();
			this.unauthAttrs = instance.UnauthAttrs;
		}

		// Token: 0x0400092B RID: 2347
		internal RecipientInformationStore recipientInfoStore;

		// Token: 0x0400092C RID: 2348
		internal ContentInfo contentInfo;

		// Token: 0x0400092D RID: 2349
		private OriginatorInfo originator;

		// Token: 0x0400092E RID: 2350
		private AlgorithmIdentifier authEncAlg;

		// Token: 0x0400092F RID: 2351
		private Asn1Set authAttrs;

		// Token: 0x04000930 RID: 2352
		private byte[] mac;

		// Token: 0x04000931 RID: 2353
		private Asn1Set unauthAttrs;

		// Token: 0x0200025C RID: 604
		private class AuthEnvelopedSecureReadable : CmsSecureReadable
		{
			// Token: 0x06000EA0 RID: 3744 RVA: 0x00039AD8 File Offset: 0x00038AD8
			internal AuthEnvelopedSecureReadable(CmsAuthEnvelopedData parent)
			{
				this.parent = parent;
			}

			// Token: 0x1700032F RID: 815
			// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x00039AF4 File Offset: 0x00038AF4
			public AlgorithmIdentifier Algorithm
			{
				get
				{
					return this.parent.authEncAlg;
				}
			}

			// Token: 0x17000330 RID: 816
			// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x00039B0C File Offset: 0x00038B0C
			public object CryptoObject
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06000EA3 RID: 3747 RVA: 0x00039B1C File Offset: 0x00038B1C
			public CmsReadable GetReadable(KeyParameter key)
			{
				throw new CmsException("AuthEnveloped data decryption not yet implemented");
			}

			// Token: 0x04000932 RID: 2354
			private readonly CmsAuthEnvelopedData parent;
		}
	}
}
