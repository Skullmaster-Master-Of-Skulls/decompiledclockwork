using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200003C RID: 60
	public class AuthEnvelopedDataParser
	{
		// Token: 0x0600018A RID: 394 RVA: 0x00007534 File Offset: 0x00006534
		public AuthEnvelopedDataParser(Asn1SequenceParser seq)
		{
			this.seq = seq;
			this.version = (DerInteger)seq.ReadObject();
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00007560 File Offset: 0x00006560
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00007574 File Offset: 0x00006574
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

		// Token: 0x0600018D RID: 397 RVA: 0x000075F0 File Offset: 0x000065F0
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

		// Token: 0x0600018E RID: 398 RVA: 0x0000763C File Offset: 0x0000663C
		public EncryptedContentInfoParser GetAuthEncryptedContentInfo()
		{
			if (this.nextObject == null)
			{
				this.nextObject = this.seq.ReadObject();
			}
			if (this.nextObject != null)
			{
				Asn1SequenceParser asn1SequenceParser = (Asn1SequenceParser)this.nextObject;
				this.nextObject = null;
				return new EncryptedContentInfoParser(asn1SequenceParser);
			}
			return null;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00007688 File Offset: 0x00006688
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

		// Token: 0x06000190 RID: 400 RVA: 0x000076E0 File Offset: 0x000066E0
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

		// Token: 0x06000191 RID: 401 RVA: 0x00007720 File Offset: 0x00006720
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

		// Token: 0x040000FD RID: 253
		private Asn1SequenceParser seq;

		// Token: 0x040000FE RID: 254
		private DerInteger version;

		// Token: 0x040000FF RID: 255
		private IAsn1Convertible nextObject;

		// Token: 0x04000100 RID: 256
		private bool originatorInfoCalled;
	}
}
