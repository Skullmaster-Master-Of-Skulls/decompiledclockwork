using System;
using System.Globalization;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// This class records the information about which constructor argument is currently
	/// being resolved, and is responsible for generating the error string required when
	/// an error has occurred.
	/// </summary>
	// Token: 0x02000054 RID: 84
	public class ConstructorArgumentResolveOperation : BuildOperation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.ConstructorArgumentResolveOperation" /> class.
		/// </summary>
		/// <param name="typeBeingConstructed">The type that is being constructed.</param>
		/// <param name="constructorSignature">A string representing the constructor being called.</param>
		/// <param name="parameterName">Parameter being resolved.</param>
		// Token: 0x06000157 RID: 343 RVA: 0x0000481B File Offset: 0x00002A1B
		public ConstructorArgumentResolveOperation(Type typeBeingConstructed, string constructorSignature, string parameterName)
			: base(typeBeingConstructed)
		{
			this.constructorSignature = constructorSignature;
			this.parameterName = parameterName;
		}

		/// <summary>
		/// Generate the string describing what parameter was being resolved.
		/// </summary>
		/// <returns>The description string.</returns>
		// Token: 0x06000158 RID: 344 RVA: 0x00004834 File Offset: 0x00002A34
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ConstructorArgumentResolveOperation, new object[] { this.parameterName, this.constructorSignature });
		}

		/// <summary>
		/// String describing the constructor being set up.
		/// </summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000486A File Offset: 0x00002A6A
		public string ConstructorSignature
		{
			get
			{
				return this.constructorSignature;
			}
		}

		/// <summary>
		/// Parameter that's being resolved.
		/// </summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00004872 File Offset: 0x00002A72
		public string ParameterName
		{
			get
			{
				return this.parameterName;
			}
		}

		// Token: 0x04000046 RID: 70
		private readonly string constructorSignature;

		// Token: 0x04000047 RID: 71
		private readonly string parameterName;
	}
}
