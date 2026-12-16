using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200012E RID: 302
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SendkeysJs
	{
		// Token: 0x06000F40 RID: 3904 RVA: 0x0007692A File Offset: 0x00074B2A
		public void Send(string keys)
		{
			SendKeys.Send(keys);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00076932 File Offset: 0x00074B32
		public void SendWait(string keys)
		{
			SendKeys.SendWait(keys);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0007693A File Offset: 0x00074B3A
		public void Flush()
		{
			SendKeys.Flush();
		}
	}
}
