using System;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200003C RID: 60
	public abstract class Soap
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001E7 RID: 487
		public abstract string NamespaceURI { get; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001E8 RID: 488
		public abstract string EncodingStyle { get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001E9 RID: 489
		public abstract string Prefix { get; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001EA RID: 490
		public abstract string ActorNext { get; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001EB RID: 491
		public abstract Uri ActorNextUri { get; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001EC RID: 492
		public abstract string ContentType { get; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001ED RID: 493
		public abstract string AttributeNameActor { get; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001EE RID: 494
		public abstract XmlQualifiedName[] ExcludedAttributesList { get; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001EF RID: 495
		public abstract SoapProtocolVersion SoapVersion { get; }

		// Token: 0x060001F0 RID: 496 RVA: 0x00008391 File Offset: 0x00007391
		public virtual XmlElement CreateBodyElement(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			return document.CreateElement(this.Prefix, "Body", this.NamespaceURI);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x000083B8 File Offset: 0x000073B8
		public virtual XmlElement CreateEnvelopeElement(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			return document.CreateElement(this.Prefix, "Envelope", this.NamespaceURI);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000083DF File Offset: 0x000073DF
		public virtual XmlElement CreateHeaderElement(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			return document.CreateElement(this.Prefix, "Header", this.NamespaceURI);
		}

		// Token: 0x060001F3 RID: 499
		public abstract Exception FromFaultXml(XmlElement element);

		// Token: 0x060001F4 RID: 500
		public abstract XmlElement GetFaultXml(XmlDocument document, Exception ex, string actor);

		// Token: 0x060001F5 RID: 501
		protected abstract string GetEncodedStringFromBoolean(bool value);

		// Token: 0x060001F6 RID: 502 RVA: 0x00008406 File Offset: 0x00007406
		public virtual string GetActorAttribute(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return element.GetAttribute(this.AttributeNameActor, this.NamespaceURI);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00008428 File Offset: 0x00007428
		public virtual bool GetMustUnderstand(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			string attribute = element.GetAttribute("mustUnderstand", this.NamespaceURI);
			return attribute != null && attribute.Length > 0 && SoapHelper.GetBooleanFromEncodedString(attribute);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00008469 File Offset: 0x00007469
		public virtual bool IsBodyElement(XmlElement element)
		{
			return element != null && element.LocalName == "Body" && element.NamespaceURI == this.NamespaceURI;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00008493 File Offset: 0x00007493
		public virtual bool IsEnvelopeElement(XmlElement element)
		{
			return element != null && element.LocalName == "Envelope" && element.NamespaceURI == this.NamespaceURI;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000084BD File Offset: 0x000074BD
		public virtual bool IsFaultElement(XmlElement element)
		{
			return element != null && element.LocalName == "Fault" && element.NamespaceURI == this.NamespaceURI;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000084E7 File Offset: 0x000074E7
		public virtual bool IsHeaderElement(XmlElement element)
		{
			return element != null && element.LocalName == "Header" && element.NamespaceURI == this.NamespaceURI;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00008511 File Offset: 0x00007511
		public virtual bool IsMustUnderstandAttribute(XmlAttribute attribute)
		{
			return attribute != null && attribute.LocalName == "mustUnderstand" && attribute.NamespaceURI == this.NamespaceURI;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000853B File Offset: 0x0000753B
		public virtual bool IsActorNext(Uri actor)
		{
			return this.ActorNextUri.Equals(actor);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000854C File Offset: 0x0000754C
		public virtual void SetActorAttribute(XmlDocument document, XmlElement element, string actor)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			Uri uri = new Uri(actor);
			if ((SoapHelper.Soap11.ActorNext.Equals(uri) && this.SoapVersion == SoapProtocolVersion.Soap12) || (SoapHelper.Soap12.ActorNext.Equals(uri) && this.SoapVersion == SoapProtocolVersion.Soap11))
			{
				throw new InvalidOperationException(SR.GetString("WSE2105"));
			}
			XmlAttribute xmlAttribute = document.CreateAttribute(this.Prefix, this.AttributeNameActor, this.NamespaceURI);
			xmlAttribute.InnerText = actor;
			element.Attributes.Append(xmlAttribute);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00008600 File Offset: 0x00007600
		public virtual void SetMustUnderstand(XmlDocument document, XmlElement element, bool mustUnderstand)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			XmlAttribute xmlAttribute = document.CreateAttribute(this.Prefix, "mustUnderstand", this.NamespaceURI);
			xmlAttribute.InnerText = this.GetEncodedStringFromBoolean(mustUnderstand);
			element.Attributes.Append(xmlAttribute);
		}

		// Token: 0x04000376 RID: 886
		public const string ServerUnavailable = "Server unavailable, please try later";

		// Token: 0x04000377 RID: 887
		public const string InvalidSoapMessage = "The message is not a valid SOAP message";

		// Token: 0x04000378 RID: 888
		public const string InvalidXmlMessage = "The message is not a valid XML message";

		// Token: 0x04000379 RID: 889
		public const string FramingContentType = "application/framing";

		// Token: 0x0400037A RID: 890
		public const string MethodPost = "POST";
	}
}
