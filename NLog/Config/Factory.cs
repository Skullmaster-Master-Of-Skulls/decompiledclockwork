using System;
using System.Collections.Generic;
using NLog.Common;
using NLog.Internal;

namespace NLog.Config
{
	/// <summary>
	/// Factory for class-based items.
	/// </summary>
	/// <typeparam name="TBaseType">The base type of each item.</typeparam>
	/// <typeparam name="TAttributeType">The type of the attribute used to annotate items.</typeparam>
	// Token: 0x02000049 RID: 73
	internal class Factory<TBaseType, TAttributeType> : INamedItemFactory<TBaseType, Type>, IFactory where TBaseType : class where TAttributeType : NameBaseAttribute
	{
		// Token: 0x06000153 RID: 339 RVA: 0x00005315 File Offset: 0x00003515
		internal Factory(ConfigurationItemFactory parentFactory)
		{
			this.parentFactory = parentFactory;
		}

		/// <summary>
		/// Scans the assembly.
		/// </summary>
		/// <param name="types">The types to scan.</param>
		/// <param name="prefix">The prefix.</param>
		// Token: 0x06000154 RID: 340 RVA: 0x00005334 File Offset: 0x00003534
		public void ScanTypes(Type[] types, string prefix)
		{
			foreach (Type type in types)
			{
				try
				{
					this.RegisterType(type, prefix);
				}
				catch (Exception ex)
				{
					InternalLogger.Error(ex, "Failed to add type '{0}'.", new object[] { type.FullName });
					if (ex.MustBeRethrown())
					{
						throw;
					}
				}
			}
		}

		/// <summary>
		/// Registers the type.
		/// </summary>
		/// <param name="type">The type to register.</param>
		/// <param name="itemNamePrefix">The item name prefix.</param>
		// Token: 0x06000155 RID: 341 RVA: 0x0000539C File Offset: 0x0000359C
		public void RegisterType(Type type, string itemNamePrefix)
		{
			TAttributeType[] array = (TAttributeType[])type.GetCustomAttributes(typeof(TAttributeType), false);
			if (array != null)
			{
				foreach (TAttributeType tattributeType in array)
				{
					this.RegisterDefinition(itemNamePrefix + tattributeType.Name, type);
				}
			}
		}

		/// <summary>
		/// Registers the item based on a type name.
		/// </summary>
		/// <param name="itemName">Name of the item.</param>
		/// <param name="typeName">Name of the type.</param>
		// Token: 0x06000156 RID: 342 RVA: 0x0000540C File Offset: 0x0000360C
		public void RegisterNamedType(string itemName, string typeName)
		{
			this.items[itemName] = () => Type.GetType(typeName, false);
		}

		/// <summary>
		/// Clears the contents of the factory.
		/// </summary>
		// Token: 0x06000157 RID: 343 RVA: 0x0000543E File Offset: 0x0000363E
		public void Clear()
		{
			this.items.Clear();
		}

		/// <summary>
		/// Registers a single type definition.
		/// </summary>
		/// <param name="name">The item name.</param>
		/// <param name="type">The type of the item.</param>
		// Token: 0x06000158 RID: 344 RVA: 0x0000545C File Offset: 0x0000365C
		public void RegisterDefinition(string name, Type type)
		{
			this.items[name] = () => type;
		}

		/// <summary>
		/// Tries to get registered item definition.
		/// </summary>
		/// <param name="itemName">Name of the item.</param>
		/// <param name="result">Reference to a variable which will store the item definition.</param>
		/// <returns>Item definition.</returns>
		// Token: 0x06000159 RID: 345 RVA: 0x00005490 File Offset: 0x00003690
		public bool TryGetDefinition(string itemName, out Type result)
		{
			Factory<TBaseType, TAttributeType>.GetTypeDelegate getTypeDelegate;
			if (!this.items.TryGetValue(itemName, out getTypeDelegate))
			{
				result = null;
				return false;
			}
			bool flag;
			try
			{
				result = getTypeDelegate();
				flag = result != null;
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				result = null;
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Tries to create an item instance.
		/// </summary>
		/// <param name="itemName">Name of the item.</param>
		/// <param name="result">The result.</param>
		/// <returns>True if instance was created successfully, false otherwise.</returns>
		// Token: 0x0600015A RID: 346 RVA: 0x000054E8 File Offset: 0x000036E8
		public bool TryCreateInstance(string itemName, out TBaseType result)
		{
			Type type;
			if (!this.TryGetDefinition(itemName, out type))
			{
				result = default(TBaseType);
				return false;
			}
			result = (TBaseType)((object)this.parentFactory.CreateInstance(type));
			return true;
		}

		/// <summary>
		/// Creates an item instance.
		/// </summary>
		/// <param name="name">The name of the item.</param>
		/// <returns>Created item.</returns>
		// Token: 0x0600015B RID: 347 RVA: 0x00005528 File Offset: 0x00003728
		public TBaseType CreateInstance(string name)
		{
			TBaseType tbaseType;
			if (this.TryCreateInstance(name, out tbaseType))
			{
				return tbaseType;
			}
			throw new ArgumentException(typeof(TBaseType).Name + " cannot be found: '" + name + "'");
		}

		// Token: 0x04000085 RID: 133
		private readonly Dictionary<string, Factory<TBaseType, TAttributeType>.GetTypeDelegate> items = new Dictionary<string, Factory<TBaseType, TAttributeType>.GetTypeDelegate>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000086 RID: 134
		private ConfigurationItemFactory parentFactory;

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x0600015D RID: 349
		private delegate Type GetTypeDelegate();
	}
}
