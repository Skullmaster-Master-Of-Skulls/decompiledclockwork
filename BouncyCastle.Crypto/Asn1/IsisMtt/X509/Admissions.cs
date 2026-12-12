using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.X509
{
	// Token: 0x020000B1 RID: 177
	public class Admissions : Asn1Encodable
	{
		// Token: 0x060004AB RID: 1195 RVA: 0x00012BE8 File Offset: 0x00011BE8
		public static Admissions GetInstance(object obj)
		{
			if (obj == null || obj is Admissions)
			{
				return (Admissions)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Admissions((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00012C38 File Offset: 0x00011C38
		private Admissions(Asn1Sequence seq)
		{
			if (seq.Count > 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			Asn1Encodable asn1Encodable = (Asn1Encodable)enumerator.Current;
			if (asn1Encodable is Asn1TaggedObject)
			{
				switch (((Asn1TaggedObject)asn1Encodable).TagNo)
				{
				case 0:
					this.admissionAuthority = GeneralName.GetInstance((Asn1TaggedObject)asn1Encodable, true);
					break;
				case 1:
					this.namingAuthority = NamingAuthority.GetInstance((Asn1TaggedObject)asn1Encodable, true);
					break;
				default:
					throw new ArgumentException("Bad tag number: " + ((Asn1TaggedObject)asn1Encodable).TagNo);
				}
				enumerator.MoveNext();
				asn1Encodable = (Asn1Encodable)enumerator.Current;
			}
			if (asn1Encodable is Asn1TaggedObject)
			{
				int tagNo = ((Asn1TaggedObject)asn1Encodable).TagNo;
				if (tagNo != 1)
				{
					throw new ArgumentException("Bad tag number: " + ((Asn1TaggedObject)asn1Encodable).TagNo);
				}
				this.namingAuthority = NamingAuthority.GetInstance((Asn1TaggedObject)asn1Encodable, true);
				enumerator.MoveNext();
				asn1Encodable = (Asn1Encodable)enumerator.Current;
			}
			this.professionInfos = Asn1Sequence.GetInstance(asn1Encodable);
			if (enumerator.MoveNext())
			{
				throw new ArgumentException("Bad object encountered: " + Platform.GetTypeName(enumerator.Current));
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00012D98 File Offset: 0x00011D98
		public Admissions(GeneralName admissionAuthority, NamingAuthority namingAuthority, ProfessionInfo[] professionInfos)
		{
			this.admissionAuthority = admissionAuthority;
			this.namingAuthority = namingAuthority;
			this.professionInfos = new DerSequence(professionInfos);
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x00012DC8 File Offset: 0x00011DC8
		public virtual GeneralName AdmissionAuthority
		{
			get
			{
				return this.admissionAuthority;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00012DDC File Offset: 0x00011DDC
		public virtual NamingAuthority NamingAuthority
		{
			get
			{
				return this.namingAuthority;
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00012DF0 File Offset: 0x00011DF0
		public ProfessionInfo[] GetProfessionInfos()
		{
			ProfessionInfo[] array = new ProfessionInfo[this.professionInfos.Count];
			int num = 0;
			foreach (object obj in this.professionInfos)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				array[num++] = ProfessionInfo.GetInstance(asn1Encodable);
			}
			return array;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00012E74 File Offset: 0x00011E74
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.admissionAuthority != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.admissionAuthority)
				});
			}
			if (this.namingAuthority != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.namingAuthority)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.professionInfos });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040002B0 RID: 688
		private readonly GeneralName admissionAuthority;

		// Token: 0x040002B1 RID: 689
		private readonly NamingAuthority namingAuthority;

		// Token: 0x040002B2 RID: 690
		private readonly Asn1Sequence professionInfos;
	}
}
