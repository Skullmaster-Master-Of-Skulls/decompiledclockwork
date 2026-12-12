using System;
using System.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200004C RID: 76
	internal abstract class SoapInputFilter
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x0000B6A0 File Offset: 0x0000A6A0
		protected virtual bool CanProcessHeader(XmlElement header, SoapContext context)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			string actorAttribute = SoapHelper.GetActorAttribute(header);
			if (actorAttribute.Length == 0)
			{
				return !context.IsIntermediary;
			}
			Uri uri = new Uri(actorAttribute);
			return context.Envelope.CurrentSoap.IsActorNext(uri) || uri.Equals(context.Actor);
		}

		// Token: 0x060002E1 RID: 737
		public abstract void ProcessMessage(SoapEnvelope envelope);
	}
}
