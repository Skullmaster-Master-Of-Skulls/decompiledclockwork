using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Hangfire.Annotations;
using Hangfire.Server;
using Hangfire.Storage;

namespace Hangfire.Common
{
	/// <summary>
	/// Represents an action that can be marshalled to another process to
	/// be performed.
	/// </summary>
	///
	/// <remarks>
	/// <para>The ability to serialize an action is the cornerstone of 
	/// marshalling it outside of a current process boundaries. We are leaving 
	/// behind all the tricky features, e.g. serializing lambdas with their
	/// closures or so, and considering a simple method call information as 
	/// a such an action, and using reflection to perform it.</para>
	///
	/// <para>Reflection-based method invocation requires an instance of
	/// the <see cref="T:System.Reflection.MethodInfo" /> class, the arguments and an instance of 
	/// the type on which to invoke the method (unless it is static). Since the
	/// same <see cref="T:System.Reflection.MethodInfo" /> instance can be shared across multiple 
	/// types (especially when they are defined in interfaces), we also allow 
	/// to specify a <see cref="P:Hangfire.Common.Job.Type" /> that contains the defined method 
	/// explicitly for better flexibility.</para>
	///
	/// <para>Marshalling imposes restrictions on a method that should be 
	/// performed:</para>
	///
	/// <list type="bullet">
	///     <item>Method should be public.</item>
	///     <item>Method should not contain <see langword="out" /> and <see langword="ref" /> parameters.</item>
	///     <item>Method should not contain open generic parameters.</item>
	/// </list>
	/// </remarks>
	///
	/// <example>
	/// <para>The following example demonstrates the creation of a <see cref="T:Hangfire.Common.Job" />
	/// type instances using expression trees. This is the recommended way of
	/// creating jobs.</para>
	///
	/// <code lang="cs" source="..\Samples\Job.cs" region="Supported Methods" />
	///
	/// <para>The next example demonstrates unsupported methods. Any attempt
	/// to create a job based on these methods fails with 
	/// <see cref="T:System.NotSupportedException" />.</para>
	///
	/// <code lang="cs" source="..\Samples\Job.cs" region="Unsupported Methods" />
	/// </example>
	///
	/// <seealso cref="T:Hangfire.IBackgroundJobClient" />
	/// <seealso cref="T:Hangfire.Server.IBackgroundJobPerformer" />
	///
	/// <threadsafety static="true" instance="false" />
	// Token: 0x020000E9 RID: 233
	public class Job
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x000153F0 File Offset: 0x000135F0
		[Obsolete("Please use Job(Type, MethodInfo, object[]) ctor overload instead. Will be removed in 2.0.0.")]
		public Job([NotNull] Type type, [NotNull] MethodInfo method, [NotNull] string[] arguments)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			Job.Validate(type, "type", method, "method", arguments.Length, "arguments");
			this.Type = type;
			this.Method = method;
			this.Args = InvocationData.DeserializeArguments(method, arguments);
		}

		/// <exclude />
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001547C File Offset: 0x0001367C
		[NotNull]
		[Obsolete("Please use `Args` property instead to avoid unnecessary serializations/deserializations. Will be deleted in 2.0.0.")]
		public string[] Arguments
		{
			get
			{
				return InvocationData.SerializeArguments(this.Args);
			}
		}

		/// <exclude />
		// Token: 0x06000634 RID: 1588 RVA: 0x0001548C File Offset: 0x0001368C
		[Obsolete("This method is deprecated. Please use `CoreBackgroundJobPerformer` or `BackgroundJobPerformer` classes instead. Will be removed in 2.0.0.")]
		public object Perform(JobActivator activator, IJobCancellationToken cancellationToken)
		{
			if (activator == null)
			{
				throw new ArgumentNullException("activator");
			}
			if (cancellationToken == null)
			{
				throw new ArgumentNullException("cancellationToken");
			}
			object obj = null;
			object obj2;
			try
			{
				if (!this.Method.IsStatic)
				{
					obj = this.Activate(activator);
				}
				object[] array = this.DeserializeArguments(cancellationToken);
				obj2 = this.InvokeMethod(obj, array, cancellationToken.ShutdownToken);
			}
			finally
			{
				Job.Dispose(obj);
			}
			return obj2;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001550C File Offset: 0x0001370C
		[Obsolete("Will be removed in 2.0.0")]
		private object Activate(JobActivator activator)
		{
			object obj2;
			try
			{
				object obj = activator.ActivateJob(this.Type);
				if (obj == null)
				{
					throw new InvalidOperationException(string.Format("JobActivator returned NULL instance of the '{0}' type.", this.Type));
				}
				obj2 = obj;
			}
			catch (Exception ex)
			{
				throw new JobPerformanceException("An exception occurred during job activation.", ex);
			}
			return obj2;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00015568 File Offset: 0x00013768
		[Obsolete("Will be removed in 2.0.0")]
		private object[] DeserializeArguments(IJobCancellationToken cancellationToken)
		{
			object[] array;
			try
			{
				ParameterInfo[] parameters = this.Method.GetParameters();
				List<object> list = new List<object>(this.Arguments.Length);
				for (int i = 0; i < parameters.Length; i++)
				{
					ParameterInfo parameterInfo = parameters[i];
					string text = this.Arguments[i];
					object obj;
					if (typeof(IJobCancellationToken).GetTypeInfo().IsAssignableFrom(parameterInfo.ParameterType.GetTypeInfo()))
					{
						obj = cancellationToken;
					}
					else
					{
						try
						{
							obj = ((text != null) ? JobHelper.FromJson(text, parameterInfo.ParameterType) : null);
						}
						catch (Exception)
						{
							if (parameterInfo.ParameterType == typeof(object))
							{
								obj = text;
							}
							else
							{
								obj = TypeDescriptor.GetConverter(parameterInfo.ParameterType).ConvertFromInvariantString(text);
							}
						}
					}
					list.Add(obj);
				}
				array = list.ToArray();
			}
			catch (Exception ex)
			{
				throw new JobPerformanceException("An exception occurred during arguments deserialization.", ex);
			}
			return array;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00015688 File Offset: 0x00013888
		[Obsolete("Will be removed in 2.0.0")]
		private object InvokeMethod(object instance, object[] deserializedArguments, CancellationToken shutdownToken)
		{
			object obj;
			try
			{
				obj = this.Method.Invoke(instance, deserializedArguments);
			}
			catch (TargetInvocationException ex)
			{
				CoreBackgroundJobPerformer.HandleJobPerformanceException(ex.InnerException, shutdownToken);
				throw;
			}
			return obj;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000156C8 File Offset: 0x000138C8
		[Obsolete("Will be removed in 2.0.0")]
		private static void Dispose(object instance)
		{
			try
			{
				IDisposable disposable = instance as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			catch (Exception ex)
			{
				throw new JobPerformanceException("Job has been performed, but an exception occurred during disposal.", ex);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Common.Job" /> class with the
		/// metadata of a method with no arguments.
		/// </summary>
		///
		/// <param name="method">Method that should be invoked.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="method" /> argument is null.</exception>
		/// <exception cref="T:System.NotSupportedException"><paramref name="method" /> is not supported.</exception>
		// Token: 0x06000639 RID: 1593 RVA: 0x00015710 File Offset: 0x00013910
		public Job([NotNull] MethodInfo method)
			: this(method, new object[0])
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Common.Job" /> class with the
		/// metadata of a method and the given list of arguments.
		/// </summary>
		///
		/// <param name="method">Method that should be invoked.</param>
		/// <param name="args">Arguments that will be passed to a method invocation.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="method" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">Parameter/argument count mismatch.</exception>
		/// <exception cref="T:System.NotSupportedException"><paramref name="method" /> is not supported.</exception>
		// Token: 0x0600063A RID: 1594 RVA: 0x00015720 File Offset: 0x00013920
		public Job([NotNull] MethodInfo method, [NotNull] params object[] args)
			: this(method.DeclaringType, method, args)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Common.Job" /> class with the
		/// type, metadata of a method with no arguments.
		/// </summary>
		///
		/// <param name="type">Type that contains the given method.</param>
		/// <param name="method">Method that should be invoked.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="type" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="method" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// <paramref name="type" /> does not contain the given <paramref name="method" />.
		/// </exception>
		/// <exception cref="T:System.ArgumentException">Parameter/argument count mismatch.</exception>
		/// <exception cref="T:System.NotSupportedException"><paramref name="method" /> is not supported.</exception>
		// Token: 0x0600063B RID: 1595 RVA: 0x00015730 File Offset: 0x00013930
		public Job([NotNull] Type type, [NotNull] MethodInfo method)
			: this(type, method, new object[0])
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Common.Job" /> class with the 
		/// type, metadata of a method and the given list of arguments.
		/// </summary>
		///
		/// <param name="type">Type that contains the given method.</param>
		/// <param name="method">Method that should be invoked.</param>
		/// <param name="args">Arguments that should be passed during the method call.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="type" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="method" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="args" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// <paramref name="type" /> does not contain the given <paramref name="method" />.
		/// </exception>
		/// <exception cref="T:System.ArgumentException">Parameter/argument count mismatch.</exception>
		/// <exception cref="T:System.NotSupportedException"><paramref name="method" /> is not supported.</exception>
		// Token: 0x0600063C RID: 1596 RVA: 0x00015740 File Offset: 0x00013940
		public Job([NotNull] Type type, [NotNull] MethodInfo method, [NotNull] params object[] args)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			Job.Validate(type, "type", method, "method", args.Length, "args");
			this.Type = type;
			this.Method = method;
			this.Args = args;
		}

		/// <summary>
		/// Gets the metadata of a type that contains a method that should be 
		/// invoked during the performance.
		/// </summary>
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x000157C4 File Offset: 0x000139C4
		[NotNull]
		public Type Type { get; }

		/// <summary>
		/// Gets the metadata of a method that should be invoked during the 
		/// performance.
		/// </summary>
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x000157CC File Offset: 0x000139CC
		[NotNull]
		public MethodInfo Method { get; }

		/// <summary>
		/// Gets a read-only collection of arguments that Should be passed to a 
		/// method invocation during the performance.
		/// </summary>
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x000157D4 File Offset: 0x000139D4
		[NotNull]
		public IReadOnlyList<object> Args { get; }

		// Token: 0x06000640 RID: 1600 RVA: 0x000157DC File Offset: 0x000139DC
		public override string ToString()
		{
			return string.Format("{0}.{1}", this.Type.ToGenericTypeString(), this.Method.Name);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00015810 File Offset: 0x00013A10
		internal IEnumerable<JobFilterAttribute> GetTypeFilterAttributes(bool useCache)
		{
			if (!useCache)
			{
				return Job.GetFilterAttributes(this.Type.GetTypeInfo());
			}
			return ReflectedAttributeCache.GetTypeFilterAttributes(this.Type);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00015848 File Offset: 0x00013A48
		internal IEnumerable<JobFilterAttribute> GetMethodFilterAttributes(bool useCache)
		{
			if (!useCache)
			{
				return Job.GetFilterAttributes(this.Method);
			}
			return ReflectedAttributeCache.GetMethodFilterAttributes(this.Method);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00015878 File Offset: 0x00013A78
		private static IEnumerable<JobFilterAttribute> GetFilterAttributes(MemberInfo memberInfo)
		{
			return memberInfo.GetCustomAttributes(typeof(JobFilterAttribute), true).Cast<JobFilterAttribute>();
		}

		/// <summary>
		/// Gets a new instance of the <see cref="T:Hangfire.Common.Job" /> class based on the
		/// given expression tree of a method call.
		/// </summary>
		///
		/// <param name="methodCall">Expression tree of a method call.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="methodCall" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// <paramref name="methodCall" /> expression body is not of type 
		/// <see cref="T:System.Linq.Expressions.MethodCallExpression" />.</exception>
		/// <exception cref="T:System.NotSupportedException"><paramref name="methodCall" /> 
		/// expression contains a method that is not supported.</exception>
		/// <exception cref="T:System.InvalidOperationException"><paramref name="methodCall" />
		/// instance object of a given expression points to <see langword="null" />.
		/// </exception>
		///
		/// <remarks>
		/// <para>The <see cref="P:Hangfire.Common.Job.Type" /> property of a returning job will 
		/// point to the type of a given instance object when it is specified, 
		/// or to the declaring type otherwise. All the arguments are evaluated 
		/// using the expression compiler that uses caching where possible to 
		/// decrease the performance penalty.</para>
		///
		/// <note>Instance object (e.g. <c>() =&gt; instance.Method()</c>) is 
		/// <b>only used to obtain the type</b> for a job. It is not
		/// serialized and not passed across the process boundaries.</note>
		/// </remarks>
		// Token: 0x06000644 RID: 1604 RVA: 0x00015890 File Offset: 0x00013A90
		public static Job FromExpression([NotNull] [InstantHandle] Expression<Action> methodCall)
		{
			return Job.FromExpression(methodCall, null);
		}

		/// <summary>
		/// Gets a new instance of the <see cref="T:Hangfire.Common.Job" /> class based on the
		/// given expression tree of a method call.
		/// </summary>
		///
		/// <param name="methodCall">Expression tree of a method call.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="methodCall" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// <paramref name="methodCall" /> expression body is not of type 
		/// <see cref="T:System.Linq.Expressions.MethodCallExpression" />.</exception>
		/// <exception cref="T:System.NotSupportedException"><paramref name="methodCall" /> 
		/// expression contains a method that is not supported.</exception>
		/// <exception cref="T:System.InvalidOperationException"><paramref name="methodCall" />
		/// instance object of a given expression points to <see langword="null" />.
		/// </exception>
		///
		/// <remarks>
		/// <para>The <see cref="P:Hangfire.Common.Job.Type" /> property of a returning job will 
		/// point to the type of a given instance object when it is specified, 
		/// or to the declaring type otherwise. All the arguments are evaluated 
		/// using the expression compiler that uses caching where possible to 
		/// decrease the performance penalty.</para>
		///
		/// <note>Instance object (e.g. <c>() =&gt; instance.Method()</c>) is 
		/// <b>only used to obtain the type</b> for a job. It is not
		/// serialized and not passed across the process boundaries.</note>
		/// </remarks>
		// Token: 0x06000645 RID: 1605 RVA: 0x0001589C File Offset: 0x00013A9C
		public static Job FromExpression([NotNull] [InstantHandle] Expression<Func<Task>> methodCall)
		{
			return Job.FromExpression(methodCall, null);
		}

		/// <summary>
		/// Gets a new instance of the <see cref="T:Hangfire.Common.Job" /> class based on the
		/// given expression tree of an instance method call with explicit
		/// type specification.
		/// </summary>
		/// <typeparam name="TType">Explicit type that should be used on method call.</typeparam>
		/// <param name="methodCall">Expression tree of a method call on <typeparamref name="TType" />.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="methodCall" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// <paramref name="methodCall" /> expression body is not of type 
		/// <see cref="T:System.Linq.Expressions.MethodCallExpression" />.</exception>
		/// <exception cref="T:System.NotSupportedException"><paramref name="methodCall" /> 
		/// expression contains a method that is not supported.</exception>
		///
		/// <remarks>
		/// <para>All the arguments are evaluated using the expression compiler
		/// that uses caching where possible to decrease the performance 
		/// penalty.</para>
		/// </remarks>
		// Token: 0x06000646 RID: 1606 RVA: 0x000158A8 File Offset: 0x00013AA8
		public static Job FromExpression<TType>([NotNull] [InstantHandle] Expression<Action<TType>> methodCall)
		{
			return Job.FromExpression(methodCall, typeof(TType));
		}

		/// <summary>
		/// Gets a new instance of the <see cref="T:Hangfire.Common.Job" /> class based on the
		/// given expression tree of an instance method call with explicit
		/// type specification.
		/// </summary>
		/// <typeparam name="TType">Explicit type that should be used on method call.</typeparam>
		/// <param name="methodCall">Expression tree of a method call on <typeparamref name="TType" />.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="methodCall" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// <paramref name="methodCall" /> expression body is not of type 
		/// <see cref="T:System.Linq.Expressions.MethodCallExpression" />.</exception>
		/// <exception cref="T:System.NotSupportedException"><paramref name="methodCall" /> 
		/// expression contains a method that is not supported.</exception>
		///
		/// <remarks>
		/// <para>All the arguments are evaluated using the expression compiler
		/// that uses caching where possible to decrease the performance 
		/// penalty.</para>
		/// </remarks>
		// Token: 0x06000647 RID: 1607 RVA: 0x000158BC File Offset: 0x00013ABC
		public static Job FromExpression<TType>([NotNull] [InstantHandle] Expression<Func<TType, Task>> methodCall)
		{
			return Job.FromExpression(methodCall, typeof(TType));
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000158D0 File Offset: 0x00013AD0
		private static Job FromExpression([NotNull] LambdaExpression methodCall, [CanBeNull] Type explicitType)
		{
			if (methodCall == null)
			{
				throw new ArgumentNullException("methodCall");
			}
			MethodCallExpression methodCallExpression = methodCall.Body as MethodCallExpression;
			if (methodCallExpression == null)
			{
				throw new ArgumentException("Expression body should be of type `MethodCallExpression`", "methodCall");
			}
			Type type = explicitType ?? methodCallExpression.Method.DeclaringType;
			MethodInfo methodInfo = methodCallExpression.Method;
			if (explicitType == null && methodCallExpression.Object != null)
			{
				object expressionValue = Job.GetExpressionValue(methodCallExpression.Object);
				if (expressionValue == null)
				{
					throw new InvalidOperationException("Expression object should be not null.");
				}
				type = expressionValue.GetType();
				methodInfo = type.GetNonOpenMatchingMethod(methodCallExpression.Method.Name, (from x in methodCallExpression.Method.GetParameters()
					select x.ParameterType).ToArray<Type>());
			}
			return new Job(type, methodInfo, Job.GetExpressionValues(methodCallExpression.Arguments));
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x000159C4 File Offset: 0x00013BC4
		private static void Validate(Type type, [InvokerParameterName] string typeParameterName, MethodInfo method, [InvokerParameterName] string methodParameterName, int argumentCount, [InvokerParameterName] string argumentParameterName)
		{
			if (!method.IsPublic)
			{
				throw new NotSupportedException("Only public methods can be invoked in the background. Ensure your method has the `public` access modifier, and you aren' using explicit interface implementation.");
			}
			if (method.ContainsGenericParameters)
			{
				throw new NotSupportedException("Job method can not contain unassigned generic type parameters.");
			}
			if (method.DeclaringType == null)
			{
				throw new NotSupportedException("Global methods are not supported. Use class methods instead.");
			}
			if (!method.DeclaringType.GetTypeInfo().IsAssignableFrom(type.GetTypeInfo()))
			{
				throw new ArgumentException(string.Format("The type `{0}` must be derived from the `{1}` type.", method.DeclaringType, type), typeParameterName);
			}
			if (method.ReturnType == typeof(void) && method.GetCustomAttribute<AsyncStateMachineAttribute>() != null)
			{
				throw new NotSupportedException("Async void methods are not supported. Use async Task instead.");
			}
			ParameterInfo[] parameters = method.GetParameters();
			if (parameters.Length != argumentCount)
			{
				throw new ArgumentException("Argument count must be equal to method parameter count.", argumentParameterName);
			}
			foreach (ParameterInfo parameterInfo in parameters)
			{
				if (parameterInfo.IsOut)
				{
					throw new NotSupportedException("Output parameters are not supported: there is no guarantee that specified method will be invoked inside the same process.");
				}
				if (parameterInfo.ParameterType.IsByRef)
				{
					throw new NotSupportedException("Parameters, passed by reference, are not supported: there is no guarantee that specified method will be invoked inside the same process.");
				}
				TypeInfo typeInfo = parameterInfo.ParameterType.GetTypeInfo();
				if (typeInfo.IsSubclassOf(typeof(Delegate)) || typeInfo.IsSubclassOf(typeof(Expression)))
				{
					throw new NotSupportedException("Anonymous functions, delegates and lambda expressions aren't supported in job method parameters: it's very hard to serialize them and all their scope in general.");
				}
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00015B2C File Offset: 0x00013D2C
		private static object[] GetExpressionValues(IEnumerable<Expression> expressions)
		{
			return expressions.Select<Expression, object>(new Func<Expression, object>(Job.GetExpressionValue)).ToArray<object>();
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00015B48 File Offset: 0x00013D48
		private static object GetExpressionValue(Expression expression)
		{
			ConstantExpression constantExpression = expression as ConstantExpression;
			if (constantExpression == null)
			{
				return CachedExpressionCompiler.Evaluate(expression);
			}
			return constantExpression.Value;
		}
	}
}
