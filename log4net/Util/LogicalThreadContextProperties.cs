using System;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace log4net.Util
{
	/// <summary>
	/// Implementation of Properties collection for the <see cref="T:log4net.LogicalThreadContext" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Class implements a collection of properties that is specific to each thread.
	/// The class is not synchronized as each thread has its own <see cref="T:log4net.Util.PropertiesDictionary" />.
	/// </para>
	/// <para>
	/// This class stores its properties in a slot on the <see cref="T:System.Runtime.Remoting.Messaging.CallContext" /> named
	/// <c>log4net.Util.LogicalThreadContextProperties</c>.
	/// </para>
	/// <para>
	/// For .NET Standard 1.3 this class uses
	/// System.Threading.AsyncLocal rather than <see cref="T:System.Runtime.Remoting.Messaging.CallContext" />.
	/// </para>
	/// <para>
	/// The <see cref="T:System.Runtime.Remoting.Messaging.CallContext" /> requires a link time 
	/// <see cref="T:System.Security.Permissions.SecurityPermission" /> for the
	/// <see cref="F:System.Security.Permissions.SecurityPermissionFlag.Infrastructure" />.
	/// If the calling code does not have this permission then this context will be disabled.
	/// It will not store any property values set on it.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000FD RID: 253
	public sealed class LogicalThreadContextProperties : ContextPropertiesBase
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.LogicalThreadContextProperties" /> class.
		/// </para>
		/// </remarks>
		// Token: 0x0600074A RID: 1866 RVA: 0x000171E7 File Offset: 0x000153E7
		internal LogicalThreadContextProperties()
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
		/// Get or set the property value for the <paramref name="key" /> specified.
		/// </para>
		/// </remarks>
		// Token: 0x1700017E RID: 382
		public override object this[string key]
		{
			get
			{
				PropertiesDictionary properties = this.GetProperties(false);
				if (properties != null)
				{
					return properties[key];
				}
				return null;
			}
			set
			{
				PropertiesDictionary properties = this.GetProperties(true);
				PropertiesDictionary propertiesDictionary = new PropertiesDictionary(properties);
				propertiesDictionary[key] = value;
				LogicalThreadContextProperties.SetLogicalProperties(propertiesDictionary);
			}
		}

		/// <summary>
		/// Remove a property
		/// </summary>
		/// <param name="key">the key for the entry to remove</param>
		/// <remarks>
		/// <para>
		/// Remove the value for the specified <paramref name="key" /> from the context.
		/// </para>
		/// </remarks>
		// Token: 0x0600074D RID: 1869 RVA: 0x00017240 File Offset: 0x00015440
		public void Remove(string key)
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				PropertiesDictionary propertiesDictionary = new PropertiesDictionary(properties);
				propertiesDictionary.Remove(key);
				LogicalThreadContextProperties.SetLogicalProperties(propertiesDictionary);
			}
		}

		/// <summary>
		/// Clear all the context properties
		/// </summary>
		/// <remarks>
		/// <para>
		/// Clear all the context properties
		/// </para>
		/// </remarks>
		// Token: 0x0600074E RID: 1870 RVA: 0x0001726C File Offset: 0x0001546C
		public void Clear()
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				PropertiesDictionary propertiesDictionary = new PropertiesDictionary();
				LogicalThreadContextProperties.SetLogicalProperties(propertiesDictionary);
			}
		}

		/// <summary>
		/// Get the PropertiesDictionary stored in the LocalDataStoreSlot for this thread.
		/// </summary>
		/// <param name="create">create the dictionary if it does not exist, otherwise return null if is does not exist</param>
		/// <returns>the properties for this thread</returns>
		/// <remarks>
		/// <para>
		/// The collection returned is only to be used on the calling thread. If the
		/// caller needs to share the collection between different threads then the 
		/// caller must clone the collection before doings so.
		/// </para>
		/// </remarks>
		// Token: 0x0600074F RID: 1871 RVA: 0x00017290 File Offset: 0x00015490
		internal PropertiesDictionary GetProperties(bool create)
		{
			if (!this.m_disabled)
			{
				try
				{
					PropertiesDictionary propertiesDictionary = LogicalThreadContextProperties.GetLogicalProperties();
					if (propertiesDictionary == null && create)
					{
						propertiesDictionary = new PropertiesDictionary();
						LogicalThreadContextProperties.SetLogicalProperties(propertiesDictionary);
					}
					return propertiesDictionary;
				}
				catch (SecurityException ex)
				{
					this.m_disabled = true;
					LogLog.Warn(LogicalThreadContextProperties.declaringType, "SecurityException while accessing CallContext. Disabling LogicalThreadContextProperties", ex);
				}
			}
			if (create)
			{
				return new PropertiesDictionary();
			}
			return null;
		}

		/// <summary>
		/// Gets the call context get data.
		/// </summary>
		/// <returns>The peroperties dictionary stored in the call context</returns>
		/// <remarks>
		/// The <see cref="T:System.Runtime.Remoting.Messaging.CallContext" /> method <see cref="M:System.Runtime.Remoting.Messaging.CallContext.GetData(System.String)" /> has a
		/// security link demand, therfore we must put the method call in a seperate method
		/// that we can wrap in an exception handler.
		/// </remarks>
		// Token: 0x06000750 RID: 1872 RVA: 0x000172F8 File Offset: 0x000154F8
		[SecuritySafeCritical]
		private static PropertiesDictionary GetLogicalProperties()
		{
			return CallContext.LogicalGetData("log4net.Util.LogicalThreadContextProperties") as PropertiesDictionary;
		}

		/// <summary>
		/// Sets the call context data.
		/// </summary>
		/// <param name="properties">The properties.</param>
		/// <remarks>
		/// The <see cref="T:System.Runtime.Remoting.Messaging.CallContext" /> method <see cref="M:System.Runtime.Remoting.Messaging.CallContext.SetData(System.String,System.Object)" /> has a
		/// security link demand, therfore we must put the method call in a seperate method
		/// that we can wrap in an exception handler.
		/// </remarks>
		// Token: 0x06000751 RID: 1873 RVA: 0x00017309 File Offset: 0x00015509
		[SecuritySafeCritical]
		private static void SetLogicalProperties(PropertiesDictionary properties)
		{
			CallContext.LogicalSetData("log4net.Util.LogicalThreadContextProperties", properties);
		}

		// Token: 0x040002B5 RID: 693
		private const string c_SlotName = "log4net.Util.LogicalThreadContextProperties";

		/// <summary>
		/// Flag used to disable this context if we don't have permission to access the CallContext.
		/// </summary>
		// Token: 0x040002B6 RID: 694
		private bool m_disabled;

		/// <summary>
		/// The fully qualified type of the LogicalThreadContextProperties class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x040002B7 RID: 695
		private static readonly Type declaringType = typeof(LogicalThreadContextProperties);
	}
}
