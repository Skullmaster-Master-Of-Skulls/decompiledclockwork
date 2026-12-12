using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the style of a submenu in a <see cref="T:System.Web.UI.WebControls.Menu" /> control.</summary>
	// Token: 0x020004DE RID: 1246
	public class SubMenuStyle : Style, ICustomTypeDescriptor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> class. </summary>
		// Token: 0x06003E36 RID: 15926 RVA: 0x000B7235 File Offset: 0x000B5435
		public SubMenuStyle()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> class with the specified view-state information. </summary>
		/// <param name="bag">The view-state information of the current request.</param>
		// Token: 0x06003E37 RID: 15927 RVA: 0x000B723D File Offset: 0x000B543D
		public SubMenuStyle(StateBag bag)
			: base(bag)
		{
		}

		/// <summary>Gets or sets the amount of space to the left and right of a submenu.</summary>
		/// <returns>The amount of space to the left and right of the text of a submenu. The default is 0.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is of <see cref="P:System.Web.UI.WebControls.Unit.Type" /><see cref="F:System.Web.UI.WebControls.UnitType.Percentage" /> or is less than 0.</exception>
		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x06003E38 RID: 15928 RVA: 0x000B7246 File Offset: 0x000B5446
		// (set) Token: 0x06003E39 RID: 15929 RVA: 0x000C89AC File Offset: 0x000C6BAC
		[DefaultValue(typeof(Unit), "")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		[WebSysDescription("SubMenuStyle_HorizontalPadding")]
		public Unit HorizontalPadding
		{
			get
			{
				if (base.IsSet(131072))
				{
					return (Unit)base.ViewState["HorizontalPadding"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["HorizontalPadding"] = value;
				this.SetBit(131072);
			}
		}

		/// <summary>Gets or sets the amount of space above and below a submenu.</summary>
		/// <returns>The amount of space above and below a submenu. The default is 0.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is of <see cref="P:System.Web.UI.WebControls.Unit.Type" /><see cref="F:System.Web.UI.WebControls.UnitType.Percentage" /> or is less than 0.</exception>
		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x06003E3A RID: 15930 RVA: 0x000B7361 File Offset: 0x000B5561
		// (set) Token: 0x06003E3B RID: 15931 RVA: 0x000C8A04 File Offset: 0x000C6C04
		[DefaultValue(typeof(Unit), "")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		[WebSysDescription("SubMenuStyle_VerticalPadding")]
		public Unit VerticalPadding
		{
			get
			{
				if (base.IsSet(65536))
				{
					return (Unit)base.ViewState["VerticalPadding"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["VerticalPadding"] = value;
				this.SetBit(65536);
			}
		}

		/// <summary>Copies the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object into the current instance of the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> class.</summary>
		/// <param name="s">The <see cref="T:System.Web.UI.WebControls.Style" /> object to copy.</param>
		// Token: 0x06003E3C RID: 15932 RVA: 0x000C8A5C File Offset: 0x000C6C5C
		public override void CopyFrom(Style s)
		{
			if (s != null)
			{
				base.CopyFrom(s);
				SubMenuStyle subMenuStyle = s as SubMenuStyle;
				if (subMenuStyle != null && !subMenuStyle.IsEmpty)
				{
					if (s.RegisteredCssClass.Length != 0)
					{
						if (subMenuStyle.IsSet(65536))
						{
							base.ViewState.Remove("VerticalPadding");
							base.ClearBit(65536);
						}
						if (subMenuStyle.IsSet(131072))
						{
							base.ViewState.Remove("HorizontalPadding");
							base.ClearBit(131072);
							return;
						}
					}
					else
					{
						if (subMenuStyle.IsSet(65536))
						{
							this.VerticalPadding = subMenuStyle.VerticalPadding;
						}
						if (subMenuStyle.IsSet(131072))
						{
							this.HorizontalPadding = subMenuStyle.HorizontalPadding;
						}
					}
				}
			}
		}

		/// <summary>Adds the style properties of the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> object to the specified <see cref="T:System.Web.UI.CssStyleCollection" /> object.</summary>
		/// <param name="attributes">The <see cref="T:System.Web.UI.CssStyleCollection" /> object to which to add the style properties.</param>
		/// <param name="urlResolver">The <see cref="T:System.Web.UI.IUrlResolutionService" />-implemented object that contains the context information for the current location (URL).</param>
		// Token: 0x06003E3D RID: 15933 RVA: 0x000C8B20 File Offset: 0x000C6D20
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			StateBag viewState = base.ViewState;
			if (base.IsSet(8))
			{
				Color color = (Color)viewState["BackColor"];
				if (!color.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(color));
				}
			}
			if (base.IsSet(16))
			{
				Color color = (Color)viewState["BorderColor"];
				if (!color.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.BorderColor, ColorTranslator.ToHtml(color));
				}
			}
			BorderStyle borderStyle = base.BorderStyle;
			Unit borderWidth = base.BorderWidth;
			if (!borderWidth.IsEmpty)
			{
				attributes.Add(HtmlTextWriterStyle.BorderWidth, borderWidth.ToString(CultureInfo.InvariantCulture));
				if (borderStyle == BorderStyle.NotSet)
				{
					if (borderWidth.Value != 0.0)
					{
						attributes.Add(HtmlTextWriterStyle.BorderStyle, "solid");
					}
				}
				else
				{
					attributes.Add(HtmlTextWriterStyle.BorderStyle, Style.borderStyles[(int)borderStyle]);
				}
			}
			else if (borderStyle != BorderStyle.NotSet)
			{
				attributes.Add(HtmlTextWriterStyle.BorderStyle, Style.borderStyles[(int)borderStyle]);
			}
			if (base.IsSet(128))
			{
				Unit unit = (Unit)viewState["Height"];
				if (!unit.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Height, unit.ToString(CultureInfo.InvariantCulture));
				}
			}
			if (base.IsSet(256))
			{
				Unit unit = (Unit)viewState["Width"];
				if (!unit.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Width, unit.ToString(CultureInfo.InvariantCulture));
				}
			}
			if (!this.HorizontalPadding.IsEmpty || !this.VerticalPadding.IsEmpty)
			{
				attributes.Add(HtmlTextWriterStyle.Padding, string.Format(CultureInfo.InvariantCulture, "{0} {1} {0} {1}", new object[]
				{
					this.VerticalPadding.IsEmpty ? Unit.Pixel(0) : this.VerticalPadding,
					this.HorizontalPadding.IsEmpty ? Unit.Pixel(0) : this.HorizontalPadding
				}));
			}
		}

		/// <summary>Combines the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object with those of the current instance of the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> class.</summary>
		/// <param name="s">The <see cref="T:System.Web.UI.WebControls.Style" /> object to combine settings with.</param>
		// Token: 0x06003E3E RID: 15934 RVA: 0x000C8D08 File Offset: 0x000C6F08
		public override void MergeWith(Style s)
		{
			if (s != null)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				SubMenuStyle subMenuStyle = s as SubMenuStyle;
				if (subMenuStyle != null && !subMenuStyle.IsEmpty && s.RegisteredCssClass.Length == 0)
				{
					if (subMenuStyle.IsSet(65536) && !base.IsSet(65536))
					{
						this.VerticalPadding = subMenuStyle.VerticalPadding;
					}
					if (subMenuStyle.IsSet(131072) && !base.IsSet(131072))
					{
						this.HorizontalPadding = subMenuStyle.HorizontalPadding;
					}
				}
			}
		}

		/// <summary>Returns the current instance of the <see cref="T:System.Web.UI.WebControls.SubMenuStyle" /> class to its original state.</summary>
		// Token: 0x06003E3F RID: 15935 RVA: 0x000C8DA0 File Offset: 0x000C6FA0
		public override void Reset()
		{
			if (base.IsSet(65536))
			{
				base.ViewState.Remove("VerticalPadding");
			}
			if (base.IsSet(131072))
			{
				base.ViewState.Remove("HorizontalPadding");
			}
			base.Reset();
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetAttributes" />.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.AttributeCollection" /> containing the attributes for this object.</returns>
		// Token: 0x06003E40 RID: 15936 RVA: 0x0009E9E6 File Offset: 0x0009CBE6
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetClassName" />.</summary>
		/// <returns>The class name of the object, or <see langword="null" /> if the class does not have a name.</returns>
		// Token: 0x06003E41 RID: 15937 RVA: 0x0009E9EF File Offset: 0x0009CBEF
		string ICustomTypeDescriptor.GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetComponentName" />.</summary>
		/// <returns>The name of the object, or <see langword="null" /> if the object does not have a name.</returns>
		// Token: 0x06003E42 RID: 15938 RVA: 0x0009E9F8 File Offset: 0x0009CBF8
		string ICustomTypeDescriptor.GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetConverter" />.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> that is the converter for this object, or <see langword="null" /> if there is no <see cref="T:System.ComponentModel.TypeConverter" /> for this object.</returns>
		// Token: 0x06003E43 RID: 15939 RVA: 0x0009EA01 File Offset: 0x0009CC01
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent" />.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.EventDescriptor" /> object that represents the default event for the object, or <see langword="null" /> if the object has no events.</returns>
		// Token: 0x06003E44 RID: 15940 RVA: 0x0009EA0A File Offset: 0x0009CC0A
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty" />.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptor" /> object that represents the default property for this object, or <see langword="null" /> if the object does not have properties.</returns>
		// Token: 0x06003E45 RID: 15941 RVA: 0x0009EA13 File Offset: 0x0009CC13
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetEditor(System.Type)" />.</summary>
		/// <param name="editorBaseType">A <see cref="T:System.Type" /> that represents the editor for this object.</param>
		/// <returns>An <see cref="T:System.Object" /> of the specified type that is the editor for this object, or <see langword="null" /> if the editor cannot be found.</returns>
		// Token: 0x06003E46 RID: 15942 RVA: 0x0009EA1C File Offset: 0x0009CC1C
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetEvents" />.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.EventDescriptorCollection" /> that contains the events for this instance.</returns>
		// Token: 0x06003E47 RID: 15943 RVA: 0x0009EA26 File Offset: 0x0009CC26
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetEvents(System.Attribute[])" />.</summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that is used as a filter.</param>
		/// <returns>An <see cref="T:System.ComponentModel.EventDescriptorCollection" /> that contains the filtered events for this instance.</returns>
		// Token: 0x06003E48 RID: 15944 RVA: 0x0009EA2F File Offset: 0x0009CC2F
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetProperties" />.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that contains the properties for this instance.</returns>
		// Token: 0x06003E49 RID: 15945 RVA: 0x0009EA39 File Offset: 0x0009CC39
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetProperties(System.Attribute[])" />.</summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that is used as a filter.</param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> object that contains the filtered properties for this instance.</returns>
		// Token: 0x06003E4A RID: 15946 RVA: 0x000C8DF0 File Offset: 0x000C6FF0
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(base.GetType(), attributes);
			PropertyDescriptor[] array = new PropertyDescriptor[properties.Count];
			PropertyDescriptor propertyDescriptor = properties["Font"];
			PropertyDescriptor propertyDescriptor2 = properties["ForeColor"];
			Attribute[] array2 = new Attribute[]
			{
				new BrowsableAttribute(false),
				new EditorBrowsableAttribute(EditorBrowsableState.Never),
				new ThemeableAttribute(false)
			};
			for (int i = 0; i < properties.Count; i++)
			{
				PropertyDescriptor propertyDescriptor3 = properties[i];
				if (propertyDescriptor3 == propertyDescriptor || propertyDescriptor3 == propertyDescriptor2)
				{
					array[i] = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor3, array2);
				}
				else
				{
					array[i] = propertyDescriptor3;
				}
			}
			return new PropertyDescriptorCollection(array, true);
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(System.ComponentModel.PropertyDescriptor)" />.</summary>
		/// <param name="pd">A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents the property whose owner is to be found.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the owner of the specified property.</returns>
		// Token: 0x06003E4B RID: 15947 RVA: 0x00004335 File Offset: 0x00002535
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x04002403 RID: 9219
		private const int PROP_VPADDING = 65536;

		// Token: 0x04002404 RID: 9220
		private const int PROP_HPADDING = 131072;
	}
}
