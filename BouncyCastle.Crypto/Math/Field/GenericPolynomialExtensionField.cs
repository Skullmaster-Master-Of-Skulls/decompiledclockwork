using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000559 RID: 1369
	internal class GenericPolynomialExtensionField : IPolynomialExtensionField, IExtensionField, IFiniteField
	{
		// Token: 0x0600299A RID: 10650 RVA: 0x000D6104 File Offset: 0x000D5104
		internal GenericPolynomialExtensionField(IFiniteField subfield, IPolynomial polynomial)
		{
			this.subfield = subfield;
			this.minimalPolynomial = polynomial;
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x0600299B RID: 10651 RVA: 0x000D6128 File Offset: 0x000D5128
		public virtual BigInteger Characteristic
		{
			get
			{
				return this.subfield.Characteristic;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x0600299C RID: 10652 RVA: 0x000D6140 File Offset: 0x000D5140
		public virtual int Dimension
		{
			get
			{
				return this.subfield.Dimension * this.minimalPolynomial.Degree;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x0600299D RID: 10653 RVA: 0x000D6164 File Offset: 0x000D5164
		public virtual IFiniteField Subfield
		{
			get
			{
				return this.subfield;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x0600299E RID: 10654 RVA: 0x000D6178 File Offset: 0x000D5178
		public virtual int Degree
		{
			get
			{
				return this.minimalPolynomial.Degree;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x0600299F RID: 10655 RVA: 0x000D6190 File Offset: 0x000D5190
		public virtual IPolynomial MinimalPolynomial
		{
			get
			{
				return this.minimalPolynomial;
			}
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x000D61A4 File Offset: 0x000D51A4
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			GenericPolynomialExtensionField genericPolynomialExtensionField = obj as GenericPolynomialExtensionField;
			return genericPolynomialExtensionField != null && this.subfield.Equals(genericPolynomialExtensionField.subfield) && this.minimalPolynomial.Equals(genericPolynomialExtensionField.minimalPolynomial);
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x000D61EC File Offset: 0x000D51EC
		public override int GetHashCode()
		{
			return this.subfield.GetHashCode() ^ Integers.RotateLeft(this.minimalPolynomial.GetHashCode(), 16);
		}

		// Token: 0x040015C1 RID: 5569
		protected readonly IFiniteField subfield;

		// Token: 0x040015C2 RID: 5570
		protected readonly IPolynomial minimalPolynomial;
	}
}
