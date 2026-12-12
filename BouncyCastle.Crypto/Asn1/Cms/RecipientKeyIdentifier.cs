using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200005A RID: 90
	public class RecipientKeyIdentifier : Asn1Encodable
	{
		// Token: 0x06000263 RID: 611 RVA: 0x00009F74 File Offset: 0x00008F74
		public RecipientKeyIdentifier(Asn1OctetString subjectKeyIdentifier, DerGeneralizedTime date, OtherKeyAttribute other)
		{
			this.subjectKeyIdentifier = subjectKeyIdentifier;
			this.date = date;
			this.other = other;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00009F9C File Offset: 0x00008F9C
		public RecipientKeyIdentifier(byte[] subjectKeyIdentifier)
			: this(subjectKeyIdentifier, null, null)
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00009FB4 File Offset: 0x00008FB4
		public RecipientKeyIdentifier(byte[] subjectKeyIdentifier, DerGeneralizedTime date, OtherKeyAttribute other)
		{
			this.subjectKeyIdentifier = new DerOctetString(subjectKeyIdentifier);
			this.date = date;
			this.other = other;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00009FE4 File Offset: 0x00008FE4
		public RecipientKeyIdentifier(Asn1Sequence seq)
		{
			this.subjectKeyIdentifier = Asn1OctetString.GetInstance(seq[0]);
			switch (seq.Count)
			{
			case 1:
				return;
			case 2:
				if (seq[1] is DerGeneralizedTime)
				{
					this.date = (DerGeneralizedTime)seq[1];
					return;
				}
				this.other = OtherKeyAttribute.GetInstance(seq[2]);
				return;
			case 3:
				this.date = (DerGeneralizedTime)seq[1];
				this.other = OtherKeyAttribute.GetInstance(seq[2]);
				return;
			default:
				throw new ArgumentException("Invalid RecipientKeyIdentifier");
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000A08C File Offset: 0x0000908C
		public static RecipientKeyIdentifier GetInstance(Asn1TaggedObject ato, bool explicitly)
		{
			return RecipientKeyIdentifier.GetInstance(Asn1Sequence.GetInstance(ato, explicitly));
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000A0A8 File Offset: 0x000090A8
		public static RecipientKeyIdentifier GetInstance(object obj)
		{
			if (obj == null || obj is RecipientKeyIdentifier)
			{
				return (RecipientKeyIdentifier)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new RecipientKeyIdentifier((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid RecipientKeyIdentifier: " + Platform.GetTypeName(obj));
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000A0F0 File Offset: 0x000090F0
		public Asn1OctetString SubjectKeyIdentifier
		{
			get
			{
				return this.subjectKeyIdentifier;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000A104 File Offset: 0x00009104
		public DerGeneralizedTime Date
		{
			get
			{
				return this.date;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000A118 File Offset: 0x00009118
		public OtherKeyAttribute OtherKeyAttribute
		{
			get
			{
				return this.other;
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000A12C File Offset: 0x0000912C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.subjectKeyIdentifier });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.date, this.other });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400015B RID: 347
		private Asn1OctetString subjectKeyIdentifier;

		// Token: 0x0400015C RID: 348
		private DerGeneralizedTime date;

		// Token: 0x0400015D RID: 349
		private OtherKeyAttribute other;
	}
}
