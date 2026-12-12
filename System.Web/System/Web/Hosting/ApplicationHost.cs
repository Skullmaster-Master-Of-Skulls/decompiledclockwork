using System;
using System.IO;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.Hosting
{
	/// <summary>Enables hosting of ASP.NET pages outside the Internet Information Services (IIS) application. This class enables the host to create application domains for processing ASP.NET requests.</summary>
	// Token: 0x020007A1 RID: 1953
	public sealed class ApplicationHost
	{
		// Token: 0x06005CB5 RID: 23733 RVA: 0x000030B5 File Offset: 0x000012B5
		private ApplicationHost()
		{
		}

		/// <summary>Creates and configures an application domain for hosting ASP.NET.</summary>
		/// <param name="hostType">The name of a user-supplied class to be created in the new application domain.</param>
		/// <param name="virtualDir">The virtual directory for the application domain; for example, /myapp.</param>
		/// <param name="physicalDir">The physical directory for the application domain where ASP.NET pages are located; for example, c:\mypages.</param>
		/// <returns>An instance of a user-supplied class used to marshal calls into the newly created application domain.</returns>
		/// <exception cref="T:System.PlatformNotSupportedException">The Web host computer is not running the Windows NT platform or a Coriolis environment.</exception>
		// Token: 0x06005CB6 RID: 23734 RVA: 0x00140654 File Offset: 0x0013E854
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static object CreateApplicationHost(Type hostType, string virtualDir, string physicalDir)
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				throw new PlatformNotSupportedException(SR.GetString("RequiresNT"));
			}
			if (!StringUtil.StringEndsWith(physicalDir, Path.DirectorySeparatorChar))
			{
				physicalDir += Path.DirectorySeparatorChar.ToString();
			}
			ApplicationManager applicationManager = ApplicationManager.GetApplicationManager();
			string text = StringUtil.GetNonRandomizedHashCode(virtualDir + physicalDir, false).ToString("x");
			ObjectHandle objectHandle = applicationManager.CreateInstanceInNewWorkerAppDomain(hostType, text, VirtualPath.CreateNonRelative(virtualDir), physicalDir);
			return objectHandle.Unwrap();
		}
	}
}
