using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000182 RID: 386
	public class V2Form : Asn1Encodable
	{
		// Token: 0x060009B6 RID: 2486 RVA: 0x00026D94 File Offset: 0x00025D94
		public static V2Form GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return V2Form.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00026DB0 File Offset: 0x00025DB0
		public static V2Form GetInstance(object obj)
		{
			if (obj is V2Form)
			{
				return (V2Form)obj;
			}
			if (obj != null)
			{
				return new V2Form(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00026DDC File Offset: 0x00025DDC
		public V2Form(GeneralNames issuerName)
			: this(issuerName, null, null)
		{
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00026DF4 File Offset: 0x00025DF4
		public V2Form(GeneralNames issuerName, IssuerSerial baseCertificateID)
			: this(issuerName, baseCertificateID, null)
		{
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00026E0C File Offset: 0x00025E0C
		public V2Form(GeneralNames issuerName, ObjectDigestInfo objectDigestInfo)
			: this(issuerName, null, objectDigestInfo)
		{
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00026E24 File Offset: 0x00025E24
		public V2Form(GeneralNames issuerName, IssuerSerial baseCertificateID, ObjectDigestInfo objectDigestInfo)
		{
			this.issuerName = issuerName;
			this.baseCertificateID = baseCertificateID;
			this.objectDigestInfo = objectDigestInfo;
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00026E4C File Offset: 0x00025E4C
		private V2Form(Asn1Sequence seq)
		{
			if (seq.Count > 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			int num = 0;
			if (!(seq[0] is Asn1TaggedObject))
			{
				num++;
				this.issuerName = GeneralNames.GetInstance(seq[0]);
			}
			for (int num2 = num; num2 != seq.Count; num2++)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(seq[num2]);
				if (instance.TagNo == 0)
				{
					this.baseCertificateID = IssuerSerial.GetInstance(instance, false);
				}
				else
				{
					if (instance.TagNo != 1)
					{
						throw new ArgumentException("Bad tag number: " + instance.TagNo);
					}
					this.objectDigestInfo = ObjectDigestInfo.GetInstance(instance, false);
				}
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x00026F14 File Offset: 0x00025F14
		public GeneralNames IssuerName
		{
			get
			{
				return this.issuerName;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00026F28 File Offset: 0x00025F28
		public IssuerSerial BaseCertificateID
		{
			get
			{
				return this.baseCertificateID;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x00026F3C File Offset: 0x00025F3C
		public ObjectDigestInfo ObjectDigestInfo
		{
			get
			{
				return this.objectDigestInfo;
			}
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00026F50 File Offset: 0x00025F50
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.issuerName != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.issuerName });
			}
			if (this.baseCertificateID != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.baseCertificateID)
				});
			}
			if (this.objectDigestInfo != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.objectDigestInfo)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400066A RID: 1642
		internal GeneralNames issuerName;

		// Token: 0x0400066B RID: 1643
		internal IssuerSerial baseCertificateID;

		// Token: 0x0400066C RID: 1644
		internal ObjectDigestInfo objectDigestInfo;
	}
}
