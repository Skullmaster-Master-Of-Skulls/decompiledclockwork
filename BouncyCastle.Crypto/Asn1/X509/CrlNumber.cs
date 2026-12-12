using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000156 RID: 342
	public class CrlNumber : DerInteger
	{
		// Token: 0x0600086E RID: 2158 RVA: 0x0002214C File Offset: 0x0002114C
		public CrlNumber(BigInteger number)
			: base(number)
		{
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00022160 File Offset: 0x00021160
		public BigInteger Number
		{
			get
			{
				return base.PositiveValue;
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00022174 File Offset: 0x00021174
		public override string ToString()
		{
			return "CRLNumber: " + this.Number;
		}
	}
}
