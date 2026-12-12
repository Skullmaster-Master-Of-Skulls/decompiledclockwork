using System;
using System.Globalization;
using System.Linq.Expressions;
using Telerik.Web.Data.Expressions;

namespace Telerik.Web.Data
{
	/// <summary>
	/// Represents declarative filtering.
	/// </summary>
	// Token: 0x02001B96 RID: 7062
	public class FilterDescriptor : FilterDescriptorBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.Data.FilterDescriptor" /> class.
		/// </summary>
		// Token: 0x06011183 RID: 70019 RVA: 0x003C571B File Offset: 0x003C391B
		public FilterDescriptor()
			: this(string.Empty, FilterOperator.IsEqualTo, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.Data.FilterDescriptor" /> class.
		/// </summary>
		/// <param name="member">The member.</param>
		/// <param name="filterOperator">The filter operator.</param>
		/// <param name="filterValue">The filter value.</param>
		// Token: 0x06011184 RID: 70020 RVA: 0x003C572A File Offset: 0x003C392A
		public FilterDescriptor(string member, FilterOperator filterOperator, object filterValue)
		{
			this.Member = member;
			this.Operator = filterOperator;
			this.Value = filterValue;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.Data.FilterDescriptor" /> class.
		/// </summary>
		/// <param name="member">The member.</param>
		/// <param name="filterOperator">The filter operator.</param>
		/// <param name="filterValue">The filter value.</param>
		/// <param name="caseSensitive">If set to <c>true</c> indicates that this filter descriptor will be case sensitive.</param>
		// Token: 0x06011185 RID: 70021 RVA: 0x003C5747 File Offset: 0x003C3947
		public FilterDescriptor(string member, FilterOperator filterOperator, object filterValue, bool caseSensitive)
			: this(member, filterOperator, filterValue)
		{
			this.IsCaseSensitive = caseSensitive;
		}

		/// <summary>
		/// Gets or sets the member name which will be used for filtering.
		/// </summary>
		/// <value>The member that will be used for filtering.</value>
		// Token: 0x17005376 RID: 21366
		// (get) Token: 0x06011186 RID: 70022 RVA: 0x003C575A File Offset: 0x003C395A
		// (set) Token: 0x06011187 RID: 70023 RVA: 0x003C5762 File Offset: 0x003C3962
		public string Member
		{
			get
			{
				return this.member;
			}
			set
			{
				if (this.member != value)
				{
					this.member = value;
					base.OnPropertyChanged("Member");
				}
			}
		}

		/// <summary>
		/// Gets or sets the type of the member that is used for filtering.
		/// Set this property if the member type cannot be resolved automatically.
		/// Such cases are: items with ICustomTypeDescriptor, XmlNode or DataRow.
		/// Changing this property does not raise 
		/// <see cref="E:System.ComponentModel.INotifyPropertyChanged.PropertyChanged" /> event.
		/// </summary>
		/// <value>The type of the member used for filtering.</value>
		// Token: 0x17005377 RID: 21367
		// (get) Token: 0x06011188 RID: 70024 RVA: 0x003C5784 File Offset: 0x003C3984
		// (set) Token: 0x06011189 RID: 70025 RVA: 0x003C578C File Offset: 0x003C398C
		public Type MemberType { get; set; }

		/// <summary>
		/// Gets or sets the filter operator.
		/// </summary>
		/// <value>The filter operator.</value>
		// Token: 0x17005378 RID: 21368
		// (get) Token: 0x0601118A RID: 70026 RVA: 0x003C5795 File Offset: 0x003C3995
		// (set) Token: 0x0601118B RID: 70027 RVA: 0x003C579D File Offset: 0x003C399D
		public FilterOperator Operator
		{
			get
			{
				return this.filterOperator;
			}
			set
			{
				if (this.filterOperator != value)
				{
					this.filterOperator = value;
					base.OnPropertyChanged("Operator");
				}
			}
		}

		/// <summary>
		/// Gets or sets the target filter value.
		/// </summary>
		/// <value>The filter value.</value>
		// Token: 0x17005379 RID: 21369
		// (get) Token: 0x0601118C RID: 70028 RVA: 0x003C57BA File Offset: 0x003C39BA
		// (set) Token: 0x0601118D RID: 70029 RVA: 0x003C57C2 File Offset: 0x003C39C2
		public object Value
		{
			get
			{
				return this.filterValue;
			}
			set
			{
				if (this.filterValue != value)
				{
					this.filterValue = value;
					base.OnPropertyChanged("Value");
				}
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this filter descriptor is case sensitvive.
		/// </summary>
		/// <value><strong>true</strong> if the filter descriptor is case sensitive; otherwise, 
		/// <strong>false</strong>. The default value is <strong>true</strong>.</value>
		// Token: 0x1700537A RID: 21370
		// (get) Token: 0x0601118E RID: 70030 RVA: 0x003C57DF File Offset: 0x003C39DF
		// (set) Token: 0x0601118F RID: 70031 RVA: 0x003C57E7 File Offset: 0x003C39E7
		public bool IsCaseSensitive
		{
			get
			{
				return this.isCaseSensitive;
			}
			set
			{
				if (this.isCaseSensitive != value)
				{
					this.isCaseSensitive = value;
					base.OnPropertyChanged("IsCaseSensitive");
				}
			}
		}

		/// <summary>
		/// Creates a predicate filter expression.
		/// </summary>
		/// <param name="parameterExpression">The parameter expression, which will be used for filtering.</param>
		/// <returns>A predicate filter expression.</returns>
		// Token: 0x06011190 RID: 70032 RVA: 0x003C5804 File Offset: 0x003C3A04
		protected override Expression CreateFilterExpression(ParameterExpression parameterExpression)
		{
			FilterDescriptorExpressionBuilder filterDescriptorExpressionBuilder = new FilterDescriptorExpressionBuilder(parameterExpression, this);
			filterDescriptorExpressionBuilder.Options.CopyFrom(base.ExpressionBuilderOptions);
			return filterDescriptorExpressionBuilder.CreateBodyExpression();
		}

		/// <summary>
		/// Determines whether the specified <paramref name="other" /> descriptor 
		/// is equal to the current one.
		/// </summary>
		/// <param name="other">The other filter descriptor.</param>
		/// <returns>
		/// True if all members of the current descriptor are 
		/// equal to the ones of <paramref name="other" />, otherwise false.
		/// </returns>
		// Token: 0x06011191 RID: 70033 RVA: 0x003C5830 File Offset: 0x003C3A30
		public virtual bool Equals(FilterDescriptor other)
		{
			return !object.ReferenceEquals(null, other) && (object.ReferenceEquals(this, other) || (object.Equals(other.filterOperator, this.filterOperator) && object.Equals(other.member, this.member) && object.Equals(other.filterValue, this.filterValue) && object.Equals(other.isCaseSensitive, this.isCaseSensitive)));
		}

		/// <summary>
		/// Determines whether the specified <paramref name="obj" />
		/// is equal to the current descriptor.
		/// </summary>
		/// <returns>
		/// Calls <see cref="M:Telerik.Web.Data.FilterDescriptor.Equals(Telerik.Web.Data.FilterDescriptor)" /> 
		/// if <paramref name="obj" /> is <see cref="T:Telerik.Web.Data.FilterDescriptor" />, otherwise
		/// returns false.
		/// </returns>
		// Token: 0x06011192 RID: 70034 RVA: 0x003C58B4 File Offset: 0x003C3AB4
		public override bool Equals(object obj)
		{
			FilterDescriptor filterDescriptor = obj as FilterDescriptor;
			return filterDescriptor != null && this.Equals(filterDescriptor);
		}

		/// <summary>
		/// Serves as a hash function for a particular type.
		/// </summary>
		/// <returns>
		/// A hash code for the current filter descriptor.
		/// </returns>
		// Token: 0x06011193 RID: 70035 RVA: 0x003C58D4 File Offset: 0x003C3AD4
		public override int GetHashCode()
		{
			int num = this.filterOperator.GetHashCode();
			num = (num * 397) ^ ((this.member != null) ? this.member.GetHashCode() : 0);
			num = (num * 397) ^ ((this.filterValue != null) ? this.filterValue.GetHashCode() : 0);
			return (num * 397) ^ this.isCaseSensitive.GetHashCode();
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents the current <see cref="T:Telerik.Web.Data.FilterDescriptor" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the current <see cref="T:Telerik.Web.Data.FilterDescriptor" />.
		/// </returns>
		// Token: 0x06011194 RID: 70036 RVA: 0x003C5948 File Offset: 0x003C3B48
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}, {3}", new object[]
			{
				this.member,
				this.filterOperator,
				this.filterValue,
				this.isCaseSensitive ? "Case Sensitive" : "Case Insensitive"
			});
		}

		// Token: 0x04004C82 RID: 19586
		private FilterOperator filterOperator;

		// Token: 0x04004C83 RID: 19587
		private string member;

		// Token: 0x04004C84 RID: 19588
		private object filterValue;

		// Token: 0x04004C85 RID: 19589
		private bool isCaseSensitive;
	}
}
