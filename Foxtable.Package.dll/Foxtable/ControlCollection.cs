using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003A7 RID: 935
	[o_00__("0706")]
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ControlCollection : IEnumerable<Foxtable.WinForm.Control>
	{
		// Token: 0x06003B51 RID: 15185 RVA: 0x00199D29 File Offset: 0x00197F29
		public ControlCollection(Foxtable.WinForm.Form A_0, System.Windows.Forms.Control.ControlCollection A_1)
		{
			this.o_O.0. = A_0;
			this.ooo0.O0o. = A_1;
		}

		// Token: 0x17000CE0 RID: 3296
		public object this[string Name]
		{
			get
			{
				Foxtable.WinForm.Control control = null;
				if (this.o_O.0..Pane != null && !this.o_O.0..Pane.IsDisposed)
				{
					control = this.o_O.0..O.0oOO000_0.(this.ooo0.O0o., Name);
					if (control == null)
					{
						MessageBox.Show("找不到名称为\"" + Name + "\"的控件！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
				else
				{
					MessageBox.Show(this.o_O.0..Name + "已经关闭，不能调用其中的控件\"" + Name + "\" ！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				if (control != null)
				{
					control.O0_.__0o. = this.o_O.0.;
				}
				return control;
			}
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x00199DDD File Offset: 0x00197FDD
		public bool Contains(string Name)
		{
			return this.o_O.0..O.0oOO000_0.(this.ooo0.O0o., Name) != null;
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x00199DF4 File Offset: 0x00197FF4
		public IEnumerator<Foxtable.WinForm.Control> GetEnumerator()
		{
			return new O0_00oo_oo_(this.o_O.0., this.ooo0.O0o.);
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x00199E07 File Offset: 0x00198007
		public IEnumerator GetEnumerator1()
		{
			return new O0_00oo_oo_(this.o_O.0., this.ooo0.O0o.);
		}

		// Token: 0x04001870 RID: 6256
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04001871 RID: 6257
		private System.Windows.Forms.Control.ControlCollection <<EMPTY_NAME>>;
	}
}
