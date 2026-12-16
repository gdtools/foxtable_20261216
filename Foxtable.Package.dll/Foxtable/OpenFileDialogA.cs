using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000114 RID: 276
	public class OpenFileDialogA
	{
		// Token: 0x06000DD2 RID: 3538 RVA: 0x0006072E File Offset: 0x0005E92E
		public OpenFileDialogA()
		{
			this.O.0o00_0_0o. = new OpenFileDialog();
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00060744 File Offset: 0x0005E944
		public Task<DialogResult> ShowDialog()
		{
			OpenFileDialogA.OOo0_ ooo0_ = default(OpenFileDialogA.OOo0_);
			ooo0_.oo_o_Oo.o000O. = this;
			ooo0_.oo_o_Oo.o000O. = -1;
			ooo0_.oo_o_Oo.o000O. = AsyncTaskMethodBuilder<DialogResult>.Create();
			ooo0_.oo_o_Oo.o000O..Start<OpenFileDialogA.OOo0_>(ref ooo0_);
			return ooo0_.oo_o_Oo.o000O..Task;
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0006078F File Offset: 0x0005E98F
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x0006079C File Offset: 0x0005E99C
		public string Title
		{
			get
			{
				return this.O.0o00_0_0o..Title;
			}
			set
			{
				this.O.0o00_0_0o..Title = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x000607AA File Offset: 0x0005E9AA
		// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x000607B7 File Offset: 0x0005E9B7
		public string InitialDirectory
		{
			get
			{
				return this.O.0o00_0_0o..InitialDirectory;
			}
			set
			{
				this.O.0o00_0_0o..InitialDirectory = value;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x000607C5 File Offset: 0x0005E9C5
		// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x000607D2 File Offset: 0x0005E9D2
		public string FileName
		{
			get
			{
				return this.O.0o00_0_0o..FileName;
			}
			set
			{
				this.O.0o00_0_0o..FileName = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x000607E0 File Offset: 0x0005E9E0
		public string[] FileNames
		{
			get
			{
				return this.O.0o00_0_0o..FileNames;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x000607ED File Offset: 0x0005E9ED
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x000607FA File Offset: 0x0005E9FA
		public string Filter
		{
			get
			{
				return this.O.0o00_0_0o..Filter;
			}
			set
			{
				this.O.0o00_0_0o..Filter = value;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x00060808 File Offset: 0x0005EA08
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x00060815 File Offset: 0x0005EA15
		public int FilterIndex
		{
			get
			{
				return this.O.0o00_0_0o..FilterIndex;
			}
			set
			{
				this.O.0o00_0_0o..FilterIndex = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00060823 File Offset: 0x0005EA23
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x00060830 File Offset: 0x0005EA30
		public bool MultiSelect
		{
			get
			{
				return this.O.0o00_0_0o..Multiselect;
			}
			set
			{
				this.O.0o00_0_0o..Multiselect = value;
			}
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x00060840 File Offset: 0x0005EA40
		[CompilerGenerated]
		private DialogResult <<EMPTY_NAME>>()
		{
			OpenFileDialogA.O000ooooo_O0 o000ooooo_O = new OpenFileDialogA.O000ooooo_O0();
			o000ooooo_O.oo_o_Oo.o000O. = this;
			o000ooooo_O.oo_o_Oo.o000O. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(o000ooooo_O.O.0o00_0_0o.));
			}
			return o000ooooo_O.oo_o_Oo.o000O.;
		}

		// Token: 0x04000563 RID: 1379
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x02000115 RID: 277
		[CompilerGenerated]
		internal sealed class O000ooooo_O0
		{
			// Token: 0x06000DE3 RID: 3555 RVA: 0x0006088D File Offset: 0x0005EA8D
			internal void <<EMPTY_NAME>>()
			{
				this.oo_o_Oo.o000O. = this.oo_o_Oo.o000O..O.0o00_0_0o..ShowDialog();
			}

			// Token: 0x04000564 RID: 1380
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x04000565 RID: 1381
			public OpenFileDialogA <<EMPTY_NAME>>;
		}
	}
}
