using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000124 RID: 292
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OpenFileDialogForjs
	{
		// Token: 0x06000EEC RID: 3820 RVA: 0x00075DBE File Offset: 0x00073FBE
		public OpenFileDialogForjs(WebViewer A_0)
		{
			this.O.0O_OO_o_OO_. = null;
			this.O.0O_OO_o_OO_. = null;
			this.OOo._o. = 0;
			this.O.0O_OO_o_OO_. = false;
			this.O.0O_OO_o_OO_. = A_0;
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x00075DE9 File Offset: 0x00073FE9
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x00075DF1 File Offset: 0x00073FF1
		public string CallBack { get; set; }

		// Token: 0x06000EEF RID: 3823 RVA: 0x00075DFC File Offset: 0x00073FFC
		public void ShowDialog()
		{
			OpenFileDialogForjs.oooOoO oooOoO = default(OpenFileDialogForjs.oooOoO);
			oooOoO.OO0OO.____. = this;
			oooOoO.OO0OO.____. = -1;
			oooOoO.OO0OO.____. = AsyncVoidMethodBuilder.Create();
			oooOoO.OO0OO.____..Start<OpenFileDialogForjs.oooOoO>(ref oooOoO);
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00075E3B File Offset: 0x0007403B
		// (set) Token: 0x06000EF1 RID: 3825 RVA: 0x00075E43 File Offset: 0x00074043
		public string Title
		{
			get
			{
				return this.O0o00.OOOo_O0O.;
			}
			set
			{
				this.O0o00.OOOo_O0O. = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00075E4C File Offset: 0x0007404C
		// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x00075E54 File Offset: 0x00074054
		public string InitialDirectory
		{
			get
			{
				return this.O0.0_oooO0___.;
			}
			set
			{
				this.O0.0_oooO0___. = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x00075E5D File Offset: 0x0007405D
		// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x00075E65 File Offset: 0x00074065
		public string FileName
		{
			get
			{
				return this.oo0_.0O__O.;
			}
			set
			{
				this.oo0_.0O__O. = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x00075E6E File Offset: 0x0007406E
		// (set) Token: 0x06000EF7 RID: 3831 RVA: 0x00075E76 File Offset: 0x00074076
		public string[] FileNames
		{
			get
			{
				return this.OOo._o.;
			}
			private set
			{
				this.OOo._o. = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x00075E7F File Offset: 0x0007407F
		// (set) Token: 0x06000EF9 RID: 3833 RVA: 0x00075E87 File Offset: 0x00074087
		public string Filter
		{
			get
			{
				return this.O00OOO_.oO0o_0.;
			}
			set
			{
				this.O00OOO_.oO0o_0. = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x00075E90 File Offset: 0x00074090
		// (set) Token: 0x06000EFB RID: 3835 RVA: 0x00075E98 File Offset: 0x00074098
		public int FilterIndex
		{
			get
			{
				return this.OOo._o.;
			}
			set
			{
				this.OOo._o. = value;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x00075EA1 File Offset: 0x000740A1
		// (set) Token: 0x06000EFD RID: 3837 RVA: 0x00075EA9 File Offset: 0x000740A9
		public bool MultiSelect
		{
			get
			{
				return this.O.0O_OO_o_OO_.;
			}
			set
			{
				this.O.0O_OO_o_OO_. = value;
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00075EB4 File Offset: 0x000740B4
		[CompilerGenerated]
		private void <<EMPTY_NAME>>()
		{
			OpenFileDialogForjs.OO_0 oo_ = new OpenFileDialogForjs.OO_0(oo_);
			oo_.O.0O_OO_o_OO_. = this;
			oo_.O.0O_OO_o_OO_. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(oo_.O.0O_OO_o_OO_.));
			}
		}

		// Token: 0x040005DE RID: 1502
		internal OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x040005DF RID: 1503
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x040005E0 RID: 1504
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040005E1 RID: 1505
		private string <<EMPTY_NAME>>;

		// Token: 0x040005E2 RID: 1506
		private string <<EMPTY_NAME>>;

		// Token: 0x040005E3 RID: 1507
		private string <<EMPTY_NAME>>;

		// Token: 0x040005E4 RID: 1508
		private string[] <<EMPTY_NAME>>;

		// Token: 0x040005E5 RID: 1509
		private string <<EMPTY_NAME>>;

		// Token: 0x040005E6 RID: 1510
		private int <<EMPTY_NAME>>;

		// Token: 0x040005E7 RID: 1511
		private bool <<EMPTY_NAME>>;

		// Token: 0x02000125 RID: 293
		[CompilerGenerated]
		internal sealed class OO_0
		{
			// Token: 0x06000EFF RID: 3839 RVA: 0x00075EF4 File Offset: 0x000740F4
			public OO_0(OpenFileDialogForjs.OO_0 A_0)
			{
				if (A_0 != null)
				{
					this.O.0O_OO_o_OO_. = A_0.O.0O_OO_o_OO_.;
				}
			}

			// Token: 0x06000F00 RID: 3840 RVA: 0x00075F0C File Offset: 0x0007410C
			internal void <<EMPTY_NAME>>()
			{
				this.O.0O_OO_o_OO_..O.0O_OO_o_OO_. = new OpenFileDialog();
				if (!string.IsNullOrEmpty(this.O.0O_OO_o_OO_..Filter))
				{
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..Filter = this.O.0O_OO_o_OO_..Filter;
				}
				if (!string.IsNullOrEmpty(this.O.0O_OO_o_OO_..FileName))
				{
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..FileName = this.O.0O_OO_o_OO_..FileName;
				}
				if (!string.IsNullOrEmpty(this.O.0O_OO_o_OO_..Title))
				{
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..Title = this.O.0O_OO_o_OO_..Title;
				}
				if (!string.IsNullOrEmpty(this.O.0O_OO_o_OO_..InitialDirectory))
				{
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..InitialDirectory = this.O.0O_OO_o_OO_..InitialDirectory;
				}
				this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..Multiselect = this.O.0O_OO_o_OO_..MultiSelect;
				this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..FilterIndex = this.O.0O_OO_o_OO_..FilterIndex;
				this.O.0O_OO_o_OO_. = this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..ShowDialog(OO_00oOO.BaseMainForm);
				if (this.O.0O_OO_o_OO_. == DialogResult.OK && Operators.CompareString(this.O.0O_OO_o_OO_..CallBack, "", true) > 0)
				{
					this.O.0O_OO_o_OO_..FileName = JsonConvert.ToString(this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..FileName);
					List<string> list = new List<string>();
					foreach (string value in this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..FileNames)
					{
						list.Add(JsonConvert.ToString(value));
					}
					this.O.0O_OO_o_OO_..FileNames = list.ToArray();
					string script = string.Format("{0}({1})", this.O.0O_OO_o_OO_..CallBack, this.O.0O_OO_o_OO_..FileName);
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..ExecuteScriptAsync(script);
				}
				else if (Operators.CompareString(this.O.0O_OO_o_OO_..CallBack, "", true) > 0)
				{
					string script2 = string.Format("{0}()", this.O.0O_OO_o_OO_..CallBack);
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..ExecuteScriptAsync(script2);
				}
				this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..Dispose();
			}

			// Token: 0x040005E8 RID: 1512
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x040005E9 RID: 1513
			public OpenFileDialogForjs <<EMPTY_NAME>>;
		}
	}
}
