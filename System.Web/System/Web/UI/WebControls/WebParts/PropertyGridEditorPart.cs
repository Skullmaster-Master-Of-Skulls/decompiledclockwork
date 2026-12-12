using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides an editor control that enables end users to edit custom properties on an associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or server control. This class cannot be inherited.</summary>
	// Token: 0x02000561 RID: 1377
	public sealed class PropertyGridEditorPart : EditorPart
	{
		/// <summary>Overrides the base property inherited from the <see cref="T:System.Web.UI.WebControls.Panel" /> control to hide the property from designers and prevent it from being affected by themes. </summary>
		/// <returns>A string that contains the ID of the <see cref="T:System.Web.UI.WebControls.Button" /> control that receives the default focus in a <see cref="T:System.Web.UI.WebControls.Panel" /> control.</returns>
		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x060045E9 RID: 17897 RVA: 0x000D9AE6 File Offset: 0x000D7CE6
		// (set) Token: 0x060045EA RID: 17898 RVA: 0x000D9AEE File Offset: 0x000D7CEE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string DefaultButton
		{
			get
			{
				return base.DefaultButton;
			}
			set
			{
				base.DefaultButton = value;
			}
		}

		/// <summary>Gets a value that indicates whether a control should be displayed when its associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is in edit mode.</summary>
		/// <returns>A Boolean value that indicates whether the control should be displayed.</returns>
		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x060045EB RID: 17899 RVA: 0x000E6514 File Offset: 0x000E4714
		public override bool Display
		{
			get
			{
				if (!base.Display)
				{
					return false;
				}
				object editableObject = this.GetEditableObject();
				return editableObject != null && this.GetEditableProperties(editableObject, false).Count > 0;
			}
		}

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x060045EC RID: 17900 RVA: 0x000E6548 File Offset: 0x000E4748
		private ArrayList EditorControls
		{
			get
			{
				if (this._editorControls == null)
				{
					this._editorControls = new ArrayList();
				}
				return this._editorControls;
			}
		}

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x060045ED RID: 17901 RVA: 0x000E6564 File Offset: 0x000E4764
		private bool HasError
		{
			get
			{
				foreach (string text in this._errorMessages)
				{
					if (text != null)
					{
						return true;
					}
				}
				return false;
			}
		}

		/// <summary>Gets or sets a title for the editor control.</summary>
		/// <returns>A string that is used as the title of the control. The default value is a calculated control name supplied by the Web Parts control set.</returns>
		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x060045EE RID: 17902 RVA: 0x000E6590 File Offset: 0x000E4790
		// (set) Token: 0x060045EF RID: 17903 RVA: 0x000D9B5E File Offset: 0x000D7D5E
		[WebSysDefaultValue("PropertyGridEditorPart_PartTitle")]
		public override string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return SR.GetString("PropertyGridEditorPart_PartTitle");
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		/// <summary>Saves the values from a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> control to the corresponding properties in the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the action of saving values from the <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> is successful; otherwise (if an error occurs), <see langword="false" />.</returns>
		/// <exception cref="T:System.Exception">An error occurred when trying to set the value for a property on the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />.</exception>
		// Token: 0x060045F0 RID: 17904 RVA: 0x000E65C4 File Offset: 0x000E47C4
		public override bool ApplyChanges()
		{
			object editableObject = this.GetEditableObject();
			if (editableObject == null)
			{
				return true;
			}
			this.EnsureChildControls();
			if (this.Controls.Count == 0)
			{
				return true;
			}
			PropertyDescriptorCollection editableProperties = this.GetEditableProperties(editableObject, true);
			for (int i = 0; i < editableProperties.Count; i++)
			{
				PropertyDescriptor propertyDescriptor = editableProperties[i];
				Control control = (Control)this.EditorControls[i];
				try
				{
					object editorControlValue = this.GetEditorControlValue(control, propertyDescriptor);
					if (propertyDescriptor.Attributes.Matches(PropertyGridEditorPart.urlPropertyAttribute) && CrossSiteScriptingValidation.IsDangerousUrl(editorControlValue.ToString()))
					{
						this._errorMessages[i] = SR.GetString("EditorPart_ErrorBadUrl");
					}
					else
					{
						try
						{
							propertyDescriptor.SetValue(editableObject, editorControlValue);
						}
						catch (Exception ex)
						{
							this._errorMessages[i] = base.CreateErrorMessage(ex.Message);
						}
					}
				}
				catch
				{
					if (this.Context != null && this.Context.IsCustomErrorEnabled)
					{
						this._errorMessages[i] = SR.GetString("EditorPart_ErrorConvertingProperty");
					}
					else
					{
						this._errorMessages[i] = SR.GetString("EditorPart_ErrorConvertingPropertyWithType", new object[] { propertyDescriptor.PropertyType.FullName });
					}
				}
			}
			return !this.HasError;
		}

		// Token: 0x060045F1 RID: 17905 RVA: 0x000E6714 File Offset: 0x000E4914
		private bool CanEditProperty(PropertyDescriptor property)
		{
			if (property.IsReadOnly)
			{
				return false;
			}
			if (base.WebPartManager != null && base.WebPartManager.Personalization != null && base.WebPartManager.Personalization.Scope == PersonalizationScope.User)
			{
				AttributeCollection attributes = property.Attributes;
				if (attributes.Contains(PersonalizableAttribute.SharedPersonalizable))
				{
					return false;
				}
			}
			return Util.CanConvertToFrom(property.Converter, typeof(string));
		}

		// Token: 0x060045F2 RID: 17906 RVA: 0x000E6780 File Offset: 0x000E4980
		protected internal override void CreateChildControls()
		{
			ControlCollection controls = this.Controls;
			controls.Clear();
			this.EditorControls.Clear();
			object editableObject = this.GetEditableObject();
			if (editableObject != null)
			{
				foreach (object obj in this.GetEditableProperties(editableObject, true))
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					Control control = this.CreateEditorControl(propertyDescriptor);
					this.EditorControls.Add(control);
					this.Controls.Add(control);
				}
				this._errorMessages = new string[this.EditorControls.Count];
			}
			foreach (object obj2 in controls)
			{
				Control control2 = (Control)obj2;
				control2.EnableViewState = false;
			}
		}

		// Token: 0x060045F3 RID: 17907 RVA: 0x000E6880 File Offset: 0x000E4A80
		private Control CreateEditorControl(PropertyDescriptor pd)
		{
			Type propertyType = pd.PropertyType;
			if (propertyType == typeof(bool))
			{
				return new CheckBox();
			}
			if (typeof(Enum).IsAssignableFrom(propertyType))
			{
				DropDownList dropDownList = new DropDownList();
				ICollection standardValues = pd.Converter.GetStandardValues();
				foreach (object obj in standardValues)
				{
					string text = pd.Converter.ConvertToString(obj);
					dropDownList.Items.Add(new ListItem(text));
				}
				return dropDownList;
			}
			return new TextBox
			{
				Columns = 30
			};
		}

		// Token: 0x060045F4 RID: 17908 RVA: 0x000E6944 File Offset: 0x000E4B44
		private string GetDescription(PropertyDescriptor pd)
		{
			WebDescriptionAttribute webDescriptionAttribute = (WebDescriptionAttribute)pd.Attributes[typeof(WebDescriptionAttribute)];
			if (webDescriptionAttribute != null)
			{
				return webDescriptionAttribute.Description;
			}
			return null;
		}

		// Token: 0x060045F5 RID: 17909 RVA: 0x000E6978 File Offset: 0x000E4B78
		private string GetDisplayName(PropertyDescriptor pd)
		{
			WebDisplayNameAttribute webDisplayNameAttribute = (WebDisplayNameAttribute)pd.Attributes[typeof(WebDisplayNameAttribute)];
			if (webDisplayNameAttribute != null && !string.IsNullOrEmpty(webDisplayNameAttribute.DisplayName))
			{
				return webDisplayNameAttribute.DisplayName;
			}
			return pd.Name;
		}

		// Token: 0x060045F6 RID: 17910 RVA: 0x000E69C0 File Offset: 0x000E4BC0
		private object GetEditableObject()
		{
			if (base.DesignMode)
			{
				return PropertyGridEditorPart.designModeWebPart;
			}
			WebPart webPartToEdit = base.WebPartToEdit;
			IWebEditable webEditable = webPartToEdit;
			if (webEditable != null)
			{
				return webEditable.WebBrowsableObject;
			}
			return webPartToEdit;
		}

		// Token: 0x060045F7 RID: 17911 RVA: 0x000E69F0 File Offset: 0x000E4BF0
		private PropertyDescriptorCollection GetEditableProperties(object editableObject, bool sort)
		{
			PropertyDescriptorCollection propertyDescriptorCollection = TypeDescriptor.GetProperties(editableObject, PropertyGridEditorPart.FilterAttributes);
			if (sort)
			{
				propertyDescriptorCollection = propertyDescriptorCollection.Sort();
			}
			PropertyDescriptorCollection propertyDescriptorCollection2 = new PropertyDescriptorCollection(null);
			foreach (object obj in propertyDescriptorCollection)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				if (this.CanEditProperty(propertyDescriptor))
				{
					propertyDescriptorCollection2.Add(propertyDescriptor);
				}
			}
			return propertyDescriptorCollection2;
		}

		// Token: 0x060045F8 RID: 17912 RVA: 0x000E6A70 File Offset: 0x000E4C70
		private object GetEditorControlValue(Control editorControl, PropertyDescriptor pd)
		{
			CheckBox checkBox = editorControl as CheckBox;
			if (checkBox != null)
			{
				return checkBox.Checked;
			}
			DropDownList dropDownList = editorControl as DropDownList;
			if (dropDownList != null)
			{
				string selectedValue = dropDownList.SelectedValue;
				return pd.Converter.ConvertFromString(selectedValue);
			}
			TextBox textBox = (TextBox)editorControl;
			return pd.Converter.ConvertFromString(textBox.Text);
		}

		// Token: 0x060045F9 RID: 17913 RVA: 0x000E6AC9 File Offset: 0x000E4CC9
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Display && this.Visible && !this.HasError)
			{
				this.SyncChanges();
			}
		}

		// Token: 0x060045FA RID: 17914 RVA: 0x000E6AF0 File Offset: 0x000E4CF0
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.EnsureChildControls();
			string[] array = null;
			string[] array2 = null;
			object editableObject = this.GetEditableObject();
			if (editableObject != null)
			{
				PropertyDescriptorCollection editableProperties = this.GetEditableProperties(editableObject, true);
				array = new string[editableProperties.Count];
				array2 = new string[editableProperties.Count];
				for (int i = 0; i < editableProperties.Count; i++)
				{
					array[i] = this.GetDisplayName(editableProperties[i]);
					array2[i] = this.GetDescription(editableProperties[i]);
				}
			}
			if (array != null)
			{
				WebControl[] array3 = (WebControl[])this.EditorControls.ToArray(typeof(WebControl));
				base.RenderPropertyEditors(writer, array, array2, array3, this._errorMessages);
			}
		}

		/// <summary>Retrieves the values from a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control, and updates the corresponding controls used to edit those property values within a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> control.</summary>
		// Token: 0x060045FB RID: 17915 RVA: 0x000E6BB0 File Offset: 0x000E4DB0
		public override void SyncChanges()
		{
			object editableObject = this.GetEditableObject();
			if (editableObject != null)
			{
				this.EnsureChildControls();
				int num = 0;
				foreach (object obj in this.GetEditableProperties(editableObject, true))
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					if (this.CanEditProperty(propertyDescriptor))
					{
						Control control = (Control)this.EditorControls[num];
						this.SyncChanges(control, propertyDescriptor, editableObject);
						num++;
					}
				}
			}
		}

		// Token: 0x060045FC RID: 17916 RVA: 0x000E6C44 File Offset: 0x000E4E44
		private void SyncChanges(Control control, PropertyDescriptor pd, object instance)
		{
			Type propertyType = pd.PropertyType;
			if (propertyType == typeof(bool))
			{
				CheckBox checkBox = (CheckBox)control;
				checkBox.Checked = (bool)pd.GetValue(instance);
				return;
			}
			if (typeof(Enum).IsAssignableFrom(propertyType))
			{
				DropDownList dropDownList = (DropDownList)control;
				dropDownList.SelectedValue = pd.Converter.ConvertToString(pd.GetValue(instance));
				return;
			}
			TextBox textBox = (TextBox)control;
			textBox.Text = pd.Converter.ConvertToString(pd.GetValue(instance));
		}

		// Token: 0x04002683 RID: 9859
		private ArrayList _editorControls;

		// Token: 0x04002684 RID: 9860
		private string[] _errorMessages;

		// Token: 0x04002685 RID: 9861
		private static readonly Attribute[] FilterAttributes = new Attribute[] { WebBrowsableAttribute.Yes };

		// Token: 0x04002686 RID: 9862
		private static readonly WebPart designModeWebPart = new PropertyGridEditorPart.DesignModeWebPart();

		// Token: 0x04002687 RID: 9863
		private static readonly UrlPropertyAttribute urlPropertyAttribute = new UrlPropertyAttribute();

		// Token: 0x04002688 RID: 9864
		private const int TextBoxColumns = 30;

		// Token: 0x020009EE RID: 2542
		private sealed class DesignModeWebPart : WebPart
		{
			// Token: 0x17001E07 RID: 7687
			// (get) Token: 0x06006D12 RID: 27922 RVA: 0x00007722 File Offset: 0x00005922
			// (set) Token: 0x06006D13 RID: 27923 RVA: 0x00006164 File Offset: 0x00004364
			[WebBrowsable]
			[PropertyGridEditorPart.DesignModeWebPart.WebSysWebDisplayNameAttribute("PropertyGridEditorPart_DesignModeWebPart_BoolProperty")]
			public bool BoolProperty
			{
				get
				{
					return false;
				}
				set
				{
				}
			}

			// Token: 0x17001E08 RID: 7688
			// (get) Token: 0x06006D14 RID: 27924 RVA: 0x00007722 File Offset: 0x00005922
			// (set) Token: 0x06006D15 RID: 27925 RVA: 0x00006164 File Offset: 0x00004364
			[WebBrowsable]
			[PropertyGridEditorPart.DesignModeWebPart.WebSysWebDisplayNameAttribute("PropertyGridEditorPart_DesignModeWebPart_EnumProperty")]
			public PropertyGridEditorPart.DesignModeWebPart.SampleEnum EnumProperty
			{
				get
				{
					return PropertyGridEditorPart.DesignModeWebPart.SampleEnum.EnumValue;
				}
				set
				{
				}
			}

			// Token: 0x17001E09 RID: 7689
			// (get) Token: 0x06006D16 RID: 27926 RVA: 0x0002871A File Offset: 0x0002691A
			// (set) Token: 0x06006D17 RID: 27927 RVA: 0x00006164 File Offset: 0x00004364
			[WebBrowsable]
			[PropertyGridEditorPart.DesignModeWebPart.WebSysWebDisplayNameAttribute("PropertyGridEditorPart_DesignModeWebPart_StringProperty")]
			public string StringProperty
			{
				get
				{
					return string.Empty;
				}
				set
				{
				}
			}

			// Token: 0x02000A92 RID: 2706
			public enum SampleEnum
			{
				// Token: 0x04003BF8 RID: 15352
				EnumValue
			}

			// Token: 0x02000A93 RID: 2707
			private sealed class WebSysWebDisplayNameAttribute : WebDisplayNameAttribute
			{
				// Token: 0x06006F56 RID: 28502 RVA: 0x0018C4B5 File Offset: 0x0018A6B5
				internal WebSysWebDisplayNameAttribute(string DisplayName)
					: base(DisplayName)
				{
				}

				// Token: 0x17001E4D RID: 7757
				// (get) Token: 0x06006F57 RID: 28503 RVA: 0x0018C4BE File Offset: 0x0018A6BE
				public override string DisplayName
				{
					get
					{
						if (!this.replaced)
						{
							this.replaced = true;
							base.DisplayNameValue = SR.GetString(base.DisplayName);
						}
						return base.DisplayName;
					}
				}

				// Token: 0x17001E4E RID: 7758
				// (get) Token: 0x06006F58 RID: 28504 RVA: 0x0018C4E6 File Offset: 0x0018A6E6
				public override object TypeId
				{
					get
					{
						return typeof(WebDisplayNameAttribute);
					}
				}

				// Token: 0x04003BF9 RID: 15353
				private bool replaced;
			}
		}
	}
}
