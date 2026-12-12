using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Use this class to analyze a member assignment and figure out the 
	/// target path for a member-init on an entity type.
	/// </summary>
	/// <remarks>
	/// This class will also detect cases in which the assignment
	/// expression refers to cases which we shouldn't handle during
	/// materialization, such as references to multiple entity types
	/// as sources (or refering to no source at all).
	/// </remarks>
	// Token: 0x02000076 RID: 118
	internal class MemberAssignmentAnalysis : ALinqExpressionVisitor
	{
		/// <summary>Initializes a new <see cref="T:System.Data.Services.Client.MemberAssignmentAnalysis" /> instance.</summary>
		/// <param name="entity">Entity in scope for the lambda that's providing the parameter.</param>
		// Token: 0x060003F1 RID: 1009 RVA: 0x00010DFE File Offset: 0x0000EFFE
		private MemberAssignmentAnalysis(Expression entity)
		{
			this.entity = entity;
			this.pathFromEntity = new List<Expression>();
		}

		/// <summary>A non-null value when incompatible paths were found for an entity initializer.</summary>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00010E18 File Offset: 0x0000F018
		internal Exception IncompatibleAssignmentsException
		{
			get
			{
				return this.incompatibleAssignmentsException;
			}
		}

		/// <summary>Whether multiple paths were found during analysis.</summary>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00010E20 File Offset: 0x0000F020
		internal bool MultiplePathsFound
		{
			get
			{
				return this.multiplePathsFound;
			}
		}

		/// <summary>Analyzes an assignment from a member-init expression.</summary>
		/// <param name="entityInScope">Entity in scope for the lambda that's providing the parameter.</param>
		/// <param name="assignmentExpression">The expression to analyze.</param>
		/// <returns>The analysis results.</returns>
		// Token: 0x060003F4 RID: 1012 RVA: 0x00010E28 File Offset: 0x0000F028
		internal static MemberAssignmentAnalysis Analyze(Expression entityInScope, Expression assignmentExpression)
		{
			MemberAssignmentAnalysis memberAssignmentAnalysis = new MemberAssignmentAnalysis(entityInScope);
			memberAssignmentAnalysis.Visit(assignmentExpression);
			return memberAssignmentAnalysis;
		}

		/// <summary>
		/// Checks whether the this and a <paramref name="previous" />
		/// paths for assignments are compatible.
		/// </summary>
		/// <param name="targetType">Type being initialized.</param>
		/// <param name="previous">Previously seen member accesses (null if this is the first).</param>
		/// <returns>An exception to be thrown if assignments are not compatible; null otherwise.</returns>
		/// <remarks>
		/// This method does not set the IncompatibleAssignmentsException property on either
		/// analysis instance.
		/// </remarks>
		// Token: 0x060003F5 RID: 1013 RVA: 0x00010E48 File Offset: 0x0000F048
		internal Exception CheckCompatibleAssignments(Type targetType, ref MemberAssignmentAnalysis previous)
		{
			if (previous == null)
			{
				previous = this;
				return null;
			}
			Expression[] expressionsToTargetEntity = previous.GetExpressionsToTargetEntity();
			Expression[] expressionsToTargetEntity2 = this.GetExpressionsToTargetEntity();
			return MemberAssignmentAnalysis.CheckCompatibleAssignments(targetType, expressionsToTargetEntity, expressionsToTargetEntity2);
		}

		/// <summary>Visits the specified <paramref name="expression" />.</summary>
		/// <param name="expression">Expression to visit.</param>
		/// <returns>The visited expression.</returns>
		/// <remarks>This method is overriden to short-circuit analysis once an error is found.</remarks>
		// Token: 0x060003F6 RID: 1014 RVA: 0x00010E75 File Offset: 0x0000F075
		internal override Expression Visit(Expression expression)
		{
			if (this.multiplePathsFound || this.incompatibleAssignmentsException != null)
			{
				return expression;
			}
			return base.Visit(expression);
		}

		/// <summary>Visits a conditional expression.</summary>
		/// <param name="c">Expression to visit.</param>
		/// <returns>The same expression.</returns>
		/// <remarks>
		/// There are three expressions of interest: the Test, the IfTrue 
		/// branch, and the IfFalse branch. If this is a NullCheck expression,
		/// then we can traverse the non-null branch, which will be the
		/// correct path of the resulting value.
		/// </remarks>
		// Token: 0x060003F7 RID: 1015 RVA: 0x00010E90 File Offset: 0x0000F090
		internal override Expression VisitConditional(ConditionalExpression c)
		{
			ResourceBinder.PatternRules.MatchNullCheckResult matchNullCheckResult = ResourceBinder.PatternRules.MatchNullCheck(this.entity, c);
			Expression expression;
			if (matchNullCheckResult.Match)
			{
				this.Visit(matchNullCheckResult.AssignExpression);
				expression = c;
			}
			else
			{
				expression = base.VisitConditional(c);
			}
			return expression;
		}

		/// <summary>Parameter visit method.</summary>
		/// <param name="p">Parameter to visit.</param>
		/// <returns>The same expression.</returns>
		// Token: 0x060003F8 RID: 1016 RVA: 0x00010ECE File Offset: 0x0000F0CE
		internal override Expression VisitParameter(ParameterExpression p)
		{
			if (p == this.entity)
			{
				if (this.pathFromEntity.Count != 0)
				{
					this.multiplePathsFound = true;
				}
				else
				{
					this.pathFromEntity.Add(p);
				}
			}
			return p;
		}

		/// <summary>
		/// NewExpression visit method
		/// </summary>
		/// <param name="nex">The NewExpression to visit</param>
		/// <returns>The visited NewExpression</returns>
		// Token: 0x060003F9 RID: 1017 RVA: 0x00010EFC File Offset: 0x0000F0FC
		internal override NewExpression VisitNew(NewExpression nex)
		{
			if (nex.Members == null)
			{
				return base.VisitNew(nex);
			}
			MemberAssignmentAnalysis memberAssignmentAnalysis = null;
			foreach (Expression expression in nex.Arguments)
			{
				if (!this.CheckCompatibleAssigmentExpression(expression, nex.Type, ref memberAssignmentAnalysis))
				{
					break;
				}
			}
			return nex;
		}

		/// <summary>Visits a nested member init.</summary>
		/// <param name="init">Expression to visit.</param>
		/// <returns>The same expression.</returns>
		// Token: 0x060003FA RID: 1018 RVA: 0x00010F68 File Offset: 0x0000F168
		internal override Expression VisitMemberInit(MemberInitExpression init)
		{
			MemberAssignmentAnalysis memberAssignmentAnalysis = null;
			foreach (MemberBinding memberBinding in init.Bindings)
			{
				MemberAssignment memberAssignment = memberBinding as MemberAssignment;
				if (memberAssignment != null && !this.CheckCompatibleAssigmentExpression(memberAssignment.Expression, init.Type, ref memberAssignmentAnalysis))
				{
					break;
				}
			}
			return init;
		}

		/// <summary>Visits a member access expression.</summary>
		/// <param name="m">Access to visit.</param>
		/// <returns>The same expression.</returns>
		// Token: 0x060003FB RID: 1019 RVA: 0x00010FD8 File Offset: 0x0000F1D8
		internal override Expression VisitMemberAccess(MemberExpression m)
		{
			Expression expression = base.VisitMemberAccess(m);
			Type type;
			Expression expression2 = ResourceBinder.StripTo<Expression>(m.Expression, out type);
			if (this.pathFromEntity.Contains(expression2))
			{
				this.pathFromEntity.Add(m);
			}
			return expression;
		}

		/// <summary>Visits a method call expression.</summary>
		/// <param name="call">Method call to visit.</param>
		/// <returns>The same call.</returns>
		// Token: 0x060003FC RID: 1020 RVA: 0x00011016 File Offset: 0x0000F216
		internal override Expression VisitMethodCall(MethodCallExpression call)
		{
			if (ReflectionUtil.IsSequenceMethod(call.Method, SequenceMethod.Select))
			{
				this.Visit(call.Arguments[0]);
				return call;
			}
			return base.VisitMethodCall(call);
		}

		/// <summary>Gets the expressions that go beyond the last entity.</summary>
		/// <returns>An array of member expressions coming after the last entity.</returns>
		/// <remarks>Currently a single member access is supported.</remarks>
		// Token: 0x060003FD RID: 1021 RVA: 0x00011044 File Offset: 0x0000F244
		internal Expression[] GetExpressionsBeyondTargetEntity()
		{
			if (this.pathFromEntity.Count <= 1)
			{
				return MemberAssignmentAnalysis.EmptyExpressionArray;
			}
			return new Expression[] { this.pathFromEntity[this.pathFromEntity.Count - 1] };
		}

		/// <summary>Gets the expressions that "walk down" to the last entity, ignoring the last expression.</summary>
		/// <returns>An array of member expressions down to, but excluding, the last entity.</returns>
		// Token: 0x060003FE RID: 1022 RVA: 0x00011088 File Offset: 0x0000F288
		internal Expression[] GetExpressionsToTargetEntity()
		{
			return this.GetExpressionsToTargetEntity(true);
		}

		/// <summary>Gets the expressions that "walk down" to the last entity.</summary>
		/// <param name="ignoreLastExpression">whether to ignore the last expression or not.</param>
		/// <returns>An array of member expressions down to the last entity.</returns>
		// Token: 0x060003FF RID: 1023 RVA: 0x00011094 File Offset: 0x0000F294
		internal Expression[] GetExpressionsToTargetEntity(bool ignoreLastExpression)
		{
			int num = (ignoreLastExpression ? 1 : 0);
			if (this.pathFromEntity.Count <= num)
			{
				return MemberAssignmentAnalysis.EmptyExpressionArray;
			}
			Expression[] array = new Expression[this.pathFromEntity.Count - num];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this.pathFromEntity[i];
			}
			return array;
		}

		/// <summary>
		/// Checks whether the <paramref name="previous" /> and <paramref name="candidate" />
		/// paths for assignments are compatible.
		/// </summary>
		/// <param name="targetType">Type being initialized.</param>
		/// <param name="previous">Previously seen member accesses.</param>
		/// <param name="candidate">Member assignments under evaluate.</param>
		/// <returns>An exception to be thrown if assignments are not compatible; null otherwise.</returns>
		// Token: 0x06000400 RID: 1024 RVA: 0x000110F0 File Offset: 0x0000F2F0
		private static Exception CheckCompatibleAssignments(Type targetType, Expression[] previous, Expression[] candidate)
		{
			if (previous.Length != candidate.Length)
			{
				throw MemberAssignmentAnalysis.CheckCompatibleAssignmentsFail(targetType, previous, candidate);
			}
			for (int i = 0; i < previous.Length; i++)
			{
				Expression expression = previous[i];
				Expression expression2 = candidate[i];
				if (expression.NodeType != expression2.NodeType)
				{
					throw MemberAssignmentAnalysis.CheckCompatibleAssignmentsFail(targetType, previous, candidate);
				}
				if (expression != expression2)
				{
					if (expression.NodeType != ExpressionType.MemberAccess)
					{
						return MemberAssignmentAnalysis.CheckCompatibleAssignmentsFail(targetType, previous, candidate);
					}
					if (((MemberExpression)expression).Member.Name != ((MemberExpression)expression2).Member.Name)
					{
						return MemberAssignmentAnalysis.CheckCompatibleAssignmentsFail(targetType, previous, candidate);
					}
				}
			}
			return null;
		}

		/// <summary>Creates an exception to be used when CheckCompatibleAssignment fails.</summary>
		/// <param name="targetType">Type being initialized.</param>
		/// <param name="previous">Previously seen member accesses.</param>
		/// <param name="candidate">Member assignments under evaluate.</param>
		/// <returns>A new exception with diagnostic information.</returns>
		// Token: 0x06000401 RID: 1025 RVA: 0x00011184 File Offset: 0x0000F384
		private static Exception CheckCompatibleAssignmentsFail(Type targetType, Expression[] previous, Expression[] candidate)
		{
			string text = Strings.ALinq_ProjectionMemberAssignmentMismatch(targetType.FullName, previous.LastOrDefault<Expression>(), candidate.LastOrDefault<Expression>());
			return new NotSupportedException(text);
		}

		/// <summary>
		/// If there is a MemberInitExpression 'new Person { ID = p.ID, Friend = new Person { ID = p.Friend.ID }}'
		/// or a NewExpression 'new { ID = p.ID, Friend = new { ID = p.Friend.ID }}',
		/// this method validates against the RHS of the member assigment, the expression "p.ID" for example.
		/// </summary>
		/// <param name="expressionToAssign">The expression to validate.</param>
		/// <param name="initType">Type of the MemberInit or the New expression.</param>
		/// <param name="previousNested">The outter nested initializer of the current initializer we are checking.</param>
		/// <returns>true if the expression to assign is fine; false otherwise.</returns>
		// Token: 0x06000402 RID: 1026 RVA: 0x000111B0 File Offset: 0x0000F3B0
		private bool CheckCompatibleAssigmentExpression(Expression expressionToAssign, Type initType, ref MemberAssignmentAnalysis previousNested)
		{
			MemberAssignmentAnalysis memberAssignmentAnalysis = MemberAssignmentAnalysis.Analyze(this.entity, expressionToAssign);
			if (memberAssignmentAnalysis.MultiplePathsFound)
			{
				this.multiplePathsFound = true;
				return false;
			}
			Exception ex = memberAssignmentAnalysis.CheckCompatibleAssignments(initType, ref previousNested);
			if (ex != null)
			{
				this.incompatibleAssignmentsException = ex;
				return false;
			}
			if (this.pathFromEntity.Count == 0)
			{
				this.pathFromEntity.AddRange(memberAssignmentAnalysis.GetExpressionsToTargetEntity());
			}
			return true;
		}

		/// <summary>Empty expression array; immutable.</summary>
		// Token: 0x040002B9 RID: 697
		internal static readonly Expression[] EmptyExpressionArray = new Expression[0];

		/// <summary>Entity in scope for the lambda that's providing the parameter.</summary>
		// Token: 0x040002BA RID: 698
		private readonly Expression entity;

		/// <summary>A non-null value when incompatible paths were found for an entity initializer.</summary>
		// Token: 0x040002BB RID: 699
		private Exception incompatibleAssignmentsException;

		/// <summary>Whether multiple paths were found for this analysis.</summary>
		// Token: 0x040002BC RID: 700
		private bool multiplePathsFound;

		/// <summary>Path traversed from the entry field.</summary>
		// Token: 0x040002BD RID: 701
		private List<Expression> pathFromEntity;
	}
}
