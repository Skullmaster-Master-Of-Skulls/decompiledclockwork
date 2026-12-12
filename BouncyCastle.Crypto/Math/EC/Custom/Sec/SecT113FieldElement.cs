using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004FB RID: 1275
	internal class SecT113FieldElement : ECFieldElement
	{
		// Token: 0x060024D0 RID: 9424 RVA: 0x000BC7F8 File Offset: 0x000BB7F8
		public SecT113FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > 113)
			{
				throw new ArgumentException("value invalid for SecT113FieldElement", "x");
			}
			this.x = SecT113Field.FromBigInteger(x);
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x000BC840 File Offset: 0x000BB840
		public SecT113FieldElement()
		{
			this.x = Nat128.Create64();
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x000BC860 File Offset: 0x000BB860
		protected internal SecT113FieldElement(ulong[] x)
		{
			this.x = x;
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x060024D3 RID: 9427 RVA: 0x000BC87C File Offset: 0x000BB87C
		public override bool IsOne
		{
			get
			{
				return Nat128.IsOne64(this.x);
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x000BC894 File Offset: 0x000BB894
		public override bool IsZero
		{
			get
			{
				return Nat128.IsZero64(this.x);
			}
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x000BC8AC File Offset: 0x000BB8AC
		public override bool TestBitZero()
		{
			return (this.x[0] & 1UL) != 0UL;
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x000BC8CC File Offset: 0x000BB8CC
		public override BigInteger ToBigInteger()
		{
			return Nat128.ToBigInteger64(this.x);
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x060024D7 RID: 9431 RVA: 0x000BC8E4 File Offset: 0x000BB8E4
		public override string FieldName
		{
			get
			{
				return "SecT113Field";
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x060024D8 RID: 9432 RVA: 0x000BC8F8 File Offset: 0x000BB8F8
		public override int FieldSize
		{
			get
			{
				return 113;
			}
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x000BC908 File Offset: 0x000BB908
		public override ECFieldElement Add(ECFieldElement b)
		{
			ulong[] array = Nat128.Create64();
			SecT113Field.Add(this.x, ((SecT113FieldElement)b).x, array);
			return new SecT113FieldElement(array);
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x000BC938 File Offset: 0x000BB938
		public override ECFieldElement AddOne()
		{
			ulong[] array = Nat128.Create64();
			SecT113Field.AddOne(this.x, array);
			return new SecT113FieldElement(array);
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x000BC960 File Offset: 0x000BB960
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x000BC974 File Offset: 0x000BB974
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			ulong[] array = Nat128.Create64();
			SecT113Field.Multiply(this.x, ((SecT113FieldElement)b).x, array);
			return new SecT113FieldElement(array);
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x000BC9A4 File Offset: 0x000BB9A4
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x000BC9BC File Offset: 0x000BB9BC
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT113FieldElement)b).x;
			ulong[] array3 = ((SecT113FieldElement)x).x;
			ulong[] array4 = ((SecT113FieldElement)y).x;
			ulong[] array5 = Nat128.CreateExt64();
			SecT113Field.MultiplyAddToExt(array, array2, array5);
			SecT113Field.MultiplyAddToExt(array3, array4, array5);
			ulong[] array6 = Nat128.Create64();
			SecT113Field.Reduce(array5, array6);
			return new SecT113FieldElement(array6);
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x000BCA24 File Offset: 0x000BBA24
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return this.Multiply(b.Invert());
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x000BCA40 File Offset: 0x000BBA40
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000BCA50 File Offset: 0x000BBA50
		public override ECFieldElement Square()
		{
			ulong[] array = Nat128.Create64();
			SecT113Field.Square(this.x, array);
			return new SecT113FieldElement(array);
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x000BCA78 File Offset: 0x000BBA78
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x000BCA90 File Offset: 0x000BBA90
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT113FieldElement)x).x;
			ulong[] array3 = ((SecT113FieldElement)y).x;
			ulong[] array4 = Nat128.CreateExt64();
			SecT113Field.SquareAddToExt(array, array4);
			SecT113Field.MultiplyAddToExt(array2, array3, array4);
			ulong[] array5 = Nat128.Create64();
			SecT113Field.Reduce(array4, array5);
			return new SecT113FieldElement(array5);
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x000BCAE8 File Offset: 0x000BBAE8
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow < 1)
			{
				return this;
			}
			ulong[] array = Nat128.Create64();
			SecT113Field.SquareN(this.x, pow, array);
			return new SecT113FieldElement(array);
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x000BCB14 File Offset: 0x000BBB14
		public override ECFieldElement Invert()
		{
			ulong[] array = Nat128.Create64();
			SecT113Field.Invert(this.x, array);
			return new SecT113FieldElement(array);
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x000BCB3C File Offset: 0x000BBB3C
		public override ECFieldElement Sqrt()
		{
			ulong[] array = Nat128.Create64();
			SecT113Field.Sqrt(this.x, array);
			return new SecT113FieldElement(array);
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x060024E7 RID: 9447 RVA: 0x000BCB64 File Offset: 0x000BBB64
		public virtual int Representation
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x000BCB74 File Offset: 0x000BBB74
		public virtual int M
		{
			get
			{
				return 113;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x060024E9 RID: 9449 RVA: 0x000BCB84 File Offset: 0x000BBB84
		public virtual int K1
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x000BCB94 File Offset: 0x000BBB94
		public virtual int K2
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x060024EB RID: 9451 RVA: 0x000BCBA4 File Offset: 0x000BBBA4
		public virtual int K3
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x000BCBB4 File Offset: 0x000BBBB4
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecT113FieldElement);
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x000BCBD0 File Offset: 0x000BBBD0
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecT113FieldElement);
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000BCBEC File Offset: 0x000BBBEC
		public virtual bool Equals(SecT113FieldElement other)
		{
			return this == other || (other != null && Nat128.Eq64(this.x, other.x));
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000BCC18 File Offset: 0x000BBC18
		public override int GetHashCode()
		{
			return 113009 ^ Arrays.GetHashCode(this.x, 0, 2);
		}

		// Token: 0x04001542 RID: 5442
		protected internal readonly ulong[] x;
	}
}
