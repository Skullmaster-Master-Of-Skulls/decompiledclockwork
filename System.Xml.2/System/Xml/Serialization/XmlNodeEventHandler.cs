using System;

namespace System.Xml.Serialization
{
	/// <summary>Represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownNode" /> event of an <see cref="T:System.Xml.Serialization.XmlSerializer" />.</summary>
	/// <param name="sender">The source of the event. </param>
	/// <param name="e">An <see cref="T:System.Xml.Serialization.XmlNodeEventArgs" /> that contains the event data. </param>
	// Token: 0x020001C5 RID: 453
	// (Invoke) Token: 0x06001F0A RID: 7946
	public delegate void XmlNodeEventHandler(object sender, XmlNodeEventArgs e);
}
