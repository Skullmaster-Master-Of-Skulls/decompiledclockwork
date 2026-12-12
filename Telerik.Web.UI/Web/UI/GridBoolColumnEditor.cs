using System;

namespace Telerik.Web.UI
{
	/// <summary>This is a base class for all column editors for GridCheckBoxColumn.</summary>
	/// <remarks>It defines the base properties for controls that can edit boolean values.</remarks>
	// Token: 0x0200109A RID: 4250
	public abstract class GridBoolColumnEditor : GridColumnEditorBase
	{
		// Token: 0x0600ACBA RID: 44218 RVA: 0x0025205C File Offset: 0x0025025C
		public GridBoolColumnEditor()
		{
		}

		/// <summary>
		/// Gets or sets the value for each cell in a
		/// <strong>GridCheckBoxColumn</strong>.
		/// </summary>
		// Token: 0x170037D0 RID: 14288
		// (get) Token: 0x0600ACBB RID: 44219
		// (set) Token: 0x0600ACBC RID: 44220
		public abstract bool Value { get; set; }
	}
}
