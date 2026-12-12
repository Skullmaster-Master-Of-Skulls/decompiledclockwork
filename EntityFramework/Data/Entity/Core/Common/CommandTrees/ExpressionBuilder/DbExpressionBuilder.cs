using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder.Internal;
using System.Data.Entity.Core.Common.CommandTrees.Internal;
using System.Data.Entity.Core.Common.Utils;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Core.Metadata.Edm.Provider;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder
{
	/// <summary>
	/// Provides an API to construct <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />s and allows that API to be accessed as extension methods on the expression type itself.
	/// </summary>
	// Token: 0x0200011C RID: 284
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Db")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	public static class DbExpressionBuilder
	{
		/// <summary>Returns the specified arguments as a key/value pair object.</summary>
		/// <returns>A key/value pair object.</returns>
		/// <param name="value">The value in the key/value pair.</param>
		/// <param name="alias">The key in the key/value pair.</param>
		// Token: 0x06000779 RID: 1913 RVA: 0x00028498 File Offset: 0x00026698
		public static KeyValuePair<string, DbExpression> As(this DbExpression value, string alias)
		{
			return new KeyValuePair<string, DbExpression>(alias, value);
		}

		/// <summary>Returns the specified arguments as a key/value pair object.</summary>
		/// <returns>A key/value pair object.</returns>
		/// <param name="value">The value in the key/value pair.</param>
		/// <param name="alias">The key in the key/value pair.</param>
		// Token: 0x0600077A RID: 1914 RVA: 0x000284A1 File Offset: 0x000266A1
		public static KeyValuePair<string, DbAggregate> As(this DbAggregate value, string alias)
		{
			return new KeyValuePair<string, DbAggregate>(alias, value);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that uses a generated variable name to bind the given expression.
		/// </summary>
		/// <returns>A new expression binding with the specified expression and a generated variable name.</returns>
		/// <param name="input">The expression to bind.</param>
		/// <exception cref="T:System.ArgumentNullException">input is null.</exception>
		/// <exception cref="T:System.ArgumentException">input does not have a collection result.</exception>
		// Token: 0x0600077B RID: 1915 RVA: 0x000284AA File Offset: 0x000266AA
		public static DbExpressionBinding Bind(this DbExpression input)
		{
			Check.NotNull<DbExpression>(input, "input");
			return input.BindAs(DbExpressionBuilder._bindingAliases.Next());
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that uses the specified variable name to bind the given expression
		/// </summary>
		/// <returns>A new expression binding with the specified expression and variable name.</returns>
		/// <param name="input">The expression to bind.</param>
		/// <param name="varName">The variable name that should be used for the binding.</param>
		/// <exception cref="T:System.ArgumentNullException">input or varName is null.</exception>
		/// <exception cref="T:System.ArgumentException">input does not have a collection result.</exception>
		// Token: 0x0600077C RID: 1916 RVA: 0x000284C8 File Offset: 0x000266C8
		public static DbExpressionBinding BindAs(this DbExpression input, string varName)
		{
			Check.NotNull<DbExpression>(input, "input");
			Check.NotNull<string>(varName, "varName");
			Check.NotEmpty(varName, "varName");
			TypeUsage typeUsage = null;
			if (!TypeHelpers.TryGetCollectionElementType(input.ResultType, out typeUsage))
			{
				throw new ArgumentException(Strings.Cqt_Binding_CollectionRequired, "input");
			}
			DbVariableReferenceExpression dbVariableReferenceExpression = new DbVariableReferenceExpression(typeUsage, varName);
			return new DbExpressionBinding(input, dbVariableReferenceExpression);
		}

		/// <summary>Creates a new group expression binding that uses generated variable and group variable names to bind the given expression.</summary>
		/// <returns>A new group expression binding with the specified expression and a generated variable name and group variable name.</returns>
		/// <param name="input">The expression to bind.</param>
		/// <exception cref="T:System.ArgumentNullException">input is null.</exception>
		/// <exception cref="T:System.ArgumentException">input does not have a collection result type.</exception>
		// Token: 0x0600077D RID: 1917 RVA: 0x0002852C File Offset: 0x0002672C
		public static DbGroupExpressionBinding GroupBind(this DbExpression input)
		{
			Check.NotNull<DbExpression>(input, "input");
			string text = DbExpressionBuilder._bindingAliases.Next();
			return input.GroupBindAs(text, string.Format(CultureInfo.InvariantCulture, "Group{0}", new object[] { text }));
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupExpressionBinding" /> that uses the specified variable name and group variable names to bind the given expression.
		/// </summary>
		/// <returns>A new group expression binding with the specified expression, variable name and group variable name.</returns>
		/// <param name="input">The expression to bind.</param>
		/// <param name="varName">The variable name that should be used for the binding.</param>
		/// <param name="groupVarName">The variable name that should be used to refer to the group when the new group expression binding is used in a group-by expression.</param>
		/// <exception cref="T:System.ArgumentNullException">input, varName or groupVarName is null.</exception>
		/// <exception cref="T:System.ArgumentException">input does not have a collection result type.</exception>
		// Token: 0x0600077E RID: 1918 RVA: 0x00028574 File Offset: 0x00026774
		public static DbGroupExpressionBinding GroupBindAs(this DbExpression input, string varName, string groupVarName)
		{
			Check.NotNull<DbExpression>(input, "input");
			Check.NotNull<string>(varName, "varName");
			Check.NotEmpty(varName, "varName");
			Check.NotNull<string>(groupVarName, "groupVarName");
			Check.NotEmpty(groupVarName, "groupVarName");
			TypeUsage typeUsage = null;
			if (!TypeHelpers.TryGetCollectionElementType(input.ResultType, out typeUsage))
			{
				throw new ArgumentException(Strings.Cqt_GroupBinding_CollectionRequired, "input");
			}
			DbVariableReferenceExpression dbVariableReferenceExpression = new DbVariableReferenceExpression(typeUsage, varName);
			DbVariableReferenceExpression dbVariableReferenceExpression2 = new DbVariableReferenceExpression(typeUsage, groupVarName);
			return new DbGroupExpressionBinding(input, dbVariableReferenceExpression, dbVariableReferenceExpression2);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionAggregate" />.
		/// </summary>
		/// <returns>A new function aggregate with a reference to the given function and argument. The function aggregate's Distinct property will have the value false.</returns>
		/// <param name="function">The function that defines the aggregate operation.</param>
		/// <param name="argument">The argument over which the aggregate function should be calculated.</param>
		/// <exception cref="T:System.ArgumentNullException">function or argument null.</exception>
		/// <exception cref="T:System.ArgumentException">function is not an aggregate function or has more than one argument, or the result type of argument is not equal or promotable to the parameter type of function.</exception>
		// Token: 0x0600077F RID: 1919 RVA: 0x000285F6 File Offset: 0x000267F6
		public static DbFunctionAggregate Aggregate(this EdmFunction function, DbExpression argument)
		{
			Check.NotNull<EdmFunction>(function, "function");
			Check.NotNull<DbExpression>(argument, "argument");
			return DbExpressionBuilder.CreateFunctionAggregate(function, argument, false);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionAggregate" /> that is applied in a distinct fashion.
		/// </summary>
		/// <returns>A new function aggregate with a reference to the given function and argument. The function aggregate's Distinct property will have the value true.</returns>
		/// <param name="function">The function that defines the aggregate operation.</param>
		/// <param name="argument">The argument over which the aggregate function should be calculated.</param>
		/// <exception cref="T:System.ArgumentNullException">function or argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">function is not an aggregate function or has more than one argument, or the result type of argument is not equal or promotable to the parameter type of function.</exception>
		// Token: 0x06000780 RID: 1920 RVA: 0x00028618 File Offset: 0x00026818
		public static DbFunctionAggregate AggregateDistinct(this EdmFunction function, DbExpression argument)
		{
			Check.NotNull<EdmFunction>(function, "function");
			Check.NotNull<DbExpression>(argument, "argument");
			return DbExpressionBuilder.CreateFunctionAggregate(function, argument, true);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0002863C File Offset: 0x0002683C
		private static DbFunctionAggregate CreateFunctionAggregate(EdmFunction function, DbExpression argument, bool isDistinct)
		{
			DbExpressionList dbExpressionList = ArgumentValidation.ValidateFunctionAggregate(function, new DbExpression[] { argument });
			TypeUsage typeUsage = function.ReturnParameter.TypeUsage;
			return new DbFunctionAggregate(typeUsage, dbExpressionList, function, isDistinct);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupAggregate" /> over the specified argument
		/// </summary>
		/// <param name="argument"> The argument over which to perform the nest operation </param>
		/// <returns> A new group aggregate representing the elements of the group referenced by the given argument. </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="argument" />
		/// is null
		/// </exception>
		// Token: 0x06000782 RID: 1922 RVA: 0x00028674 File Offset: 0x00026874
		public static DbGroupAggregate GroupAggregate(DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			DbExpressionList dbExpressionList = new DbExpressionList(new DbExpression[] { argument });
			TypeUsage typeUsage = TypeHelpers.CreateCollectionTypeUsage(argument.ResultType);
			return new DbGroupAggregate(typeUsage, dbExpressionList);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambda" /> with the specified inline Lambda function implementation and formal parameters.
		/// </summary>
		/// <returns>A new expression that describes an inline Lambda function with the specified body and formal parameters.</returns>
		/// <param name="body">An expression that defines the logic of the Lambda function.</param>
		/// <param name="variables">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" /> collection that represents the formal parameters to the Lambda function. These variables are valid for use in the body expression.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">variables is null or contains null, or body is null.</exception>
		/// <exception cref="T:System.ArgumentException">variables contains more than one element with the same variable name.</exception>
		// Token: 0x06000783 RID: 1923 RVA: 0x000286B2 File Offset: 0x000268B2
		public static DbLambda Lambda(DbExpression body, IEnumerable<DbVariableReferenceExpression> variables)
		{
			Check.NotNull<DbExpression>(body, "body");
			Check.NotNull<IEnumerable<DbVariableReferenceExpression>>(variables, "variables");
			return DbExpressionBuilder.CreateLambda(body, variables);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambda" /> with the specified inline Lambda function implementation and formal parameters.
		/// </summary>
		/// <returns>A new expression that describes an inline Lambda function with the specified body and formal parameters.</returns>
		/// <param name="body">An expression that defines the logic of the Lambda function.</param>
		/// <param name="variables">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" /> collection that represents the formal parameters to the Lambda function. These variables are valid for use in the body expression.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">variables is null or contains null, or body is null.</exception>
		/// <exception cref="T:System.ArgumentException">variables contains more than one element with the same variable name.</exception>
		// Token: 0x06000784 RID: 1924 RVA: 0x000286D3 File Offset: 0x000268D3
		public static DbLambda Lambda(DbExpression body, params DbVariableReferenceExpression[] variables)
		{
			Check.NotNull<DbExpression>(body, "body");
			Check.NotNull<DbVariableReferenceExpression[]>(variables, "variables");
			return DbExpressionBuilder.CreateLambda(body, variables);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x000286F4 File Offset: 0x000268F4
		private static DbLambda CreateLambda(DbExpression body, IEnumerable<DbVariableReferenceExpression> variables)
		{
			ReadOnlyCollection<DbVariableReferenceExpression> readOnlyCollection = ArgumentValidation.ValidateLambda(variables);
			return new DbLambda(readOnlyCollection, body);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortClause" /> with an ascending sort order and default collation.
		/// </summary>
		/// <returns>A new sort clause with the given sort key and ascending sort order.</returns>
		/// <param name="key">The expression that defines the sort key.</param>
		/// <exception cref="T:System.ArgumentNullException">key is null.</exception>
		/// <exception cref="T:System.ArgumentException">key does not have an order-comparable result type.</exception>
		// Token: 0x06000786 RID: 1926 RVA: 0x0002870F File Offset: 0x0002690F
		public static DbSortClause ToSortClause(this DbExpression key)
		{
			Check.NotNull<DbExpression>(key, "key");
			ArgumentValidation.ValidateSortClause(key);
			return new DbSortClause(key, true, string.Empty);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortClause" /> with a descending sort order and default collation.
		/// </summary>
		/// <returns>A new sort clause with the given sort key and descending sort order.</returns>
		/// <param name="key">The expression that defines the sort key.</param>
		/// <exception cref="T:System.ArgumentNullException">key is null.</exception>
		/// <exception cref="T:System.ArgumentException">key does not have an order-comparable result type.</exception>
		// Token: 0x06000787 RID: 1927 RVA: 0x0002872F File Offset: 0x0002692F
		public static DbSortClause ToSortClauseDescending(this DbExpression key)
		{
			Check.NotNull<DbExpression>(key, "key");
			ArgumentValidation.ValidateSortClause(key);
			return new DbSortClause(key, false, string.Empty);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortClause" /> with an ascending sort order and the specified collation.
		/// </summary>
		/// <returns>A new sort clause with the given sort key and collation, and ascending sort order.</returns>
		/// <param name="key">The expression that defines the sort key.</param>
		/// <param name="collation">The collation to sort under.</param>
		/// <exception cref="T:System.ArgumentNullException">key is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">collation is empty or contains only space characters.</exception>
		/// <exception cref="T:System.ArgumentException">key does not have an order-comparable result type.</exception>
		// Token: 0x06000788 RID: 1928 RVA: 0x0002874F File Offset: 0x0002694F
		public static DbSortClause ToSortClause(this DbExpression key, string collation)
		{
			Check.NotNull<DbExpression>(key, "key");
			Check.NotNull<string>(collation, "collation");
			ArgumentValidation.ValidateSortClause(key, collation);
			return new DbSortClause(key, true, collation);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortClause" /> with a descending sort order and the specified collation.
		/// </summary>
		/// <returns>A new sort clause with the given sort key and collation, and descending sort order.</returns>
		/// <param name="key">The expression that defines the sort key.</param>
		/// <param name="collation">The collation to sort under.</param>
		/// <exception cref="T:System.ArgumentNullException">key is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">collation is empty or contains only space characters.</exception>
		/// <exception cref="T:System.ArgumentException">key does not have an order-comparable result type.</exception>
		// Token: 0x06000789 RID: 1929 RVA: 0x00028778 File Offset: 0x00026978
		public static DbSortClause ToSortClauseDescending(this DbExpression key, string collation)
		{
			Check.NotNull<DbExpression>(key, "key");
			Check.NotNull<string>(collation, "collation");
			ArgumentValidation.ValidateSortClause(key, collation);
			return new DbSortClause(key, false, collation);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbQuantifierExpression" /> that determines whether the given predicate holds for all elements of the input set.
		/// </summary>
		/// <returns>A new DbQuantifierExpression that represents the All operation.</returns>
		/// <param name="input">An expression binding that specifies the input set.</param>
		/// <param name="predicate">An expression representing a predicate to evaluate for each member of the input set.</param>
		/// <exception cref="T:System.ArgumentNullException">input or predicate is null.</exception>
		/// <exception cref="T:System.ArgumentException">predicate  does not have a Boolean result type.</exception>
		// Token: 0x0600078A RID: 1930 RVA: 0x000287A4 File Offset: 0x000269A4
		public static DbQuantifierExpression All(this DbExpressionBinding input, DbExpression predicate)
		{
			Check.NotNull<DbExpression>(predicate, "predicate");
			Check.NotNull<DbExpressionBinding>(input, "input");
			TypeUsage typeUsage = ArgumentValidation.ValidateQuantifier(predicate);
			return new DbQuantifierExpression(DbExpressionKind.All, typeUsage, input, predicate);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbQuantifierExpression" /> that determines whether the given predicate holds for any element of the input set.
		/// </summary>
		/// <returns>A new DbQuantifierExpression that represents the Any operation.</returns>
		/// <param name="input">An expression binding that specifies the input set.</param>
		/// <param name="predicate">An expression representing a predicate to evaluate for each member of the input set.</param>
		/// <exception cref="T:System.ArgumentNullException">input or predicate is null.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by predicate does not have a Boolean result type.</exception>
		// Token: 0x0600078B RID: 1931 RVA: 0x000287DC File Offset: 0x000269DC
		public static DbQuantifierExpression Any(this DbExpressionBinding input, DbExpression predicate)
		{
			Check.NotNull<DbExpression>(predicate, "predicate");
			Check.NotNull<DbExpressionBinding>(input, "input");
			TypeUsage typeUsage = ArgumentValidation.ValidateQuantifier(predicate);
			return new DbQuantifierExpression(DbExpressionKind.Any, typeUsage, input, predicate);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" /> that evaluates the given apply expression once for each element of a given input set, producing a collection of rows with corresponding input and apply columns. Rows for which apply evaluates to an empty set are not included.
		/// </summary>
		/// <returns>
		/// An new DbApplyExpression with the specified input and apply bindings and an
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// of CrossApply.
		/// </returns>
		/// <param name="input">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the input set.
		/// </param>
		/// <param name="apply">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies logic to evaluate once for each member of the input set.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">input or apply is null.</exception>
		// Token: 0x0600078C RID: 1932 RVA: 0x00028814 File Offset: 0x00026A14
		public static DbApplyExpression CrossApply(this DbExpressionBinding input, DbExpressionBinding apply)
		{
			Check.NotNull<DbExpressionBinding>(input, "input");
			Check.NotNull<DbExpressionBinding>(apply, "apply");
			DbExpressionBuilder.ValidateApply(input, apply);
			TypeUsage typeUsage = DbExpressionBuilder.CreateApplyResultType(input, apply);
			return new DbApplyExpression(DbExpressionKind.CrossApply, typeUsage, input, apply);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" /> that evaluates the given apply expression once for each element of a given input set, producing a collection of rows with corresponding input and apply columns. Rows for which apply evaluates to an empty set have an apply column value of null.
		/// </summary>
		/// <returns>
		/// An new DbApplyExpression with the specified input and apply bindings and an
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// of OuterApply.
		/// </returns>
		/// <param name="input">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the input set.
		/// </param>
		/// <param name="apply">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies logic to evaluate once for each member of the input set.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">input or apply is null.</exception>
		// Token: 0x0600078D RID: 1933 RVA: 0x00028854 File Offset: 0x00026A54
		public static DbApplyExpression OuterApply(this DbExpressionBinding input, DbExpressionBinding apply)
		{
			Check.NotNull<DbExpressionBinding>(input, "input");
			Check.NotNull<DbExpressionBinding>(apply, "apply");
			DbExpressionBuilder.ValidateApply(input, apply);
			TypeUsage typeUsage = DbExpressionBuilder.CreateApplyResultType(input, apply);
			return new DbApplyExpression(DbExpressionKind.OuterApply, typeUsage, input, apply);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00028892 File Offset: 0x00026A92
		private static void ValidateApply(DbExpressionBinding input, DbExpressionBinding apply)
		{
			if (input.VariableName.Equals(apply.VariableName, StringComparison.Ordinal))
			{
				throw new ArgumentException(Strings.Cqt_Apply_DuplicateVariableNames);
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x000288B4 File Offset: 0x00026AB4
		private static TypeUsage CreateApplyResultType(DbExpressionBinding input, DbExpressionBinding apply)
		{
			return ArgumentValidation.CreateCollectionOfRowResultType(new List<KeyValuePair<string, TypeUsage>>
			{
				new KeyValuePair<string, TypeUsage>(input.VariableName, input.VariableType),
				new KeyValuePair<string, TypeUsage>(apply.VariableName, apply.VariableType)
			});
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCrossJoinExpression" /> that unconditionally joins the sets specified by the list of input expression bindings.
		/// </summary>
		/// <returns>
		/// A new DbCrossJoinExpression, with an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" /> of CrossJoin, that represents the unconditional join of the input sets.
		/// </returns>
		/// <param name="inputs">A list of expression bindings that specifies the input sets.</param>
		/// <exception cref="T:System.ArgumentNullException">inputs is null or contains null element.</exception>
		/// <exception cref="T:System.ArgumentException">inputs contains fewer than 2 expression bindings.</exception>
		// Token: 0x06000790 RID: 1936 RVA: 0x000288FC File Offset: 0x00026AFC
		public static DbCrossJoinExpression CrossJoin(IEnumerable<DbExpressionBinding> inputs)
		{
			Check.NotNull<IEnumerable<DbExpressionBinding>>(inputs, "inputs");
			TypeUsage typeUsage;
			ReadOnlyCollection<DbExpressionBinding> readOnlyCollection = ArgumentValidation.ValidateCrossJoin(inputs, out typeUsage);
			return new DbCrossJoinExpression(typeUsage, readOnlyCollection);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" /> that joins the sets specified by the left and right expression bindings, on the specified join condition, using InnerJoin as the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// .
		/// </summary>
		/// <returns>
		/// A new DbJoinExpression, with an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" /> of InnerJoin, that represents the inner join operation applied to the left and right     input sets under the given join condition.
		/// </returns>
		/// <param name="left">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the left set argument.
		/// </param>
		/// <param name="right">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the right set argument.
		/// </param>
		/// <param name="joinCondition">An expression that specifies the condition on which to join.</param>
		/// <exception cref="T:System.ArgumentNullException">left, right or joinCondition is null.</exception>
		/// <exception cref="T:System.ArgumentException">joinCondition does not have a Boolean result type.</exception>
		// Token: 0x06000791 RID: 1937 RVA: 0x00028928 File Offset: 0x00026B28
		public static DbJoinExpression InnerJoin(this DbExpressionBinding left, DbExpressionBinding right, DbExpression joinCondition)
		{
			Check.NotNull<DbExpressionBinding>(left, "left");
			Check.NotNull<DbExpressionBinding>(right, "right");
			Check.NotNull<DbExpression>(joinCondition, "joinCondition");
			TypeUsage typeUsage = ArgumentValidation.ValidateJoin(left, right, joinCondition);
			return new DbJoinExpression(DbExpressionKind.InnerJoin, typeUsage, left, right, joinCondition);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" /> that joins the sets specified by the left and right expression bindings, on the specified join condition, using LeftOuterJoin as the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// .
		/// </summary>
		/// <returns>
		/// A new DbJoinExpression, with an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" /> of LeftOuterJoin, that represents the left outer join operation applied to the left and right     input sets under the given join condition.
		/// </returns>
		/// <param name="left">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the left set argument.
		/// </param>
		/// <param name="right">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the right set argument.
		/// </param>
		/// <param name="joinCondition">An expression that specifies the condition on which to join.</param>
		/// <exception cref="T:System.ArgumentNullException">left, right or joinCondition is null.</exception>
		/// <exception cref="T:System.ArgumentException">joinCondition does not have a Boolean result type.</exception>
		// Token: 0x06000792 RID: 1938 RVA: 0x00028970 File Offset: 0x00026B70
		public static DbJoinExpression LeftOuterJoin(this DbExpressionBinding left, DbExpressionBinding right, DbExpression joinCondition)
		{
			Check.NotNull<DbExpressionBinding>(left, "left");
			Check.NotNull<DbExpressionBinding>(right, "right");
			Check.NotNull<DbExpression>(joinCondition, "joinCondition");
			TypeUsage typeUsage = ArgumentValidation.ValidateJoin(left, right, joinCondition);
			return new DbJoinExpression(DbExpressionKind.LeftOuterJoin, typeUsage, left, right, joinCondition);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" /> that joins the sets specified by the left and right expression bindings, on the specified join condition, using FullOuterJoin as the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// .
		/// </summary>
		/// <returns>
		/// A new DbJoinExpression, with an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" /> of FullOuterJoin, that represents the full outer join operation applied to the left and right     input sets under the given join condition.
		/// </returns>
		/// <param name="left">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the left set argument.
		/// </param>
		/// <param name="right">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionBinding" /> that specifies the right set argument.
		/// </param>
		/// <param name="joinCondition">An expression that specifies the condition on which to join.</param>
		/// <exception cref="T:System.ArgumentNullException">left, right or joinCondition is null.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by joinCondition does not have a Boolean result type.</exception>
		// Token: 0x06000793 RID: 1939 RVA: 0x000289B8 File Offset: 0x00026BB8
		public static DbJoinExpression FullOuterJoin(this DbExpressionBinding left, DbExpressionBinding right, DbExpression joinCondition)
		{
			Check.NotNull<DbExpressionBinding>(left, "left");
			Check.NotNull<DbExpressionBinding>(right, "right");
			Check.NotNull<DbExpression>(joinCondition, "joinCondition");
			TypeUsage typeUsage = ArgumentValidation.ValidateJoin(left, right, joinCondition);
			return new DbJoinExpression(DbExpressionKind.FullOuterJoin, typeUsage, left, right, joinCondition);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFilterExpression" /> that filters the elements in the given input set using the specified predicate.
		/// </summary>
		/// <returns>A new DbFilterExpression that produces the filtered set.</returns>
		/// <param name="input">An expression binding that specifies the input set.</param>
		/// <param name="predicate">An expression representing a predicate to evaluate for each member of the input set.</param>
		/// <exception cref="T:System.ArgumentNullException">input or predicate is null.</exception>
		/// <exception cref="T:System.ArgumentException">predicate does not have a Boolean result type.</exception>
		// Token: 0x06000794 RID: 1940 RVA: 0x00028A00 File Offset: 0x00026C00
		public static DbFilterExpression Filter(this DbExpressionBinding input, DbExpression predicate)
		{
			Check.NotNull<DbExpressionBinding>(input, "input");
			Check.NotNull<DbExpression>(predicate, "predicate");
			TypeUsage typeUsage = ArgumentValidation.ValidateFilter(input, predicate);
			return new DbFilterExpression(typeUsage, input, predicate);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupByExpression" /> that groups the elements of the input set according to the specified group keys and applies the given aggregates.
		/// </summary>
		/// <returns>A new DbGroupByExpression with the specified input set, grouping keys and aggregates.</returns>
		/// <param name="input">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbGroupExpressionBinding" /> that specifies the input set.
		/// </param>
		/// <param name="keys">A list of string-expression pairs that define the grouping columns.</param>
		/// <param name="aggregates">A list of expressions that specify aggregates to apply.</param>
		/// <exception cref="T:System.ArgumentNullException">input, keys or aggregates is null, keys contains a null column key or expression, or aggregates contains a null aggregate column name or aggregate.</exception>
		/// <exception cref="T:System.ArgumentException">Both keys and aggregates are empty, or an invalid or duplicate column name was specified.</exception>
		// Token: 0x06000795 RID: 1941 RVA: 0x00028A38 File Offset: 0x00026C38
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public static DbGroupByExpression GroupBy(this DbGroupExpressionBinding input, IEnumerable<KeyValuePair<string, DbExpression>> keys, IEnumerable<KeyValuePair<string, DbAggregate>> aggregates)
		{
			Check.NotNull<DbGroupExpressionBinding>(input, "input");
			Check.NotNull<IEnumerable<KeyValuePair<string, DbExpression>>>(keys, "keys");
			Check.NotNull<IEnumerable<KeyValuePair<string, DbAggregate>>>(aggregates, "aggregates");
			DbExpressionList dbExpressionList;
			ReadOnlyCollection<DbAggregate> readOnlyCollection;
			TypeUsage typeUsage = ArgumentValidation.ValidateGroupBy(keys, aggregates, out dbExpressionList, out readOnlyCollection);
			return new DbGroupByExpression(typeUsage, input, dbExpressionList, readOnlyCollection);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" /> that projects the specified expression over the given input set.
		/// </summary>
		/// <returns>A new DbProjectExpression that represents the projection operation.</returns>
		/// <param name="input">An expression binding that specifies the input set.</param>
		/// <param name="projection">An expression to project over the set.</param>
		/// <exception cref="T:System.ArgumentNullException">input or projection is null.</exception>
		// Token: 0x06000796 RID: 1942 RVA: 0x00028A80 File Offset: 0x00026C80
		public static DbProjectExpression Project(this DbExpressionBinding input, DbExpression projection)
		{
			Check.NotNull<DbExpression>(projection, "projection");
			Check.NotNull<DbExpressionBinding>(input, "input");
			TypeUsage typeUsage = DbExpressionBuilder.CreateCollectionResultType(projection.ResultType);
			return new DbProjectExpression(typeUsage, input, projection);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSkipExpression" /> that sorts the given input set by the given sort specifications before skipping the specified number of elements.
		/// </summary>
		/// <returns>A new DbSkipExpression that represents the skip operation.</returns>
		/// <param name="input">An expression binding that specifies the input set.</param>
		/// <param name="sortOrder">A list of sort specifications that determine how the elements of the input set should be sorted.</param>
		/// <param name="count">An expression the specifies how many elements of the ordered set to skip.</param>
		/// <exception cref="T:System.ArgumentNullException">input, sortOrder or count is null, or sortOrder contains null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// sortOrder is empty, or count is not <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> or
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" />
		/// or has a result type that is not equal or promotable to a 64-bit integer type.
		/// </exception>
		// Token: 0x06000797 RID: 1943 RVA: 0x00028ABC File Offset: 0x00026CBC
		public static DbSkipExpression Skip(this DbExpressionBinding input, IEnumerable<DbSortClause> sortOrder, DbExpression count)
		{
			Check.NotNull<DbExpressionBinding>(input, "input");
			Check.NotNull<IEnumerable<DbSortClause>>(sortOrder, "sortOrder");
			Check.NotNull<DbExpression>(count, "count");
			ReadOnlyCollection<DbSortClause> readOnlyCollection = ArgumentValidation.ValidateSortArguments(sortOrder);
			if (!TypeSemantics.IsIntegerNumericType(count.ResultType))
			{
				throw new ArgumentException(Strings.Cqt_Skip_IntegerRequired, "count");
			}
			if (count.ExpressionKind != DbExpressionKind.Constant && count.ExpressionKind != DbExpressionKind.ParameterReference)
			{
				throw new ArgumentException(Strings.Cqt_Skip_ConstantOrParameterRefRequired, "count");
			}
			if (DbExpressionBuilder.IsConstantNegativeInteger(count))
			{
				throw new ArgumentException(Strings.Cqt_Skip_NonNegativeCountRequired, "count");
			}
			return new DbSkipExpression(input.Expression.ResultType, input, readOnlyCollection, count);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that sorts the given input set by the specified sort specifications.
		/// </summary>
		/// <returns>A new DbSortExpression that represents the sort operation.</returns>
		/// <param name="input">An expression binding that specifies the input set.</param>
		/// <param name="sortOrder">A list of sort specifications that determine how the elements of the input set should be sorted.</param>
		/// <exception cref="T:System.ArgumentNullException">input or sortOrder is null, or sortOrder contains null.</exception>
		/// <exception cref="T:System.ArgumentException">sortOrder is empty.</exception>
		// Token: 0x06000798 RID: 1944 RVA: 0x00028B60 File Offset: 0x00026D60
		public static DbSortExpression Sort(this DbExpressionBinding input, IEnumerable<DbSortClause> sortOrder)
		{
			Check.NotNull<DbExpressionBinding>(input, "input");
			ReadOnlyCollection<DbSortClause> readOnlyCollection = ArgumentValidation.ValidateSort(sortOrder);
			return new DbSortExpression(input.Expression.ResultType, input, readOnlyCollection);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNullExpression" />, which represents a typed null value.
		/// </summary>
		/// <returns>An instance of DbNullExpression.</returns>
		/// <param name="nullType">The type of the null value.</param>
		/// <exception cref="T:System.ArgumentNullException">nullType is null.</exception>
		// Token: 0x06000799 RID: 1945 RVA: 0x00028B92 File Offset: 0x00026D92
		public static DbNullExpression Null(this TypeUsage nullType)
		{
			Check.NotNull<TypeUsage>(nullType, "nullType");
			ArgumentValidation.CheckType(nullType, "nullType");
			return new DbNullExpression(nullType);
		}

		/// <summary>
		/// Gets a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> with the Boolean value true.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> with the Boolean value true.
		/// </returns>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00028BB1 File Offset: 0x00026DB1
		public static DbConstantExpression True
		{
			get
			{
				return DbExpressionBuilder._boolTrue;
			}
		}

		/// <summary>
		/// Gets a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> with the Boolean value false.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> with the Boolean value false.
		/// </returns>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00028BB8 File Offset: 0x00026DB8
		public static DbConstantExpression False
		{
			get
			{
				return DbExpressionBuilder._boolFalse;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> with the given constant value.
		/// </summary>
		/// <returns>A new DbConstantExpression with the given value.</returns>
		/// <param name="value">The constant value to represent.</param>
		/// <exception cref="T:System.ArgumentNullException">value is null.</exception>
		/// <exception cref="T:System.ArgumentException">value is not an instance of a valid constant type.</exception>
		// Token: 0x0600079C RID: 1948 RVA: 0x00028BC0 File Offset: 0x00026DC0
		public static DbConstantExpression Constant(object value)
		{
			Check.NotNull<object>(value, "value");
			TypeUsage typeUsage = ArgumentValidation.ValidateConstant(value);
			return new DbConstantExpression(typeUsage, value);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> of the specified primitive type with the given constant value.
		/// </summary>
		/// <returns>A new DbConstantExpression with the given value and a result type of constantType.</returns>
		/// <param name="constantType">The type of the constant value.</param>
		/// <param name="value">The constant value to represent.</param>
		/// <exception cref="T:System.ArgumentNullException">value or constantType is null.</exception>
		/// <exception cref="T:System.ArgumentException">value is not an instance of a valid constant type, constantType does not represent a primitive type, or value is of a different primitive type than that represented by constantType.</exception>
		// Token: 0x0600079D RID: 1949 RVA: 0x00028BE7 File Offset: 0x00026DE7
		public static DbConstantExpression Constant(this TypeUsage constantType, object value)
		{
			Check.NotNull<TypeUsage>(constantType, "constantType");
			Check.NotNull<object>(value, "value");
			ArgumentValidation.ValidateConstant(constantType, value);
			return new DbConstantExpression(constantType, value);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" /> that references a parameter with the specified name and type.
		/// </summary>
		/// <returns>A DbParameterReferenceExpression that represents a reference to a parameter with the specified name and type. The result type of the expression will be the same as type.</returns>
		/// <param name="type">The type of the referenced parameter.</param>
		/// <param name="name">The name of the referenced parameter.</param>
		// Token: 0x0600079E RID: 1950 RVA: 0x00028C0F File Offset: 0x00026E0F
		public static DbParameterReferenceExpression Parameter(this TypeUsage type, string name)
		{
			Check.NotNull<TypeUsage>(type, "type");
			Check.NotNull<string>(name, "name");
			ArgumentValidation.CheckType(type);
			if (!DbCommandTree.IsValidParameterName(name))
			{
				throw new ArgumentException(Strings.Cqt_CommandTree_InvalidParameterName(name), "name");
			}
			return new DbParameterReferenceExpression(type, name);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbVariableReferenceExpression" /> that references a variable with the specified name and type.
		/// </summary>
		/// <returns>A DbVariableReferenceExpression that represents a reference to a variable with the specified name and type. The result type of the expression will be the same as type. </returns>
		/// <param name="type">The type of the referenced variable.</param>
		/// <param name="name">The name of the referenced variable.</param>
		// Token: 0x0600079F RID: 1951 RVA: 0x00028C4F File Offset: 0x00026E4F
		public static DbVariableReferenceExpression Variable(this TypeUsage type, string name)
		{
			Check.NotNull<TypeUsage>(type, "type");
			Check.NotNull<string>(name, "name");
			Check.NotEmpty(name, "name");
			ArgumentValidation.CheckType(type);
			return new DbVariableReferenceExpression(type, name);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbScanExpression" /> that references the specified entity or relationship set.
		/// </summary>
		/// <returns>A new DbScanExpression based on the specified entity or relationship set.</returns>
		/// <param name="targetSet">Metadata for the entity or relationship set to reference.</param>
		/// <exception cref="T:System.ArgumentNullException">targetSet is null.</exception>
		// Token: 0x060007A0 RID: 1952 RVA: 0x00028C84 File Offset: 0x00026E84
		public static DbScanExpression Scan(this EntitySetBase targetSet)
		{
			Check.NotNull<EntitySetBase>(targetSet, "targetSet");
			ArgumentValidation.CheckEntitySet(targetSet, "targetSet");
			TypeUsage typeUsage = DbExpressionBuilder.CreateCollectionResultType(targetSet.ElementType);
			return new DbScanExpression(typeUsage, targetSet);
		}

		/// <summary>
		/// Creates an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbAndExpression" /> that performs the logical And of the left and right arguments.
		/// </summary>
		/// <returns>A new DbAndExpression with the specified arguments.</returns>
		/// <param name="left">A Boolean expression that specifies the left argument.</param>
		/// <param name="right">A Boolean expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">left and right  does not have a Boolean result type.</exception>
		// Token: 0x060007A1 RID: 1953 RVA: 0x00028CBC File Offset: 0x00026EBC
		public static DbAndExpression And(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			TypeUsage commonTypeUsage = TypeHelpers.GetCommonTypeUsage(left.ResultType, right.ResultType);
			if (commonTypeUsage == null || !TypeSemantics.IsPrimitiveType(commonTypeUsage, PrimitiveTypeKind.Boolean))
			{
				throw new ArgumentException(Strings.Cqt_And_BooleanArgumentsRequired);
			}
			return new DbAndExpression(commonTypeUsage, left, right);
		}

		/// <summary>
		/// Creates an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOrExpression" /> that performs the logical Or of the left and right arguments.
		/// </summary>
		/// <returns>A new DbOrExpression with the specified arguments.</returns>
		/// <param name="left">A Boolean expression that specifies the left argument.</param>
		/// <param name="right">A Boolean expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">left or right does not have a Boolean result type.</exception>
		// Token: 0x060007A2 RID: 1954 RVA: 0x00028D14 File Offset: 0x00026F14
		public static DbOrExpression Or(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			TypeUsage commonTypeUsage = TypeHelpers.GetCommonTypeUsage(left.ResultType, right.ResultType);
			if (commonTypeUsage == null || !TypeSemantics.IsPrimitiveType(commonTypeUsage, PrimitiveTypeKind.Boolean))
			{
				throw new ArgumentException(Strings.Cqt_Or_BooleanArgumentsRequired);
			}
			return new DbOrExpression(commonTypeUsage, left, right);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbInExpression" /> that matches the result of the specified
		/// expression with the results of the constant expressions in the specified list.
		/// </summary>
		/// <param name="expression"> A DbExpression to be matched. </param>
		/// <param name="list"> A list of DbConstantExpression to test for a match. </param>
		/// <returns>
		/// A new DbInExpression with the specified arguments.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="expression" />
		/// or
		/// <paramref name="list" />
		/// is null.
		/// </exception>
		/// <exception cref="T:System.ArgumentException">
		/// The result type of
		/// <paramref name="expression" />
		/// is different than the result type of an expression from
		/// <paramref name="list" />.
		/// </exception>
		// Token: 0x060007A3 RID: 1955 RVA: 0x00028D6C File Offset: 0x00026F6C
		public static DbInExpression In(this DbExpression expression, IList<DbConstantExpression> list)
		{
			Check.NotNull<DbExpression>(expression, "expression");
			Check.NotNull<IList<DbConstantExpression>>(list, "list");
			List<DbExpression> list2 = new List<DbExpression>(list.Count);
			foreach (DbConstantExpression dbConstantExpression in list)
			{
				if (!TypeSemantics.IsEqual(expression.ResultType, dbConstantExpression.ResultType))
				{
					throw new ArgumentException(Strings.Cqt_In_SameResultTypeRequired);
				}
				list2.Add(dbConstantExpression);
			}
			return DbExpressionBuilder.CreateInExpression(expression, list2);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00028E00 File Offset: 0x00027000
		internal static DbInExpression CreateInExpression(DbExpression item, IList<DbExpression> list)
		{
			return new DbInExpression(DbExpressionBuilder._booleanType, item, new DbExpressionList(list));
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNotExpression" /> that performs the logical negation of the given argument.
		/// </summary>
		/// <returns>A new DbNotExpression with the specified argument.</returns>
		/// <param name="argument">A Boolean expression that specifies the argument.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a Boolean result type.</exception>
		// Token: 0x060007A5 RID: 1957 RVA: 0x00028E14 File Offset: 0x00027014
		public static DbNotExpression Not(this DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			if (!TypeSemantics.IsPrimitiveType(argument.ResultType, PrimitiveTypeKind.Boolean))
			{
				throw new ArgumentException(Strings.Cqt_Not_BooleanArgumentRequired);
			}
			TypeUsage resultType = argument.ResultType;
			return new DbNotExpression(resultType, argument);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00028E54 File Offset: 0x00027054
		private static DbArithmeticExpression CreateArithmetic(DbExpressionKind kind, DbExpression left, DbExpression right)
		{
			TypeUsage commonTypeUsage = TypeHelpers.GetCommonTypeUsage(left.ResultType, right.ResultType);
			if (commonTypeUsage == null || !TypeSemantics.IsNumericType(commonTypeUsage))
			{
				throw new ArgumentException(Strings.Cqt_Arithmetic_NumericCommonType);
			}
			DbExpressionList dbExpressionList = new DbExpressionList(new DbExpression[] { left, right });
			return new DbArithmeticExpression(kind, commonTypeUsage, dbExpressionList);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" /> that divides the left argument by the right argument.
		/// </summary>
		/// <returns>A new DbArithmeticExpression representing the division operation.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common numeric result type exists between left or right.</exception>
		// Token: 0x060007A7 RID: 1959 RVA: 0x00028EA7 File Offset: 0x000270A7
		public static DbArithmeticExpression Divide(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateArithmetic(DbExpressionKind.Divide, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" /> that subtracts the right argument from the left argument.
		/// </summary>
		/// <returns>A new DbArithmeticExpression representing the subtraction operation.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common numeric result type exists between left and right.</exception>
		// Token: 0x060007A8 RID: 1960 RVA: 0x00028ECA File Offset: 0x000270CA
		public static DbArithmeticExpression Minus(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateArithmetic(DbExpressionKind.Minus, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" /> that computes the remainder of the left argument divided by the right argument.
		/// </summary>
		/// <returns>A new DbArithmeticExpression representing the modulo operation.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common numeric result type exists between left and right.</exception>
		// Token: 0x060007A9 RID: 1961 RVA: 0x00028EED File Offset: 0x000270ED
		public static DbArithmeticExpression Modulo(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateArithmetic(DbExpressionKind.Modulo, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" /> that multiplies the left argument by the right argument.
		/// </summary>
		/// <returns>A new DbArithmeticExpression representing the multiplication operation.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common numeric result type exists between left and right.</exception>
		// Token: 0x060007AA RID: 1962 RVA: 0x00028F10 File Offset: 0x00027110
		public static DbArithmeticExpression Multiply(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateArithmetic(DbExpressionKind.Multiply, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" /> that adds the left argument to the right argument.
		/// </summary>
		/// <returns>A new DbArithmeticExpression representing the addition operation.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common numeric result type exists between left and right.</exception>
		// Token: 0x060007AB RID: 1963 RVA: 0x00028F33 File Offset: 0x00027133
		public static DbArithmeticExpression Plus(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateArithmetic(DbExpressionKind.Plus, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" /> that negates the value of the argument.
		/// </summary>
		/// <returns>A new DbArithmeticExpression representing the negation operation.</returns>
		/// <param name="argument">An expression that specifies the argument.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">No numeric result type exists for argument.</exception>
		// Token: 0x060007AC RID: 1964 RVA: 0x00028F58 File Offset: 0x00027158
		public static DbArithmeticExpression UnaryMinus(this DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			TypeUsage typeUsage = argument.ResultType;
			if (!TypeSemantics.IsNumericType(typeUsage))
			{
				throw new ArgumentException(Strings.Cqt_Arithmetic_NumericCommonType);
			}
			if (TypeSemantics.IsUnsignedNumericType(argument.ResultType))
			{
				typeUsage = null;
				if (!TypeHelpers.TryGetClosestPromotableType(argument.ResultType, out typeUsage))
				{
					throw new ArgumentException(Strings.Cqt_Arithmetic_InvalidUnsignedTypeForUnaryMinus(argument.ResultType.EdmType.FullName));
				}
			}
			return new DbArithmeticExpression(DbExpressionKind.UnaryMinus, typeUsage, new DbExpressionList(new DbExpression[] { argument }));
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbArithmeticExpression" /> that negates the value of the argument.
		/// </summary>
		/// <returns>A new DbArithmeticExpression representing the negation operation.</returns>
		/// <param name="argument">An expression that specifies the argument.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">No numeric result type exists for argument.</exception>
		// Token: 0x060007AD RID: 1965 RVA: 0x00028FDD File Offset: 0x000271DD
		public static DbArithmeticExpression Negate(this DbExpression argument)
		{
			return argument.UnaryMinus();
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00028FE8 File Offset: 0x000271E8
		private static DbComparisonExpression CreateComparison(DbExpressionKind kind, DbExpression left, DbExpression right)
		{
			bool flag = true;
			bool flag2 = true;
			if (DbExpressionKind.GreaterThanOrEquals == kind || DbExpressionKind.LessThanOrEquals == kind)
			{
				flag = TypeSemantics.IsEqualComparableTo(left.ResultType, right.ResultType);
				flag2 = TypeSemantics.IsOrderComparableTo(left.ResultType, right.ResultType);
			}
			else if (DbExpressionKind.Equals == kind || DbExpressionKind.NotEquals == kind)
			{
				flag = TypeSemantics.IsEqualComparableTo(left.ResultType, right.ResultType);
			}
			else
			{
				flag2 = TypeSemantics.IsOrderComparableTo(left.ResultType, right.ResultType);
			}
			if (!flag || !flag2)
			{
				throw new ArgumentException(Strings.Cqt_Comparison_ComparableRequired);
			}
			return new DbComparisonExpression(kind, DbExpressionBuilder._booleanType, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" /> that compares the left and right arguments for equality.
		/// </summary>
		/// <returns>A new DbComparisonExpression representing the equality comparison.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common equality-comparable result type exists between left and right.</exception>
		// Token: 0x060007AF RID: 1967 RVA: 0x00029077 File Offset: 0x00027277
		public static DbComparisonExpression Equal(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateComparison(DbExpressionKind.Equals, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" /> that compares the left and right arguments for inequality.
		/// </summary>
		/// <returns>A new DbComparisonExpression representing the inequality comparison.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common equality-comparable result type exists between left and right.</exception>
		// Token: 0x060007B0 RID: 1968 RVA: 0x0002909A File Offset: 0x0002729A
		public static DbComparisonExpression NotEqual(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateComparison(DbExpressionKind.NotEquals, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" /> that determines whether the left argument is greater than the right argument.
		/// </summary>
		/// <returns>A new DbComparisonExpression representing the greater-than comparison.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common order-comparable result type exists between left and right.</exception>
		// Token: 0x060007B1 RID: 1969 RVA: 0x000290BD File Offset: 0x000272BD
		public static DbComparisonExpression GreaterThan(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateComparison(DbExpressionKind.GreaterThan, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" /> that determines whether the left argument is less than the right argument.
		/// </summary>
		/// <returns>A new DbComparisonExpression representing the less-than comparison.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common order-comparable result type exists between left and right.</exception>
		// Token: 0x060007B2 RID: 1970 RVA: 0x000290E0 File Offset: 0x000272E0
		public static DbComparisonExpression LessThan(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateComparison(DbExpressionKind.LessThan, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" /> that determines whether the left argument is greater than or equal to the right argument.
		/// </summary>
		/// <returns>A new DbComparisonExpression representing the greater-than-or-equal-to comparison.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common order-comparable result type exists between left and right.</exception>
		// Token: 0x060007B3 RID: 1971 RVA: 0x00029103 File Offset: 0x00027303
		public static DbComparisonExpression GreaterThanOrEqual(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateComparison(DbExpressionKind.GreaterThanOrEquals, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbComparisonExpression" /> that determines whether the left argument is less than or equal to the right argument.
		/// </summary>
		/// <returns>A new DbComparisonExpression representing the less-than-or-equal-to comparison.</returns>
		/// <param name="left">An expression that specifies the left argument.</param>
		/// <param name="right">An expression that specifies the right argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common result type that is both equality- and order-comparable exists between left and right.</exception>
		// Token: 0x060007B4 RID: 1972 RVA: 0x00029126 File Offset: 0x00027326
		public static DbComparisonExpression LessThanOrEqual(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			return DbExpressionBuilder.CreateComparison(DbExpressionKind.LessThanOrEquals, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsNullExpression" /> that determines whether the specified argument is null.
		/// </summary>
		/// <returns>A new DbIsNullExpression with the specified argument.</returns>
		/// <param name="argument">An expression that specifies the argument.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument has a collection result type.</exception>
		// Token: 0x060007B5 RID: 1973 RVA: 0x00029149 File Offset: 0x00027349
		public static DbIsNullExpression IsNull(this DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			DbExpressionBuilder.ValidateIsNull(argument);
			return new DbIsNullExpression(DbExpressionBuilder._booleanType, argument);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00029168 File Offset: 0x00027368
		private static void ValidateIsNull(DbExpression argument)
		{
			if (TypeSemantics.IsCollectionType(argument.ResultType))
			{
				throw new ArgumentException(Strings.Cqt_IsNull_CollectionNotAllowed);
			}
			if (!TypeHelpers.IsValidIsNullOpType(argument.ResultType))
			{
				throw new ArgumentException(Strings.Cqt_IsNull_InvalidType);
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" /> that compares the specified input string to the given pattern.
		/// </summary>
		/// <returns>A new DbLikeExpression with the specified input, pattern and a null escape.</returns>
		/// <param name="argument">An expression that specifies the input string.</param>
		/// <param name="pattern">An expression that specifies the pattern string.</param>
		/// <exception cref="T:System.ArgumentNullException">Argument or pattern is null.</exception>
		/// <exception cref="T:System.ArgumentException">Argument or pattern does not have a string result type.</exception>
		// Token: 0x060007B7 RID: 1975 RVA: 0x0002919C File Offset: 0x0002739C
		public static DbLikeExpression Like(this DbExpression argument, DbExpression pattern)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<DbExpression>(pattern, "pattern");
			DbExpressionBuilder.ValidateLike(argument, pattern);
			DbExpression dbExpression = pattern.ResultType.Null();
			return new DbLikeExpression(DbExpressionBuilder._booleanType, argument, pattern, dbExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLikeExpression" /> that compares the specified input string to the given pattern using the optional escape.
		/// </summary>
		/// <returns>A new DbLikeExpression with the specified input, pattern and escape.</returns>
		/// <param name="argument">An expression that specifies the input string.</param>
		/// <param name="pattern">An expression that specifies the pattern string.</param>
		/// <param name="escape">An optional expression that specifies the escape string.</param>
		/// <exception cref="T:System.ArgumentNullException">argument,  pattern or escape is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument,  pattern or escape does not have a string result type.</exception>
		// Token: 0x060007B8 RID: 1976 RVA: 0x000291E1 File Offset: 0x000273E1
		public static DbLikeExpression Like(this DbExpression argument, DbExpression pattern, DbExpression escape)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<DbExpression>(pattern, "pattern");
			Check.NotNull<DbExpression>(escape, "escape");
			DbExpressionBuilder.ValidateLike(argument, pattern, escape);
			return new DbLikeExpression(DbExpressionBuilder._booleanType, argument, pattern, escape);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0002921C File Offset: 0x0002741C
		private static void ValidateLike(DbExpression argument, DbExpression pattern, DbExpression escape)
		{
			DbExpressionBuilder.ValidateLike(argument, pattern);
			ArgumentValidation.RequireCompatibleType(escape, PrimitiveTypeKind.String, "escape");
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00029232 File Offset: 0x00027432
		private static void ValidateLike(DbExpression argument, DbExpression pattern)
		{
			ArgumentValidation.RequireCompatibleType(argument, PrimitiveTypeKind.String, "argument");
			ArgumentValidation.RequireCompatibleType(pattern, PrimitiveTypeKind.String, "pattern");
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCastExpression" /> that applies a cast operation to a polymorphic argument.
		/// </summary>
		/// <returns>A new DbCastExpression with the specified argument and target type.</returns>
		/// <param name="argument">The argument to which the cast should be applied.</param>
		/// <param name="toType">Type metadata that specifies the type to cast to.</param>
		/// <exception cref="T:System.ArgumentNullException">Argument or toType is null.</exception>
		/// <exception cref="T:System.ArgumentException">The specified cast is not valid.</exception>
		// Token: 0x060007BB RID: 1979 RVA: 0x00029250 File Offset: 0x00027450
		public static DbCastExpression CastTo(this DbExpression argument, TypeUsage toType)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<TypeUsage>(toType, "toType");
			ArgumentValidation.CheckType(toType, "toType");
			if (!TypeSemantics.IsCastAllowed(argument.ResultType, toType))
			{
				throw new ArgumentException(Strings.Cqt_Cast_InvalidCast(argument.ResultType.ToString(), toType.ToString()));
			}
			return new DbCastExpression(toType, argument);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbTreatExpression" />.
		/// </summary>
		/// <returns>A new DbTreatExpression with the specified argument and type.</returns>
		/// <param name="argument">An expression that specifies the instance.</param>
		/// <param name="treatType">Type metadata for the treat-as type.</param>
		/// <exception cref="T:System.ArgumentNullException">argument or treatType is null.</exception>
		/// <exception cref="T:System.ArgumentException">treatType is not in the same type hierarchy as the result type of argument.</exception>
		// Token: 0x060007BC RID: 1980 RVA: 0x000292B4 File Offset: 0x000274B4
		public static DbTreatExpression TreatAs(this DbExpression argument, TypeUsage treatType)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<TypeUsage>(treatType, "treatType");
			ArgumentValidation.CheckType(treatType, "treatType");
			ArgumentValidation.RequirePolymorphicType(treatType);
			if (!TypeSemantics.IsValidPolymorphicCast(argument.ResultType, treatType))
			{
				throw new ArgumentException(Strings.Cqt_General_PolymorphicArgRequired(typeof(DbTreatExpression).Name));
			}
			return new DbTreatExpression(treatType, argument);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOfTypeExpression" /> that produces a set consisting of the elements of the given input set that are of the specified type.
		/// </summary>
		/// <returns>
		/// A new DbOfTypeExpression with the specified set argument and type, and an ExpressionKind of
		/// <see cref="F:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind.OfType" />
		/// .
		/// </returns>
		/// <param name="argument">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the input set.
		/// </param>
		/// <param name="type">Type metadata for the type that elements of the input set must have to be included in the resulting set.</param>
		/// <exception cref="T:System.ArgumentNullException">argument or type is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a collection result type, or type is not a type in the same type hierarchy as the element type of the collection result type of argument.</exception>
		// Token: 0x060007BD RID: 1981 RVA: 0x0002931C File Offset: 0x0002751C
		public static DbOfTypeExpression OfType(this DbExpression argument, TypeUsage type)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<TypeUsage>(type, "type");
			DbExpressionBuilder.ValidateOfType(argument, type);
			TypeUsage typeUsage = DbExpressionBuilder.CreateCollectionResultType(type);
			return new DbOfTypeExpression(DbExpressionKind.OfType, typeUsage, argument, type);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbOfTypeExpression" /> that produces a set consisting of the elements of the given input set that are of exactly the specified type.
		/// </summary>
		/// <returns>
		/// A new DbOfTypeExpression with the specified set argument and type, and an ExpressionKind of
		/// <see cref="F:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind.OfTypeOnly" />
		/// .
		/// </returns>
		/// <param name="argument">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the input set.
		/// </param>
		/// <param name="type">Type metadata for the type that elements of the input set must match exactly to be included in the resulting set.</param>
		/// <exception cref="T:System.ArgumentNullException">argument or type is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a collection result type, or type is not a type in the same type hierarchy as the element type of the collection result type of argument.</exception>
		// Token: 0x060007BE RID: 1982 RVA: 0x0002935C File Offset: 0x0002755C
		public static DbOfTypeExpression OfTypeOnly(this DbExpression argument, TypeUsage type)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<TypeUsage>(type, "type");
			DbExpressionBuilder.ValidateOfType(argument, type);
			TypeUsage typeUsage = DbExpressionBuilder.CreateCollectionResultType(type);
			return new DbOfTypeExpression(DbExpressionKind.OfTypeOnly, typeUsage, argument, type);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsOfExpression" /> that determines whether the given argument is of the specified type or a subtype.
		/// </summary>
		/// <returns>A new DbIsOfExpression with the specified instance and type and DbExpressionKind IsOf.</returns>
		/// <param name="argument">An expression that specifies the instance.</param>
		/// <param name="type">Type metadata that specifies the type that the instance's result type should be compared to.</param>
		/// <exception cref="T:System.ArgumentNullException">argument or type is null.</exception>
		/// <exception cref="T:System.ArgumentException">type is not in the same type hierarchy as the result type of argument.</exception>
		// Token: 0x060007BF RID: 1983 RVA: 0x00029399 File Offset: 0x00027599
		public static DbIsOfExpression IsOf(this DbExpression argument, TypeUsage type)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<TypeUsage>(type, "type");
			DbExpressionBuilder.ValidateIsOf(argument, type);
			return new DbIsOfExpression(DbExpressionKind.IsOf, DbExpressionBuilder._booleanType, argument, type);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsOfExpression" /> expression that determines whether the given argument is of the specified type, and only that type (not a subtype).
		/// </summary>
		/// <returns>A new DbIsOfExpression with the specified instance and type and DbExpressionKind IsOfOnly.</returns>
		/// <param name="argument">An expression that specifies the instance.</param>
		/// <param name="type">Type metadata that specifies the type that the instance's result type should be compared to.</param>
		/// <exception cref="T:System.ArgumentNullException">argument or type is null.</exception>
		/// <exception cref="T:System.ArgumentException">type is not in the same type hierarchy as the result type of argument.</exception>
		// Token: 0x060007C0 RID: 1984 RVA: 0x000293C8 File Offset: 0x000275C8
		public static DbIsOfExpression IsOfOnly(this DbExpression argument, TypeUsage type)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<TypeUsage>(type, "type");
			DbExpressionBuilder.ValidateIsOf(argument, type);
			return new DbIsOfExpression(DbExpressionKind.IsOfOnly, DbExpressionBuilder._booleanType, argument, type);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x000293F8 File Offset: 0x000275F8
		private static void ValidateOfType(DbExpression argument, TypeUsage type)
		{
			ArgumentValidation.CheckType(type, "type");
			ArgumentValidation.RequirePolymorphicType(type);
			ArgumentValidation.RequireCollectionArgument<DbOfTypeExpression>(argument);
			TypeUsage typeUsage = null;
			if (!TypeHelpers.TryGetCollectionElementType(argument.ResultType, out typeUsage) || !TypeSemantics.IsValidPolymorphicCast(typeUsage, type))
			{
				throw new ArgumentException(Strings.Cqt_General_PolymorphicArgRequired(typeof(DbOfTypeExpression).Name));
			}
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00029450 File Offset: 0x00027650
		private static void ValidateIsOf(DbExpression argument, TypeUsage type)
		{
			ArgumentValidation.CheckType(type, "type");
			ArgumentValidation.RequirePolymorphicType(type);
			if (!TypeSemantics.IsValidPolymorphicCast(argument.ResultType, type))
			{
				throw new ArgumentException(Strings.Cqt_General_PolymorphicArgRequired(typeof(DbIsOfExpression).Name));
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDerefExpression" /> that retrieves a specific Entity given a reference expression.
		/// </summary>
		/// <returns>A new DbDerefExpression that retrieves the specified Entity.</returns>
		/// <param name="argument">
		/// An <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that provides the reference. This expression must have a reference Type.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a reference result type.</exception>
		// Token: 0x060007C3 RID: 1987 RVA: 0x0002948C File Offset: 0x0002768C
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Deref")]
		public static DbDerefExpression Deref(this DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			EntityType entityType;
			if (!TypeHelpers.TryGetRefEntityType(argument.ResultType, out entityType))
			{
				throw new ArgumentException(Strings.Cqt_DeRef_RefRequired, "argument");
			}
			TypeUsage typeUsage = TypeUsage.Create(entityType);
			return new DbDerefExpression(typeUsage, argument);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbEntityRefExpression" /> that retrieves the ref of the specifed entity in structural form.
		/// </summary>
		/// <returns>A new DbEntityRefExpression that retrieves a reference to the specified entity.</returns>
		/// <param name="argument">The expression that provides the entity. This expression must have an entity result type.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have an entity result type.</exception>
		// Token: 0x060007C4 RID: 1988 RVA: 0x000294D4 File Offset: 0x000276D4
		public static DbEntityRefExpression GetEntityRef(this DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			EntityType entityType = null;
			if (!TypeHelpers.TryGetEdmType<EntityType>(argument.ResultType, out entityType))
			{
				throw new ArgumentException(Strings.Cqt_GetEntityRef_EntityRequired, "argument");
			}
			TypeUsage typeUsage = ArgumentValidation.CreateReferenceResultType(entityType);
			return new DbEntityRefExpression(typeUsage, argument);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" /> that encodes a reference to a specific entity based on key values.
		/// </summary>
		/// <returns>A new DbRefExpression that references the element with the specified key values in the given entity set.</returns>
		/// <param name="entitySet">The entity set in which the referenced element resides.</param>
		/// <param name="keyValues">
		/// A collection of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />s that provide the key values. These expressions must match (in number, type, and order) the key properties of the referenced entity type.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">entitySet is null, or keyValues is null or contains null.</exception>
		/// <exception cref="T:System.ArgumentException">The count of keyValues does not match the count of key members declared by the entitySet’s element type, or keyValues contains an expression with a result type that is not compatible with the type of the corresponding key member.</exception>
		// Token: 0x060007C5 RID: 1989 RVA: 0x0002951C File Offset: 0x0002771C
		public static DbRefExpression CreateRef(this EntitySet entitySet, IEnumerable<DbExpression> keyValues)
		{
			Check.NotNull<EntitySet>(entitySet, "entitySet");
			Check.NotNull<IEnumerable<DbExpression>>(keyValues, "keyValues");
			return DbExpressionBuilder.CreateRefExpression(entitySet, keyValues);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" /> that encodes a reference to a specific entity based on key values.
		/// </summary>
		/// <returns>A new DbRefExpression that references the element with the specified key values in the given entity set.</returns>
		/// <param name="entitySet">The entity set in which the referenced element resides.</param>
		/// <param name="keyValues">
		/// A collection of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />s that provide the key values. These expressions must match (in number, type, and order) the key properties of the referenced entity type.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">entitySet is null, or keyValues is null or contains null.</exception>
		/// <exception cref="T:System.ArgumentException">The count of keyValues does not match the count of key members declared by the entitySet’s element type, or keyValues contains an expression with a result type that is not compatible with the type of the corresponding key member.</exception>
		// Token: 0x060007C6 RID: 1990 RVA: 0x0002953D File Offset: 0x0002773D
		public static DbRefExpression CreateRef(this EntitySet entitySet, params DbExpression[] keyValues)
		{
			Check.NotNull<EntitySet>(entitySet, "entitySet");
			Check.NotNull<DbExpression[]>(keyValues, "keyValues");
			return DbExpressionBuilder.CreateRefExpression(entitySet, keyValues);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" /> that encodes a reference to a specific entity of a given type based on key values.
		/// </summary>
		/// <returns>A new DbRefExpression that references the element with the specified key values in the given entity set.</returns>
		/// <param name="entitySet">The entity set in which the referenced element resides.</param>
		/// <param name="entityType">The specific type of the referenced entity. This must be an entity type from the same hierarchy as the entity set's element type.</param>
		/// <param name="keyValues">
		/// A collection of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />s that provide the key values. These expressions must match (in number, type, and order) the key properties of the referenced entity type.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">entitySet or entityType is null, or keyValues is null or contains null.</exception>
		/// <exception cref="T:System.ArgumentException">entityType is not from the same type hierarchy (a subtype, supertype, or the same type) as entitySet's element type.</exception>
		/// <exception cref="T:System.ArgumentException">The count of keyValues does not match the count of key members declared by the entitySet’s element type, or keyValues contains an expression with a result type that is not compatible with the type of the corresponding key member.</exception>
		// Token: 0x060007C7 RID: 1991 RVA: 0x0002955E File Offset: 0x0002775E
		public static DbRefExpression CreateRef(this EntitySet entitySet, EntityType entityType, IEnumerable<DbExpression> keyValues)
		{
			Check.NotNull<EntitySet>(entitySet, "entitySet");
			Check.NotNull<EntityType>(entityType, "entityType");
			Check.NotNull<IEnumerable<DbExpression>>(keyValues, "keyValues");
			return DbExpressionBuilder.CreateRefExpression(entitySet, entityType, keyValues);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" /> that encodes a reference to a specific entity of a given type based on key values.
		/// </summary>
		/// <returns>A new DbRefExpression that references the element with the specified key values in the given entity set.</returns>
		/// <param name="entitySet">The entity set in which the referenced element resides.</param>
		/// <param name="entityType">The specific type of the referenced entity. This must be an entity type from the same hierarchy as the entity set's element type.</param>
		/// <param name="keyValues">
		/// A collection of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />s that provide the key values. These expressions must match (in number, type, and order) the key properties of the referenced entity type.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">entitySet or entityType is null, or keyValues is null or contains null.</exception>
		/// <exception cref="T:System.ArgumentException">entityType is not from the same type hierarchy (a subtype, supertype, or the same type) as entitySet's element type.</exception>
		/// <exception cref="T:System.ArgumentException">The count of keyValues does not match the count of key members declared by the entitySet’s element type, or keyValues contains an expression with a result type that is not compatible with the type of the corresponding key member.</exception>
		// Token: 0x060007C8 RID: 1992 RVA: 0x0002958C File Offset: 0x0002778C
		public static DbRefExpression CreateRef(this EntitySet entitySet, EntityType entityType, params DbExpression[] keyValues)
		{
			Check.NotNull<EntitySet>(entitySet, "entitySet");
			Check.NotNull<EntityType>(entityType, "entityType");
			Check.NotNull<DbExpression[]>(keyValues, "keyValues");
			return DbExpressionBuilder.CreateRefExpression(entitySet, entityType, keyValues);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x000295BC File Offset: 0x000277BC
		private static DbRefExpression CreateRefExpression(EntitySet entitySet, IEnumerable<DbExpression> keyValues)
		{
			DbExpression dbExpression;
			TypeUsage typeUsage = ArgumentValidation.ValidateCreateRef(entitySet, entitySet.ElementType, keyValues, out dbExpression);
			return new DbRefExpression(typeUsage, entitySet, dbExpression);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x000295E4 File Offset: 0x000277E4
		private static DbRefExpression CreateRefExpression(EntitySet entitySet, EntityType entityType, IEnumerable<DbExpression> keyValues)
		{
			Check.NotNull<EntitySet>(entitySet, "entitySet");
			Check.NotNull<EntityType>(entityType, "entityType");
			DbExpression dbExpression;
			TypeUsage typeUsage = ArgumentValidation.ValidateCreateRef(entitySet, entityType, keyValues, out dbExpression);
			return new DbRefExpression(typeUsage, entitySet, dbExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" /> that encodes a reference to a specific Entity based on key values.
		/// </summary>
		/// <returns>A new DbRefExpression that references the element with the specified key values in the given Entity set.</returns>
		/// <param name="entitySet">The Entity set in which the referenced element resides.</param>
		/// <param name="keyRow">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that constructs a record with columns that match (in number, type, and order) the Key properties of the referenced Entity type.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">entitySet or keyRow is null.</exception>
		/// <exception cref="T:System.ArgumentException">keyRow does not have a record result type that matches the key properties of the referenced entity set's entity type.</exception>
		// Token: 0x060007CB RID: 1995 RVA: 0x0002961C File Offset: 0x0002781C
		public static DbRefExpression RefFromKey(this EntitySet entitySet, DbExpression keyRow)
		{
			Check.NotNull<EntitySet>(entitySet, "entitySet");
			Check.NotNull<DbExpression>(keyRow, "keyRow");
			TypeUsage typeUsage = ArgumentValidation.ValidateRefFromKey(entitySet, keyRow, entitySet.ElementType);
			return new DbRefExpression(typeUsage, entitySet, keyRow);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefExpression" /> that encodes a reference to a specific Entity based on key values.
		/// </summary>
		/// <returns>A new DbRefExpression that references the element with the specified key values in the given Entity set.</returns>
		/// <param name="entitySet">The Entity set in which the referenced element resides.</param>
		/// <param name="keyRow">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that constructs a record with columns that match (in number, type, and order) the Key properties of the referenced Entity type.
		/// </param>
		/// <param name="entityType">The type of the Entity that the reference should refer to.</param>
		/// <exception cref="T:System.ArgumentNullException">entitySet, keyRow or entityType is null.</exception>
		/// <exception cref="T:System.ArgumentException">entityType is not in the same type hierarchy as the entity set's entity type, or keyRow does not have a record result type that matches the key properties of the referenced entity set's entity type.</exception>
		// Token: 0x060007CC RID: 1996 RVA: 0x00029658 File Offset: 0x00027858
		public static DbRefExpression RefFromKey(this EntitySet entitySet, DbExpression keyRow, EntityType entityType)
		{
			Check.NotNull<EntitySet>(entitySet, "entitySet");
			Check.NotNull<DbExpression>(keyRow, "keyRow");
			Check.NotNull<EntityType>(entityType, "entityType");
			TypeUsage typeUsage = ArgumentValidation.ValidateRefFromKey(entitySet, keyRow, entityType);
			return new DbRefExpression(typeUsage, entitySet, keyRow);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRefKeyExpression" /> that retrieves the key values of the specifed reference in structural form.
		/// </summary>
		/// <returns>A new DbRefKeyExpression that retrieves the key values of the specified reference.</returns>
		/// <param name="argument">The expression that provides the reference. This expression must have a reference Type with an Entity element type.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a reference result type.</exception>
		// Token: 0x060007CD RID: 1997 RVA: 0x0002969C File Offset: 0x0002789C
		public static DbRefKeyExpression GetRefKey(this DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			RefType refType = null;
			if (!TypeHelpers.TryGetEdmType<RefType>(argument.ResultType, out refType))
			{
				throw new ArgumentException(Strings.Cqt_GetRefKey_RefRequired, "argument");
			}
			TypeUsage typeUsage = TypeUsage.Create(TypeHelpers.CreateKeyRowType(refType.ElementType));
			return new DbRefKeyExpression(typeUsage, argument);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRelationshipNavigationExpression" /> representing the navigation of a composition or association relationship.
		/// </summary>
		/// <returns>A new DbRelationshipNavigationExpression representing the navigation of the specified from and to relation ends of the specified relation type from the specified navigation source instance.</returns>
		/// <param name="navigateFrom">An expression that specifies the instance from which navigation should occur.</param>
		/// <param name="fromEnd">Metadata for the property that represents the end of the relationship from which navigation should occur.</param>
		/// <param name="toEnd">Metadata for the property that represents the end of the relationship to which navigation should occur.</param>
		/// <exception cref="T:System.ArgumentNullException">fromEnd, toEnd or navigateFrom is null.</exception>
		/// <exception cref="T:System.ArgumentException">fromEnd and toEnd are not declared by the same relationship type, or navigateFrom has a result type that is not compatible with the property type of fromEnd.</exception>
		// Token: 0x060007CE RID: 1998 RVA: 0x000296F0 File Offset: 0x000278F0
		public static DbRelationshipNavigationExpression Navigate(this DbExpression navigateFrom, RelationshipEndMember fromEnd, RelationshipEndMember toEnd)
		{
			Check.NotNull<DbExpression>(navigateFrom, "navigateFrom");
			Check.NotNull<RelationshipEndMember>(fromEnd, "fromEnd");
			Check.NotNull<RelationshipEndMember>(toEnd, "toEnd");
			RelationshipType relationshipType;
			TypeUsage typeUsage = ArgumentValidation.ValidateNavigate(navigateFrom, fromEnd, toEnd, out relationshipType, false);
			return new DbRelationshipNavigationExpression(typeUsage, relationshipType, fromEnd, toEnd, navigateFrom);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbRelationshipNavigationExpression" /> representing the navigation of a composition or association relationship.
		/// </summary>
		/// <returns>A new DbRelationshipNavigationExpression representing the navigation of the specified from and to relation ends of the specified relation type from the specified navigation source instance.</returns>
		/// <param name="type">Metadata for the relation type that represents the relationship.</param>
		/// <param name="fromEndName">The name of the property of the relation type that represents the end of the relationship from which navigation should occur.</param>
		/// <param name="toEndName">The name of the property of the relation type that represents the end of the relationship to which navigation should occur.</param>
		/// <param name="navigateFrom">An expression the specifies the instance from which naviagtion should occur.</param>
		/// <exception cref="T:System.ArgumentNullException">type, fromEndName, toEndName or navigateFrom is null.</exception>
		/// <exception cref="T:System.ArgumentException">type is not associated with this command tree's metadata workspace or navigateFrom is associated with a different command tree, or type does not declare a relation end property with name toEndName or fromEndName, or navigateFrom has a result type that is not compatible with the property type of the relation end property with name fromEndName.</exception>
		// Token: 0x060007CF RID: 1999 RVA: 0x00029738 File Offset: 0x00027938
		public static DbRelationshipNavigationExpression Navigate(this RelationshipType type, string fromEndName, string toEndName, DbExpression navigateFrom)
		{
			Check.NotNull<RelationshipType>(type, "type");
			Check.NotNull<string>(fromEndName, "fromEndName");
			Check.NotNull<string>(toEndName, "toEndName");
			Check.NotNull<DbExpression>(navigateFrom, "navigateFrom");
			RelationshipEndMember relationshipEndMember;
			RelationshipEndMember relationshipEndMember2;
			TypeUsage typeUsage = ArgumentValidation.ValidateNavigate(navigateFrom, type, fromEndName, toEndName, out relationshipEndMember, out relationshipEndMember2);
			return new DbRelationshipNavigationExpression(typeUsage, type, relationshipEndMember, relationshipEndMember2, navigateFrom);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbDistinctExpression" /> that removes duplicates from the given set argument.
		/// </summary>
		/// <returns>A new DbDistinctExpression that represents the distinct operation applied to the specified set argument.</returns>
		/// <param name="argument">An expression that defines the set over which to perfom the distinct operation.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a collection result type.</exception>
		// Token: 0x060007D0 RID: 2000 RVA: 0x00029790 File Offset: 0x00027990
		public static DbDistinctExpression Distinct(this DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			ArgumentValidation.RequireCollectionArgument<DbDistinctExpression>(argument);
			CollectionType edmType = TypeHelpers.GetEdmType<CollectionType>(argument.ResultType);
			if (!TypeHelpers.IsValidDistinctOpType(edmType.TypeUsage))
			{
				throw new ArgumentException(Strings.Cqt_Distinct_InvalidCollection, "argument");
			}
			return new DbDistinctExpression(argument.ResultType, argument);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbElementExpression" /> that converts a set into a singleton.
		/// </summary>
		/// <returns>A DbElementExpression that represents the conversion of the set argument to a singleton.</returns>
		/// <param name="argument">An expression that specifies the input set.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a collection result type.</exception>
		// Token: 0x060007D1 RID: 2001 RVA: 0x000297E4 File Offset: 0x000279E4
		public static DbElementExpression Element(this DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			TypeUsage typeUsage = ArgumentValidation.ValidateElement(argument);
			return new DbElementExpression(typeUsage, argument);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsEmptyExpression" /> that determines whether the specified set argument is an empty set.
		/// </summary>
		/// <returns>A new DbIsEmptyExpression with the specified argument.</returns>
		/// <param name="argument">An expression that specifies the input set.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a collection result type.</exception>
		// Token: 0x060007D2 RID: 2002 RVA: 0x0002980B File Offset: 0x00027A0B
		public static DbIsEmptyExpression IsEmpty(this DbExpression argument)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			ArgumentValidation.RequireCollectionArgument<DbIsEmptyExpression>(argument);
			return new DbIsEmptyExpression(DbExpressionBuilder._booleanType, argument);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExceptExpression" /> that computes the subtraction of the right set argument from the left set argument.
		/// </summary>
		/// <returns>A new DbExceptExpression that represents the difference of the left argument from the right argument.</returns>
		/// <param name="left">An expression that defines the left set argument.</param>
		/// <param name="right">An expression that defines the right set argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common collection result type exists between left and right.</exception>
		// Token: 0x060007D3 RID: 2003 RVA: 0x0002982C File Offset: 0x00027A2C
		public static DbExceptExpression Except(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			ArgumentValidation.RequireComparableCollectionArguments<DbExceptExpression>(left, right);
			TypeUsage resultType = left.ResultType;
			return new DbExceptExpression(resultType, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIntersectExpression" /> that computes the intersection of the left and right set arguments.
		/// </summary>
		/// <returns>A new DbIntersectExpression that represents the intersection of the left and right arguments.</returns>
		/// <param name="left">An expression that defines the left set argument.</param>
		/// <param name="right">An expression that defines the right set argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common collection result type exists between left or right.</exception>
		// Token: 0x060007D4 RID: 2004 RVA: 0x00029868 File Offset: 0x00027A68
		public static DbIntersectExpression Intersect(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			TypeUsage typeUsage = ArgumentValidation.RequireComparableCollectionArguments<DbIntersectExpression>(left, right);
			return new DbIntersectExpression(typeUsage, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbUnionAllExpression" /> that computes the union of the left and right set arguments and does not remove duplicates.
		/// </summary>
		/// <returns>A new DbUnionAllExpression that union, including duplicates, of the the left and right arguments.</returns>
		/// <param name="left">An expression that defines the left set argument.</param>
		/// <param name="right">An expression that defines the right set argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common collection result type with an equality-comparable element type exists between left and right.</exception>
		// Token: 0x060007D5 RID: 2005 RVA: 0x000298A0 File Offset: 0x00027AA0
		public static DbUnionAllExpression UnionAll(this DbExpression left, DbExpression right)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			TypeUsage typeUsage = ArgumentValidation.RequireCollectionArguments<DbUnionAllExpression>(left, right);
			return new DbUnionAllExpression(typeUsage, left, right);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression" /> that restricts the number of elements in the Argument collection to the specified count Limit value. Tied results are not included in the output.
		/// </summary>
		/// <returns>A new DbLimitExpression with the specified argument and count limit values that does not include tied results.</returns>
		/// <param name="argument">An expression that specifies the input collection.</param>
		/// <param name="count">An expression that specifies the limit value.</param>
		/// <exception cref="T:System.ArgumentNullException">argument or count is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a collection result type, or count does not have a result type that is equal or promotable to a 64-bit integer type.</exception>
		// Token: 0x060007D6 RID: 2006 RVA: 0x000298D8 File Offset: 0x00027AD8
		public static DbLimitExpression Limit(this DbExpression argument, DbExpression count)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<DbExpression>(count, "count");
			ArgumentValidation.RequireCollectionArgument<DbLimitExpression>(argument);
			if (!TypeSemantics.IsIntegerNumericType(count.ResultType))
			{
				throw new ArgumentException(Strings.Cqt_Limit_IntegerRequired, "count");
			}
			if (count.ExpressionKind != DbExpressionKind.Constant && count.ExpressionKind != DbExpressionKind.ParameterReference)
			{
				throw new ArgumentException(Strings.Cqt_Limit_ConstantOrParameterRefRequired, "count");
			}
			if (DbExpressionBuilder.IsConstantNegativeInteger(count))
			{
				throw new ArgumentException(Strings.Cqt_Limit_NonNegativeLimitRequired, "count");
			}
			return new DbLimitExpression(argument.ResultType, argument, count, false);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbCaseExpression" />.
		/// </summary>
		/// <returns>A new DbCaseExpression with the specified cases and default result.</returns>
		/// <param name="whenExpressions">A list of expressions that provide the conditional for of each case.</param>
		/// <param name="thenExpressions">A list of expressions that provide the result of each case.</param>
		/// <param name="elseExpression">An expression that defines the result when no case is matched.</param>
		/// <exception cref="T:System.ArgumentNullException">whenExpressions or thenExpressions is null or contains null, or elseExpression is null.</exception>
		/// <exception cref="T:System.ArgumentException">whenExpressions or thenExpressions is empty or whenExpressions contains an expression with a non-Boolean result type, or no common result type exists for all expressions in thenExpressions and elseExpression.</exception>
		// Token: 0x060007D7 RID: 2007 RVA: 0x0002996C File Offset: 0x00027B6C
		public static DbCaseExpression Case(IEnumerable<DbExpression> whenExpressions, IEnumerable<DbExpression> thenExpressions, DbExpression elseExpression)
		{
			Check.NotNull<IEnumerable<DbExpression>>(whenExpressions, "whenExpressions");
			Check.NotNull<IEnumerable<DbExpression>>(thenExpressions, "thenExpressions");
			Check.NotNull<DbExpression>(elseExpression, "elseExpression");
			DbExpressionList dbExpressionList;
			DbExpressionList dbExpressionList2;
			TypeUsage typeUsage = ArgumentValidation.ValidateCase(whenExpressions, thenExpressions, elseExpression, out dbExpressionList, out dbExpressionList2);
			return new DbCaseExpression(typeUsage, dbExpressionList, dbExpressionList2, elseExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> representing the invocation of the specified function with the given arguments.
		/// </summary>
		/// <returns>A new DbFunctionExpression representing the function invocation.</returns>
		/// <param name="function">Metadata for the function to invoke.</param>
		/// <param name="arguments">A list of expressions that provide the arguments to the function.</param>
		/// <exception cref="T:System.ArgumentNullException">function is null, or arguments is null or contains null.</exception>
		/// <exception cref="T:System.ArgumentException">The count of arguments does not equal the number of parameters declared by function, or arguments contains an expression that has a result type that is not equal or promotable to the corresponding function parameter type.</exception>
		// Token: 0x060007D8 RID: 2008 RVA: 0x000299B3 File Offset: 0x00027BB3
		public static DbFunctionExpression Invoke(this EdmFunction function, IEnumerable<DbExpression> arguments)
		{
			Check.NotNull<EdmFunction>(function, "function");
			return DbExpressionBuilder.InvokeFunction(function, arguments);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> representing the invocation of the specified function with the given arguments.
		/// </summary>
		/// <returns>A new DbFunctionExpression representing the function invocation.</returns>
		/// <param name="function">Metadata for the function to invoke.</param>
		/// <param name="arguments">Expressions that provide the arguments to the function.</param>
		/// <exception cref="T:System.ArgumentNullException">function is null, or arguments is null or contains null.</exception>
		/// <exception cref="T:System.ArgumentException">The count of arguments does not equal the number of parameters declared by function, or arguments contains an expression that has a result type that is not equal or promotable to the corresponding function parameter type.</exception>
		// Token: 0x060007D9 RID: 2009 RVA: 0x000299C8 File Offset: 0x00027BC8
		public static DbFunctionExpression Invoke(this EdmFunction function, params DbExpression[] arguments)
		{
			Check.NotNull<EdmFunction>(function, "function");
			return DbExpressionBuilder.InvokeFunction(function, arguments);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x000299E0 File Offset: 0x00027BE0
		private static DbFunctionExpression InvokeFunction(EdmFunction function, IEnumerable<DbExpression> arguments)
		{
			DbExpressionList dbExpressionList;
			TypeUsage typeUsage = ArgumentValidation.ValidateFunction(function, arguments, out dbExpressionList);
			return new DbFunctionExpression(typeUsage, function, dbExpressionList);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambdaExpression" /> representing the application of the specified Lambda function to the given arguments.
		/// </summary>
		/// <returns>A new Expression representing the Lambda function application.</returns>
		/// <param name="lambda">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambda" /> instance representing the Lambda function to apply.
		/// </param>
		/// <param name="arguments">A list of expressions that provide the arguments.</param>
		/// <exception cref="T:System.ArgumentNullException">lambda or arguments is null.</exception>
		/// <exception cref="T:System.ArgumentException">The count of arguments does not equal the number of variables declared by lambda, or arguments contains an expression that has a result type that is not equal or promotable to the corresponding variable type.</exception>
		// Token: 0x060007DB RID: 2011 RVA: 0x000299FF File Offset: 0x00027BFF
		public static DbLambdaExpression Invoke(this DbLambda lambda, IEnumerable<DbExpression> arguments)
		{
			Check.NotNull<DbLambda>(lambda, "lambda");
			Check.NotNull<IEnumerable<DbExpression>>(arguments, "arguments");
			return DbExpressionBuilder.InvokeLambda(lambda, arguments);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambdaExpression" /> representing the application of the specified Lambda function to the given arguments.
		/// </summary>
		/// <returns>A new expression representing the Lambda function application.</returns>
		/// <param name="lambda">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLambda" /> instance representing the Lambda function to apply.
		/// </param>
		/// <param name="arguments">Expressions that provide the arguments.</param>
		/// <exception cref="T:System.ArgumentNullException">lambda or arguments is null.</exception>
		/// <exception cref="T:System.ArgumentException">The count of arguments does not equal the number of variables declared by lambda, or arguments contains an expression that has a result type that is not equal or promotable to the corresponding variable type.</exception>
		// Token: 0x060007DC RID: 2012 RVA: 0x00029A20 File Offset: 0x00027C20
		public static DbLambdaExpression Invoke(this DbLambda lambda, params DbExpression[] arguments)
		{
			Check.NotNull<DbLambda>(lambda, "lambda");
			Check.NotNull<DbExpression[]>(arguments, "arguments");
			return DbExpressionBuilder.InvokeLambda(lambda, arguments);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00029A44 File Offset: 0x00027C44
		private static DbLambdaExpression InvokeLambda(DbLambda lambda, IEnumerable<DbExpression> arguments)
		{
			DbExpressionList dbExpressionList;
			TypeUsage typeUsage = ArgumentValidation.ValidateInvoke(lambda, arguments, out dbExpressionList);
			return new DbLambdaExpression(typeUsage, lambda, dbExpressionList);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" />. If the type argument is a collection type, the arguments specify the elements of the collection. Otherwise the arguments are used as property or column values in the new instance.
		/// </summary>
		/// <returns>A new DbNewInstanceExpression with the specified type and arguments.</returns>
		/// <param name="instanceType">The type of the new instance.</param>
		/// <param name="arguments">Expressions that specify values of the new instances, interpreted according to the instance's type.</param>
		/// <exception cref="T:System.ArgumentNullException">instanceType or arguments is null, or arguments contains null.</exception>
		/// <exception cref="T:System.ArgumentException">arguments is empty or the result types of the contained expressions do not match the requirements of instanceType  (as explained in the remarks section).</exception>
		// Token: 0x060007DE RID: 2014 RVA: 0x00029A63 File Offset: 0x00027C63
		public static DbNewInstanceExpression New(this TypeUsage instanceType, IEnumerable<DbExpression> arguments)
		{
			Check.NotNull<TypeUsage>(instanceType, "instanceType");
			return DbExpressionBuilder.NewInstance(instanceType, arguments);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" />. If the type argument is a collection type, the arguments specify the elements of the collection. Otherwise the arguments are used as property or column values in the new instance.
		/// </summary>
		/// <returns>A new DbNewInstanceExpression with the specified type and arguments.</returns>
		/// <param name="instanceType">The type of the new instance.</param>
		/// <param name="arguments">Expressions that specify values of the new instances, interpreted according to the instance's type.</param>
		/// <exception cref="T:System.ArgumentNullException">instanceType or arguments is null, or arguments contains null.</exception>
		/// <exception cref="T:System.ArgumentException">arguments is empty or the result types of the contained expressions do not match the requirements of instanceType  (as explained in the remarks section).</exception>
		// Token: 0x060007DF RID: 2015 RVA: 0x00029A78 File Offset: 0x00027C78
		public static DbNewInstanceExpression New(this TypeUsage instanceType, params DbExpression[] arguments)
		{
			Check.NotNull<TypeUsage>(instanceType, "instanceType");
			return DbExpressionBuilder.NewInstance(instanceType, arguments);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00029A90 File Offset: 0x00027C90
		private static DbNewInstanceExpression NewInstance(TypeUsage instanceType, IEnumerable<DbExpression> arguments)
		{
			DbExpressionList dbExpressionList;
			TypeUsage typeUsage = ArgumentValidation.ValidateNew(instanceType, arguments, out dbExpressionList);
			return new DbNewInstanceExpression(typeUsage, dbExpressionList);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" /> that constructs a collection containing the specified elements. The type of the collection is based on the common type of the elements. If no common element type exists an exception is thrown.
		/// </summary>
		/// <returns>A new DbNewInstanceExpression with the specified collection type and arguments.</returns>
		/// <param name="elements">A list of expressions that provide the elements of the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">elements is null, or contains null.</exception>
		/// <exception cref="T:System.ArgumentException">elements is empty or contains expressions for which no common result type exists.</exception>
		// Token: 0x060007E1 RID: 2017 RVA: 0x00029AAE File Offset: 0x00027CAE
		public static DbNewInstanceExpression NewCollection(IEnumerable<DbExpression> elements)
		{
			return DbExpressionBuilder.CreateNewCollection(elements);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" /> that constructs a collection containing the specified elements. The type of the collection is based on the common type of the elements. If no common element type exists an exception is thrown.
		/// </summary>
		/// <returns>A new DbNewInstanceExpression with the specified collection type and arguments.</returns>
		/// <param name="elements">A list of expressions that provide the elements of the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">elements is null, or contains null..</exception>
		/// <exception cref="T:System.ArgumentException">elements is empty or contains expressions for which no common result type exists.</exception>
		// Token: 0x060007E2 RID: 2018 RVA: 0x00029AB6 File Offset: 0x00027CB6
		public static DbNewInstanceExpression NewCollection(params DbExpression[] elements)
		{
			Check.NotNull<DbExpression[]>(elements, "elements");
			return DbExpressionBuilder.CreateNewCollection(elements);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00029B28 File Offset: 0x00027D28
		[SuppressMessage("Microsoft.Usage", "CA2208:InstantiateArgumentExceptionsCorrectly")]
		private static DbNewInstanceExpression CreateNewCollection(IEnumerable<DbExpression> elements)
		{
			TypeUsage commonElementType = null;
			DbExpressionList dbExpressionList = ArgumentValidation.CreateExpressionList(elements, "elements", delegate(DbExpression exp, int idx)
			{
				if (commonElementType == null)
				{
					commonElementType = exp.ResultType;
				}
				else
				{
					commonElementType = TypeSemantics.GetCommonType(commonElementType, exp.ResultType);
				}
				if (commonElementType == null)
				{
					throw new ArgumentException(Strings.Cqt_Factory_NewCollectionInvalidCommonType, "collectionElements");
				}
			});
			TypeUsage typeUsage = DbExpressionBuilder.CreateCollectionResultType(commonElementType);
			return new DbNewInstanceExpression(typeUsage, dbExpressionList);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" /> that constructs an empty collection of the specified collection type.
		/// </summary>
		/// <returns>A new DbNewInstanceExpression with the specified collection type and an empty Arguments list.</returns>
		/// <param name="collectionType">The type metadata for the collection to create</param>
		/// <exception cref="T:System.ArgumentNullException">collectionType is null.</exception>
		/// <exception cref="T:System.ArgumentException">collectionType is not a collection type.</exception>
		// Token: 0x060007E4 RID: 2020 RVA: 0x00029B70 File Offset: 0x00027D70
		public static DbNewInstanceExpression NewEmptyCollection(this TypeUsage collectionType)
		{
			Check.NotNull<TypeUsage>(collectionType, "collectionType");
			DbExpressionList dbExpressionList;
			TypeUsage typeUsage = ArgumentValidation.ValidateNewEmptyCollection(collectionType, out dbExpressionList);
			return new DbNewInstanceExpression(typeUsage, dbExpressionList);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNewInstanceExpression" /> that produces a row with the specified named columns and the given values, specified as expressions.
		/// </summary>
		/// <returns>A new DbNewInstanceExpression that represents the construction of the row.</returns>
		/// <param name="columnValues">A list of string-DbExpression key-value pairs that defines the structure and values of the row.</param>
		/// <exception cref="T:System.ArgumentNullException">columnValues is null or contains an element with a null column name or expression.</exception>
		/// <exception cref="T:System.ArgumentException">columnValues is empty, or contains a duplicate or invalid column name.</exception>
		// Token: 0x060007E5 RID: 2021 RVA: 0x00029B9C File Offset: 0x00027D9C
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public static DbNewInstanceExpression NewRow(IEnumerable<KeyValuePair<string, DbExpression>> columnValues)
		{
			Check.NotNull<IEnumerable<KeyValuePair<string, DbExpression>>>(columnValues, "columnValues");
			DbExpressionList dbExpressionList;
			TypeUsage typeUsage = ArgumentValidation.ValidateNewRow(columnValues, out dbExpressionList);
			return new DbNewInstanceExpression(typeUsage, dbExpressionList);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" /> representing the retrieval of the specified property.
		/// </summary>
		/// <returns>A new DbPropertyExpression representing the property retrieval.</returns>
		/// <param name="instance">The instance from which to retrieve the property. May be null if the property is static.</param>
		/// <param name="propertyMetadata">Metadata for the property to retrieve.</param>
		/// <exception cref="T:System.ArgumentNullException">propertyMetadata is null or instance is null and the property is not static.</exception>
		// Token: 0x060007E6 RID: 2022 RVA: 0x00029BC5 File Offset: 0x00027DC5
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "required for this feature")]
		public static DbPropertyExpression Property(this DbExpression instance, EdmProperty propertyMetadata)
		{
			Check.NotNull<DbExpression>(instance, "instance");
			Check.NotNull<EdmProperty>(propertyMetadata, "propertyMetadata");
			return DbExpressionBuilder.PropertyFromMember(instance, propertyMetadata, "propertyMetadata");
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" /> representing the retrieval of the specified navigation property.
		/// </summary>
		/// <returns>A new DbPropertyExpression representing the navigation property retrieval.</returns>
		/// <param name="instance">The instance from which to retrieve the navigation property.</param>
		/// <param name="navigationProperty">Metadata for the navigation property to retrieve.</param>
		/// <exception cref="T:System.ArgumentNullException">navigationProperty or instance is null.</exception>
		// Token: 0x060007E7 RID: 2023 RVA: 0x00029BEB File Offset: 0x00027DEB
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "required for this feature")]
		public static DbPropertyExpression Property(this DbExpression instance, NavigationProperty navigationProperty)
		{
			Check.NotNull<DbExpression>(instance, "instance");
			Check.NotNull<NavigationProperty>(navigationProperty, "navigationProperty");
			return DbExpressionBuilder.PropertyFromMember(instance, navigationProperty, "navigationProperty");
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" /> representing the retrieval of the specified relationship end member.
		/// </summary>
		/// <returns>A new DbPropertyExpression representing the relationship end member retrieval.</returns>
		/// <param name="instance">The instance from which to retrieve the relationship end member.</param>
		/// <param name="relationshipEnd">Metadata for the relationship end member to retrieve.</param>
		/// <exception cref="T:System.ArgumentNullException">relationshipEnd is null or instance is null and the property is not static.</exception>
		// Token: 0x060007E8 RID: 2024 RVA: 0x00029C11 File Offset: 0x00027E11
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "required for this feature")]
		public static DbPropertyExpression Property(this DbExpression instance, RelationshipEndMember relationshipEnd)
		{
			Check.NotNull<DbExpression>(instance, "instance");
			Check.NotNull<RelationshipEndMember>(relationshipEnd, "relationshipEnd");
			return DbExpressionBuilder.PropertyFromMember(instance, relationshipEnd, "relationshipEnd");
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" /> representing the retrieval of the instance property with the specified name from the given instance.
		/// </summary>
		/// <returns>A new DbPropertyExpression that represents the property retrieval.</returns>
		/// <param name="instance">The instance from which to retrieve the property.</param>
		/// <param name="propertyName">The name of the property to retrieve.</param>
		/// <exception cref="T:System.ArgumentNullException">propertyName is null or instance is null and the property is not static.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">No property with the specified name is declared by the type of instance.</exception>
		// Token: 0x060007E9 RID: 2025 RVA: 0x00029C37 File Offset: 0x00027E37
		public static DbPropertyExpression Property(this DbExpression instance, string propertyName)
		{
			return DbExpressionBuilder.PropertyByName(instance, propertyName, false);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00029C44 File Offset: 0x00027E44
		private static DbPropertyExpression PropertyFromMember(DbExpression instance, EdmMember property, string propertyArgumentName)
		{
			ArgumentValidation.CheckMember(property, propertyArgumentName);
			if (instance == null)
			{
				throw new ArgumentException(Strings.Cqt_Property_InstanceRequiredForInstance, "instance");
			}
			TypeUsage typeUsage = TypeUsage.Create(property.DeclaringType);
			ArgumentValidation.RequireCompatibleType(instance, typeUsage, "instance");
			return new DbPropertyExpression(Helper.GetModelTypeUsage(property), property, instance);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00029C90 File Offset: 0x00027E90
		private static DbPropertyExpression PropertyByName(DbExpression instance, string propertyName, bool ignoreCase)
		{
			Check.NotNull<DbExpression>(instance, "instance");
			Check.NotNull<string>(propertyName, "propertyName");
			EdmMember edmMember;
			TypeUsage typeUsage = ArgumentValidation.ValidateProperty(instance, propertyName, ignoreCase, out edmMember);
			return new DbPropertyExpression(typeUsage, edmMember, instance);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSetClause" /> representing setting a property to a value.
		/// </summary>
		/// <param name="property">The property to be set.</param>
		/// <param name="value">The value to set the property to.</param>
		/// <returns>The newly created set clause.</returns>
		// Token: 0x060007EC RID: 2028 RVA: 0x00029CC8 File Offset: 0x00027EC8
		public static DbSetClause SetClause(DbExpression property, DbExpression value)
		{
			Check.NotNull<DbExpression>(property, "property");
			Check.NotNull<DbExpression>(value, "value");
			return new DbSetClause(property, value);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00029CEC File Offset: 0x00027EEC
		private static string ExtractAlias(MethodInfo method)
		{
			string[] array = DbExpressionBuilder.ExtractAliases(method);
			return array[0];
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00029D10 File Offset: 0x00027F10
		internal static string[] ExtractAliases(MethodInfo method)
		{
			ParameterInfo[] parameters = method.GetParameters();
			int num;
			int num2;
			if (method.IsStatic && typeof(Closure) == parameters[0].ParameterType)
			{
				num = 1;
				num2 = parameters.Length - 1;
			}
			else
			{
				num = 0;
				num2 = parameters.Length;
			}
			string[] array = new string[num2];
			bool flag = parameters.Skip<ParameterInfo>(num).Any<ParameterInfo>((ParameterInfo p) => p.Name == null);
			for (int i = num; i < parameters.Length; i++)
			{
				array[i - num] = (flag ? DbExpressionBuilder._bindingAliases.Next() : parameters[i].Name);
			}
			return array;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00029DBC File Offset: 0x00027FBC
		private static DbExpressionBinding ConvertToBinding<TResult>(DbExpression source, Func<DbExpression, TResult> argument, out TResult argumentResult)
		{
			string text = DbExpressionBuilder.ExtractAlias(argument.Method);
			DbExpressionBinding dbExpressionBinding = source.BindAs(text);
			argumentResult = argument(dbExpressionBinding.Variable);
			return dbExpressionBinding;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00029DF0 File Offset: 0x00027FF0
		private static DbExpressionBinding[] ConvertToBinding(DbExpression left, DbExpression right, Func<DbExpression, DbExpression, DbExpression> argument, out DbExpression argumentExp)
		{
			string[] array = DbExpressionBuilder.ExtractAliases(argument.Method);
			DbExpressionBinding dbExpressionBinding = left.BindAs(array[0]);
			DbExpressionBinding dbExpressionBinding2 = right.BindAs(array[1]);
			argumentExp = argument(dbExpressionBinding.Variable, dbExpressionBinding2.Variable);
			return new DbExpressionBinding[] { dbExpressionBinding, dbExpressionBinding2 };
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00029E54 File Offset: 0x00028054
		internal static List<KeyValuePair<string, TRequired>> TryGetAnonymousTypeValues<TInstance, TRequired>(object instance)
		{
			IEnumerable<PropertyInfo> instanceProperties = typeof(TInstance).GetInstanceProperties();
			if (typeof(TInstance).BaseType() != typeof(object) || instanceProperties.Any<PropertyInfo>((PropertyInfo p) => !p.IsPublic()))
			{
				return null;
			}
			List<KeyValuePair<string, TRequired>> list = null;
			foreach (PropertyInfo propertyInfo in instanceProperties.Where<PropertyInfo>((PropertyInfo p) => p.IsPublic()))
			{
				if (!propertyInfo.CanRead || !typeof(TRequired).IsAssignableFrom(propertyInfo.PropertyType))
				{
					return null;
				}
				if (list == null)
				{
					list = new List<KeyValuePair<string, TRequired>>();
				}
				list.Add(new KeyValuePair<string, TRequired>(propertyInfo.Name, (TRequired)((object)propertyInfo.GetValue(instance, null))));
			}
			return list;
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00029F44 File Offset: 0x00028144
		private static bool TryResolveToConstant(Type type, object value, out DbExpression constantOrNullExpression)
		{
			constantOrNullExpression = null;
			Type type2 = type;
			if (type.IsGenericType() && typeof(Nullable<>).Equals(type.GetGenericTypeDefinition()))
			{
				type2 = type.GetGenericArguments()[0];
			}
			PrimitiveTypeKind primitiveTypeKind;
			if (ClrProviderManifest.TryGetPrimitiveTypeKind(type2, out primitiveTypeKind))
			{
				TypeUsage literalTypeUsage = TypeHelpers.GetLiteralTypeUsage(primitiveTypeKind);
				if (value == null)
				{
					constantOrNullExpression = literalTypeUsage.Null();
				}
				else
				{
					constantOrNullExpression = literalTypeUsage.Constant(value);
				}
			}
			return constantOrNullExpression != null;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00029FB0 File Offset: 0x000281B0
		private static DbExpression ResolveToExpression<TArgument>(TArgument argument)
		{
			object obj = argument;
			DbExpression dbExpression;
			if (DbExpressionBuilder.TryResolveToConstant(typeof(TArgument), obj, out dbExpression))
			{
				return dbExpression;
			}
			if (obj == null)
			{
				return null;
			}
			if (typeof(DbExpression).IsAssignableFrom(typeof(TArgument)))
			{
				return (DbExpression)obj;
			}
			if (typeof(Row).Equals(typeof(TArgument)))
			{
				return ((Row)obj).ToExpression();
			}
			List<KeyValuePair<string, DbExpression>> list = DbExpressionBuilder.TryGetAnonymousTypeValues<TArgument, DbExpression>(obj);
			if (list != null)
			{
				return DbExpressionBuilder.NewRow(list);
			}
			throw new NotSupportedException(Strings.Cqt_Factory_MethodResultTypeNotSupported(typeof(TArgument).FullName));
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002A054 File Offset: 0x00028254
		private static DbApplyExpression CreateApply(DbExpression source, Func<DbExpression, KeyValuePair<string, DbExpression>> apply, Func<DbExpressionBinding, DbExpressionBinding, DbApplyExpression> resultBuilder)
		{
			KeyValuePair<string, DbExpression> keyValuePair;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<KeyValuePair<string, DbExpression>>(source, apply, out keyValuePair);
			DbExpressionBinding dbExpressionBinding2 = keyValuePair.Value.BindAs(keyValuePair.Key);
			return resultBuilder(dbExpressionBinding, dbExpressionBinding2);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbQuantifierExpression" /> that determines whether the given predicate holds for all elements of the input set.
		/// </summary>
		/// <returns>A new DbQuantifierExpression that represents the All operation.</returns>
		/// <param name="source">An expression that specifies the input set.</param>
		/// <param name="predicate">A method representing a predicate to evaluate for each member of the input set.    This method must produce an expression with a Boolean result type that provides the predicate logic.</param>
		/// <exception cref="T:System.ArgumentNullException">source or predicate is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by predicate is null.</exception>
		/// <exception cref="T:System.ArgumentException">source  does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by Predicate  does not have a Boolean result type.</exception>
		// Token: 0x060007F5 RID: 2037 RVA: 0x0002A088 File Offset: 0x00028288
		public static DbQuantifierExpression All(this DbExpression source, Func<DbExpression, DbExpression> predicate)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(predicate, "predicate");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(source, predicate, out dbExpression);
			return dbExpressionBinding.All(dbExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that determines whether the specified set argument is non-empty.
		/// </summary>
		/// <returns>
		/// A new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNotExpression" /> applied to a new
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsEmptyExpression" />
		/// with the specified argument.
		/// </returns>
		/// <param name="source">An expression that specifies the input set.</param>
		/// <exception cref="T:System.ArgumentNullException">source is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		// Token: 0x060007F6 RID: 2038 RVA: 0x0002A0BE File Offset: 0x000282BE
		public static DbExpression Any(this DbExpression source)
		{
			return source.Exists();
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that determines whether the specified set argument is non-empty.
		/// </summary>
		/// <returns>
		/// A new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbNotExpression" /> applied to a new
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbIsEmptyExpression" />
		/// with the specified argument.
		/// </returns>
		/// <param name="argument">An expression that specifies the input set.</param>
		/// <exception cref="T:System.ArgumentNullException">argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a collection result type.</exception>
		// Token: 0x060007F7 RID: 2039 RVA: 0x0002A0C6 File Offset: 0x000282C6
		public static DbExpression Exists(this DbExpression argument)
		{
			return argument.IsEmpty().Not();
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbQuantifierExpression" /> that determines whether the given predicate holds for any element of the input set.
		/// </summary>
		/// <returns>A new DbQuantifierExpression that represents the Any operation.</returns>
		/// <param name="source">An expression that specifies the input set.</param>
		/// <param name="predicate">A method representing the predicate to evaluate for each member of the input set. This method must produce an expression with a Boolean result type that provides the predicate logic.</param>
		/// <exception cref="T:System.ArgumentNullException">source or predicate is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by predicate is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by predicate does not have a Boolean result type.</exception>
		// Token: 0x060007F8 RID: 2040 RVA: 0x0002A0D4 File Offset: 0x000282D4
		public static DbQuantifierExpression Any(this DbExpression source, Func<DbExpression, DbExpression> predicate)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(predicate, "predicate");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(source, predicate, out dbExpression);
			return dbExpressionBinding.Any(dbExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" /> that evaluates the given apply expression once for each element of a given input set, producing a collection of rows with corresponding input and apply columns. Rows for which apply evaluates to an empty set are not included.
		/// </summary>
		/// <returns>
		/// An new DbApplyExpression with the specified input and apply bindings and an
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// of CrossApply.
		/// </returns>
		/// <param name="source">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the input set.
		/// </param>
		/// <param name="apply">A method that specifies the logic to evaluate once for each member of the input set. </param>
		/// <exception cref="T:System.ArgumentNullException">source or apply is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentNullException">The result of apply contains a name or expression that is null.</exception>
		/// <exception cref="T:System.ArgumentException">The result of apply contains a name or expression that is not valid in an expression binding.</exception>
		// Token: 0x060007F9 RID: 2041 RVA: 0x0002A10A File Offset: 0x0002830A
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public static DbApplyExpression CrossApply(this DbExpression source, Func<DbExpression, KeyValuePair<string, DbExpression>> apply)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, KeyValuePair<string, DbExpression>>>(apply, "apply");
			return DbExpressionBuilder.CreateApply(source, apply, new Func<DbExpressionBinding, DbExpressionBinding, DbApplyExpression>(DbExpressionBuilder.CrossApply));
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" /> that evaluates the given apply expression once for each element of a given input set, producing a collection of rows with corresponding input and apply columns. Rows for which apply evaluates to an empty set have an apply column value of null.
		/// </summary>
		/// <returns>
		/// An new DbApplyExpression with the specified input and apply bindings and an
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// of OuterApply.
		/// </returns>
		/// <param name="source">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the input set.
		/// </param>
		/// <param name="apply">A method that specifies the logic to evaluate once for each member of the input set.</param>
		/// <exception cref="T:System.ArgumentNullException">source or apply is null.</exception>
		/// <exception cref="T:System.ArgumentException">Source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentNullException">The result of apply contains a name or expression that is null.</exception>
		/// <exception cref="T:System.ArgumentException">The result of apply contains a name or expression that is not valid in an expression binding.</exception>
		// Token: 0x060007FA RID: 2042 RVA: 0x0002A137 File Offset: 0x00028337
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public static DbApplyExpression OuterApply(this DbExpression source, Func<DbExpression, KeyValuePair<string, DbExpression>> apply)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, KeyValuePair<string, DbExpression>>>(apply, "apply");
			return DbExpressionBuilder.CreateApply(source, apply, new Func<DbExpressionBinding, DbExpressionBinding, DbApplyExpression>(DbExpressionBuilder.OuterApply));
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" /> that joins the sets specified by the left and right expressions, on the specified join condition, using FullOuterJoin as the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// .
		/// </summary>
		/// <returns>
		/// A new DbJoinExpression, with an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" /> of FullOuterJoin, that represents the full outer join operation applied to the left and right input sets under the given join condition.
		/// </returns>
		/// <param name="left">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the left set argument.
		/// </param>
		/// <param name="right">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the right set argument.
		/// </param>
		/// <param name="joinCondition"> A method representing the condition on which to join. This method must produce an expression with a Boolean result type that provides the logic of the join condition.</param>
		/// <exception cref="T:System.ArgumentNullException">left, right or joinCondition is null.</exception>
		/// <exception cref="T:System.ArgumentException">left or right does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by joinCondition is null.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by joinCondition does not have a Boolean result type.</exception>
		// Token: 0x060007FB RID: 2043 RVA: 0x0002A164 File Offset: 0x00028364
		public static DbJoinExpression FullOuterJoin(this DbExpression left, DbExpression right, Func<DbExpression, DbExpression, DbExpression> joinCondition)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			Check.NotNull<Func<DbExpression, DbExpression, DbExpression>>(joinCondition, "joinCondition");
			DbExpression dbExpression;
			DbExpressionBinding[] array = DbExpressionBuilder.ConvertToBinding(left, right, joinCondition, out dbExpression);
			return array[0].FullOuterJoin(array[1], dbExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" /> that joins the sets specified by the left and right expressions, on the specified join condition, using InnerJoin as the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// .
		/// </summary>
		/// <returns>
		/// A new DbJoinExpression, with an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" /> of InnerJoin, that represents the inner join operation applied to the left and right input sets under the given join condition.
		/// </returns>
		/// <param name="left">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the left set argument.
		/// </param>
		/// <param name="right">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the right set argument.
		/// </param>
		/// <param name="joinCondition">A method representing the condition on which to join. This method must produce an expression with a Boolean result type that provides the logic of the join condition.</param>
		/// <exception cref="T:System.ArgumentNullException">left, right or joinCondition is null.</exception>
		/// <exception cref="T:System.ArgumentException">left or right does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by joinCondition is null.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by joinCondition does not have a Boolean result type.</exception>
		// Token: 0x060007FC RID: 2044 RVA: 0x0002A1AC File Offset: 0x000283AC
		public static DbJoinExpression InnerJoin(this DbExpression left, DbExpression right, Func<DbExpression, DbExpression, DbExpression> joinCondition)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			Check.NotNull<Func<DbExpression, DbExpression, DbExpression>>(joinCondition, "joinCondition");
			DbExpression dbExpression;
			DbExpressionBinding[] array = DbExpressionBuilder.ConvertToBinding(left, right, joinCondition, out dbExpression);
			return array[0].InnerJoin(array[1], dbExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" /> that joins the sets specified by the left and right expressions, on the specified join condition, using LeftOuterJoin as the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// .
		/// </summary>
		/// <returns>
		/// A new DbJoinExpression, with an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" /> of LeftOuterJoin, that represents the left outer join operation applied to the left and right input sets under the given join condition.
		/// </returns>
		/// <param name="left">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the left set argument.
		/// </param>
		/// <param name="right">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the right set argument.
		/// </param>
		/// <param name="joinCondition">A method representing the condition on which to join. This method must produce an expression with a Boolean result type that provides the logic of the join condition.</param>
		/// <exception cref="T:System.ArgumentNullException">left, right or joinCondition is null.</exception>
		/// <exception cref="T:System.ArgumentException">left or right does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by joinCondition is null.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by joinCondition does not have a Boolean result type.</exception>
		// Token: 0x060007FD RID: 2045 RVA: 0x0002A1F4 File Offset: 0x000283F4
		public static DbJoinExpression LeftOuterJoin(this DbExpression left, DbExpression right, Func<DbExpression, DbExpression, DbExpression> joinCondition)
		{
			Check.NotNull<DbExpression>(left, "left");
			Check.NotNull<DbExpression>(right, "right");
			Check.NotNull<Func<DbExpression, DbExpression, DbExpression>>(joinCondition, "joinCondition");
			DbExpression dbExpression;
			DbExpressionBinding[] array = DbExpressionBuilder.ConvertToBinding(left, right, joinCondition, out dbExpression);
			return array[0].LeftOuterJoin(array[1], dbExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbJoinExpression" /> that joins the sets specified by the outer and inner expressions, on an equality condition between the specified outer and inner keys, using InnerJoin as the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// .
		/// </summary>
		/// <returns>
		/// A new DbJoinExpression, with an <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" /> of InnerJoin, that represents the inner join operation applied to the left and right input sets under a join condition that compares the outer and inner key values for equality.
		/// </returns>
		/// <param name="outer">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the outer set argument.
		/// </param>
		/// <param name="inner">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the inner set argument.
		/// </param>
		/// <param name="outerKey">A method that specifies how the outer key value should be derived from an element of the outer set.</param>
		/// <param name="innerKey">A method that specifies how the inner key value should be derived from an element of the inner set.</param>
		/// <exception cref="T:System.ArgumentNullException">outer, inner, outerKey or innerKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">outer or inner does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by outerKey or innerKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">The expressions produced by outerKey and innerKey are not comparable for equality.</exception>
		// Token: 0x060007FE RID: 2046 RVA: 0x0002A23C File Offset: 0x0002843C
		public static DbJoinExpression Join(this DbExpression outer, DbExpression inner, Func<DbExpression, DbExpression> outerKey, Func<DbExpression, DbExpression> innerKey)
		{
			Check.NotNull<DbExpression>(outer, "outer");
			Check.NotNull<DbExpression>(inner, "inner");
			Check.NotNull<Func<DbExpression, DbExpression>>(outerKey, "outerKey");
			Check.NotNull<Func<DbExpression, DbExpression>>(innerKey, "innerKey");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(outer, outerKey, out dbExpression);
			DbExpression dbExpression2;
			DbExpressionBinding dbExpressionBinding2 = DbExpressionBuilder.ConvertToBinding<DbExpression>(inner, innerKey, out dbExpression2);
			DbExpression dbExpression3 = dbExpression.Equal(dbExpression2);
			return dbExpressionBinding.InnerJoin(dbExpressionBinding2, dbExpression3);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" /> that projects the specified selector over the sets specified by the outer and inner expressions, joined on an equality condition between the specified outer and inner keys, using InnerJoin as the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// .
		/// </summary>
		/// <returns>
		/// A new DbProjectExpression with the specified selector as its projection, and a new DbJoinExpression as its input. The input DbJoinExpression is created with an
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// of InnerJoin, that represents the inner join operation applied to the left and right input sets under a join condition that compares the outer and inner key values for equality.
		/// </returns>
		/// <param name="outer">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the outer set argument.
		/// </param>
		/// <param name="inner">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the inner set argument.
		/// </param>
		/// <param name="outerKey">A method that specifies how the outer key value should be derived from an element of the outer set.</param>
		/// <param name="innerKey">A method that specifies how the inner key value should be derived from an element of the inner set.</param>
		/// <param name="selector">
		/// A method that specifies how an element of the result set should be derived from elements of the inner and outer sets. This method must produce an instance of a type that is compatible with Join and can be resolved into a
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />
		/// . Compatibility requirements for  TSelector  are described in remarks.
		/// </param>
		/// <typeparam name="TSelector">The type of the  selector .</typeparam>
		/// <exception cref="T:System.ArgumentNullException">outer, inner, outerKey, innerKey or selector is null.</exception>
		/// <exception cref="T:System.ArgumentException">outer or inner does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by outerKey or innerKey is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The result of selector is null after conversion to DbExpression.</exception>
		/// <exception cref="T:System.ArgumentException">The expressions produced by outerKey and innerKey is not comparable for equality.</exception>
		/// <exception cref="T:System.ArgumentException">The result of Selector is not compatible with SelectMany.</exception>
		// Token: 0x060007FF RID: 2047 RVA: 0x0002A2A0 File Offset: 0x000284A0
		public static DbProjectExpression Join<TSelector>(this DbExpression outer, DbExpression inner, Func<DbExpression, DbExpression> outerKey, Func<DbExpression, DbExpression> innerKey, Func<DbExpression, DbExpression, TSelector> selector)
		{
			Check.NotNull<Func<DbExpression, DbExpression, TSelector>>(selector, "selector");
			DbJoinExpression dbJoinExpression = outer.Join(inner, outerKey, innerKey);
			DbExpressionBinding dbExpressionBinding = dbJoinExpression.Bind();
			DbExpression dbExpression = dbExpressionBinding.Variable.Property(dbJoinExpression.Left.VariableName);
			DbExpression dbExpression2 = dbExpressionBinding.Variable.Property(dbJoinExpression.Right.VariableName);
			TSelector tselector = selector(dbExpression, dbExpression2);
			DbExpression dbExpression3 = DbExpressionBuilder.ResolveToExpression<TSelector>(tselector);
			return dbExpressionBinding.Project(dbExpression3);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that sorts the given input set by the specified sort key, with ascending sort order and default collation.
		/// </summary>
		/// <returns>A new DbSortExpression that represents the order-by operation.</returns>
		/// <param name="source">An expression that specifies the input set.</param>
		/// <param name="sortKey">A method that specifies how to derive the sort key expression given a member of the input set. This method must produce an expression with an order-comparable result type that provides the sort key definition. </param>
		/// <exception cref="T:System.ArgumentNullException">source or sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by sortKey does not have an order-comparable result type.</exception>
		// Token: 0x06000800 RID: 2048 RVA: 0x0002A318 File Offset: 0x00028518
		public static DbSortExpression OrderBy(this DbExpression source, Func<DbExpression, DbExpression> sortKey)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(sortKey, "sortKey");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(source, sortKey, out dbExpression);
			DbSortClause dbSortClause = dbExpression.ToSortClause();
			return dbExpressionBinding.Sort(new DbSortClause[] { dbSortClause });
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that sorts the given input set by the specified sort key, with ascending sort order and the specified collation.
		/// </summary>
		/// <returns>A new DbSortExpression that represents the order-by operation.</returns>
		/// <param name="source">An expression that specifies the input set.</param>
		/// <param name="sortKey">A method that specifies how to derive the sort key expression given a member of the input set. This method must produce an expression with an order-comparable result type that provides the sort key definition. </param>
		/// <param name="collation">The collation to sort under.</param>
		/// <exception cref="T:System.ArgumentNullException">source, sortKey or collation is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by sortKey  does not have an order-comparable string result type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">collation is empty or contains only space characters.</exception>
		// Token: 0x06000801 RID: 2049 RVA: 0x0002A360 File Offset: 0x00028560
		public static DbSortExpression OrderBy(this DbExpression source, Func<DbExpression, DbExpression> sortKey, string collation)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(sortKey, "sortKey");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(source, sortKey, out dbExpression);
			DbSortClause dbSortClause = dbExpression.ToSortClause(collation);
			return dbExpressionBinding.Sort(new DbSortClause[] { dbSortClause });
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that sorts the given input set by the specified sort key, with descending sort order and default collation.
		/// </summary>
		/// <returns>A new DbSortExpression that represents the order-by operation.</returns>
		/// <param name="source">An expression that specifies the input set.</param>
		/// <param name="sortKey">A method that specifies how to derive the sort key expression given a member of the input set. This method must produce an expression with an order-comparable result type that provides the sort key definition. </param>
		/// <exception cref="T:System.ArgumentNullException">source or sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by sortKey does not have an order-comparable result type.</exception>
		// Token: 0x06000802 RID: 2050 RVA: 0x0002A3AC File Offset: 0x000285AC
		public static DbSortExpression OrderByDescending(this DbExpression source, Func<DbExpression, DbExpression> sortKey)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(sortKey, "sortKey");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(source, sortKey, out dbExpression);
			DbSortClause dbSortClause = dbExpression.ToSortClauseDescending();
			return dbExpressionBinding.Sort(new DbSortClause[] { dbSortClause });
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that sorts the given input set by the specified sort key, with descending sort order and the specified collation.
		/// </summary>
		/// <returns>A new DbSortExpression that represents the order-by operation.</returns>
		/// <param name="source">An expression that specifies the input set.</param>
		/// <param name="sortKey">A method that specifies how to derive the sort key expression given a member of the input set. This method must produce an expression with an order-comparable result type that provides the sort key definition. </param>
		/// <param name="collation">The collation to sort under.</param>
		/// <exception cref="T:System.ArgumentNullException">source, sortKey or collation is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by sortKey does not have an order-comparable string result type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">collation is empty or contains only space characters.</exception>
		// Token: 0x06000803 RID: 2051 RVA: 0x0002A3F4 File Offset: 0x000285F4
		public static DbSortExpression OrderByDescending(this DbExpression source, Func<DbExpression, DbExpression> sortKey, string collation)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(sortKey, "sortKey");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(source, sortKey, out dbExpression);
			DbSortClause dbSortClause = dbExpression.ToSortClauseDescending(collation);
			return dbExpressionBinding.Sort(new DbSortClause[] { dbSortClause });
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" /> that selects the specified expression over the given input set.
		/// </summary>
		/// <returns>A new DbProjectExpression that represents the select operation.</returns>
		/// <param name="source">An expression that specifies the input set.</param>
		/// <param name="projection">
		/// A method that specifies how to derive the projected expression given a member of the input set. This method must produce an instance of a type that is compatible with Select and can be resolved into a
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />
		/// . Compatibility requirements for  TProjection  are described in remarks.
		/// </param>
		/// <typeparam name="TProjection">The method result type of projection.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">source or projection is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The result of projection is null.</exception>
		// Token: 0x06000804 RID: 2052 RVA: 0x0002A440 File Offset: 0x00028640
		public static DbProjectExpression Select<TProjection>(this DbExpression source, Func<DbExpression, TProjection> projection)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, TProjection>>(projection, "projection");
			TProjection tprojection;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<TProjection>(source, projection, out tprojection);
			DbExpression dbExpression = DbExpressionBuilder.ResolveToExpression<TProjection>(tprojection);
			return dbExpressionBinding.Project(dbExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" /> that evaluates the given apply expression once for each element of a given input set, producing a collection of rows with corresponding input and apply columns. Rows for which apply evaluates to an empty set are not included. A
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" />
		/// is then created that selects the apply column from each row, producing the overall collection of apply results.
		/// </summary>
		/// <returns>
		/// An new DbProjectExpression that selects the apply column from a new DbApplyExpression with the specified input and apply bindings and an
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// of CrossApply.
		/// </returns>
		/// <param name="source">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the input set.
		/// </param>
		/// <param name="apply">A method that represents the logic to evaluate once for each member of the input set.</param>
		/// <exception cref="T:System.ArgumentNullException">source or apply is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by apply is null.</exception>
		/// <exception cref="T:System.ArgumentException">source  does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by apply does not have a collection type.</exception>
		// Token: 0x06000805 RID: 2053 RVA: 0x0002A480 File Offset: 0x00028680
		public static DbProjectExpression SelectMany(this DbExpression source, Func<DbExpression, DbExpression> apply)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(apply, "apply");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(source, apply, out dbExpression);
			DbExpressionBinding dbExpressionBinding2 = dbExpression.Bind();
			DbApplyExpression dbApplyExpression = dbExpressionBinding.CrossApply(dbExpressionBinding2);
			DbExpressionBinding dbExpressionBinding3 = dbApplyExpression.Bind();
			return dbExpressionBinding3.Project(dbExpressionBinding3.Variable.Property(dbExpressionBinding2.VariableName));
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbApplyExpression" /> that evaluates the given apply expression once for each element of a given input set, producing a collection of rows with corresponding input and apply columns. Rows for which apply evaluates to an empty set are not included. A
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbProjectExpression" />
		/// is then created that selects the specified selector over each row, producing the overall collection of results.
		/// </summary>
		/// <returns>
		/// An new DbProjectExpression that selects the result of the given selector from a new DbApplyExpression with the specified input and apply bindings and an
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionKind" />
		/// of CrossApply.
		/// </returns>
		/// <param name="source">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that specifies the input set.
		/// </param>
		/// <param name="apply">A method that represents the logic to evaluate once for each member of the input set. </param>
		/// <param name="selector">
		/// A method that specifies how an element of the result set should be derived given an element of the input and apply sets. This method must produce an instance of a type that is compatible with SelectMany and can be resolved into a
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />
		/// . Compatibility requirements for  TSelector  are described in remarks.
		/// </param>
		/// <typeparam name="TSelector">The method result type of selector.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">source, apply or selector is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by apply is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The result of selector is null on conversion to DbExpression.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by apply does not have a collection type. does not have a collection type. </exception>
		// Token: 0x06000806 RID: 2054 RVA: 0x0002A4E0 File Offset: 0x000286E0
		public static DbProjectExpression SelectMany<TSelector>(this DbExpression source, Func<DbExpression, DbExpression> apply, Func<DbExpression, DbExpression, TSelector> selector)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(apply, "apply");
			Check.NotNull<Func<DbExpression, DbExpression, TSelector>>(selector, "selector");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(source, apply, out dbExpression);
			DbExpressionBinding dbExpressionBinding2 = dbExpression.Bind();
			DbApplyExpression dbApplyExpression = dbExpressionBinding.CrossApply(dbExpressionBinding2);
			DbExpressionBinding dbExpressionBinding3 = dbApplyExpression.Bind();
			DbExpression dbExpression2 = dbExpressionBinding3.Variable.Property(dbExpressionBinding.VariableName);
			DbExpression dbExpression3 = dbExpressionBinding3.Variable.Property(dbExpressionBinding2.VariableName);
			TSelector tselector = selector(dbExpression2, dbExpression3);
			DbExpression dbExpression4 = DbExpressionBuilder.ResolveToExpression<TSelector>(tselector);
			return dbExpressionBinding3.Project(dbExpression4);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSkipExpression" /> that skips the specified number of elements from the given sorted input set.
		/// </summary>
		/// <returns>A new DbSkipExpression that represents the skip operation.</returns>
		/// <param name="argument">
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that specifies the sorted input set.
		/// </param>
		/// <param name="count">An expression the specifies how many elements of the ordered set to skip.</param>
		/// <exception cref="T:System.ArgumentNullException">argument or count is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// count is not <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbConstantExpression" /> or
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbParameterReferenceExpression" />
		/// or has a result type that is not equal or promotable to a 64-bit integer type.
		/// </exception>
		// Token: 0x06000807 RID: 2055 RVA: 0x0002A578 File Offset: 0x00028778
		public static DbSkipExpression Skip(this DbSortExpression argument, DbExpression count)
		{
			Check.NotNull<DbSortExpression>(argument, "argument");
			return argument.Input.Skip(argument.SortOrder, count);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbLimitExpression" /> that restricts the number of elements in the Argument collection to the specified count Limit value. Tied results are not included in the output.
		/// </summary>
		/// <returns>A new DbLimitExpression with the specified argument and count limit values that does not include tied results.</returns>
		/// <param name="argument">An expression that specifies the input collection.</param>
		/// <param name="count">An expression that specifies the limit value.</param>
		/// <exception cref="T:System.ArgumentNullException">argument or count is null.</exception>
		/// <exception cref="T:System.ArgumentException">argument does not have a collection result type, count does not have a result type that is equal or promotable to a 64-bit integer type.</exception>
		// Token: 0x06000808 RID: 2056 RVA: 0x0002A598 File Offset: 0x00028798
		public static DbLimitExpression Take(this DbExpression argument, DbExpression count)
		{
			Check.NotNull<DbExpression>(argument, "argument");
			Check.NotNull<DbExpression>(count, "count");
			return argument.Limit(count);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0002A5BC File Offset: 0x000287BC
		private static DbSortExpression CreateThenBy(DbSortExpression source, Func<DbExpression, DbExpression> sortKey, bool ascending, string collation, bool useCollation)
		{
			DbExpression dbExpression = sortKey(source.Input.Variable);
			DbSortClause dbSortClause;
			if (useCollation)
			{
				dbSortClause = (ascending ? dbExpression.ToSortClause(collation) : dbExpression.ToSortClauseDescending(collation));
			}
			else
			{
				dbSortClause = (ascending ? dbExpression.ToSortClause() : dbExpression.ToSortClauseDescending());
			}
			List<DbSortClause> list = new List<DbSortClause>(source.SortOrder.Count + 1);
			list.AddRange(source.SortOrder);
			list.Add(dbSortClause);
			return source.Input.Sort(list);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that with a sort order that includes the sort order of the given order input set together with the specified sort key in ascending sort order and  with default collation.
		/// </summary>
		/// <returns>A new DbSortExpression that represents the new overall order-by operation.</returns>
		/// <param name="source">A DbSortExpression that specifies the ordered input set.</param>
		/// <param name="sortKey">A method that specifies how to derive the additional sort key expression given a member of the input set. This method must produce an expression with an order-comparable result type that provides the sort key definition.</param>
		/// <exception cref="T:System.ArgumentNullException">source or sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">sortKey does not have an order-comparable result type.</exception>
		// Token: 0x0600080A RID: 2058 RVA: 0x0002A639 File Offset: 0x00028839
		public static DbSortExpression ThenBy(this DbSortExpression source, Func<DbExpression, DbExpression> sortKey)
		{
			Check.NotNull<DbSortExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(sortKey, "sortKey");
			return DbExpressionBuilder.CreateThenBy(source, sortKey, true, null, false);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that with a sort order that includes the sort order of the given order input set together with the specified sort key in ascending sort order and  with the specified collation.
		/// </summary>
		/// <returns>A new DbSortExpression that represents the new overall order-by operation.</returns>
		/// <param name="source">A DbSortExpression that specifies the ordered input set.</param>
		/// <param name="sortKey">A method that specifies how to derive the additional sort key expression given a member of the input set. This method must produce an expression with an order-comparable result type that provides the sort key definition. </param>
		/// <param name="collation">The collation to sort under.</param>
		/// <exception cref="T:System.ArgumentNullException">source, sortKey or collation is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by sortKey does not have an order-comparable string result type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">collation is empty or contains only space characters.</exception>
		// Token: 0x0600080B RID: 2059 RVA: 0x0002A65D File Offset: 0x0002885D
		public static DbSortExpression ThenBy(this DbSortExpression source, Func<DbExpression, DbExpression> sortKey, string collation)
		{
			Check.NotNull<DbSortExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(sortKey, "sortKey");
			return DbExpressionBuilder.CreateThenBy(source, sortKey, true, collation, true);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that with a sort order that includes the sort order of the given order input set together with the specified sort key in descending sort order and  with default collation.
		/// </summary>
		/// <returns>A new DbSortExpression that represents the new overall order-by operation.</returns>
		/// <param name="source">A DbSortExpression that specifies the ordered input set.</param>
		/// <param name="sortKey">A method that specifies how to derive the additional sort key expression given a member of the input set. This method must produce an expression with an order-comparable result type that provides the sort key definition.</param>
		/// <exception cref="T:System.ArgumentNullException">source or sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by sortKey does not have an order-comparable result type.</exception>
		// Token: 0x0600080C RID: 2060 RVA: 0x0002A681 File Offset: 0x00028881
		public static DbSortExpression ThenByDescending(this DbSortExpression source, Func<DbExpression, DbExpression> sortKey)
		{
			Check.NotNull<DbSortExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(sortKey, "sortKey");
			return DbExpressionBuilder.CreateThenBy(source, sortKey, false, null, false);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbSortExpression" /> that with a sort order that includes the sort order of the given order input set together with the specified sort key in descending sort order and  with the specified collation.
		/// </summary>
		/// <returns>A new DbSortExpression that represents the new overall order-by operation.</returns>
		/// <param name="source">A DbSortExpression that specifies the ordered input set.</param>
		/// <param name="sortKey">A method that specifies how to derive the additional sort key expression given a member of the input set. This method must produce an expression with an order-comparable result type that provides the sort key definition.</param>
		/// <param name="collation">The collation to sort under.</param>
		/// <exception cref="T:System.ArgumentNullException">source, sortKey or collation is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by sortKey is null.</exception>
		/// <exception cref="T:System.ArgumentException">source does not have a collection result type.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by sortKey does not have an order-comparable string result type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">collation is empty or contains only space characters.</exception>
		// Token: 0x0600080D RID: 2061 RVA: 0x0002A6A5 File Offset: 0x000288A5
		public static DbSortExpression ThenByDescending(this DbSortExpression source, Func<DbExpression, DbExpression> sortKey, string collation)
		{
			Check.NotNull<DbSortExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(sortKey, "sortKey");
			return DbExpressionBuilder.CreateThenBy(source, sortKey, false, collation, true);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFilterExpression" /> that filters the elements in the given input set using the specified predicate.
		/// </summary>
		/// <returns>A new DbQuantifierExpression that represents the Any operation.</returns>
		/// <param name="source">An expression that specifies the input set.</param>
		/// <param name="predicate">A method representing the predicate to evaluate for each member of the input set.    This method must produce an expression with a Boolean result type that provides the predicate logic.</param>
		/// <exception cref="T:System.ArgumentNullException">source or predicate is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">The expression produced by predicate is null.</exception>
		/// <exception cref="T:System.ArgumentException">The expression produced by predicate does not have a Boolean result type.</exception>
		// Token: 0x0600080E RID: 2062 RVA: 0x0002A6CC File Offset: 0x000288CC
		public static DbFilterExpression Where(this DbExpression source, Func<DbExpression, DbExpression> predicate)
		{
			Check.NotNull<DbExpression>(source, "source");
			Check.NotNull<Func<DbExpression, DbExpression>>(predicate, "predicate");
			DbExpression dbExpression;
			DbExpressionBinding dbExpressionBinding = DbExpressionBuilder.ConvertToBinding<DbExpression>(source, predicate, out dbExpression);
			return dbExpressionBinding.Filter(dbExpression);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that computes the union of the left and right set arguments with duplicates removed.
		/// </summary>
		/// <returns>A new DbExpression that computes the union, without duplicates, of the the left and right arguments.</returns>
		/// <param name="left">An expression that defines the left set argument.</param>
		/// <param name="right">An expression that defines the right set argument.</param>
		/// <exception cref="T:System.ArgumentNullException">left or right is null.</exception>
		/// <exception cref="T:System.ArgumentException">No common collection result type with an equality-comparable element type exists between left and right.</exception>
		// Token: 0x0600080F RID: 2063 RVA: 0x0002A702 File Offset: 0x00028902
		public static DbExpression Union(this DbExpression left, DbExpression right)
		{
			return left.UnionAll(right).Distinct();
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0002A710 File Offset: 0x00028910
		internal static AliasGenerator AliasGenerator
		{
			get
			{
				return DbExpressionBuilder._bindingAliases;
			}
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0002A718 File Offset: 0x00028918
		internal static DbNullExpression CreatePrimitiveNullExpression(PrimitiveTypeKind primitiveType)
		{
			switch (primitiveType)
			{
			case PrimitiveTypeKind.Binary:
				return DbExpressionBuilder._binaryNull;
			case PrimitiveTypeKind.Boolean:
				return DbExpressionBuilder._boolNull;
			case PrimitiveTypeKind.Byte:
				return DbExpressionBuilder._byteNull;
			case PrimitiveTypeKind.DateTime:
				return DbExpressionBuilder._dateTimeNull;
			case PrimitiveTypeKind.Decimal:
				return DbExpressionBuilder._decimalNull;
			case PrimitiveTypeKind.Double:
				return DbExpressionBuilder._doubleNull;
			case PrimitiveTypeKind.Guid:
				return DbExpressionBuilder._guidNull;
			case PrimitiveTypeKind.Single:
				return DbExpressionBuilder._singleNull;
			case PrimitiveTypeKind.SByte:
				return DbExpressionBuilder._sbyteNull;
			case PrimitiveTypeKind.Int16:
				return DbExpressionBuilder._int16Null;
			case PrimitiveTypeKind.Int32:
				return DbExpressionBuilder._int32Null;
			case PrimitiveTypeKind.Int64:
				return DbExpressionBuilder._int64Null;
			case PrimitiveTypeKind.String:
				return DbExpressionBuilder._stringNull;
			case PrimitiveTypeKind.Time:
				return DbExpressionBuilder._timeNull;
			case PrimitiveTypeKind.DateTimeOffset:
				return DbExpressionBuilder._dateTimeOffsetNull;
			case PrimitiveTypeKind.Geometry:
				return DbExpressionBuilder._geometryNull;
			case PrimitiveTypeKind.Geography:
				return DbExpressionBuilder._geographyNull;
			default:
			{
				string name = typeof(PrimitiveTypeKind).Name;
				string text = name;
				object obj = name;
				int num = (int)primitiveType;
				throw new ArgumentOutOfRangeException(text, Strings.ADP_InvalidEnumerationValue(obj, num.ToString(CultureInfo.InvariantCulture)));
			}
			}
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0002A804 File Offset: 0x00028A04
		internal static DbApplyExpression CreateApplyExpressionByKind(DbExpressionKind applyKind, DbExpressionBinding input, DbExpressionBinding apply)
		{
			if (applyKind == DbExpressionKind.CrossApply)
			{
				return input.CrossApply(apply);
			}
			if (applyKind != DbExpressionKind.OuterApply)
			{
				string name = typeof(DbExpressionKind).Name;
				string text = name;
				object obj = name;
				int num = (int)applyKind;
				throw new ArgumentOutOfRangeException(text, Strings.ADP_InvalidEnumerationValue(obj, num.ToString(CultureInfo.InvariantCulture)));
			}
			return input.OuterApply(apply);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0002A858 File Offset: 0x00028A58
		internal static DbExpression CreateJoinExpressionByKind(DbExpressionKind joinKind, DbExpression joinCondition, DbExpressionBinding input1, DbExpressionBinding input2)
		{
			if (DbExpressionKind.CrossJoin == joinKind)
			{
				return DbExpressionBuilder.CrossJoin(new DbExpressionBinding[] { input1, input2 });
			}
			if (joinKind == DbExpressionKind.FullOuterJoin)
			{
				return input1.FullOuterJoin(input2, joinCondition);
			}
			if (joinKind == DbExpressionKind.InnerJoin)
			{
				return input1.InnerJoin(input2, joinCondition);
			}
			if (joinKind != DbExpressionKind.LeftOuterJoin)
			{
				string name = typeof(DbExpressionKind).Name;
				string text = name;
				object obj = name;
				int num = (int)joinKind;
				throw new ArgumentOutOfRangeException(text, Strings.ADP_InvalidEnumerationValue(obj, num.ToString(CultureInfo.InvariantCulture)));
			}
			return input1.LeftOuterJoin(input2, joinCondition);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0002A8D8 File Offset: 0x00028AD8
		internal static DbElementExpression CreateElementExpressionUnwrapSingleProperty(DbExpression argument)
		{
			TypeUsage typeUsage = ArgumentValidation.ValidateElement(argument);
			IList<EdmProperty> properties = TypeHelpers.GetProperties(typeUsage);
			if (properties == null || properties.Count != 1)
			{
				throw new ArgumentException(Strings.Cqt_Element_InvalidArgumentForUnwrapSingleProperty, "argument");
			}
			typeUsage = properties[0].TypeUsage;
			return new DbElementExpression(typeUsage, argument, true);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0002A924 File Offset: 0x00028B24
		internal static DbRelatedEntityRef CreateRelatedEntityRef(RelationshipEndMember sourceEnd, RelationshipEndMember targetEnd, DbExpression targetEntity)
		{
			return new DbRelatedEntityRef(sourceEnd, targetEnd, targetEntity);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0002A930 File Offset: 0x00028B30
		internal static DbNewInstanceExpression CreateNewEntityWithRelationshipsExpression(EntityType entityType, IList<DbExpression> attributeValues, IList<DbRelatedEntityRef> relationships)
		{
			DbExpressionList dbExpressionList;
			ReadOnlyCollection<DbRelatedEntityRef> readOnlyCollection;
			TypeUsage typeUsage = ArgumentValidation.ValidateNewEntityWithRelationships(entityType, attributeValues, relationships, out dbExpressionList, out readOnlyCollection);
			return new DbNewInstanceExpression(typeUsage, dbExpressionList, readOnlyCollection);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0002A954 File Offset: 0x00028B54
		internal static DbRelationshipNavigationExpression NavigateAllowingAllRelationshipsInSameTypeHierarchy(this DbExpression navigateFrom, RelationshipEndMember fromEnd, RelationshipEndMember toEnd)
		{
			RelationshipType relationshipType;
			TypeUsage typeUsage = ArgumentValidation.ValidateNavigate(navigateFrom, fromEnd, toEnd, out relationshipType, true);
			return new DbRelationshipNavigationExpression(typeUsage, relationshipType, fromEnd, toEnd, navigateFrom);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0002A977 File Offset: 0x00028B77
		internal static DbPropertyExpression CreatePropertyExpressionFromMember(DbExpression instance, EdmMember member)
		{
			return DbExpressionBuilder.PropertyFromMember(instance, member, "member");
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0002A985 File Offset: 0x00028B85
		private static TypeUsage CreateCollectionResultType(EdmType type)
		{
			return TypeUsage.Create(TypeHelpers.CreateCollectionType(TypeUsage.Create(type)));
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0002A997 File Offset: 0x00028B97
		private static TypeUsage CreateCollectionResultType(TypeUsage elementType)
		{
			return TypeUsage.Create(TypeHelpers.CreateCollectionType(elementType));
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0002A9A4 File Offset: 0x00028BA4
		private static bool IsConstantNegativeInteger(DbExpression expression)
		{
			return expression.ExpressionKind == DbExpressionKind.Constant && TypeSemantics.IsIntegerNumericType(expression.ResultType) && Convert.ToInt64(((DbConstantExpression)expression).Value, CultureInfo.InvariantCulture) < 0L;
		}

		// Token: 0x0400025C RID: 604
		private static readonly TypeUsage _booleanType = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Boolean);

		// Token: 0x0400025D RID: 605
		private static readonly AliasGenerator _bindingAliases = new AliasGenerator("Var_", 0);

		// Token: 0x0400025E RID: 606
		private static readonly DbNullExpression _binaryNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Binary).Null();

		// Token: 0x0400025F RID: 607
		private static readonly DbNullExpression _boolNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Boolean).Null();

		// Token: 0x04000260 RID: 608
		private static readonly DbNullExpression _byteNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Byte).Null();

		// Token: 0x04000261 RID: 609
		private static readonly DbNullExpression _dateTimeNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.DateTime).Null();

		// Token: 0x04000262 RID: 610
		private static readonly DbNullExpression _dateTimeOffsetNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.DateTimeOffset).Null();

		// Token: 0x04000263 RID: 611
		private static readonly DbNullExpression _decimalNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Decimal).Null();

		// Token: 0x04000264 RID: 612
		private static readonly DbNullExpression _doubleNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Double).Null();

		// Token: 0x04000265 RID: 613
		private static readonly DbNullExpression _geographyNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Geography).Null();

		// Token: 0x04000266 RID: 614
		private static readonly DbNullExpression _geometryNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Geometry).Null();

		// Token: 0x04000267 RID: 615
		private static readonly DbNullExpression _guidNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Guid).Null();

		// Token: 0x04000268 RID: 616
		private static readonly DbNullExpression _int16Null = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Int16).Null();

		// Token: 0x04000269 RID: 617
		private static readonly DbNullExpression _int32Null = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Int32).Null();

		// Token: 0x0400026A RID: 618
		private static readonly DbNullExpression _int64Null = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Int64).Null();

		// Token: 0x0400026B RID: 619
		private static readonly DbNullExpression _sbyteNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.SByte).Null();

		// Token: 0x0400026C RID: 620
		private static readonly DbNullExpression _singleNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Single).Null();

		// Token: 0x0400026D RID: 621
		private static readonly DbNullExpression _stringNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.String).Null();

		// Token: 0x0400026E RID: 622
		private static readonly DbNullExpression _timeNull = EdmProviderManifest.Instance.GetCanonicalModelTypeUsage(PrimitiveTypeKind.Time).Null();

		// Token: 0x0400026F RID: 623
		private static readonly DbConstantExpression _boolTrue = DbExpressionBuilder.Constant(true);

		// Token: 0x04000270 RID: 624
		private static readonly DbConstantExpression _boolFalse = DbExpressionBuilder.Constant(false);
	}
}
