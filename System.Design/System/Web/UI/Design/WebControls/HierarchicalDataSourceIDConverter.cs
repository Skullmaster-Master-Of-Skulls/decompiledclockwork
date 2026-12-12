using System;
using System.ComponentModel;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Creates a user-selectable list of hierarchical data source names.</summary>
	// Token: 0x020000D1 RID: 209
	public class HierarchicalDataSourceIDConverter : DataSourceIDConverter
	{
		/// <summary>Gets a value indicating whether the specified component is a valid data source.</summary>
		/// <param name="component">An object that implements the <see cref="T:System.ComponentModel.IComponent" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="component" /> is a valid data source; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600072C RID: 1836 RVA: 0x00027958 File Offset: 0x00025B58
		protected override bool IsValidDataSource(IComponent component)
		{
			return component is IHierarchicalDataSource;
		}
	}
}
