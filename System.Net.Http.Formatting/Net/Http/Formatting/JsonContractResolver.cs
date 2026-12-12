using System;
using System.Reflection;
using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace System.Net.Http.Formatting
{
	/// <summary>Represents the default <see cref="T:Newtonsoft.Json.Serialization.IContractResolver" /> used by <see cref="T:System.Net.Http.Formatting.JsonMediaTypeFormatter" />. It uses the formatter's <see cref="T:System.Net.Http.Formatting.IRequiredMemberSelector" /> to select required members and recognizes the <see cref="T:System.SerializableAttribute" /> type annotation.</summary>
	// Token: 0x0200003D RID: 61
	public class JsonContractResolver : DefaultContractResolver
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Formatting.JsonContractResolver" /> class.</summary>
		/// <param name="formatter">The formatter to use for resolving required members.</param>
		// Token: 0x06000235 RID: 565 RVA: 0x0000885D File Offset: 0x00006A5D
		public JsonContractResolver(MediaTypeFormatter formatter)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			this._formatter = formatter;
			base.IgnoreSerializableAttribute = false;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00008884 File Offset: 0x00006A84
		private void ConfigureProperty(MemberInfo member, JsonProperty property)
		{
			if (this._formatter.RequiredMemberSelector != null && this._formatter.RequiredMemberSelector.IsRequiredMember(member))
			{
				property.Required = Required.AllowNull;
				property.DefaultValueHandling = new DefaultValueHandling?(DefaultValueHandling.Include);
				property.NullValueHandling = new NullValueHandling?(NullValueHandling.Include);
				return;
			}
			property.Required = Required.Default;
		}

		/// <summary>Creates a property on the specified class by using the specified parameters.</summary>
		/// <returns>A <see cref="T:Newtonsoft.Json.Serialization.JsonProperty" /> to create on the specified class by using the specified parameters.</returns>
		/// <param name="member">The member info.</param>
		/// <param name="memberSerialization">The member serialization.</param>
		// Token: 0x06000237 RID: 567 RVA: 0x000088D8 File Offset: 0x00006AD8
		protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			JsonProperty jsonProperty = base.CreateProperty(member, memberSerialization);
			this.ConfigureProperty(member, jsonProperty);
			return jsonProperty;
		}

		// Token: 0x04000097 RID: 151
		private readonly MediaTypeFormatter _formatter;
	}
}
