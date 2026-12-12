using System;
using log4net.Core;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Config
{
	/// <summary>
	/// Assembly level attribute that specifies a plugin to attach to 
	/// the repository.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Specifies the type of a plugin to create and attach to the
	/// assembly's repository. The plugin type must implement the
	/// <see cref="T:log4net.Plugin.IPlugin" /> interface.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000053 RID: 83
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[Serializable]
	public sealed class PluginAttribute : Attribute, IPluginFactory
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Config.PluginAttribute" /> class
		/// with the specified type.
		/// </summary>
		/// <param name="typeName">The type name of plugin to create.</param>
		/// <remarks>
		/// <para>
		/// Create the attribute with the plugin type specified.
		/// </para>
		/// <para>
		/// Where possible use the constructor that takes a <see cref="T:System.Type" />.
		/// </para>
		/// </remarks>
		// Token: 0x060002B8 RID: 696 RVA: 0x000094B4 File Offset: 0x000076B4
		public PluginAttribute(string typeName)
		{
			this.m_typeName = typeName;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Config.PluginAttribute" /> class
		/// with the specified type.
		/// </summary>
		/// <param name="type">The type of plugin to create.</param>
		/// <remarks>
		/// <para>
		/// Create the attribute with the plugin type specified.
		/// </para>
		/// </remarks>
		// Token: 0x060002B9 RID: 697 RVA: 0x000094C3 File Offset: 0x000076C3
		public PluginAttribute(Type type)
		{
			this.m_type = type;
		}

		/// <summary>
		/// Gets or sets the type for the plugin.
		/// </summary>
		/// <value>
		/// The type for the plugin.
		/// </value>
		/// <remarks>
		/// <para>
		/// The type for the plugin.
		/// </para>
		/// </remarks>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002BA RID: 698 RVA: 0x000094D2 File Offset: 0x000076D2
		// (set) Token: 0x060002BB RID: 699 RVA: 0x000094DA File Offset: 0x000076DA
		public Type Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		/// <summary>
		/// Gets or sets the type name for the plugin.
		/// </summary>
		/// <value>
		/// The type name for the plugin.
		/// </value>
		/// <remarks>
		/// <para>
		/// The type name for the plugin.
		/// </para>
		/// <para>
		/// Where possible use the <see cref="P:log4net.Config.PluginAttribute.Type" /> property instead.
		/// </para>
		/// </remarks>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002BC RID: 700 RVA: 0x000094E3 File Offset: 0x000076E3
		// (set) Token: 0x060002BD RID: 701 RVA: 0x000094EB File Offset: 0x000076EB
		public string TypeName
		{
			get
			{
				return this.m_typeName;
			}
			set
			{
				this.m_typeName = value;
			}
		}

		/// <summary>
		/// Creates the plugin object defined by this attribute.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Creates the instance of the <see cref="T:log4net.Plugin.IPlugin" /> object as 
		/// specified by this attribute.
		/// </para>
		/// </remarks>
		/// <returns>The plugin object.</returns>
		// Token: 0x060002BE RID: 702 RVA: 0x000094F4 File Offset: 0x000076F4
		public IPlugin CreatePlugin()
		{
			Type type = this.m_type;
			if (this.m_type == null)
			{
				type = SystemInfo.GetTypeFromString(this.m_typeName, true, true);
			}
			if (!typeof(IPlugin).IsAssignableFrom(type))
			{
				throw new LogException("Plugin type [" + type.FullName + "] does not implement the log4net.IPlugin interface");
			}
			return (IPlugin)Activator.CreateInstance(type);
		}

		/// <summary>
		/// Returns a representation of the properties of this object.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Overrides base class <see cref="M:Object.ToString()" /> method to 
		/// return a representation of the properties of this object.
		/// </para>
		/// </remarks>
		/// <returns>A representation of the properties of this object</returns>
		// Token: 0x060002BF RID: 703 RVA: 0x0000955E File Offset: 0x0000775E
		public override string ToString()
		{
			if (this.m_type != null)
			{
				return "PluginAttribute[Type=" + this.m_type.FullName + "]";
			}
			return "PluginAttribute[Type=" + this.m_typeName + "]";
		}

		// Token: 0x0400014D RID: 333
		private string m_typeName;

		// Token: 0x0400014E RID: 334
		private Type m_type;
	}
}
