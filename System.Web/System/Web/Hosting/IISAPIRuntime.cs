using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	/// <summary>Defines the methods that are used to create <see cref="T:System.Web.HttpWorkerRequest" /> objects in the .NET Framework.</summary>
	// Token: 0x020007BE RID: 1982
	[Guid("08a2c56f-7c16-41c1-a8be-432917a1a2d1")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IISAPIRuntime
	{
		/// <summary>Starts processing all items in the worker process pipeline.</summary>
		// Token: 0x06005F05 RID: 24325
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		void StartProcessing();

		/// <summary>Stops processing the items in the worker process pipeline.</summary>
		// Token: 0x06005F06 RID: 24326
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		void StopProcessing();

		/// <summary>Creates a new <see cref="T:System.Web.HttpWorkerRequest" /> object to process the current request.</summary>
		/// <param name="ecb">An ISAPI extension control block.</param>
		/// <param name="useProcessModel">
		///       <see langword="0" /> to create an out-of-process request; otherwise, an in-process request is created.</param>
		/// <returns>
		///     <see langword="0" /> if <see cref="T:System.Web.HttpWorkerRequest" /> was created successfully; otherwise, <see langword="1" />.</returns>
		// Token: 0x06005F07 RID: 24327
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		[return: MarshalAs(UnmanagedType.I4)]
		int ProcessRequest([In] IntPtr ecb, [MarshalAs(UnmanagedType.I4)] [In] int useProcessModel);

		/// <summary>Forces garbage collection.</summary>
		// Token: 0x06005F08 RID: 24328
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		void DoGCCollect();
	}
}
