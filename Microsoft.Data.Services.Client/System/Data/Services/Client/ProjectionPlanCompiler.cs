using System;
using System.Collections.Generic;
using System.Data.Services.Client.Materialization;
using System.Data.Services.Client.Metadata;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Use this class to create a <see cref="T:System.Data.Services.Client.ProjectionPlan" /> for a given projection lambda.
	/// </summary>
	// Token: 0x02000082 RID: 130
	internal class ProjectionPlanCompiler : ALinqExpressionVisitor
	{
		/// <summary>
		/// Initializes a new <see cref="T:System.Data.Services.Client.ProjectionPlanCompiler" /> instance.
		/// </summary>
		/// <param name="normalizerRewrites">Rewrites introduces by normalizer.</param>
		/// <param name="autoNullPropagation">Auto nulls check in expand paths.</param>
		// Token: 0x06000464 RID: 1124 RVA: 0x00011F14 File Offset: 0x00010114
		private ProjectionPlanCompiler(Dictionary<Expression, Expression> normalizerRewrites, bool autoNullPropagation)
		{
			this.annotations = new Dictionary<Expression, ProjectionPlanCompiler.ExpressionAnnotation>(ReferenceEqualityComparer<Expression>.Instance);
			this.materializerExpression = Expression.Parameter(typeof(object), "mat");
			this.normalizerRewrites = normalizerRewrites;
			this.pathBuilder = new ProjectionPathBuilder();
			this.autoNullPropagation = autoNullPropagation;
		}

		/// <summary>Creates a projection plan from the specified <paramref name="projection" />.</summary>
		/// <param name="projection">Projection expression.</param>
		/// <param name="normalizerRewrites">Tracks rewrite-to-source rewrites introduced by expression normalizer.</param>
		/// <param name="autoNullPropagation">Auto nulls check in expand paths.</param>
		/// <returns>A new <see cref="T:System.Data.Services.Client.ProjectionPlan" /> instance.</returns>
		// Token: 0x06000465 RID: 1125 RVA: 0x00011F6C File Offset: 0x0001016C
		internal static ProjectionPlan CompilePlan(LambdaExpression projection, Dictionary<Expression, Expression> normalizerRewrites, bool autoNullPropagation)
		{
			ProjectionPlanCompiler projectionPlanCompiler = new ProjectionPlanCompiler(normalizerRewrites, autoNullPropagation);
			Expression expression = projectionPlanCompiler.Visit(projection);
			return new ProjectionPlan
			{
				Plan = (Func<object, object, Type, object>)((LambdaExpression)expression).Compile(),
				ProjectedType = projection.Body.Type
			};
		}

		/// <summary>Binary visit method.</summary>
		/// <param name="b">Binary expression to visit.</param>
		/// <returns>(Possibly rewritten) binary expression.</returns>
		/// <remarks>
		/// This override is introduced because binary expressions are one of 
		/// the scopes at which normalization happens.
		/// </remarks>
		// Token: 0x06000466 RID: 1126 RVA: 0x00011FB8 File Offset: 0x000101B8
		internal override Expression VisitBinary(BinaryExpression b)
		{
			Expression expressionBeforeNormalization = this.GetExpressionBeforeNormalization(b);
			if (expressionBeforeNormalization == b)
			{
				return base.VisitBinary(b);
			}
			return this.Visit(expressionBeforeNormalization);
		}

		/// <summary>Visits the specified <paramref name="conditional" /> expression.</summary>
		/// <param name="conditional">Expression to check.</param>
		/// <returns>The visited expression.</returns>
		/// <remarks>
		/// This override allows us to check for rewrites created by
		/// ExpressionNormalizer.CreateCompareExpression.
		/// </remarks>
		// Token: 0x06000467 RID: 1127 RVA: 0x00011FE0 File Offset: 0x000101E0
		internal override Expression VisitConditional(ConditionalExpression conditional)
		{
			Expression expressionBeforeNormalization = this.GetExpressionBeforeNormalization(conditional);
			if (expressionBeforeNormalization != conditional)
			{
				return this.Visit(expressionBeforeNormalization);
			}
			ResourceBinder.PatternRules.MatchNullCheckResult matchNullCheckResult = ResourceBinder.PatternRules.MatchNullCheck(this.pathBuilder.LambdaParameterInScope, conditional);
			if (!matchNullCheckResult.Match || !ClientTypeUtil.TypeOrElementTypeIsEntity(ResourceBinder.StripConvertToAssignable(matchNullCheckResult.TestToNullExpression).Type))
			{
				Expression expression = null;
				if (matchNullCheckResult.Match)
				{
					Expression expression2 = this.Visit(matchNullCheckResult.TestToNullExpression);
					if (expression2.NodeType == ExpressionType.Convert)
					{
						expression2 = ((UnaryExpression)expression2).Operand;
					}
					expression = Expression.MakeBinary(ExpressionType.Equal, expression2, Expression.Constant(null));
				}
				if (expression == null)
				{
					expression = this.Visit(conditional.Test);
				}
				Expression expression3 = this.Visit(conditional.IfTrue);
				Expression expression4 = this.Visit(conditional.IfFalse);
				if (expression != conditional.Test || expression3 != conditional.IfTrue || expression4 != conditional.IfFalse)
				{
					return Expression.Condition(expression, expression3, expression4, expression3.Type.IsAssignableFrom(expression4.Type) ? expression3.Type : expression4.Type);
				}
			}
			return this.RebindConditionalNullCheck(conditional, matchNullCheckResult);
		}

		/// <summary>Unary visit method.</summary>
		/// <param name="u">Unary expression to visit.</param>
		/// <returns>(Possibly rewritten) unary expression.</returns>
		/// <remarks>
		/// This override is introduced because unary expressions are one of 
		/// the scopes at which normalization happens.
		/// </remarks>
		// Token: 0x06000468 RID: 1128 RVA: 0x000120F8 File Offset: 0x000102F8
		internal override Expression VisitUnary(UnaryExpression u)
		{
			Expression expressionBeforeNormalization = this.GetExpressionBeforeNormalization(u);
			Expression expression;
			if (expressionBeforeNormalization == u)
			{
				expression = base.VisitUnary(u);
				UnaryExpression unaryExpression = expression as UnaryExpression;
				ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation;
				if (unaryExpression != null && this.annotations.TryGetValue(unaryExpression.Operand, out expressionAnnotation))
				{
					this.annotations[expression] = expressionAnnotation;
				}
			}
			else
			{
				expression = this.Visit(expressionBeforeNormalization);
			}
			return expression;
		}

		/// <summary>
		/// MemberExpression visit method
		/// </summary>
		/// <param name="m">The MemberExpression expression to visit</param>
		/// <returns>The visited MemberExpression expression </returns>
		// Token: 0x06000469 RID: 1129 RVA: 0x00012150 File Offset: 0x00010350
		internal override Expression VisitMemberAccess(MemberExpression m)
		{
			Expression expression = m.Expression;
			Expression expression2;
			if (PrimitiveType.IsKnownNullableType(expression.Type))
			{
				expression2 = base.VisitMemberAccess(m);
			}
			else
			{
				Expression expression3 = this.Visit(expression);
				ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation;
				if (this.annotations.TryGetValue(expression3, out expressionAnnotation))
				{
					expression2 = this.RebindMemberAccess(m, expressionAnnotation);
				}
				else
				{
					expression2 = Expression.MakeMemberAccess(expression3, m.Member);
				}
			}
			return expression2;
		}

		/// <summary>Parameter visit method.</summary>
		/// <param name="p">Parameter to visit.</param>
		/// <returns>Resulting expression.</returns>
		/// <remarks>
		/// The parameter may get rewritten as a materializing projection if
		/// it refers to an entity outside of member binding. In this case,
		/// it becomes a standalone tracked entity.
		/// </remarks>
		// Token: 0x0600046A RID: 1130 RVA: 0x000121AC File Offset: 0x000103AC
		internal override Expression VisitParameter(ParameterExpression p)
		{
			ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation;
			Expression expression;
			if (this.annotations.TryGetValue(p, out expressionAnnotation))
			{
				expression = this.RebindParameter(p, expressionAnnotation);
			}
			else
			{
				expression = base.VisitParameter(p);
			}
			return expression;
		}

		/// <summary>
		/// MemberInitExpression visit method
		/// </summary>
		/// <param name="init">The MemberInitExpression to visit</param>
		/// <returns>The visited MemberInitExpression</returns>
		/// <remarks>
		/// A MemberInitExpression on a knownEntityType implies that we
		/// want to materialize the thing.
		/// </remarks>
		// Token: 0x0600046B RID: 1131 RVA: 0x000121E0 File Offset: 0x000103E0
		internal override Expression VisitMemberInit(MemberInitExpression init)
		{
			this.pathBuilder.EnterMemberInit(init);
			Expression expression;
			if (this.pathBuilder.CurrentIsEntity && init.Bindings.Count > 0)
			{
				expression = this.RebindEntityMemberInit(init);
			}
			else
			{
				expression = base.VisitMemberInit(init);
			}
			this.pathBuilder.LeaveMemberInit();
			return expression;
		}

		/// <summary>Visits a method call expression.</summary>
		/// <param name="m">Expression to visit.</param>
		/// <returns>A (possibly rewritten) expression for <paramref name="m" />.</returns>
		// Token: 0x0600046C RID: 1132 RVA: 0x00012234 File Offset: 0x00010434
		internal override Expression VisitMethodCall(MethodCallExpression m)
		{
			Expression expressionBeforeNormalization = this.GetExpressionBeforeNormalization(m);
			if (expressionBeforeNormalization != m)
			{
				return this.Visit(expressionBeforeNormalization);
			}
			Expression expression;
			if (this.pathBuilder.CurrentIsEntity)
			{
				if (m.Method.Name == "Select")
				{
					expression = this.RebindMethodCallForMemberSelect(m);
				}
				else if (m.Method.Name == "ToList")
				{
					expression = this.RebindMethodCallForMemberToList(m);
				}
				else
				{
					expression = base.VisitMethodCall(m);
				}
			}
			else if (ProjectionAnalyzer.IsMethodCallAllowedEntitySequence(m))
			{
				expression = this.RebindMethodCallForNewSequence(m);
			}
			else
			{
				expression = base.VisitMethodCall(m);
			}
			return expression;
		}

		/// <summary>
		/// Visit
		/// </summary>
		/// <param name="exp">Expression to visit</param>
		/// <returns>an expression </returns>
		// Token: 0x0600046D RID: 1133 RVA: 0x000122CC File Offset: 0x000104CC
		internal override Expression Visit(Expression exp)
		{
			if (exp == null)
			{
				return exp;
			}
			if (exp.NodeType != ExpressionType.New)
			{
				return base.Visit(exp);
			}
			NewExpression newExpression = (NewExpression)exp;
			if (ResourceBinder.PatternRules.MatchNewDataServiceCollectionOfT(newExpression))
			{
				return this.RebindNewExpressionForDataServiceCollectionOfT(newExpression);
			}
			return this.VisitNew(newExpression);
		}

		/// <summary>LambdaExpression visit method.</summary>
		/// <param name="lambda">The LambdaExpression to visit</param>
		/// <returns>The visited LambdaExpression</returns>
		// Token: 0x0600046E RID: 1134 RVA: 0x00012310 File Offset: 0x00010510
		internal override Expression VisitLambda(LambdaExpression lambda)
		{
			Expression expression2;
			if (!this.topLevelProjectionFound || (lambda.Parameters.Count == 1 && ClientTypeUtil.TypeOrElementTypeIsEntity(lambda.Parameters[0].Type)))
			{
				this.topLevelProjectionFound = true;
				ParameterExpression parameterExpression = Expression.Parameter(typeof(Type), "type" + this.identifierId);
				ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object), "entry" + this.identifierId);
				this.identifierId++;
				this.pathBuilder.EnterLambdaScope(lambda, parameterExpression2, parameterExpression);
				ProjectionPath projectionPath = new ProjectionPath(lambda.Parameters[0], parameterExpression, parameterExpression2);
				ProjectionPathSegment projectionPathSegment = new ProjectionPathSegment(projectionPath, null, null);
				projectionPath.Add(projectionPathSegment);
				this.annotations[lambda.Parameters[0]] = new ProjectionPlanCompiler.ExpressionAnnotation
				{
					Segment = projectionPathSegment
				};
				Expression expression = this.Visit(lambda.Body);
				if (expression.Type.IsValueType())
				{
					expression = Expression.Convert(expression, typeof(object));
				}
				expression2 = Expression.Lambda<Func<object, object, Type, object>>(expression, new ParameterExpression[] { this.materializerExpression, parameterExpression2, parameterExpression });
				this.pathBuilder.LeaveLambdaScope();
			}
			else
			{
				expression2 = base.VisitLambda(lambda);
			}
			return expression2;
		}

		/// <summary>Generates a call to a static method on AtomMaterializer.</summary>
		/// <param name="methodName">Name of method to invoke.</param>
		/// <param name="arguments">Arguments to pass to method.</param>
		/// <returns>The constructed expression.</returns>
		/// <remarks>
		/// There is no support for overload resolution - method names in AtomMaterializer
		/// must be unique.
		/// </remarks>
		// Token: 0x0600046F RID: 1135 RVA: 0x00012478 File Offset: 0x00010678
		private static Expression CallMaterializer(string methodName, params Expression[] arguments)
		{
			return ProjectionPlanCompiler.CallMaterializerWithType(methodName, null, arguments);
		}

		/// <summary>Generates a call to a static method on AtomMaterializer.</summary>
		/// <param name="methodName">Name of method to invoke.</param>
		/// <param name="typeArguments">Type arguments for method (possibly null).</param>
		/// <param name="arguments">Arguments to pass to method.</param>
		/// <returns>The constructed expression.</returns>
		/// <remarks>
		/// There is no support for overload resolution - method names in AtomMaterializer
		/// must be unique.
		/// </remarks>
		// Token: 0x06000470 RID: 1136 RVA: 0x00012484 File Offset: 0x00010684
		private static Expression CallMaterializerWithType(string methodName, Type[] typeArguments, params Expression[] arguments)
		{
			MethodInfo methodInfo = typeof(ODataEntityMaterializerInvoker).GetMethod(methodName, false, true);
			if (typeArguments != null)
			{
				methodInfo = methodInfo.MakeGenericMethod(typeArguments);
			}
			return ProjectionPlanCompiler.dynamicProxyMethodGenerator.GetCallWrapper(methodInfo, arguments);
		}

		/// <summary>
		/// Rebind a call to DataServiceCollection constructor
		/// </summary>
		/// <param name="info">the constructor info</param>
		/// <param name="arguments">arguments to the constructor</param>
		/// <returns>An expression that calls the DSC constructor</returns>
		// Token: 0x06000471 RID: 1137 RVA: 0x000124BB File Offset: 0x000106BB
		private static Expression RebindConstructor(ConstructorInfo info, params Expression[] arguments)
		{
			return ProjectionPlanCompiler.dynamicProxyMethodGenerator.GetCallWrapper(info, arguments);
		}

		/// <summary>Creates an expression that calls ProjectionCheckValueForPathIsNull.</summary>
		/// <param name="entry">Expression for root entry for paths.</param>
		/// <param name="entryType">Expression for expected type for entry.</param>
		/// <param name="path">Path to check null value for.</param>
		/// <returns>A new expression with the call instance.</returns>
		// Token: 0x06000472 RID: 1138 RVA: 0x000124CC File Offset: 0x000106CC
		private Expression CallCheckValueForPathIsNull(Expression entry, Expression entryType, ProjectionPath path)
		{
			Expression expression = ProjectionPlanCompiler.CallMaterializer("ProjectionCheckValueForPathIsNull", new Expression[]
			{
				entry,
				entryType,
				Expression.Constant(path, typeof(object))
			});
			this.annotations.Add(expression, new ProjectionPlanCompiler.ExpressionAnnotation
			{
				Segment = path[path.Count - 1]
			});
			return expression;
		}

		/// <summary>Creates an expression that calls ProjectionValueForPath.</summary>
		/// <param name="entry">Expression for root entry for paths.</param>
		/// <param name="entryType">Expression for expected type for entry.</param>
		/// <param name="path">Path to pull value from.</param>
		/// <returns>A new expression with the call instance.</returns>
		// Token: 0x06000473 RID: 1139 RVA: 0x00012530 File Offset: 0x00010730
		private Expression CallValueForPath(Expression entry, Expression entryType, ProjectionPath path)
		{
			Expression expression = ProjectionPlanCompiler.CallMaterializer("ProjectionValueForPath", new Expression[]
			{
				this.materializerExpression,
				entry,
				entryType,
				Expression.Constant(path, typeof(object))
			});
			this.annotations.Add(expression, new ProjectionPlanCompiler.ExpressionAnnotation
			{
				Segment = path[path.Count - 1]
			});
			return expression;
		}

		/// <summary>Creates an expression that calls ProjectionValueForPath.</summary>
		/// <param name="entry">Expression for root entry for paths.</param>
		/// <param name="entryType">Expression for expected type for entry.</param>
		/// <param name="path">Path to pull value from.</param>
		/// <param name="type">Path to convert result for.</param>
		/// <returns>A new expression with the call instance.</returns>
		// Token: 0x06000474 RID: 1140 RVA: 0x0001259C File Offset: 0x0001079C
		private Expression CallValueForPathWithType(Expression entry, Expression entryType, ProjectionPath path, Type type)
		{
			Expression expression = this.CallValueForPath(entry, entryType, path);
			Expression expression2 = Expression.Convert(expression, type);
			this.annotations.Add(expression2, new ProjectionPlanCompiler.ExpressionAnnotation
			{
				Segment = path[path.Count - 1]
			});
			return expression2;
		}

		/// <summary>
		/// Rebinds a conditional that performs a null check on an entity.
		/// </summary>
		/// <param name="conditional">Conditional expression.</param>
		/// <param name="nullCheck">Results of null check analysis.</param>
		/// <returns>The rebound expression.</returns>
		/// <remarks>
		/// Do a rewrite to avoid creating a type in the null check:
		///   a.b == null ? null : [a.b]-based expression
		/// becomes
		///   ProjectionIsNull(a.b) ? null : [a.b]-based expression
		/// </remarks>
		// Token: 0x06000475 RID: 1141 RVA: 0x000125E4 File Offset: 0x000107E4
		private Expression RebindConditionalNullCheck(ConditionalExpression conditional, ResourceBinder.PatternRules.MatchNullCheckResult nullCheck)
		{
			Expression expression = this.Visit(nullCheck.TestToNullExpression);
			Expression expression2 = this.Visit(nullCheck.AssignExpression);
			ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation;
			if (!this.annotations.TryGetValue(expression, out expressionAnnotation))
			{
				return base.VisitConditional(conditional);
			}
			ProjectionPathSegment segment = expressionAnnotation.Segment;
			Expression expression3 = this.CallCheckValueForPathIsNull(segment.StartPath.RootEntry, segment.StartPath.ExpectedRootType, segment.StartPath);
			Expression expression4 = expression3;
			Expression expression5 = Expression.Constant(null, expression2.Type);
			Expression expression6 = expression2;
			return Expression.Condition(expression4, expression5, expression6);
		}

		/// <summary>
		/// Rebinds the specified <paramref name="init" /> expression by gathering 
		/// annotated paths and returning an expression that calls the
		/// ProjectionGetEntity method.
		/// </summary>
		/// <param name="init">Member initialization expression.</param>
		/// <returns>A new expression suitable for materialization.</returns>
		// Token: 0x06000476 RID: 1142 RVA: 0x0001269C File Offset: 0x0001089C
		private Expression RebindEntityMemberInit(MemberInitExpression init)
		{
			Expression[] array;
			if (!this.pathBuilder.HasRewrites)
			{
				MemberAssignmentAnalysis memberAssignmentAnalysis = MemberAssignmentAnalysis.Analyze(this.pathBuilder.LambdaParameterInScope, ((MemberAssignment)init.Bindings[0]).Expression);
				array = memberAssignmentAnalysis.GetExpressionsToTargetEntity();
			}
			else
			{
				array = MemberAssignmentAnalysis.EmptyExpressionArray;
			}
			Expression parameterEntryInScope = this.pathBuilder.ParameterEntryInScope;
			List<string> list = new List<string>();
			List<Func<object, object, Type, object>> list2 = new List<Func<object, object, Type, object>>();
			Type type = init.NewExpression.Type;
			Expression expression = Expression.Constant(type, typeof(Type));
			string[] array2 = (from e in array.Skip<Expression>(1)
				select ((MemberExpression)e).Member.Name).ToArray<string>();
			Expression expression2;
			Expression expression3;
			ParameterExpression parameterExpression;
			ParameterExpression parameterExpression2;
			if (array.Length <= 1)
			{
				expression2 = this.pathBuilder.ParameterEntryInScope;
				expression3 = this.pathBuilder.ExpectedParamTypeInScope;
				parameterExpression = (ParameterExpression)this.pathBuilder.ParameterEntryInScope;
				parameterExpression2 = (ParameterExpression)this.pathBuilder.ExpectedParamTypeInScope;
			}
			else
			{
				expression2 = this.GetDeepestEntry(array);
				expression3 = expression;
				parameterExpression = Expression.Parameter(typeof(object), "subentry" + this.identifierId++);
				parameterExpression2 = (ParameterExpression)this.pathBuilder.ExpectedParamTypeInScope;
				ProjectionPath projectionPath = new ProjectionPath((ParameterExpression)this.pathBuilder.LambdaParameterInScope, this.pathBuilder.ExpectedParamTypeInScope, this.pathBuilder.ParameterEntryInScope, array.Skip<Expression>(1));
				this.annotations.Add(expression2, new ProjectionPlanCompiler.ExpressionAnnotation
				{
					Segment = projectionPath[projectionPath.Count - 1]
				});
				this.annotations.Add(parameterExpression, new ProjectionPlanCompiler.ExpressionAnnotation
				{
					Segment = projectionPath[projectionPath.Count - 1]
				});
				this.pathBuilder.RegisterRewrite(this.pathBuilder.LambdaParameterInScope, array2, parameterExpression);
			}
			for (int i = 0; i < init.Bindings.Count; i++)
			{
				MemberAssignment memberAssignment = (MemberAssignment)init.Bindings[i];
				list.Add(memberAssignment.Member.Name);
				LambdaExpression lambdaExpression;
				if (ClientTypeUtil.TypeOrElementTypeIsEntity(ClientTypeUtil.GetMemberType(memberAssignment.Member)) && memberAssignment.Expression.NodeType == ExpressionType.MemberInit)
				{
					Expression expression4 = ProjectionPlanCompiler.CallMaterializer(this.autoNullPropagation ? "ProjectionGetEntryOrNull" : "ProjectionGetEntry", new Expression[]
					{
						parameterEntryInScope,
						Expression.Constant(memberAssignment.Member.Name, typeof(string))
					});
					ParameterExpression parameterExpression3 = Expression.Parameter(typeof(object), "subentry" + this.identifierId++);
					ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation;
					ProjectionPath projectionPath2;
					if (this.annotations.TryGetValue(this.pathBuilder.ParameterEntryInScope, out expressionAnnotation))
					{
						projectionPath2 = new ProjectionPath((ParameterExpression)this.pathBuilder.LambdaParameterInScope, this.pathBuilder.ExpectedParamTypeInScope, parameterEntryInScope);
						projectionPath2.AddRange(expressionAnnotation.Segment.StartPath);
					}
					else
					{
						projectionPath2 = new ProjectionPath((ParameterExpression)this.pathBuilder.LambdaParameterInScope, this.pathBuilder.ExpectedParamTypeInScope, parameterEntryInScope, array.Skip<Expression>(1));
					}
					Type reflectedType = memberAssignment.Member.ReflectedType;
					ProjectionPathSegment projectionPathSegment = new ProjectionPathSegment(projectionPath2, memberAssignment.Member.Name, reflectedType);
					projectionPath2.Add(projectionPathSegment);
					string[] array3 = (from m in projectionPath2
						where m.Member != null
						select m.Member).ToArray<string>();
					this.annotations.Add(parameterExpression3, new ProjectionPlanCompiler.ExpressionAnnotation
					{
						Segment = projectionPathSegment
					});
					this.pathBuilder.RegisterRewrite(this.pathBuilder.LambdaParameterInScope, array3, parameterExpression3);
					Expression expression5 = this.Visit(memberAssignment.Expression);
					this.pathBuilder.RevokeRewrite(this.pathBuilder.LambdaParameterInScope, array3);
					this.annotations.Remove(parameterExpression3);
					expression5 = Expression.Convert(expression5, typeof(object));
					ParameterExpression[] array4 = new ParameterExpression[] { this.materializerExpression, parameterExpression3, parameterExpression2 };
					lambdaExpression = Expression.Lambda(expression5, array4);
					Expression[] array5 = new Expression[] { this.materializerExpression, expression4, parameterExpression2 };
					ParameterExpression[] array6 = new ParameterExpression[]
					{
						this.materializerExpression,
						(ParameterExpression)parameterEntryInScope,
						parameterExpression2
					};
					lambdaExpression = Expression.Lambda(Expression.Invoke(lambdaExpression, array5), array6);
				}
				else
				{
					Expression expression6 = this.Visit(memberAssignment.Expression);
					expression6 = Expression.Convert(expression6, typeof(object));
					ParameterExpression[] array7 = new ParameterExpression[] { this.materializerExpression, parameterExpression, parameterExpression2 };
					lambdaExpression = Expression.Lambda(expression6, array7);
				}
				list2.Add((Func<object, object, Type, object>)lambdaExpression.Compile());
			}
			for (int j = 1; j < array.Length; j++)
			{
				this.pathBuilder.RevokeRewrite(this.pathBuilder.LambdaParameterInScope, array2);
				this.annotations.Remove(expression2);
				this.annotations.Remove(parameterExpression);
			}
			Expression expression7 = ProjectionPlanCompiler.CallMaterializer("ProjectionInitializeEntity", new Expression[]
			{
				this.materializerExpression,
				expression2,
				expression3,
				expression,
				Expression.Constant(list.ToArray()),
				Expression.Constant(list2.ToArray())
			});
			return Expression.Convert(expression7, type);
		}

		/// <summary>
		/// Creates an expression that gets the deepest entry that will be found on the 
		/// specified <paramref name="path" /> (for the target tree).
		/// </summary>
		/// <param name="path">Path of expressions to walk.</param>
		/// <returns>An expression that invokes ProjectionGetEntry on the target tree.</returns>
		// Token: 0x06000477 RID: 1143 RVA: 0x00012C88 File Offset: 0x00010E88
		private Expression GetDeepestEntry(Expression[] path)
		{
			Expression expression = null;
			int num = 1;
			do
			{
				expression = ProjectionPlanCompiler.CallMaterializer(this.autoNullPropagation ? "ProjectionGetEntryOrNull" : "ProjectionGetEntry", new Expression[]
				{
					expression ?? this.pathBuilder.ParameterEntryInScope,
					Expression.Constant(((MemberExpression)path[num]).Member.Name, typeof(string))
				});
				num++;
			}
			while (num < path.Length);
			return expression;
		}

		/// <summary>Gets an expression before its rewrite.</summary>
		/// <param name="expression">Expression to check.</param>
		/// <returns>The expression before normalization.</returns>
		// Token: 0x06000478 RID: 1144 RVA: 0x00012D00 File Offset: 0x00010F00
		private Expression GetExpressionBeforeNormalization(Expression expression)
		{
			Expression expression2;
			if (this.normalizerRewrites != null && this.normalizerRewrites.TryGetValue(expression, out expression2))
			{
				expression = expression2;
			}
			return expression;
		}

		/// <summary>Rebinds the specified parameter expression as a path-based access.</summary>
		/// <param name="expression">Expression to rebind.</param>
		/// <param name="annotation">Annotation for the expression to rebind.</param>
		/// <returns>The rebound expression.</returns>
		// Token: 0x06000479 RID: 1145 RVA: 0x00012D2C File Offset: 0x00010F2C
		private Expression RebindParameter(Expression expression, ProjectionPlanCompiler.ExpressionAnnotation annotation)
		{
			Expression expression2 = this.CallValueForPathWithType(annotation.Segment.StartPath.RootEntry, annotation.Segment.StartPath.ExpectedRootType, annotation.Segment.StartPath, expression.Type);
			ProjectionPath projectionPath = new ProjectionPath(annotation.Segment.StartPath.Root, annotation.Segment.StartPath.ExpectedRootType, annotation.Segment.StartPath.RootEntry);
			ProjectionPathSegment projectionPathSegment = new ProjectionPathSegment(projectionPath, null, null);
			projectionPath.Add(projectionPathSegment);
			this.annotations[expression] = new ProjectionPlanCompiler.ExpressionAnnotation
			{
				Segment = projectionPathSegment
			};
			return expression2;
		}

		/// <summary>Rebinds the specified member access expression into a path-based value retrieval method call.</summary>
		/// <param name="m">Member expression.</param>
		/// <param name="baseAnnotation">Annotation for the base portion of the expression.</param>
		/// <returns>A rebound expression.</returns>
		// Token: 0x0600047A RID: 1146 RVA: 0x00012DD4 File Offset: 0x00010FD4
		private Expression RebindMemberAccess(MemberExpression m, ProjectionPlanCompiler.ExpressionAnnotation baseAnnotation)
		{
			Expression expression = m.Expression;
			Expression expression2 = this.pathBuilder.GetRewrite(expression);
			if (expression2 != null)
			{
				Expression expression3 = Expression.Constant(expression.Type, typeof(Type));
				ProjectionPath projectionPath = new ProjectionPath(expression2 as ParameterExpression, expression3, expression2);
				ProjectionPathSegment projectionPathSegment = new ProjectionPathSegment(projectionPath, m);
				projectionPath.Add(projectionPathSegment);
				expression2 = this.CallValueForPathWithType(expression2, expression3, projectionPath, m.Type);
			}
			else
			{
				ProjectionPathSegment projectionPathSegment2 = new ProjectionPathSegment(baseAnnotation.Segment.StartPath, m);
				baseAnnotation.Segment.StartPath.Add(projectionPathSegment2);
				expression2 = this.CallValueForPathWithType(baseAnnotation.Segment.StartPath.RootEntry, baseAnnotation.Segment.StartPath.ExpectedRootType, baseAnnotation.Segment.StartPath, m.Type);
			}
			return expression2;
		}

		/// <summary>Rewrites NewExpression for DataServiceCollection to a constructor proxy method call.
		/// The proxy is required for partially trusted appdomains. Paging information is preserved in the materializer.</summary>
		/// <param name="nex">NewExpression to create a collection</param>
		/// <returns>The rewritten expression.</returns>
		// Token: 0x0600047B RID: 1147 RVA: 0x00012ECC File Offset: 0x000110CC
		private Expression RebindNewExpressionForDataServiceCollectionOfT(NewExpression nex)
		{
			NewExpression newExpression = this.VisitNew(nex);
			Expression expression = null;
			ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation = null;
			if (newExpression != null)
			{
				ConstructorInfo constructorInfo = nex.Type.GetInstanceConstructors(false).First<ConstructorInfo>((ConstructorInfo c) => c.GetParameters().Length == 7 && c.GetParameters()[0].ParameterType == typeof(object));
				Type type = typeof(IEnumerable<>).MakeGenericType(new Type[] { nex.Type.GetGenericArguments()[0] });
				if (newExpression.Arguments.Count == 1 && newExpression.Constructor == nex.Type.GetInstanceConstructor(true, new Type[] { type }) && this.annotations.TryGetValue(newExpression.Arguments[0], out expressionAnnotation))
				{
					expression = ProjectionPlanCompiler.RebindConstructor(constructorInfo, new Expression[]
					{
						this.materializerExpression,
						Expression.Constant(null, typeof(DataServiceContext)),
						newExpression.Arguments[0],
						Expression.Constant(TrackingMode.AutoChangeTracking, typeof(TrackingMode)),
						Expression.Constant(null, typeof(string)),
						Expression.Constant(null, typeof(Func<EntityChangedParams, bool>)),
						Expression.Constant(null, typeof(Func<EntityCollectionChangedParams, bool>))
					});
				}
				else if (newExpression.Arguments.Count == 2 && this.annotations.TryGetValue(newExpression.Arguments[0], out expressionAnnotation))
				{
					expression = ProjectionPlanCompiler.RebindConstructor(constructorInfo, new Expression[]
					{
						this.materializerExpression,
						Expression.Constant(null, typeof(DataServiceContext)),
						newExpression.Arguments[0],
						newExpression.Arguments[1],
						Expression.Constant(null, typeof(string)),
						Expression.Constant(null, typeof(Func<EntityChangedParams, bool>)),
						Expression.Constant(null, typeof(Func<EntityCollectionChangedParams, bool>))
					});
				}
				else if (newExpression.Arguments.Count == 5 && this.annotations.TryGetValue(newExpression.Arguments[0], out expressionAnnotation))
				{
					expression = ProjectionPlanCompiler.RebindConstructor(constructorInfo, new Expression[]
					{
						this.materializerExpression,
						Expression.Constant(null, typeof(DataServiceContext)),
						newExpression.Arguments[0],
						newExpression.Arguments[1],
						newExpression.Arguments[2],
						newExpression.Arguments[3],
						newExpression.Arguments[4]
					});
				}
				else if (newExpression.Arguments.Count == 6 && typeof(DataServiceContext).IsAssignableFrom(newExpression.Arguments[0].Type) && this.annotations.TryGetValue(newExpression.Arguments[1], out expressionAnnotation))
				{
					expression = ProjectionPlanCompiler.RebindConstructor(constructorInfo, new Expression[]
					{
						this.materializerExpression,
						newExpression.Arguments[0],
						newExpression.Arguments[1],
						newExpression.Arguments[2],
						newExpression.Arguments[3],
						newExpression.Arguments[4],
						newExpression.Arguments[5]
					});
				}
			}
			if (expressionAnnotation != null)
			{
				this.annotations.Add(newExpression, expressionAnnotation);
			}
			return expression;
		}

		/// <summary>Rewrites a call to Select() by adding to the current paths to project out.</summary>
		/// <param name="call">Call expression.</param>
		/// <returns>Expression with annotated path to include in member binding.</returns>
		// Token: 0x0600047C RID: 1148 RVA: 0x0001328C File Offset: 0x0001148C
		private Expression RebindMethodCallForMemberSelect(MethodCallExpression call)
		{
			Expression expression = null;
			Expression expression2 = this.Visit(call.Arguments[0]);
			ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation;
			this.annotations.TryGetValue(expression2, out expressionAnnotation);
			if (expressionAnnotation != null)
			{
				LambdaExpression lambdaExpression = call.Arguments[1] as LambdaExpression;
				ParameterExpression parameterExpression = lambdaExpression.Parameters.Last<ParameterExpression>();
				Expression expression3 = this.Visit(call.Arguments[1]);
				if (ClientTypeUtil.TypeOrElementTypeIsEntity(parameterExpression.Type))
				{
					Type type = call.Method.ReturnType.GetGenericArguments()[0];
					expression = ProjectionPlanCompiler.CallMaterializer("ProjectionSelect", new Expression[]
					{
						this.materializerExpression,
						this.pathBuilder.ParameterEntryInScope,
						this.pathBuilder.ExpectedParamTypeInScope,
						Expression.Constant(type, typeof(Type)),
						Expression.Constant(expressionAnnotation.Segment.StartPath, typeof(object)),
						expression3
					});
					this.annotations.Add(expression, expressionAnnotation);
					expression = ProjectionPlanCompiler.CallMaterializerWithType("EnumerateAsElementType", new Type[] { type }, new Expression[] { expression });
					this.annotations.Add(expression, expressionAnnotation);
				}
				else
				{
					expression = Expression.Call(call.Method, expression2, expression3);
					this.annotations.Add(expression, expressionAnnotation);
				}
			}
			if (expression == null)
			{
				expression = base.VisitMethodCall(call);
			}
			return expression;
		}

		/// <summary>Rewrites a call to ToList in the specified method.</summary>
		/// <param name="call">Call expression.</param>
		/// <returns>Expression with annotated path to include in member binding.</returns>
		/// <remarks>
		/// All that is necessary here is to rewrite the call to Select() and indicate
		/// that the target type is a given List&lt;T&gt;.
		///
		/// TODO: we're not bubbling this all the way to the GetOrCreateCollection method - does it matter?
		/// </remarks>
		// Token: 0x0600047D RID: 1149 RVA: 0x00013400 File Offset: 0x00011600
		private Expression RebindMethodCallForMemberToList(MethodCallExpression call)
		{
			Expression expression = this.Visit(call.Arguments[0]);
			ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation;
			if (this.annotations.TryGetValue(expression, out expressionAnnotation))
			{
				expression = this.TypedEnumerableToList(expression, call.Type);
				this.annotations.Add(expression, expressionAnnotation);
			}
			return expression;
		}

		/// <summary>Rewrites a method call used in a sequence method (possibly over entity types).</summary>
		/// <param name="call">Call expression.</param>
		/// <returns>Expression that can be called directly to yield the expected value.</returns>
		// Token: 0x0600047E RID: 1150 RVA: 0x0001344C File Offset: 0x0001164C
		private Expression RebindMethodCallForNewSequence(MethodCallExpression call)
		{
			Expression expression = null;
			if (call.Method.Name == "Select")
			{
				Expression expression2 = this.Visit(call.Arguments[0]);
				ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation;
				this.annotations.TryGetValue(expression2, out expressionAnnotation);
				if (expressionAnnotation != null)
				{
					LambdaExpression lambdaExpression = call.Arguments[1] as LambdaExpression;
					ParameterExpression parameterExpression = lambdaExpression.Parameters.Last<ParameterExpression>();
					Expression expression3 = this.Visit(call.Arguments[1]);
					if (ClientTypeUtil.TypeOrElementTypeIsEntity(parameterExpression.Type))
					{
						Type type = call.Method.ReturnType.GetGenericArguments()[0];
						expression = ProjectionPlanCompiler.CallMaterializer("ProjectionSelect", new Expression[]
						{
							this.materializerExpression,
							this.pathBuilder.ParameterEntryInScope,
							this.pathBuilder.ExpectedParamTypeInScope,
							Expression.Constant(type, typeof(Type)),
							Expression.Constant(expressionAnnotation.Segment.StartPath, typeof(object)),
							expression3
						});
						this.annotations.Add(expression, expressionAnnotation);
						expression = ProjectionPlanCompiler.CallMaterializerWithType("EnumerateAsElementType", new Type[] { type }, new Expression[] { expression });
						this.annotations.Add(expression, expressionAnnotation);
					}
					else
					{
						expression = Expression.Call(call.Method, expression2, expression3);
						this.annotations.Add(expression, expressionAnnotation);
					}
				}
			}
			else
			{
				Expression expression4 = this.Visit(call.Arguments[0]);
				ProjectionPlanCompiler.ExpressionAnnotation expressionAnnotation2;
				if (this.annotations.TryGetValue(expression4, out expressionAnnotation2))
				{
					expression = this.TypedEnumerableToList(expression4, call.Type);
					this.annotations.Add(expression, expressionAnnotation2);
				}
			}
			if (expression == null)
			{
				expression = base.VisitMethodCall(call);
			}
			return expression;
		}

		/// <summary>Returns a method call that returns a list from a typed enumerable.</summary>
		/// <param name="source">Expression to convert.</param>
		/// <param name="targetType">Target type to return.</param>
		/// <returns>The new expression.</returns>
		// Token: 0x0600047F RID: 1151 RVA: 0x00013620 File Offset: 0x00011820
		private Expression TypedEnumerableToList(Expression source, Type targetType)
		{
			Type type = source.Type.GetGenericArguments()[0];
			Type type2 = targetType.GetGenericArguments()[0];
			return ProjectionPlanCompiler.CallMaterializerWithType("ListAsElementType", new Type[] { type, type2 }, new Expression[] { this.materializerExpression, source });
		}

		/// <summary>Creates dynamic methods that wrap calls to internal methods.</summary>
		// Token: 0x040002DA RID: 730
		private static readonly DynamicProxyMethodGenerator dynamicProxyMethodGenerator = new DynamicProxyMethodGenerator();

		/// <summary>Annotations being tracked on this tree.</summary>
		// Token: 0x040002DB RID: 731
		private readonly Dictionary<Expression, ProjectionPlanCompiler.ExpressionAnnotation> annotations;

		/// <summary>Expression that refers to the materializer.</summary>
		// Token: 0x040002DC RID: 732
		private readonly ParameterExpression materializerExpression;

		/// <summary>Tracks rewrite-to-source rewrites introduced by expression normalizer.</summary>
		// Token: 0x040002DD RID: 733
		private readonly Dictionary<Expression, Expression> normalizerRewrites;

		/// <summary>Number to suffix to identifiers to help with debugging.</summary>
		// Token: 0x040002DE RID: 734
		private int identifierId;

		/// <summary>Path builder used to help with tracking state while compiling.</summary>
		// Token: 0x040002DF RID: 735
		private ProjectionPathBuilder pathBuilder;

		/// <summary>Whether the top level projection has been found.</summary>
		// Token: 0x040002E0 RID: 736
		private bool topLevelProjectionFound;

		/// <summary>Auto nulls check in expand paths.</summary>
		// Token: 0x040002E1 RID: 737
		private bool autoNullPropagation;

		/// <summary>Annotates an expression, typically from the target tree.</summary>
		// Token: 0x02000083 RID: 131
		internal class ExpressionAnnotation
		{
			/// <summary>Segment that marks the path found to an expression.</summary>
			// Token: 0x1700011F RID: 287
			// (get) Token: 0x06000485 RID: 1157 RVA: 0x00013685 File Offset: 0x00011885
			// (set) Token: 0x06000486 RID: 1158 RVA: 0x0001368D File Offset: 0x0001188D
			internal ProjectionPathSegment Segment { get; set; }
		}
	}
}
