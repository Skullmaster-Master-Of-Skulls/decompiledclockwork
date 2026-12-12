using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Allows Web Parts controls to track the specific phases of the personalization load and save process.</summary>
	// Token: 0x02000541 RID: 1345
	public interface ITrackingPersonalizable
	{
		/// <summary>Indicates whether the control tracks the status of its changes.</summary>
		/// <returns>
		///     <see langword="true" /> if the Web Parts control is responsible for determining when the control is considered changed ("dirty"); otherwise, <see langword="false" />.</returns>
		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x060044BC RID: 17596
		bool TracksChanges { get; }

		/// <summary>Represents the beginning of the load phase for personalization information. </summary>
		// Token: 0x060044BD RID: 17597
		void BeginLoad();

		/// <summary>Represents the phase prior to extracting personalization data from a control. </summary>
		// Token: 0x060044BE RID: 17598
		void BeginSave();

		/// <summary>Represents the phase after personalization data has been applied to a control. </summary>
		// Token: 0x060044BF RID: 17599
		void EndLoad();

		/// <summary>Represents the phase after personalization data has been extracted from a control. </summary>
		// Token: 0x060044C0 RID: 17600
		void EndSave();
	}
}
