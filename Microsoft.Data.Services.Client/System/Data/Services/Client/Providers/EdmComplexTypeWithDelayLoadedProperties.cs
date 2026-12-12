using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace System.Data.Services.Client.Providers
{
	/// <summary>
	/// An <see cref="T:Microsoft.Data.Edm.IEdmComplexType" /> implementation that supports delay-loading of properties.
	/// </summary>
	// Token: 0x02000010 RID: 16
	internal class EdmComplexTypeWithDelayLoadedProperties : EdmComplexType, IEdmComplexType, IEdmStructuredType, IEdmSchemaType, IEdmType, IEdmTerm, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the EdmComplexTypeWithDelayLoadedProperties class.
		/// </summary>
		/// <param name="namespaceName">Namespace the entity belongs to.</param>
		/// <param name="name">Name of the entity.</param>
		/// <param name="baseType">The base type of this entity type.</param>
		/// <param name="isAbstract">Denotes an entity that cannot be instantiated.</param>
		/// <param name="propertyLoadAction">An action that is used to create the properties for this type.</param>
		// Token: 0x06000060 RID: 96 RVA: 0x000036E5 File Offset: 0x000018E5
		internal EdmComplexTypeWithDelayLoadedProperties(string namespaceName, string name, IEdmComplexType baseType, bool isAbstract, Action<EdmComplexTypeWithDelayLoadedProperties> propertyLoadAction)
			: base(namespaceName, name, baseType, isAbstract)
		{
			this.propertyLoadAction = propertyLoadAction;
		}

		/// <summary>
		/// Gets the properties declared immediately within this type.
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000036FA File Offset: 0x000018FA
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
		// Token: 0x06000062 RID: 98 RVA: 0x00003708 File Offset: 0x00001908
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
		// Token: 0x04000014 RID: 20
		private Action<EdmComplexTypeWithDelayLoadedProperties> propertyLoadAction;
	}
}
