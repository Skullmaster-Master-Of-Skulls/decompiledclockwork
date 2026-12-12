using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Referral;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200000D RID: 13
	public class AddressingHeaders
	{
		// Token: 0x06000051 RID: 81 RVA: 0x00002D3B File Offset: 0x00001D3B
		public AddressingHeaders()
		{
			this.Defaults();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002D49 File Offset: 0x00001D49
		public AddressingHeaders(SoapEnvelope envelope)
		{
			this.Load(envelope);
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002D58 File Offset: 0x00001D58
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002D60 File Offset: 0x00001D60
		public Action Action
		{
			get
			{
				return this._action;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Action");
				}
				this._action = value;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002D80 File Offset: 0x00001D80
		private void AddEnvelopeNamespaceDeclaration(SoapEnvelope envelope, string prefix, string namespaceUri)
		{
			XmlElement envelope2 = envelope.Envelope;
			envelope2.SetAttribute(string.Format(CultureInfo.InvariantCulture, "xmlns:{0}", new object[] { prefix }), namespaceUri);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002DB8 File Offset: 0x00001DB8
		public void Clear()
		{
			this._action = null;
			this._destination = null;
			this._faultTo = null;
			this._from = null;
			this._messageID = null;
			this._relatesTo = null;
			this._replyTo = null;
			this._to = null;
			this._via = null;
			this._mustUnderstand = false;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002E0C File Offset: 0x00001E0C
		private void CheckValid()
		{
			if (this._action != null && this._destination == null && this._to == null)
			{
				throw new AddressingFault(AddressingFault.HeaderRequiredMessage, AddressingFault.HeaderRequiredCode, new AddressingFormatException(AddressingFormatException.MissingToElement));
			}
			if ((this._destination != null || this._to != null) && this._action == null)
			{
				throw new AddressingFault(AddressingFault.HeaderRequiredMessage, AddressingFault.HeaderRequiredCode, new AddressingFormatException(AddressingFormatException.MissingActionElement));
			}
			if (this._action == null && (this._faultTo != null || this._from != null || this._messageID != null || this._relatesTo != null || this._replyTo != null))
			{
				throw new AddressingFault(AddressingFault.HeaderRequiredMessage, AddressingFault.HeaderRequiredCode, new AddressingFormatException(AddressingFormatException.MissingActionElement));
			}
			if (this._replyTo != null && this._messageID == null)
			{
				throw new AddressingFault(AddressingFault.HeaderRequiredMessage, AddressingFault.HeaderRequiredCode, new AddressingFormatException(AddressingFormatException.MissingMessageIDElement));
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002F48 File Offset: 0x00001F48
		public AddressingHeaders Clone()
		{
			AddressingHeaders addressingHeaders = new AddressingHeaders();
			addressingHeaders._mustUnderstand = this._mustUnderstand;
			if (this._action != null)
			{
				addressingHeaders._action = (Action)this._action.Clone();
			}
			if (this._destination != null)
			{
				addressingHeaders._destination = (EndpointReference)this._destination.Clone();
			}
			if (this._faultTo != null)
			{
				addressingHeaders._faultTo = (FaultTo)this._faultTo.Clone();
			}
			if (this._from != null)
			{
				addressingHeaders._from = (From)this._from.Clone();
			}
			if (this._messageID != null)
			{
				addressingHeaders._messageID = (MessageID)this._messageID.Clone();
			}
			if (this._relatesTo != null)
			{
				addressingHeaders._relatesTo = (RelatesTo)this._relatesTo.Clone();
			}
			if (this._replyTo != null)
			{
				addressingHeaders._replyTo = (ReplyTo)this._replyTo.Clone();
			}
			if (this._to != null)
			{
				addressingHeaders._to = (To)this._to.Clone();
			}
			if (this._via != null)
			{
				addressingHeaders._via = (Via)this._via.Clone();
			}
			return addressingHeaders;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000030AC File Offset: 0x000020AC
		public void Defaults()
		{
			this.Clear();
			this._messageID = new Uri("urn:uuid:" + Guid.NewGuid().ToString());
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000030EC File Offset: 0x000020EC
		// (set) Token: 0x0600005B RID: 91 RVA: 0x000030F4 File Offset: 0x000020F4
		public EndpointReference Destination
		{
			get
			{
				return this._destination;
			}
			set
			{
				this._destination = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000030FD File Offset: 0x000020FD
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00003105 File Offset: 0x00002105
		public FaultTo FaultTo
		{
			get
			{
				return this._faultTo;
			}
			set
			{
				this._faultTo = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600005E RID: 94 RVA: 0x0000310E File Offset: 0x0000210E
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003116 File Offset: 0x00002116
		public From From
		{
			get
			{
				return this._from;
			}
			set
			{
				this._from = value;
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003120 File Offset: 0x00002120
		public void GetXml(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			this.CheckValid();
			this.AddEnvelopeNamespaceDeclaration(envelope, "wsa", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			if (this._action != null)
			{
				this._action.MustUnderstand = this._mustUnderstand;
				envelope.CreateHeader().AppendChild(this._action.GetXml(envelope));
			}
			if (this._faultTo != null)
			{
				this._faultTo.MustUnderstand = this._mustUnderstand;
				envelope.CreateHeader().AppendChild(this._faultTo.GetXml(envelope));
			}
			if (this._from != null)
			{
				this._from.MustUnderstand = this._mustUnderstand;
				envelope.CreateHeader().AppendChild(this._from.GetXml(envelope));
			}
			if (this._messageID == null)
			{
				this._messageID = new Uri("urn:uuid:" + Guid.NewGuid().ToString());
			}
			this._messageID.MustUnderstand = this._mustUnderstand;
			envelope.CreateHeader().AppendChild(this._messageID.GetXml(envelope));
			if (this._relatesTo != null)
			{
				this._relatesTo.MustUnderstand = this._mustUnderstand;
				envelope.CreateHeader().AppendChild(this._relatesTo.GetXml(envelope));
			}
			if (this._replyTo != null)
			{
				this._replyTo.MustUnderstand = this._mustUnderstand;
				envelope.CreateHeader().AppendChild(this._replyTo.GetXml(envelope));
			}
			if (this._destination != null)
			{
				To to = new To(this._destination.Address);
				to.MustUnderstand = this._mustUnderstand;
				envelope.CreateHeader().AppendChild(to.GetXml(envelope));
				if (this._destination.ReferenceProperties != null)
				{
					foreach (object obj in this._destination.ReferenceProperties.AnyElements)
					{
						XmlElement xmlElement = (XmlElement)obj;
						if (xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2004/08/addressing")
						{
							throw new InvalidOperationException(SR.GetString("WSE206"));
						}
						envelope.Header.AppendChild(envelope.ImportNode(xmlElement, true));
					}
				}
				if (!(this._destination.ReferenceParameters != null))
				{
					return;
				}
				using (IEnumerator enumerator2 = this._destination.ReferenceParameters.AnyElements.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						XmlElement xmlElement2 = (XmlElement)obj2;
						if (xmlElement2.NamespaceURI == "http://schemas.xmlsoap.org/ws/2004/08/addressing")
						{
							throw new InvalidOperationException(SR.GetString("WSE207"));
						}
						envelope.Header.AppendChild(envelope.ImportNode(xmlElement2, true));
					}
					return;
				}
			}
			if (this._to != null)
			{
				this._to.MustUnderstand = this._mustUnderstand;
				envelope.CreateHeader().AppendChild(this._to.GetXml(envelope));
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003480 File Offset: 0x00002480
		public void Load(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			this.Clear();
			if (envelope.Header == null)
			{
				return;
			}
			for (int i = 0; i < envelope.Header.ChildNodes.Count; i++)
			{
				XmlElement xmlElement = envelope.Header.ChildNodes[i] as XmlElement;
				string localName;
				if (xmlElement != null && xmlElement.NamespaceURI == "http://schemas.xmlsoap.org/ws/2004/08/addressing" && (localName = xmlElement.LocalName) != null)
				{
					if (<PrivateImplementationDetails>{DD71BDBB-9D22-4871-90B7-AA68BA1A42C3}.$$method0x6000060-1 == null)
					{
						<PrivateImplementationDetails>{DD71BDBB-9D22-4871-90B7-AA68BA1A42C3}.$$method0x6000060-1 = new Dictionary<string, int>(7)
						{
							{ "Action", 0 },
							{ "FaultTo", 1 },
							{ "From", 2 },
							{ "MessageID", 3 },
							{ "RelatesTo", 4 },
							{ "ReplyTo", 5 },
							{ "To", 6 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{DD71BDBB-9D22-4871-90B7-AA68BA1A42C3}.$$method0x6000060-1.TryGetValue(localName, out num))
					{
						switch (num)
						{
						case 0:
							if (this._action != null)
							{
								throw new AddressingFault(AddressingFault.InvalidHeaderMessage, AddressingFault.InvalidHeaderCode, new AddressingFormatException(SR.GetString("WSE008", new object[] { "Action" })));
							}
							this._action = new Action(xmlElement);
							break;
						case 1:
							if (this._faultTo != null)
							{
								throw new AddressingFault(AddressingFault.InvalidHeaderMessage, AddressingFault.InvalidHeaderCode, new AddressingFormatException(SR.GetString("WSE008", new object[] { "FaultTo" })));
							}
							this._faultTo = new FaultTo(xmlElement);
							break;
						case 2:
							if (this._from != null)
							{
								throw new AddressingFault(AddressingFault.InvalidHeaderMessage, AddressingFault.InvalidHeaderCode, new AddressingFormatException(SR.GetString("WSE008", new object[] { "From" })));
							}
							this._from = new From(xmlElement);
							break;
						case 3:
							if (this._messageID != null)
							{
								throw new AddressingFault(AddressingFault.InvalidHeaderMessage, AddressingFault.InvalidHeaderCode, new AddressingFormatException(SR.GetString("WSE008", new object[] { "MessageID" })));
							}
							this._messageID = new MessageID(xmlElement);
							break;
						case 4:
							if (this._relatesTo != null)
							{
								throw new AddressingFault(AddressingFault.InvalidHeaderMessage, AddressingFault.InvalidHeaderCode, new AddressingFormatException(SR.GetString("WSE008", new object[] { "RelatesTo" })));
							}
							this._relatesTo = new RelatesTo(xmlElement);
							break;
						case 5:
							if (this._replyTo != null)
							{
								throw new AddressingFault(AddressingFault.InvalidHeaderMessage, AddressingFault.InvalidHeaderCode, new AddressingFormatException(SR.GetString("WSE008", new object[] { "ReplyTo" })));
							}
							this._replyTo = new ReplyTo(xmlElement);
							break;
						case 6:
							if (this._to != null)
							{
								throw new AddressingFault(AddressingFault.InvalidHeaderMessage, AddressingFault.InvalidHeaderCode, new AddressingFormatException(SR.GetString("WSE008", new object[] { "To" })));
							}
							this._to = new To(xmlElement);
							break;
						}
					}
				}
			}
			this.CheckValid();
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000037E4 File Offset: 0x000027E4
		public MessageID MessageID
		{
			get
			{
				return this._messageID;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000037EC File Offset: 0x000027EC
		internal void SetMessageID(MessageID msgID)
		{
			if (msgID == null)
			{
				throw new ArgumentNullException("msgID");
			}
			this._messageID = msgID;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003809 File Offset: 0x00002809
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003811 File Offset: 0x00002811
		public bool MustUnderstand
		{
			get
			{
				return this._mustUnderstand;
			}
			set
			{
				this._mustUnderstand = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000381A File Offset: 0x0000281A
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003822 File Offset: 0x00002822
		public RelatesTo RelatesTo
		{
			get
			{
				return this._relatesTo;
			}
			set
			{
				this._relatesTo = value;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000382C File Offset: 0x0000282C
		public void RemoveXml(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			XmlElement header = envelope.Header;
			if (header != null)
			{
				if (this._action != null && this._action.TargetElement != null)
				{
					header.RemoveChild(this._action.TargetElement);
				}
				if (this._faultTo != null && this._faultTo.TargetElement != null)
				{
					header.RemoveChild(this._faultTo.TargetElement);
				}
				if (this._from != null && this._from.TargetElement != null)
				{
					header.RemoveChild(this._from.TargetElement);
				}
				if (this._messageID != null && this._messageID.TargetElement != null)
				{
					header.RemoveChild(this._messageID.TargetElement);
				}
				if (this._relatesTo != null && this._relatesTo.TargetElement != null)
				{
					header.RemoveChild(this._relatesTo.TargetElement);
				}
				if (this._replyTo != null && this._replyTo.TargetElement != null)
				{
					header.RemoveChild(this._replyTo.TargetElement);
				}
				if (this._to != null && this._to.TargetElement != null)
				{
					header.RemoveChild(this._to.TargetElement);
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000398F File Offset: 0x0000298F
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00003997 File Offset: 0x00002997
		public ReplyTo ReplyTo
		{
			get
			{
				return this._replyTo;
			}
			set
			{
				this._replyTo = value;
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000039A0 File Offset: 0x000029A0
		public void SetFaultResponseHeaders(AddressingHeaders source)
		{
			this.Action = "http://schemas.xmlsoap.org/ws/2004/08/addressing/fault";
			if (source != null)
			{
				if (source.FaultTo != null)
				{
					this.Destination = source.FaultTo;
				}
				else if (source.ReplyTo != null)
				{
					this.Destination = source.ReplyTo;
				}
				else if (source.From != null)
				{
					this.Destination = source.From;
				}
				else
				{
					this.Destination = WSAddressing.AnonymousRole;
				}
				if (source.MessageID != null)
				{
					this.RelatesTo = new RelatesTo(source.MessageID.Value);
					return;
				}
			}
			else
			{
				this.Destination = WSAddressing.AnonymousRole;
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003A5C File Offset: 0x00002A5C
		internal void SetSoapAction(string soapAction)
		{
			if (this.Action == null)
			{
				string text = StringHelper.UnEscapeString(soapAction).Trim(new char[] { '"' });
				this.Action = text;
				return;
			}
			if (soapAction != null)
			{
				string text2 = StringHelper.UnEscapeString(soapAction).Trim(new char[] { '"' });
				if (text2 != this.Action.Value)
				{
					throw new AddressingFormatException(SR.GetString("WSE815", new object[]
					{
						text2,
						this.Action.Value
					}));
				}
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003AFC File Offset: 0x00002AFC
		public void SetResponseHeaders(AddressingHeaders source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (this.Action == null)
			{
				if (source.Action != null)
				{
					this.Action = source.Action.Value + "Response";
				}
				else
				{
					this.Action = "Response";
				}
			}
			if (this.Destination == null)
			{
				if (source.ReplyTo != null)
				{
					this.Destination = source.ReplyTo;
				}
				else if (source.From != null)
				{
					this.Destination = source.From;
				}
				else
				{
					this.Destination = WSAddressing.AnonymousRole;
				}
			}
			if (this.RelatesTo == null && source.MessageID != null)
			{
				this.RelatesTo = new RelatesTo(source.MessageID.Value);
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003BF0 File Offset: 0x00002BF0
		public void SetRequestHeaders(Via localEndpoint, Via remoteEndpoint)
		{
			if (this.FaultTo != null && (!this.FaultTo.IsRoutableTransportAddress || !WebServicesConfiguration.MessagingConfiguration.AllowRedirectedResponses))
			{
				this.FaultTo.Via = remoteEndpoint;
			}
			if (this.ReplyTo != null && (!this.ReplyTo.IsRoutableTransportAddress || !WebServicesConfiguration.MessagingConfiguration.AllowRedirectedResponses))
			{
				this.ReplyTo.Via = remoteEndpoint;
			}
			if (this.From != null)
			{
				if (!this.From.IsRoutableTransportAddress || !WebServicesConfiguration.MessagingConfiguration.AllowRedirectedResponses)
				{
					this.From.Via = remoteEndpoint;
				}
			}
			else
			{
				this.From = new From(WSAddressing.AnonymousRole);
				this.From.Via = remoteEndpoint;
			}
			this.Via = localEndpoint;
			if (this._messageID == null)
			{
				this._messageID = new MessageID();
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003CD4 File Offset: 0x00002CD4
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00003CDC File Offset: 0x00002CDC
		public To To
		{
			get
			{
				return this._to;
			}
			set
			{
				this._to = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003CE5 File Offset: 0x00002CE5
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003CED File Offset: 0x00002CED
		public Via Via
		{
			get
			{
				return this._via;
			}
			set
			{
				this._via = value;
			}
		}

		// Token: 0x04000301 RID: 769
		private Action _action;

		// Token: 0x04000302 RID: 770
		private EndpointReference _destination;

		// Token: 0x04000303 RID: 771
		private FaultTo _faultTo;

		// Token: 0x04000304 RID: 772
		private From _from;

		// Token: 0x04000305 RID: 773
		private MessageID _messageID;

		// Token: 0x04000306 RID: 774
		private RelatesTo _relatesTo;

		// Token: 0x04000307 RID: 775
		private ReplyTo _replyTo;

		// Token: 0x04000308 RID: 776
		private To _to;

		// Token: 0x04000309 RID: 777
		private Via _via;

		// Token: 0x0400030A RID: 778
		private bool _mustUnderstand;
	}
}
