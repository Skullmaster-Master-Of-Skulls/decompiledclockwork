using System;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.Hosting
{
	/// <summary>Provides a method to retrieve an <see cref="T:System.Web.Hosting.IProcessHost" /> interface.</summary>
	// Token: 0x020007E4 RID: 2020
	public sealed class ProcessHostFactoryHelper : MarshalByRefObject, IProcessHostFactoryHelper
	{
		/// <summary>Gives the process an infinite lifetime by preventing a lease from being created.</summary>
		/// <returns>
		///     <see langword="null" />.</returns>
		// Token: 0x06006077 RID: 24695 RVA: 0x0000298D File Offset: 0x00000B8D
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
		public override object InitializeLifetimeService()
		{
			return null;
		}

		/// <summary>Gets the process host.</summary>
		/// <param name="functions">Functions that are declared by the <see cref="T:System.Web.Hosting.IProcessHostSupportFunctions" /> interface.</param>
		/// <returns>An object that contains the process host.</returns>
		// Token: 0x06006078 RID: 24696 RVA: 0x0014D5F0 File Offset: 0x0014B7F0
		public object GetProcessHost(IProcessHostSupportFunctions functions)
		{
			object processHost;
			try
			{
				processHost = ProcessHost.GetProcessHost(functions);
			}
			catch (Exception ex)
			{
				Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Cant_Create_Process_Host") });
				throw;
			}
			return processHost;
		}
	}
}
