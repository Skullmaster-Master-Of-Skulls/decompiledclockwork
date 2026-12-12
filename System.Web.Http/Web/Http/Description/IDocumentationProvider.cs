using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.Description
{
	/// <summary> Defines the provider responsible for documenting the service. </summary>
	// Token: 0x020000C1 RID: 193
	public interface IDocumentationProvider
	{
		// Token: 0x06000475 RID: 1141
		string GetDocumentation(HttpControllerDescriptor controllerDescriptor);

		/// <summary> Gets the documentation based on <see cref="T:System.Web.Http.Controllers.HttpActionDescriptor" />. </summary>
		/// <returns>The documentation for the controller.</returns>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x06000476 RID: 1142
		string GetDocumentation(HttpActionDescriptor actionDescriptor);

		/// <summary> Gets the documentation based on <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" />. </summary>
		/// <returns>The documentation for the controller.</returns>
		/// <param name="parameterDescriptor">The parameter descriptor.</param>
		// Token: 0x06000477 RID: 1143
		string GetDocumentation(HttpParameterDescriptor parameterDescriptor);

		// Token: 0x06000478 RID: 1144
		string GetResponseDocumentation(HttpActionDescriptor actionDescriptor);
	}
}
