using System;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	// Token: 0x020000A0 RID: 160
	internal sealed class webReferenceOptionsSerializer : XmlSerializer
	{
		// Token: 0x060005A7 RID: 1447 RVA: 0x0003023E File Offset: 0x0002E43E
		protected override XmlSerializationReader CreateReader()
		{
			return new WebReferenceOptionsSerializationReader();
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00030245 File Offset: 0x0002E445
		protected override XmlSerializationWriter CreateWriter()
		{
			return new WebReferenceOptionsSerializationWriter();
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0002DE54 File Offset: 0x0002C054
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return true;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0003024C File Offset: 0x0002E44C
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((WebReferenceOptionsSerializationWriter)writer).Write5_webReferenceOptions(objectToSerialize);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0003025A File Offset: 0x0002E45A
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((WebReferenceOptionsSerializationReader)reader).Read5_webReferenceOptions();
		}
	}
}
