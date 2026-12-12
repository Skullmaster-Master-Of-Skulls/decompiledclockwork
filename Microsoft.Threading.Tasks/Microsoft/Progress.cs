using System;
using System.Diagnostics.Contracts;
using System.Threading;

namespace Microsoft
{
	/// <summary>
	/// Provides an IProgress{T} that invokes callbacks for each reported progress value.
	/// </summary>
	/// <typeparam name="T">Specifies the type of the progress report value.</typeparam>
	/// <remarks>
	/// Any handler provided to the constructor or event handlers registered with
	/// the <see cref="E:Microsoft.Progress`1.ProgressChanged" /> event are invoked through a 
	/// <see cref="T:System.Threading.SynchronizationContext" /> instance captured
	/// when the instance is constructed.  If there is no current SynchronizationContext
	/// at the time of construction, the callbacks will be invoked on the ThreadPool.
	/// </remarks>
	// Token: 0x02000005 RID: 5
	public class Progress<T> : IProgress<T>
	{
		/// <summary>Initializes the <see cref="T:Microsoft.Progress`1" />.</summary>
		// Token: 0x0600000E RID: 14 RVA: 0x00002231 File Offset: 0x00000431
		public Progress()
		{
			this.m_synchronizationContext = SynchronizationContext.Current ?? ProgressStatics.DefaultContext;
			Contract.Assert(this.m_synchronizationContext != null, null);
			this.m_invokeHandlers = new SendOrPostCallback(this.InvokeHandlers);
		}

		/// <summary>Initializes the <see cref="T:Microsoft.Progress`1" /> with the specified callback.</summary>
		/// <param name="handler">
		/// A handler to invoke for each reported progress value.  This handler will be invoked
		/// in addition to any delegates registered with the <see cref="E:Microsoft.Progress`1.ProgressChanged" /> event.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="handler" /> is null (Nothing in Visual Basic).</exception>
		// Token: 0x0600000F RID: 15 RVA: 0x00002271 File Offset: 0x00000471
		public Progress(Action<T> handler)
			: this()
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.m_handler = handler;
		}

		/// <summary>Raised for each reported progress value.</summary>
		/// <remarks>
		/// Handlers registered with this event will be invoked on the 
		/// <see cref="T:System.Threading.SynchronizationContext" /> captured when the instance was constructed.
		/// </remarks>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000010 RID: 16 RVA: 0x00002290 File Offset: 0x00000490
		// (remove) Token: 0x06000011 RID: 17 RVA: 0x000022C8 File Offset: 0x000004C8
		public event ProgressEventHandler<T> ProgressChanged;

		/// <summary>Reports a progress change.</summary>
		/// <param name="value">The value of the updated progress.</param>
		// Token: 0x06000012 RID: 18 RVA: 0x00002300 File Offset: 0x00000500
		protected virtual void OnReport(T value)
		{
			Action<T> handler = this.m_handler;
			ProgressEventHandler<T> progressChanged = this.ProgressChanged;
			if (handler != null || progressChanged != null)
			{
				this.m_synchronizationContext.Post(this.m_invokeHandlers, value);
			}
		}

		/// <summary>Reports a progress change.</summary>
		/// <param name="value">The value of the updated progress.</param>
		// Token: 0x06000013 RID: 19 RVA: 0x00002338 File Offset: 0x00000538
		void IProgress<T>.Report(T value)
		{
			this.OnReport(value);
		}

		/// <summary>Invokes the action and event callbacks.</summary>
		/// <param name="state">The progress value.</param>
		// Token: 0x06000014 RID: 20 RVA: 0x00002344 File Offset: 0x00000544
		private void InvokeHandlers(object state)
		{
			T t = (T)((object)state);
			Action<T> handler = this.m_handler;
			ProgressEventHandler<T> progressChanged = this.ProgressChanged;
			if (handler != null)
			{
				handler.Invoke(t);
			}
			if (progressChanged != null)
			{
				progressChanged(this, t);
			}
		}

		/// <summary>The synchronization context captured upon construction.  This will never be null.</summary>
		// Token: 0x04000001 RID: 1
		private readonly SynchronizationContext m_synchronizationContext;

		/// <summary>The handler specified to the constructor.  This may be null.</summary>
		// Token: 0x04000002 RID: 2
		private readonly Action<T> m_handler;

		/// <summary>A cached delegate used to post invocation to the synchronization context.</summary>
		// Token: 0x04000003 RID: 3
		private readonly SendOrPostCallback m_invokeHandlers;
	}
}
