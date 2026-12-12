using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000252 RID: 594
	public class CmsAuthenticatedData
	{
		// Token: 0x06000E64 RID: 3684 RVA: 0x00038828 File Offset: 0x00037828
		public CmsAuthenticatedData(byte[] authData)
			: this(CmsUtilities.ReadContentInfo(authData))
		{
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00038844 File Offset: 0x00037844
		public CmsAuthenticatedData(Stream authData)
			: this(CmsUtilities.ReadContentInfo(authData))
		{
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00038860 File Offset: 0x00037860
		public CmsAuthenticatedData(ContentInfo contentInfo)
		{
			this.contentInfo = contentInfo;
			AuthenticatedData instance = AuthenticatedData.GetInstance(contentInfo.Content);
			Asn1Set recipientInfos = instance.RecipientInfos;
			this.macAlg = instance.MacAlgorithm;
			ContentInfo encapsulatedContentInfo = instance.EncapsulatedContentInfo;
			CmsReadable cmsReadable = new CmsProcessableByteArray(Asn1OctetString.GetInstance(encapsulatedContentInfo.Content).GetOctets());
			CmsSecureReadable cmsSecureReadable = new CmsEnvelopedHelper.CmsAuthenticatedSecureReadable(this.macAlg, cmsReadable);
			this.recipientInfoStore = CmsEnvelopedHelper.BuildRecipientInformationStore(recipientInfos, cmsSecureReadable);
			this.authAttrs = instance.AuthAttrs;
			this.mac = instance.Mac.GetOctets();
			this.unauthAttrs = instance.UnauthAttrs;
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x000388FC File Offset: 0x000378FC
		public byte[] GetMac()
		{
			return Arrays.Clone(this.mac);
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x00038914 File Offset: 0x00037914
		public AlgorithmIdentifier MacAlgorithmID
		{
			get
			{
				return this.macAlg;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00038928 File Offset: 0x00037928
		public string MacAlgOid
		{
			get
			{
				return this.macAlg.Algorithm.Id;
			}
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00038948 File Offset: 0x00037948
		public RecipientInformationStore GetRecipientInfos()
		{
			return this.recipientInfoStore;
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x0003895C File Offset: 0x0003795C
		public ContentInfo ContentInfo
		{
			get
			{
				return this.contentInfo;
			}
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00038970 File Offset: 0x00037970
		public Org.BouncyCastle.Asn1.Cms.AttributeTable GetAuthAttrs()
		{
			if (this.authAttrs == null)
			{
				return null;
			}
			return new Org.BouncyCastle.Asn1.Cms.AttributeTable(this.authAttrs);
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00038994 File Offset: 0x00037994
		public Org.BouncyCastle.Asn1.Cms.AttributeTable GetUnauthAttrs()
		{
			if (this.unauthAttrs == null)
			{
				return null;
			}
			return new Org.BouncyCastle.Asn1.Cms.AttributeTable(this.unauthAttrs);
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x000389B8 File Offset: 0x000379B8
		public byte[] GetEncoded()
		{
			return this.contentInfo.GetEncoded();
		}

		// Token: 0x040008FB RID: 2299
		internal RecipientInformationStore recipientInfoStore;

		// Token: 0x040008FC RID: 2300
		internal ContentInfo contentInfo;

		// Token: 0x040008FD RID: 2301
		private AlgorithmIdentifier macAlg;

		// Token: 0x040008FE RID: 2302
		private Asn1Set authAttrs;

		// Token: 0x040008FF RID: 2303
		private Asn1Set unauthAttrs;

		// Token: 0x04000900 RID: 2304
		private byte[] mac;
	}
}
