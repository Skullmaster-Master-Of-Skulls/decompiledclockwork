using System;

namespace System.Web.UI
{
	/// <summary>Defines constants that specify how ASP.NET should compile .aspx pages and .ascx controls.</summary>
	// Token: 0x020002DC RID: 732
	public enum CompilationMode
	{
		/// <summary>ASP.NET will not compile the page, if possible.</summary>
		// Token: 0x04001C25 RID: 7205
		Auto,
		/// <summary>The page or control should never be dynamically compiled.</summary>
		// Token: 0x04001C26 RID: 7206
		Never,
		/// <summary>The page should always be compiled.</summary>
		// Token: 0x04001C27 RID: 7207
		Always
	}
}
