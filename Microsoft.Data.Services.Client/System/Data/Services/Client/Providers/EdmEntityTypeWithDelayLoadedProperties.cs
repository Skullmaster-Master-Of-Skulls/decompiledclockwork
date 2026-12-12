using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace System.Data.Services.Client.Providers
{
	/// <summary>
	/// An <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> implementation that supports delay-loading of properties.
	/// </summary>
	// Token: 0x02000011 RID: 17
	internal class EdmEntityTypeWithDelayLoadedProperties : EdmEntityType, IEdmEntityType, IEdmStructuredType, IEdmSchemaType, IEdmType, IEdmTerm, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the EdmEntityTypeWithDelayLoadedProperties class.
		/// </summary>
		/// <param name="namespaceName">Namespace the entity belongs to.</param>
		/// <param name="name">Name of the entity.</param>
		/// <param name="baseType">The base type of this entity type.</param>
		/// <param name="isAbstract">Denotes an entity that cannot be instantiated.</param>
		/// <param name="isOpen">Denotes if the type is open.</param>
		/// <param name="propertyLoadAction">An action that is used to create the properties for this type.</param>
		// Token: 0x06000063 RID: 99 RVA: 0x00003760 File Offset: 0x00001960
		internal EdmEntityTypeWithDelayLoadedProperties(string namespaceName, string name, IEdmEntityType baseType, bool isAbstract, bool isOpen, Action<EdmEntityTypeWithDelayLoadedProperties> propertyLoadAction)
			: base(namespaceName, name, baseType, isAbstract, isOpen)
		{
			this.propertyLoadAction = propertyLoadAction;
		}

		/// <summary>
		/// Gets or sets the structural properties of the entity type that make up the entity key.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003777 File Offset: 0x00001977
		public override IEnumerable<IEdmStructuralProperty> DeclaredKey
		{
			get
			{
				this.EnsurePropertyLoaded();
				return base.DeclaredKey;
			}
		}

		/// <summary>
		/// Gets the properties declared immediately within this type.
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003785 File Offset: 0x00001985
		public override IEnumerable<IEdmProperty> DeclaredProperties
		{
			get
			{
				this.EnsurePropertyLoaded();
				return base.DeclaredProperties;
			}
		}

		/// <summary>
		/// Ensures that the properties have been loaded and can be used.
		/// </summary>
		// Token: 0x06000066 RID: 102 RVA: 0x00003794 File Offset: 0x00001994
		private void EnsurePropertyLoaded()
		{
			lock (this.LockObj)
			{
				if (this.propertyLoadAction != null)
				{
					this.propertyLoadAction(this);
					this.propertyLoadAction = null;
				}
			}
		}

		/// <summary>An action that is used to create the properties for this type.</summary>
		// Token: 0x04000015 RID: 21
		private Action<EdmEntityTypeWithDelayLoadedProperties> propertyLoadAction;
	}
}
