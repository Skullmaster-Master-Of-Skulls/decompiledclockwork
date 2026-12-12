using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200016E RID: 366
	public class PrivateKeyUsagePeriod : Asn1Encodable
	{
		// Token: 0x06000925 RID: 2341 RVA: 0x000250DC File Offset: 0x000240DC
		public static PrivateKeyUsagePeriod GetInstance(object obj)
		{
			if (obj is PrivateKeyUsagePeriod)
			{
				return (PrivateKeyUsagePeriod)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PrivateKeyUsagePeriod((Asn1Sequence)obj);
			}
			if (obj is X509Extension)
			{
				return PrivateKeyUsagePeriod.GetInstance(X509Extension.ConvertValueToObject((X509Extension)obj));
			}
			throw new ArgumentException("unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00025140 File Offset: 0x00024140
		private PrivateKeyUsagePeriod(Asn1Sequence seq)
		{
			foreach (object obj in seq)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
				if (asn1TaggedObject.TagNo == 0)
				{
					this._notBefore = DerGeneralizedTime.GetInstance(asn1TaggedObject, false);
				}
				else if (asn1TaggedObject.TagNo == 1)
				{
					this._notAfter = DerGeneralizedTime.GetInstance(asn1TaggedObject, false);
				}
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x000251CC File Offset: 0x000241CC
		public DerGeneralizedTime NotBefore
		{
			get
			{
				return this._notBefore;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x000251E0 File Offset: 0x000241E0
		public DerGeneralizedTime NotAfter
		{
			get
			{
				return this._notAfter;
			}
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x000251F4 File Offset: 0x000241F4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this._notBefore != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this._notBefore)
				});
			}
			if (this._notAfter != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this._notAfter)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000621 RID: 1569
		private DerGeneralizedTime _notBefore;

		// Token: 0x04000622 RID: 1570
		private DerGeneralizedTime _notAfter;
	}
}
