using System;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x0200009C RID: 156
	public class SignerLocation : Asn1Encodable
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x00010D58 File Offset: 0x0000FD58
		public SignerLocation(Asn1Sequence seq)
		{
			foreach (object obj in seq)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
				switch (asn1TaggedObject.TagNo)
				{
				case 0:
					this.countryName = DerUtf8String.GetInstance(asn1TaggedObject, true);
					break;
				case 1:
					this.localityName = DerUtf8String.GetInstance(asn1TaggedObject, true);
					break;
				case 2:
				{
					bool flag = asn1TaggedObject.IsExplicit();
					this.postalAddress = Asn1Sequence.GetInstance(asn1TaggedObject, flag);
					if (this.postalAddress != null && this.postalAddress.Count > 6)
					{
						throw new ArgumentException("postal address must contain less than 6 strings");
					}
					break;
				}
				default:
					throw new ArgumentException("illegal tag");
				}
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00010E3C File Offset: 0x0000FE3C
		public SignerLocation(DerUtf8String countryName, DerUtf8String localityName, Asn1Sequence postalAddress)
		{
			if (postalAddress != null && postalAddress.Count > 6)
			{
				throw new ArgumentException("postal address must contain less than 6 strings");
			}
			if (countryName != null)
			{
				this.countryName = DerUtf8String.GetInstance(countryName.ToAsn1Object());
			}
			if (localityName != null)
			{
				this.localityName = DerUtf8String.GetInstance(localityName.ToAsn1Object());
			}
			if (postalAddress != null)
			{
				this.postalAddress = (Asn1Sequence)postalAddress.ToAsn1Object();
			}
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00010EA4 File Offset: 0x0000FEA4
		public static SignerLocation GetInstance(object obj)
		{
			if (obj == null || obj is SignerLocation)
			{
				return (SignerLocation)obj;
			}
			return new SignerLocation(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00010ED0 File Offset: 0x0000FED0
		public DerUtf8String CountryName
		{
			get
			{
				return this.countryName;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00010EE4 File Offset: 0x0000FEE4
		public DerUtf8String LocalityName
		{
			get
			{
				return this.localityName;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00010EF8 File Offset: 0x0000FEF8
		public Asn1Sequence PostalAddress
		{
			get
			{
				return this.postalAddress;
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00010F0C File Offset: 0x0000FF0C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.countryName != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.countryName)
				});
			}
			if (this.localityName != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.localityName)
				});
			}
			if (this.postalAddress != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 2, this.postalAddress)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400025F RID: 607
		private DerUtf8String countryName;

		// Token: 0x04000260 RID: 608
		private DerUtf8String localityName;

		// Token: 0x04000261 RID: 609
		private Asn1Sequence postalAddress;
	}
}
