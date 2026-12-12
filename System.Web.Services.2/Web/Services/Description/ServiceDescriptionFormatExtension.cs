using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to an XML Web service.</summary>
	// Token: 0x02000067 RID: 103
	public abstract class ServiceDescriptionFormatExtension
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x0000B423 File Offset: 0x00009623
		internal void SetParent(object parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the parent of the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" />.</summary>
		/// <returns>The parent of the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" />.</returns>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000B42C File Offset: 0x0000962C
		public object Parent
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> is necessary for the action to which it refers.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> is required; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000B434 File Offset: 0x00009634
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000B43C File Offset: 0x0000963C
		[XmlAttribute("required", Namespace = "http://schemas.xmlsoap.org/wsdl/")]
		[DefaultValue(false)]
		public bool Required
		{
			get
			{
				return this.required;
			}
			set
			{
				this.required = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> is used by the import process when the extensibility element is imported.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> is used by the import process; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000B445 File Offset: 0x00009645
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000B44D File Offset: 0x0000964D
		[XmlIgnore]
		public bool Handled
		{
			get
			{
				return this.handled;
			}
			set
			{
				this.handled = value;
			}
		}

		// Token: 0x040002E6 RID: 742
		private object parent;

		// Token: 0x040002E7 RID: 743
		private bool required;

		// Token: 0x040002E8 RID: 744
		private bool handled;
	}
}
