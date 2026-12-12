using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of free/busy information returned by a GetUserAvailability operation.
	/// </summary>
	// Token: 0x0200020D RID: 525
	public enum FreeBusyViewType
	{
		/// <summary>
		/// No view could be returned. This value cannot be specified in a call to GetUserAvailability.
		/// </summary>
		// Token: 0x04000E3B RID: 3643
		None,
		/// <summary>
		/// Represents an aggregated free/busy stream. In cross-forest scenarios in which the target user in one forest
		/// does not have an Availability service configured, the Availability service of the requestor retrieves the
		/// target user's free/busy information from the free/busy public folder. Because public folders only store
		/// free/busy information in merged form, MergedOnly is the only available information.
		/// </summary>
		// Token: 0x04000E3C RID: 3644
		MergedOnly,
		/// <summary>
		/// Represents the legacy status information: free, busy, tentative, and OOF. This also includes the start/end
		/// times of the appointments. This view is richer than the legacy free/busy view because individual meeting
		/// start and end times are provided instead of an aggregated free/busy stream.
		/// </summary>
		// Token: 0x04000E3D RID: 3645
		FreeBusy,
		/// <summary>
		/// Represents all the properties in FreeBusy with a stream of merged free/busy availability information.
		/// </summary>
		// Token: 0x04000E3E RID: 3646
		FreeBusyMerged,
		/// <summary>
		/// Represents the legacy status information: free, busy, tentative, and OOF; the start/end times of the
		/// appointments; and various properties of the appointment such as subject, location, and importance.
		/// This requested view will return the maximum amount of information for which the requesting user is privileged.
		/// If merged free/busy information only is available, as with requesting information for users in a Microsoft
		/// Exchange Server 2003 forest, MergedOnly will be returned. Otherwise, FreeBusy or Detailed will be returned.
		/// </summary>
		// Token: 0x04000E3F RID: 3647
		Detailed,
		/// <summary>
		/// Represents all the properties in Detailed with a stream of merged free/busy availability
		/// information. If only merged free/busy information is available, for example if the mailbox exists on a computer
		/// running Exchange 2003, MergedOnly will be returned. Otherwise, FreeBusyMerged or DetailedMerged will be returned.
		/// </summary>
		// Token: 0x04000E40 RID: 3648
		DetailedMerged
	}
}
