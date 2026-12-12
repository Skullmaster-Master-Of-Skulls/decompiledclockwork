using System;

namespace Telerik.Web.UI.PivotGrid.Core.Fields
{
	/// <summary>
	/// Interface used to provide <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> for specific data source.
	/// </summary>
	// Token: 0x02000CB0 RID: 3248
	public interface IFieldInfoData
	{
		/// <summary>
		/// Gets the root node of the hierarchy of <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> instances.
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700272F RID: 10031
		// (get) Token: 0x060079A1 RID: 31137
		ContainerNode RootFieldInfo { get; }

		/// <summary>
		/// Gets a <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> instance by name.
		/// </summary>
		/// <param name="name">Name of a description.</param>
		/// <returns></returns>
		// Token: 0x060079A2 RID: 31138
		IPivotFieldInfo GetFieldDescriptionByMember(string name);
	}
}
