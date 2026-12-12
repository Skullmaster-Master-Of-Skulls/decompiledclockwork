using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Text;
using System.Web.Caching;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents an SQL database to data-bound controls.</summary>
	// Token: 0x020004CF RID: 1231
	[DefaultEvent("Selecting")]
	[DefaultProperty("SelectQuery")]
	[Designer("System.Web.UI.Design.WebControls.SqlDataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[ToolboxBitmap(typeof(SqlDataSource))]
	[WebSysDescription("SqlDataSource_Description")]
	[WebSysDisplayName("SqlDataSource_DisplayName")]
	public class SqlDataSource : DataSourceControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> class.</summary>
		// Token: 0x06003D21 RID: 15649 RVA: 0x000C568D File Offset: 0x000C388D
		public SqlDataSource()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> class with the specified connection string and Select command.</summary>
		/// <param name="connectionString">The connection string used to connect to the underlying database. </param>
		/// <param name="selectCommand">The SQL query used to retrieve data from the underlying database. If the SQL query is a parameterized SQL string, you might need to add <see cref="T:System.Web.UI.WebControls.Parameter" /> objects to the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectParameters" /> collection. </param>
		// Token: 0x06003D22 RID: 15650 RVA: 0x000C569C File Offset: 0x000C389C
		public SqlDataSource(string connectionString, string selectCommand)
		{
			this._connectionString = connectionString;
			this._cachedSelectCommand = selectCommand;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> class with the specified connection string and Select command.</summary>
		/// <param name="providerName">The name of the data provider that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> uses. If no provider is set, the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> uses the ADO.NET provider for Microsoft SQL Server, by default. </param>
		/// <param name="connectionString">The connection string used to connect to the underlying database. </param>
		/// <param name="selectCommand">The SQL query used to retrieve data from the underlying database. If the SQL query is a parameterized SQL string, you might need to add <see cref="T:System.Web.UI.WebControls.Parameter" /> objects to the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectParameters" /> collection. </param>
		// Token: 0x06003D23 RID: 15651 RVA: 0x000C56B9 File Offset: 0x000C38B9
		public SqlDataSource(string providerName, string connectionString, string selectCommand)
			: this(connectionString, selectCommand)
		{
			this._providerName = providerName;
		}

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x06003D24 RID: 15652 RVA: 0x000C56CA File Offset: 0x000C38CA
		internal virtual DataSourceCache Cache
		{
			get
			{
				if (this._cache == null)
				{
					this._cache = new SqlDataSourceCache();
				}
				return this._cache;
			}
		}

		/// <summary>Gets or sets the length of time, in seconds, that the data source control caches data that is retrieved by the <see cref="M:System.Web.UI.WebControls.SqlDataSource.Select(System.Web.UI.DataSourceSelectArguments)" /> method.</summary>
		/// <returns>The number of seconds that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> caches the results of a <see cref="M:System.Web.UI.WebControls.SqlDataSource.Select(System.Web.UI.DataSourceSelectArguments)" /> operation. The default is 0. The value cannot be negative.</returns>
		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x06003D25 RID: 15653 RVA: 0x000C56E5 File Offset: 0x000C38E5
		// (set) Token: 0x06003D26 RID: 15654 RVA: 0x000C56F2 File Offset: 0x000C38F2
		[DefaultValue(0)]
		[TypeConverter(typeof(DataSourceCacheDurationConverter))]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_Duration")]
		public virtual int CacheDuration
		{
			get
			{
				return this.Cache.Duration;
			}
			set
			{
				this.Cache.Duration = value;
			}
		}

		/// <summary>Gets or sets the cache expiration behavior that, when combined with the duration, describes the behavior of the cache that the data source control uses.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.DataSourceCacheExpiry" /> values. The default is the <see cref="F:System.Web.UI.DataSourceCacheExpiry.Absolute" /> value.</returns>
		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x06003D27 RID: 15655 RVA: 0x000C5700 File Offset: 0x000C3900
		// (set) Token: 0x06003D28 RID: 15656 RVA: 0x000C570D File Offset: 0x000C390D
		[DefaultValue(DataSourceCacheExpiry.Absolute)]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_ExpirationPolicy")]
		public virtual DataSourceCacheExpiry CacheExpirationPolicy
		{
			get
			{
				return this.Cache.ExpirationPolicy;
			}
			set
			{
				this.Cache.ExpirationPolicy = value;
			}
		}

		/// <summary>Gets or sets a user-defined key dependency that is linked to all data cache objects that are created by the data source control. All cache objects are explicitly expired when the key is expired.</summary>
		/// <returns>A key that identifies all cache objects created by the <see cref="T:System.Web.UI.WebControls.SqlDataSource" />.</returns>
		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06003D29 RID: 15657 RVA: 0x000C571B File Offset: 0x000C391B
		// (set) Token: 0x06003D2A RID: 15658 RVA: 0x000C5728 File Offset: 0x000C3928
		[DefaultValue("")]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_KeyDependency")]
		public virtual string CacheKeyDependency
		{
			get
			{
				return this.Cache.KeyDependency;
			}
			set
			{
				this.Cache.KeyDependency = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether a data retrieval operation is canceled when any parameter that is contained in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectParameters" /> collection evaluates to <see langword="null" />.</summary>
		/// <returns>
		///     <see langword="true" /> if a data retrieval operation is canceled when a parameter contained in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectParameters" /> collection evaluated to <see langword="null" />; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06003D2B RID: 15659 RVA: 0x000C5736 File Offset: 0x000C3936
		// (set) Token: 0x06003D2C RID: 15660 RVA: 0x000C5743 File Offset: 0x000C3943
		[DefaultValue(true)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_CancelSelectOnNullParameter")]
		public virtual bool CancelSelectOnNullParameter
		{
			get
			{
				return this.GetView().CancelSelectOnNullParameter;
			}
			set
			{
				this.GetView().CancelSelectOnNullParameter = value;
			}
		}

		/// <summary>Gets or sets the value indicating how the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control performs updates and deletes when data in a row in the underlying database changes during the time of the operation.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.ConflictOptions" /> values. The default is the <see cref="F:System.Web.UI.ConflictOptions.OverwriteChanges" /> value.</returns>
		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06003D2D RID: 15661 RVA: 0x000C5751 File Offset: 0x000C3951
		// (set) Token: 0x06003D2E RID: 15662 RVA: 0x000C575E File Offset: 0x000C395E
		[DefaultValue(ConflictOptions.OverwriteChanges)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_ConflictDetection")]
		public ConflictOptions ConflictDetection
		{
			get
			{
				return this.GetView().ConflictDetection;
			}
			set
			{
				this.GetView().ConflictDetection = value;
			}
		}

		/// <summary>Gets or sets the ADO.NET provider–specific connection string that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control uses to connect to an underlying database.</summary>
		/// <returns>A .NET Framework data provider–specific string that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> uses to connect to the SQL database that it represents. The default is an empty string ("").</returns>
		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06003D2F RID: 15663 RVA: 0x000C576C File Offset: 0x000C396C
		// (set) Token: 0x06003D30 RID: 15664 RVA: 0x000C5782 File Offset: 0x000C3982
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.WebControls.SqlDataSourceConnectionStringEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Data")]
		[MergableProperty(false)]
		[WebSysDescription("SqlDataSource_ConnectionString")]
		public virtual string ConnectionString
		{
			get
			{
				if (this._connectionString != null)
				{
					return this._connectionString;
				}
				return string.Empty;
			}
			set
			{
				if (this.ConnectionString != value)
				{
					this._connectionString = value;
					this.RaiseDataSourceChangedEvent(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the data retrieval mode that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control uses to fetch data.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceMode" /> values. The default is the  <see cref="F:System.Web.UI.WebControls.SqlDataSourceMode.DataSet" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.SqlDataSource.DataSourceMode" /> property is not one of the values defined in the <see cref="T:System.Web.UI.WebControls.SqlDataSourceMode" />. </exception>
		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06003D31 RID: 15665 RVA: 0x000C57A4 File Offset: 0x000C39A4
		// (set) Token: 0x06003D32 RID: 15666 RVA: 0x000C57AC File Offset: 0x000C39AC
		[DefaultValue(SqlDataSourceMode.DataSet)]
		[WebCategory("Behavior")]
		[WebSysDescription("SqlDataSource_DataSourceMode")]
		public SqlDataSourceMode DataSourceMode
		{
			get
			{
				return this._dataSourceMode;
			}
			set
			{
				if (value < SqlDataSourceMode.DataReader || value > SqlDataSourceMode.DataSet)
				{
					throw new ArgumentOutOfRangeException(SR.GetString("SqlDataSource_InvalidMode", new object[] { this.ID }));
				}
				if (this.DataSourceMode != value)
				{
					this._dataSourceMode = value;
					this.RaiseDataSourceChangedEvent(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control uses to delete data from the underlying database.</summary>
		/// <returns>An SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> uses to delete data.</returns>
		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06003D33 RID: 15667 RVA: 0x000C57FB File Offset: 0x000C39FB
		// (set) Token: 0x06003D34 RID: 15668 RVA: 0x000C5808 File Offset: 0x000C3A08
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_DeleteCommand")]
		public string DeleteCommand
		{
			get
			{
				return this.GetView().DeleteCommand;
			}
			set
			{
				this.GetView().DeleteCommand = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the text in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.DeleteCommand" /> property is an SQL statement or the name of a stored procedure.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values. The default is the <see cref="F:System.Web.UI.WebControls.SqlDataSourceCommandType.Text" /> value.</returns>
		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06003D35 RID: 15669 RVA: 0x000C5816 File Offset: 0x000C3A16
		// (set) Token: 0x06003D36 RID: 15670 RVA: 0x000C5823 File Offset: 0x000C3A23
		[DefaultValue(SqlDataSourceCommandType.Text)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_DeleteCommandType")]
		public SqlDataSourceCommandType DeleteCommandType
		{
			get
			{
				return this.GetView().DeleteCommandType;
			}
			set
			{
				this.GetView().DeleteCommandType = value;
			}
		}

		/// <summary>Gets the parameters collection that contains the parameters that are used by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.DeleteCommand" /> property from the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object that is associated with the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.DeleteCommand" /> property.</returns>
		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06003D37 RID: 15671 RVA: 0x000C5831 File Offset: 0x000C3A31
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_DeleteParameters")]
		public ParameterCollection DeleteParameters
		{
			get
			{
				return this.GetView().DeleteParameters;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control has data caching enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if data caching is enabled for the data source control; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.SqlDataSource.EnableCaching" /> property is set to <see langword="true" /> when caching is not supported by the <see cref="T:System.Web.UI.WebControls.SqlDataSource" />. </exception>
		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06003D38 RID: 15672 RVA: 0x000C583E File Offset: 0x000C3A3E
		// (set) Token: 0x06003D39 RID: 15673 RVA: 0x000C584B File Offset: 0x000C3A4B
		[DefaultValue(false)]
		[WebCategory("Cache")]
		[WebSysDescription("DataSourceCache_Enabled")]
		public virtual bool EnableCaching
		{
			get
			{
				return this.Cache.Enabled;
			}
			set
			{
				this.Cache.Enabled = value;
			}
		}

		/// <summary>Gets or sets a filtering expression that is applied when the <see cref="M:System.Web.UI.WebControls.SqlDataSource.Select(System.Web.UI.DataSourceSelectArguments)" /> method is called.</summary>
		/// <returns>A string that represents a filtering expression applied when data is retrieved using the <see cref="M:System.Web.UI.WebControls.SqlDataSource.Select(System.Web.UI.DataSourceSelectArguments)" /> method.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.SqlDataSource.FilterExpression" /> property was set and the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> is in <see cref="F:System.Web.UI.WebControls.SqlDataSourceMode.DataReader" /> mode. </exception>
		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06003D3A RID: 15674 RVA: 0x000C5859 File Offset: 0x000C3A59
		// (set) Token: 0x06003D3B RID: 15675 RVA: 0x000C5866 File Offset: 0x000C3A66
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_FilterExpression")]
		public string FilterExpression
		{
			get
			{
				return this.GetView().FilterExpression;
			}
			set
			{
				this.GetView().FilterExpression = value;
			}
		}

		/// <summary>Gets a collection of parameters that are associated with any parameter placeholders that are in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.FilterExpression" /> string.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains a set of parameters associated with any parameter placeholders found in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.FilterExpression" /> property.</returns>
		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06003D3C RID: 15676 RVA: 0x000C5874 File Offset: 0x000C3A74
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_FilterParameters")]
		public ParameterCollection FilterParameters
		{
			get
			{
				return this.GetView().FilterParameters;
			}
		}

		/// <summary>Gets or sets the SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control uses to insert data into the underlying database.</summary>
		/// <returns>An SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> uses to insert data.</returns>
		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06003D3D RID: 15677 RVA: 0x000C5881 File Offset: 0x000C3A81
		// (set) Token: 0x06003D3E RID: 15678 RVA: 0x000C588E File Offset: 0x000C3A8E
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_InsertCommand")]
		public string InsertCommand
		{
			get
			{
				return this.GetView().InsertCommand;
			}
			set
			{
				this.GetView().InsertCommand = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the text in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.InsertCommand" /> property is an SQL statement or the name of a stored procedure. </summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values. The default is the <see cref="F:System.Web.UI.WebControls.SqlDataSourceCommandType.Text" /> value.</returns>
		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06003D3F RID: 15679 RVA: 0x000C589C File Offset: 0x000C3A9C
		// (set) Token: 0x06003D40 RID: 15680 RVA: 0x000C58A9 File Offset: 0x000C3AA9
		[DefaultValue(SqlDataSourceCommandType.Text)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_InsertCommandType")]
		public SqlDataSourceCommandType InsertCommandType
		{
			get
			{
				return this.GetView().InsertCommandType;
			}
			set
			{
				this.GetView().InsertCommandType = value;
			}
		}

		/// <summary>Gets the parameters collection that contains the parameters that are used by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.InsertCommand" /> property from the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object that is associated with the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.InsertCommand" /> property.</returns>
		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06003D41 RID: 15681 RVA: 0x000C58B7 File Offset: 0x000C3AB7
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_InsertParameters")]
		public ParameterCollection InsertParameters
		{
			get
			{
				return this.GetView().InsertParameters;
			}
		}

		/// <summary>Gets or sets a format string to apply to the names of any parameters that are passed to the <see cref="M:System.Web.UI.WebControls.SqlDataSource.Delete" /> or <see cref="M:System.Web.UI.WebControls.SqlDataSource.Update" /> method.</summary>
		/// <returns>A string that represents a format string applied to the names of any <paramref name="oldValues" /> parameters passed to the <see cref="M:System.Web.UI.WebControls.SqlDataSource.Delete" /> or <see cref="M:System.Web.UI.WebControls.SqlDataSource.Update" /> methods. The default is "{0}".</returns>
		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06003D42 RID: 15682 RVA: 0x000C58C4 File Offset: 0x000C3AC4
		// (set) Token: 0x06003D43 RID: 15683 RVA: 0x000C58D1 File Offset: 0x000C3AD1
		[DefaultValue("{0}")]
		[WebCategory("Data")]
		[WebSysDescription("DataSource_OldValuesParameterFormatString")]
		public string OldValuesParameterFormatString
		{
			get
			{
				return this.GetView().OldValuesParameterFormatString;
			}
			set
			{
				this.GetView().OldValuesParameterFormatString = value;
			}
		}

		/// <summary>Gets or sets the name of the .NET Framework data provider that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control uses to connect to an underlying data source.</summary>
		/// <returns>The name of the data provider that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> uses; otherwise, the ADO.NET provider for Microsoft SQL Server, if no provider is set. The default is the ADO.NET provider for Microsoft SQL Server.</returns>
		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06003D44 RID: 15684 RVA: 0x000C58DF File Offset: 0x000C3ADF
		// (set) Token: 0x06003D45 RID: 15685 RVA: 0x000C58F5 File Offset: 0x000C3AF5
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.WebControls.DataProviderNameConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_ProviderName")]
		public virtual string ProviderName
		{
			get
			{
				if (this._providerName != null)
				{
					return this._providerName;
				}
				return string.Empty;
			}
			set
			{
				if (this.ProviderName != value)
				{
					this._providerFactory = null;
					this._providerName = value;
					this.RaiseDataSourceChangedEvent(EventArgs.Empty);
				}
			}
		}

		/// <summary>Gets or sets the SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control uses to retrieve data from the underlying database.</summary>
		/// <returns>An SQL string or the name of a stored procedure that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> uses to retrieve data.</returns>
		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06003D46 RID: 15686 RVA: 0x000C591E File Offset: 0x000C3B1E
		// (set) Token: 0x06003D47 RID: 15687 RVA: 0x000C592B File Offset: 0x000C3B2B
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_SelectCommand")]
		public string SelectCommand
		{
			get
			{
				return this.GetView().SelectCommand;
			}
			set
			{
				this.GetView().SelectCommand = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the text in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectCommand" /> property is an SQL query or the name of a stored procedure.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values. The default is the <see cref="F:System.Web.UI.WebControls.SqlDataSourceCommandType.Text" /> value.</returns>
		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06003D48 RID: 15688 RVA: 0x000C5939 File Offset: 0x000C3B39
		// (set) Token: 0x06003D49 RID: 15689 RVA: 0x000C5946 File Offset: 0x000C3B46
		[DefaultValue(SqlDataSourceCommandType.Text)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_SelectCommandType")]
		public SqlDataSourceCommandType SelectCommandType
		{
			get
			{
				return this.GetView().SelectCommandType;
			}
			set
			{
				this.GetView().SelectCommandType = value;
			}
		}

		/// <summary>Gets the parameters collection that contains the parameters that are used by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectCommand" /> property from the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> object that is associated with the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectCommand" /> property.</returns>
		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06003D4A RID: 15690 RVA: 0x000C5954 File Offset: 0x000C3B54
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_SelectParameters")]
		public ParameterCollection SelectParameters
		{
			get
			{
				return this.GetView().SelectParameters;
			}
		}

		/// <summary>Gets or sets the name of a stored procedure parameter that is used to sort retrieved data when data retrieval is performed using a stored procedure.</summary>
		/// <returns>The name of a stored procedure parameter used to sort retrieved data when data retrieval is performed using a stored procedure.</returns>
		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06003D4B RID: 15691 RVA: 0x000C5961 File Offset: 0x000C3B61
		// (set) Token: 0x06003D4C RID: 15692 RVA: 0x000C596E File Offset: 0x000C3B6E
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_SortParameterName")]
		public string SortParameterName
		{
			get
			{
				return this.GetView().SortParameterName;
			}
			set
			{
				this.GetView().SortParameterName = value;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06003D4D RID: 15693 RVA: 0x000C597C File Offset: 0x000C3B7C
		private SqlDataSourceCache SqlDataSourceCache
		{
			get
			{
				SqlDataSourceCache sqlDataSourceCache = this.Cache as SqlDataSourceCache;
				if (sqlDataSourceCache == null)
				{
					throw new NotSupportedException(SR.GetString("SqlDataSource_SqlCacheDependencyNotSupported", new object[] { this.ID }));
				}
				return sqlDataSourceCache;
			}
		}

		/// <summary>Gets or sets a semicolon-delimited string that indicates which databases and tables to use for the Microsoft SQL Server cache dependency.</summary>
		/// <returns>A string that indicates which databases and tables to use for the SQL Server cache dependency.</returns>
		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06003D4E RID: 15694 RVA: 0x000C59B8 File Offset: 0x000C3BB8
		// (set) Token: 0x06003D4F RID: 15695 RVA: 0x000C59C5 File Offset: 0x000C3BC5
		[DefaultValue("")]
		[WebCategory("Cache")]
		[WebSysDescription("SqlDataSourceCache_SqlCacheDependency")]
		public virtual string SqlCacheDependency
		{
			get
			{
				return this.SqlDataSourceCache.SqlCacheDependency;
			}
			set
			{
				this.SqlDataSourceCache.SqlCacheDependency = value;
			}
		}

		/// <summary>Gets or sets the SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control uses to update data in the underlying database.</summary>
		/// <returns>An SQL string that the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> uses to update data.</returns>
		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06003D50 RID: 15696 RVA: 0x000C59D3 File Offset: 0x000C3BD3
		// (set) Token: 0x06003D51 RID: 15697 RVA: 0x000C59E0 File Offset: 0x000C3BE0
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_UpdateCommand")]
		public string UpdateCommand
		{
			get
			{
				return this.GetView().UpdateCommand;
			}
			set
			{
				this.GetView().UpdateCommand = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the text in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.UpdateCommand" /> property is an SQL statement or the name of a stored procedure.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SqlDataSourceCommandType" /> values. The default is the <see cref="F:System.Web.UI.WebControls.SqlDataSourceCommandType.Text" /> value.</returns>
		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06003D52 RID: 15698 RVA: 0x000C59EE File Offset: 0x000C3BEE
		// (set) Token: 0x06003D53 RID: 15699 RVA: 0x000C59FB File Offset: 0x000C3BFB
		[DefaultValue(SqlDataSourceCommandType.Text)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_UpdateCommandType")]
		public SqlDataSourceCommandType UpdateCommandType
		{
			get
			{
				return this.GetView().UpdateCommandType;
			}
			set
			{
				this.GetView().UpdateCommandType = value;
			}
		}

		/// <summary>Gets the parameters collection that contains the parameters that are used by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.UpdateCommand" /> property from the <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> control that is associated with the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.UpdateCommand" /> property.</returns>
		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06003D54 RID: 15700 RVA: 0x000C5A09 File Offset: 0x000C3C09
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_UpdateParameters")]
		public ParameterCollection UpdateParameters
		{
			get
			{
				return this.GetView().UpdateParameters;
			}
		}

		/// <summary>Occurs when a delete operation has completed.</summary>
		// Token: 0x140000EB RID: 235
		// (add) Token: 0x06003D55 RID: 15701 RVA: 0x000C5A16 File Offset: 0x000C3C16
		// (remove) Token: 0x06003D56 RID: 15702 RVA: 0x000C5A24 File Offset: 0x000C3C24
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Deleted")]
		public event SqlDataSourceStatusEventHandler Deleted
		{
			add
			{
				this.GetView().Deleted += value;
			}
			remove
			{
				this.GetView().Deleted -= value;
			}
		}

		/// <summary>Occurs before a delete operation.</summary>
		// Token: 0x140000EC RID: 236
		// (add) Token: 0x06003D57 RID: 15703 RVA: 0x000C5A32 File Offset: 0x000C3C32
		// (remove) Token: 0x06003D58 RID: 15704 RVA: 0x000C5A40 File Offset: 0x000C3C40
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Deleting")]
		public event SqlDataSourceCommandEventHandler Deleting
		{
			add
			{
				this.GetView().Deleting += value;
			}
			remove
			{
				this.GetView().Deleting -= value;
			}
		}

		/// <summary>Occurs before a filter operation.</summary>
		// Token: 0x140000ED RID: 237
		// (add) Token: 0x06003D59 RID: 15705 RVA: 0x000C5A4E File Offset: 0x000C3C4E
		// (remove) Token: 0x06003D5A RID: 15706 RVA: 0x000C5A5C File Offset: 0x000C3C5C
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Filtering")]
		public event SqlDataSourceFilteringEventHandler Filtering
		{
			add
			{
				this.GetView().Filtering += value;
			}
			remove
			{
				this.GetView().Filtering -= value;
			}
		}

		/// <summary>Occurs when an insert operation has completed.</summary>
		// Token: 0x140000EE RID: 238
		// (add) Token: 0x06003D5B RID: 15707 RVA: 0x000C5A6A File Offset: 0x000C3C6A
		// (remove) Token: 0x06003D5C RID: 15708 RVA: 0x000C5A78 File Offset: 0x000C3C78
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Inserted")]
		public event SqlDataSourceStatusEventHandler Inserted
		{
			add
			{
				this.GetView().Inserted += value;
			}
			remove
			{
				this.GetView().Inserted -= value;
			}
		}

		/// <summary>Occurs before an insert operation.</summary>
		// Token: 0x140000EF RID: 239
		// (add) Token: 0x06003D5D RID: 15709 RVA: 0x000C5A86 File Offset: 0x000C3C86
		// (remove) Token: 0x06003D5E RID: 15710 RVA: 0x000C5A94 File Offset: 0x000C3C94
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Inserting")]
		public event SqlDataSourceCommandEventHandler Inserting
		{
			add
			{
				this.GetView().Inserting += value;
			}
			remove
			{
				this.GetView().Inserting -= value;
			}
		}

		/// <summary>Occurs when a data retrieval operation has completed.</summary>
		// Token: 0x140000F0 RID: 240
		// (add) Token: 0x06003D5F RID: 15711 RVA: 0x000C5AA2 File Offset: 0x000C3CA2
		// (remove) Token: 0x06003D60 RID: 15712 RVA: 0x000C5AB0 File Offset: 0x000C3CB0
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_Selected")]
		public event SqlDataSourceStatusEventHandler Selected
		{
			add
			{
				this.GetView().Selected += value;
			}
			remove
			{
				this.GetView().Selected -= value;
			}
		}

		/// <summary>Occurs before a data retrieval operation.</summary>
		// Token: 0x140000F1 RID: 241
		// (add) Token: 0x06003D61 RID: 15713 RVA: 0x000C5ABE File Offset: 0x000C3CBE
		// (remove) Token: 0x06003D62 RID: 15714 RVA: 0x000C5ACC File Offset: 0x000C3CCC
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_Selecting")]
		public event SqlDataSourceSelectingEventHandler Selecting
		{
			add
			{
				this.GetView().Selecting += value;
			}
			remove
			{
				this.GetView().Selecting -= value;
			}
		}

		/// <summary>Occurs when an update operation has completed.</summary>
		// Token: 0x140000F2 RID: 242
		// (add) Token: 0x06003D63 RID: 15715 RVA: 0x000C5ADA File Offset: 0x000C3CDA
		// (remove) Token: 0x06003D64 RID: 15716 RVA: 0x000C5AE8 File Offset: 0x000C3CE8
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Updated")]
		public event SqlDataSourceStatusEventHandler Updated
		{
			add
			{
				this.GetView().Updated += value;
			}
			remove
			{
				this.GetView().Updated -= value;
			}
		}

		/// <summary>Occurs before an update operation.</summary>
		// Token: 0x140000F3 RID: 243
		// (add) Token: 0x06003D65 RID: 15717 RVA: 0x000C5AF6 File Offset: 0x000C3CF6
		// (remove) Token: 0x06003D66 RID: 15718 RVA: 0x000C5B04 File Offset: 0x000C3D04
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Updating")]
		public event SqlDataSourceCommandEventHandler Updating
		{
			add
			{
				this.GetView().Updating += value;
			}
			remove
			{
				this.GetView().Updating -= value;
			}
		}

		// Token: 0x06003D67 RID: 15719 RVA: 0x000C5B14 File Offset: 0x000C3D14
		internal string CreateCacheKey(int startRowIndex, int maximumRows)
		{
			StringBuilder stringBuilder = this.CreateRawCacheKey();
			stringBuilder.Append(startRowIndex.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(':');
			stringBuilder.Append(maximumRows.ToString(CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x000C5B60 File Offset: 0x000C3D60
		internal DbConnection CreateConnection(string connectionString)
		{
			DbProviderFactory dbProviderFactorySecure = this.GetDbProviderFactorySecure();
			DbConnection dbConnection = dbProviderFactorySecure.CreateConnection();
			dbConnection.ConnectionString = connectionString;
			return dbConnection;
		}

		// Token: 0x06003D69 RID: 15721 RVA: 0x000C5B84 File Offset: 0x000C3D84
		internal DbCommand CreateCommand(string commandText, DbConnection connection)
		{
			DbProviderFactory dbProviderFactorySecure = this.GetDbProviderFactorySecure();
			DbCommand dbCommand = dbProviderFactorySecure.CreateCommand();
			dbCommand.CommandText = commandText;
			dbCommand.Connection = connection;
			return dbCommand;
		}

		// Token: 0x06003D6A RID: 15722 RVA: 0x000C5BB0 File Offset: 0x000C3DB0
		internal DbDataAdapter CreateDataAdapter(DbCommand command)
		{
			DbProviderFactory dbProviderFactorySecure = this.GetDbProviderFactorySecure();
			DbDataAdapter dbDataAdapter = dbProviderFactorySecure.CreateDataAdapter();
			dbDataAdapter.SelectCommand = command;
			return dbDataAdapter;
		}

		/// <summary>Creates a data source view object that is associated with the data source control.</summary>
		/// <param name="viewName">The name of the data source view. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> that is associated with the <see cref="T:System.Web.UI.WebControls.SqlDataSource" />.</returns>
		// Token: 0x06003D6B RID: 15723 RVA: 0x000C5BD3 File Offset: 0x000C3DD3
		protected virtual SqlDataSourceView CreateDataSourceView(string viewName)
		{
			return new SqlDataSourceView(this, viewName, this.Context);
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x000C5BE2 File Offset: 0x000C3DE2
		internal string CreateMasterCacheKey()
		{
			return this.CreateRawCacheKey().ToString();
		}

		// Token: 0x06003D6D RID: 15725 RVA: 0x000C5BF0 File Offset: 0x000C3DF0
		internal DbParameter CreateParameter(string parameterName, object parameterValue)
		{
			DbProviderFactory dbProviderFactorySecure = this.GetDbProviderFactorySecure();
			DbParameter dbParameter = dbProviderFactorySecure.CreateParameter();
			dbParameter.ParameterName = parameterName;
			dbParameter.Value = parameterValue;
			return dbParameter;
		}

		// Token: 0x06003D6E RID: 15726 RVA: 0x000C5C1C File Offset: 0x000C3E1C
		private StringBuilder CreateRawCacheKey()
		{
			StringBuilder stringBuilder = new StringBuilder("u", 1024);
			stringBuilder.Append(base.GetType().GetHashCode().ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(this.CacheDuration.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(':');
			stringBuilder.Append(((int)this.CacheExpirationPolicy).ToString(CultureInfo.InvariantCulture));
			SqlDataSourceCache sqlDataSourceCache = this.Cache as SqlDataSourceCache;
			if (sqlDataSourceCache != null)
			{
				stringBuilder.Append(":");
				stringBuilder.Append(sqlDataSourceCache.SqlCacheDependency);
			}
			stringBuilder.Append(":");
			stringBuilder.Append(this.ConnectionString);
			stringBuilder.Append(":");
			stringBuilder.Append(this.SelectCommand);
			if (this.SelectParameters.Count > 0)
			{
				stringBuilder.Append("?");
				IDictionary values = this.SelectParameters.GetValues(this.Context, this);
				foreach (object obj in values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					stringBuilder.Append(dictionaryEntry.Key.ToString());
					if (dictionaryEntry.Value != null && dictionaryEntry.Value != DBNull.Value)
					{
						stringBuilder.Append("=");
						stringBuilder.Append(dictionaryEntry.Value.ToString());
					}
					else if (dictionaryEntry.Value == DBNull.Value)
					{
						stringBuilder.Append("(dbnull)");
					}
					else
					{
						stringBuilder.Append("(null)");
					}
					stringBuilder.Append("&");
				}
			}
			return stringBuilder;
		}

		/// <summary>Performs a delete operation using the <see cref="P:System.Web.UI.WebControls.SqlDataSource.DeleteCommand" /> SQL string and any parameters that are in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.DeleteParameters" /> collection.</summary>
		/// <returns>A value that represents the number of rows deleted from the underlying database.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. </exception>
		// Token: 0x06003D6F RID: 15727 RVA: 0x000C5DF0 File Offset: 0x000C3FF0
		public int Delete()
		{
			return this.GetView().Delete(null, null);
		}

		/// <summary>Returns the <see cref="T:System.Data.Common.DbProviderFactory" /> object that is associated with the ADO.NET provider that is identified by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.ProviderName" /> property.</summary>
		/// <returns>A <see cref="T:System.Data.Common.DbProviderFactory" /> that represents the identified ADO.NET provider; otherwise, and instance of the <see cref="N:System.Data.SqlClient" />, if no provider is set.</returns>
		// Token: 0x06003D70 RID: 15728 RVA: 0x000C5E00 File Offset: 0x000C4000
		protected virtual DbProviderFactory GetDbProviderFactory()
		{
			string providerName = this.ProviderName;
			if (string.IsNullOrEmpty(providerName))
			{
				return SqlClientFactory.Instance;
			}
			return DbProviderFactories.GetFactory(providerName);
		}

		// Token: 0x06003D71 RID: 15729 RVA: 0x000C5E28 File Offset: 0x000C4028
		private DbProviderFactory GetDbProviderFactorySecure()
		{
			if (this._providerFactory == null)
			{
				this._providerFactory = this.GetDbProviderFactory();
				if (!HttpRuntime.DisableProcessRequestInApplicationTrust && !HttpRuntime.ProcessRequestInApplicationTrust && !HttpRuntime.HasDbPermission(this._providerFactory))
				{
					throw new HttpException(SR.GetString("SqlDataSource_NoDbPermission", new object[]
					{
						this._providerFactory.GetType().Name,
						this.ID
					}));
				}
			}
			return this._providerFactory;
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x000C5E9C File Offset: 0x000C409C
		private SqlDataSourceView GetView()
		{
			if (this._view == null)
			{
				this._view = this.CreateDataSourceView("DefaultView");
				if (this._cachedSelectCommand != null)
				{
					this._view.SelectCommand = this._cachedSelectCommand;
				}
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._view).TrackViewState();
				}
			}
			return this._view;
		}

		/// <summary>Gets the named data source view that is associated with the data source control.</summary>
		/// <param name="viewName">The name of the view to retrieve. Because the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> supports only one view, <paramref name="viewName" /> is ignored. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.SqlDataSourceView" /> named "Table" that is associated with the <see cref="T:System.Web.UI.WebControls.SqlDataSource" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="viewName" /> is <see langword="null" /> or something other than Table. </exception>
		// Token: 0x06003D73 RID: 15731 RVA: 0x000C5EF4 File Offset: 0x000C40F4
		protected override DataSourceView GetView(string viewName)
		{
			if (viewName == null || (viewName.Length != 0 && !string.Equals(viewName, "DefaultView", StringComparison.OrdinalIgnoreCase)))
			{
				throw new ArgumentException(SR.GetString("DataSource_InvalidViewName", new object[] { this.ID, "DefaultView" }), "viewName");
			}
			return this.GetView();
		}

		/// <summary>Gets a collection of names representing the list of view objects that are associated with the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> that contains the names of the views associated with the <see cref="T:System.Web.UI.WebControls.SqlDataSource" />.</returns>
		// Token: 0x06003D74 RID: 15732 RVA: 0x000C5F4C File Offset: 0x000C414C
		protected override ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[] { "DefaultView" };
			}
			return this._viewNames;
		}

		/// <summary>Performs an insert operation using the <see cref="P:System.Web.UI.WebControls.SqlDataSource.InsertCommand" /> SQL string and any parameters that are in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.InsertParameters" /> collection.</summary>
		/// <returns>A value that represents the number of rows inserted into the underlying database.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. </exception>
		// Token: 0x06003D75 RID: 15733 RVA: 0x000C5F70 File Offset: 0x000C4170
		public int Insert()
		{
			return this.GetView().Insert(null);
		}

		// Token: 0x06003D76 RID: 15734 RVA: 0x000C5F80 File Offset: 0x000C4180
		internal void InvalidateCacheEntry()
		{
			string text = this.CreateMasterCacheKey();
			DataSourceCache cache = this.Cache;
			cache.Invalidate(text);
		}

		// Token: 0x06003D77 RID: 15735 RVA: 0x000C5FA2 File Offset: 0x000C41A2
		private void LoadCompleteEventHandler(object sender, EventArgs e)
		{
			this.SelectParameters.UpdateValues(this.Context, this);
			this.FilterParameters.UpdateValues(this.Context, this);
		}

		// Token: 0x06003D78 RID: 15736 RVA: 0x000C5FC8 File Offset: 0x000C41C8
		internal object LoadDataFromCache(int startRowIndex, int maximumRows)
		{
			string text = this.CreateCacheKey(startRowIndex, maximumRows);
			return this.Cache.LoadDataFromCache(text);
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x000C5FEC File Offset: 0x000C41EC
		internal int LoadTotalRowCountFromCache()
		{
			string text = this.CreateMasterCacheKey();
			object obj = this.Cache.LoadDataFromCache(text);
			if (obj is int)
			{
				return (int)obj;
			}
			return -1;
		}

		/// <summary>Loads the state of the properties in the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control that need to be persisted.</summary>
		/// <param name="savedState">An object that represents the state of the <see cref="T:System.Web.UI.WebControls.SqlDataSource" />.</param>
		// Token: 0x06003D7A RID: 15738 RVA: 0x000C6020 File Offset: 0x000C4220
		protected override void LoadViewState(object savedState)
		{
			Pair pair = (Pair)savedState;
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			base.LoadViewState(pair.First);
			if (pair.Second != null)
			{
				((IStateManager)this.GetView()).LoadViewState(pair.Second);
			}
		}

		/// <summary>Adds a <see cref="E:System.Web.UI.Page.LoadComplete" /> event handler to the <see cref="T:System.Web.UI.Page" /> control that contains the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003D7B RID: 15739 RVA: 0x000C6064 File Offset: 0x000C4264
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				this.Page.LoadComplete += this.LoadCompleteEventHandler;
			}
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x000C608C File Offset: 0x000C428C
		internal virtual void SaveDataToCache(int startRowIndex, int maximumRows, object data, CacheDependency dependency)
		{
			string text = this.CreateCacheKey(startRowIndex, maximumRows);
			string text2 = this.CreateMasterCacheKey();
			if (this.Cache.LoadDataFromCache(text2) == null)
			{
				this.Cache.SaveDataToCache(text2, -1, dependency);
			}
			CacheDependency cacheDependency = new CacheDependency(0, new string[0], new string[] { text2 });
			this.Cache.SaveDataToCache(text, data, cacheDependency);
		}

		/// <summary>Saves the current view state of the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control.</summary>
		/// <returns>An object that contains the saved state of the <see cref="T:System.Web.UI.WebControls.SqlDataSource" />.</returns>
		// Token: 0x06003D7D RID: 15741 RVA: 0x000C60F0 File Offset: 0x000C42F0
		protected override object SaveViewState()
		{
			Pair pair = new Pair();
			pair.First = base.SaveViewState();
			if (this._view != null)
			{
				pair.Second = ((IStateManager)this._view).SaveViewState();
			}
			if (pair.First == null && pair.Second == null)
			{
				return null;
			}
			return pair;
		}

		/// <summary>Retrieves data from the underlying database by using the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectCommand" /> SQL string and any parameters that are in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectParameters" /> collection.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object that is used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of data rows.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> object cannot establish a connection with the underlying data source. </exception>
		// Token: 0x06003D7E RID: 15742 RVA: 0x000C613B File Offset: 0x000C433B
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.GetView().Select(arguments);
		}

		/// <summary>Tracks view state changes to the <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> control so that the changes can be stored in the <see cref="T:System.Web.UI.StateBag" /> object for the control.</summary>
		// Token: 0x06003D7F RID: 15743 RVA: 0x000C6149 File Offset: 0x000C4349
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._view != null)
			{
				((IStateManager)this._view).TrackViewState();
			}
		}

		/// <summary>Performs an update operation using the <see cref="P:System.Web.UI.WebControls.SqlDataSource.UpdateCommand" /> SQL string and any parameters that are in the <see cref="P:System.Web.UI.WebControls.SqlDataSource.UpdateParameters" /> collection.</summary>
		/// <returns>A value that represents the number of rows updated in the underlying database.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.SqlDataSource" /> cannot establish a connection with the underlying data source. </exception>
		// Token: 0x06003D80 RID: 15744 RVA: 0x000C6164 File Offset: 0x000C4364
		public int Update()
		{
			return this.GetView().Update(null, null, null);
		}

		// Token: 0x040023B2 RID: 9138
		private const string DefaultProviderName = "System.Data.SqlClient";

		// Token: 0x040023B3 RID: 9139
		private const string DefaultViewName = "DefaultView";

		// Token: 0x040023B4 RID: 9140
		private DataSourceCache _cache;

		// Token: 0x040023B5 RID: 9141
		private string _cachedSelectCommand;

		// Token: 0x040023B6 RID: 9142
		private string _connectionString;

		// Token: 0x040023B7 RID: 9143
		private SqlDataSourceMode _dataSourceMode = SqlDataSourceMode.DataSet;

		// Token: 0x040023B8 RID: 9144
		private string _providerName;

		// Token: 0x040023B9 RID: 9145
		private DbProviderFactory _providerFactory;

		// Token: 0x040023BA RID: 9146
		private SqlDataSourceView _view;

		// Token: 0x040023BB RID: 9147
		private ICollection _viewNames;
	}
}
