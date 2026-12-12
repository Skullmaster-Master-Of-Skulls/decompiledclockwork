using System;
using System.Reflection;

namespace System.Configuration
{
	/// <summary>Specifies a <see cref="T:System.Configuration.CallbackValidator" /> object to use for code validation. This class cannot be inherited.</summary>
	// Token: 0x02000014 RID: 20
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class CallbackValidatorAttribute : ConfigurationValidatorAttribute
	{
		/// <summary>Gets the validator instance.</summary>
		/// <returns>The current <see cref="T:System.Configuration.ConfigurationValidatorBase" /> instance.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value of the <see cref="P:System.Configuration.CallbackValidatorAttribute.Type" /> property is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Configuration.CallbackValidatorAttribute.CallbackMethodName" /> property is not set to a public static void method with one object parameter.</exception>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000074BC File Offset: 0x000056BC
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				if (this._callbackMethod == null)
				{
					if (this._type == null)
					{
						throw new ArgumentNullException("Type");
					}
					if (!string.IsNullOrEmpty(this._callbackMethodName))
					{
						MethodInfo method = this._type.GetMethod(this._callbackMethodName, BindingFlags.Static | BindingFlags.Public);
						if (method != null)
						{
							ParameterInfo[] parameters = method.GetParameters();
							if (parameters.Length == 1 && parameters[0].ParameterType == typeof(object))
							{
								this._callbackMethod = (ValidatorCallback)TypeUtil.CreateDelegateRestricted(this._declaringType, typeof(ValidatorCallback), method);
							}
						}
					}
				}
				if (this._callbackMethod == null)
				{
					throw new ArgumentException(SR.GetString("Validator_method_not_found", new object[] { this._callbackMethodName }));
				}
				return new CallbackValidator(this._callbackMethod);
			}
		}

		/// <summary>Gets or sets the type of the validator.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the current validator attribute instance.</returns>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000AF RID: 175 RVA: 0x000075A3 File Offset: 0x000057A3
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x000075AB File Offset: 0x000057AB
		public Type Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
				this._callbackMethod = null;
			}
		}

		/// <summary>Gets or sets the name of the callback method.</summary>
		/// <returns>The name of the method to call.</returns>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000075BB File Offset: 0x000057BB
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x000075C3 File Offset: 0x000057C3
		public string CallbackMethodName
		{
			get
			{
				return this._callbackMethodName;
			}
			set
			{
				this._callbackMethodName = value;
				this._callbackMethod = null;
			}
		}

		// Token: 0x0400012B RID: 299
		private Type _type;

		// Token: 0x0400012C RID: 300
		private string _callbackMethodName = string.Empty;

		// Token: 0x0400012D RID: 301
		private ValidatorCallback _callbackMethod;
	}
}
