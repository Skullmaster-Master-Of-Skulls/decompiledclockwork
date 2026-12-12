using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DataBoundControl.CreatingModelDataSource" /> and <see cref="E:System.Web.UI.WebControls.Repeater.CreatingModelDataSource" /> events.</summary>
	// Token: 0x02000363 RID: 867
	public class CreatingModelDataSourceEventArgs : EventArgs
	{
		/// <summary>Gets or sets the <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> object.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> object.</returns>
		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x0600283D RID: 10301 RVA: 0x00082038 File Offset: 0x00080238
		// (set) Token: 0x0600283E RID: 10302 RVA: 0x00082040 File Offset: 0x00080240
		public ModelDataSource ModelDataSource { get; set; }
	}
}
