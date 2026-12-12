using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a Microsoft Access database for use with data-bound controls.</summary>
	// Token: 0x0200036E RID: 878
	[Designer("System.Web.UI.Design.WebControls.AccessDataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxBitmap(typeof(AccessDataSource))]
	[WebSysDescription("AccessDataSource_Description")]
	[WebSysDisplayName("AccessDataSource_DisplayName")]
	public class AccessDataSource : SqlDataSource
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> class.</summary>
		// Token: 0x06002870 RID: 10352 RVA: 0x00082AEB File Offset: 0x00080CEB
		public AccessDataSource()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> class with the specified data file path and Select command.</summary>
		/// <param name="dataFile">The location of the Access .mdb file. The location can be relative to the current Web form's folder, an absolute physical path, or a virtual path.</param>
		/// <param name="selectCommand">The SQL query used to retrieve data from the Access database. If the SQL query is a parameterized SQL string, add <see cref="T:System.Web.UI.WebControls.Parameter" /> objects to the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SelectParameters" /> collection. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="dataFile" /> is <see langword="null" /> or an empty string.</exception>
		// Token: 0x06002871 RID: 10353 RVA: 0x00082AF3 File Offset: 0x00080CF3
		public AccessDataSource(string dataFile, string selectCommand)
		{
			if (string.IsNullOrEmpty(dataFile))
			{
				throw new ArgumentNullException("dataFile");
			}
			this.DataFile = dataFile;
			base.SelectCommand = selectCommand;
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002872 RID: 10354 RVA: 0x00082B1C File Offset: 0x00080D1C
		internal override DataSourceCache Cache
		{
			get
			{
				if (this._cache == null)
				{
					this._cache = new FileDataSourceCache();
				}
				return this._cache;
			}
		}

		/// <summary>Gets the connection string that is used to connect to the Microsoft Access database.</summary>
		/// <returns>The OLE DB connection string that the <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> control uses to connect to an Access database, through the <see cref="N:System.Data.OleDb" /> .NET data provider.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set the <see cref="P:System.Web.UI.WebControls.AccessDataSource.ConnectionString" /> property.</exception>
		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x00082B37 File Offset: 0x00080D37
		// (set) Token: 0x06002874 RID: 10356 RVA: 0x00082B53 File Offset: 0x00080D53
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string ConnectionString
		{
			get
			{
				if (this._connectionString == null)
				{
					this._connectionString = this.CreateConnectionString();
				}
				return this._connectionString;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("AccessDataSource_CannotSetConnectionString"));
			}
		}

		/// <summary>Gets or sets the location of the Microsoft Access .mdb file.</summary>
		/// <returns>The location of the Access .mdb file. Absolute, relative, and virtual paths are supported.</returns>
		/// <exception cref="T:System.ArgumentException">An invalid path was given.</exception>
		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002875 RID: 10357 RVA: 0x00082B64 File Offset: 0x00080D64
		// (set) Token: 0x06002876 RID: 10358 RVA: 0x00082B7A File Offset: 0x00080D7A
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.MdbDataFileEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Data")]
		[WebSysDescription("AccessDataSource_DataFile")]
		public string DataFile
		{
			get
			{
				if (this._dataFile != null)
				{
					return this._dataFile;
				}
				return string.Empty;
			}
			set
			{
				if (this.DataFile != value)
				{
					this._dataFile = value;
					this._connectionString = null;
					this._physicalDataFile = null;
					this.RaiseDataSourceChangedEvent(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002877 RID: 10359 RVA: 0x00082BAC File Offset: 0x00080DAC
		private FileDataSourceCache FileDataSourceCache
		{
			get
			{
				return this.Cache as FileDataSourceCache;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x00082BC6 File Offset: 0x00080DC6
		private string PhysicalDataFile
		{
			get
			{
				if (this._physicalDataFile == null)
				{
					this._physicalDataFile = this.GetPhysicalDataFilePath();
				}
				return this._physicalDataFile;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002879 RID: 10361 RVA: 0x00082BE2 File Offset: 0x00080DE2
		internal string NativeProvider
		{
			get
			{
				if (this.IsAccess2007)
				{
					return "Microsoft.ACE.OLEDB.12.0";
				}
				return "Microsoft.Jet.OLEDB.4.0";
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x0600287A RID: 10362 RVA: 0x00082BF7 File Offset: 0x00080DF7
		internal virtual bool IsAccess2007
		{
			get
			{
				return Path.GetExtension(this.PhysicalDataFile) == ".accdb";
			}
		}

		/// <summary>Gets the name of the .NET data provider that the <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> control uses to connect to a Microsoft Access database.</summary>
		/// <returns>The string "System.Data.OleDb".</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to set the <see cref="P:System.Web.UI.WebControls.AccessDataSource.ProviderName" /> property. </exception>
		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x0600287B RID: 10363 RVA: 0x00082C0E File Offset: 0x00080E0E
		// (set) Token: 0x0600287C RID: 10364 RVA: 0x00082C15 File Offset: 0x00080E15
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string ProviderName
		{
			get
			{
				return "System.Data.OleDb";
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("AccessDataSource_CannotSetProvider", new object[] { this.ID }));
			}
		}

		/// <summary>The <see cref="P:System.Web.UI.WebControls.AccessDataSource.SqlCacheDependency" /> property overrides the <see cref="P:System.Web.UI.WebControls.SqlDataSource.SqlCacheDependency" /> property.</summary>
		/// <returns>Throws a <see cref="T:System.NotSupportedException" />, in all cases.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to get or set the <see cref="P:System.Web.UI.WebControls.AccessDataSource.SqlCacheDependency" />  property.</exception>
		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x0600287D RID: 10365 RVA: 0x00082C35 File Offset: 0x00080E35
		// (set) Token: 0x0600287E RID: 10366 RVA: 0x00082C35 File Offset: 0x00080E35
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string SqlCacheDependency
		{
			get
			{
				throw new NotSupportedException(SR.GetString("AccessDataSource_SqlCacheDependencyNotSupported", new object[] { this.ID }));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("AccessDataSource_SqlCacheDependencyNotSupported", new object[] { this.ID }));
			}
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x00082C58 File Offset: 0x00080E58
		private void AddCacheFileDependency()
		{
			this.FileDataSourceCache.FileDependencies.Clear();
			string physicalDataFile = this.PhysicalDataFile;
			if (physicalDataFile.Length > 0)
			{
				this.FileDataSourceCache.FileDependencies.Add(physicalDataFile);
			}
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x00082C97 File Offset: 0x00080E97
		private string CreateConnectionString()
		{
			return "Provider=" + this.NativeProvider + "; Data Source=" + this.PhysicalDataFile;
		}

		/// <summary>Creates a data source view object that is associated with the data source control.</summary>
		/// <param name="viewName">The name of the data source view.</param>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.AccessDataSourceView" /> object that is associated with the <see cref="T:System.Web.UI.WebControls.AccessDataSource" /> instance.</returns>
		// Token: 0x06002881 RID: 10369 RVA: 0x00082CB4 File Offset: 0x00080EB4
		protected override SqlDataSourceView CreateDataSourceView(string viewName)
		{
			return new AccessDataSourceView(this, viewName, this.Context);
		}

		/// <summary>Retrieves a <see cref="T:System.Data.Common.DbProviderFactory" /> object that is associated with the .NET data provider that is identified by the <see cref="P:System.Web.UI.WebControls.SqlDataSource.ProviderName" /> property.</summary>
		/// <returns>An <see cref="T:System.Data.OleDb.OleDbFactory" /> object.</returns>
		// Token: 0x06002882 RID: 10370 RVA: 0x00082CC3 File Offset: 0x00080EC3
		protected override DbProviderFactory GetDbProviderFactory()
		{
			return OleDbFactory.Instance;
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x00082CCC File Offset: 0x00080ECC
		private string GetPhysicalDataFilePath()
		{
			string text = this.DataFile;
			if (text.Length == 0)
			{
				return null;
			}
			if (!UrlPath.IsAbsolutePhysicalPath(text))
			{
				if (base.DesignMode)
				{
					throw new NotSupportedException(SR.GetString("AccessDataSource_DesignTimeRelativePathsNotSupported", new object[] { this.ID }));
				}
				text = this.Context.Request.MapPath(text, base.AppRelativeTemplateSourceDirectory, true);
			}
			HttpRuntime.CheckFilePermission(text, true);
			if (!HttpRuntime.HasPathDiscoveryPermission(text))
			{
				throw new HttpException(SR.GetString("AccessDataSource_NoPathDiscoveryPermission", new object[]
				{
					HttpRuntime.GetSafePath(text),
					this.ID
				}));
			}
			return text;
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x00082D6A File Offset: 0x00080F6A
		internal override void SaveDataToCache(int startRowIndex, int maximumRows, object data, CacheDependency dependency)
		{
			this.AddCacheFileDependency();
			base.SaveDataToCache(startRowIndex, maximumRows, data, dependency);
		}

		// Token: 0x04001DF4 RID: 7668
		private const string OleDbProviderName = "System.Data.OleDb";

		// Token: 0x04001DF5 RID: 7669
		private const string JetProvider = "Microsoft.Jet.OLEDB.4.0";

		// Token: 0x04001DF6 RID: 7670
		private const string Access2007Provider = "Microsoft.ACE.OLEDB.12.0";

		// Token: 0x04001DF7 RID: 7671
		private const string Access2007FileExtension = ".accdb";

		// Token: 0x04001DF8 RID: 7672
		private FileDataSourceCache _cache;

		// Token: 0x04001DF9 RID: 7673
		private string _connectionString;

		// Token: 0x04001DFA RID: 7674
		private string _dataFile;

		// Token: 0x04001DFB RID: 7675
		private string _physicalDataFile;
	}
}
