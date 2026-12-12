using System;
using System.Net.Http;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Dispatcher
{
	/// <summary>Represents a default implementation of an <see cref="T:System.Web.Http.Dispatcher.IHttpControllerActivator" />. A different implementation can be registered via the <see cref="T:System.Web.Http.Services.DependencyResolver" />. We optimize for the case where we have an <see cref="T:System.Web.Http.Controllers.ApiControllerActionInvoker" />  instance per <see cref="T:System.Web.Http.Controllers.HttpControllerDescriptor" /> instance but can support cases where there are many <see cref="T:System.Web.Http.Controllers.HttpControllerDescriptor" /> instances for one <see cref="T:System.Web.Http.Controllers.ApiControllerActionInvoker" />  as well. In the latter case the lookup is slightly slower because it goes through the <see cref="P:HttpControllerDescriptor.Properties" /> dictionary. </summary>
	// Token: 0x020000DC RID: 220
	public class DefaultHttpControllerActivator : IHttpControllerActivator
	{
		/// <summary> Creates the <see cref="T:System.Web.Http.Controllers.IHttpController" /> specified by <paramref name="controllerType" /> using the given <paramref name="request" />.</summary>
		/// <returns>An instance of type <paramref name="controllerType" />.</returns>
		/// <param name="request">The request message.</param>
		/// <param name="controllerDescriptor">The controller descriptor.</param>
		/// <param name="controllerType">The type of the controller.</param>
		// Token: 0x0600054A RID: 1354 RVA: 0x00011320 File Offset: 0x0000F520
		public IHttpController Create(HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, Type controllerType)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (controllerDescriptor == null)
			{
				throw Error.ArgumentNull("controllerDescriptor");
			}
			if (controllerType == null)
			{
				throw Error.ArgumentNull("controllerType");
			}
			IHttpController httpController;
			try
			{
				Func<IHttpController> func;
				object obj;
				if (this._fastCache == null)
				{
					IHttpController instanceOrActivator = DefaultHttpControllerActivator.GetInstanceOrActivator(request, controllerType, out func);
					if (instanceOrActivator != null)
					{
						return instanceOrActivator;
					}
					Tuple<HttpControllerDescriptor, Func<IHttpController>> tuple = Tuple.Create<HttpControllerDescriptor, Func<IHttpController>>(controllerDescriptor, func);
					Interlocked.CompareExchange<Tuple<HttpControllerDescriptor, Func<IHttpController>>>(ref this._fastCache, tuple, null);
				}
				else if (this._fastCache.Item1 == controllerDescriptor)
				{
					func = this._fastCache.Item2;
				}
				else if (controllerDescriptor.Properties.TryGetValue(this._cacheKey, out obj))
				{
					func = (Func<IHttpController>)obj;
				}
				else
				{
					IHttpController instanceOrActivator2 = DefaultHttpControllerActivator.GetInstanceOrActivator(request, controllerType, out func);
					if (instanceOrActivator2 != null)
					{
						return instanceOrActivator2;
					}
					controllerDescriptor.Properties.TryAdd(this._cacheKey, func);
				}
				httpController = func();
			}
			catch (Exception ex)
			{
				throw Error.InvalidOperation(ex, SRResources.DefaultControllerFactory_ErrorCreatingController, new object[] { controllerType.Name });
			}
			return httpController;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00011434 File Offset: 0x0000F634
		private static IHttpController GetInstanceOrActivator(HttpRequestMessage request, Type controllerType, out Func<IHttpController> activator)
		{
			IHttpController httpController = (IHttpController)request.GetDependencyScope().GetService(controllerType);
			if (httpController != null)
			{
				activator = null;
				return httpController;
			}
			activator = TypeActivator.Create<IHttpController>(controllerType);
			return null;
		}

		// Token: 0x04000186 RID: 390
		private Tuple<HttpControllerDescriptor, Func<IHttpController>> _fastCache;

		// Token: 0x04000187 RID: 391
		private object _cacheKey = new object();
	}
}
