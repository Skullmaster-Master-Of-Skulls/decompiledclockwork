using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>A special column type for the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control that contains the <see langword="Edit" /> buttons for editing data items in each row.</summary>
	// Token: 0x020003EE RID: 1006
	public class EditCommandColumn : DataGridColumn
	{
		/// <summary>Gets or sets the button type for the column.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonColumnType" /> values. The default value is <see langword="LinkButton" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified button type is not one of the <see cref="T:System.Web.UI.WebControls.ButtonColumnType" /> values. </exception>
		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06003095 RID: 12437 RVA: 0x0009E680 File Offset: 0x0009C880
		// (set) Token: 0x06003096 RID: 12438 RVA: 0x00087F55 File Offset: 0x00086155
		[DefaultValue(ButtonColumnType.LinkButton)]
		public virtual ButtonColumnType ButtonType
		{
			get
			{
				object obj = base.ViewState["ButtonType"];
				if (obj != null)
				{
					return (ButtonColumnType)obj;
				}
				return ButtonColumnType.LinkButton;
			}
			set
			{
				if (value < ButtonColumnType.LinkButton || value > ButtonColumnType.PushButton)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["ButtonType"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the text to display for the <see langword="Cancel" /> command button in the <see cref="T:System.Web.UI.WebControls.EditCommandColumn" />.</summary>
		/// <returns>The caption to display for the <see langword="Cancel" /> command button in the <see cref="T:System.Web.UI.WebControls.EditCommandColumn" />.</returns>
		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06003097 RID: 12439 RVA: 0x0009E6AC File Offset: 0x0009C8AC
		// (set) Token: 0x06003098 RID: 12440 RVA: 0x0009E6D9 File Offset: 0x0009C8D9
		[Localizable(true)]
		[DefaultValue("")]
		public virtual string CancelText
		{
			get
			{
				object obj = base.ViewState["CancelText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["CancelText"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when an <see langword="Update" /> button in the <see cref="T:System.Web.UI.WebControls.EditCommandColumn" /> object is clicked.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when an <see langword="Update" /> button in the <see cref="T:System.Web.UI.WebControls.EditCommandColumn" /> is clicked; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06003099 RID: 12441 RVA: 0x0009E6F4 File Offset: 0x0009C8F4
		// (set) Token: 0x0600309A RID: 12442 RVA: 0x00087FB1 File Offset: 0x000861B1
		[DefaultValue(true)]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = base.ViewState["CausesValidation"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["CausesValidation"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the text to display for the <see langword="Edit" /> button in the <see cref="T:System.Web.UI.WebControls.EditCommandColumn" />.</summary>
		/// <returns>The caption to display for the <see langword="Edit" /> button in the <see cref="T:System.Web.UI.WebControls.EditCommandColumn" />.</returns>
		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x0009E720 File Offset: 0x0009C920
		// (set) Token: 0x0600309C RID: 12444 RVA: 0x0009E74D File Offset: 0x0009C94D
		[Localizable(true)]
		[DefaultValue("")]
		public virtual string EditText
		{
			get
			{
				object obj = base.ViewState["EditText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["EditText"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the text to display for the <see langword="Update" /> command button in the <see cref="T:System.Web.UI.WebControls.EditCommandColumn" />.</summary>
		/// <returns>The caption to display for the <see langword="Update" /> command button in the <see cref="T:System.Web.UI.WebControls.EditCommandColumn" />.</returns>
		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x0600309D RID: 12445 RVA: 0x0009E768 File Offset: 0x0009C968
		// (set) Token: 0x0600309E RID: 12446 RVA: 0x0009E795 File Offset: 0x0009C995
		[Localizable(true)]
		[DefaultValue("")]
		public virtual string UpdateText
		{
			get
			{
				object obj = base.ViewState["UpdateText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["UpdateText"] = value;
				this.OnColumnChanged();
			}
		}

		/// <summary>Gets or sets the group of validation controls for which the <see cref="T:System.Web.UI.WebControls.EditCommandColumn" /> object causes validation when it posts back to the server.</summary>
		/// <returns>The group of validation controls for which the Update button in an <see cref="T:System.Web.UI.WebControls.EditCommandColumn" /> causes validation when it posts back to the server. The default is an empty string ("").</returns>
		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x0600309F RID: 12447 RVA: 0x0009E7B0 File Offset: 0x0009C9B0
		// (set) Token: 0x060030A0 RID: 12448 RVA: 0x0008811D File Offset: 0x0008631D
		[DefaultValue("")]
		public virtual string ValidationGroup
		{
			get
			{
				object obj = base.ViewState["ValidationGroup"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ValidationGroup"] = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x0009E7E0 File Offset: 0x0009C9E0
		private void AddButtonToCell(TableCell cell, string commandName, string buttonText, bool causesValidation, string validationGroup)
		{
			ControlCollection controls = cell.Controls;
			WebControl webControl;
			if (this.ButtonType == ButtonColumnType.LinkButton)
			{
				LinkButton linkButton = new DataGridLinkButton();
				webControl = linkButton;
				linkButton.CommandName = commandName;
				linkButton.Text = buttonText;
				linkButton.CausesValidation = causesValidation;
				linkButton.ValidationGroup = validationGroup;
			}
			else
			{
				Button button = new Button();
				webControl = button;
				button.CommandName = commandName;
				button.Text = buttonText;
				button.CausesValidation = causesValidation;
				button.ValidationGroup = validationGroup;
			}
			controls.Add(webControl);
		}

		/// <summary>Initializes a cell within the column.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.TableCell" /> that contains information about the cell to initialize. </param>
		/// <param name="columnIndex">The column number where the cell is located. </param>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values. </param>
		// Token: 0x060030A2 RID: 12450 RVA: 0x0009E85C File Offset: 0x0009CA5C
		public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			base.InitializeCell(cell, columnIndex, itemType);
			bool causesValidation = this.CausesValidation;
			if (itemType != ListItemType.Header && itemType != ListItemType.Footer)
			{
				if (itemType == ListItemType.EditItem)
				{
					ControlCollection controls = cell.Controls;
					this.AddButtonToCell(cell, "Update", this.UpdateText, causesValidation, this.ValidationGroup);
					LiteralControl literalControl = new LiteralControl("&nbsp;");
					controls.Add(literalControl);
					this.AddButtonToCell(cell, "Cancel", this.CancelText, false, string.Empty);
					return;
				}
				this.AddButtonToCell(cell, "Edit", this.EditText, false, string.Empty);
			}
		}
	}
}
