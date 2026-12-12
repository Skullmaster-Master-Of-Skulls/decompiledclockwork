using System;
using System.Collections.Specialized;
using System.Reflection;

namespace System.Web.Services.Protocols
{
	/// <summary>Serves as a base class for readers of incoming request parameters for Web services implemented using HTTP but without SOAP.</summary>
	// Token: 0x02000123 RID: 291
	public abstract class ValueCollectionParameterReader : MimeParameterReader
	{
		/// <summary>Initializes an instance.</summary>
		/// <param name="o">A <see cref="T:System.Reflection.ParameterInfo" /> array, obtained through the <see cref="P:System.Web.Services.Protocols.LogicalMethodInfo.InParameters" /> property of the <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> class.</param>
		// Token: 0x060009DC RID: 2524 RVA: 0x000443A7 File Offset: 0x000425A7
		public override void Initialize(object o)
		{
			this.paramInfos = (ParameterInfo[])o;
		}

		/// <summary>Returns an initializer for the specified method.</summary>
		/// <param name="methodInfo">A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> that specifies the Web method for which the initializer is obtained.</param>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> representing the Web method.</returns>
		// Token: 0x060009DD RID: 2525 RVA: 0x00044239 File Offset: 0x00042439
		public override object GetInitializer(LogicalMethodInfo methodInfo)
		{
			if (!ValueCollectionParameterReader.IsSupported(methodInfo))
			{
				return null;
			}
			return methodInfo.InParameters;
		}

		/// <summary>Translates a collection of name/value pairs into an array of objects representing method parameter values.</summary>
		/// <param name="collection">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> object that specifies the collection of name/value pairs containing method parameter names and values.</param>
		/// <returns>An array of <see cref="T:System.Object" /> objects representing method parameter values.</returns>
		// Token: 0x060009DE RID: 2526 RVA: 0x000443B8 File Offset: 0x000425B8
		protected object[] Read(NameValueCollection collection)
		{
			object[] array = new object[this.paramInfos.Length];
			for (int i = 0; i < this.paramInfos.Length; i++)
			{
				ParameterInfo parameterInfo = this.paramInfos[i];
				if (parameterInfo.ParameterType.IsArray)
				{
					string[] values = collection.GetValues(parameterInfo.Name);
					Type elementType = parameterInfo.ParameterType.GetElementType();
					Array array2 = Array.CreateInstance(elementType, values.Length);
					for (int j = 0; j < values.Length; j++)
					{
						string text = values[j];
						array2.SetValue(ScalarFormatter.FromString(text, elementType), j);
					}
					array[i] = array2;
				}
				else
				{
					string text2 = collection[parameterInfo.Name];
					if (text2 == null)
					{
						throw new InvalidOperationException(Res.GetString("WebMissingParameter", new object[] { parameterInfo.Name }));
					}
					array[i] = ScalarFormatter.FromString(text2, parameterInfo.ParameterType);
				}
			}
			return array;
		}

		/// <summary>Determines whether a method definition's parameter definitions are supported by the <see cref="T:System.Web.Services.Protocols.ValueCollectionParameterReader" /> class.</summary>
		/// <param name="methodInfo">A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> that specifies the method to check.</param>
		/// <returns>
		///     <see langword="true" /> if a method's parameter definitions are supported by the reader; otherwise, <see langword="false" />.</returns>
		// Token: 0x060009DF RID: 2527 RVA: 0x0004449C File Offset: 0x0004269C
		public static bool IsSupported(LogicalMethodInfo methodInfo)
		{
			if (methodInfo.OutParameters.Length != 0)
			{
				return false;
			}
			ParameterInfo[] inParameters = methodInfo.InParameters;
			for (int i = 0; i < inParameters.Length; i++)
			{
				if (!ValueCollectionParameterReader.IsSupported(inParameters[i]))
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Determines whether a particular parameter type is supported by the <see cref="T:System.Web.Services.Protocols.ValueCollectionParameterReader" /> class.</summary>
		/// <param name="paramInfo">A <see cref="T:System.Reflection.ParameterInfo" /> that specifies the parameter to check.</param>
		/// <returns>
		///     <see langword="true" /> if a method's parameter definitions are supported by the reader; otherwise, <see langword="false" />.</returns>
		// Token: 0x060009E0 RID: 2528 RVA: 0x000444D8 File Offset: 0x000426D8
		public static bool IsSupported(ParameterInfo paramInfo)
		{
			Type type = paramInfo.ParameterType;
			if (type.IsArray)
			{
				type = type.GetElementType();
			}
			return ScalarFormatter.IsTypeSupported(type);
		}

		// Token: 0x040005EF RID: 1519
		private ParameterInfo[] paramInfos;
	}
}
