using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	/// <summary>Creates a new <see cref="T:System.AppDomain" /> instance for the Web application. This class cannot be inherited. This class was used by earlier versions of the .NET Framework than version 2.0, which uses the <see cref="T:System.Web.Hosting.AppManagerAppDomainFactory" /> class instead.</summary>
	// Token: 0x0200079D RID: 1949
	[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	public sealed class AppDomainFactory : IAppDomainFactory
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Hosting.AppDomainFactory" /> class. This class was used by earlier versions of the .NET Framework than version 2.0, which uses the <see cref="T:System.Web.Hosting.AppManagerAppDomainFactory" /> class instead.</summary>
		// Token: 0x06005CA7 RID: 23719 RVA: 0x00140529 File Offset: 0x0013E729
		public AppDomainFactory()
		{
			this._realFactory = new AppManagerAppDomainFactory();
		}

		/// <summary>Returns a new application domain for the specified Web application. This class was used by earlier versions of the .NET Framework than version 2.0, which uses the <see cref="T:System.Web.Hosting.AppManagerAppDomainFactory" /> class instead.</summary>
		/// <param name="module">The module containing the Web application.</param>
		/// <param name="typeName">The type of the Web application.</param>
		/// <param name="appId">The unique identifier for the Web application.</param>
		/// <param name="appPath">The path to the Web application's files.</param>
		/// <param name="strUrlOfAppOrigin">The URL of origin for the Web application.</param>
		/// <param name="iZone">The zone of origin for the Web application.</param>
		/// <returns>A new application domain.</returns>
		// Token: 0x06005CA8 RID: 23720 RVA: 0x0014053C File Offset: 0x0013E73C
		[return: MarshalAs(UnmanagedType.Interface)]
		public object Create(string module, string typeName, string appId, string appPath, string strUrlOfAppOrigin, int iZone)
		{
			return this._realFactory.Create(appId, appPath);
		}

		// Token: 0x040030CD RID: 12493
		private AppManagerAppDomainFactory _realFactory;
	}
}
