using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000272 RID: 626
	public class CmsSignedData
	{
		// Token: 0x06000F0B RID: 3851 RVA: 0x0003B480 File Offset: 0x0003A480
		private CmsSignedData(CmsSignedData c)
		{
			this.signedData = c.signedData;
			this.contentInfo = c.contentInfo;
			this.signedContent = c.signedContent;
			this.signerInfoStore = c.signerInfoStore;
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0003B4C4 File Offset: 0x0003A4C4
		public CmsSignedData(byte[] sigBlock)
			: this(CmsUtilities.ReadContentInfo(new MemoryStream(sigBlock, false)))
		{
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0003B4E4 File Offset: 0x0003A4E4
		public CmsSignedData(CmsProcessable signedContent, byte[] sigBlock)
			: this(signedContent, CmsUtilities.ReadContentInfo(new MemoryStream(sigBlock, false)))
		{
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0003B504 File Offset: 0x0003A504
		public CmsSignedData(IDictionary hashes, byte[] sigBlock)
			: this(hashes, CmsUtilities.ReadContentInfo(sigBlock))
		{
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0003B520 File Offset: 0x0003A520
		public CmsSignedData(CmsProcessable signedContent, Stream sigData)
			: this(signedContent, CmsUtilities.ReadContentInfo(sigData))
		{
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0003B53C File Offset: 0x0003A53C
		public CmsSignedData(Stream sigData)
			: this(CmsUtilities.ReadContentInfo(sigData))
		{
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0003B558 File Offset: 0x0003A558
		public CmsSignedData(CmsProcessable signedContent, ContentInfo sigData)
		{
			this.signedContent = signedContent;
			this.contentInfo = sigData;
			this.signedData = SignedData.GetInstance(this.contentInfo.Content);
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x0003B590 File Offset: 0x0003A590
		public CmsSignedData(IDictionary hashes, ContentInfo sigData)
		{
			this.hashes = hashes;
			this.contentInfo = sigData;
			this.signedData = SignedData.GetInstance(this.contentInfo.Content);
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0003B5C8 File Offset: 0x0003A5C8
		public CmsSignedData(ContentInfo sigData)
		{
			this.contentInfo = sigData;
			this.signedData = SignedData.GetInstance(this.contentInfo.Content);
			if (this.signedData.EncapContentInfo.Content != null)
			{
				this.signedContent = new CmsProcessableByteArray(((Asn1OctetString)this.signedData.EncapContentInfo.Content).GetOctets());
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x0003B630 File Offset: 0x0003A630
		public int Version
		{
			get
			{
				return this.signedData.Version.Value.IntValue;
			}
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x0003B654 File Offset: 0x0003A654
		public SignerInformationStore GetSignerInfos()
		{
			if (this.signerInfoStore == null)
			{
				IList list = Platform.CreateArrayList();
				Asn1Set signerInfos = this.signedData.SignerInfos;
				foreach (object obj in signerInfos)
				{
					SignerInfo instance = SignerInfo.GetInstance(obj);
					DerObjectIdentifier contentType = this.signedData.EncapContentInfo.ContentType;
					if (this.hashes == null)
					{
						list.Add(new SignerInformation(instance, contentType, this.signedContent, null));
					}
					else
					{
						byte[] array = (byte[])this.hashes[instance.DigestAlgorithm.Algorithm.Id];
						list.Add(new SignerInformation(instance, contentType, null, new BaseDigestCalculator(array)));
					}
				}
				this.signerInfoStore = new SignerInformationStore(list);
			}
			return this.signerInfoStore;
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0003B754 File Offset: 0x0003A754
		public IX509Store GetAttributeCertificates(string type)
		{
			if (this.attrCertStore == null)
			{
				this.attrCertStore = CmsSignedData.Helper.CreateAttributeStore(type, this.signedData.Certificates);
			}
			return this.attrCertStore;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0003B78C File Offset: 0x0003A78C
		public IX509Store GetCertificates(string type)
		{
			if (this.certificateStore == null)
			{
				this.certificateStore = CmsSignedData.Helper.CreateCertificateStore(type, this.signedData.Certificates);
			}
			return this.certificateStore;
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0003B7C4 File Offset: 0x0003A7C4
		public IX509Store GetCrls(string type)
		{
			if (this.crlStore == null)
			{
				this.crlStore = CmsSignedData.Helper.CreateCrlStore(type, this.signedData.CRLs);
			}
			return this.crlStore;
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x0003B7FC File Offset: 0x0003A7FC
		[Obsolete("Use 'SignedContentType' property instead.")]
		public string SignedContentTypeOid
		{
			get
			{
				return this.signedData.EncapContentInfo.ContentType.Id;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0003B820 File Offset: 0x0003A820
		public DerObjectIdentifier SignedContentType
		{
			get
			{
				return this.signedData.EncapContentInfo.ContentType;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0003B840 File Offset: 0x0003A840
		public CmsProcessable SignedContent
		{
			get
			{
				return this.signedContent;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0003B854 File Offset: 0x0003A854
		public ContentInfo ContentInfo
		{
			get
			{
				return this.contentInfo;
			}
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x0003B868 File Offset: 0x0003A868
		public byte[] GetEncoded()
		{
			return this.contentInfo.GetEncoded();
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x0003B880 File Offset: 0x0003A880
		public static CmsSignedData ReplaceSigners(CmsSignedData signedData, SignerInformationStore signerInformationStore)
		{
			CmsSignedData cmsSignedData = new CmsSignedData(signedData);
			cmsSignedData.signerInfoStore = signerInformationStore;
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			Asn1EncodableVector asn1EncodableVector2 = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in signerInformationStore.GetSigners())
			{
				SignerInformation signerInformation = (SignerInformation)obj;
				asn1EncodableVector.Add(new Asn1Encodable[] { CmsSignedData.Helper.FixAlgID(signerInformation.DigestAlgorithmID) });
				asn1EncodableVector2.Add(new Asn1Encodable[] { signerInformation.ToSignerInfo() });
			}
			Asn1Set asn1Set = new DerSet(asn1EncodableVector);
			Asn1Set asn1Set2 = new DerSet(asn1EncodableVector2);
			Asn1Sequence asn1Sequence = (Asn1Sequence)signedData.signedData.ToAsn1Object();
			asn1EncodableVector2 = new Asn1EncodableVector(new Asn1Encodable[]
			{
				asn1Sequence[0],
				asn1Set
			});
			for (int num = 2; num != asn1Sequence.Count - 1; num++)
			{
				asn1EncodableVector2.Add(new Asn1Encodable[] { asn1Sequence[num] });
			}
			asn1EncodableVector2.Add(new Asn1Encodable[] { asn1Set2 });
			cmsSignedData.signedData = SignedData.GetInstance(new BerSequence(asn1EncodableVector2));
			cmsSignedData.contentInfo = new ContentInfo(cmsSignedData.contentInfo.ContentType, cmsSignedData.signedData);
			return cmsSignedData;
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x0003BA08 File Offset: 0x0003AA08
		public static CmsSignedData ReplaceCertificatesAndCrls(CmsSignedData signedData, IX509Store x509Certs, IX509Store x509Crls, IX509Store x509AttrCerts)
		{
			if (x509AttrCerts != null)
			{
				throw Platform.CreateNotImplementedException("Currently can't replace attribute certificates");
			}
			CmsSignedData cmsSignedData = new CmsSignedData(signedData);
			Asn1Set asn1Set = null;
			try
			{
				Asn1Set asn1Set2 = CmsUtilities.CreateBerSetFromList(CmsUtilities.GetCertificatesFromStore(x509Certs));
				if (asn1Set2.Count != 0)
				{
					asn1Set = asn1Set2;
				}
			}
			catch (X509StoreException ex)
			{
				throw new CmsException("error getting certificates from store", ex);
			}
			Asn1Set asn1Set3 = null;
			try
			{
				Asn1Set asn1Set4 = CmsUtilities.CreateBerSetFromList(CmsUtilities.GetCrlsFromStore(x509Crls));
				if (asn1Set4.Count != 0)
				{
					asn1Set3 = asn1Set4;
				}
			}
			catch (X509StoreException ex2)
			{
				throw new CmsException("error getting CRLs from store", ex2);
			}
			SignedData signedData2 = signedData.signedData;
			cmsSignedData.signedData = new SignedData(signedData2.DigestAlgorithms, signedData2.EncapContentInfo, asn1Set, asn1Set3, signedData2.SignerInfos);
			cmsSignedData.contentInfo = new ContentInfo(cmsSignedData.contentInfo.ContentType, cmsSignedData.signedData);
			return cmsSignedData;
		}

		// Token: 0x04000965 RID: 2405
		private static readonly CmsSignedHelper Helper = CmsSignedHelper.Instance;

		// Token: 0x04000966 RID: 2406
		private readonly CmsProcessable signedContent;

		// Token: 0x04000967 RID: 2407
		private SignedData signedData;

		// Token: 0x04000968 RID: 2408
		private ContentInfo contentInfo;

		// Token: 0x04000969 RID: 2409
		private SignerInformationStore signerInfoStore;

		// Token: 0x0400096A RID: 2410
		private IX509Store attrCertStore;

		// Token: 0x0400096B RID: 2411
		private IX509Store certificateStore;

		// Token: 0x0400096C RID: 2412
		private IX509Store crlStore;

		// Token: 0x0400096D RID: 2413
		private IDictionary hashes;
	}
}
