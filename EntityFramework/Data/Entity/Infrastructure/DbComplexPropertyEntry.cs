using System;
using System.Data.Entity.Internal;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// A non-generic version of the <see cref="T:System.Data.Entity.Infrastructure.DbComplexPropertyEntry`2" /> class.
	/// </summary>
	// Token: 0x02000747 RID: 1863
	public class DbComplexPropertyEntry : DbPropertyEntry
	{
		// Token: 0x06005453 RID: 21587 RVA: 0x001710AF File Offset: 0x0016F2AF
		internal new static DbComplexPropertyEntry Create(InternalPropertyEntry internalPropertyEntry)
		{
			return (DbComplexPropertyEntry)internalPropertyEntry.CreateDbMemberEntry();
		}

		// Token: 0x06005454 RID: 21588 RVA: 0x001710BC File Offset: 0x0016F2BC
		internal DbComplexPropertyEntry(InternalPropertyEntry internalPropertyEntry)
			: base(internalPropertyEntry)
		{
		}

		/// <summary>
		/// Gets an object that represents a nested property of this property.
		/// This method can be used for both scalar or complex properties.
		/// </summary>
		/// <param name="propertyName"> The name of the nested property. </param>
		/// <returns> An object representing the nested property. </returns>
		// Token: 0x06005455 RID: 21589 RVA: 0x001710C5 File Offset: 0x0016F2C5
		public DbPropertyEntry Property(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbPropertyEntry.Create(((InternalPropertyEntry)this.InternalMemberEntry).Property(propertyName, null, false));
		}

		/// <summary>
		/// Gets an object that represents a nested complex property of this property.
		/// </summary>
		/// <param name="propertyName"> The name of the nested property. </param>
		/// <returns> An object representing the nested property. </returns>
		// Token: 0x06005456 RID: 21590 RVA: 0x001710EB File Offset: 0x0016F2EB
		[SuppressMessage("Microsoft.Naming", "CA1719:ParameterNamesShouldNotMatchMemberNames", MessageId = "0#", Justification = "Rule predates more fluent naming conventions.")]
		public DbComplexPropertyEntry ComplexProperty(string propertyName)
		{
			Check.NotEmpty(propertyName, "propertyName");
			return DbComplexPropertyEntry.Create(((InternalPropertyEntry)this.InternalMemberEntry).Property(propertyName, null, true));
		}

		/// <summary>
		/// Returns the equivalent generic <see cref="T:System.Data.Entity.Infrastructure.DbComplexPropertyEntry`2" /> object.
		/// </summary>
		/// <typeparam name="TEntity"> The type of entity on which the member is declared. </typeparam>
		/// <typeparam name="TComplexProperty"> The type of the complex property. </typeparam>
		/// <returns> The equivalent generic object. </returns>
		// Token: 0x06005457 RID: 21591 RVA: 0x00171114 File Offset: 0x0016F314
		public new DbComplexPropertyEntry<TEntity, TComplexProperty> Cast<TEntity, TComplexProperty>() where TEntity : class
		{
			MemberEntryMetadata entryMetadata = this.InternalMemberEntry.EntryMetadata;
			if (!typeof(TEntity).IsAssignableFrom(entryMetadata.DeclaringType) || !typeof(TComplexProperty).IsAssignableFrom(entryMetadata.ElementType))
			{
				throw Error.DbMember_BadTypeForCast(typeof(DbComplexPropertyEntry).Name, typeof(TEntity).Name, typeof(TComplexProperty).Name, entryMetadata.DeclaringType.Name, entryMetadata.MemberType.Name);
			}
			return DbComplexPropertyEntry<TEntity, TComplexProperty>.Create((InternalPropertyEntry)this.InternalMemberEntry);
		}
	}
}
