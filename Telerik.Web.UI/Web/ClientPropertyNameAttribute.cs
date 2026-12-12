using System;

namespace Telerik.Web
{
	/// <summary>
	/// Allows the mapping of a property declared in managed code to a property
	/// declared in client script.  For example, if the client script property is named "handle" and you
	/// prefer the name on the TargetProperties object to be "Handle", you would apply this attribute with the value "handle."
	/// </summary>
	// Token: 0x02000F5A RID: 3930
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class ClientPropertyNameAttribute : Attribute
	{
		// Token: 0x060095F1 RID: 38385 RVA: 0x002184F8 File Offset: 0x002166F8
		public ClientPropertyNameAttribute()
		{
		}

		/// <summary>
		/// Creates an instance of the ClientPropertyNameAttribute and initializes
		/// the PropertyName value.
		/// </summary>
		/// <param name="propertyName">The name of the property in client script that you wish to map to.</param>
		// Token: 0x060095F2 RID: 38386 RVA: 0x00218500 File Offset: 0x00216700
		public ClientPropertyNameAttribute(string propertyName)
		{
			this._propertyName = propertyName;
		}

		/// <summary>
		/// The name of the property in client script code that you wish to map to.
		/// </summary>
		// Token: 0x17002F61 RID: 12129
		// (get) Token: 0x060095F3 RID: 38387 RVA: 0x0021850F File Offset: 0x0021670F
		public string PropertyName
		{
			get
			{
				return this._propertyName;
			}
		}

		// Token: 0x060095F4 RID: 38388 RVA: 0x00218517 File Offset: 0x00216717
		public override bool IsDefaultAttribute()
		{
			return string.IsNullOrEmpty(this.PropertyName);
		}

		// Token: 0x04002ADB RID: 10971
		private readonly string _propertyName;
	}
}
