using System;
using System.Collections.Generic;

namespace System.Data
{
	// Token: 0x020000E5 RID: 229
	internal sealed class AggregateNode : ExpressionNode
	{
		// Token: 0x06000F23 RID: 3875 RVA: 0x00079100 File Offset: 0x00078500
		internal AggregateNode(DataTable table, FunctionId aggregateType, string columnName)
			: this(table, aggregateType, columnName, true, null)
		{
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00079118 File Offset: 0x00078518
		internal AggregateNode(DataTable table, FunctionId aggregateType, string columnName, string relationName)
			: this(table, aggregateType, columnName, false, relationName)
		{
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00079134 File Offset: 0x00078534
		internal AggregateNode(DataTable table, FunctionId aggregateType, string columnName, bool local, string relationName)
			: base(table)
		{
			this.aggregate = (Aggregate)aggregateType;
			if (aggregateType == FunctionId.Sum)
			{
				this.type = AggregateType.Sum;
			}
			else if (aggregateType == FunctionId.Avg)
			{
				this.type = AggregateType.Mean;
			}
			else if (aggregateType == FunctionId.Min)
			{
				this.type = AggregateType.Min;
			}
			else if (aggregateType == FunctionId.Max)
			{
				this.type = AggregateType.Max;
			}
			else if (aggregateType == FunctionId.Count)
			{
				this.type = AggregateType.Count;
			}
			else if (aggregateType == FunctionId.Var)
			{
				this.type = AggregateType.Var;
			}
			else
			{
				if (aggregateType != FunctionId.StDev)
				{
					throw ExprException.UndefinedFunction(Function.FunctionName[(int)aggregateType]);
				}
				this.type = AggregateType.StDev;
			}
			this.local = local;
			this.relationName = relationName;
			this.columnName = columnName;
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x000791D8 File Offset: 0x000785D8
		internal override void Bind(DataTable table, List<DataColumn> list)
		{
			base.BindTable(table);
			if (table == null)
			{
				throw ExprException.AggregateUnbound(this.ToString());
			}
			if (this.local)
			{
				this.relation = null;
			}
			else
			{
				DataRelationCollection childRelations = table.ChildRelations;
				if (this.relationName == null)
				{
					if (childRelations.Count > 1)
					{
						throw ExprException.UnresolvedRelation(table.TableName, this.ToString());
					}
					if (childRelations.Count != 1)
					{
						throw ExprException.AggregateUnbound(this.ToString());
					}
					this.relation = childRelations[0];
				}
				else
				{
					this.relation = childRelations[this.relationName];
				}
			}
			this.childTable = ((this.relation == null) ? table : this.relation.ChildTable);
			this.column = this.childTable.Columns[this.columnName];
			if (this.column == null)
			{
				throw ExprException.UnboundName(this.columnName);
			}
			int i;
			for (i = 0; i < list.Count; i++)
			{
				DataColumn dataColumn = list[i];
				if (this.column == dataColumn)
				{
					break;
				}
			}
			if (i >= list.Count)
			{
				list.Add(this.column);
			}
			AggregateNode.Bind(this.relation, list);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x000792FC File Offset: 0x000786FC
		internal static void Bind(DataRelation relation, List<DataColumn> list)
		{
			if (relation != null)
			{
				foreach (DataColumn dataColumn in relation.ChildColumnsReference)
				{
					if (!list.Contains(dataColumn))
					{
						list.Add(dataColumn);
					}
				}
				foreach (DataColumn dataColumn2 in relation.ParentColumnsReference)
				{
					if (!list.Contains(dataColumn2))
					{
						list.Add(dataColumn2);
					}
				}
			}
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00079364 File Offset: 0x00078764
		internal override object Eval()
		{
			return this.Eval(null, DataRowVersion.Default);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00079380 File Offset: 0x00078780
		internal override object Eval(DataRow row, DataRowVersion version)
		{
			if (this.childTable == null)
			{
				throw ExprException.AggregateUnbound(this.ToString());
			}
			DataRow[] array;
			if (this.local)
			{
				array = new DataRow[this.childTable.Rows.Count];
				this.childTable.Rows.CopyTo(array, 0);
			}
			else
			{
				if (row == null)
				{
					throw ExprException.EvalNoContext();
				}
				if (this.relation == null)
				{
					throw ExprException.AggregateUnbound(this.ToString());
				}
				array = row.GetChildRows(this.relation, version);
			}
			if (version == DataRowVersion.Proposed)
			{
				version = DataRowVersion.Default;
			}
			List<int> list = new List<int>();
			int i = 0;
			while (i < array.Length)
			{
				if (array[i].RowState == DataRowState.Deleted)
				{
					if (DataRowAction.Rollback == array[i]._action)
					{
						version = DataRowVersion.Original;
						goto IL_00BF;
					}
				}
				else if (DataRowAction.Rollback != array[i]._action || array[i].RowState != DataRowState.Added)
				{
					goto IL_00BF;
				}
				IL_00E1:
				i++;
				continue;
				IL_00BF:
				if (version != DataRowVersion.Original || array[i].oldRecord != -1)
				{
					list.Add(array[i].GetRecordFromVersion(version));
					goto IL_00E1;
				}
				goto IL_00E1;
			}
			int[] array2 = list.ToArray();
			return this.column.GetAggregateValue(array2, this.type);
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00079494 File Offset: 0x00078894
		internal override object Eval(int[] records)
		{
			if (this.childTable == null)
			{
				throw ExprException.AggregateUnbound(this.ToString());
			}
			if (!this.local)
			{
				throw ExprException.ComputeNotAggregate(this.ToString());
			}
			return this.column.GetAggregateValue(records, this.type);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x000794DC File Offset: 0x000788DC
		internal override bool IsConstant()
		{
			return false;
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x000794EC File Offset: 0x000788EC
		internal override bool IsTableConstant()
		{
			return this.local;
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00079500 File Offset: 0x00078900
		internal override bool HasLocalAggregate()
		{
			return this.local;
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00079514 File Offset: 0x00078914
		internal override bool HasRemoteAggregate()
		{
			return !this.local;
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0007952C File Offset: 0x0007892C
		internal override bool DependsOn(DataColumn column)
		{
			return this.column == column || (this.column.Computed && this.column.DataExpression.DependsOn(column));
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00079564 File Offset: 0x00078964
		internal override ExpressionNode Optimize()
		{
			return this;
		}

		// Token: 0x04000481 RID: 1153
		private readonly AggregateType type;

		// Token: 0x04000482 RID: 1154
		private readonly Aggregate aggregate;

		// Token: 0x04000483 RID: 1155
		private readonly bool local;

		// Token: 0x04000484 RID: 1156
		private readonly string relationName;

		// Token: 0x04000485 RID: 1157
		private readonly string columnName;

		// Token: 0x04000486 RID: 1158
		private DataTable childTable;

		// Token: 0x04000487 RID: 1159
		private DataColumn column;

		// Token: 0x04000488 RID: 1160
		private DataRelation relation;
	}
}
