using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Text;
using System.Web.Caching;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a business object that provides data to data-bound controls in multitier Web application architectures.</summary>
	// Token: 0x02000484 RID: 1156
	[DefaultEvent("Selecting")]
	[DefaultProperty("TypeName")]
	[Designer("System.Web.UI.Design.WebControls.ObjectDataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[ToolboxBitmap(typeof(ObjectDataSource))]
	[WebSysDescription("ObjectDataSource_Description")]
	[WebSysDisplayName("ObjectDataSource_DisplayName")]
	public class ObjectDataSource : DataSourceControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> class.</summary>
		// Token: 0x06003935 RID: 14645 RVA: 0x000BA123 File Offset: 0x000B8323
		public ObjectDataSource()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> class with the specified type name and data retrieval method name.</summary>
		/// <param name="typeName">The name of the class that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> works with. </param>
		/// <param name="selectMethod">The name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> invokes to retrieve data. </param>
		// Token: 0x06003936 RID: 14646 RVA: 0x000BA12B File Offset: 0x000B832B
		public ObjectDataSource(string typeName, string selectMethod)
		{
			this.TypeName = typeName;
			this.SelectMethod = selectMethod;
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06003937 RID: 14647 RVA: 0x000BA141 File Offset: 0x000B8341
		internal SqlDataSourceCache Cache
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

		/// <summary>Gets or sets the length of time, in seconds, that the data source control caches data that is retrieved by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> property.</summary>
		/// <returns>The number of seconds that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> caches the results of a <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> property invocation. The default is 0. The value cannot be negative.</returns>
		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x06003938 RID: 14648 RVA: 0x000BA15C File Offset: 0x000B835C
		// (set) Token: 0x06003939 RID: 14649 RVA: 0x000BA169 File Offset: 0x000B8369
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
		/// <returns>One of the <see cref="T:System.Web.UI.DataSourceCacheExpiry" /> values. The default is <see cref="F:System.Web.UI.DataSourceCacheExpiry.Absolute" />.</returns>
		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x0600393A RID: 14650 RVA: 0x000BA177 File Offset: 0x000B8377
		// (set) Token: 0x0600393B RID: 14651 RVA: 0x000BA184 File Offset: 0x000B8384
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

		/// <summary>Gets or sets a user-defined key dependency that is linked to all data cache objects that are created by the data source control.</summary>
		/// <returns>A key that identifies all cache objects created by the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" />.</returns>
		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x0600393C RID: 14652 RVA: 0x000BA192 File Offset: 0x000B8392
		// (set) Token: 0x0600393D RID: 14653 RVA: 0x000BA19F File Offset: 0x000B839F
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

		/// <summary>Gets or sets a value that determines whether or not just the new values are passed to the <see langword="Update" /> method or both the old and new values are passed to the <see langword="Update" /> method.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.ConflictOptions" /> values. The default is <see cref="F:System.Web.UI.ConflictOptions.OverwriteChanges" />.</returns>
		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x0600393E RID: 14654 RVA: 0x000BA1AD File Offset: 0x000B83AD
		// (set) Token: 0x0600393F RID: 14655 RVA: 0x000BA1BA File Offset: 0x000B83BA
		[DefaultValue(ConflictOptions.OverwriteChanges)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ConflictDetection")]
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

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.Parameter" /> values that are passed to an update, insert, or delete operation are automatically converted from <see langword="null" /> to the <see cref="F:System.DBNull.Value" /> value by the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control.</summary>
		/// <returns>
		///     <see langword="true" />, if any <see langword="null" /> values in <see cref="T:System.Web.UI.WebControls.Parameter" /> objects passed to the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control are automatically converted to <see cref="F:System.DBNull.Value" /> values; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06003940 RID: 14656 RVA: 0x000BA1C8 File Offset: 0x000B83C8
		// (set) Token: 0x06003941 RID: 14657 RVA: 0x000BA1D5 File Offset: 0x000B83D5
		[DefaultValue(false)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ConvertNullToDBNull")]
		public bool ConvertNullToDBNull
		{
			get
			{
				return this.GetView().ConvertNullToDBNull;
			}
			set
			{
				this.GetView().ConvertNullToDBNull = value;
			}
		}

		/// <summary>Gets or sets the name of a class that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control uses for a parameter in an update, insert, or delete data operation, instead of passing individual values from the data-bound control.</summary>
		/// <returns>A partially or fully qualified class name that identifies the type of the object that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> can use as a parameter for an <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Insert" />, <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Update" />, or a <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Delete" /> operation. The default is an empty string ("").</returns>
		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06003942 RID: 14658 RVA: 0x000BA1E3 File Offset: 0x000B83E3
		// (set) Token: 0x06003943 RID: 14659 RVA: 0x000BA1F0 File Offset: 0x000B83F0
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_DataObjectTypeName")]
		public string DataObjectTypeName
		{
			get
			{
				return this.GetView().DataObjectTypeName;
			}
			set
			{
				this.GetView().DataObjectTypeName = value;
			}
		}

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control invokes to delete data.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> uses to delete data. The default is an empty string ("").</returns>
		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06003944 RID: 14660 RVA: 0x000BA1FE File Offset: 0x000B83FE
		// (set) Token: 0x06003945 RID: 14661 RVA: 0x000BA20B File Offset: 0x000B840B
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_DeleteMethod")]
		public string DeleteMethod
		{
			get
			{
				return this.GetView().DeleteMethod;
			}
			set
			{
				this.GetView().DeleteMethod = value;
			}
		}

		/// <summary>Gets the parameters collection that contains the parameters that are used by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.DeleteMethod" /> method.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.DeleteMethod" /> method.</returns>
		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06003946 RID: 14662 RVA: 0x000BA219 File Offset: 0x000B8419
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_DeleteParameters")]
		public ParameterCollection DeleteParameters
		{
			get
			{
				return this.GetView().DeleteParameters;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control has data caching enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if data caching is enabled for the data source control; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ObjectDataSource.EnableCaching" /> property is set to <see langword="true" /> when the method specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> property returns a <see cref="T:System.Data.Common.DbDataReader" />.</exception>
		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06003947 RID: 14663 RVA: 0x000BA226 File Offset: 0x000B8426
		// (set) Token: 0x06003948 RID: 14664 RVA: 0x000BA233 File Offset: 0x000B8433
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

		/// <summary>Gets or sets a value that indicates whether the data source control supports paging through the set of data that it retrieves.</summary>
		/// <returns>
		///     <see langword="true" /> if the data source control supports paging through the data it retrieves; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06003949 RID: 14665 RVA: 0x000BA241 File Offset: 0x000B8441
		// (set) Token: 0x0600394A RID: 14666 RVA: 0x000BA24E File Offset: 0x000B844E
		[DefaultValue(false)]
		[WebCategory("Paging")]
		[WebSysDescription("ObjectDataSource_EnablePaging")]
		public bool EnablePaging
		{
			get
			{
				return this.GetView().EnablePaging;
			}
			set
			{
				this.GetView().EnablePaging = value;
			}
		}

		/// <summary>Gets or sets a filtering expression that is applied when the method that is specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> property is called.</summary>
		/// <returns>A string that represents a filtering expression that is applied when data is retrieved by using the method or function identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> property.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.ObjectDataSource.FilterExpression" /> property was set and the <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Select" /> method does not return a <see cref="T:System.Data.DataSet" /> or <see cref="T:System.Data.DataTable" />. </exception>
		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x0600394B RID: 14667 RVA: 0x000BA25C File Offset: 0x000B845C
		// (set) Token: 0x0600394C RID: 14668 RVA: 0x000BA269 File Offset: 0x000B8469
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_FilterExpression")]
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

		/// <summary>Gets a collection of parameters that are associated with any parameter placeholders in the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.FilterExpression" /> string.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains a set of parameters associated with any parameter placeholders found in the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.FilterExpression" /> property.</returns>
		/// <exception cref="T:System.NotSupportedException">You set the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.FilterExpression" /> property and the <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Select" /> method does not return a <see cref="T:System.Data.DataSet" /> or <see cref="T:System.Data.DataTable" />. </exception>
		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x0600394D RID: 14669 RVA: 0x000BA277 File Offset: 0x000B8477
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_FilterParameters")]
		public ParameterCollection FilterParameters
		{
			get
			{
				return this.GetView().FilterParameters;
			}
		}

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control invokes to insert data.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> uses to insert data. The default is an empty string ("").</returns>
		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x0600394E RID: 14670 RVA: 0x000BA284 File Offset: 0x000B8484
		// (set) Token: 0x0600394F RID: 14671 RVA: 0x000BA291 File Offset: 0x000B8491
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_InsertMethod")]
		public string InsertMethod
		{
			get
			{
				return this.GetView().InsertMethod;
			}
			set
			{
				this.GetView().InsertMethod = value;
			}
		}

		/// <summary>Gets the parameters collection that contains the parameters that are used by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.InsertMethod" /> property.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the method identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.InsertMethod" /> property.</returns>
		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06003950 RID: 14672 RVA: 0x000BA29F File Offset: 0x000B849F
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_InsertParameters")]
		public ParameterCollection InsertParameters
		{
			get
			{
				return this.GetView().InsertParameters;
			}
		}

		/// <summary>Gets or sets the name of the business object data retrieval method parameter that is used to indicate the number of records to retrieve for data source paging support.</summary>
		/// <returns>The name of the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> parameter that is used to indicate the number of records to retrieve. The default is "maximumRows".</returns>
		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06003951 RID: 14673 RVA: 0x000BA2AC File Offset: 0x000B84AC
		// (set) Token: 0x06003952 RID: 14674 RVA: 0x000BA2B9 File Offset: 0x000B84B9
		[DefaultValue("maximumRows")]
		[WebCategory("Paging")]
		[WebSysDescription("ObjectDataSource_MaximumRowsParameterName")]
		public string MaximumRowsParameterName
		{
			get
			{
				return this.GetView().MaximumRowsParameterName;
			}
			set
			{
				this.GetView().MaximumRowsParameterName = value;
			}
		}

		/// <summary>Gets or sets a format string to apply to the names of the parameters for original values that are passed to the <see langword="Delete" /> or <see langword="Update" /> methods.</summary>
		/// <returns>A string that represents a format string applied to the names of any <paramref name="oldValues" /> or key parameters passed to the <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Delete" /> or <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Update" /> methods. The default is "{0}", which means the parameter name is the field name.</returns>
		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06003953 RID: 14675 RVA: 0x000BA2C7 File Offset: 0x000B84C7
		// (set) Token: 0x06003954 RID: 14676 RVA: 0x000BA2D4 File Offset: 0x000B84D4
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

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control invokes to retrieve a row count.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> uses to retrieve a row count. The method must return an integer (<see cref="T:System.Int32" />). The default is an empty string ("").</returns>
		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06003955 RID: 14677 RVA: 0x000BA2E2 File Offset: 0x000B84E2
		// (set) Token: 0x06003956 RID: 14678 RVA: 0x000BA2EF File Offset: 0x000B84EF
		[DefaultValue("")]
		[WebCategory("Paging")]
		[WebSysDescription("ObjectDataSource_SelectCountMethod")]
		public string SelectCountMethod
		{
			get
			{
				return this.GetView().SelectCountMethod;
			}
			set
			{
				this.GetView().SelectCountMethod = value;
			}
		}

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control invokes to retrieve data.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> uses to retrieve data. The default is an empty string ("").</returns>
		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06003957 RID: 14679 RVA: 0x000BA2FD File Offset: 0x000B84FD
		// (set) Token: 0x06003958 RID: 14680 RVA: 0x000BA30A File Offset: 0x000B850A
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_SelectMethod")]
		public string SelectMethod
		{
			get
			{
				return this.GetView().SelectMethod;
			}
			set
			{
				this.GetView().SelectMethod = value;
			}
		}

		/// <summary>Gets a collection of parameters that are used by the method specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> property.</summary>
		/// <returns>A collection of parameters that are used by the method specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> property.</returns>
		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06003959 RID: 14681 RVA: 0x000BA318 File Offset: 0x000B8518
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_SelectParameters")]
		public ParameterCollection SelectParameters
		{
			get
			{
				return this.GetView().SelectParameters;
			}
		}

		/// <summary>Gets or sets the name of the business object that the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> parameter used to specify a sort expression for data source sorting support.</summary>
		/// <returns>The name of the method parameter used to indicate the parameter which is used to sort the data. The default is an empty string.</returns>
		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x0600395A RID: 14682 RVA: 0x000BA325 File Offset: 0x000B8525
		// (set) Token: 0x0600395B RID: 14683 RVA: 0x000BA332 File Offset: 0x000B8532
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_SortParameterName")]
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

		/// <summary>Gets or sets a semicolon-delimited string that indicates which databases and tables to use for the Microsoft SQL Server cache dependency.</summary>
		/// <returns>A string that indicates which databases and tables to use for the SQL Server cache dependency.</returns>
		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x0600395C RID: 14684 RVA: 0x000BA340 File Offset: 0x000B8540
		// (set) Token: 0x0600395D RID: 14685 RVA: 0x000BA34D File Offset: 0x000B854D
		[DefaultValue("")]
		[WebCategory("Cache")]
		[WebSysDescription("SqlDataSourceCache_SqlCacheDependency")]
		public virtual string SqlCacheDependency
		{
			get
			{
				return this.Cache.SqlCacheDependency;
			}
			set
			{
				this.Cache.SqlCacheDependency = value;
			}
		}

		/// <summary>Gets or sets the name of the data retrieval method parameter that is used to indicate the value of the identifier of the first record to retrieve for data source paging support.</summary>
		/// <returns>The name of the business object method parameter used to indicate the first record to retrieve. The parameter must return an integer value. The default is "startRowIndex".</returns>
		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x0600395E RID: 14686 RVA: 0x000BA35B File Offset: 0x000B855B
		// (set) Token: 0x0600395F RID: 14687 RVA: 0x000BA368 File Offset: 0x000B8568
		[DefaultValue("startRowIndex")]
		[WebCategory("Paging")]
		[WebSysDescription("ObjectDataSource_StartRowIndexParameterName")]
		public string StartRowIndexParameterName
		{
			get
			{
				return this.GetView().StartRowIndexParameterName;
			}
			set
			{
				this.GetView().StartRowIndexParameterName = value;
			}
		}

		/// <summary>Gets or sets the name of the class that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> object represents.</summary>
		/// <returns>A partially or fully qualified class name that identifies the type of the object that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> represents. The default is an empty string ("").</returns>
		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06003960 RID: 14688 RVA: 0x000BA376 File Offset: 0x000B8576
		// (set) Token: 0x06003961 RID: 14689 RVA: 0x000BA383 File Offset: 0x000B8583
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_TypeName")]
		public string TypeName
		{
			get
			{
				return this.GetView().TypeName;
			}
			set
			{
				this.GetView().TypeName = value;
			}
		}

		/// <summary>Gets or sets the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control invokes to update data.</summary>
		/// <returns>A string that represents the name of the method or function that the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> uses to update data. The default is an empty string.</returns>
		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06003962 RID: 14690 RVA: 0x000BA391 File Offset: 0x000B8591
		// (set) Token: 0x06003963 RID: 14691 RVA: 0x000BA39E File Offset: 0x000B859E
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_UpdateMethod")]
		public string UpdateMethod
		{
			get
			{
				return this.GetView().UpdateMethod;
			}
			set
			{
				this.GetView().UpdateMethod = value;
			}
		}

		/// <summary>Gets the parameters collection that contains the parameters that are used by the method that is specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.UpdateMethod" /> property.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> that contains the parameters used by the method that is specified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.UpdateMethod" /> property.</returns>
		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06003964 RID: 14692 RVA: 0x000BA3AC File Offset: 0x000B85AC
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_UpdateParameters")]
		public ParameterCollection UpdateParameters
		{
			get
			{
				return this.GetView().UpdateParameters;
			}
		}

		/// <summary>Gets a or sets a value that indicates what culture information is used when converting string values to actual property types in order to construct an object of the type indicated by <see cref="P:System.Web.UI.WebControls.ObjectDataSource.DataObjectTypeName" />.</summary>
		/// <returns>The culture information. The default value is <see cref="F:System.Web.UI.WebControls.ParsingCulture.Invariant" />.</returns>
		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06003965 RID: 14693 RVA: 0x000BA3B9 File Offset: 0x000B85B9
		// (set) Token: 0x06003966 RID: 14694 RVA: 0x000BA3C6 File Offset: 0x000B85C6
		[DefaultValue(ParsingCulture.Invariant)]
		[WebCategory("Behavior")]
		[WebSysDescription("ObjectDataSource_ParsingCulture")]
		public ParsingCulture ParsingCulture
		{
			get
			{
				return this.GetView().ParsingCulture;
			}
			set
			{
				this.GetView().ParsingCulture = value;
			}
		}

		/// <summary>Occurs when a <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Delete" /> operation has completed.</summary>
		// Token: 0x140000C1 RID: 193
		// (add) Token: 0x06003967 RID: 14695 RVA: 0x000BA3D4 File Offset: 0x000B85D4
		// (remove) Token: 0x06003968 RID: 14696 RVA: 0x000BA3E2 File Offset: 0x000B85E2
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Deleted")]
		public event ObjectDataSourceStatusEventHandler Deleted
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

		/// <summary>Occurs before a <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Delete" /> operation.</summary>
		// Token: 0x140000C2 RID: 194
		// (add) Token: 0x06003969 RID: 14697 RVA: 0x000BA3F0 File Offset: 0x000B85F0
		// (remove) Token: 0x0600396A RID: 14698 RVA: 0x000BA3FE File Offset: 0x000B85FE
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Deleting")]
		public event ObjectDataSourceMethodEventHandler Deleting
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
		// Token: 0x140000C3 RID: 195
		// (add) Token: 0x0600396B RID: 14699 RVA: 0x000BA40C File Offset: 0x000B860C
		// (remove) Token: 0x0600396C RID: 14700 RVA: 0x000BA41A File Offset: 0x000B861A
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Filtering")]
		public event ObjectDataSourceFilteringEventHandler Filtering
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

		/// <summary>Occurs when an <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Insert" /> operation has completed.</summary>
		// Token: 0x140000C4 RID: 196
		// (add) Token: 0x0600396D RID: 14701 RVA: 0x000BA428 File Offset: 0x000B8628
		// (remove) Token: 0x0600396E RID: 14702 RVA: 0x000BA436 File Offset: 0x000B8636
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Inserted")]
		public event ObjectDataSourceStatusEventHandler Inserted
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

		/// <summary>Occurs before an <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Insert" /> operation.</summary>
		// Token: 0x140000C5 RID: 197
		// (add) Token: 0x0600396F RID: 14703 RVA: 0x000BA444 File Offset: 0x000B8644
		// (remove) Token: 0x06003970 RID: 14704 RVA: 0x000BA452 File Offset: 0x000B8652
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Inserting")]
		public event ObjectDataSourceMethodEventHandler Inserting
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

		/// <summary>Occurs after the object that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.TypeName" /> property is created.</summary>
		// Token: 0x140000C6 RID: 198
		// (add) Token: 0x06003971 RID: 14705 RVA: 0x000BA460 File Offset: 0x000B8660
		// (remove) Token: 0x06003972 RID: 14706 RVA: 0x000BA46E File Offset: 0x000B866E
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ObjectCreated")]
		public event ObjectDataSourceObjectEventHandler ObjectCreated
		{
			add
			{
				this.GetView().ObjectCreated += value;
			}
			remove
			{
				this.GetView().ObjectCreated -= value;
			}
		}

		/// <summary>Occurs before the object that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.TypeName" /> property is created.</summary>
		// Token: 0x140000C7 RID: 199
		// (add) Token: 0x06003973 RID: 14707 RVA: 0x000BA47C File Offset: 0x000B867C
		// (remove) Token: 0x06003974 RID: 14708 RVA: 0x000BA48A File Offset: 0x000B868A
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ObjectCreating")]
		public event ObjectDataSourceObjectEventHandler ObjectCreating
		{
			add
			{
				this.GetView().ObjectCreating += value;
			}
			remove
			{
				this.GetView().ObjectCreating -= value;
			}
		}

		/// <summary>Occurs before the object that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.TypeName" /> property is discarded.</summary>
		// Token: 0x140000C8 RID: 200
		// (add) Token: 0x06003975 RID: 14709 RVA: 0x000BA498 File Offset: 0x000B8698
		// (remove) Token: 0x06003976 RID: 14710 RVA: 0x000BA4A6 File Offset: 0x000B86A6
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_ObjectDisposing")]
		public event ObjectDataSourceDisposingEventHandler ObjectDisposing
		{
			add
			{
				this.GetView().ObjectDisposing += value;
			}
			remove
			{
				this.GetView().ObjectDisposing -= value;
			}
		}

		/// <summary>Occurs when a <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Select" /> operation has completed.</summary>
		// Token: 0x140000C9 RID: 201
		// (add) Token: 0x06003977 RID: 14711 RVA: 0x000BA4B4 File Offset: 0x000B86B4
		// (remove) Token: 0x06003978 RID: 14712 RVA: 0x000BA4C2 File Offset: 0x000B86C2
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_Selected")]
		public event ObjectDataSourceStatusEventHandler Selected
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

		/// <summary>Occurs before a <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Select" /> operation.</summary>
		// Token: 0x140000CA RID: 202
		// (add) Token: 0x06003979 RID: 14713 RVA: 0x000BA4D0 File Offset: 0x000B86D0
		// (remove) Token: 0x0600397A RID: 14714 RVA: 0x000BA4DE File Offset: 0x000B86DE
		[WebCategory("Data")]
		[WebSysDescription("ObjectDataSource_Selecting")]
		public event ObjectDataSourceSelectingEventHandler Selecting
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

		/// <summary>Occurs when an <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Update" /> operation has completed.</summary>
		// Token: 0x140000CB RID: 203
		// (add) Token: 0x0600397B RID: 14715 RVA: 0x000BA4EC File Offset: 0x000B86EC
		// (remove) Token: 0x0600397C RID: 14716 RVA: 0x000BA4FA File Offset: 0x000B86FA
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Updated")]
		public event ObjectDataSourceStatusEventHandler Updated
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

		/// <summary>Occurs before an <see cref="M:System.Web.UI.WebControls.ObjectDataSource.Update" /> operation.</summary>
		// Token: 0x140000CC RID: 204
		// (add) Token: 0x0600397D RID: 14717 RVA: 0x000BA508 File Offset: 0x000B8708
		// (remove) Token: 0x0600397E RID: 14718 RVA: 0x000BA516 File Offset: 0x000B8716
		[WebCategory("Data")]
		[WebSysDescription("DataSource_Updating")]
		public event ObjectDataSourceMethodEventHandler Updating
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

		// Token: 0x0600397F RID: 14719 RVA: 0x000BA524 File Offset: 0x000B8724
		internal string CreateCacheKey(int startRowIndex, int maximumRows)
		{
			StringBuilder stringBuilder = this.CreateRawCacheKey();
			stringBuilder.Append(':');
			stringBuilder.Append(startRowIndex.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(':');
			stringBuilder.Append(maximumRows.ToString(CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x000BA576 File Offset: 0x000B8776
		internal string CreateMasterCacheKey()
		{
			return this.CreateRawCacheKey().ToString();
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x000BA584 File Offset: 0x000B8784
		private StringBuilder CreateRawCacheKey()
		{
			StringBuilder stringBuilder = new StringBuilder("u", 1024);
			stringBuilder.Append(base.GetType().GetHashCode().ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(":");
			stringBuilder.Append(this.CacheDuration.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(':');
			stringBuilder.Append(((int)this.CacheExpirationPolicy).ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(":");
			stringBuilder.Append(this.SqlCacheDependency);
			stringBuilder.Append(":");
			stringBuilder.Append(this.TypeName);
			stringBuilder.Append(":");
			stringBuilder.Append(this.SelectMethod);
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

		/// <summary>Performs a delete operation by calling the method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.DeleteMethod" /> property with any parameters that are in the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.DeleteParameters" /> collection.</summary>
		/// <returns>A value that represents the number of rows deleted from the underlying data storage, if the <see cref="P:System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs.AffectedRows" /> property of the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs" /> is set in the <see cref="E:System.Web.UI.WebControls.ObjectDataSource.Deleted" /> event; otherwise, -1.</returns>
		// Token: 0x06003982 RID: 14722 RVA: 0x000BA750 File Offset: 0x000B8950
		public int Delete()
		{
			return this.GetView().Delete(null, null);
		}

		// Token: 0x06003983 RID: 14723 RVA: 0x000BA75F File Offset: 0x000B895F
		private ObjectDataSourceView GetView()
		{
			if (this._view == null)
			{
				this._view = new ObjectDataSourceView(this, "DefaultView", this.Context);
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._view).TrackViewState();
				}
			}
			return this._view;
		}

		/// <summary>Retrieves the named data source view that is associated with the data source control.</summary>
		/// <param name="viewName">The name of the view to retrieve. Because the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> supports only one view, <paramref name="viewName" /> is ignored. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.ObjectDataSourceView" /> named <see langword="DefaultView" /> that is associated with the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" />.</returns>
		/// <exception cref="T:System.ArgumentException">The specified <paramref name="viewName" /> is <see langword="null" /> or something other than <see langword="DefaultView" />. </exception>
		// Token: 0x06003984 RID: 14724 RVA: 0x000BA79C File Offset: 0x000B899C
		protected override DataSourceView GetView(string viewName)
		{
			if (viewName == null || (viewName.Length != 0 && !string.Equals(viewName, "DefaultView", StringComparison.OrdinalIgnoreCase)))
			{
				throw new ArgumentException(SR.GetString("DataSource_InvalidViewName", new object[] { this.ID, "DefaultView" }), "viewName");
			}
			return this.GetView();
		}

		/// <summary>Retrieves a collection of names representing the list of view objects that are associated with the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> that contains the names of the views associated with the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" />.</returns>
		// Token: 0x06003985 RID: 14725 RVA: 0x000BA7F4 File Offset: 0x000B89F4
		protected override ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[] { "DefaultView" };
			}
			return this._viewNames;
		}

		/// <summary>Performs an insert operation by calling the method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.InsertMethod" /> property and any parameters in the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.InsertParameters" /> collection.</summary>
		/// <returns>A value that represents the number of rows inserted into the underlying data storage.</returns>
		// Token: 0x06003986 RID: 14726 RVA: 0x000BA818 File Offset: 0x000B8A18
		public int Insert()
		{
			return this.GetView().Insert(null);
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x000BA828 File Offset: 0x000B8A28
		internal void InvalidateCacheEntry()
		{
			string text = this.CreateMasterCacheKey();
			this.Cache.Invalidate(text);
		}

		// Token: 0x06003988 RID: 14728 RVA: 0x000BA848 File Offset: 0x000B8A48
		private void LoadCompleteEventHandler(object sender, EventArgs e)
		{
			this.SelectParameters.UpdateValues(this.Context, this);
			this.FilterParameters.UpdateValues(this.Context, this);
		}

		// Token: 0x06003989 RID: 14729 RVA: 0x000BA870 File Offset: 0x000B8A70
		internal object LoadDataFromCache(int startRowIndex, int maximumRows)
		{
			string text = this.CreateCacheKey(startRowIndex, maximumRows);
			return this.Cache.LoadDataFromCache(text);
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x000BA894 File Offset: 0x000B8A94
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

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control. </summary>
		/// <param name="savedState">An object that contains the saved view state values for the control. </param>
		// Token: 0x0600398B RID: 14731 RVA: 0x000BA8C8 File Offset: 0x000B8AC8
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

		/// <summary>Adds a <see cref="E:System.Web.UI.Page.LoadComplete" /> event handler to the page that contains the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		// Token: 0x0600398C RID: 14732 RVA: 0x000BA90C File Offset: 0x000B8B0C
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				this.Page.LoadComplete += this.LoadCompleteEventHandler;
			}
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x000BA934 File Offset: 0x000B8B34
		internal void SaveDataToCache(int startRowIndex, int maximumRows, object data)
		{
			string text = this.CreateCacheKey(startRowIndex, maximumRows);
			string text2 = this.CreateMasterCacheKey();
			if (this.Cache.LoadDataFromCache(text2) == null)
			{
				this.Cache.SaveDataToCache(text2, -1);
			}
			CacheDependency cacheDependency = new CacheDependency(0, new string[0], new string[] { text2 });
			this.Cache.SaveDataToCache(text, data, cacheDependency);
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x000BA998 File Offset: 0x000B8B98
		internal void SaveTotalRowCountToCache(int totalRowCount)
		{
			string text = this.CreateMasterCacheKey();
			this.Cache.SaveDataToCache(text, totalRowCount);
		}

		/// <summary>Saves the state of the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control.</summary>
		/// <returns>Returns the server control's current view state; otherwise, returns <see langword="null" />, if there is no view state associated with the control.</returns>
		// Token: 0x0600398F RID: 14735 RVA: 0x000BA9C0 File Offset: 0x000B8BC0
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

		/// <summary>Retrieves data from the underlying data storage by calling the method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectMethod" /> property with the parameters in the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.SelectParameters" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of data rows.</returns>
		// Token: 0x06003990 RID: 14736 RVA: 0x000BAA0B File Offset: 0x000B8C0B
		public IEnumerable Select()
		{
			return this.GetView().Select(DataSourceSelectArguments.Empty);
		}

		/// <summary>Tracks view-state changes to the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control so that they can be stored in the <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		// Token: 0x06003991 RID: 14737 RVA: 0x000BAA1D File Offset: 0x000B8C1D
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._view != null)
			{
				((IStateManager)this._view).TrackViewState();
			}
		}

		/// <summary>Performs an update operation by calling the method that is identified by the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.UpdateMethod" /> property and any parameters that are in the <see cref="P:System.Web.UI.WebControls.ObjectDataSource.UpdateParameters" /> collection.</summary>
		/// <returns>A value that represents the number of rows updated in the underlying data storage.</returns>
		// Token: 0x06003992 RID: 14738 RVA: 0x000BAA38 File Offset: 0x000B8C38
		public int Update()
		{
			return this.GetView().Update(null, null, null);
		}

		// Token: 0x040022B1 RID: 8881
		private const string DefaultViewName = "DefaultView";

		// Token: 0x040022B2 RID: 8882
		private SqlDataSourceCache _cache;

		// Token: 0x040022B3 RID: 8883
		private ObjectDataSourceView _view;

		// Token: 0x040022B4 RID: 8884
		private ICollection _viewNames;
	}
}
