using System;
using System.Collections;
using log4net.Util;

namespace log4net.Core
{
	/// <summary>
	/// Mapping between string name and Level object
	/// </summary>
	/// <remarks>
	/// <para>
	/// Mapping between string name and <see cref="T:log4net.Core.Level" /> object.
	/// This mapping is held separately for each <see cref="T:log4net.Repository.ILoggerRepository" />.
	/// The level name is case insensitive.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200006A RID: 106
	public sealed class LevelMap
	{
		/// <summary>
		/// Clear the internal maps of all levels
		/// </summary>
		/// <remarks>
		/// <para>
		/// Clear the internal maps of all levels
		/// </para>
		/// </remarks>
		// Token: 0x0600037F RID: 895 RVA: 0x0000BF6C File Offset: 0x0000A16C
		public void Clear()
		{
			this.m_mapName2Level.Clear();
		}

		/// <summary>
		/// Lookup a <see cref="T:log4net.Core.Level" /> by name
		/// </summary>
		/// <param name="name">The name of the Level to lookup</param>
		/// <returns>a Level from the map with the name specified</returns>
		/// <remarks>
		/// <para>
		/// Returns the <see cref="T:log4net.Core.Level" /> from the
		/// map with the name specified. If the no level is
		/// found then <c>null</c> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x170000CA RID: 202
		public Level this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				Level level;
				lock (this)
				{
					level = (Level)this.m_mapName2Level[name];
				}
				return level;
			}
		}

		/// <summary>
		/// Create a new Level and add it to the map
		/// </summary>
		/// <param name="name">the string to display for the Level</param>
		/// <param name="value">the level value to give to the Level</param>
		/// <remarks>
		/// <para>
		/// Create a new Level and add it to the map
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Add(string,int,string)" />
		// Token: 0x06000381 RID: 897 RVA: 0x0000BFD4 File Offset: 0x0000A1D4
		public void Add(string name, int value)
		{
			this.Add(name, value, null);
		}

		/// <summary>
		/// Create a new Level and add it to the map
		/// </summary>
		/// <param name="name">the string to display for the Level</param>
		/// <param name="value">the level value to give to the Level</param>
		/// <param name="displayName">the display name to give to the Level</param>
		/// <remarks>
		/// <para>
		/// Create a new Level and add it to the map
		/// </para>
		/// </remarks>
		// Token: 0x06000382 RID: 898 RVA: 0x0000BFE0 File Offset: 0x0000A1E0
		public void Add(string name, int value, string displayName)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("name", name, "Parameter: name, Value: [" + name + "] out of range. Level name must not be empty");
			}
			if (displayName == null || displayName.Length == 0)
			{
				displayName = name;
			}
			this.Add(new Level(value, name, displayName));
		}

		/// <summary>
		/// Add a Level to the map
		/// </summary>
		/// <param name="level">the Level to add</param>
		/// <remarks>
		/// <para>
		/// Add a Level to the map
		/// </para>
		/// </remarks>
		// Token: 0x06000383 RID: 899 RVA: 0x0000C03C File Offset: 0x0000A23C
		public void Add(Level level)
		{
			if (level == null)
			{
				throw new ArgumentNullException("level");
			}
			lock (this)
			{
				this.m_mapName2Level[level.Name] = level;
			}
		}

		/// <summary>
		/// Return all possible levels as a list of Level objects.
		/// </summary>
		/// <returns>all possible levels as a list of Level objects</returns>
		/// <remarks>
		/// <para>
		/// Return all possible levels as a list of Level objects.
		/// </para>
		/// </remarks>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0000C098 File Offset: 0x0000A298
		public LevelCollection AllLevels
		{
			get
			{
				LevelCollection levelCollection;
				lock (this)
				{
					levelCollection = new LevelCollection(this.m_mapName2Level.Values);
				}
				return levelCollection;
			}
		}

		/// <summary>
		/// Lookup a named level from the map
		/// </summary>
		/// <param name="defaultLevel">the name of the level to lookup is taken from this level. 
		/// If the level is not set on the map then this level is added</param>
		/// <returns>the level in the map with the name specified</returns>
		/// <remarks>
		/// <para>
		/// Lookup a named level from the map. The name of the level to lookup is taken
		/// from the <see cref="P:log4net.Core.Level.Name" /> property of the <paramref name="defaultLevel" />
		/// argument.
		/// </para>
		/// <para>
		/// If no level with the specified name is found then the 
		/// <paramref name="defaultLevel" /> argument is added to the level map
		/// and returned.
		/// </para>
		/// </remarks>
		// Token: 0x06000385 RID: 901 RVA: 0x0000C0E0 File Offset: 0x0000A2E0
		public Level LookupWithDefault(Level defaultLevel)
		{
			if (defaultLevel == null)
			{
				throw new ArgumentNullException("defaultLevel");
			}
			Level level2;
			lock (this)
			{
				Level level = (Level)this.m_mapName2Level[defaultLevel.Name];
				if (level == null)
				{
					this.m_mapName2Level[defaultLevel.Name] = defaultLevel;
					level2 = defaultLevel;
				}
				else
				{
					level2 = level;
				}
			}
			return level2;
		}

		/// <summary>
		/// Mapping from level name to Level object. The
		/// level name is case insensitive
		/// </summary>
		// Token: 0x0400018F RID: 399
		private Hashtable m_mapName2Level = SystemInfo.CreateCaseInsensitiveHashtable();
	}
}
