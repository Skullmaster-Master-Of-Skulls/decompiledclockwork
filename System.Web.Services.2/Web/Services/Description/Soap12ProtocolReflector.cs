using System;
using System.Collections;
using System.Web.Services.Protocols;
using System.Xml;

namespace System.Web.Services.Description
{
	// Token: 0x02000085 RID: 133
	internal class Soap12ProtocolReflector : SoapProtocolReflector
	{
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00007222 File Offset: 0x00005422
		internal override WsiProfiles ConformsTo
		{
			get
			{
				return WsiProfiles.None;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0002A6F4 File Offset: 0x000288F4
		public override string ProtocolName
		{
			get
			{
				return "Soap12";
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0002A7EF File Offset: 0x000289EF
		protected override void BeginClass()
		{
			this.requestElements = new Hashtable();
			this.actions = new Hashtable();
			this.soap11PortType = null;
			base.BeginClass();
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0002A814 File Offset: 0x00028A14
		protected override bool ReflectMethod()
		{
			if (base.ReflectMethod())
			{
				if (base.Binding != null)
				{
					this.soap11PortType = base.SoapMethod.portType;
					if (this.soap11PortType != base.Binding.Type)
					{
						base.HeaderMessages.Clear();
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0002A868 File Offset: 0x00028A68
		protected override void EndClass()
		{
			if (base.PortType == null || base.Binding == null)
			{
				return;
			}
			if (this.soap11PortType != null && this.soap11PortType != base.Binding.Type)
			{
				foreach (object obj in base.PortType.Operations)
				{
					Operation operation = (Operation)obj;
					foreach (object obj2 in operation.Messages)
					{
						OperationMessage operationMessage = (OperationMessage)obj2;
						ServiceDescription serviceDescription = base.GetServiceDescription(operationMessage.Message.Namespace);
						if (serviceDescription != null)
						{
							Message message = serviceDescription.Messages[operationMessage.Message.Name];
							if (message != null)
							{
								serviceDescription.Messages.Remove(message);
							}
						}
					}
				}
				base.Binding.Type = this.soap11PortType;
				base.PortType.ServiceDescription.PortTypes.Remove(base.PortType);
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0002A9B8 File Offset: 0x00028BB8
		protected override SoapBinding CreateSoapBinding(SoapBindingStyle style)
		{
			return new Soap12Binding
			{
				Transport = "http://schemas.xmlsoap.org/soap/http",
				Style = style
			};
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0002A9E0 File Offset: 0x00028BE0
		protected override SoapAddressBinding CreateSoapAddressBinding(string serviceUrl)
		{
			Soap12AddressBinding soapAddress = new Soap12AddressBinding();
			soapAddress.Location = serviceUrl;
			if (base.UriFixups != null)
			{
				base.UriFixups.Add(delegate(Uri current)
				{
					soapAddress.Location = DiscoveryServerType.CombineUris(current, soapAddress.Location);
				});
			}
			return soapAddress;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0002AA30 File Offset: 0x00028C30
		protected override SoapOperationBinding CreateSoapOperationBinding(SoapBindingStyle style, string action)
		{
			Soap12OperationBinding soap12OperationBinding = new Soap12OperationBinding();
			soap12OperationBinding.SoapAction = action;
			soap12OperationBinding.Style = style;
			soap12OperationBinding.Method = base.SoapMethod;
			this.DealWithAmbiguity(action, base.SoapMethod.requestElementName.ToString(), soap12OperationBinding);
			return soap12OperationBinding;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0002AA78 File Offset: 0x00028C78
		protected override SoapBodyBinding CreateSoapBodyBinding(SoapBindingUse use, string ns)
		{
			Soap12BodyBinding soap12BodyBinding = new Soap12BodyBinding();
			soap12BodyBinding.Use = use;
			if (use == SoapBindingUse.Encoded)
			{
				soap12BodyBinding.Encoding = "http://www.w3.org/2003/05/soap-encoding";
			}
			soap12BodyBinding.Namespace = ns;
			return soap12BodyBinding;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0002AAA9 File Offset: 0x00028CA9
		protected override SoapHeaderBinding CreateSoapHeaderBinding(XmlQualifiedName message, string partName, SoapBindingUse use)
		{
			return this.CreateSoapHeaderBinding(message, partName, null, use);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0002AAB8 File Offset: 0x00028CB8
		protected override SoapHeaderBinding CreateSoapHeaderBinding(XmlQualifiedName message, string partName, string ns, SoapBindingUse use)
		{
			Soap12HeaderBinding soap12HeaderBinding = new Soap12HeaderBinding();
			soap12HeaderBinding.Message = message;
			soap12HeaderBinding.Part = partName;
			soap12HeaderBinding.Namespace = ns;
			soap12HeaderBinding.Use = use;
			if (use == SoapBindingUse.Encoded)
			{
				soap12HeaderBinding.Encoding = "http://www.w3.org/2003/05/soap-encoding";
			}
			return soap12HeaderBinding;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0002AAFC File Offset: 0x00028CFC
		private void DealWithAmbiguity(string action, string requestElement, Soap12OperationBinding operation)
		{
			Soap12OperationBinding soap12OperationBinding = (Soap12OperationBinding)this.actions[action];
			if (soap12OperationBinding != null)
			{
				operation.DuplicateBySoapAction = soap12OperationBinding;
				soap12OperationBinding.DuplicateBySoapAction = operation;
				this.CheckOperationDuplicates(soap12OperationBinding);
			}
			else
			{
				this.actions[action] = operation;
			}
			Soap12OperationBinding soap12OperationBinding2 = (Soap12OperationBinding)this.requestElements[requestElement];
			if (soap12OperationBinding2 != null)
			{
				operation.DuplicateByRequestElement = soap12OperationBinding2;
				soap12OperationBinding2.DuplicateByRequestElement = operation;
				this.CheckOperationDuplicates(soap12OperationBinding2);
			}
			else
			{
				this.requestElements[requestElement] = operation;
			}
			this.CheckOperationDuplicates(operation);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0002AB84 File Offset: 0x00028D84
		private void CheckOperationDuplicates(Soap12OperationBinding operation)
		{
			if (operation.DuplicateByRequestElement == null)
			{
				operation.SoapActionRequired = false;
				return;
			}
			if (operation.DuplicateBySoapAction != null)
			{
				throw new InvalidOperationException(Res.GetString("TheMethodsAndUseTheSameRequestElementAndSoapActionXmlns6", new object[]
				{
					operation.Method.name,
					operation.DuplicateByRequestElement.Method.name,
					operation.Method.requestElementName.Name,
					operation.Method.requestElementName.Namespace,
					operation.DuplicateBySoapAction.Method.name,
					operation.Method.action
				}));
			}
			operation.SoapActionRequired = true;
		}

		// Token: 0x040003F6 RID: 1014
		private Hashtable requestElements;

		// Token: 0x040003F7 RID: 1015
		private Hashtable actions;

		// Token: 0x040003F8 RID: 1016
		private XmlQualifiedName soap11PortType;
	}
}
