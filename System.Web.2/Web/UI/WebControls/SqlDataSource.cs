using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.Caching;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004B3 RID: 1203
	[ToolboxBitmap(typeof(SqlDataSource))]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[DefaultEvent("Selecting")]
	[WebSysDescription("SqlDataSource_Description")]
	[WebSysDisplayName("SqlDataSource_DisplayName")]
	[DefaultProperty("SelectQuery")]
	[Designer("System.Web.UI.Design.WebControls.SqlDataSourceDesigner, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SqlDataSource : DataSourceControl
	{
		// Token: 0x0600385B RID: 14427 RVA: 0x000F0244 File Offset: 0x000EF244
		public SqlDataSource()
		{
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x000F0253 File Offset: 0x000EF253
		public SqlDataSource(string connectionString, string selectCommand)
		{
			this._connectionString = connectionString;
			this._cachedSelectCommand = selectCommand;
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x000F0270 File Offset: 0x000EF270
		public SqlDataSource(string providerName, string connectionString, string selectCommand)
			: this(connectionString, selectCommand)
		{
			this._providerName = providerName;
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x0600385E RID: 14430 RVA: 0x000F0281 File Offset: 0x000EF281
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

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x0600385F RID: 14431 RVA: 0x000F029C File Offset: 0x000EF29C
		// (set) Token: 0x06003860 RID: 14432 RVA: 0x000F02A9 File Offset: 0x000EF2A9
		[WebSysDescription("DataSourceCache_Duration")]
		[DefaultValue(0)]
		[TypeConverter(typeof(DataSourceCacheDurationConverter))]
		[WebCategory("Cache")]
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

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06003861 RID: 14433 RVA: 0x000F02B7 File Offset: 0x000EF2B7
		// (set) Token: 0x06003862 RID: 14434 RVA: 0x000F02C4 File Offset: 0x000EF2C4
		[WebSysDescription("DataSourceCache_ExpirationPolicy")]
		[DefaultValue(DataSourceCacheExpiry.Absolute)]
		[WebCategory("Cache")]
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

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06003863 RID: 14435 RVA: 0x000F02D2 File Offset: 0x000EF2D2
		// (set) Token: 0x06003864 RID: 14436 RVA: 0x000F02DF File Offset: 0x000EF2DF
		[WebSysDescription("DataSourceCache_KeyDependency")]
		[WebCategory("Cache")]
		[DefaultValue("")]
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

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06003865 RID: 14437 RVA: 0x000F02ED File Offset: 0x000EF2ED
		// (set) Token: 0x06003866 RID: 14438 RVA: 0x000F02FA File Offset: 0x000EF2FA
		[WebSysDescription("SqlDataSource_CancelSelectOnNullParameter")]
		[WebCategory("Data")]
		[DefaultValue(true)]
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

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06003867 RID: 14439 RVA: 0x000F0308 File Offset: 0x000EF308
		// (set) Token: 0x06003868 RID: 14440 RVA: 0x000F0315 File Offset: 0x000EF315
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_ConflictDetection")]
		[DefaultValue(ConflictOptions.OverwriteChanges)]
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

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06003869 RID: 14441 RVA: 0x000F0323 File Offset: 0x000EF323
		// (set) Token: 0x0600386A RID: 14442 RVA: 0x000F0339 File Offset: 0x000EF339
		[WebSysDescription("SqlDataSource_ConnectionString")]
		[WebCategory("Data")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.WebControls.SqlDataSourceConnectionStringEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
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

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x0600386B RID: 14443 RVA: 0x000F035B File Offset: 0x000EF35B
		// (set) Token: 0x0600386C RID: 14444 RVA: 0x000F0364 File Offset: 0x000EF364
		[DefaultValue(SqlDataSourceMode.DataSet)]
		[WebSysDescription("SqlDataSource_DataSourceMode")]
		[WebCategory("Behavior")]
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

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x0600386D RID: 14445 RVA: 0x000F03B5 File Offset: 0x000EF3B5
		// (set) Token: 0x0600386E RID: 14446 RVA: 0x000F03C2 File Offset: 0x000EF3C2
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

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x0600386F RID: 14447 RVA: 0x000F03D0 File Offset: 0x000EF3D0
		// (set) Token: 0x06003870 RID: 14448 RVA: 0x000F03DD File Offset: 0x000EF3DD
		[WebSysDescription("SqlDataSource_DeleteCommandType")]
		[DefaultValue(SqlDataSourceCommandType.Text)]
		[WebCategory("Data")]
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

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06003871 RID: 14449 RVA: 0x000F03EB File Offset: 0x000EF3EB
		[DefaultValue(null)]
		[WebSysDescription("SqlDataSource_DeleteParameters")]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		public ParameterCollection DeleteParameters
		{
			get
			{
				return this.GetView().DeleteParameters;
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06003872 RID: 14450 RVA: 0x000F03F8 File Offset: 0x000EF3F8
		// (set) Token: 0x06003873 RID: 14451 RVA: 0x000F0405 File Offset: 0x000EF405
		[DefaultValue(false)]
		[WebSysDescription("DataSourceCache_Enabled")]
		[WebCategory("Cache")]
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

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06003874 RID: 14452 RVA: 0x000F0413 File Offset: 0x000EF413
		// (set) Token: 0x06003875 RID: 14453 RVA: 0x000F0420 File Offset: 0x000EF420
		[WebSysDescription("SqlDataSource_FilterExpression")]
		[WebCategory("Data")]
		[DefaultValue("")]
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

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06003876 RID: 14454 RVA: 0x000F042E File Offset: 0x000EF42E
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_FilterParameters")]
		[DefaultValue(null)]
		public ParameterCollection FilterParameters
		{
			get
			{
				return this.GetView().FilterParameters;
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06003877 RID: 14455 RVA: 0x000F043B File Offset: 0x000EF43B
		// (set) Token: 0x06003878 RID: 14456 RVA: 0x000F0448 File Offset: 0x000EF448
		[WebCategory("Data")]
		[DefaultValue("")]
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

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06003879 RID: 14457 RVA: 0x000F0456 File Offset: 0x000EF456
		// (set) Token: 0x0600387A RID: 14458 RVA: 0x000F0463 File Offset: 0x000EF463
		[WebSysDescription("SqlDataSource_InsertCommandType")]
		[DefaultValue(SqlDataSourceCommandType.Text)]
		[WebCategory("Data")]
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

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x0600387B RID: 14459 RVA: 0x000F0471 File Offset: 0x000EF471
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("SqlDataSource_InsertParameters")]
		[MergableProperty(false)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Data")]
		[DefaultValue(null)]
		public ParameterCollection InsertParameters
		{
			get
			{
				return this.GetView().InsertParameters;
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x0600387C RID: 14460 RVA: 0x000F047E File Offset: 0x000EF47E
		// (set) Token: 0x0600387D RID: 14461 RVA: 0x000F048B File Offset: 0x000EF48B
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

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x0600387E RID: 14462 RVA: 0x000F0499 File Offset: 0x000EF499
		// (set) Token: 0x0600387F RID: 14463 RVA: 0x000F04AF File Offset: 0x000EF4AF
		[WebSysDescription("SqlDataSource_ProviderName")]
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.WebControls.DataProviderNameConverter, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Data")]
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

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06003880 RID: 14464 RVA: 0x000F04D8 File Offset: 0x000EF4D8
		// (set) Token: 0x06003881 RID: 14465 RVA: 0x000F04E5 File Offset: 0x000EF4E5
		[WebSysDescription("SqlDataSource_SelectCommand")]
		[DefaultValue("")]
		[WebCategory("Data")]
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

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06003882 RID: 14466 RVA: 0x000F04F3 File Offset: 0x000EF4F3
		// (set) Token: 0x06003883 RID: 14467 RVA: 0x000F0500 File Offset: 0x000EF500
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

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06003884 RID: 14468 RVA: 0x000F050E File Offset: 0x000EF50E
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_SelectParameters")]
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection SelectParameters
		{
			get
			{
				return this.GetView().SelectParameters;
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06003885 RID: 14469 RVA: 0x000F051B File Offset: 0x000EF51B
		// (set) Token: 0x06003886 RID: 14470 RVA: 0x000F0528 File Offset: 0x000EF528
		[DefaultValue("")]
		[WebSysDescription("SqlDataSource_SortParameterName")]
		[WebCategory("Data")]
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

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06003887 RID: 14471 RVA: 0x000F0538 File Offset: 0x000EF538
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

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06003888 RID: 14472 RVA: 0x000F0576 File Offset: 0x000EF576
		// (set) Token: 0x06003889 RID: 14473 RVA: 0x000F0583 File Offset: 0x000EF583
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

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x0600388A RID: 14474 RVA: 0x000F0591 File Offset: 0x000EF591
		// (set) Token: 0x0600388B RID: 14475 RVA: 0x000F059E File Offset: 0x000EF59E
		[WebCategory("Data")]
		[WebSysDescription("SqlDataSource_UpdateCommand")]
		[DefaultValue("")]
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

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x0600388C RID: 14476 RVA: 0x000F05AC File Offset: 0x000EF5AC
		// (set) Token: 0x0600388D RID: 14477 RVA: 0x000F05B9 File Offset: 0x000EF5B9
		[WebSysDescription("SqlDataSource_UpdateCommandType")]
		[WebCategory("Data")]
		[DefaultValue(SqlDataSourceCommandType.Text)]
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

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x0600388E RID: 14478 RVA: 0x000F05C7 File Offset: 0x000EF5C7
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[WebSysDescription("SqlDataSource_UpdateParameters")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Data")]
		public ParameterCollection UpdateParameters
		{
			get
			{
				return this.GetView().UpdateParameters;
			}
		}

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x0600388F RID: 14479 RVA: 0x000F05D4 File Offset: 0x000EF5D4
		// (remove) Token: 0x06003890 RID: 14480 RVA: 0x000F05E2 File Offset: 0x000EF5E2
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

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06003891 RID: 14481 RVA: 0x000F05F0 File Offset: 0x000EF5F0
		// (remove) Token: 0x06003892 RID: 14482 RVA: 0x000F05FE File Offset: 0x000EF5FE
		[WebSysDescription("DataSource_Deleting")]
		[WebCategory("Data")]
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

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06003893 RID: 14483 RVA: 0x000F060C File Offset: 0x000EF60C
		// (remove) Token: 0x06003894 RID: 14484 RVA: 0x000F061A File Offset: 0x000EF61A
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

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06003895 RID: 14485 RVA: 0x000F0628 File Offset: 0x000EF628
		// (remove) Token: 0x06003896 RID: 14486 RVA: 0x000F0636 File Offset: 0x000EF636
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

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06003897 RID: 14487 RVA: 0x000F0644 File Offset: 0x000EF644
		// (remove) Token: 0x06003898 RID: 14488 RVA: 0x000F0652 File Offset: 0x000EF652
		[WebSysDescription("DataSource_Inserting")]
		[WebCategory("Data")]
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

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06003899 RID: 14489 RVA: 0x000F0660 File Offset: 0x000EF660
		// (remove) Token: 0x0600389A RID: 14490 RVA: 0x000F066E File Offset: 0x000EF66E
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

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x0600389B RID: 14491 RVA: 0x000F067C File Offset: 0x000EF67C
		// (remove) Token: 0x0600389C RID: 14492 RVA: 0x000F068A File Offset: 0x000EF68A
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

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x0600389D RID: 14493 RVA: 0x000F0698 File Offset: 0x000EF698
		// (remove) Token: 0x0600389E RID: 14494 RVA: 0x000F06A6 File Offset: 0x000EF6A6
		[WebSysDescription("DataSource_Updated")]
		[WebCategory("Data")]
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

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x0600389F RID: 14495 RVA: 0x000F06B4 File Offset: 0x000EF6B4
		// (remove) Token: 0x060038A0 RID: 14496 RVA: 0x000F06C2 File Offset: 0x000EF6C2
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

		// Token: 0x060038A1 RID: 14497 RVA: 0x000F06D0 File Offset: 0x000EF6D0
		internal string CreateCacheKey(int startRowIndex, int maximumRows)
		{
			StringBuilder stringBuilder = this.CreateRawCacheKey();
			stringBuilder.Append(startRowIndex.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(':');
			stringBuilder.Append(maximumRows.ToString(CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x000F071C File Offset: 0x000EF71C
		internal DbConnection CreateConnection(string connectionString)
		{
			DbProviderFactory dbProviderFactorySecure = this.GetDbProviderFactorySecure();
			DbConnection dbConnection = dbProviderFactorySecure.CreateConnection();
			dbConnection.ConnectionString = connectionString;
			return dbConnection;
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x000F0740 File Offset: 0x000EF740
		internal DbCommand CreateCommand(string commandText, DbConnection connection)
		{
			DbProviderFactory dbProviderFactorySecure = this.GetDbProviderFactorySecure();
			DbCommand dbCommand = dbProviderFactorySecure.CreateCommand();
			dbCommand.CommandText = commandText;
			dbCommand.Connection = connection;
			return dbCommand;
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x000F076C File Offset: 0x000EF76C
		internal DbDataAdapter CreateDataAdapter(DbCommand command)
		{
			DbProviderFactory dbProviderFactorySecure = this.GetDbProviderFactorySecure();
			DbDataAdapter dbDataAdapter = dbProviderFactorySecure.CreateDataAdapter();
			dbDataAdapter.SelectCommand = command;
			return dbDataAdapter;
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x000F078F File Offset: 0x000EF78F
		protected virtual SqlDataSourceView CreateDataSourceView(string viewName)
		{
			return new SqlDataSourceView(this, viewName, this.Context);
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x000F079E File Offset: 0x000EF79E
		internal string CreateMasterCacheKey()
		{
			return this.CreateRawCacheKey().ToString();
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x000F07AC File Offset: 0x000EF7AC
		internal DbParameter CreateParameter(string parameterName, object parameterValue)
		{
			DbProviderFactory dbProviderFactorySecure = this.GetDbProviderFactorySecure();
			DbParameter dbParameter = dbProviderFactorySecure.CreateParameter();
			dbParameter.ParameterName = parameterName;
			dbParameter.Value = parameterValue;
			return dbParameter;
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x000F07D8 File Offset: 0x000EF7D8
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

		// Token: 0x060038A9 RID: 14505 RVA: 0x000F09AC File Offset: 0x000EF9AC
		public int Delete()
		{
			return this.GetView().Delete(null, null);
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x000F09BC File Offset: 0x000EF9BC
		protected virtual DbProviderFactory GetDbProviderFactory()
		{
			string providerName = this.ProviderName;
			if (string.IsNullOrEmpty(providerName))
			{
				return SqlClientFactory.Instance;
			}
			return DbProviderFactories.GetFactory(providerName);
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x000F09E4 File Offset: 0x000EF9E4
		private DbProviderFactory GetDbProviderFactorySecure()
		{
			if (this._providerFactory == null)
			{
				this._providerFactory = this.GetDbProviderFactory();
				if (!HttpRuntime.ProcessRequestInApplicationTrust && !HttpRuntime.HasDbPermission(this._providerFactory))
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

		// Token: 0x060038AC RID: 14508 RVA: 0x000F0A54 File Offset: 0x000EFA54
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

		// Token: 0x060038AD RID: 14509 RVA: 0x000F0AAC File Offset: 0x000EFAAC
		protected override DataSourceView GetView(string viewName)
		{
			if (viewName == null || (viewName.Length != 0 && !string.Equals(viewName, "DefaultView", StringComparison.OrdinalIgnoreCase)))
			{
				throw new ArgumentException(SR.GetString("DataSource_InvalidViewName", new object[] { this.ID, "DefaultView" }), "viewName");
			}
			return this.GetView();
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x000F0B08 File Offset: 0x000EFB08
		protected override ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[] { "DefaultView" };
			}
			return this._viewNames;
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x000F0B39 File Offset: 0x000EFB39
		public int Insert()
		{
			return this.GetView().Insert(null);
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x000F0B48 File Offset: 0x000EFB48
		internal void InvalidateCacheEntry()
		{
			string text = this.CreateMasterCacheKey();
			DataSourceCache cache = this.Cache;
			cache.Invalidate(text);
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x000F0B6A File Offset: 0x000EFB6A
		private void LoadCompleteEventHandler(object sender, EventArgs e)
		{
			this.SelectParameters.UpdateValues(this.Context, this);
			this.FilterParameters.UpdateValues(this.Context, this);
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x000F0B90 File Offset: 0x000EFB90
		internal object LoadDataFromCache(int startRowIndex, int maximumRows)
		{
			string text = this.CreateCacheKey(startRowIndex, maximumRows);
			return this.Cache.LoadDataFromCache(text);
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x000F0BB4 File Offset: 0x000EFBB4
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

		// Token: 0x060038B4 RID: 14516 RVA: 0x000F0BE8 File Offset: 0x000EFBE8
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

		// Token: 0x060038B5 RID: 14517 RVA: 0x000F0C2C File Offset: 0x000EFC2C
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				this.Page.LoadComplete += this.LoadCompleteEventHandler;
			}
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x000F0C54 File Offset: 0x000EFC54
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

		// Token: 0x060038B7 RID: 14519 RVA: 0x000F0CBC File Offset: 0x000EFCBC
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

		// Token: 0x060038B8 RID: 14520 RVA: 0x000F0D07 File Offset: 0x000EFD07
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.GetView().Select(arguments);
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x000F0D15 File Offset: 0x000EFD15
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._view != null)
			{
				((IStateManager)this._view).TrackViewState();
			}
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x000F0D30 File Offset: 0x000EFD30
		public int Update()
		{
			return this.GetView().Update(null, null, null);
		}

		// Token: 0x040025DE RID: 9694
		private const string DefaultProviderName = "System.Data.SqlClient";

		// Token: 0x040025DF RID: 9695
		private const string DefaultViewName = "DefaultView";

		// Token: 0x040025E0 RID: 9696
		private DataSourceCache _cache;

		// Token: 0x040025E1 RID: 9697
		private string _cachedSelectCommand;

		// Token: 0x040025E2 RID: 9698
		private string _connectionString;

		// Token: 0x040025E3 RID: 9699
		private SqlDataSourceMode _dataSourceMode = SqlDataSourceMode.DataSet;

		// Token: 0x040025E4 RID: 9700
		private string _providerName;

		// Token: 0x040025E5 RID: 9701
		private DbProviderFactory _providerFactory;

		// Token: 0x040025E6 RID: 9702
		private SqlDataSourceView _view;

		// Token: 0x040025E7 RID: 9703
		private ICollection _viewNames;
	}
}
