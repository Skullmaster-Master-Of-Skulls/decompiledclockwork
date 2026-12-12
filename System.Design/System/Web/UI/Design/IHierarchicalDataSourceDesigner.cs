using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides design-time support in a visual designer for a class that is derived from the <see cref="T:System.Web.UI.HierarchicalDataSourceControl" /> class.</summary>
	// Token: 0x02000054 RID: 84
	public interface IHierarchicalDataSourceDesigner
	{
		/// <summary>Gets a value indicating whether the <see cref="M:System.Web.UI.Design.IHierarchicalDataSourceDesigner.Configure" /> method can be called.</summary>
		/// <returns>
		///   <see langword="true" /> if the underlying data source has a configuration wizard that can be launched with <see cref="M:System.Web.UI.Design.IHierarchicalDataSourceDesigner.Configure" />, otherwise, <see langword="false" />.</returns>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002A6 RID: 678
		bool CanConfigure { get; }

		/// <summary>Gets a value indicating whether the <see cref="M:System.Web.UI.Design.IHierarchicalDataSourceDesigner.RefreshSchema(System.Boolean)" /> method can be called.</summary>
		/// <returns>
		///   <see langword="true" /> if <see cref="M:System.Web.UI.Design.IHierarchicalDataSourceDesigner.RefreshSchema(System.Boolean)" /> can be called; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002A7 RID: 679
		bool CanRefreshSchema { get; }

		/// <summary>Occurs when a data source control has changed in some way that affects data-bound controls.</summary>
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060002A8 RID: 680
		// (remove) Token: 0x060002A9 RID: 681
		event EventHandler DataSourceChanged;

		/// <summary>Occurs when the fields or data of the underlying data source have changed.</summary>
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060002AA RID: 682
		// (remove) Token: 0x060002AB RID: 683
		event EventHandler SchemaRefreshed;

		/// <summary>Launches the configuration wizard for the underlying data source.</summary>
		// Token: 0x060002AC RID: 684
		void Configure();

		/// <summary>Gets the named data source view that is associated with the data source control.</summary>
		/// <param name="viewPath">The XPath for the part of the data source to retrieve.</param>
		/// <returns>The named data source view that is associated with the data source control.</returns>
		// Token: 0x060002AD RID: 685
		DesignerHierarchicalDataSourceView GetView(string viewPath);

		/// <summary>Refreshes the schema of the underlying data source.</summary>
		/// <param name="preferSilent">
		///   <see langword="true" /> to suppress events raised while refreshing the schema; otherwise <see langword="false" />.</param>
		// Token: 0x060002AE RID: 686
		void RefreshSchema(bool preferSilent);

		/// <summary>Restores events after calling the <see cref="M:System.Web.UI.Design.IHierarchicalDataSourceDesigner.SuppressDataSourceEvents" /> method.</summary>
		// Token: 0x060002AF RID: 687
		void ResumeDataSourceEvents();

		/// <summary>Turns off events in the data source control.</summary>
		// Token: 0x060002B0 RID: 688
		void SuppressDataSourceEvents();
	}
}
