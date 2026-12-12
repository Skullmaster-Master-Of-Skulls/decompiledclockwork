using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.Exchange.WebServices.Data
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
	// Token: 0x020002E1 RID: 737
	internal sealed class ExchangeResourceManager : ResourceManager
	{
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
		/// <returns>ExchangeResourceManager</returns>
		// Token: 0x060019FB RID: 6651 RVA: 0x000469C4 File Offset: 0x000459C4
		public static ExchangeResourceManager GetResourceManager(string baseName, Assembly assembly)
		{
			if (assembly == null)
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
		/// Creates a new instance of this class.
		/// </summary>
		/// <param name="baseName">The root name of the resources.</param>
		/// <param name="assembly">The main Assembly for the resources.</param>
		// Token: 0x060019FC RID: 6652 RVA: 0x00046A44 File Offset: 0x00045A44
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
		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x00046A4E File Offset: 0x00045A4E
		public override string BaseName
		{
			get
			{
				return base.BaseName;
			}
		}

		/// <summary>
		/// Assembly containing the resources
		/// </summary>
		/// <remarks>
		/// Used by LocalizedString to serialize localized strings.
		/// </remarks>
		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060019FE RID: 6654 RVA: 0x00046A56 File Offset: 0x00045A56
		public string AssemblyName
		{
			get
			{
				return this.MainAssembly.GetName().Name;
			}
		}

		/// <summary>
		/// Retrieves a string from the resource table based on a string id.
		/// Asserts if the string cannot be found.
		/// </summary>
		/// <param name="name">Id of the string to retrieve.</param>
		/// <returns>The corresponding string if the id was located in the table, null otherwise.</returns>
		// Token: 0x060019FF RID: 6655 RVA: 0x00046A68 File Offset: 0x00045A68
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
		// Token: 0x06001A00 RID: 6656 RVA: 0x00046A76 File Offset: 0x00045A76
		public override string GetString(string name, CultureInfo culture)
		{
			return base.GetString(name, culture);
		}

		// Token: 0x0400140D RID: 5133
		private static HybridDictionary resourceManagers = new HybridDictionary();

		/// <summary>
		/// lock object used when accessing ResourceManager
		/// </summary>
		// Token: 0x0400140E RID: 5134
		private static object lockObject = new object();
	}
}
