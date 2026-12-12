using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a type converter that can retrieve a list of the hierarchical data sources that are accessible to the current component.</summary>
	// Token: 0x02000042 RID: 66
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class HierarchicalDataSourceConverter : DataSourceConverter
	{
		/// <summary>Indicates whether the specified component is a valid data source for this converter.</summary>
		/// <param name="component">The component to check as a valid data source.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="component" /> implements <see cref="T:System.Web.UI.IHierarchicalEnumerable" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600023D RID: 573 RVA: 0x0000F3D0 File Offset: 0x0000D5D0
		protected override bool IsValidDataSource(IComponent component)
		{
			Control control = component as Control;
			return control != null && !string.IsNullOrEmpty(control.ID) && component is IHierarchicalEnumerable;
		}
	}
}
