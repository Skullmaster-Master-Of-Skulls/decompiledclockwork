using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Provides specifications for protocols and data formats for the messages used in the action supported by the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x0200005B RID: 91
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class OperationBinding : NamedItem
	{
		// Token: 0x060002A6 RID: 678 RVA: 0x0000AB2E File Offset: 0x00008D2E
		internal void SetParent(Binding parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.Binding" /> of which the current <see cref="T:System.Web.Services.Description.OperationBinding" /> is a member.</summary>
		/// <returns>A binding of which the current <see cref="T:System.Web.Services.Description.OperationBinding" /> is a member.</returns>
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000AB37 File Offset: 0x00008D37
		public Binding Binding
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets the collection of extensibility elements specific to the current <see cref="T:System.Web.Services.Description.OperationBinding" />.</summary>
		/// <returns>A collection of extensibility elements.</returns>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000AB3F File Offset: 0x00008D3F
		[XmlIgnore]
		public override ServiceDescriptionFormatExtensionCollection Extensions
		{
			get
			{
				if (this.extensions == null)
				{
					this.extensions = new ServiceDescriptionFormatExtensionCollection(this);
				}
				return this.extensions;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Description.InputBinding" /> associated with the <see cref="T:System.Web.Services.Description.OperationBinding" />.</summary>
		/// <returns>An <see cref="T:System.Web.Services.Description.InputBinding" /> associated with the <see cref="T:System.Web.Services.Description.OperationBinding" />.</returns>
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000AB5B File Offset: 0x00008D5B
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000AB63 File Offset: 0x00008D63
		[XmlElement("input")]
		public InputBinding Input
		{
			get
			{
				return this.input;
			}
			set
			{
				if (this.input != null)
				{
					this.input.SetParent(null);
				}
				this.input = value;
				if (this.input != null)
				{
					this.input.SetParent(this);
				}
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Description.OutputBinding" /> associated with the <see cref="T:System.Web.Services.Description.OperationBinding" />.</summary>
		/// <returns>An <see cref="T:System.Web.Services.Description.OutputBinding" /> associated with the <see cref="T:System.Web.Services.Description.OperationBinding" />.</returns>
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000AB94 File Offset: 0x00008D94
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000AB9C File Offset: 0x00008D9C
		[XmlElement("output")]
		public OutputBinding Output
		{
			get
			{
				return this.output;
			}
			set
			{
				if (this.output != null)
				{
					this.output.SetParent(null);
				}
				this.output = value;
				if (this.output != null)
				{
					this.output.SetParent(this);
				}
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.FaultBindingCollection" /> associated with the <see cref="T:System.Web.Services.Description.OperationBinding" /> instance.</summary>
		/// <returns>A fault binding collection.</returns>
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000ABCD File Offset: 0x00008DCD
		[XmlElement("fault")]
		public FaultBindingCollection Faults
		{
			get
			{
				if (this.faults == null)
				{
					this.faults = new FaultBindingCollection(this);
				}
				return this.faults;
			}
		}

		// Token: 0x040002C6 RID: 710
		private ServiceDescriptionFormatExtensionCollection extensions;

		// Token: 0x040002C7 RID: 711
		private FaultBindingCollection faults;

		// Token: 0x040002C8 RID: 712
		private InputBinding input;

		// Token: 0x040002C9 RID: 713
		private OutputBinding output;

		// Token: 0x040002CA RID: 714
		private Binding parent;
	}
}
