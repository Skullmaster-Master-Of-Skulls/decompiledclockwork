using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Defines the styling mode for appointments.
	/// </summary>
	// Token: 0x020007E6 RID: 2022
	public enum AppointmentStyleMode
	{
		/// <summary>
		/// Appointments with set background or border color are rendered using the Simple style - without rounded corners or gradiented background.
		/// All others are rendered using their default style - with rounded corners and gradiented background.
		/// </summary>
		// Token: 0x04001229 RID: 4649
		Auto,
		/// <summary>
		/// Appointments are rendered using the simple style - without rounded corners or gradiented background.
		/// </summary>
		// Token: 0x0400122A RID: 4650
		Simple,
		/// <summary>
		/// Appointments rendered with rounded corners and gradiented background.
		/// Custom background and border colors are supported. Gradiented backgrounds for custom colors are not available in IE6.
		/// </summary>
		// Token: 0x0400122B RID: 4651
		Default
	}
}
