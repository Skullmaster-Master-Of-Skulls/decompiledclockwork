using System;

namespace System.Web.UI.Design
{
	/// <summary>Represents the kind of event that has occurred on a view of a control at design time. This class cannot be inherited.</summary>
	// Token: 0x02000081 RID: 129
	public sealed class ViewEvent
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x0000362F File Offset: 0x0000182F
		private ViewEvent()
		{
		}

		/// <summary>Indicates that a view event was raised for a click on a designer region.</summary>
		// Token: 0x040001A4 RID: 420
		public static readonly ViewEvent Click = new ViewEvent();

		/// <summary>Indicates that a view event was raised for drawing a control on the design surface.</summary>
		// Token: 0x040001A5 RID: 421
		public static readonly ViewEvent Paint = new ViewEvent();

		/// <summary>Indicates that a view event was raised for changing the template mode of a control designer.</summary>
		// Token: 0x040001A6 RID: 422
		public static readonly ViewEvent TemplateModeChanged = new ViewEvent();
	}
}
