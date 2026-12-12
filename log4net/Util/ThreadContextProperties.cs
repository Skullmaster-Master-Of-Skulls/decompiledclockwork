using System;

namespace log4net.Util
{
	/// <summary>
	/// Implementation of Properties collection for the <see cref="T:log4net.ThreadContext" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Class implements a collection of properties that is specific to each thread.
	/// The class is not synchronized as each thread has its own <see cref="T:log4net.Util.PropertiesDictionary" />.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000118 RID: 280
	public sealed class ThreadContextProperties : ContextPropertiesBase
	{
		/// <summary>
		/// Internal constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.ThreadContextProperties" /> class.
		/// </para>
		/// </remarks>
		// Token: 0x0600083F RID: 2111 RVA: 0x00019979 File Offset: 0x00017B79
		internal ThreadContextProperties()
		{
		}

		/// <summary>
		/// Gets or sets the value of a property
		/// </summary>
		/// <value>
		/// The value for the property with the specified key
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets or sets the value of a property
		/// </para>
		/// </remarks>
		// Token: 0x170001C2 RID: 450
		public override object this[string key]
		{
			get
			{
				if (ThreadContextProperties._dictionary != null)
				{
					return ThreadContextProperties._dictionary[key];
				}
				return null;
			}
			set
			{
				this.GetProperties(true)[key] = value;
			}
		}

		/// <summary>
		/// Remove a property
		/// </summary>
		/// <param name="key">the key for the entry to remove</param>
		/// <remarks>
		/// <para>
		/// Remove a property
		/// </para>
		/// </remarks>
		// Token: 0x06000842 RID: 2114 RVA: 0x000199A7 File Offset: 0x00017BA7
		public void Remove(string key)
		{
			if (ThreadContextProperties._dictionary != null)
			{
				ThreadContextProperties._dictionary.Remove(key);
			}
		}

		/// <summary>
		/// Get the keys stored in the properties.
		/// </summary>
		/// <para>
		/// Gets the keys stored in the properties.
		/// </para>
		/// <returns>a set of the defined keys</returns>
		// Token: 0x06000843 RID: 2115 RVA: 0x000199BB File Offset: 0x00017BBB
		public string[] GetKeys()
		{
			if (ThreadContextProperties._dictionary != null)
			{
				return ThreadContextProperties._dictionary.GetKeys();
			}
			return null;
		}

		/// <summary>
		/// Clear all properties
		/// </summary>
		/// <remarks>
		/// <para>
		/// Clear all properties
		/// </para>
		/// </remarks>
		// Token: 0x06000844 RID: 2116 RVA: 0x000199D0 File Offset: 0x00017BD0
		public void Clear()
		{
			if (ThreadContextProperties._dictionary != null)
			{
				ThreadContextProperties._dictionary.Clear();
			}
		}

		/// <summary>
		/// Get the <c>PropertiesDictionary</c> for this thread.
		/// </summary>
		/// <param name="create">create the dictionary if it does not exist, otherwise return null if does not exist</param>
		/// <returns>the properties for this thread</returns>
		/// <remarks>
		/// <para>
		/// The collection returned is only to be used on the calling thread. If the
		/// caller needs to share the collection between different threads then the 
		/// caller must clone the collection before doing so.
		/// </para>
		/// </remarks>
		// Token: 0x06000845 RID: 2117 RVA: 0x000199E3 File Offset: 0x00017BE3
		internal PropertiesDictionary GetProperties(bool create)
		{
			if (ThreadContextProperties._dictionary == null && create)
			{
				ThreadContextProperties._dictionary = new PropertiesDictionary();
			}
			return ThreadContextProperties._dictionary;
		}

		/// <summary>
		/// Each thread will automatically have its instance.
		/// </summary>
		// Token: 0x040002FE RID: 766
		[ThreadStatic]
		private static PropertiesDictionary _dictionary;
	}
}
