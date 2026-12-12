using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Xml.Serialization
{
	/// <summary>Describes the context in which a set of schema is bound to .NET Framework code entities.</summary>
	// Token: 0x02000140 RID: 320
	public class ImportContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.ImportContext" /> class for the given code identifiers, with the given type-sharing option.</summary>
		/// <param name="identifiers">The code entities to which the context applies.</param>
		/// <param name="shareTypes">A <see cref="T:System.Boolean" /> value that determines whether custom types are shared among schema.</param>
		// Token: 0x060016F8 RID: 5880 RVA: 0x0006636F File Offset: 0x0006456F
		public ImportContext(CodeIdentifiers identifiers, bool shareTypes)
		{
			this.typeIdentifiers = identifiers;
			this.shareTypes = shareTypes;
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x00066385 File Offset: 0x00064585
		internal ImportContext()
			: this(null, false)
		{
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060016FA RID: 5882 RVA: 0x0006638F File Offset: 0x0006458F
		internal SchemaObjectCache Cache
		{
			get
			{
				if (this.cache == null)
				{
					this.cache = new SchemaObjectCache();
				}
				return this.cache;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x000663AA File Offset: 0x000645AA
		internal Hashtable Elements
		{
			get
			{
				if (this.elements == null)
				{
					this.elements = new Hashtable();
				}
				return this.elements;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060016FC RID: 5884 RVA: 0x000663C5 File Offset: 0x000645C5
		internal Hashtable Mappings
		{
			get
			{
				if (this.mappings == null)
				{
					this.mappings = new Hashtable();
				}
				return this.mappings;
			}
		}

		/// <summary>Gets a set of code entities to which the context applies.</summary>
		/// <returns>A <see cref="T:System.Xml.Serialization.CodeIdentifiers" /> that specifies the code entities to which the context applies.</returns>
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x000663E0 File Offset: 0x000645E0
		public CodeIdentifiers TypeIdentifiers
		{
			get
			{
				if (this.typeIdentifiers == null)
				{
					this.typeIdentifiers = new CodeIdentifiers();
				}
				return this.typeIdentifiers;
			}
		}

		/// <summary>Gets a value that determines whether custom types are shared.</summary>
		/// <returns>
		///     <see langword="true" />, if custom types are shared among schema; otherwise, <see langword="false" />.</returns>
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x000663FB File Offset: 0x000645FB
		public bool ShareTypes
		{
			get
			{
				return this.shareTypes;
			}
		}

		/// <summary>Gets a collection of warnings that are generated when importing the code entity descriptions.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> that contains warnings that were generated when importing the code entity descriptions.</returns>
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x00066403 File Offset: 0x00064603
		public StringCollection Warnings
		{
			get
			{
				return this.Cache.Warnings;
			}
		}

		// Token: 0x04000AB0 RID: 2736
		private bool shareTypes;

		// Token: 0x04000AB1 RID: 2737
		private SchemaObjectCache cache;

		// Token: 0x04000AB2 RID: 2738
		private Hashtable mappings;

		// Token: 0x04000AB3 RID: 2739
		private Hashtable elements;

		// Token: 0x04000AB4 RID: 2740
		private CodeIdentifiers typeIdentifiers;
	}
}
