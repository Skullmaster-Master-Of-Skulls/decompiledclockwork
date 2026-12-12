using System;

namespace System.Xml.Serialization
{
	/// <summary>Contains fields that can be used to pass event delegates to a thread-safe <see cref="Overload:System.Xml.Serialization.XmlSerializer.Deserialize" /> method of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</summary>
	// Token: 0x020001B8 RID: 440
	public struct XmlDeserializationEvents
	{
		/// <summary>Gets or sets an object that represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownNode" /> event.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlNodeEventHandler" /> that points to the event handler.</returns>
		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001E76 RID: 7798 RVA: 0x000A7905 File Offset: 0x000A5B05
		// (set) Token: 0x06001E77 RID: 7799 RVA: 0x000A790D File Offset: 0x000A5B0D
		public XmlNodeEventHandler OnUnknownNode
		{
			get
			{
				return this.onUnknownNode;
			}
			set
			{
				this.onUnknownNode = value;
			}
		}

		/// <summary>Gets or sets an object that represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownAttribute" /> event.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlAttributeEventHandler" /> that points to the event handler.</returns>
		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x000A7916 File Offset: 0x000A5B16
		// (set) Token: 0x06001E79 RID: 7801 RVA: 0x000A791E File Offset: 0x000A5B1E
		public XmlAttributeEventHandler OnUnknownAttribute
		{
			get
			{
				return this.onUnknownAttribute;
			}
			set
			{
				this.onUnknownAttribute = value;
			}
		}

		/// <summary>Gets or sets an object that represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownElement" /> event.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlElementEventHandler" /> that points to the event handler.</returns>
		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x000A7927 File Offset: 0x000A5B27
		// (set) Token: 0x06001E7B RID: 7803 RVA: 0x000A792F File Offset: 0x000A5B2F
		public XmlElementEventHandler OnUnknownElement
		{
			get
			{
				return this.onUnknownElement;
			}
			set
			{
				this.onUnknownElement = value;
			}
		}

		/// <summary>Gets or sets an object that represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnreferencedObject" /> event.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.UnreferencedObjectEventHandler" /> that points to the event handler.</returns>
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x000A7938 File Offset: 0x000A5B38
		// (set) Token: 0x06001E7D RID: 7805 RVA: 0x000A7940 File Offset: 0x000A5B40
		public UnreferencedObjectEventHandler OnUnreferencedObject
		{
			get
			{
				return this.onUnreferencedObject;
			}
			set
			{
				this.onUnreferencedObject = value;
			}
		}

		// Token: 0x04000CDB RID: 3291
		private XmlNodeEventHandler onUnknownNode;

		// Token: 0x04000CDC RID: 3292
		private XmlAttributeEventHandler onUnknownAttribute;

		// Token: 0x04000CDD RID: 3293
		private XmlElementEventHandler onUnknownElement;

		// Token: 0x04000CDE RID: 3294
		private UnreferencedObjectEventHandler onUnreferencedObject;

		// Token: 0x04000CDF RID: 3295
		internal object sender;
	}
}
