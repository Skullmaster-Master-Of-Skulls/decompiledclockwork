using System;
using System.Collections.Generic;
using System.Data.Services.Client.Metadata;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Special visitor to serialize supported expression as query parameters
	/// in the generated URI.
	/// </summary>
	// Token: 0x020000DD RID: 221
	internal class ExpressionWriter : DataServiceALinqExpressionVisitor
	{
		/// <summary>
		/// Creates an ExpressionWriter for the specified <paramref name="context" />.
		/// </summary>
		/// <param name="context">Data context used to generate type names for types.</param>
		/// <param name="inPath">Whether or not the expression being written is part of the path of the URI.</param>
		// Token: 0x0600071C RID: 1820 RVA: 0x0001E09C File Offset: 0x0001C29C
		private ExpressionWriter(DataServiceContext context, bool inPath)
		{
			this.context = context;
			this.inPath = inPath;
			this.builder = new StringBuilder();
			this.expressionStack = new Stack<Expression>();
			this.expressionStack.Push(null);
			this.uriVersion = Util.DataServiceVersion1;
			this.scopeCount = 0;
		}

		/// <summary>Whether inside any/all lambda or not</summary>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x0001E0F1 File Offset: 0x0001C2F1
		private bool InSubScope
		{
			get
			{
				return this.scopeCount > 0;
			}
		}

		/// <summary>
		/// Serializes an expression to a string
		/// </summary>
		/// <param name="context">Data context used to generate type names for types.</param>
		/// <param name="e">Expression to serialize</param>
		/// <param name="inPath">Whether or not the expression being written is part of the path of the URI.</param>
		/// <param name="uriVersion">the request data service version for the uri</param>
		/// <returns>serialized expression</returns>
		// Token: 0x0600071E RID: 1822 RVA: 0x0001E0FC File Offset: 0x0001C2FC
		internal static string ExpressionToString(DataServiceContext context, Expression e, bool inPath, ref Version uriVersion)
		{
			ExpressionWriter expressionWriter = new ExpressionWriter(context, inPath);
			string text = expressionWriter.Translate(e);
			WebUtil.RaiseVersion(ref uriVersion, expressionWriter.uriVersion);
			if (expressionWriter.cantTranslateExpression)
			{
				throw new NotSupportedException(Strings.ALinq_CantTranslateExpression(e.ToString()));
			}
			return text;
		}

		/// <summary>Main visit method.</summary>
		/// <param name="exp">Expression to visit</param>
		/// <returns>Visited expression</returns>
		// Token: 0x0600071F RID: 1823 RVA: 0x0001E140 File Offset: 0x0001C340
		internal override Expression Visit(Expression exp)
		{
			this.parent = this.expressionStack.Peek();
			this.expressionStack.Push(exp);
			Expression expression = base.Visit(exp);
			this.expressionStack.Pop();
			return expression;
		}

		/// <summary>
		/// ConditionalExpression visit method
		/// </summary>
		/// <param name="c">The ConditionalExpression expression to visit</param>
		/// <returns>The visited ConditionalExpression expression </returns>
		// Token: 0x06000720 RID: 1824 RVA: 0x0001E17F File Offset: 0x0001C37F
		internal override Expression VisitConditional(ConditionalExpression c)
		{
			this.cantTranslateExpression = true;
			return c;
		}

		/// <summary>
		/// LambdaExpression visit method
		/// </summary>
		/// <param name="lambda">The LambdaExpression to visit</param>
		/// <returns>The visited LambdaExpression</returns>
		// Token: 0x06000721 RID: 1825 RVA: 0x0001E189 File Offset: 0x0001C389
		internal override Expression VisitLambda(LambdaExpression lambda)
		{
			this.cantTranslateExpression = true;
			return lambda;
		}

		/// <summary>
		/// NewExpression visit method
		/// </summary>
		/// <param name="nex">The NewExpression to visit</param>
		/// <returns>The visited NewExpression</returns>
		// Token: 0x06000722 RID: 1826 RVA: 0x0001E193 File Offset: 0x0001C393
		internal override NewExpression VisitNew(NewExpression nex)
		{
			this.cantTranslateExpression = true;
			return nex;
		}

		/// <summary>
		/// MemberInitExpression visit method
		/// </summary>
		/// <param name="init">The MemberInitExpression to visit</param>
		/// <returns>The visited MemberInitExpression</returns>
		// Token: 0x06000723 RID: 1827 RVA: 0x0001E19D File Offset: 0x0001C39D
		internal override Expression VisitMemberInit(MemberInitExpression init)
		{
			this.cantTranslateExpression = true;
			return init;
		}

		/// <summary>
		/// ListInitExpression visit method
		/// </summary>
		/// <param name="init">The ListInitExpression to visit</param>
		/// <returns>The visited ListInitExpression</returns>
		// Token: 0x06000724 RID: 1828 RVA: 0x0001E1A7 File Offset: 0x0001C3A7
		internal override Expression VisitListInit(ListInitExpression init)
		{
			this.cantTranslateExpression = true;
			return init;
		}

		/// <summary>
		/// NewArrayExpression visit method
		/// </summary>
		/// <param name="na">The NewArrayExpression to visit</param>
		/// <returns>The visited NewArrayExpression</returns>
		// Token: 0x06000725 RID: 1829 RVA: 0x0001E1B1 File Offset: 0x0001C3B1
		internal override Expression VisitNewArray(NewArrayExpression na)
		{
			this.cantTranslateExpression = true;
			return na;
		}

		/// <summary>
		/// InvocationExpression visit method
		/// </summary>
		/// <param name="iv">The InvocationExpression to visit</param>
		/// <returns>The visited InvocationExpression</returns>
		// Token: 0x06000726 RID: 1830 RVA: 0x0001E1BB File Offset: 0x0001C3BB
		internal override Expression VisitInvocation(InvocationExpression iv)
		{
			this.cantTranslateExpression = true;
			return iv;
		}

		/// <summary>
		/// Input resource set references are intentionally omitted from the URL string for the top level
		/// refences to input parameter (i.e. outside of any/all methods).
		/// For parameter references to input (range variable for Where) inside any/all methods we write "$it".
		/// </summary>
		/// <param name="ire">The input reference</param>
		/// <returns>The same input reference expression</returns>
		// Token: 0x06000727 RID: 1831 RVA: 0x0001E1C8 File Offset: 0x0001C3C8
		internal override Expression VisitInputReferenceExpression(InputReferenceExpression ire)
		{
			if (this.parent == null || (!this.InSubScope && this.parent.NodeType != ExpressionType.MemberAccess && this.parent.NodeType != ExpressionType.TypeAs))
			{
				string text = ((this.parent != null) ? this.parent.ToString() : ire.ToString());
				throw new NotSupportedException(Strings.ALinq_CantTranslateExpression(text));
			}
			if (this.InSubScope)
			{
				this.builder.Append("$it");
			}
			return ire;
		}

		/// <summary>
		/// MethodCallExpression visit method
		/// </summary>
		/// <param name="m">The MethodCallExpression expression to visit</param>
		/// <returns>The visited MethodCallExpression expression </returns>
		// Token: 0x06000728 RID: 1832 RVA: 0x0001E248 File Offset: 0x0001C448
		internal override Expression VisitMethodCall(MethodCallExpression m)
		{
			string text;
			if (TypeSystem.TryGetQueryOptionMethod(m.Method, out text))
			{
				this.builder.Append(text);
				this.builder.Append('(');
				if (text == "substringof")
				{
					this.Visit(m.Arguments[0]);
					this.builder.Append(',');
					this.Visit(m.Object);
				}
				else
				{
					if (m.Object != null)
					{
						this.Visit(m.Object);
					}
					if (m.Arguments.Count > 0)
					{
						if (m.Object != null)
						{
							this.builder.Append(',');
						}
						for (int i = 0; i < m.Arguments.Count; i++)
						{
							this.Visit(m.Arguments[i]);
							if (i < m.Arguments.Count - 1)
							{
								this.builder.Append(',');
							}
						}
					}
				}
				this.builder.Append(')');
			}
			else
			{
				SequenceMethod sequenceMethod;
				if (ReflectionUtil.TryIdentifySequenceMethod(m.Method, out sequenceMethod))
				{
					if (ReflectionUtil.IsAnyAllMethod(sequenceMethod))
					{
						WebUtil.RaiseVersion(ref this.uriVersion, Util.DataServiceVersion3);
						this.Visit(m.Arguments[0]);
						this.builder.Append('/');
						if (sequenceMethod == SequenceMethod.All)
						{
							this.builder.Append("all");
						}
						else
						{
							this.builder.Append("any");
						}
						this.builder.Append('(');
						if (sequenceMethod != SequenceMethod.Any)
						{
							LambdaExpression lambdaExpression = (LambdaExpression)m.Arguments[1];
							string name = lambdaExpression.Parameters[0].Name;
							this.builder.Append(name);
							this.builder.Append(':');
							this.scopeCount++;
							this.Visit(lambdaExpression.Body);
							this.scopeCount--;
						}
						this.builder.Append(')');
						return m;
					}
					if (sequenceMethod == SequenceMethod.OfType && this.parent != null)
					{
						MethodCallExpression methodCallExpression = this.parent as MethodCallExpression;
						if (methodCallExpression != null && ReflectionUtil.TryIdentifySequenceMethod(methodCallExpression.Method, out sequenceMethod) && ReflectionUtil.IsAnyAllMethod(sequenceMethod))
						{
							Type type = methodCallExpression.Method.GetGenericArguments().SingleOrDefault<Type>();
							if (ClientTypeUtil.TypeOrElementTypeIsEntity(type))
							{
								this.Visit(m.Arguments[0]);
								this.builder.Append('/');
								UriHelper.AppendTypeSegment(this.builder, type, this.context, this.inPath, ref this.uriVersion);
								return m;
							}
						}
					}
				}
				this.cantTranslateExpression = true;
			}
			return m;
		}

		/// <summary>
		/// Serializes an MemberExpression to a string
		/// </summary>
		/// <param name="m">Expression to serialize</param>
		/// <returns>MemberExpression</returns>
		// Token: 0x06000729 RID: 1833 RVA: 0x0001E4FC File Offset: 0x0001C6FC
		internal override Expression VisitMemberAccess(MemberExpression m)
		{
			if (m.Member is FieldInfo)
			{
				throw new NotSupportedException(Strings.ALinq_CantReferToPublicField(m.Member.Name));
			}
			Expression expression = this.Visit(m.Expression);
			if (m.Member.Name == "Value" && m.Member.DeclaringType.IsGenericType() && m.Member.DeclaringType.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				return m;
			}
			if (!this.IsImplicitInputReference(expression))
			{
				this.builder.Append('/');
			}
			this.builder.Append(m.Member.Name);
			return m;
		}

		/// <summary>
		/// ConstantExpression visit method
		/// </summary>
		/// <param name="c">The ConstantExpression expression to visit</param>
		/// <returns>The visited ConstantExpression expression </returns>
		// Token: 0x0600072A RID: 1834 RVA: 0x0001E5B4 File Offset: 0x0001C7B4
		internal override Expression VisitConstant(ConstantExpression c)
		{
			if (c.Value == null)
			{
				this.builder.Append("null");
				return c;
			}
			string text;
			try
			{
				text = LiteralFormatter.ForConstants.Format(c.Value);
			}
			catch (InvalidOperationException)
			{
				if (this.cantTranslateExpression)
				{
					return c;
				}
				throw new NotSupportedException(Strings.ALinq_CouldNotConvert(c.Value));
			}
			this.builder.Append(text);
			return c;
		}

		/// <summary>
		/// Serializes an UnaryExpression to a string
		/// </summary>
		/// <param name="u">Expression to serialize</param>
		/// <returns>UnaryExpression</returns>
		// Token: 0x0600072B RID: 1835 RVA: 0x0001E630 File Offset: 0x0001C830
		internal override Expression VisitUnary(UnaryExpression u)
		{
			ExpressionType nodeType = u.NodeType;
			switch (nodeType)
			{
			case ExpressionType.Convert:
			case ExpressionType.ConvertChecked:
				if (u.Type != typeof(object))
				{
					this.builder.Append("cast");
					this.builder.Append('(');
					if (!this.IsImplicitInputReference(u.Operand))
					{
						this.Visit(u.Operand);
						this.builder.Append(',');
					}
					this.builder.Append('\'');
					this.builder.Append(UriHelper.GetTypeNameForUri(u.Type, this.context));
					this.builder.Append('\'');
					this.builder.Append(')');
				}
				else if (!this.IsImplicitInputReference(u.Operand))
				{
					this.Visit(u.Operand);
				}
				break;
			default:
				switch (nodeType)
				{
				case ExpressionType.Negate:
				case ExpressionType.NegateChecked:
					this.builder.Append(' ');
					this.builder.Append("-");
					this.VisitOperand(u.Operand);
					return u;
				case ExpressionType.UnaryPlus:
					return u;
				case ExpressionType.New:
				case ExpressionType.NewArrayInit:
				case ExpressionType.NewArrayBounds:
					break;
				case ExpressionType.Not:
					this.builder.Append("not");
					this.builder.Append(' ');
					this.VisitOperand(u.Operand);
					return u;
				default:
					if (nodeType == ExpressionType.TypeAs)
					{
						if (u.Operand.NodeType == ExpressionType.TypeAs)
						{
							throw new NotSupportedException(Strings.ALinq_CannotUseTypeFiltersMultipleTimes);
						}
						this.Visit(u.Operand);
						if (!this.IsImplicitInputReference(u.Operand))
						{
							this.builder.Append('/');
						}
						UriHelper.AppendTypeSegment(this.builder, u.Type, this.context, this.inPath, ref this.uriVersion);
						return u;
					}
					break;
				}
				this.cantTranslateExpression = true;
				break;
			}
			return u;
		}

		/// <summary>
		/// Serializes an BinaryExpression to a string
		/// </summary>
		/// <param name="b">BinaryExpression to serialize</param>
		/// <returns>serialized expression</returns>
		// Token: 0x0600072C RID: 1836 RVA: 0x0001E824 File Offset: 0x0001CA24
		internal override Expression VisitBinary(BinaryExpression b)
		{
			this.VisitOperand(b.Left, new ExpressionType?(b.NodeType), new ExpressionWriter.ChildDirection?(ExpressionWriter.ChildDirection.Left));
			this.builder.Append(' ');
			switch (b.NodeType)
			{
			case ExpressionType.Add:
			case ExpressionType.AddChecked:
				this.builder.Append("add");
				goto IL_01FD;
			case ExpressionType.And:
			case ExpressionType.AndAlso:
				this.builder.Append("and");
				goto IL_01FD;
			case ExpressionType.Divide:
				this.builder.Append("div");
				goto IL_01FD;
			case ExpressionType.Equal:
				this.builder.Append("eq");
				goto IL_01FD;
			case ExpressionType.GreaterThan:
				this.builder.Append("gt");
				goto IL_01FD;
			case ExpressionType.GreaterThanOrEqual:
				this.builder.Append("ge");
				goto IL_01FD;
			case ExpressionType.LessThan:
				this.builder.Append("lt");
				goto IL_01FD;
			case ExpressionType.LessThanOrEqual:
				this.builder.Append("le");
				goto IL_01FD;
			case ExpressionType.Modulo:
				this.builder.Append("mod");
				goto IL_01FD;
			case ExpressionType.Multiply:
			case ExpressionType.MultiplyChecked:
				this.builder.Append("mul");
				goto IL_01FD;
			case ExpressionType.NotEqual:
				this.builder.Append("ne");
				goto IL_01FD;
			case ExpressionType.Or:
			case ExpressionType.OrElse:
				this.builder.Append("or");
				goto IL_01FD;
			case ExpressionType.Subtract:
			case ExpressionType.SubtractChecked:
				this.builder.Append("sub");
				goto IL_01FD;
			}
			this.cantTranslateExpression = true;
			IL_01FD:
			this.builder.Append(' ');
			this.VisitOperand(b.Right, new ExpressionType?(b.NodeType), new ExpressionWriter.ChildDirection?(ExpressionWriter.ChildDirection.Right));
			return b;
		}

		/// <summary>
		/// Serializes an TypeBinaryExpression to a string
		/// </summary>
		/// <param name="b">TypeBinaryExpression to serialize</param>
		/// <returns>serialized expression</returns>
		// Token: 0x0600072D RID: 1837 RVA: 0x0001EA5C File Offset: 0x0001CC5C
		internal override Expression VisitTypeIs(TypeBinaryExpression b)
		{
			this.builder.Append("isof");
			this.builder.Append('(');
			if (!this.IsImplicitInputReference(b.Expression))
			{
				this.Visit(b.Expression);
				this.builder.Append(',');
				this.builder.Append(' ');
			}
			this.builder.Append('\'');
			this.builder.Append(UriHelper.GetTypeNameForUri(b.TypeOperand, this.context));
			this.builder.Append('\'');
			this.builder.Append(')');
			return b;
		}

		/// <summary>
		/// ParameterExpression visit method.
		/// </summary>
		/// <param name="p">The ParameterExpression expression to visit</param>
		/// <returns>The visited ParameterExpression expression </returns>
		// Token: 0x0600072E RID: 1838 RVA: 0x0001EB07 File Offset: 0x0001CD07
		internal override Expression VisitParameter(ParameterExpression p)
		{
			if (this.InSubScope)
			{
				this.builder.Append(p.Name);
			}
			return p;
		}

		/// <summary>
		/// Indicates if two expression types are collapsible, e.g., ((a or b) or c) can be collapsed to (a or b or c).
		/// </summary>
		/// <param name="type">The expression type</param>
		/// <param name="parentType">The expression type of the parent expression</param>
		/// <param name="childDirection">Indicates if the expression is to the left or the right of the parent expression</param>
		/// <returns>True if the two expression types are collapsible, false otherwise</returns>
		// Token: 0x0600072F RID: 1839 RVA: 0x0001EB24 File Offset: 0x0001CD24
		private static bool AreExpressionTypesCollapsible(ExpressionType type, ExpressionType parentType, ExpressionWriter.ChildDirection childDirection)
		{
			int num = ExpressionWriter.BinaryPrecedence(type);
			int num2 = ExpressionWriter.BinaryPrecedence(parentType);
			if (num >= 0 && num2 >= 0)
			{
				if (childDirection == ExpressionWriter.ChildDirection.Left)
				{
					if (num <= num2)
					{
						return true;
					}
				}
				else if (num < num2)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Returns the precedence of a binary operator for comparison purposes, or -1 if not applicable.
		/// </summary>
		/// <param name="type">The ExpressionType representing the binary operator</param>
		/// <returns>The precedence of a binary operator for comparison purposes, or -1 if not applicable</returns>
		// Token: 0x06000730 RID: 1840 RVA: 0x0001EB58 File Offset: 0x0001CD58
		private static int BinaryPrecedence(ExpressionType type)
		{
			switch (type)
			{
			case ExpressionType.Add:
			case ExpressionType.AddChecked:
				break;
			case ExpressionType.And:
			case ExpressionType.AndAlso:
				return 3;
			default:
				switch (type)
				{
				case ExpressionType.Divide:
				case ExpressionType.Modulo:
				case ExpressionType.Multiply:
				case ExpressionType.MultiplyChecked:
					return 0;
				case ExpressionType.Equal:
				case ExpressionType.GreaterThan:
				case ExpressionType.GreaterThanOrEqual:
				case ExpressionType.LessThan:
				case ExpressionType.LessThanOrEqual:
					break;
				case ExpressionType.ExclusiveOr:
				case ExpressionType.Invoke:
				case ExpressionType.Lambda:
				case ExpressionType.LeftShift:
				case ExpressionType.ListInit:
				case ExpressionType.MemberAccess:
				case ExpressionType.MemberInit:
					return -1;
				default:
					switch (type)
					{
					case ExpressionType.NotEqual:
						break;
					case ExpressionType.Or:
					case ExpressionType.OrElse:
						return 4;
					case ExpressionType.Parameter:
					case ExpressionType.Power:
					case ExpressionType.Quote:
					case ExpressionType.RightShift:
						return -1;
					case ExpressionType.Subtract:
					case ExpressionType.SubtractChecked:
						return 1;
					default:
						return -1;
					}
					break;
				}
				return 2;
			}
			return 1;
		}

		/// <summary>
		/// Visits operands for Binary and Unary expressions.
		/// Will only output parens if operand is complex expression,
		/// this is so don't have unecessary parens in URI.
		/// </summary>
		/// <param name="e">The operand expression to visit</param>
		// Token: 0x06000731 RID: 1841 RVA: 0x0001EC00 File Offset: 0x0001CE00
		private void VisitOperand(Expression e)
		{
			this.VisitOperand(e, null, null);
		}

		/// <summary>
		/// Visits operands for Binary and Unary expressions.
		/// Will only output parens if operand is complex expression,
		/// this is so don't have unecessary parens in URI.
		/// </summary>
		/// <param name="e">The operand expression to visit</param>
		/// <param name="parentType">The node type of the parent expression (if applicable)</param>
		/// <param name="childDirection">Indicates if the expression is to the left or the right of the parent expression</param>
		// Token: 0x06000732 RID: 1842 RVA: 0x0001EC28 File Offset: 0x0001CE28
		private void VisitOperand(Expression e, ExpressionType? parentType, ExpressionWriter.ChildDirection? childDirection)
		{
			if (e is BinaryExpression)
			{
				bool flag = parentType == null || !ExpressionWriter.AreExpressionTypesCollapsible(e.NodeType, parentType.Value, childDirection.Value);
				if (flag)
				{
					this.builder.Append('(');
				}
				this.Visit(e);
				if (flag)
				{
					this.builder.Append(')');
					return;
				}
			}
			else
			{
				this.Visit(e);
			}
		}

		/// <summary>
		/// Serializes an expression to a string
		/// </summary>
		/// <param name="e">Expression to serialize</param>
		/// <returns>serialized expression</returns>
		// Token: 0x06000733 RID: 1843 RVA: 0x0001EC99 File Offset: 0x0001CE99
		private string Translate(Expression e)
		{
			this.Visit(e);
			return this.builder.ToString();
		}

		/// <summary>
		/// The references to parameter for the main predicate (.Where()) is implicit outside any/all methods.
		/// </summary>
		/// <param name="exp">The expression to test</param>
		/// <returns><c>true</c> if the expression represents a reference to the current (resource set) input and it is not in any/all method; otherwise <c>false</c>.</returns>
		// Token: 0x06000734 RID: 1844 RVA: 0x0001ECAE File Offset: 0x0001CEAE
		private bool IsImplicitInputReference(Expression exp)
		{
			return !this.InSubScope && (exp is InputReferenceExpression || exp is ParameterExpression);
		}

		/// <summary>Internal buffer.</summary>
		// Token: 0x04000477 RID: 1143
		private readonly StringBuilder builder;

		/// <summary>Data context used to generate type names for types.</summary>
		// Token: 0x04000478 RID: 1144
		private readonly DataServiceContext context;

		/// <summary>Stack of expressions being visited.</summary>
		// Token: 0x04000479 RID: 1145
		private readonly Stack<Expression> expressionStack;

		/// <summary>Whether or not the expression being written is part of the path of the URI.</summary>
		// Token: 0x0400047A RID: 1146
		private readonly bool inPath;

		/// <summary>set if can't translate expression</summary>
		// Token: 0x0400047B RID: 1147
		private bool cantTranslateExpression;

		/// <summary>Parent expression of the current expression (expression.Peek()); possibly null.</summary>
		// Token: 0x0400047C RID: 1148
		private Expression parent;

		/// <summary>the request data service version for the uri</summary>
		// Token: 0x0400047D RID: 1149
		private Version uriVersion;

		/// <summary>number of sub scopes (any/all calls) on stack</summary>
		// Token: 0x0400047E RID: 1150
		private int scopeCount;

		/// <summary>
		/// An enumeration indicating the direction of a child operand
		/// </summary>
		// Token: 0x020000DE RID: 222
		private enum ChildDirection
		{
			/// <summary>The operand is the left child</summary>
			// Token: 0x04000480 RID: 1152
			Left,
			/// <summary>The operand is the right child</summary>
			// Token: 0x04000481 RID: 1153
			Right
		}
	}
}
