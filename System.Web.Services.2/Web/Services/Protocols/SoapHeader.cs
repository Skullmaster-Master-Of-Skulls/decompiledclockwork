using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	/// <summary>When overridden in a derived class, represents the content of a SOAP header.</summary>
	// Token: 0x02000106 RID: 262
	[XmlType(IncludeInSchema = false)]
	[SoapType(IncludeInSchema = false)]
	public abstract class SoapHeader
	{
		/// <summary>Gets or sets the value of the <see langword="mustUnderstand" /> XML attribute for the SOAP header when communicating with SOAP protocol version 1.1.</summary>
		/// <returns>The value of the <see langword="mustUnderstand" /> attribute. The default is "0".</returns>
		/// <exception cref="T:System.ArgumentException">The property is set to a value other than: "0", "1", "true", or "false". </exception>
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x0003F85D File Offset: 0x0003DA5D
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x0003F87C File Offset: 0x0003DA7C
		[XmlAttribute("mustUnderstand", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		[SoapAttribute("mustUnderstand", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		[DefaultValue("0")]
		public string EncodedMustUnderstand
		{
			get
			{
				if (this.version == SoapProtocolVersion.Soap12 || !this.MustUnderstand)
				{
					return "0";
				}
				return "1";
			}
			set
			{
				if (value == "false" || value == "0")
				{
					this.MustUnderstand = false;
					return;
				}
				if (!(value == "true") && !(value == "1"))
				{
					throw new ArgumentException(Res.GetString("WebHeaderInvalidMustUnderstand", new object[] { value }));
				}
				this.MustUnderstand = true;
			}
		}

		/// <summary>Gets or sets the value of the <see langword="mustUnderstand" /> XML attribute for the SOAP header when communicating with SOAP protocol version 1.2.</summary>
		/// <returns>The value of the <see langword="mustUnderstand" /> XML attribute of a SOAP header. The default is "0".</returns>
		/// <exception cref="T:System.ArgumentException">The property is set to a value other than: "0", "1", "true", or "false". </exception>
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x0003F8E8 File Offset: 0x0003DAE8
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x0003F906 File Offset: 0x0003DB06
		[XmlAttribute("mustUnderstand", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
		[SoapAttribute("mustUnderstand", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
		[DefaultValue("0")]
		[ComVisible(false)]
		public string EncodedMustUnderstand12
		{
			get
			{
				if (this.version == SoapProtocolVersion.Soap11 || !this.MustUnderstand)
				{
					return "0";
				}
				return "1";
			}
			set
			{
				this.EncodedMustUnderstand = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.Services.Protocols.SoapHeader" /> must be understood.</summary>
		/// <returns>
		///     <see langword="true" /> if the XML Web service must properly interpret and process the <see cref="T:System.Web.Services.Protocols.SoapHeader" />; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0003F90F File Offset: 0x0003DB0F
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0003F917 File Offset: 0x0003DB17
		[XmlIgnore]
		[SoapIgnore]
		public bool MustUnderstand
		{
			get
			{
				return this.InternalMustUnderstand;
			}
			set
			{
				this.InternalMustUnderstand = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0003F920 File Offset: 0x0003DB20
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x0003F928 File Offset: 0x0003DB28
		internal virtual bool InternalMustUnderstand
		{
			[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
			get
			{
				return this.mustUnderstand;
			}
			[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
			set
			{
				this.mustUnderstand = value;
			}
		}

		/// <summary>Gets or sets the recipient of the SOAP header.</summary>
		/// <returns>The recipient of the SOAP header. The default is an empty string ("").</returns>
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0003F931 File Offset: 0x0003DB31
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0003F948 File Offset: 0x0003DB48
		[XmlAttribute("actor", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		[SoapAttribute("actor", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		[DefaultValue("")]
		public string Actor
		{
			get
			{
				if (this.version == SoapProtocolVersion.Soap12)
				{
					return "";
				}
				return this.InternalActor;
			}
			set
			{
				this.InternalActor = value;
			}
		}

		/// <summary>Gets or sets the recipient of the SOAP header.</summary>
		/// <returns>A URI that represents the recipient of the SOAP header. The default is an empty string ("").</returns>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0003F951 File Offset: 0x0003DB51
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0003F948 File Offset: 0x0003DB48
		[XmlAttribute("role", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
		[SoapAttribute("role", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
		[DefaultValue("")]
		[ComVisible(false)]
		public string Role
		{
			get
			{
				if (this.version == SoapProtocolVersion.Soap11)
				{
					return "";
				}
				return this.InternalActor;
			}
			set
			{
				this.InternalActor = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0003F968 File Offset: 0x0003DB68
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x0003F97E File Offset: 0x0003DB7E
		internal virtual string InternalActor
		{
			[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
			get
			{
				if (this.actor != null)
				{
					return this.actor;
				}
				return string.Empty;
			}
			[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
			set
			{
				this.actor = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether an XML Web service method properly processed a SOAP header.</summary>
		/// <returns>
		///     <see langword="true" /> if the SOAP header was properly processed; otherwise <see langword="false" />.</returns>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0003F987 File Offset: 0x0003DB87
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x0003F98F File Offset: 0x0003DB8F
		[XmlIgnore]
		[SoapIgnore]
		public bool DidUnderstand
		{
			get
			{
				return this.didUnderstand;
			}
			set
			{
				this.didUnderstand = value;
			}
		}

		/// <summary>Gets or sets the relay attribute of the SOAP 1.2 header.</summary>
		/// <returns>Either "0", "false", "1", or "true".</returns>
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0003F998 File Offset: 0x0003DB98
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x0003F9B8 File Offset: 0x0003DBB8
		[XmlAttribute("relay", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
		[SoapAttribute("relay", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
		[DefaultValue("0")]
		[ComVisible(false)]
		public string EncodedRelay
		{
			get
			{
				if (this.version == SoapProtocolVersion.Soap11 || !this.Relay)
				{
					return "0";
				}
				return "1";
			}
			set
			{
				if (value == "false" || value == "0")
				{
					this.Relay = false;
					return;
				}
				if (!(value == "true") && !(value == "1"))
				{
					throw new ArgumentException(Res.GetString("WebHeaderInvalidRelay", new object[] { value }));
				}
				this.Relay = true;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the SOAP header is to be relayed to the next SOAP node if the current node does not understand the header.</summary>
		/// <returns>
		///     <see langword="true" /> if the SOAP header has a "relay" attribute set to "true"; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0003FA24 File Offset: 0x0003DC24
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0003FA2C File Offset: 0x0003DC2C
		[XmlIgnore]
		[SoapIgnore]
		[ComVisible(false)]
		public bool Relay
		{
			get
			{
				return this.InternalRelay;
			}
			set
			{
				this.InternalRelay = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0003FA35 File Offset: 0x0003DC35
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x0003FA3D File Offset: 0x0003DC3D
		internal virtual bool InternalRelay
		{
			[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
			get
			{
				return this.relay;
			}
			[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
			set
			{
				this.relay = value;
			}
		}

		// Token: 0x04000582 RID: 1410
		private string actor;

		// Token: 0x04000583 RID: 1411
		private bool mustUnderstand;

		// Token: 0x04000584 RID: 1412
		private bool didUnderstand;

		// Token: 0x04000585 RID: 1413
		private bool relay;

		// Token: 0x04000586 RID: 1414
		internal SoapProtocolVersion version;
	}
}
