using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides an interface for an item that is retrieved at design time from a design host, such as Visual Studio 2005.</summary>
	// Token: 0x02000057 RID: 87
	public interface IProjectItem
	{
		/// <summary>Gets the URL for the item relative to the design host.</summary>
		/// <returns>The relative URL.</returns>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002BD RID: 701
		string AppRelativeUrl { get; }

		/// <summary>Gets the name of the item.</summary>
		/// <returns>The name of the item.</returns>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002BE RID: 702
		string Name { get; }

		/// <summary>Gets a reference to the containing item, if any.</summary>
		/// <returns>An <see cref="T:System.Web.UI.Design.IProjectItem" />, if the current item is contained within another item; otherwise, <see langword="null" />.</returns>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002BF RID: 703
		IProjectItem Parent { get; }

		/// <summary>Gets the path for a project item.</summary>
		/// <returns>The path for the item.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002C0 RID: 704
		string PhysicalPath { get; }
	}
}
