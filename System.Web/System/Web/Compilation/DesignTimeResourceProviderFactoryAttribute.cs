using System;

namespace System.Web.Compilation
{
	/// <summary>Specifies the type of resource provider factory for design time. This class cannot be inherited.</summary>
	// Token: 0x02000838 RID: 2104
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DesignTimeResourceProviderFactoryAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.DesignTimeResourceProviderFactoryAttribute" /> class with the attribute set to the qualified name of the specified factory type. </summary>
		/// <param name="factoryType">The type of the resource provider factory.</param>
		// Token: 0x06006471 RID: 25713 RVA: 0x001601B2 File Offset: 0x0015E3B2
		public DesignTimeResourceProviderFactoryAttribute(Type factoryType)
		{
			this._factoryTypeName = factoryType.AssemblyQualifiedName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.DesignTimeResourceProviderFactoryAttribute" /> class with the attribute set to the specified factory type name. </summary>
		/// <param name="factoryTypeName">The name of the resource provider factory type.</param>
		// Token: 0x06006472 RID: 25714 RVA: 0x001601C6 File Offset: 0x0015E3C6
		public DesignTimeResourceProviderFactoryAttribute(string factoryTypeName)
		{
			this._factoryTypeName = factoryTypeName;
		}

		/// <summary>Gets the value of the factory type name.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of the factory type.</returns>
		// Token: 0x17001C4C RID: 7244
		// (get) Token: 0x06006473 RID: 25715 RVA: 0x001601D5 File Offset: 0x0015E3D5
		public string FactoryTypeName
		{
			get
			{
				return this._factoryTypeName;
			}
		}

		/// <summary>Determines whether the default provider is used.</summary>
		/// <returns>
		///     <see langword="true" /> if <see cref="P:System.Web.Compilation.DesignTimeResourceProviderFactoryAttribute.FactoryTypeName" /> equals <see langword="null" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06006474 RID: 25716 RVA: 0x001601DD File Offset: 0x0015E3DD
		public override bool IsDefaultAttribute()
		{
			return this._factoryTypeName == null;
		}

		// Token: 0x040033DD RID: 13277
		private string _factoryTypeName;
	}
}
