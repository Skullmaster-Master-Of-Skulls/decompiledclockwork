using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000047 RID: 71
	public class EnvelopedDataParser
	{
		// Token: 0x060001CB RID: 459 RVA: 0x0000832C File Offset: 0x0000732C
		public EnvelopedDataParser(Asn1SequenceParser seq)
		{
			this._seq = seq;
			this._version = (DerInteger)seq.ReadObject();
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00008358 File Offset: 0x00007358
		public DerInteger Version
		{
			get
			{
				return this._version;
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000836C File Offset: 0x0000736C
		public OriginatorInfo GetOriginatorInfo()
		{
			this._originatorInfoCalled = true;
			if (this._nextObject == null)
			{
				this._nextObject = this._seq.ReadObject();
			}
			if (this._nextObject is Asn1TaggedObjectParser && ((Asn1TaggedObjectParser)this._nextObject).TagNo == 0)
			{
				Asn1SequenceParser asn1SequenceParser = (Asn1SequenceParser)((Asn1TaggedObjectParser)this._nextObject).GetObjectParser(16, false);
				this._nextObject = null;
				return OriginatorInfo.GetInstance(asn1SequenceParser.ToAsn1Object());
			}
			return null;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000083E8 File Offset: 0x000073E8
		public Asn1SetParser GetRecipientInfos()
		{
			if (!this._originatorInfoCalled)
			{
				this.GetOriginatorInfo();
			}
			if (this._nextObject == null)
			{
				this._nextObject = this._seq.ReadObject();
			}
			Asn1SetParser asn1SetParser = (Asn1SetParser)this._nextObject;
			this._nextObject = null;
			return asn1SetParser;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00008434 File Offset: 0x00007434
		public EncryptedContentInfoParser GetEncryptedContentInfo()
		{
			if (this._nextObject == null)
			{
				this._nextObject = this._seq.ReadObject();
			}
			if (this._nextObject != null)
			{
				Asn1SequenceParser asn1SequenceParser = (Asn1SequenceParser)this._nextObject;
				this._nextObject = null;
				return new EncryptedContentInfoParser(asn1SequenceParser);
			}
			return null;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00008480 File Offset: 0x00007480
		public Asn1SetParser GetUnprotectedAttrs()
		{
			if (this._nextObject == null)
			{
				this._nextObject = this._seq.ReadObject();
			}
			if (this._nextObject != null)
			{
				IAsn1Convertible nextObject = this._nextObject;
				this._nextObject = null;
				return (Asn1SetParser)((Asn1TaggedObjectParser)nextObject).GetObjectParser(17, false);
			}
			return null;
		}

		// Token: 0x0400012B RID: 299
		private Asn1SequenceParser _seq;

		// Token: 0x0400012C RID: 300
		private DerInteger _version;

		// Token: 0x0400012D RID: 301
		private IAsn1Convertible _nextObject;

		// Token: 0x0400012E RID: 302
		private bool _originatorInfoCalled;
	}
}
