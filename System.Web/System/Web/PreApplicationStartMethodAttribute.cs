using System;

namespace System.Web
{
	/// <summary>Provides expanded support for application startup.</summary>
	// Token: 0x020000E7 RID: 231
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class PreApplicationStartMethodAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.PreApplicationStartMethodAttribute" /> class.</summary>
		/// <param name="type">An object that describes the type of the startup method..</param>
		/// <param name="methodName">An empty parameter signature that has no return value. </param>
		// Token: 0x06000E58 RID: 3672 RVA: 0x00028C86 File Offset: 0x00026E86
		public PreApplicationStartMethodAttribute(Type type, string methodName)
		{
			this._type = type;
			this._methodName = methodName;
		}

		/// <summary>Gets the type that is returned by the associated startup method.</summary>
		/// <returns>An object that describes the type of the startup method.</returns>
		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x00028C9C File Offset: 0x00026E9C
		public Type Type
		{
			get
			{
				return this._type;
			}
		}

		/// <summary>Gets the associated startup method.</summary>
		/// <returns>A string that contains the name of the associated startup method.</returns>
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00028CA4 File Offset: 0x00026EA4
		public string MethodName
		{
			get
			{
				return this._methodName;
			}
		}

		// Token: 0x0400055E RID: 1374
		private readonly Type _type;

		// Token: 0x0400055F RID: 1375
		private readonly string _methodName;
	}
}
