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
	// Token: 0x02000159 RID: 345
	internal class AppBuilder : IAppBuilder
	{
		// Token: 0x06000999 RID: 2457 RVA: 0x0001F0C8 File Offset: 0x0001D2C8
		public AppBuilder()
		{
			this._properties = new Dictionary<string, object>();
			this._conversions = new Dictionary<Tuple<Type, Type>, Delegate>();
			this._middleware = new List<Tuple<Type, Delegate, object[]>>();
			this._properties["builder.AddSignatureConversion"] = new Action<Delegate>(this.AddSignatureConversion);
			this._properties["builder.DefaultApp"] = AppBuilder.NotFound;
			SignatureConversions.AddConversions(this);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0001F138 File Offset: 0x0001D338
		internal AppBuilder(IDictionary<Tuple<Type, Type>, Delegate> conversions, IDictionary<string, object> properties)
		{
			this._properties = properties;
			this._conversions = conversions;
			this._middleware = new List<Tuple<Type, Delegate, object[]>>();
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0001F15C File Offset: 0x0001D35C
		public IDictionary<string, object> Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0001F164 File Offset: 0x0001D364
		public IAppBuilder Use(object middleware, params object[] args)
		{
			this._middleware.Add(AppBuilder.ToMiddlewareFactory(middleware, args));
			return this;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0001F17C File Offset: 0x0001D37C
		public IAppBuilder New()
		{
			return new AppBuilder(this._conversions, this._properties);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0001F190 File Offset: 0x0001D390
		public object Build(Type returnType)
		{
			return this.BuildInternal(returnType);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0001F19C File Offset: 0x0001D39C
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

		// Token: 0x060009A0 RID: 2464 RVA: 0x0001F200 File Offset: 0x0001D400
		private static Type GetParameterType(Delegate function)
		{
			ParameterInfo[] parameters = function.Method.GetParameters();
			if (parameters.Length < 1)
			{
				return null;
			}
			return parameters[0].ParameterType;
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0001F234 File Offset: 0x0001D434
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

		// Token: 0x060009A2 RID: 2466 RVA: 0x0001F300 File Offset: 0x0001D500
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

		// Token: 0x060009A3 RID: 2467 RVA: 0x0001F36C File Offset: 0x0001D56C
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

		// Token: 0x060009A4 RID: 2468 RVA: 0x0001F418 File Offset: 0x0001D618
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

		// Token: 0x060009A5 RID: 2469 RVA: 0x0001F4F4 File Offset: 0x0001D6F4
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

		// Token: 0x060009A6 RID: 2470 RVA: 0x0001F5F0 File Offset: 0x0001D7F0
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

		// Token: 0x060009A7 RID: 2471 RVA: 0x0001F68C File Offset: 0x0001D88C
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

		// Token: 0x060009A8 RID: 2472 RVA: 0x0001F7EC File Offset: 0x0001D9EC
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

		// Token: 0x060009A9 RID: 2473 RVA: 0x0001F920 File Offset: 0x0001DB20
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

		// Token: 0x060009AA RID: 2474 RVA: 0x0001FA88 File Offset: 0x0001DC88
		private static bool TestArgForParameter(Type parameterType, object arg)
		{
			return (arg == null && !parameterType.IsValueType) || parameterType.IsInstanceOfType(arg);
		}

		// Token: 0x040002FD RID: 765
		private static readonly Func<IDictionary<string, object>, Task> NotFound = new Func<IDictionary<string, object>, Task>(new NotFound().Invoke);

		// Token: 0x040002FE RID: 766
		private readonly IList<Tuple<Type, Delegate, object[]>> _middleware;

		// Token: 0x040002FF RID: 767
		private readonly IDictionary<Tuple<Type, Type>, Delegate> _conversions;

		// Token: 0x04000300 RID: 768
		private readonly IDictionary<string, object> _properties;
	}
}
