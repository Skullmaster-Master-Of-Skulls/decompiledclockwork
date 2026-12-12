using System;

namespace Microsoft.Owin
{
	/// <summary>
	/// Used to mark which class in an assembly should be used for automatic startup.
	/// </summary>
	// Token: 0x02000011 RID: 17
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class OwinStartupAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.OwinStartupAttribute" /> class
		/// </summary>
		/// <param name="startupType">The startup class</param>
		// Token: 0x060000AF RID: 175 RVA: 0x00003037 File Offset: 0x00001237
		public OwinStartupAttribute(Type startupType)
			: this(string.Empty, startupType, string.Empty)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.OwinStartupAttribute" /> class
		/// </summary>
		/// <param name="friendlyName">A non-default configuration, e.g. staging.</param>
		/// <param name="startupType">The startup class</param>
		// Token: 0x060000B0 RID: 176 RVA: 0x0000304A File Offset: 0x0000124A
		public OwinStartupAttribute(string friendlyName, Type startupType)
			: this(friendlyName, startupType, string.Empty)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.OwinStartupAttribute" /> class
		/// </summary>
		/// <param name="startupType">The startup class</param>
		/// <param name="methodName">Specifies which method to call</param>
		// Token: 0x060000B1 RID: 177 RVA: 0x00003059 File Offset: 0x00001259
		public OwinStartupAttribute(Type startupType, string methodName)
			: this(string.Empty, startupType, methodName)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.OwinStartupAttribute" /> class
		/// </summary>
		/// <param name="friendlyName">A non-default configuration, e.g. staging.</param>
		/// <param name="startupType">The startup class</param>
		/// <param name="methodName">Specifies which method to call</param>
		// Token: 0x060000B2 RID: 178 RVA: 0x00003068 File Offset: 0x00001268
		public OwinStartupAttribute(string friendlyName, Type startupType, string methodName)
		{
			if (friendlyName == null)
			{
				throw new ArgumentNullException("friendlyName");
			}
			if (startupType == null)
			{
				throw new ArgumentNullException("startupType");
			}
			if (methodName == null)
			{
				throw new ArgumentNullException("methodName");
			}
			this.FriendlyName = friendlyName;
			this.StartupType = startupType;
			this.MethodName = methodName;
		}

		/// <summary>
		/// A non-default configuration if any. e.g. Staging.
		/// </summary>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000030C0 File Offset: 0x000012C0
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x000030C8 File Offset: 0x000012C8
		public string FriendlyName { get; private set; }

		/// <summary>
		/// The startup class
		/// </summary>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x000030D1 File Offset: 0x000012D1
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x000030D9 File Offset: 0x000012D9
		public Type StartupType { get; private set; }

		/// <summary>
		/// The name of the configuration method
		/// </summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000030E2 File Offset: 0x000012E2
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000030EA File Offset: 0x000012EA
		public string MethodName { get; private set; }
	}
}
