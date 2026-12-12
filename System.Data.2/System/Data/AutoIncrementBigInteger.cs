using System;
using System.Data.Common;
using System.Numerics;

namespace System.Data
{
	// Token: 0x020000A7 RID: 167
	internal sealed class AutoIncrementBigInteger : AutoIncrementValue
	{
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x0005A878 File Offset: 0x00059C78
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x0005A890 File Offset: 0x00059C90
		internal override object Current
		{
			get
			{
				return this.current;
			}
			set
			{
				this.current = (BigInteger)value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x0005A8AC File Offset: 0x00059CAC
		internal override Type DataType
		{
			get
			{
				return typeof(BigInteger);
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x0005A8C4 File Offset: 0x00059CC4
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x0005A8D8 File Offset: 0x00059CD8
		internal override long Seed
		{
			get
			{
				return this.seed;
			}
			set
			{
				if (this.current == this.seed || this.BoundaryCheck(value))
				{
					this.current = value;
				}
				this.seed = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0005A91C File Offset: 0x00059D1C
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x0005A934 File Offset: 0x00059D34
		internal override long Step
		{
			get
			{
				return (long)this.step;
			}
			set
			{
				if (value == 0L)
				{
					throw ExceptionBuilder.AutoIncrementSeed();
				}
				if (this.step != value)
				{
					if (this.current != this.Seed)
					{
						this.current = this.current - this.step + value;
					}
					this.step = value;
				}
			}
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0005A99C File Offset: 0x00059D9C
		internal override void MoveAfter()
		{
			this.current += this.step;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0005A9C0 File Offset: 0x00059DC0
		internal override void SetCurrent(object value, IFormatProvider formatProvider)
		{
			this.current = BigIntegerStorage.ConvertToBigInteger(value, formatProvider);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0005A9DC File Offset: 0x00059DDC
		internal override void SetCurrentAndIncrement(object value)
		{
			BigInteger bigInteger = (BigInteger)value;
			if (this.BoundaryCheck(bigInteger))
			{
				this.current = bigInteger + this.step;
			}
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0005AA0C File Offset: 0x00059E0C
		private bool BoundaryCheck(BigInteger value)
		{
			return (this.step < 0L && value <= this.current) || (0L < this.step && this.current <= value);
		}

		// Token: 0x04000314 RID: 788
		private BigInteger current;

		// Token: 0x04000315 RID: 789
		private long seed;

		// Token: 0x04000316 RID: 790
		private BigInteger step = 1;
	}
}
