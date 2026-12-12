using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000C5 RID: 197
	internal class SoapServiceType : SoapReceiverType
	{
		// Token: 0x06000641 RID: 1601 RVA: 0x0001A638 File Offset: 0x00019638
		public SoapServiceType(Type type)
			: base(type)
		{
			this.BuildActionTable();
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0001A647 File Offset: 0x00019647
		public IDictionary ActionTable
		{
			get
			{
				return this._actionTable;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0001A64F File Offset: 0x0001964F
		public IDictionary ResponseActionTable
		{
			get
			{
				return this._responseActionTable;
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001A658 File Offset: 0x00019658
		private void BuildActionTable()
		{
			this._actionTable = new HybridDictionary();
			this._responseActionTable = new HybridDictionary();
			foreach (MethodInfo methodInfo in base.ReceiverType.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public))
			{
				foreach (object obj in methodInfo.GetCustomAttributes(true))
				{
					SoapMethodAttribute soapMethodAttribute = obj as SoapMethodAttribute;
					if (soapMethodAttribute != null)
					{
						if (this._actionTable.Contains(soapMethodAttribute.SoapAction))
						{
							throw new InvalidOperationException(SR.GetString("WSE823", new object[]
							{
								methodInfo.ReflectedType.FullName,
								soapMethodAttribute.SoapAction
							}));
						}
						this._actionTable.Add(soapMethodAttribute.SoapAction, methodInfo);
						this._responseActionTable.Add(soapMethodAttribute.SoapAction, soapMethodAttribute.ResponseAction);
					}
				}
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001A749 File Offset: 0x00019749
		protected override void ProcessAttribute(object attribute)
		{
			if (attribute is SoapServiceAttribute)
			{
				this._serviceAttribute = attribute as SoapServiceAttribute;
				return;
			}
			base.ProcessAttribute(attribute);
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0001A767 File Offset: 0x00019767
		public virtual string TargetNamespace
		{
			get
			{
				if (this._serviceAttribute == null)
				{
					return null;
				}
				return this._serviceAttribute.TargetNamespace;
			}
		}

		// Token: 0x0400050F RID: 1295
		private HybridDictionary _actionTable;

		// Token: 0x04000510 RID: 1296
		private HybridDictionary _responseActionTable;

		// Token: 0x04000511 RID: 1297
		private SoapServiceAttribute _serviceAttribute;
	}
}
