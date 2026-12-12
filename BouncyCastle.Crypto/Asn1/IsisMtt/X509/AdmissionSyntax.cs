using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.X509
{
	// Token: 0x020000B2 RID: 178
	public class AdmissionSyntax : Asn1Encodable
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x00012EF8 File Offset: 0x00011EF8
		public static AdmissionSyntax GetInstance(object obj)
		{
			if (obj == null || obj is AdmissionSyntax)
			{
				return (AdmissionSyntax)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new AdmissionSyntax((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00012F48 File Offset: 0x00011F48
		private AdmissionSyntax(Asn1Sequence seq)
		{
			switch (seq.Count)
			{
			case 1:
				this.contentsOfAdmissions = Asn1Sequence.GetInstance(seq[0]);
				return;
			case 2:
				this.admissionAuthority = GeneralName.GetInstance(seq[0]);
				this.contentsOfAdmissions = Asn1Sequence.GetInstance(seq[1]);
				return;
			default:
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00012FC8 File Offset: 0x00011FC8
		public AdmissionSyntax(GeneralName admissionAuthority, Asn1Sequence contentsOfAdmissions)
		{
			this.admissionAuthority = admissionAuthority;
			this.contentsOfAdmissions = contentsOfAdmissions;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00012FEC File Offset: 0x00011FEC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.admissionAuthority != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.admissionAuthority });
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.contentsOfAdmissions });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00013044 File Offset: 0x00012044
		public virtual GeneralName AdmissionAuthority
		{
			get
			{
				return this.admissionAuthority;
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00013058 File Offset: 0x00012058
		public virtual Admissions[] GetContentsOfAdmissions()
		{
			Admissions[] array = new Admissions[this.contentsOfAdmissions.Count];
			for (int i = 0; i < this.contentsOfAdmissions.Count; i++)
			{
				array[i] = Admissions.GetInstance(this.contentsOfAdmissions[i]);
			}
			return array;
		}

		// Token: 0x040002B3 RID: 691
		private readonly GeneralName admissionAuthority;

		// Token: 0x040002B4 RID: 692
		private readonly Asn1Sequence contentsOfAdmissions;
	}
}
