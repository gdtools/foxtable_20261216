using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200025B RID: 603
	[ComVisible(true)]
	public class Camera
	{
		// Token: 0x06001CB3 RID: 7347 RVA: 0x000C5E6C File Offset: 0x000C406C
		public void Capture()
		{
			frmCamera frmCamera = new frmCamera();
			SendKeys.Send("{ENTER}");
			if (frmCamera.ShowDialog() == DialogResult.OK)
			{
				this.O0ooO00o_o.__o. = frmCamera.picCapture.Image;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001CB4 RID: 7348 RVA: 0x000C5EA3 File Offset: 0x000C40A3
		public Image Image
		{
			get
			{
				return this.O0ooO00o_o.__o.;
			}
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x000C5EAB File Offset: 0x000C40AB
		public void Save(string fl)
		{
			if (this.Image != null)
			{
				if (OO_00oOO.FileSys.FileExists(fl))
				{
					OO_00oOO.FileSys.DeleteFile(fl);
				}
				this.Image.Save(fl, O00O0_oo_.O_._0o_Oo0.(fl));
			}
		}

		// Token: 0x04000C2C RID: 3116
		private Image <<EMPTY_NAME>>;
	}
}
