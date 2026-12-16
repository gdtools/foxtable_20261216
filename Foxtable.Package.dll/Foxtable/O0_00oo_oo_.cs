using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003A8 RID: 936
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O0_00oo_oo_ : IEnumerator<Foxtable.WinForm.Control>
	{
		// Token: 0x06003B56 RID: 15190 RVA: 0x00199E1A File Offset: 0x0019801A
		public O0_00oo_oo_(Foxtable.WinForm.Form A_0, System.Windows.Forms.Control.ControlCollection A_1)
		{
			this.lst = new List<Foxtable.WinForm.Control>();
			this._Index = -1;
			this.disposedValue = false;
			this._frm = A_0;
			this._controls = A_1;
			this.CreateList(this._controls);
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x00199E58 File Offset: 0x00198058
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

		// Token: 0x06003B58 RID: 15192 RVA: 0x00199EE4 File Offset: 0x001980E4
		public Foxtable.WinForm.Control get_Current()
		{
			return this.lst[this._Index];
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x00199EF7 File Offset: 0x001980F7
		public object get_Current1()
		{
			return this.lst[this._Index];
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x00199F0C File Offset: 0x0019810C
		public bool MoveNext()
		{
			this._Index++;
			return this._Index < this.lst.Count;
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x00199F41 File Offset: 0x00198141
		public void Reset()
		{
			this._Index = -1;
		}

		// Token: 0x06003B5C RID: 15196 RVA: 0x00199F4A File Offset: 0x0019814A
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x00199F5D File Offset: 0x0019815D
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04001872 RID: 6258
		private Foxtable.WinForm.Form _frm;

		// Token: 0x04001873 RID: 6259
		private System.Windows.Forms.Control.ControlCollection _controls;

		// Token: 0x04001874 RID: 6260
		private List<Foxtable.WinForm.Control> lst;

		// Token: 0x04001875 RID: 6261
		private int _Index;

		// Token: 0x04001876 RID: 6262
		private bool disposedValue;
	}
}
