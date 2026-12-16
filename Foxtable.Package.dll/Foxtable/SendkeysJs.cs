using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000121 RID: 289
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SendkeysJs
	{
		// Token: 0x06000E3A RID: 3642 RVA: 0x000614F6 File Offset: 0x0005F6F6
		public void Send(string keys)
		{
			SendKeys.Send(keys);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x000614FE File Offset: 0x0005F6FE
		public void SendWait(string keys)
		{
			SendKeys.SendWait(keys);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00061506 File Offset: 0x0005F706
		public void Flush()
		{
			SendKeys.Flush();
		}
	}
}
