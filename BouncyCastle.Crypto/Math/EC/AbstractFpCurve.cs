using System;
using Org.BouncyCastle.Math.Field;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020004C3 RID: 1219
	public abstract class AbstractFpCurve : ECCurve
	{
		// Token: 0x0600217D RID: 8573 RVA: 0x000ADF5C File Offset: 0x000ACF5C
		protected AbstractFpCurve(BigInteger q)
			: base(FiniteFields.GetPrimeField(q))
		{
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x000ADF78 File Offset: 0x000ACF78
		public override bool IsValidFieldElement(BigInteger x)
		{
			return x != null && x.SignValue >= 0 && x.CompareTo(this.Field.Characteristic) < 0;
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x000ADFA8 File Offset: 0x000ACFA8
		protected override ECPoint DecompressPoint(int yTilde, BigInteger X1)
		{
			ECFieldElement ecfieldElement = this.FromBigInteger(X1);
			ECFieldElement ecfieldElement2 = ecfieldElement.Square().Add(this.A).Multiply(ecfieldElement)
				.Add(this.B);
			ECFieldElement ecfieldElement3 = ecfieldElement2.Sqrt();
			if (ecfieldElement3 == null)
			{
				throw new ArgumentException("Invalid point compression");
			}
			if (ecfieldElement3.TestBitZero() != (yTilde == 1))
			{
				ecfieldElement3 = ecfieldElement3.Negate();
			}
			return this.CreateRawPoint(ecfieldElement, ecfieldElement3, true);
		}
	}
}
