using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Defines the contract a control implements to act as a configuration control for a transformer in a Web Parts connection.</summary>
	// Token: 0x02000542 RID: 1346
	public interface ITransformerConfigurationControl
	{
		/// <summary>Occurs when transformer configuration is not completed.</summary>
		// Token: 0x1400010E RID: 270
		// (add) Token: 0x060044C1 RID: 17601
		// (remove) Token: 0x060044C2 RID: 17602
		event EventHandler Cancelled;

		/// <summary>Occurs when transformer configuration is successfully completed. </summary>
		// Token: 0x1400010F RID: 271
		// (add) Token: 0x060044C3 RID: 17603
		// (remove) Token: 0x060044C4 RID: 17604
		event EventHandler Succeeded;
	}
}
