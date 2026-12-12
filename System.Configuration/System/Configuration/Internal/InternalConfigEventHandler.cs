using System;

namespace System.Configuration.Internal
{
	/// <summary>Defines a class used by the .NET Framework infrastructure to support configuration events.</summary>
	/// <param name="sender">The source object of the event.</param>
	/// <param name="e">A configuration event argument.</param>
	// Token: 0x020000BB RID: 187
	// (Invoke) Token: 0x0600074C RID: 1868
	public delegate void InternalConfigEventHandler(object sender, InternalConfigEventArgs e);
}
