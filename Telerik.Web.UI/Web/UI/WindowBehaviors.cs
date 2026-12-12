using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the behaviors of the RadWindow object
	/// </summary>
	// Token: 0x02001368 RID: 4968
	[Flags]
	public enum WindowBehaviors
	{
		/// <summary>
		/// No behavior is specified.
		/// </summary>
		/// <value>Numeric value: 0x0</value>
		// Token: 0x0400379B RID: 14235
		None = 0,
		/// <summary>
		/// The object can be resized.
		/// </summary>
		/// <value>Numeric value: 1</value>
		// Token: 0x0400379C RID: 14236
		Resize = 1,
		/// <summary>
		/// The object can be minimized.
		/// </summary>
		/// <value>Numeric value: 2</value>
		// Token: 0x0400379D RID: 14237
		Minimize = 2,
		/// <summary>
		/// The object can be closed.
		/// </summary>
		/// <value>Numeric value: 4</value>
		// Token: 0x0400379E RID: 14238
		Close = 4,
		/// <summary>
		/// The object can be pinned.
		/// </summary>
		/// <value>Numeric value: 8</value>
		// Token: 0x0400379F RID: 14239
		Pin = 8,
		/// <summary>
		/// The object can be maximized.
		/// </summary>
		/// <value>Numeric value: 16</value>
		// Token: 0x040037A0 RID: 14240
		Maximize = 16,
		/// <summary>
		/// The object can be moved.
		/// </summary>
		/// <value>Numeric value: 32</value>
		// Token: 0x040037A1 RID: 14241
		Move = 32,
		/// <summary>
		/// The object will have a reload button.
		/// </summary>
		/// <value>Numeric value: 64</value>
		// Token: 0x040037A2 RID: 14242
		Reload = 64,
		/// <summary>
		/// Default object behavior: all together.
		/// </summary>
		/// <value>(Minimize | Maximize | Close | Pin | Resize | Move | Reload)</value>
		// Token: 0x040037A3 RID: 14243
		Default = 127
	}
}
