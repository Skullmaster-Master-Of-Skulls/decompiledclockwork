using System;
using System.Diagnostics.CodeAnalysis;

namespace Telerik.Web.UI
{
	/// <summary>
	/// An object of this type can be added as a TargetControl of the RadToolTipManager.
	/// </summary>
	// Token: 0x0200133E RID: 4926
	public class ToolTipTargetControl : StateManager
	{
		/// <summary>
		/// Generic constructor.
		/// </summary>
		// Token: 0x0600CD67 RID: 52583 RVA: 0x002DBD25 File Offset: 0x002D9F25
		public ToolTipTargetControl()
		{
		}

		/// <summary>
		/// Creates a new target control object based on the provided arguments.
		/// </summary>
		/// <param name="id">The server ID of the target control.</param>
		// Token: 0x0600CD68 RID: 52584 RVA: 0x002DBD2D File Offset: 0x002D9F2D
		public ToolTipTargetControl(string id)
			: this(id, false)
		{
		}

		/// <summary>
		/// Creates a new target control object based on the provided arguments.
		/// </summary>
		/// <param name="id">An ID (server or client) for the target control.</param>
		/// <param name="isClientID">A boolean value indicating whether a server or client ID was provided.</param>
		// Token: 0x0600CD69 RID: 52585 RVA: 0x002DBD37 File Offset: 0x002D9F37
		public ToolTipTargetControl(string id, bool isClientID)
			: this(id, "", isClientID)
		{
		}

		/// <summary>
		/// Creates a new target control object based on the provided arguments.
		/// </summary>
		/// <param name="id">The server ID of the target control.</param>
		/// <param name="val">An arbitrary value that can be used to provide additional information when loading the content.</param>
		// Token: 0x0600CD6A RID: 52586 RVA: 0x002DBD46 File Offset: 0x002D9F46
		public ToolTipTargetControl(string id, string val)
			: this(id, val, false)
		{
		}

		/// <summary>
		/// Creates a new target control object based on the provided arguments.
		/// </summary>
		/// <param name="id">An ID (server or client) for the target control.</param>
		/// <param name="val">An arbitrary value that can be used to provide additional information when loading the content.</param>
		/// <param name="isClientID">A boolean value indicating whether a server or client ID was provided.</param>
		// Token: 0x0600CD6B RID: 52587 RVA: 0x002DBD51 File Offset: 0x002D9F51
		[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
		public ToolTipTargetControl(string id, string val, bool isClientID)
		{
			this.TargetControlID = id;
			this.Value = val;
			this.IsClientID = isClientID;
		}

		/// <summary>
		/// A flag that indicates what type of ID (server/client) was provided.
		/// </summary>
		/// <value>A boolean flag.</value>
		/// <remarks> 
		/// Must be set according to the value of the <see cref="P:Telerik.Web.UI.ToolTipTargetControl.TargetControlID" /> property.
		/// Must be set to true if ClientID has been passed, otherwise to false.
		/// </remarks>
		// Token: 0x17004201 RID: 16897
		// (get) Token: 0x0600CD6C RID: 52588 RVA: 0x002DBD6E File Offset: 0x002D9F6E
		// (set) Token: 0x0600CD6D RID: 52589 RVA: 0x002DBD99 File Offset: 0x002D9F99
		public virtual bool IsClientID
		{
			get
			{
				return base.ViewState["IsClientID"] != null && (bool)base.ViewState["IsClientID"];
			}
			set
			{
				base.ViewState["IsClientID"] = value;
			}
		}

		/// <summary>
		/// The target control's ID.
		/// </summary>
		/// <value>A string that indicates the ID.</value>
		/// <remarks>
		/// According to the ID of the targeted control that you pass the <see cref="P:Telerik.Web.UI.ToolTipTargetControl.IsClientID" /> property must be set.
		/// If it is the server ID set it to false, if it is the ClientID - set it to true. In the case of dynamically created controls their ClientID is available only
		/// after they have been added to their container. In INaming container scenarios (e.g. grids) it is better to use the ClientID to avoid duplicates.
		/// </remarks>
		// Token: 0x17004202 RID: 16898
		// (get) Token: 0x0600CD6E RID: 52590 RVA: 0x002DBDB1 File Offset: 0x002D9FB1
		// (set) Token: 0x0600CD6F RID: 52591 RVA: 0x002DBDE0 File Offset: 0x002D9FE0
		public virtual string TargetControlID
		{
			get
			{
				if (base.ViewState["TargetControlID"] == null)
				{
					return string.Empty;
				}
				return (string)base.ViewState["TargetControlID"];
			}
			set
			{
				base.ViewState["TargetControlID"] = value;
			}
		}

		/// <summary>
		/// An arbitrary value that can be used to provide additional information when loading the content.
		/// </summary>
		/// <value>A string that is generated when adding the target control.</value>
		/// <remarks>It is passed as a field in the <see cref="T:Telerik.Web.UI.ToolTipUpdateEventArgs" /> object
		/// that is passed as event arguments to the OnAjaxUpdate event handler.</remarks>
		// Token: 0x17004203 RID: 16899
		// (get) Token: 0x0600CD70 RID: 52592 RVA: 0x002DBDF3 File Offset: 0x002D9FF3
		// (set) Token: 0x0600CD71 RID: 52593 RVA: 0x002DBE22 File Offset: 0x002DA022
		public virtual string Value
		{
			get
			{
				if (base.ViewState["Value"] == null)
				{
					return string.Empty;
				}
				return (string)base.ViewState["Value"];
			}
			set
			{
				base.ViewState["Value"] = value;
			}
		}
	}
}
