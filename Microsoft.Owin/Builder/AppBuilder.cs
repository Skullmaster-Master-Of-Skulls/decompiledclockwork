using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Owin.Infrastructure;
using Owin;

namespace Microsoft.Owin.Builder
{
	/// <summary>
	/// A standard implementation of IAppBuilder 
	/// </summary>
	// Token: 0x0200002C RID: 44
	public class AppBuilder : IAppBuilder
	{
		/// <summary>
		/// Initializes a new instance of the the type.
		/// </summary>
		// Token: 0x06000154 RID: 340 RVA: 0x00005264 File Offset: 0x00003464
		public AppBuilder()
		{
			this._properties = new Dictionary<string, object>();
			this._conversions = new Dictionary<Tuple<Type, Type>, Delegate>();
			this._middleware = new List<Tuple<Type, Delegate, object[]>>();
			this._properties["builder.AddSignatureConversion"] = new Action<Delegate>(this.AddSignatureConversion);
			this._properties["builder.DefaultApp"] = AppBuilder.NotFound;
			SignatureConversions.AddConversions(this);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="conversions"></param>
		/// <param name="properties"></param>
		// Token: 0x06000155 RID: 341 RVA: 0x000052CF File Offset: 0x000034CF
		internal AppBuilder(IDictionary<Tuple<Type, Type>, Delegate> conversions, IDictionary<string, object> properties)
		{
			this._properties = properties;
			this._conversions = conversions;
			this._middleware = new List<Tuple<Type, Delegate, object[]>>();
		}

		/// <summary>
		/// Contains arbitrary properties which may added, examined, and modified by
		/// components during the startup sequence. 
		/// </summary>
		/// <returns>Returns <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000156 RID: 342 RVA: 0x000052F0 File Offset: 0x000034F0
		public IDictionary<string, object> Properties
		{
			get
			{
				return this._properties;
			}
		}

		/// <summary>
		/// Adds a middleware node to the OWIN function pipeline. The middleware are
		/// invoked in the order they are added: the first middleware passed to Use will
		/// be the outermost function, and the last middleware passed to Use will be the
		/// innermost.
		/// </summary>
		/// <param name="middleware">
		/// The middleware parameter determines which behavior is being chained into the
		/// pipeline. 
		///
		/// If the middleware given to Use is a Delegate, then it will be invoked with the "next app" in 
		/// the chain as the first parameter. If the delegate takes more than the single argument, 
		/// then the additional values must be provided to Use in the args array.
		///
		/// If the middleware given to Use is a Type, then the public constructor will be 
		/// invoked with the "next app" in the chain as the first parameter. The resulting object
		/// must have a public Invoke method. If the object has constructors which take more than
		/// the single "next app" argument, then additional values may be provided in the args array.
		/// </param>
		/// <param name="args">
		/// Any additional args passed to Use will be passed as additional values, following the "next app"
		/// parameter, when the OWIN call pipeline is build.
		///
		/// They are passed as additional parameters if the middleware parameter is a Delegate, or as additional
		/// constructor arguments if the middle parameter is a Type.
		/// </param>
		/// <returns>
		/// The IAppBuilder itself is returned. This enables you to chain your use statements together.
		/// </returns>
		// Token: 0x06000157 RID: 343 RVA: 0x000052F8 File Offset: 0x000034F8
		public IAppBuilder Use(object middleware, params object[] args)
		{
			this._middleware.Add(AppBuilder.ToMiddlewareFactory(middleware, args));
			return this;
		}

		/// <summary>
		/// The New method creates a new instance of an IAppBuilder. This is needed to create
		/// a tree structure in your processing, rather than a linear pipeline. The new instance share the
		/// same Properties, but will be created with a new, empty middleware list.
		///
		/// To create a tangent pipeline you would first call New, followed by several calls to Use on 
		/// the new builder, ending with a call to Build on the new builder. The return value from Build
		/// will be the entry-point to your tangent pipeline. This entry-point may now be added to the
		/// main pipeline as an argument to a switching middleware, which will either call the tangent
		/// pipeline or the "next app", based on something in the request.
		///
		/// That said - all of that work is typically hidden by a middleware like Map, which will do that
		/// for you.
		/// </summary>
		/// <returns>The new instance of the IAppBuilder implementation</returns>
		// Token: 0x06000158 RID: 344 RVA: 0x0000530D File Offset: 0x0000350D
		public IAppBuilder New()
		{
			return new AppBuilder(this._conversions, this._properties);
		}

		/// <summary>
		/// The Build is called at the point when all of the middleware should be chained
		/// together. This is typically done by the hosting component which created the app builder,
		/// and does not need to be called by the startup method if the IAppBuilder is passed in.
		/// </summary>
		/// <param name="returnType">
		/// The Type argument indicates which calling convention should be returned, and
		/// is typically typeof(<typeref name="Func&lt;IDictionary&lt;string,object&gt;, Task&gt;" />) for the OWIN
		/// calling convention.
		/// </param>
		/// <returns>
		/// Returns an instance of the pipeline's entry point. This object may be safely cast to the
		/// type which was provided
		/// </returns>
		// Token: 0x06000159 RID: 345 RVA: 0x00005320 File Offset: 0x00003520
		public object Build(Type returnType)
		{
			return this.BuildInternal(returnType);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000532C File Offset: 0x0000352C
		private void AddSignatureConversion(Delegate conversion)
		{
			if (conversion == null)
			{
				throw new ArgumentNullException("conversion");
			}
			Type parameterType = AppBuilder.GetParameterType(conversion);
			if (parameterType == null)
			{
				throw new ArgumentException(Resources.Exception_ConversionTakesOneParameter, "conversion");
			}
			Tuple<Type, Type> tuple = Tuple.Create<Type, Type>(conversion.Method.ReturnType, parameterType);
			this._conversions[tuple] = conversion;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00005388 File Offset: 0x00003588
		private static Type GetParameterType(Delegate function)
		{
			ParameterInfo[] parameters = function.Method.GetParameters();
			if (parameters.Length < 1)
			{
				return null;
			}
			return parameters[0].ParameterType;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000053B4 File Offset: 0x000035B4
		private object BuildInternal(Type signature)
		{
			object obj;
			if (!this._properties.TryGetValue("builder.DefaultApp", out obj))
			{
				obj = AppBuilder.NotFound;
			}
			foreach (Tuple<Type, Delegate, object[]> tuple in this._middleware.Reverse<Tuple<Type, Delegate, object[]>>())
			{
				Type item = tuple.Item1;
				Delegate item2 = tuple.Item2;
				object[] item3 = tuple.Item3;
				obj = this.Convert(item, obj);
				object[] array = new object[] { obj }.Concat<object>(item3).ToArray<object>();
				obj = item2.DynamicInvoke(array);
				obj = this.Convert(item, obj);
			}
			return this.Convert(signature, obj);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00005474 File Offset: 0x00003674
		private object Convert(Type signature, object app)
		{
			if (app == null)
			{
				return null;
			}
			object obj = this.ConvertOneHop(signature, app);
			if (obj != null)
			{
				return obj;
			}
			object obj2 = this.ConvertMultiHop(signature, app);
			if (obj2 != null)
			{
				return obj2;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_NoConversionExists, new object[]
			{
				app.GetType(),
				signature
			}), "signature");
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000054D0 File Offset: 0x000036D0
		private object ConvertMultiHop(Type signature, object app)
		{
			foreach (KeyValuePair<Tuple<Type, Type>, Delegate> keyValuePair in this._conversions)
			{
				object obj = this.ConvertOneHop(keyValuePair.Key.Item2, app);
				if (obj != null)
				{
					object obj2 = keyValuePair.Value.DynamicInvoke(new object[] { obj });
					if (obj2 != null)
					{
						object obj3 = this.ConvertOneHop(signature, obj2);
						if (obj3 != null)
						{
							return obj3;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00005568 File Offset: 0x00003768
		private object ConvertOneHop(Type signature, object app)
		{
			if (signature.IsInstanceOfType(app))
			{
				return app;
			}
			if (typeof(Delegate).IsAssignableFrom(signature))
			{
				Delegate @delegate = AppBuilder.ToMemberDelegate(signature, app);
				if (@delegate != null)
				{
					return @delegate;
				}
			}
			foreach (KeyValuePair<Tuple<Type, Type>, Delegate> keyValuePair in this._conversions)
			{
				Type item = keyValuePair.Key.Item1;
				Type item2 = keyValuePair.Key.Item2;
				if (item2.IsInstanceOfType(app) && signature.IsAssignableFrom(item))
				{
					return keyValuePair.Value.DynamicInvoke(new object[] { app });
				}
			}
			return null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00005648 File Offset: 0x00003848
		private static Delegate ToMemberDelegate(Type signature, object app)
		{
			MethodInfo method = signature.GetMethod("Invoke");
			ParameterInfo[] parameters = method.GetParameters();
			MethodInfo[] methods = app.GetType().GetMethods();
			foreach (MethodInfo methodInfo in methods)
			{
				if (!(methodInfo.Name != "Invoke"))
				{
					ParameterInfo[] parameters2 = methodInfo.GetParameters();
					if (parameters2.Length == parameters.Length)
					{
						if (!parameters2.Zip<ParameterInfo, ParameterInfo, bool>(parameters, (ParameterInfo methodParameter, ParameterInfo signatureParameter) => methodParameter.ParameterType.IsAssignableFrom(signatureParameter.ParameterType)).Any<bool>((bool compatible) => !compatible) && method.ReturnType.IsAssignableFrom(methodInfo.ReturnType))
						{
							return Delegate.CreateDelegate(signature, app, methodInfo);
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00005728 File Offset: 0x00003928
		private static Tuple<Type, Delegate, object[]> ToMiddlewareFactory(object middlewareObject, object[] args)
		{
			if (middlewareObject == null)
			{
				throw new ArgumentNullException("middlewareObject");
			}
			Delegate @delegate = middlewareObject as Delegate;
			if (@delegate != null)
			{
				return Tuple.Create<Type, Delegate, object[]>(AppBuilder.GetParameterType(@delegate), @delegate, args);
			}
			Tuple<Type, Delegate, object[]> tuple = AppBuilder.ToInstanceMiddlewareFactory(middlewareObject, args);
			if (tuple != null)
			{
				return tuple;
			}
			tuple = AppBuilder.ToGeneratorMiddlewareFactory(middlewareObject, args);
			if (tuple != null)
			{
				return tuple;
			}
			if (middlewareObject is Type)
			{
				return AppBuilder.ToConstructorMiddlewareFactory(middlewareObject, args, ref @delegate);
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_MiddlewareNotSupported, new object[] { middlewareObject.GetType().FullName }));
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00005820 File Offset: 0x00003A20
		private static Tuple<Type, Delegate, object[]> ToInstanceMiddlewareFactory(object middlewareObject, object[] args)
		{
			MethodInfo[] methods = middlewareObject.GetType().GetMethods();
			MethodInfo[] array = methods;
			for (int i = 0; i < array.Length; i++)
			{
				MethodInfo method = array[i];
				if (!(method.Name != "Initialize"))
				{
					ParameterInfo[] parameters = method.GetParameters();
					Type[] array2 = parameters.Select<ParameterInfo, Type>((ParameterInfo p) => p.ParameterType).ToArray<Type>();
					if (array2.Length == args.Length + 1)
					{
						if (array2.Skip<Type>(1).Zip<Type, object, bool>(args, new Func<Type, object, bool>(AppBuilder.TestArgForParameter)).All<bool>((bool x) => x))
						{
							Func<object, object> func = delegate(object app)
							{
								object[] array3 = new object[] { app }.Concat<object>(args).ToArray<object>();
								method.Invoke(middlewareObject, array3);
								return middlewareObject;
							};
							return Tuple.Create<Type, Delegate, object[]>(parameters[0].ParameterType, func, new object[0]);
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00005974 File Offset: 0x00003B74
		private static Tuple<Type, Delegate, object[]> ToGeneratorMiddlewareFactory(object middlewareObject, object[] args)
		{
			MethodInfo[] methods = middlewareObject.GetType().GetMethods();
			foreach (MethodInfo methodInfo in methods)
			{
				if (!(methodInfo.Name != "Invoke"))
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					Type[] array2 = parameters.Select<ParameterInfo, Type>((ParameterInfo p) => p.ParameterType).ToArray<Type>();
					if (array2.Length == args.Length + 1)
					{
						if (array2.Skip<Type>(1).Zip<Type, object, bool>(args, new Func<Type, object, bool>(AppBuilder.TestArgForParameter)).All<bool>((bool x) => x))
						{
							IEnumerable<Type> enumerable = array2.Concat<Type>(new Type[] { methodInfo.ReturnType });
							Type funcType = Expression.GetFuncType(enumerable.ToArray<Type>());
							Delegate @delegate = Delegate.CreateDelegate(funcType, middlewareObject, methodInfo);
							return Tuple.Create<Type, Delegate, object[]>(parameters[0].ParameterType, @delegate, args);
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00005AAC File Offset: 0x00003CAC
		private static Tuple<Type, Delegate, object[]> ToConstructorMiddlewareFactory(object middlewareObject, object[] args, ref Delegate middlewareDelegate)
		{
			Type type = middlewareObject as Type;
			ConstructorInfo[] constructors = type.GetConstructors();
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				ParameterInfo[] parameters = constructorInfo.GetParameters();
				Type[] array2 = parameters.Select<ParameterInfo, Type>((ParameterInfo p) => p.ParameterType).ToArray<Type>();
				if (array2.Length == args.Length + 1)
				{
					if (array2.Skip<Type>(1).Zip<Type, object, bool>(args, new Func<Type, object, bool>(AppBuilder.TestArgForParameter)).All<bool>((bool x) => x))
					{
						ParameterExpression[] array3 = parameters.Select<ParameterInfo, ParameterExpression>((ParameterInfo p) => Expression.Parameter(p.ParameterType, p.Name)).ToArray<ParameterExpression>();
						NewExpression newExpression = Expression.New(constructorInfo, array3);
						middlewareDelegate = Expression.Lambda(newExpression, array3).Compile();
						return Tuple.Create<Type, Delegate, object[]>(parameters[0].ParameterType, middlewareDelegate, args);
					}
				}
			}
			throw new MissingMethodException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_NoConstructorFound, new object[]
			{
				type.FullName,
				args.Length + 1
			}));
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00005BF7 File Offset: 0x00003DF7
		private static bool TestArgForParameter(Type parameterType, object arg)
		{
			return (arg == null && !parameterType.IsValueType) || parameterType.IsInstanceOfType(arg);
		}

		// Token: 0x04000088 RID: 136
		private static readonly Func<IDictionary<string, object>, Task> NotFound = new Func<IDictionary<string, object>, Task>(new NotFound().Invoke);

		// Token: 0x04000089 RID: 137
		private readonly IList<Tuple<Type, Delegate, object[]>> _middleware;

		// Token: 0x0400008A RID: 138
		private readonly IDictionary<Tuple<Type, Type>, Delegate> _conversions;

		// Token: 0x0400008B RID: 139
		private readonly IDictionary<string, object> _properties;
	}
}
