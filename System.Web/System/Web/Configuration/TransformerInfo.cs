using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Specifies a custom class that extends the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> class for use by Web Part connections.</summary>
	// Token: 0x02000762 RID: 1890
	public sealed class TransformerInfo : ConfigurationElement
	{
		// Token: 0x06005B1B RID: 23323 RVA: 0x0013C4C4 File Offset: 0x0013A6C4
		static TransformerInfo()
		{
			TransformerInfo._properties.Add(TransformerInfo._propName);
			TransformerInfo._properties.Add(TransformerInfo._propType);
		}

		// Token: 0x06005B1C RID: 23324 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal TransformerInfo()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.TransformerInfo" /> class with the specified name and type reference.</summary>
		/// <param name="name">The name of this transformer type.</param>
		/// <param name="type">A reference to a type that extends the transformer <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> class.</param>
		// Token: 0x06005B1D RID: 23325 RVA: 0x0013C53C File Offset: 0x0013A73C
		public TransformerInfo(string name, string type)
			: this()
		{
			this.Name = name;
			this.Type = type;
		}

		/// <summary>Gets or sets a friendly name for a type that that extends the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> class.</summary>
		/// <returns>A friendly name for a type that that extends the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> class.</returns>
		// Token: 0x17001AB0 RID: 6832
		// (get) Token: 0x06005B1E RID: 23326 RVA: 0x0013C552 File Offset: 0x0013A752
		// (set) Token: 0x06005B1F RID: 23327 RVA: 0x0013C564 File Offset: 0x0013A764
		[ConfigurationProperty("name", IsRequired = true, DefaultValue = "", IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[TransformerInfo._propName];
			}
			set
			{
				base[TransformerInfo._propName] = value;
			}
		}

		// Token: 0x17001AB1 RID: 6833
		// (get) Token: 0x06005B20 RID: 23328 RVA: 0x0013C572 File Offset: 0x0013A772
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TransformerInfo._properties;
			}
		}

		/// <summary>Gets or sets the type reference for a class that extends the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> class.</summary>
		/// <returns>A type reference for a class that extends the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> class.</returns>
		// Token: 0x17001AB2 RID: 6834
		// (get) Token: 0x06005B21 RID: 23329 RVA: 0x0013C579 File Offset: 0x0013A779
		// (set) Token: 0x06005B22 RID: 23330 RVA: 0x0013C58B File Offset: 0x0013A78B
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Type
		{
			get
			{
				return (string)base[TransformerInfo._propType];
			}
			set
			{
				base[TransformerInfo._propType] = value;
			}
		}

		/// <summary>Compares the current <see cref="T:System.Web.Configuration.TransformerInfo" /> object to another <see cref="T:System.Web.Configuration.TransformerInfo" /> object.</summary>
		/// <param name="o">The object to compare to the current object.</param>
		/// <returns>
		///     <see langword="true" /> if the passed object is equal to the current object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005B23 RID: 23331 RVA: 0x0013C59C File Offset: 0x0013A79C
		public override bool Equals(object o)
		{
			if (o == this)
			{
				return true;
			}
			TransformerInfo transformerInfo = o as TransformerInfo;
			return StringUtil.Equals(this.Name, transformerInfo.Name) && StringUtil.Equals(this.Type, transformerInfo.Type);
		}

		/// <summary>Generates a hash code for the collection.</summary>
		/// <returns>Unique integer hash code for the current object.</returns>
		// Token: 0x06005B24 RID: 23332 RVA: 0x0013C5DC File Offset: 0x0013A7DC
		public override int GetHashCode()
		{
			return this.Name.GetHashCode() ^ this.Type.GetHashCode();
		}

		// Token: 0x04003021 RID: 12321
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003022 RID: 12322
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04003023 RID: 12323
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);
	}
}
