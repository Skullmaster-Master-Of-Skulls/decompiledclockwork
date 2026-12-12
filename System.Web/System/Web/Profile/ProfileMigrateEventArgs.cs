using System;

namespace System.Web.Profile
{
	/// <summary>Provides data for the <see cref="E:System.Web.Profile.ProfileModule.MigrateAnonymous" /> event of the <see cref="T:System.Web.Profile.ProfileModule" /> class.</summary>
	// Token: 0x02000166 RID: 358
	public sealed class ProfileMigrateEventArgs : EventArgs
	{
		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> for the current request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpContext" /> for the current request</returns>
		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x0003B43C File Offset: 0x0003963C
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		/// <summary>Gets the anonymous identifier for the anonymous profile from which to migrate profile property values.</summary>
		/// <returns>The anonymous identifier for the anonymous profile from which to migrate profile property values.</returns>
		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x0003B444 File Offset: 0x00039644
		public string AnonymousID
		{
			get
			{
				return this._AnonymousId;
			}
		}

		/// <summary>Creates an instance of the <see cref="T:System.Web.Profile.ProfileMigrateEventArgs" /> class.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> of the current request.</param>
		/// <param name="anonymousId">The anonymous identifier being migrated from.</param>
		// Token: 0x06001430 RID: 5168 RVA: 0x0003B44C File Offset: 0x0003964C
		public ProfileMigrateEventArgs(HttpContext context, string anonymousId)
		{
			this._Context = context;
			this._AnonymousId = anonymousId;
		}

		// Token: 0x04001522 RID: 5410
		private HttpContext _Context;

		// Token: 0x04001523 RID: 5411
		private string _AnonymousId;
	}
}
