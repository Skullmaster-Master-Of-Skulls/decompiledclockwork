using System;

namespace System.Web.Profile
{
	/// <summary>Provides data for the <see cref="E:System.Web.Profile.ProfileModule.Personalize" /> event of the <see cref="T:System.Web.Profile.ProfileModule" /> class.</summary>
	// Token: 0x0200015F RID: 351
	public sealed class ProfileEventArgs : EventArgs
	{
		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> for the current request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpContext" /> for the current request</returns>
		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x0003A5AD File Offset: 0x000387AD
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		/// <summary>Gets or sets the user profile for the current request.</summary>
		/// <returns>The user profile to use for the current request. The default is <see langword="null" />.</returns>
		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x0003A5B5 File Offset: 0x000387B5
		// (set) Token: 0x060013E7 RID: 5095 RVA: 0x0003A5BD File Offset: 0x000387BD
		public ProfileBase Profile
		{
			get
			{
				return this._Profile;
			}
			set
			{
				this._Profile = value;
			}
		}

		/// <summary>Creates an instance of the <see cref="T:System.Web.Profile.ProfileEventArgs" /> class.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> of the current request.</param>
		// Token: 0x060013E8 RID: 5096 RVA: 0x0003A5C6 File Offset: 0x000387C6
		public ProfileEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x04001507 RID: 5383
		private HttpContext _Context;

		// Token: 0x04001508 RID: 5384
		private ProfileBase _Profile;
	}
}
