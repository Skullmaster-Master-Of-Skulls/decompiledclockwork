using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x0200055C RID: 1372
	internal class PrimeField : IFiniteField
	{
		// Token: 0x060029A9 RID: 10665 RVA: 0x000D62B8 File Offset: 0x000D52B8
		internal PrimeField(BigInteger characteristic)
		{
			this.characteristic = characteristic;
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x060029AA RID: 10666 RVA: 0x000D62D4 File Offset: 0x000D52D4
		public virtual BigInteger Characteristic
		{
			get
			{
				return this.characteristic;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x060029AB RID: 10667 RVA: 0x000D62E8 File Offset: 0x000D52E8
		public virtual int Dimension
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x000D62F8 File Offset: 0x000D52F8
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			PrimeField primeField = obj as PrimeField;
			return primeField != null && this.characteristic.Equals(primeField.characteristic);
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x000D6328 File Offset: 0x000D5328
		public override int GetHashCode()
		{
			return this.characteristic.GetHashCode();
		}

		// Token: 0x040015C4 RID: 5572
		protected readonly BigInteger characteristic;
	}
}
