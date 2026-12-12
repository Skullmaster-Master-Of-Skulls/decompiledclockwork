using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x0200008C RID: 140
	public class CrlOcspRef : Asn1Encodable
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x0000F108 File Offset: 0x0000E108
		public static CrlOcspRef GetInstance(object obj)
		{
			if (obj == null || obj is CrlOcspRef)
			{
				return (CrlOcspRef)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CrlOcspRef((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'CrlOcspRef' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000F158 File Offset: 0x0000E158
		private CrlOcspRef(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			foreach (object obj in seq)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
				Asn1Object @object = asn1TaggedObject.GetObject();
				switch (asn1TaggedObject.TagNo)
				{
				case 0:
					this.crlids = CrlListID.GetInstance(@object);
					break;
				case 1:
					this.ocspids = OcspListID.GetInstance(@object);
					break;
				case 2:
					this.otherRev = OtherRevRefs.GetInstance(@object);
					break;
				default:
					throw new ArgumentException("Illegal tag in CrlOcspRef", "seq");
				}
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000F224 File Offset: 0x0000E224
		public CrlOcspRef(CrlListID crlids, OcspListID ocspids, OtherRevRefs otherRev)
		{
			this.crlids = crlids;
			this.ocspids = ocspids;
			this.otherRev = otherRev;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000F24C File Offset: 0x0000E24C
		public CrlListID CrlIDs
		{
			get
			{
				return this.crlids;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000F260 File Offset: 0x0000E260
		public OcspListID OcspIDs
		{
			get
			{
				return this.ocspids;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000F274 File Offset: 0x0000E274
		public OtherRevRefs OtherRev
		{
			get
			{
				return this.otherRev;
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000F288 File Offset: 0x0000E288
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.crlids != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.crlids.ToAsn1Object())
				});
			}
			if (this.ocspids != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.ocspids.ToAsn1Object())
				});
			}
			if (this.otherRev != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 2, this.otherRev.ToAsn1Object())
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000232 RID: 562
		private readonly CrlListID crlids;

		// Token: 0x04000233 RID: 563
		private readonly OcspListID ocspids;

		// Token: 0x04000234 RID: 564
		private readonly OtherRevRefs otherRev;
	}
}
