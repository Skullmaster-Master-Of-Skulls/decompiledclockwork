using System;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000118 RID: 280
	public class AppliesTo : IXmlElement
	{
		// Token: 0x06000930 RID: 2352 RVA: 0x00026F1F File Offset: 0x00025F1F
		public static implicit operator Uri(AppliesTo obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.EndpointReference.Address.Value;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00026F36 File Offset: 0x00025F36
		public static implicit operator AppliesTo(Uri obj)
		{
			return new AppliesTo(obj);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x00026F3E File Offset: 0x00025F3E
		public static implicit operator AppliesTo(string obj)
		{
			return new AppliesTo(new Uri(obj));
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00026F4B File Offset: 0x00025F4B
		public AppliesTo(Uri address)
		{
			this._endpointReference = new EndpointReference(address);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00026F5F File Offset: 0x00025F5F
		public AppliesTo(EndpointReference endpointReference)
		{
			if (endpointReference == null)
			{
				throw new ArgumentNullException("endpointReference");
			}
			this._endpointReference = new EndpointReference(endpointReference);
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00026F87 File Offset: 0x00025F87
		public AppliesTo(string address)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			this._endpointReference = new EndpointReference(new Uri(address));
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00026FAE File Offset: 0x00025FAE
		public AppliesTo(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00026FBD File Offset: 0x00025FBD
		private void CheckValid()
		{
			if (null == this._endpointReference)
			{
				throw new InvalidOperationException(SR.GetString("WSE470"));
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x00026FDD File Offset: 0x00025FDD
		public EndpointReference EndpointReference
		{
			get
			{
				return this._endpointReference;
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00026FE8 File Offset: 0x00025FE8
		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is AppliesTo))
			{
				return false;
			}
			AppliesTo appliesTo = obj as AppliesTo;
			return appliesTo._endpointReference.Equals(this._endpointReference);
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0002701A File Offset: 0x0002601A
		public override int GetHashCode()
		{
			return this._endpointReference.GetHashCode();
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00027028 File Offset: 0x00026028
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsp", "AppliesTo", "http://schemas.xmlsoap.org/ws/2004/09/policy");
			if (null != this._endpointReference)
			{
				xmlElement.AppendChild(this._endpointReference.GetXml(document));
			}
			return xmlElement;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0002707C File Offset: 0x0002607C
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "AppliesTo" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/09/policy")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "AppliesTo", element.LocalName, element.NamespaceURI }));
			}
			this._endpointReference = null;
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					string localName;
					if (xmlElement != null && (localName = xmlElement.LocalName) != null && localName == "EndpointReference")
					{
						this._endpointReference = new EndpointReference(xmlElement);
					}
				}
			}
			this.CheckValid();
		}

		// Token: 0x04000685 RID: 1669
		private EndpointReference _endpointReference;
	}
}
