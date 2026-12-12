using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Services.Common;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Represents an enumerable of <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> that new items can be added to.
	/// </summary>
	// Token: 0x02000206 RID: 518
	public sealed class ODataEntityPropertyMappingCollection : IEnumerable<EntityPropertyMappingAttribute>, IEnumerable
	{
		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.Metadata.ODataEntityPropertyMappingCollection" /> class.</summary>
		// Token: 0x06000FE0 RID: 4064 RVA: 0x0003A00B File Offset: 0x0003820B
		public ODataEntityPropertyMappingCollection()
		{
			this.mappings = new List<EntityPropertyMappingAttribute>();
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.Metadata.ODataEntityPropertyMappingCollection" /> class.</summary>
		/// <param name="other">An enumerable of <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> used to initialize the instance. This argument must not be null.</param>
		// Token: 0x06000FE1 RID: 4065 RVA: 0x0003A01E File Offset: 0x0003821E
		public ODataEntityPropertyMappingCollection(IEnumerable<EntityPropertyMappingAttribute> other)
		{
			ExceptionUtils.CheckArgumentNotNull<IEnumerable<EntityPropertyMappingAttribute>>(other, "other");
			this.mappings = new List<EntityPropertyMappingAttribute>(other);
		}

		/// <summary>
		/// The count of mappings stored in this collection.
		/// </summary>
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0003A03D File Offset: 0x0003823D
		internal int Count
		{
			get
			{
				return this.mappings.Count;
			}
		}

		/// <summary>Adds the mapping to the list of all mappings represented by this class.</summary>
		/// <param name="mapping">The <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> to add to the enumerable represented by this class.</param>
		// Token: 0x06000FE3 RID: 4067 RVA: 0x0003A04A File Offset: 0x0003824A
		public void Add(EntityPropertyMappingAttribute mapping)
		{
			ExceptionUtils.CheckArgumentNotNull<EntityPropertyMappingAttribute>(mapping, "mapping");
			this.mappings.Add(mapping);
		}

		/// <summary>Returns an enumerator for the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> instances in this enumerable.</summary>
		/// <returns>An enumerator for the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> instances in this enumerable.</returns>
		// Token: 0x06000FE4 RID: 4068 RVA: 0x0003A063 File Offset: 0x00038263
		public IEnumerator<EntityPropertyMappingAttribute> GetEnumerator()
		{
			return this.mappings.GetEnumerator();
		}

		/// <summary>Returns a non-generic enumerator for the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> instances in this enumerable.</summary>
		/// <returns>A non-generic enumerator for the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> instances in this enumerable.</returns>
		// Token: 0x06000FE5 RID: 4069 RVA: 0x0003A075 File Offset: 0x00038275
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.mappings.GetEnumerator();
		}

		/// <summary>List of the mappings represented by this enumerable.</summary>
		// Token: 0x040005C3 RID: 1475
		private readonly List<EntityPropertyMappingAttribute> mappings;
	}
}
