using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004E0 RID: 1248
	internal class SecP192R1FieldElement : ECFieldElement
	{
		// Token: 0x06002333 RID: 9011 RVA: 0x000B4EA4 File Offset: 0x000B3EA4
		public SecP192R1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP192R1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP192R1FieldElement", "x");
			}
			this.x = SecP192R1Field.FromBigInteger(x);
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x000B4EF0 File Offset: 0x000B3EF0
		public SecP192R1FieldElement()
		{
			this.x = Nat192.Create();
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x000B4F10 File Offset: 0x000B3F10
		protected internal SecP192R1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06002336 RID: 9014 RVA: 0x000B4F2C File Offset: 0x000B3F2C
		public override bool IsZero
		{
			get
			{
				return Nat192.IsZero(this.x);
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06002337 RID: 9015 RVA: 0x000B4F44 File Offset: 0x000B3F44
		public override bool IsOne
		{
			get
			{
				return Nat192.IsOne(this.x);
			}
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x000B4F5C File Offset: 0x000B3F5C
		public override bool TestBitZero()
		{
			return Nat192.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x06002339 RID: 9017 RVA: 0x000B4F78 File Offset: 0x000B3F78
		public override BigInteger ToBigInteger()
		{
			return Nat192.ToBigInteger(this.x);
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600233A RID: 9018 RVA: 0x000B4F90 File Offset: 0x000B3F90
		public override string FieldName
		{
			get
			{
				return "SecP192R1Field";
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600233B RID: 9019 RVA: 0x000B4FA4 File Offset: 0x000B3FA4
		public override int FieldSize
		{
			get
			{
				return SecP192R1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x0600233C RID: 9020 RVA: 0x000B4FBC File Offset: 0x000B3FBC
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat192.Create();
			SecP192R1Field.Add(this.x, ((SecP192R1FieldElement)b).x, array);
			return new SecP192R1FieldElement(array);
		}

		// Token: 0x0600233D RID: 9021 RVA: 0x000B4FEC File Offset: 0x000B3FEC
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat192.Create();
			SecP192R1Field.AddOne(this.x, array);
			return new SecP192R1FieldElement(array);
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x000B5014 File Offset: 0x000B4014
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat192.Create();
			SecP192R1Field.Subtract(this.x, ((SecP192R1FieldElement)b).x, array);
			return new SecP192R1FieldElement(array);
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x000B5044 File Offset: 0x000B4044
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat192.Create();
			SecP192R1Field.Multiply(this.x, ((SecP192R1FieldElement)b).x, array);
			return new SecP192R1FieldElement(array);
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x000B5074 File Offset: 0x000B4074
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat192.Create();
			Mod.Invert(SecP192R1Field.P, ((SecP192R1FieldElement)b).x, array);
			SecP192R1Field.Multiply(array, this.x, array);
			return new SecP192R1FieldElement(array);
		}

		// Token: 0x06002341 RID: 9025 RVA: 0x000B50B0 File Offset: 0x000B40B0
		public override ECFieldElement Negate()
		{
			uint[] array = Nat192.Create();
			SecP192R1Field.Negate(this.x, array);
			return new SecP192R1FieldElement(array);
		}

		// Token: 0x06002342 RID: 9026 RVA: 0x000B50D8 File Offset: 0x000B40D8
		public override ECFieldElement Square()
		{
			uint[] array = Nat192.Create();
			SecP192R1Field.Square(this.x, array);
			return new SecP192R1FieldElement(array);
		}

		// Token: 0x06002343 RID: 9027 RVA: 0x000B5100 File Offset: 0x000B4100
		public override ECFieldElement Invert()
		{
			uint[] array = Nat192.Create();
			Mod.Invert(SecP192R1Field.P, this.x, array);
			return new SecP192R1FieldElement(array);
		}

		// Token: 0x06002344 RID: 9028 RVA: 0x000B512C File Offset: 0x000B412C
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat192.IsZero(array) || Nat192.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat192.Create();
			uint[] array3 = Nat192.Create();
			SecP192R1Field.Square(array, array2);
			SecP192R1Field.Multiply(array2, array, array2);
			SecP192R1Field.SquareN(array2, 2, array3);
			SecP192R1Field.Multiply(array3, array2, array3);
			SecP192R1Field.SquareN(array3, 4, array2);
			SecP192R1Field.Multiply(array2, array3, array2);
			SecP192R1Field.SquareN(array2, 8, array3);
			SecP192R1Field.Multiply(array3, array2, array3);
			SecP192R1Field.SquareN(array3, 16, array2);
			SecP192R1Field.Multiply(array2, array3, array2);
			SecP192R1Field.SquareN(array2, 32, array3);
			SecP192R1Field.Multiply(array3, array2, array3);
			SecP192R1Field.SquareN(array3, 64, array2);
			SecP192R1Field.Multiply(array2, array3, array2);
			SecP192R1Field.SquareN(array2, 62, array2);
			SecP192R1Field.Square(array2, array3);
			if (!Nat192.Eq(array, array3))
			{
				return null;
			}
			return new SecP192R1FieldElement(array2);
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x000B51F4 File Offset: 0x000B41F4
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP192R1FieldElement);
		}

		// Token: 0x06002346 RID: 9030 RVA: 0x000B5210 File Offset: 0x000B4210
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP192R1FieldElement);
		}

		// Token: 0x06002347 RID: 9031 RVA: 0x000B522C File Offset: 0x000B422C
		public virtual bool Equals(SecP192R1FieldElement other)
		{
			return this == other || (other != null && Nat192.Eq(this.x, other.x));
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x000B5258 File Offset: 0x000B4258
		public override int GetHashCode()
		{
			return SecP192R1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 6);
		}

		// Token: 0x04001503 RID: 5379
		public static readonly BigInteger Q = SecP192R1Curve.q;

		// Token: 0x04001504 RID: 5380
		protected internal readonly uint[] x;
	}
}
