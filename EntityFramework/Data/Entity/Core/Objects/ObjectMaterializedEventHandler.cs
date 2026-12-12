using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Objects
{
	/// <summary>
	/// Delegate for the ObjectMaterialized event.
	/// </summary>
	/// <param name="sender"> The ObjectContext responsable for materializing the object. </param>
	/// <param name="e"> EventArgs containing a reference to the materialized object. </param>
	// Token: 0x020005A3 RID: 1443
	// (Invoke) Token: 0x06003916 RID: 14614
	[SuppressMessage("Microsoft.Design", "CA1003:UseGenericEventHandlerInstances")]
	public delegate void ObjectMaterializedEventHandler(object sender, ObjectMaterializedEventArgs e);
}
