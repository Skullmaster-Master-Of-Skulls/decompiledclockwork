using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace System.Web.Util
{
	// Token: 0x0200020A RID: 522
	internal static class XmlUtils
	{
		// Token: 0x0600198B RID: 6539 RVA: 0x0004FBD4 File Offset: 0x0004DDD4
		public static XmlDocument CreateXmlDocumentFromContent(string content)
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (AppSettings.RestrictXmlControls)
			{
				using (StringReader stringReader = new StringReader(content))
				{
					xmlDocument.Load(XmlUtils.CreateXmlReader(stringReader));
					return xmlDocument;
				}
			}
			xmlDocument.LoadXml(content);
			return xmlDocument;
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x0004FC28 File Offset: 0x0004DE28
		public static XPathDocument CreateXPathDocumentFromContent(string content)
		{
			StringReader stringReader = new StringReader(content);
			if (AppSettings.RestrictXmlControls)
			{
				return new XPathDocument(XmlUtils.CreateXmlReader(stringReader));
			}
			return new XPathDocument(stringReader);
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x0004FC58 File Offset: 0x0004DE58
		public static XmlReaderSettings CreateXmlReaderSettings()
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			if (AppSettings.RestrictXmlControls)
			{
				xmlReaderSettings.MaxCharactersFromEntities = XmlUtils.MaxEntityExpansion;
				xmlReaderSettings.XmlResolver = null;
				xmlReaderSettings.DtdProcessing = DtdProcessing.Parse;
			}
			return xmlReaderSettings;
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x0004FC8C File Offset: 0x0004DE8C
		public static XmlReader CreateXmlReader(string filepath)
		{
			if (AppSettings.RestrictXmlControls)
			{
				XmlUtils.NoEntitiesXmlTextReader noEntitiesXmlTextReader = new XmlUtils.NoEntitiesXmlTextReader(filepath);
				return XmlReader.Create(noEntitiesXmlTextReader, XmlUtils.CreateXmlReaderSettings());
			}
			return new XmlTextReader(filepath);
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x0004FCBC File Offset: 0x0004DEBC
		public static XmlReader CreateXmlReader(Stream datastream)
		{
			if (AppSettings.RestrictXmlControls)
			{
				XmlUtils.NoEntitiesXmlTextReader noEntitiesXmlTextReader = new XmlUtils.NoEntitiesXmlTextReader(datastream);
				return XmlReader.Create(noEntitiesXmlTextReader, XmlUtils.CreateXmlReaderSettings());
			}
			return new XmlTextReader(datastream);
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x0004FCEC File Offset: 0x0004DEEC
		public static XmlReader CreateXmlReader(TextReader reader)
		{
			if (AppSettings.RestrictXmlControls)
			{
				XmlUtils.NoEntitiesXmlTextReader noEntitiesXmlTextReader = new XmlUtils.NoEntitiesXmlTextReader(reader);
				return XmlReader.Create(noEntitiesXmlTextReader, XmlUtils.CreateXmlReaderSettings());
			}
			return new XmlTextReader(reader);
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x0004FD1C File Offset: 0x0004DF1C
		public static XmlReader CreateXmlReader(Stream contentStream, string baseURI)
		{
			if (AppSettings.RestrictXmlControls)
			{
				XmlUtils.NoEntitiesXmlTextReader noEntitiesXmlTextReader = new XmlUtils.NoEntitiesXmlTextReader(baseURI, contentStream);
				return XmlReader.Create(noEntitiesXmlTextReader, XmlUtils.CreateXmlReaderSettings());
			}
			return new XmlTextReader(baseURI, contentStream);
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x0004FD4D File Offset: 0x0004DF4D
		public static XmlReader CreateXmlReader(TextReader reader, string baseURI, XmlReaderSettings settings)
		{
			if (settings == null)
			{
				settings = XmlUtils.CreateXmlReaderSettings();
			}
			return XmlReader.Create(reader, settings, baseURI);
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x0004FD64 File Offset: 0x0004DF64
		public static XslCompiledTransform CreateXslCompiledTransform(XmlReader xmlReader)
		{
			XmlReader xmlReader2 = xmlReader;
			if (AppSettings.RestrictXmlControls)
			{
				XmlTextReader xmlTextReader = xmlReader as XmlTextReader;
				if (xmlTextReader != null)
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Ignore;
				}
				else
				{
					XmlReaderSettings xmlReaderSettings = xmlReader.Settings;
					if (xmlReaderSettings == null)
					{
						xmlReaderSettings = XmlUtils.CreateXmlReaderSettings();
					}
					xmlReaderSettings.DtdProcessing = DtdProcessing.Ignore;
					xmlReader2 = XmlReader.Create(xmlReader, xmlReaderSettings);
				}
			}
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			xslCompiledTransform.Load(xmlReader2, null, null);
			return xslCompiledTransform;
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x0004FDBC File Offset: 0x0004DFBC
		public static XslTransform CreateXslTransform(XmlReader reader)
		{
			if (!AppSettings.RestrictXmlControls)
			{
				XslTransform xslTransform = new XslTransform();
				xslTransform.Load(reader);
				return xslTransform;
			}
			return null;
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x0004FDE0 File Offset: 0x0004DFE0
		public static XslTransform CreateXslTransform(XmlReader reader, XmlResolver resolver)
		{
			if (!AppSettings.RestrictXmlControls)
			{
				XslTransform xslTransform = new XslTransform();
				xslTransform.Load(reader, resolver, null);
				return xslTransform;
			}
			return null;
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x0004FE06 File Offset: 0x0004E006
		public static XslTransform GetXslTransform(XslTransform xform)
		{
			if (!AppSettings.RestrictXmlControls)
			{
				return xform;
			}
			return null;
		}

		// Token: 0x040017DB RID: 6107
		public static readonly long MaxEntityExpansion = 1048576L;

		// Token: 0x02000948 RID: 2376
		private sealed class NoEntitiesXmlTextReader : XmlTextReader
		{
			// Token: 0x06006980 RID: 27008 RVA: 0x0017738D File Offset: 0x0017558D
			public NoEntitiesXmlTextReader()
			{
				this.Restrict();
			}

			// Token: 0x06006981 RID: 27009 RVA: 0x0017739B File Offset: 0x0017559B
			public NoEntitiesXmlTextReader(string filepath)
				: base(filepath)
			{
				this.Restrict();
			}

			// Token: 0x06006982 RID: 27010 RVA: 0x001773AA File Offset: 0x001755AA
			public NoEntitiesXmlTextReader(TextReader reader)
				: base(reader)
			{
				this.Restrict();
			}

			// Token: 0x06006983 RID: 27011 RVA: 0x001773B9 File Offset: 0x001755B9
			public NoEntitiesXmlTextReader(Stream datastream)
				: base(datastream)
			{
				this.Restrict();
			}

			// Token: 0x06006984 RID: 27012 RVA: 0x001773C8 File Offset: 0x001755C8
			public NoEntitiesXmlTextReader(string baseURI, Stream contentStream)
				: base(baseURI, contentStream)
			{
				this.Restrict();
			}

			// Token: 0x06006985 RID: 27013 RVA: 0x00006164 File Offset: 0x00004364
			public override void ResolveEntity()
			{
			}

			// Token: 0x06006986 RID: 27014 RVA: 0x001773D8 File Offset: 0x001755D8
			private void Restrict()
			{
				base.EntityHandling = EntityHandling.ExpandCharEntities;
				base.XmlResolver = null;
			}
		}
	}
}
