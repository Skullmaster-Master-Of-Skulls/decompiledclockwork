using System;

namespace System.Web.WebPages
{
	/// <summary>Defines methods to implement an executor class that can execute the code on a web page.</summary>
	// Token: 0x02000085 RID: 133
	public interface IWebPageRequestExecutor
	{
		/// <summary>Executes the code on the specified web page.</summary>
		/// <returns>true if the executor took over execution of the web page; otherwise, false.</returns>
		/// <param name="page">The web page.</param>
		// Token: 0x0600040A RID: 1034
		bool Execute(WebPage page);
	}
}
