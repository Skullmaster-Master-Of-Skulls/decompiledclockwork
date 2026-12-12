using System;
using System.Runtime.CompilerServices;

namespace Spire.DataExport.Access
{
	/// <summary>
	/// Represents the definition of the table column
	/// </summary>
	// Token: 0x020001F0 RID: 496
	public class TableColumn
	{
		// Token: 0x06000F2F RID: 3887 RVA: 0x000A6720 File Offset: 0x000A5720
		internal TableColumn(string A_0, string A_1, string A_2)
		{
			this.ColumnName = A_0;
			this.ColumnDataType = A_1;
			this.ColumnPropertiesDDL = A_2;
		}

		/// <summary>
		/// Gets the name of the new column.
		/// </summary>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x000A6748 File Offset: 0x000A5748
		// (set) Token: 0x06000F31 RID: 3889 RVA: 0x000A678C File Offset: 0x000A578C
		public string ColumnName
		{
			[CompilerGenerated]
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
			[CompilerGenerated]
			private set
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
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets the data type of the new column.
		/// </summary>
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x000A67D0 File Offset: 0x000A57D0
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x000A6814 File Offset: 0x000A5814
		public string ColumnDataType
		{
			[CompilerGenerated]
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
				return this.ᜁ;
			}
			[CompilerGenerated]
			private set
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets the ddl statement which represents the general properties of the new column,
		/// except the column name and data type.
		/// </summary>
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x000A6858 File Offset: 0x000A5858
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x000A689C File Offset: 0x000A589C
		public string ColumnPropertiesDDL
		{
			[CompilerGenerated]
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
				return this.ᜂ;
			}
			[CompilerGenerated]
			private set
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
				this.ᜂ = value;
			}
		}

		// Token: 0x04000B76 RID: 2934
		private byte \u25D9\u0084\u0085\u0089;

		// Token: 0x04000B77 RID: 2935
		private string \u2593\u00A9\u009D\u008D;

		// Token: 0x04000B78 RID: 2936
		private string[] \u2593\u0080\u00A6\u008C;

		// Token: 0x04000B79 RID: 2937
		private int \u25D9\u009B\u00A4\u008A;

		// Token: 0x04000B7A RID: 2938
		[CompilerGenerated]
		private string ᜀ;

		// Token: 0x04000B7B RID: 2939
		[CompilerGenerated]
		private string ᜁ;

		// Token: 0x04000B7C RID: 2940
		[CompilerGenerated]
		private string ᜂ;
	}
}
