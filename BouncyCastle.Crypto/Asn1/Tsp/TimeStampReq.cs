using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Tsp
{
	// Token: 0x02000135 RID: 309
	public class TimeStampReq : Asn1Encodable
	{
		// Token: 0x06000763 RID: 1891 RVA: 0x0001DAF8 File Offset: 0x0001CAF8
		public static TimeStampReq GetInstance(object o)
		{
			if (o == null || o is TimeStampReq)
			{
				return (TimeStampReq)o;
			}
			if (o is Asn1Sequence)
			{
				return new TimeStampReq((Asn1Sequence)o);
			}
			throw new ArgumentException("Unknown object in 'TimeStampReq' factory: " + Platform.GetTypeName(o));
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0001DB40 File Offset: 0x0001CB40
		private TimeStampReq(Asn1Sequence seq)
		{
			int count = seq.Count;
			int num = 0;
			this.version = DerInteger.GetInstance(seq[num++]);
			this.messageImprint = MessageImprint.GetInstance(seq[num++]);
			for (int i = num; i < count; i++)
			{
				if (seq[i] is DerObjectIdentifier)
				{
					this.tsaPolicy = DerObjectIdentifier.GetInstance(seq[i]);
				}
				else if (seq[i] is DerInteger)
				{
					this.nonce = DerInteger.GetInstance(seq[i]);
				}
				else if (seq[i] is DerBoolean)
				{
					this.certReq = DerBoolean.GetInstance(seq[i]);
				}
				else if (seq[i] is Asn1TaggedObject)
				{
					Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)seq[i];
					if (asn1TaggedObject.TagNo == 0)
					{
						this.extensions = X509Extensions.GetInstance(asn1TaggedObject, false);
					}
				}
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0001DC30 File Offset: 0x0001CC30
		public TimeStampReq(MessageImprint messageImprint, DerObjectIdentifier tsaPolicy, DerInteger nonce, DerBoolean certReq, X509Extensions extensions)
		{
			this.version = new DerInteger(1);
			this.messageImprint = messageImprint;
			this.tsaPolicy = tsaPolicy;
			this.nonce = nonce;
			this.certReq = certReq;
			this.extensions = extensions;
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0001DC74 File Offset: 0x0001CC74
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0001DC88 File Offset: 0x0001CC88
		public MessageImprint MessageImprint
		{
			get
			{
				return this.messageImprint;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0001DC9C File Offset: 0x0001CC9C
		public DerObjectIdentifier ReqPolicy
		{
			get
			{
				return this.tsaPolicy;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x0001DCB0 File Offset: 0x0001CCB0
		public DerInteger Nonce
		{
			get
			{
				return this.nonce;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0001DCC4 File Offset: 0x0001CCC4
		public DerBoolean CertReq
		{
			get
			{
				return this.certReq;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x0001DCD8 File Offset: 0x0001CCD8
		public X509Extensions Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001DCEC File Offset: 0x0001CCEC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.messageImprint });
			if (this.tsaPolicy != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.tsaPolicy });
			}
			if (this.nonce != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.nonce });
			}
			if (this.certReq != null && this.certReq.IsTrue)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.certReq });
			}
			if (this.extensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.extensions)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400054F RID: 1359
		private readonly DerInteger version;

		// Token: 0x04000550 RID: 1360
		private readonly MessageImprint messageImprint;

		// Token: 0x04000551 RID: 1361
		private readonly DerObjectIdentifier tsaPolicy;

		// Token: 0x04000552 RID: 1362
		private readonly DerInteger nonce;

		// Token: 0x04000553 RID: 1363
		private readonly DerBoolean certReq;

		// Token: 0x04000554 RID: 1364
		private readonly X509Extensions extensions;
	}
}
