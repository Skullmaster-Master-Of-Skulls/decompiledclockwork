using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Contains style characteristics for menus on <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls. This class cannot be inherited.</summary>
	// Token: 0x020005A6 RID: 1446
	public sealed class WebPartMenuStyle : TableStyle, ICustomTypeDescriptor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartMenuStyle" /> class using default style values.</summary>
		// Token: 0x06004935 RID: 18741 RVA: 0x000F3844 File Offset: 0x000F1A44
		public WebPartMenuStyle()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartMenuStyle" /> class using style values from the specified state bag object.</summary>
		/// <param name="bag">A <see cref="T:System.Web.UI.StateBag" /> that stores style information.  </param>
		// Token: 0x06004936 RID: 18742 RVA: 0x000F384D File Offset: 0x000F1A4D
		public WebPartMenuStyle(StateBag bag)
			: base(bag)
		{
			this.CellPadding = 1;
			this.CellSpacing = 0;
		}

		/// <summary>Gets or sets a value that determines the shadow color for a menu on a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that determines the shadow color. The default value is <see cref="F:System.Drawing.Color.Empty" />.</returns>
		// Token: 0x17001581 RID: 5505
		// (get) Token: 0x06004937 RID: 18743 RVA: 0x000F3864 File Offset: 0x000F1A64
		// (set) Token: 0x06004938 RID: 18744 RVA: 0x000F388E File Offset: 0x000F1A8E
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[TypeConverter(typeof(WebColorConverter))]
		[WebSysDescription("WebPartMenuStyle_ShadowColor")]
		public Color ShadowColor
		{
			get
			{
				if (base.IsSet(2097152))
				{
					return (Color)base.ViewState["ShadowColor"];
				}
				return Color.Empty;
			}
			set
			{
				base.ViewState["ShadowColor"] = value;
				this.SetBit(2097152);
			}
		}

		/// <summary>Gets a value indicating what type of horizontal alignment to use for the content of a menu on a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> enumeration value that specifies what type of alignment to use. The default value is obtained from the base <see cref="P:System.Web.UI.WebControls.TableStyle.HorizontalAlign" /> property value. </returns>
		// Token: 0x17001582 RID: 5506
		// (get) Token: 0x06004939 RID: 18745 RVA: 0x000F38B1 File Offset: 0x000F1AB1
		// (set) Token: 0x0600493A RID: 18746 RVA: 0x00006164 File Offset: 0x00004364
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override HorizontalAlign HorizontalAlign
		{
			get
			{
				return base.HorizontalAlign;
			}
			set
			{
			}
		}

		// Token: 0x0600493B RID: 18747 RVA: 0x000F38BC File Offset: 0x000F1ABC
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			base.FillStyleAttributes(attributes, urlResolver);
			Color shadowColor = this.ShadowColor;
			if (!shadowColor.IsEmpty)
			{
				string text = ColorTranslator.ToHtml(shadowColor);
				string text2 = "progid:DXImageTransform.Microsoft.Shadow(color='" + text + "', Direction=135, Strength=3)";
				attributes.Add(HtmlTextWriterStyle.Filter, text2);
			}
		}

		/// <summary>Copies nonblank style elements to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartMenuStyle" /> object, overwriting any existing style elements in the process. </summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style information to copy. </param>
		// Token: 0x0600493C RID: 18748 RVA: 0x000F3904 File Offset: 0x000F1B04
		public override void CopyFrom(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				base.CopyFrom(s);
				if (s is WebPartMenuStyle)
				{
					WebPartMenuStyle webPartMenuStyle = (WebPartMenuStyle)s;
					if (s.RegisteredCssClass.Length != 0)
					{
						if (webPartMenuStyle.IsSet(2097152))
						{
							base.ViewState.Remove("ShadowColor");
							base.ClearBit(2097152);
							return;
						}
					}
					else if (webPartMenuStyle.IsSet(2097152))
					{
						this.ShadowColor = webPartMenuStyle.ShadowColor;
					}
				}
			}
		}

		/// <summary>Copies nonblank style elements to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartMenuStyle" /> instance, but does not overwrite existing style elements.</summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style information to copy. </param>
		// Token: 0x0600493D RID: 18749 RVA: 0x000F3984 File Offset: 0x000F1B84
		public override void MergeWith(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				if (s is WebPartMenuStyle)
				{
					WebPartMenuStyle webPartMenuStyle = (WebPartMenuStyle)s;
					if (s.RegisteredCssClass.Length == 0 && webPartMenuStyle.IsSet(2097152) && !base.IsSet(2097152))
					{
						this.ShadowColor = webPartMenuStyle.ShadowColor;
					}
				}
			}
		}

		/// <summary>Removes any defined style elements from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartMenuStyle" /> object's state bag.</summary>
		// Token: 0x0600493E RID: 18750 RVA: 0x000F39F5 File Offset: 0x000F1BF5
		public override void Reset()
		{
			if (base.IsSet(2097152))
			{
				base.ViewState.Remove("ShadowColor");
			}
			base.Reset();
		}

		/// <summary>Returns a collection of custom attributes for this instance of a component. Implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetAttributes" /> method.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.AttributeCollection" /> containing the attributes for this object.</returns>
		// Token: 0x0600493F RID: 18751 RVA: 0x0009E9E6 File Offset: 0x0009CBE6
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		/// <summary>Returns the class name of this instance of a component. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetClassName" /> method.</summary>
		/// <returns>A string that contains the class name of the object, or <see langword="null" /> if the class has no name.</returns>
		// Token: 0x06004940 RID: 18752 RVA: 0x0009E9EF File Offset: 0x0009CBEF
		string ICustomTypeDescriptor.GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		/// <summary>Returns the name of this instance of a component. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetComponentName" /> method.</summary>
		/// <returns>A string that contains the object name, or <see langword="null" /> if the object has no name.</returns>
		// Token: 0x06004941 RID: 18753 RVA: 0x0009E9F8 File Offset: 0x0009CBF8
		string ICustomTypeDescriptor.GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		/// <summary>Returns a type converter for this instance of a component. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetConverter" /> method.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> used for this object, or <see langword="null" /> if there is no <see cref="T:System.ComponentModel.TypeConverter" />.</returns>
		// Token: 0x06004942 RID: 18754 RVA: 0x0009EA01 File Offset: 0x0009CC01
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		/// <summary>Returns the default event for this instance of a component. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent" /> method.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.EventDescriptor" /> that represents the default event for this object, or <see langword="null" /> if the object has no events.</returns>
		// Token: 0x06004943 RID: 18755 RVA: 0x0009EA0A File Offset: 0x0009CC0A
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		/// <summary>Returns the default property for this instance of a component. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty" /> method.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents the default property for this object, or <see langword="null" /> if the object has no properties.</returns>
		// Token: 0x06004944 RID: 18756 RVA: 0x0009EA13 File Offset: 0x0009CC13
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		/// <summary>Returns an editor of the specified type for this instance of a component. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetEditor(System.Type)" /> method.</summary>
		/// <param name="editorBaseType">A <see cref="T:System.Type" /> that represents the editor for this object. </param>
		/// <returns>An <see cref="T:System.Object" /> of type <paramref name="editorBaseType" /> that serves as the editor for this object, or <see langword="null" /> if the editor cannot be found.</returns>
		// Token: 0x06004945 RID: 18757 RVA: 0x0009EA1C File Offset: 0x0009CC1C
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		/// <summary>Returns the events for this instance of a component. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetEvents" /> method overload.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.EventDescriptorCollection" /> that represents the events for this object.</returns>
		// Token: 0x06004946 RID: 18758 RVA: 0x0009EA26 File Offset: 0x0009CC26
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		/// <summary>Returns the events for this instance of a component using the specified attribute array as a filter. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetEvents(System.Attribute[])" /> method overload.</summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> used as a filter. </param>
		/// <returns>An <see cref="T:System.ComponentModel.EventDescriptorCollection" /> that represents the filtered events for this object.</returns>
		// Token: 0x06004947 RID: 18759 RVA: 0x0009EA2F File Offset: 0x0009CC2F
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		/// <summary>Returns the properties for this instance of a component. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetProperties" /> method overload.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the properties for this object.</returns>
		// Token: 0x06004948 RID: 18760 RVA: 0x0009EA39 File Offset: 0x0009CC39
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		/// <summary>Returns the properties for this instance of a component using the attribute array as a filter. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetProperties(System.Attribute[])" /> method overload.</summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> used as a filter.  </param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the filtered properties for this object.</returns>
		// Token: 0x06004949 RID: 18761 RVA: 0x000F3A1C File Offset: 0x000F1C1C
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(base.GetType(), attributes);
			PropertyDescriptor[] array = new PropertyDescriptor[properties.Count];
			PropertyDescriptor propertyDescriptor = properties["CellPadding"];
			PropertyDescriptor propertyDescriptor2 = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor, new Attribute[]
			{
				new DefaultValueAttribute(1)
			});
			PropertyDescriptor propertyDescriptor3 = properties["CellSpacing"];
			PropertyDescriptor propertyDescriptor4 = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor3, new Attribute[]
			{
				new DefaultValueAttribute(0)
			});
			PropertyDescriptor propertyDescriptor5 = properties["Font"];
			PropertyDescriptor propertyDescriptor6 = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor5, new Attribute[]
			{
				new BrowsableAttribute(false),
				new ThemeableAttribute(false),
				new EditorBrowsableAttribute(EditorBrowsableState.Never)
			});
			PropertyDescriptor propertyDescriptor7 = properties["ForeColor"];
			PropertyDescriptor propertyDescriptor8 = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor7, new Attribute[]
			{
				new BrowsableAttribute(false),
				new ThemeableAttribute(false),
				new EditorBrowsableAttribute(EditorBrowsableState.Never)
			});
			for (int i = 0; i < properties.Count; i++)
			{
				PropertyDescriptor propertyDescriptor9 = properties[i];
				if (propertyDescriptor9 == propertyDescriptor)
				{
					array[i] = propertyDescriptor2;
				}
				else if (propertyDescriptor9 == propertyDescriptor3)
				{
					array[i] = propertyDescriptor4;
				}
				else if (propertyDescriptor9 == propertyDescriptor5)
				{
					array[i] = propertyDescriptor6;
				}
				else if (propertyDescriptor9 == propertyDescriptor7)
				{
					array[i] = propertyDescriptor8;
				}
				else
				{
					array[i] = propertyDescriptor9;
				}
			}
			return new PropertyDescriptorCollection(array, true);
		}

		/// <summary>Returns an object that contains the property described by the specified property descriptor. This method implements the <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(System.ComponentModel.PropertyDescriptor)" /> method.</summary>
		/// <param name="pd">A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents the property whose owner is to be found. </param>
		/// <returns>An <see cref="T:System.Object" /> that represents the owner of the specified property.</returns>
		// Token: 0x0600494A RID: 18762 RVA: 0x00004335 File Offset: 0x00002535
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x04002795 RID: 10133
		private const int PROP_SHADOWCOLOR = 2097152;
	}
}
