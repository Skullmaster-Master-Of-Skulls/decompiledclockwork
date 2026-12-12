using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A class that records that a constructor is about to be call, and is 
	/// responsible for generating the error string required when
	/// an error has occurred.
	/// </summary>
	// Token: 0x0200005B RID: 91
	public class InvokingMethodOperation : BuildOperation
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.InvokingMethodOperation" /> class.
		/// </summary>
		// Token: 0x06000189 RID: 393 RVA: 0x00005920 File Offset: 0x00003B20
		public InvokingMethodOperation(Type typeBeingConstructed, string methodSignature)
			: base(typeBeingConstructed)
		{
			this.methodSignature = methodSignature;
		}

		/// <summary>
		/// Method we're trying to call.
		/// </summary>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00005930 File Offset: 0x00003B30
		public string MethodSignature
		{
			get
			{
				return this.methodSignature;
			}
		}

		/// <summary>
		/// Generate the description string.
		/// </summary>
		/// <returns>The string.</returns>
		// Token: 0x0600018B RID: 395 RVA: 0x00005938 File Offset: 0x00003B38
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.InvokingMethodOperation, new object[]
			{
				base.TypeBeingConstructed.GetTypeInfo().Name,
				this.methodSignature
			});
		}

		// Token: 0x0400005A RID: 90
		private readonly string methodSignature;
	}
}
