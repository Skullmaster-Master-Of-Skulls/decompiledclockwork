using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc.Async
{
	/// <summary>Provides information about an asynchronous action method, such as its name, controller, parameters, attributes, and filters.</summary>
	// Token: 0x0200005B RID: 91
	public abstract class AsyncActionDescriptor : ActionDescriptor
	{
		/// <summary>Invokes the asynchronous action method by using the specified parameters and controller context.</summary>
		/// <returns>An object that contains the result of an asynchronous call.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="parameters">The parameters of the action method.</param>
		/// <param name="callback">The callback method.</param>
		/// <param name="state">An object that contains information to be used by the callback method. This parameter can be null.</param>
		// Token: 0x06000253 RID: 595
		public abstract IAsyncResult BeginExecute(ControllerContext controllerContext, IDictionary<string, object> parameters, AsyncCallback callback, object state);

		/// <summary>Returns the result of an asynchronous operation.</summary>
		/// <returns>The result of an asynchronous operation.</returns>
		/// <param name="asyncResult">An object that represents the status of an asynchronous operation.</param>
		// Token: 0x06000254 RID: 596
		public abstract object EndExecute(IAsyncResult asyncResult);

		/// <summary>Executes the asynchronous action method by using the specified parameters and controller context.</summary>
		/// <returns>The result of executing the asynchronous action method.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="parameters">The parameters of the action method.</param>
		// Token: 0x06000255 RID: 597 RVA: 0x00008194 File Offset: 0x00006394
		public override object Execute(ControllerContext controllerContext, IDictionary<string, object> parameters)
		{
			string text = string.Format(CultureInfo.CurrentCulture, MvcResources.AsyncActionDescriptor_CannotExecuteSynchronously, new object[] { this.ActionName });
			throw new InvalidOperationException(text);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x000081C8 File Offset: 0x000063C8
		internal static AsyncManager GetAsyncManager(ControllerBase controller)
		{
			IAsyncManagerContainer asyncManagerContainer = controller as IAsyncManagerContainer;
			if (asyncManagerContainer == null)
			{
				throw Error.AsyncCommon_ControllerMustImplementIAsyncManagerContainer(controller.GetType());
			}
			return asyncManagerContainer.AsyncManager;
		}
	}
}
