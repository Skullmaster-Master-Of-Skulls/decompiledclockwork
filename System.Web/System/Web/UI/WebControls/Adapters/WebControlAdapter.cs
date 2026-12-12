using System;
using System.Web.UI.Adapters;

namespace System.Web.UI.WebControls.Adapters
{
	/// <summary>Customizes rendering for the Web control to which the control adapter is attached, to modify the default markup or behavior for specific browsers.</summary>
	// Token: 0x020005C1 RID: 1473
	public class WebControlAdapter : ControlAdapter
	{
		/// <summary>Gets a reference to the Web control to which this control adapter is attached.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebControl" /> to which this <see cref="T:System.Web.UI.WebControls.Adapters.WebControlAdapter" /> is attached.</returns>
		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x06004AAF RID: 19119 RVA: 0x000F8D7B File Offset: 0x000F6F7B
		protected new WebControl Control
		{
			get
			{
				return (WebControl)base.Control;
			}
		}

		/// <summary>Gets a value indicating whether the Web control and all its parent controls are enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the associated <see cref="T:System.Web.UI.WebControls.WebControl" /> and all its parent controls are enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x06004AB0 RID: 19120 RVA: 0x000F8D88 File Offset: 0x000F6F88
		protected bool IsEnabled
		{
			get
			{
				return this.Control.IsEnabled;
			}
		}

		/// <summary>Creates the beginning tag for the Web control in the markup that is transmitted to the target browser.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		// Token: 0x06004AB1 RID: 19121 RVA: 0x000F8D95 File Offset: 0x000F6F95
		protected virtual void RenderBeginTag(HtmlTextWriter writer)
		{
			this.Control.RenderBeginTag(writer);
		}

		/// <summary>Creates the ending tag for the Web control in the markup that is transmitted to the target browser.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		// Token: 0x06004AB2 RID: 19122 RVA: 0x000F8DA3 File Offset: 0x000F6FA3
		protected virtual void RenderEndTag(HtmlTextWriter writer)
		{
			this.Control.RenderEndTag(writer);
		}

		/// <summary>Generates the target-specific inner markup for the Web control to which the control adapter is attached.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		// Token: 0x06004AB3 RID: 19123 RVA: 0x000F8DB1 File Offset: 0x000F6FB1
		protected virtual void RenderContents(HtmlTextWriter writer)
		{
			this.Control.RenderContents(writer);
		}

		/// <summary>Generates the target-specific markup for the control to which the control adapter is attached.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		// Token: 0x06004AB4 RID: 19124 RVA: 0x000F8DBF File Offset: 0x000F6FBF
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderBeginTag(writer);
			this.RenderContents(writer);
			this.RenderEndTag(writer);
		}
	}
}
