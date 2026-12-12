using System;
using System.Collections.Generic;
using System.Reflection;
using NLog.Common;
using NLog.Internal;

namespace NLog.Config
{
	/// <summary>
	/// Factory for locating methods.
	/// </summary>
	/// <typeparam name="TClassAttributeType">The type of the class marker attribute.</typeparam>
	/// <typeparam name="TMethodAttributeType">The type of the method marker attribute.</typeparam>
	// Token: 0x02000053 RID: 83
	internal class MethodFactory<TClassAttributeType, TMethodAttributeType> : INamedItemFactory<MethodInfo, MethodInfo>, IFactory where TClassAttributeType : Attribute where TMethodAttributeType : NameBaseAttribute
	{
		/// <summary>
		/// Gets a collection of all registered items in the factory.
		/// </summary>
		/// <returns>
		/// Sequence of key/value pairs where each key represents the name
		/// of the item and value is the <see cref="T:System.Reflection.MethodInfo" /> of
		/// the item.
		/// </returns>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001BB RID: 443 RVA: 0x000065B5 File Offset: 0x000047B5
		public IDictionary<string, MethodInfo> AllRegisteredItems
		{
			get
			{
				return this.nameToMethodInfo;
			}
		}

		/// <summary>
		/// Scans the assembly for classes marked with <typeparamref name="TClassAttributeType" />
		/// and methods marked with <typeparamref name="TMethodAttributeType" /> and adds them 
		/// to the factory.
		/// </summary>
		/// <param name="types">The types to scan.</param>
		/// <param name="prefix">The prefix to use for names.</param>
		// Token: 0x060001BC RID: 444 RVA: 0x000065C0 File Offset: 0x000047C0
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
		// Token: 0x060001BD RID: 445 RVA: 0x00006628 File Offset: 0x00004828
		public void RegisterType(Type type, string itemNamePrefix)
		{
			if (type.IsDefined(typeof(TClassAttributeType), false))
			{
				foreach (MethodInfo methodInfo in type.GetMethods())
				{
					TMethodAttributeType[] array = (TMethodAttributeType[])methodInfo.GetCustomAttributes(typeof(TMethodAttributeType), false);
					foreach (TMethodAttributeType tmethodAttributeType in array)
					{
						this.RegisterDefinition(itemNamePrefix + tmethodAttributeType.Name, methodInfo);
					}
				}
			}
		}

		/// <summary>
		/// Clears contents of the factory.
		/// </summary>
		// Token: 0x060001BE RID: 446 RVA: 0x000066B7 File Offset: 0x000048B7
		public void Clear()
		{
			this.nameToMethodInfo.Clear();
		}

		/// <summary>
		/// Registers the definition of a single method.
		/// </summary>
		/// <param name="name">The method name.</param>
		/// <param name="methodInfo">The method info.</param>
		// Token: 0x060001BF RID: 447 RVA: 0x000066C4 File Offset: 0x000048C4
		public void RegisterDefinition(string name, MethodInfo methodInfo)
		{
			this.nameToMethodInfo[name] = methodInfo;
		}

		/// <summary>
		/// Tries to retrieve method by name.
		/// </summary>
		/// <param name="name">The method name.</param>
		/// <param name="result">The result.</param>
		/// <returns>A value of <c>true</c> if the method was found, <c>false</c> otherwise.</returns>
		// Token: 0x060001C0 RID: 448 RVA: 0x000066D3 File Offset: 0x000048D3
		public bool TryCreateInstance(string name, out MethodInfo result)
		{
			return this.nameToMethodInfo.TryGetValue(name, out result);
		}

		/// <summary>
		/// Retrieves method by name.
		/// </summary>
		/// <param name="name">Method name.</param>
		/// <returns>MethodInfo object.</returns>
		// Token: 0x060001C1 RID: 449 RVA: 0x000066E4 File Offset: 0x000048E4
		public MethodInfo CreateInstance(string name)
		{
			MethodInfo methodInfo;
			if (this.TryCreateInstance(name, out methodInfo))
			{
				return methodInfo;
			}
			throw new NLogConfigurationException("Unknown function: '" + name + "'");
		}

		/// <summary>
		/// Tries to get method definition.
		/// </summary>
		/// <param name="name">The method .</param>
		/// <param name="result">The result.</param>
		/// <returns>A value of <c>true</c> if the method was found, <c>false</c> otherwise.</returns>
		// Token: 0x060001C2 RID: 450 RVA: 0x00006713 File Offset: 0x00004913
		public bool TryGetDefinition(string name, out MethodInfo result)
		{
			return this.nameToMethodInfo.TryGetValue(name, out result);
		}

		// Token: 0x040000A7 RID: 167
		private readonly Dictionary<string, MethodInfo> nameToMethodInfo = new Dictionary<string, MethodInfo>();
	}
}
