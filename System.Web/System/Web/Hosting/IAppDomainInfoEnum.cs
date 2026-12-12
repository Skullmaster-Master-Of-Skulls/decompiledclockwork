using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	/// <summary>Provides access to an application domain.</summary>
	// Token: 0x020007DC RID: 2012
	[Guid("F79648FB-558B-4a09-88F1-1E3BCB30E34F")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IAppDomainInfoEnum
	{
		/// <summary>Gets an <see cref="T:System.Web.Hosting.IAppDomainInfo" /> interface.</summary>
		/// <returns>An <see cref="T:System.Web.Hosting.IAppDomainInfo" /> interface.</returns>
		// Token: 0x0600603A RID: 24634
		[return: MarshalAs(UnmanagedType.Interface)]
		IAppDomainInfo GetData();

		/// <summary>Retrieves the number of application domains.</summary>
		/// <returns>The number of application domains.</returns>
		// Token: 0x0600603B RID: 24635
		[return: MarshalAs(UnmanagedType.I4)]
		int Count();

		/// <summary>Moves to the next <see cref="T:System.Web.Hosting.IAppDomainInfo" /> interface.</summary>
		/// <returns>
		///     <see langword="true" /> if a new interface is available; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600603C RID: 24636
		[return: MarshalAs(UnmanagedType.Bool)]
		bool MoveNext();

		/// <summary>Initializes the <see cref="T:System.Web.Hosting.IAppDomainInfo" /> interface.</summary>
		// Token: 0x0600603D RID: 24637
		void Reset();
	}
}
