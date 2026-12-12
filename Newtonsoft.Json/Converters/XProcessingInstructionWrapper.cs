using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EF RID: 239
	internal class XProcessingInstructionWrapper : XObjectWrapper
	{
		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x000320F5 File Offset: 0x000302F5
		private XProcessingInstruction ProcessingInstruction
		{
			get
			{
				return (XProcessingInstruction)base.WrappedNode;
			}
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00032102 File Offset: 0x00030302
		public XProcessingInstructionWrapper(XProcessingInstruction processingInstruction)
			: base(processingInstruction)
		{
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0003210B File Offset: 0x0003030B
		public override string LocalName
		{
			get
			{
				return this.ProcessingInstruction.Target;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x00032118 File Offset: 0x00030318
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x00032125 File Offset: 0x00030325
		public override string Value
		{
			get
			{
				return this.ProcessingInstruction.Data;
			}
			set
			{
				this.ProcessingInstruction.Data = value;
			}
		}
	}
}
