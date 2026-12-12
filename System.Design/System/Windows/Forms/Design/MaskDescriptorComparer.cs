using System;
using System.Collections.Generic;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000310 RID: 784
	internal class MaskDescriptorComparer : IComparer<MaskDescriptor>
	{
		// Token: 0x06001EF3 RID: 7923 RVA: 0x000B8F1E File Offset: 0x000B711E
		public MaskDescriptorComparer(MaskDescriptorComparer.SortType sortType, SortOrder sortOrder)
		{
			this.sortType = sortType;
			this.sortOrder = sortOrder;
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x000B8F34 File Offset: 0x000B7134
		public int Compare(MaskDescriptor maskDescriptorA, MaskDescriptor maskDescriptorB)
		{
			if (maskDescriptorA == null || maskDescriptorB == null)
			{
				return 0;
			}
			string text;
			string text2;
			switch (this.sortType)
			{
			default:
				text = maskDescriptorA.Name;
				text2 = maskDescriptorB.Name;
				break;
			case MaskDescriptorComparer.SortType.BySample:
				text = maskDescriptorA.Sample;
				text2 = maskDescriptorB.Sample;
				break;
			case MaskDescriptorComparer.SortType.ByValidatingTypeName:
				text = ((maskDescriptorA.ValidatingType == null) ? SR.GetString("MaskDescriptorValidatingTypeNone") : maskDescriptorA.ValidatingType.Name);
				text2 = ((maskDescriptorB.ValidatingType == null) ? SR.GetString("MaskDescriptorValidatingTypeNone") : maskDescriptorB.ValidatingType.Name);
				break;
			}
			int num = string.Compare(text, text2);
			if (this.sortOrder != SortOrder.Descending)
			{
				return num;
			}
			return -num;
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x000B8FE3 File Offset: 0x000B71E3
		public int GetHashCode(MaskDescriptor maskDescriptor)
		{
			if (maskDescriptor != null)
			{
				return maskDescriptor.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x000B8FF0 File Offset: 0x000B71F0
		public bool Equals(MaskDescriptor maskDescriptorA, MaskDescriptor maskDescriptorB)
		{
			if (!MaskDescriptor.IsValidMaskDescriptor(maskDescriptorA) || !MaskDescriptor.IsValidMaskDescriptor(maskDescriptorB))
			{
				return maskDescriptorA == maskDescriptorB;
			}
			return maskDescriptorA.Equals(maskDescriptorB);
		}

		// Token: 0x040017E0 RID: 6112
		private SortOrder sortOrder;

		// Token: 0x040017E1 RID: 6113
		private MaskDescriptorComparer.SortType sortType;

		// Token: 0x02000581 RID: 1409
		public enum SortType
		{
			// Token: 0x0400219C RID: 8604
			ByName,
			// Token: 0x0400219D RID: 8605
			BySample,
			// Token: 0x0400219E RID: 8606
			ByValidatingTypeName
		}
	}
}
