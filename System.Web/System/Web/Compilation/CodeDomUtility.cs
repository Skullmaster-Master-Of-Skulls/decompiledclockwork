using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000830 RID: 2096
	internal static class CodeDomUtility
	{
		// Token: 0x060063F7 RID: 25591 RVA: 0x0015E1D8 File Offset: 0x0015C3D8
		internal static CodeExpression GenerateExpressionForValue(PropertyInfo propertyInfo, object value, Type valueType)
		{
			CodeExpression codeExpression = null;
			if (valueType == null)
			{
				throw new ArgumentNullException("valueType");
			}
			PropertyDescriptor propertyDescriptor = null;
			if (propertyInfo != null)
			{
				propertyDescriptor = TypeDescriptor.GetProperties(propertyInfo.ReflectedType)[propertyInfo.Name];
			}
			if (valueType == typeof(string) && value is string)
			{
				bool enabled = CodeDomUtility.WebFormsCompilation.Enabled;
				codeExpression = new CodePrimitiveExpression((string)value);
			}
			else if (valueType.IsPrimitive)
			{
				bool enabled2 = CodeDomUtility.WebFormsCompilation.Enabled;
				codeExpression = new CodePrimitiveExpression(value);
			}
			else if (propertyInfo == null && valueType == typeof(object) && (value == null || value.GetType().IsPrimitive))
			{
				bool enabled3 = CodeDomUtility.WebFormsCompilation.Enabled;
				codeExpression = new CodePrimitiveExpression(value);
			}
			else if (valueType.IsArray)
			{
				bool enabled4 = CodeDomUtility.WebFormsCompilation.Enabled;
				Array array = (Array)value;
				CodeArrayCreateExpression codeArrayCreateExpression = new CodeArrayCreateExpression();
				codeArrayCreateExpression.CreateType = new CodeTypeReference(valueType.GetElementType());
				if (array != null)
				{
					foreach (object obj in array)
					{
						codeArrayCreateExpression.Initializers.Add(CodeDomUtility.GenerateExpressionForValue(null, obj, valueType.GetElementType()));
					}
				}
				codeExpression = codeArrayCreateExpression;
			}
			else if (valueType == typeof(Type))
			{
				codeExpression = new CodeTypeOfExpression((Type)value);
			}
			else
			{
				bool enabled5 = CodeDomUtility.WebFormsCompilation.Enabled;
				TypeConverter typeConverter;
				if (propertyDescriptor != null)
				{
					typeConverter = propertyDescriptor.Converter;
				}
				else
				{
					typeConverter = TypeDescriptor.GetConverter(valueType);
				}
				bool flag = false;
				if (typeConverter != null)
				{
					InstanceDescriptor instanceDescriptor = null;
					if (typeConverter.CanConvertTo(typeof(InstanceDescriptor)))
					{
						instanceDescriptor = (InstanceDescriptor)typeConverter.ConvertTo(value, typeof(InstanceDescriptor));
					}
					if (instanceDescriptor != null)
					{
						bool enabled6 = CodeDomUtility.WebFormsCompilation.Enabled;
						if (instanceDescriptor.MemberInfo is FieldInfo)
						{
							bool enabled7 = CodeDomUtility.WebFormsCompilation.Enabled;
							CodeFieldReferenceExpression codeFieldReferenceExpression = new CodeFieldReferenceExpression(CodeDomUtility.BuildGlobalCodeTypeReferenceExpression(instanceDescriptor.MemberInfo.DeclaringType.FullName), instanceDescriptor.MemberInfo.Name);
							codeExpression = codeFieldReferenceExpression;
							flag = true;
						}
						else if (instanceDescriptor.MemberInfo is PropertyInfo)
						{
							bool enabled8 = CodeDomUtility.WebFormsCompilation.Enabled;
							CodePropertyReferenceExpression codePropertyReferenceExpression = new CodePropertyReferenceExpression(CodeDomUtility.BuildGlobalCodeTypeReferenceExpression(instanceDescriptor.MemberInfo.DeclaringType.FullName), instanceDescriptor.MemberInfo.Name);
							codeExpression = codePropertyReferenceExpression;
							flag = true;
						}
						else
						{
							object[] array2 = new object[instanceDescriptor.Arguments.Count];
							instanceDescriptor.Arguments.CopyTo(array2, 0);
							CodeExpression[] array3 = new CodeExpression[array2.Length];
							if (instanceDescriptor.MemberInfo is MethodInfo)
							{
								MethodInfo methodInfo = (MethodInfo)instanceDescriptor.MemberInfo;
								ParameterInfo[] parameters = methodInfo.GetParameters();
								for (int i = 0; i < array2.Length; i++)
								{
									array3[i] = CodeDomUtility.GenerateExpressionForValue(null, array2[i], parameters[i].ParameterType);
								}
								bool enabled9 = CodeDomUtility.WebFormsCompilation.Enabled;
								CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression(CodeDomUtility.BuildGlobalCodeTypeReferenceExpression(instanceDescriptor.MemberInfo.DeclaringType.FullName), instanceDescriptor.MemberInfo.Name, new CodeExpression[0]);
								foreach (CodeExpression codeExpression2 in array3)
								{
									codeMethodInvokeExpression.Parameters.Add(codeExpression2);
								}
								codeExpression = new CodeCastExpression(valueType, codeMethodInvokeExpression);
								flag = true;
							}
							else if (instanceDescriptor.MemberInfo is ConstructorInfo)
							{
								ConstructorInfo constructorInfo = (ConstructorInfo)instanceDescriptor.MemberInfo;
								ParameterInfo[] parameters2 = constructorInfo.GetParameters();
								for (int k = 0; k < array2.Length; k++)
								{
									array3[k] = CodeDomUtility.GenerateExpressionForValue(null, array2[k], parameters2[k].ParameterType);
								}
								bool enabled10 = CodeDomUtility.WebFormsCompilation.Enabled;
								CodeObjectCreateExpression codeObjectCreateExpression = new CodeObjectCreateExpression(instanceDescriptor.MemberInfo.DeclaringType.FullName, new CodeExpression[0]);
								foreach (CodeExpression codeExpression3 in array3)
								{
									codeObjectCreateExpression.Parameters.Add(codeExpression3);
								}
								codeExpression = codeObjectCreateExpression;
								flag = true;
							}
						}
					}
				}
				if (!flag)
				{
					if (valueType.GetMethod("Parse", new Type[]
					{
						typeof(string),
						typeof(CultureInfo)
					}) != null)
					{
						CodeMethodInvokeExpression codeMethodInvokeExpression2 = new CodeMethodInvokeExpression(CodeDomUtility.BuildGlobalCodeTypeReferenceExpression(valueType.FullName), "Parse", new CodeExpression[0]);
						string text;
						if (typeConverter != null)
						{
							text = typeConverter.ConvertToInvariantString(value);
						}
						else
						{
							text = value.ToString();
						}
						codeMethodInvokeExpression2.Parameters.Add(new CodePrimitiveExpression(text));
						codeMethodInvokeExpression2.Parameters.Add(new CodePropertyReferenceExpression(CodeDomUtility.BuildGlobalCodeTypeReferenceExpression(typeof(CultureInfo)), "InvariantCulture"));
						codeExpression = codeMethodInvokeExpression2;
					}
					else
					{
						if (!(valueType.GetMethod("Parse", new Type[] { typeof(string) }) != null))
						{
							throw new HttpException(SR.GetString("CantGenPropertySet", new object[] { propertyInfo.Name, valueType.FullName }));
						}
						codeExpression = new CodeMethodInvokeExpression(CodeDomUtility.BuildGlobalCodeTypeReferenceExpression(valueType.FullName), "Parse", new CodeExpression[0])
						{
							Parameters = 
							{
								new CodePrimitiveExpression(value.ToString())
							}
						};
					}
				}
			}
			return codeExpression;
		}

		// Token: 0x060063F8 RID: 25592 RVA: 0x0015E760 File Offset: 0x0015C960
		internal static void CreatePropertySetStatements(CodeStatementCollection methodStatements, CodeStatementCollection statements, CodeExpression target, string targetPropertyName, Type destinationType, CodeExpression value, CodeLinePragma linePragma)
		{
			bool flag = false;
			if (destinationType == null)
			{
				flag = true;
			}
			if (flag)
			{
				CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression();
				CodeExpressionStatement codeExpressionStatement = new CodeExpressionStatement(codeMethodInvokeExpression);
				codeExpressionStatement.LinePragma = linePragma;
				if (targetPropertyName.Equals("Style", StringComparison.Ordinal))
				{
					targetPropertyName = "style";
				}
				codeMethodInvokeExpression.Method.TargetObject = new CodeCastExpression(typeof(IAttributeAccessor), target);
				codeMethodInvokeExpression.Method.MethodName = "SetAttribute";
				codeMethodInvokeExpression.Parameters.Add(new CodePrimitiveExpression(targetPropertyName));
				codeMethodInvokeExpression.Parameters.Add(CodeDomUtility.GenerateConvertToString(value));
				statements.Add(codeExpressionStatement);
				return;
			}
			if (destinationType.IsValueType)
			{
				statements.Add(new CodeAssignStatement(CodeDomUtility.BuildPropertyReferenceExpression(target, targetPropertyName), new CodeCastExpression(destinationType, value))
				{
					LinePragma = linePragma
				});
				return;
			}
			CodeExpression codeExpression;
			if (destinationType == typeof(string))
			{
				codeExpression = CodeDomUtility.GenerateConvertToString(value);
			}
			else
			{
				codeExpression = new CodeCastExpression(destinationType, value);
			}
			statements.Add(new CodeAssignStatement(CodeDomUtility.BuildPropertyReferenceExpression(target, targetPropertyName), codeExpression)
			{
				LinePragma = linePragma
			});
		}

		// Token: 0x060063F9 RID: 25593 RVA: 0x0015E880 File Offset: 0x0015CA80
		internal static CodeExpression GenerateConvertToString(CodeExpression value)
		{
			return new CodeMethodInvokeExpression
			{
				Method = 
				{
					TargetObject = CodeDomUtility.BuildGlobalCodeTypeReferenceExpression(typeof(Convert)),
					MethodName = "ToString"
				},
				Parameters = 
				{
					value,
					new CodePropertyReferenceExpression(CodeDomUtility.BuildGlobalCodeTypeReferenceExpression(typeof(CultureInfo)), "CurrentCulture")
				}
			};
		}

		// Token: 0x060063FA RID: 25594 RVA: 0x0015E8F0 File Offset: 0x0015CAF0
		internal static void PrependCompilerOption(CompilerParameters compilParams, string compilerOptions)
		{
			if (compilParams.CompilerOptions == null)
			{
				compilParams.CompilerOptions = compilerOptions;
				return;
			}
			compilParams.CompilerOptions = compilerOptions + " " + compilParams.CompilerOptions;
		}

		// Token: 0x060063FB RID: 25595 RVA: 0x0015E919 File Offset: 0x0015CB19
		internal static void AppendCompilerOption(CompilerParameters compilParams, string compilerOptions)
		{
			if (compilParams.CompilerOptions == null)
			{
				compilParams.CompilerOptions = compilerOptions;
				return;
			}
			compilParams.CompilerOptions = compilParams.CompilerOptions + " " + compilerOptions;
		}

		// Token: 0x060063FC RID: 25596 RVA: 0x0015E944 File Offset: 0x0015CB44
		internal static CodeExpression BuildPropertyReferenceExpression(CodeExpression objRefExpr, string propName)
		{
			string[] array = propName.Split(new char[] { '.' });
			CodeExpression codeExpression = objRefExpr;
			foreach (string text in array)
			{
				codeExpression = new CodePropertyReferenceExpression(codeExpression, text);
			}
			return codeExpression;
		}

		// Token: 0x060063FD RID: 25597 RVA: 0x0015E984 File Offset: 0x0015CB84
		internal static CodeCastExpression BuildJSharpCastExpression(Type castType, CodeExpression expression)
		{
			return new CodeCastExpression(castType, expression)
			{
				UserData = { { "CastIsBoxing", true } }
			};
		}

		// Token: 0x060063FE RID: 25598 RVA: 0x0015E9B0 File Offset: 0x0015CBB0
		internal static CodeTypeReference BuildGlobalCodeTypeReference(string typeName)
		{
			return new CodeTypeReference(typeName, CodeTypeReferenceOptions.GlobalReference);
		}

		// Token: 0x060063FF RID: 25599 RVA: 0x0015E9B9 File Offset: 0x0015CBB9
		internal static CodeTypeReference BuildGlobalCodeTypeReference(Type type)
		{
			return new CodeTypeReference(type, CodeTypeReferenceOptions.GlobalReference);
		}

		// Token: 0x06006400 RID: 25600 RVA: 0x0015E9C4 File Offset: 0x0015CBC4
		private static CodeTypeReferenceExpression BuildGlobalCodeTypeReferenceExpression(string typeName)
		{
			CodeTypeReference codeTypeReference = CodeDomUtility.BuildGlobalCodeTypeReference(typeName);
			return new CodeTypeReferenceExpression(codeTypeReference);
		}

		// Token: 0x06006401 RID: 25601 RVA: 0x0015E9E0 File Offset: 0x0015CBE0
		private static CodeTypeReferenceExpression BuildGlobalCodeTypeReferenceExpression(Type type)
		{
			CodeTypeReference codeTypeReference = CodeDomUtility.BuildGlobalCodeTypeReference(type);
			return new CodeTypeReferenceExpression(codeTypeReference);
		}

		// Token: 0x040033CB RID: 13259
		internal static BooleanSwitch WebFormsCompilation = new BooleanSwitch("WebFormsCompilation", "Outputs information about the WebForms compilation of ASPX templates");
	}
}
