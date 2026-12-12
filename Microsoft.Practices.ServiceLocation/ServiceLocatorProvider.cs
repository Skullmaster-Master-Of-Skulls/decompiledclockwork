using System;

namespace Microsoft.Practices.ServiceLocation
{
	/// <summary>
	/// This delegate type is used to provide a method that will
	/// return the current container. Used with the <see cref="T:Microsoft.Practices.ServiceLocation.ServiceLocator" />
	/// static accessor class.
	/// </summary>
	/// <returns>An <see cref="T:Microsoft.Practices.ServiceLocation.IServiceLocator" />.</returns>
	// Token: 0x02000006 RID: 6
	// (Invoke) Token: 0x0600001A RID: 26
	public delegate IServiceLocator ServiceLocatorProvider();
}
