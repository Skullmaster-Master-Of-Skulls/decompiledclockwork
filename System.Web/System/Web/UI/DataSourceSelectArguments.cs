using System;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Provides a mechanism that data-bound controls use to request data-related operations from data source controls when data is retrieved. This class cannot be inherited.</summary>
	// Token: 0x0200027D RID: 637
	public sealed class DataSourceSelectArguments
	{
		/// <summary>Initializes a new default instance of the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> class. </summary>
		// Token: 0x06001E1A RID: 7706 RVA: 0x0006104F File Offset: 0x0005F24F
		public DataSourceSelectArguments()
			: this(string.Empty, 0, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> class with the specified sort expression.</summary>
		/// <param name="sortExpression">A sort expression that data source controls use to sort the result of a data retrieval operation before the result is returned to a caller.</param>
		// Token: 0x06001E1B RID: 7707 RVA: 0x0006105E File Offset: 0x0005F25E
		public DataSourceSelectArguments(string sortExpression)
			: this(sortExpression, 0, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> class with the specified starting position and number of rows to return for paging scenarios.</summary>
		/// <param name="startRowIndex">The index of the data row that marks the beginning of data returned by a data retrieval operation.</param>
		/// <param name="maximumRows">The maximum number of rows that a data retrieval operation returns.</param>
		// Token: 0x06001E1C RID: 7708 RVA: 0x00061069 File Offset: 0x0005F269
		public DataSourceSelectArguments(int startRowIndex, int maximumRows)
			: this(string.Empty, startRowIndex, maximumRows)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> class with the specified sort expression, starting position, and number of rows to return for paging scenarios.</summary>
		/// <param name="sortExpression">A sort expression that data source controls use to sort the result of a data retrieval operation before the result is returned to a caller.</param>
		/// <param name="startRowIndex">The index of the data row that marks the beginning of data returned by a data retrieval operation.</param>
		/// <param name="maximumRows">The maximum number of rows that a data retrieval operation returns.</param>
		// Token: 0x06001E1D RID: 7709 RVA: 0x00061078 File Offset: 0x0005F278
		public DataSourceSelectArguments(string sortExpression, int startRowIndex, int maximumRows)
		{
			this.SortExpression = sortExpression;
			this.StartRowIndex = startRowIndex;
			this.MaximumRows = maximumRows;
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object with the sort expression set to <see cref="F:System.String.Empty" />. </summary>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object.</returns>
		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x0006109C File Offset: 0x0005F29C
		public static DataSourceSelectArguments Empty
		{
			get
			{
				return new DataSourceSelectArguments();
			}
		}

		/// <summary>Gets or sets a value that represents the maximum number of data rows that a data source control returns for a data retrieval operation.</summary>
		/// <returns>The maximum number of data rows that a data source returns for a data retrieval operation. The default value is 0, which indicates that all possible data rows are returned.</returns>
		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001E1F RID: 7711 RVA: 0x000610A3 File Offset: 0x0005F2A3
		// (set) Token: 0x06001E20 RID: 7712 RVA: 0x000610AB File Offset: 0x0005F2AB
		public int MaximumRows
		{
			get
			{
				return this._maximumRows;
			}
			set
			{
				if (value == 0)
				{
					if (this._startRowIndex == 0)
					{
						this._requestedCapabilities &= ~DataSourceCapabilities.Page;
					}
				}
				else
				{
					this._requestedCapabilities |= DataSourceCapabilities.Page;
				}
				this._maximumRows = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether a data source control should retrieve a count of all the data rows during a data retrieval operation.</summary>
		/// <returns>
		///     <see langword="true" /> if the data source control should retrieve a total data row count; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x000610DE File Offset: 0x0005F2DE
		// (set) Token: 0x06001E22 RID: 7714 RVA: 0x000610E6 File Offset: 0x0005F2E6
		public bool RetrieveTotalRowCount
		{
			get
			{
				return this._retrieveTotalRowCount;
			}
			set
			{
				if (value)
				{
					this._requestedCapabilities |= DataSourceCapabilities.RetrieveTotalRowCount;
				}
				else
				{
					this._requestedCapabilities &= ~DataSourceCapabilities.RetrieveTotalRowCount;
				}
				this._retrieveTotalRowCount = value;
			}
		}

		/// <summary>Gets or sets an expression that the data source view uses to sort the data retrieved by the <see cref="M:System.Web.UI.DataSourceView.Select(System.Web.UI.DataSourceSelectArguments,System.Web.UI.DataSourceViewSelectCallback)" /> method.</summary>
		/// <returns>A string that the data source view uses to sort data retrieved by the <see cref="M:System.Web.UI.DataSourceView.Select(System.Web.UI.DataSourceSelectArguments,System.Web.UI.DataSourceViewSelectCallback)" /> method. <see cref="F:System.String.Empty" /> is returned if sort expression has not been set.</returns>
		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x00061111 File Offset: 0x0005F311
		// (set) Token: 0x06001E24 RID: 7716 RVA: 0x0006112C File Offset: 0x0005F32C
		public string SortExpression
		{
			get
			{
				if (this._sortExpression == null)
				{
					this._sortExpression = string.Empty;
				}
				return this._sortExpression;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this._requestedCapabilities &= ~DataSourceCapabilities.Sort;
				}
				else
				{
					this._requestedCapabilities |= DataSourceCapabilities.Sort;
				}
				this._sortExpression = value;
			}
		}

		/// <summary>Gets or sets a value that represents the starting position the data source control should use when retrieving data rows during a data retrieval operation.</summary>
		/// <returns>The starting row position from which a data source control retrieves data. The default value is 0, which indicates that the starting position is the beginning of the result set.</returns>
		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x0006115C File Offset: 0x0005F35C
		// (set) Token: 0x06001E26 RID: 7718 RVA: 0x00061164 File Offset: 0x0005F364
		public int StartRowIndex
		{
			get
			{
				return this._startRowIndex;
			}
			set
			{
				if (value == 0)
				{
					if (this._maximumRows == 0)
					{
						this._requestedCapabilities &= ~DataSourceCapabilities.Page;
					}
				}
				else
				{
					this._requestedCapabilities |= DataSourceCapabilities.Page;
				}
				this._startRowIndex = value;
			}
		}

		/// <summary>Gets or sets the number of rows retrieved during a data retrieval operation.</summary>
		/// <returns>The total number of data rows retrieved by the data retrieval operation. </returns>
		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x00061197 File Offset: 0x0005F397
		// (set) Token: 0x06001E28 RID: 7720 RVA: 0x0006119F File Offset: 0x0005F39F
		public int TotalRowCount
		{
			get
			{
				return this._totalRowCount;
			}
			set
			{
				this._totalRowCount = value;
			}
		}

		/// <summary>Adds one capability to the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> instance, which is used to compare supported capabilities and requested capabilities. </summary>
		/// <param name="capabilities">One of the <see cref="T:System.Web.UI.DataSourceCapabilities" /> values. </param>
		// Token: 0x06001E29 RID: 7721 RVA: 0x000611A8 File Offset: 0x0005F3A8
		public void AddSupportedCapabilities(DataSourceCapabilities capabilities)
		{
			this._supportedCapabilities |= capabilities;
		}

		/// <summary>Returns the hash code for the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> type.</summary>
		/// <returns>The hash code for the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> type.</returns>
		// Token: 0x06001E2A RID: 7722 RVA: 0x000611B8 File Offset: 0x0005F3B8
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this._maximumRows.GetHashCode(), this._retrieveTotalRowCount.GetHashCode(), this._sortExpression.GetHashCode(), this._startRowIndex.GetHashCode(), this._totalRowCount.GetHashCode());
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.DataSourceSelectArguments" /> instance is equal to the current instance.</summary>
		/// <param name="obj">The <see cref="T:System.Web.UI.DataSourceSelectArguments" /> to compare with the current one.</param>
		/// <returns>
		///     <see langword="true" /> if the specified <see cref="T:System.Web.UI.DataSourceSelectArguments" /> is equal to the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E2B RID: 7723 RVA: 0x000611F8 File Offset: 0x0005F3F8
		public override bool Equals(object obj)
		{
			DataSourceSelectArguments dataSourceSelectArguments = obj as DataSourceSelectArguments;
			return dataSourceSelectArguments != null && (dataSourceSelectArguments.MaximumRows == this._maximumRows && dataSourceSelectArguments.RetrieveTotalRowCount == this._retrieveTotalRowCount && dataSourceSelectArguments.SortExpression == this._sortExpression && dataSourceSelectArguments.StartRowIndex == this._startRowIndex) && dataSourceSelectArguments.TotalRowCount == this._totalRowCount;
		}

		/// <summary>Compares the capabilities requested for an <see cref="M:System.Web.UI.DataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> operation against those that the specified data source view supports.</summary>
		/// <param name="view">The data source view that performs the data retrieval operation.</param>
		/// <exception cref="T:System.NotSupportedException">The data source view does not support the data source capability specified.</exception>
		// Token: 0x06001E2C RID: 7724 RVA: 0x00061260 File Offset: 0x0005F460
		public void RaiseUnsupportedCapabilitiesError(DataSourceView view)
		{
			DataSourceCapabilities dataSourceCapabilities = this._requestedCapabilities & ~this._supportedCapabilities;
			if ((dataSourceCapabilities & DataSourceCapabilities.Sort) != DataSourceCapabilities.None)
			{
				view.RaiseUnsupportedCapabilityError(DataSourceCapabilities.Sort);
			}
			if ((dataSourceCapabilities & DataSourceCapabilities.Page) != DataSourceCapabilities.None)
			{
				view.RaiseUnsupportedCapabilityError(DataSourceCapabilities.Page);
			}
			if ((dataSourceCapabilities & DataSourceCapabilities.RetrieveTotalRowCount) != DataSourceCapabilities.None)
			{
				view.RaiseUnsupportedCapabilityError(DataSourceCapabilities.RetrieveTotalRowCount);
			}
		}

		// Token: 0x0400197F RID: 6527
		private DataSourceCapabilities _requestedCapabilities;

		// Token: 0x04001980 RID: 6528
		private DataSourceCapabilities _supportedCapabilities;

		// Token: 0x04001981 RID: 6529
		private int _maximumRows;

		// Token: 0x04001982 RID: 6530
		private bool _retrieveTotalRowCount;

		// Token: 0x04001983 RID: 6531
		private string _sortExpression;

		// Token: 0x04001984 RID: 6532
		private int _startRowIndex;

		// Token: 0x04001985 RID: 6533
		private int _totalRowCount = -1;
	}
}
