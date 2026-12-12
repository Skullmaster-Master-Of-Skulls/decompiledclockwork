using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Class representing the "IsEmpty" filter expression extending the <see cref="T:Telerik.Web.UI.RadListViewSingleStringExpression" />.
	/// </summary>
	// Token: 0x0200198C RID: 6540
	[Browsable(false)]
	public class RadListViewIsEmptyFilterExpression : RadListViewFilterExpression
	{
		// Token: 0x0600FD31 RID: 64817 RVA: 0x0038EE60 File Offset: 0x0038D060
		internal RadListViewIsEmptyFilterExpression()
		{
		}

		/// <summary>
		/// Creates a instance of RadListViewIsEmptyFilterExpression class
		/// </summary>
		/// <param name="fieldName">name of the field on which filter will be applied</param>
		// Token: 0x0600FD32 RID: 64818 RVA: 0x0038EE68 File Offset: 0x0038D068
		[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
		public RadListViewIsEmptyFilterExpression(string fieldName)
		{
			this.FieldName = fieldName;
		}

		/// <summary>
		/// Returns a representation of the current filter expression as a delegate
		/// </summary>
		/// <returns>delegate's instance</returns>
		/// <remarks>Not intended  for external usage</remarks>
		// Token: 0x0600FD33 RID: 64819 RVA: 0x0038EEB0 File Offset: 0x0038D0B0
		public override Predicate<object> ToPredicate()
		{
			return delegate(object item)
			{
				object obj = this.ExtractFieldValueFromItem(item, this.FieldName);
				string text = obj as string;
				return obj != null && obj != DBNull.Value && text != null && string.IsNullOrEmpty(text);
			};
		}

		/// <summary>
		/// Get the type of filter function
		/// </summary>
		// Token: 0x17004C6B RID: 19563
		// (get) Token: 0x0600FD34 RID: 64820 RVA: 0x0038EEBE File Offset: 0x0038D0BE
		public override RadListViewFilterFunction FilterFunction
		{
			get
			{
				return RadListViewFilterFunction.IsEmpty;
			}
		}

		/// <summary>
		/// Returns a string representation of the filter expression
		/// in format suitable for EntityDataSource usage.
		/// </summary>
		/// <returns>EntityDataSource string representation</returns>
		/// <remarks>Not intended  for external usage</remarks>
		// Token: 0x0600FD35 RID: 64821 RVA: 0x0038EEC1 File Offset: 0x0038D0C1
		public override string ToDynamicLinq()
		{
			return string.Format("it.{0} == \"\"", this.FieldName);
		}

		/// <summary>
		/// Gets the type of the field
		/// </summary>
		// Token: 0x17004C6C RID: 19564
		// (get) Token: 0x0600FD36 RID: 64822 RVA: 0x0038EED3 File Offset: 0x0038D0D3
		public override Type FieldType
		{
			get
			{
				return typeof(object);
			}
		}

		/// <summary>
		/// Returns a string representation of the filter expression
		/// in format suitable for EntityDataSource usage.
		/// </summary>
		/// <returns>EntityDataSource string representation</returns>
		/// <remarks>Not intended  for external usage</remarks>
		// Token: 0x0600FD37 RID: 64823 RVA: 0x0038EEDF File Offset: 0x0038D0DF
		public override string ToEntitySQL()
		{
			return string.Format("it.{0} == \"\"", this.FieldName);
		}

		/// <summary>
		/// Returns a string representation of the filter expression
		/// in format suitable for OpenAccessDataSource control usage.
		/// </summary>
		/// <returns>OpenAccessDataSource string representation</returns>
		/// <remarks>Not intended for external usage</remarks>
		// Token: 0x0600FD38 RID: 64824 RVA: 0x0038EEF1 File Offset: 0x0038D0F1
		public override string ToOql()
		{
			return string.Format("{0} == \"\"", this.FieldName);
		}
	}
}
