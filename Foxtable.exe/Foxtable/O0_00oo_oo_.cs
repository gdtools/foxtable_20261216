using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003B8 RID: 952
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O0_00oo_oo_ : IEnumerator<Foxtable.WinForm.Control>
	{
		// Token: 0x06003DC4 RID: 15812 RVA: 0x001BF7EE File Offset: 0x001BD9EE
		public O0_00oo_oo_(Foxtable.WinForm.Form A_0, System.Windows.Forms.Control.ControlCollection A_1)
		{
			this.lst = new List<Foxtable.WinForm.Control>();
			this._Index = -1;
			this.disposedValue = false;
			this._frm = A_0;
			this._controls = A_1;
			this.CreateList(this._controls);
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x001BF82C File Offset: 0x001BDA2C
		private void CreateList(System.Windows.Forms.Control.ControlCollection Controls)
		{
			try
			{
				foreach (object obj in Controls)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					Foxtable.WinForm.Control control2 = oooO0.O_0.Oo_00.(control);
					if (control2 != null)
					{
						control2.O0_.__0o. = this._frm;
						this.lst.Add(control2);
					}
					if (control.Controls.Count > 0)
					{
						this.CreateList(control.Controls);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06003DC6 RID: 15814 RVA: 0x001BF8B8 File Offset: 0x001BDAB8
		public Foxtable.WinForm.Control get_Current()
		{
			return this.lst[this._Index];
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x001BF8CB File Offset: 0x001BDACB
		public object get_Current1()
		{
			return this.lst[this._Index];
		}

		// Token: 0x06003DC8 RID: 15816 RVA: 0x001BF8E0 File Offset: 0x001BDAE0
		public bool MoveNext()
		{
			this._Index++;
			return this._Index < this.lst.Count;
		}

		// Token: 0x06003DC9 RID: 15817 RVA: 0x001BF915 File Offset: 0x001BDB15
		public void Reset()
		{
			this._Index = -1;
		}

		// Token: 0x06003DCA RID: 15818 RVA: 0x001BF91E File Offset: 0x001BDB1E
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003DCB RID: 15819 RVA: 0x001BF931 File Offset: 0x001BDB31
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400194C RID: 6476
		private Foxtable.WinForm.Form _frm;

		// Token: 0x0400194D RID: 6477
		private System.Windows.Forms.Control.ControlCollection _controls;

		// Token: 0x0400194E RID: 6478
		private List<Foxtable.WinForm.Control> lst;

		// Token: 0x0400194F RID: 6479
		private int _Index;

		// Token: 0x04001950 RID: 6480
		private bool disposedValue;
	}
}
