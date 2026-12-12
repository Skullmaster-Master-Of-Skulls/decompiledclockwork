using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Defines the methods, properties, and events for all HTML server control elements not represented by a specific .NET Framework class.</summary>
	// Token: 0x02000346 RID: 838
	[ConstructorNeedsTag(true)]
	public class HtmlGenericControl : HtmlContainerControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlGenericControl" /> class with default values.</summary>
		// Token: 0x0600269C RID: 9884 RVA: 0x0007E6FC File Offset: 0x0007C8FC
		public HtmlGenericControl()
			: this("span")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlGenericControl" /> class with the specified tag.</summary>
		/// <param name="tag">The name of the element for which this instance of the class is created. </param>
		// Token: 0x0600269D RID: 9885 RVA: 0x0007E709 File Offset: 0x0007C909
		public HtmlGenericControl(string tag)
		{
			if (tag == null)
			{
				tag = string.Empty;
			}
			this._tagName = tag;
		}

		/// <summary>Gets or sets the name of the HTML element represented by the <see cref="T:System.Web.UI.HtmlControls.HtmlGenericControl" /> control.</summary>
		/// <returns>The tag name of an element.</returns>
		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x0600269E RID: 9886 RVA: 0x0007E580 File Offset: 0x0007C780
		// (set) Token: 0x0600269F RID: 9887 RVA: 0x0007E722 File Offset: 0x0007C922
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new string TagName
		{
			get
			{
				return this._tagName;
			}
			set
			{
				this._tagName = value;
			}
		}
	}
}
