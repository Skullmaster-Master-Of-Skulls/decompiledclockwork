using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Telerik.Web.UI.Functions;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a query provider which builds a string expression used for visual preview of the filter expression.
	/// </summary>
	// Token: 0x02000F74 RID: 3956
	public class RadFilterExpressionPreviewProvider : RadFilterQueryProvider
	{
		/// <summary>
		/// Gets a reference to the owner <see cref="T:Telerik.Web.UI.RadFilter" /> object.
		/// </summary>
		// Token: 0x17002FDD RID: 12253
		// (get) Token: 0x0600978E RID: 38798 RVA: 0x0021FA5B File Offset: 0x0021DC5B
		public RadFilter OwnerFilter
		{
			get
			{
				return this._ownerFilter;
			}
		}

		// Token: 0x17002FDE RID: 12254
		// (get) Token: 0x0600978F RID: 38799 RVA: 0x0021FA63 File Offset: 0x0021DC63
		public FilterStrings Localization
		{
			get
			{
				return this.OwnerFilter.Localization;
			}
		}

		// Token: 0x06009790 RID: 38800 RVA: 0x0021FB90 File Offset: 0x0021DD90
		public RadFilterExpressionPreviewProvider(RadFilter ownerFilter)
		{
			this._ownerFilter = ownerFilter;
			this.Expression = new StringBuilder();
		}

		// Token: 0x06009791 RID: 38801 RVA: 0x0021FBFC File Offset: 0x0021DDFC
		private string ValueFormatter(RadFilterDataFieldEditor editor, ArrayList values)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in values)
			{
				stringBuilder.AppendFormat(editor.PreviewDataFormat, obj);
				stringBuilder.Append(",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			return string.Format("<span class=\"rfVal\">{0}</span>", stringBuilder);
		}

		/// <summary>
		/// Gets List of the filter functions supported by this provider.
		/// </summary>
		// Token: 0x17002FDF RID: 12255
		// (get) Token: 0x06009792 RID: 38802 RVA: 0x0021FC80 File Offset: 0x0021DE80
		public override IList<RadFilterFunction> SupportedFilterFunctions
		{
			get
			{
				return null;
			}
		}

		/// <summary>
		/// Gets List of the group operations supported by this provider.
		/// </summary>
		// Token: 0x17002FE0 RID: 12256
		// (get) Token: 0x06009793 RID: 38803 RVA: 0x0021FC83 File Offset: 0x0021DE83
		public override IList<RadFilterGroupOperation> SupportedGroupOperations
		{
			get
			{
				return null;
			}
		}

		/// <summary>
		/// Processes the passed RadFilterGroupExpression object to build a filter expression.
		/// </summary>
		/// <param name="rootGroup">A RadFilterGroupExpression object that will be used to extract the 
		/// filter expression.</param>
		// Token: 0x06009794 RID: 38804 RVA: 0x0021FC88 File Offset: 0x0021DE88
		public override void ProcessGroup(RadFilterGroupExpression rootGroup)
		{
			if (this.Expression != null && this.Expression.Length > 0)
			{
				this.Expression = new StringBuilder();
			}
			this.ProcessGroupInternal(rootGroup);
			this.Expression = this.Expression.Replace(")", "<span class=\"rfBr\">)</span>");
		}

		// Token: 0x06009795 RID: 38805 RVA: 0x0021FCD8 File Offset: 0x0021DED8
		protected override string PrepareQuery(RadFilterNonGroupExpression expression)
		{
			RadFilterDataFieldEditor radFilterDataFieldEditor = this.OwnerFilter.FieldEditors.FindEditorForFieldName(expression.FieldName);
			return this.PrepareQueryForEditor(radFilterDataFieldEditor, expression);
		}

		// Token: 0x06009796 RID: 38806 RVA: 0x0021FD04 File Offset: 0x0021DF04
		protected virtual string PrepareQueryForEditor(RadFilterDataFieldEditor editor, RadFilterNonGroupExpression expression)
		{
			RadFilterEvaluationData radFilterEvaluationData = new RadFilterEvaluationData();
			radFilterEvaluationData.Expression = expression;
			string text = this.FieldNameFormatter(editor);
			IRadFilterValueExpression radFilterValueExpression = expression as IRadFilterValueExpression;
			if (radFilterValueExpression == null)
			{
				radFilterEvaluationData.Values = new ArrayList
				{
					text,
					this.OperatorFormatter(expression.FilterFunction, this.Localization)
				};
				radFilterEvaluationData.ExpressionFormat = "{0} {1}";
			}
			else
			{
				radFilterEvaluationData.Values = new ArrayList
				{
					text,
					this.OperatorFormatter(expression.FilterFunction, this.Localization),
					this.ValueFormatter(editor, radFilterValueExpression.Values)
				};
				radFilterEvaluationData.ExpressionFormat = "{0} {1} {2}";
			}
			if (base.OnExpressionEvaluated != null)
			{
				base.OnExpressionEvaluated(radFilterEvaluationData);
			}
			return radFilterEvaluationData.Format();
		}

		// Token: 0x06009797 RID: 38807 RVA: 0x0021FDE6 File Offset: 0x0021DFE6
		protected override string ConvertInGroupOperatorToString(RadFilterGroupOperation groupOperation)
		{
			return string.Format("<em>{0}</em>", base.ConvertInGroupOperatorToString(groupOperation));
		}

		// Token: 0x06009798 RID: 38808 RVA: 0x0021FDFC File Offset: 0x0021DFFC
		protected override string ConvertStartGroupOperatorToString(RadFilterGroupOperation groupOperation)
		{
			string text = string.Empty;
			if (groupOperation == RadFilterGroupOperation.NotAnd || groupOperation == RadFilterGroupOperation.NotOr)
			{
				text = string.Format("<em>{0}</em>", "NOT");
			}
			return string.Format("{0}<span class=\"rfBr\">(</span>", text);
		}

		// Token: 0x04002B4F RID: 11087
		private RadFilter _ownerFilter;

		// Token: 0x04002B50 RID: 11088
		private TFunc<RadFilterDataFieldEditor, string> FieldNameFormatter = (RadFilterDataFieldEditor editor) => string.Format("<strong>{0}</strong>", string.IsNullOrEmpty(editor.DisplayName) ? editor.FieldName : editor.DisplayName);

		// Token: 0x04002B51 RID: 11089
		private TFunc<RadFilterFunction, FilterStrings, string> OperatorFormatter = delegate(RadFilterFunction fn, FilterStrings localization)
		{
			string text;
			switch (fn)
			{
			case RadFilterFunction.Contains:
				text = localization.PreviewProviderContainsText;
				break;
			case RadFilterFunction.DoesNotContain:
				text = localization.PreviewProviderDoesNotContainText;
				break;
			case RadFilterFunction.StartsWith:
				text = localization.PreviewProviderStartsWithText;
				break;
			case RadFilterFunction.EndsWith:
				text = localization.PreviewProviderEndsWithText;
				break;
			case RadFilterFunction.EqualTo:
				text = localization.PreviewProviderEqualToText;
				break;
			case RadFilterFunction.NotEqualTo:
				text = localization.PreviewProviderNotEqualToText;
				break;
			case RadFilterFunction.GreaterThan:
				text = localization.PreviewProviderGreaterThanText;
				break;
			case RadFilterFunction.LessThan:
				text = localization.PreviewProviderLessThanText;
				break;
			case RadFilterFunction.GreaterThanOrEqualTo:
				text = localization.PreviewProviderGreaterThanOrEqualToText;
				break;
			case RadFilterFunction.LessThanOrEqualTo:
				text = localization.PreviewProviderLessThanOrEqualToText;
				break;
			case RadFilterFunction.Between:
				text = localization.PreviewProviderBetweenText;
				break;
			case RadFilterFunction.NotBetween:
				text = localization.PreviewProviderNotBetweenText;
				break;
			case RadFilterFunction.IsEmpty:
				text = localization.PreviewProviderIsEmptyText;
				break;
			case RadFilterFunction.NotIsEmpty:
				text = localization.PreviewProviderNotIsEmptyText;
				break;
			case RadFilterFunction.IsNull:
				text = localization.PreviewProviderIsNullText;
				break;
			case RadFilterFunction.NotIsNull:
				text = localization.PreviewProviderNotIsNullText;
				break;
			default:
				text = string.Empty;
				break;
			}
			return text;
		};
	}
}
