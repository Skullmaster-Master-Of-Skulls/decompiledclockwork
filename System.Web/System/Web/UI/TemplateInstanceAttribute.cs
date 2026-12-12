using System;

namespace System.Web.UI
{
	/// <summary>Defines a metadata attribute that is used to specify the number of allowed instances of a template. This class cannot be inherited.</summary>
	// Token: 0x02000311 RID: 785
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class TemplateInstanceAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> class with the specified <see cref="T:System.Web.UI.TemplateInstance" /> enumeration value.</summary>
		/// <param name="instances">A <see cref="T:System.Web.UI.TemplateInstance" /> enumeration value.</param>
		// Token: 0x0600245A RID: 9306 RVA: 0x00076B82 File Offset: 0x00074D82
		public TemplateInstanceAttribute(TemplateInstance instances)
		{
			this._instances = instances;
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.TemplateInstance" /> enumeration value that the current template instance represents.</summary>
		/// <returns>A <see cref="T:System.Web.UI.TemplateInstance" /> enumeration value that the current template instance represents.</returns>
		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x0600245B RID: 9307 RVA: 0x00076B91 File Offset: 0x00074D91
		public TemplateInstance Instances
		{
			get
			{
				return this._instances;
			}
		}

		/// <summary>Indicates whether the specified object is a <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> object and is identical to the this <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> object.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to test.</param>
		/// <returns>
		///     <see langword="true" /> if value is both a <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> object and is identical to the this <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> object; otherwise <see langword="false" />.</returns>
		// Token: 0x0600245C RID: 9308 RVA: 0x00076B9C File Offset: 0x00074D9C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			TemplateInstanceAttribute templateInstanceAttribute = obj as TemplateInstanceAttribute;
			return templateInstanceAttribute != null && templateInstanceAttribute.Instances == this.Instances;
		}

		/// <summary>Gets a hash code for this <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> object.</summary>
		/// <returns>The hash code for this <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> object.</returns>
		// Token: 0x0600245D RID: 9309 RVA: 0x00076BC9 File Offset: 0x00074DC9
		public override int GetHashCode()
		{
			return this._instances.GetHashCode();
		}

		/// <summary>Returns a value indicating if the current <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> object is the same as the default <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> object.</summary>
		/// <returns>
		///     <see langword="true" /> if the value of the current instance of <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> is the default; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600245E RID: 9310 RVA: 0x00076BDC File Offset: 0x00074DDC
		public override bool IsDefaultAttribute()
		{
			return this.Equals(TemplateInstanceAttribute.Default);
		}

		/// <summary>Creates an instance of the <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> class as one representing a template that will be instantiated multiple times. This field is read-only.</summary>
		// Token: 0x04001D03 RID: 7427
		public static readonly TemplateInstanceAttribute Multiple = new TemplateInstanceAttribute(TemplateInstance.Multiple);

		/// <summary>Creates an instance of the <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> class as one representing a template that will be instantiated a single time. This field is read-only.</summary>
		// Token: 0x04001D04 RID: 7428
		public static readonly TemplateInstanceAttribute Single = new TemplateInstanceAttribute(TemplateInstance.Single);

		/// <summary>Defines the default value for the <see cref="T:System.Web.UI.TemplateInstanceAttribute" /> class. This field is read-only. </summary>
		// Token: 0x04001D05 RID: 7429
		public static readonly TemplateInstanceAttribute Default = TemplateInstanceAttribute.Multiple;

		// Token: 0x04001D06 RID: 7430
		private TemplateInstance _instances;
	}
}
