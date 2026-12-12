using System;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides access to get and set option values for a Windows Forms designer.</summary>
	// Token: 0x0200036E RID: 878
	public class WindowsFormsDesignerOptionService : DesignerOptionService
	{
		/// <summary>Gets the <see cref="T:System.Windows.Forms.Design.DesignerOptions" /> exposed by the <see cref="T:System.Windows.Forms.Design.WindowsFormsDesignerOptionService" />.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.Design.DesignerOptions" /> exposed by the <see cref="T:System.Windows.Forms.Design.WindowsFormsDesignerOptionService" />.</returns>
		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x060023F3 RID: 9203 RVA: 0x000E0478 File Offset: 0x000DE678
		public virtual DesignerOptions CompatibilityOptions
		{
			get
			{
				if (this._options == null)
				{
					this._options = new DesignerOptions();
				}
				return this._options;
			}
		}

		/// <summary>Populates a <see cref="T:System.ComponentModel.Design.DesignerOptionService.DesignerOptionCollection" />.</summary>
		/// <param name="options">The collection to populate.</param>
		// Token: 0x060023F4 RID: 9204 RVA: 0x000E0494 File Offset: 0x000DE694
		protected override void PopulateOptionCollection(DesignerOptionService.DesignerOptionCollection options)
		{
			if (options.Parent == null)
			{
				DesignerOptions compatibilityOptions = this.CompatibilityOptions;
				if (compatibilityOptions != null)
				{
					base.CreateOptionCollection(options, "DesignerOptions", compatibilityOptions);
				}
			}
		}

		// Token: 0x04001A45 RID: 6725
		private DesignerOptions _options;
	}
}
