using System;

namespace System.Xml
{
	// Token: 0x0200006E RID: 110
	internal class HWStack : ICloneable
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x0000EE9F File Offset: 0x0000D09F
		internal HWStack(int GrowthRate)
			: this(GrowthRate, int.MaxValue)
		{
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000EEAD File Offset: 0x0000D0AD
		internal HWStack(int GrowthRate, int limit)
		{
			this.growthRate = GrowthRate;
			this.used = 0;
			this.stack = new object[GrowthRate];
			this.size = GrowthRate;
			this.limit = limit;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000EEE0 File Offset: 0x0000D0E0
		internal object Push()
		{
			if (this.used == this.size)
			{
				if (this.limit <= this.used)
				{
					throw new XmlException("Xml_StackOverflow", string.Empty);
				}
				object[] array = new object[this.size + this.growthRate];
				if (this.used > 0)
				{
					Array.Copy(this.stack, 0, array, 0, this.used);
				}
				this.stack = array;
				this.size += this.growthRate;
			}
			object[] array2 = this.stack;
			int num = this.used;
			this.used = num + 1;
			return array2[num];
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000EF7C File Offset: 0x0000D17C
		internal object Pop()
		{
			if (0 < this.used)
			{
				this.used--;
				return this.stack[this.used];
			}
			return null;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000EFB1 File Offset: 0x0000D1B1
		internal object Peek()
		{
			if (this.used <= 0)
			{
				return null;
			}
			return this.stack[this.used - 1];
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000EFCD File Offset: 0x0000D1CD
		internal void AddToTop(object o)
		{
			if (this.used > 0)
			{
				this.stack[this.used - 1] = o;
			}
		}

		// Token: 0x170000E2 RID: 226
		internal object this[int index]
		{
			get
			{
				if (index >= 0 && index < this.used)
				{
					return this.stack[index];
				}
				throw new IndexOutOfRangeException();
			}
			set
			{
				if (index >= 0 && index < this.used)
				{
					this.stack[index] = value;
					return;
				}
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000F030 File Offset: 0x0000D230
		internal int Length
		{
			get
			{
				return this.used;
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000F038 File Offset: 0x0000D238
		private HWStack(object[] stack, int growthRate, int used, int size)
		{
			this.stack = stack;
			this.growthRate = growthRate;
			this.used = used;
			this.size = size;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000F05D File Offset: 0x0000D25D
		public object Clone()
		{
			return new HWStack((object[])this.stack.Clone(), this.growthRate, this.used, this.size);
		}

		// Token: 0x040001BE RID: 446
		private object[] stack;

		// Token: 0x040001BF RID: 447
		private int growthRate;

		// Token: 0x040001C0 RID: 448
		private int used;

		// Token: 0x040001C1 RID: 449
		private int size;

		// Token: 0x040001C2 RID: 450
		private int limit;
	}
}
