using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Storage medium of the RadCaptcha Image
	/// </summary>
	// Token: 0x020016CF RID: 5839
	public enum CaptchaImageStorage
	{
		/// <summary>
		/// The CaptchaImage is stored in Cache.
		/// </summary>
		// Token: 0x0400414C RID: 16716
		Cache,
		/// <summary>
		/// The CaptchaImage is stored in Session.
		/// </summary>
		// Token: 0x0400414D RID: 16717
		Session,
		/// <summary>
		/// 	<para>Defines that a custom CachingProvider will be used.</para>
		/// 	<para>Type of the provider should be defined in the web.config as an AppSetting with key Telerik.Web.CaptchaImageStorageProviderTypeName</para>
		/// </summary>
		// Token: 0x0400414E RID: 16718
		Custom
	}
}
