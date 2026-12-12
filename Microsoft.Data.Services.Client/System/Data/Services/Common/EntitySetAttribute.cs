using System;

namespace System.Data.Services.Common
{
	/// <summary>Indicates the entity set to which a client data service class belongs.</summary>
	/// <remarks>
	/// This attribute is generated only when there is one entity set associated with the type.
	/// When there are more than one entity set associated with the type, then the entity set
	/// name can be passed in through the EntitySetNameResolver event.
	/// </remarks>
	// Token: 0x020000F7 RID: 247
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class EntitySetAttribute : Attribute
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Data.Services.Common.EntitySetAttribute" />.</summary>
		/// <param name="entitySet">The entity set to which the class belongs.</param>
		// Token: 0x06000846 RID: 2118 RVA: 0x000232EF File Offset: 0x000214EF
		public EntitySetAttribute(string entitySet)
		{
			this.entitySet = entitySet;
		}

		/// <summary>Gets the entity set to which the class belongs.</summary>
		/// <returns>The entity set as string value. </returns>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x000232FE File Offset: 0x000214FE
		public string EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// The entity set name.
		/// </summary>
		// Token: 0x040004E4 RID: 1252
		private readonly string entitySet;
	}
}
