using System;

namespace System.Web.UI
{
	/// <summary>Specifies a <see cref="T:System.Web.UI.ControlBuilder" /> class for building a custom control within the ASP.NET parser. This class cannot be inherited.</summary>
	// Token: 0x02000260 RID: 608
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ControlBuilderAttribute : Attribute
	{
		/// <summary>Specifies the control builder for a custom control.</summary>
		/// <param name="builderType">The control builder type </param>
		// Token: 0x06001D05 RID: 7429 RVA: 0x0005E82B File Offset: 0x0005CA2B
		public ControlBuilderAttribute(Type builderType)
		{
			this.builderType = builderType;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the control associated with the attribute. This property is read-only.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the control associated with the attribute.</returns>
		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x0005E83A File Offset: 0x0005CA3A
		public Type BuilderType
		{
			get
			{
				return this.builderType;
			}
		}

		/// <summary>Returns the hash code of the <see cref="T:System.Web.UI.ControlBuilderAttribute" /> object. </summary>
		/// <returns>A 32-bit signed integer representing the hash code; otherwise, 0, if the <see cref="P:System.Web.UI.ControlBuilderAttribute.BuilderType" /> is <see langword="null" />.</returns>
		// Token: 0x06001D07 RID: 7431 RVA: 0x0005E842 File Offset: 0x0005CA42
		public override int GetHashCode()
		{
			if (!(this.BuilderType != null))
			{
				return 0;
			}
			return this.BuilderType.GetHashCode();
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Web.UI.ControlBuilderAttribute" /> is identical to the specified object. </summary>
		/// <param name="obj">An object to compare to the current <see cref="T:System.Web.UI.ControlBuilderAttribute" />.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> is a <see cref="T:System.Web.UI.ControlBuilderAttribute" /> and is identical to the current <see cref="T:System.Web.UI.ControlBuilderAttribute" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001D08 RID: 7432 RVA: 0x0005E85F File Offset: 0x0005CA5F
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is ControlBuilderAttribute && ((ControlBuilderAttribute)obj).BuilderType == this.builderType);
		}

		/// <summary>Determines whether the current control builder is the default.</summary>
		/// <returns>
		///     <see langword="true" /> if the current control builder is the default.</returns>
		// Token: 0x06001D09 RID: 7433 RVA: 0x0005E88A File Offset: 0x0005CA8A
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ControlBuilderAttribute.Default);
		}

		/// <summary>Specifies the new <see cref="T:System.Web.UI.ControlBuilderAttribute" /> object. By default, the new object is set to null. This field is read-only.</summary>
		// Token: 0x04001937 RID: 6455
		public static readonly ControlBuilderAttribute Default = new ControlBuilderAttribute(null);

		// Token: 0x04001938 RID: 6456
		private Type builderType;
	}
}
