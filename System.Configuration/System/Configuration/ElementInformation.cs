using System;
using System.Collections;

namespace System.Configuration
{
	/// <summary>Contains meta-information about an individual element within the configuration. This class cannot be inherited.</summary>
	// Token: 0x02000056 RID: 86
	public sealed class ElementInformation
	{
		// Token: 0x06000364 RID: 868 RVA: 0x00013193 File Offset: 0x00011393
		internal ElementInformation(ConfigurationElement thisElement)
		{
			this._thisElement = thisElement;
		}

		/// <summary>Gets a <see cref="T:System.Configuration.PropertyInformationCollection" /> collection of the properties in the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</summary>
		/// <returns>A <see cref="T:System.Configuration.PropertyInformationCollection" /> collection of the properties in the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</returns>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000365 RID: 869 RVA: 0x000131A2 File Offset: 0x000113A2
		public PropertyInformationCollection Properties
		{
			get
			{
				if (this._internalProperties == null)
				{
					this._internalProperties = new PropertyInformationCollection(this._thisElement);
				}
				return this._internalProperties;
			}
		}

		/// <summary>Gets a value indicating whether the associated <see cref="T:System.Configuration.ConfigurationElement" /> object is in the configuration file.</summary>
		/// <returns>
		///   <see langword="true" /> if the associated <see cref="T:System.Configuration.ConfigurationElement" /> object is in the configuration file; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000366 RID: 870 RVA: 0x000131C3 File Offset: 0x000113C3
		public bool IsPresent
		{
			get
			{
				return this._thisElement.ElementPresent;
			}
		}

		/// <summary>Gets a value that indicates whether the associated <see cref="T:System.Configuration.ConfigurationElement" /> object cannot be modified.</summary>
		/// <returns>
		///   <see langword="true" /> if the associated <see cref="T:System.Configuration.ConfigurationElement" /> object cannot be modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000367 RID: 871 RVA: 0x000131D0 File Offset: 0x000113D0
		public bool IsLocked
		{
			get
			{
				return (this._thisElement.ItemLocked & ConfigurationValueFlags.Locked) != ConfigurationValueFlags.Default && (this._thisElement.ItemLocked & ConfigurationValueFlags.Inherited) > ConfigurationValueFlags.Default;
			}
		}

		/// <summary>Gets a value indicating whether the associated <see cref="T:System.Configuration.ConfigurationElement" /> object is a <see cref="T:System.Configuration.ConfigurationElementCollection" /> collection.</summary>
		/// <returns>
		///   <see langword="true" /> if the associated <see cref="T:System.Configuration.ConfigurationElement" /> object is a <see cref="T:System.Configuration.ConfigurationElementCollection" /> collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000368 RID: 872 RVA: 0x000131F4 File Offset: 0x000113F4
		public bool IsCollection
		{
			get
			{
				ConfigurationElementCollection configurationElementCollection = this._thisElement as ConfigurationElementCollection;
				if (configurationElementCollection == null && this._thisElement.Properties.DefaultCollectionProperty != null)
				{
					configurationElementCollection = this._thisElement[this._thisElement.Properties.DefaultCollectionProperty] as ConfigurationElementCollection;
				}
				return configurationElementCollection != null;
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00013247 File Offset: 0x00011447
		internal PropertySourceInfo PropertyInfoInternal()
		{
			return this._thisElement.PropertyInfoInternal(this._thisElement.ElementTagName);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0001325F File Offset: 0x0001145F
		internal void ChangeSourceAndLineNumber(PropertySourceInfo sourceInformation)
		{
			this._thisElement.Values.ChangeSourceInfo(this._thisElement.ElementTagName, sourceInformation);
		}

		/// <summary>Gets the source file where the associated <see cref="T:System.Configuration.ConfigurationElement" /> object originated.</summary>
		/// <returns>The source file where the associated <see cref="T:System.Configuration.ConfigurationElement" /> object originated.</returns>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00013280 File Offset: 0x00011480
		public string Source
		{
			get
			{
				PropertySourceInfo sourceInfo = this._thisElement.Values.GetSourceInfo(this._thisElement.ElementTagName);
				if (sourceInfo == null)
				{
					return null;
				}
				return sourceInfo.FileName;
			}
		}

		/// <summary>Gets the line number in the configuration file where the associated <see cref="T:System.Configuration.ConfigurationElement" /> object is defined.</summary>
		/// <returns>The line number in the configuration file where the associated <see cref="T:System.Configuration.ConfigurationElement" /> object is defined.</returns>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600036C RID: 876 RVA: 0x000132B4 File Offset: 0x000114B4
		public int LineNumber
		{
			get
			{
				PropertySourceInfo sourceInfo = this._thisElement.Values.GetSourceInfo(this._thisElement.ElementTagName);
				if (sourceInfo == null)
				{
					return 0;
				}
				return sourceInfo.LineNumber;
			}
		}

		/// <summary>Gets the type of the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</summary>
		/// <returns>The type of the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</returns>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600036D RID: 877 RVA: 0x000132E8 File Offset: 0x000114E8
		public Type Type
		{
			get
			{
				return this._thisElement.GetType();
			}
		}

		/// <summary>Gets the object used to validate the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</summary>
		/// <returns>The object used to validate the associated <see cref="T:System.Configuration.ConfigurationElement" /> object.</returns>
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600036E RID: 878 RVA: 0x000132F5 File Offset: 0x000114F5
		public ConfigurationValidatorBase Validator
		{
			get
			{
				return this._thisElement.ElementProperty.Validator;
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00013308 File Offset: 0x00011508
		private ConfigurationException[] GetReadOnlyErrorsList()
		{
			ArrayList errorsList = this._thisElement.GetErrorsList();
			int count = errorsList.Count;
			ConfigurationException[] array = new ConfigurationException[errorsList.Count];
			if (count != 0)
			{
				errorsList.CopyTo(array, 0);
			}
			return array;
		}

		/// <summary>Gets the errors for the associated element and subelements</summary>
		/// <returns>The collection containing the errors for the associated element and subelements</returns>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00013340 File Offset: 0x00011540
		public ICollection Errors
		{
			get
			{
				if (this._errors == null)
				{
					this._errors = this.GetReadOnlyErrorsList();
				}
				return this._errors;
			}
		}

		// Token: 0x04000256 RID: 598
		private ConfigurationElement _thisElement;

		// Token: 0x04000257 RID: 599
		private PropertyInformationCollection _internalProperties;

		// Token: 0x04000258 RID: 600
		private ConfigurationException[] _errors;
	}
}
