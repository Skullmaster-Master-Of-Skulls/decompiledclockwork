using System;
using System.IO;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for a view.</summary>
	// Token: 0x02000062 RID: 98
	public interface IView
	{
		/// <summary>Renders the specified view context by using the specified the writer object.</summary>
		/// <param name="viewContext">The view context.</param>
		/// <param name="writer">The writer object.</param>
		// Token: 0x06000298 RID: 664
		void Render(ViewContext viewContext, TextWriter writer);
	}
}
