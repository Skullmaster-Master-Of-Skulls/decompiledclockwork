using System;
using System.Web.Caching;

namespace Telerik.Web.UI.Captcha
{
	/// <summary>
	/// Interface defining caching provider that will be used in RadCaptcha. The caching provider will take care of storing the captcha's CachedImage
	/// </summary>
	// Token: 0x0200019B RID: 411
	internal interface ICaptchaCachingProvider
	{
		/// <summary>
		/// Defines if a cache dependency should be applied to the cached object.
		/// </summary>
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000EED RID: 3821
		bool ShouldAddCacheDependecy { get; }

		/// <summary>
		/// Saves the CachedImage into the storage.
		/// </summary>
		/// <param name="key">The identifier under which the image will be stored.</param>
		/// <param name="image"><see cref="T:Telerik.Web.UI.CaptchaImage" /> instance that will be stored.</param>
		// Token: 0x06000EEE RID: 3822
		void Save(string key, CaptchaImage image);

		/// <summary>
		/// Retrieves the cached image from the storage
		/// </summary>
		/// <param name="key">The identifier under which the image has been stored.</param>
		/// <returns>Previously stored <see cref="T:Telerik.Web.UI.CaptchaImage" /> object.</returns>
		// Token: 0x06000EEF RID: 3823
		CaptchaImage Load(string key);

		/// <summary>
		/// Removes the cached image from the storage.
		/// </summary>
		/// <param name="key">The identifier under which the image has been stored.</param>
		// Token: 0x06000EF0 RID: 3824
		void Clear(string key);

		/// <summary>
		/// Callback method that will be assigned to the Cache dependency
		/// </summary>
		/// <param name="key"></param>
		/// <param name="value"></param>
		/// <param name="reason"></param>
		// Token: 0x06000EF1 RID: 3825
		void CacheExpirationCallback(string key, object value, CacheItemRemovedReason reason);
	}
}
