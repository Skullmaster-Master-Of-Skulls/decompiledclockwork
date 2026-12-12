using System;
using System.Drawing;
using Spire.Xls.Core;

namespace Spire.Xls
{
	/// <summary>
	/// Condition value for color scale conditional format.
	/// </summary>
	// Token: 0x02000110 RID: 272
	public class ColorConditionValue : IColorConditionValue
	{
		// Token: 0x06000CB8 RID: 3256 RVA: 0x0007CDE8 File Offset: 0x0007BDE8
		internal ColorConditionValue(IColorConditionValue A_0)
		{
			this.ᜀ = A_0;
		}

		/// <summary>
		/// Gets or sets color which assigned to the threshold of a color scale conditional format
		/// </summary>
		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0007CE04 File Offset: 0x0007BE04
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x0007CE4C File Offset: 0x0007BE4C
		public Color FormatColor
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
				return this.ᜀ.FormatColor;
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
				this.ᜀ.FormatColor = value;
			}
		}

		/// <summary>
		/// Indicates the threshold values for a data bar, color scale, or icon set conditional format
		/// </summary>
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0007CE94 File Offset: 0x0007BE94
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x0007CEDC File Offset: 0x0007BEDC
		public ConditionValueType Type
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
				return this.ᜀ.Type;
			}
			set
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
				this.ᜀ.Type = value;
			}
		}

		/// <summary>
		/// Gets or sets the shortest bar or longest bar threshold value
		/// </summary>
		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0007CF24 File Offset: 0x0007BF24
		// (set) Token: 0x06000CBE RID: 3262 RVA: 0x0007CF6C File Offset: 0x0007BF6C
		public string Value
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
				return this.ᜀ.Value;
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
				this.ᜀ.Value = value;
			}
		}

		// Token: 0x04000A46 RID: 2630
		private long \u2593\u0099\u0091\u0094;

		// Token: 0x04000A47 RID: 2631
		private IColorConditionValue ᜀ;
	}
}
