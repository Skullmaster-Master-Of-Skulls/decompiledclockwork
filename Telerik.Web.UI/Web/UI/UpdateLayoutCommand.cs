using System;
using System.Collections.Generic;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The class represents one command which is one client-side
	/// operation when the <see cref="T:Telerik.Web.UI.PivotGridConfigurationPanel" />
	/// DeferLayoutUpdate is enabled.
	/// </summary>
	// Token: 0x02000C40 RID: 3136
	public class UpdateLayoutCommand
	{
		// Token: 0x0600769C RID: 30364 RVA: 0x001B886C File Offset: 0x001B6A6C
		public UpdateLayoutCommand(RadPivotGrid ownerPivotGrid, string command)
		{
			this.ownerPivotGrid = ownerPivotGrid;
			int num = command.IndexOf('(') + 1;
			int num2 = command.LastIndexOf(')');
			string text = command.Substring(num, num2 - num);
			this.FillArgumnetsArray(text);
			string text2;
			if ((text2 = command.Substring(0, num - 1)) != null)
			{
				if (text2 == "r")
				{
					this.type = UpdateLayoutCommandType.Reorder;
					return;
				}
				if (text2 == "h")
				{
					this.type = UpdateLayoutCommandType.Hide;
					return;
				}
				if (text2 == "s")
				{
					this.type = UpdateLayoutCommandType.Sort;
					return;
				}
				if (text2 == "sh")
				{
					this.type = UpdateLayoutCommandType.Show;
					return;
				}
				if (!(text2 == "a"))
				{
					return;
				}
				this.type = UpdateLayoutCommandType.AggregateChange;
			}
		}

		/// <summary>
		/// Gets the owner pivot grid.
		/// </summary>
		/// <value>The owner pivot grid.</value>
		// Token: 0x17002692 RID: 9874
		// (get) Token: 0x0600769D RID: 30365 RVA: 0x001B8923 File Offset: 0x001B6B23
		public RadPivotGrid OwnerPivotGrid
		{
			get
			{
				return this.ownerPivotGrid;
			}
		}

		/// <summary>
		/// Gets the type of the command which determines
		/// what operation will be made on 
		/// <see cref="T:Telerik.Web.UI.RadPivotGrid" />.
		/// </summary>
		/// <value>The type of the command which determines
		/// what operation will be made on 
		/// <see cref="T:Telerik.Web.UI.RadPivotGrid" />.</value>
		// Token: 0x17002693 RID: 9875
		// (get) Token: 0x0600769E RID: 30366 RVA: 0x001B892B File Offset: 0x001B6B2B
		public UpdateLayoutCommandType Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>
		/// Gets the arguments of the command which determines
		/// the operation values.
		/// </summary>
		/// <value>The arguments of the command which determines
		/// the operation values.</value>
		// Token: 0x17002694 RID: 9876
		// (get) Token: 0x0600769F RID: 30367 RVA: 0x001B8933 File Offset: 0x001B6B33
		public List<object> Arguments
		{
			get
			{
				return this.arguments;
			}
		}

		/// <summary>
		/// Executes the command and depending on the Type
		/// and Arguments properties it performs different operations.
		/// </summary>
		// Token: 0x060076A0 RID: 30368 RVA: 0x001B893C File Offset: 0x001B6B3C
		public void Execute()
		{
			switch (this.Type)
			{
			case UpdateLayoutCommandType.Reorder:
			{
				string text = (string)this.Arguments[0];
				if (this.OwnerPivotGrid.Fields.GetFieldByUniqueName(text) == null)
				{
					this.OwnerPivotGrid.PromissedFieldsForCreation.Add(text);
				}
				this.OwnerPivotGrid.TryReorderField(text, (PivotGridFieldZoneType)this.Arguments[1], (int)this.Arguments[2]);
				return;
			}
			case UpdateLayoutCommandType.Show:
			{
				PivotGridField pivotGridField = this.OwnerPivotGrid.Fields.GetFieldByUniqueName((string)this.Arguments[0]);
				if (pivotGridField == null)
				{
					this.OwnerPivotGrid.PromissedFieldsForCreation.Add((string)this.Arguments[0]);
					return;
				}
				pivotGridField.Show();
				return;
			}
			case UpdateLayoutCommandType.Hide:
			{
				PivotGridField pivotGridField = this.OwnerPivotGrid.Fields.GetFieldByUniqueName((string)this.Arguments[0]);
				if (pivotGridField != null)
				{
					pivotGridField.IsHidden = true;
					return;
				}
				break;
			}
			case UpdateLayoutCommandType.Sort:
			{
				PivotGridField pivotGridField = this.OwnerPivotGrid.Fields.GetFieldByUniqueName((string)this.Arguments[0]);
				if (pivotGridField != null)
				{
					this.OwnerPivotGrid.SortExpressions.ChangeSortOrder((string)this.Arguments[0], this.OwnerPivotGrid.AllowNaturalSort);
					return;
				}
				break;
			}
			case UpdateLayoutCommandType.AggregateChange:
				this.OwnerPivotGrid.AggregatesPosition = (PivotGridAxis)this.Arguments[0];
				this.OwnerPivotGrid.AggregatesLevel = (int)this.Arguments[1];
				break;
			default:
				return;
			}
		}

		// Token: 0x060076A1 RID: 30369 RVA: 0x001B8AE0 File Offset: 0x001B6CE0
		private void FillArgumnetsArray(string argumentsAsString)
		{
			this.arguments = new List<object>();
			string[] array = argumentsAsString.Split(new char[] { ',' });
			foreach (string text in array)
			{
				text.Trim();
				int num;
				if (int.TryParse(text, out num))
				{
					this.arguments.Add(num);
				}
				else
				{
					this.arguments.Add(text);
				}
			}
		}

		// Token: 0x0400209F RID: 8351
		private RadPivotGrid ownerPivotGrid;

		// Token: 0x040020A0 RID: 8352
		private UpdateLayoutCommandType type;

		// Token: 0x040020A1 RID: 8353
		private List<object> arguments;
	}
}
