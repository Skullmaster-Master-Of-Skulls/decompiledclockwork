using System;

namespace System.Web.UI.Design
{
	/// <summary>Defines the basic functionality for a data source designer.</summary>
	// Token: 0x0200004B RID: 75
	public interface IDataSourceDesigner
	{
		/// <summary>Gets a value that indicates whether the <see cref="M:System.Web.UI.Design.IDataSourceDesigner.Configure" /> method can be called.</summary>
		/// <returns>
		///   <see langword="true" /> if the underlying data source has a configuration wizard that can be launched with the <see cref="M:System.Web.UI.Design.IDataSourceDesigner.Configure" /> method; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000283 RID: 643
		bool CanConfigure { get; }

		/// <summary>Gets a value that indicates whether the <see cref="M:System.Web.UI.Design.IDataSourceDesigner.RefreshSchema(System.Boolean)" /> method can be called.</summary>
		/// <returns>
		///   <see langword="true" /> if the underlying data source can refresh its schema; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000284 RID: 644
		bool CanRefreshSchema { get; }

		/// <summary>Occurs when a data source has changed in a way that affects data-bound controls.</summary>
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000285 RID: 645
		// (remove) Token: 0x06000286 RID: 646
		event EventHandler DataSourceChanged;

		/// <summary>Occurs when the fields or data of the underlying data source have changed.</summary>
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000287 RID: 647
		// (remove) Token: 0x06000288 RID: 648
		event EventHandler SchemaRefreshed;

		/// <summary>Launches the underlying data source's configuration wizard.</summary>
		// Token: 0x06000289 RID: 649
		void Configure();

		/// <summary>Gets the <see cref="T:System.Web.UI.Design.DesignerDataSourceView" /> for the specified view.</summary>
		/// <param name="viewName">The name of a view in the underlying data source.</param>
		/// <returns>A <see cref="T:System.Web.UI.Design.DesignerDataSourceView" /> containing information about the identified view, or <see langword="null" /> if a view with the specified name is not found.</returns>
		// Token: 0x0600028A RID: 650
		DesignerDataSourceView GetView(string viewName);

		/// <summary>Gets the names of the views in the underlying data source.</summary>
		/// <returns>An array of type <see cref="T:System.String" />.</returns>
		// Token: 0x0600028B RID: 651
		string[] GetViewNames();

		/// <summary>Refreshes the schema of the underlying data source.</summary>
		/// <param name="preferSilent">Indicates whether to suppress any events raised while refreshing the schema.</param>
		// Token: 0x0600028C RID: 652
		void RefreshSchema(bool preferSilent);

		/// <summary>Resumes raising data source events after calling the <see cref="M:System.Web.UI.Design.IDataSourceDesigner.SuppressDataSourceEvents" /> method.</summary>
		// Token: 0x0600028D RID: 653
		void ResumeDataSourceEvents();

		/// <summary>Suppresses all events raised by a data source until the <see cref="M:System.Web.UI.Design.IDataSourceDesigner.ResumeDataSourceEvents" /> method is called.</summary>
		// Token: 0x0600028E RID: 654
		void SuppressDataSourceEvents();
	}
}
