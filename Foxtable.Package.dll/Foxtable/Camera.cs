using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200024E RID: 590
	[ComVisible(true)]
	public class Camera
	{
		// Token: 0x06001B64 RID: 7012 RVA: 0x000ADA44 File Offset: 0x000ABC44
		public void Capture()
		{
			frmCamera frmCamera = new frmCamera();
			SendKeys.Send("{ENTER}");
			if (frmCamera.ShowDialog() == DialogResult.OK)
			{
				this.O0ooO00o_o.__o. = frmCamera.picCapture.Image;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001B65 RID: 7013 RVA: 0x000ADA7B File Offset: 0x000ABC7B
		public Image Image
		{
			get
			{
				return this.O0ooO00o_o.__o.;
			}
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x000ADA83 File Offset: 0x000ABC83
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

		// Token: 0x04000B9F RID: 2975
		private Image <<EMPTY_NAME>>;
	}
}
