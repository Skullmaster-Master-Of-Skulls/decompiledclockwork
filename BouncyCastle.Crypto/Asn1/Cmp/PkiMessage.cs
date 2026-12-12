using System;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000026 RID: 38
	public class PkiMessage : Asn1Encodable
	{
		// Token: 0x060000EA RID: 234 RVA: 0x000050B4 File Offset: 0x000040B4
		private PkiMessage(Asn1Sequence seq)
		{
			this.header = PkiHeader.GetInstance(seq[0]);
			this.body = PkiBody.GetInstance(seq[1]);
			for (int i = 2; i < seq.Count; i++)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)seq[i].ToAsn1Object();
				if (asn1TaggedObject.TagNo == 0)
				{
					this.protection = DerBitString.GetInstance(asn1TaggedObject, true);
				}
				else
				{
					this.extraCerts = Asn1Sequence.GetInstance(asn1TaggedObject, true);
				}
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00005134 File Offset: 0x00004134
		public static PkiMessage GetInstance(object obj)
		{
			if (obj is PkiMessage)
			{
				return (PkiMessage)obj;
			}
			if (obj != null)
			{
				return new PkiMessage(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00005160 File Offset: 0x00004160
		public PkiMessage(PkiHeader header, PkiBody body, DerBitString protection, CmpCertificate[] extraCerts)
		{
			this.header = header;
			this.body = body;
			this.protection = protection;
			if (extraCerts != null)
			{
				this.extraCerts = new DerSequence(extraCerts);
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000519C File Offset: 0x0000419C
		public PkiMessage(PkiHeader header, PkiBody body, DerBitString protection)
			: this(header, body, protection, null)
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000051B4 File Offset: 0x000041B4
		public PkiMessage(PkiHeader header, PkiBody body)
			: this(header, body, null, null)
		{
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000051CC File Offset: 0x000041CC
		public virtual PkiHeader Header
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000051E0 File Offset: 0x000041E0
		public virtual PkiBody Body
		{
			get
			{
				return this.body;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000051F4 File Offset: 0x000041F4
		public virtual DerBitString Protection
		{
			get
			{
				return this.protection;
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00005208 File Offset: 0x00004208
		public virtual CmpCertificate[] GetExtraCerts()
		{
			if (this.extraCerts == null)
			{
				return null;
			}
			CmpCertificate[] array = new CmpCertificate[this.extraCerts.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = CmpCertificate.GetInstance(this.extraCerts[i]);
			}
			return array;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00005254 File Offset: 0x00004254
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.header, this.body });
			PkiMessage.AddOptional(asn1EncodableVector, 0, this.protection);
			PkiMessage.AddOptional(asn1EncodableVector, 1, this.extraCerts);
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000052A4 File Offset: 0x000042A4
		private static void AddOptional(Asn1EncodableVector v, int tagNo, Asn1Encodable obj)
		{
			if (obj != null)
			{
				v.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, tagNo, obj)
				});
			}
		}

		// Token: 0x040000B5 RID: 181
		private readonly PkiHeader header;

		// Token: 0x040000B6 RID: 182
		private readonly PkiBody body;

		// Token: 0x040000B7 RID: 183
		private readonly DerBitString protection;

		// Token: 0x040000B8 RID: 184
		private readonly Asn1Sequence extraCerts;
	}
}
