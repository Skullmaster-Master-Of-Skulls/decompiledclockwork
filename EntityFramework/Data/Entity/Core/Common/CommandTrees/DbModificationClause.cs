using System;
using System.Data.Entity.Core.Common.CommandTrees.Internal;
using System.Data.Entity.Core.Common.Utils;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Specifies a single clause in an insert or update modification operation, see
	/// <see cref="P:System.Data.Entity.Core.Common.CommandTrees.DbInsertCommandTree.SetClauses" /> and <see cref="P:System.Data.Entity.Core.Common.CommandTrees.DbUpdateCommandTree.SetClauses" />
	/// </summary>
	/// <remarks>
	/// An abstract base class allows the possibility of patterns other than
	/// Property = Value in future versions, e.g.,
	/// <code>update SomeTable
	///     set ComplexTypeColumn.SomeProperty()
	///     where Id = 2</code>
	/// </remarks>
	// Token: 0x02000116 RID: 278
	public abstract class DbModificationClause
	{
		// Token: 0x0600074F RID: 1871 RVA: 0x00028092 File Offset: 0x00026292
		internal DbModificationClause()
		{
		}

		// Token: 0x06000750 RID: 1872
		internal abstract void DumpStructure(ExpressionDumper dumper);

		// Token: 0x06000751 RID: 1873
		internal abstract TreeNode Print(DbExpressionVisitor<TreeNode> visitor);
	}
}
