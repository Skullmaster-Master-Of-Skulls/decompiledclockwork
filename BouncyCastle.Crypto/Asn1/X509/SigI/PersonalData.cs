using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X500;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509.SigI
{
	// Token: 0x02000145 RID: 325
	public class PersonalData : Asn1Encodable
	{
		// Token: 0x060007DB RID: 2011 RVA: 0x0001FFDC File Offset: 0x0001EFDC
		public static PersonalData GetInstance(object obj)
		{
			if (obj == null || obj is PersonalData)
			{
				return (PersonalData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PersonalData((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0002002C File Offset: 0x0001F02C
		private PersonalData(Asn1Sequence seq)
		{
			if (seq.Count < 1)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.nameOrPseudonym = NameOrPseudonym.GetInstance(enumerator.Current);
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(obj);
				switch (instance.TagNo)
				{
				case 0:
					this.nameDistinguisher = DerInteger.GetInstance(instance, false).Value;
					break;
				case 1:
					this.dateOfBirth = DerGeneralizedTime.GetInstance(instance, false);
					break;
				case 2:
					this.placeOfBirth = DirectoryString.GetInstance(instance, true);
					break;
				case 3:
					this.gender = DerPrintableString.GetInstance(instance, false).GetString();
					break;
				case 4:
					this.postalAddress = DirectoryString.GetInstance(instance, true);
					break;
				default:
					throw new ArgumentException("Bad tag number: " + instance.TagNo);
				}
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00020134 File Offset: 0x0001F134
		public PersonalData(NameOrPseudonym nameOrPseudonym, BigInteger nameDistinguisher, DerGeneralizedTime dateOfBirth, DirectoryString placeOfBirth, string gender, DirectoryString postalAddress)
		{
			this.nameOrPseudonym = nameOrPseudonym;
			this.dateOfBirth = dateOfBirth;
			this.gender = gender;
			this.nameDistinguisher = nameDistinguisher;
			this.postalAddress = postalAddress;
			this.placeOfBirth = placeOfBirth;
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x00020174 File Offset: 0x0001F174
		public NameOrPseudonym NameOrPseudonym
		{
			get
			{
				return this.nameOrPseudonym;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x00020188 File Offset: 0x0001F188
		public BigInteger NameDistinguisher
		{
			get
			{
				return this.nameDistinguisher;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0002019C File Offset: 0x0001F19C
		public DerGeneralizedTime DateOfBirth
		{
			get
			{
				return this.dateOfBirth;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x000201B0 File Offset: 0x0001F1B0
		public DirectoryString PlaceOfBirth
		{
			get
			{
				return this.placeOfBirth;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x000201C4 File Offset: 0x0001F1C4
		public string Gender
		{
			get
			{
				return this.gender;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x000201D8 File Offset: 0x0001F1D8
		public DirectoryString PostalAddress
		{
			get
			{
				return this.postalAddress;
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x000201EC File Offset: 0x0001F1EC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			asn1EncodableVector.Add(new Asn1Encodable[] { this.nameOrPseudonym });
			if (this.nameDistinguisher != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, new DerInteger(this.nameDistinguisher))
				});
			}
			if (this.dateOfBirth != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.dateOfBirth)
				});
			}
			if (this.placeOfBirth != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 2, this.placeOfBirth)
				});
			}
			if (this.gender != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 3, new DerPrintableString(this.gender, true))
				});
			}
			if (this.postalAddress != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 4, this.postalAddress)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000583 RID: 1411
		private readonly NameOrPseudonym nameOrPseudonym;

		// Token: 0x04000584 RID: 1412
		private readonly BigInteger nameDistinguisher;

		// Token: 0x04000585 RID: 1413
		private readonly DerGeneralizedTime dateOfBirth;

		// Token: 0x04000586 RID: 1414
		private readonly DirectoryString placeOfBirth;

		// Token: 0x04000587 RID: 1415
		private readonly string gender;

		// Token: 0x04000588 RID: 1416
		private readonly DirectoryString postalAddress;
	}
}
