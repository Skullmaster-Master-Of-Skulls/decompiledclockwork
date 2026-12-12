using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace iTextSharp.text.xml
{
	/// <summary>
	/// The <CODE>ParserBase</CODE>-class provides XML document parsing.
	/// </summary>
	// Token: 0x02000049 RID: 73
	public abstract class ParserBase
	{
		// Token: 0x060001EB RID: 491 RVA: 0x0000A45C File Offset: 0x0000945C
		public void Parse(XmlDocument xDoc)
		{
			string outerXml = xDoc.OuterXml;
			StringReader stringReader = new StringReader(outerXml);
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			this.Parse(xmlTextReader);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000A488 File Offset: 0x00009488
		public void Parse(XmlTextReader reader)
		{
			try
			{
				while (reader.Read())
				{
					XmlNodeType nodeType = reader.NodeType;
					switch (nodeType)
					{
					case XmlNodeType.Element:
					{
						string namespaceURI = reader.NamespaceURI;
						string name = reader.Name;
						bool isEmptyElement = reader.IsEmptyElement;
						Hashtable hashtable = new Hashtable();
						if (reader.HasAttributes)
						{
							for (int i = 0; i < reader.AttributeCount; i++)
							{
								reader.MoveToAttribute(i);
								hashtable.Add(reader.Name, reader.Value);
							}
						}
						this.StartElement(namespaceURI, name, name, hashtable);
						if (isEmptyElement)
						{
							this.EndElement(namespaceURI, name, name);
						}
						break;
					}
					case XmlNodeType.Attribute:
						break;
					case XmlNodeType.Text:
						this.Characters(reader.Value, 0, reader.Value.Length);
						break;
					default:
						switch (nodeType)
						{
						case XmlNodeType.Whitespace:
							this.Characters(reader.Value, 0, reader.Value.Length);
							break;
						case XmlNodeType.EndElement:
							this.EndElement(reader.NamespaceURI, reader.Name, reader.Name);
							break;
						}
						break;
					}
				}
			}
			catch (XmlException ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				if (reader != null)
				{
					reader.Close();
				}
			}
		}

		/// <summary>
		/// Begins the process of processing an XML document
		/// </summary>
		/// <param name="url">the XML document to parse</param>
		// Token: 0x060001ED RID: 493 RVA: 0x0000A5E8 File Offset: 0x000095E8
		public void Parse(string url)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(url);
			this.Parse(xmlTextReader);
		}

		/// <summary>
		/// This method gets called when a start tag is encountered.
		/// </summary>
		/// <param name="uri"></param>
		/// <param name="lname"></param>
		/// <param name="name">the name of the tag that is encountered</param>
		/// <param name="attrs">the list of attributes</param>
		// Token: 0x060001EE RID: 494
		public abstract void StartElement(string uri, string lname, string name, Hashtable attrs);

		/// <summary>
		/// This method gets called when an end tag is encountered.
		/// </summary>
		/// <param name="uri"></param>
		/// <param name="lname"></param>
		/// <param name="name">the name of the tag that ends</param>
		// Token: 0x060001EF RID: 495
		public abstract void EndElement(string uri, string lname, string name);

		/// <summary>
		/// This method gets called when characters are encountered.
		/// </summary>
		/// <param name="content">an array of characters</param>
		/// <param name="start">the start position in the array</param>
		/// <param name="length">the number of characters to read from the array</param>
		// Token: 0x060001F0 RID: 496
		public abstract void Characters(string content, int start, int length);
	}
}
