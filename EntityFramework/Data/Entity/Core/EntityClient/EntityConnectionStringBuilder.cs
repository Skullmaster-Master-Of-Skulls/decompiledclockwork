using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.EntityClient
{
	/// <summary>
	/// Class representing a connection string builder for the entity client provider
	/// </summary>
	// Token: 0x0200033B RID: 827
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "EntityConnectionStringBuilder follows the naming convention of DbConnectionStringBuilder.")]
	[SuppressMessage("Microsoft.Design", "CA1035:ICollectionImplementationsHaveStronglyTypedMembers", Justification = "There is no applicable strongly-typed implementation of CopyTo.")]
	public sealed class EntityConnectionStringBuilder : DbConnectionStringBuilder
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" /> class.
		/// </summary>
		// Token: 0x06001D26 RID: 7462 RVA: 0x0008DEA2 File Offset: 0x0008C0A2
		public EntityConnectionStringBuilder()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" /> class using the supplied connection string.
		/// </summary>
		/// <param name="connectionString">A provider-specific connection string to the underlying data source.</param>
		// Token: 0x06001D27 RID: 7463 RVA: 0x0008DEAA File Offset: 0x0008C0AA
		public EntityConnectionStringBuilder(string connectionString)
		{
			base.ConnectionString = connectionString;
		}

		/// <summary>Gets or sets the name of a section as defined in a configuration file.</summary>
		/// <returns>The name of a section in a configuration file.</returns>
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x0008DEB9 File Offset: 0x0008C0B9
		// (set) Token: 0x06001D29 RID: 7465 RVA: 0x0008DECA File Offset: 0x0008C0CA
		[EntityResDescription("EntityConnectionString_Name")]
		[RefreshProperties(RefreshProperties.All)]
		[EntityResCategory("EntityDataCategory_NamedConnectionString")]
		[DisplayName("Name")]
		public string Name
		{
			get
			{
				return this._namedConnectionName ?? "";
			}
			set
			{
				this._namedConnectionName = value;
				base["name"] = value;
			}
		}

		/// <summary>Gets or sets the name of the underlying .NET Framework data provider in the connection string.</summary>
		/// <returns>The invariant name of the underlying .NET Framework data provider.</returns>
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x0008DEDF File Offset: 0x0008C0DF
		// (set) Token: 0x06001D2B RID: 7467 RVA: 0x0008DEF0 File Offset: 0x0008C0F0
		[DisplayName("Provider")]
		[RefreshProperties(RefreshProperties.All)]
		[EntityResCategory("EntityDataCategory_Source")]
		[EntityResDescription("EntityConnectionString_Provider")]
		public string Provider
		{
			get
			{
				return this._providerName ?? "";
			}
			set
			{
				this._providerName = value;
				base["provider"] = value;
			}
		}

		/// <summary>Gets or sets the metadata locations in the connection string.</summary>
		/// <returns>Gets or sets the metadata locations in the connection string.</returns>
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x0008DF05 File Offset: 0x0008C105
		// (set) Token: 0x06001D2D RID: 7469 RVA: 0x0008DF16 File Offset: 0x0008C116
		[EntityResCategory("EntityDataCategory_Context")]
		[RefreshProperties(RefreshProperties.All)]
		[EntityResDescription("EntityConnectionString_Metadata")]
		[DisplayName("Metadata")]
		public string Metadata
		{
			get
			{
				return this._metadataLocations ?? "";
			}
			set
			{
				this._metadataLocations = value;
				base["metadata"] = value;
			}
		}

		/// <summary>Gets or sets the inner, provider-specific connection string.</summary>
		/// <returns>The inner, provider-specific connection string.</returns>
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x0008DF2B File Offset: 0x0008C12B
		// (set) Token: 0x06001D2F RID: 7471 RVA: 0x0008DF3C File Offset: 0x0008C13C
		[EntityResDescription("EntityConnectionString_ProviderConnectionString")]
		[RefreshProperties(RefreshProperties.All)]
		[EntityResCategory("EntityDataCategory_Source")]
		[DisplayName("Provider Connection String")]
		public string ProviderConnectionString
		{
			get
			{
				return this._storeProviderConnectionString ?? "";
			}
			set
			{
				this._storeProviderConnectionString = value;
				base["provider connection string"] = value;
			}
		}

		/// <summary>
		/// Gets a value that indicates whether the
		/// <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" />
		/// has a fixed size.
		/// </summary>
		/// <returns>
		/// Returns true in every case, because the
		/// <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" />
		/// supplies a fixed-size collection of keyword/value pairs.
		/// </returns>
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x0008DF51 File Offset: 0x0008C151
		public override bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets an <see cref="T:System.Collections.ICollection" /> that contains the keys in the
		/// <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" />
		/// .
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.ICollection" /> that contains the keys in the
		/// <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" />
		/// .
		/// </returns>
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06001D31 RID: 7473 RVA: 0x0008DF54 File Offset: 0x0008C154
		public override ICollection Keys
		{
			get
			{
				return new ReadOnlyCollection<string>(EntityConnectionStringBuilder.ValidKeywords);
			}
		}

		/// <summary>Gets or sets the value associated with the specified key. In C#, this property is the indexer.</summary>
		/// <returns>The value associated with the specified key. </returns>
		/// <param name="keyword">The key of the item to get or set.</param>
		/// <exception cref="T:System.ArgumentNullException"> keyword  is a null reference (Nothing in Visual Basic).</exception>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">Tried to add a key that does not exist in the available keys.</exception>
		/// <exception cref="T:System.FormatException">Invalid value in the connection string (specifically, a Boolean or numeric value was expected but not supplied).</exception>
		// Token: 0x17000344 RID: 836
		public override object this[string keyword]
		{
			get
			{
				Check.NotNull<string>(keyword, "keyword");
				if (string.Compare(keyword, "metadata", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return this.Metadata;
				}
				if (string.Compare(keyword, "provider connection string", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return this.ProviderConnectionString;
				}
				if (string.Compare(keyword, "name", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return this.Name;
				}
				if (string.Compare(keyword, "provider", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return this.Provider;
				}
				throw new ArgumentException(Strings.EntityClient_KeywordNotSupported(keyword));
			}
			set
			{
				Check.NotNull<string>(keyword, "keyword");
				if (value == null)
				{
					this.Remove(keyword);
					return;
				}
				string text = value as string;
				if (text == null)
				{
					throw new ArgumentException(Strings.EntityClient_ValueNotString, "value");
				}
				if (string.Compare(keyword, "metadata", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.Metadata = text;
					return;
				}
				if (string.Compare(keyword, "provider connection string", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.ProviderConnectionString = text;
					return;
				}
				if (string.Compare(keyword, "name", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.Name = text;
					return;
				}
				if (string.Compare(keyword, "provider", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.Provider = text;
					return;
				}
				throw new ArgumentException(Strings.EntityClient_KeywordNotSupported(keyword));
			}
		}

		/// <summary>
		/// Clears the contents of the <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" /> instance.
		/// </summary>
		// Token: 0x06001D34 RID: 7476 RVA: 0x0008E07A File Offset: 0x0008C27A
		public override void Clear()
		{
			base.Clear();
			this._namedConnectionName = null;
			this._providerName = null;
			this._metadataLocations = null;
			this._storeProviderConnectionString = null;
		}

		/// <summary>
		/// Determines whether the <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" /> contains a specific key.
		/// </summary>
		/// <returns>
		/// Returns true if the <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" /> contains an element that has the specified key; otherwise, false.
		/// </returns>
		/// <param name="keyword">
		/// The key to locate in the <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" />.
		/// </param>
		// Token: 0x06001D35 RID: 7477 RVA: 0x0008E0A0 File Offset: 0x0008C2A0
		public override bool ContainsKey(string keyword)
		{
			Check.NotNull<string>(keyword, "keyword");
			foreach (string text in EntityConnectionStringBuilder.ValidKeywords)
			{
				if (text.Equals(keyword, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Retrieves a value corresponding to the supplied key from this
		/// <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" />
		/// .
		/// </summary>
		/// <returns>Returns true if  keyword  was found in the connection string; otherwise, false.</returns>
		/// <param name="keyword">The key of the item to retrieve.</param>
		/// <param name="value">The value corresponding to  keyword. </param>
		/// <exception cref="T:System.ArgumentNullException"> keyword  contains a null value (Nothing in Visual Basic).</exception>
		// Token: 0x06001D36 RID: 7478 RVA: 0x0008E0E2 File Offset: 0x0008C2E2
		public override bool TryGetValue(string keyword, out object value)
		{
			Check.NotNull<string>(keyword, "keyword");
			if (this.ContainsKey(keyword))
			{
				value = this[keyword];
				return true;
			}
			value = null;
			return false;
		}

		/// <summary>
		/// Removes the entry with the specified key from the
		/// <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" />
		/// instance.
		/// </summary>
		/// <returns>Returns true if the key existed in the connection string and was removed; false if the key did not exist.</returns>
		/// <param name="keyword">
		/// The key of the keyword/value pair to be removed from the connection string in this
		/// <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder" />
		/// .
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> keyword  is null (Nothing in Visual Basic)</exception>
		// Token: 0x06001D37 RID: 7479 RVA: 0x0008E108 File Offset: 0x0008C308
		public override bool Remove(string keyword)
		{
			if (string.Compare(keyword, "metadata", StringComparison.OrdinalIgnoreCase) == 0)
			{
				this._metadataLocations = null;
			}
			else if (string.Compare(keyword, "provider connection string", StringComparison.OrdinalIgnoreCase) == 0)
			{
				this._storeProviderConnectionString = null;
			}
			else if (string.Compare(keyword, "name", StringComparison.OrdinalIgnoreCase) == 0)
			{
				this._namedConnectionName = null;
			}
			else if (string.Compare(keyword, "provider", StringComparison.OrdinalIgnoreCase) == 0)
			{
				this._providerName = null;
			}
			return base.Remove(keyword);
		}

		// Token: 0x040009FD RID: 2557
		internal const string NameParameterName = "name";

		// Token: 0x040009FE RID: 2558
		internal const string MetadataParameterName = "metadata";

		// Token: 0x040009FF RID: 2559
		internal const string ProviderParameterName = "provider";

		// Token: 0x04000A00 RID: 2560
		internal const string ProviderConnectionStringParameterName = "provider connection string";

		// Token: 0x04000A01 RID: 2561
		internal static readonly string[] ValidKeywords = new string[] { "name", "metadata", "provider", "provider connection string" };

		// Token: 0x04000A02 RID: 2562
		private string _namedConnectionName;

		// Token: 0x04000A03 RID: 2563
		private string _providerName;

		// Token: 0x04000A04 RID: 2564
		private string _metadataLocations;

		// Token: 0x04000A05 RID: 2565
		private string _storeProviderConnectionString;
	}
}
