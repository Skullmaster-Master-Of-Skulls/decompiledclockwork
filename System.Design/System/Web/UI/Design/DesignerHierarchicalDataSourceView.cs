using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides a base class for designers for data views based on hierarchical data. This class must be inherited.</summary>
	// Token: 0x02000032 RID: 50
	public abstract class DesignerHierarchicalDataSourceView
	{
		/// <summary>Initiates a new instance of the <see cref="T:System.Web.UI.Design.DesignerHierarchicalDataSourceView" /> class.</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.Design.IHierarchicalDataSourceDesigner" /> that is the designer for the associated control.</param>
		/// <param name="viewPath">A unique path to the block of data to use for the view.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="owner" /> is <see langword="null" />  
		/// -or-  
		/// <paramref name="viewPath" /> is <see langword="null" />.</exception>
		// Token: 0x060001A6 RID: 422 RVA: 0x0000CC03 File Offset: 0x0000AE03
		protected DesignerHierarchicalDataSourceView(IHierarchicalDataSourceDesigner owner, string viewPath)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			if (viewPath == null)
			{
				throw new ArgumentNullException("viewPath");
			}
			this._owner = owner;
			this._path = viewPath;
		}

		/// <summary>Gets the associated designer.</summary>
		/// <returns>The parent <see cref="T:System.Web.UI.Design.IHierarchicalDataSourceDesigner" />.</returns>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000CC35 File Offset: 0x0000AE35
		public IHierarchicalDataSourceDesigner DataSourceDesigner
		{
			get
			{
				return this._owner;
			}
		}

		/// <summary>Gets the path to the block of data that is presented in the view.</summary>
		/// <returns>The path provided when creating the <see cref="T:System.Web.UI.Design.DesignerHierarchicalDataSourceView" />.</returns>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000CC3D File Offset: 0x0000AE3D
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		/// <summary>Gets a schema that describes the data source view for the associated control.</summary>
		/// <returns>This implementation always returns <see langword="null" />.</returns>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00003598 File Offset: 0x00001798
		public virtual IDataSourceSchema Schema
		{
			get
			{
				return null;
			}
		}

		/// <summary>Generates design-time data that matches the schema of the associated data source control and returns a value indicating whether the data is sample or real data.</summary>
		/// <param name="isSampleData">
		///   <see langword="true" /> to indicate the returned data is sample data; <see langword="false" /> to indicate the returned data is live data.</param>
		/// <returns>This implementation always returns <see langword="null" />.</returns>
		// Token: 0x060001AA RID: 426 RVA: 0x0000CC45 File Offset: 0x0000AE45
		public virtual IHierarchicalEnumerable GetDesignTimeData(out bool isSampleData)
		{
			isSampleData = true;
			return null;
		}

		// Token: 0x0400011E RID: 286
		private string _path;

		// Token: 0x0400011F RID: 287
		private IHierarchicalDataSourceDesigner _owner;
	}
}
