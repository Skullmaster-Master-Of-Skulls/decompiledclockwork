using System;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownElement" /> event.</summary>
	// Token: 0x020001C4 RID: 452
	public class XmlElementEventArgs : EventArgs
	{
		// Token: 0x06001F03 RID: 7939 RVA: 0x000A90C5 File Offset: 0x000A72C5
		internal XmlElementEventArgs(XmlElement elem, int lineNumber, int linePosition, object o, string qnames)
		{
			this.elem = elem;
			this.o = o;
			this.qnames = qnames;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		/// <summary>Gets the object the <see cref="T:System.Xml.Serialization.XmlSerializer" /> is deserializing.</summary>
		/// <returns>The object that is being deserialized by the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</returns>
		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001F04 RID: 7940 RVA: 0x000A90F2 File Offset: 0x000A72F2
		public object ObjectBeingDeserialized
		{
			get
			{
				return this.o;
			}
		}

		/// <summary>Gets the object that represents the unknown XML element.</summary>
		/// <returns>The object that represents the unknown XML element.</returns>
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001F05 RID: 7941 RVA: 0x000A90FA File Offset: 0x000A72FA
		public XmlElement Element
		{
			get
			{
				return this.elem;
			}
		}

		/// <summary>Gets the line number where the unknown element was encountered if the XML reader is an <see cref="T:System.Xml.XmlTextReader" />.</summary>
		/// <returns>The line number where the unknown element was encountered if the XML reader is an <see cref="T:System.Xml.XmlTextReader" />; otherwise, -1.</returns>
		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001F06 RID: 7942 RVA: 0x000A9102 File Offset: 0x000A7302
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the place in the line where the unknown element occurs if the XML reader is an <see cref="T:System.Xml.XmlTextReader" />.</summary>
		/// <returns>The number in the line where the unknown element occurs if the XML reader is an <see cref="T:System.Xml.XmlTextReader" />; otherwise, -1.</returns>
		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001F07 RID: 7943 RVA: 0x000A910A File Offset: 0x000A730A
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		/// <summary>Gets a comma-delimited list of XML element names expected to be in an XML document instance.</summary>
		/// <returns>A comma-delimited list of XML element names. Each name is in the following format: <paramref name="namespace" />:<paramref name="name" />.</returns>
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001F08 RID: 7944 RVA: 0x000A9112 File Offset: 0x000A7312
		public string ExpectedElements
		{
			get
			{
				if (this.qnames != null)
				{
					return this.qnames;
				}
				return string.Empty;
			}
		}

		// Token: 0x04000CF9 RID: 3321
		private object o;

		// Token: 0x04000CFA RID: 3322
		private XmlElement elem;

		// Token: 0x04000CFB RID: 3323
		private string qnames;

		// Token: 0x04000CFC RID: 3324
		private int lineNumber;

		// Token: 0x04000CFD RID: 3325
		private int linePosition;
	}
}
