using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides a type converter that retrieves a list of <see cref="T:System.Web.UI.WebControls.WebControl" /> controls in the current container.</summary>
	// Token: 0x02000374 RID: 884
	public class AssociatedControlConverter : ControlIDConverter
	{
		/// <summary>Indicates whether the provided control inherits from <see cref="T:System.Web.UI.WebControls.WebControl" />.</summary>
		/// <param name="control">The control instance to test whether it is a <see cref="T:System.Web.UI.WebControls.WebControl" />. </param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="control" /> inherits from the <see cref="T:System.Web.UI.WebControls.WebControl" /> class; otherwise, <see langword="false" />.</returns>
		// Token: 0x060028D2 RID: 10450 RVA: 0x0008405A File Offset: 0x0008225A
		protected override bool FilterControl(Control control)
		{
			return control is WebControl;
		}
	}
}
