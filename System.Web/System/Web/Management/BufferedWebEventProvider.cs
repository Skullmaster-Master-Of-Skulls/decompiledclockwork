using System;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.Management
{
	/// <summary>Provides the base functionality for creating event providers that require buffering.</summary>
	// Token: 0x0200016D RID: 365
	public abstract class BufferedWebEventProvider : WebEventProvider
	{
		/// <summary>Sets the initial values for this object.</summary>
		/// <param name="name">The name used in the configuration file to identify this provider.</param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that specifies the attributes assigned for this provider in the configuration file.</param>
		// Token: 0x0600145E RID: 5214 RVA: 0x0003C5A8 File Offset: 0x0003A7A8
		public override void Initialize(string name, NameValueCollection config)
		{
			ProviderUtil.GetAndRemoveBooleanAttribute(config, "buffer", name, ref this._buffer);
			if (this._buffer)
			{
				ProviderUtil.GetAndRemoveRequiredNonEmptyStringAttribute(config, "bufferMode", name, ref this._bufferMode);
				this._webEventBuffer = new WebEventBuffer(this, this._bufferMode, new WebEventBufferFlushCallback(this.ProcessEventFlush));
			}
			else
			{
				ProviderUtil.GetAndRemoveStringAttribute(config, "bufferMode", name, ref this._bufferMode);
			}
			base.Initialize(name, config);
			ProviderUtil.CheckUnrecognizedAttributes(config, name);
		}

		/// <summary>Gets a value indicating whether the provider is in buffered mode.</summary>
		/// <returns>
		///     <see langword="true" /> if the provider is in buffered mode; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x0003C623 File Offset: 0x0003A823
		public bool UseBuffering
		{
			get
			{
				return this._buffer;
			}
		}

		/// <summary>Gets a value indicating the buffering mode used by the provider.</summary>
		/// <returns>The name of the buffering mode. </returns>
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x0003C62B File Offset: 0x0003A82B
		public string BufferMode
		{
			get
			{
				return this._bufferMode;
			}
		}

		/// <summary>Processes the event passed to the provider.</summary>
		/// <param name="eventRaised">The <see cref="T:System.Web.Management.WebBaseEvent" /> object to process.</param>
		// Token: 0x06001461 RID: 5217 RVA: 0x0003C634 File Offset: 0x0003A834
		public override void ProcessEvent(WebBaseEvent eventRaised)
		{
			if (this._buffer)
			{
				this._webEventBuffer.AddEvent(eventRaised);
				return;
			}
			WebEventBufferFlushInfo webEventBufferFlushInfo = new WebEventBufferFlushInfo(new WebBaseEventCollection(eventRaised), EventNotificationType.Unbuffered, 0, DateTime.MinValue, 0, 0);
			this.ProcessEventFlush(webEventBufferFlushInfo);
		}

		/// <summary>Processes the buffered events.</summary>
		/// <param name="flushInfo">A <see cref="T:System.Web.Management.WebEventBufferFlushInfo" /> that contains buffering information.</param>
		// Token: 0x06001462 RID: 5218
		public abstract void ProcessEventFlush(WebEventBufferFlushInfo flushInfo);

		/// <summary>Moves the events from the provider's buffer into the event log. </summary>
		// Token: 0x06001463 RID: 5219 RVA: 0x0003C672 File Offset: 0x0003A872
		public override void Flush()
		{
			if (this._buffer)
			{
				this._webEventBuffer.Flush(int.MaxValue, FlushCallReason.StaticFlush);
			}
		}

		/// <summary>Performs tasks associated with shutting down the provider.</summary>
		// Token: 0x06001464 RID: 5220 RVA: 0x0003C68D File Offset: 0x0003A88D
		public override void Shutdown()
		{
			if (this._webEventBuffer != null)
			{
				this._webEventBuffer.Shutdown();
			}
		}

		// Token: 0x04001534 RID: 5428
		private bool _buffer = true;

		// Token: 0x04001535 RID: 5429
		private string _bufferMode;

		// Token: 0x04001536 RID: 5430
		private WebEventBuffer _webEventBuffer;
	}
}
