using System;

namespace log4net.Core
{
	/// <summary>
	/// Defines the default set of levels recognized by the system.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Each <see cref="T:log4net.Core.LoggingEvent" /> has an associated <see cref="T:log4net.Core.Level" />.
	/// </para>
	/// <para>
	/// Levels have a numeric <see cref="P:log4net.Core.Level.Value" /> that defines the relative 
	/// ordering between levels. Two Levels with the same <see cref="P:log4net.Core.Level.Value" /> 
	/// are deemed to be equivalent.
	/// </para>
	/// <para>
	/// The levels that are recognized by log4net are set for each <see cref="T:log4net.Repository.ILoggerRepository" />
	/// and each repository can have different levels defined. The levels are stored
	/// in the <see cref="P:log4net.Repository.ILoggerRepository.LevelMap" /> on the repository. Levels are
	/// looked up by name from the <see cref="P:log4net.Repository.ILoggerRepository.LevelMap" />.
	/// </para>
	/// <para>
	/// When logging at level INFO the actual level used is not <see cref="F:log4net.Core.Level.Info" /> but
	/// the value of <c>LoggerRepository.LevelMap["INFO"]</c>. The default value for this is
	/// <see cref="F:log4net.Core.Level.Info" />, but this can be changed by reconfiguring the level map.
	/// </para>
	/// <para>
	/// Each level has a <see cref="P:log4net.Core.Level.DisplayName" /> in addition to its <see cref="P:log4net.Core.Level.Name" />. The 
	/// <see cref="P:log4net.Core.Level.DisplayName" /> is the string that is written into the output log. By default
	/// the display name is the same as the level name, but this can be used to alias levels
	/// or to localize the log output.
	/// </para>
	/// <para>
	/// Some of the predefined levels recognized by the system are:
	/// </para>
	/// <list type="bullet">
	/// 	<item>
	/// 		<description><see cref="F:log4net.Core.Level.Off" />.</description>
	/// 	</item>
	/// 	<item>
	/// 		<description><see cref="F:log4net.Core.Level.Fatal" />.</description>
	/// 	</item>
	/// 	<item>
	/// 		<description><see cref="F:log4net.Core.Level.Error" />.</description>
	/// 	</item>
	/// 	<item>
	/// 		<description><see cref="F:log4net.Core.Level.Warn" />.</description>
	/// 	</item>
	/// 	<item>
	/// 		<description><see cref="F:log4net.Core.Level.Info" />.</description>
	/// 	</item>
	/// 	<item>
	/// 		<description><see cref="F:log4net.Core.Level.Debug" />.</description>
	/// 	</item>
	/// 	<item>
	/// 		<description><see cref="F:log4net.Core.Level.All" />.</description>
	/// 	</item>
	/// </list>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000063 RID: 99
	[Serializable]
	public sealed class Level : IComparable
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="level">Integer value for this level, higher values represent more severe levels.</param>
		/// <param name="levelName">The string name of this level.</param>
		/// <param name="displayName">The display name for this level. This may be localized or otherwise different from the name</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Core.Level" /> class with
		/// the specified level name and value.
		/// </para>
		/// </remarks>
		// Token: 0x0600031E RID: 798 RVA: 0x0000B3A3 File Offset: 0x000095A3
		public Level(int level, string levelName, string displayName)
		{
			if (levelName == null)
			{
				throw new ArgumentNullException("levelName");
			}
			if (displayName == null)
			{
				throw new ArgumentNullException("displayName");
			}
			this.m_levelValue = level;
			this.m_levelName = string.Intern(levelName);
			this.m_levelDisplayName = displayName;
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="level">Integer value for this level, higher values represent more severe levels.</param>
		/// <param name="levelName">The string name of this level.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Core.Level" /> class with
		/// the specified level name and value.
		/// </para>
		/// </remarks>
		// Token: 0x0600031F RID: 799 RVA: 0x0000B3E1 File Offset: 0x000095E1
		public Level(int level, string levelName)
			: this(level, levelName, levelName)
		{
		}

		/// <summary>
		/// Gets the name of this level.
		/// </summary>
		/// <value>
		/// The name of this level.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the name of this level.
		/// </para>
		/// </remarks>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000B3EC File Offset: 0x000095EC
		public string Name
		{
			get
			{
				return this.m_levelName;
			}
		}

		/// <summary>
		/// Gets the value of this level.
		/// </summary>
		/// <value>
		/// The value of this level.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the value of this level.
		/// </para>
		/// </remarks>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000B3F4 File Offset: 0x000095F4
		public int Value
		{
			get
			{
				return this.m_levelValue;
			}
		}

		/// <summary>
		/// Gets the display name of this level.
		/// </summary>
		/// <value>
		/// The display name of this level.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the display name of this level.
		/// </para>
		/// </remarks>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0000B3FC File Offset: 0x000095FC
		public string DisplayName
		{
			get
			{
				return this.m_levelDisplayName;
			}
		}

		/// <summary>
		/// Returns the <see cref="T:System.String" /> representation of the current 
		/// <see cref="T:log4net.Core.Level" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> representation of the current <see cref="T:log4net.Core.Level" />.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Returns the level <see cref="P:log4net.Core.Level.Name" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000323 RID: 803 RVA: 0x0000B404 File Offset: 0x00009604
		public override string ToString()
		{
			return this.m_levelName;
		}

		/// <summary>
		/// Compares levels.
		/// </summary>
		/// <param name="o">The object to compare against.</param>
		/// <returns><c>true</c> if the objects are equal.</returns>
		/// <remarks>
		/// <para>
		/// Compares the levels of <see cref="T:log4net.Core.Level" /> instances, and 
		/// defers to base class if the target object is not a <see cref="T:log4net.Core.Level" />
		/// instance.
		/// </para>
		/// </remarks>
		// Token: 0x06000324 RID: 804 RVA: 0x0000B40C File Offset: 0x0000960C
		public override bool Equals(object o)
		{
			Level level = o as Level;
			if (level != null)
			{
				return this.m_levelValue == level.m_levelValue;
			}
			return base.Equals(o);
		}

		/// <summary>
		/// Returns a hash code
		/// </summary>
		/// <returns>A hash code for the current <see cref="T:log4net.Core.Level" />.</returns>
		/// <remarks>
		/// <para>
		/// Returns a hash code suitable for use in hashing algorithms and data 
		/// structures like a hash table.
		/// </para>
		/// <para>
		/// Returns the hash code of the level <see cref="P:log4net.Core.Level.Value" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000325 RID: 805 RVA: 0x0000B43F File Offset: 0x0000963F
		public override int GetHashCode()
		{
			return this.m_levelValue;
		}

		/// <summary>
		/// Compares this instance to a specified object and returns an 
		/// indication of their relative values.
		/// </summary>
		/// <param name="r">A <see cref="T:log4net.Core.Level" /> instance or <see langword="null" /> to compare with this instance.</param>
		/// <returns>
		/// A 32-bit signed integer that indicates the relative order of the 
		/// values compared. The return value has these meanings:
		/// <list type="table">
		/// 	<listheader>
		/// 		<term>Value</term>
		/// 		<description>Meaning</description>
		/// 	</listheader>
		/// 	<item>
		/// 		<term>Less than zero</term>
		/// 		<description>This instance is less than <paramref name="r" />.</description>
		/// 	</item>
		/// 	<item>
		/// 		<term>Zero</term>
		/// 		<description>This instance is equal to <paramref name="r" />.</description>
		/// 	</item>
		/// 	<item>
		/// 		<term>Greater than zero</term>
		/// 		<description>
		/// 			<para>This instance is greater than <paramref name="r" />.</para>
		/// 			<para>-or-</para>
		/// 			<para><paramref name="r" /> is <see langword="null" />.</para>
		/// 			</description>
		/// 	</item>
		/// </list>
		/// </returns>
		/// <remarks>
		/// <para>
		/// <paramref name="r" /> must be an instance of <see cref="T:log4net.Core.Level" /> 
		/// or <see langword="null" />; otherwise, an exception is thrown.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentException"><paramref name="r" /> is not a <see cref="T:log4net.Core.Level" />.</exception>
		// Token: 0x06000326 RID: 806 RVA: 0x0000B448 File Offset: 0x00009648
		public int CompareTo(object r)
		{
			Level level = r as Level;
			if (level != null)
			{
				return Level.Compare(this, level);
			}
			throw new ArgumentException("Parameter: r, Value: [" + r + "] is not an instance of Level");
		}

		/// <summary>
		/// Returns a value indicating whether a specified <see cref="T:log4net.Core.Level" /> 
		/// is greater than another specified <see cref="T:log4net.Core.Level" />.
		/// </summary>
		/// <param name="l">A <see cref="T:log4net.Core.Level" /></param>
		/// <param name="r">A <see cref="T:log4net.Core.Level" /></param>
		/// <returns>
		/// <c>true</c> if <paramref name="l" /> is greater than 
		/// <paramref name="r" />; otherwise, <c>false</c>.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Compares two levels.
		/// </para>
		/// </remarks>
		// Token: 0x06000327 RID: 807 RVA: 0x0000B482 File Offset: 0x00009682
		public static bool operator >(Level l, Level r)
		{
			return l.m_levelValue > r.m_levelValue;
		}

		/// <summary>
		/// Returns a value indicating whether a specified <see cref="T:log4net.Core.Level" /> 
		/// is less than another specified <see cref="T:log4net.Core.Level" />.
		/// </summary>
		/// <param name="l">A <see cref="T:log4net.Core.Level" /></param>
		/// <param name="r">A <see cref="T:log4net.Core.Level" /></param>
		/// <returns>
		/// <c>true</c> if <paramref name="l" /> is less than 
		/// <paramref name="r" />; otherwise, <c>false</c>.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Compares two levels.
		/// </para>
		/// </remarks>
		// Token: 0x06000328 RID: 808 RVA: 0x0000B492 File Offset: 0x00009692
		public static bool operator <(Level l, Level r)
		{
			return l.m_levelValue < r.m_levelValue;
		}

		/// <summary>
		/// Returns a value indicating whether a specified <see cref="T:log4net.Core.Level" /> 
		/// is greater than or equal to another specified <see cref="T:log4net.Core.Level" />.
		/// </summary>
		/// <param name="l">A <see cref="T:log4net.Core.Level" /></param>
		/// <param name="r">A <see cref="T:log4net.Core.Level" /></param>
		/// <returns>
		/// <c>true</c> if <paramref name="l" /> is greater than or equal to 
		/// <paramref name="r" />; otherwise, <c>false</c>.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Compares two levels.
		/// </para>
		/// </remarks>
		// Token: 0x06000329 RID: 809 RVA: 0x0000B4A2 File Offset: 0x000096A2
		public static bool operator >=(Level l, Level r)
		{
			return l.m_levelValue >= r.m_levelValue;
		}

		/// <summary>
		/// Returns a value indicating whether a specified <see cref="T:log4net.Core.Level" /> 
		/// is less than or equal to another specified <see cref="T:log4net.Core.Level" />.
		/// </summary>
		/// <param name="l">A <see cref="T:log4net.Core.Level" /></param>
		/// <param name="r">A <see cref="T:log4net.Core.Level" /></param>
		/// <returns>
		/// <c>true</c> if <paramref name="l" /> is less than or equal to 
		/// <paramref name="r" />; otherwise, <c>false</c>.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Compares two levels.
		/// </para>
		/// </remarks>
		// Token: 0x0600032A RID: 810 RVA: 0x0000B4B5 File Offset: 0x000096B5
		public static bool operator <=(Level l, Level r)
		{
			return l.m_levelValue <= r.m_levelValue;
		}

		/// <summary>
		/// Returns a value indicating whether two specified <see cref="T:log4net.Core.Level" /> 
		/// objects have the same value.
		/// </summary>
		/// <param name="l">A <see cref="T:log4net.Core.Level" /> or <see langword="null" />.</param>
		/// <param name="r">A <see cref="T:log4net.Core.Level" /> or <see langword="null" />.</param>
		/// <returns>
		/// <c>true</c> if the value of <paramref name="l" /> is the same as the 
		/// value of <paramref name="r" />; otherwise, <c>false</c>.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Compares two levels.
		/// </para>
		/// </remarks>
		// Token: 0x0600032B RID: 811 RVA: 0x0000B4C8 File Offset: 0x000096C8
		public static bool operator ==(Level l, Level r)
		{
			if (l != null && r != null)
			{
				return l.m_levelValue == r.m_levelValue;
			}
			return l == r;
		}

		/// <summary>
		/// Returns a value indicating whether two specified <see cref="T:log4net.Core.Level" /> 
		/// objects have different values.
		/// </summary>
		/// <param name="l">A <see cref="T:log4net.Core.Level" /> or <see langword="null" />.</param>
		/// <param name="r">A <see cref="T:log4net.Core.Level" /> or <see langword="null" />.</param>
		/// <returns>
		/// <c>true</c> if the value of <paramref name="l" /> is different from
		/// the value of <paramref name="r" />; otherwise, <c>false</c>.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Compares two levels.
		/// </para>
		/// </remarks>
		// Token: 0x0600032C RID: 812 RVA: 0x0000B4E3 File Offset: 0x000096E3
		public static bool operator !=(Level l, Level r)
		{
			return !(l == r);
		}

		/// <summary>
		/// Compares two specified <see cref="T:log4net.Core.Level" /> instances.
		/// </summary>
		/// <param name="l">The first <see cref="T:log4net.Core.Level" /> to compare.</param>
		/// <param name="r">The second <see cref="T:log4net.Core.Level" /> to compare.</param>
		/// <returns>
		/// A 32-bit signed integer that indicates the relative order of the 
		/// two values compared. The return value has these meanings:
		/// <list type="table">
		/// 	<listheader>
		/// 		<term>Value</term>
		/// 		<description>Meaning</description>
		/// 	</listheader>
		/// 	<item>
		/// 		<term>Less than zero</term>
		/// 		<description><paramref name="l" /> is less than <paramref name="r" />.</description>
		/// 	</item>
		/// 	<item>
		/// 		<term>Zero</term>
		/// 		<description><paramref name="l" /> is equal to <paramref name="r" />.</description>
		/// 	</item>
		/// 	<item>
		/// 		<term>Greater than zero</term>
		/// 		<description><paramref name="l" /> is greater than <paramref name="r" />.</description>
		/// 	</item>
		/// </list>
		/// </returns>
		/// <remarks>
		/// <para>
		/// Compares two levels.
		/// </para>
		/// </remarks>
		// Token: 0x0600032D RID: 813 RVA: 0x0000B4F0 File Offset: 0x000096F0
		public static int Compare(Level l, Level r)
		{
			if (l == r)
			{
				return 0;
			}
			if (l == null && r == null)
			{
				return 0;
			}
			if (l == null)
			{
				return -1;
			}
			if (r == null)
			{
				return 1;
			}
			return l.m_levelValue.CompareTo(r.m_levelValue);
		}

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Off" /> level designates a higher level than all the rest.
		/// </summary>
		// Token: 0x0400016F RID: 367
		public static readonly Level Off = new Level(int.MaxValue, "OFF");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Emergency" /> level designates very severe error events. 
		/// System unusable, emergencies.
		/// </summary>
		// Token: 0x04000170 RID: 368
		public static readonly Level Log4Net_Debug = new Level(120000, "log4net:DEBUG");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Emergency" /> level designates very severe error events. 
		/// System unusable, emergencies.
		/// </summary>
		// Token: 0x04000171 RID: 369
		public static readonly Level Emergency = new Level(120000, "EMERGENCY");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Fatal" /> level designates very severe error events 
		/// that will presumably lead the application to abort.
		/// </summary>
		// Token: 0x04000172 RID: 370
		public static readonly Level Fatal = new Level(110000, "FATAL");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Alert" /> level designates very severe error events. 
		/// Take immediate action, alerts.
		/// </summary>
		// Token: 0x04000173 RID: 371
		public static readonly Level Alert = new Level(100000, "ALERT");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Critical" /> level designates very severe error events. 
		/// Critical condition, critical.
		/// </summary>
		// Token: 0x04000174 RID: 372
		public static readonly Level Critical = new Level(90000, "CRITICAL");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Severe" /> level designates very severe error events.
		/// </summary>
		// Token: 0x04000175 RID: 373
		public static readonly Level Severe = new Level(80000, "SEVERE");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Error" /> level designates error events that might 
		/// still allow the application to continue running.
		/// </summary>
		// Token: 0x04000176 RID: 374
		public static readonly Level Error = new Level(70000, "ERROR");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Warn" /> level designates potentially harmful 
		/// situations.
		/// </summary>
		// Token: 0x04000177 RID: 375
		public static readonly Level Warn = new Level(60000, "WARN");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Notice" /> level designates informational messages 
		/// that highlight the progress of the application at the highest level.
		/// </summary>
		// Token: 0x04000178 RID: 376
		public static readonly Level Notice = new Level(50000, "NOTICE");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Info" /> level designates informational messages that 
		/// highlight the progress of the application at coarse-grained level.
		/// </summary>
		// Token: 0x04000179 RID: 377
		public static readonly Level Info = new Level(40000, "INFO");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Debug" /> level designates fine-grained informational 
		/// events that are most useful to debug an application.
		/// </summary>
		// Token: 0x0400017A RID: 378
		public static readonly Level Debug = new Level(30000, "DEBUG");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Fine" /> level designates fine-grained informational 
		/// events that are most useful to debug an application.
		/// </summary>
		// Token: 0x0400017B RID: 379
		public static readonly Level Fine = new Level(30000, "FINE");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Trace" /> level designates fine-grained informational 
		/// events that are most useful to debug an application.
		/// </summary>
		// Token: 0x0400017C RID: 380
		public static readonly Level Trace = new Level(20000, "TRACE");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Finer" /> level designates fine-grained informational 
		/// events that are most useful to debug an application.
		/// </summary>
		// Token: 0x0400017D RID: 381
		public static readonly Level Finer = new Level(20000, "FINER");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Verbose" /> level designates fine-grained informational 
		/// events that are most useful to debug an application.
		/// </summary>
		// Token: 0x0400017E RID: 382
		public static readonly Level Verbose = new Level(10000, "VERBOSE");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.Finest" /> level designates fine-grained informational 
		/// events that are most useful to debug an application.
		/// </summary>
		// Token: 0x0400017F RID: 383
		public static readonly Level Finest = new Level(10000, "FINEST");

		/// <summary>
		/// The <see cref="F:log4net.Core.Level.All" /> level designates the lowest level possible.
		/// </summary>
		// Token: 0x04000180 RID: 384
		public static readonly Level All = new Level(int.MinValue, "ALL");

		// Token: 0x04000181 RID: 385
		private readonly int m_levelValue;

		// Token: 0x04000182 RID: 386
		private readonly string m_levelName;

		// Token: 0x04000183 RID: 387
		private readonly string m_levelDisplayName;
	}
}
