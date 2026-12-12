using System;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// Class for representing a relationship set
	/// </summary>
	// Token: 0x020004C4 RID: 1220
	public abstract class RelationshipSet : EntitySetBase
	{
		// Token: 0x06002CF8 RID: 11512 RVA: 0x000DA99C File Offset: 0x000D8B9C
		internal RelationshipSet(string name, string schema, string table, string definingQuery, RelationshipType relationshipType)
			: base(name, schema, table, definingQuery, relationshipType)
		{
		}

		/// <summary>
		/// Gets the relationship type of this <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipSet" />.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipType" /> object that represents the relationship type of this
		/// <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipSet" />
		/// .
		/// </returns>
		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06002CF9 RID: 11513 RVA: 0x000DA9AB File Offset: 0x000D8BAB
		public new RelationshipType ElementType
		{
			get
			{
				return (RelationshipType)base.ElementType;
			}
		}

		/// <summary>
		/// Gets the built-in type kind for this <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipSet" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Metadata.Edm.BuiltInTypeKind" /> object that represents the built-in type kind for this
		/// <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipSet" />
		/// .
		/// </returns>
		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06002CFA RID: 11514 RVA: 0x000DA9B8 File Offset: 0x000D8BB8
		public override BuiltInTypeKind BuiltInTypeKind
		{
			get
			{
				return BuiltInTypeKind.RelationshipSet;
			}
		}
	}
}
