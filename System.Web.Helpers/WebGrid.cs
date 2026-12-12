using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web.Helpers.Resources;
using System.Web.WebPages;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Helpers
{
	/// <summary>Displays data on a web page using an HTML table element.</summary>
	// Token: 0x0200001E RID: 30
	public class WebGrid
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Helpers.WebGrid" /> class.</summary>
		/// <param name="source">The data to display.</param>
		/// <param name="columnNames">A collection that contains the names of the data columns to display. By default, this value is auto-populated according to the values in the <paramref name="source" /> parameter.</param>
		/// <param name="defaultSort">The name of the data column that is used to sort the grid by default.</param>
		/// <param name="rowsPerPage">The number of rows that are displayed on each page of the grid when paging is enabled. The default is 10.</param>
		/// <param name="canPage">true to specify that paging is enabled for the <see cref="T:System.Web.Helpers.WebGrid" /> instance; otherwise false. The default is true. </param>
		/// <param name="canSort">true to specify that sorting is enabled for the <see cref="T:System.Web.Helpers.WebGrid" /> instance; otherwise, false. The default is true.</param>
		/// <param name="ajaxUpdateContainerId">The value of the HTML id attribute that is used to mark the HTML element that gets dynamic Ajax updates that are associated with the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</param>
		/// <param name="ajaxUpdateCallback">The name of the JavaScript function that is called after the HTML element specified by the <see cref="P:System.Web.Helpers.WebGrid.AjaxUpdateContainerId" /> property has been updated. If the name of a function is not provided, no function will be called. If the specified function does not exist, a JavaScript error will occur if it is invoked.</param>
		/// <param name="fieldNamePrefix">The prefix that is applied to all query-string fields that are associated with the <see cref="T:System.Web.Helpers.WebGrid" /> instance. This value is used in order to support multiple <see cref="T:System.Web.Helpers.WebGrid" /> instances on the same web page.</param>
		/// <param name="pageFieldName">The name of the query-string field that is used to specify the current page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</param>
		/// <param name="selectionFieldName">The name of the query-string field that is used to specify the currently selected row of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</param>
		/// <param name="sortFieldName">The name of the query-string field that is used to specify the name of the data column that the <see cref="T:System.Web.Helpers.WebGrid" /> instance is sorted by.</param>
		/// <param name="sortDirectionFieldName">The name of the query-string field that is used to specify the direction in which the <see cref="T:System.Web.Helpers.WebGrid" /> instance is sorted.</param>
		// Token: 0x06000146 RID: 326 RVA: 0x00006620 File Offset: 0x00004820
		public WebGrid(IEnumerable<dynamic> source = null, IEnumerable<string> columnNames = null, string defaultSort = null, int rowsPerPage = 10, bool canPage = true, bool canSort = true, string ajaxUpdateContainerId = null, string ajaxUpdateCallback = null, string fieldNamePrefix = null, string pageFieldName = null, string selectionFieldName = null, string sortFieldName = null, string sortDirectionFieldName = null)
			: this(new HttpContextWrapper(global::System.Web.HttpContext.Current), defaultSort, rowsPerPage, canPage, canSort, ajaxUpdateContainerId, ajaxUpdateCallback, fieldNamePrefix, pageFieldName, selectionFieldName, sortFieldName, sortDirectionFieldName)
		{
			if (source != null)
			{
				this.Bind(source, columnNames, true, -1);
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006660 File Offset: 0x00004860
		internal WebGrid(HttpContextBase context, string defaultSort = null, int rowsPerPage = 10, bool canPage = true, bool canSort = true, string ajaxUpdateContainerId = null, string ajaxUpdateCallback = null, string fieldNamePrefix = null, string pageFieldName = null, string selectionFieldName = null, string sortFieldName = null, string sortDirectionFieldName = null)
		{
			if (rowsPerPage < 1)
			{
				throw new ArgumentOutOfRangeException("rowsPerPage", string.Format(CultureInfo.CurrentCulture, CommonResources.Argument_Must_Be_GreaterThanOrEqualTo, new object[] { 1 }));
			}
			this._context = context;
			this._defaultSort = defaultSort;
			this._rowsPerPage = rowsPerPage;
			this._canPage = canPage;
			this._canSort = canSort;
			this._ajaxUpdateContainerId = ajaxUpdateContainerId;
			this._ajaxUpdateCallback = ajaxUpdateCallback;
			this._fieldNamePrefix = fieldNamePrefix;
			if (!string.IsNullOrEmpty(pageFieldName))
			{
				this._pageFieldName = pageFieldName;
			}
			if (!string.IsNullOrEmpty(selectionFieldName))
			{
				this._selectionFieldName = selectionFieldName;
			}
			if (!string.IsNullOrEmpty(sortFieldName))
			{
				this._sortFieldName = sortFieldName;
			}
			if (!string.IsNullOrEmpty(sortDirectionFieldName))
			{
				this._sortDirectionFieldName = sortDirectionFieldName;
			}
			this.CustomSorters = new Dictionary<string, Expression>(StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>Gets a collection that contains the name of each data column that is bound to the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The collection of data column names.</returns>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000676D File Offset: 0x0000496D
		public IEnumerable<string> ColumnNames
		{
			get
			{
				this.EnsureDataBound();
				return this._columnNames;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.Helpers.WebGrid" /> instance supports sorting.</summary>
		/// <returns>true if the instance supports sorting; otherwise, false.</returns>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000677B File Offset: 0x0000497B
		public bool CanSort
		{
			get
			{
				return this._canSort;
			}
		}

		/// <summary>Gets the value of the HTML id attribute that marks an HTML element on the web page that gets dynamic Ajax updates that are associated with the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The value of the id attribute.</returns>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00006783 File Offset: 0x00004983
		public string AjaxUpdateContainerId
		{
			get
			{
				return this._ajaxUpdateContainerId;
			}
		}

		/// <summary>Returns a value that indicates whether the <see cref="T:System.Web.Helpers.WebGrid" /> instance can use Ajax calls to refresh the display.</summary>
		/// <returns>true if the instance supports Ajax calls; otherwise, false..</returns>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000678B File Offset: 0x0000498B
		public bool IsAjaxEnabled
		{
			get
			{
				return !string.IsNullOrEmpty(this._ajaxUpdateContainerId);
			}
		}

		/// <summary>Gets the name of the JavaScript function to call after the HTML element that is associated with the <see cref="T:System.Web.Helpers.WebGrid" /> instance has been updated in response to an Ajax update request.</summary>
		/// <returns>The name of the function.</returns>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000679B File Offset: 0x0000499B
		public string AjaxUpdateCallback
		{
			get
			{
				return this._ajaxUpdateCallback;
			}
		}

		/// <summary>Gets the prefix that is applied to all query-string fields that are associated with the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The query-string field prefix of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</returns>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000067A3 File Offset: 0x000049A3
		public string FieldNamePrefix
		{
			get
			{
				return this._fieldNamePrefix ?? string.Empty;
			}
		}

		/// <summary>Gets a value that indicates whether a row in the <see cref="T:System.Web.Helpers.WebGrid" /> instance is selected.</summary>
		/// <returns>true if a row is currently selected; otherwise, false.</returns>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600014E RID: 334 RVA: 0x000067B4 File Offset: 0x000049B4
		public bool HasSelection
		{
			get
			{
				return this.SelectedIndex >= 0;
			}
		}

		/// <summary>Gets the number of pages that the <see cref="T:System.Web.Helpers.WebGrid" /> instance contains.</summary>
		/// <returns>The page count.</returns>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000067C2 File Offset: 0x000049C2
		public int PageCount
		{
			get
			{
				if (!this._canPage)
				{
					return 1;
				}
				return (int)Math.Ceiling((double)this.TotalRowCount / (double)this.RowsPerPage);
			}
		}

		/// <summary>Gets the full name of the query-string field that is used to specify the current page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The full name of the query string field that is used to specify the current page of the grid.</returns>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000067E3 File Offset: 0x000049E3
		public string PageFieldName
		{
			get
			{
				return this.FieldNamePrefix + this._pageFieldName;
			}
		}

		/// <summary>Gets or sets the index of the current page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The index of the current page.</returns>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000067F8 File Offset: 0x000049F8
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00006870 File Offset: 0x00004A70
		public int PageIndex
		{
			get
			{
				if (!this._canPage)
				{
					return 0;
				}
				if (!this._pageIndexSet)
				{
					int num;
					if (!this._canPage || !int.TryParse(this.QueryString[this.PageFieldName], out num) || num < 1)
					{
						num = 1;
					}
					if (this._dataSourceBound && num > this.PageCount)
					{
						num = this.PageCount;
					}
					this._pageIndex = num - 1;
					this._pageIndexSet = true;
				}
				return this._pageIndex;
			}
			set
			{
				if (!this._canPage)
				{
					throw new NotSupportedException(HelpersResources.WebGrid_NotSupportedIfPagingIsDisabled);
				}
				if (!this._dataSourceBound)
				{
					if (value < 0)
					{
						throw new ArgumentOutOfRangeException("value", string.Format(CultureInfo.CurrentCulture, CommonResources.Argument_Must_Be_GreaterThanOrEqualTo, new object[] { 0 }));
					}
					this._pageIndex = value;
					this._pageIndexSet = true;
					return;
				}
				else
				{
					if (value < 0 || value >= this.PageCount)
					{
						throw new ArgumentOutOfRangeException("value", string.Format(CultureInfo.CurrentCulture, CommonResources.Argument_Must_Be_Between, new object[]
						{
							0,
							this.PageCount - 1
						}));
					}
					if (value != this._pageIndex)
					{
						this.EnsureDataSourceNotMaterialized();
						this._pageIndex = value;
						this._pageIndexSet = true;
					}
					return;
				}
			}
		}

		/// <summary>Gets a list that contains the rows that are on the current page of  the <see cref="T:System.Web.Helpers.WebGrid" /> instance after the grid has been sorted.</summary>
		/// <returns>The list of rows.</returns>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000693B File Offset: 0x00004B3B
		public IList<WebGridRow> Rows
		{
			get
			{
				this.EnsureDataBound();
				if (!this._dataSourceMaterialized)
				{
					this._rows = this._dataSource.GetRows(this.SortInfo, this.PageIndex);
					this._dataSourceMaterialized = true;
				}
				return this._rows;
			}
		}

		/// <summary>Gets the number of rows that are displayed on each page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The number of rows that are displayed on each page of the grid.</returns>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00006975 File Offset: 0x00004B75
		public int RowsPerPage
		{
			get
			{
				return this._rowsPerPage;
			}
		}

		/// <summary>Gets the currently selected row of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The currently selected row.</returns>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000697D File Offset: 0x00004B7D
		public WebGridRow SelectedRow
		{
			get
			{
				if (this.SelectedIndex >= 0 && this.SelectedIndex < this.Rows.Count)
				{
					return this.Rows[this.SelectedIndex];
				}
				return null;
			}
		}

		/// <summary>Gets or sets the index of the selected row relative to the current page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The index of the selected row relative to the current page.</returns>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000156 RID: 342 RVA: 0x000069B0 File Offset: 0x00004BB0
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00006A0C File Offset: 0x00004C0C
		public int SelectedIndex
		{
			get
			{
				if (!this._selectedIndexSet)
				{
					int num;
					if (!int.TryParse(this.QueryString[this.SelectionFieldName], out num) || num < 1 || (this._canPage && num > this.RowsPerPage))
					{
						num = 0;
					}
					this._selectedIndex = num - 1;
					this._selectedIndexSet = true;
				}
				return this._selectedIndex;
			}
			set
			{
				if (this._selectedIndex != value)
				{
					this.EnsureDataSourceNotMaterialized();
					this._selectedIndex = value;
				}
				this._selectedIndexSet = true;
			}
		}

		/// <summary>Gets the full name of the query-string field that is used to specify the selected row of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The full name of the query string field that is used to specify the selected row of the grid.</returns>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00006A2B File Offset: 0x00004C2B
		public string SelectionFieldName
		{
			get
			{
				return this.FieldNamePrefix + this._selectionFieldName;
			}
		}

		/// <summary>Gets or sets the name of the data column that the <see cref="T:System.Web.Helpers.WebGrid" /> instance is sorted by.</summary>
		/// <returns>The name of the data column that is used to sort the grid.</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00006A40 File Offset: 0x00004C40
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00006AA9 File Offset: 0x00004CA9
		public string SortColumn
		{
			get
			{
				if (!this._sortColumnSet)
				{
					string text = this.QueryString[this.SortFieldName];
					if (!this._dataSourceBound || this.ValidateSortColumn(text))
					{
						this._sortColumn = text;
						this._sortColumnSet = true;
					}
				}
				if (string.IsNullOrEmpty(this._sortColumn))
				{
					return this._defaultSort ?? string.Empty;
				}
				return this._sortColumn;
			}
			set
			{
				this.EnsureDataBound();
				if (!this.SortColumn.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					this.EnsureDataSourceNotMaterialized();
					this._sortColumn = value;
				}
				this._sortColumnSet = true;
				this._sortColumnExplicitlySet = true;
			}
		}

		/// <summary>Gets or sets the direction in which the <see cref="T:System.Web.Helpers.WebGrid" /> instance is sorted.</summary>
		/// <returns>The sort direction.</returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00006ADC File Offset: 0x00004CDC
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00006B36 File Offset: 0x00004D36
		public SortDirection SortDirection
		{
			get
			{
				if (!this._sortDirectionSet)
				{
					string text = this.QueryString[this.SortDirectionFieldName];
					if (text != null && (text.Equals("DESC", StringComparison.OrdinalIgnoreCase) || text.Equals("DESCENDING", StringComparison.OrdinalIgnoreCase)))
					{
						this._sortDirection = SortDirection.Descending;
					}
					this._sortDirectionSet = true;
				}
				return this._sortDirection;
			}
			set
			{
				if (!this._dataSourceBound)
				{
					this._sortDirection = value;
				}
				else if (this._sortDirection != value)
				{
					this.EnsureDataSourceNotMaterialized();
					this._sortDirection = value;
				}
				this._sortDirectionSet = true;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00006B68 File Offset: 0x00004D68
		private SortInfo SortInfo
		{
			get
			{
				return new SortInfo
				{
					SortColumn = this.SortColumn,
					SortDirection = this.SortDirection
				};
			}
		}

		/// <summary>Gets the full name of the query-string field that is used to specify the sort direction of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The full name of the query string field that is used to specify the sort direction of the grid.</returns>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00006B94 File Offset: 0x00004D94
		public string SortDirectionFieldName
		{
			get
			{
				return this.FieldNamePrefix + this._sortDirectionFieldName;
			}
		}

		/// <summary>Gets the full name of the query-string field that is used to specify the name of the data column that the <see cref="T:System.Web.Helpers.WebGrid" /> instance is sorted by.</summary>
		/// <returns>The full name of the query-string field that is used to specify the name of the data column that the grid is sorted by.</returns>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00006BA7 File Offset: 0x00004DA7
		public string SortFieldName
		{
			get
			{
				return this.FieldNamePrefix + this._sortFieldName;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00006BBA File Offset: 0x00004DBA
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00006BC2 File Offset: 0x00004DC2
		internal IDictionary<string, Expression> CustomSorters { get; private set; }

		/// <summary>Gets the total number of rows that the <see cref="T:System.Web.Helpers.WebGrid" /> instance contains.</summary>
		/// <returns>The total number of rows in the grid. This value includes all rows from every page, but does not include the additional rows inserted in the last page when there are insufficient data items to fill the last page.</returns>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00006BCB File Offset: 0x00004DCB
		public int TotalRowCount
		{
			get
			{
				this.EnsureDataBound();
				return this._dataSource.TotalRowCount;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00006BDE File Offset: 0x00004DDE
		private HttpContextBase HttpContext
		{
			get
			{
				return this._context;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00006BE6 File Offset: 0x00004DE6
		private NameValueCollection QueryString
		{
			get
			{
				return this.HttpContext.Request.QueryString;
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00006C04 File Offset: 0x00004E04
		internal static Type GetElementType(IEnumerable<dynamic> source)
		{
			Type type = source.GetType();
			if (source.FirstOrDefault<object>() is IDynamicMetaObjectProvider)
			{
				return typeof(IDynamicMetaObjectProvider);
			}
			if (type.IsArray)
			{
				return type.GetElementType();
			}
			return type.GetInterfaces().Select<Type, Type>(new Func<Type, Type>(WebGrid.GetGenericEnumerableType)).FirstOrDefault<Type>((Type t) => t != null);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00006C7C File Offset: 0x00004E7C
		private static Type GetGenericEnumerableType(Type type)
		{
			Type typeFromHandle = typeof(IEnumerable<>);
			if (type.IsGenericType && typeFromHandle.IsAssignableFrom(type.GetGenericTypeDefinition()))
			{
				return type.GetGenericArguments()[0];
			}
			return null;
		}

		/// <summary>Binds the specified data to the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The bound and populated <see cref="T:System.Web.Helpers.WebGrid" /> instance.</returns>
		/// <param name="source">The data to display.</param>
		/// <param name="columnNames">A collection that contains the names of the data columns to bind.</param>
		/// <param name="autoSortAndPage">true to enable sorting and paging of the <see cref="T:System.Web.Helpers.WebGrid" /> instance; otherwise, false.</param>
		/// <param name="rowCount">The number of rows to display on each page of the grid.</param>
		// Token: 0x06000167 RID: 359 RVA: 0x00006CB4 File Offset: 0x00004EB4
		public WebGrid Bind(IEnumerable<dynamic> source, IEnumerable<string> columnNames = null, bool autoSortAndPage = true, int rowCount = -1)
		{
			if (this._dataSourceBound)
			{
				throw new InvalidOperationException(HelpersResources.WebGrid_DataSourceBound);
			}
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (!autoSortAndPage && this._canPage && rowCount == -1)
			{
				throw new ArgumentException(HelpersResources.WebGrid_RowCountNotSpecified, "rowCount");
			}
			this._elementType = WebGrid.GetElementType(source);
			if (this._columnNames == null)
			{
				this._columnNames = columnNames ?? WebGrid.GetDefaultColumnNames(source, this._elementType);
			}
			if (!autoSortAndPage)
			{
				this._dataSource = new PreComputedGridDataSource(this, source, rowCount);
			}
			else
			{
				this._dataSource = new WebGridDataSource(this, source, this._elementType, this._canPage, this._canSort)
				{
					DefaultSort = new SortInfo
					{
						SortColumn = this._defaultSort,
						SortDirection = SortDirection.Ascending
					},
					RowsPerPage = this._rowsPerPage
				};
			}
			this._dataSourceBound = true;
			this.ValidatePreDataBoundValues();
			return this;
		}

		/// <summary>Creates a new <see cref="T:System.Web.Helpers.WebGridColumn" /> instance.</summary>
		/// <returns>The new column.</returns>
		/// <param name="columnName">The name of the data column to associate with the <see cref="T:System.Web.Helpers.WebGridColumn" /> instance.</param>
		/// <param name="header">The text that is rendered in the header of the HTML table column that is associated with the <see cref="T:System.Web.Helpers.WebGridColumn" /> instance.</param>
		/// <param name="format">The function that is used to format the data values that are associated with the <see cref="T:System.Web.Helpers.WebGridColumn" /> instance.</param>
		/// <param name="style">A string that specifies the name of the CSS class that is used to style the HTML table cells that are associated with the <see cref="T:System.Web.Helpers.WebGridColumn" /> instance.</param>
		/// <param name="canSort">true to enable sorting in the <see cref="T:System.Web.Helpers.WebGrid" /> instance by the data values that are associated with the <see cref="T:System.Web.Helpers.WebGridColumn" /> instance; otherwise, false. The default is true.</param>
		// Token: 0x06000168 RID: 360 RVA: 0x00006D9C File Offset: 0x00004F9C
		public WebGridColumn Column(string columnName = null, string header = null, Func<dynamic, object> format = null, string style = null, bool canSort = true)
		{
			if (string.IsNullOrEmpty(columnName) && format == null)
			{
				throw new ArgumentException(HelpersResources.WebGrid_ColumnNameOrFormatRequired, "columnName");
			}
			return new WebGridColumn
			{
				ColumnName = columnName,
				Header = header,
				Format = format,
				Style = style,
				CanSort = canSort
			};
		}

		/// <summary>Returns an array that contains the specified <see cref="T:System.Web.Helpers.WebGridColumn" /> instances.</summary>
		/// <returns>An array of columns.</returns>
		/// <param name="columnSet">A variable number of <see cref="T:System.Web.Helpers.WebGridColumn" /> column instances.</param>
		// Token: 0x06000169 RID: 361 RVA: 0x00006DF0 File Offset: 0x00004FF0
		public WebGridColumn[] Columns(params WebGridColumn[] columnSet)
		{
			return columnSet;
		}

		/// <summary>Returns a JavaScript statement that can be used to update the HTML element that is associated with the <see cref="T:System.Web.Helpers.WebGrid" /> instance on the specified web page.</summary>
		/// <returns>A JavaScript statement that can be used to update the HTML element in a web page that is associated with the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</returns>
		/// <param name="path">The URL of the web page that contains the <see cref="T:System.Web.Helpers.WebGrid" /> instance that is being updated. The URL can include query-string arguments.</param>
		// Token: 0x0600016A RID: 362 RVA: 0x00006DF4 File Offset: 0x00004FF4
		public IHtmlString GetContainerUpdateScript(string path)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "$({1}).swhgLoad({0},{1}{2});", new object[]
			{
				HttpUtility.JavaScriptStringEncode(path, true),
				HttpUtility.JavaScriptStringEncode('#' + this.AjaxUpdateContainerId, true),
				(!string.IsNullOrEmpty(this.AjaxUpdateCallback)) ? (',' + HttpUtility.JavaScriptStringEncode(this.AjaxUpdateCallback)) : string.Empty
			});
			return new HtmlString(HttpUtility.HtmlAttributeEncode(text));
		}

		/// <summary>Returns the HTML markup that is used to render the <see cref="T:System.Web.Helpers.WebGrid" /> instance and using the specified paging options.</summary>
		/// <returns>The HTML markup that represents the fully-populated <see cref="T:System.Web.Helpers.WebGrid" /> instance.</returns>
		/// <param name="tableStyle">The name of the CSS class that is used to style the whole table.</param>
		/// <param name="headerStyle">The name of the CSS class that is used to style the table header.</param>
		/// <param name="footerStyle">The name of the CSS class that is used to style the table footer.</param>
		/// <param name="rowStyle">The name of the CSS class that is used to style each table row.</param>
		/// <param name="alternatingRowStyle">The name of the CSS class that is used to style even-numbered table rows.</param>
		/// <param name="selectedRowStyle">The name of the CSS class that is used to style the selected table row. (Only one row can be selected at a time.)</param>
		/// <param name="caption">The table caption.</param>
		/// <param name="displayHeader">true to display the table header; otherwise, false. The default is true.</param>
		/// <param name="fillEmptyRows">true to insert additional rows in the last page when there are insufficient data items to fill the last page; otherwise, false. The default is false. Additional rows are populated using the text specified by the <paramref name="emptyRowCellValue" /> parameter.</param>
		/// <param name="emptyRowCellValue">The text that is used to populate additional rows in a page when there are insufficient data items to fill the last page. The <paramref name="fillEmptyRows" /> parameter must be set to true to display these additional rows.</param>
		/// <param name="columns">A collection of <see cref="T:System.Web.Helpers.WebGridColumn" /> instances that specify how each column is displayed. This includes which data column is associated with each grid column, and how to format the data values that each grid column contains.</param>
		/// <param name="exclusions">A collection that contains the names of the data columns to exclude when the grid auto-populates columns.</param>
		/// <param name="mode">A bitwise combination of the enumeration values that specify methods that are provided for moving between pages of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</param>
		/// <param name="firstText">The text for the HTML link element that is used to link to the first page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance. The <see cref="F:System.Web.Helpers.WebGridPagerModes.FirstLast" /> flag of the <paramref name="mode" /> parameter must be set to display this page navigation element.</param>
		/// <param name="previousText">The text for the HTML link element that is used to link to previous page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance. The <see cref="F:System.Web.Helpers.WebGridPagerModes.NextPrevious" /> flag of the <paramref name="mode" /> parameter must be set to display this page navigation element.</param>
		/// <param name="nextText">The text for the HTML link element that is used to link to the next page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance. The <see cref="F:System.Web.Helpers.WebGridPagerModes.NextPrevious" /> flag of the <paramref name="mode" /> parameter must be set to display this page navigation element.</param>
		/// <param name="lastText">The text for the HTML link element that is used to link to the last page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance. The <see cref="F:System.Web.Helpers.WebGridPagerModes.FirstLast" /> flag of the <paramref name="mode" /> parameter must be set to display this page navigation element.</param>
		/// <param name="numericLinksCount">The number of numeric page links that are provided to nearby <see cref="T:System.Web.Helpers.WebGrid" /> pages. The text of each numeric page link contains the page number. The <see cref="F:System.Web.Helpers.WebGridPagerModes.Numeric" /> flag of the <paramref name="mode" /> parameter must be set to display these page navigation elements.</param>
		/// <param name="htmlAttributes">An object that represents a collection of attributes (names and values) to set for the HTML table element that represents the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</param>
		// Token: 0x0600016B RID: 363 RVA: 0x00006EB4 File Offset: 0x000050B4
		public IHtmlString GetHtml(string tableStyle = null, string headerStyle = null, string footerStyle = null, string rowStyle = null, string alternatingRowStyle = null, string selectedRowStyle = null, string caption = null, bool displayHeader = true, bool fillEmptyRows = false, string emptyRowCellValue = null, IEnumerable<WebGridColumn> columns = null, IEnumerable<string> exclusions = null, WebGridPagerModes mode = WebGridPagerModes.Numeric | WebGridPagerModes.NextPrevious, string firstText = null, string previousText = null, string nextText = null, string lastText = null, int numericLinksCount = 5, object htmlAttributes = null)
		{
			Func<object, object> func = null;
			if (this._canPage && this.PageCount > 1)
			{
				func = (dynamic item) => this.Pager(mode, firstText, previousText, nextText, lastText, numericLinksCount, false);
			}
			return this.Table(tableStyle, headerStyle, footerStyle, rowStyle, alternatingRowStyle, selectedRowStyle, caption, displayHeader, fillEmptyRows, emptyRowCellValue, columns, exclusions, func, htmlAttributes);
		}

		/// <summary>Returns a URL that can be used to display the specified data page of the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>A URL that can be used to display the specified data page of the grid.</returns>
		/// <param name="pageIndex">The index of the <see cref="T:System.Web.Helpers.WebGrid" /> page to display.</param>
		// Token: 0x0600016C RID: 364 RVA: 0x00006F44 File Offset: 0x00005144
		public string GetPageUrl(int pageIndex)
		{
			if (!this._canPage)
			{
				throw new NotSupportedException(HelpersResources.WebGrid_NotSupportedIfPagingIsDisabled);
			}
			if (pageIndex < 0 || pageIndex >= this.PageCount)
			{
				throw new ArgumentOutOfRangeException("pageIndex", string.Format(CultureInfo.CurrentCulture, CommonResources.Argument_Must_Be_Between, new object[]
				{
					0,
					this.PageCount - 1
				}));
			}
			NameValueCollection nameValueCollection = new NameValueCollection(1);
			nameValueCollection[this.PageFieldName] = ((long)pageIndex + 1L).ToString(CultureInfo.CurrentCulture);
			return this.GetPath(nameValueCollection, new string[] { this.SelectionFieldName });
		}

		/// <summary>Returns a URL that can be used to sort the <see cref="T:System.Web.Helpers.WebGrid" /> instance by the specified column.</summary>
		/// <returns>A URL that can be used to sort the grid.</returns>
		/// <param name="column">The name of the data column to sort by.</param>
		// Token: 0x0600016D RID: 365 RVA: 0x00006FEC File Offset: 0x000051EC
		public string GetSortUrl(string column)
		{
			if (!this._canSort)
			{
				throw new NotSupportedException(HelpersResources.WebGrid_NotSupportedIfSortingIsDisabled);
			}
			if (string.IsNullOrEmpty(column))
			{
				throw new ArgumentException(CommonResources.Argument_Cannot_Be_Null_Or_Empty, "column");
			}
			string sortColumn = this.SortColumn;
			SortDirection sortDirection = SortDirection.Ascending;
			if (column.Equals(sortColumn, StringComparison.OrdinalIgnoreCase) && this.SortDirection == SortDirection.Ascending)
			{
				sortDirection = SortDirection.Descending;
			}
			NameValueCollection nameValueCollection = new NameValueCollection(2);
			nameValueCollection[this.SortFieldName] = column;
			nameValueCollection[this.SortDirectionFieldName] = WebGrid.GetSortDirectionString(sortDirection);
			return this.GetPath(nameValueCollection, new string[] { this.PageFieldName, this.SelectionFieldName });
		}

		/// <summary>Returns the HTML markup that is used to provide the specified paging support for the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The HTML markup that provides paging support for the grid.</returns>
		/// <param name="mode">A bitwise combination of the enumeration values that specify the methods that are provided for moving between the pages of the grid. The default is the bitwise OR of the <see cref="F:System.Web.Helpers.WebGridPagerModes.NextPrevious" /> and <see cref="F:System.Web.Helpers.WebGridPagerModes.Numeric" /> flags.</param>
		/// <param name="firstText">The text for the HTML link element that navigates to the first page of the grid.</param>
		/// <param name="previousText">The text for the HTML link element that navigates to the previous page of the grid.</param>
		/// <param name="nextText">The text for the HTML link element that navigates to the next page of the grid.</param>
		/// <param name="lastText">The text for the HTML link element that navigates to the last page of the grid.</param>
		/// <param name="numericLinksCount">The number of numeric page links to display. The default is 5.</param>
		// Token: 0x0600016E RID: 366 RVA: 0x00007088 File Offset: 0x00005288
		public HelperResult Pager(WebGridPagerModes mode = WebGridPagerModes.Numeric | WebGridPagerModes.NextPrevious, string firstText = null, string previousText = null, string nextText = null, string lastText = null, int numericLinksCount = 5)
		{
			return this.Pager(mode, firstText, previousText, nextText, lastText, numericLinksCount, true);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000709C File Offset: 0x0000529C
		private HelperResult Pager(WebGridPagerModes mode, string firstText, string previousText, string nextText, string lastText, int numericLinksCount, bool explicitlyCalled)
		{
			if (!this._canPage)
			{
				throw new NotSupportedException(HelpersResources.WebGrid_NotSupportedIfPagingIsDisabled);
			}
			if (!WebGrid.ModeEnabled(mode, WebGridPagerModes.FirstLast) && firstText != null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, HelpersResources.WebGrid_PagerModeMustBeEnabled, new object[] { "FirstLast" }), "firstText");
			}
			if (!WebGrid.ModeEnabled(mode, WebGridPagerModes.NextPrevious) && previousText != null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, HelpersResources.WebGrid_PagerModeMustBeEnabled, new object[] { "NextPrevious" }), "previousText");
			}
			if (!WebGrid.ModeEnabled(mode, WebGridPagerModes.NextPrevious) && nextText != null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, HelpersResources.WebGrid_PagerModeMustBeEnabled, new object[] { "NextPrevious" }), "nextText");
			}
			if (!WebGrid.ModeEnabled(mode, WebGridPagerModes.FirstLast) && lastText != null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, HelpersResources.WebGrid_PagerModeMustBeEnabled, new object[] { "FirstLast" }), "lastText");
			}
			if (numericLinksCount < 0)
			{
				throw new ArgumentOutOfRangeException("numericLinksCount", string.Format(CultureInfo.CurrentCulture, CommonResources.Argument_Must_Be_GreaterThanOrEqualTo, new object[] { 0 }));
			}
			return WebGridRenderer.Pager(this, this.HttpContext, mode, firstText, previousText, nextText, lastText, numericLinksCount, explicitlyCalled);
		}

		/// <summary>Returns the HTML markup that is used to render the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</summary>
		/// <returns>The HTML markup that represents the fully-populated <see cref="T:System.Web.Helpers.WebGrid" /> instance.</returns>
		/// <param name="tableStyle">The name of the CSS class that is used to style the whole table.</param>
		/// <param name="headerStyle">The name of the CSS class that is used to style the table header.</param>
		/// <param name="footerStyle">The name of the CSS class that is used to style the table footer.</param>
		/// <param name="rowStyle">The name of the CSS class that is used to style each table row.</param>
		/// <param name="alternatingRowStyle">The name of the CSS class that is used to style even-numbered table rows.</param>
		/// <param name="selectedRowStyle">The name of the CSS class that is used use to style the selected table row.</param>
		/// <param name="caption">The table caption.</param>
		/// <param name="displayHeader">true to display the table header; otherwise, false. The default is true.</param>
		/// <param name="fillEmptyRows">true to insert additional rows in the last page when there are insufficient data items to fill the last page; otherwise, false. The default is false. Additional rows are populated using the text specified by the <paramref name="emptyRowCellValue" /> parameter.</param>
		/// <param name="emptyRowCellValue">The text that is used to populate additional rows in the last page when there are insufficient data items to fill the last page. The <paramref name="fillEmptyRows" /> parameter must be set to true to display these additional rows.</param>
		/// <param name="columns">A collection of <see cref="T:System.Web.Helpers.WebGridColumn" /> instances that specify how each column is displayed. This includes which data column is associated with each grid column, and how to format the data values that each grid column contains.</param>
		/// <param name="exclusions">A collection that contains the names of the data columns to exclude when the grid auto-populates columns.</param>
		/// <param name="footer">A function that returns the HTML markup that is used to render the table footer.</param>
		/// <param name="htmlAttributes">An object that represents a collection of attributes (names and values) to set for the HTML table element that represents the <see cref="T:System.Web.Helpers.WebGrid" /> instance.</param>
		// Token: 0x06000170 RID: 368 RVA: 0x000071E0 File Offset: 0x000053E0
		public IHtmlString Table(string tableStyle = null, string headerStyle = null, string footerStyle = null, string rowStyle = null, string alternatingRowStyle = null, string selectedRowStyle = null, string caption = null, bool displayHeader = true, bool fillEmptyRows = false, string emptyRowCellValue = null, IEnumerable<WebGridColumn> columns = null, IEnumerable<string> exclusions = null, Func<dynamic, object> footer = null, object htmlAttributes = null)
		{
			if (columns == null)
			{
				columns = this.GetDefaultColumns(exclusions);
			}
			this.EnsureColumnIsSortable(columns);
			if (emptyRowCellValue == null)
			{
				emptyRowCellValue = "&nbsp;";
			}
			return WebGridRenderer.Table(this, this.HttpContext, tableStyle, headerStyle, footerStyle, rowStyle, alternatingRowStyle, selectedRowStyle, caption, displayHeader, fillEmptyRows, emptyRowCellValue, columns, exclusions, footer, htmlAttributes);
		}

		/// <summary>Adds a specific sort function for a given column.</summary>
		/// <returns>The current grid, with the new custom sorter applied.</returns>
		/// <param name="columnName">The column name (as used for sorting)</param>
		/// <param name="keySelector">The function used to select a key to sort by, for each element in the grid's source.</param>
		/// <typeparam name="TElement">The type of elements in the grid's source.</typeparam>
		/// <typeparam name="TProperty">The column type, usually inferred from the keySelector function's return type.</typeparam>
		// Token: 0x06000171 RID: 369 RVA: 0x00007233 File Offset: 0x00005433
		public WebGrid AddSorter<TElement, TProperty>(string columnName, Expression<Func<TElement, TProperty>> keySelector)
		{
			this.CustomSorters[columnName] = keySelector;
			return this;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000724C File Offset: 0x0000544C
		private void EnsureColumnIsSortable(IEnumerable<WebGridColumn> columns)
		{
			if (this._canSort && !this._sortColumnExplicitlySet && !string.IsNullOrEmpty(this.SortColumn) && !StringComparer.OrdinalIgnoreCase.Equals(this._defaultSort, this.SortColumn))
			{
				if (!columns.Select<WebGridColumn, string>((WebGridColumn c) => c.ColumnName).Contains(this.SortColumn, StringComparer.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, HelpersResources.WebGrid_ColumnNotFound, new object[] { this.SortColumn }));
				}
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000072F0 File Offset: 0x000054F0
		[return: Dynamic]
		internal static dynamic GetMember(WebGridRow row, string name)
		{
			object obj;
			if (row.TryGetMember(name, out obj))
			{
				return obj;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, HelpersResources.WebGrid_ColumnNotFound, new object[] { name }));
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000732C File Offset: 0x0000552C
		internal string GetPath(NameValueCollection queryString, params string[] exclusions)
		{
			NameValueCollection nameValueCollection = new NameValueCollection(this.QueryString);
			if (nameValueCollection.AllKeys.Contains(this.PageFieldName))
			{
				nameValueCollection.Set(this.PageFieldName, ((long)this.PageIndex + 1L).ToString(CultureInfo.CurrentCulture));
			}
			if (nameValueCollection.AllKeys.Contains(this.SelectionFieldName))
			{
				if (this.SelectedIndex < 0)
				{
					nameValueCollection.Remove(this.SelectionFieldName);
				}
				else
				{
					nameValueCollection.Set(this.SelectionFieldName, ((long)this.SelectedIndex + 1L).ToString(CultureInfo.CurrentCulture));
				}
			}
			if (nameValueCollection.AllKeys.Contains(this.SortFieldName))
			{
				if (string.IsNullOrEmpty(this.SortColumn))
				{
					nameValueCollection.Remove(this.SortFieldName);
				}
				else
				{
					nameValueCollection.Set(this.SortFieldName, this.SortColumn);
				}
			}
			if (nameValueCollection.AllKeys.Contains(this.SortDirectionFieldName))
			{
				nameValueCollection.Set(this.SortDirectionFieldName, WebGrid.GetSortDirectionString(this.SortDirection));
			}
			foreach (string text in exclusions)
			{
				nameValueCollection.Remove(text);
			}
			foreach (object obj in queryString.Keys)
			{
				string text2 = (string)obj;
				nameValueCollection.Set(text2, queryString[text2]);
			}
			queryString = nameValueCollection;
			StringBuilder stringBuilder = new StringBuilder(this.HttpContext.Request.Path);
			stringBuilder.Append("?");
			for (int j = 0; j < queryString.Count; j++)
			{
				if (j > 0)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.Append(HttpUtility.UrlEncode(queryString.Keys[j]));
				stringBuilder.Append("=");
				stringBuilder.Append(HttpUtility.UrlEncode(queryString[j]));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000753C File Offset: 0x0000573C
		internal static string GetSortDirectionString(SortDirection sortDir)
		{
			if (sortDir != SortDirection.Ascending)
			{
				return "DESC";
			}
			return "ASC";
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000754C File Offset: 0x0000574C
		private void EnsureDataBound()
		{
			if (!this._dataSourceBound)
			{
				throw new InvalidOperationException(HelpersResources.WebGrid_NoDataSourceBound);
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00007561 File Offset: 0x00005761
		private void EnsureDataSourceNotMaterialized()
		{
			if (this._dataSourceMaterialized)
			{
				throw new InvalidOperationException(HelpersResources.WebGrid_PropertySetterNotSupportedAfterDataBound);
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00007578 File Offset: 0x00005778
		private void ValidatePreDataBoundValues()
		{
			if (this._canPage && this._pageIndexSet && this.PageIndex > this.PageCount)
			{
				this.PageIndex = this.PageCount;
				return;
			}
			if (this._canSort && this._sortColumnSet && !this.ValidateSortColumn(this.SortColumn))
			{
				this.SortColumn = this._defaultSort;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000075DC File Offset: 0x000057DC
		private bool ValidateSortColumn(string value)
		{
			return this._sortColumnExplicitlySet || string.IsNullOrEmpty(value) || StringComparer.OrdinalIgnoreCase.Equals(this._defaultSort, value) || this.ColumnNames.Contains(value, StringComparer.OrdinalIgnoreCase) || value.Contains('.');
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00007650 File Offset: 0x00005850
		private static IEnumerable<string> GetDefaultColumnNames(IEnumerable<dynamic> source, Type elementType)
		{
			IDynamicMetaObjectProvider dynamicMetaObjectProvider = source.FirstOrDefault<object>() as IDynamicMetaObjectProvider;
			if (dynamicMetaObjectProvider != null)
			{
				return DynamicHelper.GetMemberNames(dynamicMetaObjectProvider);
			}
			return (from p in elementType.GetProperties()
				where WebGrid.IsBindableType(p.PropertyType) && p.GetIndexParameters().Length == 0
				select p.Name).OrderBy<string, string>((string n) => n, StringComparer.OrdinalIgnoreCase).ToArray<string>();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00007710 File Offset: 0x00005910
		private IEnumerable<WebGridColumn> GetDefaultColumns(IEnumerable<string> exclusions)
		{
			IEnumerable<string> enumerable = this.ColumnNames;
			if (exclusions != null)
			{
				enumerable = enumerable.Except<string>(exclusions);
			}
			return enumerable.Select<string, WebGridColumn>((string n) => new WebGridColumn
			{
				ColumnName = n,
				CanSort = true
			}).ToArray<WebGridColumn>();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00007758 File Offset: 0x00005958
		private static bool IsBindableType(Type type)
		{
			Type underlyingType = Nullable.GetUnderlyingType(type);
			if (underlyingType != null)
			{
				type = underlyingType;
			}
			return type.IsPrimitive || type.Equals(typeof(string)) || type.Equals(typeof(DateTime)) || type.Equals(typeof(decimal)) || type.Equals(typeof(Guid)) || type.Equals(typeof(DateTimeOffset)) || type.Equals(typeof(TimeSpan));
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000077EC File Offset: 0x000059EC
		private static bool ModeEnabled(WebGridPagerModes mode, WebGridPagerModes modeCheck)
		{
			return (mode & modeCheck) == modeCheck;
		}

		// Token: 0x04000059 RID: 89
		private const string AjaxUpdateScript = "$({1}).swhgLoad({0},{1}{2});";

		// Token: 0x0400005A RID: 90
		private readonly HttpContextBase _context;

		// Token: 0x0400005B RID: 91
		private readonly bool _canPage;

		// Token: 0x0400005C RID: 92
		private readonly bool _canSort;

		// Token: 0x0400005D RID: 93
		private readonly string _ajaxUpdateContainerId;

		// Token: 0x0400005E RID: 94
		private readonly string _ajaxUpdateCallback;

		// Token: 0x0400005F RID: 95
		private readonly string _defaultSort;

		// Token: 0x04000060 RID: 96
		private readonly string _pageFieldName = "page";

		// Token: 0x04000061 RID: 97
		private readonly string _sortDirectionFieldName = "sortdir";

		// Token: 0x04000062 RID: 98
		private readonly string _selectionFieldName = "row";

		// Token: 0x04000063 RID: 99
		private readonly string _sortFieldName = "sort";

		// Token: 0x04000064 RID: 100
		private readonly string _fieldNamePrefix;

		// Token: 0x04000065 RID: 101
		private int _pageIndex = -1;

		// Token: 0x04000066 RID: 102
		private bool _pageIndexSet;

		// Token: 0x04000067 RID: 103
		private int _rowsPerPage;

		// Token: 0x04000068 RID: 104
		private int _selectedIndex = -1;

		// Token: 0x04000069 RID: 105
		private bool _selectedIndexSet;

		// Token: 0x0400006A RID: 106
		private string _sortColumn;

		// Token: 0x0400006B RID: 107
		private bool _sortColumnSet;

		// Token: 0x0400006C RID: 108
		private bool _sortColumnExplicitlySet;

		// Token: 0x0400006D RID: 109
		private SortDirection _sortDirection;

		// Token: 0x0400006E RID: 110
		private bool _sortDirectionSet;

		// Token: 0x0400006F RID: 111
		private IWebGridDataSource _dataSource;

		// Token: 0x04000070 RID: 112
		private bool _dataSourceBound;

		// Token: 0x04000071 RID: 113
		private bool _dataSourceMaterialized;

		// Token: 0x04000072 RID: 114
		private IEnumerable<string> _columnNames;

		// Token: 0x04000073 RID: 115
		private Type _elementType;

		// Token: 0x04000074 RID: 116
		private IList<WebGridRow> _rows;
	}
}
