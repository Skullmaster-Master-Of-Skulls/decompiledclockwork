using System;

namespace System.Web.WebPages
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the display mode interface for the web pages.</summary>
	// Token: 0x02000035 RID: 53
	public interface IDisplayMode
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the display mode id for the web pages.</summary>
		/// <returns>The display mode id for the web pages.</returns>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000173 RID: 371
		string DisplayModeId { get; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates a value whether the web pages can handle HTTP context.</summary>
		/// <returns>true if the web pages can handle HTTP context; otherwise, false.</returns>
		/// <param name="httpContext">The HTTP context.</param>
		// Token: 0x06000174 RID: 372
		bool CanHandleContext(HttpContextBase httpContext);

		/// <summary>Returns this method to display all the information for the web pages.</summary>
		/// <returns>The method to display all the information for the web pages.</returns>
		/// <param name="httpContext">The HTTP context.</param>
		/// <param name="virtualPath">The virtual path.</param>
		/// <param name="virtualPathExists">true if the virtual path exists; otherwise, false.</param>
		// Token: 0x06000175 RID: 373
		DisplayInfo GetDisplayInfo(HttpContextBase httpContext, string virtualPath, Func<string, bool> virtualPathExists);
	}
}
