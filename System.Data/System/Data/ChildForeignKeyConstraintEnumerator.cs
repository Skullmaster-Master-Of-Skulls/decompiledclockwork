using System;

namespace System.Data
{
	// Token: 0x02000066 RID: 102
	internal sealed class ChildForeignKeyConstraintEnumerator : ForeignKeyConstraintEnumerator
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x001E91F8 File Offset: 0x001E85F8
		public ChildForeignKeyConstraintEnumerator(DataSet dataSet, DataTable inTable)
			: base(dataSet)
		{
			this.table = inTable;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x001E9218 File Offset: 0x001E8618
		protected override bool IsValidCandidate(Constraint constraint)
		{
			return constraint is ForeignKeyConstraint && ((ForeignKeyConstraint)constraint).Table == this.table;
		}

		// Token: 0x040006E1 RID: 1761
		private DataTable table;
	}
}
