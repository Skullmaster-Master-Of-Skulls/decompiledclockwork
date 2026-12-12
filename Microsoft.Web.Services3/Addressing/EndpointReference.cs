using System;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Referral;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x02000014 RID: 20
	public class EndpointReference : OpenElement, ICloneable
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00004293 File Offset: 0x00003293
		public static explicit operator Uri(EndpointReference obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.Address.Value;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000042AB File Offset: 0x000032AB
		public static implicit operator EndpointReference(Uri obj)
		{
			return new EndpointReference(obj);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000042B3 File Offset: 0x000032B3
		public static bool operator ==(EndpointReference obj1, EndpointReference obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000042BC File Offset: 0x000032BC
		public static bool operator !=(EndpointReference obj1, EndpointReference obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000042C8 File Offset: 0x000032C8
		protected EndpointReference()
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000042D0 File Offset: 0x000032D0
		public EndpointReference(Uri address)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			this._address = new Address(address);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000042F8 File Offset: 0x000032F8
		public EndpointReference(Uri address, Uri via)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			if (via == null)
			{
				throw new ArgumentNullException("via");
			}
			this._address = new Address(address);
			this._via = new Via(via);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000434B File Offset: 0x0000334B
		public EndpointReference(Address address)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			this._address = address;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000436E File Offset: 0x0000336E
		public EndpointReference(Address address, Via via)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			if (via == null)
			{
				throw new ArgumentNullException("via");
			}
			this._address = address;
			this._via = via;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000043AC File Offset: 0x000033AC
		public EndpointReference(EndpointReference epr)
		{
			if (epr == null)
			{
				throw new ArgumentNullException("epr");
			}
			epr.MemberClone(this);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000043CF File Offset: 0x000033CF
		public EndpointReference(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000043DE File Offset: 0x000033DE
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x000043E6 File Offset: 0x000033E6
		public Address Address
		{
			get
			{
				return this._address;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Address");
				}
				this._address = value;
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004403 File Offset: 0x00003403
		protected void Clear()
		{
			this._address = null;
			this._portType = null;
			this._properties = null;
			this._parameters = null;
			this._serviceName = null;
			this._via = null;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004430 File Offset: 0x00003430
		public virtual object Clone()
		{
			EndpointReference endpointReference = new EndpointReference();
			this.MemberClone(endpointReference);
			return endpointReference;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000444C File Offset: 0x0000344C
		protected virtual void MemberClone(EndpointReference clone)
		{
			if (this._address != null)
			{
				clone._address = (Address)this._address.Clone();
			}
			if (this._portType != null)
			{
				clone._portType = (PortType)this._portType.Clone();
			}
			if (this._properties != null)
			{
				clone._properties = (ReferenceProperties)this._properties.Clone();
			}
			if (this._parameters != null)
			{
				clone._parameters = (ReferenceParameters)this._parameters.Clone();
			}
			if (this._serviceName != null)
			{
				clone._serviceName = (ServiceName)this._serviceName.Clone();
			}
			if (this._via != null)
			{
				clone._via = (Via)this._via.Clone();
			}
			foreach (object obj in base.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				clone.AnyAttributes.Add((XmlAttribute)xmlAttribute.CloneNode(true));
			}
			foreach (object obj2 in base.AnyElements)
			{
				XmlElement xmlElement = (XmlElement)obj2;
				clone.AnyElements.Add((XmlElement)xmlElement.CloneNode(true));
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000045E8 File Offset: 0x000035E8
		internal int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (!(obj is EndpointReference))
			{
				throw new ArgumentException(SR.GetString("WSE2120"));
			}
			EndpointReference endpointReference = (EndpointReference)obj;
			int num = this._address.CompareTo(endpointReference._address);
			if (num != 0)
			{
				return num;
			}
			if (this._via != null || endpointReference.Via != null)
			{
				if (this._via == null)
				{
					return -1;
				}
				num = this._via.CompareTo(endpointReference._via);
				if (num != 0)
				{
					return num;
				}
			}
			if (this._properties != null || endpointReference._properties != null)
			{
				if (this._properties == null)
				{
					return -1;
				}
				num = this._properties.CompareTo(endpointReference._properties);
				if (num != 0)
				{
					return num;
				}
			}
			return 0;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000046B8 File Offset: 0x000036B8
		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is EndpointReference))
			{
				return false;
			}
			EndpointReference endpointReference = obj as EndpointReference;
			return this._address.Equals(endpointReference._address) && (!(this._via == null) || !(endpointReference._via != null)) && (!(this._via != null) || this._via.Equals(endpointReference._via)) && (!(this._portType == null) || !(endpointReference._portType != null)) && (!(this._portType != null) || this._portType.Equals(endpointReference._portType)) && (this._serviceName != null || endpointReference._serviceName == null) && (this._serviceName == null || this._serviceName.Equals(endpointReference._serviceName)) && (!(this._properties == null) || !(endpointReference._properties != null)) && (!(this._properties != null) || this._properties.Equals(endpointReference._properties)) && ((base.AnyAttributes.Count <= 0 && endpointReference.AnyAttributes.Count <= 0) || base.AnyAttributes.Equals(endpointReference.AnyAttributes)) && ((base.AnyElements.Count <= 0 && endpointReference.AnyElements.Count <= 0) || base.AnyElements.Equals(endpointReference.AnyElements));
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000483B File Offset: 0x0000383B
		public override int GetHashCode()
		{
			return this._address.GetHashCode();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004848 File Offset: 0x00003848
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "EndpointReference", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			this.GetXmlAttributes(document, xmlElement);
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000488C File Offset: 0x0000388C
		protected override void GetXmlElements(XmlDocument document, XmlElement element)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.AppendChild(this._address.GetXml(document));
			if (this._properties != null)
			{
				element.AppendChild(this._properties.GetXml(document));
			}
			if (this._parameters != null)
			{
				element.AppendChild(this._parameters.GetXml(document));
			}
			if (this._portType != null)
			{
				element.AppendChild(this._portType.GetXml(document));
			}
			if (this._serviceName != null)
			{
				element.AppendChild(this._serviceName.GetXml(document));
			}
			if (this._via != null)
			{
				element.AppendChild(this._via.GetXml(document));
				this._via.Actor = SoapHelper.GetActorNext(document);
			}
			base.GetXmlElements(document, element);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00004980 File Offset: 0x00003980
		public bool IsAnonymousAddress
		{
			get
			{
				return this.Address.Value.Equals(WSAddressing.AnonymousRole);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00004997 File Offset: 0x00003997
		public bool IsAnonymousTransportAddress
		{
			get
			{
				return this.TransportAddress.Equals(WSAddressing.AnonymousRole);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000AF RID: 175 RVA: 0x000049A9 File Offset: 0x000039A9
		public bool IsRoutableTransportAddress
		{
			get
			{
				return !this.IsAnonymousTransportAddress && WebServicesConfiguration.MessagingConfiguration.GetTransport(this.TransportAddress.Scheme) != null;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000049D0 File Offset: 0x000039D0
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "EndpointReference" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "EndpointReference", element.LocalName, element.NamespaceURI }));
			}
			this.Clear();
			this.LoadXmlAttributes(element);
			this.LoadXmlElements(element);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004A58 File Offset: 0x00003A58
		protected override void LoadXmlElements(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			for (int i = 0; i < element.ChildNodes.Count; i++)
			{
				XmlElement xmlElement = element.ChildNodes[i] as XmlElement;
				if (xmlElement != null)
				{
					if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2004/08/addressing")
					{
						string localName;
						if ((localName = xmlElement.LocalName) != null)
						{
							if (localName == "Address")
							{
								this._address = new Address(xmlElement);
								goto IL_013B;
							}
							if (localName == "ReferenceProperties")
							{
								this._properties = new ReferenceProperties(xmlElement);
								goto IL_013B;
							}
							if (localName == "ReferenceParameters")
							{
								this._parameters = new ReferenceParameters(xmlElement);
								goto IL_013B;
							}
							if (localName == "PortType")
							{
								this._portType = new PortType(xmlElement);
								goto IL_013B;
							}
							if (localName == "ServiceName")
							{
								this._serviceName = new ServiceName(xmlElement);
								goto IL_013B;
							}
						}
						base.AnyElements.Add(xmlElement);
					}
					else if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2001/10/referral")
					{
						if (xmlElement.LocalName == "via")
						{
							this._via = new Via(xmlElement);
						}
						else
						{
							base.AnyElements.Add(xmlElement);
						}
					}
					else
					{
						base.AnyElements.Add(xmlElement);
					}
				}
				IL_013B:;
			}
			if (this._address == null)
			{
				throw new ArgumentException(SR.GetString("WSE204"));
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004BD4 File Offset: 0x00003BD4
		public bool Matches(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			return (this._address.Value.Equals(WSAddressing.AnyRole) || (message.Context.Addressing.To != null && this._address.Value.Equals(message.Context.Addressing.To.Value))) && (!(this._via != null) || this._via.Equals(message.Context.Addressing.Via)) && (!(this._properties != null) || this._properties.Matches(message));
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004C93 File Offset: 0x00003C93
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00004C9B File Offset: 0x00003C9B
		public PortType PortType
		{
			get
			{
				return this._portType;
			}
			set
			{
				this._portType = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004CA4 File Offset: 0x00003CA4
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00004CAC File Offset: 0x00003CAC
		public ReferenceParameters ReferenceParameters
		{
			get
			{
				return this._parameters;
			}
			set
			{
				this._parameters = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004CB5 File Offset: 0x00003CB5
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00004CBD File Offset: 0x00003CBD
		public ReferenceProperties ReferenceProperties
		{
			get
			{
				return this._properties;
			}
			set
			{
				this._properties = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004CC6 File Offset: 0x00003CC6
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00004CCE File Offset: 0x00003CCE
		public ServiceName ServiceName
		{
			get
			{
				return this._serviceName;
			}
			set
			{
				this._serviceName = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004CD7 File Offset: 0x00003CD7
		public Uri TransportAddress
		{
			get
			{
				if (this._via != null)
				{
					return this._via.Value;
				}
				return this._address.Value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00004CFE File Offset: 0x00003CFE
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00004D06 File Offset: 0x00003D06
		public Via Via
		{
			get
			{
				return this._via;
			}
			set
			{
				if (value == null)
				{
					this._via = null;
					return;
				}
				this._via = value.Clone() as Via;
			}
		}

		// Token: 0x0400031D RID: 797
		private Address _address;

		// Token: 0x0400031E RID: 798
		private PortType _portType;

		// Token: 0x0400031F RID: 799
		private ReferenceProperties _properties;

		// Token: 0x04000320 RID: 800
		private ReferenceParameters _parameters;

		// Token: 0x04000321 RID: 801
		private ServiceName _serviceName;

		// Token: 0x04000322 RID: 802
		private Via _via;
	}
}
