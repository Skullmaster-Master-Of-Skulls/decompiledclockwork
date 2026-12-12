using System;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownNode" /> event.</summary>
	// Token: 0x020001C6 RID: 454
	public class XmlNodeEventArgs : EventArgs
	{
		// Token: 0x06001F0D RID: 7949 RVA: 0x000A9128 File Offset: 0x000A7328
		internal XmlNodeEventArgs(XmlNode xmlNode, int lineNumber, int linePosition, object o)
		{
			this.o = o;
			this.xmlNode = xmlNode;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		/// <summary>Gets the object being deserialized.</summary>
		/// <returns>The <see cref="T:System.Object" /> being deserialized.</returns>
		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001F0E RID: 7950 RVA: 0x000A914D File Offset: 0x000A734D
		public object ObjectBeingDeserialized
		{
			get
			{
				return this.o;
			}
		}

		/// <summary>Gets the type of the XML node being deserialized.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNodeType" /> that represents the XML node being deserialized.</returns>
		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001F0F RID: 7951 RVA: 0x000A9155 File Offset: 0x000A7355
		public XmlNodeType NodeType
		{
			get
			{
				return this.xmlNode.NodeType;
			}
		}

		/// <summary>Gets the name of the XML node being deserialized.</summary>
		/// <returns>The name of the node being deserialized.</returns>
		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001F10 RID: 7952 RVA: 0x000A9162 File Offset: 0x000A7362
		public string Name
		{
			get
			{
				return this.xmlNode.Name;
			}
		}

		/// <summary>Gets the XML local name of the XML node being deserialized.</summary>
		/// <returns>The XML local name of the node being deserialized.</returns>
		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001F11 RID: 7953 RVA: 0x000A916F File Offset: 0x000A736F
		public string LocalName
		{
			get
			{
				return this.xmlNode.LocalName;
			}
		}

		/// <summary>Gets the namespace URI that is associated with the XML node being deserialized.</summary>
		/// <returns>The namespace URI that is associated with the XML node being deserialized.</returns>
		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001F12 RID: 7954 RVA: 0x000A917C File Offset: 0x000A737C
		public string NamespaceURI
		{
			get
			{
				return this.xmlNode.NamespaceURI;
			}
		}

		/// <summary>Gets the text of the XML node being deserialized.</summary>
		/// <returns>The text of the XML node being deserialized.</returns>
		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001F13 RID: 7955 RVA: 0x000A9189 File Offset: 0x000A7389
		public string Text
		{
			get
			{
				return this.xmlNode.Value;
			}
		}

		/// <summary>Gets the line number of the unknown XML node.</summary>
		/// <returns>The line number of the unknown XML node.</returns>
		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001F14 RID: 7956 RVA: 0x000A9196 File Offset: 0x000A7396
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the position in the line of the unknown XML node.</summary>
		/// <returns>The position number of the unknown XML node.</returns>
		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001F15 RID: 7957 RVA: 0x000A919E File Offset: 0x000A739E
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		// Token: 0x04000CFE RID: 3326
		private object o;

		// Token: 0x04000CFF RID: 3327
		private XmlNode xmlNode;

		// Token: 0x04000D00 RID: 3328
		private int lineNumber;

		// Token: 0x04000D01 RID: 3329
		private int linePosition;
	}
}
