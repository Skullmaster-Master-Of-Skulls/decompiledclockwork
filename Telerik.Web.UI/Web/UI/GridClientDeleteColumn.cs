using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A special type of GridButtonColumn, including a delete buttons in each row. It
	/// provides the functionality of erasing records client-side, without making a round trip
	/// to the server.
	/// </summary>
	/// <remarks>
	/// 	<para>This optimizes the performance and the source data is automatically refreshed
	///     on the subsequent post to the server. The user experience is improved because the
	///     delete action is done client-side and the table presentation is updated
	///     immediately.</para>
	/// 	<para>Its <b>ConfirmText</b> property can be assigned like with the default
	///     GridButtonColumn showing a dialog which allows the user to cancel the
	///     action.</para>
	/// </remarks>
	/// <example>
	/// 	<pre>
	/// &lt;radG:GridClientDeleteColumn ConfirmText="Are you sure you want to delete the selected row?" HeaderStyle-Width="35px" ButtonType="ImageButton" ImageUrl="~/RadControls/Grid/Skins/WebBlue/Delete.gif" /&gt;
	///     </pre>
	/// </example>
	/// <seealso cref="!:grdClientSideDelete.html" cat="RadGrid Manual">Client-side delete feature</seealso>
	/// <seealso cref="!:grdColumnTypes.html" cat="RadGrid Manual">Grid column types</seealso>
	/// <seealso cref="!:http://www.telerik.com/demos/aspnet/Grid/Examples/Client/ClientDelete/DefaultCS.aspx" cat="Online demos">Client-side delete</seealso>
	/// <seealso cref="!:http://www.telerik.com/demos/aspnet/Grid/Examples/Programming/WebGrid/DefaultCS.aspx" cat="Online demos">Web Grid</seealso>
	// Token: 0x020010AA RID: 4266
	public class GridClientDeleteColumn : GridButtonColumn
	{
		// Token: 0x0600ADBC RID: 44476 RVA: 0x0025771F File Offset: 0x0025591F
		[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
		public GridClientDeleteColumn()
		{
		}

		/// <summary>
		/// Gets the value determining if the column is selectable.
		/// </summary>
		/// <value>The value determining if the column is selectable.</value>
		// Token: 0x17003826 RID: 14374
		// (get) Token: 0x0600ADBD RID: 44477 RVA: 0x00257727 File Offset: 0x00255927
		public override bool Selectable
		{
			get
			{
				return false;
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600ADBE RID: 44478 RVA: 0x0025772A File Offset: 0x0025592A
		public override void InitializeCell(TableCell cell, int columnIndex, GridItem inItem)
		{
			if (string.IsNullOrEmpty(this.CommandName))
			{
				this.CommandName = "Delete";
			}
			base.InitializeCell(cell, columnIndex, inItem);
		}

		// Token: 0x0600ADBF RID: 44479 RVA: 0x00257750 File Offset: 0x00255950
		protected override void TrySetOnClientClickScript(Control control, GridItem item, string functionName, params string[] functionParameters)
		{
			string text;
			if (item.OwnerTableView.EditMode == GridEditMode.Batch)
			{
				text = GridBatchEditingHelper.GenerateClientScript(item.OwnerTableView, "_deleteRecord", new string[]
				{
					item.OwnerTableView.ClientID,
					item.ClientID
				});
			}
			else
			{
				text = string.Format("$find('{0}')._clientDelete(event); return false;", item.OwnerTableView.ClientID);
			}
			Button button = control as Button;
			ImageButton imageButton = control as ImageButton;
			LinkButton linkButton = control as LinkButton;
			if (button != null)
			{
				button.OnClientClick = text;
				return;
			}
			if (imageButton != null)
			{
				imageButton.OnClientClick = text;
				return;
			}
			if (linkButton != null)
			{
				linkButton.OnClientClick = text;
			}
		}

		/// <summary>
		/// Creates a copy of the current column.
		/// </summary>
		/// <remarks>
		/// <strong>Note:</strong> When implementing/overriding this method be sure to call
		/// the base member or call <strong>CopyBaseProperties</strong> to be sure that all base
		/// properties will be copied accordingly
		/// </remarks>
		/// <returns></returns>
		// Token: 0x0600ADC0 RID: 44480 RVA: 0x002577F0 File Offset: 0x002559F0
		public override GridColumn Clone()
		{
			GridClientDeleteColumn gridClientDeleteColumn = new GridClientDeleteColumn();
			gridClientDeleteColumn.CopyBaseProperties(this);
			return gridClientDeleteColumn;
		}

		// Token: 0x0600ADC1 RID: 44481 RVA: 0x0025780B File Offset: 0x00255A0B
		protected override void CopyBaseProperties(GridColumn FromColumn)
		{
			base.CopyBaseProperties(FromColumn);
		}

		/// <summary>Gets or sets a value indicating the text that will be shown for a button.</summary>
		// Token: 0x17003827 RID: 14375
		// (get) Token: 0x0600ADC2 RID: 44482 RVA: 0x00257814 File Offset: 0x00255A14
		// (set) Token: 0x0600ADC3 RID: 44483 RVA: 0x00257865 File Offset: 0x00255A65
		[DefaultValue("Delete")]
		[Category("Appearance")]
		[Localizable(true)]
		[Description("The text used for the delete button.")]
		[NotifyParentProperty(true)]
		public override string Text
		{
			get
			{
				string text = base.Text;
				string text2 = ((base.Owner != null && base.Owner.OwnerGrid != null) ? base.Owner.OwnerGrid.Localization.DeleteText : "Delete");
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				return text2;
			}
			set
			{
				base.Text = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the URL for the image that will be used in a
		/// Image button. <see cref="T:Telerik.Web.UI.ButtonType" /> should be set to
		/// <strong>ImageButton</strong>.
		/// </summary>
		// Token: 0x17003828 RID: 14376
		// (get) Token: 0x0600ADC4 RID: 44484 RVA: 0x00257870 File Offset: 0x00255A70
		// (set) Token: 0x0600ADC5 RID: 44485 RVA: 0x0025790E File Offset: 0x00255B0E
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[UrlProperty]
		public override string ImageUrl
		{
			get
			{
				object obj = base.ViewState["_iurl"];
				if (obj != null)
				{
					if (base.DesignMode)
					{
						return obj as string;
					}
					return base.Owner.OwnerGrid.ResolveUrl((string)obj);
				}
				else
				{
					if (base.Owner != null && !base.Owner.IsDesignMode && base.Owner.OwnerGrid.ResolvedRenderMode != RenderMode.Lightweight && base.Owner.OwnerGrid.ResolvedRenderMode != RenderMode.Mobile)
					{
						return base.Owner.OwnerGrid.ResolveGridImageUrl("Delete.gif", false);
					}
					return "";
				}
			}
			set
			{
				base.ViewState["_iurl"] = value;
				this.OnColumnChanged();
			}
		}
	}
}
