using System;
using System.ComponentModel;

namespace System.Data.Services.Client
{
	/// <summary>Used as the <see cref="T:System.EventArgs" /> class for the <see cref="E:System.Data.Services.Client.DataServiceCollection`1.LoadCompleted" /> event.Supported only by the WCF Data Services 5.0 client for Silverlight.</summary>
	// Token: 0x020000F6 RID: 246
	public sealed class LoadCompletedEventArgs : AsyncCompletedEventArgs
	{
		/// <summary>Constructor</summary>
		/// <param name="queryOperationResponse">The response for the Load operation. null when the operation didn't succeed.</param>
		/// <param name="error"><see cref="T:System.Exception" /> which represents the error if the Load operation failed. null if the operation
		/// didn't fail.</param>
		/// <remarks>This constructor doesn't allow creation of canceled event args.</remarks>
		// Token: 0x06000843 RID: 2115 RVA: 0x000232C4 File Offset: 0x000214C4
		internal LoadCompletedEventArgs(QueryOperationResponse queryOperationResponse, Exception error)
			: this(queryOperationResponse, error, false)
		{
		}

		/// <summary>Constructor</summary>
		/// <param name="queryOperationResponse">The response for the Load operation. null when the operation didn't succeed.</param>
		/// <param name="error"><see cref="T:System.Exception" /> which represents the error if the Load operation failed. null if the operation
		/// didn't fail.</param>
		/// <param name="cancelled">True, if the LoadAsync operation was cancelled, False otherwise.</param>
		/// <remarks>This constructor doesn't allow creation of canceled event args.</remarks>
		// Token: 0x06000844 RID: 2116 RVA: 0x000232CF File Offset: 0x000214CF
		internal LoadCompletedEventArgs(QueryOperationResponse queryOperationResponse, Exception error, bool cancelled)
			: base(error, cancelled, null)
		{
			this.queryOperationResponse = queryOperationResponse;
		}

		/// <summary>Gets the response to an asynchronous load operation.Supported only by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>A <see cref="T:System.Data.Services.Client.QueryOperationResponse" /> that represents the response to a load operation.</returns>
		/// <remarks>Accessing this property will throw exception if the Load operation failed
		/// or it was canceled.</remarks>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x000232E1 File Offset: 0x000214E1
		public QueryOperationResponse QueryOperationResponse
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.queryOperationResponse;
			}
		}

		/// <summary>The <see cref="P:System.Data.Services.Client.LoadCompletedEventArgs.QueryOperationResponse" /> which represents
		/// the response for the Load operation.</summary>
		/// <remarks>This field is non-null only when the Load operation was successfull.
		/// Otherwise it's null.</remarks>
		// Token: 0x040004E3 RID: 1251
		private QueryOperationResponse queryOperationResponse;
	}
}
