using System;

namespace System.Web.Profile
{
	/// <summary>Provides data for the <see cref="E:System.Web.Profile.ProfileModule.ProfileAutoSaving" /> event of the <see cref="T:System.Web.Profile.ProfileModule" /> class.</summary>
	// Token: 0x02000168 RID: 360
	public sealed class ProfileAutoSaveEventArgs : EventArgs
	{
		/// <summary>Gets the <see cref="T:System.Web.HttpContext" /> for the current request.</summary>
		/// <returns>The <see cref="T:System.Web.HttpContext" /> for the current request</returns>
		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001435 RID: 5173 RVA: 0x0003B462 File Offset: 0x00039662
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.Profile.ProfileModule" /> will automatically save the user profile.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Profile.ProfileModule" /> will automatically save the user profile; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001436 RID: 5174 RVA: 0x0003B46A File Offset: 0x0003966A
		// (set) Token: 0x06001437 RID: 5175 RVA: 0x0003B472 File Offset: 0x00039672
		public bool ContinueWithProfileAutoSave
		{
			get
			{
				return this._ContinueSave;
			}
			set
			{
				this._ContinueSave = value;
			}
		}

		/// <summary>Creates an instance of the <see cref="T:System.Web.Profile.ProfileAutoSaveEventArgs" /> class.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> of the current request.</param>
		// Token: 0x06001438 RID: 5176 RVA: 0x0003B47B File Offset: 0x0003967B
		public ProfileAutoSaveEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x04001524 RID: 5412
		private HttpContext _Context;

		// Token: 0x04001525 RID: 5413
		private bool _ContinueSave = true;
	}
}
