using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Common.Utils;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder
{
	/// <summary>
	/// Provides a constructor-like means of calling
	/// <see cref="M:System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder.DbExpressionBuilder.NewRow(System.Collections.Generic.IEnumerable{System.Collections.Generic.KeyValuePair{System.String,System.Data.Entity.Core.Common.CommandTrees.DbExpression}})" />
	/// .
	/// </summary>
	// Token: 0x02000120 RID: 288
	public sealed class Row
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder.Row" /> class with the specified first column value and optional successive column values.
		/// </summary>
		/// <param name="columnValue">A key-value pair that provides the first column in the new row instance. (required)</param>
		/// <param name="columnValues">A key-value pairs that provide any subsequent columns in the new row instance. (optional)</param>
		// Token: 0x060008C8 RID: 2248 RVA: 0x0002D744 File Offset: 0x0002B944
		public Row(KeyValuePair<string, DbExpression> columnValue, params KeyValuePair<string, DbExpression>[] columnValues)
		{
			this.arguments = new ReadOnlyCollection<KeyValuePair<string, DbExpression>>(Helpers.Prepend<KeyValuePair<string, DbExpression>>(columnValues, columnValue));
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" /> that constructs a new row based on the columns contained in this Row instance.
		/// </summary>
		/// <returns>A new DbNewInstanceExpression that constructs a row with the same column names and DbExpression values as this Row instance.</returns>
		// Token: 0x060008C9 RID: 2249 RVA: 0x0002D75E File Offset: 0x0002B95E
		public DbNewInstanceExpression ToExpression()
		{
			return DbExpressionBuilder.NewRow(this.arguments);
		}

		/// <summary>
		/// Converts the given Row instance into an instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />
		/// </summary>
		/// <param name="row">The Row instance.</param>
		/// <returns> A DbExpression based on the Row instance </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="row" />
		/// is null.
		/// </exception>
		/// <seealso cref="M:System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder.Row.ToExpression" />
		// Token: 0x060008CA RID: 2250 RVA: 0x0002D76B File Offset: 0x0002B96B
		public static implicit operator DbExpression(Row row)
		{
			Check.NotNull<Row>(row, "row");
			return row.ToExpression();
		}

		// Token: 0x0400028A RID: 650
		private readonly ReadOnlyCollection<KeyValuePair<string, DbExpression>> arguments;
	}
}
