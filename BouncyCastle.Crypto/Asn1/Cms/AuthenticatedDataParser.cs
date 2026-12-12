using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200003A RID: 58
	public class AuthenticatedDataParser
	{
		// Token: 0x06000174 RID: 372 RVA: 0x00006F34 File Offset: 0x00005F34
		public AuthenticatedDataParser(Asn1SequenceParser seq)
		{
			this.seq = seq;
			this.version = (DerInteger)seq.ReadObject();
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00006F60 File Offset: 0x00005F60
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00006F74 File Offset: 0x00005F74
		public OriginatorInfo GetOriginatorInfo()
		{
			this.originatorInfoCalled = true;
			if (this.nextObject == null)
			{
				this.nextObject = this.seq.ReadObject();
			}
			if (this.nextObject is Asn1TaggedObjectParser && ((Asn1TaggedObjectParser)this.nextObject).TagNo == 0)
			{
				Asn1SequenceParser asn1SequenceParser = (Asn1SequenceParser)((Asn1TaggedObjectParser)this.nextObject).GetObjectParser(16, false);
				this.nextObject = null;
				return OriginatorInfo.GetInstance(asn1SequenceParser.ToAsn1Object());
			}
			return null;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00006FF0 File Offset: 0x00005FF0
		public Asn1SetParser GetRecipientInfos()
		{
			if (!this.originatorInfoCalled)
			{
				this.GetOriginatorInfo();
			}
			if (this.nextObject == null)
			{
				this.nextObject = this.seq.ReadObject();
			}
			Asn1SetParser asn1SetParser = (Asn1SetParser)this.nextObject;
			this.nextObject = null;
			return asn1SetParser;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000703C File Offset: 0x0000603C
		public AlgorithmIdentifier GetMacAlgorithm()
		{
			if (this.nextObject == null)
			{
				this.nextObject = this.seq.ReadObject();
			}
			if (this.nextObject != null)
			{
				Asn1SequenceParser asn1SequenceParser = (Asn1SequenceParser)this.nextObject;
				this.nextObject = null;
				return AlgorithmIdentifier.GetInstance(asn1SequenceParser.ToAsn1Object());
			}
			return null;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000708C File Offset: 0x0000608C
		public AlgorithmIdentifier GetDigestAlgorithm()
		{
			if (this.nextObject == null)
			{
				this.nextObject = this.seq.ReadObject();
			}
			if (this.nextObject is Asn1TaggedObjectParser)
			{
				AlgorithmIdentifier instance = AlgorithmIdentifier.GetInstance((Asn1TaggedObject)this.nextObject.ToAsn1Object(), false);
				this.nextObject = null;
				return instance;
			}
			return null;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000070E0 File Offset: 0x000060E0
		public ContentInfoParser GetEnapsulatedContentInfo()
		{
			if (this.nextObject == null)
			{
				this.nextObject = this.seq.ReadObject();
			}
			if (this.nextObject != null)
			{
				Asn1SequenceParser asn1SequenceParser = (Asn1SequenceParser)this.nextObject;
				this.nextObject = null;
				return new ContentInfoParser(asn1SequenceParser);
			}
			return null;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000712C File Offset: 0x0000612C
		public Asn1SetParser GetAuthAttrs()
		{
			if (this.nextObject == null)
			{
				this.nextObject = this.seq.ReadObject();
			}
			if (this.nextObject is Asn1TaggedObjectParser)
			{
				IAsn1Convertible asn1Convertible = this.nextObject;
				this.nextObject = null;
				return (Asn1SetParser)((Asn1TaggedObjectParser)asn1Convertible).GetObjectParser(17, false);
			}
			return null;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00007184 File Offset: 0x00006184
		public Asn1OctetString GetMac()
		{
			if (this.nextObject == null)
			{
				this.nextObject = this.seq.ReadObject();
			}
			IAsn1Convertible asn1Convertible = this.nextObject;
			this.nextObject = null;
			return Asn1OctetString.GetInstance(asn1Convertible.ToAsn1Object());
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000071C4 File Offset: 0x000061C4
		public Asn1SetParser GetUnauthAttrs()
		{
			if (this.nextObject == null)
			{
				this.nextObject = this.seq.ReadObject();
			}
			if (this.nextObject != null)
			{
				IAsn1Convertible asn1Convertible = this.nextObject;
				this.nextObject = null;
				return (Asn1SetParser)((Asn1TaggedObjectParser)asn1Convertible).GetObjectParser(17, false);
			}
			return null;
		}

		// Token: 0x040000F2 RID: 242
		private Asn1SequenceParser seq;

		// Token: 0x040000F3 RID: 243
		private DerInteger version;

		// Token: 0x040000F4 RID: 244
		private IAsn1Convertible nextObject;

		// Token: 0x040000F5 RID: 245
		private bool originatorInfoCalled;
	}
}
