using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Core.Mapping
{
	/// <summary>
	/// Mapping metadata for Complex properties.
	/// </summary>
	/// <example>
	/// For Example if conceptually you could represent the CS MSL file as following
	/// --Mapping
	/// --EntityContainerMapping ( CNorthwind--&gt;SNorthwind )
	/// --EntitySetMapping
	/// --EntityTypeMapping
	/// --MappingFragment
	/// --EntityKey
	/// --ScalarPropertyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --ScalarPropertyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --EntityTypeMapping
	/// --MappingFragment
	/// --EntityKey
	/// --ScalarPropertyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --ComplexPropertyMap
	/// --ComplexTypeMapping
	/// --ScalarPropertyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --ScalarProperyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --DiscriminatorProperyMap ( constant value--&gt;SMemberMetadata )
	/// --ComplexTypeMapping
	/// --ScalarPropertyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --ScalarProperyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --DiscriminatorProperyMap ( constant value--&gt;SMemberMetadata )
	/// --ScalarPropertyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --AssociationSetMapping
	/// --AssociationTypeMapping
	/// --MappingFragment
	/// --EndPropertyMap
	/// --ScalarPropertyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --ScalarProperyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// --EndPropertyMap
	/// --ScalarPropertyMap ( CMemberMetadata--&gt;SMemberMetadata )
	/// This class represents the metadata for all the complex property map elements in the
	/// above example. ComplexPropertyMaps contain ComplexTypeMaps which define mapping based
	/// on the type of the ComplexProperty in case of inheritance.
	/// </example>
	// Token: 0x020003D5 RID: 981
	public class ComplexPropertyMapping : PropertyMapping
	{
		/// <summary>
		/// Construct a new Complex Property mapping object
		/// </summary>
		/// <param name="property"> The MemberMetadata object that represents this Complex member </param>
		// Token: 0x060023BD RID: 9149 RVA: 0x000A5982 File Offset: 0x000A3B82
		public ComplexPropertyMapping(EdmProperty property)
			: base(property)
		{
			Check.NotNull<EdmProperty>(property, "property");
			if (!TypeSemantics.IsComplexType(property.TypeUsage))
			{
				throw new ArgumentException(Strings.StorageComplexPropertyMapping_OnlyComplexPropertyAllowed, "property");
			}
			this._typeMappings = new List<ComplexTypeMapping>();
		}

		/// <summary>
		/// Gets a read only collections of type mappings corresponding to the 
		/// nested complex types.
		/// </summary>
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060023BE RID: 9150 RVA: 0x000A59BF File Offset: 0x000A3BBF
		public ReadOnlyCollection<ComplexTypeMapping> TypeMappings
		{
			get
			{
				return new ReadOnlyCollection<ComplexTypeMapping>(this._typeMappings);
			}
		}

		/// <summary>
		/// Adds a type mapping corresponding to a nested complex type.
		/// </summary>
		/// <param name="typeMapping">The complex type mapping to be added.</param>
		// Token: 0x060023BF RID: 9151 RVA: 0x000A59CC File Offset: 0x000A3BCC
		public void AddTypeMapping(ComplexTypeMapping typeMapping)
		{
			Check.NotNull<ComplexTypeMapping>(typeMapping, "typeMapping");
			base.ThrowIfReadOnly();
			this._typeMappings.Add(typeMapping);
		}

		/// <summary>
		/// Removes a type mapping corresponding to a nested complex type.
		/// </summary>
		/// <param name="typeMapping">The complex type mapping to be removed.</param>
		// Token: 0x060023C0 RID: 9152 RVA: 0x000A59EC File Offset: 0x000A3BEC
		public void RemoveTypeMapping(ComplexTypeMapping typeMapping)
		{
			Check.NotNull<ComplexTypeMapping>(typeMapping, "typeMapping");
			base.ThrowIfReadOnly();
			this._typeMappings.Remove(typeMapping);
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000A5A0D File Offset: 0x000A3C0D
		internal override void SetReadOnly()
		{
			this._typeMappings.TrimExcess();
			MappingItem.SetReadOnly(this._typeMappings);
			base.SetReadOnly();
		}

		// Token: 0x04000C8D RID: 3213
		private readonly List<ComplexTypeMapping> _typeMappings;
	}
}
