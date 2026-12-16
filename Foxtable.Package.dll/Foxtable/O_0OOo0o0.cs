using System;
using System.Drawing;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000089 RID: 137
	public class O_0OOo0o0 : Panel
	{
		// Token: 0x0600050E RID: 1294 RVA: 0x0001CC83 File Offset: 0x0001AE83
		public O_0OOo0o0()
		{
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.Opaque, false);
			this.BackColor = Color.Transparent;
			this.Dock = DockStyle.Fill;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001CCB1 File Offset: 0x0001AEB1
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if (base.FindForm() == null)
			{
				base.OnPaintBackground(e);
			}
		}
	}
}
