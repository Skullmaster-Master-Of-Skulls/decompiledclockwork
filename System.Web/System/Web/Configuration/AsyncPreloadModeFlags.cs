using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the mode for asynchronous requests.</summary>
	// Token: 0x0200069B RID: 1691
	[Flags]
	public enum AsyncPreloadModeFlags
	{
		/// <summary>No asynchronous upload of the request entity body will occur.</summary>
		// Token: 0x04002AFB RID: 11003
		None = 0,
		/// <summary>Asynchronous uploads of the request entity body will occur only for form posts. This flag enables asynchronous preloading for MIME types that are specifically set to application/x-www-form-urlencoded.</summary>
		// Token: 0x04002AFC RID: 11004
		Form = 1,
		/// <summary>Asynchronous uploads of the request entity body will occur only for multi-part form data. This flag enables asynchronous preloading for MIME types that are specifically set to multipart/form-data.</summary>
		// Token: 0x04002AFD RID: 11005
		FormMultiPart = 2,
		/// <summary>Asynchronous uploads of the request entity body will occur only for non-form posts.</summary>
		// Token: 0x04002AFE RID: 11006
		NonForm = 4,
		/// <summary>Asynchronous uploads of the request entity body will occur only for form posts.</summary>
		// Token: 0x04002AFF RID: 11007
		AllFormTypes = 3,
		/// <summary>Asynchronous uploads of the request entity body will occur for all posts.</summary>
		// Token: 0x04002B00 RID: 11008
		All = 7
	}
}
