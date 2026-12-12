using System;
using System.Collections;
using System.Globalization;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x02000151 RID: 337
	public class Referral : ICloneable, IXmlElement
	{
		// Token: 0x06000A78 RID: 2680 RVA: 0x0002C9E4 File Offset: 0x0002B9E4
		public Referral()
		{
			this._refId = new Uri("urn:uuid:" + Guid.NewGuid().ToString());
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0002CA58 File Offset: 0x0002BA58
		public Referral(Uri refId)
		{
			if (null == refId)
			{
				throw new ArgumentNullException("refId");
			}
			this.RefId = refId;
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0002CAC0 File Offset: 0x0002BAC0
		internal Referral(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0002CB14 File Offset: 0x0002BB14
		public void CheckValid()
		{
			if (null == this.RefId)
			{
				throw new ReferralFormatException(this.RefId, SR.GetString("WSE025", new object[] { "ref", "refId" }));
			}
			if (this.For == null)
			{
				throw new ReferralFormatException(this.RefId, SR.GetString("WSE025", new object[] { "ref", "for" }));
			}
			if ((null == this.For.Exact && null == this.For.Prefix) || (null != this.For.Exact && null != this.For.Prefix))
			{
				throw new ReferralFormatException(this.RefId, ReferralFormatException.BadMatchCombination);
			}
			string text;
			if (null != this.For.Exact)
			{
				text = this.For.Exact.Scheme;
			}
			else
			{
				text = this.For.Prefix.Scheme;
			}
			if (this.If == null)
			{
				throw new ReferralFormatException(this.RefId, SR.GetString("WSE025", new object[] { "ref", "if" }));
			}
			if (this.If.Invalidates != null)
			{
				foreach (object obj in this.If.Invalidates)
				{
					Uri uri = (Uri)obj;
					if (this.RefId.Equals(uri))
					{
						throw new ReferralFormatException(this.RefId, ReferralFormatException.BadRidValue);
					}
				}
			}
			if (this.If.Ttl < 0L)
			{
				throw new ReferralFormatException(this.RefId, ReferralFormatException.BadTtlValue);
			}
			if (this.Go == null)
			{
				throw new ReferralFormatException(this.RefId, SR.GetString("WSE025", new object[] { "ref", "go" }));
			}
			foreach (object obj2 in this.Go)
			{
				Via via = (Via)obj2;
				if (null == via.Value)
				{
					throw new ReferralFormatException(this.RefId, ReferralFormatException.BadViaValue);
				}
				if (text == Uri.UriSchemeHttps && via.Value.Scheme != Uri.UriSchemeHttps)
				{
					throw new ReferralFormatException(this.RefId, ReferralFormatException.BadTransport);
				}
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0002CDD8 File Offset: 0x0002BDD8
		public object Clone()
		{
			Referral referral = new Referral();
			if (this._for.Exact != null)
			{
				referral._for.Exact = this._for.Exact;
			}
			else
			{
				referral._for.Prefix = this._for.Prefix;
			}
			if (this._if.Ttl != 0L)
			{
				referral._if.Ttl = this._if.Ttl;
			}
			referral.Created = this.Created;
			foreach (object obj in this._if.Invalidates)
			{
				Uri uri = (Uri)obj;
				referral._if.Invalidates.Add(new Uri(uri.ToString()));
			}
			foreach (object obj2 in this._go)
			{
				Via via = (Via)obj2;
				referral._go.Add(new Via(new Uri(via.Value.ToString())));
			}
			if (this._refId != null)
			{
				referral._refId = new Uri(this._refId.ToString());
			}
			if (this._desc != null && this._desc.RefAddr != null)
			{
				referral._desc.RefAddr = new Uri(this._desc.RefAddr.ToString());
			}
			return referral;
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x0002CF90 File Offset: 0x0002BF90
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x0002CF98 File Offset: 0x0002BF98
		internal DateTime Created
		{
			get
			{
				return this._created;
			}
			set
			{
				this._created = value;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x0002CFA1 File Offset: 0x0002BFA1
		public Desc Desc
		{
			get
			{
				return this._desc;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x0002CFAC File Offset: 0x0002BFAC
		internal bool Expired
		{
			get
			{
				if (this._if.Ttl > 0L)
				{
					double totalMilliseconds = DateTime.MaxValue.Subtract(this._created).TotalMilliseconds;
					DateTime dateTime = DateTime.MaxValue;
					if (totalMilliseconds > (double)this._if.Ttl)
					{
						dateTime = this._created.AddMilliseconds((double)this._if.Ttl);
					}
					return dateTime < DateTime.UtcNow;
				}
				return false;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x0002D01E File Offset: 0x0002C01E
		public For For
		{
			get
			{
				return this._for;
			}
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0002D028 File Offset: 0x0002C028
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.CheckValid();
			XmlElement xmlElement = document.CreateElement("r", "ref", "http://schemas.xmlsoap.org/ws/2001/10/referral");
			XmlElement xmlElement2 = document.CreateElement("r", "for", "http://schemas.xmlsoap.org/ws/2001/10/referral");
			if (null != this.For.Exact)
			{
				XmlElement xmlElement3 = document.CreateElement("r", "exact", "http://schemas.xmlsoap.org/ws/2001/10/referral");
				xmlElement3.InnerText = this.For.Exact.ToString();
				xmlElement2.AppendChild(xmlElement3);
			}
			else
			{
				XmlElement xmlElement4 = document.CreateElement("r", "prefix", "http://schemas.xmlsoap.org/ws/2001/10/referral");
				xmlElement4.InnerText = this.For.Prefix.ToString();
				xmlElement2.AppendChild(xmlElement4);
			}
			xmlElement.AppendChild(xmlElement2);
			xmlElement2 = document.CreateElement("r", "if", "http://schemas.xmlsoap.org/ws/2001/10/referral");
			if (this.If.Ttl > 0L)
			{
				XmlElement xmlElement5 = document.CreateElement("r", "ttl", "http://schemas.xmlsoap.org/ws/2001/10/referral");
				xmlElement5.InnerText = this.If.Ttl.ToString(CultureInfo.InvariantCulture);
				xmlElement2.AppendChild(xmlElement5);
			}
			if (this.If.Invalidates != null && this.If.Invalidates.Count > 0)
			{
				XmlElement xmlElement6 = document.CreateElement("r", "invalidates", "http://schemas.xmlsoap.org/ws/2001/10/referral");
				foreach (object obj in this.If.Invalidates)
				{
					Uri uri = (Uri)obj;
					XmlElement xmlElement7 = document.CreateElement("r", "rid", "http://schemas.xmlsoap.org/ws/2001/10/referral");
					xmlElement7.InnerText = uri.ToString();
					xmlElement6.AppendChild(xmlElement7);
				}
				xmlElement2.AppendChild(xmlElement6);
			}
			xmlElement.AppendChild(xmlElement2);
			xmlElement2 = document.CreateElement("r", "go", "http://schemas.xmlsoap.org/ws/2001/10/referral");
			foreach (object obj2 in this.Go)
			{
				Via via = (Via)obj2;
				XmlElement xmlElement8 = document.CreateElement("r", "via", "http://schemas.xmlsoap.org/ws/2001/10/referral");
				xmlElement8.InnerText = via.Value.ToString();
				xmlElement2.AppendChild(xmlElement8);
			}
			xmlElement.AppendChild(xmlElement2);
			xmlElement2 = document.CreateElement("r", "refId", "http://schemas.xmlsoap.org/ws/2001/10/referral");
			xmlElement2.InnerText = this.RefId.ToString();
			xmlElement.AppendChild(xmlElement2);
			if (this.Desc != null)
			{
				xmlElement2 = document.CreateElement("r", "desc", "http://schemas.xmlsoap.org/ws/2001/10/referral");
				if (null != this.Desc.RefAddr)
				{
					XmlElement xmlElement9 = document.CreateElement("r", "refAddr", "http://schemas.xmlsoap.org/ws/2001/10/referral");
					xmlElement9.InnerText = this.Desc.RefAddr.ToString();
					xmlElement2.AppendChild(xmlElement9);
				}
				xmlElement.AppendChild(xmlElement2);
			}
			return xmlElement;
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x0002D368 File Offset: 0x0002C368
		internal XmlElement GetXmlInternal(XmlDocument document)
		{
			XmlElement xml = this.GetXml(document);
			if (this._created != DateTime.MinValue)
			{
				XmlElement xmlElement = xml.OwnerDocument.CreateElement("created");
				xmlElement.InnerText = XmlConvert.ToString(this._created, "yyyy-MM-ddTHH:mm:ssZ");
				xml.AppendChild(xmlElement);
			}
			return xml;
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x0002D3BF File Offset: 0x0002C3BF
		public ViaCollection Go
		{
			get
			{
				return this._go;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x0002D3C7 File Offset: 0x0002C3C7
		public If If
		{
			get
			{
				return this._if;
			}
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0002D3D0 File Offset: 0x0002C3D0
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "ref" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2001/10/referral")
			{
				throw new ArgumentException(SR.GetString("WSE621", new object[] { "ref", element.LocalName }));
			}
			this._for = null;
			this._if = null;
			this._go = null;
			this._refId = null;
			this._desc = null;
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string namespaceURI;
						if ((namespaceURI = xmlElement.NamespaceURI) != null && namespaceURI == "http://schemas.xmlsoap.org/ws/2001/10/referral")
						{
							string localName;
							if ((localName = xmlElement.LocalName) == null)
							{
								continue;
							}
							if (!(localName == "desc"))
							{
								if (!(localName == "for"))
								{
									if (!(localName == "go"))
									{
										if (!(localName == "if"))
										{
											if (!(localName == "refId"))
											{
												continue;
											}
											if (this.RefId != null)
											{
												throw new ReferralFormatException(this.RefId, SR.GetString("WSE001", new object[] { "ref", "refId" }));
											}
											try
											{
												this.RefId = new Uri(Utility.GetNodeText(xmlElement, true));
												continue;
											}
											catch (Exception ex)
											{
												throw new ReferralFormatException(this.RefId, ReferralFormatException.BadRefIdValue, ex);
											}
										}
										else
										{
											if (this._if != null)
											{
												throw new ReferralFormatException(this.RefId, SR.GetString("WSE001", new object[] { "ref", "if" }));
											}
											this._if = new If();
											this.LoadXmlIf(xmlElement);
											continue;
										}
									}
									else
									{
										if (this._go != null)
										{
											throw new ReferralFormatException(this.RefId, SR.GetString("WSE001", new object[] { "ref", "go" }));
										}
										this._go = new ViaCollection();
										this.LoadXmlGo(xmlElement);
										continue;
									}
								}
								else
								{
									if (this._for != null)
									{
										throw new ReferralFormatException(this.RefId, SR.GetString("WSE001", new object[] { "ref", "for" }));
									}
									this._for = new For();
									this.LoadXmlFor(xmlElement);
									continue;
								}
							}
							else
							{
								if (this._desc != null)
								{
									throw new ReferralFormatException(this.RefId, SR.GetString("WSE001", new object[] { "ref", "desc" }));
								}
								this._desc = new Desc();
								this.LoadXmlDesc(xmlElement);
								continue;
							}
						}
						string localName2;
						if ((localName2 = xmlElement.LocalName) != null && localName2 == "created")
						{
							try
							{
								this._created = XmlConvert.ToDateTime(Utility.GetNodeText(xmlElement, true), XmlDateTimeSerializationMode.Utc);
							}
							catch (Exception ex2)
							{
								throw new ReferralFormatException(this.RefId, ReferralFormatException.BadCreatedValue, ex2);
							}
						}
					}
				}
			}
			this.CheckValid();
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0002D780 File Offset: 0x0002C780
		private void LoadXmlFor(XmlElement element)
		{
			if (element.HasChildNodes)
			{
				using (IEnumerator enumerator = element.ChildNodes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode is XmlElement)
						{
							XmlElement xmlElement = xmlNode as XmlElement;
							string namespaceURI;
							string localName;
							if ((namespaceURI = xmlElement.NamespaceURI) != null && namespaceURI == "http://schemas.xmlsoap.org/ws/2001/10/referral" && (localName = xmlElement.LocalName) != null)
							{
								if (!(localName == "exact"))
								{
									if (localName == "prefix")
									{
										if (this.For.Exact != null)
										{
											throw new ReferralFormatException(this.RefId, ReferralFormatException.BadMatchCombination);
										}
										if (this.For.Prefix != null)
										{
											throw new ReferralFormatException(this.RefId, SR.GetString("WSE001", new object[] { "ref", "prefix" }));
										}
										try
										{
											this.For.Prefix = new Uri(Utility.GetNodeText(xmlElement, true));
										}
										catch (Exception ex)
										{
											throw new ReferralFormatException(this.RefId, ReferralFormatException.BadPrefixValue, ex);
										}
										if (!GxaUri.IsAbsoluteUri(this.For.Prefix))
										{
											throw new ReferralFormatException(this.RefId, ReferralFormatException.PrefixIsNotAbsoluteUri);
										}
									}
								}
								else
								{
									if (this.For.Prefix != null)
									{
										throw new ReferralFormatException(this.RefId, ReferralFormatException.BadMatchCombination);
									}
									if (this.For.Exact != null)
									{
										throw new ReferralFormatException(this.RefId, SR.GetString("WSE001", new object[] { "ref", "exact" }));
									}
									try
									{
										this.For.Exact = new Uri(Utility.GetNodeText(xmlElement, true));
									}
									catch (Exception ex2)
									{
										throw new ReferralFormatException(this.RefId, ReferralFormatException.BadExactValue, ex2);
									}
									if (!GxaUri.IsAbsoluteUri(this.For.Exact))
									{
										throw new ReferralFormatException(this.RefId, ReferralFormatException.ExactIsNotAbsoluteUri);
									}
								}
							}
						}
					}
					return;
				}
			}
			throw new ReferralFormatException(this.RefId, ReferralFormatException.BadMatchCombination);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0002DA10 File Offset: 0x0002CA10
		private void LoadXmlGo(XmlElement element)
		{
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string namespaceURI;
						string localName;
						if ((namespaceURI = xmlElement.NamespaceURI) != null && namespaceURI == "http://schemas.xmlsoap.org/ws/2001/10/referral" && (localName = xmlElement.LocalName) != null && localName == "via")
						{
							Uri uri = null;
							try
							{
								uri = new Uri(Utility.GetNodeText(xmlElement, true));
							}
							catch (Exception ex)
							{
								throw new ReferralFormatException(this.RefId, ReferralFormatException.BadViaValue, ex);
							}
							if (!GxaUri.IsAbsoluteUri(uri))
							{
								throw new ReferralFormatException(this.RefId, ReferralFormatException.ExactIsNotAbsoluteUri);
							}
							this.Go.Add(new Via(uri));
						}
					}
				}
			}
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0002DB1C File Offset: 0x0002CB1C
		private void LoadXmlDesc(XmlElement element)
		{
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string namespaceURI;
						if ((namespaceURI = xmlElement.NamespaceURI) == null || !(namespaceURI == "http://schemas.xmlsoap.org/ws/2001/10/referral"))
						{
							throw new ReferralFormatException(this.RefId, ReferralFormatException.BadDescValue);
						}
						string localName;
						if ((localName = xmlElement.LocalName) == null || !(localName == "refAddr"))
						{
							throw new ReferralFormatException(this.RefId, ReferralFormatException.BadDescValue);
						}
						Uri uri = null;
						try
						{
							uri = new Uri(Utility.GetNodeText(xmlElement, true));
						}
						catch (Exception ex)
						{
							throw new ReferralFormatException(this.RefId, ReferralFormatException.BadRefAddrValue, ex);
						}
						if (!GxaUri.IsAbsoluteUri(uri))
						{
							throw new ReferralFormatException(this.RefId, ReferralFormatException.RefAddrIsNotAbsoluteUri);
						}
						this.Desc.RefAddr = uri;
					}
					else if (xmlNode.NodeType == XmlNodeType.Text)
					{
						throw new ReferralFormatException(this.RefId, ReferralFormatException.BadDescValue);
					}
				}
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0002DC60 File Offset: 0x0002CC60
		private void LoadXmlIf(XmlElement element)
		{
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string namespaceURI;
						string localName;
						if ((namespaceURI = xmlElement.NamespaceURI) != null && namespaceURI == "http://schemas.xmlsoap.org/ws/2001/10/referral" && (localName = xmlElement.LocalName) != null)
						{
							if (!(localName == "ttl"))
							{
								if (!(localName == "invalidates"))
								{
									continue;
								}
							}
							else
							{
								if (Utility.GetNodeText(xmlElement, true).StartsWith("+", StringComparison.Ordinal))
								{
									throw new ReferralFormatException(this.RefId, ReferralFormatException.SignedTtlValue);
								}
								try
								{
									this.If.Ttl = Convert.ToInt64(Utility.GetNodeText(xmlElement, true), CultureInfo.InvariantCulture);
									continue;
								}
								catch (Exception ex)
								{
									throw new ReferralFormatException(this.RefId, ReferralFormatException.BadTtlValue, ex);
								}
							}
							try
							{
								foreach (object obj2 in xmlElement.ChildNodes)
								{
									XmlNode xmlNode2 = (XmlNode)obj2;
									if (xmlNode2 is XmlElement)
									{
										XmlElement xmlElement2 = xmlNode2 as XmlElement;
										this.If.Invalidates.Add(new Uri(xmlElement2.InnerText));
									}
								}
							}
							catch (Exception ex2)
							{
								throw new ReferralFormatException(this.RefId, ReferralFormatException.BadRidValue, ex2);
							}
						}
					}
				}
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0002DE58 File Offset: 0x0002CE58
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x0002DE60 File Offset: 0x0002CE60
		public Uri RefId
		{
			get
			{
				return this._refId;
			}
			set
			{
				if (null == value)
				{
					throw new ArgumentNullException("RefId");
				}
				this._refId = value;
			}
		}

		// Token: 0x040006D3 RID: 1747
		private For _for = new For();

		// Token: 0x040006D4 RID: 1748
		private If _if = new If();

		// Token: 0x040006D5 RID: 1749
		private ViaCollection _go = new ViaCollection();

		// Token: 0x040006D6 RID: 1750
		private Uri _refId;

		// Token: 0x040006D7 RID: 1751
		private Desc _desc = new Desc();

		// Token: 0x040006D8 RID: 1752
		private DateTime _created = DateTime.MinValue;
	}
}
