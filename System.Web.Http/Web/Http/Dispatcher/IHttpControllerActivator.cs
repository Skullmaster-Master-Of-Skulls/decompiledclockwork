using System;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.Dispatcher
{
	/// <summary>Defines the methods that are required for an <see cref="T:System.Web.Http.Dispatcher.IHttpControllerActivator" />.</summary>
	// Token: 0x020000DB RID: 219
	public interface IHttpControllerActivator
	{
		/// <summary>Creates an <see cref="T:System.Web.Http.Controllers.IHttpController" /> object.</summary>
		/// <returns>An <see cref="T:System.Web.Http.Controllers.IHttpController" /> object.</returns>
		/// <param name="request">The message request.</param>
		/// <param name="controllerDescriptor">The HTTP controller descriptor.</param>
		/// <param name="controllerType">The type of the controller.</param>
		// Token: 0x06000549 RID: 1353
		IHttpController Create(HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, Type controllerType);
	}
}
