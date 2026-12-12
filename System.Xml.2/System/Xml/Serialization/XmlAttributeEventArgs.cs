using System;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownAttribute" /> event.</summary>
	// Token: 0x020001C2 RID: 450
	public class XmlAttributeEventArgs : EventArgs
	{
		// Token: 0x06001EF9 RID: 7929 RVA: 0x000A9062 File Offset: 0x000A7262
		internal XmlAttributeEventArgs(XmlAttribute attr, int lineNumber, int linePosition, object o, string qnames)
		{
			this.attr = attr;
			this.o = o;
			this.qnames = qnames;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		/// <summary>Gets the object being deserialized.</summary>
		/// <returns>The object being deserialized.</returns>
		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001EFA RID: 7930 RVA: 0x000A908F File Offset: 0x000A728F
		public object ObjectBeingDeserialized
		{
			get
			{
				return this.o;
			}
		}

		/// <summary>Gets an object that represents the unknown XML attribute.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlAttribute" /> that represents the unknown XML attribute.</returns>
		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001EFB RID: 7931 RVA: 0x000A9097 File Offset: 0x000A7297
		public XmlAttribute Attr
		{
			get
			{
				return this.attr;
			}
		}

		/// <summary>Gets the line number of the unknown XML attribute.</summary>
		/// <returns>The line number of the unknown XML attribute.</returns>
		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001EFC RID: 7932 RVA: 0x000A909F File Offset: 0x000A729F
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the position in the line of the unknown XML attribute.</summary>
		/// <returns>The position number of the unknown XML attribute.</returns>
		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001EFD RID: 7933 RVA: 0x000A90A7 File Offset: 0x000A72A7
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		/// <summary>Gets a comma-delimited list of XML attribute names expected to be in an XML document instance.</summary>
		/// <returns>A comma-delimited list of XML attribute names. Each name is in the following format: <paramref name="namespace" />:<paramref name="name" />.</returns>
		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001EFE RID: 7934 RVA: 0x000A90AF File Offset: 0x000A72AF
		public string ExpectedAttributes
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

		// Token: 0x04000CF4 RID: 3316
		private object o;

		// Token: 0x04000CF5 RID: 3317
		private XmlAttribute attr;

		// Token: 0x04000CF6 RID: 3318
		private string qnames;

		// Token: 0x04000CF7 RID: 3319
		private int lineNumber;

		// Token: 0x04000CF8 RID: 3320
		private int linePosition;
	}
}
