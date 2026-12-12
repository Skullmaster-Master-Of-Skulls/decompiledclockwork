using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for controls that reside in <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zones and are used to edit <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
	// Token: 0x02000537 RID: 1335
	[Bindable(false)]
	[Designer("System.Web.UI.Design.WebControls.WebParts.EditorPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class EditorPart : Part
	{
		/// <summary>Gets a value that indicates whether a control should be displayed when its associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is in edit mode.</summary>
		/// <returns>A Boolean value that indicates whether the control should be displayed. The default value is <see langword="true" />.</returns>
		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x0600442D RID: 17453 RVA: 0x000E1B04 File Offset: 0x000DFD04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool Display
		{
			get
			{
				return base.DesignMode || (this.WebPartToEdit != null && !(this.WebPartToEdit is ProxyWebPart) && (this.WebPartToEdit.AllowEdit || !this.WebPartToEdit.IsShared || this.WebPartManager == null || this.WebPartManager.Personalization.Scope != PersonalizationScope.User));
			}
		}

		/// <summary>Gets a string that contains the title text displayed in the title bar of an <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control.</summary>
		/// <returns>A string that represents the complete, visible title of the control. The default value is a calculated, culture-specific string supplied by the .NET Framework.</returns>
		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x0600442E RID: 17454 RVA: 0x000E1B6C File Offset: 0x000DFD6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DisplayTitle
		{
			get
			{
				string text = this.Title;
				if (string.IsNullOrEmpty(text))
				{
					text = SR.GetString("Part_Untitled");
				}
				return text;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control associated with the current Web page.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> on the page. </returns>
		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x0600442F RID: 17455 RVA: 0x000E1B94 File Offset: 0x000DFD94
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that is currently being edited. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> that is currently in edit mode.</returns>
		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x06004430 RID: 17456 RVA: 0x000E1B9C File Offset: 0x000DFD9C
		protected WebPart WebPartToEdit
		{
			get
			{
				return this._webPartToEdit;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone that contains an <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> that contains the control.</returns>
		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06004431 RID: 17457 RVA: 0x000E1BA4 File Offset: 0x000DFDA4
		protected EditorZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		/// <summary>Saves the values in an <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control to the corresponding properties in the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the action of saving values from the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is successful; otherwise (if an error occurs), <see langword="false" />. </returns>
		// Token: 0x06004432 RID: 17458
		public abstract bool ApplyChanges();

		// Token: 0x06004433 RID: 17459 RVA: 0x000E1BAC File Offset: 0x000DFDAC
		internal string CreateErrorMessage(string exceptionMessage)
		{
			if (this.Context != null && this.Context.IsCustomErrorEnabled)
			{
				return SR.GetString("EditorPart_ErrorSettingProperty");
			}
			return SR.GetString("EditorPart_ErrorSettingPropertyWithExceptionMessage", new object[] { exceptionMessage });
		}

		/// <summary>Retrieves the current state of an <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control's parent zone.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> that has the current state of the <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone that contains an <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control.</returns>
		// Token: 0x06004434 RID: 17460 RVA: 0x000E1BE4 File Offset: 0x000DFDE4
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override IDictionary GetDesignModeState()
		{
			IDictionary dictionary = new HybridDictionary(1);
			dictionary["Zone"] = this.Zone;
			return dictionary;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event. </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> that contains the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control is <see langword="null" />.</exception>
		// Token: 0x06004435 RID: 17461 RVA: 0x000E1C0A File Offset: 0x000DFE0A
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Zone == null)
			{
				throw new InvalidOperationException(SR.GetString("EditorPart_MustBeInZone", new object[] { this.ID }));
			}
			if (!this.Display)
			{
				this.Visible = false;
			}
		}

		// Token: 0x06004436 RID: 17462 RVA: 0x000E1C49 File Offset: 0x000DFE49
		private void RenderDisplayName(HtmlTextWriter writer, string displayName, string associatedClientID)
		{
			if (this.Zone != null)
			{
				this.Zone.LabelStyle.AddAttributesToRender(writer, this);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.For, associatedClientID);
			writer.RenderBeginTag(HtmlTextWriterTag.Label);
			writer.WriteEncodedText(displayName);
			writer.RenderEndTag();
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x000E1C84 File Offset: 0x000DFE84
		internal void RenderPropertyEditors(HtmlTextWriter writer, string[] propertyDisplayNames, string[] propertyDescriptions, WebControl[] propertyEditors, string[] errorMessages)
		{
			if (propertyDisplayNames.Length == 0)
			{
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "4");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			for (int i = 0; i < propertyDisplayNames.Length; i++)
			{
				WebControl webControl = propertyEditors[i];
				if (this.Zone != null && !this.Zone.EditUIStyle.IsEmpty)
				{
					webControl.ApplyStyle(this.Zone.EditUIStyle);
				}
				string text = ((propertyDescriptions != null) ? propertyDescriptions[i] : null);
				if (!string.IsNullOrEmpty(text))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Title, text);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (webControl is CheckBox)
				{
					webControl.RenderControl(writer);
					writer.Write("&nbsp;");
					this.RenderDisplayName(writer, propertyDisplayNames[i], webControl.ClientID);
				}
				else
				{
					CompositeControl compositeControl = webControl as CompositeControl;
					string text2;
					if (compositeControl != null)
					{
						text2 = compositeControl.Controls[0].ClientID;
					}
					else
					{
						text2 = webControl.ClientID;
					}
					this.RenderDisplayName(writer, propertyDisplayNames[i] + ":", text2);
					writer.WriteBreak();
					writer.WriteLine();
					webControl.RenderControl(writer);
				}
				writer.WriteBreak();
				writer.WriteLine();
				string text3 = errorMessages[i];
				if (!string.IsNullOrEmpty(text3))
				{
					if (this.Zone != null && !this.Zone.ErrorStyle.IsEmpty)
					{
						this.Zone.ErrorStyle.AddAttributesToRender(writer, this);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					writer.WriteEncodedText(text3);
					writer.RenderEndTag();
					writer.WriteBreak();
					writer.WriteLine();
				}
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		/// <summary>Applies the characteristics of the design-mode state to the current <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone that contains an <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control.</summary>
		/// <param name="data">An <see cref="T:System.Collections.IDictionary" /> that contains state data for displaying the zone. </param>
		// Token: 0x06004438 RID: 17464 RVA: 0x000E1E1C File Offset: 0x000E001C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["Zone"];
				if (obj != null)
				{
					this.SetZone((EditorZoneBase)obj);
				}
			}
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x000E1E47 File Offset: 0x000E0047
		internal void SetWebPartToEdit(WebPart webPartToEdit)
		{
			this._webPartToEdit = webPartToEdit;
		}

		// Token: 0x0600443A RID: 17466 RVA: 0x000E1E50 File Offset: 0x000E0050
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		// Token: 0x0600443B RID: 17467 RVA: 0x000E1E59 File Offset: 0x000E0059
		internal void SetZone(EditorZoneBase zone)
		{
			this._zone = zone;
		}

		/// <summary>Retrieves the property values from a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control for its associated <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control.</summary>
		// Token: 0x0600443C RID: 17468
		public abstract void SyncChanges();

		// Token: 0x0400261C RID: 9756
		private WebPart _webPartToEdit;

		// Token: 0x0400261D RID: 9757
		private WebPartManager _webPartManager;

		// Token: 0x0400261E RID: 9758
		private EditorZoneBase _zone;
	}
}
