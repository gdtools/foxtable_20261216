using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x0200011B RID: 283
	public class SaveFileDialogA
	{
		// Token: 0x06000E15 RID: 3605 RVA: 0x00060ED6 File Offset: 0x0005F0D6
		public SaveFileDialogA()
		{
			this.o.o0_oOO. = new SaveFileDialog();
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x00060EEC File Offset: 0x0005F0EC
		public Task<DialogResult> ShowDialog()
		{
			SaveFileDialogA.oO_oOo0o__ oO_oOo0o__ = default(SaveFileDialogA.oO_oOo0o__);
			oO_oOo0o__.O.0OOO_. = this;
			oO_oOo0o__.O.0OOO_. = -1;
			oO_oOo0o__.O.0OOO_. = AsyncTaskMethodBuilder<DialogResult>.Create();
			oO_oOo0o__.O.0OOO_..Start<SaveFileDialogA.oO_oOo0o__>(ref oO_oOo0o__);
			return oO_oOo0o__.O.0OOO_..Task;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x00060F37 File Offset: 0x0005F137
		// (set) Token: 0x06000E18 RID: 3608 RVA: 0x00060F44 File Offset: 0x0005F144
		public string Title
		{
			get
			{
				return this.o.o0_oOO..Title;
			}
			set
			{
				this.o.o0_oOO..Title = value;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x00060F52 File Offset: 0x0005F152
		// (set) Token: 0x06000E1A RID: 3610 RVA: 0x00060F5F File Offset: 0x0005F15F
		public string InitialDirectory
		{
			get
			{
				return this.o.o0_oOO..InitialDirectory;
			}
			set
			{
				this.o.o0_oOO..InitialDirectory = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x00060F6D File Offset: 0x0005F16D
		// (set) Token: 0x06000E1C RID: 3612 RVA: 0x00060F7A File Offset: 0x0005F17A
		public string FileName
		{
			get
			{
				return this.o.o0_oOO..FileName;
			}
			set
			{
				this.o.o0_oOO..FileName = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x00060F88 File Offset: 0x0005F188
		// (set) Token: 0x06000E1E RID: 3614 RVA: 0x00060F95 File Offset: 0x0005F195
		public int FilterIndex
		{
			get
			{
				return this.o.o0_oOO..FilterIndex;
			}
			set
			{
				this.o.o0_oOO..FilterIndex = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x00060FA3 File Offset: 0x0005F1A3
		// (set) Token: 0x06000E20 RID: 3616 RVA: 0x00060FB0 File Offset: 0x0005F1B0
		public string Filter
		{
			get
			{
				return this.o.o0_oOO..Filter;
			}
			set
			{
				this.o.o0_oOO..Filter = value;
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x00060FC0 File Offset: 0x0005F1C0
		[CompilerGenerated]
		private DialogResult <<EMPTY_NAME>>()
		{
			SaveFileDialogA.oOOOo0O_ oOOOo0O_ = new SaveFileDialogA.oOOOo0O_();
			oOOOo0O_.o.o0_oOO. = this;
			oOOOo0O_.o.o0_oOO. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(oOOOo0O_.o.o0_oOO.));
			}
			return oOOOo0O_.o.o0_oOO.;
		}

		// Token: 0x0400057A RID: 1402
		private SaveFileDialog <<EMPTY_NAME>>;

		// Token: 0x0200011C RID: 284
		[CompilerGenerated]
		internal sealed class oOOOo0O_
		{
			// Token: 0x06000E23 RID: 3619 RVA: 0x0006100D File Offset: 0x0005F20D
			internal void <<EMPTY_NAME>>()
			{
				this.o.o0_oOO. = this.o.o0_oOO..o.o0_oOO..ShowDialog();
			}

			// Token: 0x0400057B RID: 1403
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x0400057C RID: 1404
			public SaveFileDialogA <<EMPTY_NAME>>;
		}
	}
}
