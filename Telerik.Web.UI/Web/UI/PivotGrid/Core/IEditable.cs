using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Specifies that this object supports a simple, transacted notification for change initialization.
	/// </summary>
	// Token: 0x0200067A RID: 1658
	public interface IEditable
	{
		/// <summary>
		/// Signals the object that initialization is starting and retrieves a scope token.
		/// Dispose the <see cref="T:System.IDisposable" /> to exit the edit scope.
		/// </summary>
		/// <returns>An edit scope token.</returns>
		// Token: 0x06003C7E RID: 15486
		IDisposable BeginEdit();
	}
}
