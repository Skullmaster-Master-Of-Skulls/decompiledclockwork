using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200061D RID: 1565
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SubMenuStyle : Style, ICustomTypeDescriptor
	{
		// Token: 0x06004DA9 RID: 19881 RVA: 0x0013B14A File Offset: 0x0013A14A
		public SubMenuStyle()
		{
		}

		// Token: 0x06004DAA RID: 19882 RVA: 0x0013B152 File Offset: 0x0013A152
		public SubMenuStyle(StateBag bag)
			: base(bag)
		{
		}

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06004DAB RID: 19883 RVA: 0x0013B15B File Offset: 0x0013A15B
		// (set) Token: 0x06004DAC RID: 19884 RVA: 0x0013B188 File Offset: 0x0013A188
		[DefaultValue(typeof(Unit), "")]
		[NotifyParentProperty(true)]
		[WebSysDescription("SubMenuStyle_HorizontalPadding")]
		[WebCategory("Layout")]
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

		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x06004DAD RID: 19885 RVA: 0x0013B1DD File Offset: 0x0013A1DD
		// (set) Token: 0x06004DAE RID: 19886 RVA: 0x0013B208 File Offset: 0x0013A208
		[WebSysDescription("SubMenuStyle_VerticalPadding")]
		[NotifyParentProperty(true)]
		[DefaultValue(typeof(Unit), "")]
		[WebCategory("Layout")]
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

		// Token: 0x06004DAF RID: 19887 RVA: 0x0013B260 File Offset: 0x0013A260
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

		// Token: 0x06004DB0 RID: 19888 RVA: 0x0013B324 File Offset: 0x0013A324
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

		// Token: 0x06004DB1 RID: 19889 RVA: 0x0013B514 File Offset: 0x0013A514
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

		// Token: 0x06004DB2 RID: 19890 RVA: 0x0013B5AC File Offset: 0x0013A5AC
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

		// Token: 0x06004DB3 RID: 19891 RVA: 0x0013B5F9 File Offset: 0x0013A5F9
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x06004DB4 RID: 19892 RVA: 0x0013B602 File Offset: 0x0013A602
		string ICustomTypeDescriptor.GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x06004DB5 RID: 19893 RVA: 0x0013B60B File Offset: 0x0013A60B
		string ICustomTypeDescriptor.GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x06004DB6 RID: 19894 RVA: 0x0013B614 File Offset: 0x0013A614
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x06004DB7 RID: 19895 RVA: 0x0013B61D File Offset: 0x0013A61D
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x06004DB8 RID: 19896 RVA: 0x0013B626 File Offset: 0x0013A626
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x06004DB9 RID: 19897 RVA: 0x0013B62F File Offset: 0x0013A62F
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x06004DBA RID: 19898 RVA: 0x0013B639 File Offset: 0x0013A639
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x06004DBB RID: 19899 RVA: 0x0013B642 File Offset: 0x0013A642
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x06004DBC RID: 19900 RVA: 0x0013B64C File Offset: 0x0013A64C
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x06004DBD RID: 19901 RVA: 0x0013B658 File Offset: 0x0013A658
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

		// Token: 0x06004DBE RID: 19902 RVA: 0x0013B70B File Offset: 0x0013A70B
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x04002C6E RID: 11374
		private const int PROP_VPADDING = 65536;

		// Token: 0x04002C6F RID: 11375
		private const int PROP_HPADDING = 131072;
	}
}
