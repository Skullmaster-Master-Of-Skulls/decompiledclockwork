using System;

namespace System.Web.Http.Controllers
{
	/// <summary>Defines the method for retrieval of action binding associated with parameter value.</summary>
	// Token: 0x020000ED RID: 237
	public interface IActionValueBinder
	{
		/// <summary>Gets the <see cref="T:System.Web.Http.Controllers.HttpActionBinding" />.</summary>
		/// <returns>A <see cref="T:System.Web.Http.Controllers.HttpActionBinding" /> object.</returns>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x060005F3 RID: 1523
		HttpActionBinding GetBinding(HttpActionDescriptor actionDescriptor);
	}
}
