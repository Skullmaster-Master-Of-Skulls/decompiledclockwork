using System;
using Org.BouncyCastle.Asn1.X500;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.X509
{
	// Token: 0x020000B7 RID: 183
	public class ProcurationSyntax : Asn1Encodable
	{
		// Token: 0x060004D2 RID: 1234 RVA: 0x000136E0 File Offset: 0x000126E0
		public static ProcurationSyntax GetInstance(object obj)
		{
			if (obj == null || obj is ProcurationSyntax)
			{
				return (ProcurationSyntax)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ProcurationSyntax((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00013730 File Offset: 0x00012730
		private ProcurationSyntax(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			foreach (object obj in seq)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(obj);
				switch (instance.TagNo)
				{
				case 1:
					this.country = DerPrintableString.GetInstance(instance, true).GetString();
					break;
				case 2:
					this.typeOfSubstitution = DirectoryString.GetInstance(instance, true);
					break;
				case 3:
				{
					Asn1Object @object = instance.GetObject();
					if (@object is Asn1TaggedObject)
					{
						this.thirdPerson = GeneralName.GetInstance(@object);
					}
					else
					{
						this.certRef = IssuerSerial.GetInstance(@object);
					}
					break;
				}
				default:
					throw new ArgumentException("Bad tag number: " + instance.TagNo);
				}
			}
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001381C File Offset: 0x0001281C
		public ProcurationSyntax(string country, DirectoryString typeOfSubstitution, IssuerSerial certRef)
		{
			this.country = country;
			this.typeOfSubstitution = typeOfSubstitution;
			this.thirdPerson = null;
			this.certRef = certRef;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0001384C File Offset: 0x0001284C
		public ProcurationSyntax(string country, DirectoryString typeOfSubstitution, GeneralName thirdPerson)
		{
			this.country = country;
			this.typeOfSubstitution = typeOfSubstitution;
			this.thirdPerson = thirdPerson;
			this.certRef = null;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001387C File Offset: 0x0001287C
		public virtual string Country
		{
			get
			{
				return this.country;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00013890 File Offset: 0x00012890
		public virtual DirectoryString TypeOfSubstitution
		{
			get
			{
				return this.typeOfSubstitution;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x000138A4 File Offset: 0x000128A4
		public virtual GeneralName ThirdPerson
		{
			get
			{
				return this.thirdPerson;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x000138B8 File Offset: 0x000128B8
		public virtual IssuerSerial CertRef
		{
			get
			{
				return this.certRef;
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x000138CC File Offset: 0x000128CC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.country != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, new DerPrintableString(this.country, true))
				});
			}
			if (this.typeOfSubstitution != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 2, this.typeOfSubstitution)
				});
			}
			if (this.thirdPerson != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 3, this.thirdPerson)
				});
			}
			else
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 3, this.certRef)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040002C1 RID: 705
		private readonly string country;

		// Token: 0x040002C2 RID: 706
		private readonly DirectoryString typeOfSubstitution;

		// Token: 0x040002C3 RID: 707
		private readonly GeneralName thirdPerson;

		// Token: 0x040002C4 RID: 708
		private readonly IssuerSerial certRef;
	}
}
