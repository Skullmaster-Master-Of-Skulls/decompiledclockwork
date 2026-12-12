using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Telerik.Web.Apoc
{
	/// <summary>
	///     Provides a static method that applies an 
	///     XSL stylesheet to an XML document
	/// </summary>
	// Token: 0x020016A7 RID: 5799
	public sealed class XslTransformer
	{
		/// <summary>
		///     Private constructor to prevent instantiation
		/// </summary>
		// Token: 0x0600DFF4 RID: 57332 RVA: 0x0031D624 File Offset: 0x0031B824
		private XslTransformer()
		{
		}

		/// <summary>
		///     Applies the style sheet <i>xslFile</i> to the XML document 
		///     identified by <i>xmlFile</i>.    
		/// </summary>
		/// <param name="xmlFile">Path to an XML document</param>
		/// <param name="xslFile">Path to an XSL stylesheet</param>
		/// <returns>A Stream representing a sequence of XSL:FO elements</returns>
		/// <exception cref="T:Telerik.Web.Apoc.ApocException">
		///     The files <i>xmlFile</i> and <i>xslFile</i> do not exist or are 
		///     inaccessible.  The XSL file cannot be compiled
		/// </exception>
		/// <remarks>
		///     This method will create a temporary filename in the system's 
		///     temporary directory, which is automatically deleted when the 
		///     returned stream is closed.
		///     <seealso cref="T:System.Xml.Xsl.XslTransform" />
		/// </remarks>
		// Token: 0x0600DFF5 RID: 57333 RVA: 0x0031D62C File Offset: 0x0031B82C
		public static Stream Transform(string xmlFile, string xslFile)
		{
			if (!File.Exists(xslFile))
			{
				throw new ApocException(string.Format("XSL file {0} does not exist", xslFile));
			}
			XmlTextReader xmlTextReader = null;
			XmlTextReader xmlTextReader2 = null;
			Stream stream;
			try
			{
				xmlTextReader = new XmlTextReader(xmlFile);
				xmlTextReader2 = new XmlTextReader(xslFile);
				XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
				xslCompiledTransform.Load(xmlTextReader2);
				XPathDocument xpathDocument = new XPathDocument(xmlTextReader);
				MemoryStream memoryStream = new MemoryStream();
				TextWriter textWriter = new StreamWriter(memoryStream);
				xslCompiledTransform.Transform(xpathDocument, null, textWriter);
				textWriter.Flush();
				memoryStream.Seek(0L, SeekOrigin.Begin);
				stream = memoryStream;
			}
			catch (Exception ex)
			{
				throw new ApocException(ex);
			}
			finally
			{
				if (xmlTextReader != null && xmlTextReader.ReadState != ReadState.Closed)
				{
					xmlTextReader.Close();
				}
				if (xmlTextReader2 != null && xmlTextReader2.ReadState != ReadState.Closed)
				{
					xmlTextReader2.Close();
				}
			}
			return stream;
		}
	}
}
