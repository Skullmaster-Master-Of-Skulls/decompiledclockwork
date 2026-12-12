using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000161 RID: 353
	public class Holder : Asn1Encodable
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x0002396C File Offset: 0x0002296C
		public static Holder GetInstance(object obj)
		{
			if (obj is Holder)
			{
				return (Holder)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Holder((Asn1Sequence)obj);
			}
			if (obj is Asn1TaggedObject)
			{
				return new Holder((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x000239CC File Offset: 0x000229CC
		public Holder(Asn1TaggedObject tagObj)
		{
			switch (tagObj.TagNo)
			{
			case 0:
				this.baseCertificateID = IssuerSerial.GetInstance(tagObj, false);
				break;
			case 1:
				this.entityName = GeneralNames.GetInstance(tagObj, false);
				break;
			default:
				throw new ArgumentException("unknown tag in Holder");
			}
			this.version = 0;
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00023A28 File Offset: 0x00022A28
		private Holder(Asn1Sequence seq)
		{
			if (seq.Count > 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			for (int num = 0; num != seq.Count; num++)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(seq[num]);
				switch (instance.TagNo)
				{
				case 0:
					this.baseCertificateID = IssuerSerial.GetInstance(instance, false);
					break;
				case 1:
					this.entityName = GeneralNames.GetInstance(instance, false);
					break;
				case 2:
					this.objectDigestInfo = ObjectDigestInfo.GetInstance(instance, false);
					break;
				default:
					throw new ArgumentException("unknown tag in Holder");
				}
			}
			this.version = 1;
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00023AD8 File Offset: 0x00022AD8
		public Holder(IssuerSerial baseCertificateID)
			: this(baseCertificateID, 1)
		{
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00023AF0 File Offset: 0x00022AF0
		public Holder(IssuerSerial baseCertificateID, int version)
		{
			this.baseCertificateID = baseCertificateID;
			this.version = version;
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x00023B14 File Offset: 0x00022B14
		public int Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00023B28 File Offset: 0x00022B28
		public Holder(GeneralNames entityName)
			: this(entityName, 1)
		{
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00023B40 File Offset: 0x00022B40
		public Holder(GeneralNames entityName, int version)
		{
			this.entityName = entityName;
			this.version = version;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00023B64 File Offset: 0x00022B64
		public Holder(ObjectDigestInfo objectDigestInfo)
		{
			this.objectDigestInfo = objectDigestInfo;
			this.version = 1;
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00023B88 File Offset: 0x00022B88
		public IssuerSerial BaseCertificateID
		{
			get
			{
				return this.baseCertificateID;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x00023B9C File Offset: 0x00022B9C
		public GeneralNames EntityName
		{
			get
			{
				return this.entityName;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00023BB0 File Offset: 0x00022BB0
		public ObjectDigestInfo ObjectDigestInfo
		{
			get
			{
				return this.objectDigestInfo;
			}
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00023BC4 File Offset: 0x00022BC4
		public override Asn1Object ToAsn1Object()
		{
			if (this.version == 1)
			{
				Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
				if (this.baseCertificateID != null)
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						new DerTaggedObject(false, 0, this.baseCertificateID)
					});
				}
				if (this.entityName != null)
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						new DerTaggedObject(false, 1, this.entityName)
					});
				}
				if (this.objectDigestInfo != null)
				{
					asn1EncodableVector.Add(new Asn1Encodable[]
					{
						new DerTaggedObject(false, 2, this.objectDigestInfo)
					});
				}
				return new DerSequence(asn1EncodableVector);
			}
			if (this.entityName != null)
			{
				return new DerTaggedObject(false, 1, this.entityName);
			}
			return new DerTaggedObject(false, 0, this.baseCertificateID);
		}

		// Token: 0x040005E5 RID: 1509
		internal readonly IssuerSerial baseCertificateID;

		// Token: 0x040005E6 RID: 1510
		internal readonly GeneralNames entityName;

		// Token: 0x040005E7 RID: 1511
		internal readonly ObjectDigestInfo objectDigestInfo;

		// Token: 0x040005E8 RID: 1512
		private readonly int version;
	}
}
