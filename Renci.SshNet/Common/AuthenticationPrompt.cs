using System;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// Provides prompt information when <see cref="E:Renci.SshNet.KeyboardInteractiveConnectionInfo.AuthenticationPrompt" /> is raised
	/// </summary>
	// Token: 0x020000E9 RID: 233
	public class AuthenticationPrompt
	{
		/// <summary>
		/// Gets the prompt sequence id.
		/// </summary>
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x000205EC File Offset: 0x0001E7EC
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x000205F4 File Offset: 0x0001E7F4
		public int Id { get; private set; }

		/// <summary>
		/// Gets or sets a value indicating whether the user input should be echoed as characters are typed.
		/// </summary>
		/// <value>
		///   <c>true</c> if the user input should be echoed as characters are typed; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x000205FD File Offset: 0x0001E7FD
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00020605 File Offset: 0x0001E805
		public bool IsEchoed { get; private set; }

		/// <summary>
		/// Gets server information request.
		/// </summary>
		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x0002060E File Offset: 0x0001E80E
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00020616 File Offset: 0x0001E816
		public string Request { get; private set; }

		/// <summary>
		/// Gets or sets server information response.
		/// </summary>
		/// <value>
		/// The response.
		/// </value>
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x0002061F File Offset: 0x0001E81F
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x00020627 File Offset: 0x0001E827
		public string Response { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.AuthenticationPrompt" /> class.
		/// </summary>
		/// <param name="id">The sequence id.</param>
		/// <param name="isEchoed">if set to <c>true</c> the user input should be echoed.</param>
		/// <param name="request">The request.</param>
		// Token: 0x060009CA RID: 2506 RVA: 0x00020630 File Offset: 0x0001E830
		public AuthenticationPrompt(int id, bool isEchoed, string request)
		{
			this.Id = id;
			this.IsEchoed = isEchoed;
			this.Request = request;
		}
	}
}
