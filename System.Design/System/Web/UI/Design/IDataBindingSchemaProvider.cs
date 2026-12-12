using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides an interface for design-time access to a schema provider in a design host.</summary>
	// Token: 0x0200004A RID: 74
	public interface IDataBindingSchemaProvider
	{
		/// <summary>Gets a value indicating whether the provider can refresh the schema.</summary>
		/// <returns>
		///   <see langword="true" />, if the schema can be refreshed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000280 RID: 640
		bool CanRefreshSchema { get; }

		/// <summary>Gets the current schema object for the designer.</summary>
		/// <returns>The current schema object for the designer.</returns>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000281 RID: 641
		IDataSourceViewSchema Schema { get; }

		/// <summary>Refreshes the schema for the data source.</summary>
		/// <param name="preferSilent">
		///   <see langword="true" /> to disable data-binding events until after the schema has been refreshed; <see langword="false" /> to enable the events.</param>
		// Token: 0x06000282 RID: 642
		void RefreshSchema(bool preferSilent);
	}
}
