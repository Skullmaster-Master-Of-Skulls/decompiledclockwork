using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This Class gets or sets the settings in the SiteMapListLayout.
	/// </summary>
	// Token: 0x02001ABD RID: 6845
	public class SiteMapListLayoutSetting : ObjectWithState
	{
		// Token: 0x060108FB RID: 67835 RVA: 0x003B1E82 File Offset: 0x003B0082
		public SiteMapListLayoutSetting(string keyPrefix, StateBag ownerViewState)
			: base(keyPrefix, ownerViewState)
		{
		}

		/// <summary>
		/// Gets or sets the number of columns to display on this level.
		/// </summary>
		/// <remarks>
		/// Specifies the number of columns which are displayed for a given level. For example, 
		/// if it set to 3, the nodes in the level are displayed in three columns.
		/// </remarks>
		// Token: 0x17005086 RID: 20614
		// (get) Token: 0x060108FC RID: 67836 RVA: 0x003B1E8C File Offset: 0x003B008C
		// (set) Token: 0x060108FD RID: 67837 RVA: 0x003B1EAD File Offset: 0x003B00AD
		[DefaultValue(1)]
		[NotifyParentProperty(true)]
		public int RepeatColumns
		{
			get
			{
				return (int)(base.ViewState["RepeatColumns"] ?? 1);
			}
			set
			{
				base.ViewState["RepeatColumns"] = Math.Max(value, 1);
			}
		}

		/// <summary>
		/// Gets or sets whether the columns are repeated vertically or horizontally
		/// </summary>
		/// <remarks>
		/// <para>When this property is set to <see cref="F:Telerik.Web.UI.SiteMapRepeatDirection.Vertical">Vertical</see>, 
		/// nodes are displayed vertically in columns from top to bottom, 
		/// and then left to right, until all nodes are rendered.
		/// </para>
		/// <para>
		/// When this property is set to <see cref="F:Telerik.Web.UI.SiteMapRepeatDirection.Horizontal">Horizontal</see>,
		/// nodes are displayed horizontally in rows from left to right, 
		/// then top to bottom, until all nodes are rendered.
		/// </para>
		/// </remarks>
		// Token: 0x17005087 RID: 20615
		// (get) Token: 0x060108FE RID: 67838 RVA: 0x003B1ECB File Offset: 0x003B00CB
		// (set) Token: 0x060108FF RID: 67839 RVA: 0x003B1EEC File Offset: 0x003B00EC
		[Description("Whether the columns are repeated vertically or horizontally")]
		[DefaultValue(SiteMapRepeatDirection.Horizontal)]
		[NotifyParentProperty(true)]
		public SiteMapRepeatDirection RepeatDirection
		{
			get
			{
				return (SiteMapRepeatDirection)(base.ViewState["RepeatDirection"] ?? SiteMapRepeatDirection.Horizontal);
			}
			set
			{
				base.ViewState["RepeatDirection"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the align rows.
		/// </summary>
		/// <value>The align rows.</value>
		// Token: 0x17005088 RID: 20616
		// (get) Token: 0x06010900 RID: 67840 RVA: 0x003B1F04 File Offset: 0x003B0104
		// (set) Token: 0x06010901 RID: 67841 RVA: 0x003B1F25 File Offset: 0x003B0125
		[DefaultValue(false)]
		[NotifyParentProperty(true)]
		public bool AlignRows
		{
			get
			{
				return (bool)(base.ViewState["AlignRows"] ?? false);
			}
			set
			{
				base.ViewState["AlignRows"] = value;
			}
		}
	}
}
