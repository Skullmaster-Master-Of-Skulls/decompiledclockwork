using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents an item to embed in an e-mail message constructed using the <see cref="T:System.Web.UI.WebControls.MailDefinition" /> class.</summary>
	// Token: 0x020003EF RID: 1007
	[TypeConverter(typeof(EmbeddedMailObject.EmbeddedMailObjectTypeConverter))]
	public sealed class EmbeddedMailObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> class.</summary>
		// Token: 0x060030A3 RID: 12451 RVA: 0x000030B5 File Offset: 0x000012B5
		public EmbeddedMailObject()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.EmbeddedMailObject" /> class, using the specified identifier name and path to populate the object.</summary>
		/// <param name="name">The name used as the identifier of the item to embed in the mail message. For more information, see <see cref="P:System.Web.UI.WebControls.EmbeddedMailObject.Name" />.</param>
		/// <param name="path">The path used to retrieve an item to embed in the mail message. For more information, see <see cref="P:System.Web.UI.WebControls.EmbeddedMailObject.Path" />.</param>
		// Token: 0x060030A4 RID: 12452 RVA: 0x0009E8E7 File Offset: 0x0009CAE7
		public EmbeddedMailObject(string name, string path)
		{
			this.Name = name;
			this.Path = path;
		}

		/// <summary>Gets or sets the name that is used as the identifier of the item to be embedded in a mail message constructed with the <see cref="T:System.Web.UI.WebControls.MailDefinition" /> class.</summary>
		/// <returns>Returns the identifier of the item to embed in a mail message.</returns>
		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x060030A5 RID: 12453 RVA: 0x0009E8FD File Offset: 0x0009CAFD
		// (set) Token: 0x060030A6 RID: 12454 RVA: 0x0009E913 File Offset: 0x0009CB13
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("EmbeddedMailObject_Name")]
		[NotifyParentProperty(true)]
		public string Name
		{
			get
			{
				if (this._name == null)
				{
					return string.Empty;
				}
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		/// <summary>Gets or sets the path that is used to retrieve an item to embed in a mail message constructed with the <see cref="T:System.Web.UI.WebControls.MailDefinition" /> class.</summary>
		/// <returns>Returns the path to the item to embed in a mail message.</returns>
		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x060030A7 RID: 12455 RVA: 0x0009E91C File Offset: 0x0009CB1C
		// (set) Token: 0x060030A8 RID: 12456 RVA: 0x0009E932 File Offset: 0x0009CB32
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("EmbeddedMailObject_Path")]
		[Editor("System.Web.UI.Design.MailFileEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[NotifyParentProperty(true)]
		[UrlProperty]
		public string Path
		{
			get
			{
				if (this._path != null)
				{
					return this._path;
				}
				return string.Empty;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x04002091 RID: 8337
		private string _path;

		// Token: 0x04002092 RID: 8338
		private string _name;

		// Token: 0x020009A0 RID: 2464
		private sealed class EmbeddedMailObjectTypeConverter : TypeConverter
		{
			// Token: 0x06006B4D RID: 27469 RVA: 0x0017E278 File Offset: 0x0017C478
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == typeof(string))
				{
					return "EmbeddedMailObject";
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}
	}
}
