using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design
{
	/// <summary>Provides properties and methods that define a template element in a Web server control at design time.</summary>
	// Token: 0x0200006D RID: 109
	public class TemplateDefinition : DesignerObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplateDefinition" /> class, using the provided designer, template name, template, and property name.</summary>
		/// <param name="designer">The parent <see cref="T:System.Web.UI.Design.ControlDesigner" /> object.</param>
		/// <param name="name">The name of the template.</param>
		/// <param name="templatedObject">The object that contains the template.</param>
		/// <param name="templatePropertyName">The property name that represents this template in the Properties list in the design host.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="designer" /> is <see langword="null" />,  
		/// -or-  
		/// <paramref name="templatedObject" /> is <see langword="null" />.</exception>
		// Token: 0x0600034C RID: 844 RVA: 0x00011048 File Offset: 0x0000F248
		public TemplateDefinition(ControlDesigner designer, string name, object templatedObject, string templatePropertyName)
			: this(designer, name, templatedObject, templatePropertyName, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplateDefinition" /> class, using the provided designer, template name, template, property name, and <see cref="T:System.Web.UI.WebControls.Style" /> object.</summary>
		/// <param name="designer">The parent <see cref="T:System.Web.UI.Design.ControlDesigner" /> object.</param>
		/// <param name="name">The name of the template.</param>
		/// <param name="templatedObject">The object that contains the template.</param>
		/// <param name="templatePropertyName">The property name that represents this template in the Properties list in the design host.</param>
		/// <param name="style">A <see cref="T:System.Web.UI.WebControls.Style" /> object to apply to each template.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="designer" /> is <see langword="null" />,  
		/// -or-  
		/// <paramref name="templatedObject" /> is <see langword="null" />.</exception>
		// Token: 0x0600034D RID: 845 RVA: 0x00011056 File Offset: 0x0000F256
		public TemplateDefinition(ControlDesigner designer, string name, object templatedObject, string templatePropertyName, Style style)
			: this(designer, name, templatedObject, templatePropertyName, style, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplateDefinition" /> class, using the provided designer, template name, template, property name, and whether to limit the template contents to Web server controls.</summary>
		/// <param name="designer">The parent <see cref="T:System.Web.UI.Design.ControlDesigner" /> object.</param>
		/// <param name="name">The name of the template.</param>
		/// <param name="templatedObject">The object that contains the template.</param>
		/// <param name="templatePropertyName">The property name that represents this template in the Properties list in the design host.</param>
		/// <param name="serverControlsOnly">A Boolean value indicating whether the template content should allow only Web server controls.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="designer" /> is <see langword="null" />,  
		/// -or-  
		/// <paramref name="templatedObject" /> is <see langword="null" />.</exception>
		// Token: 0x0600034E RID: 846 RVA: 0x00011066 File Offset: 0x0000F266
		public TemplateDefinition(ControlDesigner designer, string name, object templatedObject, string templatePropertyName, bool serverControlsOnly)
			: this(designer, name, templatedObject, templatePropertyName, null, serverControlsOnly)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplateDefinition" /> class, using the provided designer, template name, template, property name, <see cref="T:System.Web.UI.WebControls.Style" /> object, and whether to limit content to Web server controls.</summary>
		/// <param name="designer">The parent <see cref="T:System.Web.UI.Design.ControlDesigner" /> object.</param>
		/// <param name="name">The name of the template.</param>
		/// <param name="templatedObject">The object that contains the template.</param>
		/// <param name="templatePropertyName">The property name that represents this template in the Properties list in the design host.</param>
		/// <param name="style">A <see cref="T:System.Web.UI.WebControls.Style" /> object to apply to each template.</param>
		/// <param name="serverControlsOnly">A Boolean value indicating whether the template should limit content to Web server controls.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="designer" /> is <see langword="null" />,  
		/// -or-  
		/// <paramref name="templatedObject" /> is <see langword="null" />.</exception>
		// Token: 0x0600034F RID: 847 RVA: 0x00011078 File Offset: 0x0000F278
		public TemplateDefinition(ControlDesigner designer, string name, object templatedObject, string templatePropertyName, Style style, bool serverControlsOnly)
			: base(designer, name)
		{
			if (templatePropertyName == null || templatePropertyName.Length == 0)
			{
				throw new ArgumentNullException("templatePropertyName");
			}
			if (templatedObject == null)
			{
				throw new ArgumentNullException("templatedObject");
			}
			this._serverControlsOnly = serverControlsOnly;
			this._style = style;
			this._templatedObject = templatedObject;
			this._templatePropertyName = templatePropertyName;
		}

		/// <summary>Gets a value that indicates whether the template should enable editing of its contents.</summary>
		/// <returns>
		///   <see langword="true" /> if editing is allowed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00003B0F File Offset: 0x00001D0F
		public virtual bool AllowEditing
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets the HTML markup representing the content of the template.</summary>
		/// <returns>HTML markup for the content of the template.</returns>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000351 RID: 849 RVA: 0x000110D4 File Offset: 0x0000F2D4
		// (set) Token: 0x06000352 RID: 850 RVA: 0x00011118 File Offset: 0x0000F318
		public virtual string Content
		{
			get
			{
				ITemplate template = (ITemplate)this.TemplateProperty.GetValue(this.TemplatedObject);
				IDesignerHost designerHost = (IDesignerHost)base.GetService(typeof(IDesignerHost));
				return ControlPersister.PersistTemplate(template, designerHost);
			}
			set
			{
				IDesignerHost designerHost = (IDesignerHost)base.GetService(typeof(IDesignerHost));
				ITemplate template = ControlParser.ParseTemplate(designerHost, value);
				this.TemplateProperty.SetValue(this.TemplatedObject, template);
			}
		}

		/// <summary>Retrieves a value indicating whether the template should limit content to Web server controls, as set in the <see cref="Overload:System.Web.UI.Design.TemplateDefinition.#ctor" /> constructor. This property is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if content is limited to Web server controls; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00011155 File Offset: 0x0000F355
		public bool ServerControlsOnly
		{
			get
			{
				return this._serverControlsOnly;
			}
		}

		/// <summary>Retrieves or sets a value indicating whether the template supports data binding.</summary>
		/// <returns>
		///   <see langword="true" /> if the template supports data binding; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0001115D File Offset: 0x0000F35D
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00011165 File Offset: 0x0000F365
		public bool SupportsDataBinding
		{
			get
			{
				return this._supportsDataBinding;
			}
			set
			{
				this._supportsDataBinding = value;
			}
		}

		/// <summary>Retrieves the style that should be applied to the template as set in the <see cref="Overload:System.Web.UI.Design.TemplateDefinition.#ctor" /> constructor. This property is read-only.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> object.</returns>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0001116E File Offset: 0x0000F36E
		public Style Style
		{
			get
			{
				return this._style;
			}
		}

		/// <summary>Retrieves the component in which the template resides. This property is read-only.</summary>
		/// <returns>The component as set when this <see cref="T:System.Web.UI.Design.TemplateDefinition" /> was created.</returns>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00011176 File Offset: 0x0000F376
		public object TemplatedObject
		{
			get
			{
				return this._templatedObject;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00011180 File Offset: 0x0000F380
		private PropertyDescriptor TemplateProperty
		{
			get
			{
				if (this._templateProperty == null)
				{
					this._templateProperty = TypeDescriptor.GetProperties(this.TemplatedObject)[this.TemplatePropertyName];
					if (this._templateProperty == null || !typeof(ITemplate).IsAssignableFrom(this._templateProperty.PropertyType))
					{
						throw new InvalidOperationException(SR.GetString("TemplateDefinition_InvalidTemplateProperty", new object[] { this.TemplatePropertyName }));
					}
				}
				return this._templateProperty;
			}
		}

		/// <summary>Retrieves the property name for the template that the design host should display in the property grid.</summary>
		/// <returns>The name of the template as it should appear in the Properties list of the design host.</returns>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000359 RID: 857 RVA: 0x000111FA File Offset: 0x0000F3FA
		public string TemplatePropertyName
		{
			get
			{
				return this._templatePropertyName;
			}
		}

		// Token: 0x04000170 RID: 368
		private Style _style;

		// Token: 0x04000171 RID: 369
		private string _templatePropertyName;

		// Token: 0x04000172 RID: 370
		private object _templatedObject;

		// Token: 0x04000173 RID: 371
		private PropertyDescriptor _templateProperty;

		// Token: 0x04000174 RID: 372
		private bool _serverControlsOnly;

		// Token: 0x04000175 RID: 373
		private bool _supportsDataBinding;
	}
}
