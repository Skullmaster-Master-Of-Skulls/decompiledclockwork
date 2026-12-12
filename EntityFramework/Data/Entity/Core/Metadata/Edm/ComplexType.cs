using System;
using System.Collections.Generic;
using System.Data.Entity.Utilities;
using System.Linq;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// Represents the Edm Complex Type.  This can be used to configure complex types
	/// from a conceptual-space model-based convention. Complex types are not supported in the store model.
	/// </summary>
	// Token: 0x020004D4 RID: 1236
	public class ComplexType : StructuralType
	{
		// Token: 0x06002D8D RID: 11661 RVA: 0x000DC456 File Offset: 0x000DA656
		internal ComplexType(string name, string namespaceName, DataSpace dataSpace)
			: base(name, namespaceName, dataSpace)
		{
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x000DC461 File Offset: 0x000DA661
		internal ComplexType()
		{
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x000DC469 File Offset: 0x000DA669
		internal ComplexType(string name)
			: this(name, "Transient", DataSpace.CSpace)
		{
		}

		/// <summary>
		/// Gets the built-in type kind for this <see cref="T:System.Data.Entity.Core.Metadata.Edm.ComplexType" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Metadata.Edm.BuiltInTypeKind" /> object that represents the built-in type kind for this
		/// <see cref="T:System.Data.Entity.Core.Metadata.Edm.ComplexType" />
		/// .
		/// </returns>
		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x000DC478 File Offset: 0x000DA678
		public override BuiltInTypeKind BuiltInTypeKind
		{
			get
			{
				return BuiltInTypeKind.ComplexType;
			}
		}

		/// <summary>
		/// Gets the list of properties for this <see cref="T:System.Data.Entity.Core.Metadata.Edm.ComplexType" />.
		/// </summary>
		/// <returns>
		/// A collection of type <see cref="T:System.Data.Entity.Core.Metadata.Edm.ReadOnlyMetadataCollection`1" /> that contains the list of properties for this
		/// <see cref="T:System.Data.Entity.Core.Metadata.Edm.ComplexType" />
		/// .
		/// </returns>
		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06002D91 RID: 11665 RVA: 0x000DC47B File Offset: 0x000DA67B
		public virtual ReadOnlyMetadataCollection<EdmProperty> Properties
		{
			get
			{
				return new FilteredReadOnlyMetadataCollection<EdmProperty, EdmMember>(base.Members, new Predicate<EdmMember>(Helper.IsEdmProperty));
			}
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000DC494 File Offset: 0x000DA694
		internal override void ValidateMemberForAdd(EdmMember member)
		{
		}

		/// <summary>
		/// Creates a new instance of the <see cref="T:System.Data.Entity.Core.Metadata.Edm.ComplexType" /> type.
		/// </summary>
		/// <param name="name">The name of the complex type.</param>
		/// <param name="namespaceName">The namespace of the complex type.</param>
		/// <param name="dataSpace">The dataspace to which the complex type belongs to.</param>
		/// <param name="members">Members of the complex type.</param>
		/// <param name="metadataProperties">Metadata properties to be associated with the instance.</param>
		/// <exception cref="T:System.ArgumentNullException">Thrown if either name, namespace or members argument is null.</exception>
		/// <returns>
		/// A new instance a the <see cref="T:System.Data.Entity.Core.Metadata.Edm.ComplexType" /> type.
		/// </returns>
		/// <notes>
		/// The newly created <see cref="T:System.Data.Entity.Core.Metadata.Edm.ComplexType" /> will be read only.
		/// </notes>
		// Token: 0x06002D93 RID: 11667 RVA: 0x000DC498 File Offset: 0x000DA698
		public static ComplexType Create(string name, string namespaceName, DataSpace dataSpace, IEnumerable<EdmMember> members, IEnumerable<MetadataProperty> metadataProperties)
		{
			Check.NotEmpty(name, "name");
			Check.NotEmpty(namespaceName, "namespaceName");
			Check.NotNull<IEnumerable<EdmMember>>(members, "members");
			ComplexType complexType = new ComplexType(name, namespaceName, dataSpace);
			foreach (EdmMember edmMember in members)
			{
				complexType.AddMember(edmMember);
			}
			if (metadataProperties != null)
			{
				complexType.AddMetadataProperties(metadataProperties.ToList<MetadataProperty>());
			}
			complexType.SetReadOnly();
			return complexType;
		}
	}
}
