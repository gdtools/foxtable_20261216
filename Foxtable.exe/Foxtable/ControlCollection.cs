using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003B7 RID: 951
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0706")]
	[ComVisible(true)]
	public class ControlCollection : IEnumerable<Foxtable.WinForm.Control>
	{
		// Token: 0x06003DBF RID: 15807 RVA: 0x001BF6FD File Offset: 0x001BD8FD
		public ControlCollection(Foxtable.WinForm.Form A_0, System.Windows.Forms.Control.ControlCollection A_1)
		{
			this.o_O.0. = A_0;
			this.ooo0.O0o. = A_1;
		}

		// Token: 0x17000CE5 RID: 3301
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

		// Token: 0x06003DC1 RID: 15809 RVA: 0x001BF7B1 File Offset: 0x001BD9B1
		public bool Contains(string Name)
		{
			return this.o_O.0..O.0oOO000_0.(this.ooo0.O0o., Name) != null;
		}

		// Token: 0x06003DC2 RID: 15810 RVA: 0x001BF7C8 File Offset: 0x001BD9C8
		public IEnumerator<Foxtable.WinForm.Control> GetEnumerator()
		{
			return new O0_00oo_oo_(this.o_O.0., this.ooo0.O0o.);
		}

		// Token: 0x06003DC3 RID: 15811 RVA: 0x001BF7DB File Offset: 0x001BD9DB
		public IEnumerator GetEnumerator1()
		{
			return new O0_00oo_oo_(this.o_O.0., this.ooo0.O0o.);
		}

		// Token: 0x0400194A RID: 6474
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x0400194B RID: 6475
		private System.Windows.Forms.Control.ControlCollection <<EMPTY_NAME>>;
	}
}
