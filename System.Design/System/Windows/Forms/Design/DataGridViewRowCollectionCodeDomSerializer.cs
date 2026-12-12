using System;
using System.CodeDom;
using System.Collections;
using System.ComponentModel.Design.Serialization;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002C4 RID: 708
	internal class DataGridViewRowCollectionCodeDomSerializer : CollectionCodeDomSerializer
	{
		// Token: 0x06001C28 RID: 7208 RVA: 0x000AA008 File Offset: 0x000A8208
		private DataGridViewRowCollectionCodeDomSerializer()
		{
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x000AA010 File Offset: 0x000A8210
		internal static DataGridViewRowCollectionCodeDomSerializer DefaultSerializer
		{
			get
			{
				if (DataGridViewRowCollectionCodeDomSerializer.defaultSerializer == null)
				{
					DataGridViewRowCollectionCodeDomSerializer.defaultSerializer = new DataGridViewRowCollectionCodeDomSerializer();
				}
				return DataGridViewRowCollectionCodeDomSerializer.defaultSerializer;
			}
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x000AA028 File Offset: 0x000A8228
		protected override object SerializeCollection(IDesignerSerializationManager manager, CodeExpression targetExpression, Type targetType, ICollection originalCollection, ICollection valuesToSerialize)
		{
			return new CodeStatementCollection();
		}

		// Token: 0x040016C9 RID: 5833
		private static DataGridViewRowCollectionCodeDomSerializer defaultSerializer;
	}
}
