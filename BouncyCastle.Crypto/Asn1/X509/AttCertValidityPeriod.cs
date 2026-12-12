using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000149 RID: 329
	public class AttCertValidityPeriod : Asn1Encodable
	{
		// Token: 0x060007F5 RID: 2037 RVA: 0x00020640 File Offset: 0x0001F640
		public static AttCertValidityPeriod GetInstance(object obj)
		{
			if (obj is AttCertValidityPeriod || obj == null)
			{
				return (AttCertValidityPeriod)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new AttCertValidityPeriod((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00020690 File Offset: 0x0001F690
		public static AttCertValidityPeriod GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return AttCertValidityPeriod.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x000206AC File Offset: 0x0001F6AC
		private AttCertValidityPeriod(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.notBeforeTime = DerGeneralizedTime.GetInstance(seq[0]);
			this.notAfterTime = DerGeneralizedTime.GetInstance(seq[1]);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00020708 File Offset: 0x0001F708
		public AttCertValidityPeriod(DerGeneralizedTime notBeforeTime, DerGeneralizedTime notAfterTime)
		{
			this.notBeforeTime = notBeforeTime;
			this.notAfterTime = notAfterTime;
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0002072C File Offset: 0x0001F72C
		public DerGeneralizedTime NotBeforeTime
		{
			get
			{
				return this.notBeforeTime;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x00020740 File Offset: 0x0001F740
		public DerGeneralizedTime NotAfterTime
		{
			get
			{
				return this.notAfterTime;
			}
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00020754 File Offset: 0x0001F754
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.notBeforeTime, this.notAfterTime });
		}

		// Token: 0x04000596 RID: 1430
		private readonly DerGeneralizedTime notBeforeTime;

		// Token: 0x04000597 RID: 1431
		private readonly DerGeneralizedTime notAfterTime;
	}
}
