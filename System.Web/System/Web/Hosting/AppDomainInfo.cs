using System;

namespace System.Web.Hosting
{
	/// <summary>Provides information about the application domain.</summary>
	// Token: 0x020007DE RID: 2014
	public class AppDomainInfo : IAppDomainInfo
	{
		// Token: 0x06006043 RID: 24643 RVA: 0x0014C2EF File Offset: 0x0014A4EF
		internal AppDomainInfo(string id, string vpath, string physPath, int siteId, bool isIdle)
		{
			this._id = id;
			this._virtualPath = vpath;
			this._physicalPath = physPath;
			this._siteId = siteId;
			this._isIdle = isIdle;
		}

		/// <summary>Gets the application domain ID.</summary>
		/// <returns>The unique application domain ID.</returns>
		// Token: 0x06006044 RID: 24644 RVA: 0x0014C31C File Offset: 0x0014A51C
		public string GetId()
		{
			return this._id;
		}

		/// <summary>Gets the root virtual path of the application domain.</summary>
		/// <returns>The root virtual path of the application domain.</returns>
		// Token: 0x06006045 RID: 24645 RVA: 0x0014C324 File Offset: 0x0014A524
		public string GetVirtualPath()
		{
			return this._virtualPath;
		}

		/// <summary>Gets the physical path of the application domain.</summary>
		/// <returns>The physical path of the application domain.</returns>
		// Token: 0x06006046 RID: 24646 RVA: 0x0014C32C File Offset: 0x0014A52C
		public string GetPhysicalPath()
		{
			return this._physicalPath;
		}

		/// <summary>Gets the site ID of the application domain.</summary>
		/// <returns>The site ID of the application domain.</returns>
		// Token: 0x06006047 RID: 24647 RVA: 0x0014C334 File Offset: 0x0014A534
		public int GetSiteId()
		{
			return this._siteId;
		}

		/// <summary>Gets the idle state of the application domain.</summary>
		/// <returns>
		///     <see langword="true" /> if the application domain is idle; otherwise, <see langword="false" />.</returns>
		// Token: 0x06006048 RID: 24648 RVA: 0x0014C33C File Offset: 0x0014A53C
		public bool IsIdle()
		{
			return this._isIdle;
		}

		// Token: 0x04003246 RID: 12870
		private string _id;

		// Token: 0x04003247 RID: 12871
		private string _virtualPath;

		// Token: 0x04003248 RID: 12872
		private string _physicalPath;

		// Token: 0x04003249 RID: 12873
		private int _siteId;

		// Token: 0x0400324A RID: 12874
		private bool _isIdle;
	}
}
