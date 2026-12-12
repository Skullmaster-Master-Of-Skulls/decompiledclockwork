using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000147 RID: 327
	public class AccessDescription : Asn1Encodable
	{
		// Token: 0x060007E7 RID: 2023 RVA: 0x000203B4 File Offset: 0x0001F3B4
		public static AccessDescription GetInstance(object obj)
		{
			if (obj is AccessDescription)
			{
				return (AccessDescription)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new AccessDescription((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00020400 File Offset: 0x0001F400
		private AccessDescription(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("wrong number of elements in sequence");
			}
			this.accessMethod = DerObjectIdentifier.GetInstance(seq[0]);
			this.accessLocation = GeneralName.GetInstance(seq[1]);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0002044C File Offset: 0x0001F44C
		public AccessDescription(DerObjectIdentifier oid, GeneralName location)
		{
			this.accessMethod = oid;
			this.accessLocation = location;
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x00020470 File Offset: 0x0001F470
		public DerObjectIdentifier AccessMethod
		{
			get
			{
				return this.accessMethod;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00020484 File Offset: 0x0001F484
		public GeneralName AccessLocation
		{
			get
			{
				return this.accessLocation;
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00020498 File Offset: 0x0001F498
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.accessMethod, this.accessLocation });
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000204C4 File Offset: 0x0001F4C4
		public override string ToString()
		{
			return "AccessDescription: Oid(" + this.accessMethod.Id + ")";
		}

		// Token: 0x04000590 RID: 1424
		public static readonly DerObjectIdentifier IdADCAIssuers = new DerObjectIdentifier("1.3.6.1.5.5.7.48.2");

		// Token: 0x04000591 RID: 1425
		public static readonly DerObjectIdentifier IdADOcsp = new DerObjectIdentifier("1.3.6.1.5.5.7.48.1");

		// Token: 0x04000592 RID: 1426
		private readonly DerObjectIdentifier accessMethod;

		// Token: 0x04000593 RID: 1427
		private readonly GeneralName accessLocation;
	}
}
