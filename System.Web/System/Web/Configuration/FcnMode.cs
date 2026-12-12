using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies behavior for file change notification (FCN) in the application.</summary>
	// Token: 0x02000696 RID: 1686
	public enum FcnMode
	{
		/// <summary>File change notification is not set, so the application creates an object that monitors each subdirectory. This is the default behavior.</summary>
		// Token: 0x04002AE7 RID: 10983
		NotSet,
		/// <summary>For each subdirectory, the application creates an object that monitors the subdirectory. This is the default behavior.</summary>
		// Token: 0x04002AE8 RID: 10984
		Default,
		/// <summary>File change notification is disabled.</summary>
		// Token: 0x04002AE9 RID: 10985
		Disabled,
		/// <summary>The application creates one object to monitor the main directory and uses this object to monitor each subdirectory.</summary>
		// Token: 0x04002AEA RID: 10986
		Single
	}
}
