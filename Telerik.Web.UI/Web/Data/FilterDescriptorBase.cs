using System;
using System.Linq.Expressions;

namespace Telerik.Web.Data
{
	/// <summary>
	/// Base class for all <see cref="T:Telerik.Web.Data.IFilterDescriptor" /> used for 
	/// handling the logic for property changed notifications.
	/// </summary>
	// Token: 0x02001B92 RID: 7058
	public class FilterDescriptorBase : DescriptorBase, IFilterDescriptor
	{
		/// <summary>
		/// Creates a filter expression by delegating its creation to 
		/// <see cref="M:Telerik.Web.Data.FilterDescriptorBase.CreateFilterExpression(System.Linq.Expressions.ParameterExpression)" />, if 
		/// <paramref name="instance" /> is <see cref="T:System.Linq.Expressions.ParameterExpression" />, otherwise throws <see cref="T:System.ArgumentException" />
		/// </summary>
		/// <param name="instance">The instance expression, which will be used for filtering.</param>
		/// <returns>A predicate filter expression.</returns>
		/// <exception cref="T:System.ArgumentException">Parameter should be of type <see cref="T:System.Linq.Expressions.ParameterExpression" /></exception>
		// Token: 0x06011175 RID: 70005 RVA: 0x003C561C File Offset: 0x003C381C
		public virtual Expression CreateFilterExpression(Expression instance)
		{
			ParameterExpression parameterExpression = instance as ParameterExpression;
			if (parameterExpression == null)
			{
				throw new ArgumentException("Parameter should be of type ParameterExpression", "instance");
			}
			return this.CreateFilterExpression(parameterExpression);
		}

		/// <summary>
		/// Creates a predicate filter expression used for collection filtering.
		/// </summary>
		/// <param name="parameterExpression">The parameter expression, which will be used for filtering.</param>
		/// <returns>A predicate filter expression.</returns>
		// Token: 0x06011176 RID: 70006 RVA: 0x003C564A File Offset: 0x003C384A
		protected virtual Expression CreateFilterExpression(ParameterExpression parameterExpression)
		{
			return parameterExpression;
		}
	}
}
