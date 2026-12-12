using System;
using System.Data.Entity.Core.Metadata.Edm;

namespace System.Data.Entity.Core.Objects.DataClasses
{
	/// <summary>
	/// Defines a relationship between two entity types based on an association in the conceptual model.
	/// </summary>
	// Token: 0x02000537 RID: 1335
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class EdmRelationshipAttribute : Attribute
	{
		/// <summary>
		/// Creates an instance of the <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EdmRelationshipAttribute" /> class.
		/// </summary>
		/// <param name="relationshipNamespaceName">The name of the namespace for the association in which this entity participates.</param>
		/// <param name="relationshipName">The name of a relationship in which this entity participates. </param>
		/// <param name="role1Name">Name of the role for the type at one end of the association.</param>
		/// <param name="role1Multiplicity">
		/// A value of <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipMultiplicity" /> that indicates the multiplicity at one end of the association, such as one or many.
		/// </param>
		/// <param name="role1Type">The type of the entity at one end of the association.</param>
		/// <param name="role2Name">Name of the role for the type at the other end of the association.</param>
		/// <param name="role2Multiplicity">
		/// A value of <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipMultiplicity" /> that indicates the multiplicity at the other end of the association, such as one or many.
		/// </param>
		/// <param name="role2Type">The type of the entity at the other end of the association.</param>
		// Token: 0x060032E4 RID: 13028 RVA: 0x000F0708 File Offset: 0x000EE908
		public EdmRelationshipAttribute(string relationshipNamespaceName, string relationshipName, string role1Name, RelationshipMultiplicity role1Multiplicity, Type role1Type, string role2Name, RelationshipMultiplicity role2Multiplicity, Type role2Type)
		{
			this._relationshipNamespaceName = relationshipNamespaceName;
			this._relationshipName = relationshipName;
			this._role1Name = role1Name;
			this._role1Multiplicity = role1Multiplicity;
			this._role1Type = role1Type;
			this._role2Name = role2Name;
			this._role2Multiplicity = role2Multiplicity;
			this._role2Type = role2Type;
		}

		/// <summary>
		/// Initializes a new instance of the
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EdmRelationshipAttribute" />
		/// class.
		/// </summary>
		/// <param name="relationshipNamespaceName">The name of the namespace for the association in which this entity participates.</param>
		/// <param name="relationshipName">The name of a relationship in which this entity participates.</param>
		/// <param name="role1Name">Name of the role for the type at one end of the association.</param>
		/// <param name="role1Multiplicity">
		/// A value of <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipMultiplicity" /> that indicates the multiplicity at one end of the association, such as one or many.
		/// </param>
		/// <param name="role1Type">The type of the entity at one end of the association.</param>
		/// <param name="role2Name">Name of the role for the type at the other end of the association.</param>
		/// <param name="role2Multiplicity">
		/// A value of <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipMultiplicity" /> that indicates the multiplicity at the other end of the association, such as one or many.
		/// </param>
		/// <param name="role2Type">The type of the entity at the other end of the association.</param>
		/// <param name="isForeignKey">A value that indicates whether the relationship is based on the foreign key value.</param>
		// Token: 0x060032E5 RID: 13029 RVA: 0x000F0758 File Offset: 0x000EE958
		public EdmRelationshipAttribute(string relationshipNamespaceName, string relationshipName, string role1Name, RelationshipMultiplicity role1Multiplicity, Type role1Type, string role2Name, RelationshipMultiplicity role2Multiplicity, Type role2Type, bool isForeignKey)
		{
			this._relationshipNamespaceName = relationshipNamespaceName;
			this._relationshipName = relationshipName;
			this._role1Name = role1Name;
			this._role1Multiplicity = role1Multiplicity;
			this._role1Type = role1Type;
			this._role2Name = role2Name;
			this._role2Multiplicity = role2Multiplicity;
			this._role2Type = role2Type;
			this._isForeignKey = isForeignKey;
		}

		/// <summary>The namespace for the relationship.</summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that is the namespace for the relationship.
		/// </returns>
		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060032E6 RID: 13030 RVA: 0x000F07B0 File Offset: 0x000EE9B0
		public string RelationshipNamespaceName
		{
			get
			{
				return this._relationshipNamespaceName;
			}
		}

		/// <summary>Name of the relationship. </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that is the name of a relationship that is defined by this
		/// <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EdmRelationshipAttribute" />
		/// .
		/// </returns>
		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060032E7 RID: 13031 RVA: 0x000F07B8 File Offset: 0x000EE9B8
		public string RelationshipName
		{
			get
			{
				return this._relationshipName;
			}
		}

		/// <summary>Name of the role at one end of the relationship.</summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that is the name of the role.
		/// </returns>
		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060032E8 RID: 13032 RVA: 0x000F07C0 File Offset: 0x000EE9C0
		public string Role1Name
		{
			get
			{
				return this._role1Name;
			}
		}

		/// <summary>Multiplicity at one end of the relationship.</summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipMultiplicity" /> value that indicates the multiplicity.
		/// </returns>
		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060032E9 RID: 13033 RVA: 0x000F07C8 File Offset: 0x000EE9C8
		public RelationshipMultiplicity Role1Multiplicity
		{
			get
			{
				return this._role1Multiplicity;
			}
		}

		/// <summary>Type of the entity at one end of the relationship.</summary>
		/// <returns>
		/// A <see cref="T:System.Type" /> that is the type of the object at this end of the association.
		/// </returns>
		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060032EA RID: 13034 RVA: 0x000F07D0 File Offset: 0x000EE9D0
		public Type Role1Type
		{
			get
			{
				return this._role1Type;
			}
		}

		/// <summary>Name of the role at the other end of the relationship.</summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that is the name of the role.
		/// </returns>
		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060032EB RID: 13035 RVA: 0x000F07D8 File Offset: 0x000EE9D8
		public string Role2Name
		{
			get
			{
				return this._role2Name;
			}
		}

		/// <summary>Multiplicity at the other end of the relationship.</summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Metadata.Edm.RelationshipMultiplicity" /> value that indicates the multiplicity.
		/// </returns>
		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060032EC RID: 13036 RVA: 0x000F07E0 File Offset: 0x000EE9E0
		public RelationshipMultiplicity Role2Multiplicity
		{
			get
			{
				return this._role2Multiplicity;
			}
		}

		/// <summary>Type of the entity at the other end of the relationship.</summary>
		/// <returns>
		/// A <see cref="T:System.Type" /> that is the type of the object t the other end of the association.
		/// </returns>
		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060032ED RID: 13037 RVA: 0x000F07E8 File Offset: 0x000EE9E8
		public Type Role2Type
		{
			get
			{
				return this._role2Type;
			}
		}

		/// <summary>Gets a Boolean value that indicates whether the relationship is based on the foreign key value.</summary>
		/// <returns>true if the relationship is based on the foreign key value; otherwise false.</returns>
		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060032EE RID: 13038 RVA: 0x000F07F0 File Offset: 0x000EE9F0
		public bool IsForeignKey
		{
			get
			{
				return this._isForeignKey;
			}
		}

		// Token: 0x04001370 RID: 4976
		private readonly string _relationshipNamespaceName;

		// Token: 0x04001371 RID: 4977
		private readonly string _relationshipName;

		// Token: 0x04001372 RID: 4978
		private readonly string _role1Name;

		// Token: 0x04001373 RID: 4979
		private readonly string _role2Name;

		// Token: 0x04001374 RID: 4980
		private readonly RelationshipMultiplicity _role1Multiplicity;

		// Token: 0x04001375 RID: 4981
		private readonly RelationshipMultiplicity _role2Multiplicity;

		// Token: 0x04001376 RID: 4982
		private readonly Type _role1Type;

		// Token: 0x04001377 RID: 4983
		private readonly Type _role2Type;

		// Token: 0x04001378 RID: 4984
		private readonly bool _isForeignKey;
	}
}
