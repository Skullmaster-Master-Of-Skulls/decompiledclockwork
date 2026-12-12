using System;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents a message type passed by the action of an XML Web service.</summary>
	// Token: 0x0200005D RID: 93
	public abstract class OperationMessage : NamedItem
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x0000AC64 File Offset: 0x00008E64
		internal void SetParent(Operation parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.Operation" /> of which the <see cref="T:System.Web.Services.Description.OperationMessage" /> is a member.</summary>
		/// <returns>The operation of which the <see cref="T:System.Web.Services.Description.OperationMessage" /> is a member.</returns>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000AC6D File Offset: 0x00008E6D
		public Operation Operation
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets or sets an abstract, typed definition of the data being communicated.</summary>
		/// <returns>An XML qualified name.</returns>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000AC75 File Offset: 0x00008E75
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000AC7D File Offset: 0x00008E7D
		[XmlAttribute("message")]
		public XmlQualifiedName Message
		{
			get
			{
				return this.message;
			}
			set
			{
				this.message = value;
			}
		}

		// Token: 0x040002CF RID: 719
		private XmlQualifiedName message = XmlQualifiedName.Empty;

		// Token: 0x040002D0 RID: 720
		private Operation parent;
	}
}
