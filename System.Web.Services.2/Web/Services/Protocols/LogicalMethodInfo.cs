using System;
using System.Collections;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the attributes and metadata for an XML Web service method. This class cannot be inherited.</summary>
	// Token: 0x020000E3 RID: 227
	public sealed class LogicalMethodInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> class with the <see cref="T:System.Reflection.MethodInfo" /> passed in.</summary>
		/// <param name="methodInfo">A <see cref="T:System.Reflection.MethodInfo" /> to initialize the properties of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> common to the <see cref="T:System.Reflection.MethodInfo" />. </param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Reflection.MethodBase.IsStatic" /> property of the <paramref name="methodInfo" /> parameter is <see langword="true" />.-or- The <see cref="M:System.Reflection.MethodBase.GetParameters" /> method of the <paramref name="methodInfo" /> parameter does not contain all the parameters required by the method represented by the instance of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />. </exception>
		// Token: 0x06000792 RID: 1938 RVA: 0x000398FA File Offset: 0x00037AFA
		public LogicalMethodInfo(MethodInfo methodInfo)
			: this(methodInfo, null)
		{
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00039904 File Offset: 0x00037B04
		internal LogicalMethodInfo(MethodInfo methodInfo, WebMethod webMethod)
		{
			if (methodInfo.IsStatic)
			{
				throw new InvalidOperationException(Res.GetString("WebMethodStatic", new object[] { methodInfo.Name }));
			}
			this.methodInfo = methodInfo;
			if (webMethod != null)
			{
				this.binding = webMethod.binding;
				this.attribute = webMethod.attribute;
				this.declaration = webMethod.declaration;
			}
			MethodInfo methodInfo2 = ((this.declaration != null) ? this.declaration : methodInfo);
			this.parameters = methodInfo2.GetParameters();
			this.inParams = LogicalMethodInfo.GetInParameters(methodInfo2, this.parameters, 0, this.parameters.Length, false);
			this.outParams = LogicalMethodInfo.GetOutParameters(methodInfo2, this.parameters, 0, this.parameters.Length, false);
			this.retType = methodInfo2.ReturnType;
			this.isVoid = this.retType == typeof(void);
			this.methodName = methodInfo2.Name;
			this.attributes = new Hashtable();
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00039A08 File Offset: 0x00037C08
		private LogicalMethodInfo(MethodInfo beginMethodInfo, MethodInfo endMethodInfo, WebMethod webMethod)
		{
			this.methodInfo = beginMethodInfo;
			this.endMethodInfo = endMethodInfo;
			this.methodName = beginMethodInfo.Name.Substring(5);
			if (webMethod != null)
			{
				this.binding = webMethod.binding;
				this.attribute = webMethod.attribute;
				this.declaration = webMethod.declaration;
			}
			ParameterInfo[] array = beginMethodInfo.GetParameters();
			if (array.Length < 2 || array[array.Length - 1].ParameterType != typeof(object) || array[array.Length - 2].ParameterType != typeof(AsyncCallback))
			{
				throw new InvalidOperationException(Res.GetString("WebMethodMissingParams", new object[]
				{
					beginMethodInfo.DeclaringType.FullName,
					beginMethodInfo.Name,
					typeof(AsyncCallback).FullName,
					typeof(object).FullName
				}));
			}
			this.stateParam = array[array.Length - 1];
			this.callbackParam = array[array.Length - 2];
			this.inParams = LogicalMethodInfo.GetInParameters(beginMethodInfo, array, 0, array.Length - 2, true);
			ParameterInfo[] array2 = endMethodInfo.GetParameters();
			this.resultParam = array2[0];
			this.outParams = LogicalMethodInfo.GetOutParameters(endMethodInfo, array2, 1, array2.Length - 1, true);
			this.parameters = new ParameterInfo[this.inParams.Length + this.outParams.Length];
			this.inParams.CopyTo(this.parameters, 0);
			this.outParams.CopyTo(this.parameters, this.inParams.Length);
			this.retType = endMethodInfo.ReturnType;
			this.isVoid = this.retType == typeof(void);
			this.attributes = new Hashtable();
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the current <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</returns>
		// Token: 0x06000795 RID: 1941 RVA: 0x00039BC5 File Offset: 0x00037DC5
		public override string ToString()
		{
			return this.methodInfo.ToString();
		}

		/// <summary>Invokes the method represented by the current <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</summary>
		/// <param name="target">The instance of the <see cref="T:System.Object" /> to invoke the method. </param>
		/// <param name="values">An argument list for the invoked method. This is an array of objects with the same number, order, and type as the parameters of the method. If the method does not require any parameters, the <paramref name="values" /> parameter should be <see langword="null" />. </param>
		/// <returns>An array of type <see cref="T:System.Object" /> representing the return value and out parameters of the invoked method.</returns>
		/// <exception cref="T:System.Reflection.TargetException">The <paramref name="target" /> parameter is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">The number, type, and order of parameters in the <paramref name="values" /> parameter do not match the signature of the invoked method. </exception>
		/// <exception cref="T:System.MemberAccessException">The caller does not have permission to invoke the method. </exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The invoked method throws an exception. </exception>
		// Token: 0x06000796 RID: 1942 RVA: 0x00039BD4 File Offset: 0x00037DD4
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public object[] Invoke(object target, object[] values)
		{
			if (this.outParams.Length != 0)
			{
				object[] array = new object[this.parameters.Length];
				for (int i = 0; i < this.inParams.Length; i++)
				{
					array[this.inParams[i].Position] = values[i];
				}
				values = array;
			}
			object obj = this.methodInfo.Invoke(target, values);
			if (this.outParams.Length != 0)
			{
				int num = this.outParams.Length;
				if (!this.isVoid)
				{
					num++;
				}
				object[] array2 = new object[num];
				num = 0;
				if (!this.isVoid)
				{
					array2[num++] = obj;
				}
				for (int j = 0; j < this.outParams.Length; j++)
				{
					array2[num++] = values[this.outParams[j].Position];
				}
				return array2;
			}
			if (this.isVoid)
			{
				return LogicalMethodInfo.emptyObjectArray;
			}
			return new object[] { obj };
		}

		/// <summary>Begins an asynchronous invocation of the method represented by this <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</summary>
		/// <param name="target">The instance of the <see cref="T:System.Object" /> on which to invoke the method on. </param>
		/// <param name="values">An argument list for the invoked method. This is an array of objects with the same number, order, and type as the parameters of the method. If the method does not require any parameters, <paramref name="values" /> should be <see langword="null" />. </param>
		/// <param name="callback">The delegate to call when the asynchronous invoke is complete. If <paramref name="callback" /> is <see langword="null" />, the delegate is not called. </param>
		/// <param name="asyncState">State information that is passed on to the delegate. </param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> which is passed to <see cref="M:System.Web.Services.Protocols.LogicalMethodInfo.EndInvoke(System.Object,System.IAsyncResult)" /> to obtain the return values from the remote method call.</returns>
		/// <exception cref="T:System.Reflection.TargetException">The <paramref name="target" /> parameteris <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">The number, type, and order of parameters in <paramref name="values" /> do not match the signature of the invoked method. </exception>
		/// <exception cref="T:System.MemberAccessException">The caller does not have permission to invoke the method. </exception>
		// Token: 0x06000797 RID: 1943 RVA: 0x00039CB4 File Offset: 0x00037EB4
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public IAsyncResult BeginInvoke(object target, object[] values, AsyncCallback callback, object asyncState)
		{
			object[] array = new object[values.Length + 2];
			values.CopyTo(array, 0);
			array[values.Length] = callback;
			array[values.Length + 1] = asyncState;
			return (IAsyncResult)this.methodInfo.Invoke(target, array);
		}

		/// <summary>Ends an asynchronous invocation of the method represented by the current <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</summary>
		/// <param name="target">The instance of the <see cref="T:System.Object" /> on which to invoke the method. </param>
		/// <param name="asyncResult">The <see cref="T:System.IAsyncResult" /> returned from <see cref="M:System.Web.Services.Protocols.LogicalMethodInfo.BeginInvoke(System.Object,System.Object[],System.AsyncCallback,System.Object)" />. </param>
		/// <returns>An array of objects containing the return value and any by-reference or out parameters of the derived class method.</returns>
		/// <exception cref="T:System.Reflection.TargetException">The <paramref name="target" /> parameter is <see langword="null" />. </exception>
		/// <exception cref="T:System.MemberAccessException">The caller does not have permission to invoke the method. </exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The invoked method throws an exception. </exception>
		// Token: 0x06000798 RID: 1944 RVA: 0x00039CF8 File Offset: 0x00037EF8
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public object[] EndInvoke(object target, IAsyncResult asyncResult)
		{
			object[] array = new object[this.outParams.Length + 1];
			array[0] = asyncResult;
			object obj = this.endMethodInfo.Invoke(target, array);
			if (!this.isVoid)
			{
				array[0] = obj;
				return array;
			}
			if (this.outParams.Length != 0)
			{
				object[] array2 = new object[this.outParams.Length];
				Array.Copy(array, 1, array2, 0, array2.Length);
				return array2;
			}
			return LogicalMethodInfo.emptyObjectArray;
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x00039D5F File Offset: 0x00037F5F
		internal WebServiceBindingAttribute Binding
		{
			get
			{
				return this.binding;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00039D67 File Offset: 0x00037F67
		internal MethodInfo Declaration
		{
			get
			{
				return this.declaration;
			}
		}

		/// <summary>Gets the class that declares the method represented by the current <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</summary>
		/// <returns>The <see cref="T:System.Type" /> for the class declaring the method represented by the <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</returns>
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00039D6F File Offset: 0x00037F6F
		public Type DeclaringType
		{
			get
			{
				return this.methodInfo.DeclaringType;
			}
		}

		/// <summary>Gets the name of the method represented by this <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</summary>
		/// <returns>The name of the method represented by this <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</returns>
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00039D7C File Offset: 0x00037F7C
		public string Name
		{
			get
			{
				return this.methodName;
			}
		}

		/// <summary>Gets the return value of a <see langword="Begin" /> asynchronous method invocation.</summary>
		/// <returns>A <see cref="T:System.Reflection.ParameterInfo" /> representing the <see cref="T:System.IAsyncResult" /> returned from a <see langword="Begin" /> asynchronous method invocation.</returns>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00039D84 File Offset: 0x00037F84
		public ParameterInfo AsyncResultParameter
		{
			get
			{
				return this.resultParam;
			}
		}

		/// <summary>Gets the parameter information for the <paramref name="AsyncCallback" /> parameter of a Begin method in an asynchronous invocation.</summary>
		/// <returns>A <see cref="T:System.Reflection.ParameterInfo" /> representing the <paramref name="AsyncCallback" /> parameter of a <see langword="Begin" /> asynchronous method invocation.</returns>
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x00039D8C File Offset: 0x00037F8C
		public ParameterInfo AsyncCallbackParameter
		{
			get
			{
				return this.callbackParam;
			}
		}

		/// <summary>Gets the parameter information for the <paramref name="AsyncState" /> parameter of a <see langword="Begin" /> method in an asynchronous invocation.</summary>
		/// <returns>A <see cref="T:System.Reflection.ParameterInfo" /> representing the <paramref name="AsyncState" /> parameter of a <see langword="Begin" /> method in an asynchronous invocation.</returns>
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00039D94 File Offset: 0x00037F94
		public ParameterInfo AsyncStateParameter
		{
			get
			{
				return this.stateParam;
			}
		}

		/// <summary>Gets the return type of this method.</summary>
		/// <returns>The <see cref="T:System.Type" /> returned by this method.</returns>
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00039D9C File Offset: 0x00037F9C
		public Type ReturnType
		{
			get
			{
				return this.retType;
			}
		}

		/// <summary>Gets a value indicating whether the return type for the method represented by the instance of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> is <see langword="void" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the return type is void; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00039DA4 File Offset: 0x00037FA4
		public bool IsVoid
		{
			get
			{
				return this.isVoid;
			}
		}

		/// <summary>Gets a value indicating whether the method represented by the instance of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> is invoked asynchronously.</summary>
		/// <returns>
		///     <see langword="true" /> if the method is invoked asynchronously; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00039DAC File Offset: 0x00037FAC
		public bool IsAsync
		{
			get
			{
				return this.endMethodInfo != null;
			}
		}

		/// <summary>Gets the parameters passed into the method represented by the instance of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</summary>
		/// <returns>An array of type <see cref="T:System.Reflection.ParameterInfo" /> containing the parameters passed into the method represented by the instance of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</returns>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00039DBA File Offset: 0x00037FBA
		public ParameterInfo[] InParameters
		{
			get
			{
				return this.inParams;
			}
		}

		/// <summary>Gets the out parameters for the method.</summary>
		/// <returns>An array of <see cref="T:System.Reflection.ParameterInfo" /> representing the out parameters for the method, in order.</returns>
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00039DC2 File Offset: 0x00037FC2
		public ParameterInfo[] OutParameters
		{
			get
			{
				return this.outParams;
			}
		}

		/// <summary>Gets the parameters for the method.</summary>
		/// <returns>An array of <see cref="T:System.Reflection.ParameterInfo" /> representing the parameters for the method.</returns>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00039DCA File Offset: 0x00037FCA
		public ParameterInfo[] Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		/// <summary>Returns the custom attributes applied to the specified type.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to which the custom attributes are applied. </param>
		/// <returns>An array of <see cref="T:System.Object" /> containing the custom attributes applied to <paramref name="type" />.</returns>
		/// <exception cref="T:System.TypeLoadException">The custom attribute type can not be loaded. </exception>
		// Token: 0x060007A6 RID: 1958 RVA: 0x00039DD4 File Offset: 0x00037FD4
		public object[] GetCustomAttributes(Type type)
		{
			object[] array = null;
			array = (object[])this.attributes[type];
			if (array != null)
			{
				return array;
			}
			Hashtable hashtable = this.attributes;
			lock (hashtable)
			{
				array = (object[])this.attributes[type];
				if (array == null)
				{
					if (this.declaration != null)
					{
						object[] customAttributes = this.declaration.GetCustomAttributes(type, false);
						object[] customAttributes2 = this.methodInfo.GetCustomAttributes(type, false);
						if (customAttributes2.Length != 0)
						{
							if (!LogicalMethodInfo.CanMerge(type))
							{
								throw new InvalidOperationException(Res.GetString("ContractOverride", new object[]
								{
									this.methodInfo.Name,
									this.methodInfo.DeclaringType.FullName,
									this.declaration.DeclaringType.FullName,
									this.declaration.ToString(),
									customAttributes2[0].ToString()
								}));
							}
							ArrayList arrayList = new ArrayList();
							for (int i = 0; i < customAttributes.Length; i++)
							{
								arrayList.Add(customAttributes[i]);
							}
							for (int j = 0; j < customAttributes2.Length; j++)
							{
								arrayList.Add(customAttributes2[j]);
							}
							array = (object[])arrayList.ToArray(type);
						}
						else
						{
							array = customAttributes;
						}
					}
					else
					{
						array = this.methodInfo.GetCustomAttributes(type, false);
					}
					this.attributes[type] = array;
				}
			}
			return array;
		}

		/// <summary>Returns the first custom attribute applied to the type, if any custom attributes are applied to the type.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> to which the custom attributes are applied. </param>
		/// <returns>An <see cref="T:System.Object" /> containing the first custom attribute applied to the <paramref name="type" /> parameter.</returns>
		/// <exception cref="T:System.TypeLoadException">The custom attribute type can not be loaded. </exception>
		// Token: 0x060007A7 RID: 1959 RVA: 0x00039F64 File Offset: 0x00038164
		public object GetCustomAttribute(Type type)
		{
			object[] customAttributes = this.GetCustomAttributes(type);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			return customAttributes[0];
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x00039F82 File Offset: 0x00038182
		internal WebMethodAttribute MethodAttribute
		{
			get
			{
				if (this.attribute == null)
				{
					this.attribute = (WebMethodAttribute)this.GetCustomAttribute(typeof(WebMethodAttribute));
					if (this.attribute == null)
					{
						this.attribute = new WebMethodAttribute();
					}
				}
				return this.attribute;
			}
		}

		/// <summary>Gets the custom attributes applied to the method.</summary>
		/// <returns>An <see cref="T:System.Reflection.ICustomAttributeProvider" /> representing the custom attributes for the method.</returns>
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00039FC0 File Offset: 0x000381C0
		public ICustomAttributeProvider CustomAttributeProvider
		{
			get
			{
				return this.methodInfo;
			}
		}

		/// <summary>Gets the custom attributes for the return type.</summary>
		/// <returns>An <see cref="T:System.Reflection.ICustomAttributeProvider" /> representing the custom attributes for the return type.</returns>
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x00039FC8 File Offset: 0x000381C8
		public ICustomAttributeProvider ReturnTypeCustomAttributeProvider
		{
			get
			{
				if (this.declaration != null)
				{
					return this.declaration.ReturnTypeCustomAttributes;
				}
				return this.methodInfo.ReturnTypeCustomAttributes;
			}
		}

		/// <summary>Gets the attributes and metadata for a synchronous method.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> representing the attributes and metadata for a method. If <see cref="P:System.Web.Services.Protocols.LogicalMethodInfo.IsAsync" /> is <see langword="true" />, then the value of this property is <see langword="null" />.</returns>
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00039FEF File Offset: 0x000381EF
		public MethodInfo MethodInfo
		{
			get
			{
				if (!(this.endMethodInfo == null))
				{
					return null;
				}
				return this.methodInfo;
			}
		}

		/// <summary>Gets the attributes and metadata for a <see langword="Begin" /> method in an asynchronous invocation.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> representing the attributes and metadata for a <see langword="Begin" /> asynchronous method invocation.</returns>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00039FC0 File Offset: 0x000381C0
		public MethodInfo BeginMethodInfo
		{
			get
			{
				return this.methodInfo;
			}
		}

		/// <summary>Gets the attributes and metadata for an <see langword="End" /> method of an asynchronous invocation to a method.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> representing the attributes and metadata for an <see langword="End" /> asynchronous method invocation.</returns>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0003A007 File Offset: 0x00038207
		public MethodInfo EndMethodInfo
		{
			get
			{
				return this.endMethodInfo;
			}
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0003A010 File Offset: 0x00038210
		private static ParameterInfo[] GetInParameters(MethodInfo methodInfo, ParameterInfo[] paramInfos, int start, int length, bool mustBeIn)
		{
			int num = 0;
			for (int i = 0; i < length; i++)
			{
				ParameterInfo parameterInfo = paramInfos[i + start];
				if (LogicalMethodInfo.IsInParameter(parameterInfo))
				{
					num++;
				}
				else if (mustBeIn)
				{
					throw new InvalidOperationException(Res.GetString("WebBadOutParameter", new object[]
					{
						parameterInfo.Name,
						methodInfo.DeclaringType.FullName,
						parameterInfo.Name
					}));
				}
			}
			ParameterInfo[] array = new ParameterInfo[num];
			num = 0;
			for (int j = 0; j < length; j++)
			{
				ParameterInfo parameterInfo2 = paramInfos[j + start];
				if (LogicalMethodInfo.IsInParameter(parameterInfo2))
				{
					array[num++] = parameterInfo2;
				}
			}
			return array;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0003A0B0 File Offset: 0x000382B0
		private static ParameterInfo[] GetOutParameters(MethodInfo methodInfo, ParameterInfo[] paramInfos, int start, int length, bool mustBeOut)
		{
			int num = 0;
			for (int i = 0; i < length; i++)
			{
				ParameterInfo parameterInfo = paramInfos[i + start];
				if (LogicalMethodInfo.IsOutParameter(parameterInfo))
				{
					num++;
				}
				else if (mustBeOut)
				{
					throw new InvalidOperationException(Res.GetString("WebInOutParameter", new object[]
					{
						parameterInfo.Name,
						methodInfo.DeclaringType.FullName,
						parameterInfo.Name
					}));
				}
			}
			ParameterInfo[] array = new ParameterInfo[num];
			num = 0;
			for (int j = 0; j < length; j++)
			{
				ParameterInfo parameterInfo2 = paramInfos[j + start];
				if (LogicalMethodInfo.IsOutParameter(parameterInfo2))
				{
					array[num++] = parameterInfo2;
				}
			}
			return array;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0003A14D File Offset: 0x0003834D
		private static bool IsInParameter(ParameterInfo paramInfo)
		{
			return !paramInfo.IsOut;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0003A158 File Offset: 0x00038358
		private static bool IsOutParameter(ParameterInfo paramInfo)
		{
			return paramInfo.IsOut || paramInfo.ParameterType.IsByRef;
		}

		/// <summary>Returns a value indicating whether the method passed in represents a <see langword="Begin" /> method of an asynchronous invocation.</summary>
		/// <param name="methodInfo">The <see cref="T:System.Reflection.MethodInfo" /> that might be a <see langword="Begin" /> method of an asynchronous invocation. </param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="methodInfo" /> parameter is a <see langword="Begin" /> method of an asynchronous invocation; otherwise, <see langword="false" />.</returns>
		// Token: 0x060007B2 RID: 1970 RVA: 0x0003A16F File Offset: 0x0003836F
		public static bool IsBeginMethod(MethodInfo methodInfo)
		{
			return typeof(IAsyncResult).IsAssignableFrom(methodInfo.ReturnType) && methodInfo.Name.StartsWith("Begin", StringComparison.Ordinal);
		}

		/// <summary>Returns a value indicating whether the method passed in represents an <see langword="End" /> method of an asynchronous invocation.</summary>
		/// <param name="methodInfo">The <see cref="T:System.Reflection.MethodInfo" /> that might be an <see langword="End" /> method of an asynchronous invocation. </param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="methodInfo" /> parameter is an <see langword="End" /> method of an asynchronous invocation; otherwise, <see langword="false" />.</returns>
		// Token: 0x060007B3 RID: 1971 RVA: 0x0003A19C File Offset: 0x0003839C
		public static bool IsEndMethod(MethodInfo methodInfo)
		{
			ParameterInfo[] array = methodInfo.GetParameters();
			return array.Length != 0 && typeof(IAsyncResult).IsAssignableFrom(array[0].ParameterType) && methodInfo.Name.StartsWith("End", StringComparison.Ordinal);
		}

		/// <summary>Given an array of <see cref="T:System.Reflection.MethodInfo" /> that can contain information about both asynchronous and synchronous methods, creates an array of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</summary>
		/// <param name="methodInfos">An array of <see cref="T:System.Reflection.MethodInfo" /> representing the asynchronous and synchronous methods for which to create <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> objects. </param>
		/// <returns>An array of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />, representing the methods within <paramref name="methodInfos" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">A <see langword="Begin" /> asynchronous method is included in <paramref name="methodInfos" /> without a corresponding <see langword="End" /> method. </exception>
		// Token: 0x060007B4 RID: 1972 RVA: 0x0003A1E0 File Offset: 0x000383E0
		public static LogicalMethodInfo[] Create(MethodInfo[] methodInfos)
		{
			return LogicalMethodInfo.Create(methodInfos, (LogicalMethodTypes)3, null);
		}

		/// <summary>Given an array of <see cref="T:System.Reflection.MethodInfo" />, where the returned array of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> can be restricted to only asynchronous or synchronous methods, creates an array of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />.</summary>
		/// <param name="methodInfos">An array of <see cref="T:System.Reflection.MethodInfo" /> representing the asynchronous and synchronous methods for which to create <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> objects. </param>
		/// <param name="types">A bitwise combination of the <see cref="T:System.Web.Services.Protocols.LogicalMethodTypes" /> values. Determines whether just asynchronous or synchronous methods or both are included in the returned array of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />. </param>
		/// <returns>An array of <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />, representing the methods within <paramref name="methodInfos" />, filtered by the value of <paramref name="types" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">A <see langword="Begin" /> asynchronous method is included in <paramref name="methodInfos" /> without a corresponding <see langword="End" /> method. </exception>
		// Token: 0x060007B5 RID: 1973 RVA: 0x0003A1EA File Offset: 0x000383EA
		public static LogicalMethodInfo[] Create(MethodInfo[] methodInfos, LogicalMethodTypes types)
		{
			return LogicalMethodInfo.Create(methodInfos, types, null);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0003A1F4 File Offset: 0x000383F4
		internal static LogicalMethodInfo[] Create(MethodInfo[] methodInfos, LogicalMethodTypes types, Hashtable declarations)
		{
			ArrayList arrayList = (((types & LogicalMethodTypes.Async) != (LogicalMethodTypes)0) ? new ArrayList() : null);
			Hashtable hashtable = (((types & LogicalMethodTypes.Async) != (LogicalMethodTypes)0) ? new Hashtable() : null);
			ArrayList arrayList2 = (((types & LogicalMethodTypes.Sync) != (LogicalMethodTypes)0) ? new ArrayList() : null);
			foreach (MethodInfo methodInfo in methodInfos)
			{
				if (LogicalMethodInfo.IsBeginMethod(methodInfo))
				{
					if (arrayList != null)
					{
						arrayList.Add(methodInfo);
					}
				}
				else if (LogicalMethodInfo.IsEndMethod(methodInfo))
				{
					if (hashtable != null)
					{
						hashtable.Add(methodInfo.Name, methodInfo);
					}
				}
				else if (arrayList2 != null)
				{
					arrayList2.Add(methodInfo);
				}
			}
			int num = ((arrayList == null) ? 0 : arrayList.Count);
			int num2 = ((arrayList2 == null) ? 0 : arrayList2.Count);
			int num3 = num2 + num;
			LogicalMethodInfo[] array = new LogicalMethodInfo[num3];
			num3 = 0;
			for (int j = 0; j < num2; j++)
			{
				MethodInfo methodInfo2 = (MethodInfo)arrayList2[j];
				WebMethod webMethod = ((declarations == null) ? null : ((WebMethod)declarations[methodInfo2]));
				array[num3] = new LogicalMethodInfo(methodInfo2, webMethod);
				array[num3].CheckContractOverride();
				num3++;
			}
			for (int k = 0; k < num; k++)
			{
				MethodInfo methodInfo3 = (MethodInfo)arrayList[k];
				string text = "End" + methodInfo3.Name.Substring(5);
				MethodInfo methodInfo4 = (MethodInfo)hashtable[text];
				if (methodInfo4 == null)
				{
					throw new InvalidOperationException(Res.GetString("WebAsyncMissingEnd", new object[]
					{
						methodInfo3.DeclaringType.FullName,
						methodInfo3.Name,
						text
					}));
				}
				WebMethod webMethod2 = ((declarations == null) ? null : ((WebMethod)declarations[methodInfo3]));
				array[num3++] = new LogicalMethodInfo(methodInfo3, methodInfo4, webMethod2);
			}
			return array;
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0003A3BA File Offset: 0x000385BA
		internal static HashAlgorithm HashAlgorithm
		{
			get
			{
				if (LogicalMethodInfo.hash == null)
				{
					LogicalMethodInfo.hash = SHA256.Create();
				}
				return LogicalMethodInfo.hash;
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0003A3D4 File Offset: 0x000385D4
		internal string GetKey()
		{
			if (this.methodInfo == null)
			{
				return string.Empty;
			}
			string text = this.methodInfo.DeclaringType.FullName + ":" + this.methodInfo.ToString();
			if (text.Length > 1024)
			{
				byte[] array = LogicalMethodInfo.HashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(text));
				text = Convert.ToBase64String(array);
			}
			return text;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0003A448 File Offset: 0x00038648
		internal void CheckContractOverride()
		{
			if (this.declaration == null)
			{
				return;
			}
			this.methodInfo.GetParameters();
			ParameterInfo[] array = this.methodInfo.GetParameters();
			foreach (ParameterInfo parameterInfo in array)
			{
				object[] customAttributes = parameterInfo.GetCustomAttributes(false);
				foreach (object obj in customAttributes)
				{
					if (obj.GetType().Namespace == "System.Xml.Serialization")
					{
						throw new InvalidOperationException(Res.GetString("ContractOverride", new object[]
						{
							this.methodInfo.Name,
							this.methodInfo.DeclaringType.FullName,
							this.declaration.DeclaringType.FullName,
							this.declaration.ToString(),
							obj.ToString()
						}));
					}
				}
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0003A53D File Offset: 0x0003873D
		internal static bool CanMerge(Type type)
		{
			return type == typeof(SoapHeaderAttribute) || typeof(SoapExtensionAttribute).IsAssignableFrom(type);
		}

		// Token: 0x04000502 RID: 1282
		private MethodInfo methodInfo;

		// Token: 0x04000503 RID: 1283
		private MethodInfo endMethodInfo;

		// Token: 0x04000504 RID: 1284
		private ParameterInfo[] inParams;

		// Token: 0x04000505 RID: 1285
		private ParameterInfo[] outParams;

		// Token: 0x04000506 RID: 1286
		private ParameterInfo[] parameters;

		// Token: 0x04000507 RID: 1287
		private Hashtable attributes;

		// Token: 0x04000508 RID: 1288
		private Type retType;

		// Token: 0x04000509 RID: 1289
		private ParameterInfo callbackParam;

		// Token: 0x0400050A RID: 1290
		private ParameterInfo stateParam;

		// Token: 0x0400050B RID: 1291
		private ParameterInfo resultParam;

		// Token: 0x0400050C RID: 1292
		private string methodName;

		// Token: 0x0400050D RID: 1293
		private bool isVoid;

		// Token: 0x0400050E RID: 1294
		private static object[] emptyObjectArray = new object[0];

		// Token: 0x0400050F RID: 1295
		private WebServiceBindingAttribute binding;

		// Token: 0x04000510 RID: 1296
		private WebMethodAttribute attribute;

		// Token: 0x04000511 RID: 1297
		private MethodInfo declaration;

		// Token: 0x04000512 RID: 1298
		private static HashAlgorithm hash;
	}
}
