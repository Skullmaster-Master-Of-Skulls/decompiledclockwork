using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Replaces references to resource sets - represented as either ParameterExpressions or one or more
	/// MemberExpressions over a ParameterExpression - with an appropriate InputReferenceExpression that
	/// indicates which resource set is referenced; effective 'binds' the argument expression to the
	/// resource sets that it references.
	/// </summary>
	// Token: 0x020000CA RID: 202
	internal sealed class InputBinder : DataServiceALinqExpressionVisitor
	{
		/// <summary>
		/// Constructs a new InputBinder based on the specified input resource set, which is represented by the specified ParameterExpression.
		/// </summary>
		/// <param name="resource">The current input resource from which valid references must start</param>
		/// <param name="setReferenceParam">The parameter that must be referenced in order to refer to the specified input resource set</param>
		// Token: 0x0600066E RID: 1646 RVA: 0x00019AEC File Offset: 0x00017CEC
		private InputBinder(ResourceExpression resource, ParameterExpression setReferenceParam)
		{
			this.input = resource;
			this.inputSet = resource as ResourceSetExpression;
			this.inputParameter = setReferenceParam;
		}

		/// <summary>
		/// Replaces Lambda parameter references or transparent scope property accesses over those Lambda
		/// parameter references with <see cref="T:System.Data.Services.Client.InputReferenceExpression" />s to the appropriate corresponding
		/// <see cref="T:System.Data.Services.Client.ResourceSetExpression" />s, based on the 'input' ResourceSetExpression to which the
		/// Lambda is logically applied and any enclosing transparent scope applied to that input resource set.
		/// </summary>
		/// <param name="e">The expression to rebind</param>
		/// <param name="currentInput">
		/// The 'current input' resource set - either the root resource set or the
		/// rightmost set in the navigation chain.</param>
		/// <param name="inputParameter">The Lambda parameter that represents a reference to the 'input' set</param>
		/// <param name="referencedInputs">A list that will be populated with the resource sets that were referenced by the rebound expression</param>
		/// <returns>
		/// The rebound version of <paramref name="e" /> where MemberExpression/ParameterExpressions that
		/// represent resource set references have been replaced with appropriate InputReferenceExpressions.
		/// </returns>
		// Token: 0x0600066F RID: 1647 RVA: 0x00019B20 File Offset: 0x00017D20
		internal static Expression Bind(Expression e, ResourceExpression currentInput, ParameterExpression inputParameter, List<ResourceExpression> referencedInputs)
		{
			InputBinder inputBinder = new InputBinder(currentInput, inputParameter);
			Expression expression = inputBinder.Visit(e);
			referencedInputs.AddRange(inputBinder.referencedInputs);
			return expression;
		}

		/// <summary>
		/// Resolves member accesses that represent transparent scope property accesses to the corresponding resource set,
		/// iff the input resource set is enclosed in a transparent scope and the specified MemberExpression represents
		/// such a property access.
		/// </summary>
		/// <param name="m">MemberExpression expression to visit</param>
		/// <returns>
		/// An InputReferenceExpression if the member access represents a transparent scope property
		/// access that can be resolved to a resource set in the path that produces the input resource set;
		/// otherwise the same MemberExpression is returned.
		/// </returns>
		// Token: 0x06000670 RID: 1648 RVA: 0x00019B4C File Offset: 0x00017D4C
		internal override Expression VisitMemberAccess(MemberExpression m)
		{
			if (this.inputSet == null || !this.inputSet.HasTransparentScope)
			{
				return base.VisitMemberAccess(m);
			}
			ParameterExpression parameterExpression = null;
			Stack<PropertyInfo> stack = new Stack<PropertyInfo>();
			MemberExpression memberExpression = m;
			while (memberExpression != null && PlatformHelper.IsProperty(memberExpression.Member) && memberExpression.Expression != null)
			{
				stack.Push((PropertyInfo)memberExpression.Member);
				if (memberExpression.Expression.NodeType == ExpressionType.Parameter)
				{
					parameterExpression = (ParameterExpression)memberExpression.Expression;
				}
				memberExpression = memberExpression.Expression as MemberExpression;
			}
			if (parameterExpression != this.inputParameter || stack.Count == 0)
			{
				return m;
			}
			ResourceExpression resourceExpression = this.input;
			ResourceSetExpression resourceSetExpression = this.inputSet;
			bool flag = false;
			while (stack.Count > 0 && resourceSetExpression != null && resourceSetExpression.HasTransparentScope)
			{
				PropertyInfo propertyInfo = stack.Peek();
				if (propertyInfo.Name.Equals(resourceSetExpression.TransparentScope.Accessor, StringComparison.Ordinal))
				{
					resourceExpression = resourceSetExpression;
					stack.Pop();
					flag = true;
				}
				else
				{
					Expression expression;
					if (!resourceSetExpression.TransparentScope.SourceAccessors.TryGetValue(propertyInfo.Name, out expression))
					{
						break;
					}
					flag = true;
					stack.Pop();
					InputReferenceExpression inputReferenceExpression = expression as InputReferenceExpression;
					if (inputReferenceExpression == null)
					{
						resourceSetExpression = expression as ResourceSetExpression;
						if (resourceSetExpression == null || !resourceSetExpression.HasTransparentScope)
						{
							resourceExpression = (ResourceExpression)expression;
						}
					}
					else
					{
						resourceSetExpression = inputReferenceExpression.Target as ResourceSetExpression;
						resourceExpression = resourceSetExpression;
					}
				}
			}
			if (!flag)
			{
				return m;
			}
			Expression expression2 = this.CreateReference(resourceExpression);
			while (stack.Count > 0)
			{
				expression2 = Expression.Property(expression2, stack.Pop());
			}
			return expression2;
		}

		/// <summary>
		/// Converts a parameter reference to the input resource set into an InputReferenceExpression,
		/// iff the parameter reference is to the parameter expression that represents the input resource set
		/// and the input resource set is not enclosed in a transparent scope.
		/// </summary>
		/// <param name="p">The parameter reference expression</param>
		/// <returns>
		/// An InputReferenceExpression if the parameter reference is to the input parameter;
		/// otherwise the same parameter reference expression
		/// </returns>
		// Token: 0x06000671 RID: 1649 RVA: 0x00019CDC File Offset: 0x00017EDC
		internal override Expression VisitParameter(ParameterExpression p)
		{
			if ((this.inputSet == null || !this.inputSet.HasTransparentScope) && p == this.inputParameter)
			{
				return this.CreateReference(this.input);
			}
			return base.VisitParameter(p);
		}

		/// <summary>
		/// Returns an <see cref="T:System.Data.Services.Client.InputReferenceExpression" /> that references the specified resource set,
		/// and also adds the the resource set to the hashset of resource sets that were referenced by the
		/// expression that is being rebound.
		/// </summary>
		/// <param name="resource">The resource(set) for which a reference was found</param>
		/// <returns>An InputReferenceExpression that represents a reference to the specified resource set</returns>
		// Token: 0x06000672 RID: 1650 RVA: 0x00019D10 File Offset: 0x00017F10
		private Expression CreateReference(ResourceExpression resource)
		{
			this.referencedInputs.Add(resource);
			return resource.CreateReference();
		}

		/// <summary>Tracks which resource sets are referenced by the argument expression</summary>
		// Token: 0x0400040B RID: 1035
		private readonly HashSet<ResourceExpression> referencedInputs = new HashSet<ResourceExpression>(EqualityComparer<ResourceExpression>.Default);

		/// <summary>Resource from which valid references must start; if no set with a transparent scope is present, only direct references to this resource will be rebound</summary>
		// Token: 0x0400040C RID: 1036
		private readonly ResourceExpression input;

		/// <summary>The input resource, as a resource set (may be null if the input is actually a NavigationPropertySingletonExpression)</summary>
		// Token: 0x0400040D RID: 1037
		private readonly ResourceSetExpression inputSet;

		/// <summary>The ParameterExpression that, if encountered, indicates a reference to the input resource set</summary>
		// Token: 0x0400040E RID: 1038
		private readonly ParameterExpression inputParameter;
	}
}
