using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.IO;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.IO;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000276 RID: 630
	public class CmsSignedDataParser : CmsContentInfoParser
	{
		// Token: 0x06000F49 RID: 3913 RVA: 0x0003C7A4 File Offset: 0x0003B7A4
		public CmsSignedDataParser(byte[] sigBlock)
			: this(new MemoryStream(sigBlock, false))
		{
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0003C7C0 File Offset: 0x0003B7C0
		public CmsSignedDataParser(CmsTypedStream signedContent, byte[] sigBlock)
			: this(signedContent, new MemoryStream(sigBlock, false))
		{
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x0003C7DC File Offset: 0x0003B7DC
		public CmsSignedDataParser(Stream sigData)
			: this(null, sigData)
		{
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x0003C7F4 File Offset: 0x0003B7F4
		public CmsSignedDataParser(CmsTypedStream signedContent, Stream sigData)
			: base(sigData)
		{
			try
			{
				this._signedContent = signedContent;
				this._signedData = SignedDataParser.GetInstance(this.contentInfo.GetContent(16));
				this._digests = Platform.CreateHashtable();
				this._digestOids = new HashSet();
				Asn1SetParser digestAlgorithms = this._signedData.GetDigestAlgorithms();
				IAsn1Convertible asn1Convertible;
				while ((asn1Convertible = digestAlgorithms.ReadObject()) != null)
				{
					AlgorithmIdentifier instance = AlgorithmIdentifier.GetInstance(asn1Convertible.ToAsn1Object());
					try
					{
						string id = instance.Algorithm.Id;
						string digestAlgName = CmsSignedDataParser.Helper.GetDigestAlgName(id);
						if (!this._digests.Contains(digestAlgName))
						{
							this._digests[digestAlgName] = CmsSignedDataParser.Helper.GetDigestInstance(digestAlgName);
							this._digestOids.Add(id);
						}
					}
					catch (SecurityUtilityException)
					{
					}
				}
				ContentInfoParser encapContentInfo = this._signedData.GetEncapContentInfo();
				Asn1OctetStringParser asn1OctetStringParser = (Asn1OctetStringParser)encapContentInfo.GetContent(4);
				if (asn1OctetStringParser != null)
				{
					CmsTypedStream cmsTypedStream = new CmsTypedStream(encapContentInfo.ContentType.Id, asn1OctetStringParser.GetOctetStream());
					if (this._signedContent == null)
					{
						this._signedContent = cmsTypedStream;
					}
					else
					{
						cmsTypedStream.Drain();
					}
				}
				this._signedContentType = ((this._signedContent == null) ? encapContentInfo.ContentType : new DerObjectIdentifier(this._signedContent.ContentType));
			}
			catch (IOException ex)
			{
				throw new CmsException("io exception: " + ex.Message, ex);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x0003C980 File Offset: 0x0003B980
		public int Version
		{
			get
			{
				return this._signedData.Version.Value.IntValue;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x0003C9A4 File Offset: 0x0003B9A4
		public ISet DigestOids
		{
			get
			{
				return new HashSet(this._digestOids);
			}
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x0003C9BC File Offset: 0x0003B9BC
		public SignerInformationStore GetSignerInfos()
		{
			if (this._signerInfoStore == null)
			{
				this.PopulateCertCrlSets();
				IList list = Platform.CreateArrayList();
				IDictionary dictionary = Platform.CreateHashtable();
				foreach (object obj in this._digests.Keys)
				{
					dictionary[obj] = DigestUtilities.DoFinal((IDigest)this._digests[obj]);
				}
				try
				{
					Asn1SetParser signerInfos = this._signedData.GetSignerInfos();
					IAsn1Convertible asn1Convertible;
					while ((asn1Convertible = signerInfos.ReadObject()) != null)
					{
						SignerInfo instance = SignerInfo.GetInstance(asn1Convertible.ToAsn1Object());
						string digestAlgName = CmsSignedDataParser.Helper.GetDigestAlgName(instance.DigestAlgorithm.Algorithm.Id);
						byte[] array = (byte[])dictionary[digestAlgName];
						list.Add(new SignerInformation(instance, this._signedContentType, null, new BaseDigestCalculator(array)));
					}
				}
				catch (IOException ex)
				{
					throw new CmsException("io exception: " + ex.Message, ex);
				}
				this._signerInfoStore = new SignerInformationStore(list);
			}
			return this._signerInfoStore;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0003CB14 File Offset: 0x0003BB14
		public IX509Store GetAttributeCertificates(string type)
		{
			if (this._attributeStore == null)
			{
				this.PopulateCertCrlSets();
				this._attributeStore = CmsSignedDataParser.Helper.CreateAttributeStore(type, this._certSet);
			}
			return this._attributeStore;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x0003CB4C File Offset: 0x0003BB4C
		public IX509Store GetCertificates(string type)
		{
			if (this._certificateStore == null)
			{
				this.PopulateCertCrlSets();
				this._certificateStore = CmsSignedDataParser.Helper.CreateCertificateStore(type, this._certSet);
			}
			return this._certificateStore;
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0003CB84 File Offset: 0x0003BB84
		public IX509Store GetCrls(string type)
		{
			if (this._crlStore == null)
			{
				this.PopulateCertCrlSets();
				this._crlStore = CmsSignedDataParser.Helper.CreateCrlStore(type, this._crlSet);
			}
			return this._crlStore;
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0003CBBC File Offset: 0x0003BBBC
		private void PopulateCertCrlSets()
		{
			if (this._isCertCrlParsed)
			{
				return;
			}
			this._isCertCrlParsed = true;
			try
			{
				this._certSet = CmsSignedDataParser.GetAsn1Set(this._signedData.GetCertificates());
				this._crlSet = CmsSignedDataParser.GetAsn1Set(this._signedData.GetCrls());
			}
			catch (IOException ex)
			{
				throw new CmsException("problem parsing cert/crl sets", ex);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x0003CC30 File Offset: 0x0003BC30
		public DerObjectIdentifier SignedContentType
		{
			get
			{
				return this._signedContentType;
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0003CC44 File Offset: 0x0003BC44
		public CmsTypedStream GetSignedContent()
		{
			if (this._signedContent == null)
			{
				return null;
			}
			Stream stream = this._signedContent.ContentStream;
			foreach (object obj in this._digests.Values)
			{
				IDigest digest = (IDigest)obj;
				stream = new DigestStream(stream, digest, null);
			}
			return new CmsTypedStream(this._signedContent.ContentType, stream);
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x0003CCD8 File Offset: 0x0003BCD8
		public static Stream ReplaceSigners(Stream original, SignerInformationStore signerInformationStore, Stream outStr)
		{
			CmsSignedDataStreamGenerator cmsSignedDataStreamGenerator = new CmsSignedDataStreamGenerator();
			CmsSignedDataParser cmsSignedDataParser = new CmsSignedDataParser(original);
			cmsSignedDataStreamGenerator.AddSigners(signerInformationStore);
			CmsTypedStream signedContent = cmsSignedDataParser.GetSignedContent();
			bool flag = signedContent != null;
			Stream stream = cmsSignedDataStreamGenerator.Open(outStr, cmsSignedDataParser.SignedContentType.Id, flag);
			if (flag)
			{
				Streams.PipeAll(signedContent.ContentStream, stream);
			}
			cmsSignedDataStreamGenerator.AddAttributeCertificates(cmsSignedDataParser.GetAttributeCertificates("Collection"));
			cmsSignedDataStreamGenerator.AddCertificates(cmsSignedDataParser.GetCertificates("Collection"));
			cmsSignedDataStreamGenerator.AddCrls(cmsSignedDataParser.GetCrls("Collection"));
			Platform.Dispose(stream);
			return outStr;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x0003CD68 File Offset: 0x0003BD68
		public static Stream ReplaceCertificatesAndCrls(Stream original, IX509Store x509Certs, IX509Store x509Crls, IX509Store x509AttrCerts, Stream outStr)
		{
			CmsSignedDataStreamGenerator cmsSignedDataStreamGenerator = new CmsSignedDataStreamGenerator();
			CmsSignedDataParser cmsSignedDataParser = new CmsSignedDataParser(original);
			cmsSignedDataStreamGenerator.AddDigests(cmsSignedDataParser.DigestOids);
			CmsTypedStream signedContent = cmsSignedDataParser.GetSignedContent();
			bool flag = signedContent != null;
			Stream stream = cmsSignedDataStreamGenerator.Open(outStr, cmsSignedDataParser.SignedContentType.Id, flag);
			if (flag)
			{
				Streams.PipeAll(signedContent.ContentStream, stream);
			}
			if (x509AttrCerts != null)
			{
				cmsSignedDataStreamGenerator.AddAttributeCertificates(x509AttrCerts);
			}
			if (x509Certs != null)
			{
				cmsSignedDataStreamGenerator.AddCertificates(x509Certs);
			}
			if (x509Crls != null)
			{
				cmsSignedDataStreamGenerator.AddCrls(x509Crls);
			}
			cmsSignedDataStreamGenerator.AddSigners(cmsSignedDataParser.GetSignerInfos());
			Platform.Dispose(stream);
			return outStr;
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x0003CDF8 File Offset: 0x0003BDF8
		private static Asn1Set GetAsn1Set(Asn1SetParser asn1SetParser)
		{
			if (asn1SetParser != null)
			{
				return Asn1Set.GetInstance(asn1SetParser.ToAsn1Object());
			}
			return null;
		}

		// Token: 0x0400098E RID: 2446
		private static readonly CmsSignedHelper Helper = CmsSignedHelper.Instance;

		// Token: 0x0400098F RID: 2447
		private SignedDataParser _signedData;

		// Token: 0x04000990 RID: 2448
		private DerObjectIdentifier _signedContentType;

		// Token: 0x04000991 RID: 2449
		private CmsTypedStream _signedContent;

		// Token: 0x04000992 RID: 2450
		private IDictionary _digests;

		// Token: 0x04000993 RID: 2451
		private ISet _digestOids;

		// Token: 0x04000994 RID: 2452
		private SignerInformationStore _signerInfoStore;

		// Token: 0x04000995 RID: 2453
		private Asn1Set _certSet;

		// Token: 0x04000996 RID: 2454
		private Asn1Set _crlSet;

		// Token: 0x04000997 RID: 2455
		private bool _isCertCrlParsed;

		// Token: 0x04000998 RID: 2456
		private IX509Store _attributeStore;

		// Token: 0x04000999 RID: 2457
		private IX509Store _certificateStore;

		// Token: 0x0400099A RID: 2458
		private IX509Store _crlStore;
	}
}
