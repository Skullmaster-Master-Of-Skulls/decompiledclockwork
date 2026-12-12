using System;
using System.Globalization;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents that a dependency could not be resolved.
	/// </summary>
	// Token: 0x02000039 RID: 57
	public class DependencyMissingException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.DependencyMissingException" /> class with no extra information.
		/// </summary>
		// Token: 0x060000EB RID: 235 RVA: 0x00003B55 File Offset: 0x00001D55
		public DependencyMissingException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.DependencyMissingException" /> class with the given message.
		/// </summary>
		/// <param name="message">Some random message.</param>
		// Token: 0x060000EC RID: 236 RVA: 0x00003B5D File Offset: 0x00001D5D
		public DependencyMissingException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initialize a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.DependencyMissingException" /> class with the given
		/// message and inner exception.
		/// </summary>
		/// <param name="message">Some random message</param>
		/// <param name="innerException">Inner exception.</param>
		// Token: 0x060000ED RID: 237 RVA: 0x00003B66 File Offset: 0x00001D66
		public DependencyMissingException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.DependencyMissingException" /> class with the build key of the object begin built.
		/// </summary>
		/// <param name="buildKey">The build key of the object begin built.</param>
		// Token: 0x060000EE RID: 238 RVA: 0x00003B70 File Offset: 0x00001D70
		public DependencyMissingException(object buildKey)
			: base(string.Format(CultureInfo.CurrentCulture, Resources.MissingDependency, new object[] { buildKey }))
		{
		}
	}
}
