using System;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000C1 RID: 193
	internal class SoapReceiverType
	{
		// Token: 0x06000630 RID: 1584 RVA: 0x00019F48 File Offset: 0x00018F48
		public SoapReceiverType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this._receiverType = type;
			object[] customAttributes = type.GetCustomAttributes(true);
			foreach (object obj in customAttributes)
			{
				this.ProcessAttribute(obj);
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00019F93 File Offset: 0x00018F93
		public virtual Uri Actor
		{
			get
			{
				if (this._actorAttribute == null)
				{
					return null;
				}
				return this._actorAttribute.Actor;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x00019FAA File Offset: 0x00018FAA
		public virtual bool IsActorValidationEnabled
		{
			get
			{
				return this._actorAttribute == null || this._actorAttribute.Actor != null;
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00019FCA File Offset: 0x00018FCA
		protected virtual void ProcessAttribute(object attribute)
		{
			if (attribute is SoapActorAttribute)
			{
				this._actorAttribute = attribute as SoapActorAttribute;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00019FE0 File Offset: 0x00018FE0
		public Type ReceiverType
		{
			get
			{
				return this._receiverType;
			}
		}

		// Token: 0x04000509 RID: 1289
		private SoapActorAttribute _actorAttribute;

		// Token: 0x0400050A RID: 1290
		private Type _receiverType;
	}
}
