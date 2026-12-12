using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace System.Web
{
	/// <summary>Provides methods that a derived task handler class can implement in order to process an asynchronous task.</summary>
	// Token: 0x0200004B RID: 75
	public abstract class HttpTaskAsyncHandler : IHttpAsyncHandler, IHttpHandler
	{
		/// <summary>When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.</summary>
		/// <returns>
		///     <see langword="true" /> if the handler can be reused; otherwise, <see langword="false" />.  The default is <see langword="false" />.</returns>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool IsReusable
		{
			get
			{
				return false;
			}
		}

		/// <summary>When overridden in a derived class, provides code that handles a synchronous task.</summary>
		/// <param name="context">The HTTP context.</param>
		/// <exception cref="T:System.NotSupportedException">The method is implemented but does not provide any default handling for synchronous tasks.</exception>
		// Token: 0x0600058A RID: 1418 RVA: 0x00007728 File Offset: 0x00005928
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void ProcessRequest(HttpContext context)
		{
			string @string = SR.GetString("HttpTaskAsyncHandler_CannotExecuteSynchronously", new object[] { base.GetType() });
			throw new NotSupportedException(@string);
		}

		/// <summary>When overridden in a derived class, provides code that handles an asynchronous task.</summary>
		/// <param name="context">The HTTP context.</param>
		/// <returns>The asynchronous task.</returns>
		// Token: 0x0600058B RID: 1419
		public abstract Task ProcessRequestAsync(HttpContext context);

		/// <summary>Initiates asynchronous processing of a task in an HTTP task handler.</summary>
		/// <param name="context">The HTTP context.</param>
		/// <param name="cb">The callback method to invoke when the method returns.</param>
		/// <param name="extraData">Additional data for processing the task.</param>
		/// <returns>An object that contains status data about the asynchronous operation.</returns>
		// Token: 0x0600058C RID: 1420 RVA: 0x00007758 File Offset: 0x00005958
		IAsyncResult IHttpAsyncHandler.BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
		{
			return TaskAsyncHelper.BeginTask(() => this.ProcessRequestAsync(context), cb, extraData);
		}

		/// <summary>Ends asynchronous processing of a task in an HTTP task handler.</summary>
		/// <param name="result">The status of the asynchronous operation.</param>
		// Token: 0x0600058D RID: 1421 RVA: 0x0000778C File Offset: 0x0000598C
		void IHttpAsyncHandler.EndProcessRequest(IAsyncResult result)
		{
			TaskAsyncHelper.EndTask(result);
		}
	}
}
