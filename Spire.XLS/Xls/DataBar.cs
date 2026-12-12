using System;
using System.Drawing;
using Spire.Xls.Core;

namespace Spire.Xls
{
	/// <summary>
	/// Represents a data bar conditional formating rule.
	/// </summary>
	// Token: 0x0200015A RID: 346
	public class DataBar
	{
		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0009D744 File Offset: 0x0009C744
		internal IDataBar Wrapped
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x0009D788 File Offset: 0x0009C788
		internal DataBar(IDataBar A_0)
		{
			this.ᜀ = A_0;
		}

		/// <summary>
		/// The shortest bar is evaluated for a data bar conditional format.
		/// </summary>
		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0009D7A4 File Offset: 0x0009C7A4
		public ConditionValue MinPoint
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return new ConditionValue(this.ᜀ.MaxPoint);
			}
		}

		/// <summary>
		/// The longest bar is evaluated for a data bar conditional format.
		/// </summary>
		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0009D7F0 File Offset: 0x0009C7F0
		public ConditionValue MaxPoint
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return new ConditionValue(this.ᜀ.MaxPoint);
			}
		}

		/// <summary>
		/// Gets or sets the color of the bar in a data bar condition format.
		/// </summary>
		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x0009D83C File Offset: 0x0009C83C
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0009D884 File Offset: 0x0009C884
		public Color BarColor
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜀ.BarColor;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ.BarColor = value;
			}
		}

		/// <summary>
		/// Gets or sets a value that specifies the length of the longest data bar as a percentage of cell width.
		/// </summary>
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x0009D8CC File Offset: 0x0009C8CC
		// (set) Token: 0x06000F80 RID: 3968 RVA: 0x0009D914 File Offset: 0x0009C914
		public int PercentMax
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ.PercentMax;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ.PercentMax = value;
			}
		}

		/// <summary>
		/// Gets or sets a value that specifies the length of the shortest data bar as a percentage of cell width.
		/// </summary>
		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x0009D95C File Offset: 0x0009C95C
		// (set) Token: 0x06000F82 RID: 3970 RVA: 0x0009D9A4 File Offset: 0x0009C9A4
		public int PercentMin
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ.PercentMin;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ.PercentMin = value;
			}
		}

		/// <summary>
		/// Gets or sets a Boolean value that specifies if the value in the cell is displayed.
		/// </summary>
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0009D9EC File Offset: 0x0009C9EC
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x0009DA34 File Offset: 0x0009CA34
		public bool ShowValue
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜀ.ShowValue;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜀ.ShowValue = value;
			}
		}

		// Token: 0x04000D9F RID: 3487
		private float \u25D9\u0096\u0097\u00B0;

		// Token: 0x04000DA0 RID: 3488
		private IDataBar ᜀ;
	}
}
