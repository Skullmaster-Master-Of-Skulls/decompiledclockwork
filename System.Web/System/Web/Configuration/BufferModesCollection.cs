using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>A collection of <see cref="T:System.Web.Configuration.BufferModeSettings" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006AB RID: 1707
	[ConfigurationCollection(typeof(BufferModeSettings))]
	public sealed class BufferModesCollection : ConfigurationElementCollection
	{
		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x060052C2 RID: 21186 RVA: 0x001235DD File Offset: 0x001217DD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return BufferModesCollection._properties;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.BufferModeSettings" /> object to the collection.</summary>
		/// <param name="bufferModeSettings">A <see cref="T:System.Web.Configuration.BufferModeSettings" /> object to add to the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.BufferModeSettings" /> object to add already exists in the collection, or the collection is read-only.</exception>
		// Token: 0x060052C3 RID: 21187 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(BufferModeSettings bufferModeSettings)
		{
			this.BaseAdd(bufferModeSettings);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.BufferModeSettings" /> object from the collection.</summary>
		/// <param name="s">The name of a <see cref="T:System.Web.Configuration.BufferModeSettings" /> object in the collection.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.BufferModeSettings" /> object with the specified key in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x060052C4 RID: 21188 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string s)
		{
			base.BaseRemove(s);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.BufferModeSettings" /> objects from the collection.</summary>
		// Token: 0x060052C5 RID: 21189 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060052C6 RID: 21190 RVA: 0x001235E4 File Offset: 0x001217E4
		protected override ConfigurationElement CreateNewElement()
		{
			return new BufferModeSettings();
		}

		// Token: 0x060052C7 RID: 21191 RVA: 0x001235EB File Offset: 0x001217EB
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((BufferModeSettings)element).Name;
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.BufferModeSettings" /> object based on the specified key in the collection.</summary>
		/// <param name="key">The name of the <see cref="T:System.Web.Configuration.BufferModeSettings" /> object contained in the collection.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.BufferModeSettings" /> object.</returns>
		// Token: 0x1700178A RID: 6026
		public BufferModeSettings this[string key]
		{
			get
			{
				return (BufferModeSettings)base.BaseGet(key);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.BufferModeSettings" /> object with the specified numeric index in the collection.</summary>
		/// <param name="index">A valid index of a <see cref="T:System.Web.Configuration.BufferModeSettings" /> object in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.BufferModeSettings" /> object at the specified index.</returns>
		// Token: 0x1700178B RID: 6027
		public BufferModeSettings this[int index]
		{
			get
			{
				return (BufferModeSettings)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x04002B6A RID: 11114
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
