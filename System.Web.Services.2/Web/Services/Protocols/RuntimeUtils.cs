using System;
using System.Globalization;
using System.IO;
using System.Web.Services.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000F0 RID: 240
	internal class RuntimeUtils
	{
		// Token: 0x06000806 RID: 2054 RVA: 0x000020FD File Offset: 0x000002FD
		private RuntimeUtils()
		{
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0003BAA0 File Offset: 0x00039CA0
		internal static XmlDeserializationEvents GetDeserializationEvents()
		{
			return new XmlDeserializationEvents
			{
				OnUnknownElement = new XmlElementEventHandler(RuntimeUtils.OnUnknownElement),
				OnUnknownAttribute = new XmlAttributeEventHandler(RuntimeUtils.OnUnknownAttribute)
			};
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0003BADC File Offset: 0x00039CDC
		private static void OnUnknownAttribute(object sender, XmlAttributeEventArgs e)
		{
			if (e.Attr == null)
			{
				return;
			}
			if (RuntimeUtils.IsKnownNamespace(e.Attr.NamespaceURI))
			{
				return;
			}
			Tracing.OnUnknownAttribute(sender, e);
			if (e.ExpectedAttributes == null)
			{
				throw new InvalidOperationException(Res.GetString("WebUnknownAttribute", new object[]
				{
					e.Attr.Name,
					e.Attr.Value
				}));
			}
			if (e.ExpectedAttributes.Length == 0)
			{
				throw new InvalidOperationException(Res.GetString("WebUnknownAttribute2", new object[]
				{
					e.Attr.Name,
					e.Attr.Value
				}));
			}
			throw new InvalidOperationException(Res.GetString("WebUnknownAttribute3", new object[]
			{
				e.Attr.Name,
				e.Attr.Value,
				e.ExpectedAttributes
			}));
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0003BBC0 File Offset: 0x00039DC0
		internal static string ElementString(XmlElement element)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			stringWriter.Write("<");
			stringWriter.Write(element.Name);
			if (element.NamespaceURI != null && element.NamespaceURI.Length > 0)
			{
				stringWriter.Write(" xmlns");
				if (element.Prefix != null && element.Prefix.Length > 0)
				{
					stringWriter.Write(":");
					stringWriter.Write(element.Prefix);
				}
				stringWriter.Write("='");
				stringWriter.Write(element.NamespaceURI);
				stringWriter.Write("'");
			}
			stringWriter.Write(">..</");
			stringWriter.Write(element.Name);
			stringWriter.Write(">");
			return stringWriter.ToString();
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0003BC88 File Offset: 0x00039E88
		internal static void OnUnknownElement(object sender, XmlElementEventArgs e)
		{
			if (e.Element == null)
			{
				return;
			}
			string text = RuntimeUtils.ElementString(e.Element);
			Tracing.OnUnknownElement(sender, e);
			if (e.ExpectedElements == null)
			{
				throw new InvalidOperationException(Res.GetString("WebUnknownElement", new object[] { text }));
			}
			if (e.ExpectedElements.Length == 0)
			{
				throw new InvalidOperationException(Res.GetString("WebUnknownElement1", new object[] { text }));
			}
			throw new InvalidOperationException(Res.GetString("WebUnknownElement2", new object[] { text, e.ExpectedElements }));
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0003BD1C File Offset: 0x00039F1C
		internal static bool IsKnownNamespace(string ns)
		{
			return ns == "http://www.w3.org/2001/XMLSchema-instance" || ns == "http://www.w3.org/XML/1998/namespace" || (ns == "http://schemas.xmlsoap.org/soap/encoding/" || ns == "http://schemas.xmlsoap.org/soap/envelope/") || (ns == "http://www.w3.org/2003/05/soap-envelope" || ns == "http://www.w3.org/2003/05/soap-encoding" || ns == "http://www.w3.org/2003/05/soap-rpc");
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0003BD8D File Offset: 0x00039F8D
		internal static string EscapeUri(Uri uri)
		{
			if (null == uri)
			{
				throw new ArgumentNullException("uri");
			}
			return uri.GetComponents(UriComponents.SerializationInfoString, UriFormat.UriEscaped).Replace("#", "%23");
		}
	}
}
