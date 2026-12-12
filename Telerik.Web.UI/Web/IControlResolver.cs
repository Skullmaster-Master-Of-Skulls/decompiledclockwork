using System;
using System.Web.UI;

namespace Telerik.Web
{
	/// <summary>
	/// Describes an object that can be used to resolve references to a control by its ID
	/// </summary>
	// Token: 0x02000007 RID: 7
	public interface IControlResolver
	{
		/// <summary>
		/// Resolves a reference to a control by its ID
		/// </summary>
		/// <param name="controlId"></param>
		/// <returns></returns>
		// Token: 0x06000035 RID: 53
		Control ResolveControl(string controlId);
	}
}
