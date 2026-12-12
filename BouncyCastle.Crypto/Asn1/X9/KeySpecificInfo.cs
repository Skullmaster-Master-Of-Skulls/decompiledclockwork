using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x02000193 RID: 403
	public class KeySpecificInfo : Asn1Encodable
	{
		// Token: 0x06000A59 RID: 2649 RVA: 0x0002A4C0 File Offset: 0x000294C0
		public KeySpecificInfo(DerObjectIdentifier algorithm, Asn1OctetString counter)
		{
			this.algorithm = algorithm;
			this.counter = counter;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0002A4E4 File Offset: 0x000294E4
		public KeySpecificInfo(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.algorithm = (DerObjectIdentifier)enumerator.Current;
			enumerator.MoveNext();
			this.counter = (Asn1OctetString)enumerator.Current;
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0002A530 File Offset: 0x00029530
		public DerObjectIdentifier Algorithm
		{
			get
			{
				return this.algorithm;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0002A544 File Offset: 0x00029544
		public Asn1OctetString Counter
		{
			get
			{
				return this.counter;
			}
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0002A558 File Offset: 0x00029558
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.algorithm, this.counter });
		}

		// Token: 0x040006F5 RID: 1781
		private DerObjectIdentifier algorithm;

		// Token: 0x040006F6 RID: 1782
		private Asn1OctetString counter;
	}
}
