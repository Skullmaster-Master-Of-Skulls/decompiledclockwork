using System;
using System.Collections.Generic;
using System.IO;

namespace System.Web.UI
{
	/// <summary>Provides the abstract base class for an object that monitors as controls are rendering during a page request.</summary>
	// Token: 0x020002F4 RID: 756
	public abstract class RenderTraceListener
	{
		/// <summary>Gets a list of functions that are called to instantiate <see cref="T:System.Web.UI.RenderTraceListener" /> objects for each request.</summary>
		/// <returns>A list of functions that are called to instantiate <see cref="T:System.Web.UI.RenderTraceListener" /> objects for each request.</returns>
		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06002307 RID: 8967 RVA: 0x0007208D File Offset: 0x0007028D
		public static IList<Func<RenderTraceListener>> ListenerFactories
		{
			get
			{
				if (RenderTraceListener._factories == null)
				{
					RenderTraceListener._factories = new List<Func<RenderTraceListener>>();
				}
				return RenderTraceListener._factories;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06002308 RID: 8968 RVA: 0x000720A8 File Offset: 0x000702A8
		internal static RenderTraceListener CurrentListeners
		{
			get
			{
				if (RenderTraceListener._factories != null && HttpContext.Current != null)
				{
					RenderTraceListener renderTraceListener = HttpContext.Current.Items[typeof(RenderTraceListener)] as RenderTraceListener;
					if (renderTraceListener == null)
					{
						renderTraceListener = RenderTraceListener.CreateListener(HttpContext.Current);
						HttpContext.Current.Items[typeof(RenderTraceListener)] = renderTraceListener;
					}
					return renderTraceListener;
				}
				return RenderTraceListener._nullListener;
			}
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x00072114 File Offset: 0x00070314
		private static RenderTraceListener CreateListener(HttpContext context)
		{
			List<RenderTraceListener> list = new List<RenderTraceListener>();
			foreach (Func<RenderTraceListener> func in RenderTraceListener._factories)
			{
				RenderTraceListener renderTraceListener = func();
				if (renderTraceListener != null)
				{
					list.Add(renderTraceListener);
				}
			}
			RenderTraceListener.RenderTraceListenerList renderTraceListenerList = new RenderTraceListener.RenderTraceListenerList(list);
			renderTraceListenerList.Initialize(context);
			return renderTraceListenerList;
		}

		/// <summary>Initializes the listener objects.</summary>
		/// <param name="context">The HTTP-specific information about an individual HTTP request.</param>
		// Token: 0x0600230A RID: 8970 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void Initialize(HttpContext context)
		{
		}

		/// <summary>Associates a data object with either the controls or other object that will be rendered.</summary>
		/// <param name="tracedObject">The object to be traced.</param>
		/// <param name="traceDataKey">The key field of a record in a data-bound control.</param>
		/// <param name="traceDataValue">The value of the extracted data.</param>
		// Token: 0x0600230B RID: 8971 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void SetTraceData(object tracedObject, object traceDataKey, object traceDataValue)
		{
		}

		/// <summary>Associates the trace data from one object to another object.</summary>
		/// <param name="source">The object from which to share trace data.</param>
		/// <param name="destination">The object to which trace data is shared. </param>
		// Token: 0x0600230C RID: 8972 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ShareTraceData(object source, object destination)
		{
		}

		/// <summary>Called when an object is about to be rendered.</summary>
		/// <param name="writer">An object that can write a sequential series of characters.</param>
		/// <param name="renderedObject">The rendered object.</param>
		// Token: 0x0600230D RID: 8973 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void BeginRendering(TextWriter writer, object renderedObject)
		{
		}

		/// <summary>Called when an object is finished rendering.</summary>
		/// <param name="writer">An object that can write a sequential series of characters.</param>
		/// <param name="renderedObject">The rendered object.</param>
		// Token: 0x0600230E RID: 8974 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void EndRendering(TextWriter writer, object renderedObject)
		{
		}

		// Token: 0x04001C97 RID: 7319
		private static readonly RenderTraceListener _nullListener = new RenderTraceListener.NullRenderTraceListener();

		// Token: 0x04001C98 RID: 7320
		private static List<Func<RenderTraceListener>> _factories;

		// Token: 0x02000981 RID: 2433
		private sealed class NullRenderTraceListener : RenderTraceListener
		{
		}

		// Token: 0x02000982 RID: 2434
		private sealed class RenderTraceListenerList : RenderTraceListener
		{
			// Token: 0x06006A35 RID: 27189 RVA: 0x0017B494 File Offset: 0x00179694
			internal RenderTraceListenerList(List<RenderTraceListener> listeners)
			{
				this._listeners = listeners;
			}

			// Token: 0x06006A36 RID: 27190 RVA: 0x0017B4A4 File Offset: 0x001796A4
			public override void Initialize(HttpContext context)
			{
				foreach (RenderTraceListener renderTraceListener in this._listeners)
				{
					renderTraceListener.Initialize(context);
				}
			}

			// Token: 0x06006A37 RID: 27191 RVA: 0x0017B4F8 File Offset: 0x001796F8
			public override void SetTraceData(object tracedObject, object traceDataKey, object traceDataValue)
			{
				foreach (RenderTraceListener renderTraceListener in this._listeners)
				{
					renderTraceListener.SetTraceData(tracedObject, traceDataKey, traceDataValue);
				}
			}

			// Token: 0x06006A38 RID: 27192 RVA: 0x0017B550 File Offset: 0x00179750
			public override void ShareTraceData(object source, object destination)
			{
				foreach (RenderTraceListener renderTraceListener in this._listeners)
				{
					renderTraceListener.ShareTraceData(source, destination);
				}
			}

			// Token: 0x06006A39 RID: 27193 RVA: 0x0017B5A4 File Offset: 0x001797A4
			public override void BeginRendering(TextWriter writer, object renderedObject)
			{
				foreach (RenderTraceListener renderTraceListener in this._listeners)
				{
					renderTraceListener.BeginRendering(writer, renderedObject);
				}
			}

			// Token: 0x06006A3A RID: 27194 RVA: 0x0017B5F8 File Offset: 0x001797F8
			public override void EndRendering(TextWriter writer, object renderedObject)
			{
				for (int i = this._listeners.Count - 1; i >= 0; i--)
				{
					this._listeners[i].EndRendering(writer, renderedObject);
				}
			}

			// Token: 0x040038B2 RID: 14514
			private readonly List<RenderTraceListener> _listeners;
		}
	}
}
