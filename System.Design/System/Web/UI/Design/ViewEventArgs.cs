using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.Design.IControlDesignerView.ViewEvent" /> event.</summary>
	// Token: 0x02000082 RID: 130
	public class ViewEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.ViewEventArgs" /> class for the type of view event on the design surface.</summary>
		/// <param name="eventType">The type of action that raised the event; used to initialize the <see cref="P:System.Web.UI.Design.ViewEventArgs.EventType" />.</param>
		/// <param name="region">The designer region that the action applies to; used to initialize the <see cref="P:System.Web.UI.Design.ViewEventArgs.Region" />.</param>
		/// <param name="eventArgs">The event arguments associated with <paramref name="eventType" />; used to initialize the <see cref="P:System.Web.UI.Design.ViewEventArgs.EventArgs" />.</param>
		// Token: 0x060003EE RID: 1006 RVA: 0x000131F1 File Offset: 0x000113F1
		public ViewEventArgs(ViewEvent eventType, DesignerRegion region, EventArgs eventArgs)
		{
			this._eventType = eventType;
			this._region = region;
			this._eventArgs = eventArgs;
		}

		/// <summary>Gets the event arguments that are associated with the action that raised the event.</summary>
		/// <returns>An <see cref="P:System.Web.UI.Design.ViewEventArgs.EventArgs" /> that contains additional event data that is specific to the type of event.</returns>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0001320E File Offset: 0x0001140E
		public EventArgs EventArgs
		{
			get
			{
				return this._eventArgs;
			}
		}

		/// <summary>Gets the type of action that raised the event.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.ViewEvent" /> that specifies the type of action that raised the event.</returns>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00013216 File Offset: 0x00011416
		public ViewEvent EventType
		{
			get
			{
				return this._eventType;
			}
		}

		/// <summary>Gets the designer region that the event applies to.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Design.DesignerRegion" /> that the action applies to.</returns>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0001321E File Offset: 0x0001141E
		public DesignerRegion Region
		{
			get
			{
				return this._region;
			}
		}

		// Token: 0x040001A7 RID: 423
		private DesignerRegion _region;

		// Token: 0x040001A8 RID: 424
		private EventArgs _eventArgs;

		// Token: 0x040001A9 RID: 425
		private ViewEvent _eventType;
	}
}
