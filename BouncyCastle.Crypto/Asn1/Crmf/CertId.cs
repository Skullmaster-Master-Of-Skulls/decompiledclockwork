using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000066 RID: 102
	public class CertId : Asn1Encodable
	{
		// Token: 0x060002C5 RID: 709 RVA: 0x0000B6C4 File Offset: 0x0000A6C4
		private CertId(Asn1Sequence seq)
		{
			this.issuer = GeneralName.GetInstance(seq[0]);
			this.serialNumber = DerInteger.GetInstance(seq[1]);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000B6FC File Offset: 0x0000A6FC
		public static CertId GetInstance(object obj)
		{
			if (obj is CertId)
			{
				return (CertId)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertId((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000B748 File Offset: 0x0000A748
		public static CertId GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return CertId.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000B764 File Offset: 0x0000A764
		public virtual GeneralName Issuer
		{
			get
			{
				return this.issuer;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000B778 File Offset: 0x0000A778
		public virtual DerInteger SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000B78C File Offset: 0x0000A78C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.issuer, this.serialNumber });
		}

		// Token: 0x0400018A RID: 394
		private readonly GeneralName issuer;

		// Token: 0x0400018B RID: 395
		private readonly DerInteger serialNumber;
	}
}
