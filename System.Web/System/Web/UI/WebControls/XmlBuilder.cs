using System;
using System.Collections;
using System.IO;
using System.Web.Util;
using System.Xml;

namespace System.Web.UI.WebControls
{
	/// <summary>Interacts with the parser to build the <see cref="T:System.Web.UI.WebControls.Xml" /> control.</summary>
	// Token: 0x0200051F RID: 1311
	public class XmlBuilder : ControlBuilder
	{
		/// <summary>Adds literal content to the control.</summary>
		/// <param name="s">The literal content to add to the control.</param>
		// Token: 0x06004250 RID: 16976 RVA: 0x00006164 File Offset: 0x00004364
		public override void AppendLiteralString(string s)
		{
		}

		/// <summary>Obtains the <see cref="T:System.Type" /> for the <see cref="T:System.Web.UI.WebControls.Xml" /> control's specified child control.</summary>
		/// <param name="tagName">The tag name of the child control.</param>
		/// <param name="attribs">An array of attributes contained in the child control.</param>
		/// <returns>The <see cref="M:System.Web.UI.ControlBuilder.GetChildControlType(System.String,System.Collections.IDictionary)" /> method is overridden to always return <see langword="null" />.</returns>
		// Token: 0x06004251 RID: 16977 RVA: 0x0000298D File Offset: 0x00000B8D
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			return null;
		}

		/// <summary>Determines whether the <see cref="T:System.Web.UI.WebControls.Xml" /> control needs to get its inner text.</summary>
		/// <returns>The <see cref="M:System.Web.UI.ControlBuilder.NeedsTagInnerText" /> method is overridden to always return <see langword="true" />.</returns>
		// Token: 0x06004252 RID: 16978 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool NeedsTagInnerText()
		{
			return true;
		}

		/// <summary>Sets the <see cref="T:System.Web.UI.WebControls.Xml" /> control's inner text. </summary>
		/// <param name="text">The value to insert as the inner text. </param>
		/// <exception cref="T:System.Xml.XmlException">The <see cref="T:System.String" /> object passed in is not well-formed XML.</exception>
		// Token: 0x06004253 RID: 16979 RVA: 0x000D86A8 File Offset: 0x000D68A8
		public override void SetTagInnerText(string text)
		{
			if (!Util.IsWhiteSpaceString(text))
			{
				int num = Util.FirstNonWhiteSpaceIndex(text);
				string text2 = text.Substring(num);
				base.Line += Util.LineCount(text, 0, num);
				XmlDocument xmlDocument = new XmlDocument();
				XmlReaderSettings xmlReaderSettings = XmlUtils.CreateXmlReaderSettings();
				xmlReaderSettings.LineNumberOffset = base.Line - 1;
				xmlReaderSettings.DtdProcessing = DtdProcessing.Parse;
				xmlReaderSettings.CheckCharacters = false;
				XmlReader xmlReader = XmlUtils.CreateXmlReader(new StringReader(text2), string.Empty, xmlReaderSettings);
				try
				{
					xmlDocument.Load(xmlReader);
				}
				catch (XmlException ex)
				{
					if (ex.LineNumber >= 0)
					{
						base.Line = ex.LineNumber;
					}
					throw;
				}
				base.AppendLiteralString(text);
			}
		}
	}
}
