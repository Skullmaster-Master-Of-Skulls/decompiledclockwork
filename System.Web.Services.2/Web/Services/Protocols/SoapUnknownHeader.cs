using System;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the data received from a SOAP header that was not understood by the recipient XML Web service or XML Web service client. This class cannot be inherited.</summary>
	// Token: 0x0200011E RID: 286
	public sealed class SoapUnknownHeader : SoapHeader
	{
		/// <summary>Gets or sets the XML Header element for a SOAP request or response.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlElement" /> representing the raw XML of the SOAP header.</returns>
		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00043D90 File Offset: 0x00041F90
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00043EC8 File Offset: 0x000420C8
		[XmlIgnore]
		public XmlElement Element
		{
			get
			{
				if (this.element == null)
				{
					return null;
				}
				if (this.version == SoapProtocolVersion.Soap12)
				{
					if (this.InternalMustUnderstand)
					{
						this.element.SetAttribute("mustUnderstand", "http://www.w3.org/2003/05/soap-envelope", "1");
					}
					this.element.RemoveAttribute("mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/");
					string internalActor = this.InternalActor;
					if (internalActor != null && internalActor.Length != 0)
					{
						this.element.SetAttribute("role", "http://www.w3.org/2003/05/soap-envelope", internalActor);
					}
					this.element.RemoveAttribute("actor", "http://schemas.xmlsoap.org/soap/envelope/");
				}
				else if (this.version == SoapProtocolVersion.Soap11)
				{
					if (this.InternalMustUnderstand)
					{
						this.element.SetAttribute("mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/", "1");
					}
					this.element.RemoveAttribute("mustUnderstand", "http://www.w3.org/2003/05/soap-envelope");
					string internalActor2 = this.InternalActor;
					if (internalActor2 != null && internalActor2.Length != 0)
					{
						this.element.SetAttribute("actor", "http://schemas.xmlsoap.org/soap/envelope/", internalActor2);
					}
					this.element.RemoveAttribute("role", "http://www.w3.org/2003/05/soap-envelope");
					this.element.RemoveAttribute("relay", "http://www.w3.org/2003/05/soap-envelope");
				}
				return this.element;
			}
			set
			{
				if (value == null && this.element != null)
				{
					base.InternalMustUnderstand = this.InternalMustUnderstand;
					base.InternalActor = this.InternalActor;
				}
				this.element = value;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00043EF4 File Offset: 0x000420F4
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00043F84 File Offset: 0x00042184
		internal override bool InternalMustUnderstand
		{
			get
			{
				if (this.element == null)
				{
					return base.InternalMustUnderstand;
				}
				string text = this.GetElementAttribute("mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/", this.element);
				if (text == null)
				{
					text = this.GetElementAttribute("mustUnderstand", "http://www.w3.org/2003/05/soap-envelope", this.element);
					if (text == null)
					{
						return false;
					}
				}
				return !(text == "false") && !(text == "0") && (text == "true" || text == "1");
			}
			set
			{
				base.InternalMustUnderstand = value;
				if (this.element != null)
				{
					if (value)
					{
						this.element.SetAttribute("mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/", "1");
					}
					else
					{
						this.element.RemoveAttribute("mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/");
					}
					this.element.RemoveAttribute("mustUnderstand", "http://www.w3.org/2003/05/soap-envelope");
				}
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00043FEC File Offset: 0x000421EC
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00044044 File Offset: 0x00042244
		internal override string InternalActor
		{
			get
			{
				if (this.element == null)
				{
					return base.InternalActor;
				}
				string text = this.GetElementAttribute("actor", "http://schemas.xmlsoap.org/soap/envelope/", this.element);
				if (text == null)
				{
					text = this.GetElementAttribute("role", "http://www.w3.org/2003/05/soap-envelope", this.element);
					if (text == null)
					{
						return "";
					}
				}
				return text;
			}
			set
			{
				base.InternalActor = value;
				if (this.element != null)
				{
					if (value == null || value.Length == 0)
					{
						this.element.RemoveAttribute("actor", "http://schemas.xmlsoap.org/soap/envelope/");
					}
					else
					{
						this.element.SetAttribute("actor", "http://schemas.xmlsoap.org/soap/envelope/", value);
					}
					this.element.RemoveAttribute("role", "http://www.w3.org/2003/05/soap-envelope");
				}
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x000440B0 File Offset: 0x000422B0
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x00044124 File Offset: 0x00042324
		internal override bool InternalRelay
		{
			get
			{
				if (this.element == null)
				{
					return base.InternalRelay;
				}
				string elementAttribute = this.GetElementAttribute("relay", "http://www.w3.org/2003/05/soap-envelope", this.element);
				return elementAttribute != null && (!(elementAttribute == "false") && !(elementAttribute == "0")) && (elementAttribute == "true" || elementAttribute == "1");
			}
			set
			{
				base.InternalRelay = value;
				if (this.element != null)
				{
					if (value)
					{
						this.element.SetAttribute("relay", "http://www.w3.org/2003/05/soap-envelope", "1");
						return;
					}
					this.element.RemoveAttribute("relay", "http://www.w3.org/2003/05/soap-envelope");
				}
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00044174 File Offset: 0x00042374
		private string GetElementAttribute(string name, string ns, XmlElement element)
		{
			if (element == null)
			{
				return null;
			}
			if (element.Prefix.Length == 0 && element.NamespaceURI == ns)
			{
				if (element.HasAttribute(name))
				{
					return element.GetAttribute(name);
				}
				return null;
			}
			else
			{
				if (element.HasAttribute(name, ns))
				{
					return element.GetAttribute(name, ns);
				}
				return null;
			}
		}

		// Token: 0x040005EA RID: 1514
		private XmlElement element;
	}
}
