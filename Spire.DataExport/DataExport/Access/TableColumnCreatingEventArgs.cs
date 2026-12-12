using System;
using System.Data;
using System.Runtime.CompilerServices;
using Spire.DataExport.Common;

namespace Spire.DataExport.Access
{
	/// <summary>
	/// Provides data for the Spire.DataExport.Access.AccessExport.TableColumnCreating event
	/// of a Spire.DataExport.Access.AccessExport.
	/// </summary>
	// Token: 0x020001ED RID: 493
	public class TableColumnCreatingEventArgs
	{
		// Token: 0x06000F13 RID: 3859 RVA: 0x000A60D0 File Offset: 0x000A50D0
		internal TableColumnCreatingEventArgs(string A_0, string A_1, ExportSource A_2, object A_3, DataTable A_4)
		{
			this.ColumnName = A_0;
			this.ColumnDataType = A_1;
			this.DataSourceType = A_2;
			this.DataSource = A_3;
			this.SchemaTable = A_4;
		}

		/// <summary>
		/// Gets the name of the new column.
		/// </summary>
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x000A6108 File Offset: 0x000A5108
		// (set) Token: 0x06000F15 RID: 3861 RVA: 0x000A614C File Offset: 0x000A514C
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
		/// Gets or sets the data type of the new column.
		/// </summary>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000F16 RID: 3862 RVA: 0x000A6190 File Offset: 0x000A5190
		// (set) Token: 0x06000F17 RID: 3863 RVA: 0x000A61D4 File Offset: 0x000A51D4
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the ddl statement which represents the general properties of the new column,
		/// except the column name and data type.
		/// </summary>
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x000A6218 File Offset: 0x000A5218
		// (set) Token: 0x06000F19 RID: 3865 RVA: 0x000A625C File Offset: 0x000A525C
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
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets the type of the data source.
		/// </summary>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x000A62A0 File Offset: 0x000A52A0
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x000A62E4 File Offset: 0x000A52E4
		public ExportSource DataSourceType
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
				return this.ᜃ;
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets the data source.
		/// </summary>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x000A6328 File Offset: 0x000A5328
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x000A636C File Offset: 0x000A536C
		public object DataSource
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
				return this.ᜄ;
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
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets the schema table of the data source.
		/// If the data source is an sql command, returns the schema of the query result,
		/// otherwise, it must return null.
		/// </summary>
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x000A63B0 File Offset: 0x000A53B0
		// (set) Token: 0x06000F1F RID: 3871 RVA: 0x000A63F4 File Offset: 0x000A53F4
		public DataTable SchemaTable
		{
			[CompilerGenerated]
			get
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		// Token: 0x04000B5F RID: 2911
		private bool \u2460\u00ABª\u0093;

		// Token: 0x04000B60 RID: 2912
		private string \u25D8\u0086\u0082\u0092;

		// Token: 0x04000B61 RID: 2913
		private string \u2609\u00AB\u00A7\u0080;

		// Token: 0x04000B62 RID: 2914
		private byte[] \u2609\u0095\u009D\u00A5;

		// Token: 0x04000B63 RID: 2915
		private byte[] \u2460\u009D\u0099\u009C;

		// Token: 0x04000B64 RID: 2916
		private float \u2609\u009D\u00A7\u0098;

		// Token: 0x04000B65 RID: 2917
		[CompilerGenerated]
		private string ᜀ;

		// Token: 0x04000B66 RID: 2918
		[CompilerGenerated]
		private string ᜁ;

		// Token: 0x04000B67 RID: 2919
		[CompilerGenerated]
		private string ᜂ;

		// Token: 0x04000B68 RID: 2920
		[CompilerGenerated]
		private ExportSource ᜃ;

		// Token: 0x04000B69 RID: 2921
		[CompilerGenerated]
		private object ᜄ;

		// Token: 0x04000B6A RID: 2922
		[CompilerGenerated]
		private DataTable ᜅ;
	}
}
