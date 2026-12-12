using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;input type=reset&gt;" /> element on the server.</summary>
	// Token: 0x02000353 RID: 851
	[DefaultEvent("")]
	[SupportsEventValidation]
	public class HtmlInputReset : HtmlInputButton
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputReset" /> class using default values.</summary>
		// Token: 0x0600272E RID: 10030 RVA: 0x0007F993 File Offset: 0x0007DB93
		public HtmlInputReset()
			: base("reset")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputReset" /> class using the specified input type.</summary>
		/// <param name="type">The input type.</param>
		// Token: 0x0600272F RID: 10031 RVA: 0x0007F9A0 File Offset: 0x0007DBA0
		public HtmlInputReset(string type)
			: base(type)
		{
		}

		/// <summary>Gets or sets a value that indicates whether validation is performed when the <see cref="T:System.Web.UI.HtmlControls.HtmlInputReset" /> control is clicked. </summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.HtmlControls.HtmlInputReset" /> control is clicked; otherwise, <see langword="false" />. The default value is <see langword="true" />. </returns>
		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06002730 RID: 10032 RVA: 0x0007F9A9 File Offset: 0x0007DBA9
		// (set) Token: 0x06002731 RID: 10033 RVA: 0x0007F9B1 File Offset: 0x0007DBB1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool CausesValidation
		{
			get
			{
				return base.CausesValidation;
			}
			set
			{
				base.CausesValidation = value;
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.HtmlControls.HtmlInputReset" /> control causes validation when it posts back to the server. </summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.HtmlControls.HtmlInputReset" /> control causes validation when it posts back to the server. The default value is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06002732 RID: 10034 RVA: 0x0007F9BA File Offset: 0x0007DBBA
		// (set) Token: 0x06002733 RID: 10035 RVA: 0x0007F9C2 File Offset: 0x0007DBC2
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ValidationGroup
		{
			get
			{
				return base.ValidationGroup;
			}
			set
			{
				base.ValidationGroup = value;
			}
		}

		/// <summary>Occurs when an <see cref="T:System.Web.UI.HtmlControls.HtmlInputReset" /> control is clicked on the Web page. </summary>
		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06002734 RID: 10036 RVA: 0x0007F9CB File Offset: 0x0007DBCB
		// (remove) Token: 0x06002735 RID: 10037 RVA: 0x0007F9D4 File Offset: 0x0007DBD4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ServerClick
		{
			add
			{
				base.ServerClick += value;
			}
			remove
			{
				base.ServerClick -= value;
			}
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x00006164 File Offset: 0x00004364
		internal override void RenderAttributesInternal(HtmlTextWriter writer)
		{
		}
	}
}
