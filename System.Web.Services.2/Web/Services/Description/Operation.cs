using System;
using System.ComponentModel;
using System.Text;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Provides an abstract definition of an action supported by the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x02000061 RID: 97
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class Operation : NamedItem
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x0000ACF5 File Offset: 0x00008EF5
		internal void SetParent(PortType parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.Operation" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.Operation" />.</returns>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000ACFE File Offset: 0x00008EFE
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

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.PortType" /> of which the <see cref="T:System.Web.Services.Description.Operation" /> is a member.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.PortType" /> object.</returns>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000AD1A File Offset: 0x00008F1A
		public PortType PortType
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets or sets an optional Remote Procedure Call (RPC) signature that orders specification for request-response or solicit-response operations.</summary>
		/// <returns>A list of names of the <see cref="T:System.Web.Services.Description.MessagePart" /> instances separated by a single space.</returns>
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000AD24 File Offset: 0x00008F24
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000AD7A File Offset: 0x00008F7A
		[XmlAttribute("parameterOrder")]
		[DefaultValue("")]
		public string ParameterOrderString
		{
			get
			{
				if (this.parameters == null)
				{
					return string.Empty;
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.parameters.Length; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(' ');
					}
					stringBuilder.Append(this.parameters[i]);
				}
				return stringBuilder.ToString();
			}
			set
			{
				if (value == null)
				{
					this.parameters = null;
					return;
				}
				this.parameters = value.Split(new char[] { ' ' });
			}
		}

		/// <summary>Gets or sets an array of the elements contained in the <see cref="P:System.Web.Services.Description.Operation.ParameterOrderString" />.</summary>
		/// <returns>An array of names of <see cref="T:System.Web.Services.Description.MessagePart" /> instances.</returns>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000AD9E File Offset: 0x00008F9E
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000ADA6 File Offset: 0x00008FA6
		[XmlIgnore]
		public string[] ParameterOrder
		{
			get
			{
				return this.parameters;
			}
			set
			{
				this.parameters = value;
			}
		}

		/// <summary>Gets the collection of instances of the <see cref="T:System.Web.Services.Description.Message" /> class defined by the current <see cref="T:System.Web.Services.Description.Operation" />.</summary>
		/// <returns>The collection of instances of the <see cref="T:System.Web.Services.Description.Message" /> class defined by the current <see cref="T:System.Web.Services.Description.Operation" />.</returns>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000ADAF File Offset: 0x00008FAF
		[XmlElement("input", typeof(OperationInput))]
		[XmlElement("output", typeof(OperationOutput))]
		public OperationMessageCollection Messages
		{
			get
			{
				if (this.messages == null)
				{
					this.messages = new OperationMessageCollection(this);
				}
				return this.messages;
			}
		}

		/// <summary>Gets the collection of faults, or error messages, defined by the current <see cref="T:System.Web.Services.Description.Operation" />.</summary>
		/// <returns>A collection of faults, or error messages, defined by the current operation.</returns>
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000ADCB File Offset: 0x00008FCB
		[XmlElement("fault")]
		public OperationFaultCollection Faults
		{
			get
			{
				if (this.faults == null)
				{
					this.faults = new OperationFaultCollection(this);
				}
				return this.faults;
			}
		}

		/// <summary>Returns a value that indicates whether the specified <see cref="T:System.Web.Services.Description.OperationBinding" /> matches with the <see cref="T:System.Web.Services.Description.Operation" />.</summary>
		/// <param name="operationBinding">An <see cref="T:System.Web.Services.Description.OperationBinding" /> to be checked to determine whether it matches with the <see cref="T:System.Web.Services.Description.Operation" />. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Services.Description.Operation" /> instance matches the <paramref name="operationBinding" /> parameter; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002CA RID: 714 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		public bool IsBoundBy(OperationBinding operationBinding)
		{
			if (operationBinding.Name != base.Name)
			{
				return false;
			}
			OperationMessage input = this.Messages.Input;
			if (input != null)
			{
				if (operationBinding.Input == null)
				{
					return false;
				}
				string messageName = this.GetMessageName(base.Name, input.Name, true);
				string messageName2 = this.GetMessageName(operationBinding.Name, operationBinding.Input.Name, true);
				if (messageName2 != messageName)
				{
					return false;
				}
			}
			else if (operationBinding.Input != null)
			{
				return false;
			}
			OperationMessage output = this.Messages.Output;
			if (output != null)
			{
				if (operationBinding.Output == null)
				{
					return false;
				}
				string messageName3 = this.GetMessageName(base.Name, output.Name, false);
				string messageName4 = this.GetMessageName(operationBinding.Name, operationBinding.Output.Name, false);
				if (messageName4 != messageName3)
				{
					return false;
				}
			}
			else if (operationBinding.Output != null)
			{
				return false;
			}
			return true;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000AEC8 File Offset: 0x000090C8
		private string GetMessageName(string operationName, string messageName, bool isInput)
		{
			if (messageName != null && messageName.Length > 0)
			{
				return messageName;
			}
			switch (this.Messages.Flow)
			{
			case OperationFlow.OneWay:
				if (isInput)
				{
					return operationName;
				}
				return null;
			case OperationFlow.Notification:
				return null;
			case OperationFlow.RequestResponse:
				if (isInput)
				{
					return operationName + "Request";
				}
				return operationName + "Response";
			case OperationFlow.SolicitResponse:
				return null;
			default:
				return null;
			}
		}

		// Token: 0x040002D4 RID: 724
		private string[] parameters;

		// Token: 0x040002D5 RID: 725
		private OperationMessageCollection messages;

		// Token: 0x040002D6 RID: 726
		private OperationFaultCollection faults;

		// Token: 0x040002D7 RID: 727
		private PortType parent;

		// Token: 0x040002D8 RID: 728
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
