using System;

namespace System.Data
{
	/// <summary>Provides data for the <see cref="E:System.Data.Common.DataAdapter.FillError" /> event of a <see cref="T:System.Data.Common.DbDataAdapter" />.</summary>
	// Token: 0x020000E2 RID: 226
	public class FillErrorEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.FillErrorEventArgs" /> class.</summary>
		/// <param name="dataTable">The <see cref="T:System.Data.DataTable" /> being updated.</param>
		/// <param name="values">The values for the row being updated.</param>
		// Token: 0x06000F18 RID: 3864 RVA: 0x00079028 File Offset: 0x00078428
		public FillErrorEventArgs(DataTable dataTable, object[] values)
		{
			this.dataTable = dataTable;
			this.values = values;
			if (this.values == null)
			{
				this.values = new object[0];
			}
		}

		/// <summary>Gets or sets a value indicating whether to continue the fill operation despite the error.</summary>
		/// <returns>
		///   <see langword="true" /> if the fill operation should continue; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x00079060 File Offset: 0x00078460
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x00079074 File Offset: 0x00078474
		public bool Continue
		{
			get
			{
				return this.continueFlag;
			}
			set
			{
				this.continueFlag = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataTable" /> being updated when the error occurred.</summary>
		/// <returns>The <see cref="T:System.Data.DataTable" /> being updated.</returns>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00079088 File Offset: 0x00078488
		public DataTable DataTable
		{
			get
			{
				return this.dataTable;
			}
		}

		/// <summary>Gets the errors being handled.</summary>
		/// <returns>The errors being handled.</returns>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0007909C File Offset: 0x0007849C
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x000790B0 File Offset: 0x000784B0
		public Exception Errors
		{
			get
			{
				return this.errors;
			}
			set
			{
				this.errors = value;
			}
		}

		/// <summary>Gets the values for the row being updated when the error occurred.</summary>
		/// <returns>The values for the row being updated.</returns>
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x000790C4 File Offset: 0x000784C4
		public object[] Values
		{
			get
			{
				object[] array = new object[this.values.Length];
				for (int i = 0; i < this.values.Length; i++)
				{
					array[i] = this.values[i];
				}
				return array;
			}
		}

		// Token: 0x04000474 RID: 1140
		private bool continueFlag;

		// Token: 0x04000475 RID: 1141
		private DataTable dataTable;

		// Token: 0x04000476 RID: 1142
		private Exception errors;

		// Token: 0x04000477 RID: 1143
		private object[] values;
	}
}
