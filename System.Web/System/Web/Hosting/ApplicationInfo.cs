using System;

namespace System.Web.Hosting
{
	/// <summary>Provides information about a running application. This class cannot be inherited.</summary>
	// Token: 0x020007A2 RID: 1954
	[Serializable]
	public sealed class ApplicationInfo
	{
		// Token: 0x06005CB7 RID: 23735 RVA: 0x001406D8 File Offset: 0x0013E8D8
		internal ApplicationInfo(string id, VirtualPath virtualPath, string physicalPath)
		{
			this._id = id;
			this._virtualPath = virtualPath;
			this._physicalPath = physicalPath;
		}

		/// <summary>Gets the unique identifier for the application.</summary>
		/// <returns>The unique identifier for the application specified when the application was created by using the <see cref="M:System.Web.Hosting.ApplicationManager.CreateObject(System.String,System.Type,System.String,System.String,System.Boolean)" /> method.</returns>
		// Token: 0x17001B10 RID: 6928
		// (get) Token: 0x06005CB8 RID: 23736 RVA: 0x001406F5 File Offset: 0x0013E8F5
		public string ID
		{
			get
			{
				return this._id;
			}
		}

		/// <summary>Gets the virtual path corresponding to the application's root.</summary>
		/// <returns>The virtual path corresponding to the application's root.</returns>
		// Token: 0x17001B11 RID: 6929
		// (get) Token: 0x06005CB9 RID: 23737 RVA: 0x001406FD File Offset: 0x0013E8FD
		public string VirtualPath
		{
			get
			{
				return this._virtualPath.VirtualPathString;
			}
		}

		/// <summary>Gets the physical path corresponding to the application's root.</summary>
		/// <returns>The physical path corresponding to the application's root.</returns>
		// Token: 0x17001B12 RID: 6930
		// (get) Token: 0x06005CBA RID: 23738 RVA: 0x0014070A File Offset: 0x0013E90A
		public string PhysicalPath
		{
			get
			{
				return this._physicalPath;
			}
		}

		// Token: 0x040030CF RID: 12495
		private string _id;

		// Token: 0x040030D0 RID: 12496
		private VirtualPath _virtualPath;

		// Token: 0x040030D1 RID: 12497
		private string _physicalPath;
	}
}
