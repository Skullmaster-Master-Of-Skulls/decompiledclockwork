using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.Exchange.WebServices.Auth
{
	/// <summary>
	/// Exchange Resource Manager.
	/// </summary>
	/// <remarks>
	/// The Exchange Resource Manager gives us access to the assembly name.
	/// This allows the LocalizedString to try to reconstruct a "serialized"
	/// resource manager in the client side. If the client does not have
	/// the corresponding assembly, the resource manager will not be constructed,
	/// of course. See the description in LocalizedString for more details.
	/// </remarks>
	// Token: 0x02000003 RID: 3
	internal sealed class ExchangeResourceManager : ResourceManager
	{
		/// <summary>
		/// Initializes a new instance of the ExchangeResourceManager class
		/// </summary>
		/// <param name="baseName">The root name of the resources.</param>
		/// <param name="assembly">The main Assembly for the resources.</param>
		// Token: 0x06000002 RID: 2 RVA: 0x000020D8 File Offset: 0x000002D8
		private ExchangeResourceManager(string baseName, Assembly assembly)
			: base(baseName, assembly)
		{
		}

		/// <summary>
		/// Base Name for the resources
		/// </summary>
		/// <remarks>
		/// Used by LocalizedString to serialize localized strings.
		/// </remarks>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020E2 File Offset: 0x000002E2
		public override string BaseName
		{
			get
			{
				return base.BaseName;
			}
		}

		/// <summary>
		/// Gets the assembly name
		/// </summary>
		/// <remarks>
		/// Used by LocalizedString to serialize localized strings.
		/// </remarks>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020EA File Offset: 0x000002EA
		public string AssemblyName
		{
			get
			{
				return this.MainAssembly.GetName().Name;
			}
		}

		/// <summary>
		/// Returns the instance of the ExchangeResourceManager class that looks up 
		/// resources contained in files derived from the specified root name using the given Assembly.
		/// <see cref="T:System.Resources.ResourceManager" />
		/// </summary>
		/// <param name="baseName">The root name of the resources.</param>
		/// <param name="assembly">The main Assembly for the resources.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="assembly" /> is null.
		/// </exception>
		/// <returns>An instance of ExchangeResourceManager</returns>
		// Token: 0x06000005 RID: 5 RVA: 0x000020FC File Offset: 0x000002FC
		public static ExchangeResourceManager GetResourceManager(string baseName, Assembly assembly)
		{
			if (null == assembly)
			{
				throw new ArgumentNullException("assembly");
			}
			string text = baseName + assembly.GetName().Name;
			ExchangeResourceManager exchangeResourceManager2;
			lock (ExchangeResourceManager.lockObject)
			{
				ExchangeResourceManager exchangeResourceManager = (ExchangeResourceManager)ExchangeResourceManager.resourceManagers[text];
				if (exchangeResourceManager == null)
				{
					exchangeResourceManager = new ExchangeResourceManager(baseName, assembly);
					ExchangeResourceManager.resourceManagers[text] = exchangeResourceManager;
				}
				exchangeResourceManager2 = exchangeResourceManager;
			}
			return exchangeResourceManager2;
		}

		/// <summary>
		/// Retrieves a string from the resource table based on a string id.
		/// Asserts if the string cannot be found.
		/// </summary>
		/// <param name="name">Id of the string to retrieve.</param>
		/// <returns>The corresponding string if the id was located in the table, null otherwise.</returns>
		// Token: 0x06000006 RID: 6 RVA: 0x00002188 File Offset: 0x00000388
		public override string GetString(string name)
		{
			return this.GetString(name, CultureInfo.CurrentCulture);
		}

		/// <summary>
		/// Retrieves a string from the resource table based on a string id.
		/// Asserts if the string cannot be found.
		/// </summary>
		/// <param name="name">Id of the string to retrieve.</param>
		/// <param name="culture">The culture to use.</param>
		/// <returns>The corresponding string if the id was located in the table, null otherwise.</returns>
		// Token: 0x06000007 RID: 7 RVA: 0x00002196 File Offset: 0x00000396
		public override string GetString(string name, CultureInfo culture)
		{
			return base.GetString(name, culture);
		}

		/// <summary>
		/// Dictionary of resource managers. Initialized only if someone uses resources in the process.
		/// </summary>
		// Token: 0x04000009 RID: 9
		private static HybridDictionary resourceManagers = new HybridDictionary();

		/// <summary>
		/// lock object used when accessing ResourceManager
		/// </summary>
		// Token: 0x0400000A RID: 10
		private static object lockObject = new object();
	}
}
