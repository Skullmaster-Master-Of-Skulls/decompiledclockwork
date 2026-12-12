using System;

namespace System.Web.UI
{
	/// <summary>Defines the metadata attribute that ASP.NET server controls use to identify a validation property. This class cannot be inherited.</summary>
	// Token: 0x02000322 RID: 802
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ValidationPropertyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ValidationPropertyAttribute" /> class.</summary>
		/// <param name="name">The name of the validation property. </param>
		// Token: 0x060025A4 RID: 9636 RVA: 0x0007C438 File Offset: 0x0007A638
		public ValidationPropertyAttribute(string name)
		{
			this.name = name;
		}

		/// <summary>Gets the name of the ASP.NET server control's validation property.</summary>
		/// <returns>The name of the validation property.</returns>
		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x0007C447 File Offset: 0x0007A647
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x04001D75 RID: 7541
		private readonly string name;
	}
}
